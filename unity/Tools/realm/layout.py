# Earth realm, step 1: where everything stands. Reads land.py's output, writes
#   Resources/Realm/EarthPlants.bytes  every tree, rock, flower, crate... (drawn many at a time)
#   Resources/Realm/EarthLayout.json   areas, landmarks, things you bump into or stand on, lanterns
# Metres, x east, z north, y up. Change numbers here, run build.sh, and Unity picks it up.
import json, math, os, struct, numpy as np
from land_io import *
rng = np.random.default_rng(7)
AREAS = json.load(open(os.path.join(SRC, 'earth_realm.json')))['areas']; C = {a['name']: (a['x'], a['z'], a['radius']) for a in AREAS}
dd = lambda n, x, z: math.hypot(x - C[n][0], z - C[n][1])
h = lambda x, z: float(at(H, x, z))
slope = lambda x, z: math.hypot(h(x + 2, z) - h(x - 2, z), h(x, z + 2) - h(x, z - 2)) / 4
def pd(x, z): j, i = ij(x, z); return float(PD[min(max(j, 0), N - 1), min(max(i, 0), N - 1)])
_n = [rng.uniform(0, 6.28, (6, 2)) for _ in range(4)]
def noise(x, z, size, k=0):
    v = 0
    for m, (a, b) in enumerate(_n[k]): f = 6.28 / size * (1 + .37 * m); v += math.sin(x * f * math.cos(a) + z * f * math.sin(a) + b * 3)
    return v / 6 + .5

plants = {}; solids = []; props = []; decks = []
def put(name, x, z, scale=1.0, yaw=None, y=None, sink=0.12):
    y = h(x, z) - sink if y is None else y; plants.setdefault(name, []).append((x, y, z, rng.uniform(0, 360) if yaw is None else yaw, scale))
def solid(x, z, r, y0, y1): solids.append(dict(x=round(x, 2), z=round(z, 2), r=round(r, 2), y0=round(y0, 2), y1=round(y1, 2)))
def prop(name, x, z, y=None, yaw=0, scale=1.0): props.append(dict(name=name, x=round(x, 2), y=round(h(x, z) if y is None else y, 2), z=round(z, 2), yaw=yaw, scale=scale))
def disc(x, z, r, y, bounce=0, thick=1.0): decks.append(dict(kind='disc', x=round(x, 2), z=round(z, 2), y=round(y, 2), a=round(r, 2), b=round(r, 2), yaw=0, y2=round(y, 2), bounce=bounce, thick=thick))
def box(x, z, w, l, y, yaw=0, y2=None, thick=1.0): decks.append(dict(kind='box', x=round(x, 2), z=round(z, 2), y=round(y, 2), a=round(w / 2, 2), b=round(l / 2, 2), yaw=round(yaw, 2), y2=round(y if y2 is None else y2, 2), bounce=0, thick=thick))
def wall(x, z, w, l, y0, y1, yaw=0): decks.append(dict(kind='box', x=round(x, 2), z=round(z, 2), y=round(y1, 2), a=round(w / 2, 2), b=round(l / 2, 2), yaw=round(yaw, 2), y2=round(y1, 2), bounce=0, thick=round(y1 - y0, 2)))

# ---------------------------------------------------------------- landmarks
mx, mz, _ = C['Mossy Trail']; keep = []     # (x, z, r): nothing grows here
hut = [(-128, -470), (-120, -444), (-92, -434), (-64, -450), (-66, -486), (-104, -508)]
for i, (x, z) in enumerate(hut): yaw = round(math.degrees(math.atan2(-98 - x, -470 - z)) + 180, 1); prop('HutRed' if i % 2 == 0 else 'HutGreen', x, z, yaw=yaw); g = h(x, z); solid(x, z, 2.5, g + 1.2, g + 5.6); keep.append((x, z, 6))
keep.append((-98, -470, 15)); prop('Pond', -98, -470, y=7.35)
prop('ShopStall', -82, -500, yaw=200); solid(-82, -500, 2.2, 8, 12); keep.append((-82, -500, 5))
prop('CaveMouth', -395, -204, y=8.6, yaw=0); keep += [(-395, -214, 16)]
for a in range(-80, 81, 20): x, z = -395 + 9.4 * math.sin(math.radians(a)), -206 + 6 * math.cos(math.radians(a)); solid(x, z, 2.2, 5, 22)
prop('GiantTree', -292, 357, y=109.4); keep.append((-292, 357, 22)); solid(-292, 357, 9.0, 100, 176); solid(-292, 357, 5.5, 176, 196)
for a, y, d, r in ((20, 128, 15, 4.2), (140, 141, 16, 4.6), (255, 153, 15, 4.2), (330, 165, 14, 4.0), (80, 184, 10, 6.0)):      # nests on the branches: places to land
    x, z = -292 + d * math.sin(math.radians(a)), 357 + d * math.cos(math.radians(a)); prop('Nest', x, z, y=y, yaw=a, scale=r / 4); disc(x, z, r * .86, y + .55 * r / 4, thick=1.4)
kx, kz = 330, 325; prop('Castle', kx, kz, y=25); keep.append((kx, kz, 40)); g = 25.0
for i in range(6):
    a, b = math.radians(60 * i), math.radians(60 + 60 * i); x, z, x2, z2 = kx + 30 * math.cos(a), kz + 30 * math.sin(a), kx + 30 * math.cos(b), kz + 30 * math.sin(b); solid(x, z, 3.6, g - 1, g + 13); disc(x, z, 3.4, g + 13, thick=13)
    ang = math.degrees(math.atan2(x2 - x, z2 - z)); mxx, mzz = (x + x2) / 2, (z + z2) / 2
    if i == 4:      # the gate side (south): two pieces and an opening 6 m wide
        for s in (-1, 1): q = .5 + s * .3; wall(x + (x2 - x) * q, z + (z2 - z) * q, 2.4, 12, g - 1, g + 9, ang)
        box(mxx, mzz, 2.4, 6.4, g + 9, ang, thick=2.2)
    else: wall(mxx, mzz, 2.4, 30, g - 1, g + 9, ang)
solid(kx, kz, 7.6, g - 1, g + 32)
box(kx - .9, kz + 23.4, 2.6, 10.2, g, 90, y2=g + 9, thick=3); box(kx + 5.1, kz + 23.6, 3.0, 1.9, g + 9, 90, thick=3)     # stairs up to the wall walk, with a landing
prop('ThornRing', kx, kz, y=25)
for i in range(40):
    a = i / 40 * 6.2832; dz = math.degrees(a)
    if abs((dz - 270 + 180) % 360 - 180) < 9: continue
    solid(kx + 47 * math.cos(a), kz + 47 * math.sin(a), 3.4, g - 1, g + 5.5)
ex, ez = 460, -76; prop('Temple', ex, ez, y=3.8); keep.append((ex, ez, 40)); g = 3.8
for w, l, y in ((30, 26, 1.2), (24, 20, 2.4), (18, 14, 3.6)): wall(ex, ez, w, l, g - 1, g + y)
box(ex, ez - 16.5, 7, 11, g + 3.6, 180, y2=g - .1, thick=4)     # front steps, facing the south path
solid(ex - 5.2, ez + 1, 1.5, g + 3, g + 13); solid(ex + 5.2, ez + 1, 1.5, g + 3, g + 13); wall(ex, ez + 2.2, 9, 2.2, g + 3.6, g + 11.5)
for i in range(12): a = i * math.pi / 6 + .13; x, z = ex + 31 * math.cos(a), ez + 28 * math.sin(a); tall = [6, 10, 8, 10, 3.4, 9][i % 6]; prop('Column', x, z, yaw=i * 37, scale=tall / 8); solid(x, z, 1.15, h(x, z) - 1, h(x, z) + tall)
fx, fz = 265, -379; prop('Boat', fx + 14, fz + 6, y=-2.4, yaw=35); keep.append((fx + 14, fz + 6, 12)); solid(fx + 14, fz + 6, 3.4, -14, 1.2)
bx, bz = -406, -400; prop('SandCastle', bx, bz, y=3.0); keep.append((bx, bz, 16)); solid(bx, bz, 4.6, 2, 15)
for a in range(4): x, z = bx + 9 * math.cos(a * 1.571 + .785), bz + 9 * math.sin(a * 1.571 + .785); solid(x, z, 2.4, 2, 10.5)
for k, (x, z, c) in enumerate(((-438, -425, 'Red'), (-372, -438, 'Blue'), (-446, -385, 'Yellow'), (-392, -362, 'Red'), (-352, -418, 'Yellow'), (-420, -455, 'Blue'))):
    if h(x, z) < .6: continue
    g = h(x, z); prop('Umbrella' + c, x, z, yaw=k * 50); disc(x, z, 3.0, g + 3.5, bounce=13.5, thick=.4); keep.append((x, z, 5))
# the hollow log: a tube you can walk or fly through
A, B = np.array((176., 292.)), np.array((247., 65.)); L = float(np.hypot(*(B - A))); ya, yb = 19.0, 2.2
log = dict(x0=float(A[0]), z0=float(A[1]), y0=ya + 6.2, x1=float(B[0]), z1=float(B[1]), y1=yb + 6.2, inner=7.0, outer=8.6)
prop('HollowLog', float(A[0]), float(A[1]), y=log['y0'], yaw=math.degrees(math.atan2(B[0] - A[0], B[1] - A[1]))); props[-1]['pitch'] = round(math.degrees(math.atan2(ya - yb, L)), 3)
def log_d(x, z): d = (B - A) / L; t = (x - A[0]) * d[0] + (z - A[1]) * d[1]; t = min(max(t, -14), L + 14); return math.hypot(x - A[0] - t * d[0], z - A[1] - t * d[1])
# Old Mossback: hill, sleeping head and Moon Tree are one separate thing, so he can stand up one day
moss = dict(a=146.0, b=162.5, top=44.0, sink=1.2, headZ=-196.0, headA=26.0, headB=38.0, headTop=9.5)
def shell(x, z): q = 1 - (x / moss['a']) ** 2 - (z / moss['b']) ** 2; return -9e9 if q <= 0 else moss['top'] * q ** .85 * 1.0 - moss['sink']
def head(x, z): q = 1 - (x / moss['headA']) ** 2 - ((z - moss['headZ']) / moss['headB']) ** 2; return -9e9 if q <= 0 else (moss['headTop'] + 1.5) * q ** .6 - 1.5
hill = lambda x, z: max(shell(x, z), head(x, z))
prop('Mossback', 0, 0, y=0); prop('MoonTree', 0, 0, y=shell(0, 0) - .5); solid(0, 0, 5.5, 30, 74); solid(0, 0, 3, 74, 86)
for i in range(5): a = math.radians(-90 + 72 * i); x, z = 16 * math.cos(a), 16 * math.sin(a); prop('Socket', x, z, y=shell(x, z) - .15); solid(x, z, 1.1, 30, shell(x, z) + 1.7)
isles = json.load(open(os.path.join(SRC, 'earth_realm.json')))['skyIslands']
for i, s in enumerate(isles):
    r = s['radius']; prop('SkyIsle', s['x'], s['z'], y=s['y'], yaw=i * 77, scale=r / 50); disc(s['x'], s['z'], r * .93, s['y'], thick=r * .28)
    for k in range(int(r / 4.2)):
        a, q = rng.uniform(0, 6.28), r * math.sqrt(rng.uniform(.02, .6)); x, z = s['x'] + q * math.cos(a), s['z'] + q * math.sin(a); n = ['Oak', 'Pine', 'OakLight'][k % 3]; sc = rng.uniform(.6, .95); put(n, x, z, sc, y=s['y'] - .1); solid(x, z, .5 * sc, s['y'], s['y'] + 8 * sc)
    for k in range(int(r * 1.2)): a, q = rng.uniform(0, 6.28), r * .88 * math.sqrt(rng.uniform(0, 1)); put('Grass' if k % 4 else 'Flowers', s['x'] + q * math.cos(a), s['z'] + q * math.sin(a), rng.uniform(1, 1.6), y=s['y'] - .05)

# ---------------------------------------------------------------- lily pads: stepping stones over to Mossback from three shores
def hop(x0, z0, x1, z1, n):
    for i in range(n): t = i / (n - 1); x, z = x0 + (x1 - x0) * t + math.sin(i * 2.4) * 1.6, z0 + (z1 - z0) * t + math.cos(i * 1.9) * 1.6; s = 2.1; put('LilyPad', x, z, s, y=.05); disc(x, z, 1.75 * s, .22, thick=.4)
hop(-214, -30, -146, -18, 13); hop(60, 226, 40, 156, 13); hop(222, 40, 146, 28, 14)

# ---------------------------------------------------------------- big mushrooms you can bounce on
hx, hz, hr = C['Glowshroom Caves']; col = ['ShroomViolet', 'ShroomCyan', 'ShroomPink']; big = []
def shroom(x, z, s, c):
    g = h(x, z); put(c, x, z, s, sink=.3); solid(x, z, .95 * s, g - 1, g + 8.8 * s); disc(x, z, 4.6 * s, g + 10.7 * s, bounce=min(20, 11 + 4 * s), thick=2.6 * s); big.append((x, z, 5.5 * s))
for i, (x, z, s) in enumerate(((-478, -8, 2.0), (-358, -22, 1.9), (-494, -178, 2.2), (-436, -66, 1.7), (-424, -150, 2.0), (-456, -112, 1.4), (-352, -212, 1.0), (-540, -112, 1.3), (-372, -70, .9), (-436, -196, .9), (-505, -60, 1.1))): shroom(x, z, s, col[i % 3])
for _ in range(400):
    a, q = rng.uniform(0, 6.28), hr * 1.05 * math.sqrt(rng.uniform(0, 1)); x, z = hx + q * math.cos(a), hz + q * math.sin(a); s = rng.uniform(.28, .8)
    if h(x, z) < 1.5 or slope(x, z) > .8 or pd(x, z) < 5 + 4 * s or math.hypot(x + 395, z + 214) < 20 or any(math.hypot(x - u, z - v) < r + 6 * s for u, v, r in big): continue
    if len(big) > 46: break
    shroom(x, z, s, col[len(big) % 3])

# ---------------------------------------------------------------- forests: each area has its own trees
TREES = {  # name: (trunk radius, height, crown radius) at scale 1
    'Oak': (.5, 10, 3.6), 'OakLight': (.45, 9, 3.4), 'Pine': (.45, 12.5, 2.8), 'ElderOrange': (1.25, 28, 7.5), 'ElderGold': (1.2, 26, 7.2), 'ElderOlive': (1.3, 30, 7.8), 'Jungle': (.6, 14, 5.2), 'JungleLeaf': (0, 3, 1.8),
    'MoonPurple': (.5, 12, 4.0), 'MoonBlue': (.45, 13.5, 2.9), 'Palm': (.35, 9, 3.6), 'Dead': (.5, 9, 1.6)}
SPOTS = [(60, -360), (-160, -240), (-260, 140), (-460, 140), (-80, 260), (160, 280), (320, -180), (340, 20), (-60, 460), (460, 180)]
grid = {}
def room(x, z, r):
    a, b = int(x // 12), int(z // 12)
    return all(math.hypot(x - u, z - v) >= r + q for i in range(a - 1, a + 2) for j in range(b - 1, b + 2) for u, v, q in grid.get((i, j), ()))
def claim(x, z, r): grid.setdefault((int(x // 12), int(z // 12)), []).append((x, z, r))
def kind(x, z):
    """Which tree grows here, how big, how close together."""
    p = noise(x, z, 60, 1); q = rng.uniform()
    if dd('Old Mossback', x, z) < 1: return None
    if dd('Tropical Beach', x, z) < 150 and h(x, z) < 14: return ('Palm', rng.uniform(.8, 1.3), 7) if q < .5 else None
    if dd('Crab Cove', x, z) < 118 and h(x, z) < 14: return ('Palm', rng.uniform(.8, 1.2), 7) if q < .5 else None
    if dd('Frog Bog', x, z) < 128: return ('Dead', rng.uniform(.7, 1.3), 5) if q < .25 else None
    if dd('Ancient Forest', x, z) < 150 + 30 * p: return (['ElderOrange', 'ElderGold', 'ElderOlive'][int(q * 2.99)], rng.uniform(.85, 1.2), 10.5) if rng.uniform() < .62 else ('OakLight', rng.uniform(.6, .9), 6)
    if dd('Jungle Canopy', x, z) < 175 + 20 * p: return ('Jungle', rng.uniform(.8, 1.3), 6.6) if q < .75 else ('JungleLeaf', rng.uniform(.8, 1.6), 3.2)
    if dd('Enchanted Forest', x, z) < 178 + 25 * p: return ('MoonPurple' if q < .64 else 'MoonBlue', rng.uniform(.75, 1.35), 7.0)
    if dd('Giant Tree Climb', x, z) < 190: return ('Pine' if q < .7 else 'Oak', rng.uniform(1.0, 1.55), 7.6)
    if dd('Glowshroom Caves', x, z) < 125: return ('Pine', rng.uniform(.6, .9), 7) if q < .10 else None
    n = 'Pine' if p > .56 else 'OakLight' if q < .4 else 'Oak'; return (n, rng.uniform(.75, 1.3), 7.4)
view = lambda x, z: x > -170 and x < 40 and z > -440 and z < -230 and abs((x + 98) - (z + 482) * .36) < 34      # from the village you see Mossback and the Moon Tree
count = 0
for _ in range(60000):
    a, q = rng.uniform(0, 6.2832), 640 * math.sqrt(rng.uniform(0, 1)); x, z = q * math.cos(a), q * math.sin(a); y = h(x, z)
    if y < 1.1 or slope(x, z) > .85: continue
    k = kind(x, z)
    if k is None: continue
    n, s, gap = k; r, th, cr = TREES[n]; elder = n.startswith('Elder')
    if pd(x, z) < (3.2 + r * s + (1.5 if elder else 0)) or any(math.hypot(x - u, z - v) < w + r * s + 1.5 for u, v, w in keep) or any(math.hypot(x - u, z - v) < w for u, v, w in big): continue
    if any(math.hypot(x - u, z - v) < 13.5 for u, v in SPOTS) or log_d(x, z) < 13 or (view(x, z) and rng.uniform() < .85): continue
    open_ = noise(x, z, 95, 0); deep = n in ('Oak', 'OakLight', 'Pine') and dd('Giant Tree Climb', x, z) > 190
    if deep and open_ < .40 + .06 * rng.uniform(): continue                                 # meadows
    if not room(x, z, gap * .5): continue
    claim(x, z, gap * .5); put(n, x, z, s, sink=.25); count += 1
    if r > 0: solid(x, z, r * s, y - 1, y + th * s * .8)
print('trees', count)
for _ in range(90):                                    # dead trees standing in the bog, lily pads round them
    a, q = rng.uniform(0, 6.28), 118 * math.sqrt(rng.uniform(.03, 1)); x, z = fx + q * math.cos(a), fz + q * math.sin(a); y = h(x, z)
    if y > -.6 or math.hypot(x - fx - 14, z - fz - 6) < 14 or not room(x, z, 5): continue
    claim(x, z, 5); s = rng.uniform(.9, 1.4); put('Dead', x, z, s, y=max(y, -4) - .2); solid(x, z, .55 * s, -14, max(y, -4) + 7 * s)
pads = 0
for _ in range(9000):
    x, z = rng.uniform(-240, 400), rng.uniform(-500, 240); y = h(x, z); wet = math.hypot(x, z) < 236 or dd('Frog Bog', x, z) < 130
    if not wet or y > -.9 or hill(x, z) > -2 or noise(x, z, 46, 2) < .5 or not room(x, z, 2.2): continue
    s = rng.uniform(.6, 1.9); claim(x, z, 1.9 * s); put('LilyPad' if rng.uniform() < .72 else 'LilyFlower', x, z, s, y=.05); pads += 1
    if s > 1.0: disc(x, z, 1.75 * s, .22, thick=.4)
    if pads > 330: break
for _ in range(1100):                                  # reeds along the water
    x, z = rng.uniform(-260, 420), rng.uniform(-510, 260); y = h(x, z)
    if -1.0 < y < .7 and math.hypot(x, z) < 480 and hill(x, z) < -1 and pd(x, z) > 3 and dd('Crab Cove', x, z) > 120: put('Reeds', x, z, rng.uniform(.8, 1.5))
# Mossback's own trees and flowers
for _ in range(700):
    a, q = rng.uniform(0, 6.28), math.sqrt(rng.uniform(.03, .93)); x, z = moss['a'] * q * math.cos(a), moss['b'] * q * math.sin(a); y = shell(x, z)
    if y < 2 or math.hypot(x, z) < 26 or noise(x, z, 60, 3) < .42 or (abs(x) < 9 and z < 0) or not room(x, z, 4.6): continue
    claim(x, z, 4.6); s = rng.uniform(.6, 1.05); put(['Oak', 'Pine', 'OakLight'][int(rng.uniform(0, 2.99))], x, z, s, y=y - .4); solid(x, z, .5 * s, y - 1, y + 8 * s)
for _ in range(1500):
    a, q = rng.uniform(0, 6.28), math.sqrt(rng.uniform(.01, .95)); x, z = moss['a'] * q * math.cos(a), moss['b'] * q * math.sin(a); put('Grass' if rng.uniform() < .8 else 'Flowers', x, z, rng.uniform(1, 1.6), y=shell(x, z) - .08)

# ---------------------------------------------------------------- small things
def scatter(name, n, ok, lo, hi, gap=1.2, sink=.1, tries=30):
    c = 0
    for _ in range(n * tries):
        a, q = rng.uniform(0, 6.2832), 645 * math.sqrt(rng.uniform(0, 1)); x, z = q * math.cos(a), q * math.sin(a); y = h(x, z)
        if y < .8 or log_d(x, z) < 11 or any(math.hypot(x - u, z - v) < w * .8 for u, v, w in keep) or not ok(x, z, y) or not room(x, z, gap): continue
        claim(x, z, gap); put(name, x, z, rng.uniform(lo, hi), sink=sink); c += 1
        if c >= n: break
    return c
green = lambda x, z: dd('Tropical Beach', x, z) > 140 and dd('Crab Cove', x, z) > 105
scatter('Bush', 1100, lambda x, z, y: green(x, z) and slope(x, z) < .8 and pd(x, z) > 2.6 and dd('Enchanted Forest', x, z) > 170, .7, 1.5, 1.5)
scatter('BushViolet', 260, lambda x, z, y: dd('Enchanted Forest', x, z) < 190 and pd(x, z) > 2.6, .7, 1.4, 1.5)
scatter('BushGold', 200, lambda x, z, y: dd('Ancient Forest', x, z) < 170 and pd(x, z) > 2.6, .7, 1.3, 1.5)
scatter('Fern', 900, lambda x, z, y: green(x, z) and slope(x, z) < .7 and pd(x, z) > 2.2 and noise(x, z, 95, 0) > .45, .8, 1.7, .9)
scatter('Flowers', 1500, lambda x, z, y: green(x, z) and slope(x, z) < .5 and 1.7 < pd(x, z) and noise(x, z, 50, 3) > .5, .9, 1.7, .7)
scatter('GlowCluster', 260, lambda x, z, y: dd('Glowshroom Caves', x, z) < 175 and pd(x, z) > 2, .8, 1.8, .9)
scatter('GlowCluster', 60, lambda x, z, y: dd('Enchanted Forest', x, z) < 170 and pd(x, z) > 2, .7, 1.3, .9)
scatter('Rock', 420, lambda x, z, y: pd(x, z) > 2.4, .6, 1.7, 1.3)
for x, y, z, _, s in plants['Rock']:                      # the knee-high ones stop you, and you can stand on them
    if s >= .9: disc(x, z, .72 * s, y + .78 * s)
for k in (-1, 1): solid(-395 + k * 8.9, -204.4, 2.3, 5, 16); solid(-395 + k * 11.5, -200.8, 2.7, 5, 16)      # the cave mouth's two sides
scatter('Shells', 90, lambda x, z, y: y < 6 and (dd('Tropical Beach', x, z) < 135 or dd('Crab Cove', x, z) < 100), .8, 1.5, .8)
n0 = len(plants['Rock'])
scatter('Boulder', 170, lambda x, z, y: pd(x, z) > 5 and all(math.hypot(x - u, z - v) > 15 for u, v in SPOTS), .7, 1.7, 3.0, sink=.4)
for i in range(22): a = i / 22 * 6.283; x, z = 508 + 52 * math.cos(a), -352 + 46 * math.sin(a); put('Boulder', x, z, rng.uniform(1.6, 2.6), y=max(h(x, z), -2.5) - .3) if not (100 < math.degrees(a) < 170) else None   # Crab Cove's rock ring
for x, y, z, _, s in plants['Boulder']: solid(x, z, 2.1 * s, y - 2, y + 2.5 * s); disc(x, z, 1.7 * s, y + 2.45 * s, thick=2)
for i, (u, v) in enumerate(SPOTS):                     # cover for the Light Drops to come
    for k in range(6): a = k * 1.047 + i; x, z = u + 9.5 * math.cos(a), v + 9.5 * math.sin(a); put('Boulder', x, z, .55); solid(x, z, 1.2, h(x, z) - 1, h(x, z) + 1.4)
scatter('Grass', 9000, lambda x, z, y: green(x, z) and slope(x, z) < .75 and pd(x, z) > 1.4 and (pd(x, z) < 34 or noise(x, z, 40, 2) > .52), .9, 1.8, .55, tries=12)

# ---------------------------------------------------------------- things to shoot open
breaks = []
def brk(name, x, z, s=1.0): put(name, x, z, s, sink=.02 if name != 'RottenLog' else .1); breaks.append(name)
for x, z in ((-108, -458), (-110, -456.4), (-84, -458), (-76, -470), (-118, -492), (-91, -506)): brk('Crate', x, z)
for x, z in ((-106, -457), (-86, -460), (-74, -472), (-116, -494)): brk('Pot', x, z)
for p in PATHS:
    q = p['pts']
    for i in range(12, len(q) - 8, 13):
        x, _, z = q[i][0], q[i][2], q[i][1]; tx, tz = q[i + 1][0] - q[i - 1][0], q[i + 1][1] - q[i - 1][1]; m = math.hypot(tx, tz) or 1; s = 1 if rng.uniform() < .5 else -1; e = rng.uniform(4, 6.5); X_, Z_ = x - tz / m * s * e, z + tx / m * s * e
        if h(X_, Z_) < .8 or slope(X_, Z_) > .5 or not room(X_, Z_, 1.4): continue
        claim(X_, Z_, 1.4); n = ['Crate', 'Puffball', 'RottenLog', 'Pot'][int(rng.uniform(0, 3.99))]
        if n == 'Puffball' and dd('Tropical Beach', X_, Z_) < 140: n = 'Crate'
        brk(n, X_, Z_)
        if n in ('Crate', 'Pot'): brk(n, X_ + 1.5, Z_ + .8, .85)
for a in ('Glowshroom Caves', 'Enchanted Forest', 'Ancient Forest', 'Jungle Canopy', 'Tropical Beach', 'Crab Cove', 'Giant Tree Climb'):
    c = 0
    while c < 7:
        u, q = rng.uniform(0, 6.28), C[a][2] * .85 * math.sqrt(rng.uniform(.05, 1)); x, z = C[a][0] + q * math.cos(u), C[a][1] + q * math.sin(u)
        if h(x, z) < 1 or slope(x, z) > .5 or not room(x, z, 1.4) or any(math.hypot(x - i, z - j) < w * .8 for i, j, w in keep): c += .02; continue
        claim(x, z, 1.4); brk('Puffball' if a in ('Glowshroom Caves', 'Enchanted Forest') and rng.uniform() < .6 else ['Crate', 'Pot', 'RottenLog'][int(rng.uniform(0, 2.99))], x, z); c += 1

# ---------------------------------------------------------------- water that falls, jellyfish, moths to collect
falls = []
def fall(pts, w): falls.append(dict(w=w, p=[round(v, 2) for q in pts for v in q]))
fp = [(-268 + 58 * t, 288 - 62 * t) for t in np.linspace(0, 1, 30)]; fall([(x, max(h(x, z), 0) + .55, z) for x, z in fp], 9.0)       # River Rapids: from the Giant Tree's cliff down to the lake
for i, s in enumerate(isles): a = 2.2 + i * 1.3; q = s['radius'] * .985; x, z, u, v = s['x'] + q * math.cos(a), s['z'] + q * math.sin(a), math.cos(a), math.sin(a); fall([(x - u * 5, s['y'] + .25, z - v * 5), (x, s['y'] + .15, z), (x + u * 1.2, s['y'] - 3, z + v * 1.2)] + [(x + u * 1.7, s['y'] - 3 - 9 * k, z + v * 1.7) for k in range(1, 6)], 2.2 + s['radius'] / 30)
for _ in range(70):
    a, q = rng.uniform(0, 6.28), 105 * math.sqrt(rng.uniform(0, 1)); x, z = fx + q * math.cos(a), fz + q * math.sin(a)
    if h(x, z) < -4: put('Jelly', x, z, rng.uniform(.8, 1.7), y=rng.uniform(-3.4, -1.1))
def moth(x, y, z): put('Moth', x, z, 1.0, y=y)
for p in PATHS:                                        # little rows along the paths, for Flex
    q = p['pts']
    for i in range(20, len(q) - 14, 34):
        for k in range(4): x, z, y = q[i + k * 2]; moth(x, max(h(x, z), y) + 1.1, z)
for i in range(16):                                    # arcs in the sky, for Nyx
    a, r, y0 = i * 2.399, 130 + 28 * (i % 15), 38 + 11 * (i % 7)
    for k in range(6): b = a + k * 13 / r; x, z = r * math.cos(b), r * math.sin(b); moth(x, max(y0, h(x, z) + 26) + 5 * math.sin(k * .63), z)
for k in range(12): t = (k + .5) / 12; x, z = A + (B - A) * t; moth(x + 2.2 * math.sin(k * 1.4), log['y0'] + (log['y1'] - log['y0']) * t + 1.4 * math.cos(k * 1.4), z)      # through the hollow log

from places import TRAILS, bend                        # last, so the numbers of the older moths (they are in players' saves) stay the same
for pts in TRAILS.values():
    for x, y, z in bend(pts, 11)[:-1]: moth(x, max(y, h(x, z) + 6), z)

# ---------------------------------------------------------------- lanterns: one in every area, where the path arrives
LAN = {'Mossy Trail': (-108, -487), 'Frog Bog': (146, -377), 'Glowshroom Caves': (-386, -230), 'Enchanted Forest': (454, -117), 'Jungle Canopy': (324, 258), 'Giant Tree Climb': (-280, 334), 'Ancient Forest': (44, 351), 'Tropical Beach': (-368, -399), 'Crab Cove': (465, -258), 'Old Mossback': (7, -24)}
areas = []
for a in AREAS:
    x, z = LAN[a['name']]; y = hill(x, z) if a['name'] == 'Old Mossback' else h(x, z); areas.append(dict(name=a['name'], x=a['x'], z=a['z'], r=a['radius'], lx=x, ly=round(y, 2), lz=z)); solid(x, z, .3, y - 1, y + 3)
areas.append(dict(name='Treetop Sky Race', x=isles[0]['x'], z=isles[0]['z'], r=68, lx=isles[0]['x'], ly=isles[0]['y'], lz=isles[0]['z'] - 30, minY=85))
START = dict(x=-98, z=-489, yaw=11)
bad = [s for s in solids if math.hypot(s['x'] - START['x'], s['z'] - START['z']) < s['r'] + 1.5]; assert not bad, bad
os.makedirs(OUT, exist_ok=True)
# A clear meadow for the cargo ship: 34 x 20 m, nothing tall in it.
from places import SHIP_SPOT
INSHIP = lambda x, z, g=0: abs(x - SHIP_SPOT[0]) < 19 + g and abs(z - SHIP_SPOT[1]) < 12 + g
for n in plants: plants[n] = [p for p in plants[n] if not (INSHIP(p[0], p[2], 2 if n not in ('Grass', 'Flowers') else -3) and n != 'Moth')]
solids = [s for s in solids if not INSHIP(s['x'], s['z'], 1)]; decks = [d for d in decks if not INSHIP(d['x'], d['z'], 1)]
with open(OUT + '/EarthPlants.bytes', 'wb') as f:
    f.write(struct.pack('<i', len(plants)))
    for n, v in plants.items(): f.write(struct.pack('<B', len(n)) + n.encode() + struct.pack('<i', len(v)) + np.array(v, '<f4').tobytes())
json.dump(dict(areas=areas, props=props, solids=solids, decks=decks, log=log, moss=moss, falls=falls, start=START, breaks=['Crate', 'Pot', 'RottenLog', 'Puffball']), open(OUT + '/EarthLayout.json', 'w'), separators=(',', ':'))
json.dump(dict(plants={k: v for k, v in plants.items()}, trees=TREES), open(WORK + '/plants.json', 'w'))
Hm = H[::2, ::2]; ((np.clip((Hm + 25) / 160, 0, 1) * 65535).round().astype('<u2')).tofile(OUT + '/EarthHeight.bytes')
print({k: len(v) for k, v in plants.items()}); print('solids', len(solids), 'decks', len(decks), 'props', len(props), 'to break', len(breaks))
