import sys; from singer import *; from words import *; import wave, parselmouth as pm, sherpa_onnx
from scipy.signal import resample_poly
d='sherpa-onnx-whisper-small.en/small.en-'; rec=sherpa_onnx.OfflineRecognizer.from_whisper(encoder=d+'encoder.int8.onnx',decoder=d+'decoder.int8.onnx',tokens=d+'tokens.txt',num_threads=4)
def hear(x): s=rec.create_stream(); y=resample_poly(x,2,3).astype(np.float32); s.accept_waveform(16000,y/max(abs(y).max(),1e-6)*.8); rec.decode_stream(s); return s.result.text.strip()
