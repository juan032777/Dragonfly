# The forest folk (P, Dec 23: "folklore small people with the big noses for some of them"): four of them, one rig. Out at night. Look waiting for P's OK.
# Usage: python3 rig_folk.py <folder>   writes Folk<Kind>.fbx (Elder, Granny, Trickster, Sprout) and Folk_Materials.json. They face Blender -Y. Elder is about 0.95 tall without his hat's tip.
# One quiet family of colours: bark, moss, dry leaf, cream; the only bright thing is firefly light.
import sys, os, math, json, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix
from kit import reset, mat
from rig_common import *
import rig_grey as G, rig_flex_d as F
from rig_grey import egg, limb, hoop, rings
from rig_flex_d import loft, cord
from rig_fox import tuft, tube
V = Vector; MM = {}
COL = {'skin': '#b88f69', 'skin2': '#cf9f7b', 'bark': '#5d4632', 'bark2': '#7a5f44', 'moss': '#5f7a3c', 'moss2': '#7f9850', 'mossdk': '#3d5430', 'leaf': '#a8743a', 'leaf2': '#8a5a30', 'cream': '#e6dcc2', 'cap': '#8e4436', 'white': '#ffffff', 'eye': '#2a1a10', 'iris': '#8a5a22', 'sclera': '#f4ecd8', 'glow': '#ffe27a', 'glass': '#cfe6d8', 'gold': '#c99a3c', 'dark': '#1d140d'}
KIND = {'Elder': dict(h=1.0, w=1.0), 'Granny': dict(h=.90, w=1.10), 'Trickster': dict(h=.98, w=.82), 'Sprout': dict(h=.62, w=.74)}
def M(n):
    if n not in MM:
        c = COL[n]
        if n == 'glow': m = mat(n, c, rough=.3, emit='#ffc93a', emit_str=2.2, coat=0)
        elif n == 'white': m = mat(n, c, rough=.2, emit=c, emit_str=1.1, coat=0)
        elif n in ('eye', 'iris'): m = mat(n, c, rough=.08, coat=.6)
        elif n == 'sclera': m = mat(n, c, rough=.25, coat=.3)
        elif n == 'gold': m = mat(n, c, metal=.9, rough=.32, coat=0)
        elif n == 'glass': m = mat(n, c, rough=.05, coat=0); m.node_tree.nodes['Principled BSDF'].inputs['Alpha'].default_value = .22
        else: m = mat(n, c, rough={'skin': .55, 'skin2': .5, 'cap': .45}.get(n, .85), coat=0)
        MM[n] = m
    return MM[n]
def leaf(b, d, L, w, m, bone, n_, curl=(0, 0, 0)):
    """A real leaf: pointed, folded along its middle, with a vein."""
    b, d, nn, cu = V(b), V(d).normalized(), V(n_).normalized(), V(curl); s = d.cross(nn).normalized(); nn = s.cross(d).normalized(); C = lambda t: b + d * L * t + cu * L * t * t; bm = bmesh.new(); mid, lf, rt = [], [], []
    for t, k in ((0, .10), (.18, .78), (.42, 1.0), (.68, .70), (.88, .28)): mid.append(bm.verts.new(C(t) + nn * w * .20)); lf.append(bm.verts.new(C(t) - s * w * k)); rt.append(bm.verts.new(C(t) + s * w * k))
    tip = bm.verts.new(C(1.06))
    for i in range(4): bm.faces.new((lf[i], mid[i], mid[i + 1], lf[i + 1])); bm.faces.new((mid[i], rt[i], rt[i + 1], mid[i + 1]))
    bm.faces.new((lf[4], mid[4], tip)); bm.faces.new((mid[4], rt[4], tip)); bmesh.ops.recalc_face_normals(bm, faces=list(bm.faces)); bmesh.ops.solidify(bm, geom=list(bm.faces), thickness=.006); return G.put('leaf', bm, m, bone, False)
def fly(p, r, bone):
    p = V(p); egg('flylight', p, (r, r, r * 1.25), 'glow', bone, u=12, v=8); egg('flybody', p + V((0, 0, r * 1.45)), (r * .55, r * .55, r * .7), 'dark', bone, u=10, v=6)
    for s in (-1, 1): leaf(p + V((0, .2 * r, r * 1.6)), (s, .25, .65), r * 2.6, r * .75, 'cream', bone, (0, -1, .3))

def build_folk(kind):
    rnd = random.Random({'Elder': 3, 'Granny': 7, 'Trickster': 11, 'Sprout': 5}[kind]); MM.clear(); G.PARTS.clear(); G.M = M; K = KIND[kind]; kid = kind == 'Sprout'; trick = kind == 'Trickster'; gran = kind == 'Granny'; elder = kind == 'Elder'
    # ---- feet first: large, bare and knobbly
    for s, sd in ((1, 'p'), (-1, 'n')):
        limb('leg', (s * .085, 0, .270), (s * .095, -.005, .085), .046, .036, 'skin', 'leg_' + sd, n=12); egg('ankle', (s * .096, 0, .070), (.044, .048, .040), 'skin', 'foot_' + sd, u=12, v=8); egg('foot', (s * .104, -.055, .038), (.056, .104, .038), 'skin', 'foot_' + sd, rot=Matrix.Rotation(math.radians(s * 10), 3, 'Z'), u=16, v=10)
        for k in range(4): egg('toe', V((s * .104, -.055, .028)) + Matrix.Rotation(math.radians(s * 10), 3, 'Z') @ V((s * (-.036 + .025 * k), -.098 + .0065 * k * k, 0)), (.0185 - .0016 * k, .022, .018), 'skin2', 'foot_' + sd, u=10, v=7)
        for k in range(4): a = math.tau * k / 4 + .5; tuft('legmoss', (s * .095 + math.sin(a) * .036, math.cos(a) * .036, .120), (math.sin(a) * .5, math.cos(a) * .5, -.8), .055, .022, 'moss' if k % 2 else 'mossdk', 'leg_' + sd, (math.sin(a), math.cos(a), .2))
    # ---- a pear of a body under layers of leaves
    secs = [((0, 0, .215), .100, .090), ((0, -.006, .250), .160, .148), ((0, -.012, .330), .186, .176), ((0, -.008, .420), .168, .156), ((0, 0, .510), .130, .118), ((0, .004, .580), .092, .084), ((0, .004, .620), .062, .060)]; rings('torso', secs, 'bark2', 'body', n=20)
    def sec(z):
        for (c0, a0, b0), (c1, a1, b1) in zip(secs, secs[1:]):
            if z <= c1[2]: q = max(0, (z - c0[2]) / (c1[2] - c0[2])); return a0 + (a1 - a0) * q, b0 + (b1 - b0) * q, c0[1] + (c1[1] - c0[1]) * q
        return secs[-1][1], secs[-1][2], secs[-1][0][1]
    PAL = {'Elder': ('moss', 'mossdk', 'moss2'), 'Granny': ('leaf', 'leaf2', 'leaf'), 'Trickster': ('bark', 'leaf2', 'mossdk'), 'Sprout': ('moss2', 'moss', 'moss2')}[kind]
    for row, (z, n, L, w) in enumerate(((.335, 17, .175, .052), (.425, 15, .170, .050), (.510, 13, .165, .047), (.585, 11, .150, .043))):
        for k in range(n):
            a = math.tau * (k + .5 * (row % 2)) / n; rx_, ry_, cy = sec(z); r = V((math.sin(a), -math.cos(a), 0)); p = V((r.x * rx_, cy + r.y * ry_, z)); leaf(p + r * .006, r * (.52 - .05 * row) + V((0, 0, -1)), L * rnd.uniform(.9, 1.12), w, PAL[(k + row) % 3], 'body', r + V((0, 0, .45)), r * .10)
    limb('neck', (0, 0, .560), (0, -.012, .720), .054, .058, 'skin', 'body', n=14)
    hoop('beltrope', (0, -.010, .372), (0, 0, 1), .196, .0125, 'cream', 'body', n=26, sq=.94); egg('beltknot', (.035, -.202, .368), (.022, .018, .020), 'cream', 'body', u=10, v=8); [cord('beltend', [V((.035, -.208, .360)), V((.035 + dx, -.222, .310)), V((.030 + dx * 1.5, -.218, .262))], [.0075, .0068, .0060], 'cream', 'body', n=6) for dx in (-.018, .020)]
    if gran: [tuft('shawl', (math.sin(a) * .100, -math.cos(a) * .092, .600), (math.sin(a) * .75, -math.cos(a) * .75, -.75), .175, .040, 'cream' if k % 3 else 'cap', 'body', (math.sin(a), -math.cos(a), .6), (0, 0, -.12)) for k, a in enumerate([math.tau * k / 18 for k in range(18)])]
    # ---- arms
    AR = {'p': (V((.112, .004, .545)), V((.205, .000, .430)), V((.232, -.095, .360))), 'n': (V((-.112, .004, .545)), V((-.215, -.010, .450)), V((-.262, -.120, .470)))}
    if elder: AR['n'] = (V((-.112, .004, .545)), V((-.230, -.005, .465)), V((-.330, -.090, .500)))
    if trick: AR['p'] = (V((.112, .004, .545)), V((.195, .035, .450)), V((.150, .085, .575)))
    if kid: AR = {'p': (V((.112, .004, .545)), V((.190, -.030, .455)), V((.075, -.175, .470))), 'n': (V((-.112, .004, .545)), V((-.190, -.030, .455)), V((-.075, -.175, .470)))}
    for sd, (S, El, Ha) in AR.items():
        s = 1 if sd == 'p' else -1; d = (Ha - El).normalized(); limb('uparm', S, El, .040, .032, 'skin', 'upper_' + sd, n=12); egg('elbow', El, (.034,) * 3, 'skin', 'fore_' + sd, u=12, v=8); limb('forearm', El, Ha, .032, .028, 'skin', 'fore_' + sd, n=12)
        for k in range(6): a = math.tau * k / 6; u = (El - S).normalized(); q = u.orthogonal().normalized(); r = q * math.cos(a) + u.cross(q) * math.sin(a); leaf(S + r * .030, u + r * .38, .150, .040, PAL[k % 3], 'upper_' + sd, r)
        pc = Ha + d * .030; up = V((0, 0, 1)); side = d.cross(up).normalized(); up = side.cross(d); egg('palm', pc, (.036, .036, .036), 'skin', 'hand_' + sd, u=14, v=10)
        for k in range(3): x = (k - 1) * .024; cord('finger', [pc + side * x + d * .018, pc + side * x * 1.35 + d * .058 + up * .008, pc + side * x * 1.3 + d * .078 - up * .024], [.0155, .0150, .0120], 'skin2', 'hand_' + sd, n=8)
        cord('thumb', [pc - side * s * .022, pc - side * s * .044 + d * .024 + up * .014, pc - side * s * .040 + d * .050 + up * .016], [.0155, .0145, .0115], 'skin2', 'hand_' + sd, n=8)
    # ---- head
    H = V((0, -.020, .775)); n0 = len(G.PARTS); fat = 1.10 if gran or kid else .92 if trick else 1
    rings('skull', [((0, -.030, -.150), .030, .026), ((0, -.028, -.140), .070 * fat, .062), ((0, -.018, -.100), .118 * fat, .108), ((0, -.006, -.040), .148 * fat, .138), ((0, 0, .030), .152 * fat, .146), ((0, .004, .095), .128 * fat, .126), ((0, .006, .140), .080, .080), ((0, .006, .158), .020, .020)], 'skin', 'head', n=26)
    for s in (-1, 1):                                                                                       # ears like curled leaves
        L = .165 if trick else .125 if kid else .140; leaf((s * .136 * fat, .012, -.012), (s * 1.0, .38, .42 if not elder else .05), L, .050, 'skin', 'head', (s * .2, -1, .1)); leaf((s * .146 * fat, .004, -.008), (s * 1.0, .38, .42 if not elder else .05), L * .68, .028, 'skin2', 'head', (s * .2, -1, .1))
        er = .046 if kid else .034; e = V((s * (.058 if not kid else .062), -.128 if not kid else -.122, .016)); egg('eyewhite', e, (er, er * .62, er * 1.08), 'sclera', 'head', u=18, v=12); f = V((-s * .10, -1, .02)).normalized(); egg('iris', e + f * er * .40, (er * .66, er * .34, er * .74), 'iris', 'head', u=16, v=10); egg('pupil', e + f * er * .60, (er * .40, er * .20, er * .47), 'eye', 'head', u=14, v=8); egg('glint', e + f * er * .76 + V((-er * .16, 0, er * .24)), (er * .15, er * .08, er * .18), 'white', 'head', u=8, v=6)
        lid = .50 if elder else .60 if trick else .82; cord('lid', [e + V((math.cos(a) * er * 1.08, -er * .50 * math.sin(a) - .004, er * (lid + .28 * math.sin(a) - (.22 * s * math.cos(a) * -1 if trick else 0)))) for a in [math.radians(180 * k / 8) for k in range(9)]], [.003, .009, .012, .013, .013, .013, .012, .009, .003], 'skin', 'head', n=8); kid or cord('bag', [e + V((math.cos(a) * er, -er * .42 * math.sin(a), -er * (.80 + .22 * math.sin(a)))) for a in [math.radians(180 * k / 6) for k in range(7)]], [.002, .006, .008, .009, .008, .006, .002], 'skin2', 'head', n=7)
        if not kid:                                                                                         # brows
            for k in range(5): x = .018 + .020 * k; tuft('brow', (s * x * 1.25, -.146 + .010 * k, (.052 if elder else .066) + (.010 * k if trick else .012 * math.sin(k * .8))), (s * .90, -.42, .16 if elder else .25), .064 if elder else .048, .014, 'cream' if not trick else 'bark', 'head', (0, -1, .3))
        egg('cheek', (s * .084 * fat, -.100, -.052), (.038, .021, .030), 'skin2', 'head', u=14, v=10)
    # THE NOSE
    if elder: egg('nose', (0, -.186, -.038), (.050, .062, .058), 'skin2', 'nose', u=20, v=14); cord('bridge', [V((0, -.138, .030)), V((0, -.168, -.004)), V((0, -.186, -.030))], [.018, .028, .040], 'skin2', 'nose', n=12); [egg('nostrilwing', (s * .040, -.166, -.056), (.026, .030, .024), 'skin2', 'nose', u=12, v=8) for s in (-1, 1)]; egg('wart', (.026, -.232, -.012), (.010, .009, .010), 'skin', 'nose', u=8, v=6)
    if gran: egg('nose', (0, -.176, -.034), (.056, .050, .048), 'skin2', 'nose', u=20, v=14)
    if trick: cord('nose', [V((0, -.128, .020)), V((0, -.170, -.008)), V((0, -.235, -.022)), V((0, -.300, -.012)), V((0, -.345, .018))], [.022, .036, .034, .024, .012], 'skin2', 'nose', n=14); egg('nosetip', (0, -.348, .020), (.016, .015, .016), 'skin2', 'nose', u=12, v=8); [egg('nostrilwing', (s * .026, -.168, -.030), (.021, .026, .019), 'skin2', 'nose', u=12, v=8) for s in (-1, 1)]
    if kid: egg('nose', (0, -.150, -.034), (.024, .020, .020), 'skin2', 'nose', u=14, v=10)
    # mouths
    if trick:
        P = [V((-.078, -.108, -.068)), V((-.044, -.128, -.092)), V((0, -.134, -.100)), V((.050, -.126, -.088)), V((.088, -.100, -.052))]; bm = bmesh.new(); up_ = [p + V((0, -.004, 0)) for p in P]; lo = [P[0] + V((0, -.004, -.002)), P[1] + V((0, -.004, -.020)), P[2] + V((0, -.004, -.026)), P[3] + V((0, -.004, -.021)), P[4] + V((0, -.004, -.002))]; vu, vl = [bm.verts.new(p) for p in up_], [bm.verts.new(p) for p in lo]
        for i in range(4): bm.faces.new((vu[i], vu[i + 1], vl[i + 1], vl[i]))
        bmesh.ops.solidify(bm, geom=list(bm.faces), thickness=.008); G.put('grin', bm, 'dark', 'head', False); cord('gumline', P, [.002, .006, .007, .006, .002], 'skin', 'head', n=6); cord('lowlip', lo, [.002, .007, .008, .007, .002], 'skin2', 'head', n=6); [box_(x, y, z) for x, y, z in ((-.022, -.139, -.106), (.030, -.137, -.101))]
    else: q = .040 if kid else .050; cord('smile', [V((-q, -.126 if not kid else -.124, -.084)), V((-q * .5, -.136, -.098)), V((0, -.139, -.102)), V((q * .5, -.136, -.098)), V((q, -.126 if not kid else -.124, -.084))], [.002, .0052, .0058, .0052, .002], 'dark', 'head', n=6)
    if elder:                                                                                               # a beard of cream moss down to his belt, and a mustache
        for row in range(5):
            for k in range(11 - row): a = math.radians(-74 + 148 * (k + .5 * (row % 2)) / (10 - row)); p = V((math.sin(a) * (.112 - .012 * row), -.050 - math.cos(a) * (.080 + .010 * row), -.082 - .034 * row)); tuft('beard', p, (math.sin(a) * .28, -.16, -1), .165 + .040 * (1 - abs(a)) + .012 * row, .031, 'cream', 'head', (math.sin(a), -1, .1), (0, .05, 0))
        for k in range(3): leaf((.05 - .045 * k, -.158 - .006 * k, -.150 - .050 * k), (.5 - .5 * k, -.3, -.8), .060, .018, 'moss2', 'head', (0, -1, .2))
        for s in (-1, 1): [tuft('mustache', (s * (.014 + .016 * k), -.158, -.074 + .003 * k), (s * (.80 + .1 * k), -.22, -.55 + .16 * k), .125 - .012 * k, .021, 'cream', 'head', (0, -1, .2), (0, 0, .14)) for k in range(4)]
    if gran:
        for s in (-1, 1):
            egg('bun', (s * .172, .030, -.052), (.062, .056, .060), 'cream', 'head', u=16, v=10); hoop('bunband', (s * .142, .020, -.022), (s, 0, -.5), .030, .009, 'cap', 'head', n=12); [cord('strand', [V((s * .010, -.134, .100)), V((s * (.050 + .018 * k), -.132 + .012 * k, .072 - .004 * k)), V((s * (.108 + .012 * k), -.082 + .020 * k, .034 - .012 * k)), V((s * .146, .000 + .012 * k, -.010 - .010 * k))], [.014, .021, .020, .012], 'cream', 'head', n=8) for k in range(3)]
            e = V((s * .058, -.166, .012)); hoop('glasses', e, (s * -.10, 1, 0), .043, .0058, 'gold', 'head', n=20); cord('glassarm', [e + V((s * .042, .002, .004)), V((s * .128, -.080, .020)), V((s * .160, .000, .010))], .0042, 'gold', 'head', n=5)
        cord('glassbridge', [V((-.016, -.170, .016)), V((0, -.178, .024)), V((.016, -.170, .016))], .0052, 'gold', 'head', n=6)
    # hats
    if elder:                                                                                               # a tall floppy hat of overlapping leaves
        hp = [V((0, .010, .100)), V((0, .014, .172)), V((.006, .030, .250)), V((.055, .070, .345)), V((.135, .095, .385)), V((.215, .100, .330))]; tube('hat', [(p, r, r, hp[min(5, i + 1)] - hp[max(0, i - 1)]) for i, (p, r) in enumerate(zip(hp, (.160, .138, .100, .064, .036, .012)))], 'mossdk', 'hat', 16, False)
        for row in range(4):
            for k in range(13 - 3 * row): a = math.tau * (k + .5 * (row % 2)) / (13 - 3 * row); r0 = (.158, .128, .092, .058)[row]; c = hp[row] + V((0, 0, .058)); r = V((math.sin(a), -math.cos(a), 0)); leaf(c + r * r0 * .92, r * .42 + V((0, 0, -1)), (.125 - .012 * row) * (.72 if row == 0 and math.cos(a) > .5 else 1), .046 - .005 * row, ('moss', 'moss2', 'mossdk')[(k + row) % 3], 'hat', r + V((0, 0, .5)))
        egg('hatberry', hp[5] + V((.012, .018, -.012)), (.020,) * 3, 'cap', 'hat', u=12, v=8)
    if gran:                                                                                                # a mushroom cap
        bmh = [((0, .010, .062), .120, .115), ((0, .010, .076), .232, .226), ((0, .010, .092), .246, .240), ((0, .010, .130), .222, .216), ((0, .012, .182), .156, .152), ((0, .014, .215), .076, .074), ((0, .014, .224), .014, .014)]; rings('mushcap', bmh, 'cap', 'hat', n=26); rings('gills', [((0, .010, .056), .128, .122), ((0, .010, .079), .230, .224)], 'cream', 'hat', n=26)
        for a, u, r in ((10, .150, .024), (62, .172, .019), (118, .146, .026), (170, .170, .020), (222, .150, .024), (280, .175, .021), (330, .176, .016), (40, .206, .015)): t = math.radians(a); R_ = .205 if u < .16 else .165 if u < .18 else .090; egg('spot', (math.sin(t) * R_ * 1.02, .010 - math.cos(t) * R_, u - .012), (r, r, r * .55), 'cream', 'hat', u=10, v=6)
    if trick:                                                                                               # half an acorn, worn crooked
        n1 = len(G.PARTS); rings('acorn', [((0, 0, .058), .148, .144), ((0, 0, .066), .166, .160), ((0, 0, .108), .158, .152), ((0, 0, .152), .118, .114), ((0, 0, .178), .060, .058), ((0, 0, .184), .012, .012)], 'bark', 'hat', n=22); cord('acornstem', [V((0, 0, .178)), V((.006, .010, .220)), V((.026, .018, .254))], [.016, .012, .010], 'bark2', 'hat', n=7)
        for row in range(4): n = 20 - 4 * row; [egg('acornscale', (math.sin(q) * (.164, .156, .134, .096)[row], -math.cos(q) * (.158, .150, .129, .092)[row], (.080, .108, .137, .161)[row]), (.026, .026, .017), 'bark2' if (k + row) % 2 else 'bark', 'hat', u=8, v=6) for k, q in enumerate([math.tau * (k + .5 * (row % 2)) / n for k in range(n)])]
        for o, _ in G.PARTS[n1:]: o.data.transform(Matrix.Translation((.012, .012, .006)) @ Matrix.Rotation(math.radians(13), 4, 'Y') @ Matrix.Rotation(math.radians(-8), 4, 'X'))
        for k in range(9): a = math.radians(100 + 20 * k); tuft('hair', (math.sin(a) * .130, -math.cos(a) * .128, .050), (math.sin(a), -math.cos(a) * 1.0, -.55), .105, .024, 'leaf' if k % 2 else 'leaf2', 'head', (math.sin(a), -math.cos(a), .6))
    if kid:                                                                                                 # a sprout growing out of the top
        cord('stem', [V((0, .006, .140)), V((.006, .004, .200)), V((0, .010, .250))], [.013, .010, .008], 'moss2', 'hat', n=7); leaf((0, .010, .246), (.9, -.12, .52), .150, .050, 'moss2', 'hat', (-.4, -.5, .9), (0, 0, -.25)); leaf((0, .010, .246), (-.9, .05, .40), .125, .044, 'moss', 'hat', (.4, -.5, .9), (0, 0, -.20))
        for row, (z, R_, n) in enumerate(((.148, .030, 8), (.128, .078, 13), (.092, .116, 17))):
            for k in range(n): a = math.tau * (k + .5 * (row % 2)) / n; fr = math.cos(a); tuft('hair', (math.sin(a) * R_, .004 - fr * R_, z), (math.sin(a), -fr, -.30 - .28 * row if fr < .55 else -.10 - .10 * row), (.105, .110, .105 if fr < .4 else .062)[row], .036, ('moss', 'moss2', 'mossdk')[(k + row) % 3], 'head', (math.sin(a) * .6, -fr * .6, 1), (0, 0, -.18))
    HS_ = 1.24 if kid else 1.0
    for o, b in G.PARTS[n0:]: o.data.transform(Matrix.Translation(H + V((0, 0, .03 if kid else 0))) @ Matrix.Scale(HS_, 4))
    # ---- what they carry
    hn = AR['n'][2] + (AR['n'][2] - AR['n'][1]).normalized() * .055; hp_ = AR['p'][2] + (AR['p'][2] - AR['p'][1]).normalized() * .050
    if elder:                                                                                               # a root staff with a jar of fireflies
        x, y = hn.x, hn.y; cord('staff', [V((x + .012, y + .010, .012)), V((x - .006, y, .20)), V((x + .008, y, .47)), V((x - .010, y, .74)), V((x - .004, y - .02, .96)), V((x - .050, y - .05, 1.085)), V((x - .105, y - .07, 1.070)), V((x - .115, y - .075, 1.012))], [.017, .015, .015, .016, .018, .015, .012, .007], 'bark', 'hand_n', n=8); j = V((x - .115, y - .076, .895)); rings('jar', [(tuple(j + V((0, 0, z))), r, r) for z, r in ((-.066, .036), (-.060, .050), (.020, .054), (.046, .040), (.058, .036))], 'glass', 'hand_n', n=16); hoop('jarlid', j + V((0, 0, .062)), (0, 0, 1), .034, .0100, 'bark2', 'hand_n', n=14); egg('cork', j + V((0, 0, .068)), (.034, .034, .012), 'bark2', 'hand_n', u=12, v=6); cord('jarstring', [j + V((0, 0, .076)), j + V((0, 0, .118))], .0042, 'cream', 'hand_n', n=5); [fly(j + V(q), .012, 'hand_n') for q in ((-.018, -.012, -.030), (.020, .006, -.006), (-.006, .016, .014))]
    if gran:                                                                                                # a basket of night berries
        b0 = hp_ + V((.014, -.010, -.120)); rings('basket', [(tuple(b0 + V((0, 0, z))), r, r * .86) for z, r in ((-.058, .058), (-.050, .070), (.012, .090), (.030, .092))], 'leaf', 'hand_p', n=18); [hoop('weave', b0 + V((0, 0, z)), (0, 0, 1), r, .0070, 'bark2', 'hand_p', n=22, sq=.86) for z, r in ((-.036, .078), (-.010, .086), (.028, .093))]; cord('handle', [b0 + V((math.cos(a) * .090, 0, .026 + math.sin(a) * .100)) for a in [math.pi * k / 10 for k in range(11)]], .0085, 'bark2', 'hand_p', n=6)
        for k in range(12): a = k * 2.4; r = .018 * math.sqrt(k) * 1.15; egg('berry', b0 + V((math.cos(a) * r, math.sin(a) * r * .86, .038 + .018 * (1 - r / .07))), (.021,) * 3, ('cap', 'glow', 'cap', 'bark')[k % 4] if k % 5 else 'glow', 'hand_p', u=10, v=7)
    if trick:                                                                                               # a sack over his shoulder with something shiny poking out
        c = V((.130, .205, .470)); rings('sack', [(tuple(c + V((0, 0, z))), r, r * .92) for z, r in ((-.165, .050), (-.150, .105), (-.080, .142), (.000, .130), (.070, .084), (.112, .040), (.130, .046), (.150, .064))], 'cream', 'body', n=18); hoop('sacktie', c + V((0, 0, .114)), (0, 0, 1), .041, .010, 'bark', 'body', n=14, sq=.92); cord('sackrope', [c + V((0, 0, .114)), V((.140, .130, .612)), hp_], [.009, .009, .009], 'bark', 'body', n=6); egg('patch', c + V((.060, .098, -.060)), (.046, .030, .044), 'leaf', 'body', u=10, v=8)
        for k, (dx, dy) in enumerate(((-.020, .010), (.024, -.004), (.004, -.026))): bm = bmesh.new(); bmesh.ops.create_cone(bm, cap_ends=True, segments=14, radius1=.034, radius2=.034, depth=.010); bmesh.ops.transform(bm, matrix=Matrix.Translation(c + V((dx, dy, .165 + .012 * k))) @ Matrix.Rotation(math.radians(50 + 40 * k), 4, 'X') @ Matrix.Rotation(k * 1.1, 4, 'Y'), verts=bm.verts); G.put('coin', bm, 'gold', 'body', False)
    if kid: p = (AR['p'][2] + AR['n'][2]) * .5 + V((0, -.055, .060)); fly(p, .030, 'hand_p')
    # ---- rig
    J = [('root', (0, 0, 0), (0, 0, .12), None), ('body', (0, 0, .24), (0, 0, .60), 'root'), ('head', (0, 0, .62), (0, 0, .90), 'body'), ('nose', (0, -.15, .74), (0, -.24, .73), 'head'), ('hat', (0, 0, .86), (0, .04, 1.05), 'head')]
    for sd, s in (('p', 1), ('n', -1)): S, El, Ha = AR[sd]; J += [('upper_' + sd, tuple(S), tuple(El), 'body'), ('fore_' + sd, tuple(El), tuple(Ha), 'upper_' + sd), ('hand_' + sd, tuple(Ha), tuple(Ha + (Ha - El).normalized() * .08), 'fore_' + sd), ('leg_' + sd, (s * .085, 0, .270), (s * .095, 0, .080), 'body'), ('foot_' + sd, (s * .095, 0, .080), (s * .104, -.10, .03), 'leg_' + sd)]
    X = Matrix.Diagonal((K['h'] * K['w'], K['h'] * K['w'], K['h'], 1)); U = Matrix.Diagonal((K['h'],) * 3 + (1,)); J = [(n, tuple(X @ V(a)), tuple(X @ V(b)), p) for n, a, b, p in J]
    for o, b in G.PARTS: o.data.transform(U if b in ('head', 'nose', 'hat') else X)
    arm = make_armature('FolkRig', J)
    for o, b in G.PARTS: skin(o, arm, rigid=b)
    mesh = join([o for o, _ in G.PARTS], 'Folk' + kind); bind(mesh, arm)
    for m in mesh.data.materials: m.name = 'Folk_' + m.name.split('.')[0]
    return arm, mesh
def box_(x, y, z): bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); bmesh.ops.scale(bm, vec=(.015, .008, .015), verts=bm.verts); bmesh.ops.translate(bm, vec=(x, y, z), verts=bm.verts); G.put('tooth', bm, 'cream', 'head', False)

def folk_actions(arm):
    T = math.tau; S = lambda f, n, k=1, o=0: math.sin(T * k * f / n + o)
    def P(**k):
        o = {b: ('w', 0, 0, 0) for b in ('body', 'head', 'nose', 'hat', 'upper_p', 'upper_n', 'fore_p', 'fore_n', 'leg_p', 'leg_n', 'foot_p', 'foot_n')}; o['root'] = ('loc', 0, 0, 0); o.update(k); return o
    action(arm, 'Idle', 80, {f: P(body=('w', 1.5 * S(f, 80), 2 * S(f, 80, 1, .5), 0), head=('w', 2 * S(f, 80, 1, 1), 5 * S(f, 80, 1, .3), 5 * S(f, 80)), hat=('w', 3 * S(f, 80, 1, -.8), 3 * S(f, 80, 1, -.4), 0), upper_p=('w', 3 * S(f, 80), 0, 0)) for f in range(0, 81, 10)})
    def step(f, n, a, hop, lean): return P(root=('loc', 0, hop * abs(S(f, n)), 0), body=('w', lean, 5 * S(f, n), 6 * S(f, n)), head=('w', -lean * .7, -4 * S(f, n), 0), hat=('w', 5 * S(f, n, 2, -.8), 5 * S(f, n, 1, -.6), 0), nose=('w', 5 * S(f, n, 2, -1), 0, 0), leg_p=('w', a * S(f, n), 0, 0), leg_n=('w', -a * S(f, n), 0, 0), foot_p=('w', 14 * max(0, -S(f, n, 1, 1.2)), 0, 0), foot_n=('w', 14 * max(0, S(f, n, 1, 1.2)), 0, 0), upper_p=('w', -a * .5 * S(f, n), 0, 0))
    action(arm, 'Walk', 28, {f: step(f, 28, 24, .012, 4) for f in range(0, 29, 4)}); action(arm, 'Run', 14, {f: step(f, 14, 44, .045, 14) for f in range(0, 15, 2)})
    action(arm, 'Talk', 60, {f: P(head=('w', 7 * S(f, 60, 4), 6 * S(f, 60), 5 * S(f, 60, 2)), nose=('w', 6 * S(f, 60, 4, -.8), 0, 0), hat=('w', 4 * S(f, 60, 4, -1), 0, 0), body=('w', 2 * S(f, 60, 2), 2 * S(f, 60), 0), upper_p=('w', -14 - 12 * S(f, 60, 2), 0, 0), fore_p=('w', -16 * S(f, 60, 2, -.5), 0, 0)) for f in range(0, 61, 4)})
    lf = lambda f: P(body=('w', -7 + 5 * S(f, 48, 6), 0, 0), head=('w', -14 + 7 * S(f, 48, 6, -.6), 0, 0), nose=('w', 9 * S(f, 48, 6, -1.2), 0, 0), hat=('w', 9 * S(f, 48, 6, -1.4), 0, 0), root=('loc', 0, .014 * abs(S(f, 48, 6)), 0)); action(arm, 'Laugh', 48, {f: P() if f in (0, 48) else lf(f) for f in range(0, 49, 2)}, loop=False)

if __name__ == '__main__':
    from export_table import material_table
    out = sys.argv[-1]; T = {}
    for kind in KIND:
        reset()
        for a in list(bpy.data.actions): bpy.data.actions.remove(a)
        arm, mesh = build_folk(kind); folk_actions(arm); export_fbx(os.path.join(out, 'Folk' + kind + '.fbx'), arm, mesh)
        for e in material_table(mesh): T.setdefault(e['name'], e)
        print('EXPORTED', kind, tri_count([mesh]), [round(v, 2) for v in mesh.dimensions])
    json.dump({'materials': list(T.values())}, open(os.path.join(out, 'Folk_Materials.json'), 'w'), indent=1)
