# Level 4, Heru's memory (P, Dec 31: "Baby crying with the heartbeat sound"): one heartbeat (Heart.wav) and a baby crying (BabyCry.wav, three cries with breaths between).
# Usage: python3 memory.py <out folder>   (mono, 44.1 kHz)
import sys, os, wave
import numpy as np
from scipy.signal import lfilter
SR = 44100; rng = np.random.default_rng(3)
def save(name, b, top):
    b = b * top / np.abs(b).max(); n = 1500; b[-n:] *= np.linspace(1, 0, n); p = os.path.join(sys.argv[1], name + '.wav')
    with wave.open(p, 'wb') as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes((b * 32767).astype(np.int16).tobytes())
    print(p, round(len(b) / SR, 2), 's')
# lub-dub: two soft drum beats; a little 110 to 180 Hz in them so that a phone can play it too
def beat(f, long, v):
    s = np.arange(int(long * SR)) / SR; f_ = f * (1 + 0.9 * np.exp(-s * 38)); ph = 2 * np.pi * np.cumsum(f_) / SR; e = (1 - np.exp(-s * 420)) * np.exp(-s * 15)
    return v * e * (np.sin(ph) + 0.55 * np.sin(2 * ph) + 0.30 * np.sin(3 * ph))
h = np.zeros(int(0.75 * SR)); a = beat(54, 0.42, 1.0); h[:len(a)] += a; c = beat(68, 0.34, 0.72); i = int(0.235 * SR); h[i:i + len(c)] += c; save('Heart', np.tanh(h * 1.3), 0.95)
def res(x, f, bw): r = np.exp(-np.pi * bw / SR); return lfilter([1 - r], [1, -2 * r * np.cos(2 * np.pi * f / SR), r * r], x)
def cry(long, f0, v):
    n = int(long * SR); u = np.linspace(0, 1, n); s = np.arange(n) / SR
    f = f0 * (0.80 + 0.34 * np.sin(np.pi * np.clip(u * 1.25, 0, 1)) ** 0.8 - 0.10 * u) * (1 + 0.016 * np.sin(2 * np.pi * 6.2 * s) * np.clip(u * 3, 0, 1)) * (1 + 0.006 * np.interp(s, np.linspace(0, long, 40), rng.normal(0, 1, 40)))
    ph = np.cumsum(f) / SR; src = sum(np.sin(2 * np.pi * ph * k) / k ** 0.9 for k in range(1, 15)); src += 0.10 * rng.normal(0, 1, n)
    src *= 1 + 0.25 * np.sin(2 * np.pi * 27 * s) * np.clip((u - 0.45) * 3, 0, 1)
    op = np.clip(u * 7, 0, 1) * np.clip((1 - u) * 5, 0, 1); x = 1.0 * res(src, 1050, 170) + 0.8 * res(src, 1650, 220) + 0.35 * res(src, 3300, 380) + 0.10 * res(src, 480, 120) * (1 - op)
    return v * x * np.clip(u * 12, 0, 1) * np.clip((1 - u) * 6, 0, 1) ** 0.8
b = np.zeros(int(3.5 * SR))
for t, long, f, v in ((0.02, 1.02, 470, 1.0), (1.28, 0.80, 500, 0.9), (2.28, 1.10, 485, 1.0)): x = cry(long, f, v); i = int(t * SR); b[i:i + len(x)] += x
for t in (1.08, 2.10): n = int(0.16 * SR); i = int(t * SR); x = res(rng.normal(0, 1, n), 2100, 900) * np.hanning(n); b[i:i + n] += 0.35 * np.abs(b).max() * x / np.abs(x).max() * 0.5
d = int(0.071 * SR); b[d:] += 0.18 * b[:-d]; b[2 * d + 900:] += 0.10 * b[:-(2 * d + 900)]
save('BabyCry', b, 0.8)
