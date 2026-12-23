# Earth realm: what is only for the night (steps 9 and 10 of the final plan). Run after life.py (build.sh does it); safe to run again.
#   the dry waterfall: a cliff, a pool and an empty stream are cut into the land; plants and rocks in the way are taken out
#   night (in EarthLayout.json): where the forest folk sit, the note on its post, flowers that sleep, and the inside of the Secret Grove
import json, math, struct, random
from land_io import *
from places import *
f = OUT + '/EarthLayout.json'; L = json.load(open(f)); PLj = json.load(open(WORK + '/plants.json')); PL = PLj['plants']; sm = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(np.clip((x - a) / (b - a), 0, 1)); hyp = lambda a, b: math.hypot(a[0] - b[0], a[1] - b[1])
# ---- the cliff. Its own directions: t = into the hill, s = across
FX, FZ, YAW, RIM, HIGH = -146.0, 280.6, 300.0, 4.6, 33.0; U = (math.sin(math.radians(YAW)), math.cos(math.radians(YAW))); S_ = (U[1], -U[0])
Z, X = np.mgrid[0:N, 0:N] * G - HALF; T = (X - FX) * U[0] + (Z - FZ) * U[1]; S = (X - FX) * S_[0] + (Z - FZ) * S_[1]; world = lambda s, t: (FX + U[0] * t + S_[0] * s, FZ + U[1] * t + S_[1] * s)
H0 = H.copy(); k = (1 - sm(12, 21, np.abs(S))) * (1 - sm(27, 38, -T)) * (T < 5.0); H = H * (1 - k) + RIM * k                            # flat in front
kb = (1 - sm(13, 24, np.abs(S))) * (T >= 5.0) * (1 - sm(26, 40, T)); H = np.where(kb > 0, H * (1 - kb) + np.maximum(H, RIM + HIGH - .4) * kb, H)      # the hill comes right up to the edge
H -= 1.25 * (1 - sm(7.6, 11.6, np.hypot(S, T + 11))) * (T < 1.2)                                                                  # the pool
way = [world(0, -20), (-128.0, 262.5), (-135.5, 254.0), (-146.0, 247.0), (-158.0, 240.0)]
line = [(p[0], p[1]) for p in bend([(a, b, 0) for a, b in way], 2.0)]
y_end = float(at(H0, *line[-1])) - 1.0; ys = [RIM - 1.25 + (y_end - RIM + 1.25) * (i / (len(line) - 1)) ** 1.3 for i in range(len(line))]
for (x, z), y in zip(line, ys): kk = 1 - sm(1.8, 5.2, np.hypot(X - x, Z - z)); H = np.where(kk > 0, np.minimum(H, H * (1 - kk) + y * kk), H)
np.save(WORK + '/height_night.npy', H.astype(np.float32)); h = lambda x, z: float(at(H[::1], x, z)); hg = lambda x, z: h(x, z)
Hm = H[::2, ::2]; ((np.clip((Hm + 25) / 160, 0, 1) * 65535).round().astype('<u2')).tofile(OUT + '/EarthHeight.bytes')
def zone(x, z, g=0): d = (x - FX, z - FZ); t = d[0] * U[0] + d[1] * U[1]; s = d[0] * S_[0] + d[1] * S_[1]; return abs(s) < 22 + g and -25 - g < t < 27 + g or min(hyp((x, z), q) for q in line) < 5 + g
# ---- the folk, the note, sleeping flowers: flat free ground
def free(x, z, r): return all(hyp((s['x'], s['z']), (x, z)) > s['r'] + r or s['y0'] > h(x, z) + 3 for s in L['solids']) and all(hyp((d['x'], d['z']), (x, z)) > max(d['a'], d['b']) + r or d['y'] > h(x, z) + 6 or d['y'] < h(x, z) - 3 for d in L['decks'])
def flat(x, z, r, most): y = h(x, z); return y > .8 and all(abs(h(x + r * math.cos(a), z + r * math.sin(a)) - y) < most for a in [i * .785 for i in range(8)])
def spot(x0, z0, reach, room, r, most): return next(p for p in sorted(((x0 + a, z0 + b) for a in range(-reach, reach + 1, 2) for b in range(-reach, reach + 1, 2)), key=lambda p: hyp(p, (x0, z0))) if flat(*p, r, most) and free(*p, room))
L['decks'] = [d for d in L['decks'] if 'night' not in d]; L['solids'] = [s for s in L['solids'] if 'night' not in s and not zone(s['x'], s['z'])]; L['decks'] = [d for d in L['decks'] if not (zone(d['x'], d['z']) and d['y'] < 60)]; L['props'] = [p for p in L['props'] if 'night' not in p]
FOLK = spot(-150, -512, 36, 5.2, 4.5, 1.0); NOTE = spot(412, 52, 24, 1.4, 1.2, .6)
BUDS = [spot(*p, 26, 1.3, 1.0, .5) for p in ((-66, -500), (120, -404), (-352, -196), (430, -150), (300, 232), (-262, 318), (70, 372), (-340, -418), (-236, -330))]
print('folk', FOLK, 'note', NOTE, 'buds', BUDS)
R1 = lambda v: round(float(v), 2); sp = lambda p, yaw=0: dict(x=R1(p[0]), z=R1(p[1]), yaw=yaw)
bx, bz = line[len(line) // 2 - 1]; i = len(line) // 2 - 1; by = math.degrees(math.atan2(line[i + 1][0] - line[i - 1][0], line[i + 1][1] - line[i - 1][1]))      # the bridge crosses the stream halfway
L['night'] = dict(cliff=sp((FX, FZ), YAW), rim=RIM, high=HIGH, folk=sp(FOLK), note=sp(NOTE, 20), buds=[sp(p) for p in BUDS], stream=[R1(v) for (x, z) in line for v in (x, h(x, z), z)], bridge=dict(x=R1(bx), z=R1(bz), yaw=R1(by)))
D_ = L['decks']; box = lambda s, t, a, b, y, thick, yaw=YAW, **k: D_.append(dict(kind='box', x=R1(world(s, t)[0]), z=R1(world(s, t)[1]), y=R1(y), a=a, b=b, yaw=yaw, y2=R1(y), bounce=0, thick=thick, night=1, **k))
for s, t, r in ((-.4, -3.6, 1.35), (.7, -6.4, 1.25), (-.6, -9.2, 1.3), (.5, -12.0, 1.25), (-.3, -14.8, 1.3), (.2, -17.6, 1.35)): x, z = world(s, t); D_.append(dict(kind='disc', x=R1(x), z=R1(z), y=RIM + .02, a=r, b=r, yaw=0, y2=RIM + .02, bounce=0, thick=1.6, night=1))
for s in (-9.5, 9.5): box(s, 1.4, 6.6, 2.2, RIM + 9, 12)
box(0, 3.0, 3.4, 1.0, RIM + 9, 12)                                                                                  # the rock on both sides of the doorway
gy = max(h(bx + 5 * math.sin(math.radians(by + 90)), bz + 5 * math.cos(math.radians(by + 90))), h(bx - 5 * math.sin(math.radians(by + 90)), bz - 5 * math.cos(math.radians(by + 90)))); L['night']['bridgeY'] = R1(gy)
for k in range(9): t = (k + .5) / 9; q = -4.5 + 9 * t; D_.append(dict(kind='box', x=R1(bx + q * math.cos(math.radians(by))), z=R1(bz - q * math.sin(math.radians(by))), y=R1(gy + .15 + 1.35 * math.sin(math.pi * t)), a=.56, b=1.2, yaw=R1(by), y2=R1(gy + .15 + 1.35 * math.sin(math.pi * t)), bounce=0, thick=.4, night=1))
D_ += [dict(d, night=1) for d in boxes(GROVE_ROOMS, GROVE)]
gx, gy_, gz = GROVE; D_ += [dict(kind='disc', x=gx + x, z=gz + z, y=gy_ + y, a=r, b=r, yaw=0, y2=gy_ + y, bounce=0, thick=.9, night=1) for x, z, r, y in ((0, 19, 1.05, .65), (-3.5, 27, 5.2, .3), (-3.5, 27, 4.4, .62), (-3.5, 27, 3.3, .95), (-3.5, 27, 1.8, 1.15))]; L['solids'] += [dict(x=gx - 4.1, z=gz + 28, r=.8, y0=gy_, y1=gy_ + 6, night=1), dict(x=gx - 9, z=gz + 20, r=.75, y0=gy_ - .2, y1=gy_ + 1.1, night=1)]
L['solids'] += [dict(x=R1(FOLK[0]), z=R1(FOLK[1]), r=.6, y0=R1(h(*FOLK) - 1), y1=R1(h(*FOLK) + .9), night=1), dict(x=R1(NOTE[0]), z=R1(NOTE[1]), r=.3, y0=R1(h(*NOTE) - 1), y1=R1(h(*NOTE) + 1.8), night=1)] + [dict(x=R1(p[0]), z=R1(p[1]), r=.35, y0=R1(h(*p) - 1), y1=R1(h(*p) + 1.2), night=1) for p in BUDS]
# ---- plants: out of the way, and a few round the pool
near = lambda p: zone(p[0], p[2]) or hyp((p[0], p[2]), FOLK) < 5 or hyp((p[0], p[2]), NOTE) < 1.6
for n in PL:
    if n != 'Moth': PL[n] = [p for p in PL[n] if not near(p)]
rn = random.Random(6)
for n, c, lo, hi, a, b in (('Fern', 26, .9, 1.5, 12.4, 17), ('GlowCluster', 14, .8, 1.5, 12.2, 15), ('Grass', 60, 1, 1.7, 12.6, 21), ('Flowers', 18, 1, 1.5, 13, 20), ('Rock', 12, .7, 1.3, 12.5, 18)):
    for _ in range(c * 6):
        if c <= 0: break
        q, r = rn.uniform(0, 6.283), rn.uniform(a, b); s, t = r * math.cos(q), -11 + r * math.sin(q); x, z = world(s, t)
        if t > -4 or min(hyp((x, z), u) for u in line) < 5 or abs(s) < 3 and t < -14: continue
        PL.setdefault(n, []).append([x, h(x, z) - .1, z, rn.uniform(0, 360), rn.uniform(lo, hi)]); c -= 1
with open(OUT + '/EarthPlants.bytes', 'wb') as o:
    o.write(struct.pack('<i', len(PL)))
    for n, v in PL.items(): o.write(struct.pack('<B', len(n)) + n.encode() + struct.pack('<i', len(v)) + np.array(v, '<f4').tobytes())
json.dump(PLj, open(WORK + '/plants.json', 'w')); json.dump(L, open(f, 'w'), separators=(',', ':'))
print('in front', [round(h(*world(0, t)), 1) for t in (-24, -20, -11, -4, 0, 3, 8, 16, 30)], 'sides', [round(h(*world(s, 3)), 1) for s in (-24, -18, -12, 12, 18, 24)], 'stream', [round(h(x, z), 1) for x, z in line[::3]], 'was', [round(float(at(H0, x, z)), 1) for x, z in line[::3]], 'bridge', bx, bz, by, gy)
