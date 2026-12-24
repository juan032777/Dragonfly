# Bolt (P, Dec 24): an old Earth toaster the Greys took, didn't understand, and wired up as a cleaning robot. He helps Flex escape and gives his life for it. Our own design; see claude/story-opening-final.md.
# Usage: python3 rig_bolt.py <folder>   writes Bolt.fbx and Bolt_Materials.json. Faces Blender -Y. Metres: 0.88 wide, 0.82 tall with the toast down.
# Faces are swapped by sliding small parts out of the glass: lid_g/lid_b (closed eyes), brow_g/brow_b, m_smile, m_firm, m_oh. 'loc' z 0 = shown for m_smile, hidden for the rest.
import sys, os, math, json, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix
from shapely.geometry import Polygon, Point, box as sbox
from shapely.ops import unary_union
from kit import reset, mat
from rig_common import *
import rig_grey as G, rig_flex_d as F
from rig_grey import egg, limb, hoop
from rig_flex_d import cord
V = Vector; MM = {}
COL = {'enamel': '#f8c93c', 'primer': '#b98526', 'steel': '#9aa4aa', 'chrome': '#dfe6ea', 'dark': '#171b22', 'glass': '#0d141c', 'crackl': '#8fb9c6', 'eye': '#2cc4ea', 'eyehi': '#a4f3ff', 'white': '#ffffff', 'dim': '#2c8ea3', 'knob': '#d9452f', 'hot': '#ff7a1e',
       'crust': '#8a4a1c', 'toast': '#d08a3c', 'crumb': '#f2cf8e', 'scorch': '#5a2c12', 'bris': '#5fb3a2', 'bris2': '#8fd6c2', 'bris3': '#b9ead9', 'hose': '#444c56', 'light': '#8dff4a', 'cream': '#fff0cf', 'magnet': '#3f7fe0'}
GLOW = {'eye': 1.15, 'eyehi': 1.0, 'white': 1.8, 'dim': .5, 'hot': 1.8, 'light': 1.8, 'crackl': .25}
def M(n):
    if n not in MM:
        c = COL[n]
        if n in GLOW: m = mat(n, c, rough=.3, emit=c, emit_str=GLOW[n], coat=0)
        elif n == 'chrome': m = mat(n, c, metal=.95, rough=.13, coat=0)
        elif n in ('steel', 'hose'): m = mat(n, c, metal=.8, rough=.42, coat=0)
        else: m = mat(n, c, rough={'enamel': .22, 'glass': .06, 'dark': .4, 'knob': .2, 'magnet': .3}.get(n, .82), coat={'enamel': .7, 'glass': .5, 'knob': .5}.get(n, 0))
        MM[n] = m
    return MM[n]
# ---------------------------------------------------------------- the shell: a round-shouldered old toaster
PRO = [(.150, .398, .246), (.165, .418, .262), (.200, .431, .272), (.280, .439, .279), (.380, .442, .281), (.470, .440, .280), (.545, .433, .273), (.605, .415, .258), (.650, .385, .232), (.680, .345, .200), (.696, .300, .165), (.702, .262, .135)]; PW = 4.2
def prof(z):
    for (z0, a0, b0), (z1, a1, b1) in zip(PRO, PRO[1:]):
        if z <= z1: q = max(0, (z - z0) / (z1 - z0)); q = q * q * (3 - 2 * q) * .3 + q * .7; return a0 + (a1 - a0) * q, b0 + (b1 - b0) * q
    return PRO[-1][1:]
DENTS = [(V((-.335, -.215, .590)), .135, .042), (V((.40, -.17, .24)), .085, .020), (V((.30, .20, .63)), .12, .028), (V((.300, -.225, .612)), .085, .034)]
def dent(p):
    for c, r, d in DENTS:
        q = (p - c).length / r
        if q < 1: k = (1 - q * q) ** 1.5; p = p + (V((0, 0, .42)) - p).normalized() * d * k
    return p
def front(x, z): a, b = prof(z); return dent(V((x, -b * max(0, 1 - abs(x / a) ** PW) ** (1 / PW), z)))
def fn(x, z): e = .004; n = (front(x + e, z) - front(x - e, z)).cross(front(x, z + e) - front(x, z - e)).normalized(); return n if n.y < 0 else -n
def shell():
    bm = bmesh.new(); n = 72; R = []; f = lambda t: math.copysign(abs(t) ** (2 / PW), t); zs = []
    for (z0, _, _), (z1, _, _) in zip(PRO, PRO[1:]): k = max(1, round((z1 - z0) / .022)); zs += [z0 + (z1 - z0) * i / k for i in range(k)]
    for z in zs + [PRO[-1][0]]: a, b = prof(z); R.append([bm.verts.new(dent(V((a * f(math.cos(i / n * math.tau)), b * f(math.sin(i / n * math.tau)), z)))) for i in range(n)])
    for A, B in zip(R, R[1:]): [bm.faces.new((A[i], A[(i + 1) % n], B[(i + 1) % n], B[i])) for i in range(n)]
    bm.faces.new(R[0][::-1]); bm.faces.new(R[-1]); G.put('shell', bm, 'enamel', 'body')
def decal(name, x, z, outline, m, lift, bone='body', dome=0):
    """A flat patch lying on the front of the shell: outline in (x, z)."""
    bm = bmesh.new(); c = bm.verts.new(front(x, z) + fn(x, z) * (lift + dome)); R = [bm.verts.new(front(x + u, z + w) + fn(x + u, z + w) * lift) for u, w in outline]; B = [bm.verts.new(front(x + u, z + w) - fn(x + u, z + w) * .004) for u, w in outline]; k = len(R)
    for i in range(k): j = (i + 1) % k; bm.faces.new((c, R[i], R[j])); bm.faces.new((R[i], B[i], B[j], R[j]))
    G.put(name, bm, m, bone, False)
def chip(rnd, x, z, r):
    a = [rnd.uniform(.55, 1.15) for _ in range(9)]; o = lambda k: [(math.cos(i * .698) * r * a[i] * k, math.sin(i * .698) * r * a[i] * k * .8) for i in range(9)]; decal('chip', x, z, o(1.28), 'primer', .0012); decal('chip2', x, z, o(1), 'steel', .0024)
SW, SH, SZ = .292, .150, .432
def scr(u, w, lift=0): x, z = u * SW, SZ + w * SH; r = min(1, (abs(u) ** 4 + abs(w) ** 4) ** .25); return front(x, z) + V((0, -1, 0)) * (.010 + .016 * (1 - r ** 4) + lift)
def screen():
    bm = bmesh.new(); n = 56; g = lambda t: math.copysign(abs(t) ** .5, t); O = [(g(math.cos(i / n * math.tau)), g(math.sin(i / n * math.tau))) for i in range(n)]; c = bm.verts.new(scr(0, 0)); R = [[bm.verts.new(scr(u * k, w * k)) for u, w in O] for k in (.25, .5, .72, .88, 1)]
    for i in range(n): bm.faces.new((c, R[0][i], R[0][(i + 1) % n]))
    for A, B in zip(R, R[1:]): [bm.faces.new((A[i], A[(i + 1) % n], B[(i + 1) % n], B[i])) for i in range(n)]
    G.put('glass', bm, 'glass', 'body'); cord('bezel', [scr(u * 1.02, w * 1.035, -.004) for u, w in O], .0135, 'chrome', 'body', cyc=True, n=10)
def onglass(x, z, lift): return scr(x / SW, (z - SZ) / SH, lift)
def line(name, pts, r, m, bone, lift=.004, n=8): cord(name, [onglass(x, z, lift) for x, z in pts], r, m, bone, n=n); [egg(name + 'e', onglass(*p, lift), (r if not isinstance(r, list) else r[0],) * 3, m, bone, u=10, v=6) for p in ((pts[0], pts[-1]) if not isinstance(r, list) else ())]
def disc(name, x, z, rx, rz, m, bone, lift, zmax=None, th=.007):
    bm = bmesh.new(); n = 36; O = [(math.cos(i / n * math.tau) * rx, math.sin(i / n * math.tau) * rz) for i in range(n)]
    if zmax is not None: O = [(u, min(w, zmax + .12 * u)) for u, w in O]
    c = bm.verts.new(onglass(x, z, lift + th)); R = [[bm.verts.new(onglass(x + u * k, z + w * k, lift + th * q)) for u, w in O] for k, q in ((.55, .92), (.85, .62), (1, 0), (1, -1.2))]
    for i in range(n): bm.faces.new((c, R[0][i], R[0][(i + 1) % n]))
    for A, B in zip(R, R[1:]): [bm.faces.new((A[i], A[(i + 1) % n], B[(i + 1) % n], B[i])) for i in range(n)]
    G.put(name, bm, m, bone)
# ---------------------------------------------------------------- bread
def slab(name, poly, t, m, bone, at, bev=0, tilt=0):
    if poly.geom_type != 'Polygon':
        for g_ in poly.geoms:
            if g_.area > 2e-5: slab(name, g_, t, m, bone, at, bev, tilt)
        return
    bm = bmesh.new(); E = []
    for ring in [poly.exterior, *poly.interiors]: c = list(ring.coords)[:-1]; vs = [bm.verts.new((x, 0, z)) for x, z in c]; E += [bm.edges.new((vs[i], vs[(i + 1) % len(vs)])) for i in range(len(vs))]
    bmesh.ops.triangle_fill(bm, use_beauty=True, edges=E); fs = list(bm.faces); g = bmesh.ops.extrude_face_region(bm, geom=fs); bmesh.ops.translate(bm, vec=(0, t, 0), verts=[v for v in g['geom'] if isinstance(v, bmesh.types.BMVert)]); bmesh.ops.translate(bm, vec=(0, -t / 2, 0), verts=bm.verts); bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    if bev: bmesh.ops.bevel(bm, geom=[e for e in bm.edges if len(e.link_faces) == 2 and e.calc_face_angle(0) > 1.2], offset=bev, segments=2, affect='EDGES', profile=.5, clamp_overlap=True)
    bmesh.ops.transform(bm, matrix=Matrix.Translation(at) @ Matrix.Rotation(math.radians(tilt), 4, 'Y'), verts=bm.verts); return G.put(name, bm, m, bone, False)
def bread(at, bone, bitten, tilt):
    base = sbox(-.150, -.200, .150, .08).buffer(.030); lobes = [Point(s * .088, .095).buffer(1, 24) for s in (-1, 1)]; from shapely.affinity import scale as sc; lobes = [sc(Point(s * .090, .098).buffer(1, 24), .118, .098, origin=(s * .090, .098)) for s in (-1, 1)]
    whole = unary_union([base, *lobes, sbox(-.1, .05, .1, .165)]).buffer(-.018).buffer(.036).buffer(-.018).simplify(.0012); inner = whole.buffer(-.021); bite = unary_union([Point(.215, .175).buffer(.052, 12), Point(.150, .200).buffer(.044, 12), Point(.222, .098).buffer(.040, 12)]) if bitten else Point(9, 9).buffer(.1)
    slab('crust', whole.difference(inner).difference(bite), .062, 'crust', bone, at, .010, tilt); slab('browned', inner.buffer(.004).difference(bite), .055, 'toast', bone, at, 0, tilt); slab('crumb', inner.buffer(-.026).buffer(.008).difference(bite.buffer(.010)).simplify(.001), .058, 'crumb', bone, at, 0, tilt)
    slab('scorch', Polygon([(.022, .118), (-.066, -.012), (-.012, -.012), (-.034, -.112), (.064, .030), (.010, .030)]).buffer(.004), .0605, 'scorch', bone, at, 0, tilt)       # the burn mark that gave him his name

def build():
    MM.clear(); G.PARTS.clear(); G.M = M; rnd = random.Random(6); shell()
    # chrome skirt and top plate with two slots
    f = lambda t: math.copysign(abs(t) ** (2 / PW), t); el = lambda a, b, z: [V((a * f(math.cos(i / 60 * math.tau)), b * f(math.sin(i / 60 * math.tau)), z)) for i in range(60)]
    def band(name, S, m):
        bm = bmesh.new(); R = [[bm.verts.new(p) for p in el(*s)] for s in S]
        for A, B in zip(R, R[1:]): [bm.faces.new((A[i], A[(i + 1) % 60], B[(i + 1) % 60], B[i])) for i in range(60)]
        bm.faces.new(R[0][::-1]); bm.faces.new(R[-1]); G.put(name, bm, m, 'body')
    band('base', [(.41, .255, .108), (.445, .290, .112), (.458, .300, .128), (.456, .299, .146), (.442, .284, .160), (.42, .26, .166)], 'chrome'); band('top', [(.285, .150, .694), (.300, .163, .700), (.298, .161, .710), (.284, .148, .715), (.27, .14, .716)], 'chrome')
    for y in (-.068, .068): G.box('slot', (0, y, .7135), (.440, .076, .012), 'dark', 'body', bev=.005); G.box('coil', (0, y, .7165), (.425, .060, .010), 'hot', 'body', bev=.004)
    screen()
    # face. Rest = a small brave smile, one good eye, one that never opens fully
    disc('eye', .118, .452, .078, .090, 'eye', 'body', .000); disc('iris', .122, .447, .050, .060, 'eyehi', 'body', .0062, th=.003); disc('glint', .094, .487, .019, .022, 'white', 'body', .0092, th=.003); disc('glint2', .150, .415, .009, .010, 'white', 'body', .0088, th=.002)
    disc('eyeb', -.122, .436, .072, .082, 'dim', 'body', .000, zmax=.012); line('droop', [(-.200, .438), (-.165, .446), (-.122, .449), (-.080, .457), (-.048, .463)], .0075, 'eye', 'body', .006)
    for P in ([(-.292, .520), (-.236, .500), (-.206, .515), (-.150, .478), (-.112, .492), (-.050, .468)], [(-.206, .515), (-.190, .556), (-.160, .582)], [(-.236, .500), (-.262, .452), (-.250, .420), (-.276, .384)], [(-.150, .478), (-.136, .430), (-.158, .398)]): line('crack', P, [.0030 - .0004 * i for i in range(len(P))], 'crackl', 'body', .0085, n=5)
    HID = .030      # how deep the hidden faces sit
    line('smile', [(-.058, .346), (-.034, .334), (0, .329), (.034, .334), (.058, .346)], .0072, 'eye', 'm_smile', .005); line('firm', [(-.050, .334), (0, .340), (.050, .334)], .0078, 'eye', 'm_firm', .005 - HID); hoop('oh', onglass(0, .335, .004 - HID), (0, 1, 0), .024, .0068, 'eye', 'm_oh', n=22)
    for s, b, x, z in ((1, 'g', .118, .452), (-1, 'b', -.122, .436)):
        disc('lid', x, z, .092, .100, 'glass', 'lid_' + b, .0135 - HID, th=.003); line('lash', [(x - .062, z + .002), (x - .030, z - .012), (x, z - .016), (x + .030, z - .012), (x + .062, z + .002)], .0068, 'eye' if s > 0 else 'dim', 'lid_' + b, .018 - HID)
        line('brow', [(x - s * .070, z + .078), (x, z + .100), (x + s * .070, z + .124)] if s > 0 else [(x + .070, z + .066), (x, z + .084), (x - .070, z + .104)], .0095, 'eye' if s > 0 else 'dim', 'brow_' + b, .016 - HID)
    # his life so far: chips, a riveted patch, a dial, somebody's fridge magnet
    for x, z, r in ((-.395, .300, .020), (-.375, .215, .014), (.385, .545, .022), (.392, .470, .013), (.402, .400, .012), (-.180, .642, .016), (.120, .655, .011), (.250, .195, .013), (-.402, .420, .011), (.360, .285, .010)): chip(rnd, x, z, r)
    q = [(-.060, -.036), (.052, -.044), (.060, .034), (-.050, .042)]; decal('patch', -.285, .610, [(u * math.cos(.3) - w * math.sin(.3), u * math.sin(.3) + w * math.cos(.3)) for u, w in q], 'steel', .009); [egg('rivet', front(-.285 + (u * math.cos(.3) - w * math.sin(.3)) * .78, .610 + (u * math.sin(.3) + w * math.cos(.3)) * .74) + fn(-.285, .610) * .010, (.0065,) * 3, 'chrome', 'body', u=10, v=6) for u, w in q]
    p, nn = front(.335, .226), fn(.335, .226); hoop('dialring', p + nn * .004, nn, .033, .006, 'chrome', 'body', n=26); egg('dial', p + nn * .006, (.028, .012, .028), 'cream', 'body', u=20, v=10); cord('tick', [p + nn * .019, p + nn * .017 + V((.012, 0, .017))], .0035, 'knob', 'body')
    decal('star', -.335, .228, [(math.sin(i * math.pi / 5) * (.034 if i % 2 == 0 else .016), math.cos(i * math.pi / 5) * (.034 if i % 2 == 0 else .016)) for i in range(10)], 'magnet', .010, dome=.006)
    for z in (.182, .197): cord('trim', [front(x, z) + fn(x, z) * .001 for x in [-.27 + .027 * i for i in range(21)]], .0032, 'cream', 'body', n=6)
    # toast, lever, antenna
    bread(V((0, -.068, .625)), 'toast_a', True, 2.5); bread(V((.006, .068, .612)), 'toast_b', False, -3)
    G.box('leverslot', (-.440, 0, .470), (.014, .034, .250), 'dark', 'body', bev=.006); limb('leverarm', (-.42, 0, .400), (-.488, 0, .400), .013, .013, 'steel', 'lever', n=10); egg('leverknob', (-.514, 0, .400), (.034, .058, .026), 'knob', 'lever', u=22, v=12); egg('kshine', (-.514, -.020, .4215), (.012, .018, .005), 'cream', 'lever', u=10, v=6)
    a0 = V((-.225, .150, .690)); cord('spring', [a0 + V((math.cos(t * .9) * .013, math.sin(t * .9) * .013, t * .0052)) for t in range(30)], .0036, 'chrome', 'ant', n=5); cord('wire', [a0 + V((0, 0, .150)), a0 + V((-.004, .004, .200)), a0 + V((-.022, .004, .240))], .005, 'hose', 'ant'); egg('antlight', a0 + V((-.026, .004, .256)), (.020,) * 3, 'light', 'ant', u=14, v=10)
    # his back: the box the Greys bolted on, with two cables into the shell
    back = lambda x, z: dent(V((x, prof(z)[1] * max(0, 1 - abs(x / prof(z)[0]) ** PW) ** (1 / PW), z))); G.box('greybox', (.05, .300, .430), (.300, .070, .220), 'dark', 'body', bev=.018); G.box('greyplate', (.05, .338, .430), (.250, .012, .170), 'hose', 'body', bev=.005)
    for k in range(5): G.box('strip', (.05 - .080 + .040 * k, .346, .455), (.018, .008, (.050, .080, .035, .095, .060)[k]), 'light', 'body', bev=.003)
    G.box('greyslot', (.05, .346, .372), (.170, .006, .014), 'light', 'body', bev=.002); [egg('bolt_', (.05 + sx * .108, .345, .430 + sz * .070), (.009,) * 3, 'chrome', 'body', u=10, v=6) for sx in (-1, 1) for sz in (-1, 1)]
    cord('cable', [V((-.09, .300, .480)), V((-.150, .345, .520)), V((-.215, .335, .500)), V((-.250, .290, .440)), back(-.255, .400)], .014, 'hose', 'body', n=8); cord('cable2', [V((-.09, .300, .400)), V((-.140, .335, .360)), V((-.205, .320, .300)), back(-.230, .260)], .010, 'knob', 'body', n=8)
    for z in (.182, .197): cord('trimb', [back(x, z) + V((0, .001, 0)) for x in [-.27 + .027 * i for i in range(21)]], .0032, 'cream', 'body', n=6)
    # the arm: an old shower hose with a fork for a hand
    S_, E_, W_ = V((.440, 0, .400)), V((.590, -.030, .345)), V((.650, -.105, .245)); egg('socket', S_, (.022, .050, .050), 'chrome', 'body'); C = []
    for i in range(19): t = i / 18; C.append((1 - t) ** 2 * S_ + 2 * t * (1 - t) * (E_ + V((.035, .02, .045))) + t * t * W_)
    cord('hose', C, .017, 'hose', 'ARM', n=10); [hoop('hosering', C[i], C[min(18, i + 1)] - C[max(0, i - 1)], .0185, .0050, 'steel', 'ARM', n=14) for i in range(1, 18)]
    d = (W_ - C[-3]).normalized(); hoop('cuff', W_, d, .021, .008, 'chrome', 'hand', n=18); sd = V((0, -1, 0)).cross(d).normalized(); sd = V((1, 0, .1)) - d * V((1, 0, .1)).dot(d); sd.normalize(); up = sd.cross(d).normalized(); X = lambda s, l, h=0: W_ + sd * s + d * l + up * h
    bm = bmesh.new(); ol = [(-.011, 0), (-.010, .045), (-.020, .070), (-.045, .092), (-.050, .112), (.050, .112), (.045, .092), (.020, .070), (.010, .045), (.011, 0)]; A = [bm.verts.new(X(s, l, .007 - 60 * .0 - (.012 if l > .08 else 0))) for s, l in ol]; B = [bm.verts.new(X(s, l, -.007 - (.012 if l > .08 else 0))) for s, l in ol]; bm.faces.new(A); bm.faces.new(B[::-1]); [bm.faces.new((A[i], A[(i + 1) % 10], B[(i + 1) % 10], B[i])) for i in range(10)]
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bmesh.ops.bevel(bm, geom=list(bm.edges), offset=.003, segments=2, affect='EDGES'); G.put('forkpalm', bm, 'chrome', 'hand', False)
    for k, s in enumerate((-.042, -.014, .014, .042)):      # three tines are fingers, the outer one is bent into a thumb
        P = [X(s, .106, -.012), X(s, .150, -.010), X(s * .98, .190, -.002), X(s * .92, .218, .010)] if k else [X(s, .100, -.012), X(s - .030, .118, -.010), X(s - .052, .142, -.004), X(s - .056, .168, .006)]; cord('tine', P, [.0098, .0092, .0080, .0050], 'chrome', 'hand', n=8); egg('tip', P[-1], (.0056,) * 3, 'chrome', 'hand', u=8, v=6)
    # an old broom for feet: three thick rows, bent and uneven
    G.box('broomhead', (0, 0, .112), (.70, .40, .03), 'dark', 'body', bev=.01)
    ring = [V((.428 * f(math.cos(i / 720 * math.tau)), .268 * f(math.sin(i / 720 * math.tau)), 0)) for i in range(721)]; dist = [0]
    for a_, b_ in zip(ring, ring[1:]): dist.append(dist[-1] + (b_ - a_).length)
    def around(t):      # evenly spaced along the edge, not by angle
        t = (t % 1) * dist[-1]; i = next(j for j in range(1, 721) if dist[j] >= t); q = (t - dist[i - 1]) / max(1e-9, dist[i] - dist[i - 1]); return ring[i - 1].lerp(ring[i], q)
    for row, (k, n, z0, spl) in enumerate(((.82, 72, .118, .08), (.92, 96, .120, .16), (1.0, 112, .122, .30))):
        for i in range(n):
            e_ = around((i + .5 * (row % 2) + rnd.uniform(-.25, .25)) / n) * k; x, y = e_.x, e_.y; o = V((x / .43 ** 2, y / .27 ** 2, 0)).normalized(); L = z0 - rnd.uniform(.000, .012); w = rnd.uniform(-.35, .35); sd_ = V((-o.y, o.x, 0)); p0 = V((x, y, z0)); sp = spl * rnd.uniform(.7, 1.35)
            pts = [p0, p0 + (o * sp * .25 + sd_ * w * .10) * L - V((0, 0, L * .42)), p0 + (o * sp * .75 + sd_ * w * .34) * L - V((0, 0, L * .78)), p0 + (o * sp * 1.25 + sd_ * w * .62) * L - V((0, 0, L))]; cord('bristle', pts, [.0125, .0140, .0115, .0035], ('bris', 'bris2', 'bris2', 'bris3')[rnd.randrange(4)] if row else 'bris', 'brush', n=5)
    up_ = lambda n, p, par, l=.06: (n, tuple(p), tuple(V(p) + V((0, 0, l))), par)
    J = [up_('root', (0, 0, 0), None, .1), up_('body', (0, 0, .14), 'root', .3), up_('brush', (0, 0, .125), 'root', .05), up_('toast_a', (0, -.068, .5), 'body'), up_('toast_b', (0, .068, .5), 'body'), up_('lever', (-.44, 0, .40), 'body'), up_('ant', a0, 'body', .2)]
    J += [up_(n, p, 'body', .03) for n, p in (('lid_g', (.118, -.28, .452)), ('lid_b', (-.122, -.28, .436)), ('brow_g', (.118, -.28, .55)), ('brow_b', (-.122, -.28, .53)), ('m_smile', (0, -.28, .33)), ('m_firm', (0, -.28, .335)), ('m_oh', (0, -.28, .336)))]
    J += [('arm_a', tuple(S_), tuple(E_), 'body'), ('arm_b', tuple(E_), tuple(W_), 'arm_a'), ('hand', tuple(W_), tuple(W_ + d * .1), 'arm_b')]
    arm = make_armature('BoltRig', J)
    for o, b in G.PARTS:
        if b == 'ARM': skin(o, arm, candidates=lambda p: ['arm_a', 'arm_b'], falloff=3)
        else: skin(o, arm, rigid=b)
    mesh = join([o for o, _ in G.PARTS], 'Bolt'); bind(mesh, arm)
    for m in mesh.data.materials: m.name = 'Bolt_' + m.name.split('.')[0]
    return arm, mesh

# ---------------------------------------------------------------- moves
SHOW = .030
FACE = {'smile': (), 'firm': ('m_firm', 'brow_g', 'brow_b'), 'oh': ('m_oh',), 'soft': ('lid_b',), 'shut': ('lid_g', 'lid_b'), 'sad': ('m_smile_', 'lid_b')}
def bolt_actions(arm):
    T = math.tau; S = lambda f, n, k=1, o=0: math.sin(T * k * f / n + o); W = lambda x=0, y=0, z=0: ('w', x, y, z); L = lambda y=0, z=0, x=0: ('loc', x, y, z); BN = [b.name for b in arm.pose.bones]
    def P(face='smile', blink=False, pop=0, popb=None, lever=None, **k):
        o = {b: W() for b in BN}; popb = pop * .6 if popb is None else popb; o['toast_a'] = L(.215 * pop); o['toast_b'] = L(.215 * popb); o['lever'] = L(.150 * (min(1, pop) if lever is None else lever)); o['root'] = L(); m = {'smile': 'm_smile', 'firm': 'm_firm', 'oh': 'm_oh', 'soft': 'm_smile'}[face]
        o['m_smile'] = L(0, 0 if m == 'm_smile' else -SHOW * 1.1); o['m_firm'] = L(0, SHOW if m == 'm_firm' else 0); o['m_oh'] = L(0, SHOW if m == 'm_oh' else 0)
        for b in ('brow_g', 'brow_b'): o[b] = L(0, SHOW if face == 'firm' else 0)
        o['lid_g'] = L(0, SHOW if blink else 0); o['lid_b'] = L(0, SHOW if blink or face == 'soft' else 0); o.update(k); bd, bz = o['body'], o['brush']; o['brush'] = W(bd[1] * .94 + bz[1], bd[2] * .94 + bz[2], bd[3] * .9 + bz[3]); rt = o['root']; o['root'] = ('loc', rt[1], rt[2] + .27 * abs(math.sin(math.radians(bd[1]))) + .42 * abs(math.sin(math.radians(bd[2]))), rt[3]); return o      # the broom leans with him
    blinkat = lambda f, *q: any(a <= f < a + 3 for a in q); hang = dict(arm_a=W(0, 14, 0))
    # Idle: breathes, blinks, the antenna wobbles, the good eye looks round
    action(arm, 'Idle', 96, {f: P(blink=blinkat(f, 40, 47), root=L(.006 * abs(S(f, 96, 2))), body=W(1.2 * S(f, 96), 1.6 * S(f, 96, 1, .6), 3 * S(f, 96, 1, 1.2)), ant=W(5 * S(f, 96, 3), 7 * S(f, 96, 2), 0), brush=W(0, 0, -2 * S(f, 96)), arm_a=W(0, 14 + 4 * S(f, 96), 0), arm_b=W(3 * S(f, 96, 2), 0, 0)) for f in range(0, 97, 1) if f % 6 == 0 or 38 <= f <= 51})
    # Roll: leans into it, the broom swishes
    action(arm, 'Roll', 24, {f: P(root=L(.012 * abs(S(f, 24, 2))), body=W(5.5 + 1.5 * S(f, 24, 2), 2.5 * S(f, 24), 0), ant=W(-24 + 6 * S(f, 24, 2, .5), 6 * S(f, 24), 0), brush=W(-3, 1.5 * S(f, 24), 7 * S(f, 24)), arm_a=W(-18, 10 + 6 * S(f, 24), 0), arm_b=W(-14 + 8 * S(f, 24, 1, .7), 0, 0)) for f in range(0, 25, 2)})
    # Clean: sweeps the floor with his fork, very serious about it
    action(arm, 'Clean', 48, {f: P(face='soft', body=W(4, 3 * S(f, 48, 2), 10 * S(f, 48)), ant=W(6 * S(f, 48, 4), 8 * S(f, 48, 2, 1), 0), brush=W(0, 0, 12 * S(f, 48, 2)), arm_a=W(-10, 26, 18 * S(f, 48, 2)), arm_b=W(-20, 0, 26 * S(f, 48, 2, -.6))) for f in range(0, 49, 2)})
    # Scared: ding! both slices jump, he shakes all over
    def sc(f):
        if f < 3: return P(face='smile', root=L(-.012 * f / 2), **hang)
        t = f - 3; j = max(0, 1 - t / 9); pop = min(1, t / 2.0) * (.62 + .30 * math.exp(-t / 5) * math.cos(t * .9)); sh = .5 + .5 * math.exp(-t / 22); return P(face='oh', pop=pop, popb=pop * .82, root=L(.10 * math.sin(math.pi * min(1, t / 8)) if t < 8 else 0), body=W(-7, 3.2 * sh * math.sin(t * 2.4), 2.5 * sh * math.sin(t * 3.1)), ant=W(14 * sh * math.sin(t * 1.9), 16 * sh * math.sin(t * 2.6), 0), arm_a=W(-20, -30 + 6 * math.sin(t * 2.7), 0), arm_b=W(-55, 0, 0), hand=W(0, 12 * math.sin(t * 2.9), 0), brush=W(0, 0, 3 * math.sin(t * 2.2)))
    action(arm, 'Scared', 48, {f: sc(f) for f in range(0, 49)}, loop=False)
    # Brave: he swallows, the brows come down, toast up, and he puts himself in front
    sm = lambda t: (lambda t: t * t * (3 - 2 * t))(max(0, min(1, t)))
    def br(f):
        a = sm(f / 10); c = sm((f - 14) / 6); t = max(0, f - 16); pop = 0 if f < 16 else 1 + .22 * math.exp(-t / 4) * math.sin(t * 1.1) - math.exp(-t / 1.3); return P(face='oh' if f < 8 else 'firm', blink=9 <= f < 13, pop=max(0, pop), popb=max(0, pop) * .7, root=L(-.018 * a * (1 - c) + .05 * math.sin(math.pi * sm((f - 14) / 10))), body=W(-5 * a * (1 - c) + 7 * c, 0, 0), ant=W(-10 * c + 10 * math.exp(-t / 9) * math.sin(t * .9), 0, 0), arm_a=W(-10 * c, 14 - 34 * c, 0), arm_b=W(-20 * c, -30 * c, 0), hand=W(0, 0, 0), brush=W(0, 0, 4 * math.sin(f * .5) * (1 - c)))
    action(arm, 'Brave', 44, {f: br(f) for f in range(0, 45)}, loop=False)
    # Pull: reaches up, hooks the hangar lever with his fork, hangs on it with his whole weight
    def pl(f):
        r = sm(f / 12); g = sm((f - 16) / 9); e = sm((f - 34) / 10); k = r * (1 - e); return P(face='firm' if f > 3 else 'smile', pop=.35 * g * (1 - e), root=L(.05 * r * (1 - g) + .0 * g + (.012 * math.sin(f * 2.6) if 17 <= f < 34 else 0)), body=W(-3 * k, -9 * k + 19 * g * (1 - e), 0), ant=W(8 * math.sin(f * .8) * k, -10 * g * (1 - e), 0), arm_a=W(0, 14 - 82 * k + 26 * g * (1 - e), 0), arm_b=W(26 * k, -52 * k + 14 * g * (1 - e), 0), hand=W(30 * k, -14 * k + 26 * g * (1 - e), 0))
    action(arm, 'Pull', 46, {f: pl(f) for f in range(0, 47)}, loop=False)
    # Wave: the goodbye. Slow, with a tilt of the head, eyes soft at the end
    wv = lambda f: P(face='smile', blink=blinkat(f, 60), pop=.5, popb=.32, body=W(-2, -4 + 2.5 * S(f, 80, 2), 0), root=L(.008 * abs(S(f, 80, 2))), ant=W(4 * S(f, 80, 4), 10 * S(f, 80, 2, .8), 0), arm_a=W(0, -58 + 3 * S(f, 80, 4), 0), arm_b=W(22, -46 + 20 * S(f, 80, 4), 0), hand=W(38, -8 + 20 * S(f, 80, 4, -.7), 0), brush=W(0, 0, 2 * S(f, 80, 2)))
    action(arm, 'Wave', 80, {f: wv(f) for f in range(0, 81, 1) if f % 2 == 0 or 58 <= f <= 65})

if __name__ == '__main__':
    from export_table import material_table
    out = sys.argv[-1]; reset(); [bpy.data.actions.remove(a) for a in list(bpy.data.actions)]; arm, mesh = build(); bolt_actions(arm); export_fbx(os.path.join(out, 'Bolt.fbx'), arm, mesh)
    json.dump({'materials': material_table(mesh)}, open(os.path.join(out, 'Bolt_Materials.json'), 'w'), indent=1); print('EXPORTED', tri_count([mesh]), [round(v, 2) for v in mesh.dimensions])
