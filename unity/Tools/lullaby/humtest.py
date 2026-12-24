# makes hummed test tunes (off key, wobbly, noisy) with known notes, and scores what comes back
import sys,json,numpy as np,subprocess; sys.path.insert(0,'/home/claude/dragonfly/unity/Tools/audio')
SR=44100; LU=[(69,2),(66,1),(67,1),(69,1),(71,1),(69,3),(66,2),(62,1),(64,1),(66,1),(67,1),(66,2),(64,1),(62,3)]
T={'lullaby':LU,'twinkle':[(60,1),(60,1),(67,1),(67,1),(69,1),(69,1),(67,2),(65,1),(65,1),(64,1),(64,1),(62,1),(62,1),(60,2)],'minor':[(57,1),(60,1),(64,2),(62,1),(60,1),(59,1),(57,2),(64,1),(65,1),(64,3)]}
def hum(notes,beat,tr,cents,noise,seed,sep=.07,legato=False,vib=.18,drift=0):
    r=np.random.default_rng(seed); x=[np.zeros(int(.5*SR))]; f_=[];a_=[]
    for i,(m,b) in enumerate(notes):
        n=int(b*beat*SR*(1+r.normal(0,.05))); t=np.arange(n)/SR; p=m+tr+cents/100+r.normal(0,.13)+drift*i/len(notes)+vib*np.sin(2*np.pi*5.3*t)*np.clip(t*3-.6,0,1)-(0 if legato else .8)*np.exp(-t*28); g=int((0 if legato else sep)*SR); e=np.clip(t/.05,0,1)*np.clip((n-g-np.arange(n))/(.05*SR),0 if not legato else .5,1); f_.append(p); a_.append(e)
    p=np.concatenate(f_); a=np.concatenate(a_); k=np.hanning(int(.04*SR)); k/=k.sum(); p=np.convolve(np.pad(p,len(k)//2,mode='edge'),k,'same')[len(k)//2:len(k)//2+len(p)]; ph=2*np.pi*np.cumsum(440*2**((p-69)/12))/SR; y=(np.sin(ph)+.5*np.sin(2*ph+.4)+.22*np.sin(3*ph)+.1*np.sin(4*ph))*a*.12
    y=np.concatenate([np.zeros(int(.5*SR)),y,np.zeros(int(.6*SR))]); t=np.arange(len(y))/SR; return (y+r.normal(0,noise,len(y))+noise*1.5*np.sin(2*np.pi*50*t)).astype(np.float32)
C=[('lullaby',.5,-12,0,.001,0),('lullaby',.5,-15,38,.004,1),('lullaby',.45,0,-30,.004,2),('twinkle',.5,-7,20,.003,3),('twinkle',.42,5,-44,.004,4),('minor',.5,-5,10,.003,5),('minor',.55,3,30,.004,6)]
if __name__=='__main__':
    for j,(k,b,tr,c,nz,s) in enumerate(C):
        for lg in(0,1):
            y=hum(T[k],b,tr,c,nz,s,legato=bool(lg),drift=.3 if s%2 else 0); y.tofile('/tmp/gr/hum.f32'); o=subprocess.run(['node','-e',"const L=require('/home/claude/dragonfly/unity/Tools/lullaby/lullaby.js'),b=require('fs').readFileSync('/tmp/gr/hum.f32');const x=new Float32Array(b.buffer,b.byteOffset,b.length/4);console.log(JSON.stringify(L.fromSamples(x,44100)))"],capture_output=True,text=True); 
            try: S=json.loads(o.stdout)
            except Exception: print(o.stderr[:800]); break
            g=[n[0] for n in S['notes']] if S else []; w=[m for m,_ in T[k]]; 
            if lg: w=[m for i,m in enumerate(w) if i==0 or m!=w[i-1]]      # joined-up humming can't show repeated notes
            iv=lambda q:[b-a for a,b in zip(q,q[1:])]; print(k,'joined' if lg else 'hummed','OK' if iv(g)==iv(w) else 'DIFF',g,w if iv(g)!=iv(w) else '',S and S['split'])
