# The sandcastle of level 2 (claude/level-2-final-plan.md, part 3): a round castle you climb inside, open to the sky, so the camera is always free and the flag always in sight.
# Usage: python3 props_castle.py <folder>      Unity metres, y up; the gate looks to -z (the beach path), the sea is at +z, the wall you run along goes to +x. Own colours: Castle_Materials.json
#   CastleKeep       the whole keep: court (inside radius 13), ring 1 at 6 m, ring 2 at 12 m, wall top at 18 m, four bucket towers. Each ring has one gap, so you go half way round per floor
#   CastleGate, CastleGateSmashed      driftwood gate, whole and broken (stand at 0, 0, -16.5)
#   CastleCrack      a wall panel with big clear cracks (3.2 x 3.4 m); CastleRubble what is left of it (flat, nothing to trip on)
#   CastleRun        the wall top you run along, 46 m from the keep to +x, crumbling at its end;  CastleFlag  the flag (cloth: its own object part 'flag' colours)
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, props_wave as W
from props_wave import M
W.PRE = 'Castle_'
COL = {'s0': '#dd9f52', 's1': '#eab263', 's2': '#f4c579', 's3': '#fad592', 'top': '#ffe3aa', 'wet': '#b57f42', 'dark': '#7c5530', 'crack': '#8a5528', 'glow': ('#ffd27a', .7), 'wood': '#b07d4c', 'wood2': '#8a5f38', 'cut': '#e8c48c', 'rope': '#efe0b8', 'red': '#f0503c', 'white': '#fff6e4', 'pink': '#ff9d9a', 'coral': '#ff7f5c', 'blue': '#4cb8e8', 'gold': ('#ffc93c', .15), 'violet': '#b48ae0', 'blue2': '#2f8fc4'}
W.COL.clear(); W.COL.update({k: v if isinstance(v, tuple) else (v, 0) for k, v in COL.items()})
RI, RW, RO, F1, F2, F3 = 13.0, 4.4, 18.6, 6.0, 12.0, 18.0          # inside radius of the rings' edge, ring width, outer wall, floor heights
T = math.tau
def sand(b, y, top=False): return b.r.choice(['s0', 's1', 's1'] if int(y * 1.3) % 3 == 0 else ['s1', 's2', 's2', 's3']) if not top else b.r.choice(['s3', 'top', 'top'])
def P(a, r, y): return (math.cos(a) * r, y, math.sin(a) * r)
def arc(b, a0, a1, r0, r1, y0, y1, step=1.5, wob=.10, topcol=True, ends=True):
    """A curved block of packed sand."""
    n = max(1, round((a1 - a0) * r1 / step)); m = max(1, round((y1 - y0) / 1.5)); wv = lambda a, y: wob * math.sin(a * 17 + y * 1.9) + wob * .6 * math.sin(a * 41 - y * 3)
    b.grid(lambda u, v: P(a0 + (a1 - a0) * u, r1 + wv(a0 + (a1 - a0) * u, y0 + (y1 - y0) * v), y0 + (y1 - y0) * v), n, m, lambda u, v, i, j: sand(b, y0 + (y1 - y0) * v))
    b.grid(lambda u, v: P(a0 + (a1 - a0) * u, r0, y0 + (y1 - y0) * v), n, m, lambda u, v, i, j: sand(b, y0 + (y1 - y0) * v), flip=True)
    k = max(1, round((r1 - r0) / 1.5)); b.grid(lambda u, v: P(a0 + (a1 - a0) * u, r0 + (r1 - r0) * v + (wv(a0 + (a1 - a0) * u, y1) if v == 1 else 0), y1), n, k, lambda u, v, i, j: sand(b, 0, topcol)); b.grid(lambda u, v: P(a0 + (a1 - a0) * u, r0 + (r1 - r0) * v, y0), n, k, lambda u, v, i, j: 'wet', flip=True)
    if ends: [b.grid(lambda u, v, a=a: P(a, r0 + (r1 - r0) * u, y0 + (y1 - y0) * v), 1, m, lambda u, v, i, j: sand(b, 1), flip=f) for a, f in ((a0, False), (a1, True))]
def drum(b, c, r0, r1, y0, y1, n=14, m=3, cap=None, col=None):
    b.grid(lambda u, v: (c[0] + math.cos(u * T) * (r0 + (r1 - r0) * v), y0 + (y1 - y0) * v, c[2] + math.sin(u * T) * (r0 + (r1 - r0) * v)), n, m, col or (lambda u, v, i, j: sand(b, y0 + (y1 - y0) * v)), wrap=True)
    if cap: b.grid(lambda u, v: (c[0] + math.cos(u * T) * r1 * (1 - v), y1, c[2] + math.sin(u * T) * r1 * (1 - v)), n, 2, lambda u, v, i, j: b.r.choice(cap), wrap=True)
def box(b, c, s, col, yaw=0, roll=0, pitch=0):
    from mathutils import Euler, Vector; e = Euler((pitch, yaw, roll)); n0 = len(b.v); q = [(x, y, z) for x in (-1, 1) for y in (-1, 1) for z in (-1, 1)]
    for p in q: w = Vector((p[0] * s[0] / 2, p[1] * s[1] / 2, p[2] * s[2] / 2)); w.rotate(e); b.v.append(W.uu(c[0] + w.x, c[1] + w.y, c[2] + w.z)); b.uv.append((0, 0))
    for f in ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)): b.f.append((tuple(n0 + i for i in f), col if isinstance(col, str) else b.r.choice(col)))
def star(b, a, r, y, s, col, out=1):
    from mathutils import Vector; o = Vector(P(a, r, y)); n = Vector((math.cos(a), 0, math.sin(a))) * out; t = Vector((-math.sin(a), 0, math.cos(a))); n0 = len(b.v); k = b.r.random()
    pts = [o + n * .28 * s] + [o + n * .04 + (t * math.cos(q * T / 10 + k) + Vector((0, 1, 0)) * math.sin(q * T / 10 + k)) * s * (1 if q % 2 == 0 else .42) for q in range(10)]
    for p in pts: b.v.append(W.uu(*p)); b.uv.append((0, 0))
    b.f += [((n0, n0 + 1 + q, n0 + 1 + (q + 1) % 10), col) for q in range(10)]
def shell(b, a, r, y, s, col, out=1):
    """A fan shell pressed into the wall."""
    from mathutils import Vector; o = Vector(P(a, r, y)); n = Vector((math.cos(a), 0, math.sin(a))) * out; t = Vector((-math.sin(a), 0, math.cos(a))); n0 = len(b.v); b.v.append(W.uu(*(o - Vector((0, s * .6, 0)) + n * .1))); b.uv.append((0, 0)); m = 12
    for q in range(m + 1): e = math.pi * (q / m); b.v.append(W.uu(*(o + (t * math.cos(e) + Vector((0, 1, 0)) * (math.sin(e) * .95)) * s * (1.0 if q % 2 else .9) + n * (.30 * s if q % 2 else .10)))); b.uv.append((0, 0))
    b.f += [((n0, n0 + 1 + q, n0 + 2 + q), col if q % 2 else 'white') for q in range(m)]
def crenel(b, a0, a1, r0, r1, y, n, h=1.5, skip=()):
    for i in [q for q in range(n) if q not in skip]: a = a0 + (a1 - a0) * (i + .5) / n; w = (a1 - a0) / n * .31; arc(b, a - w, a + w, r0, r1, y, y + h, 1.2, .04); q = P(a, (r0 + r1) / 2, y + h); b.lump((q[0], q[1] + .05, q[2]), (.75, .4, .6), ['top', 's3'], 1, .25); b.lump((q[0] + b.r.uniform(-.2, .2), q[1] + .42, q[2] + b.r.uniform(-.2, .2)), (.4, .32, .38), 'top', 1, .2); b.lump((q[0], q[1] + .75, q[2]), (.17, .3, .17), 's3', 0, .1)
def window(b, a, r, y, out=1):
    """A warm lit arch, only on the surface."""
    from mathutils import Vector; n = Vector((math.cos(a), 0, math.sin(a))) * out; t = Vector((-math.sin(a), 0, math.cos(a))); o = Vector(P(a, r, y))
    for s, d, c in ((1.0, .12, 'wet'), (.76, .2, 'glow')):
        n0 = len(b.v); pts = [(-.75 * s, -1.1 * s), (.75 * s, -1.1 * s)] + [(math.cos(e) * .75 * s, math.sin(e) * .85 * s + .35 * s) for e in [math.pi * q / 6 for q in range(7)]]
        for x, h in pts: b.v.append(W.uu(*(o + t * x + Vector((0, h, 0)) + n * d))); b.uv.append((0, 0))
        b.f.append((tuple(range(n0, n0 + len(pts))), c))
def tower(b, a, h=22.5):
    """Tipped out of a bucket: wider at the bottom, ribs, a rim, a cone roof, dripped sand on top."""
    c = P(a, RO + .8, 0); drum(b, c, 4.3, 3.5, 0, h, 16, 12); drum(b, c, 3.95, 4.05, h, h + 1.0, 16, 1, ['top', 's3']); drum(b, (c[0], 0, c[2]), 3.5, 3.95, h - .6, h, 16, 1)
    drum(b, c, 3.3, .25, h + 1.0, h + 6.2, 12, 4)
    for k in range(30): e = b.r.random(); q = b.r.random() * T; r = 3.3 - 3.05 * e; s = b.r.uniform(.28, .6) * (1.2 - .5 * e); b.lump((c[0] + math.cos(q) * r, h + 1.1 + 5.0 * e, c[2] + math.sin(q) * r), (s, s * .8, s), ['s3', 'top', 's2'], 0, .1)
    for y in (h * .3, h * .62): [window(b, a + e / (RO + 5), RO + .8 + 3.75, y) for e in (0,)]
def keep(b, sticks=True):
    G = .165          # half the gate, in radians
    lo, hi = -T / 4 + G, T * 3 / 4 - G; arc(b, lo, hi, RO - 1.2, RO, -.5, F3, 2.0, .12); arc(b, -T / 4 - G, -T / 4 + G, RO - 1.2, RO, 7.4, F3, 1.2, .1); crenel(b, 0, T, RO - .75, RO + .12, F3, 34, skip=(0, 33) if not sticks else ())
    [b.lump(P(-T / 4 + s * (G + .012), RO + .1, y), (.8, .62, .7), ['s3', 's2', 'top'], 1, .2) for s in (-1, 1) for y in [.5 + q * .95 for q in range(7)]]; [b.lump((math.cos(e) * 3.2, 6.9 + math.sin(e) * 1.4, -RO - .1), (.75, .65, .7), ['s3', 'top'], 1, .2) for e in [math.pi * q / 7 for q in range(8)]]; shell(b, -T / 4, RO + .3, 10.9, 1.9, 'pink')
    b.grid(lambda u, v: P(u * T, .02 + (RO - 1) * v, .06 * math.sin(u * T * 5 + v * 9)), 30, 8, lambda u, v, i, j: b.r.choice(['s2', 's3', 's3', 'top']), wrap=True)
    # the rings: ring 1 has its gap on the left (-x), ring 2 on the right (+x); edges marked with pale stones, so you see where the floor ends
    for y, mid, g in ((F1, T / 2, .36), (F2, 0, .36)):
        arc(b, mid + g, mid + T - g, RI, RO - 1.0, y - .9, y, 1.8, .0); n = 46
        for i in range(n): a = mid + g + (T - 2 * g) * (i + .5) / n; b.lump(P(a, RI + .1, y - .06), (.42, .2, .42), ['white', 'top'], 1, .15)
        for i in range(12): a = mid + g + (T - 2 * g) * (i + .5) / 12; q = P(a, RI + .9, 0); arc(b, a - .03, a + .03, RI + .35, RO - 1.1, y - 2.3, y - .9, 1, .0); box(b, P(a, RI + .75, y - 1.5), (.5, 1.2, .5), 'wood2', -a)
    for i in range(16):
        a = i / 16 * T + .19; k = i % 4
        for y in (F1 + 2.6, F2 + 2.6, 2.9): 
            if abs(math.sin((a + T / 4) / 2)) < .2 and y < 4: continue
            (window(b, a, RO - 1.2, y, -1) if (i + int(y)) % 3 == 0 else shell(b, a, RO - 1.22, y + .5, b.r.uniform(.6, .95), b.r.choice(['pink', 'violet', 'coral']), -1) if (i + int(y)) % 3 == 1 else star(b, a, RO - 1.22, y + .4, b.r.uniform(.6, .9), b.r.choice(['coral', 'gold', 'blue']), -1))
    for a in (T / 8, T * 3 / 8, T * 5 / 8, T * 7 / 8): tower(b, a)
    for i in range(14): a = i / 14 * T + .1; (star if i % 2 else shell)(b, a, RO + .1, b.r.uniform(4, 13), b.r.uniform(.7, 1.1), b.r.choice(['coral', 'pink', 'gold', 'violet', 'blue']))
    for k in range(60): a = b.r.random() * T; s = b.r.uniform(.3, 1.3); b.lump(P(a, RO + b.r.uniform(.2, 2.4), 0), (s, s * .5, s), ['s2', 's3', 's1'], 0, .2)
    # the quick way up outside: popsicle sticks stuck into the wall on the right of the gate
    for i in range(11 if sticks else 0): a = -T / 4 + .30 + i * .062; q = P(a, RO + 1.1, 1.6 + i * 1.62); box(b, q, (2.6, .22, 1.1), ['cut', 'wood'], -a)
def plank(b, x, y, z, w, h, col, roll=0, yaw=0): box(b, (x, y, z), (w, h, .32), col, yaw, roll)
def gate(b):
    for s in (-1, 1):
        for i in range(4): plank(b, s * (.42 + i * .78), 3.35 + .25 * math.sin(i * 2.1), 0, .70, 6.6 + .4 * math.cos(i * 1.7), b.r.choice(['wood', 'wood2', 'wood']), b.r.uniform(-.02, .02))
        for y in (1.5, 5.0): box(b, (s * 1.6, y, -.26), (3.0, .5, .24), 'wood2', 0, s * .05)
    b.lump((0, 3.4, -.4), (.95, .95, .35), 'gold', 2, .05); [box(b, (math.cos(e) * .95, 3.4 + math.sin(e) * .95, -.35), (.3, .3, .3), 'rope', 0, e) for e in [T * q / 12 for q in range(12)]]
def smashed(b):
    for i in range(13): a = b.r.uniform(-1.2, 1.2); box(b, (b.r.uniform(-3.4, 3.4), .14 + .02 * i, b.r.uniform(-1, 6)), (.7, .16, b.r.uniform(1.0, 3.2)), b.r.choice(['wood', 'wood2', 'cut']), a, b.r.uniform(-.05, .05))
    for s in (-1, 1): [plank(b, s * (2.55 + i * .5), 1.0 + .7 * i, 0, .6, 2.2 + 1.2 * i, 'wood', s * -.12 * (2 - i)) for i in (0, 1)]
def crackline(b, z=-.36):
    """Like broken plaster: a few long cracks from one hit, each with side branches, thin, with light behind them."""
    def go(x, y, a, n, w):
        pts = [(x, y, z)]
        for i in range(n):
            a += b.r.uniform(-.62, .62); x += math.cos(a) * .30; y += math.sin(a) * .30; pts.append((max(-1.55, min(1.55, x)), max(.05, min(3.35, y)), z))
            if n > 4 and i in (1, 3): go(x, y, a + b.r.choice((-.95, .95)), 3, w * .65)
        k = [w * (1 - i / (n + 1)) + .025 for i in range(n + 1)]; b.strip(pts, k, 'crack', [(0, 0, 1)] * (n + 1)); b.strip([(p[0], p[1], p[2] - .012) for p in pts], [q * .38 for q in k], 'glow', [(0, 0, 1)] * (n + 1))
    for a in (.35, 1.35, 2.5, 3.6, 4.5, 5.5): go(-.1, 1.75, a, 6, .15)
def crack(b):
    b.grid(lambda u, v: (-1.6 + 3.2 * u, 3.4 * v, -.33 + .05 * math.sin(u * 9 + v * 7)), 4, 4, lambda u, v, i, j: b.r.choice(['wet', 's0', 's0'])); box(b, (0, 1.7, 0), (3.2, 3.4, .55), 's0'); crackline(b, -.41); [b.lump((sx * 1.62, y, -.12), (.2, .32, .3), ['s3', 's1', 'top'], 1, .3) for sx in (-1, 1) for y in (.3, .95, 1.6, 2.3, 3.0)]; [b.lump((x, 3.42, -.12), (.34, .2, .3), ['s3', 'top'], 1, .3) for x in (-1.2, -.6, 0, .6, 1.2)]
    for i in range(9): b.lump((b.r.uniform(-1.6, 1.6), .06, b.r.uniform(-1.1, -.5)), (b.r.uniform(.1, .25),) * 3, ['s0', 's1', 'wet'], 0)
def rubble(b): [b.lump((b.r.uniform(-1.9, 1.9), .05, b.r.uniform(-1.6, 1.2)), (b.r.uniform(.15, .5), b.r.uniform(.08, .16), b.r.uniform(.15, .5)), ['s0', 's1', 's2', 'wet'], 1) for _ in range(24)]; [b.lump((s * 1.75, y, 0), (.3, .35, .35), ['s0', 's1'], 1, .3) for s in (-1, 1) for y in (.3, .9, 1.6, 2.3, 3.0)]
def run(b, L=46.0):
    """Starts at the keep's wall top (x 0 = the wall), floor at y 0, 5 m wide; the last 9 m are bitten away, a clear pale edge where to jump."""
    w = lambda x: 2.5 - (.9 * max(0, (x - 37) / 9) ** 1.5) + .12 * math.sin(x * 1.1)
    b.grid(lambda u, v: (u * L, .05 * math.sin(u * 40 + v * 5), (v * 2 - 1) * w(u * L)), 30, 4, lambda u, v, i, j: b.r.choice(['s0', 's1', 's1', 's2']))
    for s in (-1, 1): b.grid(lambda u, v, s=s: (u * L - 1.2 * v * u, -18.5 * v, s * (w(u * L) + 1.3 * v)), 30, 8, lambda u, v, i, j: sand(b, v * 18), flip=s > 0)
    b.grid(lambda u, v: (L - 1.2 * v + .5 * math.sin(u * 9) * (1 - v), -18.5 * v, (u * 2 - 1) * (w(L) + 1.3 * v)), 4, 8, lambda u, v, i, j: b.r.choice(['s1', 's0', 'wet']))
    for i in range(13): x = 1.8 + i * 2.8; [box(b, (x, .55, s * (w(x) - .35)), (1.5, 1.1, .7), ['s2', 's3', 'top'], 0, b.r.uniform(-.03, .03)) for s in (-1, 1) if not (s < 0 and i in (5, 9))]; [b.lump((x, 1.15, s * (w(x) - .35)), (.62, .28, .42), ['top', 's3'], 1, .25) for s in (-1, 1) if not (s < 0 and i in (5, 9))]
    for i in range(7): b.lump((L - .3 + .2 * math.sin(i), .0, (i / 6 * 2 - 1) * w(L)), (.4, .10, .5), 'white', 1, .15)
    for x in (12, 26): [window(b, 0, 0, 0) if 0 else shell(b, -T / 4, 0, 0, 0, 'pink') if 0 else None]
def flag(b):
    b.grid(lambda u, v: (math.cos(u * T) * .14, v * 9, math.sin(u * T) * .14), 6, 3, lambda u, v, i, j: 'red' if j % 2 else 'white', wrap=True); b.lump((0, 9.1, 0), (.34, .34, .34), 'gold', 1, 0)
    at = lambda u, v, o=0: (.12 + 4.6 * u, 5.2 + 3.4 * v + (.35 * math.sin(u * 5)) * u, .5 * math.sin(u * 6.5) * u + o); b.grid(at, 12, 5, lambda u, v, i, j: 'blue2')
    for o in (-.05, .05):          # a gold fan shell on both sides, following the cloth
        n0 = len(b.v); m = 14; b.v.append(W.uu(*at(.5, .20, o))); b.uv.append((0, 0))
        for q in range(m + 1): e = math.pi * (-.06 + 1.12 * q / m); k = 1.0 if q % 2 else .90; b.v.append(W.uu(*at(.5 + math.cos(e) * .255 * k, .46 + math.sin(e) * .34 * k, o * (1.6 if q % 2 else 1)))); b.uv.append((0, 0))
        b.f += [((n0, n0 + 1 + q, n0 + 2 + q), 'gold' if q % 2 else 'top') for q in range(m)]; n1 = len(b.v)
        for u, v in ((.43, .14), (.57, .14), (.54, .26), (.46, .26)): b.v.append(W.uu(*at(u, v, o * 1.3))); b.uv.append((0, 0))
        b.f.append(((n1, n1 + 1, n1 + 2, n1 + 3), 'gold'))
SET = {'CastleKeep': (keep, 11), 'CastleGate': (gate, 12), 'CastleGateSmashed': (smashed, 13), 'CastleCrack': (crack, 14), 'CastleRubble': (rubble, 15), 'CastleRun': (run, 16), 'CastleFlag': (flag, 17)}
def make(n): b = M(SET[n][1]); SET[n][0](b); return b
if __name__ == '__main__':
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); rep = {}
    for n in SET:
        bpy.ops.wm.read_factory_settings(use_empty=True); b = make(n); b.obj(n); rep[n] = sum(len(f[0]) - 2 for f in b.f); bpy.ops.object.select_all(action='SELECT'); bpy.ops.export_scene.fbx(filepath=os.path.join(out, n + '.fbx'), use_selection=True, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE')
    json.dump({'materials': [{'name': 'Castle_' + n, 'color': c, 'glow': e} for n, (c, e) in W.COL.items()]}, open(os.path.join(out, 'Castle_Materials.json'), 'w'), indent=1); print(json.dumps(rep))
