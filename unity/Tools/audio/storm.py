# The storm in the Earth realm: a loop of rain, the thunderbird's cry, and his fight music (the lullaby in minor, big drums, horn and choir).
# Usage: python3 storm.py <Resources/Music> <Resources/Sfx>
import sys, os, wave
import numpy as np
from scipy.signal import butter, sosfilt
from music_fire import *
import sfx as X
FIGHT = [(None, CH_I, {'drums', 'blast', 'choir'}), (B_DARK, CH_B, {'drums', 'blast', 'horn', 'choir', 'highs'}), (A_DARK, CH_A, {'drums', 'blast', 'horn', 'highs'}), (None, CH_I, {'drums', 'blast', 'highs', 'horn'}), (B_DARK, CH_B, {'drums', 'blast', 'horn', 'choir', 'embers', 'highs'})]
def rain(L=16.0):
    """Soft wide hiss, a low murmur, and many small drops. The end runs into the beginning."""
    r = np.random.default_rng(4); n = int((L + 2) * SR); f = lambda lo, hi: sosfilt(butter(2, [lo, hi], 'band', fs=SR, output='sos'), r.standard_normal(n)); out = []
    for ch in range(2):
        x = f(900, 7000) * .30 + f(150, 700) * .34; t = np.arange(n) / SR; x *= 1 + .16 * np.sin(2 * np.pi * t / 8 + ch) + .10 * np.sin(2 * np.pi * t / 5.33)
        for _ in range(900): i = r.integers(0, n - 900); m = r.integers(200, 800); k = np.arange(m) / SR; x[i:i + m] += np.sin(2 * np.pi * r.uniform(1400, 4200) * k * (1 + 6 * k)) * np.exp(-k * r.uniform(120, 300)) * r.uniform(.05, .34)
        N = int(L * SR); fade = np.linspace(0, 1, n - N); y = x[:N].copy(); y[:n - N] = y[:n - N] * np.sqrt(fade) + x[N:] * np.sqrt(1 - fade); out.append(y)
    y = np.stack(out, 1); return y / np.abs(y).max() * .8
def cry(L=1.9):
    """An eagle's scream, made huge: a falling harsh whistle, one an octave lower, and air."""
    n = int(L * X.SR); t = np.arange(n) / X.SR; f = 1500 * np.exp(-t * .62) + 420 * np.exp(-((t - .10) / .09) ** 2) + 26 * np.sin(2 * np.pi * 27 * t); p = 2 * np.pi * np.cumsum(f) / X.SR
    e = np.minimum(1, t / .035) * np.exp(-np.maximum(0, t - .75) * 3.4); a = np.tanh(2.2 * np.sin(p + 1.1 * np.sin(p * .5))) * .30 + np.sin(p * .5) * .34 + np.tanh(1.6 * np.sin(p * .25)) * .22
    air = sosfilt(butter(2, [1200, 5200], 'band', fs=X.SR, output='sos'), np.random.default_rng(2).standard_normal(n)) * .22; x = (a + air) * e
    for d, g in ((.11, .34), (.23, .22), (.41, .13)): k = int(d * X.SR); x[k:] += x[:-k] * g
    return x / np.abs(x).max() * .9
if __name__ == '__main__':
    m, s = sys.argv[1:3]; write_stereo(fire_track(FIGHT, 0.255), os.path.join(m, 'Thunderbird.ogg'), -15.5); write_stereo(rain(), os.path.join(m, 'Rain.ogg'), -20.0)
    with wave.open(os.path.join(s, 'BirdCry.wav'), 'wb') as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(X.SR); w.writeframes((cry() * 32767).astype(np.int16).tobytes())
