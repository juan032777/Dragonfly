import numpy as np, subprocess, sys; sys.path.insert(0,'/home/claude/dragonfly/unity/Tools/audio/narrator'); import siren_voice as V
from scipy.signal import resample_poly
for n,o in (('A',dict(f0=158,mouth=.98,rng=1.05,breath=.14,under=.10,room=.16)),('B',dict(f0=146,mouth=.97,rng=1.10,breath=.18,under=.14,room=.20))):
    x=resample_poly(np.load(f'/tmp/sing/n_{n}.npy'),147,80); y=V.style(x/abs(x).max()*.8,o); y=y/abs(y).max()*.9; p=f'/tmp/sing/Storyteller-{n}.wav'; subprocess.run(['ffmpeg','-y','-v','error','-f','f32le','-ac','2','-ar','44100','-i','-','-af','loudnorm=I=-18:TP=-1.5','-ar','44100',p],input=y.astype(np.float32).tobytes(),check=True); print(n,V.info(V.load(p)),len(y)/44100)
