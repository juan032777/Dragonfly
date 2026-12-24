# The sound of the 4E Labs opening: each element adds a note of the HTML game's rising chord (moved to D, the key of the lullaby), then the deep hit.
import sys; sys.path.insert(0,'/home/claude/dragonfly/unity/Tools/audio'); from music import *
import subprocess
L=7.0; N=int(L*SR); M=np.zeros((N,2)); WET=np.zeros((N,2)); r=np.random.default_rng(11)
def put(x,t,v=1.0,pan=0.0,wet=.3):
    i=int(t*SR); n=min(len(x),N-i); 
    if n<=0: return
    s=np.stack([x[:n]*np.cos((pan+1)*np.pi/4),x[:n]*np.sin((pan+1)*np.pi/4)],1)*v*1.2; M[i:i+n]+=s; WET[i:i+n]+=s*wet
def nz(d): return r.standard_normal(int(d*SR))
def env(d,a,p=2.0): t=t_(d); return np.minimum(1,t/a)**1.5*np.clip(1-(t-a)/(d-a),0,1)**p
def sweep(d,f0,f1,bw=.7):      # moving band of noise
    x=nz(d); out=np.zeros(len(x)); K=24; n=len(x)//K+1; h=np.hanning(2*n)
    for k in range(-1,K):
        a,b=max(0,k*n),min(len(x),(k+2)*n); f=f0*(f1/f0)**((k+1)/K)
        if b-a<200: continue
        y=bp(x[a:b],f*(1-bw/2),min(f*(1+bw/2),20000)); w=h[a-k*n:b-k*n]; out[a:b]+=y*w
    return out
# fire: strike, whoof, crackle
put(bp(nz(.09),2500,9000)*env(.09,.004),.12,.35,-.4,.5); put(sweep(1.1,160,900,1.0)*env(1.1,.45,1.4),.38,1.0,-.35,.25); put(lp(nz(.9),130)*env(.9,.3,1.5),.45,2.2,-.2,.1)
for _ in range(46): d=r.uniform(.004,.016); put(bp(nz(.03),1500,9000)*np.exp(-t_(.03)/d*1.2),r.uniform(.5,2.2)**1,r.uniform(.05,.32),r.uniform(-.8,0),.3)
# water: a rush and drops
put(sweep(1.05,500,3600,1.1)*env(1.05,.5,1.6),1.1,.62,.35,.35); put(sweep(.8,300,900,.8)*env(.8,.35,1.6),1.2,.5,.3,.3)
for _ in range(20): f=r.uniform(650,2100); t=t_(.09); put(np.sin(2*np.pi*(f*t+f*3.2*t*t))*np.exp(-t*42),r.uniform(1.3,2.25),r.uniform(.03,.12),r.uniform(0,.9),.6)
# leaf: rustle, then three stones
for k in range(16): d=r.uniform(.05,.12); put(bp(nz(d),3200,11000)*env(d,d*.4,1.5),1.75+k*.042+r.uniform(0,.03),r.uniform(.06,.17),.5,.3)
for t0,v,p in((2.32,.9,.35),(2.46,1.0,.5),(2.60,.8,.7)): t=t_(.4); f=62+85*np.exp(-t*34); put(np.sin(2*np.pi*np.cumsum(f)/SR)*np.exp(-t*13)*.75,t0,v,p*.4,.2); put(bp(nz(.12),350,2600)*np.exp(-t_(.12)*46),t0,.42*v,p,.35)
# wind
put(sweep(1.15,350,1900,.35)*env(1.15,.65,1.5),2.42,1.0,-.45,.5); put(sweep(1.0,900,3800,.25)*env(1.0,.6,1.5),2.5,.45,-.1,.6)
# the rising chord: D, F sharp, A, then the octave with the hit
def tone(m,d,v,a=.25):
    t=t_(d); x=np.zeros(len(t))
    for det in(-.07,0,.08): f=mf(m)*2**(det/12)*(1-.5*np.exp(-t*11)*.5); ph=2*np.pi*np.cumsum(f)/SR; x+=np.sin(ph)+.33*np.sin(2*ph)+.14*np.sin(3*ph)+.06*np.sin(4*ph)
    return x*np.minimum(1,t/a)*np.clip((d-t)/1.1,0,1)*v*.08
for m,t0,p in((50,.45,-.4),(54,1.2,.3),(57,1.8,.4),(62,2.5,-.3)): put(tone(m,3.62-t0+.2,1.0),t0,1.0,p,.5); put(musicbox(m+24,1.4,.55),t0+.12,.7,p,.8)
# breath in before the hit
x=nz(.62); t=t_(.62); put(bp(x,900,9000)*(t/.62)**3.2,3.12,.75,0,.3); t=t_(.6); put(np.sin(2*np.pi*(180*t+420*t*t))*(t/.6)**3*.16,3.13,1,0,.4)
# the hit
H=3.75; t=t_(1.9); f=46+120*np.exp(-t*22); put(np.tanh(1.7*np.sin(2*np.pi*np.cumsum(f)/SR)*np.exp(-t*2.3)),H,.95,0,.08); put(lp(nz(.5),900)*np.exp(-t_(.5)*11),H,.75,0,.4); put(bp(nz(.25),2500,12000)*np.exp(-t_(.25)*26),H,.30,0,.6)
t=t_(2.6)
for f,v,k in((587.3,.10,1.9),(1174.7,.07,2.4),(1763,.05,3),(2489,.04,3.6),(3322,.03,4.2)): put(np.sin(2*np.pi*f*t)*np.exp(-t*k)*np.minimum(1,t/.002),H,v*1.6,0,.9)      # metal
for m,p in((38,0),(50,-.3),(57,.3),(62,-.5),(66,.5),(69,-.2),(74,.2)): put(tone(m,3.1,1.0,.03),H,1.25,p,.6)
put(pad([50,57,62,66,69],3.1,1.4,.05),H,1.1,0,.5)
for n in range(4): put(bp(nz(.16),1800,8000)*env(.16,.05,2),H+.22+n*.075,.20,-.4+n*.27,.5); put(bell(74+(0,4,7,12)[n],.7,.55),H+.34+n*.075,.8,-.4+n*.27,.8)
for n in range(12): put(bell(86+(0,2,4,7,9,12)[n%6]+12*(n>8),.6,.16),4.66+n*.05,.8,-.8+n*.14,.9)      # the light over the letters
# Nyx: wings and a happy chirp
d=1.25; t=t_(d); p=np.linspace(-1,1,len(t)); x=lp(((t*(88+26*t))%1*2-1),2600)*(0.55+.45*np.sin(2*np.pi*31*t))*np.sin(np.pi*np.clip(t/d,0,1))**1.4
i=int(4.95*SR); n=min(len(x),N-i); s=np.stack([x[:n]*np.cos((p[:n]+1)*np.pi/4),x[:n]*np.sin((p[:n]+1)*np.pi/4)],1)*.17; M[i:i+n]+=s; WET[i:i+n]+=s*.3
for t0,f0,f1,dd in((5.42,1500,2300,.11),(5.56,1900,3000,.15)): t=t_(dd); put(np.sin(2*np.pi*(f0*t+(f1-f0)*t*t/(2*dd)))*np.sin(np.pi*t/dd)**1.2,t0,.15,.5,.8)
for n in range(9): put(musicbox(74+(0,4,7,12,16,19,24,28,31)[n],1.0,.30),5.35+n*.075,.8,-.2+n*.12,.9)
W_=np.stack([fftconvolve(WET[:,c],IR)[:N] for c in(0,1)],1); X=M+W_*1.6; X=np.stack([sosfilt(butter(2,28,'high',fs=SR,output='sos'),X[:,c]) for c in(0,1)],1)
t=np.arange(N)/SR; X*=np.clip((L-.02-t)/.75,0,1)[:,None]**1.2; X/=np.percentile(np.abs(X),99.93); X=np.tanh(X*1.02)*.84
for a in np.arange(0,7,.5): q=X[int(a*SR):int((a+.5)*SR)]; print(a,round(float(np.sqrt((q**2).mean())),3),round(float(np.abs(q).max()),2),end=' | ')
import wave; w=wave.open('sting.wav','wb'); w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR); w.writeframes((X*32767).astype('<i2').tobytes()); w.close()
