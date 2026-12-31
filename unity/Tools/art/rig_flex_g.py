# Flex, Design G (P, Dec 31, 2026: "let's give Flex a face", the full helmet is saved for his Knight). Pilot clothes instead of plate armour, open helmet, goggles on his forehead. Red and blue, purple and orange like Nyx.
# IDEA, waiting for P's yes. Same skeleton and clips as Design E. Usage: python3 rig_flex_g.py <folder>   writes FlexG.fbx and FlexG_Materials.json.
import sys, os, json, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
import rig_flex_f as F
from rig_flex_f import D, E, G, M, NEW
from rig_common import *
from kit import mat
from mathutils import Vector
V = Vector
NEW.update(skin='#c98558', skin2='#b06a45', hair='#241624', white='#ffffff', iris='#ff9a1f', irisd='#8a3a08', pupil='#120812', lip='#9c4f3c', blue='#1f3f86', dblue='#14264f', cloth='#1a2f63', cloth2='#13234b', red='#a31820', dred='#6d1016', violet='#6d3bd0', dviolet='#1a1c30', orange='#e8832a', glassy='#0d1220')
THIN = {'violet': .62, 'orange': .75}          # purple and orange are only outlines (P, 5:05 am)
_m0 = F.M
_cord = D.cord
def cord_(name, pts, r, m, bone, cyc=False, n=6): c_ = F.MAP.get(name, m); k = THIN.get(c_ if not NOW['mine'] and isinstance(c_, str) else m, 1); return _cord(name, pts, [q * k for q in r] if isinstance(r, (list, tuple)) else r * k, m, bone, cyc, n)
D.cord = cord_
def M(n):
    if n in D.MM: return D.MM[n]
    if n in ('skin', 'skin2', 'hair', 'lip', 'cloth', 'cloth2'):
        D.MM[n] = mat(n, NEW[n], rough={'skin': .5, 'skin2': .55, 'lip': .5, 'hair': .5}.get(n, .85), coat=0)
        if n.startswith('skin'): D.MM[n].node_tree.nodes['Principled BSDF'].inputs['Subsurface Weight'].default_value = .0
        return D.MM[n]
    if n in ('red', 'dred', 'blue', 'dblue', 'dviolet'): D.MM[n] = mat(n, NEW[n], metal=.12, rough=.46, coat=.10); return D.MM[n]
    if n in ('violet', 'orange'): D.MM[n] = mat(n, NEW[n], metal=.3, rough=.4, coat=0); return D.MM[n]
    if n in ('white', 'iris', 'irisd', 'pupil'): D.MM[n] = mat(n, NEW[n], rough=.7, emit=NEW[n], emit_str={'white': .28, 'iris': .5, 'irisd': .1}.get(n, 0), coat=0); return D.MM[n]
    if n == 'glassy': D.MM[n] = mat(n, NEW[n], metal=.3, rough=.16, coat=.5); return D.MM[n]
    return _m0(n)
D.M = G.M = M
DROP = {'helmet', 'face', 'eye', 'brow', 'cheek', 'cheekrim', 'chin', 'ear', 'earring', 'earglow', 'keel', 'backglow', 'horn', 'hornedge', 'hornbase', 'tasset', 'tassetrim', 'thigh', 'thighb', 'thighglow', 'shin', 'calf', 'shinplate', 'shinglow', 'kneespike', 'kneeb', 'pspike',
        'breast', 'breastrim', 'gill', 'ab', 'abrim', 'chest', 'collarbone', 'suitwaist', 'neck', 'neckring', 'hipsuit', 'armsuit', 'upperarm', 'gauntfin', 'heelspur', 'boot', 'bootb', 'bootc', 'thighsuit', 'shinsuit', 'ball', 'elytra', 'elytra_rim', 'elytraplate', 'elytra_glow', 'hindwing', 'wingrim', 'vein', 'clasp', 'clasprim', 'backring', 'backgem', 'pauldron', 'prim', 'pglow', 'mark', 'scar'}
KEEPKNEE = False          # Design H keeps the plates
NOW = {'mine': False, 'n': {}}
_put = G.put
def put(name, bm, m, bone, *a, **k):
    b = name.split('.')[0]
    if NOW['mine']: return F._put(name, bm, m, bone, *a, **k)
    c = NOW['n']; c[b] = c.get(b, 0) + 1
    if KEEPKNEE:
        if b in DROP: bm.free(); return None
        return _put(name, bm, m, bone, *a, **k)
    if b in DROP or b == 'cop' and bone.startswith('shin') or b in ('pauldron', 'prim') and (c[b] - 1) % 3 == 2 or b == 'edge' and bone[:4] in ('thig', 'shin', 'uppe') or b == 'scar' and bone in ('chest', 'shin_p', 'shin_n'): bm.free(); return None
    return _put(name, bm, m, bone, *a, **k)
G.put = put

# ---- his head: (height, half width, front, back)
HS = ((1.622, .030, .118, .000), (1.632, .062, .142, .030), (1.660, .092, .156, .066), (1.700, .117, .160, .104), (1.750, .137, .159, .142), (1.800, .150, .157, .166), (1.850, .157, .154, .178), (1.905, .158, .156, .182), (1.955, .147, .144, .170), (2.000, .114, .108, .130), (2.028, .055, .048, .060))
def prof(z):
    z = max(HS[0][0], min(HS[-1][0], z))
    for i, (a, b) in enumerate(zip(HS, HS[1:])):
        if z <= b[0]:
            t = (z - a[0]) / (b[0] - a[0]); p, n = HS[max(0, i - 1)], HS[min(len(HS) - 1, i + 2)]
            return [.5 * (2 * a[k] + (b[k] - p[k]) * t + (2 * p[k] - 5 * a[k] + 4 * b[k] - n[k]) * t * t + (3 * a[k] - p[k] - 3 * b[k] + n[k]) * t ** 3) for k in (1, 2, 3)]
def H(az, z, e=0.0):
    w, f, d = prof(z); s, c = math.sin(az), math.cos(az); q = lambda t, p: math.copysign(abs(t) ** p, t); x, y = q(s, .88) * (w + e), -q(c, .88) * ((f if c > 0 else d) + e)
    return V((x, y, z + e * max(0, (z - 1.90) / .13) * .9))
def on(x, z, e): w = prof(z)[0]; return H(math.copysign(math.asin(min(.999, abs(x) / w) ** (1 / .88)), x), z, e)
def grid(name, fn, nu, nv, m, bone, smooth=True, wrap=False, thick=0):
    bm = bmesh.new(); P = [[bm.verts.new(fn(i / nu, j / nv)) for i in range(nu if wrap else nu + 1)] for j in range(nv + 1)]
    for j in range(nv):
        for i in range(nu): k = (i + 1) % nu if wrap else i + 1; bm.faces.new((P[j][i], P[j][k], P[j + 1][k], P[j + 1][i]))
    if wrap: bm.faces.new(P[0][::-1]); bm.faces.new(P[-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    if thick:                                                            # own thickness: solidify shoots spikes out of sharp corners
        bm.normal_update(); vs = bm.verts[:]; ed = [e for e in bm.edges if len(e.link_faces) == 1]; nw = {v: bm.verts.new(v.co + v.normal * thick) for v in vs}
        for f in bm.faces[:]: bm.faces.new([nw[v] for v in f.verts][::-1])
        for e in ed: a, b = e.verts; bm.faces.new((a, b, nw[b], nw[a]))
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return G.put(name, bm, m, bone, smooth)
def disc(name, cx, cz, rx, rz, e, m, up=1.0, tilt=0, n=22):          # a shape that lies on his face
    bm = bmesh.new(); R = []; C = bm.verts.new(on(cx, cz, e))
    for r in (.34, .67, 1):
        row = []
        for k in range(n):
            a = k / n * math.tau; x, z = math.cos(a) * rx * r, math.sin(a) * rz * r * (up if math.sin(a) > 0 else 1); z += x * tilt; row.append(bm.verts.new(on(cx + x, cz + z, e)))
        R.append(row)
    for k in range(n):
        bm.faces.new((C, R[0][k], R[0][(k + 1) % n]))
        for a, b in zip(R, R[1:]): bm.faces.new((a[k], b[k], b[(k + 1) % n], a[(k + 1) % n]))
    return G.put(name, bm, m, 'head')
def ribbon(name, pts, th, e, m, d=.006):                               # a line on his face: pts (x, z), th = thickness up and down
    n = len(pts); return grid(name, lambda u, v: (lambda i: on(pts[i][0], pts[i][1] + th[i] * (v - .5) * 1.0, e + d * (1 - (2 * v - 1) ** 2)))(round(u * (n - 1))), n - 1, 4, m, 'head')
def head():
    egg, hoop, cord, loft = D.egg, D.hoop, D.cord, D.loft
    grid('headskin', lambda u, v: H(u * math.tau, 1.622 + .406 * v), 44, 34, 'skin', 'head', wrap=True)
    D.limb('neckskin', (0, .02, 1.50), (0, .005, 1.72), .070, .066, 'skin2', 'neck', n=18)
    # nose
    bm = bmesh.new(); N = [(1.838, .010, .000), (1.812, .012, .010), (1.786, .016, .021), (1.768, .021, .029), (1.757, .020, .025), (1.750, .013, .006)]; R = []
    for z, w, o in N: f = prof(z)[1]; R.append([bm.verts.new(V((x, -(f + y), z))) for x, y in ((-w * 1.25, -.010), (-w * .8, o * .55), (-w * .3, o * .96), (w * .3, o * .96), (w * .8, o * .55), (w * 1.25, -.010))])
    for a, b in zip(R, R[1:]): [bm.faces.new((a[k], a[k + 1], b[k + 1], b[k])) for k in range(5)]
    bm.faces.new(R[-1]); bmesh.ops.subdivide_edges(bm, edges=bm.edges[:], cuts=1, smooth=1.0, use_grid_fill=True); G.put('nose', bm, 'skin', 'head')
    ribbon('mouth', [(-.036, 1.7065), (-.026, 1.7015), (-.010, 1.6985), (.008, 1.6990), (.026, 1.7040), (.040, 1.7125)], [.0020, .0044, .0050, .0050, .0044, .0020], .0016, 'lip', .001); ribbon('underlip', [(-.014, 1.6845), (0, 1.6830), (.014, 1.6845)], [.001, .0030, .001], .0010, 'skin2', .001)
    # the open helmet
    BZ, SA = 1.888, math.radians(68)
    top = lambda u, v: H(u * math.tau, BZ + (2.0275 - BZ) * v, .024)
    grid('hshell', top, 40, 12, 'red', 'head', thick=-.010)
    def low(u, v):
        a = SA + (math.tau - 2 * SA) * u; k = min(1, abs(u - .5) * 2); zb = 1.690 + .030 * (1 - k) - .012 * math.sin(k * math.pi); return H(a, BZ + (zb - BZ) * v, .024)
    grid('hshell', low, 34, 12, 'red', 'head', thick=-.010)
    bm = bmesh.new(); bmesh.ops.create_uvsphere(bm, u_segments=20, v_segments=10, radius=1)      # the lid on top
    for v in bm.verts: v.co = V((v.co.x * .085, v.co.y * .075 + .004, 2.036 + v.co.z * .016))
    G.put('hcap', bm, 'red', 'head')
    ed = [H(SA + (math.tau - 2 * SA) * 0, BZ + (1.690 - BZ) * t, .027) for t in [i / 8 for i in range(9)]]; er = [V((-p.x, p.y, p.z)) for p in ed]; br = [H(a, BZ, .029) for a in [math.radians(-68 + 136 * i / 14) for i in range(15)]]
    cord('hrim', er[::-1] + br[1:-1] + ed, .0095, 'violet', 'head', n=8); cord('hrimb', [low(i / 24, 1) + V((0, 0, -.002)) for i in range(25)], .0095, 'violet', 'head', n=8)
    # a stripe in Nyx's colours over the top
    st = [(BZ + (2.0275 - BZ) * t, 0) for t in (.12, .35, .6, .8, .95)]; P_ = [H(0, z, .040) for z, _ in st] + [V((0, .004, 2.070))] + [H(math.pi, z, .040) for z, _ in st[::-1]] + [H(math.pi, z, .038) for z in (1.86, 1.80, 1.745)]
    for i, (p, q) in enumerate(zip(P_, P_[1:])): c = 'blue'; t_ = (q - p).normalized(); nn = V((0, t_.z, -t_.y)) * (-1); nn = nn if nn.dot(p - V((0, .01, 1.85))) > 0 else -nn; X_ = V((.024, 0, 0)); loft('stripe', [[p - X_ - nn * .014, p - X_ * .8 + nn * .007, p + X_ * .8 + nn * .007, p + X_ - nn * .014], [q - X_ - nn * .014, q - X_ * .8 + nn * .007, q + X_ * .8 + nn * .007, q + X_ - nn * .014]], c, 'head', 0)
    for s in (-1, 1):
        c = V((.184 * s, .012, 1.800)); D.limb('earcup', c - V((.022 * s, 0, 0)), c + V((.014 * s, 0, 0)), .056, .052, 'blue', 'head', n=20, mid=1.0); hoop('earcupring', c + V((.013 * s, 0, 0)), (1, 0, 0), .046, .009, 'orange', 'head', n=22); egg('earcupglow', c + V((.012 * s, 0, 0)), (.010, .026, .026), 'glow', 'head')
        cord('strap', [H(s * math.radians(74), z, .012) for z in (1.735, 1.700, 1.668)] + [H(s * math.radians(38), 1.634, .008), V((0, -.120, 1.618))], .0085, 'dviolet', 'head', n=8)
    # the mask over the top half of his face: his eyes are never seen (P, 5:05 am)
    MA = math.radians(69); zb = lambda k: 1.748 + .030 * min(1, k * 1.9) ** 1.5 - .012 * max(0, k - .55) / .45; me_ = lambda k, v: .024 + .020 * (1 - k) ** 1.4 * (1 - .35 * v)
    def mask(u, v, x=0.0): a = MA * (2 * u - 1); k = abs(2 * u - 1); return H(a, zb(k) + (1.892 - zb(k)) * v, me_(k, v) + x)
    grid('mask', mask, 36, 12, 'glassy', 'head', thick=-.012); cord('maskrim', [mask(i / 36, 0, .002) for i in range(37)], .0085, 'orange', 'head', n=8)
def clothes():
    egg, hoop, cord, loft, limb, box, rings = D.egg, D.hoop, D.cord, D.loft, D.limb, D.box, G.rings
    # jacket and chest plate
    rings('jacket', [((0, 0, 1.00), .165, .128), ((0, 0, 1.06), .172, .132), ((0, 0, 1.12), .160, .124), ((0, -.004, 1.20), .166, .130), ((0, -.012, 1.30), .205, .152), ((0, -.012, 1.42), .246, .172), ((0, -.004, 1.52), .236, .150), ((0, .004, 1.585), .165, .115), ((0, .008, 1.62), .110, .090)], 'blue', 'chest', n=28, power=2.4)
    for z, r, q in ((1.125, .166, .130), (1.165, .167, .131), (1.205, .171, .134)): cord('fold', [V((math.cos(a) * r, -.004 + math.sin(a) * q, z + .006 * math.sin(a * 3))) for a in [k / 28 * math.tau for k in range(28)]], .0095, 'cloth', 'spine', True)
    pw = 3.0; q = lambda t: math.copysign(abs(t) ** (2 / pw), t)
    def plate(u, v):
        a = math.radians(-172 + 164 * u); z = 1.270 + .292 * v; k = math.sin(v * math.pi); w = .176 + .074 * min(1, v * 1.5) - .066 * max(0, v - .66) / .34; d = .158 + .050 * min(1, v * 1.7) - .030 * max(0, v - .7) / .3; edge = .016 * abs(2 * u - 1) ** 6; return V((q(math.cos(a)) * w, -.016 + q(math.sin(a)) * (d - edge), z + .020 * abs(2 * u - 1) ** 2 * (1 if v < .5 else -1)))
    grid('plate', plate, 30, 10, 'red', 'chest', thick=-.016); RM = [plate(i / 30, 0) for i in range(31)] + [plate(1, j / 6) for j in range(1, 6)] + [plate(1 - i / 30, 1) for i in range(31)] + [plate(0, 1 - j / 6) for j in range(1, 6)]; cord('platerim', RM, .0165, 'violet', 'chest', True)
    for s in (-1, 1):
        cord('platestrap', [plate(.5 + .30 * s, 1), V((.150 * s, -.080, 1.600)), V((.155 * s, .020, 1.618)), V((.140 * s, .110, 1.560))], .016, 'dviolet', 'chest', n=6)
        for k in range(2): p0, p1 = plate(.5 + (.245 + .012 * k) * s, .60 - .17 * k), plate(.5 + (.345 - .004 * k) * s, .66 - .17 * k); cord('vent', [p0 + V((0, -.027, 0)), p1 + V((0, -.027, 0))], .0095, 'glow', 'chest', n=6)
    cord('collar', [V((math.cos(a) * .108, .010 + math.sin(a) * .092, 1.618 + .012 * math.sin(a))) for a in [k / 24 * math.tau for k in range(24)]], .027, 'dblue', 'chest', True, n=10)
    rings('pantstop', [((0, 0, .885), .13, .11), ((0, 0, .93), .205, .150), ((0, 0, .985), .200, .148), ((0, 0, 1.03), .182, .138)], 'cloth', 'hips', n=24)
    for sd, s in (('p', 1), ('n', -1)):
        # arms
        S0, E0 = V((.27 * s, 0, 1.48)), V((.34 * s, .02, 1.22)); limb('sleeve', S0 + V((-.01 * s, 0, .02)), E0, .084, .070, 'blue', 'upper_' + sd, n=18)
        for t in (.58, .74, .88): hoop('sleevefold', S0.lerp(E0, t), (E0 - S0), .076 - .008 * t, .0085, 'cloth', 'upper_' + sd, n=20)
        limb('sleeve2', E0, V((.37 * s, -.06, .97)), .064, .052, 'cloth', 'fore_' + sd, n=16); egg('elbow', E0, (.068,) * 3, 'blue', 'upper_' + sd)
        # loose trousers
        X = lambda t, a, b: a + (b - a) * t; Hp, Kn, Fo = V((.10 * s, 0, .98)), V((.15 * s, -.01, .55)), V((.19 * s, .01, .12)); at = lambda z: Hp.lerp(Kn, (.98 - z) / .43) if z > .55 else Kn.lerp(Fo, (.55 - z) / .43); sec = lambda L: [((at(z).x, at(z).y, z), rx, ry) for z, rx, ry in L]
        rings('trouser', sec([(.545, .104, .108), (.565, .122, .128), (.60, .116, .122), (.66, .130, .136), (.74, .134, .144), (.83, .126, .142), (.90, .108, .126), (.96, .090, .110)]), 'cloth', 'thigh_' + sd, n=22, power=2.3)
        rings('trouser2', sec([(.255, .080, .084), (.275, .108, .114), (.305, .132, .138), (.34, .124, .130), (.40, .122, .128), (.47, .108, .114), (.53, .104, .108), (.575, .094, .098)]), 'cloth', 'shin_' + sd, n=22, power=2.3)
        for z, r in ((.590, .121), (.625, .121), (.305, .134), (.345, .126), (.385, .124)): c = at(z); hoop('trouserfold', c, (.1 * s, .15, 1), r * 1.0, .0085, 'cloth2', ('thigh_' if z > .55 else 'shin_') + sd, n=22)
        o = V((s, -.10, 0)).normalized(); t_ = V((-o.y, o.x, 0)); c = at(.76) + o * .122
        B8 = lambda c, w, h, d0, d1, k=.86: [[c + t_ * x * w * j + V((0, 0, z * h * j)) + o * e for x, z in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for e, j in ((d0, 1), (d1 * .7, 1), (d1, k))]
        loft('pocket', B8(c, .062, .070, -.03, .030), 'cloth2', 'thigh_' + sd, .008); loft('pocketflap', B8(c + V((0, 0, .046)), .067, .028, -.02, .040), 'dblue', 'thigh_' + sd, .006); egg('button', c + V((0, 0, .036)) + o * .042, (.010,) * 3, 'orange', 'thigh_' + sd, u=10, v=6)
        fr = V((.18 * s, -1, 0)).normalized(); kc = Kn + fr * .096 + V((0, 0, .004)); egg('kneepad', kc, (.074, .052, .088), 'red', 'shin_' + sd); cord('kneepadrim', [kc + V((math.cos(a) * .073, .010, math.sin(a) * .086)) for a in [k / 22 * math.tau for k in range(22)]], .0095, 'violet', 'shin_' + sd, True); egg('kneeglow', kc + fr * .048, (.020, .010, .026), 'glow', 'shin_' + sd)
        limb('kneestrap', Kn + V((0, .0, -.016)), Kn + V((0, 0, .018)), .108, .108, 'dviolet', 'shin_' + sd, n=20, mid=1.0)
        # big boots
        rings('bootleg', [((Fo.x, .010, .075), .082, .088), ((Fo.x, .010, .11), .094, .100), ((Fo.x, .010, .17), .094, .098), ((Fo.x - .004 * s, .008, .235), .102, .106), ((Fo.x - .006 * s, .006, .262), .110, .114)], 'red', 'shin_' + sd, n=20, power=2.4); hoop('bootcuff', (Fo.x - .006 * s, .006, .262), (0, 0, 1), .106, .017, 'violet', 'shin_' + sd, n=24)
        for z, m in ((.135, 'dviolet'), (.200, 'dviolet')): limb('bootstrap', (Fo.x, .010, z - .015), (Fo.x, .010, z + .015), .111, .111, m, 'shin_' + sd, n=20, mid=1.0); egg('bootbuckle', (Fo.x + .012 * s, -.106, z), (.026, .014, .020), 'orange', 'shin_' + sd, u=12, v=8)
def backs():
    # P, 5:02 am: no wings (he can't fly) and no big shoulder pads with horns. A plain back plate with the same five lights, and small round shoulder caps.
    q = lambda t: math.copysign(abs(t) ** (2 / 3), t)
    def plate(u, v):
        a = math.radians(12 + 156 * u); z = 1.235 + .325 * v; w = .172 + .076 * min(1, v * 1.4) - .066 * max(0, v - .68) / .32; d = .142 + .040 * min(1, v * 1.5) - .034 * max(0, v - .7) / .3; return V((q(math.cos(a)) * w, .004 + q(math.sin(a)) * d, z))
    grid('backplate', plate, 30, 10, 'red', 'chest', thick=-.016); D.cord('backplaterim', [plate(i / 30, 0) for i in range(31)] + [plate(1, j / 6) for j in range(1, 6)] + [plate(1 - i / 30, 1) for i in range(31)] + [plate(0, 1 - j / 6) for j in range(1, 6)], .0165, 'violet', 'chest', True)
    def bk(x, z, e): v = (z - 1.235) / .325; u = min((i / 200 for i in range(201)), key=lambda u: abs(plate(u, v).x - x)); return plate(u, v) + V((0, e, 0))
    st = [1.262, 1.305, 1.350, 1.395, 1.440, 1.485, 1.530]
    for k in range(5): a = math.pi / 2 + k / 5 * math.tau; c = bk(math.cos(a) * .078, 1.405 + math.sin(a) * .078, .020); D.hoop('backring', c, (0, 1, 0), .031, .0085, 'orange', 'chest', n=20); G.egg('backgem', c, (.026, .015, .026), 'gem%d' % k, 'chest', u=14, v=8)
    for sd, s in (('p', 1), ('n', -1)):
        c = V((.268 * s, .002, 1.500)); r = V((.104, .108, .096)); bn = 'shoulder_' + sd; nx = V((s, 0, .55)).normalized(); fw = V((0, -1, 0)); up = nx.cross(fw) * -s; up = up if up.z > 0 else -up
        def cap(u, v, e=0.0): a = u * math.tau; t = math.radians(86) * v; d = nx * math.cos(t) + (fw * math.cos(a) + up * math.sin(a)) * math.sin(t); return c + V((d.x * (r.x + e), d.y * (r.y + e), d.z * (r.z + e)))
        grid('shouldercap', lambda u, v: cap(u, max(.02, 1 - v)), 28, 8, 'red', bn, wrap=True); D.cord('shoulderrim', [cap(k / 28, 1) for k in range(28)], .0125, 'violet', bn, True); D.cord('shoulderrim2', [cap(k / 28, .80, .001) for k in range(28)], .0055, 'orange', bn, True)
        if s < 0:                                       # Nyx's mark
            m = lambda x, y, e=.0035: cap((math.atan2(y, x) / math.tau) % 1, min(.98, math.hypot(x, y) / .104), e); ln = lambda P, w: D.cord('nyxmark', [m(x, y) for x, y in P], w, 'mark', bn, n=6)
            ln([(.004, .040), (-.002, .016), (.003, -.010), (-.004, -.034), (.001, -.054)], [.0064, .0058, .0050, .0040, .0022]); G.egg('nyxmark', m(.004, .046, .004), (.0095,) * 3, 'mark', bn, u=10, v=6)
            for y0, y1, x1 in ((.030, .044, .056), (.020, .006, .052), (.030, .047, -.053), (.020, .002, -.056)): z = math.copysign(1, x1); ln([(.004 * z, y0), (x1 * .55, (y0 + y1) / 2 + .009), (x1 * .97, y1 + .004), (x1 * .92, y1 - .008), (x1 * .50, (y0 + y1) / 2 - .010), (.004 * z, y0 - .006)], .0032)
def feet():
    for sd, s in (('p', 1), ('n', -1)):
        td = V((.16 * s, -1, 0)).normalized(); sd_ = V((-td.y, td.x, 0)); c0 = V((.19 * s, .015, 0)); L = [(-.118, .040, .060), (-.108, .066, .105), (-.06, .080, .150), (.0, .086, .165), (.06, .090, .150), (.12, .096, .128), (.175, .094, .112), (.220, .078, .088), (.246, .050, .060), (.254, .022, .036)]
        def fn(u, v, L=L):
            t = v * (len(L) - 1); i = min(len(L) - 2, int(t)); k = t - i; f, w, h = [L[i][j] + (L[i + 1][j] - L[i][j]) * k for j in range(3)]; a = u * math.tau; q = lambda t, p: math.copysign(abs(t) ** p, t); return c0 + td * f + sd_ * (q(math.cos(a), .75) * w) + V((0, 0, .012 + max(0, h * (.5 + .5 * q(math.sin(a), .75)))))
        grid('foot', fn, 26, 18, 'red', 'foot_' + sd, wrap=True)
        TL = [(f, w + .007, h + .007) for f, w, h in L[5:]] + [(.262, .024, .040)]; grid('toecap', lambda u, v: fn(u, v, TL), 26, 10, 'dred', 'foot_' + sd, wrap=True); D.cord('toeline', [fn(k / 26, 0, TL) + V((0, 0, .001)) for k in range(1, 13)], .009, 'orange', 'foot_' + sd)
F.MAP.update(cop='dred', gauntb='dblue', handplate='red', knuckle='dblue', pouchflap='dblue', buckle='orange')
def build():
    D.TWO = True; NOW['n'] = {}; mk = D.make_armature
    def later(*a, **k):
        NOW['mine'] = True
        try: head(); clothes(); backs(); feet()
        finally: NOW['mine'] = False
        D.make_armature = mk; return mk(*a, **k)
    D.make_armature = later
    try: return D.build()
    finally: D.make_armature = mk
if __name__ == '__main__':
    from kit import reset; from export_table import material_table
    out = sys.argv[-1]; reset(); [bpy.data.actions.remove(a) for a in list(bpy.data.actions)]; arm, mesh = build(); E.flex_e_actions(arm); export_fbx(os.path.join(out, 'FlexG.fbx'), arm, mesh); json.dump({'materials': material_table(mesh)}, open(os.path.join(out, 'FlexG_Materials.json'), 'w'), indent=1); print('EXPORTED', tri_count([mesh]))
