# recorded film -> small file for Unity (Unity metres: x right, y up, z forward). python3 packdl.py <out folder> [names]
import pickle,struct,sys,os,glob,math,json; import numpy as np
OUT=sys.argv[1]; only=sys.argv[2:]; os.makedirs(OUT,exist_ok=True); C=np.array([[-1,0,0],[0,0,1],[0,-1,0]],float)
U=lambda p:np.asarray(p,float)@C.T
def quat(R):
    m=R; t=np.trace(m)
    if t>0: s=math.sqrt(t+1)*2; q=[(m[2,1]-m[1,2])/s,(m[0,2]-m[2,0])/s,(m[1,0]-m[0,1])/s,.25*s]
    else:
        i=int(np.argmax(np.diag(m))); j,k=(i+1)%3,(i+2)%3; s=math.sqrt(max(1e-12,1+m[i,i]-m[j,j]-m[k,k]))*2; q=[0]*4; q[i]=.25*s; q[j]=(m[j,i]+m[i,j])/s; q[k]=(m[k,i]+m[i,k])/s; q[3]=(m[k,j]-m[j,k])/s
    return np.array(q)
def trs(M):
    M=np.array(M,float); k=np.cbrt(abs(np.linalg.det(M[:3,:3]))); R=C@(M[:3,:3]/k)@C.T; return U(M[:3,3]),quat(R),k
class W:
    def __init__(s): s.b=bytearray()
    def u8(s,v): s.b+=struct.pack('<B',int(v))
    def u16(s,v): s.b+=struct.pack('<H',int(v))
    def f(s,v): s.b+=struct.pack('<f',float(v))
    def s_(s,t): e=t.encode(); s.u8(len(e)); s.b+=e
    def track(s,fr,v,eps,jump=.3,fl=False,cuts=()):
        """fr: frames in a row, v: (n,D). Straight lines between as few points as will do; a mark where it jumps"""
        v=np.asarray(v,float).reshape(len(fr),-1); n=len(v); D=v.shape[1]; eps=np.broadcast_to(np.asarray(eps,float),(D,)); jm=np.broadcast_to(np.asarray(jump,float),(D,)); br=np.zeros(n,bool); br[0]=1
        if n>1:
            d=np.abs(np.diff(v,axis=0))/jm; m=d.max(1); a=np.concatenate([[0],m[:-1]]); b=np.concatenate([m[1:],[0]]); br[1:]=(m>1)&(m>4*np.maximum(a,b))
            for c in cuts:
                if fr[0]<c<=fr[-1]: br[c-fr[0]]=1
        st=np.where(br)[0]; keys=[]
        for x,y in zip(st,list(st[1:])+[n]):
            i=x; keys.append((i,1))
            while i<y-1:
                e=i+1; step=1
                def ok(e):
                    if e-i<2: return True
                    k=(np.arange(i+1,e)-i)[:,None]/(e-i); return bool((np.abs(v[i]+(v[e]-v[i])*k-v[i+1:e])<=eps).all())
                while e+step<y and ok(e+step): e+=step; step*=2
                while step>=1:
                    if e+step<y and ok(e+step): e+=step
                    step//=2
                keys.append((e,0)); i=e
        s.u8(D); s.u8(1 if fl else 0); s.u16(fr[0]); s.u16(fr[-1]); s.u16(len(keys)); s.b+=np.array([fr[k]|(32768 if c else 0) for k,c in keys],np.uint16).tobytes(); s.b+=v[[k for k,_ in keys]].astype(np.float32 if fl else np.float16).tobytes()
    def pres(s,items,eps,jump=.3,fl=False,cuts=()):
        """items: {frame: value}: one track for each stretch it is there"""
        k=sorted(items); R=[]
        for f in k:
            if R and f==R[-1][-1]+1: R[-1].append(f)
            else: R.append([f])
        s.u16(len(R)); [s.track(r,[items[f] for f in r],eps,jump,fl,cuts) for r in R]
hx=lambda h:[((int(h[i:i+2],16)/255+.055)/1.055)**2.4 for i in(1,3,5)]
SKD=dict(top='#0a1140',mid='#28409c',lo='#8a8fe0',moon=None,mr=.085,cl=('#1d2a68','#a9b8f4'),clk=.85,stars=170,oy=0.,ox=0.,cov=.50,seed=77,low=1.5,mcol='#fff4d8')
def skyrow(k):
    if k is None: return [0]*34
    if k.get('grad'): k=dict(k,top='#050a1c',mid='#0c1f3c')
    q={**SKD,**k}; mo=q['moon']; m=np.array(mo,float)/np.linalg.norm(mo) if mo is not None else np.zeros(3)
    r=[2 if k.get('grad') else 1,k.get('k',1.),q['t'],*hx(q['top']),*hx(q['mid']),*hx(q['lo']),*m,q['mr'],*hx(q['cl'][0]),*hx(q['cl'][1]),q['clk'],q['stars'],q['oy'],q['ox'],q['cov'],q['low'],*hx(q['mcol']),q['seed'],1. if k.get("nside") else 0,0]; assert len(r)==34; return r
KIND=dict(spark=1,lines=2,notes=3,l2=4,shine=5,fire=6,blast=7,orb=8,x=9)
def conv(D,mesh):
    FR=D['frames']; n=len(FR); w=W(); w.b+=b'FNMV'; w.u16(n); w.f(D['end']); cam=np.array([[*U(f['cam'][:3]),*U(f['cam'][9:12]),*U(f['cam'][6:9]),math.degrees(2*math.atan(1080/f['cam'][12]))] for f in FR])
    d=np.linalg.norm(np.diff(cam[:,:3],axis=0),axis=1); a=np.linalg.norm(np.diff(cam[:,3:6],axis=0),axis=1); far=lambda q,m:(q>m)&(q>4*np.maximum(np.concatenate([[0],q[:-1]]),np.concatenate([q[1:],[0]]))); cuts=[int(i)+1 for i in np.where(far(d,.12)|far(a,.06))[0]]; w.u16(len(cuts)); [w.u16(c) for c in cuts]; w.b+=cam.astype(np.float32).tobytes(); A=list(range(n))
    fill=lambda k,z:[f.get(k,z) for f in FR]
    w.track(A,[[f.get('foc',8),f.get('ap',0),f.get('ext',8),*U(f.get('ctr',(0,0,0)))] for f in FR],[.03,.02,.1,.05,.05,.05],1.,cuts=cuts)
    w.track(A,[np.concatenate([[*U(l[:3]),*l[3:]] for l in np.array(f['light']).reshape(3,6)]) if 'light' in f else np.zeros(18) for f in FR],.008,.3,cuts=cuts)
    w.track(A,[f.get('amb',np.zeros(6)) for f in FR],.004,.3,cuts=cuts); w.track(A,[f.get('haze') or (0,0,0,0,50,1) for f in FR],[.004,.004,.004,.01,.3,.01],.3,cuts=cuts)
    w.track(A,[[f['post'][0],f['post'][1],f['post'][2]*f.get('ofade',1.)**2.2] for f in FR],[.004,.01,.008],.5,cuts=cuts); w.track(A,[f['flash'] for f in FR],.01,.6)
    w.track(A,[skyrow(f.get('sky')) for f in FR],.004,.5,True,cuts=cuts)
    m=max(len(f.get('lamps',())) for f in FR); w.u8(m)
    for i in range(m): w.pres({k:[*U(f['lamps'][i][:3]),*f['lamps'][i][3:7]] for k,f in enumerate(FR) if len(f.get('lamps',()))>i},[.03,.03,.03,.03,.03,.03,.05],.6,cuts=cuts)
    # sets and things
    P={}
    for k,f in enumerate(FR):
        cnt={}
        for h,M,off,ov in f.get('put',()):
            for nm,X in mesh(h): q=(nm,cnt.get(nm,0)); cnt[nm]=q[1]+1; P.setdefault(q,{})[k]=M@X
    w.u16(len(P)); used=set()
    for (nm,_),fr in P.items(): used.add(nm); w.s_(nm); tq(w,fr,cuts)
    P={}
    for k,f in enumerate(FR):
        cnt={}
        for e in f['act']: q=(e['who'],e['look']); j=cnt.get(q,0); cnt[q]=j+1; P.setdefault((*q,j),{})[k]=e
    w.u16(len(P))
    for (who,look,_),fr in P.items():
        w.s_(who); w.s_(look); tq(w,{k:e['M'] for k,e in fr.items()},cuts); clips=[]; cl={}
        for k,e in fr.items():
            for c in(e['c'],e['c2']):
                if c and c not in clips: clips.append(c)
            cl[k]=(clips.index(e['c']),clips.index(e['c2']) if e['c2'] else 255,e['s'],e['w'],e['s2'])
        w.u8(len(clips)); [w.s_(c) for c in clips]; ks=sorted(cl); ch=[k for i,k in enumerate(ks) if i==0 or cl[k][:2]!=cl[ks[i-1]][:2] or k!=ks[i-1]+1]; w.u16(len(ch)); [(w.u16(k),w.u8(cl[k][0]),w.u8(cl[k][1])) for k in ch]; w.pres({k:cl[k][2:] for k in cl},[.004,.02,.004],[.12,.6,.12],cuts=[c for c in ch])
        opt=lambda key,fn,eps:w.pres({k:fn(e[key]) for k,e in fr.items() if key in e},eps,.4)
        opt('baby',lambda v:v,.01); opt('sleep',lambda v:[v],.01); opt('sock',lambda v:[*v[0],v[1],v[2]],.02); opt('inegg',lambda v:[v[1]],.005)
        ms=sorted({m for e in fr.values() for m in e['mat']}); w.u8(len(ms))
        for m in ms: w.s_(m); w.pres({k:(e['mat'][m][:7] if np.ndim(e['mat'][m]) else [e['mat'][m]]) for k,e in fr.items() if m in e['mat']},.008,.3)
    eg={k:f['egg'] for k,f in enumerate(FR) if 'egg' in f}; w.u8(1 if eg else 0)
    if eg: tq(w,{k:e[0] for k,e in eg.items()},cuts); w.pres({k:[max(-1,min(20,a)) for a in e[1]]+[e[2]] for k,e in eg.items()},.005,.3)
    bu={k:f['burst'] for k,f in enumerate(FR) if 'burst' in f}; w.u8(1 if bu else 0)
    if bu: tq(w,{k:e[0] for k,e in bu.items()},cuts); w.pres({k:[e[1]] for k,e in bu.items()},.004,.3)
    w.pres({k:f['dsock'] for k,f in enumerate(FR) if 'dsock' in f},.01)
    G={}
    for k,f in enumerate(FR):
        cnt={}
        for e in f['fx']: q=(e[0],e[1],e[2] if e[0]=='x' else ''); j=cnt.get(q,0); cnt[q]=j+1; G.setdefault((*q,j),{})[k]=e[2:]
    G2={}      # one shine or ball called many times on the same line = one group each
    w.u16(len(G))
    for (kd,ln,xn,_),fr in G.items():
        w.u8(KIND[kd]); 
        if kd in('spark','lines','notes','l2'):
            head={'spark':lambda e:[*e[1],*e[2],e[3],0],'lines':lambda e:[*e[1],*e[2],e[3],float(e[4])],'notes':lambda e:[0]*8,'l2':lambda e:[*e[1],0,0,0,e[2],e[3]]}[kd]; w.pres({k:head(e) for k,e in fr.items()},.01,.5,cuts=cuts); m=max(len(e[0]) for e in fr.values()); w.u16(m)
            for i in range(m):
                it={k:np.array(e[0][i],float) for k,e in fr.items() if len(e[0])>i}; v=next(iter(it.values()))
                if kd=='spark': sz=np.median([q[3] for q in it.values()]); it={k:[*U(q[:3]),*q[3:]] for k,q in it.items()}; eps=[max(.006,.35*sz)]*3+[.08*sz+1e-4,.05]; j=[max(.3,6*sz)]*3+[9,9]
                elif kd=='lines': sz=np.median([q[6] for q in it.values()]); it={k:[*U(q[:3]),*U(q[3:6]),*q[6:]] for k,q in it.items()}; eps=[max(.003,.3*sz)]*6+[.1*sz+1e-4,.05]; j=[max(.3,6*sz)]*6+[9,9]
                elif kd=='notes': sz=np.median([q[3] for q in it.values()]); it={k:[*U(q[:3]),*q[3:]] for k,q in it.items()}; eps=[.05*sz]*3+[.05*sz,.02,.02,.02,1.5,.04]; j=[max(.4,2*sz)]*3+[9,.3,.3,.3,90,9]
                else: eps=[2]*4+[.3,.03]; j=[60]*4+[9,9]
                w.pres(it,eps,j,cuts=cuts if kd!='l2' else ())
        elif kd=='shine': w.pres({k:[*U(e[0]),e[1],*e[2],e[3],e[4],float(e[5])] for k,e in fr.items()},[.01]*3+[.02,.01,.01,.01,.01,2,.1],[.4]*3+[.5,.4,.4,.4,1,100,.5],cuts=cuts)
        elif kd=='orb': w.pres({k:[*U(e[0]),*map(float,e[1:])] for k,e in fr.items()},[.004]*3+[.005,.1,.03,.02,.03,.1,.1,2],[.4]*3+[1,.5,2,1,2,.5,.5,100],True,cuts=cuts)
        elif kd=='fire': w.pres({k:[*U(e[0]),*U(e[1]),*e[2:]] for k,e in fr.items()},[.02]*3+[.01]*3+[.05,.02,.02,.01,.02],1.,True,cuts=cuts)
        elif kd=='blast': w.pres({k:[*U(e[0]),*e[1:]] for k,e in fr.items()},[.05]*3+[.05,.01,.01,.01],1.,True,cuts=cuts)
        else:
            w.s_(xn); XP={'beam':2,'cone':0,'shut':0,'grade':0,'doors':0,'year':0}.get(xn,1); g={}
            for k,e in fr.items(): v=list(e[1]); 
            for k,e in fr.items():
                v=list(e[1])
                for q in range(XP): v[q*3:q*3+3]=U(v[q*3:q*3+3])
                g[k]=v
            w.pres(g,.01,2.,True,cuts=cuts)
    WHO={'S':1,'F':2,'N':3,'M':4,'B':5,'O':6}; w.u16(len(D['sub']))
    for a,b,x in D['sub']: w.f(a); w.f(b); q=x[1]==':'; w.u8(WHO.get(x[0],0) if q else 0); t=(x[2:] if q else x).encode(); w.u16(len(t)); w.b+=t
    open(OUT+'/%s.bytes'%D['name'],'wb').write(w.b); print(D['name'],n,'cuts',len(cuts),len(w.b)//1024,'KB','fx groups',len(G),'meshes',sorted(used))
def tq(w,fr,cuts):
    v={}; pq=None
    for k in sorted(fr):
        p,q,s=trs(fr[k]); q=-q if pq is not None and q@pq<0 else q; pq=q; v[k]=[*p,*q,s]
    w.pres(v,[.002]*3+[.0012]*4+[.003],[.4]*3+[.25]*4+[.4],True,cuts=cuts)
if __name__=='__main__':
    from meshes import mesher
    for p in sorted(glob.glob('/tmp/gr/dl/*.pkl')):
        n=os.path.basename(p)[:-4]
        if only and n not in only: continue
        D=pickle.load(open(p,'rb')); conv(D,mesher(D))
