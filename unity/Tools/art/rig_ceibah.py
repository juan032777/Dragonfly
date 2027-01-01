# LEVEL 5: Ceibah, the climb and the nest (P's yes: Dec 31, 2026, 10:03 pm). Same shapes as in concepts/level-5-idea.
# Usage: python3 rig_ceibah.py <Art/Characters> <Art/Environments/Realm> <Resources/Realm>
#   Characters: CeibahHand (the branch that catches him), CeibahDoor (the bark that opens), OwlEyes (eyes in the dark)
#   Realm: everything in PROPS at the end.   Two pictures of colours, same meshes: CeibahPalette.bytes (sick, gray, red) and CeibahPaletteBloom.bytes (healed). Shader RealmSuit.
import sys, os, math, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector as V, Matrix
import rig_common as K, rig_heron as H, rig_duck as D, rig_woods as W
from rig_heron import T, RX, RY, RZ, at, spl
W.NAMES[:] = []; W.COL.clear(); W.SAME.clear(); ball, tube, plate, ring, kf, s_ = W.ball, W.tube, W.plate, W.ring, W.kf, W.s_; col = W.col
def dress(me, a): me.data.materials.clear(); me.data.materials.append(bpy.data.materials.new('CeibahPalette')); [setattr(p, 'use_smooth', True) for p in me.data.polygons]; me.data.set_sharp_from_angle(angle=math.radians(a))
W.dress = D.dress = dress
B1, B2, B3, RED, GOLD = '#8d8497', '#665f77', '#a39aac', '#ff3d3a', '#ffd873'; A1, A2 = '#a5a6b4', '#6b6c80'; L1, L2, L3, FL = '#9a9bb0', '#84859d', '#b0b1c2', '#c4c5d4'; TW = ['#7a5868', '#67495f', '#8d6a70', '#573e58']; NF = '#45324f'; MO = '#7f86a0'
GREEN, GREEN2, BUD = '#7fca62', '#5fb35a', '#dff5b0'
BLOOM = {B1: '#9a6a44', B2: '#704a30', B3: '#b5824f', RED: '#ffd873', A1: '#a87a50', A2: '#7a5535', L1: '#6fbf5c', L2: '#4f9f52', L3: '#8ed36a', FL: '#ffb0cc', TW[0]: '#a97a4e', TW[1]: '#8f6441', TW[2]: '#c0925c', TW[3]: '#7c5538', NF: '#7d5a3c', MO: '#86b856'}
GLOW = {RED: .8, GOLD: .8, '#ff4a30': .9, '#ffe9df': .6, '#fff6d0': .6}; GLOWB = {GOLD: .8, RED: .5, '#fff6d0': .6}
blade = lambda P, w, c, M_=Matrix(), nn=(0, 0, 1), th=.012: D.blade(P, w, col(c), M_, nn, th)
leafw = lambda k: (lambda t, i: k * math.sin(min(1, t * .9 + .08) * math.pi) + .006)
def leaf(p, d, L, c, M_=Matrix(), nn=(0, .3, 1)): p, d = V(p), V(d).normalized(); blade([p, p + d * L * .35 + V((0, 0, .05 * L)), p + d * L * .7 + V((0, 0, .03 * L)), p + d * L], leafw(L * .30), c, M_, nn)
# ---------------------------------------------------------------- the trunk: pieces 10 m high that fit on top of each other, 10 m thick
def bark(z0, z1, R, n=20, seed=1, waves=1, steps=10, flare=lambda t: 0., arc=math.tau):
    q = random.Random(seed); r = lambda t: R + flare(t)
    for k in range(n):
        a0 = k / n * arc + q.uniform(-.06, .06); o, m = q.uniform(0, 6.28), q.uniform(.03, .07); th = R * math.tau / 20 * q.uniform(.46, .62); c = (B1, B1, B3, B2)[k % 4]
        P = [V((math.cos(a0 + m * math.sin(math.tau * waves * t + o)) * (r(t) - th * .55), math.sin(a0 + m * math.sin(math.tau * waves * t + o)) * (r(t) - th * .55), z0 + (z1 - z0) * t)) for t in (j / steps for j in range(steps + 1))]; tube(P, [th, th * 1.08, th, th * .92, th], c, n=7)
def core(z0, z1, R, flare=lambda t: 0.): tube([(0, 0, z0), (0, 0, z0 + (z1 - z0) * .33), (0, 0, z0 + (z1 - z0) * .66), (0, 0, z1)], [R * .95 + flare(0), R * .95 + flare(.33), R * .95 + flare(.66), R * .95 + flare(1)], B2, n=24)
def trunk(): core(0, 10, 5); bark(0, 10, 5)
def foot():
    f = lambda t: 1.6 * (1 - t) ** 2.2; core(-1, 7, 5, f); bark(-1, 7, 5, seed=1, flare=f); q = random.Random(4)
    for k in range(9): a = k / 9 * math.tau + q.uniform(-.1, .1) + .2; d = V((math.cos(a), math.sin(a), 0)); s = V((-d.y, d.x, 0)) * q.uniform(-1.4, 1.4); L = q.uniform(9.5, 13); tube(spl([d * 3.4 + V((0, 0, 4.2)), d * 5.0 + V((0, 0, 2.7)), d * 6.6 + V((0, 0, 1.35)) + s * .2, d * 8.6 + V((0, 0, .62)) + s * .6, d * L + V((0, 0, -.35)) + s], 6), [1.0, 1.3, 1.05, .66, .14], (B1, B3)[k % 2], n=10)
def red():          # red veins, lie on CeibahTrunk, fit on top of each other like it
    for a0, m, o, w in ((1.1, .07, 0, .13), (1.55, .10, 2, .10), (2.15, .06, 4, .14), (4.4, .08, 1, .12), (5.3, .08, 3, .12)): P = [V((math.cos(a0 + m * math.sin(math.tau * t + o)) * 5.06, math.sin(a0 + m * math.sin(math.tau * t + o)) * 5.06, 10 * t)) for t in (j / 14 for j in range(15))]; tube(P, [w, w * 1.3, w * .8, w * 1.2, w], RED, n=6)
def wall():          # a flat piece of bark, 12 x 10 m, for the numbers; look at it from +y
    q = random.Random(7); H.put(boxm(12, 1.0, 10, 0, -1.1, 5), col(B2))
    for k in range(13): x = -6 + k + q.uniform(-.1, .1); o = q.uniform(0, 6.28); th = q.uniform(.52, .66); tube([(x + .16 * math.sin(math.tau * t + o), -.62, 10 * t) for t in (j / 9 for j in range(10))], [th, th * 1.07, th * .95, th], (B1, B1, B3)[k % 3], n=7)
def boxm(a, b_, c, x, y, z): b = bmesh.new(); bmesh.ops.create_cube(b, size=1); bmesh.ops.transform(b, matrix=T((x, y, z)) @ Matrix.Diagonal((a, b_, c, 1)), verts=b.verts); return b
DG = {'2': [(-.3, .55), (-.1, .85), (.25, .72), (.2, .35), (-.3, -.1), (-.28, -.12), (.35, -.1)], '3': [(-.3, .75), (.1, .85), (.28, .6), (.0, .4), (.3, .2), (.15, -.12), (-.3, -.02)], '5': [(.3, .85), (-.25, .82), (-.28, .45), (.1, .5), (.32, .2), (.1, -.12), (-.3, -.02)], '8': [(0, .40), (-.24, .62), (0, .86), (.24, .62), (0, .40), (-.28, .12), (0, -.12), (.28, .12), (0, .40)]}
def carve(P, w=.055, n=5): Q = spl([(x, 0, z) for x, z in P], n); tube([p + V((.03, -.03, -.035)) for p in Q], [w, w * 1.1, w], '#c9b7c0', n=6); tube([p + V((0, .03, 0)) for p in Q], [w * .85, w, w * .85], '#3a2d42', n=6)
def digit(d): carve([(-x, z - .37) for x, z in DG[d]], .075)
def drawing():
    cir = lambda x, z, r: [(x + math.cos(t) * r, z + math.sin(t) * r) for t in (j / 10 * math.tau for j in range(11))]
    carve([(-.75, -.7), (-.85, .2), (-.6, .9), (-.72, 1.35), (-.3, 1.08), (.3, 1.08), (.72, 1.35), (.6, .9), (.85, .2), (.75, -.7), (0, -.95), (-.75, -.7)]); carve(cir(-.28, .62, .2), .045, 3); carve(cir(.28, .62, .2), .045, 3); carve([(-.08, .45), (0, .25), (.08, .45)], .04); [carve([(-.3 + .3 * k, -.1), (-.15 + .3 * k, -.3), (.3 * k, -.1)], .035) for k in (0, 1)]
    carve(cir(-1.35, .05, .16), .04, 3); carve([(-1.35, -.1), (-1.35, -.5)], .04); carve([(-1.62, -.2), (-1.35, -.28), (-1.08, -.05)], .04); carve([(-1.5, -.85), (-1.35, -.5), (-1.18, -.85)], .04)
def gold():          # warm light in the bark round his hand; its middle is at 0. Let it grow from size 0
    for a, L in ((100, 3.4), (128, 2.6), (74, 2.5), (160, 2.2), (200, 2.4), (235, 2.3), (268, 2.1), (305, 2.2), (338, 2.5), (20, 2.4), (47, 2.8)): a = math.radians(a); d = V((math.cos(a), 0, math.sin(a))); n = V((-d.z, 0, d.x)); tube(spl([d * .28, d * L * .4 + n * .16, d * L * .7 - n * .14, d * L], 4), [.09, .065, .045, .006], GOLD, n=5)
# ---------------------------------------------------------------- branches, leaves, old trees
def branch():          # to stand on: 8 m long from the trunk to +x, top at 0 from x = 1 to 6
    P = spl([(-1.6, 0, -1.3), (1.0, 0, -.72), (3.6, 0, -.55), (6.0, 0, -.42), (8.0, 0, .25)], 5); tube(P, [1.05, .74, .56, .42, .06], B1, n=12)
    for y in (-.45, .1, .5): tube([p + V((0, y, (.60 - .035 * i) * math.sqrt(max(.1, 1 - (y / .8) ** 2)))) for i, p in enumerate(P[4:16])], [.02, .06, .05, .01], (B3, B2)[y > 0], n=5)
    tube(spl([(4.6, .1, -.4), (5.3, .9, -.1), (5.7, 1.2, .5)], 4), [.24, .14, .02], B1, n=7); [ball((x, y, -.02), (.5, .38, .07), MO, u=10, v=5) for x, y in ((1.5, .15), (3.0, -.15), (4.4, .1))]; [leaf((7.9, 0, .2), d, .8, c) for d, c in (((.6, .3, .8), L1), ((.9, -.3, .4), L3), ((.2, 0, 1), L2))]; [leaf((5.7, 1.2, .5), d, .6, c) for d, c in (((.3, .5, .8), L1), ((-.4, .6, .6), L3))]
def crown(seed, n):
    q = random.Random(seed); B = [(V((q.uniform(-1.9, 1.9), q.uniform(-.9, .9), q.uniform(-.5, .7))), (q.uniform(.9, 1.35), q.uniform(.8, 1.1), q.uniform(.6, .85))) for i in range(n)]; [ball(c, r, (L1, L2, L3)[i % 3], u=14, v=9) for i, (c, r) in enumerate(B)]; k = 0
    while k < 24:          # blossoms sit on the leaves, never inside
        c, r = B[q.randrange(n)]; d = V((q.gauss(0, 1), q.gauss(0, 1), q.gauss(.2, .8))).normalized(); p = c + V((d.x * r[0], d.y * r[1], d.z * r[2]))
        if all(sum(((p[i] - o[i]) / m[i]) ** 2 for i in range(3)) > .93 for o, m in B): ball(p, (.15, .15, .13), FL, u=8, v=6); k += 1
def oldtree(r, H_, lean, seed, arms):
    q = random.Random(seed); P = spl([(0, 0, -.4), (q.uniform(-.2, .2) * r, 0, H_ * .33), (lean * .5 + q.uniform(-.3, .3) * r, 0, H_ * .66), (lean, 0, H_)], 5); tube(P, [r * 1.25, r * .98, r * .86, r * .62], A1, n=14)
    for k in range(6): a = k / 6 * math.tau + q.uniform(-.25, .25) + .4; d = V((math.cos(a), math.sin(a), 0)); L = r * q.uniform(1.8, 2.5); tube(spl([d * r * .5 + V((0, 0, .9 + r * .5)), d * r * 1.05 + V((0, 0, r * .5)), d * L + V((0, 0, -.12))], 5), [r * .42, r * .30, r * .08], A1, n=8)
    for k in range(6): a = k / 6 * math.tau + q.uniform(-.2, .2); i = q.randint(1, 7); pts = [P[j] + V((math.cos(a + .05 * (j - i)) * r * (1.06 - .03 * j), math.sin(a + .05 * (j - i)) * r * (1.06 - .03 * j), 0)) for j in (i, i + 2, i + 5)]; tube(pts, [.02, r * .07, .01], A2, n=5)
    for t, s, up, L in arms: p = P[int(t * (len(P) - 1))]; tube(spl([p, p + V((s * L * .45, .1, up * .45)), p + V((s * L * .8, .15, up * .55)), p + V((s * L, .15, up * 1.15))], 5), [r * .38, r * .25, r * .14, .02], A1, n=9); m = p + V((s * L * .62, .12, up * .5)); tube(spl([m, m + V((s * .3, .2, .7)), m + V((s * .1, .2, 1.5))], 4), [r * .15, r * .09, .01], A1, n=6)
    for s in (1, -1): tube(spl([(-.4 * r, s * r * .96, 1.0), (.05 * r, s * r * 1.02, 1.9), (-.2 * r, s * r * .98, 2.6), (.2 * r, s * r * .94, 3.7)], 4), [.02, .08, .09, .06, .01], RED, n=5)
# ---------------------------------------------------------------- the nest: 28 m across, floor at 0
def twigs(n, seed, place):
    q = random.Random(seed)
    for i in range(n): c, d, L, r = place(q, i); tube([c - d * L / 2, c + V((0, 0, q.uniform(.02, .10))), c + d * L / 2], [r * .6, r, r * .4], TW[q.randrange(4)], n=5)
def nestfloor():
    b = bmesh.new(); f = b.faces.new([b.verts.new((math.cos(k / 48 * math.tau) * 15, math.sin(k / 48 * math.tau) * 15, 0)) for k in range(48)]); H.put(b, col(NF))
    def pl(q, i): a, r, t = q.uniform(0, math.tau), 13.8 * math.sqrt(q.random()), q.uniform(0, math.pi); w = q.uniform(.05, .13); return V((math.cos(a) * r, math.sin(a) * r, w * .2)), V((math.cos(t), math.sin(t), 0)), q.uniform(1.2, 3.2), w
    twigs(300, 3, pl)
def nestrim():
    def pl(q, i): a = (i + q.random()) / 170 * math.tau; r = q.uniform(13.6, 15.6); d = V((-math.sin(a), math.cos(a), q.uniform(-.28, .28))).normalized(); return V((math.cos(a) * r, math.sin(a) * r, q.uniform(.1, 2.5) * (.5 + .5 * (r - 13.6) / 2))), d, q.uniform(3, 6), q.uniform(.12, .30)
    twigs(170, 9, pl)
def nestroot():          # to hide behind when she beats her wings: 6.6 m wide, 3.2 m high
    P = spl([(-3.2, 0, -.9), (-2.4, .1, 1.3), (-.5, 0, 2.5), (1.9, 0, 1.7), (3.1, 0, -.9)], 7); tube(P, [.92, .85, .78, .72, .66], B1, n=12)
    for k, (y, z) in enumerate(((.62, .48), (.80, .05), (-.62, .48), (-.80, .05))): tube([p + V((0, y * .93, z)) for p in P[6:-6]], [.01, .07, .07, .01], (B2, B3)[k % 2], n=5)
# ---------------------------------------------------------------- small things
def owlfeather(redone):          # 2.2 m, point down at 0, for throwing turn it round its middle (1.1)
    at('body'); half = [(0, .28), (.13, .42), (.235, .72), (.27, 1.15), (.24, 1.6), (.15, 1.98), (.0, 2.2)]; Q = [(x, z) for x, z in half] + [(-x, z) for x, z in half[-2:0:-1]]; b = bmesh.new()
    for c, k, y in (('#8a5a40', 1, .035),): plate(Q, y, c)
    for s in (1, -1):
        cream = [(x * .80, 1.18 + (z - 1.15) * .93) for x, z in half[3:]] ; C = cream + [(-x, z) for x, z in cream[-2::-1]]; o = plate(C, s * .045, '#e9cfa2', back=False)
        if s < 0: [p.flip() for p in o.data.polygons]
        for z in (.62, .90): w = .17 if z < .7 else .21; tube([(-w, s * .038, z + .07), (0, s * .045, z), (w, s * .038, z + .07)], [.008, .035, .008], '#573528', n=4)
        if redone: tube(spl([(0, s * .07, .55), (.07, s * .07, .95), (-.05, s * .07, 1.35), (.03, s * .07, 1.85)], 3), [.01, .035, .03, .008], RED, n=5)
    tube([(0, 0, 0), (0, 0, .5), (0, 0, 1.2), (0, 0, 2.1)], [.01, .05, .04, .012], '#f4e6c8', n=7)
def clamppiece():          # the clamp that flies off
    tube(spl([(.55, 0, -.75), (.05, 0, -.45), (-.10, 0, 0), (.05, 0, .45), (.55, 0, .75)], 4), [.10, .17, .20, .17, .10], '#8b96a8', n=8); ball((-.24, 0, 0), (.15, .14, .15), '#ff4a30', u=10, v=7); [tube([(.55, 0, s * .75), (.72, 0, s * .58)], [.08, .01], '#4b5464', n=6) for s in (1, -1)]; tube([(-.1, 0, 0), (-.36, 0, 0)], [.24, .20], '#4b5464', n=8)
def leafbed():
    ball((0, 0, .16), (1.02, .78, .20), '#94a548', u=20, v=8); ball((0, .02, .34), (.48, .34, .06), '#6f5a34', u=16, v=6)
    for k in range(11): a = k / 11 * math.tau; d = V((math.cos(a), math.sin(a) * .78, 0)); blade([d * .35 + V((0, 0, .26)), d * .80 + V((0, 0, .32)), d * 1.08 + V((0, 0, .55)), d * 1.16 + V((0, 0, .82)), d * 1.10 + V((0, 0, 1.0))], leafw(.32), ('#7f9a4a', '#5f7a3c')[k % 2], nn=(0, .01, 1), th=.014)
# ---------------------------------------------------------------- the branch that catches him: 9.4 m from the trunk to +x. He sits on the bone `seat`
HP = [(-1.4, 0, -.25), (0, 0, 0), (2.0, 0, .12), (3.9, 0, .10), (5.5, 0, .14), (6.9, 0, .24), (8.1, 0, .40), (9.2, 0, .75)]; HR = [1.10, .98, .84, .72, .60, .46, .32, .04]; FI = [(3, -.5, 1), (4, .5, .9), (5, -.45, .75)]
def hand():
    for i in range(7): at('b%d' % i); a, b = V(HP[i]), V(HP[i + 1]); tube([a, a.lerp(b, .5), b], [HR[i], (HR[i] + HR[i + 1]) / 2 * 1.02, HR[i + 1]], B1, n=14); (ball(b, (HR[i + 1] * 1.0,) * 3, B1, u=14, v=10) if i < 6 else None); [tube([a + V((.05, y * HR[i] * .8, HR[i] * z)), b + V((-.05, y * HR[i + 1] * .8, HR[i + 1] * z))], [.05, .05], (B3, B2)[k % 2], n=5) for k, (y, z) in enumerate(((.95, .45), (1.1, -.1), (-.95, .45), (-1.1, -.1)))] if i < 6 else None
    for k, (i, y, s) in enumerate(FI):          # three fingers, from the sides of the branch; leaves at their tips
        p = V(HP[i + 1]); S = 1 if y > 0 else -1; at('f%d' % k); Q = spl([p + V((0, S * HR[i + 1] * .5, .05)), p + V((.25, S * (HR[i + 1] + .6 * s), .10)), p + V((.55, S * (HR[i + 1] + 1.15 * s), .35)), p + V((.7, S * (HR[i + 1] + 1.35 * s), .95 * s))], 4); tube(Q, [.34 * s, .27 * s, .18 * s, .03], B1, n=9); e = Q[-1]; [leaf(e, d, .62, c) for d, c in (((.5, S * .2, .8), GREEN), ((-.4, S * .4, .8), GREEN2))]
    at('b6'); [leaf(HP[7], d, .85, c) for d, c in (((.7, .3, .6), GREEN), ((.7, -.5, .5), GREEN2), ((.2, 0, 1), GREEN))]; ball(V(HP[7]) + V((.1, .1, .15)), (.10, .10, .10), BUD, u=8, v=6)
    for i in range(1, 6): at('g%d' % i); a, b = V(HP[i]), V(HP[i + 1]); [tube([a + V((0, s * HR[i] * .99, .12)), (a + b) / 2 + V((0, s * (HR[i] + HR[i + 1]) / 2 * 1.02, .2 * (-1) ** i)), b + V((0, s * HR[i + 1] * 1.0, .12))], [.07, .09, .07], GOLD, n=5) for s in (1, -1)]
up = lambda *a: {'b%d' % i: (0, -v, 0) for i, v in enumerate(a)}; fin = lambda v: {'f%d' % k: (-v * (1 if y > 0 else -1) * -1, 0, 0) for k, (i, y, s) in enumerate(FI)}; lit = lambda v: {'g%d' % i: v for i in range(1, 6)}
FLAT = {**up(0, 0, 0, 0, 0, 0, 0), **fin(-20), **lit(.001)}; CUP = {**up(-4, 2, 10, 24, 32, 30, 24), **fin(38), **lit(1.)}
def holdit(t): u = s_(t); return {**up(-4 - 1.5 * u, 2, 10 + 1.5 * s_(t, 1, -.6), 24 + 1.5 * s_(t, 1, -1.1), 32, 30 + 2 * s_(t, 1, -1.6), 24), **fin(38 + 3 * s_(t, 1, -1)), **lit(1.)}
HAND = ([('root', (0, 0, 0), None)] + [('b%d' % i, HP[i], 'b%d' % (i - 1) if i else 'root') for i in range(7)] + [('f%d' % k, V(HP[i + 1]) + V((0, (1 if y > 0 else -1) * HR[i + 1] * .5, .05)), 'b%d' % i) for k, (i, y, s) in enumerate(FI)] + [('g%d' % i, HP[i], 'b%d' % i) for i in range(1, 6)] + [('seat', (5.2, 0, .70), 'b3')],
        {'Still': (96, lambda t: {**FLAT, **up(1.2 * s_(t), .8 * s_(t, 1, -.7), 1.2 * s_(t, 1, -1.3), 0, 1.5 * s_(t, 1, -2), 0, 0)}),
         'Catch': {0: FLAT, 5: {**up(4, 0, 2, 4, 6, 8, 8), **fin(-30), **lit(.001)}, 10: {**up(-14, -8, 0, 14, 26, 28, 22), **fin(20), **lit(1.)}, 15: {**up(-10, -3, 8, 30, 38, 34, 28), **fin(48), **lit(1.)}, 22: {**up(0, 4, 12, 22, 30, 29, 23), **fin(34), **lit(1.)}, 32: CUP},
         'Hold': (96, holdit), 'LetGo': {0: CUP, 8: {**up(-7, 0, 8, 26, 34, 32, 25), **fin(44), **lit(1.)}, 26: {**FLAT, **lit(1.)}, 40: FLAT}})
# ---------------------------------------------------------------- the bark that opens: put it on the trunk, behind it the glowing room. 4 m wide, 5.4 m high when shut
def door():
    for s, sd in ((1, 'p'), (-1, 'n')):
        for k in range(4): at('d%d%s' % (k, sd)); x = s * (.24 + .50 * k); h_ = 5.4 * math.sqrt(max(.1, 1 - (abs(x) / 2.5) ** 2)); tube(spl([(x * .7, -.12, -.2), (x, 0, h_ * .33), (x * 1.02, 0, h_ * .66), (x * .5, -.12, h_)], 4), [.34, .40, .38, .16], (B1, B3, B1, B2)[k], n=8)
    at('light'); plate([(math.cos(a) * 1.9, 2.5 + math.sin(a) * 2.75) for a in (k / 28 * math.tau for k in range(28))], -.5, '#fff6d0'); plate([(math.cos(a) * 2.15, 2.5 + math.sin(a) * 3.0) for a in (k / 28 * math.tau for k in range(28))], -.60, GOLD)
def dr(u): return {**{'d%d%s' % (k, sd): (0, 0, s * -52 * u, s * (1.75 - .32 * k) * u, -.25 * u * (k < 2), 0) for k in range(4) for s, sd in ((1, 'p'), (-1, 'n'))}, 'light': 1. if u > .02 else .001}
DOOR = ([('root', (0, 0, 0), None), ('light', (0, -.5, 2.5), 'root')] + [('d%d%s' % (k, sd), (s * (.24 + .50 * k), 0, 2.5), 'root') for k in range(4) for s, sd in ((1, 'p'), (-1, 'n'))],
        {'Shut': {0: dr(0), 2: dr(0)}, 'Open': {0: dr(0), 8: dr(.10), 16: dr(.06), 40: dr(1.06), 48: dr(1)}, 'Wide': (80, lambda t: dr(1 + .02 * s_(t))), 'Close': {0: dr(1), 24: dr(0)}})
# ---------------------------------------------------------------- eyes in the dark, 3.2 m wide. Only the real ones blink
def eyes():
    for s, sd in ((1, 'p'), (-1, 'n')):
        M_ = T((s * .84, 0, 0)); at('eye_' + sd); ball((0, 0, 0), (.62, .20, .62), '#ff4a30', M_, u=24, v=14); at('look_' + sd); ball((0, .16, 0), (.26, .09, .29), '#14060c', M_, u=16, v=9); ball((-.14, .25, .18), (.09, .03, .10), '#ffe9df', M_, u=8, v=5)
        at('lid_' + sd); plate([(math.cos(a) * .74, math.sin(a) * .74) for a in (k / 16 * math.pi for k in range(17))], .42, '#0c1024', M_); tube([(-.72, .40, 0), (0, .46, -.03), (.72, .40, 0)], [.03, .05, .03], '#4a2420', M_, 5)
        at('low_' + sd); plate([(math.cos(a) * .74, math.sin(a) * .74) for a in (math.pi + k / 16 * math.pi for k in range(17))], .40, '#0c1024', M_)
def lids(u, a=-18): return {**{'lid_' + sd: (0, s * a * (1 - .6 * u), 0, 0, 0, .40 * (1 - u) - .02 * u) for s, sd in ((1, 'p'), (-1, 'n'))}, **{'low_' + sd: (0, 0, 0, 0, 0, -.70 * (1 - u) - .02) for sd in 'pn'}}
lk = lambda x, z=0: {'look_' + sd: (0, 0, 0, x, 0, z) for sd in 'pn'}
EYES = ([('root', (0, 0, 0), None)] + [(n + sd, (s * .84, 0, 0), 'root') for n in ('eye_', 'look_', 'lid_', 'low_') for s, sd in ((1, 'p'), (-1, 'n'))],
        {'Stare': (90, lambda t: {**lids(0), **lk(.16 * s_(t))}), 'Blink': {0: lids(0), 4: lids(1), 8: lids(1), 14: lids(0), 24: lids(0)}, 'Open': {0: lids(1), 10: lids(.45), 18: lids(.5), 26: lids(0)}, 'Shut': {0: lids(0), 7: lids(1)}, 'Strike': {0: lids(0), 8: {**lids(.45, -26), **lk(0)}, 16: {**lids(.45, -26), **lk(0)}, 20: {**lids(-.25, -30), 'root': (0, 0, 0, 0, .5, 0)}}})
PROPS = [('CeibahTrunk', trunk, 60), ('CeibahFoot', foot, 60), ('CeibahRed', red, 60), ('CeibahWall', wall, 60), ('CeibahGold', gold, 60), ('CeibahBranch', branch, 55), ('CeibahCrown', lambda: crown(3, 15), 55), ('CeibahCrownB', lambda: crown(8, 11), 55), ('AncientTree', lambda: oldtree(1.1, 9, .5, 1, [(.52, 1, 2.0, 3.0), (.64, -1, 2.2, 3.2), (.95, 1, 2.0, 1.8), (.97, -1, 1.8, 1.5)]), 60), ('AncientTreeB', lambda: oldtree(.85, 10.5, -.6, 5, [(.45, -1, 1.6, 2.6), (.68, 1, 2.0, 2.8), (.96, -1, 2.2, 1.9), (.98, 1, 1.5, 1.3)]), 60),
         ('NestFloor', nestfloor, 50), ('NestRim', nestrim, 50), ('NestRoot', nestroot, 60), ('OwlFeather', lambda: owlfeather(True), 40), ('OwlFeatherOld', lambda: owlfeather(False), 40), ('ClampPiece', clamppiece, 50), ('LeafBed', leafbed, 45), ('Bark2', lambda: digit('2'), 50), ('Bark3', lambda: digit('3'), 50), ('Bark5', lambda: digit('5'), 50), ('Bark8', lambda: digit('8'), 50), ('BarkDrawing', drawing, 50)]
if __name__ == '__main__':
    ch, env, res = sys.argv[1:4]
    for n, f, (b, c) in (('CeibahHand', hand, HAND), ('CeibahDoor', door, DOOR), ('OwlEyes', eyes, EYES)): W.make(ch, n, f, b, c)
    for n, f, a in PROPS: D.prop(env, n, f, a)
    N_ = W.NAMES; assert len(N_) <= 64, len(N_)
    for file, M_, G in (('CeibahPalette', {}, GLOW), ('CeibahPaletteBloom', BLOOM, GLOWB)):
        rows = [], []
        for i in range(64): c0 = N_[i] if i < len(N_) else '#000000'; h = M_.get(c0, c0); c = [int(h[k:k + 2], 16) for k in (1, 3, 5)]; g = G.get(c0, 0); rows[0].extend(c + [255]); rows[1].extend([int(v * g) for v in c] + [255])
        open(os.path.join(res, file + '.bytes'), 'wb').write(bytes(rows[0] + rows[1]))
    print('OK', len(N_), 'colours')
