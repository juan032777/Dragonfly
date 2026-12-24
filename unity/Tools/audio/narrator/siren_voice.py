"""Turns a recording of any voice into the siren narrator (low, dark, female).
python3 siren_voice.py recording.m4a outfolder      needs: ffmpeg, praat-parselmouth, pyworld, scipy
Pitch AND mouth size (formants) are moved separately; pitch alone sounds like a chipmunk. Timing and acting stay the speaker's own."""
import sys,subprocess,os,numpy as np,parselmouth as pm,pyworld as pw
from parselmouth.praat import call; from scipy.signal import fftconvolve,butter,sosfilt
SR=44100
STYLES={'A_dark_and_warm':dict(f0=172,mouth=1.17,rng=1.10,breath=.10,under=.0,room=.10),
        'B_deeper':dict(f0=150,mouth=1.13,rng=1.05,breath=.14,under=.0,room=.12),
        'C_siren':dict(f0=165,mouth=1.17,rng=1.10,breath=.26,under=.16,room=.26)}
def load(p):
    r=subprocess.run(['ffmpeg','-v','error','-i',p,'-af','highpass=f=70,afftdn=nr=14:nf=-42,acompressor=threshold=-22dB:ratio=2.5:attack=8:release=160','-ac','1','-ar',str(SR),'-f','f32le','-'],capture_output=True,check=True); x=np.frombuffer(r.stdout,np.float32).astype(np.float64); return x/np.abs(x).max()*.7
def info(x):
    s=pm.Sound(x,SR); f=s.to_pitch_ac(time_step=.01,pitch_floor=60,pitch_ceiling=420).selected_array['frequency']; f=f[f>0]; fm=s.to_formant_burg(maximum_formant=5300); P=s.to_pitch(); g=[[fm.get_value_at_time(k,t) for k in(1,2,3)] for t in np.arange(.1,s.duration-.1,.02) if P.get_value_at_time(t)>0]; return float(np.median(f)),[int(v) for v in np.nanmedian(np.array(g),0)]
def style(x,o):
    med,_=info(x); lo,hi=max(50,med*.55),min(600,med*2.6)
    y=call(pm.Sound(x,SR),'Change gender',lo,hi,o['mouth'],o['f0'],o['rng'],1.0).values[0]
    # breath: the same words whispered, from the changed voice
    f,t=pw.harvest(y,SR,f0_floor=70,f0_ceil=500); sp=pw.cheaptrick(y,f,t,SR); ap=np.ones_like(sp); w=pw.synthesize(np.zeros_like(f),sp,ap,SR)[:len(y)]; w=np.pad(w,(0,len(y)-len(w))); w=sosfilt(butter(2,1400,'highpass',fs=SR,output='sos'),w); w*=np.sqrt((y**2).mean()/((w**2).mean()+1e-12)); y=y+w*o['breath']
    if o['under']:   # a second voice an octave under, very quiet: something else is speaking too
        u=call(pm.Sound(x,SR),'Change gender',lo,hi,1.0,o['f0']/2,.9,1.0).values[0]; u=np.pad(u,(int(.018*SR),0))[:len(y)]; u=np.pad(u,(0,len(y)-len(u))); y=y+u*o['under']
    y=sosfilt(butter(2,95,'highpass',fs=SR,output='sos'),y); body=sosfilt(butter(1,[170,420],'bandpass',fs=SR,output='sos'),y); y=y+body*.25
    n=int(2.6*SR); q=np.arange(n)/SR; rn=np.random.default_rng(4); out=[]
    for ch in range(2):
        ir=rn.normal(0,1,n)*np.exp(-q*2.9)*np.minimum(1,q/.03); ir=sosfilt(butter(1,2600,'lowpass',fs=SR,output='sos'),ir); ir/=np.sqrt((ir**2).sum()); z=np.concatenate([y,np.zeros(n)]); out.append(z+fftconvolve(z,ir)[:len(z)]*o['room'])
    return np.stack(out,1)
if __name__=='__main__':
    x=load(sys.argv[1]); d=sys.argv[2]; os.makedirs(d,exist_ok=True); print('recording: pitch %.0f Hz, formants %s'%info(x))
    for n,o in STYLES.items():
        y=style(x,o); y=y/np.abs(y).max()*.9; p=os.path.join(d,'narrator_%s.m4a'%n); subprocess.run(['ffmpeg','-y','-v','error','-f','f32le','-ac','2','-ar',str(SR),'-i','-','-af','loudnorm=I=-17:TP=-1.5','-ar',str(SR),'-c:a','aac','-b:a','192k',p],input=y.astype(np.float32).tobytes(),check=True); print(n,'pitch %.0f Hz, formants %s'%info(y[:len(x)].mean(1)),'%.1f s'%(len(y)/SR))
