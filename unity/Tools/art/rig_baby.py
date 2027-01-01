# LEVEL 4, the opening and the end (P's yes: Dec 31, 2026, 8:39 pm): the baby in the leaf, the glowing room in the tree, the gray roots, the trees that fall.
# Usage: python3 rig_baby.py <Art/Characters> <Art/Environments/Realm> <Resources/Realm>
#   Characters: LeafBaby.fbx    Realm: HeartRoom, HeartRoots, RotArch, RotArchBroken, RotHook, WoodTree, WoodTreeB, GrayTree, GrayTreeB, GrayStump, GrayLog, MossLog    colours: WoodPalette.bytes (64 x 2, shader RealmSuit)
import sys, os, math, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector as V, Matrix
from kit import reset
import rig_common as K, rig_heron as H, rig_duck as D
from rig_heron import T, RX, RY, RZ, ball, tube, spl, feather, put, PARTS, at
COL = {'skin': '#e0a074', 'skin2': '#c9855c', 'blush': '#ec8f72', 'hair': '#2a2150', 'pure': '#ffffff', 'iris': '#ff8a1f', 'dark': '#141020', 'line': '#2a1420', 'mouth': '#7c2b34', 'tongue': '#ef8a8a', 'tear': '#bfeaff', 'leaf': '#6fa24a', 'leafA': '#86b856', 'leafB': '#5d8f3f',
       'w0': '#3a2018', 'w1': '#4d2c1d', 'w2': '#643a22', 'w3': '#7f4c27', 'w4': '#a0652d', 'w5': '#c48636', 'w6': '#e2ab4b', 'w7': '#f6cd73', 'w8': '#fff0ba', 'root': '#7a4a2b', 'root2': '#5d3620', 'vein': '#ffc65a', 'm0': '#6d7a37', 'm1': '#7f8f3e', 'm2': '#94a548', 'm3': '#a9b652', 'petal': '#fff3cf', 'petal2': '#ffd98a', 'heart': '#f0a030',
       'gray': '#a5a6b4', 'gray2': '#8b8c9e', 'gray3': '#6b6c80', 'red': '#ff3d5a', 'torn': '#cfc9b8', 'torn2': '#b3ac98', 'gl': '#9a9bb0', 'gl2': '#84859d', 'gl3': '#b0b1c2', 'vi': '#6b4a8f', 'vi2': '#8a68b0', 'l1': '#3d3f86', 'l2': '#4a4a99', 'l3': '#34377a', 'cut': '#e6c79a', 'cut2': '#b98d62', 'moss': '#57b08a'}
GLOW = {'pure': .1, 'tear': .3, 'w5': .04, 'w6': .08, 'w7': .14, 'w8': .22, 'vein': .5, 'red': .8, 'heart': .3}; H.NAMES[:] = list(COL); NAMES = H.NAMES; assert len(NAMES) <= 64
def dress(me, a): me.data.materials.clear(); me.data.materials.append(bpy.data.materials.new('WoodPalette')); [setattr(p, 'use_smooth', True) for p in me.data.polygons]; me.data.set_sharp_from_angle(angle=math.radians(a))
D.dress = dress; blade, ring, prop = D.blade, D.ring, D.prop
# ================================================================ the baby: feet down, face to +y, 0 is his neck
AS, AE, AH = (lambda s: V((s * .15, .13, -.10))), (lambda s: V((s * .35, .27, -.15))), (lambda s: V((s * .50, .42, -.10)))
LOCKS = [(-.02,.06,.245,-.19,.172,.135,.055),(.0,.08,.245,-.115,.222,.120,.058),(.02,.08,.245,-.035,.240,.112,.058),(.03,.08,.245,.045,.240,.128,.056),(.04,.07,.245,.120,.220,.112,.056),(.05,.05,.245,.195,.170,.120,.052),(-.17,.0,.15,-.262,.075,-.060,.050),(.17,.0,.15,.262,.075,-.050,.050),(-.15,-.10,.10,-.250,-.090,-.120,.055),(.15,-.10,.10,.250,-.090,-.110,.055),(-.06,-.16,.05,-.110,-.215,-.170,.060),(.06,-.16,.05,.110,-.215,-.165,.060),(.0,-.17,.05,.0,-.240,-.180,.060),(-.02,.02,.22,-.175,.03,.330,.060),(.0,.03,.23,-.055,.05,.385,.060),(.03,.03,.23,.090,.05,.370,.058),(.06,.0,.21,.205,.02,.300,.056),(.0,-.10,.18,.04,-.250,.270,.060)]
def baby_parts():
    at('body'); B = T((0, -.01, -.40)); ball((0, 0, 0), (.25, .225, .36), 'leaf', B, u=18, v=12); tube([(0, 0, -.12), (0, 0, .06)], [.085, .07], 'skin', n=10)
    for k in range(9): a = .35 + k * .698; blade([(math.cos(a) * .15, math.sin(a) * .135, -.34), (math.cos(a) * .235, math.sin(a) * .212, -.18), (math.cos(a) * .262, math.sin(a) * .238, .02), (math.cos(a) * .212, math.sin(a) * .195, .25), (math.cos(a) * .15, math.sin(a) * .15, .37)], lambda t, i: .095 * math.sin(min(1, t * .9 + .12) * math.pi) + .004, ('leafA', 'leafB')[k % 2], B, (math.cos(a), math.sin(a), 0), .008)
    h = T((0, .05, .22)); P = lambda P_, r, c, n=6: tube(spl(P_, 4), r, c, h, n)
    at('head'); ball((0, 0, 0), (.255, .235, .245), 'skin', h, u=24, v=16); ball((0, .06, -.08), (.215, .185, .165), 'skin', h, u=18, v=12); ball((0, .245, -.055), (.022, .018, .016), 'skin2', h, u=8, v=6)
    ball((0, -.045, .055), (.262, .235, .232), 'hair', h, u=20, v=13)          # Flex's own hair: dark violet, straight, in points
    for a, b, c, x, y, z, w in LOCKS: m = (V((a, b, c)) + V((x, y, z))) / 2; m += m.normalized() * (.045 if z < .25 else .0); tube(spl([(a, b, c), m, (x, y, z)], 3), [w, w * (.92 if z < .25 else .62), .003], 'hair', h, 7)
    for s in (1, -1):
        at('head'); ball((s * .25, -.01, -.03), (.045, .035, .06), 'skin', h, u=10, v=7); ball((s * .165, .175, -.095), (.045, .02, .030), 'blush', h, u=10, v=6)
        at('open'); ball((s * .105, .198, -.005), (.068, .040, .082), 'pure', h, u=14, v=9); ball((s * .105 - .012, .224, -.002), (.046, .022, .060), 'iris', h, u=12, v=8); ball((s * .105 - .014, .238, -.004), (.028, .014, .038), 'dark', h, u=10, v=6); ball((s * .105 - .028, .247, .022), (.014, .008, .016), 'pure', h, u=6, v=4); P([(s * .060, .222, .108), (s * .110, .212, .126), (s * .165, .180, .110)], [.004, .012, .004], 'hair')
        at('cry'); [tube([(s * .158, .212, z_), (s * .105, .236, .004), (s * .052, .242, 0)], [.004, .009, .007], 'line', h, 6) for z_ in (.040, -.034)]; P([(s * .045, .232, .128), (s * .100, .226, .104), (s * .165, .190, .066)], [.008, .008, .003], 'hair'); [ball((s * (.135 + .022 * k), .222 - .022 * k, -.045 - .052 * k), (.020, .014, .030), 'tear', h, u=8, v=6) for k in range(3)]
        at('sleep'); P([(s * .050, .238, .012), (s * .105, .236, -.018), (s * .160, .204, .010)], [.003, .008, .003], 'line'); P([(s * .060, .228, .092), (s * .110, .216, .104), (s * .165, .182, .092)], [.003, .007, .003], 'hair')
    at('cry'); ball((0, .196, -.138), (.100, .044, .078), 'mouth', h, u=14, v=9); ball((0, .222, -.178), (.056, .022, .030), 'tongue', h, u=10, v=6)
    at('open'); ball((0, .218, -.128), (.056, .018, .036), 'mouth', h, u=12, v=7); ball((0, .230, -.143), (.036, .012, .019), 'tongue', h, u=8, v=5); at('sleep'); P([(-.045, .232, -.118), (0, .236, -.134), (.045, .232, -.118)], [.002, .006, .002], 'mouth')
    for s, sd in ((1, 'p'), (-1, 'n')):
        A, E, W = AS(s), AE(s), AH(s); tube(spl([A, E, W], 5), [.062, .056, .046], 'skin', n=10, bone='WING' + sd); d = (W - E).normalized(); at('tip_' + sd); ball(W + d * .03, (.060, .050, .058), 'skin', u=12, v=8); [ball(W + d * .075 + V((0, .012, -.035 + .024 * k)), (.028, .024, .016), 'skin', u=8, v=5) for k in range(4)]
Z = RZ(180); about, e, s_ = D.about, (lambda r: RZ(r[2]) @ RY(r[1]) @ RX(r[0])), D.s_
REST = dict(at=(.17, 0., .38), lay=(0., -62., 0.), head=(0., 40., 0.), hp=(.40, .30, .76), hn=(-.36, .12, .78), face=0., body=(0., 0., 0.), off=(0., 0., 0.))          # hands are where they are in the room, not on the body. face: 0 cries, 1 looks, 2 sleeps
def pose(k):
    k = {**REST, **k}; O = {'root': T(V(k['at'])) @ e(k['lay']), 'body': about((0, 0, -.4), e(k['body'])), 'head': T(V(k['off'])) @ about((0, .02, .03), e(k['head']))}; inv = (O['root'] @ O['body']).inverted()
    for s, sd in ((1, 'p'), (-1, 'n')): a, b, more = D.aim(AS(s), AE(s), AH(s), inv @ V(k['h' + sd]), (s * .25, 1., -.25)); O['arm_' + sd] = about(AS(s), a.to_matrix()); O['tip_' + sd] = T(more) @ about(AE(s), b.to_matrix())
    f = int(round(k['face'])); [O.__setitem__(n, ('s', 1. if i == f else .001)) for i, n in enumerate(('cry', 'open', 'sleep'))]; return O
def baby(out):
    reset(); PARTS.clear(); baby_parts(); q = lambda a: tuple(Z @ V(a)); B = [('root', (0, 0, 0), (0, .2, 0), None), ('body', (0, 0, -.7), (0, 0, -.1), 'root'), ('head', (0, .02, .03), (0, .05, .40), 'body')] + [(n, (0, .05, .22), (0, .25, .22), 'head') for n in ('open', 'cry', 'sleep')]
    for s, sd in ((1, 'p'), (-1, 'n')): B += [('arm_' + sd, AS(s), AE(s), 'body'), ('tip_' + sd, AE(s), AH(s), 'arm_' + sd)]
    arm = K.make_armature('BabyRig', [(n, q(a), q(b), p) for n, a, b, p in B]); objs = []
    for o, b in PARTS: o.data.transform(Z); (K.skin(o, arm, candidates=lambda p, s=b[-1]: ['arm_' + s, 'tip_' + s], falloff=5) if b.startswith('WING') else K.skin(o, arm, rigid=b)); objs.append(o)
    me = K.join(objs, 'LeafBaby'); K.bind(me, arm); dress(me, 55); D.pose, D.REST, D.Z = pose, REST, Z; A = lambda n, L, k, loop=False: D.clip(arm, n, L, k, loop)
    A('Cry', 40, lambda t: dict(head=(6 * s_(t, 2), 40 + 7 * s_(t), 0), hp=(.40 + .07 * s_(t, 2), .30, .74 + .09 * s_(t, 2, 1)), hn=(-.36 + .07 * s_(t, 2, 2), .14, .76 + .09 * s_(t, 2, 3)), body=(0, 3 * s_(t, 2), 0)), True)
    look = dict(face=1., head=(-4., 34., -14.), hn=(-.34, .18, .60), hp=(.06, .42, .36)); grab = dict(look, hn=(-.48, .25, .66), hp=(.20, .44, .40), head=(-10., 22., -26.), off=(.04, -.10, .09))          # the ear is at hn
    A('Notice', 24, {0: {}, 9: dict(look, hn=(-.30, .14, .55)), 24: look}); A('Reach', 26, {0: look, 18: grab, 26: grab}); A('Hold', 48, lambda t: dict(grab, hn=(-.48 + .025 * s_(t, 2), .25, .66 + .02 * s_(t)), head=(-10 + 3 * s_(t), 22 + 3 * s_(t, 1, 1), -26)), True)
    A('Laugh', 32, lambda t: dict(look, at=(.17, 0, .38 + .012 * abs(s_(t, 2))), head=(-8 + 4 * s_(t, 4), 34 + 5 * s_(t), -12), hn=(-.34, .16, .66 + .05 * s_(t, 4)), hp=(.34, .32, .62 + .05 * s_(t, 4, 1))), True)
    nap = dict(face=2., head=(2., 46., 10.), hn=(-.30, .36, .26), hp=(-.02, .44, .24)); A('FallAsleep', 40, {0: look, 24: dict(look, head=(4., 42., 4.)), 40: nap}); A('Sleep', 80, lambda t: dict(nap, at=(.17, 0, .38 + .006 * s_(t)), head=(2 + 1.5 * s_(t), 46, 10)), True)
    K.export_fbx(os.path.join(out, 'LeafBaby.fbx'), arm, me); print('LeafBaby', K.tri_count([me]), [round(v, 2) for v in me.dimensions])
# ================================================================ the glowing room in the tree, 23 m wide; the middle is where the baby lies, you look at it from +y
def ovalf(seed): q = random.Random(seed); f = [(q.uniform(-1, 1), q.uniform(0, 6.28)) for _ in range(5)]; return lambda a: 1 + .028 * sum(p * math.sin((k + 2) * a + o) for k, (p, o) in enumerate(f))
def room():
    R = [(12.2, 10.2, 'w0'), (10.8, 9.1, 'w1'), (9.4, 7.9, 'w2'), (8.1, 6.8, 'w3'), (6.8, 5.8, 'w4'), (5.5, 4.8, 'w5'), (4.2, 3.7, 'w6'), (3.0, 2.7, 'w7'), (1.9, 1.7, 'w8')]; n = 48; cz = 3.3; y = lambda i: 1.5 - 1.55 * i
    pt = lambda i, k, yy: V((math.cos(k / n * math.tau) * R[i][0] * ovalf(i + 3)(k / n * math.tau), yy, cz + math.sin(k / n * math.tau) * R[i][1] * ovalf(i + 3)(k / n * math.tau)))
    for i, (_, _, c) in enumerate(R):          # every ring: a short wall inward and a step to the next smaller one
        b = bmesh.new(); L0, L1 = [b.verts.new(pt(i, k, y(i))) for k in range(n)], [b.verts.new(pt(i, k, y(i + 1))) for k in range(n)]; [b.faces.new((L0[k], L0[(k + 1) % n], L1[(k + 1) % n], L1[k])) for k in range(n)]
        if i + 1 < len(R): L2 = [b.verts.new(pt(i + 1, k, y(i + 1))) for k in range(n)]; [b.faces.new((L1[k], L1[(k + 1) % n], L2[(k + 1) % n], L2[k])) for k in range(n)]
        else: b.faces.new(L1)
        o = put(b, c)
        import mathutils
        for p in o.data.polygons:          # seen from inside
            if p.normal.dot(V((0, y(i) + 6, cz)) - p.center) < 0: p.flip()
    q = random.Random(5); b = bmesh.new(); F = [b.verts.new((math.cos(k / 40 * math.tau) * 13, math.sin(k / 40 * math.tau) * 11 - 3, 0)) for k in range(40)]; b.faces.new(F); o = put(b, 'm0'); [p.flip() for p in o.data.polygons if p.normal.z < 0]
    for i in range(95):
        x, yy = q.uniform(-9, 9), q.uniform(-9, 6)
        if abs(x) < 2.9 and -1.2 < yy < 2.4: continue
        k = q.uniform(.3, .85); ball((x, yy, 0), (k, k * .75, k * q.uniform(.25, .5)), q.choice(['m1', 'm2', 'm1', 'm3']), u=12, v=6)
    for i in range(18): x, yy = q.choice([-1, 1]) * q.uniform(2.9, 6.5), q.uniform(-2, 3.0); tube([(x, yy, .1), (x + .05, yy, .55)], [.025, .02], 'm2', n=5); c = q.choice(['petal', 'petal2']); [ball((x + .05 + math.cos(a) * .10, yy + .02, .62 + math.sin(a) * .10), (.085, .04, .085), c, u=7, v=5) for a in [k / 5 * math.tau for k in range(5)]]; ball((x + .05, yy + .05, .62), (.05, .04, .05), 'heart', u=7, v=5)
def heartroots():
    for s in (1, -1):
        tube(spl([(s * 8.2, -2.6, 9.5), (s * 6.9, -2.2, 5.6), (s * 6.3, -1.8, 3.2), (s * 5.2, -1.2, 1.2), (s * 3.6, -.9, .25), (s * 2.2, -1.0, -.2)], 6), [1.25, 1.05, .95, .80, .55, .22], 'root', n=14); tube(spl([(s * 7.9, .2, 8.4), (s * 6.2, .5, 3.4), (s * 5.5, 1.0, 1.4), (s * 4.3, 1.7, .35), (s * 3.0, 2.3, -.1)], 6), [.62, .50, .44, .32, .10], 'root2', n=12)
        for k in range(3): tube(spl([(s * (7.3 - .2 * k), -1.45 + .2 * k, 7.4), (s * (6.35 - .35 * k), -.95 + .1 * k, 4.2), (s * (5.6 - .3 * k), -.6, 2.0), (s * (4.4 - .3 * k), -.35, .75)], 5), [.02, .055, .045, .01], 'vein', n=5)
# ================================================================ the poison: gray roots with red veins
def veinon(P, r, a, b, side=(0, 1, 0), c='red'): N = len(P); tube([p + V(side) * r(i / (N - 1)) * .97 for i, p in enumerate(P)][a:b], [.008, .035, .030, .008], c, n=5)
ARCH = [(-1.25, 0, -.35), (-1.05, .05, .75), (-.35, .0, 1.45), (.45, 0, 1.25), (.95, -.05, .5), (1.15, 0, -.25)]; rr = lambda t: .17 - .09 * t
def arch():
    P = spl(ARCH, 6); tube(P, [.17, .15, .13, .11, .08], 'gray', n=11); [veinon(P, rr, 4, -4, n) for n in ((0, 1, 0), (0, -1, 0))]
    for x in (-1.2, 1.1): [ball((x + math.cos(a) * .24, math.sin(a) * .22, .02), (.16, .14, .12), 'gray3', u=8, v=5) for a in (0, 1.3, 2.6, 3.9, 5.2)]
def archbroken():
    P = spl(ARCH, 6); n = len(P)
    for Q, r in ((P[:10], (.17, .14)), (P[:18:-1], (.08, .11))):
        tube(Q, r, 'gray', n=11); d = (Q[-1] - Q[-2]).normalized(); u = d.cross(V((0, 1, 0))).normalized(); [tube([Q[-1] - d * .03 + (u * math.cos(a) + V((0, 1, 0)) * math.sin(a)) * r[1] * .6, Q[-1] + d * (.14 + .1 * (k % 2)) + (u * math.cos(a) + V((0, 1, 0)) * math.sin(a)) * r[1] * .75], [.045, .005], 'torn', n=5) for k, a in enumerate([j / 6 * math.tau for j in range(6)])]
    for x in (-1.2, 1.1): [ball((x + math.cos(a) * .24, math.sin(a) * .22, .02), (.16, .14, .12), 'gray3', u=8, v=5) for a in (0, 1.3, 2.6, 3.9, 5.2)]
def hook(): P = spl([(0, 0, -.4), (.25, 0, 1.3), (-.05, .05, 2.7), (-.9, .0, 3.35), (-1.45, 0, 2.95), (-1.2, 0, 2.5)], 7); tube(P, [.26, .22, .18, .13, .08, .015], 'gray', n=12); [veinon(P, lambda t: .26 - .20 * t, 5, -8, n) for n in ((0, 1, 0), (0, -1, 0))]; [ball((math.cos(a) * .34, math.sin(a) * .32, .02), (.2, .18, .14), 'gray3', u=8, v=5) for a in (0, 1.05, 2.1, 3.1, 4.2, 5.2)]
# ================================================================ trees. GrayTree stands exactly on GrayStump: turn it about its own 0 and it breaks off there
def bole(r, H_, col, col2, lean, seed, z0=0.):
    q = random.Random(seed); P = spl([(0, 0, z0), (q.uniform(-.2, .2) * r, 0, H_ * .33), (lean * .5 + q.uniform(-.3, .3) * r, 0, H_ * .66), (lean, 0, H_)], 5); tube(P, [r * 1.06, r * .95, r * .88, r * .80], col, n=14)
    for k in range(7):
        a = k / 7 * math.tau + q.uniform(-.2, .2); i = q.randint(1, 8); i2 = i + 4; rad = lambda t: r * (1.06 - .26 * t); tube([P[i] + V((math.cos(a) * rad(i / 15) * .96, math.sin(a) * rad(i / 15) * .96, 0)), P[(i + i2) // 2] + V((math.cos(a + .1) * rad(.5), math.sin(a + .1) * rad(.5), 0)), P[i2] + V((math.cos(a) * rad(i2 / 15) * .96, math.sin(a) * rad(i2 / 15) * .96, 0))], [.02, r * .06, .01], col2, n=5)
    return P
def crown(P, r, cols, seed, k=1.0):
    q = random.Random(seed); t = P[-1]
    for i in range(11): a = i * 2.4; d = (.35 + .16 * i ** .5) * r * 2.1; ball(t + V((math.cos(a) * d, math.sin(a) * d, q.uniform(-.3, .9) * r)), (r * q.uniform(1.25, 1.7) * k, r * q.uniform(1.25, 1.7) * k, r * q.uniform(.80, 1.05) * k), cols[i % 3], u=14, v=9)
def feet(r, col, seed, n=6, h=.9):
    q = random.Random(seed)
    for k in range(n): a = k / n * math.tau + q.uniform(-.25, .25) + .4; d = V((math.cos(a), math.sin(a), 0)); L = r * q.uniform(1.8, 2.5); tube(spl([d * r * .5 + V((0, 0, h + r * .5)), d * r * 1.05 + V((0, 0, r * .5)), d * L + V((0, 0, -.12))], 5), [r * .42, r * .30, r * .08], col, n=8)
def woodtree(r, H_, lean, seed): P = bole(r, H_, 'vi', 'vi2', lean, seed, -.4); feet(r, 'vi', seed); crown(P, r, ('l1', 'l2', 'l3'), seed)
def splinters(r, z, dz, n=11, c='torn'): [tube([(math.cos(a) * r * .80, math.sin(a) * r * .80, z), (math.cos(a + .1) * r * .92, math.sin(a + .1) * r * .92, z + dz * (.55 + .45 * ((k * 7) % 5) / 4))], [r * .22, .015], c, n=5) for k, a in enumerate([j / n * math.tau for j in range(n)])]
def graytree(r, H_, lean, seed):
    P = bole(r, H_, 'gray', 'gray3', lean, seed); crown(P, r, ('gl', 'gl2', 'gl3'), seed, .92); splinters(r, .05, -r * .9)
    for s in (1, -1): Q = spl([(-.5 * r, s * r * .86, H_ * .18), (-.1 * r, s * r * .97, H_ * .34), (.25 * r, s * r * .92, H_ * .40), (.3 * r + lean * .3, s * r * .86, H_ * .62)], 4); tube(Q, [.02, .07, .09, .05, .01], 'red', n=5)
def graystump(): r = .9; tube([(0, 0, -.9), (0, 0, -.45), (0, 0, 0)], [r * 1.25, r * 1.1, r * 1.06], 'gray', n=14); feet(r, 'gray', 2, 6, -.9); splinters(r, -.1, r * .95); ball((0, 0, .0), (r * .9, r * .9, .10), 'torn2', u=14, v=5)
def log(col, col2, a, b, mossy):
    tube([(-2.3, 0, .58), (0, 0, .62), (2.3, 0, .58)], [.66, .60, .56], col, n=16)
    for s, r in ((-1, .66), (1, .56)): ball((s * 2.3, 0, .58), (.05, r * .88, r * .88), a, u=14, v=10); [ring((s * 2.345, 0, .58), q * r, .02, b, rot=RY(90), n=18, m=4) for q in (.32, .62)]
    for k in range(6): an = k * 1.05 + .3; tube([(-1.8 + .3 * (k % 3), math.cos(an) * .60, .60 + math.sin(an) * .60), (-.4 + .4 * (k % 2), math.cos(an + .08) * .615, .60 + math.sin(an + .08) * .615), (1.2, math.cos(an) * .575, .60 + math.sin(an) * .575)], [.015, .05, .01], col2, n=5)
    if mossy: [ball((x, y_, 1.13), (k, k * .8, .13), 'moss', u=10, v=6) for x, y_, k in ((-.9, .1, .5), (-.2, -.1, .42), (1.1, .05, .38))]
    else: [tube([(-1.2, s * .60, .55), (-.3, s * .615, .78), (.2, s * .60, .70), (1.0, s * .575, .88)], [.01, .06, .06, .01], 'red', n=5) for s in (1, -1)]
if __name__ == '__main__':
    ch, env, res = sys.argv[1:4]; baby(ch)
    for n, f, a in (('HeartRoom', room, 30), ('HeartRoots', heartroots, 60), ('RotArch', arch, 60), ('RotArchBroken', archbroken, 50), ('RotHook', hook, 60), ('WoodTree', lambda: woodtree(.95, 8.5, -.3, 1), 60), ('WoodTreeB', lambda: woodtree(1.25, 10.5, .5, 2), 60), ('GrayTree', lambda: graytree(.9, 8.0, -.3, 1), 50), ('GrayTreeB', lambda: graytree(.9, 9.6, .6, 4), 50), ('GrayStump', graystump, 50), ('GrayLog', lambda: log('gray', 'gray3', 'torn', 'torn2', False), 50), ('MossLog', lambda: log('vi', 'vi2', 'cut', 'cut2', True), 50)): prop(env, n, f, a)
    rows = [], []
    for i in range(64): c = [int(COL[NAMES[i]][k:k + 2], 16) for k in (1, 3, 5)] if i < len(NAMES) else [0, 0, 0]; g = GLOW.get(NAMES[i], 0) if i < len(NAMES) else 0; rows[0].extend(c + [255]); rows[1].extend([int(v * g) for v in c] + [255])
    open(os.path.join(res, 'WoodPalette.bytes'), 'wb').write(bytes(rows[0] + rows[1])); print(len(NAMES), 'colours')
