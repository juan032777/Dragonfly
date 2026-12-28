# The cave of level 2 (claude/level-2-final-plan.md, parts 5 to 9): a quiet, dark tune; the Song Moment's band at exactly 120 beats a minute (the player's tune goes on top in the game); the chase; and the cave's own sounds.
# Usage: python3 cave.py <Resources>    writes Music/CaveDark.ogg, CaveSong.ogg, CaveChase.ogg (all loop), Sfx/Bloom.wav (a mushroom sings: A3, the game changes the pitch), Screech.wav, Boing.wav, Hiss.wav, Hum.wav (Nyx, A4)
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from beach import *
R = np.random.default_rng(11)
def sine(f, d, a, k): n = int(d * SR); t = np.arange(n) / SR; return np.sin(2 * np.pi * f * t) * np.minimum(1, t / a) * np.exp(-t * k)
def bell(m, d=1.6, v=1.0): f = mf(m); return (sine(f, d, .004, 3) + .4 * sine(f * 2.76, d, .003, 6) + .18 * sine(f * 5.4, d, .002, 11)) * v * .22
def pad(m, d, v=1.0): n = int(d * SR); t = np.arange(n) / SR; f = mf(m); return sum(np.sin(2 * np.pi * f * (1 + c) * t + i) for i, c in enumerate((-.003, 0, .004))) * np.minimum(1, t / (d * .3)) * np.clip((d - t) / (d * .35), 0, 1) * v * .07
def bass(m, d, v=1.0): n = int(d * SR); t = np.arange(n) / SR; f = mf(m); return np.tanh(1.6 * np.sin(2 * np.pi * f * t) + .5 * np.sin(4 * np.pi * f * t)) * np.minimum(1, t / .008) * np.exp(-t * 3.2) * np.clip((d - t) / .04, 0, 1) * v * .34
def drum(v=1.0): n = int(.32 * SR); t = np.arange(n) / SR; return np.sin(2 * np.pi * (52 * t + 60 * (1 - np.exp(-t * 34)) / 34)) * np.exp(-t * 11) * v * .75
def click(v=1.0, f=1900): n = int(.09 * SR); t = np.arange(n) / SR; return (np.sin(2 * np.pi * f * t) + .5 * np.sin(2 * np.pi * f * 1.51 * t)) * np.exp(-t * 75) * v * .28
def drip(v=1.0): n = int(.22 * SR); t = np.arange(n) / SR; return np.sin(2 * np.pi * (900 * t + 1500 * t * t)) * np.exp(-t * 28) * np.minimum(1, t / .004) * v * .2
def out(x, L, path, top=.6):
    n = int(L * SR); x[:len(x) - n] += x[n:]; x = x[:n]; x = np.tanh(x / np.abs(x).max() * 1.2); save(x * top / np.abs(x).max(), path); print(path, round(L, 2))
def echo(x, d=.38, k=.35):
    y = x.copy(); s = int(d * SR)
    for i in (1, 2, 3): y[s * i:] += x[:-s * i] * k ** i
    return y
def dark(path):
    B = 60 / 72; L = B * 64; x = np.zeros(int((L + 5) * SR)); ch = [(50, 57, 62, 65), (46, 53, 58, 62), (43, 50, 58, 62), (45, 52, 57, 61)]; mel = [(0, 74), (3, 77), (5, 76), (8, 72), (11, 74), (14, 69), (18, 70), (21, 74), (24, 73), (29, 69)]
    for r in range(4):
        for i, m in enumerate(ch[r]): put(x, pad(m, B * 16.5, 1.2 if i == 0 else .8), r * 16 * B)
        for k in range(4): put(x, bass(ch[r][0] - 12, 1.6, .45), (r * 16 + k * 4) * B)
    for r in range(2):
        for b, m in mel: put(x, bell(m + (0 if r == 0 else 12 * (b % 2)), 2.4, .5), (r * 32 + b) * B)
    for i in range(26): put(x, drip(R.uniform(.3, 1)), R.uniform(0, L))
    out(echo(x), L, path, .5)
def song(path):          # 32 beats at 0.5 s: soft drum, wooden clicks, a low note
    B = .5; L = 32 * B; x = np.zeros(int((L + 3) * SR)); low = [38, 38, 43, 45]
    for b in range(32):
        put(x, drum(1 if b % 4 in (0, 2) else .35), b * B); b % 2 == 1 and put(x, click(.9), b * B); put(x, click(.35, 2600), (b + .5) * B); b % 4 == 3 and put(x, click(.6, 1500), (b + .75) * B)
        if b % 2 == 0: put(x, bass(low[b // 8], .8), b * B)
        if b % 8 == 0: [put(x, pad(low[b // 8] + d, 4.2, 1.1), b * B) for d in (12, 19, 24, 28 if b != 16 else 27)]
    out(x, L, path, .6)
def chase(path):         # the same drum, faster
    B = 60 / 150; L = 64 * B; x = np.zeros(int((L + 3) * SR)); low = [38, 38, 41, 36, 38, 38, 43, 45]; rif = [62, 65, 69, 65, 74, 69, 65, 69]
    for b in range(64):
        put(x, drum(1), b * B); b % 2 == 1 and put(x, click(1), b * B); put(x, click(.5, 2600), (b + .5) * B); b % 4 == 3 and put(x, drum(.7), (b + .5) * B); m = low[b // 8]; put(x, bass(m, .35), b * B); put(x, bass(m + 12, .2, .5), (b + .5) * B)
        for e in (0, .5): put(x, bell(rif[int(b * 2 + e * 2) % 8] + (m - 38), .5, .55), (b + e) * B)
        if b % 8 == 0: [put(x, pad(m + d, 8.3 * B, 1.3), b * B) for d in (24, 27 if m in (38,) else 28, 31)]
    out(x, L, path, .6)
def sfx(o):
    n = int(1.6 * SR); t = np.arange(n) / SR; f = 220; x = sum(g * np.sin(2 * np.pi * f * h * t + .3 * np.sin(2 * np.pi * 5 * t)) for h, g in ((1, 1), (2, .5), (3, .32), (4, .12))) * np.minimum(1, t / .02) * np.exp(-t * 2.3); x[:int(.32 * SR)] += drum(.9) * 1.6; save(x / np.abs(x).max() * .62, o + 'Bloom.wav')
    n = int(1.5 * SR); t = np.arange(n) / SR; u = t / 1.5; f = 620 + 900 * np.sin(np.pi * np.minimum(1, u * 1.5)) ** 2 - 300 * u + 40 * np.sin(2 * np.pi * 27 * t); ph = 2 * np.pi * np.cumsum(f) / SR; x = (np.sign(np.sin(ph)) * .5 + np.sin(ph * 1.5) * .5 + bp(R.standard_normal(n), 1800, 6500) * .9) * np.minimum(1, t / .05) * np.clip((1.5 - t) / .5, 0, 1); x = bp(x, 400, 7000); save(x / np.abs(x).max() * .5, o + 'Screech.wav')
    n = int(.45 * SR); t = np.arange(n) / SR; f = 190 + 330 * np.minimum(1, t / .16) + 26 * np.sin(2 * np.pi * 17 * t); x = np.sin(2 * np.pi * np.cumsum(f) / SR) * np.exp(-t * 6) * np.minimum(1, t / .004); save(x * .6, o + 'Boing.wav')
    n = int(.8 * SR); t = np.arange(n) / SR; x = bp(R.standard_normal(n), 3000, 9500) * np.minimum(1, t / .3) * np.clip((.8 - t) / .3, 0, 1); save(x / np.abs(x).max() * .35, o + 'Hiss.wav')
    n = int(1.1 * SR); t = np.arange(n) / SR; v = 1 + .012 * np.sin(2 * np.pi * 5.4 * t) * np.minimum(1, t / .3); ph = 2 * np.pi * np.cumsum(440 * v) / SR; x = (np.sin(ph) + .22 * np.sin(2 * ph) + .06 * np.sin(3 * ph)) * np.minimum(1, t / .05) * np.clip((1.1 - t) / .5, 0, 1); save(x / np.abs(x).max() * .5, o + 'Hum.wav')
if __name__ == '__main__': o = sys.argv[1]; dark(o + '/Music/CaveDark.ogg'); song(o + '/Music/CaveSong.ogg'); chase(o + '/Music/CaveChase.ogg'); sfx(o + '/Sfx/')
