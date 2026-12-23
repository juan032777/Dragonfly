# The four big creatures of the Earth open world (Dec 23): the Captain's walking machine, the stone giant, the giant frog, the Elder pike.
# Usage: python3 rig_giants.py <folder>   writes Walker.fbx, StoneGiant.fbx, GiantFrog.fbx, ElderPike.fbx and Giants_Materials.json.
# Metres, feet at 0, facing Blender -Y (Unity +Z) like the other characters. Rigid parts on bones; frog belly and pike body bend.
import sys, os, math, json, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix, noise
from kit import reset, mat
from rig_common import *
V = Vector
COL = {'hull': '#b3bfb7', 'hull2': '#87968f', 'dk': '#39464b', 'dk2': '#262f35', 'blk': '#14121e', 'steel': '#8c9a9c', 'pink': '#ff6fb0', 'glass': '#cfe9e4', 'seat': '#6d5f80', 'worn': '#8a6a55',
       'rock': '#8b8f97', 'rock2': '#767b86', 'rock3': '#9fa2a6', 'rockdk': '#4c515e', 'moss': '#6f9a4c', 'moss2': '#8bb25a', 'moon': '#a9e4ff', 'eyeblue': '#7fd4ff', 'vine': '#4c7a44', 'leafp': '#8d6cc0', 'leafb': '#5f7fc8', 'bark': '#5b4a48', 'capp': '#c97fb0', 'temple': '#c9c6ba',
       'frog': '#5f9148', 'frogdk': '#4a7a43', 'froglt': '#8db55c', 'belly': '#e2dcae', 'mouth': '#a8485a', 'mouthdk': '#5e2436', 'tongue': '#e0788a', 'gold': '#f0b93c', 'pupil': '#101014', 'white': '#fbfaf2', 'pad': '#3f8a55', 'petal': '#f4a3c4', 'petal2': '#ffd7e6', 'lampy': '#ffd879', 'lampb': '#86d8ff', 'lampp': '#ff9ad0', 'wood': '#8a5f3c',
       'pike': '#5b7048', 'pikedk': '#3c5137', 'pikelt': '#a9b568', 'pikeb': '#d9d2a4', 'fin': '#b9703f', 'fin2': '#5e3428', 'tooth': '#f3ecd2', 'eyey': '#ffd23c', 'weed': '#5c8a3c', 'barn': '#cfc6b4', 'rope': '#cbb892', 'iron': '#5c5f66'}
GLOW = {'pink': ('#ff4f9e', 1.6), 'moon': ('#8fdcff', 1.7), 'eyeblue': ('#6fd0ff', 1.3), 'lampy': ('#ffc44d', 1.7), 'lampb': ('#5cc8ff', 1.7), 'lampp': ('#ff6fc0', 1.7), 'eyey': ('#ffb400', .8), 'gold': ('#c98a10', .12)}
MM, PARTS = {}, []
def M(n):
    if n not in MM:
        if n == 'glass': MM[n] = mat(n, COL[n], rough=.05, alpha=.13, coat=.0, emit='#bfe8df', emit_str=.05)
        elif n in GLOW: MM[n] = mat(n, COL[n], rough=.25, emit=GLOW[n][0], emit_str=GLOW[n][1], coat=0)
        else: MM[n] = mat(n, COL[n], coat=0, metal=.25 if n in ('steel', 'dk', 'dk2', 'iron') else 0, rough=.18 if n in ('blk', 'pupil') else .38 if n in ('hull', 'hull2', 'steel', 'dk', 'frog', 'frogdk', 'froglt', 'pike', 'pikedk', 'pikelt', 'pikeb', 'tongue', 'mouth') else .8)
    return MM[n]
def put(name, bm, mats, bone, smooth=True, fn=None):
    """fn(centre, normal) -> material name for each face, or mats = one name."""
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.normal_update(); names = [mats] if isinstance(mats, str) else list(mats)
    if fn:
        names = []
        for f in bm.faces:
            m = fn(f.calc_center_median(), f.normal)
            if m not in names: names.append(m)
            f.material_index = names.index(m)
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    for m in names: me.materials.append(M(m))
    for p in me.polygons: p.use_smooth = smooth
    o = bpy.data.objects.new(name, me); bpy.context.collection.objects.link(o); PARTS.append((o, bone)); return o
def frame(d, up=(0, 0, 1)):
    d = V(d).normalized(); s = d.cross(V(up)); s = s.normalized() if s.length > 1e-4 else V((1, 0, 0)); return s, s.cross(d), d
def loft(pts, m, bone, n=14, up=(0, 0, 1), smooth=True, sq=1.0, fn=None):
    """pts = [(centre, half width, half height)]; sq < 1 = boxier."""
    bm = bmesh.new(); R = []; C = [V(p[0]) for p in pts]; pw = lambda c: math.copysign(abs(c) ** sq, c)
    for i, (c, w, h) in enumerate(pts):
        s, u, _ = frame(C[min(i + 1, len(C) - 1)] - C[max(i - 1, 0)], up); R.append([bm.verts.new(V(c) + s * pw(math.cos(a)) * w + u * pw(math.sin(a)) * h) for a in [(k + .5) / n * math.tau for k in range(n)]])
    for a, b in zip(R, R[1:]):
        for k in range(n): bm.faces.new((a[k], a[(k + 1) % n], b[(k + 1) % n], b[k]))
    bm.faces.new(R[0][::-1]); bm.faces.new(R[-1]); return put('loft', bm, m, bone, smooth, fn)
def rod(pts, r, m, bone, n=8, smooth=True): rs = r if hasattr(r, '__len__') else [r] * len(pts); return loft([(p, q, q) for p, q in zip(pts, rs)], m, bone, n, up=(.13, .2, 1), smooth=smooth)
def egg(c, r, m, bone, rot=None, sub=3, j=0.0, smooth=True, fn=None, fr=1.4):
    bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=sub, radius=1); r = (r, r, r) if not hasattr(r, '__len__') else r
    if j:
        for v in bm.verts: v.co *= 1 + j * noise.noise(v.co * fr + V(c) * 3.1)
    bmesh.ops.transform(bm, matrix=Matrix.Translation(c) @ (rot.to_4x4() if rot else Matrix()) @ Matrix.Diagonal((*r, 1)), verts=bm.verts); return put('egg', bm, m, bone, smooth, fn)
def box(c, size, m, bone, rot=None, bev=.06, smooth=False, fn=None, seg=1):
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); bmesh.ops.scale(bm, vec=size, verts=bm.verts)
    if bev: bmesh.ops.bevel(bm, geom=list(bm.edges), offset=min(bev, min(size) * .45), segments=seg, affect='EDGES', profile=.5)
    bmesh.ops.transform(bm, matrix=Matrix.Translation(c) @ (rot.to_4x4() if rot else Matrix()), verts=bm.verts); return put('box', bm, m, bone, smooth, fn)
def disc(c, nrm, r, h, m, bone, n=18, r2=None, smooth=False):
    s, u, d = frame(nrm, (.1, .2, 1)); bm = bmesh.new(); r2 = r if r2 is None else r2; A = [bm.verts.new(V(c) + (s * math.cos(a) + u * math.sin(a)) * r) for a in [k / n * math.tau for k in range(n)]]; B = [bm.verts.new(V(c) + d * h + (s * math.cos(a) + u * math.sin(a)) * r2) for a in [k / n * math.tau for k in range(n)]]
    for k in range(n): bm.faces.new((A[k], A[(k + 1) % n], B[(k + 1) % n], B[k]))
    bm.faces.new(A[::-1]); bm.faces.new(B); return put('disc', bm, m, bone, smooth)
def ring(c, nrm, r, t, m, bone, n=28, k=8, squash=1.0):
    s, u, d = frame(nrm, (.1, .2, 1)); bm = bmesh.new(); R = [[bm.verts.new(V(c) + (s * math.cos(a) + u * math.sin(a)) * (r + t * math.cos(b)) + d * t * squash * math.sin(b)) for b in [j / k * math.tau for j in range(k)]] for a in [i / n * math.tau for i in range(n)]]
    for i in range(n):
        for j in range(k): bm.faces.new((R[i][j], R[i][(j + 1) % k], R[(i + 1) % n][(j + 1) % k], R[(i + 1) % n][j]))
    return put('ring', bm, m, bone)
def almond(c, size, rot, m, bone, side):
    """Round at the inner end, pointed at the outer end."""
    bm = bmesh.new(); R = []
    for i in range(19):
        t = i / 9 - 1; r = max(.004, 1 - t * t) ** .72 * (1 - .32 * t); R.append([bm.verts.new(V(c) + rot @ V((side * t * size[0], math.cos(a) * r * size[1], math.sin(a) * r * size[2]))) for a in [k / 24 * math.tau for k in range(24)]])
    for a, b in zip(R, R[1:]):
        for k in range(24): bm.faces.new((a[k], a[(k + 1) % 24], b[(k + 1) % 24], b[k]))
    bm.faces.new(R[0][::-1]); bm.faces.new(R[-1]); return put('almond', bm, m, bone)
def crescent(c, nrm, r, m, bone, h=.12, up=(0, 0, 1), cut=.62):
    """A flat moon standing on a surface."""
    s, u, d = frame(nrm, up); bm = bmesh.new(); O = [(math.cos(a) * r, math.sin(a) * r) for a in [math.radians(50 + 260 * k / 20) for k in range(21)]]; x0 = O[0][0]; I = [(x0 * 1.0 + (x - x0) * cut * .55 if 0 else x * .72 + r * .28 * 1.0, y * .80) for x, y in O]; I[0] = O[0]; I[-1] = O[-1]
    T = [[bm.verts.new(V(c) + s * x + u * y + d * q) for x, y in L] for L in (O, I) for q in (0, h)]; o0, o1, i0, i1 = T
    for k in range(20): bm.faces.new((o1[k], o1[k + 1], i1[k + 1], i1[k])); bm.faces.new((o0[k], o0[k + 1], o1[k + 1], o1[k])); bm.faces.new((i0[k], i1[k], i1[k + 1], i0[k + 1]))
    return put('moon', bm, m, bone, False)
R3 = lambda x=0, y=0, z=0: Matrix.Rotation(math.radians(z), 3, 'Z') @ Matrix.Rotation(math.radians(y), 3, 'Y') @ Matrix.Rotation(math.radians(x), 3, 'X')
def finish(name, bones, soft=None):
    arm = make_armature(name + 'Rig', bones)
    for o, b in PARTS:
        if callable(b): skin(o, arm, candidates=b, falloff=2.2)
        else: skin(o, arm, rigid=b)
    mesh = join([o for o, _ in PARTS], name); bind(mesh, arm)
    for m in mesh.data.materials: m.name = name + '_' + m.name.split('.')[0]
    return arm, mesh

# ================================================================ 1. the Captain's walking machine, 6.6 m to the top of the dome
HIP, KNEE, ANK, FOOT = V((1.30, .10, 4.05)), V((1.80, -1.00, 2.95)), V((1.85, .85, 1.45)), V((1.85, .05, .42))
SHO, ELB, WRI = V((2.05, -.25, 5.15)), V((3.15, .15, 4.35)), V((3.05, -1.70, 3.75))
def build_walker():
    MM.clear(); PARTS.clear(); rnd = random.Random(3); D = V((0, -.15, 5.75))
    # the pod: a Grey's face on a round belly, like the moth ship
    hull = lambda c, n: 'dk' if c.z < 4.02 else 'hull2' if c.z < 4.45 else 'hull'
    loft([((0, 1.75, 4.95), .55, .5), ((0, 1.62, 4.95), 1.05, .88), ((0, 1.1, 4.95), 1.62, 1.18), ((0, .3, 4.92), 1.88, 1.30), ((0, -.6, 4.88), 1.86, 1.28), ((0, -1.35, 4.82), 1.55, 1.10), ((0, -1.82, 4.78), 1.02, .82), ((0, -1.98, 4.76), .45, .42)], 'hull', 'body', 28, fn=hull, sq=.80, smooth=False)
    for s in (-1, 1):
        r = R3(0, s * 27, s * 28); c = V((s * .98, -1.60, 5.02)); almond(c, (.74, .30, .40), r, 'dk', 'body', s); almond(c + V((s * .02, -.10, .01)), (.64, .28, .315), r, 'blk', 'body', s); almond(c + V((s * .02, -.335, -.03)), (.30, .07, .085), r, 'pink', 'body', s)
        loft([((s * .30, -2.02, 5.02), .10, .07), ((s * .85, -1.98, 5.42), .15, .09), ((s * 1.45, -1.52, 5.68), .13, .08), ((s * 1.85, -.85, 5.80), .03, .03)], 'dk', 'body', 6, smooth=False)      # angry brow
        for k in range(3): box((s * 1.86, -.30 + k * .32, 4.62), (.16, .14, .55), 'dk2', 'body', R3(0, s * 12, 0), .03)      # side vents
        disc((s * 1.68, .95, 5.1), (s, .35, .05), .34, .16, 'dk', 'body'); disc((s * 1.80, 1.0, 5.1), (s, .35, .05), .22, .08, 'pink', 'body')
        rod([(s * .75, 1.05, 5.95), (s * .95, 1.35, 6.9), (s * 1.3, 1.35, 7.55)], [.07, .05, .035], 'dk', 'body', 6); egg((s * 1.32, 1.34, 7.62), .13, 'pink', 'body', sub=2)
        rod([(s * .55, 1.55, 5.55), (s * .60, 2.15, 5.75), (s * .62, 2.35, 6.35)], [.17, .19, .16], 'steel', 'body', 10); disc((s * .62, 2.35, 6.32), (0, 0, 1), .20, .16, 'dk2', 'body', 12)
    box((0, -1.96, 4.32), (1.35, .34, .40), 'dk2', 'jaw', R3(-14), .10); box((0, -2.10, 4.32), (1.12, .16, .10), 'pink', 'jaw', R3(-14), .02); [box((x, -2.13, 4.32), (.07, .20, .36), 'steel', 'jaw', R3(-14), .02) for x in (-.45, -.15, .15, .45)]      # the stitched grin
    for a in range(0, 360, 30): q = math.radians(a); disc((math.cos(q) * 1.36, -.15 + math.sin(q) * 1.36, 5.83), (0, 0, 1), .06, .05, 'steel', 'body', 6)
    prof = [(1.62, 1.05, .88, 4.95), (1.1, 1.62, 1.18, 4.95), (.3, 1.88, 1.30, 4.92), (-.6, 1.86, 1.28, 4.88), (-1.35, 1.55, 1.10, 4.82)]
    def band(y, g=.035, w=.07, m='dk'):
        for a, b in zip(prof, prof[1:]):
            if y <= a[0] and y >= b[0]: t = (a[0] - y) / (a[0] - b[0]); W_, H_, Z_ = [a[k] + (b[k] - a[k]) * t for k in (1, 2, 3)]; loft([((0, y + w, Z_), W_ + g - .03, H_ + g - .03), ((0, y + w * .5, Z_), W_ + g, H_ + g), ((0, y - w * .5, Z_), W_ + g, H_ + g), ((0, y - w, Z_), W_ + g - .03, H_ + g - .03)], m, 'body', 28, sq=.80, smooth=False)
    band(.62); band(-.98, .03, .05); band(1.38, .04, .10)
    for s in (-1, 1):
        box((s * 1.80, -.62, 5.02), (.22, .95, .80), 'hull2', 'body', R3(0, s * 6, s * -10), .10); box((s * 1.93, -.62, 5.02), (.10, .62, .48), 'hull', 'body', R3(0, s * 6, s * -10), .05); [disc((s * 1.92, -.62 + y, 5.02 + z), (s, 0, 0), .045, .05, 'dk', 'body', 6) for y in (-.38, .38) for z in (-.30, .30)]      # side armour
        box((s * .62, -1.42, 5.68), (.95, .75, .16), 'hull2', 'body', R3(-24, s * 14, s * 16), .06); box((s * 1.02, -1.66, 4.30), (.62, .30, .42), 'hull2', 'body', R3(-24, 0, s * 26), .09)      # brow plate, jowls
        box((s * .95, 1.42, 4.55), (.8, .34, .62), 'dk', 'body', R3(12, 0, s * -24), .10); [box((s * .95 + (k - 1) * .2, 1.60, 4.55), (.08, .14, .46), 'dk2', 'body', R3(12, 0, s * -24), .02) for k in range(3)]
    box((0, -1.72, 5.62), (.34, .62, .20), 'dk', 'body', R3(-32), .06); box((0, 1.74, 5.05), (.95, .34, .95), 'dk', 'body', None, .14); disc((0, 1.90, 5.05), (0, 1, 0), .34, .10, 'steel', 'body', 16); disc((0, 1.99, 5.05), (0, 1, 0), .25, .06, 'pink', 'body', 16)      # the glowing core on its back: the weak spot
    # cockpit: the Captain stands in it, waist deep
    ring((0, -.15, 5.80), (0, 0, 1), 1.30, .16, 'dk', 'body', 32, 8, .8); disc((0, -.15, 5.55), (0, 0, 1), 1.24, .10, 'dk2', 'body', 24); box((0, .62, 6.0), (.85, .24, 1.0), 'seat', 'body', R3(-8), .10); box((0, -.92, 5.95), (1.1, .34, .32), 'dk', 'body', R3(-25), .06); [box((x, -.90, 6.12), (.10, .10, .08), 'pink' if k % 2 else 'hull', 'body', R3(-25), .02) for k, x in enumerate((-.38, -.19, 0, .19, .38))]
    for s in (-1, 1): rod([(s * .42, -.78, 6.08), (s * .42, -.66, 6.36)], .035, 'steel', 'body', 6); egg((s * .42, -.65, 6.40), .075, 'dk2', 'body', sub=2)
    egg((0, -.15, 5.84), (1.27, 1.27, 1.42), 'glass', 'dome', sub=3); rod([(math.cos(t) * 1.29, -.15, 5.84 + math.sin(t) * 1.44) for t in [math.pi * k / 14 for k in range(15)]], .055, 'steel', 'dome', 6); disc((0, -.15, 7.22), (0, 0, 1), .22, .12, 'dk', 'dome', 12); egg((0, -.15, 7.40), .10, 'pink', 'dome', sub=2)
    box((0, 0, 3.92), (2.0, 1.5, .55), 'dk', 'hips', None, .18); disc((0, 0, 4.1), (0, 0, 1), .85, .3, 'dk2', 'hips'); disc((0, -.76, 3.92), (0, -1, 0), .22, .06, 'pink', 'hips')
    # somebody keeps score: a dragonfly, crossed out
    q = R3(0, 0, 90); c = V((-1.90, .28, 5.02)); [box(c + V((-.015, y, z)), (.03, a, b), 'worn', 'body', R3(t, -8, 0), 0) for y, z, a, b, t in ((0, 0, .06, .46, 0), (.17, .07, .30, .07, 14), (-.17, .07, .30, .07, -14), (.15, -.04, .26, .06, -10), (-.15, -.04, .26, .06, 10))]; box(c + V((-.03, 0, 0)), (.03, .72, .05), 'pink', 'body', R3(42, -8, 0), 0)
    for s, sd in ((1, 'p'), (-1, 'n')):
        X = lambda v: V((v[0] * s, v[1], v[2])); N = V((s, 0, 0))
        def plate(a, b, w, h, off, bone, m='hull'):
            a, b = V(a), V(b); t = frame(b - a, N); loft([(X(a.lerp(b, k)) + X(off), w * q, h * q) for k, q in ((.10, .55), (.22, .95), (.55, 1.0), (.82, .80), (.95, .40))], m, bone, 10, up=N, sq=.55, smooth=False, fn=lambda c, n: 'hull2' if n.dot(N) < -.3 else m); p, q_ = X(a.lerp(b, .60)) + X(off), X(a.lerp(b, .68)) + X(off); loft([(p, w * .97, h * .97), (q_, w * .92, h * .92)], 'dk', bone, 10, up=N, sq=.55, smooth=False); [disc(X(a.lerp(b, k)) + X(off) + N * (h * .96), N, .04, .05, 'dk2', bone, 6) for k in (.3, .48)]
        def joint(p, r, bone, w=.42): egg(X(p), (w * .9, r, r), 'dk', bone, sub=3); disc(X(p) + N * w * .72, N, r * .72, .10, 'steel', bone); disc(X(p) + N * (w * .72 + .10), N, r * .42, .05, 'pink', bone, 14)
        # leg
        joint(HIP, .56, 'thigh_' + sd, .55); rod([X(HIP), X(KNEE)], [.30, .24], 'dk', 'thigh_' + sd, 10); plate(HIP, KNEE, .52, .44, (.12, -.06, .10), 'thigh_' + sd)
        joint(KNEE, .40, 'shin_' + sd); rod([X(KNEE), X(ANK)], [.22, .17], 'dk', 'shin_' + sd, 10); plate(KNEE, ANK, .40, .36, (.08, -.04, .10), 'shin_' + sd); box(X(KNEE + V((.02, -.42, .06))), (.50, .24, .62), 'hull', 'shin_' + sd, R3(24), .10)
        rod([X(HIP.lerp(KNEE, .5) + V((-.12, .36, -.05))), X(KNEE.lerp(ANK, .55) + V((-.12, -.02, .22)))], [.07, .10], 'steel', 'shin_' + sd, 8)
        joint(ANK, .32, 'foot_' + sd, .36); rod([X(ANK), X(FOOT)], [.19, .22], 'dk', 'foot_' + sd, 10); plate(ANK, FOOT, .30, .30, (.05, .06, .02), 'foot_' + sd, 'hull2'); egg(X(FOOT), (.46, .46, .34), 'dk', 'foot_' + sd)
        for a, L in ((-30, 1.15), (0, 1.35), (30, 1.15), (180, .85)):
            d = V((math.sin(math.radians(a)), -math.cos(math.radians(a)), 0)); A = FOOT + V((0, 0, -.06)); d = X(d); loft([(X(A) + d * .2, .22, .20), (X(A) + d * L * .6 + V((0, 0, .02)), .24, .20), (X(A) + d * L * .95 + V((0, 0, -.12)), .20, .14)], 'hull2', 'foot_' + sd, 8, sq=.6, smooth=False); loft([(X(A) + d * L * .9 + V((0, 0, -.08)), .17, .15), (X(A) + d * (L + .22) + V((0, 0, -.18)), .11, .10), (X(A) + d * (L + .42) + V((0, 0, -.33)), .03, .02)], 'dk2', 'foot_' + sd, 8)
        # arm
        joint(SHO, .46, 'arm_' + sd, .40); box(X(SHO + V((.20, 0, .34))), (.95, 1.20, .30), 'hull', 'arm_' + sd, R3(0, s * 20, 0), .12, seg=2); box(X(SHO + V((.42, 0, .10))), (.72, 1.05, .26), 'hull2', 'arm_' + sd, R3(0, s * 38, 0), .10); box(X(SHO + V((.14, 0, .52))), (.5, .16, .10), 'pink' if s > 0 else 'dk', 'arm_' + sd, R3(0, s * 20, 0), .03); rod([X(SHO), X(ELB)], [.24, .19], 'dk', 'arm_' + sd, 10); plate(SHO, ELB, .32, .30, (.06, .02, -.02), 'arm_' + sd, 'hull2'); joint(ELB, .32, 'fore_' + sd, .34)
    # his right: the grabbing claw (throws rocks)
    X = lambda v: V((-v[0], v[1], v[2])); d = (WRI - ELB).normalized(); dx = X(d); W = X(WRI)
    loft([(X(ELB) + dx * .2, .24, .24), (X(ELB) + dx * .5, .40, .38), (X(ELB) + dx * 1.2, .46, .44), (X(ELB) + dx * 1.65, .36, .34)], 'hull', 'fore_n', 12, sq=.55, smooth=False); ring(W - dx * .12, dx, .36, .10, 'dk', 'fore_n', 18, 6); egg(W + dx * .12, .36, 'dk', 'hand', sub=3); disc(W + dx * .40, dx, .18, .06, 'pink', 'hand', 14)
    s_, u_, _ = frame(dx)
    for k in range(4):
        a = math.radians(45 + 90 * k); o = s_ * math.cos(a) + u_ * math.sin(a); P0, P1, P2, P3 = W + dx * .15 + o * .28, W + dx * .55 + o * .78, W + dx * 1.12 + o * .74, W + dx * 1.50 + o * .30; bn = 'claw%d' % k
        loft([(P0, .15, .15), (P1, .20, .17), (P2, .16, .14)], 'hull2', bn, 8, sq=.7); loft([(P2 - (P2 - P1) * .15, .15, .13), (P2.lerp(P3, .5), .11, .10), (P3, .02, .02)], 'dk2', bn, 8); egg(P1, .17, 'dk', bn, sub=2)
    # his left: the pink blaster
    A, B = ELB, WRI; loft([(A + d * .1, .30, .30), (A + d * .35, .50, .46), (A + d * 1.1, .52, .48), (A + d * 1.5, .42, .40), (A + d * 1.7, .34, .34)], 'hull', 'fore_p', 12, sq=.55, smooth=False); s_, u_, _ = frame(d); box(A + d * .8 + u_ * .52, (.26, .75, .22), 'dk', 'fore_p', d.to_track_quat('-Y', 'Z').to_matrix(), .05); [disc(A + d * (.62 + .22 * k) + u_ * .60, u_, .07, .06, 'pink', 'fore_p', 8) for k in range(3)]
    for k in range(3): a = math.radians(90 + 120 * k); o = (s_ * math.cos(a) + u_ * math.sin(a)) * .19; rod([B - d * .1 + o, B + d * .95 + o], .125, 'steel', 'barrel', 12); disc(B + d * .95 + o, d, .14, .06, 'dk2', 'barrel', 12); disc(B + d * 1.0 + o, d, .085, .03, 'pink', 'barrel', 10)
    for t, r in ((.0, .36), (.5, .34)): disc(B + d * t, d, r, .12, 'dk', 'barrel', 18)
    B_ = [('root', (0, 0, 0), (0, 0, .5), None), ('hips', (0, 0, 3.9), (0, 0, 4.3), 'root'), ('body', (0, 0, 4.3), (0, 0, 5.6), 'hips'), ('jaw', (0, -1.6, 4.45), (0, -2.1, 4.3), 'body'), ('dome', (0, 1.0, 5.8), (0, 1.0, 6.6), 'body'), ('seat', (0, -.12, 4.95), (0, -.12, 5.4), 'body')]
    for s, sd in ((1, 'p'), (-1, 'n')): X = lambda v: (v[0] * s, v[1], v[2]); B_ += [('thigh_' + sd, X(HIP), X(KNEE), 'hips'), ('shin_' + sd, X(KNEE), X(ANK), 'thigh_' + sd), ('foot_' + sd, X(ANK), X(FOOT), 'shin_' + sd), ('arm_' + sd, X(SHO), X(ELB), 'body'), ('fore_' + sd, X(ELB), X(WRI), 'arm_' + sd)]
    B_ += [('barrel', tuple(WRI), tuple(WRI + d), 'fore_p'), ('hand', tuple(W), tuple(W + dx * .5), 'fore_n')]; s_, u_, _ = frame(dx)
    for k in range(4): a = math.radians(45 + 90 * k); o = s_ * math.cos(a) + u_ * math.sin(a); B_.append(('claw%d' % k, tuple(W + dx * .15 + o * .28), tuple(W + dx * 1.1 + o * .74), 'hand'))
    return finish('Walker', B_)

W0 = {}
def walker_actions(arm):
    T = math.tau; S = lambda f, n, k=1, o=0: math.sin(T * k * f / n + o); C4 = lambda a: {}
    grip = lambda a: {'claw%d' % k: ('w', *[a * q for q in GR[k]]) for k in range(4)}
    A = ELB; d = (WRI - ELB).normalized(); dx = V((-d.x, d.y, d.z)); s_, u_, _ = frame(dx); GR = [tuple(dx.cross(s_ * math.cos(math.radians(45 + 90 * k)) + u_ * math.sin(math.radians(45 + 90 * k)))) for k in range(4)]
    idle = lambda f, n: {'body': ('w', 1.5 * S(f, n), 0, 2.5 * S(f, n, 1, 1)), 'root': ('loc', 0, -.05 * (1 + S(f, n, 2)), 0), 'arm_p': ('w', 3 * S(f, n), 0, 0), 'arm_n': ('w', 3 * S(f, n, 1, 1), 0, 0), **grip(8 * S(f, n, 2))}
    action(arm, 'Idle', 80, {f: idle(f, 80) for f in range(0, 81, 10)})
    def st(f, n, a): p, q = S(f, n), S(f, n, 1, math.pi / 2); return {'root': ('loc', .16 * p, -.16 * abs(p) + .05, 0), 'hips': ('w', 0, 3 * p, 5 * q), 'body': ('w', 3, -3 * p, -6 * q), 'thigh_p': ('w', a * q, 0, 0), 'thigh_n': ('w', -a * q, 0, 0), 'shin_p': ('w', -a * .9 * q + 18 * max(0, p), 0, 0), 'shin_n': ('w', a * .9 * q + 18 * max(0, -p), 0, 0), 'foot_p': ('w', a * .2 * q - 34 * max(0, p), 0, 0), 'foot_n': ('w', -a * .2 * q - 34 * max(0, -p), 0, 0), 'arm_p': ('w', -9 * q, 0, 0), 'arm_n': ('w', 9 * q, 0, 0)}
    action(arm, 'Walk', 40, {f: st(f, 40, 26) for f in range(0, 41, 5)})
    z = idle(0, 80); up = {'arm_n': ('w', -118, 0, 0), 'fore_n': ('w', -20, 0, 0), 'body': ('w', -14, 0, 12), **grip(-26)}; dn = {'arm_n': ('w', 26, 0, 10), 'fore_n': ('w', 34, 0, 0), 'body': ('w', 20, 0, -10), 'root': ('loc', 0, -.2, 0), **grip(-26)}; th = {'arm_n': ('w', -46, 0, 0), 'fore_n': ('w', 16, 0, 0), 'body': ('w', 16, 0, -14), **grip(24)}
    action(arm, 'Throw', 60, {0: z, 12: dn, 18: {**dn, **grip(6)}, 32: {**up, **grip(6)}, 38: {**up, **grip(6)}, 43: th, 60: z}, loop=False)      # rock in hand at 18, lets go at 42
    sh = lambda k: {'arm_p': ('w', -12 - 5 * (k % 2), 0, 0), 'fore_p': ('w', -8 - 5 * (k % 2), 0, 0), 'body': ('w', 2 - 3 * (k % 2), 0, -8), 'barrel': ('w', *[60 * k * q for q in d]), 'jaw': ('w', -8, 0, 0)}
    action(arm, 'Shoot', 48, {0: z, **{10 + 4 * k: sh(k) for k in range(8)}, 48: z}, loop=False)
    action(arm, 'Stomp', 44, {0: z, 14: {'thigh_p': ('w', -52, 0, 0), 'shin_p': ('w', 34, 0, 0), 'body': ('w', -8, 8, 0), 'root': ('loc', -.35, 0, 0), 'hips': ('w', 0, 7, 0)}, 20: {'thigh_p': ('w', -52, 0, 0), 'shin_p': ('w', 34, 0, 0), 'body': ('w', -8, 8, 0), 'root': ('loc', -.35, 0, 0), 'hips': ('w', 0, 7, 0)}, 25: {'body': ('w', 10, 0, 0), 'root': ('loc', 0, -.35, 0), 'arm_p': ('w', -16, 0, 0), 'arm_n': ('w', -16, 0, 0)}, 44: z}, loop=False)      # lands at 25
    action(arm, 'Hit', 40, {0: z, 6: {'body': ('w', -20, 10, 14), 'root': ('loc', 0, 0, 0), 'arm_p': ('w', -40, 0, 0), 'arm_n': ('w', -46, 0, 0), 'thigh_p': ('w', 12, 0, 0), 'shin_p': ('w', -10, 0, 0), 'jaw': ('w', 20, 0, 0)}, 18: {'body': ('w', -8, -8, -8), 'arm_p': ('w', -20, 0, 0)}, 40: z}, loop=False)
    dk = {'root': ('loc', .5, -1.35, 0), 'hips': ('w', 8, 14, 0), 'body': ('w', 16, 12, 6), 'thigh_p': ('w', -36, 0, 0), 'shin_p': ('w', 62, 0, 0), 'foot_p': ('w', -26, 0, 0), 'thigh_n': ('w', -44, 0, 0), 'shin_n': ('w', 70, 0, 0), 'foot_n': ('w', -24, 0, 0), 'arm_p': ('w', 24, 0, 0), 'arm_n': ('w', 20, 0, 0), 'fore_n': ('w', 18, 0, 0), 'jaw': ('w', 14, 0, 0), **grip(-14)}
    action(arm, 'Broken', 60, {0: z, 10: {'body': ('w', -14, -10, 0), 'arm_p': ('w', -50, 0, 0), 'arm_n': ('w', -30, 0, 0)}, 26: dk, 32: {**dk, 'root': ('loc', .5, -1.22, 0)}, 38: dk, 60: dk}, loop=False)      # a leg gives way: stays down so Nyx can pull the dome off

# ================================================================ 2. the stone giant, 23 m: asleep under the temple, a piece of it still on his head
def stone(c, size, bone, rot=None, seed=0, moss=.60, amp=.10, cuts=3, cols=('rock', 'rock2', 'rock3'), bev=.22, mossy='moss'):
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); bmesh.ops.scale(bm, vec=size, verts=bm.verts); m = min(size); bmesh.ops.bevel(bm, geom=list(bm.edges), offset=m * bev, segments=1, affect='EDGES', profile=.5); bmesh.ops.subdivide_edges(bm, edges=[e for e in bm.edges if e.calc_length() > m * .35], cuts=cuts, use_grid_fill=True); o = V((seed * 7.3, seed * 3.1, seed * 1.7))
    for v in bm.verts: q = v.co / max(1.2, m) * 1.15 + o; v.co += v.co.normalized() * m * amp * (noise.noise(q) * 1.6 + .5 * noise.noise(q * 2.7))
    bmesh.ops.transform(bm, matrix=Matrix.Translation(c) @ (rot.to_4x4() if rot else Matrix()), verts=bm.verts); bmesh.ops.triangulate(bm, faces=bm.faces)
    def fn(p, n):
        k = noise.noise(p * .55 + o)
        if moss and n.z > moss - .22 * k: return mossy if k < .15 else 'moss2'
        k = noise.noise(p * .8 + o * 2); return cols[2] if k > .22 else cols[1] if k < -.12 else cols[0]
    return put('stone', bm, 'rock', bone, False, fn)
def vine(p, L, bone, seed=0, sway=.35):
    r = random.Random(seed); P = [V(p) + V((math.sin(k * 1.3 + seed) * sway * k / 5, math.cos(k * 1.1 + seed) * sway * k / 5, -L * k / 5)) for k in range(6)]; rod(P, [.07, .07, .06, .05, .04, .02], 'vine', bone, 4, False)
    for k in range(int(L * 1.6)): t = r.random(); i = min(4, int(t * 5)); q = P[i].lerp(P[i + 1], t * 5 - i); egg(q + V((r.uniform(-.14, .14), r.uniform(-.14, .14), 0)), (.20, .08, .16), r.choice(['moss', 'moss2', 'vine']), bone, R3(0, 0, r.uniform(0, 180)), 1, smooth=False)
def tree(p, h, col, bone, seed=0):
    p = V(p); r = random.Random(seed); rod([p, p + V((.12, 0, h * .4)), p + V((-.05, .1, h * .75))], [h * .07, h * .055, h * .03], 'bark', bone, 6, False)
    for k in range(4): a = k * 2.1 + seed; egg(p + V((math.cos(a) * h * .20 * (k > 0), math.sin(a) * h * .20 * (k > 0), h * (.95 if k == 0 else .74 + .06 * k))), h * (.30 if k == 0 else .24), col, bone, sub=2, j=.35, smooth=False)
def column(p, h, bone, rot=None, r=.30, broken=False):
    q = rot or Matrix.Identity(3); p = V(p); u = q @ V((0, 0, 1)); disc(p, u, r * 1.5, .22, 'temple', bone, 10); disc(p + u * .22, u, r, h, 'temple', bone, 10, r * .88)
    if not broken: disc(p + u * (h + .22), u, r * 1.05, .22, 'temple', bone, 10, r * 1.5)
    else: egg(p + u * (h + .2), (r * .85, r * .85, .22), 'temple', bone, sub=1, j=.4, smooth=False)
for _k in range(4): COL['moon%d' % _k] = COL['moon']; GLOW['moon%d' % _k] = GLOW['moon']
def build_giant():
    MM.clear(); PARTS.clear(); rnd = random.Random(5)
    for s, sd in ((1, 'p'), (-1, 'n')):
        X = lambda x, y, z: V((x * s, y, z)); k = 3 if s > 0 else 11
        stone(X(2.9, -.7, 1.0), (3.5, 4.6, 2.0), 'foot_' + sd, None, k); [stone(X(1.9 + 1.0 * i, -3.2, .72), (.95, 1.5, 1.35), 'foot_' + sd, R3(0, 0, s * (6 - 6 * i)), k + i + 20, cuts=1) for i in range(3)]
        stone(X(2.9, .1, 3.7), (2.6, 2.7, 3.9), 'shin_' + sd, R3(0, s * 3, 0), k + 1); stone(X(2.8, -.55, 5.9), (2.5, 2.6, 1.9), 'shin_' + sd, None, k + 2, moss=.5); stone(X(2.6, .1, 7.9), (3.1, 3.2, 3.5), 'thigh_' + sd, R3(0, s * -5, 0), k + 3)
        stone(X(5.9, .1, 16.4), (4.3, 4.8, 3.8), 'arm_' + sd, R3(0, s * 10, 0), k + 4, moss=.42); stone(X(6.9, 0, 13.2), (2.5, 2.8, 4.0), 'arm_' + sd, R3(0, s * -7, 0), k + 5); stone(X(7.3, .1, 11.2), (2.3, 2.4, 1.5), 'fore_' + sd, None, k + 6)
        stone(X(7.4, -.6, 8.9), (3.3, 3.5, 4.4), 'fore_' + sd, R3(-9, 0, 0), k + 7); [stone(X(7.4, -.62 + .02 * i, 7.6 + 2.5 * i), (3.52, 3.72, .50), 'fore_' + sd, R3(-9, 0, 0), k + 8 + i, cols=('temple',) * 3, moss=.8, amp=.05, cuts=1) for i in range(2)]      # old temple bands on his arms
        stone(X(7.4, -1.35, 5.7), (3.1, 2.6, 2.3), 'hand_' + sd, None, k + 10)
        for i in range(4): x = 6.25 + .78 * i; q = R3(-10, s * (6 - 4 * i), 0); stone(X(x, -1.75, 3.95 - .12 * (i in (1, 2))), (.72, .85, 1.5), 'hand_' + sd, q, k + 30 + i, cuts=1, moss=0); stone(X(x + .02, -1.40, 2.65 - .25 * (i in (1, 2))), (.66, .78, 1.35), 'fing_' + sd, R3(16, 0, 0), k + 40 + i, cuts=1, moss=0)
        stone(X(5.75, -2.3, 5.2), (.9, .95, 1.6), 'hand_' + sd, R3(-18, s * -30, 0), k + 50, cuts=1, moss=0)
        for i in range(4): vine(X(5.2 + .9 * i, -2.0 - .2 * (i % 2), 15.2 - .3 * i), 1.8 + .8 * (i % 3), 'arm_' + sd, k + i); vine(X(6.2 + .8 * i, -2.2, 8.2), 1.0 + .5 * (i % 2), 'fore_' + sd, k + 9 + i)
        egg(X(1.12, -3.72, 18.75), (.66, .42, .58), 'rockdk', 'head', sub=3); egg(X(1.12, -3.90, 18.72), (.50, .36, .43), 'eyeblue', 'head', sub=3); egg(X(1.08, -4.17, 18.66), (.21, .12, .25), 'white', 'head', sub=2)
        bm_lid = egg(X(1.12, -3.88, 18.86), (.70, .52, .52), 'rock', 'lids', R3(-6, s * 6, 0), 2, .10, False); stone(X(1.18, -4.05, 19.62), (1.9, .95, .72), 'head', R3(12, s * 9, s * -10), k + 60, moss=.55, cuts=1)      # sleepy lids, kind heavy brows
        stone(X(2.25, -2.2, 18.1), (.9, 1.6, 1.9), 'head', None, k + 61, cuts=2); stone(X(2.55, -1.2, 18.9), (.8, 1.1, 1.5), 'head', R3(0, s * 8, 0), k + 62, cuts=1)      # cheeks, ears
    # the lids only cover the top half of each eye
    stone((0, 0, 9.7), (6.5, 4.2, 2.6), 'root2', None, 71); stone((0, -.1, 12.1), (6.9, 4.9, 3.2), 'body', None, 72); stone((0, .1, 15.1), (9.4, 5.7, 4.5), 'chest', None, 73, moss=.48)
    stone((0, -2.35, 11.4), (3.9, 1.0, 2.4), 'body', R3(-4), 74, cols=('rock3', 'rock', 'rock3')); [stone((x, -2.75, 14.7), (3.7, 1.0, 2.7), 'chest', R3(6, 0, x * -2.5), 75 + (x > 0), cols=('rock3', 'rock', 'rock3')) for x in (-2.0, 2.0)]
    for k in range(9): vine((-2.8 + .7 * k, -2.1, 9.4), 1.5 + .9 * (k % 3) * .6, 'root2', 80 + k)
    # the head: small between big shoulders
    stone((0, -1.6, 18.9), (4.4, 4.0, 3.8), 'head', None, 90, moss=.7); stone((0, -4.12, 18.35), (.95, 1.0, 1.7), 'head', R3(-10), 91, cuts=1, moss=0); stone((0, -2.0, 16.95), (3.9, 3.7, 1.35), 'jaw', None, 92, cuts=2, moss=0); box((0, -3.66, 17.62), (2.5, .5, .13), 'rockdk', 'jaw', None, .03)
    for k in range(13): x = -1.7 + k * .28; y = -3.55 + .35 * abs(x) ** 1.5 * .5; loft([((x, y, 17.1), .22, .18), ((x * 1.02, y - .15, 16.2 - .2 * math.cos(x)), .20, .16), ((x * .9, y - .05, 15.35 - .75 * math.cos(x * .85) + .25 * (k % 2)), .03, .03)], ('moss', 'moss2', 'vine')[k % 3], 'jaw', 6, smooth=False)      # a moss beard
    # the piece of temple he fell asleep under
    disc((0, -1.3, 20.55), (.04, -.05, 1), 2.55, .34, 'temple', 'head', 14, 2.45); disc((0, -1.3, 20.88), (.04, -.05, 1), 2.15, .28, 'temple', 'head', 14, 2.1); tl = R3(3, 2, 0)
    for k in range(7): a = math.radians(-90 + 360 / 7 * k); h = (1.9, 1.9, 1.9, 1.0, 1.9, .6, 1.9)[k]; column((math.cos(a) * 1.75, -1.3 + math.sin(a) * 1.75, 21.1), h, 'head', tl, .20, k in (3, 5))
    for a0, a1 in ((-100, 60), (100, 128), (200, 262)): rod([(math.cos(math.radians(a)) * 1.78 + .12, -1.45 + math.sin(math.radians(a)) * 1.78, 23.42) for a in range(a0, a1 + 1, 13)], .21, 'temple', 'head', 6, False)
    crescent((-.1, -3.18, 24.55), (0, -1, 0), .92, 'moon3', 'head', .26); egg((0, -1.3, 21.45), (.42, .42, .42), 'moon3', 'head', sub=2, smooth=False); disc((0, -1.3, 21.1), (0, 0, 1), .5, .2, 'temple', 'head', 8)
    # moon marks to light: knee, back, shoulder
    for n_, (c, nr, r, bn) in enumerate((((-2.8, -1.98, 5.95), (0, -1, .1), .78, 'shin_n'), ((0, 3.12, 14.9), (0, 1, .1), 1.35, 'chest'), ((5.9, -2.40, 16.6), (0, -1, .15), 1.0, 'arm_p'))):
        c, nr = V(c), V(nr); disc(c - nr * .35, nr, r * 1.42, .42, 'temple', bn, 18); disc(c + nr * .05, nr, r * 1.22, .05, 'rockdk', bn, 18); crescent(c + nr * .08, nr, r * .86, 'moon%d' % n_, bn, .10)
    # the way up: mossy slabs on his right leg, side and back
    way = [((-4.45, -.4, 2.7), 'shin_n', 0), ((-4.4, .9, 4.4), 'shin_n', 0), ((-4.35, -.2, 6.6), 'thigh_n', 0), ((-4.1, 1.0, 8.6), 'thigh_n', 20), ((-3.6, 1.9, 10.4), 'root2', 40), ((-2.3, 2.6, 11.9), 'body', 80), ((-.5, 2.9, 13.0), 'body', 90), ((2.2, 2.9, 14.2), 'chest', 95), ((3.6, 2.7, 16.0), 'chest', 100), ((1.6, 2.6, 17.2), 'chest', 95)]
    for k, (c, bn, a) in enumerate(way): stone(c, (1.6, 2.1, .55), bn, R3(0, 0, a), 100 + k, moss=.35, amp=.05, cuts=1, mossy='moss2')
    column((2.9, 2.55, 10.6), 3.3, 'body', R3(-10, 24, 0), .36, True); column((-3.4, 1.9, 13.6), 2.7, 'chest', R3(-24, -34, 0), .34, True)
    # a little forest on his shoulders, mushrooms, a nest
    for p, h, c, b in (((5.3, .7, 18.1), 3.4, 'leafp', 'arm_p'), ((7.1, .1, 17.6), 2.4, 'leafb', 'arm_p'), ((6.3, -1.3, 17.9), 1.6, 'leafp', 'arm_p'), ((-5.6, .8, 18.1), 2.9, 'leafb', 'arm_n'), ((-7.0, -.5, 17.6), 2.1, 'leafp', 'arm_n'), ((-3.0, 1.5, 17.2), 1.7, 'leafb', 'chest')): tree(p, h, c, b, int(h * 10))
    for p, r, b in (((-5.0, -1.6, 18.0), .42, 'arm_n'), ((-5.6, -1.9, 17.9), .28, 'arm_n'), ((4.4, -1.4, 18.0), .34, 'arm_p'), ((1.9, -3.0, 20.35), .22, 'head')): p = V(p); disc(p, (0, 0, 1), r * .3, r * 1.4, 'white', b, 7, r * .24); egg(p + V((0, 0, r * 1.4)), (r, r, r * .62), 'capp', b, sub=2, smooth=False)
    ring((-1.55, -2.3, 20.75), (0, 0, 1), .42, .16, 'bark', 'head', 12, 5); [egg((-1.55 + .16 * math.cos(a), -2.3 + .16 * math.sin(a), 20.85), (.12, .12, .16), 'lampb' if 0 else 'white', 'head', sub=2) for a in (0, 2.1, 4.2)]
    B = [('root', (0, 0, 0), (0, 0, 2), None), ('root2', (0, 0, 9.3), (0, 0, 11), 'root'), ('body', (0, 0, 10.8), (0, 0, 13.4), 'root2'), ('chest', (0, 0, 13.4), (0, 0, 17), 'body'), ('head', (0, -.6, 17.2), (0, -1.2, 20.5), 'chest'), ('jaw', (0, -.8, 17.5), (0, -3.6, 17.0), 'head'), ('lids', (0, -3.75, 18.8), (0, -4.6, 18.8), 'head')]
    for s, sd in ((1, 'p'), (-1, 'n')): X = lambda x, y, z: (x * s, y, z); B += [('thigh_' + sd, X(2.5, 0, 9.4), X(2.8, -.3, 6.1), 'root2'), ('shin_' + sd, X(2.8, -.2, 6.0), X(2.9, 0, 2.0), 'thigh_' + sd), ('foot_' + sd, X(2.9, .1, 1.9), X(2.9, -2.5, .8), 'shin_' + sd), ('arm_' + sd, X(5.2, 0, 16.4), X(7.2, 0, 11.4), 'chest'), ('fore_' + sd, X(7.2, 0, 11.3), X(7.4, -1.0, 6.9), 'arm_' + sd), ('hand_' + sd, X(7.4, -1.0, 6.8), X(7.4, -1.7, 4.6), 'fore_' + sd), ('fing_' + sd, X(7.4, -1.7, 3.3), X(7.4, -1.3, 2.1), 'hand_' + sd)]
    return finish('StoneGiant', B)

# ================================================================ 3. the giant frog, 9 m: his mouth is a door
def build_frog():
    MM.clear(); PARTS.clear(); rnd = random.Random(8); N3 = lambda p, f=.55, o=0: noise.noise(V(p) * f + V((o, o * 2, 0)))
    skinc = lambda c, n: 'belly' if n.z < -.30 and c.z < 3.3 else 'frogdk' if N3(c) > .20 and n.z > .05 else 'froglt' if N3(c, .8, 5) > .36 else 'frog'
    def half(c, r, plane, up, bone, inner, bulge=0.0):
        """Half an egg with a flat inside: the two halves of the mouth."""
        bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=5, radius=1); c = V(c)
        for v in bm.verts:
            v.co = V((math.copysign(abs(v.co.x) ** .88, v.co.x), v.co.y, v.co.z)); v.co = V((v.co.x * r[0], v.co.y * r[1], v.co.z * r[2])); lim = plane + (-.35 if up else .35) * 0 + .16 * (abs(v.co.x) / r[0]) ** 2.2 * r[2] * .9 - .12 * r[2] * .5      # the mouth line smiles
            if (v.co.z < lim) if up else (v.co.z > lim): v.co.z = lim + (min(1, (lim - v.co.z)) * .02 if up else -min(1, (v.co.z - lim)) * .02)
            v.co += c
        def fn(p, n): return inner if (n.z < -.72 if up else n.z > .72) and (V((p.x / r[0], (p.y - c.y) / r[1], 0)).length < .93) and abs(p.z - c.z - plane) < r[2] * .55 else skinc(p, n)
        return put('half', bm, 'frog', bone, True, fn)
    egg((0, 3.3, 3.35), (4.5, 4.1, 3.35), 'frog', 'body', R3(-14), 4, .05, fn=skinc)
    half((0, -1.35, 4.35), (4.55, 4.15, 2.55), 0, True, 'head', 'mouth'); half((0, -1.35, 4.35), (4.50, 4.10, 2.75), 0, False, 'jaw', 'mouth')
    # lips, and a crooked happy corner
    for up, bn, dz, m in ((1, 'head', .05, 'froglt'), (0, 'jaw', -.10, 'froglt')):
        P = [];
        for k in range(33):
            a = math.pi * k / 32; x = math.cos(a); x = math.copysign(abs(x) ** .88, x) * 4.55; y = -1.35 - math.sin(a) * 4.13; P.append((x, y, 4.35 + .16 * (abs(x) / 4.55) ** 2.2 * 2.3 - .15 + dz))
        rod(P, [.05] + [.17] * 31 + [.05], m, bn, 8)
    # inside: tongue like a red carpet, a dark throat with party lights round it
    loft([((0, 1.2, 4.12), 1.0, .16), ((0, -1.0, 4.28), 1.55, .24), ((0, -3.2, 4.32), 1.70, .24), ((0, -4.6, 4.26), 1.35, .20), ((0, -5.1, 4.16), .5, .08)], 'tongue', 'jaw', 14); loft([((0, .9, 4.33), .06, .03), ((0, -4.4, 4.52), .07, .04)], 'mouth', 'jaw', 6)
    disc((0, -.55, 3.7), (0, -1, 0), 2.35, .12, 'mouthdk', 'body', 24); disc((0, -.70, 3.6), (0, -1, 0), 1.75, .04, 'lampp', 'body', 24); disc((0, -.76, 3.6), (0, -1, 0), 1.5, .04, 'mouthdk', 'body', 24)
    for k in range(9): a = math.radians(8 + 164 * k / 8); egg((math.cos(a) * 2.05, -.85, 3.6 + math.sin(a) * 2.05), .17, ('lampy', 'lampb', 'lampp')[k % 3], 'body', sub=2)
    for k in range(13):      # lights strung under the roof of his mouth
        t = k / 12; x = -3.0 + 6.0 * t; z = 4.22 - .28 * abs(math.sin(t * math.pi * 3)); egg((x, -2.6 - .5 * math.sin(t * math.pi), z), .13, ('lampp', 'lampy', 'lampb')[k % 3], 'head', sub=2)
    rod([(-3.0 + 6.0 * k / 36, -2.6 - .5 * math.sin(k / 36 * math.pi), 4.33 - .28 * abs(math.sin(k / 36 * math.pi * 3))) for k in range(37)], .03, 'mouthdk', 'head', 4)
    for s, sd in ((1, 'p'), (-1, 'n')):
        X = lambda x, y, z: V((x * s, y, z)); E = X(2.45, -1.75, 6.85); q = R3(0, 0, s * 20)
        egg(E + V((0, .25, -.15)), (1.55, 1.55, 1.50), 'frog', 'head', sub=4, fn=lambda c, n: 'frogdk' if n.y > .1 and n.z > .1 else 'frog'); egg(E + q @ V((0, -.42, .08)), (1.20, 1.20, 1.18), 'gold', 'head', sub=4)
        egg(E + q @ V((0, -1.38, .02)), (.62, .26, .40), 'pupil', 'head', q, 3); egg(E + q @ V((s * -.24, -1.60, .20)), (.13, .06, .12), 'white', 'head', q, 2)
        bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=4, radius=1.33); bmesh.ops.bisect_plane(bm, geom=list(bm.verts) + list(bm.edges) + list(bm.faces), plane_co=(0, 0, .20), plane_no=(0, -.10, 1), clear_inner=True); bmesh.ops.transform(bm, matrix=Matrix.Translation(E + q @ V((0, -.42, .08))) @ q.to_4x4(), verts=bm.verts); put('lid', bm, 'froglt', 'lids')      # half-shut, very pleased with himself
        rod([E + q @ V((0, -.42, .08)) + q @ V((math.cos(a) * 1.36, -math.sin(a) * 1.36, .20 + math.sin(a) * -.13)) for a in [math.pi * k / 16 for k in range(17)]], [.03] + [.10] * 15 + [.03], 'frogdk', 'lids', 6)
        egg(X(.55, -5.28, 5.55), (.14, .10, .10), 'mouthdk', 'head', sub=2); egg(X(3.95, .55, 4.35), (1.05, 1.5, 1.35), 'frog', 'body', sub=3, fn=skinc); egg(X(3.35, -3.65, 5.35), (.75, .5, .45), 'froglt', 'head', R3(0, 0, s * 38), 2)
        # arms: small, folded in front like a gentleman
        S_, E_, H_ = X(3.7, .9, 2.7), X(5.35, -.5, 2.0), X(4.35, -3.0, .42); loft([(S_, .95, .95), (S_.lerp(E_, .5), .85, .85), (E_, .66, .66)], 'frog', 'arm_' + sd, 14); egg(E_, .70, 'frog', 'arm_' + sd); loft([(E_, .64, .64), (E_.lerp(H_, .5), .58, .56), (H_, .50, .40)], 'frog', 'arm_' + sd, 14); egg(H_, (.75, .75, .38), 'frog', 'arm_' + sd)
        for k in range(4): a = math.radians(-50 + 32 * k); d = V((math.sin(a) * s, -math.cos(a), 0)); L = 1.25 + .2 * (k in (1, 2)); loft([(H_, .24, .20), (H_ + d * L * .6 + V((0, 0, -.10)), .19, .16), (H_ + d * L + V((0, 0, -.18)), .20, .15)], 'froglt', 'arm_' + sd, 8); egg(H_ + d * (L + .08) + V((0, 0, -.18)), (.31, .31, .22), 'lampy' if 0 else 'froglt', 'arm_' + sd, sub=2)
        egg(X(4.75, 4.0, 2.25), (1.75, 3.0, 2.15), 'frog', 'leg_' + sd, R3(18, 0, s * 12), 4, .04, fn=skinc); loft([(X(5.5, 6.0, .9), .8, .7), (X(6.0, 3.6, .62), .72, .52), (X(5.9, 1.6, .45), .62, .40)], 'frog', 'leg_' + sd, 12)
        for k in range(4): a = math.radians(-34 + 24 * k); H = X(5.9, 1.6, .42); d = V((math.sin(a) * s, -math.cos(a), 0)); L = 1.9 + .3 * (k in (1, 2)); loft([(H, .30, .24), (H + d * L * .6 + V((0, 0, -.08)), .24, .18), (H + d * L + V((0, 0, -.16)), .22, .15)], 'froglt', 'leg_' + sd, 8); egg(H + d * L + V((0, 0, -.16)), (.34, .34, .24), 'froglt', 'leg_' + sd, sub=2)
    for k in range(34):      # warts and moss on his back
        a, b = rnd.uniform(.15, math.pi - .15), rnd.uniform(.25, 1.25); p = V((math.cos(a) * math.cos(b) * 4.4, 3.3 + math.sin(a) * math.cos(b) * 4.0, 3.45 + math.sin(b) * 3.35)); r = rnd.uniform(.14, .38); egg(p, (r, r, r * .75), 'froglt' if k % 3 else 'frogdk', 'body', sub=2)
    for k in range(7): a = rnd.uniform(.4, 2.7); b = rnd.uniform(.7, 1.3); egg((math.cos(a) * math.cos(b) * 4.3, 3.3 + math.sin(a) * math.cos(b) * 3.9, 3.4 + math.sin(b) * 3.3), (rnd.uniform(.6, 1.1), rnd.uniform(.6, 1.0), .28), 'moss', 'body', sub=2, j=.3, smooth=False)
    # his best hat: a lily pad with a pink flower
    c = V((.25, -1.55, 7.55)); q = R3(20, 8, 0); bm = bmesh.new(); O = bm.verts.new((0, 0, .02)); T = [bm.verts.new((math.cos(a) * 1.95, math.sin(a) * 1.95, .20 + .10 * math.sin(a * 5))) for a in [math.radians(18 + 324 * k / 26) for k in range(27)]]; L_ = [bm.verts.new(v.co + V((0, 0, -.14))) for v in T]; O2 = bm.verts.new((0, 0, -.12))
    for k in range(26): bm.faces.new((O, T[k], T[k + 1])); bm.faces.new((O2, L_[k + 1], L_[k])); bm.faces.new((T[k], L_[k], L_[k + 1], T[k + 1]))
    bm.faces.new((O, O2, L_[0], T[0])); bm.faces.new((O, T[-1], L_[-1], O2)); bmesh.ops.transform(bm, matrix=Matrix.Translation(c) @ q.to_4x4(), verts=bm.verts); put('pad', bm, 'pad', 'hat', False)
    for k in range(9): a = math.radians(30 + 300 * k / 8); rod([c + q @ V((0, 0, .06)), c + q @ V((math.cos(a) * 1.75, math.sin(a) * 1.75, .22))], [.05, .02], 'froglt', 'hat', 4, False)
    rod([V((.15, -.9, 6.5)), V((.25, -1.4, 7.5))], [.16, .10], 'pad', 'hat', 7); f = c + q @ V((-.35, -.55, .10))
    for ring_, (n, L, el, m) in enumerate(((9, .95, 14, 'petal2'), (8, .85, 42, 'petal'), (5, .62, 68, 'petal'))):
        for k in range(n): a = math.tau * k / n + ring_ * .35; d = V((math.cos(a) * math.cos(math.radians(el)), math.sin(a) * math.cos(math.radians(el)), math.sin(math.radians(el)))); loft([(f, .06, .03), (f + d * L * .45 + V((0, 0, -.02)), .22, .06), (f + d * L * .8 + V((0, 0, .05)), .15, .05), (f + d * L + V((0, 0, .12)), .01, .01)], m, 'hat', 6, smooth=False)
    egg(f + V((0, 0, .28)), .17, 'lampy', 'hat', sub=2)
    B = [('root', (0, 0, 0), (0, 0, 1), None), ('body', (0, 3, 2.5), (0, 3, 4.5), 'root'), ('head', (0, 1.4, 4.4), (0, -4, 5.4), 'body'), ('jaw', (0, 1.4, 4.2), (0, -4, 3.6), 'body'), ('lids', (0, -2.1, 6.95), (0, -3.5, 6.95), 'head'), ('hat', (.3, -1.0, 7.0), (.3, -1.0, 8.1), 'head')]
    for s, sd in ((1, 'p'), (-1, 'n')): B += [('arm_' + sd, (3.7 * s, .9, 2.7), (4.35 * s, -3.0, .42), 'body'), ('leg_' + sd, (4.5 * s, 6, 2.2), (5.9 * s, 1.6, .5), 'root')]
    return finish('GiantFrog', B)

# ================================================================ 4. the Elder pike, 13.5 m: very old, very grumpy
SP = [('s1', -2.6, 0), ('s2', 0, 2.3), ('s3', 2.3, 4.4), ('s4', 4.4, 6.0)]
def build_pike():
    MM.clear(); PARTS.clear(); rnd = random.Random(12); N = lambda p, f, o=0: noise.noise(V(p) * f + V((o, o, o)))
    def cand(p): return [n for n, a, b in SP if a - 1.4 < p.y < b + 1.4] or ['s4' if p.y > 5 else 's1']
    def fn(c, n):
        z = n.z
        if z < -.55: return 'pikeb'
        return 'pikedk' if z > .42 else 'pike'
    prof = [(-3.0, 1.02, 1.12, .02), (-2.4, 1.16, 1.32, .02), (-1.4, 1.26, 1.46, 0), (-.2, 1.30, 1.52, 0), (1.0, 1.24, 1.46, 0), (2.2, 1.10, 1.32, .03), (3.4, .90, 1.10, .06), (4.5, .64, .80, .10), (5.4, .42, .55, .12), (6.2, .30, .46, .12), (6.6, .16, .40, .12)]; P = []
    for (a, b) in zip(prof, prof[1:]):
        for k in range(4): t = k / 4; P.append(((0, a[0] + (b[0] - a[0]) * t, a[3] + (b[3] - a[3]) * t), a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t))
    loft(P + [((0, 6.6, .12), .16, .40)], 'pike', cand, 28, fn=fn)
    def at(y):
        for a, b in zip(prof, prof[1:]):
            if y <= b[0]: t = max(0, (y - a[0]) / (b[0] - a[0])); return [a[k] + (b[k] - a[k]) * t for k in (1, 2, 3)]
        return prof[-1][1:]
    for row, (el, ph) in enumerate(((22, 0), (2, .5), (-18, .1))):      # pale oval spots in rows, like a real pike
        for k in range(15):
            y = -2.5 + (k + ph) * .56
            if y > 5.3: continue
            w, h, zc = at(y); a = math.radians(el + rnd.uniform(-4, 4)); q = 1 - .45 * max(0, (y - 1) / 5)
            for s in (-1, 1): nr = V((s * math.cos(a) / w, 0, math.sin(a) / h)).normalized(); egg((s * math.cos(a) * w * .985, y, zc + math.sin(a) * h * .985), (.05, .21 * q * rnd.uniform(.8, 1.2), .095 * q), 'pikelt', next((n for n, a_, b in SP if a_ <= y < b), 's1'), R3(0, -math.degrees(math.atan2(nr.z, abs(nr.x))) * s, 0), 2)
    # head: long flat jaws, the lower one sticks out
    hf = lambda c, n: 'mouth' if n.z < -.6 and c.y < -3.9 else 'pikeb' if n.z < -.6 else 'pikedk' if n.z > .42 else 'pike'
    loft([((0, -2.7, .10), 1.08, 1.16), ((0, -3.4, .22), 1.06, 1.0), ((0, -4.2, .30), .94, .74), ((0, -5.1, .28), .78, .44), ((0, -6.0, .24), .66, .28), ((0, -6.6, .20), .52, .20), ((0, -6.9, .16), .28, .10)], 'pike', 'head', 24, fn=hf, sq=.9)
    loft([((0, -2.7, -.45), .96, .62), ((0, -3.6, -.50), .92, .50), ((0, -4.6, -.46), .80, .34), ((0, -5.8, -.36), .70, .26), ((0, -6.8, -.22), .60, .22), ((0, -7.25, -.06), .34, .18)], 'pike', 'jaw', 22, fn=lambda c, n: 'mouth' if n.z > .75 else 'pikeb' if n.z < -.1 else 'pike', sq=.9)
    loft([((0, -3.2, -.02), .55, .05), ((0, -5.0, -.10), .46, .08), ((0, -6.2, -.06), .20, .05)], 'tongue', 'jaw', 10)
    def tooth(x, y, z, L, dn, bn): loft([((x, y, z), .075, .075), ((x * .985, y + .03, z + L * .5 * (-1 if dn else 1)), .055, .055), ((x * .95, y + .10, z + L * (-1 if dn else 1)), .008, .008)], 'tooth', bn, 6)
    for s in (-1, 1):
        for k in range(9): t = k / 8; y = -4.15 - 2.5 * t; w = .90 - .36 * t; tooth(s * w, y, .06, .26 + .20 * ((k * 3) % 4 == 0), True, 'head')
        for k in range(8): t = k / 7; y = -4.3 - 2.75 * t; w = .78 - .30 * t ** 2; tooth(s * w, y, -.18 + .10 * t, .34 + .28 * (k % 3 == 1), False, 'jaw')
        c = V((s * .80, -3.95, .86)); q = R3(0, s * -20, s * -14); egg(c, (.24, .40, .36), 'pikedk', 'head', q); old = s < 0
        egg(c + V((s * .09, -.03, .02)), (.22, .32, .29), 'barn' if old else 'eyey', 'head', q); egg(c + V((s * .285, -.07, .02)), (.05, .09, .17), 'fin' if old else 'pupil', 'head', q, 2)
        loft([((s * .60, -4.75, .84), .07, .06), ((s * .88, -4.25, 1.18), .15, .10), ((s * .98, -3.70, 1.26), .15, .10), ((s * .92, -3.05, 1.18), .04, .03)], 'pikedk', 'head', 7, smooth=False)
        rod([(s * 1.06, -2.95, 1.0 - .1), (s * 1.18, -2.55, .35), (s * 1.12, -2.62, -.35), (s * .85, -2.95, -.85)], [.05, .11, .11, .04], 'pikedk', 'head', 6); egg((s * .55, -6.35, .42), (.07, .11, .05), 'pupil', 'head', sub=2)
        if old: [box(c + V((s * .20, .04 - .12 * k, .30 - .30 * k)), (.10, .06, .52), 'worn', 'head', R3(-26, 0, 0), .02) for k in range(2)]
    def fin(root, d, up, L, W, rays, bone, sweep=0, col='fin', seed=0):
        """A torn fan of skin between bony rays. root = start, d = along the base, up = away from the body."""
        root, d, up = V(root), V(d).normalized(), V(up).normalized(); nr = d.cross(up).normalized(); r = random.Random(seed); bm = bmesh.new(); A, B, C = [], [], []; n = rays * 2
        for k in range(n + 1):
            t = k / n; h = L * (math.sin(math.pi * min(1, .18 + t * .80)) ** .7) * (1 if k % 2 == 0 else .74 - .22 * r.random()); base = root + d * W * t; tip = base + up * h + d * sweep * h; A.append([bm.verts.new(base + nr * q) for q in (.05, -.05)]); B.append([bm.verts.new(base.lerp(tip, .55) + nr * q) for q in (.028, -.028)]); C.append([bm.verts.new(tip + nr * q) for q in (.01, -.01)])
            if k % 2 == 0: rod([base, base.lerp(tip, .5), tip], [.06, .045, .012], 'fin2', bone, 5, False)
        for P_, Q in ((A, B), (B, C)):
            for k in range(n):
                for q in (0, 1): bm.faces.new((P_[k][q], P_[k + 1][q], Q[k + 1][q], Q[k][q]))
        me = bpy.data.meshes.new('fin'); bm.to_mesh(me); bm.free(); me.materials.append(M(col)); o = bpy.data.objects.new('fin', me); bpy.context.collection.objects.link(o); PARTS.append((o, bone))
    fin((0, 2.9, 1.0), (0, 1, -.22), (0, .15, 1), 1.75, 2.1, 7, 's3', .35, seed=1); fin((0, 3.3, -.95), (0, 1, .22), (0, .15, -1), 1.45, 1.7, 6, 's3', .35, seed=2)
    fin((0, 6.25, .10), (0, .12, 1), (0, 1, .35), 2.0, .52, 4, 'tail', .75, seed=3); fin((0, 6.25, .14), (0, .12, -1), (0, 1, -.35), 1.9, .52, 4, 'tail', .75, seed=4)
    for s, sd in ((1, 'p'), (-1, 'n')): fin((s * 1.02, -2.1, -.62), (0, 1, -.1), (s * .8, .35, -.55), 1.5, .55, 5, 'fin_' + sd, .7, seed=5 + s); fin((s * .75, 1.2, -1.15), (0, 1, 0), (s * .5, .3, -.85), 1.05, .5, 4, 's2', .6, seed=8 + s)
    # what the years left on him
    for k in range(30):
        t = rnd.random(); y = -2.4 + 6.6 * t; a = rnd.uniform(-.9, .9); w, h = (1.28, 1.5) if y < 1.4 else (1.28 - (y - 1.4) * .17, 1.5 - (y - 1.4) * .17); p = V((math.sin(a) * w, y, math.cos(a) * h)); bn = next((n for n, a_, b in SP if a_ <= y < b), 's1')
        if k < 9: egg(p, (rnd.uniform(.22, .40), rnd.uniform(.3, .6), .10), rnd.choice(['weed', 'moss']), bn, R3(0, math.degrees(a), 0), 2, .3, False)
        elif k < 20: nr = V((math.sin(a), 0, math.cos(a))); r = rnd.uniform(.09, .20); disc(p, nr, r * 1.3, r * 1.1, 'barn', bn, 8, r * .7); disc(p + nr * r * 1.12, nr, r * .5, .01, 'pupil', bn, 6)
        else: Q = [p + V((math.sin(j * 1.4 + k) * .08 * j, .34 * j, .10 * j - .055 * j * j)) for j in range(5)]; rod(Q, [.07, .07, .06, .05, .01], rnd.choice(['weed', 'vine']), bn, 5, False)
    for k in range(26): t = k / 25; x = -.62 + 1.24 * t; y = -6.75 + 2.6 * abs(t - .5) + rnd.uniform(-.15, .5); L = .8 + .9 * math.sin(math.pi * t) + rnd.uniform(-.2, .3); w = rnd.uniform(-.12, .12); rod([(x, y, -.40), (x + w, y + .10, -.40 - L * .35), (x + w * .5, y + .34, -.40 - L * .7), (x + w * 1.5, y + .66, -.40 - L)], [.05, .055, .04, .008], ('weed', 'vine', 'moss')[k % 3], 'jaw', 4, False)      # the beard
    a, b = V((.35, .5, 1.1)), V((1.15, 1.9, 3.5)); rod([a, b], .095, 'wood', 's2', 7, False); d = (b - a).normalized(); q = d.to_track_quat('Z', 'Y').to_matrix(); box(b + d * .35, (.52, .10, 1.1), 'wood', 's2', q @ R3(0, 0, 30), .04); ring(a + d * .32, d, .12, .05, 'rope', 's2', 10, 5)      # an oar somebody lost long ago
    for s, y in ((1, -6.0), (1, -5.4), (-1, -5.8)): H = [V((s * (.66 + .03 * k), y + .05 * math.sin(k), .10)) + V((s * .16 * math.sin(k * .7), 0, -.17 * (1 - math.cos(k * .7)))) for k in range(5)]; rod(H, .035, 'iron', 'head', 5); rod([H[-1], H[-1] + V((s * .06, .7, .06)), H[-1] + V((s * .22, 1.5, -.12)), H[-1] + V((s * .16, 2.2, .05))], .018, 'rope', 'head', 4)
    B = [('root', (0, 0, 0), (0, 0, .6), None), ('s1', (0, 0, 0), (0, -2.6, 0), 'root'), ('head', (0, -2.6, .05), (0, -6.8, .2), 's1'), ('jaw', (0, -3.0, -.10), (0, -7.0, -.2), 'head'), ('s2', (0, 0, 0), (0, 2.3, 0), 'root'), ('s3', (0, 2.3, 0), (0, 4.4, .08), 's2'), ('s4', (0, 4.4, .08), (0, 6.1, .12), 's3'), ('tail', (0, 6.1, .12), (0, 8.2, .12), 's4'), ('fin_p', (1.0, -2.0, -.6), (2.0, -1.4, -1.2), 's1'), ('fin_n', (-1.0, -2.0, -.6), (-2.0, -1.4, -1.2), 's1')]
    return finish('ElderPike', B)

def giant_actions(arm):
    T = math.tau; S = lambda f, n, k=1, o=0: math.sin(T * k * f / n + o)
    shut = {'lids': ('w', 22, 0, 0)}; wide = {'lids': ('w', -62, 0, 0)}
    fing = lambda a: {'fing_p': ('w', a, 0, 0), 'fing_n': ('w', a, 0, 0)}
    idle = lambda f, n: {'chest': ('w', 1.2 * S(f, n), 0, 0), 'body': ('w', .8 * S(f, n), 0, 0), 'head': ('w', 3 + 2 * S(f, n, 1, -.6), 2 * S(f, n, 1, .8), 0), 'arm_p': ('w', 2 * S(f, n), -1.5 * S(f, n), 0), 'arm_n': ('w', 2 * S(f, n), 1.5 * S(f, n), 0), **fing(6 + 4 * S(f, n))}
    action(arm, 'Idle', 120, {f: idle(f, 120) for f in range(0, 121, 15)})
    def w(f, n, a): p, q = S(f, n), S(f, n, 1, math.pi / 2); return {'root': ('loc', .5 * p, -.30 * abs(q), 0), 'root2': ('w', 0, 2.5 * p, 4 * q), 'body': ('w', 5, -2 * p, -4 * q), 'chest': ('w', 4, 0, -4 * q), 'head': ('w', 12 + 3 * S(f, n, 2), 5 * p, 0), 'thigh_p': ('w', a * q, 0, 0), 'thigh_n': ('w', -a * q, 0, 0), 'shin_p': ('w', 14 + 14 * max(0, p) + 6 * max(0, -q), 0, 0), 'shin_n': ('w', 14 + 14 * max(0, -p) + 6 * max(0, q), 0, 0), 'foot_p': ('w', -14 - a * q * .6, 0, 0), 'foot_n': ('w', -14 + a * q * .6, 0, 0), 'arm_p': ('w', -16 * q - 6, 0, 0), 'arm_n': ('w', 16 * q - 6, 0, 0), 'fore_p': ('w', -12, 0, 0), 'fore_n': ('w', -12, 0, 0), **shut}
    action(arm, 'Sleepwalk', 96, {f: w(f, 96, 20) for f in range(0, 97, 8)})
    z = {**idle(0, 120), **shut}; sk = lambda k: {'root2': ('w', 0, 5 * k, 0), 'body': ('w', 0, 4 * k, 9 * k), 'chest': ('w', 0, 3 * k, 12 * k), 'head': ('w', 8, -10 * k, 0), 'arm_p': ('w', -14, -12 - 6 * k, 0), 'arm_n': ('w', -14, 12 - 6 * k, 0), **shut}
    action(arm, 'Shake', 72, {0: z, 12: sk(.35), 22: sk(-1), 32: sk(1), 42: sk(-1), 52: sk(.7), 72: z}, loop=False)      # the first 12 frames are the warning: hold on
    cr = {'root': ('loc', 0, -4.5, 0), 'root2': ('w', 34, 0, 0), 'body': ('w', 26, 0, 0), 'chest': ('w', 22, 0, 0), 'head': ('w', 22, 0, 0), 'thigh_p': ('w', -112, 0, 0), 'thigh_n': ('w', -112, 0, 0), 'shin_p': ('w', 128, 0, 0), 'shin_n': ('w', 128, 0, 0), 'foot_p': ('w', -50, 0, 0), 'foot_n': ('w', -50, 0, 0), 'arm_p': ('w', -60, 0, 0), 'arm_n': ('w', -60, 0, 0), 'fore_p': ('w', -96, 0, 0), 'fore_n': ('w', -96, 0, 0), **shut, **fing(-20)}
    mid = {b: (v[0],) + tuple(q * .55 for q in v[1:]) for b, v in cr.items()}; mid.update(shut)
    action(arm, 'Rise', 150, {0: cr, 30: cr, 90: mid, 128: {**z, 'chest': ('w', -10, 0, 0), 'head': ('w', -12, 0, 0), 'arm_p': ('w', 8, -14, 0), 'arm_n': ('w', 8, 14, 0)}, 150: z}, loop=False)      # curled up under the temple floor, then up he comes, with a stretch
    action(arm, 'Wake', 110, {0: z, 14: {**z, 'lids': ('w', 0, 0, 0)}, 20: z, 34: {**z, **wide, 'head': ('w', -4, 0, 0)}, 52: {**idle(0, 120), **wide, 'head': ('w', 24, 0, 22)}, 74: {**idle(0, 120), **wide, 'head': ('w', 26, 0, -22), 'jaw': ('w', 9, 0, 0)}, 110: {**idle(0, 120), 'lids': ('w', -40, 0, 0)}}, loop=False)
    sit = {'root': ('loc', 0, -6.6, 0), 'root2': ('w', -8, 0, 0), 'body': ('w', 8, 0, 0), 'chest': ('w', 6, 0, 0), 'head': ('w', 6, 0, 0), 'thigh_p': ('w', -84, 0, -8), 'thigh_n': ('w', -84, 0, 8), 'shin_p': ('w', 14, 0, 0), 'shin_n': ('w', 14, 0, 0), 'arm_p': ('w', -30, 0, 0), 'arm_n': ('w', -58, 0, 0), 'fore_p': ('w', -58, 0, 0), 'fore_n': ('w', -32, 0, 0), 'hand_n': ('w', 0, 0, 0), 'lids': ('w', -34, 0, 0), **fing(8)}
    action(arm, 'Sit', 120, {f: {**sit, 'chest': ('w', 6 + 1.5 * S(f, 120), 0, 0), 'head': ('w', 6 + 2 * S(f, 120, 1, -.6), 3 * S(f, 120, 1, 1), 6 * S(f, 120)), 'lids': ('w', 6 if f == 60 else -34, 0, 0)} for f in range(0, 121, 15)})
    low = {'root': ('loc', 0, -3.8, 0), 'root2': ('w', 30, 0, 0), 'body': ('w', 16, 0, 0), 'chest': ('w', 12, 0, 8), 'head': ('w', -44, 0, 6), 'thigh_p': ('w', -100, 0, 0), 'thigh_n': ('w', -100, 0, 0), 'shin_p': ('w', 112, 0, 0), 'shin_n': ('w', 112, 0, 0), 'foot_p': ('w', -42, 0, 0), 'foot_n': ('w', -42, 0, 0), 'arm_n': ('w', -78, 0, 0), 'fore_n': ('w', -20, 0, 0), 'hand_n': ('w', -44, 0, 0), 'arm_p': ('w', -46, 0, 0), 'fore_p': ('w', -92, 0, 0), 'fing_n': ('w', -10, 0, 0), 'lids': ('w', -40, 0, 0)}
    pick = {**idle(0, 120), 'arm_n': ('w', -92, 0, 14), 'fore_n': ('w', -46, 0, 0), 'hand_n': ('w', 30, 0, 0), 'head': ('w', 16, 0, 18), 'lids': ('w', -40, 0, 0), 'fing_n': ('w', -34, 0, 0)}
    action(arm, 'SetDown', 150, {0: pick, 24: pick, 84: low, 116: low, 150: {**idle(0, 120), 'lids': ('w', -40, 0, 0)}}, loop=False)      # Flex stands on his right hand (bone hand_n)

def frog_actions(arm):
    T = math.tau; S = lambda f, n, k=1, o=0: math.sin(T * k * f / n + o)
    I = lambda f, n, h=0, j=0: {'root': ('loc', 0, .05 * S(f, n), 0), 'head': ('w', h + 1.2 * S(f, n), 0, 0), 'jaw': ('w', j + 2.2 * max(0, S(f, n)), 0, 0), 'hat': ('w', 3 * S(f, n, 1, -.7), 2 * S(f, n, 1, .3), 0), 'body': ('w', -.8 * S(f, n), 0, 0)}
    action(arm, 'Idle', 90, {**{f: I(f, 90) for f in range(0, 91, 10)}, 63: {**I(63, 90), 'lids': ('w', 58, 0, 0)}, 66: {**I(66, 90), 'lids': ('w', 58, 0, 0)}})
    OP = {'head': ('w', -27, 0, 0), 'jaw': ('w', 27, 0, 0), 'lids': ('w', -14, 0, 0), 'hat': ('w', -10, 0, 0), 'body': ('w', -4, 0, 0)}; o2 = {**OP, 'head': ('w', -31, 0, 0), 'jaw': ('w', 29, 0, 0)}
    action(arm, 'Open', 60, {0: I(0, 90), 10: {'head': ('w', 4, 0, 0), 'lids': ('w', 30, 0, 0), 'hat': ('w', 8, 0, 0)}, 34: o2, 44: OP, 60: OP}, loop=False)
    action(arm, 'Party', 32, {f: {**OP, 'head': ('w', -27 + 2.5 * S(f, 32, 2), 2.5 * S(f, 32), 0), 'hat': ('w', -10 + 9 * S(f, 32, 2, -1), 5 * S(f, 32, 1, -.6), 0), 'root': ('loc', 0, .09 * abs(S(f, 32)), 0)} for f in range(0, 33, 4)})      # mouth open, nodding to the music inside
    action(arm, 'Gulp', 60, {0: OP, 10: {'head': ('w', 6, 0, 0), 'jaw': ('w', -3, 0, 0), 'lids': ('w', 60, 0, 0), 'hat': ('w', 14, 0, 0)}, 20: {'head': ('w', -8, 0, 0), 'lids': ('w', 60, 0, 0), 'root': ('loc', 0, .3, 0)}, 32: {'head': ('w', 2, 0, 0), 'lids': ('w', -22, 0, 0), 'root': ('loc', 0, -.15, 0)}, 60: I(0, 90)}, loop=False)
    action(arm, 'Croak', 48, {0: I(0, 90), 8: {'jaw': ('w', 12, 0, 0), 'head': ('w', -7, 0, 0), 'lids': ('w', 24, 0, 0), 'body': ('w', -5, 0, 0)}, 14: {'jaw': ('w', 2, 0, 0), 'head': ('w', 1, 0, 0)}, 22: {'jaw': ('w', 14, 0, 0), 'head': ('w', -9, 0, 0), 'lids': ('w', 24, 0, 0), 'body': ('w', -6, 0, 0)}, 32: {'jaw': ('w', 2, 0, 0)}, 48: I(0, 90)}, loop=False)

def pike_actions(arm):
    T = math.tau; S = lambda f, n, k=1, o=0: math.sin(T * k * f / n + o)
    def sw(f, n, a, j=0, lift=0): return {'root': ('w', lift, 5 * S(f, n, 1, .6), 0), 's1': ('w', 0, 0, -.35 * a * S(f, n)), 'head': ('w', -lift, 0, -.35 * a * S(f, n, 1, .5)), 's2': ('w', 0, 0, .55 * a * S(f, n, 1, -.7)), 's3': ('w', 0, 0, .95 * a * S(f, n, 1, -1.5)), 's4': ('w', 0, 0, 1.25 * a * S(f, n, 1, -2.2)), 'tail': ('w', 0, 0, 1.5 * a * S(f, n, 1, -2.9)), 'jaw': ('w', j, 0, 0), 'fin_p': ('w', 0, 14 * S(f, n, 1, 1), 12), 'fin_n': ('w', 0, -14 * S(f, n, 1, 1), -12)}
    action(arm, 'Lurk', 96, {f: sw(f, 96, 5, 2 + 2 * S(f, 96)) for f in range(0, 97, 8)}); action(arm, 'Swim', 40, {f: sw(f, 40, 12, 3) for f in range(0, 41, 4)})
    action(arm, 'Chase', 20, {f: sw(f, 20, 17, 17 + 9 * S(f, 20)) for f in range(0, 21, 2)})
    a, b = sw(0, 40, 0), sw(10, 40, 9); action(arm, 'Bite', 30, {0: a, 9: {**a, 'jaw': ('w', 38, 0, 0), 'head': ('w', -20, 0, 0), 's2': ('w', 0, 0, 12), 's3': ('w', 0, 0, -14)}, 13: {**a, 'jaw': ('w', 38, 0, 0), 'head': ('w', -18, 0, 0)}, 16: {**a, 'jaw': ('w', -2, 0, 0), 'head': ('w', 8, 0, 0), 's3': ('w', 0, 0, 16)}, 30: a}, loop=False)      # shuts at 16
    action(arm, 'Thump', 44, {0: a, 5: {**a, 'jaw': ('w', 24, 0, 0), 'head': ('w', 0, 16, 26), 's1': ('w', 0, 0, 12), 's2': ('w', 0, 0, -18), 's3': ('w', 0, 0, -20)}, 14: {**a, 'head': ('w', 0, -12, -16), 'jaw': ('w', 12, 0, 0)}, 22: {**a, 'head': ('w', 0, 8, 10)}, 30: {**a, 'head': ('w', 0, -4, -5)}, 44: a}, loop=False)      # swims into the boat, sees stars

ALL = {'Walker': (build_walker, walker_actions), 'StoneGiant': (build_giant, giant_actions), 'GiantFrog': (build_frog, frog_actions), 'ElderPike': (build_pike, pike_actions)}
if __name__ == '__main__':
    from export_table import material_table
    out = sys.argv[-1]; T = {}
    for name, (bf, af) in ALL.items():
        reset()
        for a in list(bpy.data.actions): bpy.data.actions.remove(a)
        arm, mesh = bf(); af(arm); export_fbx(os.path.join(out, name + '.fbx'), arm, mesh)
        for e in material_table(mesh): T.setdefault(e['name'], e)
        print('EXPORTED', name, tri_count([mesh]), len(mesh.data.materials), [round(v, 1) for v in mesh.dimensions], [a.name for a in bpy.data.actions])
    json.dump({'materials': list(T.values())}, open(os.path.join(out, 'Giants_Materials.json'), 'w'), indent=1)
