# Level 3, the river flight: River Rapids from the original game (index8.html e5, theme 'river') in the new clean art style. Game models.
# Unity metres, y up, water at y 0, the river flows to +z, open water about 20 m wide (x -10 to 10). Colours: Rapids_Materials.json; the game's copies come from beach_lite.py (RapidsPalette.bytes)
#   RiverRock, RiverRock2   stand in the water: fly round them (4.5 and 6.5 m high)       RiverLog    lies across the whole river, top at y 2.2: fly over it
#   RootArch    a giant root across the river, free below y 5.4: fly under it              FallGate    rock bridge 15 m high with a curtain of water, gap 6 m wide in the middle (x -3 to 3)
#   BogTree     tree with roots like legs, 15 m, for the banks                             ReedWall    reeds 5 m high, 6 m wide     BankStone   stones for the bank
#   BogLily     lily pad 3 m, with or without flower (BogLilyFlower)                       SeaArch     the rock arch at the end, 34 m wide, 26 m high, free inside about 20 x 18
#   RiverFish   leaps out of the water, 1.3 m, looks to -z
import sys, os, math, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import props_wave as W, props_tunnel as U
from props_wave import M
from props_tunnel import beam, quad, tri, bulb, blade, loft
from mathutils import Vector as V, noise
T = math.tau; PADUP = 1
COL = {'rock': '#7f8b98', 'rock2': '#687585', 'moss': '#5aa34a', 'foam': ('#f4fdff', .25), 'bark': '#7b5236', 'bark2': '#63402b', 'cut': '#e0b97c', 'ring': '#b98a52', 'leaf': '#3c8f4c', 'leaf2': '#2c7443', 'leaf3': '#59ad53', 'vine': '#6fbb55', 'reed': '#79b04f', 'reed2': '#5b9446', 'tail': '#7a4a2b', 'pad': '#4fae55', 'pad2': '#3b9049', 'petal': ('#f7a8cf', .1), 'petal2': ('#ffd9ea', .1), 'heart': ('#ffd257', .3), 'fall': ('#8fdcf2', .25), 'fall2': ('#d8f7ff', .4), 'fall3': ('#5cc0e4', .2), 'warm': '#c98d62', 'warm2': '#a9704f', 'fish': '#f07f3c', 'fish2': '#ffe3b0', 'fin': '#c8482f', 'eye': '#ffffff', 'pup': '#101522'}
def use(): W.PRE = 'Rapids_'; W.COL.clear(); W.COL.update({k: v if isinstance(v, tuple) else (v, 0) for k, v in COL.items()})
def cap(b, n0, col, up=.55):
    """Everything from face n0 on that looks up gets another colour (moss on rocks)."""
    for i in range(n0, len(b.f)):
        f, c = b.f[i]; p = [V(b.v[k]) for k in f[:3]]; n = (p[1] - p[0]).cross(p[2] - p[0]); n = n.normalized() if n.length else n
        if abs(n.z) > up and sum(b.v[k][2] for k in f) / len(f) > .5: b.f[i] = (f, col)
def foamring(b, c, r, n=18):
    P = [V((c[0] + math.cos(T * k / n) * r * (1 + .06 * math.sin(T * k / n * 5)), .02, c[1] + math.sin(T * k / n) * r * (1 + .06 * math.sin(T * k / n * 5)))) for k in range(n)]; beam(b, P, [(0, 1, 0)] * n, r * .22, .14, 'foam', True)
def rock(b, h, r, seed):
    d = random.Random(seed); n0 = len(b.f); b.lump((0, h * .40, 0), (r, h * .60, r * .88), 'rock', 3, .22); b.lump((r * .62, h * .16, -r * .35), (r * .55, h * .34, r * .5), 'rock2', 2, .2); b.lump((-r * .6, h * .10, r * .3), (r * .5, h * .26, r * .5), 'rock2', 2, .2); cap(b, n0, 'moss', .80); foamring(b, (0, 0), r * 1.28)
def limb(b, P, R0, R1, col, n=10):
    P = [V(p) for p in P]; n0 = len(b.v); N = len(P)
    for i, p in enumerate(P):
        d = (P[min(i + 1, N - 1)] - P[max(i - 1, 0)]).normalized(); u = d.orthogonal().normalized() if i == 0 else (u - d * u.dot(d)).normalized(); s = d.cross(u); r = R0 + (R1 - R0) * i / (N - 1)
        for k in range(n): a = T * k / n; b.v.append(W.uu(*(p + u * math.cos(a) * r + s * math.sin(a) * r))); b.uv.append((0, 0))
    for i in range(N - 1): b.f += [((n0 + i * n + k, n0 + i * n + (k + 1) % n, n0 + (i + 1) * n + (k + 1) % n, n0 + (i + 1) * n + k), col) for k in range(n)]
    b.f += [(tuple(range(n0 + n - 1, n0 - 1, -1)), col), (tuple(n0 + (N - 1) * n + k for k in range(n)), col)]
def cloud(b, c, s, col): b.lump(tuple(c), s, col, 2, .16)
def log(b):
    limb(b, [(-13, 1.0, .5), (-6, 1.15, .1), (0, 1.2, 0), (6, 1.15, -.1), (13, 1.05, -.4)], 1.05, .95, 'bark', 14); limb(b, [(3.4, 1.8, 0), (4.0, 3.0, -.2), (4.9, 3.6, -.3)], .34, .16, 'bark2'); limb(b, [(-7.2, 1.8, 0), (-7.6, 2.8, .1)], .30, .20, 'bark2')
    for x, z, w in ((-4.0, 0, 2.0), (1.0, 0, 1.4), (8.2, -.2, 1.6)): b.lump((x, 2.02, z), (w, .24, .85), 'moss', 2, .1)
    for x in (-9, -3, 3, 9): beam(b, [(x - 2.2, .02, -1.25), (x, .02, -1.45), (x + 2.2, .02, -1.25)], [(0, 1, 0)] * 3, .5, .14, 'foam')
def rootarch(b):
    P = [(-15, -1, 1.5), (-13.2, 3.4, 1.0), (-9.0, 6.4, .4), (-3, 7.6, 0), (3, 7.4, -.2), (9, 6.3, .2), (13.4, 3.2, .8), (15, -1, 1.4)]; limb(b, P, 1.35, 1.15, 'bark', 12); limb(b, [(-14.5, -1, -1.6), (-11, 4.2, -.8), (-6, 7.2, .5), (0, 8.5, .4), (6, 7.3, -.4), (11.5, 4.6, -1.2), (14, -1, -2)], .62, .55, 'bark2', 9)
    for x, y, w in ((-5, 8.6, 2.4), (1.5, 8.9, 2.0), (8, 7.4, 1.8)): b.lump((x, y, .1), (w, .42, 1.25), 'moss', 2, .12)
    for x, h in ((-7.5, 1.3), (-3.6, 1.7), (.8, 1.1), (4.9, 1.6), (8.4, 1.2)): beam(b, [(x, 6.6 - abs(x) * .05, 0), (x + .1, 6.6 - h * .5, .05), (x, 6.6 - h, 0)], [(0, 0, 1)] * 3, .16, .10, 'vine')
def fallgate(b):
    n0 = len(b.f)
    for s in (-1, 1): b.lump((s * 13.4, 5.6, 1), (4.4, 9.4, 3.6), 'rock', 3, .16); b.lump((s * 10.6, 1.0, -1.5), (2.4, 3.2, 2.2), 'rock2', 2, .2); foamring(b, (s * 11.2, -1), 4.0)
    b.lump((0, 13.6, 1.2), (13.5, 2.2, 3.0), 'rock', 3, .12); cap(b, n0, 'moss', .82)
    for x0, x1 in ((-9.6, -3.2), (3.2, 9.6)):
        X = [x0 + (x1 - x0) * k / 6 for k in range(7)]
        for k in range(6):
            c = ('fall', 'fall2', 'fall', 'fall3', 'fall2', 'fall')[k if x0 < 0 else 5 - k]; Y = [13.0, 10, 6, 2, 0]; Zs = [-1.9, -2.3, -2.6, -2.8, -2.9]
            for j in range(4): quad(b, [(X[k], Y[j], Zs[j]), (X[k + 1], Y[j], Zs[j]), (X[k + 1], Y[j + 1], Zs[j + 1]), (X[k], Y[j + 1], Zs[j + 1])], c)
        for k in range(5): b.lump((x0 + (x1 - x0) * (k + .5) / 5, .25, -3.0), (.95, .62 + .2 * (k % 2), .8), 'foam', 1, .1)
def bogtree(b):
    limb(b, [(0, 2.6, 0), (.2, 6, .1), (-.2, 9.5, 0), (.3, 12, .2)], .95, .55, 'bark', 11)
    for k in range(6): a = T * k / 6 + .3; q = V((math.cos(a), 0, math.sin(a))); limb(b, [q * .3 + V((0, 4.0, 0)), q * 1.5 + V((0, 2.6, 0)), q * 2.5 + V((0, .6, 0)), q * 2.9 + V((0, -1, 0))], .42, .24, 'bark2', 7)
    for x, z, y, e in ((2.8, .4, 10.4, 1), (-2.6, .9, 9.6, 1), (.3, -2.6, 10.0, 1)): limb(b, [(0, 8.6, 0), (x * .5, 9.5, z * .5), (x, y + .3, z)], .36, .20, 'bark2', 6)
    for x, y, z, s, c in ((0, 13.2, 0, 3.6, 'leaf'), (3.4, 11.4, .5, 2.7, 'leaf2'), (-3.2, 10.9, 1.0, 2.8, 'leaf2'), (.3, 11.0, -3.0, 2.6, 'leaf3'), (1.4, 14.9, .4, 2.2, 'leaf3')): cloud(b, (x, y, z), (s, s * .52, s * .9), c)
    for x, z, y, h in ((4.6, .4, 10.6, 3.0), (3.0, -1.0, 10.4, 2.0), (-4.4, 1.2, 10.0, 3.4), (-2.6, 2.4, 9.9, 2.2), (.8, -4.4, 10.2, 2.8), (-1.0, -3.8, 10.0, 1.8)): beam(b, [(x, y, z), (x + .1, y - h / 2, z), (x, y - h, z)], [(0, 0, 1)] * 3, .22, .08, 'vine')
def reedwall(b):
    d = random.Random(5)
    for k in range(34):
        x, z, h = d.uniform(-3, 3), d.uniform(-.8, .8), d.uniform(2.6, 4.6); l = d.uniform(-.5, .5); beam(b, [(x, -.6, z), (x + l * .3, h * .55, z), (x + l, h, z + d.uniform(-.2, .2))], [(0, 0, 1)] * 3, .15, .07, 'reed' if k % 3 else 'reed2')
        if k % 4 == 0: b.lump((x + l, h + .15, z), (.15, .48, .15), 'tail', 2, 0)
def lily(b, flower=False):
    n = 26; g = .32; r = 1.5; P = [V((math.cos(g + (T - 2 * g) * k / n) * r, .10 + .05 * math.sin(k * 1.4), math.sin(g + (T - 2 * g) * k / n) * r)) for k in range(n + 1)]; c = V((.15, .04, 0))
    for k in range(n): m0, m1 = c.lerp(P[k], .86), c.lerp(P[k + 1], .86); tri(b, [c, m0, m1][::PADUP], 'pad'); quad(b, [m0, m1, P[k + 1], P[k]][::-PADUP], 'pad2'); quad(b, [P[k], P[k + 1], P[k + 1] - V((0, .16, 0)), P[k] - V((0, .16, 0))], 'pad2')
    if flower:
        for ring, (m, L, up, col) in enumerate(((9, .62, .35, 'petal'), (7, .50, .75, 'petal2'))):
            for k in range(m): a = T * (k + .5 * ring) / m; q = V((math.cos(a), 0, math.sin(a))); s = V((-math.sin(a), 0, math.cos(a))); o = V((-.35, .14, .2)); A = o + q * .08; B = o + q * L * .6 + V((0, L * up * .7, 0)); C = o + q * L + V((0, L * up * 1.3, 0)); w = L * .27; [quad(b, x, col) for x in ([A, B - s * w, C, B + s * w], [A + V((0, .012, 0)), B + s * w + V((0, .012, 0)), C + V((0, .012, 0)), B - s * w + V((0, .012, 0))])]
        b.lump((-.35, .34, .2), (.13, .13, .13), 'heart', 2, 0)
def bankstone(b): n0 = len(b.f); b.lump((0, .5, 0), (1.7, 1.2, 1.4), 'rock', 2, .24); b.lump((1.8, .2, .5), (.9, .7, .8), 'rock2', 2, .24); cap(b, n0, 'moss', .85)
def seaarch(b):
    for s, w in ((-1, 5.4), (1, 6.2)): b.lump((s * 14.5, 7, 0), (w, 13.5, 5.2), 'warm', 3, .15); b.lump((s * 11.6, .6, -3.4), (3.0, 3.6, 2.8), 'warm2', 2, .2); foamring(b, (s * 13.8, -1), 6.2, 22)
    b.lump((-6.5, 21.2, 0), (9.0, 4.2, 4.6), 'warm', 3, .14); b.lump((6.5, 21.8, .2), (9.4, 4.6, 4.4), 'warm', 3, .14); b.lump((-3, 24.6, 0), (6.5, 1.5, 3.2), 'leaf', 2, .15); b.lump((8, 25.4, .3), (5.2, 1.3, 3.0), 'leaf3', 2, .15); b.lump((14.8, 20.0, 0), (3.4, 1.0, 3.0), 'leaf', 2, .15)
def fish(b):
    from props_bucketcrab import slit, shade; use(); f0, m0 = loft(b, [(-.66, .03, .04, .02), (-.55, .10, .13, .01), (-.35, .17, .24, 0), (-.05, .19, .28, 0), (.25, .12, .19, .01), (.45, .05, .09, .02)], 'fish', 12); slit(b, f0, m0, (0, -.07, 0), (0, 1, 0)); shade(b, lambda x, y, z: 'fish' if y > -.07 else 'fish2', f0)
    blade(b, [((0, .02, .40), (0, .02, .58)), ((0, .20, .58), (0, .17, .74)), ((0, .36, .76), (0, .34, .82))], (1, 0, 0), .03, 'fin'); blade(b, [((0, .02, .40), (0, .02, .58)), ((0, -.18, .58), (0, -.15, .74)), ((0, -.32, .76), (0, -.30, .82))], (1, 0, 0), .03, 'fin'); blade(b, [((0, .22, -.28), (0, .20, .18)), ((0, .42, -.02), (0, .36, .24))], (1, 0, 0), .03, 'fin')
    for s in (-1, 1): blade(b, [((s * .16, -.06, -.28), (s * .16, -.06, -.10)), ((s * .40, -.20, -.10), (s * .38, -.20, .06))], (0, 1, 0), .025, 'fin'); bulb(b, (s * .135, .07, -.44), .065, 'eye'); bulb(b, (s * .175, .075, -.462), .036, 'pup')
SET = {'RiverRock': lambda b: rock(b, 4.5, 2.2, 1), 'RiverRock2': lambda b: rock(b, 6.5, 2.7, 4), 'RiverLog': log, 'RootArch': rootarch, 'FallGate': fallgate, 'BogTree': bogtree, 'ReedWall': reedwall, 'BankStone': bankstone, 'BogLily': lily, 'BogLilyFlower': lambda b: lily(b, True), 'SeaArch': seaarch, 'RiverFish': fish}
SOLID = {'RiverRock', 'RiverRock2', 'RiverLog', 'RootArch', 'FallGate', 'BogTree', 'ReedWall', 'BankStone', 'SeaArch', 'RiverFish'}
W.SOLID |= SOLID
ALL = list(SET)
def make(n): use(); b = M(7); SET[n](b); return b
if __name__ == '__main__':
    import bpy, json
    d = sys.argv[1]; os.makedirs(d, exist_ok=True); rep = {}
    for n in ALL:
        bpy.ops.wm.read_factory_settings(use_empty=True); b = make(n); b.obj(n); rep[n] = sum(len(f[0]) - 2 for f in b.f); bpy.ops.object.select_all(action='SELECT'); bpy.ops.export_scene.fbx(filepath=os.path.join(d, n + '.fbx'), use_selection=True, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE')
    json.dump({'materials': [{'name': 'Rapids_' + n, 'color': c, 'glow': e} for n, (c, e) in W.COL.items()]}, open(os.path.join(d, 'Rapids_Materials.json'), 'w'), indent=1); print(json.dumps(rep))
