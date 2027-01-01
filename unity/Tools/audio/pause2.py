# THE PAUSE MENU, second try (P, Jan 1, 2027, 6:40 am: "Pause menu looks great. The music does not fit it though."). Three different ones to choose from.
# Usage: python3 pause2.py <folder>
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from pause import *
def glass(m, d=1.5, v=1.): t = t_(d); f = mf(m); return att(np.sin(2 * np.pi * f * t + 1.7 * np.exp(-t * 9) * np.sin(2 * np.pi * 3.0 * f * t)) * np.exp(-t * 3.4) + .25 * np.sin(4 * np.pi * f * t) * np.exp(-t * 6), .003) * np.clip((d - t) / .2, 0, 1) * v * .20
def sub(m, d, v=1.): t = t_(d); f = mf(m); return (np.sin(2 * np.pi * f * t) + .30 * np.sin(4 * np.pi * f * t) + .10 * np.sin(6 * np.pi * f * t)) * np.minimum(1, t / .02) * np.clip((d - t) / .12, 0, 1) * (.75 + .25 * np.exp(-t * 5)) * v * .22
def lead(m, d, v=1.):
    t = t_(d + .25); f = mf(m) * (1 + .005 * np.sin(2 * np.pi * 5.2 * t) * np.clip((t - .25) / .3, 0, 1)); ph = 2 * np.pi * np.cumsum(f) / SR; x = sum(np.sin(h * ph) / h ** 1.9 for h in (1, 2, 3, 4, 5)); return x * np.minimum(1, t / .05) * np.clip((d + .25 - t) / .25, 0, 1) * v * .17
def pluck(m, v=1.): t = t_(.55); f = mf(m); return att(sum(np.sin(2 * np.pi * f * h * t) * np.exp(-t * (7 + 3 * h)) / h for h in range(1, 7)), .002) * v * .34
def hat(v=1.): t = t_(.07); return bp(rng.standard_normal(len(t)), 6000, 12000) * np.exp(-t * 60) * v * .06
def kick(v=1.): t = t_(.30); return np.sin(2 * np.pi * (52 * t + 2.0 * (1 - np.exp(-t * 32)))) * np.exp(-t * 11) * v * .42
class Mix:
    def __init__(s, L): s.L = L; s.N = int((L + 5) * SR); s.dry, s.wet = np.zeros((2, s.N)), np.zeros((2, s.N))
    def add(s, x, t, p=0., d=1., w=.4): put(s.dry, x, t, p, d); put(s.wet, x, t, p, w)
    def out(s, path, room, drive, peak, parts=4):
        """the loop begins where the tune comes in: nobody stays 20 seconds in a pause menu before something happens"""
        w = master(path, s.dry, s.wet, s.L, s.N, room, drive, peak); f = wave.open(w); x = np.frombuffer(f.readframes(f.getnframes()), '<i2').reshape(-1, 2); f.close(); x = np.roll(x, -int(s.L / parts * SR), 0); f = wave.open(w, 'wb'); f.setnchannels(2); f.setsampwidth(2); f.setframerate(SR); f.writeframes(x.tobytes()); f.close(); subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-i', w, '-c:a', 'libvorbis', '-q:a', '5', path], check=True); return w
def starry(path):
    """A: under the stars. Glass notes run up and down over a wide soft sound, a slow deep pulse, a floating tune"""
    B = 60 / 92; CH = [('D', 38, (62, 66, 69, 73)), ('Bm', 35, (62, 66, 69, 71)), ('G', 31, (59, 62, 66, 69)), ('A', 33, (61, 64, 69, 71)), ('D/F#', 42, (62, 66, 69, 73)), ('G', 43, (59, 62, 66, 69)), ('Em', 40, (59, 62, 64, 67)), ('A', 33, (57, 62, 64, 69))]
    TUNE = [(78, 3), (76, 1), (73, 2), (69, 2), (71, 3), (73, 1), (74, 4), (78, 3), (81, 1), (78, 2), (74, 2), (76, 3), (74, 1), (73, 4), (0, 0)]; n = 4; M = Mix(B * 4 * 8 * n)
    for r in range(n):
        for b, (_, lo, v) in enumerate(CH):
            t = (r * 8 + b) * 4 * B
            for sd in (-1, 1): M.add(warm(v, 4 * B, .95 if r else .8, sd), t, sd * .8, .55, .8)
            seq = [v[0], v[2], v[1], v[3], v[2], v[0] + 12, v[3], v[1] + 12, v[2] + 12, v[1] + 12, v[3], v[0] + 12, v[2], v[3], v[1], v[2]]
            for e, m in enumerate(seq):
                if r == 0 and e % 2: continue
                M.add(glass(m + 12, 1.3, (.62 if e % 4 == 0 else .40)), t + e * B / 4, .7 * np.sin(e * .8 + b), .8, .9)
            for e in (0, 1.5, 2, 3.5) if r else (0, 2): M.add(sub(lo if lo > 34 else lo + 12, B * 1.2, .8), t + e * B, 0, .9, .05)
            if r:
                for e in (0, 2): M.add(kick(.55), t + e * B, 0, .9, .1)
                for e in range(8): M.add(hat(.8 if e % 2 else .4), t + e * B / 2, .35, .8, .3)
        if r in (1, 3):
            q = r * 32 * B
            for m, d in TUNE:
                if m: M.add(lead(m, d * B * .96, .95), q, -.1, .8, 1.1); (M.add(lead(m - 12, d * B * .96, .5), q, .3, .6, .8) if r == 3 else None)
                q += d * B
    return M.out(path, .42, .95, .55)
def quest(path):
    """B: ready for the next adventure. Plucked strings bounce, a wooden marimba, light drums, a happy tune"""
    B = 60 / 112; CH = [(38, (62, 66, 69)), (43, (59, 62, 67)), (40, (59, 64, 67)), (33, (57, 61, 64)), (35, (59, 62, 66)), (43, (59, 62, 67)), (33, (57, 61, 64)), (38, (57, 62, 66))]
    T1 = [(74, 1), (76, .5), (78, 1.5), (74, 1), (79, 1), (78, .5), (76, 1.5), (74, 1), (71, 1), (74, .5), (76, 1.5), (79, 1), (78, 1), (76, 1), (73, 2), (74, 1), (76, .5), (78, 1.5), (81, 1), (79, 1), (78, .5), (76, 1.5), (74, 1), (73, 1), (76, .5), (79, 1.5), (76, 1), (74, 3), (0, 1)]; n = 4; M = Mix(B * 32 * n)
    for r in range(n):
        for b, (lo, v) in enumerate(CH):
            t = (r * 8 + b) * 4 * B; M.add(low(lo if lo > 34 else lo + 12, B * 1.5, .9), t, 0, .9, .1); M.add(low((lo if lo > 34 else lo + 12) + 7, B, .6), t + 2.5 * B, 0, .9, .1)
            for e in range(8): M.add(pluck(v[(0, 2, 1, 2, 0, 2, 1, 2)[e]] + (12 if e in (3, 7) else 0), .62 if e % 2 == 0 else .45), t + e * B / 2, -.4 + .1 * e, .85, .45)
            if r:
                for e in (0, 2.5): M.add(kick(.7), t + e * B, 0, .9, .1)
                for e in (1, 3): M.add(brush(1.6), t + e * B, .15, .9, .4)
                for e in range(8): M.add(hat(.9 if e % 2 else .5), t + e * B / 2, .4, .8, .2)
            for sd in (-1, 1): M.add(warm(v, 4 * B, .55 if r != 2 else .9, sd), t, sd * .7, .45, .6)
        if r:
            q = r * 32 * B
            for m, d in T1:
                if m:
                    M.add(kal(m, .95), q, .1, .9, .7)
                    if r != 1: M.add(lead(m, d * B * .9, .55), q, -.15, .8, .8)
                    if r == 3: M.add(glass(m + 12, .9, .5), q, .4, .7, .9)
                q += d * B
    return M.out(path, .28, 1.0, .56)
def dream(path):
    """C: between two worlds. Low far voices, slow deep bells, a harp, a tune that asks a question; no drums"""
    B = 60 / 66; CH = [(35, (59, 62, 66)), (43, (59, 62, 67)), (38, (57, 62, 66)), (42, (57, 61, 66)), (40, (59, 64, 67)), (35, (59, 62, 66)), (43, (59, 62, 67)), (42, (58, 61, 66))]
    T1 = [(66, 2), (71, 1), (73, 1), (74, 3), (71, 1), (69, 2), (66, 1), (69, 1), (73, 4), (71, 2), (67, 1), (71, 1), (74, 3), (73, 1), (71, 2), (69, 1), (71, 1), (70, 4)]; n = 3; M = Mix(B * 32 * n)
    for r in range(n):
        for b, (lo, v) in enumerate(CH):
            t = (r * 8 + b) * 4 * B; M.add(choir(v, 4 * B, .55 if r else .42), t, -.2, .5, 1.1); M.add(cello(lo + 12 if lo < 40 else lo, 4 * B, .8), t, .15, .8, .4)
            for sd in (-1, 1): M.add(warm(v, 4 * B, .8, sd), t, sd * .8, .5, .8)
            for e, m in enumerate((v[0], v[1], v[2], v[0] + 12, v[1] + 12, v[0] + 12, v[2], v[1])): M.add(harp(m, .50 if e % 4 == 0 else .36), t + e * B / 2, -.5 + .14 * e, .8, .9)
            if b % 2 == 0: M.add(glass(v[2] + 12, 3.0, .7), t + 3 * B, .5, .5, 1.3)
        if r:
            q = r * 32 * B
            for m, d in T1:
                M.add(glass(m + 12, 2.2, .8), q, .1, .7, 1.1); M.add(hum(m, d * B * .96, .7 if r == 2 else .42, .2), q, -.1, .5, 1.1); q += d * B
    return M.out(path, .50, .9, .52, 3)
if __name__ == '__main__':
    o = sys.argv[1]
    for n, f in (('A', starry), ('B', quest), ('C', dream)): f(os.path.join(o, 'PauseMenu%s.ogg' % n))
