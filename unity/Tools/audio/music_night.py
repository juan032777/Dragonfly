# The realm at night: the lullaby's shape turned inward, slow and quiet. Harp, music box, a breathy flute far away, soft low strings, crickets.
# Usage: python3 music_night.py <Resources/Music>
import sys
from music import *
def harp(m, d=2.4, v=1.0):
    f = mf(m); t = t_(d); x = np.sin(2 * np.pi * f * t) * np.exp(-t * 2.4) + .5 * np.sin(4 * np.pi * f * t) * np.exp(-t * 4) + .22 * np.sin(6 * np.pi * f * t) * np.exp(-t * 7); return att(x, .004) * v * .32
def glass(m, d=3.2, v=1.0):
    f = mf(m); t = t_(d); x = np.sin(2 * np.pi * f * t + .8 * np.sin(2 * np.pi * f * 2.76 * t) * np.exp(-t * 5)); return x * np.minimum(1, t / .02) * np.exp(-t * 1.5) * v * .2
def warm(ms, d, v=1.0):
    t = t_(d); x = sum(np.sin(2 * np.pi * mf(m) * 2 ** (c / 1200) * t + k) + .35 * np.sin(4 * np.pi * mf(m) * t + k) for k, m in enumerate(ms) for c in (-5, 5)); return lp(x, 900, 2) * np.minimum(1, t / 1.4) * np.minimum(1, (d - t) / 1.2).clip(0, 1) * v * .045
def cricket(v): t = t_(.55); return np.sin(2 * np.pi * 4350 * t) * (np.sin(2 * np.pi * 21 * t) > .1) * np.sin(np.pi * t / .55) ** 2 * v
BEAT = .78
# chords (two bars of 3/4 each): B minor, G, D, A ... then E minor, G, F#m, B minor
A = [(47, 54, 62, 66), (43, 50, 59, 66), (50, 57, 62, 66), (45, 52, 61, 64)]; B = [(40, 52, 59, 67), (43, 50, 59, 62), (42, 49, 57, 61), (47, 54, 59, 62)]; C = [(43, 50, 59, 66), (45, 52, 61, 69), (47, 54, 62, 71), (43, 50, 62, 66)]
M1 = [(74, 2), (71, 1), (73, 3), (71, 2), (66, 1), (69, 3), (66, 2), (69, 1), (74, 3), (73, 2), (69, 1), (71, 3)]; M2 = [(71, 1), (74, 1), (76, 1), (79, 3), (78, 2), (74, 1), (71, 3), (69, 2), (73, 1), (78, 3), (76, 1), (74, 1), (73, 1), (71, 3)]; M3 = [(78, 2), (79, 1), (81, 3), (76, 2), (73, 1), (81, 3), (83, 2), (81, 1), (78, 3), (74, 2), (76, 1), (74, 3)]
SECTIONS = [(None, A, ''), (M1, A, 'box'), (M2, B, 'flute'), (M1, A, 'both'), (M3, C, 'flute'), (M2, B, 'box'), (None, C, '')]
def night():
    L = len(SECTIONS) * 24 * BEAT; N = int((L + 5) * SR); out = np.zeros(N); r = np.random.default_rng(12)
    def put(x, at, v=1.0): s = max(0, int(at * SR)); e = min(N, s + len(x)); out[s:e] += x[:e - s] * v
    for si, (mel, ch, lead) in enumerate(SECTIONS):
        t0 = si * 24 * BEAT
        for c, k in enumerate(ch):
            tc = t0 + c * 6 * BEAT; put(warm(k, 6 * BEAT + 1.2), tc); put(bass(k[0] - 0, 2.2, .32), tc)
            for i, n in enumerate((k[0] + 12, k[1] + 12, k[2] + 12, k[3] + 12, k[2] + 12, k[1] + 12)): put(harp(n, v=.55 if i == 0 else .4), tc + i * BEAT + r.uniform(-.012, .012))
            if si in (0, 6) or c % 2: put(glass(k[3] + 24, v=.32), tc + BEAT * (1.5 + 2 * (c % 2))); put(glass(k[2] + 24, v=.24), tc + BEAT * (4 + .5 * (c % 2)))
        t = t0
        for m, b in mel or []:
            if lead in ('box', 'both'): put(musicbox(m, 2.4, .5), t)
            if lead in ('flute', 'both'): put(flute(m, b * BEAT * .97, .62 if lead == 'flute' else .34), t)
            t += b * BEAT
    for _ in range(int(L / 2.3)): put(cricket(r.uniform(.004, .013)), r.uniform(0, L - 1)); 
    wet = fftconvolve(out, IR)[:N]; mix = out * .66 + wet * .55; n = int(L * SR); loop = mix[:n].copy(); loop[:N - n] += mix[n:]; return np.tanh(loop / np.abs(loop).max() * 1.15) * .8
if __name__ == '__main__': x = night(); write_ogg(x, sys.argv[1] + '/NightForest.ogg'); print('NightForest', round(len(x) / SR, 1), 's, loudness', round(float(np.sqrt((x ** 2).mean())), 3))
