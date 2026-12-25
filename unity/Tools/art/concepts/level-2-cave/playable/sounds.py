# The cave's sounds: the game's own where there is one, the rest made here. Writes snd/*.wav then .m4a
import numpy as np, os, subprocess, glob
from scipy.signal import butter, sosfilt
SR=32000; R=np.random.default_rng(4); os.makedirs('snd',exist_ok=True)
SF='/home/claude/dragonfly/unity/Assets/FlexNyx/Resources/Sfx/'
def T(d): return np.arange(int(d*SR))/SR
def bp(x,a,b): return sosfilt(butter(2,[a,b],'band',fs=SR,output='sos'),x)
def lp(x,a): return sosfilt(butter(2,a,fs=SR,output='sos'),x)
def sw(f): return np.sin(2*np.pi*np.cumsum(f)/SR)
def saw(f,n=12): p=2*np.pi*np.cumsum(f)/SR; return sum(np.sin(k*p)/k for k in range(1,n))
def en(n,a,d): t=np.arange(n)/SR; return np.minimum(1,t/a)*np.exp(-np.maximum(0,t-a)/d)
def save(n,x,pk=.8,br='56k',loop=False):
    if x.ndim==1: x=x[:,None]
    x=x/np.abs(x).max()*pk; 
    if not loop: k=min(len(x),int(.01*SR)); x[-k:]*=np.linspace(1,0,k)[:,None]
    import soundfile as sf; sf.write(f'snd/{n}.wav',x,SR,subtype='PCM_16'); subprocess.run(['ffmpeg','-v','error','-y','-i',f'snd/{n}.wav','-c:a','libmp3lame','-b:a',br,f'snd/{n}.mp3'],check=True)
def room(x,wet=.3,d=1.6):
    n=int(d*SR); ir=lp(R.normal(size=n),2600)*np.exp(-np.arange(n)/SR/(d/5)); ir/=np.sqrt((ir**2).sum()); from scipy.signal import fftconvolve; w=fftconvolve(x,ir)[:len(x)+n//2]; y=np.zeros(len(w)); y[:len(x)]=x; return y+wet*w
def fx():
    t=T(.55); f=196*(1+.05*np.exp(-t*30)); x=saw(f,16)+.6*saw(f*1.5,12); save('honk',room(bp(np.tanh(x*1.4),150,1500)*en(len(t),.03,.22),.25))
    t=T(1.1); f=1500+500*np.sin(t*9)+np.cumsum(R.normal(size=len(t)))*.6; x=np.tanh(2*(saw(f,6)+.5*saw(f*1.34,5)))+.4*bp(R.normal(size=len(t)),2000,7000); save('screech',room(x*en(len(t),.05,.35),.35))
    t=T(1.2); f=70+14*np.sin(t*5); x=np.tanh(3*saw(f,18))*(.6+.4*np.sin(2*np.pi*27*t)); save('growl',room(bp(x,90,900)*np.sin(np.pi*np.minimum(1,t/1.2))**.7,.25))
    t=T(.4); save('thud',lp(R.normal(size=len(t)),300)*en(len(t),.002,.06)*2+sw(95*np.exp(-t*7)+34)*en(len(t),.002,.12))
    t=T(.42); f=210+420*(1-np.exp(-t*14)); save('bounce',(sw(f)+.35*sw(f*2.01))*en(len(t),.005,.13))
    t=T(.8); x=bp(R.normal(size=len(t)),350,5200)*en(len(t),.012,.16); 
    for i in range(14): a=int(R.uniform(.05,.5)*SR); q=T(.07); fr=R.uniform(400,1300); x[a:a+len(q)]+=sw(fr+fr*5*q)*np.exp(-q*50)*.35
    save('splash',x)
    x=np.zeros(int(.2*SR)); 
    for i in range(16): a=int(R.uniform(0,.09)*SR); q=int(.022*SR); x[a:a+q]+=bp(R.normal(size=q),1500,7000)*np.exp(-np.arange(q)/q*5)*R.uniform(.3,1)
    save('gravel',x)
    t=T(.09); save('step',lp(R.normal(size=len(t)),900)*en(len(t),.002,.016))
    t=T(.12); save('tap',(sw(900+0*t)+.5*sw(2350+0*t))*en(len(t),.001,.022))
    x=np.zeros(int(.4*SR))
    for i in range(3): a=int(i*.075*SR); q=T(.05); x[a:a+len(q)]+=saw(5200-26000*q+900*i,3)*np.sin(np.pi*q/.05)
    save('bat',x,.5); q=T(.5); f=2100+500*np.sin(q*30); save('chirp',sw(f)*np.sin(np.pi*q/.5),.5)
    t=T(.2); f=300+900*t/.2*.6; save('jump',(sw(f)+.25*sw(2*f))*en(len(t),.006,.07),.7)
    for n,s in dict(boom='Boom',chime='Chime',clear='LevelClear',crack='Crack',flap='Flap',gameover='GameOver',hurt='Hurt',moth='Moth',mothgold='MothGold',pop='Pop',shatter='Shatter',shot='Shot',ting='Ting',whoosh='Whoosh',zap='Zap').items(): subprocess.run(['ffmpeg','-v','error','-y','-i',SF+s+'.wav','-ar','32000','-ac','1','-c:a','libmp3lame','-b:a','56k',f'snd/{n}.mp3'],check=True)
# ---------- music: original loops, D minor, written as notes ----------
LEN={}
N=lambda m:440*2**((m-69)/12)
class Song:
    def __init__(s,bpm,bars,bpb=4): s.b=60/bpm; s.n=int(round(bars*bpb*s.b*SR)); s.L=np.zeros(s.n); s.Rr=np.zeros(s.n); s.w=np.zeros(s.n)
    def add(s,x,beat,pan=0,g=1,wet=.2):
        i=int(beat*s.b*SR)%s.n; idx=(np.arange(len(x))+i)%s.n; np.add.at(s.L,idx,x*g*(1-pan)*.7); np.add.at(s.Rr,idx,x*g*(1+pan)*.7); np.add.at(s.w,idx,x*g*wet)
    def out(s,n,d=2.2):      # the echo wraps round, so the loop has no seam
        k=int(d*SR); o=[]
        for c in (s.L,s.Rr): ir=np.zeros(s.n); q=lp(R.normal(size=min(k,s.n)),3000)*np.exp(-np.arange(min(k,s.n))/SR/(d/5)); ir[:len(q)]=q/np.sqrt((q**2).sum()); o.append(c+np.fft.irfft(np.fft.rfft(s.w)*np.fft.rfft(ir),s.n))
        x=np.tanh(np.stack(o,1)/np.percentile(np.abs(o),99.6)*.8); LEN[n]=s.n/SR; x=np.vstack([x[-int(.1*SR):],x,x[:int(.3*SR)]]); save(n,x,.62,'80k',True)
def pluck(m,d=.9): t=T(d); f=N(m); return (np.sin(2*np.pi*f*t)+.45*np.sin(4*np.pi*f*t)*np.exp(-t*7)+.18*np.sin(2*np.pi*f*3.99*t)*np.exp(-t*16))*np.minimum(1,t/.003)*np.exp(-t*4.2/ max(.5,d))
def glass(m,d=1.6): t=T(d); f=N(m); return (np.sin(2*np.pi*f*t)+.3*np.sin(2*np.pi*f*2.76*t)*np.exp(-t*6))*np.minimum(1,t/.004)*np.exp(-t*3.2)
def bass(m,d=.4): t=T(d); x=saw(np.full(len(t),N(m)),8); return lp(x,520)*np.minimum(1,t/.006)*np.minimum(1,(d-t)/.04)*np.exp(-t*1.6)
def pad(m,d): t=T(d); return sum(np.sin(2*np.pi*N(m)*(1+e)*t+e*900)+.3*np.sin(4*np.pi*N(m)*(1+e)*t) for e in (-.003,0,.0035))/3*np.minimum(1,t/(d*.3))*np.minimum(1,(d-t)/(d*.3))
def lead(m,d): t=T(d); f=N(m)*(1+.006*np.sin(2*np.pi*5.4*t)*np.minimum(1,t/.25)); return lp(saw(f,7),2600)*np.minimum(1,t/.02)*np.minimum(1,(d-t)/.06)
def kick(): t=T(.25); return sw(48+110*np.exp(-t*34))*np.exp(-t*15)
def hat(d=.03): t=T(d*4); return bp(R.normal(size=len(t)),6000,14000)*np.exp(-t/d)
def snare(): t=T(.18); return bp(R.normal(size=len(t)),900,7000)*np.exp(-t*24)+.5*np.sin(2*np.pi*190*t)*np.exp(-t*26)
def wood(m=76): t=T(.09); return np.sin(2*np.pi*N(m)*t)*np.exp(-t*60)
CH=[(50,57,60,65),(46,53,58,62),(43,50,58,62),(45,52,57,61)]            # Dm Bb Gm A
def cave():
    s=Song(112,16); prog=[0,0,1,3,0,1,2,3]*2; mel=[(0,69,1),(1.5,72,.5),(2,74,1),(3,72,1),(4,69,1.5),(6,65,1),(7,67,1),(8,65,1),(9.5,69,.5),(10,70,1),(11,69,1),(12,64,2),(14.5,67,.5),(15,69,1),(16,74,1),(17.5,76,.5),(18,77,1.5),(20,74,1),(21,70,1),(22,72,1),(24,70,1),(25,67,1),(26,70,1),(27,69,1),(28,69,2.5)]
    for b,c in enumerate(prog):
        c=CH[c]; [s.add(pad(m+12,4*s.b*1.15),b*4,(-.4,.4,0,.2)[i],.06,.4) for i,m in enumerate(c)]
        for q,m in ((0,c[0]),(1.5,c[0]),(2,c[0]+7 if c[0]<48 else c[0]-5),(3,c[0]),(3.5,c[0]+3)): s.add(bass(m-12 if m>47 else m,.34),b*4+q,0,.34,.03)
        ar=[c[0]+12,c[1]+12,c[2]+12,c[3]+12]; [s.add(pluck(ar[(i*3)%4]+12*(i%5==4),.5),b*4+i*.5,(-.5,.5)[i%2],.10,.35) for i in range(8)]
        [s.add(hat(.022),b*4+i*.5,.25,.05 if i%2 else .02,.05) for i in range(8)]; [s.add(kick(),b*4+i,0,.42,.04) for i in (0,2,2.75)]; [s.add(wood(79),b*4+i,-.3,.08,.3) for i in (1,3,3.5)]
    for r in (0,32):
        for q,m,d in mel: s.add(pluck(m+(12 if r else 0),.9+d*.3),q+r,.05,.26,.4)
    for q,m in ((6,86),(14,81),(22,89),(30,85),(39,86),(46,93),(55,89),(62,88)): s.add(glass(m),q,.5*(-1)**int(q),.07,.7)
    s.out('m_cave')
def shh():
    s=Song(84,8); 
    for b,c in enumerate((0,0,1,3,0,2,1,3)):
        c=CH[c]; s.add(pad(c[0]-12,4*s.b*1.1),b*4,0,.22,.3); s.add(pad(c[2],4*s.b*1.1),b*4,.4,.06,.5); [s.add(lp(kick(),140),b*4+i,0,.55,.1) for i in (0,.35)]; s.add(wood(72),b*4+2,-.4,.07,.8)
        for q,m in ((1,c[3]+12),(2.5,c[3]+13 if b%2 else c[2]+12)): s.add(glass(m+12,2),b*4+q,.4*(-1)**b,.09,.8)
    s.out('m_shh',3)
def climb():
    s=Song(138,12)
    for b,c in enumerate((0,0,1,3,0,0,2,3,1,2,3,3)):
        c=CH[c]; [s.add(bass(c[0]-(12 if c[0]>47 else 0)+12*(i%4==3),.2),b*4+i*.5,0,.30,.02) for i in range(8)]; [s.add(pluck(c[(0,1,2,3,2,1,3,2)[i%8]]+12+(b//4),.32),b*4+i*.25,.4*(-1)**i,.09,.25) for i in range(16)]; [s.add(kick(),b*4+i,0,.5,.03) for i in range(4)]; [s.add(snare(),b*4+i,0,.16,.12) for i in (1,3)]; [s.add(hat(.02),b*4+i*.5+.25,.3,.06,.03) for i in range(8)]
        for q,m,d in ((0,c[3]+12,1.5),(1.5,c[2]+12,.5),(2,c[3]+14 if b%2 else c[3]+12,2)): s.add(lead(m,d*s.b),b*4+q,0,.10,.3)
    s.out('m_climb')
def boss():
    s=Song(126,16); rf=((0,38),(.5,38),(1,50),(1.5,38),(2,41),(2.5,38),(3,43),(3.5,44)); me=((0,74,.75),(.75,73,.25),(1,74,1),(2,69,1),(3,65,1),(4,67,.75),(4.75,68,.25),(5,69,2),(8,74,.75),(8.75,76,.25),(9,77,1),(10,74,1),(11,70,1),(12,69,1),(13,73,1),(14,76,1.6))
    for b in range(16):
        up=(0,0,-4,-5)[(b//2)%4]; [s.add(bass(m+up,.26),b*4+q,0,.36,.03) for q,m in rf]; [s.add(bass(m+up+12,.16),b*4+q,.3,.10,.1) for q,m in rf]
        [s.add(kick(),b*4+i,0,.55,.04) for i in (0,.75,2,2.5)]; [s.add(snare(),b*4+i,0,.20,.15) for i in (1,3)+((3.5,3.75) if b%4==3 else ())]; [s.add(hat(.02),b*4+i*.5,.3,.06,.03) for i in range(8)]
        if b%4==0: s.add(pad(38,8*s.b),b*4,0,.18,.4)
    for r in (0,16,32,48):
        for q,m,d in me: s.add(lead(m-(0 if r in(16,48) else 12),d*s.b*.95),q+r,-.1,.12,.3)
    s.out('m_boss',1.6)
def win():
    s=Song(120,8); mel=((0,69,.5),(.5,71,.5),(1,74,1),(2,78,1.5),(3.5,76,.5),(4,74,1),(5,71,1),(6,69,2),(8,67,.5),(8.5,69,.5),(9,71,1),(10,74,1.5),(11.5,73,.5),(12,74,3))
    for b,c in enumerate(((50,57,62,66),(47,54,59,62),(43,50,55,59),(45,52,57,61))*2):
        [s.add(pad(m+12,4*s.b*1.15),b*4,0,.05,.4) for m in c]; s.add(bass(c[0]-(12 if c[0]>47 else 0),.6),b*4,0,.32); s.add(bass(c[0]-(12 if c[0]>47 else 0),.6),b*4+2.5,0,.25); [s.add(pluck(c[(0,2,1,3)[i%4]]+12,.6),b*4+i*.5,.4*(-1)**i,.12,.4) for i in range(8)]; [s.add(kick(),b*4+i,0,.35) for i in (0,2)]
    for r in (0,16): [s.add(pluck(m+12,.9+d*.3),q+r,0,.22,.4) for q,m,d in mel]
    s.out('m_win')
fx(); cave(); shh(); climb(); boss(); win()
import json; json.dump(LEN,open('snd/len.json','w'))
