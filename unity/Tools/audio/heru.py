# Heru's own tune, for level 4 (P, Dec 31, 2026: "his own relaxing music vibe"): a slow easy lilt, kalimba, warm pads, a wooden flute, and under it a heartbeat.
# Usage: python3 heru.py <Music folder>      writes HeruStarlight.ogg and HeruRun.ogg (both stereo, both loop). P's yes to the song and to the fast one: 9:20 pm
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from music import *
import wave, tempfile
BPM = 82; U = 60 / BPM / 3; BAR = 12 * U          # 12 small steps in a bar, three to a beat: that is the easy trot
CH = {'D': (38, (57, 61, 64, 66)), 'Bm': (35, (57, 61, 62, 66)), 'G': (31, (54, 59, 62, 69)), 'As': (33, (55, 59, 62, 64)), 'G7': (31, (59, 62, 66, 69)), 'F#m': (30, (57, 61, 64, 69)), 'Em': (28, (55, 59, 62, 66)), 'A13': (33, (55, 61, 64, 66))}
A1 = [(78, 6), (76, 2), (74, 4), (74, 4), (73, 2), (69, 6), (71, 6), (74, 2), (76, 4), (76, 10), (0, 2)]
A2 = [(78, 6), (81, 2), (83, 4), (81, 8), (78, 4), (79, 4), (78, 2), (74, 6), (76, 8), (0, 4)]
A3 = [(78, 6), (81, 2), (83, 4), (81, 8), (78, 4), (79, 4), (78, 2), (76, 6), (74, 10), (0, 2)]
B1 = [(83, 6), (81, 2), (79, 4), (81, 4), (78, 2), (76, 6), (79, 4), (78, 2), (76, 4), (74, 2), (76, 9), (0, 3)]
B2 = [(83, 4), (86, 2), (83, 6), (81, 6), (78, 6), (74, 4), (76, 2), (78, 6), (76, 8), (0, 4)]
PA, PB, PC = 'D Bm G As', 'G7 F#m Em A13', 'G7 F#m Bm As'
FORM = [(None, PA, 0), (A1, PA, 1), (A2, PA, 1), (B1, PB, 2), (B2, PC, 2), (A1, PA, 3), (A3, PA, 3), (None, PA, 0)]
def kal(m, v=1.0): t = t_(1.9); f = mf(m); return att(np.sin(2 * np.pi * f * t) * np.exp(-t * 3.0) + .32 * np.sin(2 * np.pi * f * 2.01 * t) * np.exp(-t * 7) + .14 * np.sin(2 * np.pi * f * 5.9 * t) * np.exp(-t * 26) + .05 * lp(rng.standard_normal(len(t)), 2500) * np.exp(-t * 90), .0025) * v * .40
def warm(ms, d, v, side): t = t_(d + .9); x = sum(np.sin(2 * np.pi * mf(m) * 2 ** (side * .05 / 12) * t + k) + .35 * np.sin(4 * np.pi * mf(m) * t + k * 2 + side) + .12 * np.sin(6 * np.pi * mf(m) * t + side * k) for k, m in enumerate(ms)); return x * np.minimum(1, t / .7) * np.clip((d + .9 - t) / .9, 0, 1) * (1 + .10 * np.sin(2 * np.pi * .35 * t + side)) * v * .027
def wood(m, d, v=1.0):
    t = t_(d + .12); f = mf(m) * (1 + .0045 * np.sin(2 * np.pi * 4.8 * t) * np.clip((t - .25) / .4, 0, 1)) * (1 - .012 * np.exp(-t * 30)); ph = 2 * np.pi * np.cumsum(f) / SR; br = bp(rng.standard_normal(len(t)), mf(m) * .9, min(9000, mf(m) * 3))
    return (np.sin(ph) + .20 * np.sin(2 * ph) + .09 * np.sin(3 * ph) + .10 * br) * np.minimum(1, t / .07) * np.clip((d + .12 - t) / .16, 0, 1) * (.86 + .14 * np.sin(np.pi * np.minimum(1, t / d))) * v * .17
def low(m, d, v=1.0): t = t_(d); f = mf(m); return att((np.sin(2 * np.pi * f * t) + .45 * np.sin(4 * np.pi * f * t) + .12 * np.sin(6 * np.pi * f * t)) * np.exp(-t * 1.7), .012) * np.clip((d - t) / .08, 0, 1) * v * .25
def beat(v): t = t_(.32); return np.sin(2 * np.pi * (48 * t + 2.2 * (1 - np.exp(-t * 34)))) * np.exp(-t * 13) * v * .46
def brush(v): t = t_(.20); return bp(rng.standard_normal(len(t)), 1800, 7500) * np.minimum(1, t / .012) * np.exp(-t * 24) * v * .085
def put(x, s, at, pan=0., g=1.0):
    i = int(at * SR); n = min(len(s), x.shape[1] - i); a = (pan + 1) * np.pi / 4; x[0, i:i + n] += s[:n] * np.cos(a) * 1.414 * g; x[1, i:i + n] += s[:n] * np.sin(a) * 1.414 * g
def song(path):
    L = BAR * 4 * len(FORM); N = int((L + 5) * SR); dry, wet = np.zeros((2, N)), np.zeros((2, N)); T = 0.; r = np.random.default_rng(11)
    for k, (mel, ch, lev) in enumerate(FORM):
        if mel:
            assert sum(n for _, n in mel) == 48, k; q = T
            for m, n in mel:
                if m: s = wood(m, n * U * .97, 1.); put(dry, s, q + .012, .10, .9); put(wet, s, q + .012, .10, 1.1); put(wet, s, q + 3 * U, -.55, .30)
                if m and lev == 3: s = kal(m + 12, .32); put(dry, s, q + .02, -.35); put(wet, s, q + .02, -.35, 1.4)
                if m and lev == 2 and n >= 4: put(wet, wood(m - (4 if m % 12 in (11, 6, 4, 9, 1) else 3) + (1 if m % 12 in (9, 4, 1) else 0), n * U * .95, .34), q + .02, -.45)
                q += n * U
        for b, c in enumerate(ch.split()):
            lo, v = CH[c]; t = T + b * BAR; up = [v[0] + 12, v[1] + 12, v[2] + 12, v[3] + 12]; order = [0, 1, 2, 3, 2, 1, 0, 2, 3, 1, 2, 3] if b % 2 == 0 else [0, 2, 1, 3, 1, 2, 0, 1, 3, 2, 3, 1]
            for e, o in enumerate(order):
                if lev == 0 and e in (1, 4, 7, 10) or (lev == 2 and e % 3 == 1): continue
                s = kal(up[o] if e not in (0, 6) else v[o], (.62 if e % 3 == 0 else .42) * (1.12 if lev == 0 else .8) * r.uniform(.88, 1.08)); p = (-.5, .15, .5, -.15)[o]; at = t + e * U + r.uniform(0, .007); put(dry, s, at, p); put(wet, s, at, p, .7)
            for side in (-1, 1): s = warm([v[0], v[1], v[2], v[3]], BAR, 1.0 if lev in (0, 1) else 1.25, side); put(dry, s, t, side * .7, .8); put(wet, s, t, side * .7, .5)
            put(dry, low(lo + 12 if lo < 31 else lo, BAR * .56, .95), t); put(dry, low((lo + 12 if lo < 31 else lo) + 7, BAR * .34, .6), t + 7 * U)
            if lev or k == 7 and b < 2: put(dry, low((lo + 12 if lo < 31 else lo) + 12, 2.2 * U, .38), t + 11 * U)
            for e, v_ in ((0, 1.), (2, .55), (6, .85), (8, .42)): put(dry, beat(v_ * (.75 if lev == 0 else 1)), t + e * U)          # lub-dub, lub-dub
            if lev: [put(dry, brush(v_), t + e * U, .2) for e, v_ in ((3, 1.), (9, 1.05), (5, .35), (11, .4))]; [put(dry, shaker(v_), t + e * U, -.35, .32) for e, v_ in [(e, .8 if e % 3 == 2 else .4) for e in range(12) if e % 3]]
        T += 4 * BAR
    t = np.arange(N) / SR          # crickets far away
    for p, f, rate, g in ((-.8, 4300, 2.1, .0055), (.8, 4750, 1.7, .0045)): put(dry, np.sin(2 * np.pi * f * t) * np.clip(np.sin(2 * np.pi * 27 * t), 0, 1) * np.clip(np.sin(2 * np.pi * np.round(rate * L) / L * t) * 3 - 1.2, 0, 1) * g, 0, p)
    out = np.zeros((2, N)); R2 = np.random.default_rng(5)
    for c in (0, 1): ir = R2.standard_normal(int(2.6 * SR)) * np.exp(-np.arange(int(2.6 * SR)) / SR * 2.3); ir = lp(ir, 5200); ir /= np.sqrt((ir ** 2).sum()); out[c] = dry[c] + .30 * sosfilt(butter(2, 180, 'high', fs=SR, output='sos'), fftconvolve(wet[c], ir)[:N])
    n = int(L * SR); out[:, :N - n] += out[:, n:]; out = out[:, :n]; out = np.tanh(out / np.abs(out).max() * 1.05); out *= .60 / np.abs(out).max(); w = tempfile.mktemp('.wav'); f = wave.open(w, 'wb'); f.setnchannels(2); f.setsampwidth(2); f.setframerate(SR); f.writeframes((out.T * 32000).astype('<i2').tobytes()); f.close(); subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-i', w, '-c:a', 'libvorbis', '-q:a', '5', path], check=True); print(round(L, 1), 's'); return w
# ---- the forest falls: the same tune, twice as fast, in B minor, with big drums
CF = {'Bm': (35, (59, 62, 66)), 'G': (31, (55, 59, 62)), 'D': (38, (57, 62, 66)), 'A': (33, (57, 61, 64)), 'Em': (28, (55, 59, 64)), 'F#': (30, (54, 58, 61))}
FAST = [(None, 'Bm Bm G F#', 0), (A1, 'Bm G D A', 1), (A2, 'Bm G Em F#', 1), (B1, 'G D Em A', 2), (B2, 'G D Bm F#', 2), (A1, 'Bm G D A', 3), (A2, 'Bm G Em F#', 3), (None, 'G A Bm F#', 4)]
def boom(v, f=46): t = t_(.9); return (np.sin(2 * np.pi * (f * t + 3.4 * (1 - np.exp(-t * 26)))) * np.exp(-t * 5.2) + .35 * lp(rng.standard_normal(len(t)), 900) * np.exp(-t * 20)) * v * .40
def tom(v, f): t = t_(.4); return (np.sin(2 * np.pi * (f * t + 1.1 * (1 - np.exp(-t * 30)))) * np.exp(-t * 11) + .2 * bp(rng.standard_normal(len(t)), 300, 2500) * np.exp(-t * 38)) * v * .5
def snap(v): t = t_(.24); return (bp(rng.standard_normal(len(t)), 700, 7500) * np.exp(-t * 20) + .5 * np.sin(2 * np.pi * 190 * t) * np.exp(-t * 28)) * v * .46
def saw(m, d, v, cut, a=.006, det=.06): t = t_(d); x = sum(2 * ((t * mf(m) * 2 ** (q * det / 12) + q * .3) % 1) - 1 for q in (-1, 0, 1)); return lp(x, cut, 2) * np.minimum(1, t / a) * np.clip((d - t) / .035, 0, 1) * v * .06
def horn(m, d, v=1.): t = t_(d + .05); f = mf(m) * (1 + .003 * np.sin(2 * np.pi * 5.4 * t) * np.clip((t - .18) / .2, 0, 1)); ph = 2 * np.pi * np.cumsum(f) / SR; x = sum(np.sin(h * ph + .2 * h) / h ** 1.05 for h in range(1, 9)); return lp(x, 2600) * np.minimum(1, t / .03) * np.clip((d + .05 - t) / .07, 0, 1) * v * .15
def run(path):
    U = 60 / 148 / 3; BAR = 12 * U; L = BAR * 4 * len(FAST); N = int((L + 4) * SR); dry, wet = np.zeros((2, N)), np.zeros((2, N)); T = 0.
    for k, (mel, ch, lev) in enumerate(FAST):
        if mel:
            q = T
            for m, n in mel:
                if m: s = horn(m - 12, n * U * .96, 1.1); put(dry, s, q, -.08); put(wet, s, q, -.08, .9); w = wood(m, n * U * .96, 1.1 if lev == 3 else .75); put(dry, w, q, .25); put(wet, w, q, .25, .8); (lev >= 2) and put(wet, horn(m - 12 - (3 if m % 12 in (2, 4, 7, 9) else 4), n * U * .95, .5), q, .4)
                q += n * U
        for b, c in enumerate(ch.split()):
            lo, v = CF[c]; lo = lo + 12 if lo < 31 else lo; t = T + b * BAR
            for e in range(12): a = 1.6 if e % 3 == 0 else .95; m = (v[0], v[1], v[2], v[1], v[2], v[0] + 12, v[2], v[1], v[2], v[0], v[1], v[2])[e]; s = saw(m, U * .9, a, 1900); put(dry, s, t + e * U, -.55); put(dry, saw(m + 12, U * .8, a * .45, 2600), t + e * U, .55); put(wet, s, t + e * U, 0, .25)
            for e in (0, 2, 3, 5, 6, 8, 9, 11): put(dry, saw(lo, U * (1.7 if e % 3 == 0 else .9), 1.3 if e % 3 == 0 else .8, 620), t + e * U); (e % 3 == 0) and put(dry, low(lo, 2.4 * U, .34), t + e * U)
            for e, v_ in ((0, 1.), (2, .55), (6, .9), (8, .5)): put(dry, boom(v_), t + e * U); put(wet, boom(v_), t + e * U, 0, .18)          # his heartbeat, big now
            for e in (3, 9): (lev or k == 7) and (put(dry, snap(1.), t + e * U, .1), put(wet, snap(.8), t + e * U, .1, .5))
            if b == 3 or lev in (0, 4): [put(dry, tom(.5 + .06 * e, 150 - 7 * e), t + e * U, -.6 + .1 * e) for e in range(12) if e >= (6 if b == 3 else 9)]
            [put(dry, shaker(.9 if e % 3 == 2 else .5), t + e * U, .45, .4) for e in range(12)]
            if lev == 3: [put(wet, kal(m_ + 12, .5), t + e * U, .6) for e, m_ in zip((0, 2, 4, 6, 8, 10), (v[2], v[0] + 12, v[1] + 12, v[2], v[1] + 12, v[0] + 12))]
        T += 4 * BAR
    return master(path, dry, wet, L, N, .26, 1.5, .62)
def master(path, dry, wet, L, N, g, drive, peak):
    out = np.zeros((2, N)); R2 = np.random.default_rng(5)
    for c in (0, 1): ir = R2.standard_normal(int(2.0 * SR)) * np.exp(-np.arange(int(2.0 * SR)) / SR * 3.2); ir = lp(ir, 5200); ir /= np.sqrt((ir ** 2).sum()); out[c] = dry[c] + g * sosfilt(butter(2, 200, 'high', fs=SR, output='sos'), fftconvolve(wet[c], ir)[:N])
    n = int(L * SR); out[:, :N - n] += out[:, n:]; out = out[:, :n]; out = np.tanh(out / np.abs(out).max() * drive); out *= peak / np.abs(out).max(); w = tempfile.mktemp('.wav'); f = wave.open(w, 'wb'); f.setnchannels(2); f.setsampwidth(2); f.setframerate(SR); f.writeframes((out.T * 32000).astype('<i2').tobytes()); f.close(); subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-i', w, '-c:a', 'libvorbis', '-q:a', '5', path], check=True); print(round(L, 1), 's'); return w
if __name__ == '__main__': o = sys.argv[1]; song(os.path.join(o, 'HeruStarlight.ogg')); run(os.path.join(o, 'HeruRun.ogg'))
