# The Siren (P, Dec 23): seen for a moment at Earth's night waterfall, then the boss of her secret water world in World 3. Look waiting for P's OK.
# Usage: python3 rig_siren.py <folder>   writes Siren.fbx and Siren_Materials.json. She faces Blender -Y. One colour family (deep sea to pearl) with gold only in her eyes.
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix
from kit import reset, mat
from rig_common import *
import rig_grey as G, rig_flex_d as F
from rig_grey import egg, limb, hoop, rings
from rig_flex_d import loft, cord
V = Vector; MM = {}
COL = {'skin': '#a9cbd6', 'skin2': '#d3e6ea', 'navy': '#0d2136', 'deep': '#123c52', 'teal': '#1f6f80', 'pearl': '#e9eef0', 'glow': '#6ff2ff', 'veil': '#4fc6d8', 'veil2': '#9fe9f2', 'eye': '#ffc94a', 'dark': '#050a12', 'lip': '#3d7f90', 'white': '#ffffff'}
def M(n):
    if n not in MM:
        c = COL[n]
        if n == 'glow': m = mat(n, c, rough=.2, emit='#38dcff', emit_str=1.6, coat=0)
        elif n == 'eye': m = mat(n, c, rough=.08, emit='#ffb020', emit_str=1.1, coat=.5)
        elif n == 'white': m = mat(n, c, rough=.2, emit=c, emit_str=1.3, coat=0)
        elif n in ('navy', 'deep', 'teal'): m = mat(n, c, metal=.45, rough=.25, coat=.4)
        elif n == 'pearl': m = mat(n, c, metal=.25, rough=.22, coat=.5)
        elif n in ('veil', 'veil2'): m = mat(n, c, rough=.25, emit={'veil': '#1597b8', 'veil2': '#58dcf0'}[n], emit_str=.40, coat=0); m.node_tree.nodes['Principled BSDF'].inputs['Alpha'].default_value = {'veil': .52, 'veil2': .42}[n]
        else: m = mat(n, c, rough=.38, coat=.25)
        MM[n] = m
    return MM[n]
# ---- the line of her tail: hips, down into the water, round behind her and up again beside her
TP = [V(p) for p in ((0, 0, 1.12), (0, .00, .92), (0, .07, .66), (.01, .26, .40), (.10, .62, .22), (.42, .98, .16), (.90, 1.10, .17), (1.32, .84, .22), (1.46, .36, .34), (1.32, -.06, .56), (1.26, -.26, .90), (1.36, -.30, 1.20))]
def spline(P, t):
    n = len(P) - 1; t = max(0, min(.99999, t)) * n; i = int(t); u = t - i; a, b, c, d = P[max(0, i - 1)], P[i], P[i + 1], P[min(n, i + 2)]
    return .5 * ((2 * b) + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u * u + (3 * b - a - 3 * c + d) * u ** 3)
FR = []; f_ = V((0, -1, 0))
for i in range(121):
    p = spline(TP, i / 120); q = (spline(TP, min(1, i / 120 + .004)) - spline(TP, max(0, i / 120 - .004))).normalized(); f_ = (f_ - q * f_.dot(q)).normalized(); FR.append((p, q, f_.copy(), q.cross(f_)))
def at(t): return FR[max(0, min(120, int(round(t * 120))))]
def rad(t): return (.150 + .075 * math.sin(math.pi * min(1, t * 4.2)) if t < .238 else .150) * (1 - .80 * max(0, (t - .16) / .84) ** 1.15)
def off(t, ang, k=1.0): p, q, f, s = at(t); a = math.radians(ang); return p + (f * math.cos(a) + s * math.sin(a)) * rad(t) * k                 # ang: 0 = belly, 180 = back
NT = 9; tbone = lambda t: 'tail%d' % min(NT, 1 + int(t * NT))
def veil(rays, m, bone, r0=.0085, notch=.86, ray='pearl', tip=True):
    """A soft fin: thin bright rays with a see-through skin between them, scalloped at the edge."""
    bm = bmesh.new(); K = len(rays[0])
    for A, B in zip(rays, rays[1:]):
        mid = [(a + b) * .5 for a, b in zip(A, B)]; mid[-1] = mid[-2].lerp(mid[-1], notch if K > 2 else notch)
        for X, Y in ((A, mid), (mid, B)):
            for k in range(K - 1):
                q = [X[k], Y[k], Y[k + 1], X[k + 1]]
                if (q[0] - q[1]).length < 1e-5: q = q[1:] if (q[0] - q[3]).length > 1e-5 else q
                bm.faces.new([bm.verts.new(p) for p in q])
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=.0004); G.put('veil', bm, m, bone)
    for R in rays:
        cord('ray', R, [r0 * (1 - .82 * k / (K - 1)) for k in range(K)], ray, bone, n=5)
        if tip: egg('raytip', R[-1], (r0 * .9,) * 3, 'glow', bone, u=8, v=6)
def fan(o, dirs, L, curl, K=6):
    """Rays from o: dirs = unit vectors, L = lengths, curl = a vector the tips bend toward."""
    out = []
    for d, l in zip(dirs, L): d = V(d).normalized(); out.append([V(o) + d * l * (k / (K - 1)) + V(curl) * l * (k / (K - 1)) ** 2 for k in range(K)])
    return out
HZ = V((0, 0, 1.80)); HX = Matrix.Translation((0, -.012, -.105)) @ Matrix.Translation(HZ) @ Matrix.Scale(1.16, 4) @ Matrix.Translation(-HZ)

def head():
    n0 = len(G.PARTS)
    rings('face', [((0, -.088, 1.862), .016, .014), ((0, -.080, 1.872), .036, .034), ((0, -.056, 1.898), .066, .068), ((0, -.030, 1.935), .092, .098), ((0, -.010, 1.980), .113, .121), ((0, .002, 2.030), .123, .134), ((0, .012, 2.085), .117, .130), ((0, .018, 2.130), .092, .104), ((0, .020, 2.160), .050, .058), ((0, .020, 2.168), .012, .014)], 'skin', 'head', n=28)
    cord('nose', [V((0, -.128, 2.015)), V((0, -.136, 1.985)), V((0, -.142, 1.957)), V((0, -.127, 1.946))], [.006, .009, .011, .006], 'skin', 'head', n=8)
    for s in (-1, 1): egg('nostril', (s * .0075, -.1385, 1.9475), (.003, .003, .002), 'lip', 'head', u=6, v=5)
    cord('lipup', [V((-.040, -.101, 1.9205)), V((-.020, -.1185, 1.9270)), V((-.008, -.1265, 1.9320)), V((0, -.1262, 1.9285)), V((.008, -.1265, 1.9320)), V((.020, -.1185, 1.9270)), V((.040, -.101, 1.9205))], [.0015, .0050, .0062, .0054, .0062, .0050, .0015], 'lip', 'head', n=8); cord('liplow', [V((-.034, -.104, 1.9165)), V((-.014, -.1195, 1.9120)), V((0, -.1230, 1.9105)), V((.014, -.1195, 1.9120)), V((.034, -.104, 1.9165))], [.0015, .0068, .0084, .0068, .0015], 'lip', 'head', n=8); cord('lipline', [V((-.036, -.106, 1.9195)), V((0, -.1300, 1.9190)), V((.036, -.106, 1.9195))], [.001, .0022, .001], 'dark', 'head', n=5)
    egg('sing', (0, -.060, 1.916), (.021, .0055, .024), 'dark', 'mouth', u=14, v=8)
    for s in (-1, 1):
        rot = Matrix.Rotation(math.radians(s * -17), 3, 'Y') @ Matrix.Rotation(math.radians(s * 27), 3, 'Z'); c = V((s * .057, -.105, 1.992)); X = Matrix.Translation(c) @ rot.to_4x4(); P = lambda x, y, z: X @ V((x, y, z))
        egg('socket', P(0, .004, 0), (.052, .017, .036), 'deep', 'head', rot=rot, u=20, v=10); egg('eye', P(0, -.002, -.001), (.0425, .017, .0285), 'dark', 'head', rot=rot, u=20, v=12); egg('iris', P(s * .002, -.0055, -.001), (.0330, .0150, .0275), 'eye', 'head', rot=rot, u=20, v=12)
        egg('pupil', P(s * .002, -.0140, 0), (.0062, .0078, .0185), 'dark', 'head', rot=rot, u=10, v=8); egg('glint', P(-.009, -.0185, .011), (.0065, .003, .0075), 'white', 'head', rot=rot, u=8, v=6)
        cord('lash', [P(-.047 * s, -.004, -.006), P(-.030 * s, -.014, .018), P(.004 * s, -.016, .030), P(.038 * s, -.009, .020), P(.054 * s, .002, .006), P(.074 * s, .016, .012)], [.0015, .0052, .0068, .0060, .0046, .001], 'dark', 'head', n=6)
        cord('brow', [V((s * .024, -.130, 2.060)), V((s * .052, -.126, 2.066)), V((s * .088, -.096, 2.062)), V((s * .118, -.046, 2.050))], [.0026, .0050, .0044, .0012], 'deep', 'head', n=6)
        for k, (z, y, L) in enumerate(((1.966, -.085, .050), (1.950, -.079, .042), (1.935, -.071, .032))): cord('cheek', [V((s * (.088 - .004 * k), y, z)), V((s * (.104 - .004 * k), y + .030, z + .006)), V((s * (.111 - .004 * k), y + .030 + L * .6, z + .016))], [.0036, .0032, .001], 'glow', 'head', n=5)
        # ear fins
        o = V((s * .116, .010, 2.000)); dirs = [(s * .50, .72, .62), (s * .72, .72, .34), (s * .80, .76, .02), (s * .70, .84, -.28), (s * .48, .92, -.50)]; veil(fan(o, dirs, (.30, .36, .37, .31, .22), (s * -.05, .12, .10)), 'veil2', 'head', .0070); egg('earbase', o, (.022, .040, .050), 'pearl', 'head', u=12, v=8)
        # a crown of pale coral, swept back
        for k, (x, y, z, L, dx) in enumerate(((.026, -.070, 2.128, .20, .12), (.062, -.046, 2.116, .26, .34), (.092, -.010, 2.092, .22, .58))):
            b0 = V((s * x, y, z)); d = V((s * dx, .42, .92)).normalized(); t1 = b0 + d * L * .5 + V((0, -.012, .010)); t2 = b0 + d * L + V((0, .045, .02)); cord('coral', [b0 - d * .02, t1, t2], [.013, .0095, .002], 'pearl', 'head', n=7); e = V((s * .6, .35, .72)).normalized(); cord('twig', [t1, t1 + e * L * .22, t1 + e * L * .34 + V((0, 0, .02))], [.0075, .005, .0012], 'pearl', 'head', n=6)
    b0 = V((0, -.072, 2.136)); cord('coral', [b0, b0 + V((0, .035, .14)), b0 + V((0, .120, .29))], [.014, .0105, .002], 'pearl', 'head', n=7); egg('brow gem', (0, -.128, 2.082), (.0105, .008, .017), 'glow', 'head', u=12, v=8)
    cord('band', [V((s_ * x, y, z)) for s_, x, y, z in ((-1, .121, .020, 2.070), (-1, .098, -.066, 2.094), (-1, .050, -.112, 2.102), (1, 0, -.124, 2.098), (1, .050, -.112, 2.102), (1, .098, -.066, 2.094), (1, .121, .020, 2.070))], .0068, 'pearl', 'head', n=6)
    for o, b in G.PARTS[n0:]: o.data.transform(HX)

def hair():
    """Long strands like a jellyfish: dark at the root, clear at the end, a light at every tip."""
    for lay, R in ((0, 19), (1, 12)):
        for k in range(R):
            a = math.radians((-118 + 236 * k / (R - 1)) if lay == 0 else (-88 + 176 * k / (R - 1))); s = math.sin(a); c = math.cos(a); up = .5 + .5 * c; o = HX @ V((s * .112, .040 + c * .084, 2.040 + .085 * up)); L = (1.02 if lay == 0 else .74) + .30 * c + .10 * math.sin(k * 2.7 + lay); ph = k * .9 + lay * 1.7; P = []
            for j in range(15): t = j / 14; w = (.018 + .075 * t) * math.sin(t * 8.6 + ph) * min(1, t * 4); v = (.014 + .055 * t) * math.cos(t * 7.4 + ph * 1.3) * min(1, t * 4); P.append(o + V((s * (.085 + .30 * t) * t ** .55 + w, (.105 + .17 * c) * min(1, t * 2.4) + (.24 + .10 * lay) * t * t + v, .040 * math.sin(math.pi * min(1, t * 2.8)) - L * t ** 1.18)))
            r = [(.040 if lay == 0 else .034) * (1 - .84 * (j / 14) ** 1.1) * (1 if j else .7) for j in range(15)]; m = ('deep', 'teal', 'navy')[(k + lay) % 3]; cord('soft_hair', P[:10], r[:10], m, 'hair', n=7); cord('soft_hair', P[9:], [q * .98 for q in r[9:]], 'veil', 'hair', n=6); egg('soft_hairtip', P[-1], (.012, .012, .016), 'glow', 'hair', u=8, v=6)
    cap = [((0, .030, 2.050), .128, .128), ((0, .020, 2.104), .126, .140), ((0, .024, 2.140), .104, .118), ((0, .036, 2.175), .052, .058), ((0, .036, 2.184), .010, .012)]; n0 = len(G.PARTS); rings('haircap', cap, 'deep', 'head', n=22)
    for o, b in G.PARTS[n0:]: o.data.transform(HX)

def body():
    rings('soft_torso', [((0, .000, 1.02), .158, .140), ((0, -.004, 1.10), .146, .124), ((0, -.008, 1.18), .122, .102), ((0, -.008, 1.25), .114, .096), ((0, -.004, 1.33), .130, .108), ((0, .000, 1.42), .158, .122), ((0, .004, 1.50), .180, .118), ((0, .006, 1.56), .176, .100), ((0, .006, 1.605), .110, .076), ((0, .004, 1.640), .062, .056)], 'skin', 'torso', n=26)
    rings('neck', [((0, .008, 1.580), .100, .072), ((0, .008, 1.620), .070, .060), ((0, .006, 1.660), .054, .051), ((0, .002, 1.720), .047, .047), ((0, .000, 1.790), .049, .052), ((0, .004, 1.860), .060, .064)], 'skin', 'neck', n=20)
    for k in range(3): cord('gill', [V((-.050, -.022 - .004 * k, 1.725 - .022 * k)), V((-.036, -.046, 1.718 - .022 * k))], [.0035, .0015], 'glow', 'neck', n=5); cord('gill', [V((.050, -.022 - .004 * k, 1.725 - .022 * k)), V((.036, -.046, 1.718 - .022 * k))], [.0035, .0015], 'glow', 'neck', n=5)
    # armour of overlapping shell: high collar, breastplate, waist
    def ringp(z, rx, ry, cy=0, dip=0, a0=0, a1=360, n=20): return [V((math.sin(math.radians(a)) * rx, cy - math.cos(math.radians(a)) * ry, z - dip * math.cos(math.radians(a)))) for a in [a0 + (a1 - a0) * i / n for i in range(n + (a1 - a0 < 360))]]
    loft('collar', [ringp(1.560, .150, .112, .004, .050), ringp(1.612, .100, .086, .004, .035), ringp(1.660, .078, .074, .004, .018)], 'pearl', 'chest', .003); cord('collarrim', ringp(1.662, .079, .075, .004, .018), .0062, 'teal', 'chest', True, 6)
    loft('breast', [ringp(1.300, .132, .114, -.004, .030), ringp(1.355, .148, .134, -.004, .018), ringp(1.420, .172, .152, 0, .006), ringp(1.480, .190, .142, .003, 0), ringp(1.535, .190, .122, .005, 0), ringp(1.568, .184, .112, .005, .012)], 'navy', 'chest', .004); cord('breasttop', ringp(1.568, .186, .114, .005, .012), .0078, 'pearl', 'chest', True, 6); cord('breastrim', ringp(1.299, .134, .116, -.004, .030), .0072, 'pearl', 'chest', True, 6)
    ZT = ((1.318, .140, .120), (1.355, .149, .135), (1.420, .173, .153), (1.480, .191, .143), (1.535, .191, .123), (1.560, .186, .115))
    def bod(z):
        for (z0, a0, b0), (z1, a1, b1) in zip(ZT, ZT[1:]):
            if z <= z1: q = max(0, (z - z0) / (z1 - z0)); return a0 + (a1 - a0) * q, b0 + (b1 - b0) * q
        return ZT[-1][1:]
    for row in range(8):
        z = 1.545 - .0290 * row; c = 24
        for k in range(c):
            a = math.tau * (k + .5 * (row % 2)) / c; rx_, ry_ = bod(z); zl = z - .046; ax_, ay_ = bod(zl); n_ = V((math.sin(a), -math.cos(a) * 1.2, .1)).normalized(); w = V((math.cos(a) * rx_, math.sin(a) * ry_, 0)) * (math.tau / c * .56); top, low = V((math.sin(a) * rx_, .004 - math.cos(a) * ry_, z)), V((math.sin(a) * ax_, .004 - math.cos(a) * ay_, zl)); d_ = low - top
            q0 = [top - w * .7 + n_ * .002, top + w * .7 + n_ * .002, top + d_ * .55 + w * .92 + n_ * .006, top + d_ + n_ * .010, top + d_ * .55 - w * .92 + n_ * .006]; loft('scale', [q0, [p + n_ * .006 for p in q0]], ('deep', 'teal', 'navy')[(k * 2 + row) % 3], 'chest', 0)
    c0 = V((0, -.150, 1.345)); fanp = []                                                                 # the scallop
    for k in range(13):
        t = math.radians(-72 + 12 * k); L = .150 + .010 * (k % 2) + .026 * math.cos(t); P = []
        for q in (0, .35, .7, 1): z = c0.z + math.cos(t) * L * q; x = math.sin(t) * L * q * 1.02; rx_, ry_ = bod(z); y = .004 - ry_ * math.sqrt(max(.05, 1 - (x / rx_) ** 2)); P.append(V((x, y - (.034 if k % 2 else .025) - .008 * q, z)))
        fanp.append(P)
    bm = bmesh.new()
    for A, B in zip(fanp, fanp[1:]):
        for q in range(3): bm.faces.new([bm.verts.new(p) for p in ((A[q], B[q], B[q + 1], A[q + 1]) if q else (A[0], B[1], A[1]))])
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=.0004); bmesh.ops.recalc_face_normals(bm, faces=list(bm.faces)); bmesh.ops.solidify(bm, geom=list(bm.faces), thickness=.007); G.put('scallop', bm, 'pearl', 'chest', False)
    cord('scalloprim', [p[-1] for p in fanp], .0042, 'teal', 'chest', n=5)
    egg('heartpearl', (0, -.180, 1.340), (.025, .018, .025), 'glow', 'chest', u=16, v=10); hoop('pearlring', (0, -.172, 1.340), (0, 1, .12), .029, .0070, 'pearl', 'chest', n=18)
    for s, sd in ((1, 'p'), (-1, 'n')):
        cord('waistline', [V((s * .060, -.093, 1.235)), V((s * .080, -.094, 1.17)), V((s * .070, -.118, 1.11))], [.0015, .0042, .0015], 'glow', 'torso', n=5)
        S = V((s * .196, .004, 1.530)); El, Ha = (V((.405, .060, 1.300)), V((.255, -.265, 1.300))) if s > 0 else (V((-.415, .020, 1.330)), V((-.545, -.250, 1.480))); u = (El - S).normalized(); d = (Ha - El).normalized()
        egg('deltoid', S, (.056, .054, .056), 'skin', 'upper_' + sd, u=16, v=10); limb('uparm', S, El, .046, .036, 'skin', 'upper_' + sd, n=14); egg('elbow', El, (.036,) * 3, 'skin', 'fore_' + sd, u=12, v=8); limb('forearm', El, Ha, .038, .025, 'skin', 'fore_' + sd, n=14)
        A = V((s * .74, 0, .67)).normalized()                                                             # three shell plates over the shoulder
        for k in range(3):
            c = S + V((s * (.004 + .026 * k), 0, .046 - .044 * k)); r = .108 - .012 * k; w = [c + (V((0, math.cos(q), 0)) * r * 1.02 + V((s * .67, 0, -.74)) * math.sin(q) * r * .80 * (1 if math.sin(q) > 0 else .45)) for q in [math.radians(x) for x in range(0, 360, 24)]]; loft('pauldron', [[p - A * .010 for p in w], [p + A * .012 for p in w], [c + (p - c) * .55 + A * .034 for p in w]], ('pearl', 'teal', 'navy')[k], 'upper_' + sd, .003)
        f = V((0, 0, 1)) if s < 0 else V((.6, .3, .7)); b0, b1 = El + d * .045, Ha - d * .020; loft('bracer', [[b0.lerp(b1, t) + (q_ * r) for q_ in [(d.orthogonal().normalized() * math.cos(a) + d.cross(d.orthogonal().normalized()) * math.sin(a)) for a in [math.tau * i / 10 for i in range(10)]]] for t, r in ((0, .040), (.25, .046), (.8, .037), (1, .033))], 'navy', 'fore_' + sd, .003)
        for t, r in ((0, .041), (1, .034)): hoop('bracerrim', b0.lerp(b1, t), d, r, .0055, 'pearl', 'fore_' + sd, n=16)
        back = V((s * .55, .75, -.10)); back = (back - d * back.dot(d)).normalized(); veil([[El.lerp(Ha, t0) + back * .030 + (back - d * .55).normalized() * L * q + V((0, 0, -.10)) * L * q * q for q in (0, .25, .5, .75, 1)] for t0, L in ((.06, .20), (.24, .30), (.44, .29), (.64, .22), (.84, .12))], 'veil', 'fore_' + sd, .0060)
        # hands: long webbed fingers
        up = V((0, 0, 1)); side = d.cross(up).normalized(); up = side.cross(d).normalized(); pc = Ha + d * .040; egg('palm', pc, (.026, .032, .034), 'skin', 'hand_' + sd, rot=d.to_track_quat('Z', 'Y').to_matrix(), u=12, v=8); tips = []
        for k in range(4):
            x = (-1.5 + k) * .017; curl = .030 if s > 0 else -.018; a, b, c_ = pc + side * x + d * .018, pc + side * x * 1.5 + d * .066 + up * (.006 if s < 0 else -.004), pc + side * x * 1.9 + d * .112 + up * -curl; cord('finger', [a, b, c_], [.0105, .0092, .0062], 'skin', 'hand_' + sd, n=7); cord('claw', [c_, c_ + (c_ - b).normalized() * .026], [.0060, .0010], 'navy', 'hand_' + sd, n=6); tips.append([a, b, a.lerp(c_, .75)])
        cord('thumb', [pc - side * .022, pc - side * .046 + d * .026 + up * .012, pc - side * .050 + d * .062 + up * .020], [.0105, .0092, .0050], 'skin', 'hand_' + sd, n=7)
        if s > 0:                                                                                         # her shell, the one she leaves behind
            c = pc + d * .050 + V((0, -.005, .078)); n1 = len(G.PARTS); q = Matrix.Translation(c) @ Matrix.Rotation(math.radians(-35), 4, 'Z') @ Matrix.Rotation(math.radians(74), 4, 'X') @ Matrix.Scale(1.45, 4)
            sh = [V((math.cos(a) * r, math.sin(a) * r, z)) for a, r, z in [(math.radians(28 * i), .072 * .845 ** i, .125 * (1 - .845 ** i)) for i in range(22)]]; cord('shellspiral', sh, [.040 * .845 ** i for i in range(22)], 'pearl', 'hand_p', n=9); cord('shelllight', [p * 1.0 + V((p.x, p.y, 0)).normalized() * .036 * .845 ** i for i, p in enumerate(sh)], [.0050 * .88 ** i for i in range(22)], 'glow', 'hand_p', n=5); egg('shellmouth', sh[0], (.030, .012, .030), 'glow', 'hand_p', u=12, v=8)
            for o, b in G.PARTS[n1:]: o.data.transform(q)

def tail():
    N = 64; n = 18; bmA, bmB = bmesh.new(), bmesh.new()
    for i in range(N):
        for j in range(n):
            a = [off(i / N, 360 * j / n), off(i / N, 360 * (j + 1) / n), off((i + 1) / N, 360 * (j + 1) / n), off((i + 1) / N, 360 * j / n)]; m = 360 * (j + .5) / n; bm = bmB if (m < 38 or m > 322) else bmA; bm.faces.new([bm.verts.new(p) for p in a])
    for bm, m in ((bmA, 'navy'), (bmB, 'skin2')): bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=.0003); G.put('soft_tail', bm, m, 'tail')
    for k in range(26): t = .030 + .90 * (k / 26) ** .93; cord('band', [off(t, a, 1.012) + at(t)[1] * .010 * math.cos(math.radians(a * 2)) for a in (-40, -28, -14, 0, 14, 28, 40)], [.001, .0052 * (1 - .6 * t), .0062 * (1 - .6 * t), .0066 * (1 - .6 * t), .0062 * (1 - .6 * t), .0052 * (1 - .6 * t), .001], 'skin', tbone(t), n=5)
    for k in range(18):                                                                                    # the belt: small pearl shells, larger in front
        a = math.tau * k / 18; q = 1 + .35 * math.cos(a); p = V((math.sin(a) * .186, -.004 - math.cos(a) * .176, 1.050 - .030 * math.cos(a))); n_ = V((math.sin(a), -math.cos(a), .15)).normalized(); w = V((math.cos(a), math.sin(a), 0)); loft('beltshell', [[p + n_ * e + w * x * .030 * q * g + V((0, 0, z * .040 * q * g)) for x, z in ((-.35, .55), (.35, .55), (.95, .05), (.62, -.70), (0, -1.0), (-.62, -.70), (-.95, .05))] for e, g in ((-.006, 1), (.012, .92), (.020, .55))], 'pearl' if k % 2 == 0 else 'teal', 'tail1', .002)
    t = .035; row = 0                                                                                       # rows of scales, each over the next
    while t < .93:
        r = rad(t); c = max(5, int(round(9 * (r / .22) ** .35))); L = max(.030, r * .52); dt = L * .68 / 4.75
        for k in range(c):
            a = 58 + (302 - 58) * (k + (.5 if row % 2 else 0)) / (c - (0 if row % 2 else 1)) if c > 1 else 180
            if a > 303: continue
            p, q, f, s = at(t); an = math.radians(a); nn = f * math.cos(an) + s * math.sin(an); w = q.cross(nn); b = p + nn * r * 1.0; W = r * .42; sl = (rad(min(1, t + .02)) - r) / (.02 * 4.75)
            pts = [(-.62, 0), (-.95, .45), (-.55, .86), (0, 1.12), (.55, .86), (.95, .45), (.62, 0)]; o0 = [b + w * x * W + q * y * L + nn * (sl * y * L + .002) for x, y in pts]; o1 = [b + w * x * W * .93 + q * y * L * .98 + nn * (sl * y * L + .007 + .016 * y * (r / .2)) for x, y in pts]
            loft('scale', [o0, o1], 'teal' if abs(a - 180) > 88 else 'deep' if (row + k) % 3 else 'teal', tbone(t), 0)
        t += dt; row += 1
    for s in (-1, 1):                                                                                      # lights along her sides
        for k in range(19): t = .05 + .87 * k / 18; egg('light', off(t, 180 + s * 134, 1.03), (.0165 * (1 - .55 * t),) * 3, 'glow', tbone(t), u=8, v=6)
    # hip veils, like a skirt of water
    for s in (-1, 1):
        for lay, (t0, L, m) in enumerate(((.045, .74, 'veil'), (.085, .52, 'veil2'))):
            rays = []
            for k in range(7): a = 180 + s * (22 + 17.5 * k); b = off(t0, a, .97); p, q, f, sd = at(t0); an = math.radians(a); nn = (f * math.cos(an) + sd * math.sin(an)); l = L * (.78 + .22 * math.sin(math.pi * (k + .5) / 7)); rays.append([b + nn * l * (.62 * x - .22 * x * x) + q * l * (.55 * x + .40 * x * x) + V((0, .14 * x * x * l, 0)) + nn * .018 * math.sin(k * 2 + x * 5) for x in (0, .16, .34, .54, .77, 1)])
            veil(rays, m, 'tail1', .0078)
    # a long ribbon fin down her back, then the great split fan
    for a0 in range(3, 12):
        rays = [];
        for k in range(4): t = a0 / 14 + k / 42; h = (.10 + .17 * math.sin(math.pi * min(1, (t - .18) * 1.35))) * (1 + .12 * (k % 2)); p, q, f, s = at(t); b = off(t, 180, .95); rays.append([b - f * h * x + q * h * .75 * x * x for x in (0, .35, .7, 1)])
        veil(rays, 'veil', tbone(a0 / 14 + .03), .0055, .9)
    p, q, f, s = at(.985)
    for sg in (-1, 1):
        dirs = [(q * math.cos(an) + s * sg * math.sin(an) - f * .10) for an in [math.radians(x) for x in (4, 19, 34, 49, 64, 80, 97)]]; veil(fan(p, dirs, (.62, .78, .84, .80, .68, .50, .32), -f * .10 + s * sg * .16 + V((0, 0, -.10)), 7), 'veil2' if sg > 0 else 'veil', 'fluke', .0095)
    egg('flukebase', p, (.036, .036, .046), 'pearl', 'fluke', rot=q.to_track_quat('Z', 'Y').to_matrix(), u=12, v=8)

def build():
    MM.clear(); G.PARTS.clear(); G.M = M; body(); hair(); head(); tail()
    J = [('root', (0, 0, 0), (0, 0, .2), None), ('torso', (0, 0, 1.04), (0, 0, 1.30), 'root'), ('chest', (0, 0, 1.30), (0, 0, 1.60), 'torso'), ('neck', (0, 0, 1.60), (0, 0, 1.76), 'chest'), ('head', (0, 0, 1.76), (0, 0, 2.10), 'neck'), ('mouth', tuple(HX @ V((0, -.060, 1.916))), tuple(HX @ V((0, -.160, 1.916))), 'head'),
         ('hair1', (0, .10, 2.00), (0, .26, 1.55), 'head'), ('hair2', (0, .26, 1.55), (0, .40, .95), 'hair1')]
    for sd, s in (('p', 1), ('n', -1)):
        S = V((s * .196, .004, 1.530)); El, Ha = (V((.405, .060, 1.300)), V((.255, -.265, 1.300))) if s > 0 else (V((-.415, .020, 1.330)), V((-.545, -.250, 1.480))); J += [('upper_' + sd, tuple(S), tuple(El), 'chest'), ('fore_' + sd, tuple(El), tuple(Ha), 'upper_' + sd), ('hand_' + sd, tuple(Ha), tuple(Ha + (Ha - El).normalized() * .12), 'fore_' + sd)]
    for i in range(NT): J.append(('tail%d' % (i + 1), tuple(spline(TP, i / NT)), tuple(spline(TP, (i + 1) / NT)), 'root' if i == 0 else 'tail%d' % i))
    J.append(('fluke', tuple(spline(TP, 1)), tuple(spline(TP, 1) + V((0, 0, .3))), 'tail%d' % NT))
    arm = make_armature('SirenRig', J); tn = ['tail%d' % (i + 1) for i in range(NT)]; C = {'soft_torso': lambda p: ['torso', 'chest'] + (['tail1'] if p.z < 1.1 else []), 'soft_hair': lambda p: ['hair1', 'hair2'] if p.z < 1.86 else ['head', 'hair1'], 'soft_hairtip': lambda p: ['hair2'], 'soft_tail': lambda p: tn}
    for o, b in G.PARTS:
        k = o.name.split('.')[0]; skin(o, arm, candidates=C[k]) if k in C else skin(o, arm, rigid=b)
    mesh = join([o for o, _ in G.PARTS], 'Siren'); bind(mesh, arm)
    for m in mesh.data.materials: m.name = 'Siren_' + m.name.split('.')[0]
    return arm, mesh

def siren_actions(arm):
    def tl(p, a=5, b=4): return {'tail%d' % (i + 1): ('w', b * math.sin(p - i * .7) * .5, 0, a * math.sin(p - i * .75) * (.4 + .12 * i)) for i in range(1, NT)}
    def hr(p, a=6): return {'hair1': ('w', a * .6 * math.sin(p), 0, a * math.sin(p * 1 + .6)), 'hair2': ('w', a * math.sin(p - 1), 0, a * 1.3 * math.sin(p - .5))}
    def P(p, **k): return {'torso': ('w', 2 * math.sin(p), 0, 3 * math.sin(p)), 'chest': ('w', 1.5 * math.sin(p - .5), 3 * math.sin(p), 0), 'fluke': ('w', 10 * math.sin(p - 5), 0, 8 * math.sin(p - 4.6)), 'mouth': ('loc', 0, 0, 0), 'neck': ('w', 0, 0, 0), 'head': ('w', 0, 0, 0), 'root': ('loc', 0, 0, 0), 'upper_p': ('w', 0, 0, 0), 'upper_n': ('w', 0, 0, 0), 'fore_n': ('w', 0, 0, 0), 'fore_p': ('w', 0, 0, 0), **tl(p), **hr(p), **k}
    T = math.tau
    action(arm, 'Idle', 96, {f: P(T * f / 96, head=('w', 3 + 2 * math.sin(T * f / 96), 5 * math.sin(T * f / 96 - .8), 0)) for f in range(0, 97, 12)})
    action(arm, 'Sing', 96, {f: P(T * f / 96, mouth=('loc', 0, .0865 + .003 * math.sin(T * f / 16), 0), neck=('w', -9, 0, 0), head=('w', -7 + 2 * math.sin(T * f / 48), 6 * math.sin(T * f / 96), 0), upper_n=('w', -14, 12 + 6 * math.sin(T * f / 96), 0), fore_n=('w', -10, 8 * math.sin(T * f / 96 - .6), 0)) for f in range(0, 97, 8)})
    # caught looking: she sees you, turns, and slides under
    st = P(0); see = P(.6, head=('w', 4, 0, -24), neck=('w', 0, 0, -12)); dn = lambda z, k: P(.6 + k, root=('loc', 0, 0, 0), torso=('w', 26 * k, 0, 40 * k), chest=('w', 18 * k, 0, 10 * k), head=('w', 14 * k, 0, 0), upper_p=('w', 0, 30 * k, 0), upper_n=('w', 0, -26 * k, 0))
    a_, b_, c_ = dn(0, .5), dn(0, 1), dn(0, 1.15); a_['root'] = ('loc', 0, -.55, 0); b_['root'] = ('loc', 0, -1.7, 0); c_['root'] = ('loc', 0, -2.9, 0); action(arm, 'Slip', 60, {0: st, 10: see, 22: see, 34: a_, 46: b_, 60: c_}, loop=False)

if __name__ == '__main__':
    from export_table import material_table
    out = sys.argv[-1]; reset()
    for a in list(bpy.data.actions): bpy.data.actions.remove(a)
    arm, mesh = build(); decimate([mesh], 45000); siren_actions(arm); export_fbx(os.path.join(out, 'Siren.fbx'), arm, mesh); json.dump({'materials': material_table(mesh)}, open(os.path.join(out, 'Siren_Materials.json'), 'w'), indent=1); print('EXPORTED', tri_count([mesh]), [round(v, 2) for v in mesh.dimensions])
