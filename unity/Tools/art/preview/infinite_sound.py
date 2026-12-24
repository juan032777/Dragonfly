import numpy as np,subprocess,wave
SR=44100; D='/home/claude/dragonfly/unity/Assets/FlexNyx/Resources/'; T=16.42; N=int(T*SR); mix=np.zeros((N,2),np.float32)
def load(p,r=1.0): 
    a=np.frombuffer(subprocess.run(['ffmpeg','-v','error','-i',D+p,'-f','f32le','-ac','2','-ar',str(int(SR/r)),'-'],capture_output=True).stdout,np.float32).reshape(-1,2); return a.copy()
def add(a,t,g=1.,fi=0,fo=0,ln=None):
    if ln: a=a[:int(ln*SR)]
    a=a.copy(); 
    if fi: n=min(len(a),int(fi*SR)); a[:n]*=np.linspace(0,1,n)[:,None]
    if fo: n=min(len(a),int(fo*SR)); a[-n:]*=np.linspace(1,0,n)[:,None]
    i=int(t*SR); e=min(N,i+len(a)); mix[i:e]+=a[:e-i]*g
S=lambda n,r=1.:load('Sfx/%s.wav'%n,r); r=np.random.default_rng(3); tt=np.arange(N)/SR
wind=np.concatenate([load('Music/Rain.ogg')]*2); add(wind,0,.35,.4,.5,2.05); add(S('Wind'),.1,.5); add(S('Wind',.8),1.0,.5)
for k in range(5): add(S('Flap'),.1+k*.34,.25)
for k in range(5): add(S('Spark'),.5+k*.3,.10+.05*k)
add(S('Zap'),2.0,.8); add(S('Chime'),2.02,.5); add(S('Thunder',.7),2.05,.35,0,1.2)
# too much: a hum that climbs, and crackles that come faster
u=np.clip((tt-2.6)/2.6,0,1); env=np.where((tt>2.6)&(tt<5.35),u**1.5,0)*np.clip((5.35-tt)/.15,0,1); ph=2*np.pi*np.cumsum(55+130*u**1.6)/SR; hum=(np.sin(ph)+.5*np.sin(2.01*ph)+.35*np.sign(np.sin(3*ph))*.5)*env*.16; mix+=hum[:,None].astype(np.float32)
t=2.5
while t<5.2: add(S('Spark' if r.random()<.7 else 'Zap',r.uniform(.8,1.3)),t,r.uniform(.15,.42)*(.5+.5*(t-2.5)/2.7)); t+=r.uniform(.05,.26)*(1.4-(t-2.5)/2.7)
# frozen: the sound is sucked away
c=S('Chime',.8)[::-1]; add(c,5.25,.35); add(S('Armor',.7),6.35,.8); add(S('Crack',.6),6.36,.5)
add(wind,6.3,.30,.5,.6,3.6); add(S('Wind',.6),6.5,.6); add(S('Wind',.55),7.7,.45)
for t,g in((7.0,.5),(7.9,.55),(8.75,.65),(9.35,.8),(9.75,.9)):      # a heartbeat
    for o,k in((0,1),(.17,.7)): m=int(.28*SR); q=np.arange(m)/SR; b=np.sin(2*np.pi*(62*q-60*q*q))*np.exp(-q*13); add(np.stack([b,b],1).astype(np.float32),t+o,g*k*.75)
lul=load('Music/BoltsLullaby.ogg'); add(lul,7.35,.75,.3,.4,2.6)      # the Lullaby, very far away
for t,g in((7.97,.35),(8.57,.5),(9.07,.6),(9.37,.7),(9.5,.6),(9.62,.75),(9.74,.8),(9.85,.9)): add(S('Crack',r.uniform(.85,1.2)),t,g)
add(S('Ting'),9.63,.5)
B=10.0; add(S('Boom',.8),B,1.0); add(S('Thunder'),B,.9); add(S('Shatter'),B+.03,.8); add(S('InfiniteOn'),B+.05,.8); q=np.arange(int(1.6*SR))/SR; sub=np.sin(2*np.pi*(70*q-14*q*q))*np.exp(-q*2.6); add(np.stack([sub,sub],1).astype(np.float32),B,.8)
add(load('Music/Infinite.ogg'),B+.38,.85,.1,.6,T-B-.4); add(S('BirdCry',1.35),B+.55,.35); add(S('Whoosh',.55),B+.08,.7); add(S('Wind',.5),B+.15,.5)      # the clouds are thrown open
add(S('Whoosh'),13.3,.9); add(S('Whoosh',1.3),13.62,.8); add(S('Boom',1.2),13.68,.5)
for k in range(9): add(S('Ting',1.2+.08*(k%5)),B+.45+k*.17,.16)      # twinkle: the stars coming home
for k in range(5): add(S('Flap',1.1),14.2+k*.385,.22)
pk=np.abs(mix).max(); mix=np.tanh(mix*1.15/max(1,pk*.62))*.93; w=wave.open('inf.wav','wb'); w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR); w.writeframes((mix*32767).astype(np.int16).tobytes()); w.close()
for a,b in((0,2),(2.6,5.2),(6.4,7.8),(7.8,9.9),(10,10.6),(11,13),(14,16)): print(a,b,round(20*np.log10(np.sqrt((mix[int(a*SR):int(b*SR)]**2).mean())+1e-9),1),'dB')
