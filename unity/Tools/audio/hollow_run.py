# Level 1's second half: HollowRun (flying through the giant log, and the nest) and HollowEscape (the log breaks behind you). Both D dorian, so one runs into the other.
# Usage: python3 hollow_run.py <Resources>
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from crab_king import *
def log(m, v=1.0):
    """A hollow log struck with a stick."""
    n = int(.35 * SR); t = np.arange(n) / SR; return (np.sin(2 * np.pi * mf(m) * t) * np.exp(-t * 16) + .5 * np.sin(2 * np.pi * mf(m) * 2.7 * t) * np.exp(-t * 34) + .15 * bp(np.random.default_rng(int(m)).standard_normal(n), 900, 4000) * np.exp(-t * 80)) * v * .6
def drum(v=1.0): n = int(.5 * SR); t = np.arange(n) / SR; return np.sin(2 * np.pi * (62 * t + 5 * (1 - np.exp(-t * 22)))) * np.exp(-t * 8) * v
CH2 = {'Dm': (38, (62, 65, 69)), 'C': (36, (60, 64, 67)), 'G': (43, (59, 62, 67)), 'F': (41, (60, 65, 69)), 'Am': (45, (60, 64, 69)), 'Bb': (46, (62, 65, 70))}
# melody: (note, length in eighths); None rests. 4/4, eight eighths a bar.
A1 = [(74, 3), (72, 1), (69, 4), (67, 2), (69, 2), (72, 4), (74, 3), (76, 1), (77, 2), (76, 2), (74, 6), (None, 2)]
A2 = [(74, 3), (72, 1), (69, 4), (67, 2), (69, 2), (65, 4), (67, 2), (69, 2), (72, 2), (71, 2), (69, 6), (None, 2)]
B1 = [(77, 4), (76, 2), (74, 2), (72, 4), (69, 4), (70, 2), (72, 2), (74, 2), (77, 2), (76, 6), (None, 2)]
B2 = [(77, 4), (79, 2), (77, 2), (76, 4), (72, 4), (74, 2), (72, 2), (69, 2), (67, 2), (69, 6), (None, 2)]
def sing(x, notes, at, e, f, v):
    for m, n in notes:
        if m: put(x, f(m, n * e * .96, v), at)
        at += n * e
def run(path):
    e = 60 / 116 / 2; bar = 8 * e; plan = ([(None, 'Dm Dm C Dm'), (A1, 'Dm C F G'), (A2, 'Dm C G Dm'), (A1, 'Dm C F G'), (A2, 'Dm C G Dm'), (B1, 'Bb F Bb Am'), (B2, 'Bb F G Dm'), (A1, 'Dm C F G'), (A2, 'Dm C G Dm')]); L = len(plan) * 4 * bar; x = np.zeros(int((L + 4) * SR))
    for k, (mel, ch) in enumerate(plan):
        T0 = k * 4 * bar
        if mel: sing(x, mel, T0, e, flute, 1.0 if k % 2 else .9)
        if mel and k in (3, 4, 7, 8): sing(x, [(m and m - 12, n) for m, n in mel], T0, e, lambda m, d, v: fiddle(m, d, v), .30)
        for b, c in enumerate(ch.split()):
            lo, tri = CH2[c]; T = T0 + b * bar; put(x, pad(tri, bar + .5, .42), T); arp = (tri[0], tri[1], tri[2], tri[1], tri[0] + 12, tri[2], tri[1], tri[2])
            for q in range(8): put(x, pluck(arp[q], .7, .42 if q % 2 else .55), T + q * e)
            for q in (0, 3, 6): put(x, bass(lo, e * 2.2, .8), T + q * e)
            put(x, drum(.62), T); put(x, drum(.4), T + 5 * e)
            for q, m, v in ((2, 60, .5), (3, 65, .3), (4, 60, .3), (6, 67, .5), (7, 62, .35)): put(x, log(m, v), T + q * e)
            if k: [put(x, shaker(.45 if q % 2 else .22), T + q * e) for q in range(8)]
    out(x, L, path, .55, 1.0); return L
def escape(path):
    e = 60 / 156 / 2; bar = 8 * e; plan = [(None, 'Dm Dm'), (A1, 'Dm C F G'), (A2, 'Dm C G Dm'), (B1, 'Bb F Bb Am'), (B2, 'Bb F G Dm')]; L = sum(len(c.split()) for _, c in plan) * bar; x = np.zeros(int((L + 3) * SR)); T0 = 0
    for k, (mel, ch) in enumerate(plan):
        if mel: sing(x, mel, T0, e, lambda m, d, v: fiddle(m, d, v, .5), .85); sing(x, [(m and m + 12, n) for m, n in mel], T0, e, flute, .35)
        for b, c in enumerate(ch.split()):
            lo, tri = CH2[c]; T = T0 + b * bar; put(x, squeeze(tri, bar * .9, .35), T)
            for q in range(8): put(x, bass(lo + (12 if q % 2 else 0), e * .9, .8), T + q * e); put(x, pluck(tri[q % 3], .4, .5), T + q * e); put(x, shaker(.5 if q % 2 else .25), T + q * e)
            for q in (0, 2, 4, 6): put(x, drum(.75 if q % 4 == 0 else .5), T + q * e)
            for q, m, v in ((1, 62, .35), (3, 67, .6), (5, 60, .35), (6, 65, .4), (7, 69, .65)): put(x, log(m, v), T + q * e)
        T0 += len(ch.split()) * bar
    out(x, L, path, .35, 1.25); return L
if __name__ == '__main__': r = sys.argv[1] + '/Music/'; print('run', round(run(r + 'HollowRun.ogg'), 1), 's, escape', round(escape(r + 'HollowEscape.ogg'), 1), 's')
