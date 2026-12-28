# Old Echo (level 2, claude/level-2-final-plan.md parts 6 and 9): a huge, blind, very old and very grumpy bat. One mesh on bones.
# Usage: python3 rig_echo.py <Art/Characters folder>    writes OldEcho.fbx, adds her colours (Echo_*) to CharacterMaterials.json.
# Faces Blender -Y like Flex and Nyx. The origin is the middle of her body; about 17 m across the wings, 7 m from claws to ear tips.
# P (Dec 27): no moustache, so no beard either. Old = long white brows, white fur shawl, ragged ears, mushrooms growing on her.
import sys, os, math, json, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix, noise
from kit import reset, mat
from rig_common import *
S = 1.5; T = math.tau; R_ = math.radians
COL = {'fur': '#6f55b5', 'fur2': '#8a70cf', 'furd': '#4b3585', 'belly': '#a88fe0', 'belly2': '#bba6ec', 'white': '#f6f2ff', 'white2': '#d6cbf2', 'pink': '#e58fc4', 'pink2': '#c56aa8', 'eye': '#e6efff', 'iris': '#b4c6f2', 'wing': '#58408f', 'wing2': '#69509f', 'wing3': '#8760b4',
       'bone': '#7d62c0', 'claw': '#efe6d8', 'nose': '#5a2f6a', 'mouth': '#4a1238', 'tongue': '#d96b93', 'cap': '#2fe6d2', 'cap2': '#d8fff6', 'stem': '#e8e0d4', 'gem': '#ff8fdc'}
GLOW = {'eye': .55, 'iris': .35, 'cap': 1.0, 'cap2': .9, 'gem': .8, 'white': .10}
PRE = 'Echo_'          # skin_glowshroom.py uses this kit with its own colours
MM, PARTS = {}, []
def M(n):
    if n not in MM: MM[n] = mat(PRE + n, COL[n], rough=.25 if n in ('eye', 'iris', 'nose', 'gem') else .8, coat=0, emit=COL[n] if n in GLOW else None, emit_str=GLOW.get(n, 0))
    return MM[n]
def put(name, bm, mats, bone, recalc=True):
    """bone = a bone name, or a list with one {bone: weight} per vertex."""
    if recalc: bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    for m in ([mats] if isinstance(mats, str) else mats): me.materials.append(M(m))
    for v in me.vertices: v.co *= S
    o = bpy.data.objects.new(name, me); bpy.context.collection.objects.link(o); PARTS.append((o, bone)); return o
def loft(pts, m, bone, n=8, up=(0, 0, 1)):
    bm = bmesh.new(); R = []; C = [Vector(p[0]) for p in pts]
    for i, (c, w, h) in enumerate(pts):
        d = (C[min(i + 1, len(C) - 1)] - C[max(i - 1, 0)]).normalized(); s = d.cross(Vector(up)); s = s.normalized() if s.length > 1e-3 else Vector((1, 0, 0)); u = s.cross(d); R.append([bm.verts.new(Vector(c) + s * math.cos(a) * w + u * math.sin(a) * h) for a in [k / n * T for k in range(n)]])
    for i, (a, b) in enumerate(zip(R, R[1:])):
        for k in range(n): f = bm.faces.new((a[k], a[(k + 1) % n], b[(k + 1) % n], b[k])); f.material_index = i % len(m) if not isinstance(m, str) else 0
    bm.faces.new(R[0][::-1]); bm.faces.new(R[-1]); return put('loft', bm, m, bone)
def egg(c, r, m, bone, rot=None, sub=2, j=0.0, keep=None):
    bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=sub, radius=1); rnd = random.Random(int(abs(c[0]) * 91 + c[2] * 37))
    if keep: bmesh.ops.delete(bm, geom=[f for f in bm.faces if not keep(f.calc_center_median())], context='FACES')
    if j:
        for v in bm.verts: v.co *= 1 + j * noise.noise(v.co * 1.6 + Vector((abs(c[0]), c[1], c[2])) * 3)
    if not isinstance(m, str):
        for f in bm.faces: f.material_index = rnd.randrange(len(m))
    bmesh.ops.transform(bm, matrix=Matrix.Translation(c) @ (rot.to_4x4() if rot else Matrix()) @ Matrix.Diagonal((*r, 1)), verts=bm.verts); return put('egg', bm, m, bone)
def tuft(p, d, L, w, m, bone, up=(0, 0, 1), droop=0.0, flat=.45):
    """A pointed lock of fur; droop bends it down."""
    p, d = Vector(p), Vector(d).normalized(); q = [p + d * L * t + Vector((0, 0, -droop * L * t * t)) for t in (0, .42, .78, 1)]; loft([(q[0], w * .72, w * flat), (q[1], w, w * flat * 1.1), (q[2], w * .55, w * flat * .7), (q[3], w * .05, w * .04)], m, bone, n=5, up=up)
# the wing, on +X, (x, y, z)
SH, EL, WR = Vector((.95, .20, .55)), Vector((2.35, .30, 1.65)), Vector((3.40, .15, 2.30))
F1, F2, F3, F4, HIP = Vector((5.75, .10, 1.15)), Vector((5.15, .20, -.75)), Vector((3.80, .28, -1.65)), Vector((2.30, .32, -1.55)), Vector((.85, .30, -1.15))
HD = Vector((0, -.55, .95))
def mix(*a): return {k: w for k, w in a if w > .01}
def membrane(sd, s):
    X = lambda v: Vector((v[0] * s, v[1], v[2])); rnd = random.Random(5 if s > 0 else 6)
    P = [(WR, F1, WR, F2, lambda v: 'f1_', lambda v: 'f2_', .20), (WR, F2, WR, F3, lambda v: 'f2_', lambda v: 'f3_', .20), (WR, F3, EL, F4, lambda v: 'f3_', lambda v: 'f4_', .18), (EL, F4, SH, HIP, lambda v: 'f4_', lambda v: 'body', .14)]
    nu, nv = 8, 9
    for k, (a0, a1, b0, b1, ba, bb, cut) in enumerate(P):
        bm = bmesh.new(); W = []; mid = {}
        def pt(u, v):
            e = cut * math.sin(math.pi * u) + (.035 * (1 if int(u * nu) % 2 else -1) if 0 < u < 1 else 0); vv = v * (1 - e); a = a0.lerp(a1, vv); b = b0.lerp(b1, vv); p = a.lerp(b, u); return p + Vector((0, .30 * math.sin(math.pi * u) * math.sin(math.pi * min(1, v * .9 + .05)), 0))
        for side in (0, 1):
            G = []
            for j in range(nv + 1):
                row = []
                for i in range(nu + 1):
                    u, v = i / nu, j / nv; p = pt(u, v) + Vector((0, .022 * (1 if side else -1), 0)); row.append(bm.verts.new(X(p))); A, B = ba(v), bb(v); A = A if A == 'body' else A + sd; B = B if B == 'body' else B + sd; w = u * u * (3 - 2 * u); W.append(mix((A, 1 - w), (B, w)) if v > .02 or a0 is not b0 else {'arm2_' + sd: 1})
                G.append(row)
            tear = {(1, 3): (nv - 1, nv - 2), (3, 5): (nv - 1,)}.get((k, 3 if k == 1 else 5), ()) if s > 0 else ((nv - 1, nv - 2) if k == 2 else ())
            for j in range(nv):
                for i in range(nu):
                    if j in tear and i == (3 if k == 1 else 5): continue
                    q = (G[j][i], G[j][i + 1], G[j + 1][i + 1], G[j + 1][i]); q = q if (side == 0) == (s > 0) else q[::-1]
                    if len({v.co.to_tuple(4) for v in q}) < 4: q = (q[1], q[2], q[3]) if (q[0].co - q[1].co).length < 1e-4 else q
                    try: f = bm.faces.new(q)
                    except ValueError: continue
                    f.material_index = 2 if j == nv - 1 or (j == nv - 2 and rnd.random() < .4) else (0 if min(i, nu - 1 - i) < 1 or rnd.random() < .35 else 1)
        put('wing', bm, ('wing', 'wing2', 'wing3'), W, recalc=False)
def ear(s, sd):
    """Long, cupped, ragged: two bites out of one, one out of the other."""
    X = lambda x, y, z: Vector((x * s, y, z)); ln = R_(24); base = Vector((.60, -.42, 1.62)); n = 13; bite = {5: .48, 9: .35} if s > 0 else {7: .42}; H = 2.35
    def ring(t, i, k, d):
        w = (.36 + .62 * t) if t < .30 else .56 * (1 - ((t - .30) / .70) ** 1.7); w = max(.015, w) * k; o = w * (bite.get(i, 1)); x = [-w, -w * .5, 0, o * .5, o]; dp = .26 * (w / .5); return [(a, d + dp * (1 - (abs(a) / w) ** 2), t * H) for a in x]
    for k, d, m, a0 in ((1, .05, ('fur', 'furd'), 0), (.74, -.055, ('pink', 'pink2'), 1)):
        bm = bmesh.new(); L = []
        for off in (0, .09 if k == 1 else .05):
            g = []
            for i in range(a0, n if k == 1 else n - 1):
                g.append([bm.verts.new(X(*(base + Vector((x * math.cos(ln) + z * math.sin(ln), y + off - .10 * (z / H) ** 2 * 2, z * math.cos(ln) - x * math.sin(ln)))))) for x, y, z in ring(i / (n - 1), i, k, d)])
            L.append(g)
        for a, g in enumerate(L):
            for i in range(len(g) - 1):
                for c in range(4): f = bm.faces.new((g[i][c], g[i][c + 1], g[i + 1][c + 1], g[i + 1][c])); f.material_index = int(c in (0, 3) and i % 3 != 2) if k == 1 else int(c in (0, 3))
        for i in range(len(L[0]) - 1):
            for c in (0, 4): bm.faces.new((L[0][i][c], L[0][i + 1][c], L[1][i + 1][c], L[1][i][c]))
        for i in (0, -1):
            for c in range(4): bm.faces.new((L[0][i][c], L[0][i][c + 1], L[1][i][c + 1], L[1][i][c]))
        put('ear', bm, m, 'ear_' + sd)
    for i in range(6): t = i / 5; tuft(X(.46 + .42 * t, -.62, 1.66 + .10 * t), X(.25 + .5 * t, -.35, 1), .55 - .15 * abs(t - .5), .10, 'white' if i % 2 else 'white2', 'ear_' + sd)
    if s > 0:                                                                                            # one earring, a gem from the cave
        c = Vector((1.23, -.46, 1.86)); loft([(c + Vector((math.cos(a) * .13, 0, math.sin(a) * .13)), .028, .028) for a in [q / 9 * T for q in range(10)]], 'claw', 'ear_' + sd, n=5, up=(0, 1, 0)); loft([(c + Vector((0, 0, -.12)), .03, .03), (c + Vector((0, 0, -.26)), .12, .12), (c + Vector((0, 0, -.55)), .012, .012)], 'gem', 'ear_' + sd, n=6)
def shroom(p, h, r, bone, lean=(0, 0), seed=0):
    p = Vector(p); t = p + Vector((lean[0], lean[1], h)); loft([(p - Vector((lean[0], lean[1], h)) * .25, r * .34, r * .34), (p.lerp(t, .5) + Vector((.02, 0, 0)), r * .24, r * .24), (t, r * .28, r * .28)], 'stem', bone, n=7)
    q = Vector((lean[0], lean[1], h)).normalized().to_track_quat('Z', 'Y').to_matrix(); egg(t, (r, r, r * .78), 'cap', bone, rot=q, sub=2, keep=lambda c: c.z > -.12); loft([(t - q @ Vector((0, 0, r * .10)), r * .93, r * .93), (t - q @ Vector((0, 0, r * .02)), r * .97, r * .97)], 'cap2', bone, n=14, up=(0, 1, 0))
    for k in range(6): a = k / 6 * T + seed; e = .55 + .5 * (k % 2); n = Vector((math.cos(a) * math.sin(e), math.sin(a) * math.sin(e), math.cos(e))); egg(t + q @ Vector((n.x * r, n.y * r, n.z * r * .78)), (r * .15,) * 3, 'cap2', bone, sub=1)
def build_echo():
    MM.clear(); PARTS.clear(); rnd = random.Random(3); FR = Vector((0, -1, 0))
    # body
    BC, BR = Vector((0, .18, -.20)), Vector((1.28, 1.08, 1.50)); egg(BC, BR, ('fur', 'furd'), 'body', sub=3, j=.05)
    for row in range(10):
        el = R_(48 - 14.5 * row); n = max(6, int(21 * math.cos(el)))
        for c in range(n):
            az = T * (c + (.5 if row % 2 else 0)) / n; nr = Vector((math.sin(az) * math.cos(el), -math.cos(az) * math.cos(el), math.sin(el))); p = BC + Vector((nr.x * BR.x, nr.y * BR.y, nr.z * BR.z)) * .97; fr = -nr.y; d = Vector((nr.x * .25, nr.y * .25, -1)); d = (d - nr * d.dot(nr)).normalized() + nr * .30
            m = ('belly' if (row + c) % 3 else 'belly2') if fr > .55 and row > 1 else ('fur2' if (row + c) % 3 == 0 else 'fur' if (row * 2 + c) % 5 else 'furd'); tuft(p, d, .58 * rnd.uniform(.85, 1.15), .20, m, 'body', up=nr)
    # the white shawl: three rows of long locks round her shoulders, open at the front (under her chin it looked like a beard)
    for row, (z, r, L, lift, n) in enumerate(((.16, 1.17, 1.02, .42, 19), (.40, 1.10, .92, .55, 18), (.62, .98, .74, .75, 16))):
        for c in range(n): a = R_(50 + 260 * c / (n - 1)); nr = Vector((math.sin(a), -math.cos(a), 0)); f = max(0, -nr.y); p = Vector((nr.x * r, .04 + nr.y * r * .92, z - .10 * f)); tuft(p, nr * lift + Vector((nr.x * (.1 + .9 * f), 0, -1)), L * rnd.uniform(.85, 1.12) * (1 - .15 * f), .25, 'white' if (c + row) % 3 else 'white2', 'body', up=nr, droop=.0)
    # head
    egg(HD, (1.10, .93, .96), ('fur', 'fur', 'fur2'), 'head', sub=3, j=.05)
    for row in range(5):
        el = R_(74 - 19 * row); n = max(5, int(17 * math.cos(el)) + 3)
        for c in range(n):
            a = R_(-105 + 210 * c / (n - 1)); nr = Vector((math.sin(a) * math.cos(el), math.cos(a) * math.cos(el), math.sin(el))); p = HD + Vector((nr.x * 1.08, nr.y * .91, nr.z * .94)); d = Vector((nr.x * .5, .75, .15 - .2 * row)); d = (d - nr * d.dot(nr)).normalized() + nr * .32; tuft(p, d, .48, .17, ('fur', 'fur2', 'furd')[(row + c) % 3], 'head', up=nr)
    for s, sd in ((1, 'p'), (-1, 'n')):
        X = lambda x, y, z: Vector((x * s, y, z))
        for k in range(6): a = k / 5; tuft(X(.86 + .10 * math.sin(a * 3), -.95 + .12 * a, 1.05 - .62 * a), X(1, .10 - .1 * a, -.35 - .9 * a), .62 - .10 * abs(a - .5), .19, 'fur2' if k % 2 else 'belly', 'head', up=(0, -1, 0))          # cheeks
        # eyes: milky, blind, heavy lids
        ec = X(.47, -1.27, 1.13); er = Vector((.315, .215, .315)); q = Matrix.Rotation(R_(17 * s), 3, 'Z'); egg(ec + X(.02, .05, 0), (.375, .22, .375), 'furd', 'head', rot=q); egg(ec, er, 'eye', 'head', rot=q, sub=3); egg(ec + q @ Vector((-.02 * s, -.150, -.02)), (.165, .080, .165), 'iris', 'head', rot=q, sub=2); egg(ec + q @ Vector((-.02 * s, -.205, -.02)), (.085, .036, .085), 'eye', 'head', rot=q, sub=2)
        tl = Matrix.Rotation(R_(11 * s), 3, 'Y'); egg(ec, er * 1.13, ('furd', 'fur'), 'lid_' + sd, rot=q @ tl, sub=3, keep=lambda c: c.z > .34)
        loft([(ec + X(-.27, -.12, -.25), .012, .02), (ec + X(-.05, -.20, -.375), .035, .05), (ec + X(.20, -.10, -.33), .035, .045), (ec + X(.36, .03, -.14), .010, .015)], 'belly', 'head', n=6)          # bags under her eyes
        loft([(ec + X(-.22, -.06, -.36), .010, .015), (ec + X(-.02, -.13, -.47), .026, .036), (ec + X(.22, -.05, -.43), .010, .015)], 'fur2', 'head', n=6)
        # brows: long, white, hanging past her cheeks
        for k in range(7): t = k / 6; tuft(ec + X(-.30 + .62 * t, -.17 + .15 * t, .30 + .15 * math.sin(t * 2.6)), X(.42 + .95 * t, -.42 + .15 * t, .42 - .30 * t), .72 + .85 * t, .115 + .02 * t, 'white' if k % 3 else 'white2', 'brow_' + sd, up=(0, -1, 0), droop=.30 + .55 * t, flat=.6)
        ear(s, sd)
        # fangs, one of them broken
        L = .50 if s > 0 else .24; loft([(X(.27, -1.50, .50), .085, .075), (X(.28, -1.55, .50 - L * .55), .060, .055), (X(.265, -1.54, .50 - L), .008 if s > 0 else .045, .008 if s > 0 else .035)], 'claw', 'head', n=6, up=(0, 1, 0))
        # arms, fingers, claws
        Xv = lambda v: Vector((v[0] * s, v[1], v[2]))
        for a, b, r0, r1, bn, m, n in ((SH, EL, .33, .22, 'arm1_', ('fur', 'fur2', 'furd'), 9), (EL, WR, .22, .15, 'arm2_', ('fur2', 'fur', 'furd'), 9), (WR, F1, .125, .035, 'f1_', 'bone', 7), (WR, F2, .115, .035, 'f2_', 'bone', 7), (WR, F3, .115, .035, 'f3_', 'bone', 7), (EL, F4, .105, .035, 'f4_', 'bone', 7)):
            f = Vector((0, -.06, 0)); loft([(Xv(a.lerp(b, t)) + f, (r0 + (r1 - r0) * t) * k, (r0 + (r1 - r0) * t) * k) for t, k in ((-.04, .6), (.03, 1.12), (.25, .92), (.5, 1.08), (.75, .92), (.97, 1.0), (1.02, .5))], m, bn + sd, n=n, up=(0, 1, 0))
        for k in range(9): t = .05 + .1 * k; bn = 'arm1_' if t < .55 else 'arm2_'; b = SH.lerp(EL, t / .55) if t < .55 else EL.lerp(WR, (t - .55) / .45); tuft(Xv(b) + Vector((0, -.12, -.06)), X(.35, -.15, -1), .50 - .22 * t, .14, ('fur2', 'fur', 'furd')[k % 3], bn + sd, up=(0, -1, 0))
        for p, bn in ((F1, 'f1_'), (F2, 'f2_'), (F3, 'f3_'), (F4, 'f4_')): d = (p - (EL if bn == 'f4_' else WR)).normalized(); loft([(Xv(p) + Vector((0, -.06, 0)), .06, .06), (Xv(p + d * .16) + Vector((0, -.09, 0)), .035, .035), (Xv(p + d * .30) + Vector((0, -.16, 0)), .004, .004)], 'claw', bn + sd, n=5, up=(0, 1, 0))
        loft([(Xv(WR) + Vector((0, -.05, .05)), .12, .12), (Xv(WR) + X(.02, -.16, .36), .10, .10), (Xv(WR) + X(.16, -.30, .62), .055, .055), (Xv(WR) + X(.36, -.40, .70), .006, .006)], 'claw', 'arm2_' + sd, n=6, up=(0, 1, 0))
        membrane(sd, s)
        # legs and feet
        loft([(X(.50, .05, -1.35), .26, .26), (X(.55, -.04, -1.70), .20, .20), (X(.55, -.02, -2.02), .12, .12)], 'furd', 'leg_' + sd, n=8, up=(0, 1, 0))
        for k, a in enumerate((-40, -8, 26, 180)): r = R_(a); d = X(math.sin(r), -math.cos(r), 0); A = X(.55, -.04, -2.02); loft([(A, .085, .08), (A + d * .24 + Vector((0, 0, -.10)), .075, .07), (A + d * .40 + Vector((0, 0, -.20)), .06, .055), (A + d * .47 + Vector((0, 0, -.40)), .035, .035), (A + d * .40 + Vector((0, 0, -.56)), .004, .004)], ('nose', 'nose', 'claw', 'claw'), 'leg_' + sd, n=6)
    # muzzle, nose, mouth
    egg((0, -1.27, .70), (.60, .40, .34), 'belly', 'head', sub=3, j=.03); egg((0, -1.22, .46), (.42, .28, .20), 'mouth', 'head')
    loft([(Vector((-.30, -1.52, .92)), .03, .035), (Vector((-.17, -1.62, .94)), .10, .085), (Vector((0, -1.66, .90)), .13, .12), (Vector((.17, -1.62, .94)), .10, .085), (Vector((.30, -1.52, .92)), .03, .035)], 'nose', 'head', n=8)          # broad and flat
    for s in (-1, 1): egg((s * .10, -1.755, .885), (.040, .022, .028), 'mouth', 'head', sub=1)
    for k in range(3): loft([(Vector((-.17 + .03 * k, -1.50 + .055 * k, 1.05 + .085 * k)), .008, .012), (Vector((0, -1.56 + .055 * k, 1.075 + .085 * k)), .022, .028), (Vector((.17 - .03 * k, -1.50 + .055 * k, 1.05 + .085 * k)), .008, .012)], 'belly', 'head', n=5)          # wrinkles
    egg((0, -1.16, .32), (.47, .36, .17), 'belly', 'jaw', sub=3, j=.03); egg((0, -1.20, .43), (.36, .27, .08), 'mouth', 'jaw'); egg((0, -1.22, .46), (.20, .22, .06), 'tongue', 'jaw'); loft([(Vector((-.30, -1.43, .38)), .055, .05), (Vector((-.31, -1.47, .55)), .035, .03), (Vector((-.30, -1.46, .66)), .004, .004)], 'claw', 'jaw', n=5, up=(0, 1, 0))
    for s in (-1, 1): loft([(Vector((s * .10, -1.62, .60)), .012, .02), (Vector((s * .32, -1.55, .57)), .022, .03), (Vector((s * .54, -1.32, .44)), .012, .02)], 'nose', 'head', n=5)          # a mouth that turns down
    # she has been asleep down here for a long time
    shroom((.10, -.35, 1.82), .34, .30, 'head', (.05, .02), 1); shroom((-.20, -.22, 1.80), .20, .19, 'head', (-.08, .02), 2); shroom((.33, -.12, 1.76), .16, .14, 'head', (.07, .03), 3)
    shroom((1.02, .62, .82), .50, .42, 'body', (.16, .10), 4); shroom((-1.05, .60, .80), .42, .36, 'body', (-.18, .10), 5); shroom((.55, 1.02, .55), .55, .50, 'body', (.08, .30), 6); shroom((-.50, 1.05, .40), .45, .40, 'body', (-.08, .30), 7); shroom((.05, 1.20, -.10), .35, .32, 'body', (0, .30), 8)
    B = [('root', (0, 0, 0), (0, 0, .5), None), ('body', (0, .2, -.2), (0, .1, .6), 'root'), ('head', (0, -.15, .60), (0, -.75, 1.4), 'body'), ('jaw', (0, -.80, .45), (0, -1.45, .30), 'head')]
    for s, sd in ((1, 'p'), (-1, 'n')):
        X = lambda v: (v[0] * s, v[1], v[2]); B += [('ear_' + sd, X((.60, -.42, 1.55)), X((1.4, -.5, 3.6)), 'head'), ('brow_' + sd, X((.47, -1.2, 1.40)), X((1.0, -1.3, 1.6)), 'head'), ('lid_' + sd, X((.47, -1.27, 1.13)), X((.47, -1.65, 1.13)), 'head'), ('arm1_' + sd, X(SH), X(EL), 'body'), ('arm2_' + sd, X(EL), X(WR), 'arm1_' + sd), ('f1_' + sd, X(WR), X(F1), 'arm2_' + sd), ('f2_' + sd, X(WR), X(F2), 'arm2_' + sd), ('f3_' + sd, X(WR), X(F3), 'arm2_' + sd), ('f4_' + sd, X(EL), X(F4), 'arm1_' + sd), ('leg_' + sd, X((.50, .05, -1.30)), X((.55, -.02, -2.02)), 'body')]
    arm = make_armature('EchoRig', [(n, Vector(h) * S, Vector(t) * S, p) for n, h, t, p in B])
    for o, b in PARTS:
        if isinstance(b, str): skin(o, arm, rigid=b)
        else:
            g = {}
            for i, w in enumerate(b):
                for bn, x in w.items(): g.setdefault(bn, o.vertex_groups.get(bn) or o.vertex_groups.new(name=bn)).add([i], x, 'REPLACE')
    mesh = join([o for o, _ in PARTS], 'OldEcho'); bind(mesh, arm)
    for p in mesh.data.polygons: p.use_smooth = False
    return arm, mesh
def wing(a, b, spread=0.0, sweep=0.0, d=None, only=None, f4=0.0):
    """a = shoulder, b = elbow (degrees, up positive), spread > 0 opens the fingers, < 0 folds them, sweep = forward (+) or back."""
    d = d if d is not None else {}
    for s, sd in ((1, 'p'), (-1, 'n')):
        if only and sd != only: continue
        d['arm1_' + sd] = ('w', 0, -a * s, -sweep * s); d['arm2_' + sd] = ('w', 0, -b * s, -sweep * .4 * s)
        for k, f in enumerate((1.0, .62, .30)): d[f'f{k + 1}_' + sd] = ('w', 0, -spread * f * s, -sweep * .25 * s)
        d['f4_' + sd] = ('w', 0, -(b * .4 + spread * .2 + f4) * s, 0)
    return d
def face(jaw=0, lid=0, brow=0, ear=0, twist=0, head=(0, 0, 0)):
    """lid > 0 closes, brow > 0 up, ear > 0 forward/up, < 0 flat back; twist turns the ears different ways."""
    d = {'jaw': ('w', jaw, 0, 0), 'head': ('w', *head)}
    for s, sd in ((1, 'p'), (-1, 'n')): d['lid_' + sd] = ('w', lid, 0, 0); d['brow_' + sd] = ('w', 0, -brow * s, 0); d['ear_' + sd] = ('w', ear, -(min(0, ear) * .35) * s, twist * (1 if s > 0 else .3))
    return d
def P(w, f, z=0, body=(0, 0, 0), leg=0, root=None, x=0, y=0): d = {**w, **f, 'body': ('w', *body)}; d['root'] = root or ('loc', x * S, z * S, -y * S); [d.__setitem__('leg_' + q, ('w', leg, 0, 0)) for q in 'pn']; return d
def echo_actions(arm):
    A = lambda *a, **k: action(arm, *a, **k)
    A('Hover', 40, {0: P(wing(24, 8, 10), face(0, 8, 0, 0), -.10, (6, 0, 0), 10), 10: P(wing(2, 14, 18), face(0, 10, 0, 4), .05, (8, 0, 0), 14), 20: P(wing(-24, -8, 4), face(0, 8, 0, 0), .16, (6, 0, 0), 8), 30: P(wing(0, -20, -22), face(0, 6, 0, -4), .02, (4, 0, 0), 4), 40: P(wing(24, 8, 10), face(0, 8, 0, 0), -.10, (6, 0, 0), 10)})
    fl = lambda a, b, c, z: P(wing(a, b, c, 8), face(0, 14, -4, -30, 0, (-34, 0, 0)), z, (46, 0, 0), 30); A('Fly', 32, {0: fl(30, 10, 12, -.10), 8: fl(4, 16, 18, 0), 16: fl(-30, -8, 0, .18), 24: fl(-2, -24, -26, .04), 32: fl(30, 10, 12, -.10)})
    ls = lambda t, h, q: P(wing(-6, 10, -10 + q), face(4, -14, 16, 14, t, (4, h * .5, h)), 0, (4, 0, 0), 8); A('Listen', 72, {0: ls(0, 0, 0), 14: ls(26, 26, 3), 32: ls(26, 26, 0), 46: ls(-26, -26, 3), 62: ls(-26, -26, 0), 72: ls(0, 0, 0)})          # she tilts her head, the ears turn on their own
    h0 = P(wing(10, 6, 0), face(0, 8), 0); up = P(wing(48, 22, 20, 10), face(16, -20, 14, 10, 0, (-16, 0, 0)), .5, (-14, 0, 0), -20); dn = P(wing(-34, -26, -10, 46), face(40, 4, -14, -26, 0, (8, 0, 0)), -1.0, (34, 0, 0), -55); A('Strike', 46, {0: h0, 16: up, 24: up, 29: dn, 36: dn, 46: h0}, loop=False)          # 16 to 24: the warning, 29: she lands
    sc = lambda k: P(wing(40 + k, 14, 22), face(44, 22, -16, -16 + k, 0, (-22, 0, k)), .1, (-10, 0, 0), 0); A('Screech', 60, {0: h0, 10: sc(0), 14: sc(3), 18: sc(-3), 22: sc(3), 26: sc(-3), 30: sc(3), 34: sc(-3), 38: sc(3), 44: sc(0), 60: h0}, loop=False)
    A('Hit', 18, {0: h0, 4: P(wing(-20, 26, -30, -14), face(34, 30, 10, -30, 0, (-30, 14, 10)), -.1, (-24, 0, 8), 30), 18: h0}, loop=False)
    dz = lambda k, j: P(wing(-62, 34, -34, 18), face(14, -6 + 4 * j, 10, 4, 20 * k, (10 + 5 * j, 13 * k, 0)), -.0, (10, 5 * k, 0), -78); A('Dizzy', 60, {0: dz(0, 1), 15: dz(1, 0), 30: dz(0, -1), 45: dz(-1, 0), 60: dz(0, 1)})          # sitting on the floor
    cv = lambda k: P(wing(6 + k, 104, -128, 30, f4=-10), face(6, 34, -12, -38, 0, (12, 0, 5 * k)), 0, (6, 0, 0), 0); A('CoverEars', 48, {0: h0, 10: cv(0), 18: cv(2), 26: cv(-2), 34: cv(2), 48: cv(0)}, loop=False)
    def hang(k, turn=0, lid=62):
        d = P(wing(-100, 134, -100, 34, f4=76), face(0, lid, -8, -20, 0, (16 + k, 0, 0)), 0, (0, 0, 0), 0); d['root'] = ('w', 0, 180, turn); d['body'] = ('w', 2 * k, 0, 0); return d
    A('Hang', 80, {0: hang(0), 40: hang(2), 80: hang(0)}); A('Sulk', 50, {0: hang(0, 0, 10), 12: hang(0, 0, 10), 30: hang(0, 170, 40), 50: hang(1, 170, 60)}, loop=False)          # she turns her back on them
if __name__ == '__main__':
    from export_table import material_table
    out = sys.argv[-1]; tab = os.path.join(out, 'CharacterMaterials.json'); TB = json.load(open(tab)); TB['materials'] = [m for m in TB['materials'] if not m['name'].startswith('Echo_')]
    reset(); [bpy.data.actions.remove(a) for a in list(bpy.data.actions)]
    arm, mesh = build_echo(); echo_actions(arm); export_fbx(os.path.join(out, 'OldEcho.fbx'), arm, mesh); TB['materials'] += material_table(mesh); json.dump(TB, open(tab, 'w'), indent=1); print('EXPORTED', tri_count([mesh]), len(mesh.data.materials), [round(v, 2) for v in mesh.dimensions])
