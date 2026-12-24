import numpy as np,subprocess,wave,sys; sys.path.insert(0,'/home/claude/dragonfly/unity/Tools/audio'); sys.argv=['x']
import music as MU, siren_song as SO; from scipy.signal import fftconvolve
SR=44100; D='/home/claude/dragonfly/unity/Assets/FlexNyx/Resources/'; A,E,CH=MU.LULL_A,MU.LULL_END,MU.CHORDS
def st(x): return np.stack([x,x],1).astype(np.float32)
_c={}
def load(p,r=1.):
    k=(p,r)
    if k not in _c: _c[k]=np.frombuffer(subprocess.run(['ffmpeg','-v','error','-i',D+p,'-f','f32le','-ac','2','-ar',str(int(SR/r)),'-'],capture_output=True).stdout,np.float32).reshape(-1,2)
    return _c[k]
class Mix:
    def __init__(s,T): s.T=T; s.N=int(T*SR); s.m=np.zeros((s.N,2),np.float32)
    def add(s,a,t,g=1.,fi=0,fo=0,ln=None):
        if a.ndim==1: a=st(a)
        if ln: a=a[:int(ln*SR)]
        a=a.copy()
        if t<0: a=a[int(-t*SR):]; t=0
        if fi: n=min(len(a),int(fi*SR)); a[:n]*=np.linspace(0,1,n)[:,None]
        if fo: n=min(len(a),int(fo*SR)); a[-n:]*=np.linspace(1,0,n)[:,None]
        i=int(t*SR); e=min(s.N,i+len(a)); 
        if e>i: s.m[i:e]+=a[:e-i]*g
    def fx(s,n,t,g=.5,r=1.,fi=0,fo=0): s.add(load('Sfx/%s.wav'%n,r),t,g,fi,fo)
    def mus(s,n,t,g=.6,ln=None,fi=.3,fo=1.,at=0): a=load('Music/%s.ogg'%n); a=np.concatenate([a]*3)[int(at*SR):]; s.add(a,t,g,fi,fo,ln or s.T-t)
    def noise(s,a,b,lo,hi,g,fi=.3,fo=.5,trem=0,rate=21): n=int((b-a)*SR); x=np.random.default_rng(int(a*97)+int(hi)).normal(0,1,n); f=np.fft.rfft(x); hz=np.fft.rfftfreq(n,1/SR); f*=(hz>lo)/(1+(hz/hi)**2); x=np.fft.irfft(f,n); x/=np.abs(x).max(); q=np.arange(n)/SR; s.add(x*(1+trem*np.sin(2*np.pi*rate*q)),a,g,fi,fo)
    def box(s,notes,t,beat=.5,g=.5,up=12,pads=0,far=False):
        L=sum(b for _,b in notes)*beat+2.5; x=np.zeros(int(L*SR)); k=0
        for m,b in notes: q=MU.musicbox(m+up,2.0); i=int(k*beat*SR); e=min(len(x),i+len(q)); x[i:e]+=q[:e-i]; k+=b
        w=fftconvolve(x,MU.IR)[:len(x)]; x=x*(.25 if far else .7)+w*(1.0 if far else .5); x=MU.lp(x,1500) if far else x; s.add(x,t,g)
        if pads: [s.add(MU.pad(CH[j%4],6*beat+.3,1.,.5),t+j*6*beat,pads) for j in range(int(np.ceil(k/6)))]
    def sing(s,notes,t,beat=.5,g=.5,up=0,open_=.4,wet=.6):
        x=SO.line([(m+up if m else 0,b,open_*(.6+.4*(i%2))) for i,(m,b) in enumerate(notes)],beat,sum(b for _,b in notes)*beat+.6); x/=np.abs(x).max()+1e-9; w=fftconvolve(x,MU.IR)[:len(x)+SR]; y=np.zeros(len(w)); y[:len(x)]=x*(1-wet*.6); y+=w/np.abs(w).max()*wet; s.add(y,t,g,.05,.2)
    def tone(s,f,t,d,g,dec=6,vib=0): q=np.arange(int(d*SR))/SR; s.add(np.sin(2*np.pi*f*q+vib*np.sin(2*np.pi*30*q))*np.exp(-q*dec),t,g,.004,.02)
    def beep(s,ps,t,g=.12): [s.tone(520*p,t+k*.14,.12,g,14,3) for k,p in enumerate(ps)]
    def heart(s,t,g=.6): [s.tone(56,t+o,.3,g*k,12) for o,k in((0,1),(.19,.7))]
    def sub(s,t,g=.7,f=70,d=1.5): q=np.arange(int(d*SR))/SR; s.add(np.sin(2*np.pi*(f*q-f*.2*q*q))*np.exp(-q*2.8),t,g)
    def crickets(s,a,b,g=.03): 
        r=np.random.default_rng(3); t=a
        while t<b: [s.tone(4300+r.uniform(-200,200),t+k*.045,.03,g*r.uniform(.4,1),30) for k in range(3)]; t+=r.uniform(.35,.9)
    def out(s,p,ends=.6,peak=.89):
        n=int(ends*SR); s.m[-n:]*=np.linspace(1,0,n)[:,None]; m=np.tanh(s.m/max(1e-6,np.percentile(np.abs(s.m),99.97))*1.05); m=m/np.abs(m).max()*peak; w=wave.open(p,'wb'); w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR); w.writeframes((m*32767).astype(np.int16).tobytes()); w.close(); k=int(2*SR); print(p.split('/')[-1],[round(float(20*np.log10(np.sqrt((m[i:i+k]**2).mean())+1e-6))) for i in range(0,len(m)-k//2,k)])
