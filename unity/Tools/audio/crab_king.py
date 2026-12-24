# The crab king's music: eight fiddle notes (Fid0..Fid7: G A B D E F# G A), his bouncy reel, and the slow version you hear in his cave.
# Usage: python3 crab_king.py <Resources>      The tunes he teaches are in RealmCrab.cs and use the same eight notes.
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from music import *
SCALE = [67, 69, 71, 74, 76, 78, 79, 81]
def fiddle(m, d, v=1.0, slide=0.0):
    """A bowed string: a saw shaped by a wooden body, vibrato that comes in late, and a little bow noise at the start."""
    n = int((d + .16) * SR); t = np.arange(n) / SR; f = mf(m) * (1 + .0065 * np.sin(2 * np.pi * 5.7 * t) * np.clip((t - .12) / .25, 0, 1)) * 2 ** (-slide * np.exp(-t * 26) / 12); ph = 2 * np.pi * np.cumsum(f) / SR; x = np.zeros(n)
    for h in range(1, 26):
        fh = mf(m) * h
        if fh > 11000: break
        g = .25 + 1.0 * np.exp(-((fh - 520) / 260) ** 2) + .9 * np.exp(-((fh - 1150) / 420) ** 2) + .75 * np.exp(-((fh - 2700) / 900) ** 2); x += np.sin(ph * h + h * .7) * g / h ** .9
    r = np.random.default_rng(int(m)); x += .10 * bp(r.standard_normal(n), 1800, 6000) * (np.exp(-t * 14) + .12); e = np.minimum(1, t / .028) * np.clip((d + .15 - t) / .13, 0, 1) * (.72 + .28 * np.exp(-t * 5)); return x * e * v * .22
def pluck(m, d, v=1.0): n = int(d * SR); t = np.arange(n) / SR; return sum(np.sin(2 * np.pi * mf(m) * h * t) * np.exp(-t * (3.2 + 1.8 * h)) / h for h in range(1, 6)) * np.minimum(1, t / .004) * v * .4
def squeeze(ms, d, v=1.0):
    """A small concertina."""
    n = int((d + .05) * SR); t = np.arange(n) / SR; x = sum(np.sin(2 * np.pi * mf(m) * h * q * t + h) / h for m in ms for h in (1, 2, 3, 5) for q in (.9985, 1.0015)); return x * np.minimum(1, t / .02) * np.clip((d + .04 - t) / .05, 0, 1) * v * .05
def tick(v=1.0): n = int(.07 * SR); return bp(np.random.default_rng(7).standard_normal(n), 3200, 9000) * np.exp(-np.arange(n) / SR * 70) * v * .3
def knock(v=1.0): n = int(.16 * SR); t = np.arange(n) / SR; return np.sin(2 * np.pi * (150 - 300 * t) * t) * np.exp(-t * 30) * v * .8
def put(x, s, at, g=1.0):
    i = int(at * SR); k = min(len(s), len(x) - i)
    if k > 0: x[i:i + k] += s[:k] * g
# 6/8: each number is a step of the scale above and its length in eighths. Two strains of eight bars.
A = [(3, 2), (2, 1), (0, 2), (2, 1), (3, 1), (4, 1), (3, 1), (2, 3), (4, 2), (3, 1), (4, 1), (5, 1), (6, 1), (5, 1), (4, 1), (3, 1), (3, 3), (3, 2), (2, 1), (0, 2), (2, 1), (3, 1), (4, 1), (3, 1), (2, 2), (1, 1), (0, 1), (1, 1), (2, 1), (3, 1), (2, 1), (1, 1), (0, 3), (0, 3)]
Bb = [(6, 2), (7, 1), (6, 1), (5, 1), (4, 1), (3, 2), (4, 1), (2, 3), (4, 1), (4, 1), (4, 1), (5, 2), (4, 1), (3, 3), (3, 3), (6, 2), (7, 1), (6, 1), (5, 1), (4, 1), (3, 1), (4, 1), (3, 1), (2, 3), (1, 1), (2, 1), (3, 1), (4, 1), (2, 1), (1, 1), (0, 3), (0, 3)]
CH = {'G': (43, (59, 62, 67)), 'C': (48, (60, 64, 67)), 'D': (50, (57, 62, 66)), 'E': (52, (59, 64, 67))}
CA, CB = 'G G C D G G D G'.split(), 'G G C D G E D G'.split()
def tune(strain, e, lead, v, x, at, up=0):
    t = at
    for s, n in strain: put(x, lead(SCALE[s] + up, n * e * .94, v), t); t += n * e
    return t
def reel(path):
    e = 60 / 108 / 3 * 1.0; bar = 6 * e; L = 32 * bar; x = np.zeros(int((L + 4) * SR)); t = 0
    for k, (st, ch) in enumerate(((A, CA), (A, CA), (Bb, CB), (Bb, CB))):
        tune(st, e, lambda m, d, v: fiddle(m, d, v, .5), 1.0, x, t)
        if k in (1, 3): tune([(max(0, s - 2), n) for s, n in st], e, lambda m, d, v: fiddle(m, d, v), .38, x, t)
        for b, c in enumerate(ch):
            lo, tri = CH[c]; T = t + b * bar
            put(x, pluck(lo, .8, .9), T); put(x, pluck(lo + 7, .7, .65), T + 3 * e); put(x, knock(.5), T); put(x, knock(.3), T + 3 * e)
            for q in (2, 5): put(x, squeeze(tri, e * .8, .9), T + q * e); put(x, tick(.8), T + q * e)
            [put(x, tick(.28), T + q * e) for q in (0, 1, 3, 4)]
        t += 8 * bar
    out(x, L, path, .35, 1.25); return L
def cave(path):
    e = .36; bar = 6 * e; L = 16 * bar; x = np.zeros(int((L + 6) * SR)); t = 0
    for st, ch in ((A, CA), (Bb, CB)):
        tune(st, e, lambda m, d, v: musicbox(m + 12, 1.8, v), .34, x, t)
        for b, c in enumerate(ch): lo, tri = CH[c]; T = t + b * bar; put(x, pad(tri, bar + .8, .55), T); [put(x, pluck(m, 1.6, .30), T + q * e) for q, m in ((0, lo + 12), (2, tri[0]), (3, tri[1]), (5, tri[2]))]
        t += 8 * bar
    r = np.random.default_rng(12)
    for k in range(22): put(x, (lambda f: (lambda q: np.sin(2 * np.pi * (f + 900 * q) * q) * np.exp(-q * 34))(np.arange(int(.2 * SR)) / SR))(r.uniform(900, 1700)), r.uniform(0, L), .10)      # drops falling into the pools
    out(x, L, path, .9, 1.0); return L
def out(x, L, path, wet, drive):
    y = x + fftconvolve(x, IR)[:len(x)] * wet; n = int(L * SR); loop = y[:n].copy(); rest_ = y[n:]; loop[:len(rest_)] += rest_; loop = np.tanh(loop / np.abs(loop).max() * drive) * (.8 if drive <= 1 else .52); write_ogg(loop, path)
if __name__ == '__main__':
    import scipy.io.wavfile as W; res = sys.argv[1]
    for i, m in enumerate(SCALE): s = fiddle(m, .46, 1.0, .4); s = np.concatenate([s, np.zeros(int(.5 * SR))]); s = s + fftconvolve(s, IR)[:len(s)] * .35; s = lp(s, 9000); W.write(f'{res}/Sfx/Fid{i}.wav', SR, (s / np.abs(s).max() * .72 * 32767).astype(np.int16))
    print('reel', round(reel(res + '/Music/CrabReel.ogg'), 1), 's, cave', round(cave(res + '/Music/CrabCave.ogg'), 1), 's')
