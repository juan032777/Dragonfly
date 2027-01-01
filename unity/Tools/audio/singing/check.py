
import sys,subprocess,numpy as np,sherpa_onnx
from scipy.signal import butter,sosfilt
d='sherpa-onnx-whisper-small.en/small.en-'; rec=sherpa_onnx.OfflineRecognizer.from_whisper(encoder=d+'encoder.int8.onnx',decoder=d+'decoder.int8.onnx',tokens=d+'tokens.txt',num_threads=2)
def load(p,sr,ch): return np.frombuffer(subprocess.run(f'ffmpeg -v error -i {p} -f f32le -ac {ch} -ar {sr} -',shell=True,capture_output=True).stdout,np.float32)
for p in sys.argv[1:]:
    x=load(p,16000,1)
    for a,b in ((8,28),(26,46),(45,63),(62,76),(82,104)):
        s=rec.create_stream(); s.accept_waveform(16000,x[a*16000:b*16000]); rec.decode_stream(s); print(a,b,s.result.text.strip())
    y=load(p,44100,1); F=np.abs(np.fft.rfft(y))**2; f=np.fft.rfftfreq(len(y),1/44100); print([ (a,round(float(10*np.log10(F[(f>=a)&(f<b)].sum()/F.sum())),1)) for a,b in((20,80),(80,250),(250,800),(800,2500),(2500,6000),(6000,16000))])
