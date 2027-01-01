# THE PAUSE MENU's music (P, Jan 1, 2027, 6:34 am: a calm pause menu with its own music). The family's lullaby, slow, on a piano with a harp, soft strings and far away Ceibah's humming. It goes round without a gap.
# Usage: python3 pause.py <Music folder>
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ceibah import *
LUL = [(69, 2), (66, 1), (67, 1), (69, 1), (71, 1), (69, 3), (66, 2), (62, 1), (64, 1), (66, 1), (67, 1), (66, 2), (64, 1), (62, 3), (0, 3)]
MIDDLE = [(74, 2), (71, 1), (73, 2), (69, 1), (69, 1), (73, 1), (76, 1), (74, 3), (71, 2), (67, 1), (69, 2), (66, 1), (67, 1), (69, 1), (71, 1), (69, 3)]
CH = {'D': (38, (57, 62, 66)), 'Em': (40, (55, 59, 64)), 'D/F#': (42, (57, 62, 66)), 'Bm': (35, (54, 59, 66)), 'A': (33, (57, 61, 64)), 'A7': (33, (55, 61, 64)), 'G': (43, (55, 59, 62)), 'Gmaj': (43, (54, 59, 62)), 'F#m': (42, (54, 57, 61))}
S1, S2, S3 = 'D Em D/F# Bm Em A7 D A', 'Bm G D/F# Gmaj Em A7 Bm A', 'G A F#m Bm Em F#m G A'
PARTS = [(None, 'D Gmaj D A', 0), (LUL, S1, 1), (LUL, S2, 2), (MIDDLE, S3, 3), (LUL, S1, 1)]
def piano(m, v=1.):
    t = t_(4.2); f = mf(m); k = .75 + max(0, m - 45) * .028; x = sum(np.sin(2 * np.pi * f * h * (1 + .00016 * h * h) * t + h) * (.62 * np.exp(-t * k * (1 + .42 * h)) + .38 * np.exp(-t * k * .36 * (1 + .30 * h))) / h ** (1.45 + .25 * (1 - v)) for h in range(1, 9))
    return att(x + .035 * lp(rng.standard_normal(len(t)), 1200) * np.exp(-t * 60), .004) * np.clip((4.2 - t) / .5, 0, 1) * v * .30
def pause(path):
    U = .68; BAR = 3 * U; L = BAR * sum(len(c.split()) for _, c, _ in PARTS); N = int((L + 5) * SR); dry, wet = np.zeros((2, N)), np.zeros((2, N)); T = 0.; r = np.random.default_rng(11)
    for mel, ch, lev in PARTS:
        ch = ch.split()
        if mel:
            assert sum(n for _, n in mel) == 3 * len(ch); q = T
            for m, n in mel:
                if m:
                    at = q + r.uniform(0, .014); s = piano(m, .80 if lev < 3 else .88); put(dry, s, at, .08); put(wet, s, at, .08, .9)
                    if lev == 2: s = hum(m, n * U * .96, .42, .06); put(wet, s, q, -.3, 1.3); put(dry, s, q, -.3, .22)
                    if lev == 3: s = piano(m - 12, .34); put(dry, s, at + .01, -.1); put(wet, s, at, -.1, .5)
                q += n * U
        for b, c in enumerate(ch):
            lo, v = CH[c]; t = T + b * BAR; s = piano(lo, .50); put(dry, s, t, -.2); put(wet, s, t, -.2, .4)
            for e, m in enumerate((v[0], v[1], v[2], v[1] + 12, v[2], v[1])):
                if e == 0: continue
                s = harp(m, .36 * r.uniform(.85, 1.1)); at = t + e * U / 2 + r.uniform(0, .012); put(dry, s, at, -.5 + .2 * e, .8); put(wet, s, at, -.5 + .2 * e, .9)
            if lev or b > 1:
                for side in (-1, 1): s = warm(v, BAR, (.35, .55, .85, 1.0)[lev], side); put(dry, s, t, side * .7, .55); put(wet, s, t, side * .7, .8)
            if lev >= 2: s = cello(lo + (12 if lo < 40 else 0), BAR, .55); put(dry, s, t, .15, .7); put(wet, s, t, .15, .5)
        T += len(ch) * BAR
    return master(path, dry, wet, L, N, .46, .80, .50), L
if __name__ == '__main__': print(pause(os.path.join(sys.argv[1], 'PauseMenu.ogg')))
