# The thunderbird (P, Dec 22): golden storm guardian, child of the Tempest. About 13 m across the wings, 5 m long.
# Usage: python3 rig_thunder.py <Art/Characters folder>   writes Thunderbird.fbx and adds its colours to CharacterMaterials.json.
# Faces Blender -Y like Flex and Nyx, wings out along X. An original design: no tribal or totem art.
import sys, os, math, json, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix, noise
from kit import reset, mat
from rig_common import *

COL = {'gold': '#e3a428', 'amber': '#c4741c', 'bronze': '#7f4517', 'dark': '#43281a', 'cream': '#ffe3a0', 'storm': '#33476f', 'cloud': '#5a6b93', 'cloudlt': '#a9b9dc', 'cloudw': '#dfe8fb',
       'beak': '#2b2b38', 'talon': '#20212c', 'leg': '#b8782a', 'bolt': '#8fefff', 'eye': '#ffc21a', 'pupil': '#06121c', 'eyelt': '#f4feff'}
MM, PARTS = {}, []
def M(n):
    if n not in MM:
        c = COL[n]
        if n == 'bolt': MM[n] = mat(n, c, rough=0.2, emit='#5fdcff', emit_str=1.7, coat=0.0)
        elif n == 'eye': MM[n] = mat(n, c, rough=0.1, emit='#ff9d00', emit_str=.55, coat=0.0)
        elif n == 'eyelt': MM[n] = mat(n, c, rough=0.1, emit='#ffffff', emit_str=1.0, coat=0.0)
        elif n in ('beak', 'talon'): MM[n] = mat(n, c, rough=0.25, metal=0.2, coat=0.0)
        else: MM[n] = mat(n, c, rough=0.55 if n in ('gold', 'cream', 'amber') else 0.75, metal=0.15 if n == 'gold' else 0.0, coat=0.0)
    return MM[n]

def put(name, bm, mats, bone, smooth=True):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    for m in ([mats] if isinstance(mats, str) else mats): me.materials.append(M(m))
    for p in me.polygons: p.use_smooth = smooth
    o = bpy.data.objects.new(name, me); bpy.context.collection.objects.link(o); PARTS.append((o, bone)); return o

def loft(name, pts, m, bone, n=14, up=(0, 0, 1), smooth=True):
    """pts = [(centre, half width, half height)] along a path."""
    bm = bmesh.new(); R = []; C = [Vector(p[0]) for p in pts]
    for i, (c, w, h) in enumerate(pts):
        d = (C[min(i + 1, len(C) - 1)] - C[max(i - 1, 0)]).normalized(); s = d.cross(Vector(up)); s = s.normalized() if s.length > 1e-4 else Vector((1, 0, 0)); u = s.cross(d)
        R.append([bm.verts.new(Vector(c) + s * math.cos(a) * w + u * math.sin(a) * h) for a in [k / n * math.tau for k in range(n)]])
    for a, b in zip(R, R[1:]):
        for k in range(n): bm.faces.new((a[k], a[(k + 1) % n], b[(k + 1) % n], b[k]))
    bm.faces.new(R[0][::-1]); bm.faces.new(R[-1]); return put(name, bm, m, bone, smooth)

def egg(name, c, r, m, bone, rot=None, sub=3, j=0.0):
    bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=sub, radius=1)
    if j:
        for v in bm.verts: v.co *= 1 + j * noise.noise(v.co * 1.4 + Vector(c) * 3)
    bmesh.ops.transform(bm, matrix=Matrix.Translation(c) @ (rot.to_4x4() if rot else Matrix()) @ Matrix.Diagonal((*r, 1)), verts=bm.verts); return put(name, bm, m, bone, j < 0.2)

def feather(base, d, up, L, w, cols, bone, bend=0.10, tip=0.72, seg=7, side=0.0):
    """One solid feather: vane in two colours with a raised spine, bending down (bend) and sideways (side) toward the tip."""
    base, d, up = Vector(base), Vector(d).normalized(), Vector(up); s = d.cross(up).normalized(); up = s.cross(d); bm = bmesh.new(); R = []; T = []
    for k in range(seg + 1):
        t = k / seg; wd = w * (0.35 + 0.65 * math.sin(math.pi * min(1, t * 1.15 + .12)) ** .7) if t < .8 else w * .98 * (1 - ((t - .8) / .2) ** 1.7 * .93)
        c = base + d * L * t - up * bend * L * t * t + s * side * L * t * t; h = w * .16 * (1 - t * .7)
        R.append([bm.verts.new(c + s * wd * x + up * y) for x, y in ((-1, -h * .4), (0, h), (1, -h * .4), (0, -h * .9))]); T.append(t)
    for i in range(seg):
        for j in range(4): f = bm.faces.new((R[i][j], R[i][(j + 1) % 4], R[i + 1][(j + 1) % 4], R[i + 1][j])); f.material_index = 1 if T[i] >= tip - 1e-6 else 0
    bm.faces.new(R[0][::-1]); f = bm.faces.new(R[-1]); f.material_index = 1; return put('feather', bm, cols, bone, False)

def bolt(a, b, up, r, bone, n=6, amp=.10, seed=0, fork=False):
    """A zigzag of lightning lying on the surface."""
    a, b = Vector(a), Vector(b); d = b - a; s = d.normalized().cross(Vector(up)).normalized(); L = d.length; P = [a + d * (k / n) + s * L * amp * (0 if k in (0, n) else (1 if k % 2 else -1) * (.7 + .5 * abs(math.sin(k * 2.3 + seed)))) for k in range(n + 1)]
    for k, (p, q) in enumerate(zip(P, P[1:])):
        r0, r1 = r * 1.35 * (1 - .80 * k / n), r * 1.35 * (1 - .80 * (k + 1) / n); loft('bolt', [(p, r0, r0 * .7), (q, r1, r1 * .7)], 'bolt', bone, n=5, up=up, smooth=False)
        if fork and k in (n // 3, n // 3 * 2): e = q + d.normalized() * L * .13 + s * L * amp * (1.5 if k % 2 else -1.5); loft('bolt', [(q, r1 * .8, r1 * .55), (e, r1 * .15, r1 * .15)], 'bolt', bone, n=4, up=up, smooth=False)

SH, EL, WR, TP = Vector((.52, -.25, .30)), Vector((1.95, -.62, .52)), Vector((3.75, -.80, .58)), Vector((5.35, -.10, .48))

def build_thunder():
    MM.clear(); PARTS.clear(); rnd = random.Random(7)
    # body, neck
    loft('body', [((0, -1.02, .10), .20, .22), ((0, -.86, .06), .44, .46), ((0, -.55, .02), .60, .60), ((0, -.10, .02), .62, .56), ((0, .45, .08), .50, .44), ((0, .95, .14), .32, .28), ((0, 1.30, .18), .14, .12)], 'amber', 'body', n=18)
    loft('neck', [((0, -.70, .22), .42, .42), ((0, -1.05, .48), .33, .34), ((0, -1.34, .72), .27, .28), ((0, -1.56, .86), .25, .25)], 'gold', 'neck', n=16)
    # belly and chest feathers, storm blue underneath, gold on top
    prof = [(-1.02, .20, .22, .10), (-.86, .44, .46, .06), (-.55, .60, .60, .02), (-.10, .62, .56, .02), (.45, .50, .44, .08), (.95, .32, .28, .14), (1.30, .14, .12, .18)]
    def skinat(y):
        for a, b in zip(prof, prof[1:]):
            if y <= b[0]: t = max(0, (y - a[0]) / (b[0] - a[0])); return [a[k] + (b[k] - a[k]) * t for k in (1, 2, 3)] + [((b[1] + b[2]) - (a[1] + a[2])) / 2 / (b[0] - a[0])]
        return [.14, .12, .18, -.5]
    for row in range(3, 13):
        y = -1.03 + .165 * row; w, h, zc, sl = skinat(y); n = max(7, int(15 * (w + .12) / .74))
        for c in range(n):
            a = math.tau * (c + (.5 if row % 2 else 0)) / n; nr = Vector((math.sin(a), 0, math.cos(a))); nrm = (nr + Vector((0, -sl * .8, 0))).normalized(); p = Vector((nr.x * w, y, zc + nr.z * h)) + nrm * .012; low = nr.z < -.45
            d = (Vector((0, 1, 0)) - nrm * nrm.y).normalized() + nrm * .15
            feather(p, d, nrm, .40, .150 * (.7 + .3 * w / .6), (('storm', 'cloudlt') if low and row > 3 else ('gold', 'cream') if (row + c) % 3 else ('amber', 'cream')), 'body', bend=.04, seg=4)
    for row in range(5):
        t = row / 4; c = Vector((0, -.86, .32)).lerp(Vector((0, -1.52, .84)), t); r = .40 - .15 * t; ax = Vector((0, -.66, .52)).normalized(); s = Vector((1, 0, 0)); u = s.cross(ax)
        for k in range(12): a = k / 12 * math.tau + row * .26; n = s * math.cos(a) + u * math.sin(a); feather(c + n * r, -ax + n * .30, n, .40 - .05 * t, .10, ('gold', 'cream') if (row + k) % 3 else ('amber', 'cream'), 'neck', bend=.02, seg=4)
    # storm-cloud ruff: he carries his own weather
    for row in range(8):                                                                                  # the bib: feathers down the front of his chest
        el = math.radians(52 - 17 * row); n = max(5, int(11 * math.cos(el) ** .5) + 2)
        for c in range(n):
            az = math.radians(-92 + 184 * (c + (.5 if row % 2 else 0)) / n); nr = Vector((math.sin(az) * math.cos(el), -math.cos(az) * math.cos(el), math.sin(el))); p = Vector((0, -.56, .03)) + Vector((nr.x * .63, nr.y * .50, nr.z * .60)); d = Vector((0, .42, -1)); d = (d - nr * d.dot(nr)).normalized() + nr * .14
            feather(p, d, nr, .36, .125, ('cream', 'gold') if row < 3 and abs(math.sin(az)) < .45 else ('gold', 'cream') if (row + c) % 3 else ('amber', 'cream'), 'body', bend=.05, seg=4)
    for k in range(15):                                                                                  # storm-cloud ruff: he carries his own weather
        a = math.radians(-28 + 236 * k / 14); n = Vector((math.cos(a), 0, math.sin(a))); q = .25 + .07 * math.sin(k * 2.9); cy = -.42 + .13 * math.sin(k * 1.7)
        egg('cloud', Vector((n.x * .56, cy, .10 + n.z * .46)), (q * 1.12, q * 1.05, q * .95), ('cloudlt', 'cloudw', 'cloudlt', 'cloud')[k % 4], 'body', sub=3, j=.06)
        egg('cloud', Vector((n.x * .66, cy + .24, .12 + n.z * .52)), (q * .75,) * 3, ('cloudw', 'cloud', 'cloudlt')[k % 3], 'body', sub=2, j=.06)
    # head
    H = Vector((0, -1.72, .95))
    loft('skull', [((0, -1.46, .88), .15, .16), ((0, -1.58, .93), .245, .235), ((0, -1.74, .965), .265, .235), ((0, -1.92, .945), .215, .185), ((0, -2.06, .905), .135, .125)], 'cream', 'head', n=18)
    loft('beaktop', [((0, -1.98, .945), .130, .105), ((0, -2.14, .955), .112, .095), ((0, -2.32, .915), .080, .080), ((0, -2.45, .820), .046, .058), ((0, -2.485, .700), .014, .022)], 'beak', 'head', n=12)
    loft('beaklow', [((0, -1.98, .845), .098, .042), ((0, -2.16, .835), .076, .036), ((0, -2.31, .815), .036, .020)], 'beak', 'jaw', n=10)
    for s in (-1, 1):
        egg('nostril', (s * .078, -2.13, .985), (.012, .030, .014), 'pupil', 'head', sub=1)
        q = Matrix.Rotation(math.radians(s * -24), 3, 'Z') @ Matrix.Rotation(math.radians(s * 8), 3, 'Y')      # a big raptor's eye, deep under a hard brow
        ec = Vector((s * .205, -1.880, .988)); at = lambda o, y=0, z=0: ec + q @ Vector((s * o, y, z))
        egg('socket', at(0), (.052, .128, .106), 'dark', 'head', rot=q); egg('eye', at(.020), (.050, .098, .084), 'eye', 'head', rot=q); egg('pupil', at(.054, -.012, 0), (.022, .040, .056), 'pupil', 'head', rot=q); egg('eyelt', at(.072, -.030, .026), (.010, .016, .018), 'eyelt', 'head', rot=q, sub=2)
        loft('brow', [((s * .120, -2.085, .995), .040, .022), ((s * .205, -1.975, 1.050), .062, .036), ((s * .262, -1.850, 1.092), .066, .038), ((s * .285, -1.690, 1.150), .050, .030), ((s * .300, -1.480, 1.235), .006, .006)], 'bronze', 'head', n=6, smooth=False)
        for k in range(4): feather((s * (.215 + .018 * k), -1.90 + .085 * k, 1.085 + .022 * k), (s * .34, 1, .34 + .05 * k), (s * .3, -.2, 1), .34 + .05 * k, .058, ('gold', 'cream') if k % 2 else ('amber', 'cream'), 'head', bend=.02, seg=4)
        fm = lambda x, y, z: Vector((s * x, y, z)); Z = [fm(.196, -2.02, .885), fm(.250, -1.90, .835), fm(.252, -1.83, .882), fm(.290, -1.69, .800), fm(.290, -1.62, .850), fm(.335, -1.40, .745)]      # the mark under his eye: flat, wide, sharp at the end
        for k, (a, b_) in enumerate(zip(Z, Z[1:])): w0, w1 = .034 * (1 - .17 * k), .034 * (1 - .17 * (k + 1)); loft('bolt', [(a, .012, w0), (b_, .010, max(.004, w1))], 'bolt', 'head', n=5, up=(0, 0, 1), smooth=False)
        for k in range(4): feather((s * .20, -1.66 + .06 * k, .90 - .055 * k), (s * .38, 1, -.10 - .15 * k), (s, 0, .4), .34, .070, ('gold', 'cream'), 'head', bend=-.04, seg=4)
    sk = [(-1.44, .16, .17, .875), (-1.58, .245, .235, .93), (-1.74, .265, .235, .965), (-1.92, .215, .185, .945), (-2.04, .150, .135, .910)]      # small feathers all over his head
    def hs(y):
        for a, b in zip(sk, sk[1:]):
            if y >= b[0]: t = (y - a[0]) / (b[0] - a[0]); t = max(0, min(1, t)); return [a[k] + (b[k] - a[k]) * t for k in (1, 2, 3)]
        return sk[-1][1:]
    for row in range(8):
        y = -2.01 + .072 * row; w, h, zc = hs(y); n = 15
        for c in range(n):
            a = math.tau * (c + (.5 if row % 2 else 0)) / n; nr = Vector((math.sin(a), 0, math.cos(a))); up_ = math.degrees(math.acos(max(-1, min(1, nr.z))))
            if row < 6 and 34 < up_ < 118 and -2.03 < y + .06 < -1.66: continue      # leave the eye and the mark clear
            p = Vector((nr.x * w, y, zc + nr.z * h)); nn = (nr + Vector((0, -.35 if row < 3 else 0, 0))).normalized(); feather(p, Vector((0, 1, 0)) + nn * .20, nn, .20 + .012 * row, .062, ('cream', 'cloudw') if row < 5 else ('cream', 'gold') if (row + c) % 2 else ('gold', 'cream'), 'head', bend=.03, seg=3)
    for k in range(9):                                                                                   # swept crest, the middle ones tipped with light
        a = (k - 4) / 4; feather(H + Vector((a * .15, .02 + .10 * abs(a), .20 - .06 * abs(a))), (a * .42, 1, .78 - .42 * abs(a)), (0, -.5, 1), .86 - .32 * abs(a), .085, ('gold', 'bolt') if abs(a) < .6 else ('amber', 'cream'), 'head', bend=.18, tip=.70, seg=7)
    # wings (built on +X, mirrored)
    for s, sd in ((1, 'p'), (-1, 'n')):
        X = lambda v: Vector((v[0] * s, v[1], v[2])); up = Vector((0, 0, 1))
        for a, b, r0, r1, bn in ((SH, EL, .27, .19, 'wing1_'), (EL, WR, .19, .13, 'wing2_'), (WR, TP, .13, .045, 'wing3_')): loft('arm', [(X(a.lerp(b, t)), (r0 + (r1 - r0) * t) * k * 1.15, (r0 + (r1 - r0) * t) * k) for t, k in ((-.04, .6), (.05, 1), (.5, 1.02), (.95, 1), (1.04, .6))], 'gold', bn + sd, n=12)
        for k in range(11):                                                                              # primaries: the long fingers
            t = k / 10; b = WR.lerp(TP, .04 + .96 * t); an = math.radians(82 - 74 * t ** 1.15); L = 2.05 + .75 * math.sin(math.pi * (.25 + .62 * t)); d = (math.cos(an), math.sin(an), -.02)
            feather(X(b) - up * .02, X(d), up, L, .205, ('bronze', 'dark') if k % 2 else ('amber', 'dark'), 'wing3_' + sd, bend=-.07, side=.05 * s, tip=.62, seg=8)
            e = b + Vector(d).normalized() * L * .16; f = b + Vector(d).normalized() * L * .80
            if k % 2 == 0: bolt(X(e) + up * .035, X(f) + up * (.035 + .040 * L), up, .017, 'wing3_' + sd, n=7, amp=.034, seed=k, fork=True); bolt(X(e) - up * .035, X(f) - up * (.035 - .055 * L), up, .017, 'wing3_' + sd, n=7, amp=.030, seed=k + 1)
        for k in range(14):                                                                              # secondaries
            t = k / 13; inner = t < .46; b = SH.lerp(EL, t / .46) if inner else EL.lerp(WR, (t - .46) / .54); L = 1.30 + .62 * t
            feather(X(b) - up * .03, X((.05 + .16 * t, 1, -.04)), up, L, .205, ('bronze', 'gold') if k % 2 else ('amber', 'gold'), ('wing1_' if inner else 'wing2_') + sd, bend=-.03, tip=.74, seg=6)
        for row, (L, w, c1, c2, n) in enumerate(((1.02, .185, 'amber', 'cream', 17), (.70, .165, 'gold', 'cream', 18), (.44, .145, 'gold', 'cream', 19))):   # coverts, three rows on top
            for k in range(n):
                t = k / (n - 1); b, bn = (SH.lerp(EL, t / .3), 'wing1_') if t < .3 else (EL.lerp(WR, (t - .3) / .38), 'wing2_') if t < .68 else (WR.lerp(TP, (t - .68) / .32), 'wing3_'); a = .06 + .20 * t + (.75 * max(0, (t - .66) / .34) ** 1.3)
                feather(X(b) + up * (.075 + .055 * row - .05 * t) + Vector((0, -.05 * row, 0)), X((a, 1, -.02)), up, L * (1 - .28 * t), w * (1 - .18 * t), (c1, c2), bn + sd, bend=.03, tip=.75, seg=4)
        for row, (L, n) in enumerate(((.95, 14), (.58, 14))):                                             # storm-blue lining underneath
            for k in range(n):
                t = k / (n - 1); b, bn = (SH.lerp(EL, t / .3), 'wing1_') if t < .3 else (EL.lerp(WR, (t - .3) / .38), 'wing2_') if t < .68 else (WR.lerp(TP, (t - .68) / .32), 'wing3_'); a = .06 + .20 * t + (.75 * max(0, (t - .66) / .34) ** 1.3)
                feather(X(b) - up * (.10 + .05 * row), X((a, 1, .02)), -up, L * (1 - .25 * t), .19, ('storm', 'cloudlt') if row == 0 else ('cloud', 'cloudlt'), bn + sd, bend=.02, tip=.75, seg=4)
        for row, (ang, c1) in enumerate(((52, 'gold'), (12, 'amber'), (-30, 'gold'), (-68, 'storm'))):       # small scales of feather wrapped round the front edge
            for k in range(24):
                t = (k + (.5 if row % 2 else 0)) / 24; b, bn, ax, rr = (SH.lerp(EL, t / .3), 'wing1_', EL - SH, .27 - .08 * t / .3) if t < .3 else (EL.lerp(WR, (t - .3) / .38), 'wing2_', WR - EL, .19 - .06 * (t - .3) / .38) if t < .68 else (WR.lerp(TP, (t - .68) / .32), 'wing3_', TP - WR, .13 - .085 * (t - .68) / .32)
                nr = (Vector((0, -math.cos(math.radians(ang)), math.sin(math.radians(ang)))) - ax.normalized() * .25).normalized(); feather(X(b + nr * rr * 1.02), X(ax.normalized() + nr * .16 + Vector((0, .25, 0))), X(nr), .40 - .12 * t, .125 - .05 * t, (c1, 'cloudlt' if c1 == 'storm' else 'cream'), bn + sd, bend=.04, seg=4)
        for k in range(4): egg('cloudp', X(SH.lerp(EL, .02 + .15 * k)) + Vector((0, -.06 + .05 * (k % 2), .10)), ((.30 - .05 * k) * 1.1, .30 - .05 * k, (.30 - .05 * k) * .85), ('cloudlt', 'cloudw', 'cloud', 'cloudlt')[k], 'wing1_' + sd, sub=3, j=.06)
        egg('wristglow', X(WR) + Vector((0, -.12, .03)), (.085, .085, .085), 'bolt', 'wing2_' + sd, sub=2)
        # legs
        hp, kn, an_ = Vector((.26, .42, -.28)), Vector((.33, .20, -.66)), Vector((.33, .44, -1.02)); loft('thigh', [(X(hp), .22, .24), (X(hp.lerp(kn, .5)), .20, .21), (X(kn), .10, .10)], 'amber', 'thigh_' + sd)
        for k in range(8): a = k / 8 * math.tau; n = Vector((math.cos(a), math.sin(a), 0)); feather(X(hp.lerp(kn, .25)) + n * .18, n * .28 + Vector((0, .15, -1)), n, .46, .10, ('gold', 'cream') if k % 2 else ('amber', 'cream'), 'thigh_' + sd, seg=4)
        loft('shank', [(X(kn), .075, .075), (X(kn.lerp(an_, .5)), .058, .058), (X(an_), .070, .070)], 'leg', 'foot_' + sd, n=9)
        for k, a in enumerate((-32, 0, 32, 180)):
            r = math.radians(a); d = Vector((math.sin(r), -math.cos(r), 0)); L = .30 if k < 3 else .22; A = X(an_); d = Vector((d.x * s, d.y, 0)); loft('toe', [(A, .055, .050), (A + d * L * .55 + Vector((0, 0, -.02)), .050, .046), (A + d * L + Vector((0, 0, -.07)), .040, .040)], 'leg', 'foot_' + sd, n=8)
            loft('claw', [(A + d * L * .96 + Vector((0, 0, -.06)), .036, .036), (A + d * (L + .12) + Vector((0, 0, -.10)), .028, .028), (A + d * (L + .19) + Vector((0, 0, -.24)), .005, .005)], 'talon', 'foot_' + sd, n=7)
    # tail fan
    for k in range(11):
        a = (k - 5) / 5; feather((a * .12, 1.10, .16 - .03 * abs(a)), (a * .62, 1, .02), (0, 0, 1), 1.95 - .42 * abs(a), .205, ('bronze', 'gold') if k % 2 else ('amber', 'bolt' if k == 5 else 'gold'), 'tail', bend=.05, tip=.76 if k % 2 or k != 5 else .84, seg=8)
        if k in (1, 3, 7, 9): bolt((a * .30, 1.45, .20), (a * 1.05, 2.60, .12), (0, 0, 1), .016, 'tail', n=6, amp=.035, seed=k)
    for k in range(7): a = (k - 3) / 3; feather((a * .16, .92, .32), (a * .45, 1, .06), (0, 0, 1), .85, .15, ('gold', 'cream'), 'tail', bend=.04, seg=5)
    def ch(el, x):                                                                                       # a point just above the bib
        e = math.radians(el); az = math.asin(max(-1, min(1, x / .63 / math.cos(e)))); nr = Vector((math.sin(az) * math.cos(e), -math.cos(az) * math.cos(e), math.sin(e))); return tuple(Vector((0, -.56, .03)) + Vector((nr.x * .63, nr.y * .50, nr.z * .60)) + nr * .135)
    Q = [(34, 0), (16, .12), (9, -.06), (-14, .11), (-22, -.05), (-52, .05)]                              # the lightning down his chest
    for k, ((a, x0), (b, x1)) in enumerate(zip(Q, Q[1:])): loft('bolt', [(ch(a, x0), .050 - .007 * k, .026), (ch(b, x1), .050 - .007 * (k + 1), .022)], 'bolt', 'body', n=6, smooth=False)
    for (a, x0, b, x1) in ((9, -.06, -2, -.20), (-2, -.20, -20, -.24), (-14, .11, -4, .25), (-4, .25, -22, .32), (16, .12, 24, .27), (24, .27, 10, .36)): loft('bolt', [(ch(a, x0), .028, .018), (ch(b, x1), .005, .008)], 'bolt', 'body', n=5, smooth=False)
    B = [('root', (0, 0, 0), (0, 0, .5), None), ('body', (0, .3, .05), (0, -.6, .05), 'root'), ('neck', (0, -.80, .28), (0, -1.45, .80), 'body'), ('head', (0, -1.50, .88), (0, -2.05, .95), 'neck'), ('jaw', (0, -1.92, .86), (0, -2.30, .82), 'head'), ('tail', (0, 1.0, .16), (0, 2.6, .14), 'body')]
    for s, sd in ((1, 'p'), (-1, 'n')):
        X = lambda v: (v[0] * s, v[1], v[2]); B += [('wing1_' + sd, X(SH), X(EL), 'body'), ('wing2_' + sd, X(EL), X(WR), 'wing1_' + sd), ('wing3_' + sd, X(WR), X(TP), 'wing2_' + sd), ('thigh_' + sd, X((.26, .42, -.28)), X((.33, .20, -.66)), 'body'), ('foot_' + sd, X((.33, .20, -.66)), X((.33, .44, -1.02)), 'thigh_' + sd)]
    arm = make_armature('ThunderRig', B)
    for o, b in PARTS: skin(o, arm, rigid=b)
    mesh = join([o for o, _ in PARTS], 'Thunderbird'); bind(mesh, arm)
    for m in mesh.data.materials: m.name = 'Thunder_' + m.name.split('.')[0]
    return arm, mesh

def wings(a, b, c, sweep=0.0, sweep3=0.0):
    """Wing angles in degrees, up positive: at the shoulder, elbow and wrist; sweep = folded back."""
    d = {}
    for s, sd in ((1, 'p'), (-1, 'n')): d['wing1_' + sd] = ('w', 0, -a * s, sweep * s); d['wing2_' + sd] = ('w', 0, -b * s, sweep * .4 * s); d['wing3_' + sd] = ('w', 0, -c * s, sweep3 * s)
    return d
TUCK = {'thigh_p': ('w', 38, 0, 0), 'thigh_n': ('w', 38, 0, 0), 'foot_p': ('w', 30, 0, 0), 'foot_n': ('w', 30, 0, 0)}
def thunder_actions(arm):
    fly = lambda a, b, c, z, h: {**wings(a, b, c), **TUCK, 'root': ('loc', 0, z, 0), 'neck': ('w', h, 0, 0), 'head': ('w', -h, 0, 0), 'tail': ('w', h * 1.5, 0, 0)}
    action(arm, 'Fly', 32, {0: fly(34, 10, 8, -.10, 2), 6: fly(12, 16, 20, 0, 0), 12: fly(-20, 4, 18, .16, -3), 16: fly(-30, -14, -8, .20, -3), 22: fly(-6, -30, -26, .06, 0), 28: fly(26, -8, -18, -.08, 2), 32: fly(34, 10, 8, -.10, 2)})
    gl = lambda k: {**wings(7 + 2 * k, 2, 4 + 2 * k), **TUCK, 'body': ('w', 0, 3 * k, 0), 'head': ('w', 0, 0, 8 * k), 'tail': ('w', 2 * k, 0, 0)}
    action(arm, 'Glide', 60, {0: gl(0), 15: gl(1), 30: gl(0), 45: gl(-1), 60: gl(0)})
    hv = lambda a, b, c, z: {**wings(a, b, c, -14), 'root': ('loc', 0, z, 0), 'body': ('w', -48, 0, 0), 'neck': ('w', 22, 0, 0), 'head': ('w', 26, 0, 0), 'tail': ('w', 26, 0, 0), 'thigh_p': ('w', -8, 0, 0), 'thigh_n': ('w', -8, 0, 0), 'foot_p': ('w', -22, 0, 0), 'foot_n': ('w', -22, 0, 0)}
    action(arm, 'Hover', 28, {0: hv(38, 10, 8, -.12), 7: hv(2, 14, 20, .06), 14: hv(-28, -10, -6, .16), 21: hv(6, -26, -24, 0), 28: hv(38, 10, 8, -.12)})
    dv = lambda k: {**wings(10, -6, -4, 40 + 2 * k, 26), **TUCK, 'body': ('w', 30, 0, 0), 'neck': ('w', -8, 0, 0), 'head': ('w', -10, 0, 0), 'tail': ('w', -6 + k, 0, 0)}
    action(arm, 'Dive', 16, {0: dv(0), 8: dv(1), 16: dv(0)})
    c0 = hv(18, 6, 6, 0); act = {0: c0, 10: hv(62, 24, 18, .10), 14: hv(62, 24, 18, .10)}                   # wings up: the warning
    cl = hv(-6, 0, 0, 0)
    for s, sd in ((1, 'p'), (-1, 'n')): cl['wing1_' + sd] = ('w', 0, 38 * s, -48 * s); cl['wing2_' + sd] = ('w', 0, 14 * s, -20 * s); cl['wing3_' + sd] = ('w', 0, 6 * s, -8 * s)
    cl['jaw'] = ('w', 24, 0, 0); act[18] = cl; act[24] = cl; act[36] = c0; action(arm, 'Clap', 36, act, loop=False)      # frame 18: thunder and lightning
    gr = hv(24, 8, 6, 0); g2 = hv(48, 14, 10, .05); g2.update({'thigh_p': ('w', -58, 0, 0), 'thigh_n': ('w', -58, 0, 0), 'foot_p': ('w', -30, 0, 0), 'foot_n': ('w', -30, 0, 0), 'jaw': ('w', 26, 0, 0)}); action(arm, 'Grab', 24, {0: gr, 8: g2, 13: g2, 24: gr}, loop=False)
    cry = hv(30, 10, 8, 0); c2 = hv(52, 18, 14, .05); c2.update({'neck': ('w', -14, 0, 0), 'head': ('w', -18, 0, 0), 'jaw': ('w', 34, 0, 0)}); action(arm, 'Cry', 40, {0: cry, 10: c2, 28: c2, 40: cry}, loop=False)
    ht = hv(-14, 20, 26, -.2); ht.update({'head': ('w', 40, 0, 20), 'jaw': ('w', 26, 0, 0)}); action(arm, 'Hit', 16, {0: hv(10, 0, 0, 0), 4: ht, 16: hv(10, 0, 0, 0)}, loop=False)
    pe = lambda k, d=0: {**wings(-20 + k, 4, -6, 62, 60), 'body': ('w', -34 + d * .5, 0, 0), 'neck': ('w', 16 + d, 0, 0), 'head': ('w', 16 + d * .6 + k, 0, 6 * k), 'tail': ('w', 4, 0, 0), 'thigh_p': ('w', 26 - d * .5, 0, 0), 'thigh_n': ('w', 26 - d * .5, 0, 0), 'foot_p': ('w', 8, 0, 0), 'foot_n': ('w', 8, 0, 0)}
    action(arm, 'Idle', 60, {0: pe(0), 15: pe(1), 30: pe(0), 45: pe(-1), 60: pe(0)}); action(arm, 'Bow', 60, {0: pe(0), 18: pe(0, 34), 40: pe(0, 34), 60: pe(0)}, loop=False)     # it respects you

if __name__ == '__main__':
    from export_table import material_table
    out = sys.argv[-1]; tab = os.path.join(out, 'CharacterMaterials.json'); T = json.load(open(tab)); T['materials'] = [m for m in T['materials'] if not m['name'].startswith('Thunder_')]
    reset()
    for a in list(bpy.data.actions): bpy.data.actions.remove(a)
    arm, mesh = build_thunder(); thunder_actions(arm); export_fbx(os.path.join(out, 'Thunderbird.fbx'), arm, mesh); T['materials'] += material_table(mesh); json.dump(T, open(tab, 'w'), indent=1)
    print('EXPORTED', tri_count([mesh]), len(mesh.data.materials), [round(v, 2) for v in mesh.dimensions])
