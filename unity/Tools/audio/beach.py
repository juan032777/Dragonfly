# Level 2's beach: a sunny tune (steel pan over a small guitar, shaker and hand drum), one wave running up the sand, and a gull.
# Usage: python3 beach.py <Resources>      writes Music/BeachDay.ogg (loops), Sfx/Surf.wav, Sfx/Gull.wav, Sfx/Snap.wav, Roll.wav (the big shell), Kong.wav (a bucket is hit)
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from crab_king import *
import wave, subprocess, tempfile
def pan(m, d, v=1.0):
    """A steel pan: a round tone whose upper notes come and go."""
    n = int((d + .5) * SR); t = np.arange(n) / SR; f = mf(m); x = np.sin(2 * np.pi * f * t) * np.exp(-t * 4.2) + .55 * np.sin(2 * np.pi * f * 2.003 * t + .4 * np.sin(2 * np.pi * 6 * t)) * np.exp(-t * 5.5) + .28 * np.sin(2 * np.pi * f * 3.01 * t) * np.exp(-t * 9) + .12 * np.sin(2 * np.pi * f * 4.98 * t) * np.exp(-t * 16)
    return x * np.minimum(1, t / .003) * np.clip((d + .5 - t) / .1, 0, 1) * v * .26
def shake(v): n = int(.06 * SR); t = np.arange(n) / SR; return bp(np.random.default_rng(3).standard_normal(n), 5000, 11000) * np.minimum(1, t / .012) * np.exp(-t * 55) * v * .22
def hand(v, f=190): n = int(.2 * SR); t = np.arange(n) / SR; return np.sin(2 * np.pi * (f * t + 14 * (1 - np.exp(-t * 40)) / 40 * 10)) * np.exp(-t * 22) * v * .5
E8 = 60 / 116 / 2; CH = {'D': (38, (62, 66, 69)), 'G': (43, (62, 67, 71)), 'A': (45, (61, 64, 69)), 'Bm': (47, (62, 66, 71)), 'Em': (40, (64, 67, 71))}
# (note, eighths), 0 = rest. Two strains of eight bars, 4/4
A1 = [(78, 1), (81, 1), (0, 1), (81, 1), (83, 1), (81, 1), (78, 2), (79, 1), (78, 1), (0, 1), (76, 1), (74, 2), (0, 2), (76, 1), (78, 1), (0, 1), (79, 1), (78, 1), (76, 1), (74, 2), (76, 3), (73, 1), (69, 2), (0, 2)]
A2 = [(78, 1), (81, 1), (0, 1), (81, 1), (83, 1), (81, 1), (86, 2), (83, 1), (81, 1), (0, 1), (79, 1), (78, 2), (0, 2), (79, 1), (78, 1), (0, 1), (76, 1), (78, 1), (76, 1), (73, 2), (74, 3), (69, 1), (74, 2), (0, 2)]
B1 = [(83, 3), (81, 1), (79, 2), (78, 2), (79, 1), (81, 1), (0, 1), (83, 1), (81, 4), (78, 3), (76, 1), (74, 2), (76, 2), (78, 1), (76, 1), (0, 1), (73, 1), (76, 4)]
B2 = [(83, 3), (81, 1), (79, 2), (83, 2), (86, 1), (83, 1), (0, 1), (81, 1), (81, 4), (79, 1), (78, 1), (0, 1), (76, 1), (78, 1), (79, 1), (76, 2), (74, 3), (69, 1), (74, 2), (0, 2)]
FORM = [(A1, 'D G D A'), (A2, 'D G A D'), (A1, 'D G D A'), (A2, 'D G A D'), (B1, 'G D Bm A'), (B2, 'G D Em D'), (B1, 'G D Bm A'), (B2, 'G A A D')]
def song(path):
    bar = 8 * E8; L = bar * 4 * len(FORM); x = np.zeros(int((L + 3) * SR)); t = 0
    for k, (mel, ch) in enumerate(FORM):
        assert sum(n for _, n in mel) == 32, (k, sum(n for _, n in mel)); q = t
        for m, n in mel:
            if m: put(x, pan(m, n * E8 * .95, .95 if k % 2 == 0 else 1.05), q); (k in (2, 3, 6, 7)) and put(x, pan(m - (3 if m % 12 in (2, 9) else 4), n * E8 * .9, .38), q)
            q += n * E8
        for b, c in enumerate(ch.split()):
            lo, tri = CH[c]; T = t + b * bar
            for e, d in ((0, 0), (3, 0), (4, 7), (6, 7 if b % 2 else 12)): put(x, pluck(lo + d, .45, .95), T + e * E8)
            for e, v in ((1, .7), (2, .45), (3, .7), (5, .7), (6, .45), (7, .75)): [put(x, pluck(m, .22, v * .5), T + e * E8 + i * .009) for i, m in enumerate(tri)]
            for e in range(8): put(x, shake(1.0 if e % 2 else .5), T + e * E8)
            for e, v, f in ((0, .8, 95), (3, .5, 190), (4, .6, 95), (6, .5, 210), (7, .35, 230)): put(x, hand(v, f), T + e * E8)
        t += 4 * bar
    n = int(L * SR); x[:len(x) - n] += x[n:]; x = x[:n]; x = np.tanh(x / np.abs(x).max() * 1.25); x *= .62 / np.abs(x).max(); save(x, path); print(round(L, 1), 's')
def save(x, path):
    w = path if path.endswith('.wav') else tempfile.mktemp('.wav'); f = wave.open(w, 'wb'); f.setnchannels(1); f.setsampwidth(2); f.setframerate(SR); f.writeframes((np.clip(x, -1, 1) * 32000).astype('<i2').tobytes()); f.close()
    if w != path: subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-i', w, '-c:a', 'libvorbis', '-q:a', '4', path], check=True)
def surf(path): n = int(3.2 * SR); t = np.arange(n) / SR; r = np.random.default_rng(5).standard_normal(n); e = np.where(t < 1.1, (t / 1.1) ** 2, np.exp(-(t - 1.1) * 1.7)); x = bp(r, 250, 1800) * e + .6 * bp(r[::-1], 2500, 8000) * np.where(t < 1.3, (t / 1.3) ** 3, np.exp(-(t - 1.3) * 1.3)); save(x / np.abs(x).max() * .5 * np.clip((3.2 - t) / .3, 0, 1), path)
def gull(path):
    x = np.zeros(int(1.1 * SR))
    for at, d, g in ((0, .34, 1), (.40, .24, .8), (.68, .22, .65)):
        n = int(d * SR); t = np.arange(n) / SR; u = t / d; f = 1050 + 750 * np.sin(np.pi * np.minimum(1, u * 1.25)) - 260 * u; ph = 2 * np.pi * np.cumsum(f) / SR; put(x, sum(np.sin(ph * h) / h ** 1.1 for h in (1, 2, 3, 4)) * np.minimum(1, t / .02) * np.clip((d - t) / .07, 0, 1) * (1 + .25 * np.sin(2 * np.pi * 34 * t)) * g, at)
    save(x / np.abs(x).max() * .5, path)
def snap(path): x = np.zeros(int(.35 * SR)); [put(x, bp(np.random.default_rng(i).standard_normal(int(.05 * SR)), 1500, 7000) * np.exp(-np.arange(int(.05 * SR)) / SR * 90), at) for i, at in enumerate((0, .13))]; save(x / np.abs(x).max() * .6, path)
def roll(path): n = int(.8 * SR); t = np.arange(n) / SR; x = bp(np.random.default_rng(8).standard_normal(n), 45, 260) * (1 + .5 * np.sin(2 * np.pi * 7.5 * t)) + .25 * bp(np.random.default_rng(9).standard_normal(n), 700, 2200); save(x / np.abs(x).max() * .6 * np.minimum(1, t / .15) * np.clip((.8 - t) / .25, 0, 1), path)
def kong(path): n = int(.7 * SR); t = np.arange(n) / SR; x = sum(g * np.sin(2 * np.pi * f * t) * np.exp(-t * d) for f, g, d in ((410, 1, 9), (655, .7, 11), (1010, .5, 14), (1480, .3, 20))) + .5 * bp(np.random.default_rng(4).standard_normal(n), 1500, 6000) * np.exp(-t * 70); save(x / np.abs(x).max() * .6 * np.minimum(1, t / .002), path)
if __name__ == '__main__': o = sys.argv[1]; song(o + '/Music/BeachDay.ogg'); surf(o + '/Sfx/Surf.wav'); gull(o + '/Sfx/Gull.wav'); snap(o + '/Sfx/Snap.wav'); roll(o + '/Sfx/Roll.wav'); kong(o + '/Sfx/Kong.wav')
