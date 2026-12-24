# The Crab King (Dec 23): a very old fiddler crab who plays his own giant claw like a fiddle. And his throne.
# Usage: python3 rig_crabking.py <folder>   writes CrabKing.fbx, CrabThrone.fbx and CrabKing_Materials.json.
# Metres, feet at 0, facing Blender -Y (Unity +Z). Helpers from rig_giants.py.
import sys, os, math, json, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix, noise
from kit import reset
from rig_common import *
import rig_giants as R
from rig_giants import put, loft, rod, egg, box, disc, ring, frame, R3, finish, MM, PARTS, M
V = Vector
R.COL.update({'crab': '#c04a34', 'crabdk': '#8f3529', 'crablt': '#dd7d54', 'cbelly': '#f2dcb4', 'ctip': '#5b2430', 'cspot': '#f6b98a', 'cwhite': '#fbf8ee', 'ciris': '#e8a02c', 'cpupil': '#120f16', 'brow': '#f4f1e6', 'kgold': '#f3bd3c', 'pearl': '#f6eef4', 'coral': '#ef7f8e', 'coral2': '#f4b35e', 'weedk': '#4f8a52', 'weedk2': '#6fa85a', 'cbarn': '#d5ccba', 'drift': '#9a7a58', 'string': '#a9f6ff', 'star': '#f08a4a', 'shp': '#6fb3ad', 'shp2': '#3f8590', 'shc': '#e6dcc0', 'aqua': '#8ff4ff', 'velv': '#6b3d86', 'rockc': '#6f6a8c', 'rockc2': '#5c5778'})
R.GLOW.update({'string': ('#4fe6ff', 1.5), 'aqua': ('#3fdcff', 1.5), 'kgold': ('#c98a10', .10), 'pearl': ('#ffe9f6', .12)})
for _n in ('crab', 'crabdk', 'crablt', 'ctip', 'cpupil', 'ciris', 'cwhite', 'pearl', 'shp', 'shp2', 'shc'):
    if _n not in MM: pass
SHINY = ('crab', 'crabdk', 'crablt', 'ctip', 'cpupil', 'ciris', 'cwhite', 'pearl', 'kgold')
def shine():
    for n in SHINY:
        if n in MM: b = MM[n].node_tree.nodes['Principled BSDF']; b.inputs['Roughness'].default_value = .22 if n in ('cpupil', 'pearl', 'ciris', 'cwhite') else .34; b.inputs['Metallic'].default_value = .85 if n == 'kgold' else 0
def star(c, nrm, r, m, bone, th=.10):
    s, u, d = frame(nrm, (.1, .2, 1)); bm = bmesh.new(); c = V(c); T = bm.verts.new(c + d * th * 1.6); P = [bm.verts.new(c + (s * math.cos(a) + u * math.sin(a)) * (r if k % 2 == 0 else r * .42) + d * th * .2) for k, a in enumerate([math.tau * k / 10 for k in range(10)])]
    for k in range(10): bm.faces.new((T, P[k], P[(k + 1) % 10]))
    bm.faces.new(P[::-1]); return put('star', bm, m, bone, False)
def coral(p, h, m, bone, seed=0):
    r = random.Random(seed); p = V(p)
    def br(a, d, L, w, k):
        b = a + d * L; rod([a, a.lerp(b, .5) + V((r.uniform(-.1, .1), r.uniform(-.1, .1), 0)) * L, b], [w, w * .85, w * .7], m, bone, 6, True); egg(b, w * .8, m, bone, sub=1)
        if k:
            for q in (-1, 1): e = (d + V((q * r.uniform(.5, .9), r.uniform(-.5, .5), r.uniform(-.1, .3)))).normalized(); br(b, e, L * .68, w * .74, k - 1)
    br(p, V((0, 0, 1)), h * .42, h * .085, 2)
HB, HE, HW = V((2.35, -1.15, 2.25)), V((3.75, -1.75, 2.35)), V((3.65, -2.55, 3.05))      # the giant left arm: root, elbow, wrist
SB, SE, SW = V((-2.35, -1.15, 2.20)), V((-3.45, -2.05, 2.55)), V((-2.10, -3.25, 3.35))      # the small right arm
F0, F1 = V((3.35, -2.85, 3.55)), V((1.05, -3.25, 6.35))      # the fiddle: from the wrist to the tips
def build_king():
    MM.clear(); PARTS.clear(); rnd = random.Random(4); N = lambda p, f, o=0: noise.noise(V(p) * f + V((o, o, o)))
    C = V((0, .35, 2.55))
    top = lambda c, n: 'cbelly' if n.z < -.30 else 'crab'
    bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=5, radius=1)      # a wide shell, pointed at the sides, flat below
    for v in bm.verts: x, y, z = v.co; w = 1 + .10 * abs(x) ** 3; z = z * (1.0 if z > 0 else 1.12); v.co = V((x * 2.95 * w, y * 2.05 - .18 * (1 - abs(x)) * (y < 0), z * 1.42 + .10 * math.cos(x * 3) * max(0, z))) + C
    put('shell', bm, 'crab', 'body', True, top)
    P = []
    for k in range(61): a = math.pi * (1.02 + .96 * k / 60) if 0 else math.pi + math.pi * k / 60; x, y = math.cos(a), math.sin(a); P.append(C + V((x * 2.95 * (1 + .10 * abs(x) ** 3) * 1.005, y * 2.05 * 1.01 - .18 * (1 - abs(x)), .02)))
    rod(P, [.05] + [.13] * 59 + [.05], 'crablt', 'body', 8)
    for k in range(2, 60, 5):      # blunt spikes along the front edge
        if 22 < k < 39: continue
        o = (P[k] - C).normalized(); loft([(P[k] - o * .05, .17, .13), (P[k] + o * .20 + V((0, 0, .05)), .12, .09), (P[k] + o * .42 + V((0, 0, .15)), .02, .02)], 'crablt', 'body', 8)
    for k in range(22):      # pale old spots
        a, b = rnd.uniform(0, math.tau), rnd.uniform(.35, 1.2); d = V((math.cos(a) * math.cos(b), math.sin(a) * math.cos(b), math.sin(b))); p = C + V((d.x * 2.98, d.y * 2.04, d.z * 1.42))
        if p.y < -1.0 and abs(p.x) < 1.6: continue
        r = rnd.uniform(.10, .24); egg(p, (r, r, r * .45), 'cspot', 'body', R3(math.degrees(-math.asin(max(-1, min(1, d.y * .8)))) * 1, math.degrees(math.asin(max(-1, min(1, d.x * .6)))), 0), 2)
    # face: a warm smile under a big white-green moustache that curls up at the ends
    def sf(x, z, e=0.0):
        q = max(.02, 1 - (x / 3.0) ** 2 - ((z - C.z) / (1.42 * (1 if z > C.z else 1.12))) ** 2); return V((x, C.y - 2.05 * math.sqrt(q) - .18 * (1 - abs(x) / 2.95) - e, z))
    SM = [sf(x, 1.40 + .42 * (abs(x) / .95) ** 2.2, .02) for x in [-.95 + 1.9 * k / 18 for k in range(19)]]; rod(SM, [.03] + [.07] * 17 + [.03], 'ctip', 'body', 8); loft([(sf(x, 1.40 + .16 * (abs(x) / .6) ** 2, .015), .012 + .15 * math.cos(x / .6 * 1.5708), .05) for x in [-.58 + 1.16 * k / 10 for k in range(11)]], 'coral', 'body', 8, up=(0, -1, 0))
    for q in (-1, 1): egg(sf(q * 1.02, 1.86, 0), (.13, .08, .11), 'crablt', 'body', sub=2); egg(sf(q * 1.42, 2.12, -.02), (.30, .13, .19), 'coral', 'body', R3(0, 0, q * 30), 2)
    for q in (-1, 1):
        for k in range(6):
            t = k / 5; h = 2.33 - .17 * t; L_ = 1.62 - .50 * t; pts = []
            for u, r_ in ((0, .13), (.25, .17), (.5, .16), (.75, .11), (.92, .06), (1, .012)): x = .05 + L_ * u; z = h - .13 * math.sin(math.pi * min(1, u * .9)) - .05 * t + 1.15 * max(0, u - .60) ** 1.3 * (1.25 - t); pts.append((sf(q * x, z, .10 + .16 * math.sin(math.pi * u) * (1 - .3 * t)), r_ * .75, r_ * .6))
            loft(pts, ('weedk2', 'weedk')[k % 2], 'tache', 7)
    # eyes on stalks, kind and sleepy, with bushy white brows
    for s, sd in ((1, 'p'), (-1, 'n')):
        A, B = V((s * .62, -1.42, 3.20)), V((s * .86, -1.78, 4.55)); bn = 'eye_' + sd; rod([A, A.lerp(B, .5) + V((s * .05, .05, 0)), B], [.20, .15, .17], 'crab', bn, 12); ring(A + V((0, 0, .05)), (0, -.2, 1), .20, .07, 'crablt', bn, 16, 6)
        egg(B + V((0, 0, .28)), .47, 'cwhite', bn, sub=4); q = R3(0, 0, s * 6); f = B + V((0, 0, .28)); egg(f + V((s * -.03, -.30, 0)), (.27, .20, .29), 'ciris', bn, sub=3); egg(f + V((s * -.035, -.415, 0)), (.165, .11, .19), 'cpupil', bn, sub=3); egg(f + V((s * -.03 + .07, -.505, .09)), (.055, .03, .06), 'cwhite', bn, sub=2)
        bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=4, radius=.585); bmesh.ops.bisect_plane(bm, geom=list(bm.verts) + list(bm.edges) + list(bm.faces), plane_co=(0, 0, .13), plane_no=(0, -.12, 1), clear_inner=True); bmesh.ops.transform(bm, matrix=Matrix.Translation(f), verts=bm.verts); put('lid', bm, 'crablt', 'lid_' + sd)
        for k in range(7): t = k / 6; x = s * (-.42 + .92 * t); b0 = f + V((x, -.34 + .10 * abs(t - .4), .50 + .10 * math.sin(math.pi * t))); loft([(b0, .10, .08), (b0 + V((s * .10, -.12, .13)), .08, .06), (b0 + V((s * (.20 + .10 * t), -.13, .22 + .04 * (k % 2))), .012, .01)], 'brow', 'lid_' + sd, 6)
    # a crown the sea gave him, a size too small and tipped to one side
    c = V((.16, -.35, 3.98)); q = R3(-6, 13, 0); up = q @ V((0, 0, 1)); disc(c - up * .12, up, .72, .16, 'velv', 'crown', 20); disc(c, up, .80, .34, 'kgold', 'crown', 24, .84); [ring(c + up * z, up, r, .055, 'kgold', 'crown', 28, 6) for z, r in ((.0, .80), (.34, .84))]; disc(c + up * .20, up, .74, .10, 'velv', 'crown', 20, .55)
    for k in range(6):
        a = math.tau * k / 6 - math.pi / 2; d = q @ V((math.cos(a), math.sin(a), 0)); t = q @ V((-math.sin(a), math.cos(a), 0)); b = c + d * .82 + up * .32; loft([(b, .24, .05), (b + up * .34 + d * .05, .13, .045), (b + up * .60 + d * .09, .03, .03)], 'kgold', 'crown', 8, up=d, smooth=False); egg(b + up * .68 + d * .10, .10, 'pearl', 'crown', sub=2); egg(c + d * .84 + up * .17, (.11, .11, .11), ('aqua', 'coral')[k % 2], 'crown', sub=2)
    # what grows on a king's back
    coral((-1.35, .55, 3.70), 1.35, 'coral', 'body', 3); coral((1.55, .75, 3.62), 1.05, 'coral2', 'body', 8); coral((-.35, 1.35, 3.62), .9, 'coral', 'body', 5); star((-2.05, -.35, 3.42), (-.5, -.35, 1), .42, 'star', 'body'); star((1.72, -.62, 3.52), (.35, -.45, 1), .30, 'star', 'body')
    for k in range(12): a = rnd.uniform(.1, math.pi - .1); b = rnd.uniform(.3, 1.0); p = C + V((math.cos(a) * math.cos(b) * 2.95, math.sin(a) * math.cos(b) * 2.0, math.sin(b) * 1.40)); n = V((math.cos(a) * math.cos(b), math.sin(a) * math.cos(b), math.sin(b) * 1.6)); r = rnd.uniform(.10, .20); disc(p, n, r * 1.3, r * 1.1, 'cbarn', 'body', 8, r * .7); disc(p + n.normalized() * r * 1.12, n, r * .5, .01, 'cpupil', 'body', 6)
    box((.55, .95, 4.02), (.62, .42, .30), 'drift', 'body', R3(8, 10, 20), .05); rod([V((.55, .95, 4.17)) + R3(8, 10, 20) @ V((x, math.cos(t) * .21, math.sin(t) * .17)) for t in [math.pi * k / 8 for k in range(9)] for x in (0,)], .05, 'kgold', 'body', 6); [egg((.38 + .11 * k, .90 + .05 * (k % 2), 4.24), .07, 'kgold', 'body', sub=1) for k in range(4)]
    # eight legs, folded wide
    for s, sd in ((1, 'p'), (-1, 'n')):
        for k in range(4):
            a = math.radians((-22, 8, 36, 62)[k]); d = V((s * math.cos(a), math.sin(a), 0)); A = V((s * 2.15, .35 + (-.75, -.15, .50, 1.05)[k], 1.95)); K = A + d * 1.95 + V((0, 0, .95)); T = A + d * (3.05 - .1 * k) + V((0, 0, -1.93)); b0, b1 = 'leg%d_%s' % (k, sd), 'shin%d_%s' % (k, sd)
            loft([(A, .27, .30), (A.lerp(K, .5) + V((0, 0, .12)), .30, .34), (K, .20, .22)], 'crab', b0, 12); egg(K, .235, 'crablt', b1, sub=3); m = K.lerp(T, .45) + d * .16; loft([(K, .19, .21), (m, .17, .19), (K.lerp(T, .80) + d * .08, .11, .12)], 'crabdk', b1, 12); loft([(K.lerp(T, .78) + d * .08, .115, .125), (T, .02, .02)], 'ctip', b1, 10)
    # the small right claw holds a driftwood bow
    egg(SB, .42, 'crablt', 'arm_n'); loft([(SB, .30, .30), (SB.lerp(SE, .5), .32, .33), (SE, .24, .25)], 'crab', 'arm_n', 12); egg(SE, .27, 'crablt', 'fore_n'); d = (SW - SE).normalized(); loft([(SE, .20, .20), (SE.lerp(SW, .35), .36, .33), (SE.lerp(SW, .75), .34, .30), (SW - d * .15, .22, .20)], 'crab', 'fore_n', 12)
    g = SW + d * .22; s_, u_, _ = frame(d)
    for k, bn in ((1, 'fore_n'), (-1, 'pinch')): loft([(SW - d * .25 + u_ * .14 * k, .15, .13), (SW + d * .15 + u_ * .27 * k, .14, .12), (SW + d * .50 + u_ * .14 * k, .07, .06), (SW + d * .62 + u_ * .03 * k, .02, .02)], 'crabdk', bn, 10)
    bd = V((.955, .05, .29)).normalized(); b0, b1 = g - bd * .55, g + bd * 4.3; bu = (V((0, 0, 1)) - bd * bd.z).normalized(); rod([b0, b0.lerp(b1, .3) + bu * .16, b0.lerp(b1, .7) + bu * .16, b1], [.06, .065, .055, .04], 'drift', 'bow', 8); [rod([b0 + bd * .25 - bu * .10 + V((0, q, 0)), b1 - bd * .12 - bu * .06 + V((0, q, 0))], .016, 'brow', 'bow', 4) for q in (-.04, 0, .04)]; box(b0 + bd * .2 - bu * .05, (.2, .10, .18), 'kgold', 'bow', None, .03); star(b1 + bd * .05, (0, -1, 0), .15, 'star', 'bow', .04)
    # the giant left claw: his fiddle
    egg(HB, .55, 'crablt', 'arm_p'); loft([(HB, .42, .42), (HB.lerp(HE, .5), .48, .50), (HE, .40, .42)], 'crab', 'arm_p', 14); egg(HE, .44, 'crablt', 'fore_p'); loft([(HE, .36, .36), (HE.lerp(HW, .5), .46, .46), (HW, .38, .38)], 'crab', 'fore_p', 14); egg(HW, .42, 'crablt', 'claw')
    d = (F1 - F0).normalized(); fr = V((0, -1, 0)); fr = (fr - d * fr.dot(d)).normalized(); si = d.cross(fr); L = (F1 - F0).length; at = lambda t, x=0, y=0: F0 + d * L * t + si * x + fr * y
    cf = lambda c, n: 'cbelly' if n.dot(fr) > .55 else 'crab'
    loft([(at(-.14), .36, .34), (at(-.02), .80, .52), (at(.14), 1.02, .60), (at(.30), .92, .54), (at(.38), .62, .44)], 'crab', 'claw', 22, up=fr, fn=cf)      # the palm: the fiddle's round body
    for k, bn, m in ((1, 'claw', 'crab'), (-1, 'finger', 'crablt')): loft([(at(.27, .55 * k), .34, .34), (at(.45, .80 * k), .33, .34), (at(.70, .72 * k), .26, .27), (at(.88, .46 * k), .17, .18), (at(.99, .20 * k), .05, .05)], m, bn, 14, up=fr); [egg(at(.42 + .11 * j, (.52 - .03 * j) * k), (.10, .10, .10), 'cbelly', bn, sub=2) for j in range(4)]; loft([(at(.84, .53 * k), .185, .195), (at(.92, .38 * k), .14, .15), (at(1.0, .17 * k), .03, .03)], 'ctip', bn, 12, up=fr)
    for k in (-1, 1): rod([at(.05 + .16 * t, k * (.52 + .10 * math.sin(t * 6.28)), .60 - .10 * abs(t - .5)) for t in [j / 10 for j in range(11)]], [.02] + [.045] * 9 + [.02], 'ctip', 'claw', 6)      # the two curly holes of a fiddle
    box(at(.22, 0, .66), (.80, .12, .14), 'kgold', 'claw', Matrix((si, fr, d)).transposed(), .03); box(at(.0, 0, .55), (.34, .10, .30), 'ctip', 'claw', Matrix((si, fr, d)).transposed(), .04)
    for j in range(4): x = -.24 + .16 * j; rod([at(-.02, x * .6, .62), at(.22, x, .76), at(.90, x * .55, .30)], .022, 'string', 'strings', 5)
    disc(at(.90, -.42, .22), si, .09, .84, 'kgold', 'claw', 10); [egg(at(.90, k * .52, .22), .11, 'pearl', 'claw', sub=2) for k in (-1, 1)]
    shine(); B = [('root', (0, 0, 0), (0, 0, .6), None), ('body', (0, .3, 1.6), (0, .3, 3.4), 'root'), ('crown', tuple(c - up * .1), tuple(c + up * .7), 'body'), ('tache', (0, -1.9, 2.3), (0, -2.3, 2.3), 'body')]
    for s, sd in ((1, 'p'), (-1, 'n')):
        B += [('eye_' + sd, (s * .62, -1.42, 3.2), (s * .86, -1.78, 4.55), 'body'), ('lid_' + sd, (s * .86, -1.78, 4.83), (s * .86, -2.4, 4.83), 'eye_' + sd)]
        for k in range(4): a = math.radians((-22, 8, 36, 62)[k]); d_ = V((s * math.cos(a), math.sin(a), 0)); A = V((s * 2.15, .35 + (-.75, -.15, .50, 1.05)[k], 1.95)); K = A + d_ * 1.95 + V((0, 0, .95)); T = A + d_ * (3.05 - .1 * k) + V((0, 0, -1.93)); B += [('leg%d_%s' % (k, sd), tuple(A), tuple(K), 'root'), ('shin%d_%s' % (k, sd), tuple(K), tuple(T), 'leg%d_%s' % (k, sd))]
    B += [('arm_p', tuple(HB), tuple(HE), 'body'), ('fore_p', tuple(HE), tuple(HW), 'arm_p'), ('claw', tuple(HW), tuple(F1), 'fore_p'), ('finger', tuple(at(.27, -.55)), tuple(at(.95, -.3)), 'claw'), ('strings', tuple(at(0)), tuple(at(.9)), 'claw'), ('arm_n', tuple(SB), tuple(SE), 'body'), ('fore_n', tuple(SE), tuple(SW), 'arm_n'), ('pinch', tuple(SW), tuple(SW + d * .1 + V((0, 0, .4))), 'fore_n'), ('bow', tuple(g), tuple(g + bd), 'fore_n')]
    return finish('CrabKing', B)

def king_actions(arm):
    T = math.tau; S = lambda f, n, k=1, o=0: math.sin(T * k * f / n + o); W = lambda x, y=0, z=0: ('w', x, y, z)
    bd = V((.955, .05, .29)).normalized()
    def slide(q):      # moves the bow along itself: the whole small arm swings a little
        return {'arm_n': W(0, 0, 9 * q), 'fore_n': W(0, 0, -9 * q), 'bow': ('loc', 0, .62 * q, 0)}
    def look(x=0, z=0, lid=0): return {'eye_p': W(x, 0, z), 'eye_n': W(x, 0, z), 'lid_p': W(lid), 'lid_n': W(lid)}
    away = {'arm_n': W(0, 0, -34), 'fore_n': W(8, 0, -20)}; down = {'arm_p': W(0, 0, 16), 'fore_p': W(14, 0, 0), 'claw': W(8, 14, 0)}
    legs = lambda f, n, a: {**{'leg%d_%s' % (k, sd): W(0, a * max(0, S(f, n, 2, k * 1.57 + (sd == 'n') * 3.14)) * (-1 if sd == 'p' else 1), 0) for k in range(4) for sd in 'pn'}}
    idle = lambda f, n: {'root': ('loc', 0, .05 * S(f, n), 0), 'tache': W(3 * S(f, n, 1, -1), 0, 2 * S(f, n, 2)), 'crown': W(0, 2 * S(f, n), 0), **away, **{**down, 'claw': W(8 + 2 * S(f, n), 14, 0)}, **look(2 * S(f, n), 4 * S(f, n, 1, 1), 0), 'finger': W(0, 2 * S(f, n, 2), 0)}
    action(arm, 'Idle', 90, {**{f: idle(f, 90) for f in range(0, 91, 10)}, 53: {**idle(53, 90), 'lid_p': W(96), 'lid_n': W(96)}, 56: {**idle(56, 90), 'lid_p': W(96), 'lid_n': W(96)}})
    nap = lambda f, n: {**idle(f, n), 'root': ('loc', 0, -.12 + .10 * S(f, n), 0), 'body': W(5), 'eye_p': W(20, 14, 0), 'eye_n': W(16, -14, 0), 'lid_p': W(96), 'lid_n': W(96), 'tache': W(-14 * max(0, S(f, n)), 0, 0), 'claw': W(26, 24, 0)}
    action(arm, 'Nap', 100, {f: nap(f, 100) for f in range(0, 101, 10)})
    def play(f, n, a=1.0): q = S(f, n, 2); return {'root': ('loc', .10 * S(f, n), .08 * abs(S(f, n, 2)), 0), 'body': W(2 * S(f, n, 2), 5 * a * S(f, n), 0), 'crown': W(0, -6 * a * S(f, n, 1, -.5), 0), 'tache': W(6 * S(f, n, 2, -.6), 0, 5 * S(f, n)), 'claw': W(0, 3 * S(f, n), 0), **slide(q * a), 'eye_p': W(2, 6 * S(f, n, 1, -.4), -8), 'eye_n': W(2, 6 * S(f, n, 1, -.4), -8), 'lid_p': W(38), 'lid_n': W(38), **legs(f, n, 9 * a)}
    action(arm, 'Play', 32, {f: play(f, 32) for f in range(0, 33, 2)})      # 32 frames = 2 bow strokes each way; speed it to fit the beat
    hear = lambda f, n: {**idle(f, n), 'body': W(4, -7, 0), **look(6, 14, -16), 'claw': W(14, 26, 0)}; action(arm, 'Listen', 60, {f: hear(f, 60) for f in range(0, 61, 10)})
    def cheer(f, n): b = abs(S(f, n)); return {'root': ('loc', .18 * S(f, n), .42 * b, 0), 'body': W(-6, 8 * S(f, n), 0), 'crown': ('w', 0, 9 * S(f, n, 1, -.6), 0), 'arm_n': W(-26, 0, -26), 'fore_n': W(-34 - 8 * b, 0, 0), 'arm_p': W(-10, 0, 8), 'claw': W(-4, 10 * S(f, n), 0), 'finger': W(0, 14 * b, 0), **look(-4, 5 * S(f, n), -40), 'tache': W(-10 * b, 0, 0), **legs(f, n, 15)}
    action(arm, 'Dance', 32, {f: cheer(f, 32) for f in range(0, 33, 2)})
    z = idle(0, 90); action(arm, 'Wake', 60, {0: nap(0, 100), 12: {**nap(0, 100), 'lid_n': W(0)}, 20: nap(0, 100), 30: {**z, 'root': ('loc', 0, .3, 0), **look(-8, 0, -60), 'tache': W(-22), 'crown': W(-10, 12, 0)}, 44: {**z, **look(10, 0, -30)}, 60: z}, loop=False)
    action(arm, 'Bow', 60, {0: z, 20: {**z, 'body': W(20), 'arm_n': W(0, 0, 26), 'fore_n': W(0, 0, 34), **look(16, 0, 60), 'claw': W(22, 30, 0), 'root': ('loc', 0, -.15, 0)}, 36: {**z, 'body': W(20), 'arm_n': W(0, 0, 26), 'fore_n': W(0, 0, 34), **look(16, 0, 60), 'claw': W(22, 30, 0), 'root': ('loc', 0, -.15, 0)}, 60: z}, loop=False)
def build_throne():
    """A giant scallop behind him, a cushion of sand and shells, pearls, lamps and what the sea washed in. No moving parts. He stands at the origin, 1.15 up."""
    MM.clear(); PARTS.clear(); rnd = random.Random(9); O = V((0, 2.55, .9)); H = 7.6; NR = 11
    bm = bmesh.new(); rows = []; n = NR * 8
    for i in range(15):
        t = i / 14; row = []
        for k in range(n + 1):
            u = k / n * 2 - 1; a = u * math.radians(80); rib = .5 + .5 * math.cos((k / 8) * math.tau); r = H * t * (1 - .10 * abs(u) ** 3) + (.22 * rib * t); row.append(bm.verts.new(O + V((math.sin(a) * r * .86, .95 * math.sin(t * 1.9) + .30 * t * t - .24 * rib * t - .9 * t * abs(u) ** 2, math.cos(a) * r))))
        rows.append(row)
    for a, b in zip(rows, rows[1:]):
        for k in range(n): bm.faces.new((a[k], a[k + 1], b[k + 1], b[k]))
    g = bmesh.ops.extrude_face_region(bm, geom=list(bm.faces)); bmesh.ops.translate(bm, vec=(0, .16, 0), verts=[v for v in g['geom'] if isinstance(v, bmesh.types.BMVert)])
    def fn(c, n_): r = (c - O).length / H; return 'shc' if r > .90 else 'shp2' if .30 < r < .42 or .60 < r < .70 else 'shp'
    put('scallop', bm, 'shp', 'root', True, fn)
    for k in range(NR + 1): u = k / NR * 2 - 1; a = u * math.radians(80); r = H * (1 - .10 * abs(u) ** 3) + .30; egg(O + V((math.sin(a) * r * .86, 1.05 - .9 * u * u, math.cos(a) * r)), .23 if k % 2 else .30, 'pearl', 'root', sub=2)
    for z, r, h, m in ((0, 5.2, .45, 'rockc2'), (.45, 4.4, .40, 'rockc'), (.85, 3.7, .30, 'rockc2')): disc((0, .55, z), (0, 0, 1), r, h, m, 'root', 22, r * .95); ring((0, .55, z + h), (0, 0, 1), r * .95, .10, 'cbarn', 'root', 34, 5)
    for k in range(3): box((0, -4.2 + .75 * k, .10 + .28 * k), (3.6 - .3 * k, .9, .30), 'rockc', 'root', None, .08)
    for s in (-1, 1):
        c = V((s * 3.95, .2, .8)); [disc(c + V((0, 0, .75 * k)), (s * .06, 0, 1), .62 - .10 * k, .75, ('shc', 'shp')[k % 2], 'root', 9, .50 - .10 * k) for k in range(4)]; egg(c + V((s * .16, 0, 3.25)), .42, 'aqua', 'root', sub=3); ring(c + V((s * .14, 0, 2.95)), (0, 0, 1), .30, .08, 'kgold', 'root', 14, 5)      # shell lamps
        coral((s * 5.0, 1.8, 0), 3.0, ('coral', 'coral2')[s > 0], 'root', 20 + s); coral((s * 4.4, -1.4, 0), 1.5, ('coral2', 'coral')[s > 0], 'root', 30 + s)
    box((3.25, -2.65, .50), (1.4, .95, .75), 'drift', 'root', R3(0, 0, -20), .08); box((3.42, -2.2, 1.28), (1.4, .95, .30), 'drift', 'root', R3(-52, 0, -20), .10); [box(V((3.25, -2.65, .50)) + R3(0, 0, -20) @ V((x, 0, 0)), (.10, 1.0, .80), 'kgold', 'root', R3(0, 0, -20), .02) for x in (-.5, .5)]
    for k in range(46): a, r = rnd.uniform(0, math.tau), rnd.random() ** .6; disc(V((3.2, -2.75, .84)) + V((math.cos(a) * .58 * r, math.sin(a) * .40 * r, .22 * (1 - r))) if k < 26 else V((2.6 + rnd.uniform(-1.2, 1.1), -3.6 + rnd.uniform(-.5, .5), .02)), (rnd.uniform(-.4, .4), rnd.uniform(-.4, .4), 1), .12, .035, 'kgold', 'root', 9)
    egg((3.0, -2.95, 1.10), .17, 'pearl', 'root', sub=2); egg((3.55, -2.85, 1.08), (.14, .14, .14), 'aqua', 'root', sub=2); star((-3.3, -2.6, .02), (0, 0, 1), .55, 'star', 'root'); star((-4.3, -2.9, .02), (0, 0, 1), .36, 'coral2', 'root')
    c = V((-3.6, -2.0, .45)); [ring(c + V((-.16 * k, .10 * k, .12 * k)), (1, -.5, .1), .52 - .10 * k, .20 - .035 * k, ('shc', 'shp')[k % 2], 'root', 18, 8) for k in range(4)]      # a conch
    shine(); return finish('CrabThrone', [('root', (0, 0, 0), (0, 0, 1), None)])

if __name__ == '__main__':
    from export_table import material_table
    out = sys.argv[-1]; T = {}
    for name, bf, af in (('CrabKing', build_king, king_actions), ('CrabThrone', build_throne, None)):
        reset()
        for a in list(bpy.data.actions): bpy.data.actions.remove(a)
        arm, mesh = bf()
        if af: af(arm)
        else: action(arm, 'Still', 2, {0: {}, 2: {}})
        export_fbx(os.path.join(out, name + '.fbx'), arm, mesh)
        for e in material_table(mesh): T.setdefault(e['name'], e)
        print('EXPORTED', name, tri_count([mesh]), [round(v, 1) for v in mesh.dimensions], [a.name for a in bpy.data.actions])
    json.dump({'materials': list(T.values())}, open(os.path.join(out, 'CrabKing_Materials.json'), 'w'), indent=1)
