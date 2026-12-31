# The wave dolphins (fix-list-dec-28.md, number 6): they jump through the wall of the giant wave and swim beside Nyx in level 2.
# Usage: python3 rig_dolphin.py <Art/Characters folder>   writes WaveDolphin.fbx (3 m) and WaveDolphinBaby.fbx (1.9 m, a starfish on its head), adds Dolphin_* to CharacterMaterials.json.
# Faces Blender -Y like Flex and Nyx. Origin in the middle of the body. Moves: Swim, Glide, Leap (once: up, over, down), Happy (chatters, for the goodbye).
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh, rig_echo as E
from mathutils import Vector, Matrix
from kit import reset
from rig_common import *
V = Vector; T = math.tau
# One tone for each part (the cartoon look, P, Dec 31, 2026)
COL = {'back': '#1668b8', 'back2': '#1f7fcb', 'side': '#2fa9de', 'side2': '#48bde8', 'belly': '#fff3df', 'belly2': '#ffe6d0', 'foam': '#f4feff', 'curl': '#7dfff0', 'eye': '#ffffff', 'iris': '#5a3bd0', 'pup': '#140c2c', 'line': '#12427e', 'blush': '#ff9fb4', 'mouth': '#a8324f', 'star': '#ff8a3c', 'star2': '#ffb45e'}
GLOW = {'curl': .7, 'foam': .12, 'eye': .12}
def use(s): E.PRE = 'Dolphin_'; E.S = s; E.MM.clear(); E.PARTS.clear(); E.COL.clear(); E.COL.update(COL); E.GLOW.clear(); E.GLOW.update(GLOW)
SEC = [(-1.36, .10, .085, .03), (-1.31, .15, .15, .05), (-1.23, .225, .24, .075), (-1.10, .30, .325, .085), (-.92, .355, .39, .07), (-.68, .40, .435, .045), (-.38, .43, .46, .02), (-.05, .43, .455, .0), (.28, .385, .415, .0), (.58, .305, .335, .005), (.84, .215, .25, .015), (1.06, .135, .18, .025), (1.24, .075, .125, .03), (1.38, .05, .07, .03)]
def at(y):
    for a, b in zip(SEC, SEC[1:]):
        if a[0] <= y <= b[0]: k = (y - a[0]) / (b[0] - a[0]); return [a[i] + (b[i] - a[i]) * k for i in (1, 2, 3)]
    return list(SEC[0 if y < 0 else -1][1:])
def surf(y, a, out=1.0):          # a: 0 = her left side (+x), 90 = back, -90 = belly
    w, h, z = at(y); return V((math.cos(a) * w * out, y, z + math.sin(a) * h * out))
BN = [('head', -1.4, -.62), ('chest', -.62, -.12), ('mid', -.12, .38), ('tail1', .38, .84), ('tail2', .84, 1.26), ('fluke', 1.26, 1.8)]
def wy(y):
    c = [(-.98, 'head'), (-.40, 'chest'), (.12, 'mid'), (.62, 'tail1'), (1.06, 'tail2'), (1.40, 'fluke')]
    if y <= c[0][0]: return {'head': 1}
    for (a, n), (b, m) in zip(c, c[1:]):
        if y <= b: k = (y - a) / (b - a); return {q: w for q, w in ((n, 1 - k), (m, k)) if w > .01}
    return {'fluke': 1}
def fin(P, n, bone, tip='foam', th=.05, m=('back', 'back2')):
    """A curved fin from a list of (front point, back point) rows, the last rows white like foam."""
    n = V(n).normalized(); bm = bmesh.new(); R = []
    for i, (a, b) in enumerate(P):
        a, b = V(a), V(b); t = i / (len(P) - 1); h = th * (1 - .85 * t); R.append([bm.verts.new(q) for q in (a, a.lerp(b, .35) + n * h, a.lerp(b, .75) + n * h * .6, b, a.lerp(b, .75) - n * h * .6, a.lerp(b, .35) - n * h)])
    for i, (a, b) in enumerate(zip(R, R[1:])):
        for k in range(6): f = bm.faces.new((a[k], a[(k + 1) % 6], b[(k + 1) % 6], b[k])); f.material_index = 2 if i >= len(R) - 3 else 0
    bm.faces.new(R[0]); bm.faces.new(R[-1]); vs = [v.co.copy() for v in bm.verts]; return E.put('fin', bm, (*m, tip), bone if isinstance(bone, str) else [bone(v) for v in vs])
def curl(y, a, r, s, turns=1.55):
    """A wave curl on the side, drawn as a glowing ribbon lying on the skin."""
    P = []
    for i in range(23):
        t = i / 22; q = r * (1 - .86 * t); an = -t * turns * T + 2.6; P.append((y + math.cos(an) * q, a + math.sin(an) * q * 2.3))
    P = [(y + r * 2.05, a - r * 2.5), (y + r * 1.45, a - r * 2.45), (y + r * .7, a - r * 2.4)] + [p for p in reversed([(y + math.cos(q) * r, a + math.sin(q) * r * 2.3) for q in (3.1, 3.7, 4.3)])] + P; pts = [V((p.x * s, p.y, p.z)) for p in (surf(yy, aa, 1.012) for yy, aa in P)]
    n = [V((p.x, 0, p.z)).normalized() for p in pts]; bm = bmesh.new(); L = []
    for i, p in enumerate(pts):
        d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized(); w = d.cross(n[i]).normalized() * (.030 * min(1, .25 + i * .22) * (1 - .55 * i / len(pts))); L.append((bm.verts.new(p + w), bm.verts.new(p - w)))
    for a_, b_ in zip(L, L[1:]): bm.faces.new((a_[0], a_[1], b_[1], b_[0]) if s > 0 else (a_[0], b_[0], b_[1], a_[1]))
    vs = [v.co.copy() for v in bm.verts]; E.put('curl', bm, 'curl', [wy(v.y) for v in vs], recalc=False)
def build(baby=False):
    use(.64 if baby else 1.0); n = 18; bm = bmesh.new(); R = []
    for y, w, h, z in SEC: R.append([bm.verts.new((math.cos(a) * w, y, z + math.sin(a) * h * (1.0 if math.sin(a) > 0 else .94))) for a in [k / n * T for k in range(n)]])
    for i, (a, b) in enumerate(zip(R, R[1:])):
        for k in range(n):
            f = bm.faces.new((a[k], a[(k + 1) % n], b[(k + 1) % n], b[k])); el = math.degrees(math.sin((k + .5) / n * T)) / 57.3; y = (SEC[i][0] + SEC[i + 1][0]) / 2; cut = -.30 + .30 * max(0, y - .1); top = .42 + .22 * math.sin(y * 2.4 + .6); g = 0
            f.material_index = (4 + g) if el < cut else (0 + g) if el > top else (2 + g)
    bm.faces.new(R[0][::-1]); bm.faces.new(R[-1]); vs = [v.co.copy() for v in bm.verts]; E.put('body', bm, ('back', 'back2', 'side', 'side2', 'belly', 'belly2'), [wy(v.y) for v in vs])
    y1 = (0, 1, 0); Z = (0, 0, 1)          # beak: upper and lower, smiling
    E.loft([(V((0, -1.24, .045)), .17, .11), (V((0, -1.36, .035)), .135, .075), (V((0, -1.52, .03)), .105, .055), (V((0, -1.64, .035)), .075, .042), (V((0, -1.70, .04)), .03, .02)], ('side', 'side2'), 'head', n=10); E.loft([(V((0, -1.20, -.075)), .165, .075), (V((0, -1.36, -.065)), .125, .055), (V((0, -1.52, -.05)), .092, .042), (V((0, -1.62, -.035)), .06, .030), (V((0, -1.67, -.025)), .02, .014)], ('belly', 'belly2'), 'jaw', n=10); E.egg((0, -1.36, -.018), (.105, .22, .028), 'mouth', 'jaw', sub=1)
    k = 1.22 if baby else 1.0
    for s in (1, -1):
        X = lambda v: V((v[0] * s, v[1], v[2])); pts = [X(surf(-1.30, -.45, 1.02)), X(surf(-1.20, -.30, 1.015)), X(surf(-1.10, -.12, 1.012)), X(surf(-1.02, .09, 1.012))]; E.loft([(p, .013 * w, .013 * w) for p, w in zip(pts, (.7, 1.1, 1.0, .4))], 'line', 'head', n=5)          # the end of the smile
        e = X(surf(-1.055, .30, .93)); q = Matrix.Rotation(math.radians(27 * s), 3, 'Z'); E.egg(e, (.075 * k, .115 * k, .135 * k), 'line', 'head', rot=q); E.egg(e + X((.028, -.012, .004)), (.070 * k, .100 * k, .120 * k), 'eye', 'head', rot=q, sub=3); E.egg(e + X((.066 * k, -.032, .002)), (.042 * k, .068 * k, .084 * k), 'iris', 'head', rot=q); E.egg(e + X((.092 * k, -.040, .0)), (.022 * k, .044 * k, .056 * k), 'pup', 'head', rot=q); E.egg(e + X((.104 * k, -.062, .034)), (.012, .018 * k, .022 * k), 'eye', 'head', rot=q, sub=1)
        E.egg(X(surf(-.93, -.12, .985)), (.022, .058, .040), 'blush', 'head', rot=Matrix.Rotation(math.radians(12 * s), 3, 'Z'), sub=1)
        sd = 'p' if s > 0 else 'n'; f0 = surf(-.60, -.62, .9); rows = []          # flippers
        for t in (0, .2, .42, .64, .84, 1): c = V((f0.x + .62 * t, f0.y + .10 * t + .46 * t * t, f0.z - .30 * t - .06 * t * t)); w = .36 * (1 - t) ** .6 + .03; rows.append((X(c + V((0, -w * .5, 0))), X(c + V((0, w * .5, 0)))))
        fin(rows, X((.35, 0, 1)), 'flip_' + sd, th=.045); rows = []          # tail
        for t in (0, .18, .40, .62, .82, 1): c = V((.66 * t, 1.44 + .30 * t * t + .02, .035 + .03 * t)); w = .30 * (1 - t) ** .62 + .02; rows.append((X(c + V((0, -w * .55, 0))), X(c + V((0, w * .45, 0)))))
        fin(rows, Z, 'fluke', th=.05); curl(-.30, .16, .23, s); curl(.40, .20, .13, s, 1.3)
    rows = []
    for t in (0, .2, .42, .64, .84, 1): c = V((0, -.02 + .16 * t + .34 * t * t, .42 + .50 * t - .06 * t * t)); w = .46 * (1 - t) ** .62 + .03; rows.append((c + V((0, -w * .5, 0)), c + V((0, w * .5, 0))))
    fin(rows, (1, 0, 0), lambda v: wy(v.y * .6), th=.055)
    E.egg((0, -.78, .478), (.035, .05, .02), 'line', 'head', sub=1)
    if baby:          # a starfish that came along for the ride
        c = V((.12, -1.00, .475)); up = V((.32, -.38, 1)).normalized(); M = up.to_track_quat('Z', 'Y').to_matrix(); E.egg(c, (.085, .085, .045), 'star2', 'head', rot=M, sub=1)
        for i in range(5): a = i / 5 * T; d = M @ V((math.cos(a), math.sin(a), 0)); E.loft([(c + d * .03, .055, .036), (c + d * .13 - up * .004, .040, .026), (c + d * .215 - up * .03, .012, .010)], ('star', 'star2'), 'head', n=6, up=up)
    B = [('root', (0, 0, 0), (0, 0, .3), None), ('chest', (0, -.12, 0), (0, -.62, .04), 'root'), ('head', (0, -.62, .04), (0, -1.4, .04), 'chest'), ('jaw', (0, -1.18, -.06), (0, -1.66, -.03), 'head'), ('mid', (0, -.12, 0), (0, .38, 0), 'root'), ('tail1', (0, .38, 0), (0, .84, .01), 'mid'), ('tail2', (0, .84, .01), (0, 1.26, .03), 'tail1'), ('fluke', (0, 1.26, .03), (0, 1.75, .03), 'tail2')]
    for s, sd in ((1, 'p'), (-1, 'n')): f = surf(-.60, -.62, .9); B.append(('flip_' + sd, (f.x * s, f.y, f.z), ((f.x + .6) * s, f.y + .4, f.z - .3), 'chest'))
    arm = make_armature('DolphinRig', [(a, V(h) * E.S, V(t) * E.S, p) for a, h, t, p in B])
    for o, b in E.PARTS:
        if isinstance(b, str): skin(o, arm, rigid=b)
        else:
            g = {}
            for i, w in enumerate(b):
                for bn, x in w.items(): g.setdefault(bn, o.vertex_groups.get(bn) or o.vertex_groups.new(name=bn)).add([i], x, 'REPLACE')
    m = join([o for o, _ in E.PARTS], 'WaveDolphinBaby' if baby else 'WaveDolphin'); bind(m, arm)
    for p in m.data.polygons: p.use_smooth = False
    return arm, m
def pose(ph=0, amp=1.0, arch=0, flip=0, jaw=0, head=0, roll=0, z=0, pitch=0):
    """ph: where the swimming wave is (degrees); arch > 0: nose and tail down, as at the top of a jump; pitch > 0: nose up."""
    w = lambda o, a: a * amp * math.sin(math.radians(ph + o)); d = {'root': ('w', -pitch, roll, 0), 'chest': ('w', arch * .30 + w(180, 3), 0, 0), 'head': ('w', arch * .30 + w(150, 4) - head, 0, 0), 'mid': ('w', -arch * .25 + w(0, 6), 0, 0), 'tail1': ('w', -arch * .30 + w(-45, 11), 0, 0), 'tail2': ('w', -arch * .30 + w(-85, 15), 0, 0), 'fluke': ('w', -arch * .30 + w(-130, 24), 0, 0), 'jaw': ('w', jaw, 0, 0)}
    for s, sd in ((1, 'p'), (-1, 'n')): d['flip_' + sd] = ('w', 0, (flip + w(60, 6)) * s, -flip * .3 * s)
    return d
def actions(arm):
    A = lambda *a, **k: action(arm, *a, **k); A('Swim', 24, {f: pose(f * 15) for f in range(0, 25, 3)}); A('Glide', 48, {f: pose(f * 7.5, .28, flip=-8) for f in range(0, 49, 6)})
    A('Leap', 40, {0: pose(0, 1, 0, pitch=20), 6: pose(90, .6, -26, 20, pitch=52), 14: pose(120, .3, 10, -22, 14, pitch=26), 20: pose(150, .2, 48, -34, 20, pitch=0), 28: pose(180, .2, 44, -10, 6, pitch=-34), 34: pose(230, .5, 10, 24, pitch=-54), 40: pose(300, 1, 0, 8, pitch=-30)}, loop=False)
    A('Happy', 36, {f: pose(f * 10, .5, flip=-26 if f % 12 < 6 else 18, jaw=24 if f % 6 == 3 else 4, head=2 + (6 if f % 12 < 6 else -4), pitch=26) for f in range(0, 37, 3)})
if __name__ == '__main__':
    from export_table import material_table
    out = sys.argv[-1]; tab = os.path.join(out, 'CharacterMaterials.json'); TB = json.load(open(tab)); TB['materials'] = [m for m in TB['materials'] if not m['name'].startswith('Dolphin_')]
    for baby in (False, True):
        reset(); [bpy.data.actions.remove(a) for a in list(bpy.data.actions)]; arm, mesh = build(baby); actions(arm); export_fbx(os.path.join(out, mesh.name + '.fbx'), arm, mesh); print('EXPORTED', mesh.name, tri_count([mesh]), len(mesh.data.materials), [round(v, 2) for v in mesh.dimensions])
        known = {m['name'] for m in TB['materials']}; TB['materials'] += [m for m in material_table(mesh) if m['name'] not in known]
    json.dump(TB, open(tab, 'w'), indent=1)
