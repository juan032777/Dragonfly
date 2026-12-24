import numpy as np,subprocess,wave
SR=44100; D='/home/claude/dragonfly/unity/Assets/FlexNyx/Resources/'; T=12.02; N=int(T*SR); mix=np.zeros((N,2),np.float32)
def load(p,r=1.0): 
    a=np.frombuffer(subprocess.run(['ffmpeg','-v','error','-i',D+p,'-f','f32le','-ac','2','-ar',str(int(SR/r)),'-'],capture_output=True).stdout,np.float32).reshape(-1,2); return a.copy()
def add(a,t,g=1.,fi=0,fo=0,ln=None):
    if ln: a=a[:int(ln*SR)]
    a=a.copy(); 
    if fi: n=min(len(a),int(fi*SR)); a[:n]*=np.linspace(0,1,n)[:,None]
    if fo: n=min(len(a),int(fo*SR)); a[-n:]*=np.linspace(1,0,n)[:,None]
    i=int(t*SR); e=min(N,i+len(a)); mix[i:e]+=a[:e-i]*g
S=lambda n,r=1.:load('Sfx/%s.wav'%n,r); r=np.random.default_rng(3); tt=np.arange(N)/SR
def st(x): return np.stack([x,x],1).astype(np.float32)
mu=load('Music/Infinite.ogg'); add(mu,0,.62,.3,.9,T); wind=np.concatenate([load('Music/Rain.ogg')]*2); add(wind,0,.12,.3,.5,T)
for k in range(4): add(S('Flap'),.1+k*.4,.35)
# breathing in: a rising hiss and hum
m=int(1.0*SR); u=np.linspace(0,1,m); hum=np.sin(2*np.pi*np.cumsum(70+330*u**2)/SR)*u**2*.35; add(st(hum),.5,1); w_=S('Whoosh',.7)[::-1]; add(w_,1.48-len(w_)/SR if len(w_)/SR<1.4 else .1,.6)
for k in range(9): add(S('Spark',1.0+.06*k),.6+k*.095,.14+.03*k)
# the beam: a deep roar with a crackle on top, as long as it burns
def roar(a,b,g):
    n=int((b-a)*SR); x=r.normal(0,1,n); f=np.fft.rfft(x); hz=np.fft.rfftfreq(n,1/SR); f*=1/(1+(hz/320)**2)*(hz>45)+.05*np.exp(-((hz-2400)/1500)**2); x=np.fft.irfft(f,n); x/=np.abs(x).max(); q=np.arange(n)/SR; x=x*(.8+.2*np.sin(2*np.pi*23*q))+.30*np.sin(2*np.pi*58*q+.6*np.sin(2*np.pi*6*q))+.10*np.sign(np.sin(2*np.pi*116*q)); e=np.clip(q/.04,0,1)*np.clip((b-a-q)/.18,0,1); add(st(x*e),a,g); t=a+.05
    while t<b-.1: add(S('Zap' if r.random()<.4 else 'Spark',r.uniform(.75,1.3)),t,r.uniform(.12,.26)); t+=r.uniform(.07,.20)
roar(1.5,4.55,.62); roar(4.75,7.9,.55); add(S('Boom',1.1),1.5,.7); add(S('Thunder',1.2),1.52,.55); add(S('BirdCry',1.3),1.5,.4)
def blow(t,g=1.): add(S('Boom',.95),t,.85*g); add(S('Shatter',.9),t+.02,.45*g); add(S('Thunder',1.3),t+.03,.3*g); q=np.arange(int(.9*SR))/SR; add(st(np.sin(2*np.pi*(80*q-30*q*q))*np.exp(-q*4.5)),t,.55*g)
for t,g in((3.85,.8),(4.12,.9),(5.45,.85),(6.35,.85),(7.65,1.0)): blow(t,g)
for k in range(17): add(S('Zap',1.7),4.85+k*.17,.07)
# boost
m=int(.55*SR); u=np.linspace(0,1,m); add(st(np.sin(2*np.pi*np.cumsum(60+200*u**2)/SR)*u**2*.4),8.3,1); add(S('Whoosh',1.),8.35,.4); add(S('Boom',1.25),8.85,.9); add(S('Whoosh',.8),8.85,1.0); add(S('Whoosh',.6),8.95,.8); add(S('Wind',1.2),9.0,.8); add(S('Wind',1.0),10.4,.7)
for t in(9.3,9.7,10.05,10.9,11.25): add(S('Whoosh',1.5),t,.35)
blow(10.35,1.15)
pk=np.abs(mix).max(); mix=np.tanh(mix*1.15/max(1,pk*.62))*.93; w=wave.open('bm.wav','wb'); w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR); w.writeframes((mix*32767).astype(np.int16).tobytes()); w.close()
for a,b in((0,1.4),(1.5,2.6),(2.6,3.8),(3.85,4.6),(4.8,7.6),(8.1,8.8),(8.85,9.6),(10.35,11),(11,11.9)): print(a,b,round(20*np.log10(np.sqrt((mix[int(a*SR):int(b*SR)]**2).mean())+1e-9),1),'dB')
