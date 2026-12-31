# Nyx, Design D (P, Dec 22: "make Nyx your 10-10 as well"), to match Flex Design D.
# Same skeleton, joints, clip names, length and saddle height as Design C (rig_nyx.py), plus lids and a jaw so she can blink, smile and get cross.
# Usage: python3 rig_nyx_d.py <folder>   writes NyxD.fbx and NyxD_Materials.json. Nothing in the game uses it until P says so. She faces Blender +X.
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix
from kit import reset, mat
from rig_common import *
import rig_grey as G, rig_flex_d as F
from rig_grey import egg, limb, hoop
from rig_flex_d import loft, cord
from rig_nyx import nyx_actions, TAIL, wings, tail

COL = {'violet': '#7a3ff0', 'dviolet': '#2b1268', 'lilac': '#b794ff', 'gold': '#e8ae38', 'dark': '#160c2e', 'glow': '#ff7a1c', 'eyeo': '#0a2f8f', 'iris': '#23a6ff', 'irisl': '#8fe6ff', 'pupil': '#030716', 'white': '#ffffff',
       'saddle': '#5a2f1c', 'saddle2': '#8a4f2a', 'wing0': '#ffc25a', 'wing1': '#ff9f80', 'wing2': '#e58ad8', 'wing3': '#b488ff', 'wing4': '#8aa2ff', 'wing5': '#5fd8ff', 'beetle': '#4fe07a', 'vein': '#d9a030', 'tongue': '#e0567a'}
MM = {}
def M(n):
    if n not in MM:
        c = COL[n]; al = None
        if n == 'glow': m = mat(n, c, rough=.2, emit='#ff6a10', emit_str=1.2, coat=0)
        elif n == 'gold': m = mat(n, c, metal=1, rough=.24, coat=0)
        elif n in ('violet', 'dviolet', 'lilac'): m = mat(n, c, metal=.4, rough=.28, coat=.35)
        elif n == 'eyeo': m = mat(n, c, rough=.06, emit='#0a3cc0', emit_str=.25, coat=.6)
        elif n == 'iris': m = mat(n, c, rough=.08, emit='#1488ff', emit_str=.75, coat=.4)
        elif n == 'irisl': m = mat(n, c, rough=.08, emit='#5fd0ff', emit_str=.9, coat=.4)
        elif n == 'pupil': m = mat(n, c, rough=.04, coat=.6)
        elif n == 'white': m = mat(n, c, rough=.2, emit=c, emit_str=1.4, coat=0)
        elif n == 'vein': m = mat(n, c, metal=.3, rough=.75, coat=0)        # calm gold for the thin wing lines: shiny gold there turns into sparkles in the game
        elif n == 'beetle': m = mat(n, c, rough=.5, emit='#2fd060', emit_str=.5, coat=0)
        elif n.startswith('wing'): m = mat(n, c, rough=.34, emit=('#ff9626', '#ff6a40', '#d050c0', '#8a4dff', '#4a6cff', '#22b8ff')[int(n[4])], emit_str=.42, coat=0); al = .50
        else: m = mat(n, c, rough=.65, coat=0)
        if al: m.node_tree.nodes['Principled BSDF'].inputs['Alpha'].default_value = al
        MM[n] = m
    return MM[n]
V = Vector
TOP = ((0, 1.16), (.50, .90), (.92, .40), (1.0, -.10), (.80, -.62), (.42, -.92))
def ring(c, t, w, hu, hd):
    """A keeled cross-section at c, facing along t (in the x-z plane)."""
    c = V(c); t = V(t).normalized(); y = V((0, 1, 0)); u = y.cross(-t).normalized(); u = u if u.z > 0 else -u
    P = [(a, b) for a, b in TOP] + [(0, -1.0)] + [(-a, b) for a, b in TOP[:0:-1]]
    return [c + y * a * w + u * b * (hu if b > 0 else hd) for a, b in P]
ZT = lambda t: .035 + .66 * t ** 3
CT = lambda t: V((-.10 - 2.30 * t, 0, ZT(t)))
def TT(t): return (CT(min(1.02, t + .02)) - CT(t - .02)).normalized()
RT = lambda t: .200 - .128 * t ** .92 + .018 * math.sin(math.pi * min(1, t * 2.2))

def build():
    MM.clear(); G.PARTS.clear(); G.M = M
    tb = lambda x: next(('tail%d' % (i + 1) for i in range(5) if x >= TAIL[i + 1][0]), 'tail5')
    # ---- tail: ten overlapping plates, each flared over the next, a ridge of fins on top
    N = 10
    for k in range(N):
        t0, t1 = k / N, (k + 1.16) / N; b = tb(CT((k + .5) / N).x); S = []
        for q, m in ((0, .86), (.30, .98), (.72, 1.04), (1, 1.13)): t = t0 + (t1 - t0) * q; r = RT(t) * m; S.append(ring(CT(t), -TT(t), r, r * .98, r * .92))
        loft('tailplate', S, 'violet' if k % 2 else 'dviolet', b, .006); cord('tailrim', S[-1], .0088 - .0042 * k / N, 'gold', b, True)
        te = t0 + (t1 - t0) * 1.0; r = RT(te) * 1.02; k % 3 == 0 and cord('tailseam', ring(CT(te + .012), -TT(te), r, r * .98, r * .92), .0060 - .0025 * k / N, 'glow', b, True)
        S = [ring(CT(t0 + (t1 - t0) * q), -TT(t0), RT(t0) * m, 0, RT(t0) * n) for q, m, n in ((.10, .34, .99), (.55, .44, 1.08), (.92, .30, 1.12))]; loft('belly', [[p for p in s if p.z <= max(s, key=lambda v: v.z).z] for s in S], 'lilac', b, .003)
        tm = t0 + (t1 - t0) * .42; c = CT(tm); tv = TT(tm); u = V((-tv.z, 0, tv.x)); u = u if u.z > 0 else -u; r = RT(tm); h = (.052 + .060 * math.sin(math.pi * (k + .7) / N)) * (1 if k else .55)
        fin = lambda y: [c - tv * .062 + u * r * 1.02 + V((0, y, 0)), c + tv * .010 + u * (r * 1.12 + h * .62) + V((0, y * .7, 0)), c + tv * .085 + u * (r * 1.12 + h) + V((0, y * .2, 0)), c + tv * .064 + u * r * 1.10 + V((0, y, 0))]
        if k: loft('fin', [fin(-.013), fin(.013)], 'lilac' if k % 2 else 'gold', b, .002)
    # her tail lantern: an ember in a gold cage
    e = CT(1.03); tv = TT(1.0); u = V((-tv.z, 0, tv.x)); u = u if u.z > 0 else -u; L = e + tv * .070; egg('lantern', L, (.050, .044, .050), 'glow', 'tail5'); limb('lanternbase', e - tv * .045, e + tv * .018, .050, .038, 'gold', 'tail5')
    for k in range(4): a = math.radians(45 + 90 * k); d = V((0, math.cos(a), 0)) + u * math.sin(a); cord('prong', [e + d * .040, L + d * .070, L + d * .056 + tv * .062, L + tv * .118 + u * .012], [.013, .012, .009, .002], 'gold', 'tail5', n=7)
    # ---- thorax
    TS = ((-.150, .165, .165, .160), (-.05, .230, .205, .210), (.10, .272, .232, .262), (.26, .272, .232, .288), (.38, .225, .200, .250), (.455, .135, .135, .150)); zc = lambda x: .035 + .03 * max(0, x)
    loft('thorax', [ring((x, 0, zc(x)), (1, 0, .02), w, a, b) for x, w, a, b in TS], 'violet', 'thorax', .008)
    def on(x, ang, e=.0):                                                                              # point on the thorax: ang from the top, + = right side
        x = min(max(x, TS[0][0]), TS[-1][0])
        for (x0, w0, a0, b0), (x1, w1, a1, b1) in zip(TS, TS[1:]):
            if x <= x1: q = max(0, (x - x0) / (x1 - x0)); w, a, b = w0 + (w1 - w0) * q, a0 + (a1 - a0) * q, b0 + (b1 - b0) * q; break
        P = ring((0, 0, 0), (1, 0, 0), w, a, b); th = math.radians(ang); best = None; d = V((0, math.sin(th), math.cos(th)))
        for i in range(len(P)):
            p, q = P[i], P[(i + 1) % len(P)]; den = d.y * (q - p).z - d.z * (q - p).y
            if abs(den) > 1e-9:
                k = (p.y * (q - p).z - p.z * (q - p).y) / den; m = (d.z * p.y - d.y * p.z) / den
                if k > 0 and -1e-4 <= m <= 1.0001: best = k
        return V((x, 0, zc(x))) + d * ((best or .2) + e)
    def plate(x0, x1, a0, a1, m, nose=0, e=.022, n=6, trim='gold'):
        top = [on(x0 - nose * (1 - abs(2 * i / n - 1)), a0 + (a1 - a0) * i / n, 0) for i in range(n + 1)] + [on(x1 - nose * (1 - abs(2 * i / n - 1)), a1 + (a0 - a1) * i / n, 0) for i in range(n + 1)]; o = V((sum(p.x for p in top) / len(top), 0, zc(.1))); up = lambda p, k: p + V((0, (p - o).y, (p - o).z)).normalized() * k
        loft('shell', [[up(p, -.012) for p in top], [up(p, e) for p in top]], m, 'thorax', .005); cord('shellrim', [up(p, e + .001) for p in top], .0080, trim, 'thorax', True)
    plate(-.115, .015, -88, 88, 'dviolet', .055, .026); plate(.300, .425, -98, 98, 'dviolet', -.055, .026)
    for s in (-1, 1):
        plate(.03, .285, s * 104, s * 150, 'dviolet', 0, .018, 3); cord('sideglow', [on(.045, s * 96, .010), on(.170, s * 99, .010), on(.275, s * 95, .010)], [.004, .009, .004], 'glow', 'thorax')
        for x, sz in ((.30, .078), (.06, .070)): c = V((x, .120 * s, .235)); egg('wingsocket', c, (sz, sz * .9, sz * .72), 'gold', 'thorax', sub=None) if False else hoop('wingsocket', c + V((0, .018 * s, .012)), (.0, .75 * s, .66), sz * .72, .018, 'gold', 'thorax', n=16); egg('wingball', c, (sz * .70, sz * .70, sz * .60), 'dark', 'thorax')
    # the spark in her chest: the Phoenix, long before anyone knows
    c = V((.405, 0, -.115)); n_ = V((.80, 0, -.60)); egg('spark', c + n_ * .020, (.046, .042, .046), 'glow', 'thorax'); hoop('sparkring', c + n_ * .022, n_, .054, .011, 'gold', 'thorax', n=22)
    for a in range(-2, 3): th = math.radians(90 + 50 * a); d = V((-n_.z * math.sin(th) * -1, math.cos(th), n_.x * math.sin(th))); cord('sparkray', [c + n_ * .024 + d * .062, c + n_ * .012 + d * .105], [.0095, .002], 'gold', 'thorax')
    # ---- saddle with a hand grip, and Flex's own mark behind it
    sd = lambda x, y, z: V((x, y, z)); SO = ((-.050, .105), (.030, .150), (.150, .160), (.255, .128), (.290, .070)); so = [(x, -y) for x, y in SO] + [(x, y) for x, y in SO[::-1]]
    loft('saddle', [[sd(x, y, .245 - y * y * 1.1) for x, y in so], [sd(x, y, .315 - y * y * 1.3) for x, y in so], [sd(.12 + (x - .12) * .72, y * .66, .322 - y * y * .6) for x, y in so]], 'saddle', 'thorax', .010); cord('saddlerim', [sd(x, y, .316 - y * y * 1.3) for x, y in so], .0095, 'gold', 'thorax', True)
    loft('cantle', [[sd(x, y, z) for y, z in ((-.105, .300), (-.080, .372), (0, .398), (.080, .372), (.105, .300))] for x in (-.062, -.024)], 'saddle2', 'thorax', .008); cord('grip', [sd(.270, -.062, .300), sd(.300, -.055, .372), sd(.306, 0, .396), sd(.300, .055, .372), sd(.270, .062, .300)], .0135, 'gold', 'thorax', n=8)
    for s in (-1, 1): cord('stirrupstrap', [V((.16, .165 * s, .262)), on(.17, s * 72, .030), on(.18, s * 98, .040), V((.20, .325 * s, -.075))], .0085, 'saddle2', 'thorax'); hoop('stirrup', (.20, .325 * s, -.112), (0, 1, 0), .036, .0085, 'gold', 'thorax', n=16)
    def bm_(x, y): t = (-.10 - x) / 2.30; r = RT(max(0, t)) * 1.055; return V((x, y, ZT(max(0, t)) + r * (1.16 - .52 * abs(y) / r) * .98 + .004))
    cord('beetlemark', [bm_(x, y) for x, y in ((-.312, 0), (-.300, .040), (-.262, .062), (-.222, .050), (-.200, .022), (-.200, -.022), (-.222, -.050), (-.262, -.062), (-.300, -.040))], .0052, 'beetle', 'tail1', True)
    cord('beetlemark', [bm_(-.308, 0), bm_(-.224, 0)], .0042, 'beetle', 'tail1'); cord('beetlemark', [bm_(-.226, -.046), bm_(-.222, 0), bm_(-.226, .046)], .0042, 'beetle', 'tail1')
    for s in (-1, 1): cord('beetlemark', [bm_(-.200, .012 * s), bm_(-.176, .036 * s), bm_(-.150, .026 * s)], [.0052, .0046, .0018], 'beetle', 'tail1')
    # ---- head
    HS = ((.440, .100, .100, .100, .105), (.500, .175, .150, .135, .120), (.585, .222, .182, .160, .128), (.680, .212, .176, .118, .118), (.765, .165, .138, .090, .098), (.845, .108, .086, .060, .078), (.905, .064, .050, .034, .066), (.930, .030, .024, .014, .064))
    loft('head', [ring((x, 0, z), (1, 0, 0), w, a, b) for x, w, a, b, z in HS], 'violet', 'head', .008)
    limb('neck', (.40, 0, .065), (.50, 0, .110), .098, .092, 'dark', 'thorax'); [hoop('neckring', (.425 + .028 * k, 0, .078 + .012 * k), (1, 0, .3), .098, .012, 'gold' if k == 1 else 'dviolet', 'thorax', n=20) for k in range(3)]
    loft('muzzle', [ring((x, 0, z), (1, 0, 0), w, a, .010) for x, w, a, z in ((.700, .085, .165, .122), (.790, .070, .130, .106), (.870, .046, .082, .088), (.920, .022, .044, .072))], 'dviolet', 'head', .005)
    JS = ((.600, .160, .030, .080, .000), (.700, .168, .034, .078, .010), (.790, .124, .030, .062, .026), (.870, .070, .022, .042, .038), (.915, .032, .012, .022, .046)); flat = lambda x, w, u, dn, z: [V((x, a * w, z + b)) for a, b in ((-.6, u * .5), (.6, u * .5), (1, 0), (.86, -dn * .55), (.45, -dn), (-.45, -dn), (-.86, -dn * .55), (-1, 0))]
    loft('jaw', [flat(*q) for q in JS], 'lilac', 'jaw', .006); loft('mouthfloor', [[V((x, a * w * .84, z + u * b)) for a, b in ((-1, .3), (-.6, .62), (.6, .62), (1, .3))] for x, w, u, dn, z in JS], 'dark', 'jaw', .002); loft('tongue', [[V((x, a * w, z + b)) for a, b in ((-1, 0), (-.6, h), (.6, h), (1, 0))] for x, w, h, z in ((.66, .060, .016, .028), (.76, .066, .018, .038), (.83, .048, .013, .046), (.862, .020, .004, .048))], 'tongue', 'jaw', .004)
    for s in (-1, 1):
        cord('smile', [V((.934, .006 * s, .053)), V((.905, .054 * s, .043)), V((.845, .092 * s, .036)), V((.765, .140 * s, .038)), V((.690, .184 * s, .040)), V((.640, .206 * s, .062))], [.0055, .0065, .0070, .0070, .0065, .0020], 'dark', 'head')
        egg('nostril', (.905, .022 * s, .098), (.008, .005, .006), 'dark', 'head', u=8, v=6)
    EC = lambda s: V((.655, .146 * s, .158)); ER = .150
    for s, sd_ in ((-1, 'L'), (1, 'R')):
        c = EC(s); d = V((.79, .60 * s, .10)).normalized(); side = d.cross(V((0, 0, 1))).normalized(); upv = side.cross(d); O = Matrix((side, upv, d)).transposed()
        egg('eyeball', c, (ER,) * 3, 'eyeo', 'head', u=28, v=18); K = 1 / .128
        def disc(nm, rx, ry, k, m, x=0, y=0):
            bm = bmesh.new(); pt = lambda a, b: bm.verts.new(c + (side * math.sin(a) + upv * math.sin(b) + d * math.sqrt(max(.02, 1 - math.sin(a) ** 2 - math.sin(b) ** 2))) * ER * k)
            R = [[pt((x + rx * q * math.cos(h)) * K, (y + ry * q * math.sin(h)) * K) for h in [2 * math.pi * j / 26 for j in range(26)]] for q in (1, .66, .33)]; o = pt(x * K, y * K)
            for A, B in zip(R, R[1:]):
                for j in range(26): bm.faces.new((A[j], A[(j + 1) % 26], B[(j + 1) % 26], B[j]))
            for j in range(26): bm.faces.new((R[-1][j], R[-1][(j + 1) % 26], o))
            bmesh.ops.recalc_face_normals(bm, faces=list(bm.faces)); f0 = max(bm.faces, key=lambda f: f.calc_center_median().dot(d))
            if f0.normal.dot(d) < 0: bmesh.ops.reverse_faces(bm, faces=list(bm.faces))
            G.put(nm, bm, m, 'head')
        fx = .030 * (1 if side.x > 0 else -1)                                                          # both eyes look a little inwards, so she looks at you
        disc('iris', .096, .101, 1.022, 'iris', fx * .7); disc('irisl', .068, .050, 1.034, 'irisl', fx * .8, -.036); disc('pupil', .051, .067, 1.046, 'pupil', fx, .004); disc('shine', .022, .026, 1.056, 'white', fx - .024, .036); disc('shine2', .0105, .0105, 1.056, 'white', fx + .028, -.032)
        hoop('eyerim', c + d * .032, d, .1235 * ER / .128, .0125, 'gold', 'head', n=30)
        # upper lid: a half shell that turns about the eye's side axis
        bm = bmesh.new(); R = []; r = ER * 1.085
        for i in range(9):
            th = math.radians(-6 + 100 * i / 8); row = []
            for j in range(17): ph = math.radians(180 * j / 16); q = side * math.cos(ph) * math.cos(0) ; a_ = math.sin(ph); row.append(bm.verts.new(c + side * math.cos(ph) * r + (upv * math.sin(th) + d * math.cos(th) * 1.0) * a_ * r))
            R.append(row)
        for A, B in zip(R, R[1:]):
            for j in range(16):
                if len({A[j], A[j + 1], B[j + 1], B[j]}) == 4: bm.faces.new((A[j], A[j + 1], B[j + 1], B[j]))
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=.0004); bmesh.ops.rotate(bm, cent=c, matrix=Matrix.Rotation(math.radians(LIDUP), 3, side), verts=bm.verts); bmesh.ops.solidify(bm, geom=list(bm.faces), thickness=.007); G.put('lid', bm, 'violet', 'lid_' + sd_)
        rim = [c + (Matrix.Rotation(math.radians(LIDUP), 3, side) @ (side * math.cos(ph) + (upv * math.sin(math.radians(-6)) + d * math.cos(math.radians(-6))) * math.sin(ph))) * r * 1.012 for ph in [math.radians(180 * j / 16) for j in range(17)]]; cord('lidrim', rim, .0085, 'dviolet', 'lid_' + sd_)
        bm = bmesh.new(); R = []; rl = ER * 1.07; dn = lambda th: -upv * math.sin(th) + d * math.cos(th)
        for i in range(7): th = math.radians(100 * i / 6); R.append([bm.verts.new(c + (side * math.cos(math.radians(180 * j / 16)) + dn(th) * math.sin(math.radians(180 * j / 16))) * rl) for j in range(17)])
        for A, B in zip(R, R[1:]):
            for j in range(16): bm.faces.new((A[j], B[j], B[j + 1], A[j + 1]))
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=.0004); bmesh.ops.rotate(bm, cent=c, matrix=Matrix.Rotation(math.radians(-72), 3, side), verts=bm.verts); bmesh.ops.solidify(bm, geom=list(bm.faces), thickness=.006); G.put('lidlow', bm, 'violet', 'low_' + sd_)
        # the grin: a curl at the corner of her mouth, drawn on the lower lid so it only shows when the lid comes up (Happy)
        P_ = [V((c.x + math.sqrt(max(.0004, (rl + .006) ** 2 - (y - .146) ** 2 - (z - c.z) ** 2)), y * s, z)) for y, z in ((.140, .034), (.176, .034), (.210, .054), (.234, .100))]; cord('grin', [c + Matrix.Rotation(math.radians(-56), 3, side) @ (p - c) for p in P_], [.0070, .0075, .0065, .0020], 'dark', 'low_' + sd_)
        # brow and crest blades sweeping back from the eyes
        cord('brow', [V((.850, .050 * s, .214)), V((.790, .108 * s, .296)), V((.670, .176 * s, .338)), V((.530, .222 * s, .318))], [.008, .019, .020, .006], 'gold', 'brow_' + sd_, n=8)
        for k, (y, z, L_, hh, mm) in enumerate(((.050, .262, .330, .200, 'violet'), (.112, .248, .285, .125, 'lilac'), (.168, .205, .220, .050, 'violet'))):
            b0, b1 = V((.640 - .03 * k, y * s, z)), V((.520 - .02 * k, (y * 1.05) * s, z - .018)); tip = V((.520 - L_, (y * 1.9 + .02) * s, z + hh)); w_ = V((0, .017 * s, .004)); md = b0.lerp(tip, .5) + V((.0, 0, .040)); pts = [b0, md, tip, b1.lerp(tip, .45), b1]; loft('crest', [[p - w_ * (.2 if p is tip else 1) for p in pts], [p + w_ * (.2 if p is tip else 1) for p in pts]], mm, 'head', .004); cord('crestrim', [b0, md, tip], [.009, .0075, .002], 'gold', 'head')
        cord('feeler', [V((.700, .040 * s, .262)), V((.640, .075 * s, .400)), V((.470, .140 * s, .520)), V((.260, .205 * s, .560)), V((.090, .250 * s, .520))], [.014, .012, .010, .008, .005], 'gold', 'head', n=8); egg('feelertip', (.075, .254 * s, .515), (.024, .020, .020), 'glow', 'head', u=12, v=8)
    loft('crown', [[V((x, y, z)) for x, y, z in ((.815, 0, .214), (.745, .040, .262), (.650, .034, .296), (.590, 0, .300), (.650, -.034, .296), (.745, -.040, .262))], [V((x, y, z)) for x, y, z in ((.790, 0, .240), (.740, .024, .286), (.660, .020, .316), (.610, 0, .318), (.660, -.020, .316), (.740, -.024, .286))]], 'gold', 'head', .004); egg('crowngem', (.706, 0, .304), (.036, .018, .014), 'glow', 'head', rot=Matrix.Rotation(math.radians(24), 3, 'Y'))
    # ---- legs: armoured, front pair are little hands that can carry a gun
    for s in (-1, 1):
        for k, x in enumerate((.35, .20, .05)):
            h, kn, ft = V((x, .165 * s, -.165)), V((x + .055, .300 * s, -.265)), V((x + .165 - .045 * k, .235 * s, -.425)); limb('leg', h, kn, .030, .024, 'dark', 'thorax', n=9); limb('leg2', kn, ft, .022, .013, 'dark', 'thorax', n=8); F.facet('greave', kn, ft, ((.10, .030), (.35, .037), (.72, .024)), (.3, s, 0), 'violet', 'thorax', (1, 0), .0048); egg('joint', kn, (.031,) * 3, 'gold', 'thorax', u=10, v=8)
            for a in ((-.018, .030), (.018, .034), (0, -.020)): cord('claw', [ft, ft + V((.020 + a[1] * .5, a[0], -.020)), ft + V((.030 + a[1], a[0] * 1.4, -.052))], [.0095, .0075, .0015], 'gold', 'thorax', n=5)
    # ---- wings: gold leading edge, stained-glass cells from amber to violet to blue
    for nm, wx, ln, ld, tr, raise_, sweep in (('wingF_', .30, 1.86, .110, .285, .30, .07), ('wingB_', .06, 1.74, .100, .390, .14, -.32)):
        for s, sd_ in ((-1, 'L'), (1, 'R')):
            o = V((wx, .12 * s, .24)); f = V((sweep, s, raise_)).normalized(); up = V((0, -raise_ * s, 1)).normalized(); up = (up - f * up.dot(f)).normalized(); ch = f.cross(up) * s; ch = ch if ch.x > 0 else -ch; bn = nm + sd_; _ = 0
            lead = lambda a: ld * (.30 + 1.0 * math.sin(math.pi * min(1, .10 + a * .80)) ** .8) * (1 if a < .86 else 1 - ((a - .86) / .14) ** 2 * .75)
            trail = lambda a: -tr * (.16 + 1.0 * math.sin(math.pi * min(1, a * .92 + .05)) ** .85 * (.80 + .35 * a)) * (1 if a < .84 else 1 - ((a - .84) / .16) ** 2 * .82)
            NC, NY = 12, 5; H = 2 * NC                                                    # honeycomb panes, like a real dragonfly's: every second row is shifted half a pane
            def pt(h, v, dz=0): a = min(1, h / H); l, t = lead(a), trail(a) * (1 - .05 * (h % 2) * (v > .99)); v = v + dz; return o + f * (.045 + a * ln) + ch * (l + (t - l) * v) + up * (.030 * math.sin(math.pi * v) * (1 - a * .4) + .035 * a * a)
            def node(h, j): return pt(h, j / NY, 0 if j in (0, NY) else (-.034 if (h + j) % 2 else .034) * (h > 0))
            bms = [bmesh.new() for _ in range(6)]
            for j in range(NY):
                for h0 in range(-(j % 2), H, 2):
                    hs = [h for h in (h0, h0 + 1, h0 + 2) if 0 <= h <= H]
                    if len(hs) < 2: continue
                    g = (h0 + 1) / H + .040 * (j - 2) + .015 * math.sin(h0 * 2.1 + j * 1.7); bm = bms[max(0, min(5, int(g * 6.2 - .1)))]; q = [node(h, j) for h in hs] + [node(h, j + 1) for h in hs[::-1]]
                    bm.faces.new([bm.verts.new(p + up * .0022) for p in q]); bm.faces.new([bm.verts.new(p - up * .0022) for p in q][::-1])
                    if h0 > 0: cord('cross', [node(h0, j), node(h0, j + 1)], .0036, 'vein', bn, n=4)
            for z_, bm in enumerate(bms): G.put('membrane', bm, 'wing%d' % z_, bn, False) if bm.faces else bm.free()
            cord('leadedge', [o + f * .02] + [pt(h, 0) for h in range(0, H + 1, 2)], [.017] + [.0135 - .0095 * h / H for h in range(0, H + 1, 2)], 'gold', bn, n=7)
            for j in range(1, NY): cord('vein', [node(h, j) for h in range(H + 1)], [(.0078 if j in (1, 3) else .0050) * (1 - .55 * h / H) for h in range(H + 1)], 'vein', bn, n=4)
            cord('trailedge', [node(h, NY) for h in range(H + 1)], .0042, 'vein', bn, n=5)
            A_, M_, B_ = H * .76, H * .84, H * .92; e_ = lambda h, v: pt(int(round(h / 2) * 2), v); loft('stigma', [[e_(A_, 0) + up * e, e_(M_, 0) + ch * .008 + up * e, e_(B_, 0) + up * e, e_(B_, .055) + up * e, e_(A_, .065) + up * e] for e in (-.006, .006)], 'glow', bn, .002)
    B = [('root', (0, 0, -0.4), (0, 0, -0.2), None), ('thorax', (-0.02, 0, 0.1), (0.42, 0, 0.12), 'root'), ('head', (0.42, 0, 0.12), (0.85, 0, 0.2), 'thorax')]
    for i in range(5): (x0, z0), (x1, z1) = TAIL[i], TAIL[i + 1]; B.append(('tail%d' % (i + 1), (x0, 0, z0), (x1, 0, z1), 'thorax' if i == 0 else 'tail%d' % i))
    for side_, sy in (('L', -1), ('R', 1)):
        B.append(('wingF_' + side_, (0.3, 0.12 * sy, 0.24), (0.42, 1.65 * sy, 0.62), 'thorax')); B.append(('wingB_' + side_, (0.06, 0.12 * sy, 0.24), (-0.3, 1.55 * sy, 0.42), 'thorax'))
        d = V((.79, .60 * sy, .10)).normalized(); a = d.cross(V((0, 0, 1))).normalized(); [B.append((q + side_, tuple(EC(sy)), tuple(EC(sy) + a * .2), 'head')) for q in ('lid_', 'low_')]; B.append(('brow_' + side_, (.62, .195 * sy, .33), (.82, .08 * sy, .26), 'head'))
    B.append(('jaw', (.60, 0, .01), (.90, 0, .03), 'head'))
    arm = make_armature('NyxRig', B)
    for o, b in G.PARTS: skin(o, arm, rigid=b)
    mesh = join([o for o, _ in G.PARTS], 'Nyx'); bind(mesh, arm)
    for m in mesh.data.materials: m.name = 'Nyx_' + m.name.split('.')[0]
    return arm, mesh
LIDUP = 58                                                            # how far the lids rest open

def lidrot(sy, close, tilt):
    d = V((.79, .60 * sy, .10)).normalized(); a = d.cross(V((0, 0, 1))).normalized(); e = (Matrix.Rotation(math.radians(-tilt * sy), 3, d) @ Matrix.Rotation(math.radians(-close), 3, a)).to_euler('XYZ'); return ('w',) + tuple(math.degrees(v) for v in e)
def face(lid=0, low=0, jaw=0, brow=0, tilt=0):
    """Degrees. lid: upper lid down (74 = shut). low: lower lid up (smiling eyes). jaw: open. brow: + = cross, - = worried. tilt: upper lid slants, + = sad, - = cross."""
    return {'lid_L': lidrot(-1, lid, tilt), 'lid_R': lidrot(1, lid, tilt), 'low_L': (0, low, 0), 'low_R': (0, low, 0), 'jaw': ('w', 0, jaw, 0), 'brow_L': ('w', -brow, brow * .5, 0), 'brow_R': ('w', brow, brow * .5, 0)}
def nyx_d_actions(arm):
    nyx_actions(arm); b = {**wings(12, 8), **tail(0, 0)}; pose = lambda **k: {**b, **face(**k)}
    # face clips: play them on the lids, brows and jaw only, over whatever she is doing
    def clip(n, end, a, z, **k): action(arm, n, end, {0: pose(), a: pose(**k), z: pose(**k), end: pose()}, loop=False)
    clip('Blink', 8, 3, 5, lid=74); clip('Happy', 30, 6, 24, low=56, jaw=19, brow=-20, tilt=10); clip('Focus', 30, 5, 25, lid=26, low=30, brow=9, tilt=-10); clip('Shout', 24, 5, 17, lid=16, jaw=30, brow=9, tilt=-12)
    sad = {**pose(lid=27, brow=-26, tilt=24), 'head': ('w', 0, 10, 0), **tail(6, 0)}; action(arm, 'Sad', 40, {0: pose(), 12: sad, 32: sad, 40: pose()}, loop=False)

if __name__ == '__main__':
    from export_table import material_table
    out = sys.argv[-1]; reset()
    for a in list(bpy.data.actions): bpy.data.actions.remove(a)
    arm, mesh = build(); nyx_d_actions(arm); export_fbx(os.path.join(out, 'NyxD.fbx'), arm, mesh); json.dump({'materials': material_table(mesh)}, open(os.path.join(out, 'NyxD_Materials.json'), 'w'), indent=1)
    print('EXPORTED', tri_count([mesh]), [round(v, 2) for v in mesh.dimensions])
