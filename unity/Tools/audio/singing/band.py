import sys, os; sys.path.insert(0, '/home/claude/dragonfly/unity/Tools/audio')
from pause2 import *          # instruments; SR = 44100
import words as W
from scipy.signal import resample_poly, sosfiltfilt
from scipy.ndimage import maximum_filter1d, uniform_filter1d
U = 60 / W.BPM; BAR = 4 * U; NB = len(W.CHORDS); LEN = NB * BAR; N = int((LEN + 4) * SR); R = np.random.default_rng(21)
CH = {'D': (38, (57, 62, 66)), 'A/C#': (37, (57, 61, 64)), 'Bm': (35, (59, 62, 66)), 'G': (43, (55, 59, 62)), 'Em': (40, (55, 59, 64)), 'F#m': (42, (57, 61, 66)), 'A': (33, (57, 61, 64))}
GT = {'D': (50, 57, 62, 66), 'A/C#': (49, 57, 61, 64), 'Bm': (47, 54, 59, 62), 'G': (43, 55, 59, 67), 'Em': (40, 52, 59, 64), 'F#m': (42, 54, 57, 61), 'A': (45, 52, 57, 61)}
def hp(x, f): return sosfilt(butter(2, f, 'high', fs=SR, output='sos'), x)
def string(m, d=2.2, v=1., bright=.5):
    """a plucked steel string (Karplus-Strong)"""
    n = int(d * SR); f = mf(m); P = SR / f; L = int(P - .5); fr = P - .5 - L; ex = R.uniform(-1, 1, L); ex = bright * ex + (1 - bright) * np.convolve(ex, np.ones(5) / 5, 'same'); pk = max(1, int(L * .18)); ex = ex - np.roll(ex, pk) * .8
    from scipy.signal import lfilter
    x = np.zeros(n); x[:L] = ex; g = .5 ** (1 / (f * (1.35 if m < 55 else .95))); a = np.zeros(L + 3); a[0] = 1; c0, c1 = .5 * (1 - fr), .5; c2 = .5 * fr; a[L] = -g * c0 * 1.0; a[L + 1] = -g * c1; a[L + 2] = -g * c2
    y = lfilter([1.], a, x); y = hp(y, 75); return att(y / (abs(y).max() + 1e-9), .001) * np.clip((d - t_(d)) / .25, 0, 1)[:n] * v * .30
def bassg(m, d, v=1.): t = t_(d); f = mf(m); x = sum(np.sin(2 * np.pi * f * h * t) * np.exp(-t * (1.1 + .9 * h)) / h ** 1.1 for h in range(1, 7)); return att(x, .004) * np.clip((d - t) / .05, 0, 1) * v * .42
def kick2(v=1.): t = t_(.34); return (np.sin(2 * np.pi * (50 * t + 3.1 * (1 - np.exp(-t * 38)))) * np.exp(-t * 9.5) + .10 * bp(R.standard_normal(len(t)), 2000, 6000) * np.exp(-t * 160)) * v * .80
def snare2(v=1.): t = t_(.30); return (.75 * bp(R.standard_normal(len(t)), 1100, 8500) * np.exp(-t * 17) + .8 * np.sin(2 * np.pi * (185 * t + .5 * (1 - np.exp(-t * 40)))) * np.exp(-t * 22)) * v * .42
def hat2(v=1., o=False): t = t_(.30 if o else .07); return hp(R.standard_normal(len(t)), 7200) * np.exp(-t * (13 if o else 62)) * v * .075
def crash(v=1.): t = t_(2.6); return hp(R.standard_normal(len(t)), 4200) * np.exp(-t * 1.9) * np.minimum(1, t / .004) * v * .085
def tomf(v, f): t = t_(.4); return np.sin(2 * np.pi * (f * t + 1.2 * (1 - np.exp(-t * 26)))) * np.exp(-t * 9) * v * .5
def strings(ms, d, v=1., cut=2600, a=.25):
    t = t_(d + .5); x = 0
    for k, m in enumerate(ms):
        for q in (-.07, .0, .08): ph = (t * mf(m) * 2 ** (q / 12) + .004 * np.sin(2 * np.pi * (5.1 + .3 * k) * t + k) * mf(m) / 20 + .37 * k + q * 5) % 1; x = x + 2 * ph - 1
    return hp(lp(x, cut), 180) * np.minimum(1, t / a) * np.clip((d + .5 - t) / .5, 0, 1) * v * .021
class Bus:
    def __init__(s): s.d, s.w = np.zeros((2, N + SR * 4)), np.zeros((2, N + SR * 4))
    def add(s, x, t, p=0., d=1., w=.25):
        if t < 0: return
        put(s.d, x, t, p, d); put(s.w, x, t, p, w)
def hook(k): return [(0, 78, 1), (1, 76, .5), (1.5, 73, 1), (2.5, 71, .5), (3, 69, 1), (4, 73, 1), (5, 71, .5), (5.5, 69, 2.2), (8, 78, 1), (9, 76, .5), (9.5, 73, 1), (10.5, 74, .5), (11, 76, 1), (12, 73, 1.5), (13.5, 71, .5), (14, 69, 2)]
def band():
    g, k, b, d, s = Bus(), Bus(), Bus(), Bus(), Bus(); H = lambda: R.normal(0, .004)
    for i, c in enumerate(W.CHORDS):
        t = i * BAR; lo, v = CH[c]; q = GT[c]; lo = lo if lo > 33 else lo; sec = 'I' if i < 4 else 'V' if i < 12 else 'P' if i < 16 else 'C' if i < 32 else 'B' if i < 36 else 'F' if i < 44 else 'E'; big = sec in 'CF'; last = i >= 46
        # guitar: fingers in the verse, strummed eighths in the chorus
        if not big: pat = [(0, 0, 1), (.5, 2, .6), (1, 3, .7), (1.5, 2, .55), (2, 1, .8), (2.5, 3, .6), (3, 2, .65), (3.5, 3, .5)]; pat = pat[:1] if last else pat; [g.add(string(q[a], 2.0, e * .95), t + x * U + H(), -.38, .9, .25) for x, a, e in pat]
        else:
            for x, e, up in ((0, 1, 0), (1, .55, 0), (1.5, .6, 1), (2.5, .75, 1), (3, .7, 0), (3.5, .5, 1)):
                for side in (-1, 1):
                    for j, a in enumerate(q[::-1] if up else q): g.add(string(a + (12 if side > 0 and j == 0 else 0), 1.1, e * .42, .65), t + x * U + j * .011 + H(), side * .75, .85, .18)
        # piano
        pv = (v[0], v[1], v[2])
        if sec in 'IVPBE':
            for x, e in (((0, .62), (2, .45)) if sec != 'E' else ((0, .5),)): [k.add(piano(m, e * .8), t + x * U + j * .006 + H(), .25, .8, .35) for j, m in enumerate(pv)]
        else:
            for x, e in ((0, .8), (1.5, .6), (3, .6)): [k.add(piano(m + (12 if j == 0 else 0), e * .8), t + x * U + H(), .25, .8, .3) for j, m in enumerate(pv)]
        # bass
        if i >= 8 or sec == 'I' and i >= 2:
            lb = lo if lo < 42 else lo - 12 if lo - 12 >= 28 else lo
            if sec in 'CFB': [b.add(bassg(lb + o, L_ * U * .95, e), t + x * U, 0, 1, .03) for x, L_, o, e in ((0, 1.5, 0, 1), (1.5, .5, 0, .7), (2.5, 1, 0, .9), (3.5, .5, 7 if lb < 38 else 0, .7))]
            elif not last: [b.add(bassg(lb, L_ * U * .95, e), t + x * U, 0, 1, .03) for x, L_, e in ((0, 2, .9), (2.5, 1.4, .7))]
        # drums: nothing, then a small groove, then all of it
        if sec == 'C' or sec == 'F' or sec == 'B' or (sec == 'V' and i >= 8) or sec == 'P':
            f = 1. if big else .72
            [d.add(kick2(f * e), t + x * U, 0, 1, .05) for x, e in ((0, 1), (1.75, .55), (2.5, .85))]; [d.add(snare2(f * e), t + x * U, .05, .9, .30) for x, e in ((1, 1), (3, 1))]; (d.add(snare2(f * .28), t + 2.25 * U, .05, .8, .2) if big else None)
            for x in range(16 if big else 8): d.add(hat2((.95 if x % (4 if big else 2) == 0 else .5 if x % 2 == 0 else .30) * f * R.uniform(.85, 1.1), big and x == 14), t + x * (U / 4 if big else U / 2) + (.018 if x % 2 and big else 0), .32, 1, .1)
            if i in (15, 23, 35): [d.add(snare2(.5 + .12 * j), t + (3 + j * .25) * U, .05, .9, .3) for j in range(4)] if i != 23 else [d.add(tomf(.9, f_), t + (3 + .25 * j) * U, -.4 + .25 * j, .9, .3) for j, f_ in enumerate((180, 150, 120, 95))]
        if i in (16, 24, 36, 44): d.add(crash(1.), t, -.2, 1, .5); d.add(crash(.7), t, .4, 1, .5)
        # strings
        if sec in 'PCFB' or last:
            hi = (v[0] + 12, v[1] + 12, v[2] + 12) if big else v; s.add(strings(hi, BAR, 1.15 if big else .85), t, -.45, .7, .6); s.add(strings(v, BAR, 1. if big else .8, 2000), t, .45, .7, .6); s.add(strings((lo if lo >= 36 else lo + 12,), BAR, 1.3, 1200), t, 0, .7, .3)
        for sd in (-1, 1): s.add(warm(v, BAR, .8 if sec in 'IVE' else .6, sd), t, sd * .8, .6, .6)
    for bar, v_ in ((0, .9), (32, 1.1)):
        for x, m, n in hook(0): k.add(piano(m, .85 * v_), bar * BAR + x * U + H(), .05, .9, .5); k.add(glass(m, 1.2, .55 * v_), bar * BAR + x * U, -.25, .6, .7)
    for x, m, n in hook(0)[:8]: k.add(piano(m, .55), 44 * BAR + x * U * 1.0, .05, .8, .6)
    # an answer on the strings high above the last chorus
    for a, m, n in ((144, 86, 3), (147, 85, 1), (148, 81, 4), (152, 81, 3), (155, 85, 1), (156, 86, 4), (160, 83, 4), (164, 81, 3), (167, 85, 1), (168, 86, 8)): s.add(strings((m,), n * U, 1.7, 5200, .12), a * U, .1, .7, .8)
    for x in np.arange(63, 127, 2): (k.add(glass(CH[W.CHORDS[int(x // 4)]][1][int(x) % 3] + 24, .9, .28), x * U, .6, .6, .7) if int(x // 4) < 32 else None)
    return dict(guitar=g, piano=k, bass=b, drums=d, strings=s)
IRV = None
def room(x, secs, dec, cut, seed):
    r = np.random.default_rng(seed); o = np.zeros_like(x)
    for c in (0, 1): ir = r.standard_normal(int(secs * SR)) * np.exp(-np.arange(int(secs * SR)) / SR * dec); ir = lp(ir, cut); ir[:int(.018 * SR)] *= 0; ir /= np.sqrt((ir ** 2).sum()); o[c] = hp(fftconvolve(x[c], ir)[:x.shape[1]], 220)
    return o
def press(x, thr, ratio, att_=.006, rel=.12, make=1.):
    e = np.sqrt(uniform_filter1d((x ** 2).mean(0) if x.ndim == 2 else x ** 2, int(.012 * SR)) + 1e-12); e = maximum_filter1d(e, int(.02 * SR)); e = uniform_filter1d(e, int(rel * SR)); g = np.where(e > thr, (e / thr) ** (1 / ratio - 1), 1.); return x * g * make
