# Grey soldiers, Design D (P, Dec 22: yes to the aliens "as long as those are your 10-10"). Same joints, clip names, guns and 16-colour palette as rig_grey.py,
# so they can replace the old ones. New: angular armour like Flex's, bigger heads, a different outline for each soldier, and faces that get cross or scared.
# Usage: python3 rig_grey_d.py <folder>   writes Grey<Kind>.fbx and Grey_Materials.json there. For the light copies: greys_lite.py (see its header).
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix
from kit import reset, mat
from rig_common import *
import rig_grey as G, rig_flex_d as F
from rig_grey import egg, limb, hoop, rings, box, rx, COL, KIND, PARTS
from rig_flex_d import loft, cord, SHP
V = Vector; MM = {}
COL.update(suit='#eceff6', suit2='#a9b3c8', dark='#20222e', metal='#8792a8', skin='#a3b3a6', skindk='#64756e', glow='#ff3fa4')
TR = dict(Scout='#3f7fd6', Trooper='#8a35c4', Shield='#e0691c', Sniper='#149a88', Captain='#c4163f')
SIZE = dict(Scout=(1.00, .90), Trooper=(1.04, 1.06), Shield=(1.06, 1.24), Sniper=(1.10, .88), Captain=(1.22, 1.08))    # height, width
for k_ in KIND: KIND[k_].update(trim=TR[k_], h=SIZE[k_][0], w=SIZE[k_][1])
def M(n):
    if n not in MM:
        c = COL[n]
        if n == 'glass': m = mat(n, c, rough=.03, coat=0); m.node_tree.nodes['Principled BSDF'].inputs['Alpha'].default_value = .09
        elif n == 'glow': m = mat(n, c, rough=.2, emit=c, emit_str=1.5, coat=0)
        elif n in ('metal', 'gold'): m = mat(n, c, metal=.95, rough=.26, coat=0)
        elif n == 'eye': m = mat(n, c, rough=.04, coat=.5)
        elif n == 'white': m = mat(n, c, rough=.3, emit=c, emit_str=1.0, coat=0)
        elif n in ('trim', 'red'): m = mat(n, c, metal=.4, rough=.3, coat=.3)
        else: m = mat(n, c, rough={'suit': .34, 'suit2': .4, 'skin': .5}.get(n, .65), coat=.15 if n == 'suit' else 0)
        MM[n] = m
    return MM[n]
HS = Matrix.Translation((0, 0, 1.05)) @ Matrix.Scale(1.32, 4) @ Matrix.Translation((0, 0, -1.05))                    # big heads read on a phone
def plate(a, b, prof, fr, m, bone, e0=None, e1=None, er=.0075):
    a, b, fr = V(a), V(b), V(fr); ax = (b - a).normalized(); f = (fr - ax * fr.dot(ax)).normalized(); s = ax.cross(f)
    S = [[a.lerp(b, t) + (f * math.cos(math.radians(q)) + s * math.sin(math.radians(q))) * r * k for q, k in SHP] for t, r in prof]; loft('plate', S, m, bone)
    if e0: cord('edge', S[0], er, e0, bone, True, 5)
    if e1: cord('edge', S[-1], er, e1, bone, True, 5)
CS = ((.770, .100, .100, .090), (.835, .150, .140, .112), (.920, .182, .150, .118), (.985, .150, .112, .104))         # chest: z, half width, front, back
def out(w, f, d): return [(0, f), (w * .55, f * .82), (w, f * .15), (w * .94, -d * .55), (w * .5, -d), (0, -d * 1.05), (-w * .5, -d), (-w * .94, -d * .55), (-w, f * .15), (-w * .55, f * .82)]
def front(x, z):
    """How far the chest sticks out at x, z."""
    for (z0, w0, f0, d0), (z1, w1, f1, d1) in zip(CS, CS[1:]):
        if z <= z1: q = max(0, (z - z0) / (z1 - z0)); w, f = w0 + (w1 - w0) * q, f0 + (f1 - f0) * q; break
    x = abs(x) / w; return f * (1 - .18 * x / .55) if x < .55 else f * (.82 - .67 * min(1, (x - .55) / .45))
def on_chest(pts, m, e=.018, rim=None):
    P = [V((x, -front(x, z) + .006, z)) for x, z in pts]; Q = [p + V((0, -e - .014, 0)) for p in P]; loft('chestplate', [P, Q], m, 'chest', .004)
    if rim: cord('chestrim', Q, .0052, rim, 'chest', True, 5)

def head(kind):
    """Drawn at the old size round (0, 0, 1.225), then made bigger by HS."""
    rings('skull', [((0, -.054, 1.066), .012, .014), ((0, -.052, 1.080), .034, .036), ((0, -.036, 1.112), .062, .070), ((0, -.018, 1.158), .100, .104), ((0, -.002, 1.215), .137, .130), ((0, .008, 1.270), .151, .142), ((0, .010, 1.318), .138, .131), ((0, .010, 1.352), .104, .100), ((0, .010, 1.374), .054, .054), ((0, .010, 1.380), .012, .012)], 'skin', 'head', n=26)
    for s, sd in ((1, 'p'), (-1, 'n')):
        q = rx(s * 30, 'Y') @ rx(-5) @ rx(s * 30, 'Z'); X = Matrix.Translation((s * .066, -.106, 1.200)) @ q.to_4x4(); at = lambda x, y, z: tuple(X @ V((x, y, z)))
        egg('socket', at(0, .006, 0), (.061, .030, .084), 'skindk', 'head', rot=q, u=22, v=12); egg('eye', at(0, 0, 0), (.053, .034, .076), 'eye', 'head', rot=q, u=24, v=14)
        cord('eyeglow', [at(math.cos(t) * .041, -.034 * math.sqrt(max(.05, 1 - (math.cos(t) * .77) ** 2 - (math.sin(t) * .74) ** 2)) - .001, math.sin(t) * .056) for t in [math.radians(200 + 14 * k) for k in range(11)]], [.0015, .003, .0042, .005, .0055, .0055, .0055, .005, .0042, .003, .0015], 'glow', 'head', n=5)
        egg('glint', (s * .066 + .013, -.141, 1.230), (.0115, .005, .015), 'white', 'head', rot=q, u=10, v=6); egg('glint2', (s * .066 - .014, -.139, 1.176), (.005, .004, .007), 'white', 'head', u=8, v=6)
        cord('brow', [V((s * .126, -.072, 1.262)), V((s * .098, -.120, 1.276)), V((s * .058, -.148, 1.258)), V((s * .020, -.150, 1.228))], [.009, .017, .019, .010], 'skindk', 'brow_' + sd, n=8)
        egg('nostril', (s * .010, -.099, 1.138), (.004, .004, .006), 'skindk', 'head', u=8, v=6); cord('vein', [V((s * .050, -.105, 1.322)), V((s * .080, -.060, 1.352)), V((s * .086, .010, 1.366))], [.002, .007, .003], 'skindk', 'head', n=6)
    cord('lip', [V((-.034, -.090, 1.100)), V((-.012, -.103, 1.108)), V((.012, -.103, 1.108)), V((.034, -.090, 1.100))], [.003, .0055, .0055, .003], 'eye', 'head', n=6)
    egg('mouthO', (0, -.050, 1.100), (.034, .009, .036), 'dark', 'mouth', rot=rx(26), u=16, v=8); egg('tongue', (0, -.049, 1.083), (.019, .009, .013), 'red', 'mouth', rot=rx(26), u=10, v=6)   # hidden inside his head until he is scared
    # helmet: glass in front, a hard shell behind
    egg('dome', (0, 0, 1.225), (.214, .214, .210), 'glass', 'head', u=30, v=16); c = V((0, 0, 1.225)); cut = .06 if kind != 'Sniper' else -.02
    bm = bmesh.new(); R = []; rs = .221
    for i in range(7):
        y = cut + (rs * .985 - cut) * (i / 6) ** .8; rr = math.sqrt(max(1e-5, rs * rs - y * y)); R.append([bm.verts.new(c + V((math.cos(a) * rr, y, math.sin(a) * rr * .985))) for a in [math.tau * j / 16 for j in range(16)]])
    for A, B in zip(R, R[1:]):
        for j in range(16): bm.faces.new((A[j], A[(j + 1) % 16], B[(j + 1) % 16], B[j]))
    bm.faces.new(R[-1]); G.put('shell', bm, 'trim', 'head', False); rr = math.sqrt(rs * rs - cut * cut); cord('shellrim', [c + V((math.cos(a) * rr, cut, math.sin(a) * rr * .985)) for a in [math.tau * j / 24 for j in range(24)]], .0115, 'metal', 'head', True, 6)
    for s in (-1, 1):
        o = V((s * .212, .030, 1.215)); loft('earcup', [[o + V((s * d, math.cos(a) * r, math.sin(a) * r * 1.15)) for a in [math.tau * k / 6 for k in range(6)]] for d, r in ((-.02, .060), (.014, .056), (.030, .036))], 'trim', 'head', .004); egg('earglow', o + V((s * .030, 0, 0)), (.009, .024, .027), 'glow', 'head', u=12, v=8)
    if kind == 'Scout':
        for s in (-1, 1): cord('ant', [V((s * .222, .03, 1.25)), V((s * .262, .06, 1.36)), V((s * .250, .10, 1.46))], [.012, .009, .006], 'metal', 'head', n=7); egg('anttip', (s * .249, .102, 1.470), (.024, .024, .024), 'glow', 'head', u=12, v=8); loft('earfin', [[V((s * (.226 + e), y, z)) for y, z in ((.02, 1.26), (.05, 1.17), (.22, 1.27), (.13, 1.29))] for e in (0, .012)], 'trim', 'head', .003)
    if kind == 'Trooper':
        for k in range(5): a = math.radians(66 + 24 * k); n = V((0, -math.cos(a), math.sin(a))); t = V((0, math.sin(a), math.cos(a))); b = c + n * .206; loft('ridge', [[b - t * .050 + V((e, 0, 0)), b + n * (.085, .115, .125, .105, .075)[k] + t * .075 + V((e * .3, 0, 0)), b + t * .058 + V((e, 0, 0))] for e in (-.016, .016)], 'trim', 'head', .003)
    if kind == 'Shield':
        for s in (-1, 1): cord('horn', [V((s * .17, .02, 1.345)), V((s * .255, -.01, 1.40)), V((s * .30, -.07, 1.47)), V((s * .285, -.13, 1.545))], [.042, .035, .023, .003], 'metal', 'head', n=8)
        loft('jawguard', [[c + V((math.sin(a) * r, -math.cos(a) * r, z)) for a in [math.radians(-72 + 24 * k) for k in range(7)]] + [c + V((math.sin(a) * (r - .018), -math.cos(a) * (r - .018), z)) for a in [math.radians(72 - 24 * k) for k in range(7)]] for z, r in ((-.170, .165), (-.120, .215), (-.085, .228))], 'trim', 'head', .003)
        for k in (-1, 0, 1): a = math.radians(30 * k); box('guardslot', c + V((math.sin(a) * .224, -math.cos(a) * .224, -.110)), (.036, .012, .012), 'glow', 'head', rot=rx(30 * k, 'Z'), bev=.002)
    if kind == 'Sniper':
        rings('hood', [((0, .050, 1.040), .216, .190), ((0, .062, 1.15), .240, .200), ((0, .074, 1.29), .232, .190), ((0, .092, 1.40), .165, .150), ((0, .135, 1.48), .060, .070), ((0, .19, 1.52), .010, .012)], 'trim', 'head', n=10); cord('hoodrim', [V((math.sin(a) * .232, -.118 + .05 * abs(math.sin(a)), 1.235 + math.cos(a) * .205)) for a in [math.radians(-140 + 20 * k) for k in range(15)]], .018, 'suit2', 'head', n=6)
        limb('mono', (-.075, -.268, 1.205), (-.075, -.175, 1.200), .046, .034, 'dark', 'head', n=10); hoop('monoring', (-.075, -.268, 1.205), (0, 1, 0), .045, .009, 'metal', 'head', n=14); egg('monolens', (-.075, -.268, 1.205), (.038, .013, .038), 'glow', 'head', u=14, v=8); cord('monoarm', [V((-.215, -.02, 1.21)), V((-.185, -.16, 1.21)), V((-.10, -.215, 1.205))], .010, 'metal', 'head', n=6)
    if kind == 'Captain':
        for k in range(7): a = math.radians(-66 + 22 * k); L = (.070, .105, .130, .185, .130, .105, .070)[k]; d = V((math.sin(a), .10, math.cos(a))).normalized(); b = c + d * .205; w = V((math.cos(a), 0, -math.sin(a))) * .036; e = V((0, .016, 0)); loft('crown', [[b - w + q, b + d * L + q * .3, b + w + q] for q in (-e, e)], 'gold', 'head', .003)
        cord('crownband', [c + V((math.sin(a) * .222, .022, math.cos(a) * .218)) for a in [math.radians(-80 + 16 * k) for k in range(11)]], .017, 'gold', 'head', n=6); egg('crowngem', c + V((0, -.004, .226)), (.026, .016, .026), 'glow', 'head', u=12, v=8)

def build_grey(kind):
    MM.clear(); PARTS.clear(); G.M = M; K = KIND[kind]; COL['trim'] = K['trim']; heavy = kind in ('Shield', 'Captain'); light = kind in ('Scout', 'Sniper')
    # body: a dark flexible suit under hard white plates
    rings('hipsuit', [((0, 0, .54), .080, .072), ((0, 0, .58), .122, .100), ((0, 0, .64), .126, .104), ((0, 0, .690), .104, .088)], 'dark', 'hips', n=14)
    for k in range(3): hoop('waist', (0, 0, .700 + .026 * k), (0, 0, 1), .098, .017, 'dark', 'spine', n=16, sq=.86)
    S = [[V((x, -y, z)) for x, y in out(w, f, d)] for z, w, f, d in CS]; loft('chest', S, 'suit', 'chest', .008); cord('chestedge', S[0], .0085, 'trim', 'chest', True, 5)
    for s in (-1, 1):
        on_chest([(s * .030, .966), (s * .118, .962), (s * .158, .912), (s * .112, .842), (s * .046, .856), (s * .052, .905)], 'trim', .018, 'metal')
        cord('chestlight', [V((s * x, -front(x, z) - .030, z)) for x, z in ((.078, .932), (.120, .912))], [.0068, .0045], 'glow', 'chest', n=5)
    c = V((0, -front(0, .892) - .004, .892)); hx_ = lambda r, y: [c + V((math.cos(a) * r, y, math.sin(a) * r)) for a in [math.radians(90 + 60 * k) for k in range(6)]]
    loft('reactor', [hx_(.044, .01), hx_(.040, -.022)], 'dark', 'chest', .003); cord('reactorrim', hx_(.041, -.022), .0068, 'metal', 'chest', True, 6); egg('reactorglow', c + V((0, -.020, 0)), (.027, .013, .027), 'glow', 'chest', u=14, v=8)
    hoop('belt', (0, 0, .650), (0, 0, 1), .124, .017, 'metal', 'hips', n=18, sq=.84); loft('codpiece', [[V((x * k, y - .112, z)) for x, z in ((-.052, .662), (.052, .662), (.040, .590), (0, .545), (-.040, .590))] for y, k in ((.02, 1), (-.016, .86))], 'suit', 'hips', .004); box('buckle', (0, -.137, .640), (.034, .010, .022), 'glow', 'hips', bev=.003)
    # backpack
    b = 1.25 if heavy else 1.0
    loft('pack', [[V((x * b, y, .885 + z * b)) for x, z in ((-.085, -.105), (.085, -.105), (.108, .02), (.080, .110), (-.080, .110), (-.108, .02))] for y in (.095, .155 + .03 * b, .185 + .03 * b)], 'suit2', 'chest', .010)
    for s in (-1, 1):
        limb('thruster', (s * .070 * b, .215, .87), (s * .082 * b, .235, .745), .040 * b, .050 * b, 'metal', 'chest', n=10); egg('jet', (s * .082 * b, .235, .742), (.036 * b, .036 * b, .014), 'glow', 'chest', u=12, v=6)
        if not heavy: L = .13 if kind == 'Scout' else .08; loft('packfin', [[V((s * (.085 + e), y, z)) for y, z in ((.12, .97), (.21, .99), (.24 + L * .6, 1.0 + L), (.21, .90))] for e in (0, .014)], 'trim', 'chest', .003)
    box('vent', (0, .222 + .03 * (b - 1), .900), (.034, .016, .080 * b), 'glow', 'chest', bev=.004)
    # collar and neck
    for z, r, m, h in ((1.000, .176, 'metal', .030), (1.030, .188, 'trim', .022)): loft('collar', [[V((math.cos(a) * (r + e), math.sin(a) * (r + e), z + q)) for a in [math.tau * k / 14 for k in range(14)]] for q, e in ((-h * .5, 0), (0, .014), (h * .5, 0))], m, 'chest', .003)
    limb('neck', (0, .005, .98), (0, -.02, 1.10), .042, .044, 'skindk', 'neck', n=12)
    n0 = len(PARTS); head(kind)
    for o, _ in PARTS[n0:]: o.data.transform(HS)
    if kind == 'Captain':
        for s in (-1, 1): hoop('goldcollar', (0, 0, 1.046), (0, 0, 1), .192, .010, 'gold', 'chest', n=26) if s > 0 else None
        for k in range(3): x, z = -.066 - .024 * k, .866; egg('medal', (x, -front(x, z) - .022, z), (.010, .007, .012), 'gold', 'chest', u=10, v=6)
    # arms
    for sd, s in (('p', 1), ('n', -1)):
        S, El, Ha = V((s * .172, 0, .945)), V((s * .232, .012, .775)), V((s * .258, -.022, .610)); d = (Ha - El).normalized(); u = (El - S).normalized()
        egg('shoulder', S, (.058,) * 3, 'dark', 'upper_' + sd, u=14, v=10); limb('uparm', S, El, .046, .040, 'dark', 'upper_' + sd, n=10); plate(S + u * .055, S + u * .150, ((0, .050), (.4, .058), (1, .048)), (s, -.4, 0), 'suit', 'upper_' + sd)
        # shoulder armour: the outline that tells them apart
        z = {'Scout': .92, 'Sniper': .85, 'Trooper': 1.28, 'Shield': 1.75, 'Captain': 1.45}[kind]; a = V((s * .86, 0, .52)).normalized(); f = V((0, -1, 0)); g = a.cross(f); C = S + a * (.010 + .026 * z)
        def pr(q, r, sag=0): return [C + a * q + f * math.cos(t) * r * 1.02 + g * math.sin(t) * r * s * -1 - V((0, 0, sag * max(0, -math.sin(t) * 1))) for t in [math.radians(x) for x in (0, 50, 100, 140, 180, 220, 260, 310)]]
        if z >= 1: Q = [pr(-.022, .098 * z), pr(.004, .100 * z), pr(.026, .080 * z)]; Q = [[p - V((0, 0, .040 * z)) + a * .004 for p in q] for q in Q]; loft('pad2', Q, 'suit', 'upper_' + sd, .005); cord('pad2rim', Q[0], .007, 'metal', 'upper_' + sd, True, 5)
        Q = [pr(-.018, .088 * z), pr(.012 * z, .088 * z), pr(.044 * z, .060 * z), pr(.058 * z, .022 * z)]; loft('pad', Q, 'gold' if kind == 'Captain' else 'trim', 'upper_' + sd, .005); cord('padrim', Q[0], .0075, 'metal', 'upper_' + sd, True, 5)
        if kind == 'Trooper': cord('spike', [C + a * .035, C + a * .085 + V((s * .01, 0, .035)), C + a * .120 + V((s * .012, .01, .085))], [.034, .021, .002], 'metal', 'upper_' + sd, n=7)
        if kind == 'Shield': [cord('stud', [C + a * .050 + f * q, C + a * .125 + f * q * 1.25], [.024, .003], 'metal', 'upper_' + sd, n=6) for q in (-.055, .055)]
        for k in range(2): hoop('elbow', El - u * (.012 - .024 * k), u, .034, .014, 'metal', 'upper_' + sd, n=12)
        plate(El + d * .018, Ha - d * .004, ((0, .044), (.28, .060), (.80, .069), (1, .058)), (s, -.35, 0), 'trim', 'fore_' + sd, 'metal', 'metal', .008); q = V((s, -.35, 0)).normalized(); cord('armlight', [El + d * .070 + q * .076, El + d * .125 + q * .086], [.0062, .0048], 'glow', 'fore_' + sd, n=5)
        P = Ha + d * .050; egg('palm', P, (.038, .046, .050), 'dark', 'hand_' + sd, u=12, v=8); loft('handplate', [[P + V((s * x, y, z)) for y, z in ((-.034, .030), (.034, .030), (.028, -.030), (-.028, -.030))] for x in (.026, .044)], 'suit', 'hand_' + sd, .004)
        for k in range(3): w = P + V((s * .002, -.032 + .032 * k, -.022)); limb('finger', w, w + V((-s * .014, -.006, -.064)), .0175, .0145, 'dark', 'hand_' + sd, n=7)
        limb('thumb', P + V((-s * .012, -.038, .010)), P + V((-s * .036, -.072, -.020)), .017, .014, 'dark', 'hand_' + sd, n=7)
        # legs
        Hp, Kn, Fo = V((s * .070, 0, .565)), V((s * .088, -.012, .335)), V((s * .098, .008, .120)); dl = (Fo - Kn).normalized()
        limb('thigh', Hp, Kn, .062, .050, 'dark', 'thigh_' + sd, n=10); plate(Hp.lerp(Kn, .20), Hp.lerp(Kn, .80), ((0, .066), (.35, .078), (1, .062)), (s * .5, -1, 0), 'suit', 'thigh_' + sd)
        if not light: loft('hipplate', [[V((s * (.128 + e), y, z - q)) for y, z, q in ((-.055, .650, 0), (.055, .650, 0), (.062, .560, 0), (0, .520, 0), (-.062, .560, 0))] for e in (0, .022)], 'trim', 'hips', .004)
        for k in range(2): hoop('kneeb', Kn + V((0, 0, .014 - .028 * k)), (0, 0, 1), .042, .016, 'metal', 'shin_' + sd, n=12)
        r = .040; o = Kn + V((0, -.036, .006)); hp = lambda k, y: [o + V((x * k, y, z * k)) for x, z in ((0, .062), (.040, .022), (.034, -.032), (0, -.056), (-.034, -.032), (-.040, .022))]; loft('kneepad', [hp(1, .01), hp(.95, -.016), hp(.35, -.040)], 'trim', 'shin_' + sd, .004)
        w = 1.12 if heavy else .92 if light else 1; plate(Kn + dl * .045, Fo + dl * .035, ((0, .054 * w), (.30, .074 * w), (.80, .084 * w), (1, .076 * w)), (s * .25, -1, 0), 'suit', 'shin_' + sd, None, 'trim', .010); cord('shinlight', [Kn + dl * .095 + V((s * .018, -.094 * w, 0)), Kn + dl * .170 + V((s * .020, -.104 * w, 0))], [.0062, .0045], 'glow', 'shin_' + sd, n=5)
        BO = lambda k, z, y0, y1: [V((s * .098 + x * k * w, y, z)) for x, y in ((-.044, y0), (.044, y0), (.076, y0 + .05), (.072, y1 - .02), (.045, y1), (-.045, y1), (-.072, y1 - .02), (-.076, y0 + .05))]
        loft('boot', [BO(1.02, .024, -.158, .082), BO(1.0, .058, -.146, .080), BO(.90, .092, -.082, .074), BO(.82, .128, -.056, .062)], 'suit2', 'foot_' + sd, .006); loft('toecap', [[V((s * .098 + x * w, y, z)) for x, y, z in ((-.048, -.166, .030), (.048, -.166, .030), (.080, -.100, .030), (.066, -.080, .086), (-.066, -.080, .086), (-.080, -.100, .030))], [V((s * .098 + x * w, y, z)) for x, y, z in ((-.040, -.150, .062), (.040, -.150, .062), (.066, -.104, .066), (.056, -.084, .094), (-.056, -.084, .094), (-.066, -.104, .066))]], 'trim', 'foot_' + sd, .004)
        loft('sole', [BO(1.06, 0, -.164, .086), BO(1.08, .024, -.168, .088)], 'dark', 'foot_' + sd, .004); cord('soleglow', BO(1.09, .026, -.169, .089), .0048, 'glow', 'foot_' + sd, True, 5)
    def cloth(W0, W1, z0, z1, m, y0=.225, wave=.014, n=8, x0=0):
        bm = bmesh.new(); GR = [[bm.verts.new((x0 + (-.5 + i / n) * (W0 + (W1 - W0) * j / 7), y0 + .13 * (j / 7) ** 1.3 + wave * (1 if i % 2 else -1) * (j / 7), z0 + (z1 - z0) * j / 7 - (.05 if i % 2 and j == 7 else 0))) for i in range(n + 1)] for j in range(8)]
        for j in range(7):
            for i in range(n): bm.faces.new((GR[j][i], GR[j][i + 1], GR[j + 1][i + 1], GR[j + 1][i]))
        bmesh.ops.solidify(bm, geom=list(bm.faces), thickness=.009); G.put('cape', bm, m, 'chest', False)
    if kind == 'Captain': cloth(.34, .56, 1.0, .12, 'red', .262, .020)
    if kind == 'Sniper': cloth(.30, .40, 1.0, .46, 'trim', .222, .014)
    J = [('root', (0, 0, 0), (0, 0, .2), None), ('hips', (0, 0, .57), (0, 0, .69), 'root'), ('spine', (0, 0, .69), (0, 0, .77), 'hips'), ('chest', (0, 0, .77), (0, 0, .99), 'spine'), ('neck', (0, 0, .99), (0, 0, 1.06), 'chest'), ('head', (0, 0, 1.06), (0, 0, 1.38), 'neck')]
    for sd, s in (('p', 1), ('n', -1)):
        J += [('upper_' + sd, (s * .172, 0, .945), (s * .232, .012, .775), 'chest'), ('fore_' + sd, (s * .232, .012, .775), (s * .258, -.022, .610), 'upper_' + sd), ('hand_' + sd, (s * .258, -.022, .610), (s * .266, -.034, .530), 'fore_' + sd),
              ('thigh_' + sd, (s * .070, 0, .565), (s * .088, -.012, .335), 'hips'), ('shin_' + sd, (s * .088, -.012, .335), (s * .098, .008, .120), 'thigh_' + sd), ('foot_' + sd, (s * .098, .008, .120), (s * .098, -.10, .03), 'shin_' + sd)]
    X = Matrix.Diagonal((K['h'] * K['w'], K['h'] * K['w'], K['h'], 1)); hx = Matrix.Diagonal((K['h'],) * 3 + (1,)); face = ('head', 'neck', 'mouth', 'brow_p', 'brow_n')
    sc = lambda p: tuple(X @ V(p)); hs = lambda p: tuple(hx @ HS @ V(p)); J = [(n, sc(a), sc(b), p) for n, a, b, p in J]
    J += [('mouth', hs((0, -.052, 1.104)), hs((0, -.152, 1.104)), 'head')] + [('brow_' + sd, hs((s * .126, -.085, 1.262)), hs((s * .126, -.185, 1.262)), 'head') for sd, s in (('p', 1), ('n', -1))]
    for o, b in PARTS: o.data.transform(hx if b in face or o.name.startswith(('collar', 'goldcollar')) else X)
    arm = make_armature('GreyRig', J)
    for o, b in PARTS: skin(o, arm, rigid=b)
    mesh = join([o for o, _ in PARTS], 'Grey' + kind); bind(mesh, arm)
    for m in mesh.data.materials: m.name = 'Grey_' + (kind if m.name.split('.')[0] == 'trim' else '') + m.name.split('.')[0]
    return arm, mesh

def face(fear=0.0, lift=0.0):
    """fear: 0 = cross, 1 = scared (brows up in the middle, mouth open), below 0 = extra cross. lift: raises one brow."""
    return {'brow_p': ('w', 0, 40 * fear + lift, 0), 'brow_n': ('w', 0, -40 * fear, 0), 'mouth': ('loc', 0, .071 * max(0, fear), 0)}
FEAR = {'Hit': {0: 0, 3: 1, 12: 0}, 'Beamed': {0: .2, 6: 1, 20: 1}, 'Fall': {0: 1, 10: 1}, 'Fire': {0: -.2, 2: -.35, 8: -.2}, 'Aim': {0: -.2, 20: -.2, 40: -.2}, 'Run': {}, 'Hover': {}, 'Idle': {}}
def grey_actions(arm):
    """The old clips with faces added, so the game needs no new code."""
    real = G.action
    def with_face(a, name, frames, keys, loop=True): real(a, name, frames, {f: {**p, **face(FEAR[name].get(f, 0), 30 if name == 'Idle' and f == 30 else 0)} for f, p in keys.items()}, loop)
    G.action = with_face
    try: OLD(arm)
    finally: G.action = real
OLD = G.grey_actions

if __name__ == '__main__':
    from export_table import material_table
    out_ = sys.argv[-1]; T = {}
    for kind in KIND:
        reset()
        for a in list(bpy.data.actions): bpy.data.actions.remove(a)
        arm, mesh = build_grey(kind); grey_actions(arm); export_fbx(os.path.join(out_, 'Grey' + kind + '.fbx'), arm, mesh)
        for e in material_table(mesh): T.setdefault(e['name'], e)
        print('EXPORTED', kind, tri_count([mesh]), len(mesh.data.materials), 'height %.3f' % mesh.dimensions.z)
    json.dump({'materials': list(T.values())}, open(os.path.join(out_, 'Grey_Materials.json'), 'w'), indent=1)
