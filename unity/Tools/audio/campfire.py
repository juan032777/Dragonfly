# The campfire after level 4 (claude/scene-campfire.md: "only the fire and crickets"): Campfire.wav, 12 s, loops without a seam.
# Usage: python3 campfire.py <out folder>   (mono, 44.1 kHz)
import sys, os, wave
import numpy as np
from scipy.signal import butter, sosfilt
SR = 44100; rng = np.random.default_rng(12); N = 12 * SR; b = np.zeros(N)
def put(x, t, v): i = int(t * SR); np.add.at(b, (i + np.arange(len(x))) % N, x * v)      # what runs over the end goes on at the start
def band(x, lo, hi): return sosfilt(butter(2, [lo, hi], 'band', fs=SR, output='sos'), x)
# the soft breath of the flames
w = band(rng.normal(0, 1, 2 * N), 120, 900)[N // 2:N // 2 + N + SR]; k = np.linspace(0, 1, SR); w[:SR] = w[:SR] * np.sqrt(k) + w[N:] * np.sqrt(1 - k); w = w[:N]; w /= np.abs(w).max()
u = np.arange(N) / N; b += 0.16 * w * (1 + 0.35 * np.sin(2 * np.pi * 7 * u) * np.sin(2 * np.pi * 3 * u + 1))
# crackles: many tiny ones, now and then a real snap
for i in range(95):
    n = int(rng.uniform(0.004, 0.02) * SR); x = band(rng.normal(0, 1, n + 400), rng.uniform(900, 2200), rng.uniform(3500, 8000))[400:] * np.exp(-np.arange(n) / (n * 0.22)); put(x, rng.uniform(0, 12), 0.10 + 0.25 * rng.random() ** 3)
for t in (1.7, 4.4, 5.1, 8.3, 10.6): n = int(0.05 * SR); s = np.arange(n) / SR; put((band(rng.normal(0, 1, n + 400), 500, 5000)[400:] + 0.6 * np.sin(2 * np.pi * 420 * s)) * np.exp(-s * 90), t, 0.42)
# two crickets, one nearer than the other
def chirp(f, pulses): n = int(0.021 * SR); s = np.arange(n) / SR; one = np.sin(2 * np.pi * f * s) * np.hanning(n); return np.concatenate([np.concatenate([one, np.zeros(int(0.012 * SR))]) for _ in range(pulses)])
for i in range(16): put(chirp(4300, 4), i * 0.75, 0.085)
for i in range(20): put(chirp(3750, 3), 0.31 + i * 0.6, 0.035) if i % 10 < 7 else None
b = b * 0.6 / np.abs(b).max(); p = os.path.join(sys.argv[1], 'Campfire.wav')
with wave.open(p, 'wb') as f: f.setnchannels(1); f.setsampwidth(2); f.setframerate(SR); f.writeframes((b * 32767).astype(np.int16).tobytes())
print(p, len(b) / SR, 's')
