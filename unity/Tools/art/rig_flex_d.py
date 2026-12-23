# Flex, Design D (P, Dec 22: "fix him up like we fixed up the white knight Flex"). Angular beetle armor, jointed hand, a face with eyes.
# Same skeleton, joint positions, clip names and height as Design C (rig_flex.py), so it can replace Flex.fbx without code changes.
# Usage: python3 rig_flex_d.py <folder>   writes FlexD.fbx (and its colours to FlexD_Materials.json). Nothing in the game uses it until P says so.
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix
from kit import reset, mat
from rig_common import *
import rig_grey as G
from rig_grey import egg, limb, hoop, box, rx
from rig_flex import flex_actions

COL = {'green': '#25a84e', 'dgreen': '#0b3a24', 'lime': '#4fd06a', 'gold': '#e2a832', 'gun': '#434a58', 'suit': '#171a21', 'visor': '#07090d', 'glow': '#ff7a1c', 'water': '#3fd8ff', 'eye': '#ffd84a', 'wing': '#8dffb4', 'mark': '#e6fff0', 'scar': '#b4c2b6', 'gem0': '#12161c', 'gem1': '#12161c', 'gem2': '#12161c', 'gem3': '#12161c', 'gem4': '#12161c'}
GEMS = ('#ffd95a', '#ff6a3c', '#4fc0ff', '#f2f6ff', '#4dff6a'); LIT = 0        # Earth, Fire, Water, Wind, and the green one he is missing until Part 2 (colours not final). LIT = how many are home; the game lights materials Flex_gem0-4 one by one
TWO = False        # Design E (rig_flex_e.py): two real hands, no arm cannon
MM, PARTS = {}, G.PARTS
def M(n):
    if n not in MM:
        c = COL[n]
        if n.startswith('gem'): k = int(n[3]); MM[n] = mat(n, GEMS[k], rough=.15, emit=GEMS[k], emit_str=1.2, coat=0) if k < LIT else mat(n, c, rough=.12, coat=.3)
        elif n == 'wing': MM[n] = mat(n, c, rough=.1, emit='#4dff96', emit_str=.35, coat=0); MM[n].node_tree.nodes['Principled BSDF'].inputs['Alpha'].default_value = .42
        elif n == 'mark': MM[n] = mat(n, c, rough=.6, emit='#bfffd8', emit_str=.35, coat=0)
        elif n == 'scar': MM[n] = mat(n, c, metal=.8, rough=.4, coat=0)
        elif n == 'glow': MM[n] = mat(n, c, rough=.2, emit='#ff6a10', emit_str=1.15, coat=0)
        elif n == 'water': MM[n] = mat(n, c, rough=.1, emit='#22bfff', emit_str=1.5, coat=0)
        elif n == 'eye': MM[n] = mat(n, c, rough=.2, emit='#ffc62e', emit_str=1.5, coat=0)
        elif n == 'gold': MM[n] = mat(n, c, metal=1, rough=.24, coat=0)
        elif n == 'gun': MM[n] = mat(n, c, metal=.85, rough=.34, coat=0)
        elif n in ('green', 'dgreen', 'lime'): MM[n] = mat(n, c, metal=.45, rough=.28, coat=.3)
        elif n == 'visor': MM[n] = mat(n, c, metal=.2, rough=.08, coat=.5)
        else: MM[n] = mat(n, c, rough=.7, coat=0)
    return MM[n]
G.M = M
V = Vector

def loft(name, secs, m, bone, bev=.006, cap=True):
    """Hard-edged plate through matching outlines."""
    bm = bmesh.new(); R = [[bm.verts.new(p) for p in s] for s in secs]; n = len(R[0])
    for a, b in zip(R, R[1:]):
        for j in range(n): bm.faces.new((a[j], a[(j + 1) % n], b[(j + 1) % n], b[j]))
    if cap: bm.faces.new(R[0][::-1]); bm.faces.new(R[-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    if bev: bmesh.ops.bevel(bm, geom=[e for e in bm.edges if len(e.link_faces) == 2 and e.calc_face_angle(0) > .22], offset=bev, segments=1, affect='EDGES', clamp_overlap=True)
    return G.put(name, bm, m, bone, False)

def cord(name, pts, r, m, bone, cyc=False, n=6):
    pts = [V(p) for p in pts]; N = len(pts); bm = bmesh.new(); R = []; up = V((.31, .47, .83))
    for i, p in enumerate(pts):
        a = pts[(i - 1) % N] if cyc or i else p; b = pts[(i + 1) % N] if cyc or i < N - 1 else p; t = (b - a).normalized(); s = t.cross(up).normalized(); u = s.cross(t); rr = r[i] if isinstance(r, (list, tuple)) else r
        R.append([bm.verts.new(p + s * math.cos(k / n * math.tau) * rr + u * math.sin(k / n * math.tau) * rr) for k in range(n)])
    for i in range(N if cyc else N - 1):
        A, B = R[i], R[(i + 1) % N]; off = min(range(n), key=lambda o: sum((A[k].co - B[(k + o) % n].co).length for k in range(n)))
        for k in range(n): bm.faces.new((A[k], A[(k + 1) % n], B[(k + 1 + off) % n], B[(k + off) % n]))
    if not cyc: bm.faces.new(R[0][::-1]); bm.faces.new(R[-1])
    return G.put(name, bm, m, bone)

SHP = ((0, 1.24), (42, 1.0), (88, 1.02), (132, .94), (180, .98), (228, .94), (272, 1.02), (318, 1.0))
def facet(name, a, b, prof, fr, m, bone, edge=(1, 1), er=.0085):
    """Eight-sided limb plate with a sharp keel toward fr."""
    a, b, fr = V(a), V(b), V(fr); ax = (b - a).normalized(); f = (fr - ax * fr.dot(ax)).normalized(); s = ax.cross(f)
    S = [[a.lerp(b, t) + (f * math.cos(math.radians(q)) + s * math.sin(math.radians(q))) * r * k for q, k in SHP] for t, r in prof]; loft(name, S, m, bone)
    if edge[0]: cord('edge', S[0], er, 'gold', bone, True)
    if edge[1]: cord('edge', S[-1], er, 'gold', bone, True)
    return S

def cop(p, d, f, r, bone, m='gold'):
    p, d, f = V(p), V(d).normalized(), V(f); f = (f - d * f.dot(d)).normalized(); s = d.cross(f)
    ring = lambda q, e: [p + f * e + (d * math.cos(a) * 1.25 + s * math.sin(a) * .95) * q for a in [math.radians(x) for x in (0, 55, 125, 180, 235, 305)]]
    loft('cop', [ring(r * .95, -r * .2), ring(r * 1.05, r * .35), ring(r * .62, r * .88), ring(r * .10, r * 1.25)], m, bone, .005)

OUT = lambda w, F, D: [(0, F), (w * .55, F * .80), (w, F * .22), (w * .94, -D * .55), (w * .45, -D), (0, -D * 1.05), (-w * .45, -D), (-w * .94, -D * .55), (-w, F * .22), (-w * .55, F * .80)]
def build():
    MM.clear(); PARTS.clear()
    P = lambda x, f, z: V((x, -f, z))
    # ---- undersuit
    limb('suitwaist', (0, 0, 1.00), (0, 0, 1.40), .118, .130, 'suit', 'spine', n=16); limb('neck', (0, .005, 1.55), (0, 0, 1.74), .078, .074, 'suit', 'neck')
    for k in range(3): hoop('neckring', (0, 0, 1.605 + .026 * k), (0, 0, 1), .080, .011, 'gun', 'neck')
    # ---- chest: two breastplates over a dark core plate
    CH = ((1.625, .170, .100, .115), (1.560, .305, .185, .165), (1.460, .325, .250, .180), (1.365, .265, .225, .160), (1.285, .185, .160, .128))
    def at(z):
        z = max(CH[-1][0], min(CH[0][0], z))
        for a, b in zip(CH, CH[1:]):
            if z >= b[0]: q = (a[0] - z) / (a[0] - b[0]); return [x + (y - x) * q for x, y in zip(a[1:], b[1:])]
    def sf(x, z, e=.004):
        w, F, D = at(z); a = abs(x); f = F * (1 - .20 * a / (w * .55)) if a < w * .55 else F * .80 - F * .58 * (a - w * .55) / (w * .45); return P(x, f + e, z)
    loft('chest', [[P(r, f, z) for r, f in OUT(w, F, D)] for z, w, F, D in CH], 'green', 'chest', .009)
    for s in (-1, 1):
        ol = [(.026, 1.596), (.150, 1.578), (.262, 1.520), (.262, 1.440), (.170, 1.352), (.100, 1.330), (.112, 1.400), (.100, 1.470), (.050, 1.520)]
        M8 = lambda e: [sf(x * s, z, e) for (x0, z0), (x1, z1) in zip(ol, ol[1:] + ol[:1]) for x, z in ((x0, z0), ((x0 + x1) / 2, (z0 + z1) / 2))]
        cxz = (sum(x for x, _ in ol) / len(ol), sum(z for _, z in ol) / len(ol)); MK = lambda k, e: [sf((cxz[0] + (x - cxz[0]) * k) * s, cxz[1] + (z - cxz[1]) * k, e) for (x0, z0), (x1, z1) in zip(ol, ol[1:] + ol[:1]) for x, z in ((x0, z0), ((x0 + x1) / 2, (z0 + z1) / 2))]
        loft('breast', [M8(.004), M8(.030), MK(.72, .037), MK(.40, .040)], 'dgreen', 'chest', .004); cord('breastrim', M8(.031), .0085, 'gold', 'chest', True)
        for k in range(2): loft('gill', [[sf(x * s, z, e) for x, z in ((.158 + .010 * k, 1.490 - .044 * k), (.238 - .012 * k, 1.474 - .044 * k), (.232 - .012 * k, 1.454 - .044 * k), (.160 + .010 * k, 1.470 - .044 * k))] for e in (.030, .053)], 'glow', 'chest', .002)
        cord('collarbone', [sf(.03 * s, 1.612, .012), sf(.13 * s, 1.604, .014), (.235 * s, -.09, 1.605)], [.014, .016, .010], 'gold', 'chest')
    # the Heartglow chest: his own light in the middle and five sockets that fill up, one for each world
    CZ = 1.418; egg('core', sf(0, CZ, .022), (.044, .026, .044), 'glow', 'chest'); hoop('corering', sf(0, CZ, .024), (0, 1, 0), .050, .011, 'gold', 'chest', n=24)
    for k in range(5): a = math.pi / 2 + k / 5 * math.tau; c = sf(math.cos(a) * .088, CZ + math.sin(a) * .088, .026); hoop('socketring', c, (0, 1, 0), .0215, .0058, 'gold', 'chest', n=14); G.egg('socket%d' % k, c, (.018, .010, .018), 'gem%d' % k, 'chest', u=12, v=8)
    for z0, z1, w0, w1, m in ((1.310, 1.200, .196, .162, 'dgreen'), (1.215, 1.130, .176, .154, 'green'), (1.145, 1.060, .164, .168, 'dgreen')):
        S = [[P(r, f, z - .050 * max(0, f) / (w * .86) * v) for r, f in OUT(w, w * .90, w * .66)] for z, w, v in ((z0, w0, .4), ((z0 + z1) / 2, (w0 + w1) / 2 + .003, .8), (z1, w1, 1))]; loft('ab', S, m, 'spine', .005); cord('abrim', S[-1], .0065, 'gold', 'spine', True)
    # ---- hips
    G.rings('hipsuit', [((0, 0, .90), .13, .10), ((0, 0, .96), .19, .145), ((0, 0, 1.06), .175, .14)], 'suit', 'hips')
    S = [[P(r, f, z) for r, f in OUT(w, w * .82, w * .70)] for z, w in ((1.072, .196), (1.045, .208), (1.010, .206), (.988, .194))]; loft('belt', S, 'gun', 'hips', .005); cord('beltrim', S[0], .007, 'gold', 'hips', True); cord('beltrim', S[-1], .007, 'gold', 'hips', True)
    loft('buckle', [[P(x, .172 + e, z) for x, z in ((0, 1.085), (.048, 1.045), (.030, .985), (0, .955), (-.030, .985), (-.048, 1.045))] for e in (-.02, .022)], 'gold', 'hips', .006); egg('buckleglow', (0, -.194, 1.030), (.018, .010, .024), 'glow', 'hips')
    for s in (-1, 1):
        for k, (x, y, w, L, m) in enumerate(((.085, -.150, .062, .165, 'dgreen'), (.185, -.080, .066, .205, 'green'), (.205, .060, .062, .175, 'dgreen'))):
            n = V((x * s, y * 1.1, 0)).normalized(); t = V((-n.y, n.x, 0)); c = V((x * s, y, 1.005)); o = lambda e: [c + t * a + V((0, 0, -b)) + n * (e + b * .24) for a, b in ((-w, 0), (w, 0), (w * .98, L * .62), (0, L), (-w * .98, L * .62))]
            loft('tasset', [o(-.008), o(.014)], m, 'hips', .004); cord('tassetrim', o(.013)[2:5], .0065, 'gold', 'hips')
    box('pouch', (.115, .150, .985), (.09, .06, .085), 'gun', 'hips'); box('pouchflap', (.115, .156, 1.022), (.096, .066, .026), 'gold', 'hips')
    limb('hiptank', (.275, .075, .915), (.280, .075, 1.085), .048, .048, 'gun', 'hips'); limb('hiptankglass', (.312, .040, .935), (.317, .040, 1.065), .024, .024, 'water', 'hips')
    for z in (.945, 1.055): hoop('hiptankring', (.278, .072, z), (0, 0, 1), .050, .009, 'gold', 'hips')
    # ---- legs
    for sd, s in (('p', 1), ('n', -1)):
        Hp, Kn, Fo = V((.10 * s, 0, .98)), V((.15 * s, -.01, .55)), V((.19 * s, .01, .12)); fr = V((.18 * s, -1, 0))
        limb('thighsuit', Hp, Kn, .105, .072, 'suit', 'thigh_' + sd); limb('shinsuit', Kn, Fo, .070, .062, 'suit', 'shin_' + sd)
        facet('thigh', Hp, Kn, ((.26, .112), (.44, .118), (.70, .102), (.86, .086)), fr, 'green', 'thigh_' + sd); facet('thighb', Hp, Kn, ((.14, .104), (.32, .108)), fr, 'dgreen', 'thigh_' + sd, (0, 0))
        a, b = Hp.lerp(Kn, .40), Hp.lerp(Kn, .74); o = V((s, -.35, 0)).normalized(); cord('thighglow', [a + o * .119, b + o * .101], .0060, 'glow', 'thigh_' + sd)
        for k in range(3): hoop('kneeb', Kn + V((0, .004, .026 - .026 * k)), (0, 0, 1), .064, .014, 'gun', 'shin_' + sd, n=16)
        cop(Kn + V((0, -.022, .004)), Hp - Kn, fr, .088, 'shin_' + sd); cord('kneespike', [Kn + V((.004 * s, -.115, .03)), Kn + V((.008 * s, -.150, .085)), Kn + V((.010 * s, -.142, .135))], [.026, .015, .003], 'gold', 'shin_' + sd)
        facet('shin', Kn, Fo, ((.17, .082), (.36, .104), (.66, .090), (.88, .074)), fr, 'green', 'shin_' + sd); facet('calf', Kn, Fo, ((.72, .096), (.98, .098)), fr, 'dgreen', 'shin_' + sd)
        kf = lambda t, r: Kn.lerp(Fo, t) + fr.normalized() * r; loft('shinplate', [[kf(t, r + e) + V((x * s, 0, 0)) for t, x, r in ((.20, 0, .098), (.36, .042, .098), (.70, .030, .098), (.84, 0, .092), (.70, -.030, .098), (.36, -.042, .098))] for e in (-.005, .030)], 'dgreen', 'shin_' + sd, .005); cord('shinglow', [kf(.34, .134), kf(.72, .128)], .0068, 'glow', 'shin_' + sd); [cord('scar', [kf(t0, .131) + V((x0, 0, 0)), kf(t1, .130) + V((x1, 0, 0))], [.0034, .0008], 'scar', 'shin_' + sd, n=5) for t0, x0, t1, x1 in (((.40, -.026, .52, -.014), (.62, .020, .56, .028)) if s < 0 else ((.50, .012, .60, .028),))]
        td = V((.16 * s, -1, 0)).normalized(); sd_ = V((-td.y, td.x, 0)); c0 = V((.19 * s, .015, 0)); ft = lambda f, w, h0, h1: [c0 + td * f + sd_ * (w * x) + V((0, 0, h0 + (h1 - h0) * y)) for x, y in ((-1, 0), (-1, .42), (-.52, .92), (0, 1.08), (.52, .92), (1, .42), (1, 0))]
        loft('boot', [ft(-.105, .066, .014, .110), ft(-.02, .084, .014, .170), ft(.095, .088, .014, .140)], 'dgreen', 'foot_' + sd, .006); loft('bootb', [ft(.070, .094, .014, .142), ft(.165, .086, .014, .118)], 'green', 'foot_' + sd, .006); loft('bootc', [ft(.150, .092, .012, .122), ft(.215, .080, .012, .098), ft(.250, .050, .014, .060)], 'gold', 'foot_' + sd, .006)
        loft('sole', [ft(-.118, .072, 0, .022), ft(.09, .098, 0, .022), ft(.215, .086, 0, .022), ft(.258, .054, 0, .022)], 'gun', 'foot_' + sd, .003); loft('heelspur', [ft(-.10, .040, .05, .12), ft(-.165, .012, .085, .125)], 'gold', 'foot_' + sd, .004)
    # ---- shoulders: three beetle-shell plates with a horn
    for sd, s in (('p', 1), ('n', -1)):
        sh = V((.27 * s, 0, 1.50)); out, up, fw = V((s, 0, 0)), V((0, 0, 1)), V((0, -1, 0)); bn = 'shoulder_' + sd
        egg('ball', sh, (.082, .082, .082), 'suit', 'upper_' + sd)
        for i, (ln, r, m) in enumerate(((.0, .178, 'green'), (.066, .164, 'dgreen'), (.128, .142, 'green'))):
            n = (up + out * (.62 + i * .28)).normalized(); o1 = (out - n * out.dot(n)).normalized(); c = sh + out * (.022 + ln * .80) + up * (.050 - ln * .95); ov = lambda q, h, ex: [c + n * h + (fw * math.sin(a) + o1 * math.cos(a) * (ex if math.cos(a) > 0 else .95)) * q for a in [math.radians(x) for x in (0, 38, 80, 130, 180, 230, 280, 322)]]
            hh = (1, .45, .45)[i]; S = [ov(r, 0, 1.24), ov(r * .96, .030 * hh, 1.17), ov(r * .66, .080 * hh, 1.0), ov(r * .16, .104 * hh, .8)]; loft('pauldron', S, m, bn, .007); cord('prim', S[0], .0088, 'gold', bn, True)
            if i == 0:
                def on(rad, tan, e=.003):                                                                    # a point on this shell: rad = outward from its middle, tan = toward the front
                    q = math.hypot(rad, tan); a = math.atan2(tan, rad); k = min(1, max(.16, q / r)); pts = ((.16, .104), (.66, .080), (.96, .030), (1.0, 0)); h = next(h0 + (h1 - h0) * (k - k0) / (k1 - k0) for (k0, h0), (k1, h1) in zip(pts, pts[1:]) if k <= k1)
                    return c + (fw * math.sin(a) + o1 * math.cos(a) * (1.10 if math.cos(a) > 0 else .95)) * q + n * (h + e)
                line = lambda P2, w, m, e=.003: cord(m, [on(x, y, e) for x, y in P2], w, m, bn, n=5)
                if s < 0:                                                                                    # Nyx's mark: a dragonfly she scratched on herself, a bit wonky
                    line([(.052, .004), (.080, -.002), (.108, .003), (.134, -.004), (.156, .001)], [.0062, .0056, .0048, .0040, .0022], 'mark'); G.egg('mark', on(.047, .004, .004), (.0095, .0095, .0095), 'mark', bn, u=10, v=6)
                    for x0, x1, y1 in ((.064, .050, .062), (.074, .092, .058), (.064, .046, -.058), (.074, .096, -.063)): y = math.copysign(1, y1); line([(x0, .004 * y), ((x0 + x1) / 2 - .009, y1 * .55), (x1 - .004, y1 * .97), (x1 + .008, y1 * .92), ((x0 + x1) / 2 + .010, y1 * .50), (x0 + .006, .004 * y)], .0030, 'mark')
                for P2 in (((.120, .095), (.090, .122)), ((.128, .078), (.104, .104)), ((.030, -.118), (.070, -.128)), ((-.050, .110), (-.020, .132))) + (((.110, -.050), (.146, -.030)), ((.120, -.066), (.140, -.052)), ((.060, .060), (.094, .050))) * (s > 0): line(P2, [.0036, .0008], 'scar', .0015)
            if i < 2: cord('pglow', [q - n * .015 - (q - c) * .06 for q in S[0]], .0045, 'glow', bn, True)
        cord('pspike', [sh + V((.055 * s, .01, .125)), sh + V((.120 * s, .02, .215)), sh + V((.215 * s, .05, .262)), sh + V((.300 * s, .10, .258))], [.040, .029, .016, .003], 'gold', bn, n=8)
    for (x0, z0, x1, z1) in ((.060, 1.560, .105, 1.530), (-.215, 1.535, -.170, 1.556), (-.150, 1.402, -.205, 1.425), (.215, 1.420, .180, 1.392)): cord('scar', [sf(x0, z0, .036), sf(x1, z1, .038)], [.0036, .0008], 'scar', 'chest', n=5)   # he fell out of a spaceship
    # ---- a real arm and hand (Design E, TWO = True: both sides, with the endless blaster built into his right glove)
    for sx, sd in ((-1, 'n'), (1, 'p')) if TWO else ((-1, 'n'),):
        S0, E0, W0 = V((.27 * sx, 0, 1.48)), V((.34 * sx, .02, 1.22)), V((.37 * sx, -.06, .97)); af = V((.8 * sx, -.55, 0)).normalized(); limb('armsuit', S0, E0, .070, .060, 'suit', 'upper_' + sd); limb('forearmsuit', E0, W0, .058, .050, 'suit', 'fore_' + sd)
        facet('upperarm', S0, E0, ((.34, .076), (.52, .086), (.82, .074)), af, 'green', 'upper_' + sd); cop(E0, E0 - S0, V((.5 * sx, .85, 0)), .072, 'fore_' + sd)
        facet('gaunt', E0, W0, ((.16, .072), (.34, .092), (.66, .080), (.84, .066)), af, 'green', 'fore_' + sd); facet('gauntb', E0, W0, ((.62, .098), (.78, .084), (.97, .064)), af, 'dgreen', 'fore_' + sd)
        m0 = lambda t, r: E0.lerp(W0, t) + af * r; cord('gauntglow', [m0(.30, .118), m0(.60, .108)], .006, 'glow', 'fore_' + sd); cord('gauntfin', [m0(.42, .100), m0(.20, .165), m0(.02, .190)], [.030, .018, .003], 'gold', 'fore_' + sd)
        gd = (W0 - E0).normalized(); ga = V((0, -1, 0)); hx_ = (gd - ga * gd.dot(ga)).normalized(); hy = ga.cross(hx_) * -sx; ha = W0 + gd * .058; Q = lambda x, y, z: ha + (hx_ * x + hy * y + ga * z) * 1.18; B4 = lambda x0, x1, y0, y1, z0, z1, t=.8: [[Q(x0, y0, z0), Q(x0, y1, z0 * t), Q(x0, y1, z1 * t), Q(x0, y0, z1)], [Q(x1, y0, z0), Q(x1, y1, z0 * t), Q(x1, y1, z1 * t), Q(x1, y0, z1)]]; hb = 'hand_' + sd
        loft('palm', B4(-.070, .040, -.018, -.054, -.056, .056), 'suit', hb, .007); loft('handplate', B4(-.062, .036, -.048, -.072, -.058, .058, .70), 'green', hb, .006); loft('handgem', B4(-.034, .014, -.070, -.080, -.022, .022, .5), 'glow', hb, .003)
        for i in range(4):
            z = (i - 1.5) * .030; J3 = [Q(.036, -.044, z), Q(.064, -.026, z), Q(.061, .020, z * .97), Q(.026, .040, z * .94), Q(-.008, .032, z * .92)]
            for q, (a, b) in enumerate(zip(J3, J3[1:])): d = (b - a).normalized(); u = d.cross(ga); r = .0155 - .0012 * q; sq = lambda c, r: [c + u * r + ga * r * .85, c + u * r - ga * r * .85, c - u * r - ga * r * .85, c - u * r + ga * r * .85]; loft('finger', [sq(a.lerp(b, .05), r), sq(a.lerp(b, .95), r * .95)], 'gun' if q else 'dgreen', hb, .003)
            egg('knuckle', Q(.050, -.046, z), (.0135,) * 3, 'gold', hb, u=8, v=6)
        T3 = [Q(-.032, -.032, .054), Q(.002, -.004, .072), Q(.026, .030, .060)]
        for a, b in zip(T3, T3[1:]): limb('thumb', a, b, .0175, .0155, 'gun', hb, n=8)
        if sx > 0:      # the glove blaster: a slim barrel and a cell of glowing water on the back of his forearm
            ax = (W0 - E0).normalized(); bo = lambda t, r=.112: E0.lerp(W0, t) + af * r; sd_ = ax.cross(af); hexa = lambda t, r, q=.112: [bo(t, q) + (af * math.cos(a) + sd_ * math.sin(a)) * r for a in [math.radians(22.5 + 45 * g) for g in range(8)]]
            loft('gbase', [hexa(.16, .030, .096), hexa(.24, .050, .100), hexa(.80, .046, .096), hexa(.90, .030, .090)], 'dgreen', 'fore_p', .004); limb('gcell', bo(.30, .132), bo(.60, .130), .033, .033, 'water', 'fore_p', n=14, mid=1.0)
            for t in (.27, .45, .63): hoop('gring', bo(t, .131), ax, .036, .006, 'gold', 'fore_p', n=16)
            loft('gbarrel', [hexa(.62, .028, .130), hexa(.90, .026, .128), hexa(.94, .034, .128), hexa(1.10, .032, .128), hexa(1.13, .026, .128)], 'gun', 'fore_p', .003); cord('gedge', hexa(1.10, .033, .128), .0055, 'gold', 'fore_p', True); limb('gjet', bo(1.12, .128), bo(1.142, .128), .021, .022, 'water', 'fore_p', n=12)
    # ---- cannon arm: bigger, with the glowing water chamber showing
    if not TWO:
        S1, E1 = V((.27, 0, 1.48)), V((.35, .03, 1.22)); ax = (V((.388, -.425, 1.125)) - V((.355, .03, 1.205))).normalized(); O = V((.355, .03, 1.205)); C = lambda f: O + ax * f; sdv = ax.cross(V((0, 0, 1))).normalized(); uv = sdv.cross(ax)
        limb('armsuit', S1, E1, .070, .062, 'suit', 'upper_p'); facet('upperarm', S1, E1, ((.34, .076), (.52, .086), (.82, .076)), V((.8, -.55, 0)), 'green', 'upper_p'); egg('elbowball', E1, (.074,) * 3, 'gun', 'fore_p')
        oc = lambda f, r, k=1.0: [C(f) + (sdv * math.cos(a) + uv * math.sin(a)) * r * (k if j % 2 else 1) for j, a in enumerate([math.radians(22.5 + 45 * i) for i in range(8)])]
        def seg(nm, pr, m, e=(1, 1), bev=.006):
            S = [oc(f, r) for f, r in pr]; loft(nm, S, m, 'fore_p', bev)
            if e[0]: cord('cring', S[0], .0095, 'gold', 'fore_p', True)
            if e[1]: cord('cring', S[-1], .0095, 'gold', 'fore_p', True)
        seg('cannonback', ((-.085, .078), (-.03, .118), (.085, .120), (.120, .104)), 'green'); limb('chamber', C(.10), C(.275), .078, .078, 'water', 'fore_p', n=16, mid=1.0)
        for k in range(3): hoop('coil', C(.148 + .040 * k), ax, .084, .009, 'gun', 'fore_p', n=20)
        for a in (45, 135, 225, 315): d = sdv * math.cos(math.radians(a)) + uv * math.sin(math.radians(a)); cord('strut', [C(.10) + d * .094, C(.27) + d * .094], .011, 'gold', 'fore_p')
        seg('cannonfront', ((.255, .100), (.300, .116), (.385, .108), (.420, .092)), 'dgreen'); seg('muzzle', ((.410, .078), (.445, .076), (.505, .104), (.520, .100)), 'gun', (0, 1)); limb('jet', C(.500), C(.524), .076, .080, 'water', 'fore_p', n=18)
        for k in range(3): a = math.radians(90 + 120 * k); d = sdv * math.cos(a) + uv * math.sin(a); loft('fin', [[C(f) + d * r + sdv.lerp(uv, .5) * 0 + ax.cross(d) * w for f, r in ((.02, .108), (.075, .118), (.020, .170), (-.075, .185))] for w in (-.008, .008)], 'gold', 'fore_p', .003)
        cord('hose', [C(-.02) + V((.06, .075, -.05)), V((.455, .165, 1.09)), V((.385, .180, 1.01)), V((.305, .115, 1.06))], .016, 'suit', 'fore_p', n=8)
    # ---- wing cases on the back
    for s, sd in ((1, 'p'), (-1, 'n')):
        ol = [(.012, 1.600), (.110, 1.625), (.205, 1.520), (.232, 1.300), (.196, 1.040), (.120, .820), (.046, .730), (.022, .900)]; bk = lambda x, z, e: V((x * s, .170 + .075 * math.sin(math.pi * min(1, max(0, (1.64 - z) / .95))) - x * .22 + e, z))
        cx, cz = .115, 1.20; sh2 = lambda k, e: [bk(cx + (x - cx) * k, cz + (z - cz) * k, e) for x, z in ol]
        loft('elytra', [sh2(1, -.02), sh2(1, .012), sh2(.80, .050), sh2(.35, .072)], 'dgreen', 'case_' + sd, .007); cord('elytra_rim', sh2(1, .013), .0095, 'gold', 'case_' + sd, True)
        loft('elytraplate', [sh2(.70, .050), sh2(.62, .078), sh2(.25, .092)], 'green', 'case_' + sd, .006)
        cord('elytra_glow', [bk(.172, 1.47, .055), bk(.176, 1.27, .070), bk(.142, 1.02, .064), bk(.092, .86, .046)], .0062, 'glow', 'case_' + sd)
        for k, z in (((1, 1.440), (3, 1.190)) if s > 0 else ((0, 1.440), (2, 1.190))):                        # the same Heartglows on his back, where the player sees them
            c = bk(.112, z, .098); hoop('backring', c, (0, 1, 0), .034, .0085, 'gold', 'case_' + sd, n=18); G.egg('backgem', c, (.029, .016, .029), 'gem%d' % k, 'case_' + sd, u=14, v=8)
        HW = [(0, 0), (.052, -.10), (.100, -.34), (.105, -.60), (.066, -.80), (.012, -.86), (-.022, -.62), (-.020, -.30)]; hw = lambda e: [V(((.075 + x) * s, .182 + e, 1.555 + z)) for x, z in HW]
        loft('hindwing', [hw(0), hw(.006)], 'wing', 'wing_' + sd, 0); cord('wingrim', hw(.003), .0060, 'gold', 'wing_' + sd, True)
        for a, c in (((0, 0), (.030, -.80)), ((.030, -.18), (.092, -.56)), ((.012, -.34), (-.016, -.62)), ((.020, -.44), (.070, -.76))): cord('vein', [V(((.075 + a[0]) * s, .189, 1.555 + a[1])), V(((.075 + c[0]) * s, .189, 1.555 + c[1]))], .0038, 'glow', 'wing_' + sd)
    c = V((0, .212, 1.578)); loft('clasp', [[c + V((x, e, z)) for x, z in ((0, .066), (.058, .030), (.050, -.034), (0, -.076), (-.050, -.034), (-.058, .030))] for e in (-.05, .012)], 'dgreen', 'chest', .005); cord('clasprim', [c + V((x, .013, z)) for x, z in ((0, .066), (.058, .030), (.050, -.034), (0, -.076), (-.050, -.034), (-.058, .030))], .0075, 'gold', 'chest', True)
    hoop('backring', c + V((0, .014, 0)), (0, 1, 0), .033, .008, 'gold', 'chest', n=18); G.egg('backgem', c + V((0, .014, 0)), (.028, .015, .028), 'gem4', 'chest', u=14, v=8)
    # ---- head: beetle helmet with a dark face and bright eyes
    HO = lambda w, F, D: [(0, F), (w * .52, F * .80), (w, F * .18), (w * .95, -D * .5), (w * .5, -D * .96), (0, -D * 1.04), (-w * .5, -D * .96), (-w * .95, -D * .5), (-w, F * .18), (-w * .52, F * .80)]
    HS = ((1.650, .058, .118, .060), (1.690, .100, .172, .105), (1.750, .136, .198, .150), (1.820, .158, .200, .186), (1.885, .154, .166, .196), (1.940, .118, .104, .168), (1.972, .050, .040, .090))
    def ha_(z):
        z = max(HS[0][0], min(HS[-1][0], z))
        for a, b in zip(HS, HS[1:]):
            if z <= b[0]: q = (z - a[0]) / (b[0] - a[0]); return [x + (y - x) * q for x, y in zip(a[1:], b[1:])]
    def hs(x, z, e=.004): w, F, D = ha_(z); a = abs(x); f = F * (1 - .20 * a / (w * .52)) if a < w * .52 else F * .80 - F * .62 * (a - w * .52) / (w * .48); return P(x * (1 + e * 3), f + e, z)
    loft('helmet', [[P(r, f, z) for r, f in HO(w, F, D)] for z, w, F, D in HS], 'green', 'head', .008)
    front = lambda z, e, cw: [hs(x * ha_(z)[0], z, e) for x in (-cw, -.52, 0, .52, cw)]
    loft('face', [front(z, .006, .93) + front(z, -.03, .93)[::-1] for z in (1.700, 1.740, 1.790, 1.838, 1.862)], 'visor', 'head', 0)
    for s in (-1, 1):
        def strip(top, bot, e): return [hs(x * s, z, e) for x, z in top] + [hs(x * s, z, e) for x, z in bot[::-1]]
        ex = [.020, .045, .072, .100, .124]; ez = [1.7775, 1.7830, 1.7920, 1.8050, 1.8230]; eh = [.012, .0245, .0275, .0225, .004]
        loft('eye', [strip([(x, z + h) for x, z, h in zip(ex, ez, eh)], [(x, z - h * .55) for x, z, h in zip(ex, ez, eh)], e) for e in (.004, .017)], 'eye', 'head', 0)
        bx = [0, .040, .080, .120, .150]; bz = [1.826, 1.832, 1.846, 1.868, 1.898]; loft('brow', [strip([(x, z + .040 - .006 * i) for i, (x, z) in enumerate(zip(bx, bz))], list(zip(bx, bz)), e) for e in (.0, .032)], 'gold', 'head', .005)
        cx = [.040, .072, .104, .134]; top = [1.706, 1.728, 1.762, 1.806]; low = [1.655, 1.664, 1.692, 1.742]; loft('cheek', [strip(list(zip(cx, top)), list(zip(cx, low)), e) for e in (.0, .030)], 'green', 'head', .005); cord('cheekrim', [hs(x * s, z, .031) for x, z in zip(cx, top)], .0068, 'gold', 'head')
        loft('chin', [strip([(0, 1.690), (.020, 1.694), (.042, 1.704)], [(0, 1.655), (.018, 1.656), (.036, 1.660)], e) for e in (.0, .036)], 'gold', 'head', .003)
        egg('ear', (.154 * s, .020, 1.795), (.026, .046, .046), 'gun', 'head'); hoop('earring', (.170 * s, .020, 1.795), (1, 0, 0), .040, .0085, 'gold', 'head', n=20); egg('earglow', (.176 * s, .020, 1.795), (.010, .024, .024), 'glow', 'head')
    # one bold beetle horn: a flat-sided blade that sweeps up and forward, gold along its front edge
    HP = [((-.150, 1.872), .034, .046), ((-.205, 1.925), .031, .044), ((-.238, 1.990), .026, .039), ((-.246, 2.060), .020, .032), ((-.226, 2.128), .013, .023), ((-.186, 2.182), .003, .006)]
    S = []
    for i_, ((y, z), w, h) in enumerate(HP): a_, b_ = HP[max(0, i_ - 1)][0], HP[min(len(HP) - 1, i_ + 1)][0]; t_ = V((0, b_[0] - a_[0], b_[1] - a_[1])).normalized(); nn = V((0, -t_.z, t_.y)) if t_.z > 0 else V((0, t_.z, -t_.y)); c_ = V((0, y, z)); S.append([c_ + nn * h, c_ + V((w, 0, 0)) + nn * h * .1, c_ + V((w * .7, 0, 0)) - nn * h * .8, c_ - nn * h, c_ + V((-w * .7, 0, 0)) - nn * h * .8, c_ + V((-w, 0, 0)) + nn * h * .1])
    loft('horn', S, 'green', 'head', .003); cord('hornedge', [q[0] for q in S], [.013, .013, .012, .010, .007, .002], 'gold', 'head')
    loft('hornbase', [[V((x, y, z)) for x, y, z in ((0, -.205, 1.868), (.060, -.160, 1.880), (.052, -.050, 1.952), (0, -.020, 1.972), (-.052, -.050, 1.952), (-.060, -.160, 1.880))], [V((x, y, z)) for x, y, z in ((0, -.222, 1.905), (.040, -.175, 1.922), (.034, -.080, 1.978), (0, -.055, 1.992), (-.034, -.080, 1.978), (-.040, -.175, 1.922))]], 'dgreen', 'head', .006)
    KB = ((-.05, 1.982, .012), (.05, 1.990, .026), (.130, 1.966, .030), (.186, 1.905, .030), (.206, 1.825, .026), (.182, 1.745, .018), (.140, 1.690, .006)); kn = [V((0, y - .02, z - 1.80)).normalized() for y, z, _ in KB]
    loft('keel', [[V((-w, y, z)) - n * .02, V((0, y, z)) + n * .022, V((w, y, z)) - n * .02] for (y, z, w), n in zip(KB, kn)], 'gold', 'head', .003)
    for s in (-1, 1): cord('backglow', [V((x * s, y, z)) for x, y, z in ((.062, .152, 1.925), (.074, .181, 1.850), (.062, .172, 1.770))], [.004, .0075, .004], 'glow', 'head')
    B = [('root', (0, 0, 0), (0, 0, 0.25), None), ('hips', (0, 0, 0.98), (0, 0, 1.12), 'root'), ('spine', (0, 0, 1.12), (0, 0, 1.32), 'hips'), ('chest', (0, 0, 1.32), (0, 0, 1.55), 'spine'), ('neck', (0, 0, 1.55), (0, 0, 1.66), 'chest'), ('head', (0, 0, 1.66), (0, 0, 1.98), 'neck'),
         ('shoulder_p', (0.08, 0, 1.48), (0.25, 0, 1.5), 'chest'), ('upper_p', (0.27, 0, 1.48), (0.35, 0.03, 1.22), 'shoulder_p'), ('fore_p', (0.35, 0.03, 1.22), (0.38, -0.22, 1.14), 'upper_p'),
         ('shoulder_n', (-0.08, 0, 1.48), (-0.25, 0, 1.5), 'chest'), ('upper_n', (-0.27, 0, 1.48), (-0.34, 0.02, 1.22), 'shoulder_n'), ('fore_n', (-0.34, 0.02, 1.22), (-0.37, -0.06, 0.97), 'upper_n'), ('hand_n', (-0.37, -0.06, 0.97), (-0.375, -0.1, 0.88), 'fore_n')]
    if TWO: B = [b for b in B if b[0] not in ('upper_p', 'fore_p')] + [('upper_p', (.27, 0, 1.48), (.34, .02, 1.22), 'shoulder_p'), ('fore_p', (.34, .02, 1.22), (.37, -.06, .97), 'upper_p'), ('hand_p', (.37, -.06, .97), (.375, -.1, .88), 'fore_p')]
    for s, sx in (('p', 1), ('n', -1)): B += [('thigh_' + s, (0.1 * sx, 0, 0.98), (0.15 * sx, -0.01, 0.55), 'hips'), ('shin_' + s, (0.15 * sx, -0.01, 0.55), (0.19 * sx, 0.01, 0.12), 'thigh_' + s), ('foot_' + s, (0.19 * sx, 0.0, 0.1), (0.19 * sx, -0.18, 0.04), 'shin_' + s)]
    for s, sx in (('p', 1), ('n', -1)): B += [(b + s, (.075 * sx, .19, 1.57), (.12 * sx, .21, .80), 'chest') for b in ('case_', 'wing_')]
    arm = make_armature('FlexRig', B)
    for o, b in PARTS: skin(o, arm, rigid=b)
    mesh = join([o for o, _ in PARTS], 'Flex'); bind(mesh, arm)
    for m in mesh.data.materials: m.name = 'Flex_' + m.name.split('.')[0]
    return arm, mesh

def wings_out(k, up=0):
    """k = 0 folded, 1 wide open. The cases swing up and out, and the glowing wings fan out beneath them."""
    d = {}
    for sd, s in (('p', 1), ('n', -1)): d['case_' + sd] = ('w', 34 * k, -74 * k * s, 0); d['wing_' + sd] = ('w', 20 * k, (-104 - up) * k * s, 0)
    return d
def flex_d_actions(arm):
    """Design C's clips, with the wing cases opening on the double jump and the fall, plus a new Glide."""
    flex_actions(arm); ad = arm.animation_data
    for nm in ('DoubleJump', 'Fall'):
        for t in [t for t in ad.nla_tracks if t.name == nm]: ad.nla_tracks.remove(t)
        bpy.data.actions.remove(bpy.data.actions[nm])
    action(arm, 'DoubleJump', 12, {0: wings_out(0), 3: {**wings_out(1, 24), 'thigh_p': (-60, 0, 0), 'shin_p': (80, 0, 0), 'thigh_n': (-60, 0, 0), 'shin_n': (80, 0, 0), 'spine': (-14, 0, 0), 'upper_n': (-30, 0, -30)},
        7: {**wings_out(1, -14), 'thigh_p': (-85, 0, 0), 'shin_p': (110, 0, 0), 'thigh_n': (-85, 0, 0), 'shin_n': (110, 0, 0), 'spine': (-25, 0, 0), 'upper_n': (-40, 0, 0)}, 12: {**wings_out(.55), 'thigh_p': (-30, 0, 0), 'shin_p': (40, 0, 0), 'thigh_n': (-20, 0, 0), 'shin_n': (30, 0, 0)}}, loop=False)
    fl = lambda k, u: {**wings_out(k, u), 'thigh_p': (-18, 0, 0), 'shin_p': (28, 0, 0), 'thigh_n': (11, 0, 0), 'shin_n': (22, 0, 0), 'upper_n': (0, 0, -42)}
    action(arm, 'Fall', 10, {0: fl(.55, 8), 5: fl(.62, -8), 10: fl(.55, 8)}); action(arm, 'Glide', 12, {0: fl(1, 14), 6: fl(1, -14), 12: fl(1, 14)})

if __name__ == '__main__':
    from export_table import material_table
    out = sys.argv[-1]; reset()
    for a in list(bpy.data.actions): bpy.data.actions.remove(a)
    arm, mesh = build(); flex_d_actions(arm); export_fbx(os.path.join(out, 'FlexD.fbx'), arm, mesh); json.dump({'materials': material_table(mesh)}, open(os.path.join(out, 'FlexD_Materials.json'), 'w'), indent=1)
    print('EXPORTED', tri_count([mesh]), [round(v, 2) for v in mesh.dimensions])
