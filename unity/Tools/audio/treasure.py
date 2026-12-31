# The game's own little tune for finding treasure (P, Dec 31): three quick steps up, a small turn, a bright last note that rings. About 2 seconds.
# Usage: python3 treasure.py <out folder>   (writes Treasure.wav, mono, 44.1 kHz)
import sys, os, wave
import numpy as np
SR = 44100; b = np.zeros(int(SR * 2.3), np.float64); rng = np.random.default_rng(7)
def note(m): return 440.0 * 2 ** ((m - 69) / 12)
def put(t, x): i = int(t * SR); n = min(len(x), len(b) - i); b[i:i + n] += x[:n]
def bell(t, m, long, vol):      # a glockenspiel bar: the note, and two quiet high ones that die sooner
    n = int(long * SR); s = np.arange(n) / SR; f = note(m)
    x = np.sin(2 * np.pi * f * s) * np.exp(-s * 3.2 / long) + 0.34 * np.sin(2 * np.pi * f * 2.756 * s) * np.exp(-s * 11 / long) + 0.14 * np.sin(2 * np.pi * f * 5.4 * s) * np.exp(-s * 24 / long)
    x[:60] *= np.linspace(0, 1, 60); put(t, vol * x)
def pluck(t, m, long, vol):     # a warm string underneath
    n = int(long * SR); s = np.arange(n) / SR; f = note(m); x = sum(np.sin(2 * np.pi * f * k * s) * np.exp(-s * (2.4 + 1.5 * k) / long) / k for k in (1, 2, 3, 4)); x[:90] *= np.linspace(0, 1, 90); put(t, vol * x)
E = 0.098
for i, m in enumerate([76, 80, 83]): bell(i * E, m, 0.45, 0.30)                      # E  G# B
bell(3 * E, 85, 0.40, 0.32); bell(4.5 * E, 83, 0.35, 0.26); bell(6 * E, 88, 1.55, 0.44); bell(6 * E, 80, 1.3, 0.16)      # C# B  E (and a G# under it)
for t, ms in ((0, (52, 64)), (3 * E, (57, 61)), (6 * E, (52, 59, 64, 68))):
    for k, m in enumerate(ms): pluck(t + 0.012 * k, m, 1.1 if t > 0.5 else 0.5, 0.13)
for i in range(16): bell(6 * E + 0.09 + i * 0.052 + rng.uniform(0, 0.012), int(rng.choice([95, 97, 100, 102, 104, 107])), 0.28, 0.055 * (1 - i / 18))    # glitter
d = int(0.083 * SR)
for _ in range(1): b[d:] += 0.20 * b[:-d]; b[2 * d + 700:] += 0.10 * b[:-(2 * d + 700)]
b *= 0.86 / np.abs(b).max(); b[-3000:] *= np.linspace(1, 0, 3000)
out = os.path.join(sys.argv[1], 'Treasure.wav')
with wave.open(out, 'wb') as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes((b * 32767).astype(np.int16).tobytes())
print(out, round(len(b) / SR, 2), 's')
