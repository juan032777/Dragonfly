import numpy as np, subprocess, re, parselmouth as pm, singer as S, words as W
from test_h import hear
from scipy.signal import resample_poly
U=60/W.BPM; L=np.load('lead.npy'); L=resample_poly(L,80,147)
mix=np.frombuffer(subprocess.run('ffmpeg -v error -i Stay-Wild-with-guide-voice.mp3 -f f32le -ac 1 -ar 24000 -',shell=True,capture_output=True).stdout,np.float32)
p=pm.Sound(L[:24000*116],24000).to_pitch_ac(time_step=.01,pitch_floor=65,pitch_ceiling=600); tot=ok=0
for n,t,s in W.SONG:
    for t0,b in W.breaths(t,s)[0]:
        e=t0+sum(x[4] for x in b); i,j=int((t0*U-.35)*24000),int((e*U+.25)*24000); tt=t0; bad=[]
        for c,v,a,m,d,w in b:
            g=np.array([p.get_value_at_time(tt*U+k) for k in np.arange(.06,max(.1,d*U*.6),.02)]); z=abs(1200*np.log2(g/S.mf(m-12))); tot+=1; q=np.mean(z<50); ok+=q>.6
            if q<=.6: bad.append(c+v+a)
            tt+=d
        print(n,t0,'| alone:',hear(L[i:j]),'| in the mix:',hear(mix[i:j]),'| off:',bad,flush=True)
print('on the note',ok,'of',tot); o=subprocess.run('ffmpeg -i Stay-Wild-with-guide-voice.mp3 -af ebur128=peak=true -f null -',shell=True,capture_output=True,text=True).stderr; print(re.findall(r'I:\s+(-[\d.]+)',o)[-1],re.findall(r'Peak:\s+(-?[\d.]+)',o)[-1],re.findall(r'Duration: ([\d:.]+)',o))
