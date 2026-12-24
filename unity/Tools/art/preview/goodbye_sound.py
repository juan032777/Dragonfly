import numpy as np,subprocess,wave
SR=44100; D='/home/claude/dragonfly/unity/Assets/FlexNyx/Resources/'; T=32.02; N=int(T*SR); mix=np.zeros((N,2),np.float32)
def load(p,r=1.0): 
    a=np.frombuffer(subprocess.run(['ffmpeg','-v','error','-i',D+p,'-f','f32le','-ac','2','-ar',str(int(SR/r)),'-'],capture_output=True).stdout,np.float32).reshape(-1,2); return a.copy()
def add(a,t,g=1.,fi=0,fo=0,ln=None):
    if ln: a=a[:int(ln*SR)]
    a=a.copy(); 
    if fi: n=min(len(a),int(fi*SR)); a[:n]*=np.linspace(0,1,n)[:,None]
    if fo: n=min(len(a),int(fo*SR)); a[-n:]*=np.linspace(1,0,n)[:,None]
    i=int(t*SR); e=min(N,i+len(a)); mix[i:e]+=a[:e-i]*g
S=lambda n,r=1.:load('Sfx/%s.wav'%n,r); r=np.random.default_rng(3)
def st(x): return np.stack([x,x],1).astype(np.float32)
def loop(p,ln): a=load(p); return np.concatenate([a]*(1+int(ln*SR/len(a))))[:int(ln*SR)]
def noise(a,b,lo,hi,g,fi=.2,fo=.4,trem=0):
    n=int((b-a)*SR); x=np.random.default_rng(int(a*100)).normal(0,1,n); f=np.fft.rfft(x); hz=np.fft.rfftfreq(n,1/SR); f*=(hz>lo)/(1+(hz/hi)**2); x=np.fft.irfft(f,n); x/=np.abs(x).max(); q=np.arange(n)/SR; x*=1+trem*np.sin(2*np.pi*21*q); add(st(x),a,g,fi,fo)
ch=load('Music/HollowEscape.ogg'); add(ch,0,1.05,.15,1.6,13.6)
lul=load('Music/BoltsLullaby.ogg'); add(lul,13.35,.80,1.2,2.2,T-13.4)
for k in range(9): add(S('Alarm'),.2+k*1.45,.16 if k<9 else .08)
noise(0,20.2,40,170,.16,.3,.6)                       # the great ship's hum
for k in range(9): add(S('Armor',1.5),.12+k*.29,.12)                        # running
for k in range(12): add(S('Shot',.9+.05*(k%4)),-.2+k*.23 if k else 0,.20)
for k in range(7): add(S('Shot',1.0+.04*(k%3)),2.65+k*.25,.17)
add(S('Whoosh',1.2),3.55,.5); add(S('Armor',.9),4.17,.7); add(S('Whoosh',1.7),4.5,.4)
for t in(4.75,4.95,5.35,6.2): add(S('Shot'),t,.25); add(S('Spark'),t+.3,.35)
add(S('Ting',1.),5.08,.75); add(S('Pop'),5.1,.5)                             # his toast jumps: ding!
add(S('Reload',.8),6.27,.7); add(S('Armor',.6),6.57,.9); add(S('Boom',1.5),6.60,.45)     # the lever
noise(7.15,8.9,30,130,.45,.1,.3,.35); add(S('Armor',.45),7.15,.7); add(S('Boom',.8),8.75,.6); add(S('Wind',.8),7.6,.6)   # the great doors
add(S('Charge',1.3),9.05,.25); add(S('Shot',.7),9.55,.7); add(S('Zap',1.5),9.85,.6); add(S('Hurt'),9.88,.6); add(S('Armor',.8),11.85,.6); add(S('Shot'),11.3,.18); add(S('Shot'),12.4,.18); add(S('Armor',1.2),13.05,.4)
for t,p in((13.5,1.5),(13.66,1.9),(14.1,1.3),(15.1,1.7),(15.24,1.5),(15.38,1.7)): m=int(.10*SR); q=np.arange(m)/SR; add(st(np.sin(2*np.pi*520*p*q+3*np.sin(2*np.pi*30*q))*np.exp(-q*16)),t,.13)      # Bolt's little beeps
add(S('Ting',.92),15.98,.75); add(S('Pop',.9),16.0,.45)
add(S('Reload',.7),17.64,.8); add(S('Armor',.6),17.8,.6)
noise(17.85,20.6,45,420,.70,.5,.7,.15); add(S('Boom',.9),18.65,.9); add(S('Thunder',.7),18.72,.5); add(S('Whoosh',.6),18.95,1.0); add(S('Whoosh',.8),19.35,.9); add(S('Shot'),18.4,.15); add(S('Shot'),19.0,.15)
add(S('Shot',.9),20.5,.10); add(S('Shot',.9),21.0,.08); add(S('Pop'),20.9,.35); add(S('Ting',1.1),20.92,.30)
noise(22.6,24.95,30,110,.28,.4,.2,.3); add(S('Boom',.7),24.93,.55)          # the doors close
noise(20.4,31.9,60,260,.10,.8,.8)
for k in range(5): m=int(.13*SR); q=np.arange(m)/SR; add(st(np.sin(2*np.pi*780*q)*np.minimum(1,(.13-q)*30)),25.5+k*.95,.06)
for t,g in((27.9,.5),(28.7,.4)):
    for o,k in((0,1),(.2,.7)): m=int(.28*SR); q=np.arange(m)/SR; add(st(np.sin(2*np.pi*(60*q-60*q*q))*np.exp(-q*13)),t+o,g*k)
for t in(29.35,29.8,30.1): add(S('Spark',.7),t,.25)
m=int(1.7*SR); u=np.linspace(0,1,m); add(st(np.sin(2*np.pi*np.cumsum(420-250*u)/SR)*u*.5),30.2,.16,.4,.5); add(S('Wind',.7),30.2,.5)
pk=np.abs(mix).max(); mix=np.tanh(mix*1.15/max(1,pk*.62))*.93; w=wave.open('gm.wav','wb'); w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR); w.writeframes((mix*32767).astype(np.int16).tobytes()); w.close()
for a,b in((0,4),(4.4,7),(7,9),(9.8,11),(11,13),(13.4,17),(18,20),(20.5,25),(25.2,29),(29.2,31.5)): print(a,b,round(20*np.log10(np.sqrt((mix[int(a*SR):int(b*SR)]**2).mean())+1e-9),1),'dB')
