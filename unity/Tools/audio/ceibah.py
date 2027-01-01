# LEVEL 5 (P, Dec 31, 2026, 10:14 pm: yes to both songs, "also let's make the heartbeat Flex's heartbeat").
#   CeibahClimb.ogg  the climb: a harp and a woman's humming, slow, 60 beats a minute. No heartbeat in it
#   FlexHeart.wav    ONE beat of his heart (lub-dub, 1 s). The game plays it: once a second when calm, which is exactly in time with the song, faster in danger
#   Misteriosa.ogg   the fight. In the middle the drums stop and the same humming tune comes back: they are family
# Usage: python3 ceibah.py <Music folder> <sound folder>
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from heru import *
M1 = [(65, 2), (69, 2), (72, 4), (70, 2), (69, 2), (67, 4), (69, 2), (72, 2), (77, 4), (76, 2), (74, 6)]
M2 = [(74, 2), (72, 2), (70, 4), (72, 3), (69, 5), (70, 2), (69, 2), (67, 2), (65, 2), (67, 6), (0, 2)]
M3 = [(77, 3), (76, 1), (74, 4), (72, 3), (74, 1), (69, 4), (70, 3), (72, 1), (74, 2), (77, 2), (72, 6), (0, 2)]
M4 = [(70, 2), (74, 2), (72, 2), (70, 2), (69, 2), (67, 4), (64, 2), (65, 12), (0, 4)]
CC = {'F': (41, (57, 60, 65, 69)), 'C/E': (40, (55, 60, 64, 67)), 'Dm': (38, (57, 62, 65, 69)), 'Bb': (34, (58, 62, 65, 69)), 'Gm': (43, (58, 62, 67, 70)), 'F/A': (33, (57, 60, 65, 69)), 'C': (36, (55, 60, 64, 67)), 'C7': (36, (58, 60, 64, 67)), 'Am': (33, (57, 60, 64, 69))}
P1, P2, P3, P4 = 'F C/E Dm Bb', 'Gm F/A Bb C', 'Dm Am Bb F', 'Gm C7 F F'
CLIMB = [(None, P1, 0), (M1, P1, 1), (M2, P2, 1), (M3, P3, 2), (M4, P4, 2), (M1, P1, 3), (M4, P4, 3)]
def hum(m, d, v=1., open_=0.):
    """a woman humming with closed lips; open_ lets a little 'ah' in"""
    t = t_(d + .35); vib = np.clip((t - .35) / .6, 0, 1); f = mf(m) * (1 + .0065 * np.sin(2 * np.pi * 4.9 * t + m) * vib) * (1 - .022 * np.exp(-t * 16)); ph = 2 * np.pi * np.cumsum(f) / SR; x = 0
    for h in range(1, 12):
        q = mf(m) * h; g = np.exp(-((q - 300) / 260) ** 2) * 1.0 + .22 * np.exp(-((q - 1000) / 260) ** 2) + .07 * np.exp(-((q - 2500) / 500) ** 2) + open_ * (.7 * np.exp(-((q - 760) / 240) ** 2) + .4 * np.exp(-((q - 1250) / 260) ** 2) + .12 * np.exp(-((q - 2850) / 500) ** 2)); x = x + np.sin(h * ph + h * .7) * (g + .10 / h ** 2)
    x = x + .018 * bp(rng.standard_normal(len(t)), 900, 5200); return x * np.minimum(1, t / .13) ** 1.4 * np.clip((d + .35 - t) / .38, 0, 1) * (.82 + .18 * np.sin(np.pi * np.minimum(1, t / d))) * v * .20
def harp(m, v=1.): t = t_(3.2); f = mf(m); k = 1.1 + (m - 50) * .035; return att(sum(np.sin(2 * np.pi * f * h * (1 + .00022 * h * h) * t) * np.exp(-t * k * (1 + .55 * (h - 1))) / h ** 1.15 for h in range(1, 8)) + .05 * lp(rng.standard_normal(len(t)), 3000) * np.exp(-t * 80), .003) * np.clip((3.2 - t) / .4, 0, 1) * v * .24
def cello(m, d, v=1.): t = t_(d + .5); f = mf(m) * (1 + .003 * np.sin(2 * np.pi * 4.6 * t) * np.clip((t - .5) / .6, 0, 1)); ph = 2 * np.pi * np.cumsum(f) / SR; x = sum(np.sin(h * ph + h) / h ** 1.25 for h in range(1, 10)); return lp(x, 900) * np.minimum(1, t / .35) * np.clip((d + .5 - t) / .5, 0, 1) * v * .13
def heart(v=1., pitch=1.):
    t = t_(1.0); th = lambda at, f, g, k: np.where(t >= at, np.sin(2 * np.pi * f * pitch * (t - at) + 5.0 * (1 - np.exp(-(t - at) * 42))) * np.exp(-np.maximum(0, t - at) * k) * np.minimum(1, np.maximum(0, t - at) / .006), 0) * g
    x = th(0, 47, 1., 15) + th(.27, 58, .62, 19); x = x + .22 * (th(0, 94, 1., 24) + th(.27, 116, .6, 28)); return x * v * .55          # a little of the octave, so that small phone speakers play it too
def climb(path):
    U = .5; BAR = 8 * U; L = BAR * 4 * len(CLIMB); N = int((L + 5) * SR); dry, wet = np.zeros((2, N)), np.zeros((2, N)); T = 0.; r = np.random.default_rng(3)
    for k, (mel, ch, lev) in enumerate(CLIMB):
        if mel:
            assert sum(n for _, n in mel) == 32, k; q = T
            for m, n in mel:
                if m:
                    if lev != 2: s = hum(m, n * U * .97, 1.05, .25 if lev == 3 else .08); put(dry, s, q, .05, .9); put(wet, s, q, .05, 1.3)
                    else: s = harp(m + 12, .95); put(dry, s, q, .2); put(wet, s, q, .2, 1.1); s = hum(m - 12 + (12 if m < 70 else 0), n * U * .96, .5); put(wet, s, q, -.4, 1.1)
                    if lev == 3: s = harp(m + 12, .42); put(wet, s, q + .02, -.45, 1.2); s = hum(m - (3 if m % 12 in (0, 5, 10) else 4) + (1 if m % 12 in (4, 9) else 0), n * U * .95, .42); put(wet, s, q + .03, .5, 1.)
                q += n * U
        for b, c in enumerate(ch.split()):
            lo, v = CC[c]; t = T + b * BAR; seq = [v[0], v[1], v[2], v[3], v[2] + 12 if b % 2 else v[1] + 12, v[3], v[2], v[1]]
            for e, m in enumerate(seq):
                if lev == 0 and e in (5, 7): continue
                s = harp(m, (.62 if e % 4 == 0 else .42) * r.uniform(.9, 1.1)); p = -.45 + .12 * e; at = t + e * U + r.uniform(0, .010); put(dry, s, at, p); put(wet, s, at, p, .6)
            s = harp(lo if lo >= 36 else lo + 12, .8); put(dry, s, t); s = cello(lo + 12 if lo < 40 else lo, BAR, .9 if lev else .6); put(dry, s, t, -.15); put(wet, s, t, -.15, .4)
            for side in (-1, 1): s = warm([v[1], v[2], v[3]], BAR, (.45, .8, 1., 1.25)[lev], side); put(dry, s, t, side * .7, .7); put(wet, s, t, side * .7, .7)
            if lev == 3: s = cello(v[2], BAR * .96, .55); put(dry, s, t, .35); put(wet, s, t, .35, .5)
        T += 4 * BAR
    return master(path, dry, wet, L, N, .34, 1.02, .58), L
# ---- the fight
CB = {'Dm': (38, (57, 62, 65)), 'Bb': (34, (58, 62, 65)), 'Gm': (31, (55, 58, 62)), 'A': (33, (57, 61, 64)), 'C': (36, (55, 60, 64)), 'F': (41, (57, 60, 65)), 'C/E': (40, (55, 60, 64))}
HA = [(74, 3), (77, 1), (76, 2), (74, 1), (73, 1), (74, 3), (70, 1), (77, 2), (74, 2), (79, 3), (77, 1), (76, 1), (74, 1), (70, 2), (73, 2), (76, 2), (81, 4)]
HB = [(77, 2), (74, 2), (79, 2), (76, 2), (81, 3), (79, 1), (77, 4), (77, 2), (74, 2), (79, 2), (76, 2), (73, 2), (76, 1), (79, 1), (81, 4)]
HS = HA[:5] + HA[-3:]          # the short way in: straight to her tune (P, 10:25 pm: "it's too long for the second part to kick in which that's the best part")
HUM = (M1, 'F F C/E C/E Dm Dm Bb Bb', 'slow'); A_, B_ = 'Dm Dm Bb Bb Gm Gm A A', 'Bb C Dm Dm Bb C A A'
FIGHT = [(None, 'Dm Dm Bb A', 'hoot'), (HS, 'Dm Dm A A', 'full'), HUM, (HA, A_, 'big'), (HB, B_, 'big'), HUM, (HA, A_, 'big'), (HB, B_, 'full')]
def choir(ms, d, v=1.):
    t = t_(d + .12); x = 0
    for m in ms:
        for q in (-.09, .02, .10): x = x + 2 * ((t * mf(m) * 2 ** (q / 12) * (1 + .0) + .31 * m + q) % 1) - 1
    x = bp(x, 560, 840) * 1.2 + bp(x, 1000, 1350) * .8 + bp(x, 2500, 3100) * .35 + lp(x, 420) * .25; return x * np.minimum(1, t / .05) * np.clip((d + .12 - t) / .14, 0, 1) * v * .085
def hoot(m, d, v=1.): t = t_(d + .1); f = mf(m) * (1 + .05 * np.exp(-t * 14) - .035 * np.clip((t - d * .6) / (d * .5), 0, 1)); ph = 2 * np.pi * np.cumsum(f) / SR; return (np.sin(ph) + .28 * np.sin(2 * ph) + .08 * np.sin(3 * ph) + .07 * bp(rng.standard_normal(len(t)), 300, 1400)) * np.minimum(1, t / .05) * np.clip((d + .1 - t) / .18, 0, 1) * v * .30
def fight(path):
    Q = 60 / 152; S16 = Q / 4; BAR = 4 * Q; L = BAR * sum(len(c.split()) for _, c, _ in FIGHT); N = int((L + 4) * SR); dry, wet = np.zeros((2, N)), np.zeros((2, N)); T = 0.
    for k, (mel, ch, kind) in enumerate(FIGHT):
        big = kind == 'big'; slow = kind == 'slow'
        if mel:
            assert sum(n for _, n in mel) == 4 * len(ch.split()), k; q = T
            for m, n in mel:
                d = n * Q
                if slow: s = hum(m, d * .97, 1.0, .3); put(dry, s, q, 0, .9); put(wet, s, q, 0, 1.3)
                else:
                    s = horn(m - 12, d * .95, 1.15); put(dry, s, q, -.12); put(wet, s, q, -.12, .9); s = horn(m, d * .93, .45); put(dry, s, q, .25)
                    if big: s = choir([m, m - 12], d * .95, 1.0); put(dry, s, q, .1, .8); put(wet, s, q, .1, .9); s = saw(m, d * .95, 1.1, 3800, .02); put(dry, s, q, .45)
                q += d
        if kind == 'hoot':
            for b in range(0, len(ch.split()), 2):
                for at, m, d in ((0, 62, .55), (.75, 62, .30), (1.25, 62 if b != 2 else 65, 1.5)): s = hoot(m, d * Q * 1.1, 1.05); put(dry, s, T + b * BAR + at * Q, 0); put(wet, s, T + b * BAR + at * Q, 0, 1.3)
        for b, c in enumerate(ch.split()):
            lo, v = CB[c]; lo = lo + 12 if lo < 33 else lo; t = T + b * BAR
            if slow:          # nothing but her voice, the harp and a heart; at the end it all comes back
                for e, m in enumerate((v[0], v[1], v[2], v[1]) if b % 2 == 0 else (v[1] + 12, v[2], v[1], v[0])): s = harp(m, .75); put(dry, s, t + e * Q, -.35 + .2 * e); put(wet, s, t + e * Q, 0, .6)
                for side in (-1, 1): put(dry, warm([v[0], v[1], v[2]], BAR, 1.0, side), t, side * .7)
                s = cello(lo + 12 if lo < 38 else lo, BAR, .8); put(dry, s, t)
                for e in (0, 2): put(dry, heart(.9)[:int(.9 * SR)], t + e * Q)
                if b >= 6: [put(dry, tom(.16 + .05 * (e + 16 * (b - 6)) * .55, 105 + 2 * e), t + e * S16, -.5 + .06 * e) for e in range(16) if b == 7 or e % 2 == 0]
                continue
            acc = (0, 3, 6, 8, 11, 14); pat = (0, 0, 2, 0, 1, 0, 2, 0, 0, 0, 2, 0, 1, 2, 1, 0)
            for e in range(16):
                a = 1.55 if e in acc else .8; m = (v[0] - 12, v[1] - 12, v[2] - 12)[pat[e]]; s = saw(m, S16 * .95, a, 1700 if kind == 'hoot' else 2300); put(dry, s, t + e * S16, -.5); put(dry, saw(m + 12, S16 * .85, a * .5, 3000), t + e * S16, .5); (e in acc) and put(wet, s, t + e * S16, 0, .3)
                put(dry, shaker(.8 if e % 4 == 2 else .35), t + e * S16, .4, .35)
            for e in acc: put(dry, saw(lo, S16 * 1.9, 1.4, 560), t + e * S16); put(dry, low(lo, S16 * 2.6, .34), t + e * S16)
            for e, g in ((0, 1.), (3, .6), (8, .9), (11, .6)) + (((14, .5),) if b % 2 else ()): put(dry, boom(g), t + e * S16); put(wet, boom(g), t + e * S16, 0, .2)
            if kind != 'hoot' or b >= 2: [(put(dry, snap(1.), t + e * S16, .1), put(wet, snap(.8), t + e * S16, .1, .5)) for e in (4, 12)]
            if b % 4 == 3: [put(dry, tom(.45 + .05 * (e - 8), 165 - 8 * (e - 8)), t + e * S16, -.5 + .12 * (e - 8)) for e in range(8, 16)]
            if big or kind == 'full' and b % 2 == 0: s = choir([v[0], v[1], v[2]], Q * (3.6 if big else 1.2), .62 if big else .7); put(dry, s, t, -.2, .7); put(wet, s, t, -.2, 1.)
            if big: [put(dry, saw((v[2] + 12, v[1] + 12, v[0] + 12, v[1] + 12)[e % 4], S16 * .9, .75, 4200), t + e * S16, .65) for e in range(16)]
        T += len(ch.split()) * BAR
    return master(path, dry, wet, L, N, .25, 1.5, .62), L
if __name__ == '__main__':
    o, sfx = sys.argv[1:3]; a, _ = climb(os.path.join(o, 'CeibahClimb.ogg')); b, _ = fight(os.path.join(o, 'Misteriosa.ogg')); h = heart(1.5); w = tempfile.mktemp('.wav'); f = wave.open(w, 'wb'); f.setnchannels(1); f.setsampwidth(2); f.setframerate(SR); f.writeframes((np.clip(h / np.abs(h).max() * .8, -1, 1) * 32000).astype('<i2').tobytes()); f.close(); __import__('shutil').copy(w, os.path.join(sfx, 'FlexHeart.wav'))
    print(a, b, w)
