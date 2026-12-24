# The Great Owl (Dec 23), World 1's boss, for being seen close up in 3D. See great-owl-plan.md.
# Usage: python3 rig_owl.py <folder>   writes GreatOwl.fbx, HeartglowClamp.fbx and GreatOwl_Materials.json.
# Metres, feet at 0, facing Blender -Y (Unity +Z). About 10.5 m tall with her tufts, 24 m across the wings. Helpers from rig_giants.py.
# Two moods, same mesh: change the colours of GreatOwl_eye and GreatOwl_crack (see MOOD): 'wrong' = red eyes and red cracks, 'free' = gold eyes, cracks healed gold.
import sys, os, math, json, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix, noise
from kit import reset
from rig_common import *
import rig_giants as R
from rig_giants import put, loft, rod, egg, box, disc, ring, frame, R3, finish, MM, PARTS, M
V = Vector
R.COL.update({'f1': '#7a5030', 'f2': '#94653c', 'f3': '#b58450', 'f4': '#5a3a26', 'cr1': '#dcc293', 'cr2': '#c6a56c', 'cr3': '#eadbb8', 'cr4': '#e4cfa4', 'f5': '#a5794a', 'dkf': '#3d2820', 'beak': '#e0a23a', 'beakd': '#8a5a22', 'claw': '#2b2430', 'leg': '#c79a58', 'eye': '#ffb52e', 'eyer': '#3a1a10', 'opupil': '#120c10', 'owhite': '#ffffff',
              'crack': '#ff5a3a', 'omoon': '#d8f6ff', 'twig': '#6a4a34', 'lf1': '#5c9438', 'lf2': '#79ab42', 'omoss': '#5b8a36', 'hg': '#8dffb0', 'cm1': '#8b96a8', 'cm2': '#4b5464', 'cml': '#ff4a3a'})
R.GLOW.update({'eye': ('#ff9a1c', .75), 'crack': ('#ff2a18', 2.2), 'omoon': ('#a9e8ff', .9), 'hg': ('#3dff7a', 2.4), 'cml': ('#ff2a18', 2.4)})
MOOD = {'wrong': {'eye': ('#ff5a38', '#ff2410', 1.7), 'crack': ('#ff5a3a', '#ff2a18', 2.2)}, 'free': {'eye': ('#ffc23a', '#ff9a1c', .75), 'crack': ('#ffe2a0', '#ffc860', .55)}}
def feather(at, d, n, L, w, m, bone, tip=None, bend=.10, th=.05, blunt=.75):
    """One feather: a long lens with a raised middle, lying in the surface with normal n and pointing along d."""
    at, d = V(at), V(d).normalized(); n = V(n); n = (n - d * n.dot(d)).normalized(); s = d.cross(n); bm = bmesh.new(); prof = [(0, .34), (.18, .74), (.45, 1.0), (.72, .94), (.90, blunt * .82), (1.0, .10)]; rows = []
    for t, k in prof:
        c = at + d * (t * L) - n * (bend * L * t * t); x = w * k * .5; rows.append([bm.verts.new(c - s * x - n * th * .3), bm.verts.new(c + n * th * (1 - .5 * t)), bm.verts.new(c + s * x - n * th * .3), bm.verts.new(c - n * th * .7)])
    F = []
    for i, (a, b) in enumerate(zip(rows, rows[1:])):
        for k in range(4): f = bm.faces.new((a[k], a[(k + 1) % 4], b[(k + 1) % 4], b[k])); F.append((f, i))
    bm.faces.new(rows[0][::-1]); bm.faces.new(rows[-1]); names = [m, tip or m]
    for f, i in F: f.material_index = 1 if tip and i >= 3 else 0
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); me = bpy.data.meshes.new('fe'); bm.to_mesh(me); bm.free(); [me.materials.append(M(q)) for q in (names if tip else names[:1])]; o = bpy.data.objects.new('fe', me); bpy.context.collection.objects.link(o); [setattr(p, 'use_smooth', False) for p in me.polygons]; PARTS.append((o, bone)); return o
S0, E0, W0, T0 = V((1.75, .35, 6.05)), V((4.15, .55, 7.05)), V((7.35, .35, 7.35)), V((10.6, .1, 6.7))
BC, BR = V((0, .15, 4.35)), V((2.05, 1.75, 2.75)); HC, HR = V((0, -.10, 8.05)), V((1.85, 1.62, 1.55))
def build():
    MM.clear(); PARTS.clear(); rn = random.Random(5)
    egg(BC, tuple(BR * .93), 'f1', 'body', sub=3); egg((0, .05, 6.55), (1.45, 1.30, 1.0), 'f1', 'body', sub=2)
    def bodyrow(z, L, w, row, bone='body'):
        zz = (z - BC.z) / BR.z; k = math.sqrt(max(.03, 1 - zz * zz)); rx, ry = BR.x * k, BR.y * k; n = max(9, int(math.tau * (rx + ry) / 2 / (w * .66))); off = .5 * (row % 2)
        for i in range(n):
            a = (i + off) / n * math.tau; c, s = math.cos(a), math.sin(a); p = V((BC.x + rx * c, BC.y + ry * s, z)); nr = V((c / BR.x, s / BR.y, zz / BR.z * .9)).normalized(); front = -s; d = V((-nr.x * nr.z, -nr.y * nr.z, 1 - nr.z ** 2)) * -1 + nr * .16
            if front > .42: m, t = rn.choice(('cr1', 'cr1', 'cr4')), (rn.choice(('f3', 'f5')) if (i + 2 * row) % 4 == 0 and row < 8 else rn.choice(('cr1', 'cr4', 'cr2')))      # soft, scattered marks
            else: m, t = rn.choice(('f1', 'f2', 'f2', 'f4')), rn.choice(('f3', 'f3', 'cr2'))
            feather(p, d, nr, L * rn.uniform(.92, 1.1), w, m, bone, t, bend=-.05)
    for i in range(9): bodyrow(2.35 + i * .56, 1.12, .78, i)
    for i, (z, r) in enumerate(((6.75, 1.50), (7.05, 1.42))):       # ruff
        for k in range(19): a = (k + .5 * i) / 19 * math.tau; c, s = math.cos(a), math.sin(a); feather((r * c, .0 + r * .95 * s, z), (c * .55, s * .55, -1), (c, s, .4), 1.15, .62, 'cr1' if -s > .35 else 'f2', 'body', 'cr3' if -s > .35 else 'f3', bend=-.06)
    for k in range(9): a = (k - 4) * 11; feather((math.sin(math.radians(a)) * .8, 1.45, 2.75), (math.sin(math.radians(a)) * .9, .85, -1), (0, 1, .85), 3.7 - abs(k - 4) * .16, .74, ('f4', 'f2')[k % 2], 'tail', 'cr2', bend=.02, th=.06)
    # head
    egg(HC, tuple(HR * .95), 'f1', 'head', sub=3)
    for i in range(7):       # crown and back of the head
        z = (-.75, -.45, -.12, .22, .52, .76, .92)[i]
        for k in range(22):
            a = (k + .5 * (i % 2)) / 22 * math.tau; c, s = math.cos(a), math.sin(a); q = math.sqrt(max(.02, 1 - z * z)); p = HC + V((HR.x * q * c, HR.y * q * s, HR.z * z)); nr = V((c * q / HR.x, s * q / HR.y, z / HR.z)).normalized()
            if -s > .45 and z < .60 or i == 6 and k % 2: continue
            g = V((0, .55, -1)) if i < 5 else V((0, 1, -.25)); feather(p, g - nr * g.dot(nr) + nr * .10, nr, .74 if i < 5 else .80, .56, rn.choice(('f1', 'f2', 'f4')), 'head', 'f3', bend=-.04)
    for s in (-1, 1):
        E = V((s * .76, -1.44, 8.02)); nr = V((s * .30, -1, .02)).normalized(); u = V((0, 0, 1)); r = nr.cross(u).normalized() * -1
        for ring_, (ln, w, rad, mm) in enumerate(((.62, .30, .72, ('cr2', 'f3')), (.62, .26, .42, ('cr3', 'cr1')))):      # the face: feathers all round each eye
            n = 22 if ring_ == 0 else 18
            for k in range(n):
                a = k / n * math.tau; d = r * math.cos(a) + u * math.sin(a); inner = (r * math.cos(a)).x * s < -.55
                if inner and ring_ == 0: continue
                feather(E + d * rad * .55 - nr * (.02 - .05 * ring_), d - nr * .24, nr, ln * (1.18 if ring_ == 0 else 1.0) * (.75 if inner else 1), w, mm[k % 2], 'head', 'dkf' if ring_ == 0 else None, bend=.04, th=.03)
        egg(E + nr * .02, (.56, .30, .56), 'eyer', 'head', R3(0, 0, s * 17), sub=3); egg(E + nr * .14, (.47, .27, .47), 'eye', 'head', R3(0, 0, s * 17), sub=3); egg(E + nr * .335, (.215, .10, .235), 'opupil', 'head', R3(0, 0, s * 17), sub=3); egg(E + nr * .425 + V((-.10, 0, .14)), (.075, .03, .075), 'owhite', 'head', sub=2)
        pu = 'pup_' + 'np'[s > 0]; egg(E + nr * .225, (.33, .10, .35), 'opupil', pu, R3(0, 0, s * 17), sub=3); egg(E + nr * .345 + V((-.13, 0, .16)), (.095, .03, .095), 'owhite', pu, sub=2); egg(E + nr * .345 + V((.12, 0, -.13)), (.05, .02, .05), 'owhite', pu, sub=2)      # big soft eyes wait inside; Calm slides them out
        lid = 'lid_' + 'np'[s > 0]; bm = bmesh.new(); bmesh.ops.create_uvsphere(bm, u_segments=20, v_segments=12, radius=1); bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.co.z < -.02], context='VERTS'); bmesh.ops.transform(bm, matrix=Matrix.Translation(E + nr * .10) @ R3(-34, 0, s * 17).to_4x4() @ Matrix.Diagonal((.60, .50, .60, 1)), verts=bm.verts); g = bmesh.ops.solidify(bm, geom=list(bm.faces), thickness=.04); put('lid', bm, 'f2', lid)
        for k, (a, b, L, w) in enumerate((((s * .16, -1.86, 8.32), (s * .80, -.02, .42), 1.55, .46), ((s * .30, -1.84, 8.46), (s * .74, .10, .58), 1.75, .46), ((s * .46, -1.70, 8.62), (s * .62, .26, .90), 1.95, .46), ((s * .70, -1.50, 8.82), (s * .50, .34, 1.15), 2.05, .44), ((s * .98, -1.18, 9.0), (s * .46, .36, 1.3), 1.75, .40))): feather(a, b, (s * .15, -1, .35), L, w, ('dkf', 'f4', 'f1', 'f2', 'f3')[k], 'brow_' + 'np'[s > 0], (None, 'f2', 'f3', 'cr2', 'cr2')[k], bend=.06, th=.09, blunt=.55)
    loft([((0, -1.52, 7.98), .16, .13), ((0, -1.86, 7.84), .22, .20), ((0, -2.06, 7.56), .17, .17), ((0, -2.04, 7.24), .08, .09), ((0, -1.93, 7.05), .015, .02)], 'beak', 'head', 12, up=(0, 1, 0)); loft([((0, -1.55, 7.60), .14, .09), ((0, -1.84, 7.46), .12, .08), ((0, -1.92, 7.30), .03, .03)], 'beakd', 'jaw', 8, up=(0, 1, 0))
    R.crescent((0, -1.60, 9.02), (0, -1, .72), .30, 'omoon', 'head', .06, up=(1, 0, .3))
    # she sat still so long that the forest grew on her
    def twig(p, d, L, w, bone, k=2):
        p, d = V(p), V(d).normalized(); q = [p, p + d * L * .5 + V((rn.uniform(-.1, .1), rn.uniform(-.1, .1), .06)) * L, p + d * L]; rod(q, [w, w * .7, w * .3], 'twig', bone, 6)
        for i in range(3 if k else 4): b = q[1].lerp(q[2], rn.uniform(.1, 1)); e = V((rn.uniform(-1, 1), rn.uniform(-1, .6), rn.uniform(-.2, .9))); feather(b, e, (rn.uniform(-.4, .4), -.6, 1), rn.uniform(.34, .5), .24, rn.choice(('lf1', 'lf2')), bone, bend=.12, th=.02, blunt=.5)
        if k: [twig(q[1], d + V((rn.uniform(-.8, .8), rn.uniform(-.5, .5), rn.uniform(.0, .6))), L * .58, w * .62, bone, k - 1) for _ in (0, 1)]
    for s in (-1, 1): twig((s * 1.0, .55, 9.05), (s * .55, .45, 1), 1.5, .10, 'head'); twig((s * 1.35, .75, 6.75), (s * .5, .6, 1), 1.15, .08, 'body', 1); [egg((s * (1.05 + .3 * k), .55 + .25 * k, 7.0 - .22 * k), (.42, .36, .17), 'omoss', 'body', R3(0, s * 32, 0), 2, .3) for k in range(3)]
    # legs
    for s, sd in ((1, 'p'), (-1, 'n')):
        X = lambda x, y, z: V((s * x, y, z)); egg(X(.98, -.25, 2.25), (.80, .85, 1.10), 'f2', 'leg_' + sd, sub=3)
        for i in range(4):
            for k in range(11): a = (k + .5 * (i % 2)) / 11 * math.tau; q = (.86, .82, .68, .5)[i]; feather(X(.98 + q * math.cos(a) * .95, -.25 + q * math.sin(a), 2.75 - i * .42), (math.cos(a) * .12 * s, math.sin(a) * .12, -1), (s * math.cos(a), math.sin(a), .2), .82, .50, ('cr2', 'cr1', 'f3')[(k + i) % 3], 'leg_' + sd, bend=-.05)
        rod([X(1.0, -.25, 1.6), X(1.02, -.35, .95), X(1.02, -.42, .42)], [.34, .24, .27], 'leg', 'foot_' + sd, 12)
        for a, L in ((-30, 1.30), (0, 1.5), (30, 1.30), (180, .9)):
            A = math.radians(a); d = V((s * math.sin(A), -math.cos(A), 0)); c = X(1.02, -.45, .36); rod([c, c + d * L * .35 + V((0, 0, .16)), c + d * L * .72 + V((0, 0, -.04)), c + d * L * .88 + V((0, 0, -.12))], [.23, .22, .19, .17], 'leg', 'toe_' + sd, 9); rod([c + d * L * .84 + V((0, 0, -.06)), c + d * (L * 1.05) + V((0, 0, .04)), c + d * (L * 1.28) + V((0, 0, -.12)), c + d * (L * 1.40) + V((0, 0, -.34))], [.15, .15, .09, .01], 'claw', 'toe_' + sd, 9)
        # wings
        Xv = lambda v: V((s * v.x, v.y, v.z)); arm, fore, hand = 'arm_' + sd, 'fore_' + sd, 'hand_' + sd; P = [Xv(q) for q in (S0, E0, W0, T0)]
        rod([P[0], P[1]], [.62, .46], 'f1', arm, 10); rod([P[1], P[2]], [.48, .36], 'f1', fore, 10); rod([P[2], P[2].lerp(P[3], .5)], [.38, .16], 'f1', hand, 10)
        for q, r, b in ((P[1], .52, fore), (P[2], .42, hand)): egg(q, r, 'f1', b, sub=2)
        f = V((0, -1, 0))
        for k in range(10): t = k / 9; a = math.radians(-6 - 76 * (1 - t) ** 1.15); p = P[2].lerp(P[3], .06 + .55 * t) + V((0, .10 + .035 * k, -.05)); feather(p, (s * math.cos(a), 0, math.sin(a)), f, 4.9 - 1.1 * abs(t - .62), .86, ('f4', 'f1')[k % 2], hand, 'dkf', bend=.03, th=.07, blunt=.9)          # the long finger feathers
        for k in range(9): t = k / 8; feather(P[1].lerp(P[2], .02 + .95 * t) + V((0, .14 + .03 * k, -.05)), (s * (.02 + .22 * t), 0, -1), f, 3.75 + .25 * t, .80, ('f1', 'f2')[k % 2], fore, 'cr2', bend=.03, th=.07, blunt=.95)
        for k in range(6): t = k / 5; feather(P[0].lerp(P[1], .12 + .85 * t) + V((0, .16 + .03 * k, -.05)), (s * -.04, .05, -1), f, 3.1 + .5 * t, .78, ('f2', 'f1')[k % 2], arm, 'cr2', bend=.03, th=.07, blunt=.95)
        for row, (L, w, dz, m1, m2) in enumerate(((2.15, .72, -.02, 'f2', 'f3'), (1.25, .62, .16, 'f3', 'cr1'))):       # shorter feathers over them, front and back
            for side in (-1, 1):
                for A_, B_, b, n in ((P[0], P[1], arm, 5), (P[1], P[2], fore, 7), (P[2], P[2].lerp(P[3], .62), hand, 6)):
                    for k in range(n): t = (k + .5) / n; e = .10 + (.55 * t if b == hand else .12 * t if b == fore else -.04); feather(A_.lerp(B_, t) + V((0, side * (.30 + .10 * row), dz)), (s * e, side * .05, -1 + (.35 * t if b == hand else 0)), (0, side, .12), L * (1.05 - .15 * (b == hand) * t), w, (m1, 'f1')[k % 2] if side > 0 else (m1, m2)[k % 2], b, m2 if side < 0 else 'f3', bend=-.02, th=.05)
        rod([P[0] + V((0, -.42, .30)), P[1] + V((0, -.36, .34))], [.20, .20], 'f3', arm, 8); rod([P[1] + V((0, -.36, .34)), P[2] + V((0, -.30, .30))], [.20, .17], 'f3', fore, 8); rod([P[2] + V((0, -.30, .30)), P[2].lerp(P[3], .55) + V((0, -.12, .20))], [.17, .05], 'f3', hand, 8)
        for q, r, b in ((P[1].lerp(P[2], .5), .24, fore), (P[2].lerp(P[3], .16), .18, hand)): R.crescent(q + V((0, -.52, -.55)), (0, -1, 0), r * 1.3, 'omoon', b, .05)
    # cracks of angry light, running up from the claw that holds the Heartglow
    def crack(pts, w, bone):
        q = [V(pts[0])]
        for a, b in zip(pts, pts[1:]): a, b = V(a), V(b); [q.append(a.lerp(b, k / 3) + V((rn.uniform(-.11, .11), 0, rn.uniform(-.06, .06))) * (k < 3)) for k in (1, 2, 3)]
        n = len(q); rod(q, [1.55 * w * (1 - .75 * i / (n - 1)) for i in range(n)], 'crack', bone, 6, False)
    fy = lambda x, z: BC.y - BR.y * math.sqrt(max(0, 1 - (x / BR.x) ** 2 - ((z - BC.z) / BR.z) ** 2)) - .27
    fp = lambda *L: [(x, fy(x, z), z) for x, z in L]
    crack(fp((.75, 2.6), (.50, 3.5), (.82, 4.3), (.40, 5.1), (.70, 5.9)), .085, 'body'); crack(fp((.82, 4.3), (1.25, 4.9), (1.20, 5.6)), .055, 'body'); crack(fp((.50, 3.5), (-.15, 4.0), (-.40, 4.9), (-.95, 5.4)), .065, 'body'); crack(fp((-.40, 4.9), (-.15, 5.7)), .045, 'body')
    crack([(1.02, -1.10, 1.1), (1.15, -1.20, 1.9), (.85, -1.22, 2.6)], .08, 'leg_p')
    crack([(2.3, -.30, 6.75), (3.3, -.28, 6.95), (4.1, -.22, 7.45)], .07, 'arm_p'); crack([(4.4, -.22, 7.45), (5.4, -.26, 7.2), (6.5, -.24, 7.55)], .06, 'fore_p')
    for n in ('eye', 'opupil', 'owhite', 'beak', 'claw', 'eyer'):
        if n in MM: MM[n].node_tree.nodes['Principled BSDF'].inputs['Roughness'].default_value = .16 if n != 'beak' else .3
    X = lambda v, s: (s * v.x, v.y, v.z); B = [('root', (0, 0, 0), (0, 0, 1.2), None), ('body', (0, .3, 2.6), (0, .3, 5.0), 'root'), ('head', (0, .15, 6.9), (0, .15, 8.6), 'body'), ('jaw', (0, -1.5, 7.62), (0, -1.95, 7.4), 'head'), ('tail', (0, 1.3, 2.9), (0, 2.6, 1.6), 'body')]
    for s, sd in ((1, 'p'), (-1, 'n')):
        nr = V((s * .30, -1, .02)).normalized(); E = V((s * .76, -1.44, 8.02)); B += [('pup_' + sd, E, E + nr * .5, 'head'), ('lid_' + sd, (s * .76, -1.46, 8.02), (s * .76, -1.46, 8.6), 'head'), ('bup_' + sd, (s * .5, -1.6, 8.5), (s * .62, -1.5, 9.2), 'head'), ('brow_' + sd, (s * .2, -1.7, 8.4), (s * 1.6, -1.2, 9.0), 'bup_' + sd), ('leg_' + sd, (s * .98, -.1, 2.9), (s * 1.0, -.25, 1.6), 'root'), ('foot_' + sd, (s * 1.0, -.25, 1.6), (s * 1.02, -.42, .42), 'leg_' + sd), ('toe_' + sd, (s * 1.02, -.42, .42), (s * 1.02, -1.4, .3), 'foot_' + sd),
              ('arm_' + sd, X(S0, s), X(E0, s), 'body'), ('fore_' + sd, X(E0, s), X(W0, s), 'arm_' + sd), ('hand_' + sd, X(W0, s), X(T0, s), 'fore_' + sd)]
    return finish('GreatOwl', B)
def mood(name):
    from kit import hexcol
    for k, (c, e, st) in MOOD[name].items():
        for m in bpy.data.materials:
            if m.name.split('.')[0].endswith(k) and m.node_tree: b = m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value = hexcol(c); b.inputs['Emission Color'].default_value = hexcol(e); b.inputs['Emission Strength'].default_value = st

def wings(ax=0, ay=0, az=0, fx=0, fy=0, fz=0, hx=0, hy=0, hz=0):
    """The same for both wings. y+ = down, z+ = forward (towards what she looks at), x = twist (feathers forward +)."""
    o = {}
    for s, sd in ((1, 'p'), (-1, 'n')): o['arm_' + sd] = ('w', ax, s * ay, -s * az); o['fore_' + sd] = ('w', fx, s * fy, -s * fz); o['hand_' + sd] = ('w', hx, s * hy, -s * hz)
    return o
def face(lid=0, brow=0, jaw=0, soft=0): return {'bup_p': ('loc', 0, soft * 3.4, 0), 'bup_n': ('loc', 0, soft * 3.4, 0), 'pup_p': ('loc', 0, soft, 0), 'pup_n': ('loc', 0, soft, 0), 'lid_p': ('w', -lid, 0, 0), 'lid_n': ('w', -lid, 0, 0), 'brow_p': ('w', 0, -brow, 0), 'brow_n': ('w', 0, brow, 0), 'jaw': ('w', jaw, 0, 0)}
def owl_actions(arm):
    S = lambda f, n, k=1, o=0: math.sin(math.tau * k * f / n + o); w3 = lambda x=0, y=0, z=0: ('w', x, y, z); up = lambda z, y=0: ('loc', 0, z, y)
    mantle = lambda f, n: {**wings(0, 1 + 2 * S(f, n), 26, 0, 17 + 2 * S(f, n, 1, -.6), 20, 0, 6 + 3 * S(f, n, 1, -1.2), 14), **face(0, 6, 0), 'body': w3(3 + 1 * S(f, n)), 'root': up(.05 * S(f, n)), 'head': w3(2, 0, 5 * S(f, n, 1, 1)), 'tail': w3(3 * S(f, n))}
    action(arm, 'Idle', 80, {f: mantle(f, 80) for f in range(0, 81, 10)})
    wide = {**wings(0, -24, 6, 0, -10, 6, 0, 4, 4), **face(-4, -4, 34), 'body': w3(-8), 'root': up(.25), 'head': w3(10), 'tail': w3(10)}
    action(arm, 'Screech', 50, {0: mantle(0, 80), 10: {**mantle(0, 80), **wings(0, 2, 44, 0, 8, 34, 0, 4, 22), 'body': w3(16), 'root': up(0), 'head': w3(12)}, 18: wide, 24: {**wide, 'head': w3(6, 5, 0)}, 32: {**wide, 'head': w3(10, -5, 0)}, 50: mantle(0, 80)}, loop=False)
    cloak = lambda f, n: {**wings(0, 4, 62, 0, 4, 58, 0, 48, 26), **face(0, 8, 0), 'body': w3(10 + S(f, n)), 'root': up(.04 + .04 * S(f, n)), 'head': w3(8, 0, 14 * S(f, n)), 'tail': w3(0)}
    action(arm, 'Cloak', 80, {f: cloak(f, 80) for f in range(0, 81, 10)})      # wings folded round herself: the moon goes out
    rest = lambda f, n: {**wings(0, 16, -74, 0, 6, 146, 0, 66, -40), **face(4, -24, 0, .125), 'body': w3(0 + 1 * S(f, n)), 'root': up(.08 + .05 * S(f, n)), 'head': w3(4 + 1.5 * S(f, n), 8 * S(f, n, 1, .8), 0), 'tail': w3(0)}
    r = {f: rest(f, 120) for f in range(0, 121, 10)}; r[63] = {**rest(63, 120), **face(74, -24, 0, .125)}; r[60] = rest(60, 120); r[67] = rest(67, 120); action(arm, 'Calm', 120, r)      # wings folded back, soft brows
    action(arm, 'Shoot', 40, {0: mantle(0, 80), 12: {**wide, **wings(0, -34, -22, 0, -12, -10, 0, 0, -10), **face(0, -6, 10), 'body': w3(-12)}, 18: {**wings(0, 4, 58, 0, 4, 40, 0, 2, 34), **face(0, -6, 26), 'body': w3(16), 'root': up(0), 'head': w3(4)}, 26: {**wings(0, 5, 54, 0, 5, 38, 0, 3, 30), **face(0, -4, 8), 'body': w3(13), 'head': w3(4)}, 40: mantle(0, 80)}, loop=False)
    action(arm, 'Stomp', 44, {0: mantle(0, 80), 14: {**wide, 'root': up(3.2), 'leg_p': w3(-42), 'leg_n': w3(-42), 'body': w3(-10)}, 20: {**wide, 'root': up(3.6), 'leg_p': w3(-50), 'leg_n': w3(-50), 'body': w3(-6)}, 25: {**mantle(0, 80), **wings(0, -30, 20, 0, -14, 14, 0, -8, 8), 'root': up(0), 'body': w3(16), 'head': w3(6)}, 32: {**mantle(0, 80), 'root': up(0), 'body': w3(10)}, 44: mantle(0, 80)}, loop=False)
    def fly(f, n, a=1.0, pitch=62): q, q2, q3 = S(f, n, 1, .3), S(f, n, 1, -.5), S(f, n, 1, -1.2); return {**wings(0, -8 - 34 * a * q, 4, 0, 6 - 22 * a * q2, 2, 0, 8 - 26 * a * q3, 0), **face(0, -4, 0), 'root': up(-.45 * a * S(f, n, 1, -.9)), 'body': w3(pitch), 'head': w3(-pitch * .86), 'tail': w3(-18 + 6 * q2), 'leg_p': w3(70), 'leg_n': w3(70), 'toe_p': w3(40), 'toe_n': w3(40)}
    action(arm, 'Fly', 32, {f: fly(f, 32) for f in range(0, 33, 4)}); action(arm, 'Glide', 60, {f: fly(f, 60, .16) for f in range(0, 61, 10)})
    action(arm, 'Dive', 24, {f: {**fly(f, 24, .06, 74), **wings(0, 46 + 2 * S(f, 24), 4, 0, 22, 0, 0, 14 + 3 * S(f, 24, 2), 0)} for f in range(0, 25, 4)})
    action(arm, 'Fall', 48, {f: {**wings(0, -52 + 6 * S(f, 48), 24, 0, -26 + 8 * S(f, 48, 1, 1), 12, 0, -20 + 12 * S(f, 48, 2), 8), **face(40, -24, 6, .125), 'body': w3(-58, 6 * S(f, 48)), 'head': w3(-26, 0, 8 * S(f, 48)), 'tail': w3(22), 'leg_p': w3(-30 + 6 * S(f, 48)), 'leg_n': w3(-22 - 6 * S(f, 48))} for f in range(0, 49, 6)})

def build_clamp():
    """Earth's Heartglow with the Greys' machine round it, cracked. Origin in the middle, 1.5 m across. Three clamps on their own bones: break them off one at a time."""
    MM.clear(); PARTS.clear(); egg((0, 0, 0), (.62, .62, .74), 'hg', 'glow', sub=2, smooth=False); B = [('glow', (0, 0, 0), (0, 0, .5), None)]
    for k in range(3):
        a = math.radians(90 + k * 120); d = V((math.cos(a), math.sin(a), 0)); s = V((-d.y, d.x, 0)); b = 'clamp%d' % (k + 1); B.append((b, d * .75, d * 1.1, None)); arc = lambda q, r: d * math.cos(q) * r + V((0, 0, 1)) * math.sin(q) * r * 1.15
        rod([arc(math.radians(q), .80) for q in range(-62, 63, 15)], [.09, .13, .15, .16, .17, .16, .15, .13, .09], 'cm1', b, 8); rod([arc(math.radians(q), .92) for q in range(-34, 35, 17)], .07, 'cm2', b, 6); box(d * .98, (.30, .42, .46), 'cm2', b, R3(0, 0, math.degrees(a)), .06); disc(d * 1.12, d, .13, .06, 'cml', b, 14)
        for q in (-62, 62): rod([arc(math.radians(q), .82), arc(math.radians(q * 1.06), .56)], [.08, .015], 'cm2', b, 6)
        for sg in (-1, 1): rod([d * .95 + s * .2 * sg, d * 1.02 + s * .45 * sg + V((0, 0, .1 * sg)), d * .80 + s * .62 * sg + V((0, 0, .22 * sg))], .035, 'cml', b, 5)
    return finish('HeartglowClamp', B)

if __name__ == '__main__':
    from export_table import material_table
    out = sys.argv[-1]; T = {}
    for name, bf, af in (('GreatOwl', build, owl_actions), ('HeartglowClamp', build_clamp, None)):
        reset()
        for a in list(bpy.data.actions): bpy.data.actions.remove(a)
        arm, mesh = bf()
        if af: af(arm)
        else: action(arm, 'Still', 2, {0: {}, 2: {}})
        export_fbx(os.path.join(out, name + '.fbx'), arm, mesh)
        for e in material_table(mesh): T.setdefault(e['name'], e)
        print('EXPORTED', name, tri_count([mesh]), [round(v, 1) for v in mesh.dimensions], [a.name for a in bpy.data.actions])
    json.dump({'materials': list(T.values()), 'moods': {k: {'GreatOwl_' + n: {'colour': c, 'glow': e, 'strength': s} for n, (c, e, s) in v.items()} for k, v in MOOD.items()}}, open(os.path.join(out, 'GreatOwl_Materials.json'), 'w'), indent=1)
