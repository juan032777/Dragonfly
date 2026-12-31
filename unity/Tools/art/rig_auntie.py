# Auntie Sea Moss, new look (P, Dec 31, 2026, 10:45 am: "she definitely needs a redesign"). Half human, half siren: she lost her tail as a child and has been on land ever since.
# Drawn like Flex's Design J (flat colours, ink lines), with its tools. P's yes: Dec 31, 10:54 am.
# For the game: auntie_lite.py (one light copy on the forest folk's bones and clips, FolkGrannyLite.fbx).
# Usage: python3 rig_auntie.py <picture.png> <view> [w h samples]   views: see VIEWS
import sys, os, math, random, bpy, bmesh
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import rig_flex_j as J
from rig_flex_j import V, Matrix, T, Surf, smooth, tube, ball, disc, patch, trim, obj, R, TR, Polygon, folds
C = J.COL
C.update({'skin': ('#8f5636', '#673823', '#b0724a'), 'skinsh': ('#673823',) * 3, 'lipc': ('#a34a4a',) * 3, 'lipd': ('#7a2f36',) * 3, 'iris': ('#ffc22e',) * 3, 'iris2': ('#c9780f',) * 3, 'iris3': ('#fff0a6',) * 3, 'brow': ('#e9ecf6',) * 3,
          'hair': ('#dde2f0', '#98a3c6', '#ffffff'), 'tip': ('#43cfc6', '#1f9aa2', '#a8f5ea'), 'coat': ('#17606b', '#0d3d4c', '#2f8f96'), 'lining': ('#e0762a', '#a94a1c', '#ffa850'), 'shirt': ('#efe3c8', '#bfa98c', '#fffaf0'), 'trous': ('#3a3466', '#241f45', '#5a5296'), 'gold': ('#f0a830', '#b06a18', '#ffe08a'),
          'sash': ('#e8822c', '#ad4d1a', '#ffb765'), 'wood': ('#8b6a4c', '#5a412e', '#b8946e'), 'scale': ('#2fb3b3', '#17707c', '#9af0e4'), 'shell': ('#f6e8dc', '#c9a89c', '#ffffff'), 'moss': ('#d8a93a', '#a8701c', '#ffe08a'), 'moss2': ('#9a4f78', '#6a2f56', '#c97aa2'), 'jar': ('#bfe9e6',) * 3, 'bag': ('#7a4a2c', '#4d2c1a', '#a8714a'),
          'r_earth': ('#6fbf4a', '#3f7d30', '#a6e878'), 'r_fire': ('#ff8a2c', '#c2501a', '#ffbd70'), 'r_water': ('#3cb4f0', '#1c6cae', '#94defc'), 'r_wind': ('#e6f2ff', '#a9bede', '#ffffff'), 'r_space': ('#a36af0', '#6438ac', '#d0aaff')})
J.FLAT |= {'lipc', 'lipd', 'brow', 'jar'}
rnd = random.Random(4); MARK = {}
def quiet(f, *a, remap=None):                                          # Flex's hand without his glove
    o = J.mat, J.patch, J.trim; J.mat = lambda n: o[0]((remap or {}).get(n, n)); J.patch = J.trim = lambda *a, **k: None
    try: f(*a)
    finally: J.mat, J.patch, J.trim = o
def sheet(fn, m, nu, nv, M=None, ink=None, e=0):                       # an open cloth: fn(u, v) with u, v from 0 to 1
    nu, nv = J.Q(nu, 4), J.Q(nv, 3)
    bm = bmesh.new(); P = [[bm.verts.new(fn(i / nu, j / nv)) for i in range(nu + 1)] for j in range(nv + 1)]
    for j in range(nv): [bm.faces.new((P[j][i], P[j][i + 1], P[j + 1][i + 1], P[j + 1][i])) for i in range(nu)]
    return obj(bm, m, M, ink)
def loc_(P, r, M=None, tip=True, cuff=None, m='hair', root=False):                 # one lock of hair: a soft rope with a sea-green end
    Q = [V(p) for p in smooth([tuple(p) for p in P], 9 if J.GAME is None else 3 if not root else 2, False)]; n = len(Q); rr = [r * (1 + .10 * math.sin(i * 1.9)) * (1 if i < n - 4 else .92 - .16 * (i - n + 4)) for i in range(n)]; rr = [q * min(1, .55 + i * .07) for i, q in enumerate(rr)] if root else rr; k = int(n * .70) if tip else n - 1
    tube(Q[:k + 1], rr[:k + 1], m, M, False, 9, .0024)
    if tip: tube(Q[k:], [q * 1.02 for q in rr[k:]], 'tip', M, False, 9, .0024)
    if cuff is not None: i = int(n * cuff); d = (Q[i + 1] - Q[i - 1]).normalized() * .009; tube([Q[i] - d, Q[i] + d], r * 1.32, 'gold', M, False, 12, .0018)
    return Q
# ================================================================ the head
def nose(x, z):
    g = 0
    if .066 < z < .148: g = max(0, (z - .072) / .014) if z < .086 else (1 - (z - .086) / .062) ** 1.3; g = min(1, g)
    b = max(0, 1 - abs(z - .083) / .015); return .0215 * g * math.exp(-(x / (.0100 + .0085 * b)) ** 2) + .0080 * b * math.exp(-((abs(x) - .0145) / .0070) ** 2) - .0035 * math.exp(-((abs(x) - .042) / .022) ** 2 - ((z - .125) / .022) ** 2) + .0055 * math.exp(-((abs(x) - .050) / .018) ** 2 - ((z - .078) / .018) ** 2) + .004 * math.exp(-(x / .024) ** 2 - ((z - .042) / .016) ** 2) + .002 * math.exp(-(x / .018) ** 2 - ((z - .008) / .012) ** 2)
HEAD = [(-.014, 0, -.058, .020, .018, .022), (-.006, 0, -.050, .040, .040, .044), (.012, 0, -.036, .062, .062, .054), (.038, 0, -.018, .080, .080, .064), (.070, 0, -.004, .0965, .095, .082), (.105, 0, 0, .1005, .099, .098), (.140, 0, 0, .100, .101, .112), (.180, 0, 0, .103, .102, .118), (.220, 0, 0, .101, .100, .115), (.260, 0, 0, .084, .084, .096), (.288, 0, 0, .050, .050, .058), (.300, 0, 0, .012, .012, .014)]
def head(M):
    f = Surf(HEAD, .1, M, 2.2, nose); f.mesh('skin', 128, 90); F = f.front; pat = lambda P, m, e: patch(F, P, m, e, 0, 0, .0032, M, 0, 0)
    line = lambda P, m, e, w, k=6: (lambda Q: pat(Q + [(x, z + 2 * (.0002 + w * math.sin(math.pi * (len(Q) - 1 - i) / (len(Q) - 1)) ** .6)) for i, (x, z) in enumerate(Q[::-1])], m, e))(smooth(P, k, False))
    for s in (1, -1):
        X = lambda P: [(x * s, z) for x, z in P]; XL = lambda P: X(P) if s > 0 else X(P)[::-1]
        up = [(.0180, .1150), (.0240, .1220), (.036, .1285), (.050, .1300), (.0630, .1255), (.0705, .1165)]; dn = [(.0620, .1150), (.0490, .1135), (.0330, .1130), (.0230, .1130)]; eye = Polygon(smooth(up + dn, 6)); pat(X(list(eye.exterior.coords)[:-1]), 'white', .0012)
        ell = lambda cx, cz, a, b, n=30: Polygon([(cx + math.cos(k / n * T) * a, cz + math.sin(k / n * T) * b) for k in range(n)]); c = (.0435, .1205)
        def on(p, m, e, clip=eye):
            q = p.intersection(clip)
            for g in (q.geoms if hasattr(q, 'geoms') else [q]):
                if g.geom_type == 'Polygon' and g.area > 1e-7: pat(X(list(g.exterior.coords)[:-1]), m, e)
        ir = ell(*c, .0112, .0124); on(ell(*c, .0128, .0140), 'ink', .0018); on(ir, 'iris', .0022); on(ell(c[0], c[1] + .0080, .0125, .0066), 'iris2', .0025, eye.intersection(ir)); on(ell(c[0], c[1] - .0085, .0078, .0036), 'iris3', .0025, eye.intersection(ir)); on(ell(*c, .0046, .0060), 'ink', .0029)
        on(ell(c[0] - .0045 * s, c[1] + .0045, .0030, .0032), 'white', .0034); on(ell(c[0] + .0046 * s, c[1] - .0055, .0013, .0014), 'white', .0034)
        lash = smooth(up, 6, False); top = [(x + .0006, z + .0012 + .0040 * min(1, .35 + i / len(lash))) for i, (x, z) in enumerate(lash)]; pat(X(lash + [(.0755, .1225)] + top[::-1][1:]), 'ink', .0036); pat(X([(.0650, .1160), (.0600, .1146), (.0500, .1133), (.0500, .1121), (.0610, .1132), (.0690, .1165)]), 'ink', .0030)
        line(XL([(.022, .1330), (.038, .1385), (.055, .1385), (.068, .1330)]), 'skinsh', .0014, .0009)                                                   # lid
        for a, b, d in ((.0770, .1240, .0090), (.0775, .1190, .0095), (.0760, .1140, .0085)): line(XL([(a, b), (a + d * .5, b + (b - .119) * .35), (a + d, b + (b - .119) * 1.0)]), 'skinsh', .0012, .0011)   # laugh lines at the eyes
        line(XL([(.026, .1010), (.040, .0975), (.055, .0990)]), 'skinsh', .0012, .0010); line(XL([(.0255, .0820), (.0350, .0700), (.0400, .0540), (.0385, .0430)]), 'skinsh', .0012, .0014)
        pat(X(smooth([(.0160, .1520), (.0190, .1595), (.0400, .1665), (.0620, .1650), (.0800, .1520), (.0620, .1575), (.0400, .1580), (.0210, .1505)], 5)), 'brow', .0040)
        ear = V((.102 * s, .008, .108)); ball(ear, (.012, .022, .034), 'skin', M); ball(ear + V((.006 * s, -.012, -.046)), (.0085,) * 3, 'shell', M, .0018); tube([ear + V((.006 * s, -.012 + math.cos(a) * .0, -.034 - .004)), ear + V((.006 * s, -.012, -.040))], .003, 'gold', M, False, 6, .001)
        for k, (x, z, q) in enumerate(((.0905, .098, .0060), (.0845, .0885, .0055), (.0930, .0850, .0050), (.0870, .0765, .0045), (.0785, .0800, .0040))): pat(X(smooth([(x - q * .8, z + q * .4), (x, z + q * .75), (x + q * .8, z + q * .4), (x + q * .5, z - q * .5), (x, z - q), (x - q * .5, z - q * .5)], 4)), 'scale', .0014)       # a few scales left on her cheeks
        pat(X(smooth([(.0080, .0755), (.0125, .0745), (.0155, .0775), (.0120, .0785)], 4)), 'skinsh', .0010)
    # a big warm smile
    out = smooth([(-.0385, .0580), (-.0190, .0595), (-.0060, .0612), (0, .0597), (.0060, .0612), (.0190, .0595), (.0400, .0595), (.0250, .0395), (0, .0320), (-.0235, .0385)], 6); pat(out, 'lipc', .0012); inn = smooth([(-.0325, .0555), (-.0140, .0545), (0, .0538), (.0140, .0546), (.0340, .0568), (.0210, .0440), (0, .0385), (-.0195, .0430)], 6); pat(inn, 'lipd', .0022)
    pat(smooth([(-.0295, .0548), (0, .0533), (.0310, .0560), (.0200, .0475), (0, .0442), (-.0190, .0467)], 6), 'white', .0030); line([(-.0420, .0605), (-.0190, .0545), (0, .0533), (.0190, .0547), (.0435, .0620)], 'ink', .0038, .0008); line([(-.012, .0275), (0, .0262), (.012, .0275)], 'skinsh', .0010, .0008)
    for z, w in ((.1760, .030), (.1880, .024)): line([(-w, z), (-w * .3, z + .002), (w * .4, z + .001), (w, z)], 'skinsh', .0010, .0010)
    # hair: pulled back from the brow into a big knot, the rest falls long
    H = Surf([(.03, 0, .040, .086, .02, .088), (.09, 0, .022, .099, .05, .102), (.15, 0, .004, .104, .098, .118), (.20, 0, .002, .105, .1035, .121), (.245, 0, .003, .0945, .0935, .109), (.280, 0, .006, .068, .068, .078), (.302, 0, .008, .032, .032, .038), (.308, 0, .008, .006, .006, .008)], .11, M, 2.1)
    line_ = lambda s: .214 - .009 * math.exp(-(s / .016) ** 2) if abs(s) < .06 else .214 - (.214 - .142) * (min(1, (abs(s) - .06) / .070)) ** 1.5 if abs(s) < .130 else .142 - (.142 - .035) * min(1, (abs(s) - .130) / .03); Z = .11 * math.pi
    sheet(lambda u, v: M @ H.loc(-Z + 2 * Z * u, line_(-Z + 2 * Z * u) + (.306 - line_(-Z + 2 * Z * u)) * v, .0035), 'hair', 90, 26, None, 0); tube([H.loc(-.150 + .300 * i / 70, line_(-.150 + .300 * i / 70), .0025) for i in range(71)], .0062, 'hair', M, False, 8, .0022)
    K0 = V((0, .046, .300))
    for k in range(32):                                                                                                                             # each lock runs up from the edge into the knot
        s = -Z + 2 * Z * (k + .5) / 32; z0 = line_(s) + .003; P = []
        for q in (0, .33, .66, 1): z = z0 + (.288 - z0) * q; P.append(H.loc(s * (1 - .10 * q), z, (.000, .006, .009, .008)[int(round(q * 3))]))
        P.append(K0 + V((math.sin(s / .11) * .030, -math.cos(s / .11) * .026, .004))); loc_(P, .0100, M, False, root=True)
    for k in range(9):                                                                                                                               # the knot
        a = k / 9 * T; b = a + 2.3; loc_([K0 + V((math.cos(a) * .040, math.sin(a) * .038, -.006)), K0 + V((math.cos(a + .6) * .062, math.sin(a + .6) * .058, .024)), K0 + V((math.cos(a + 1.35) * .048, math.sin(a + 1.35) * .046, .062)), K0 + V((math.cos(b) * .012, math.sin(b) * .012, .070))], .0150, M, False)
    ball(K0 + V((0, 0, .030)), (.046, .044, .038), 'hair', M); tube([K0 + V((math.cos(a) * .050, math.sin(a) * .048, .002)) for a in [i / 24 * T for i in range(24)]], .0085, 'sash', M, True, 8, .002)
    for i, (x, y, z, r) in enumerate(((.052, .018, .078, .016), (-.058, .010, .052, .013))): p = K0 + V((x, y, z)); 
    # a comb made from a scallop shell
    b = K0 + V((.040, -.040, .034)); ax = V((.62, -.70, .34)).normalized(); si = V((0, 0, 1)).cross(ax).normalized(); up_ = ax.cross(si); O = [b - up_ * .012 + ax * .004]
    n = 9; E_ = []
    for k in range(n): a = math.radians(-66 + 132 * k / (n - 1)); L = .050 + .004 * math.cos(a); d = up_ * math.cos(a) + si * math.sin(a); tube([O[0] + ax * .008, O[0] + d * L * .55 + ax * .016, O[0] + d * L + ax * .009], [.0032, .0066, .0088], 'shell', M, False, 8, .0018); ball(O[0] + d * L + ax * .009, (.0088,) * 3, 'shell', M, .0018, 12, 8)
    ball(O[0] + ax * .012, (.010,) * 3, 'gold', M, .0018, 14, 10)
    # long locks behind, and some over her shoulders
    for k in range(15):
        a = math.radians(-100 + 200 * k / 14); s_, c_ = math.sin(a), math.cos(a); o = V((s_ * .100, .010 + c_ * .104, .13 - .03 * abs(s_))); L = .60 + .09 * math.sin(k * 2.1) - .10 * abs(s_); w = .02 * math.sin(k * 1.7)
        loc_([o, o + V((s_ * .030, .030 * c_ + .012, -.10)), o + V((s_ * .062 + w, .052 * c_ + .030, -.25)), o + V((s_ * .080 - w, .055 * c_ + .032, -L * .72)), o + V((s_ * .072 + w, .040 * c_ + .032, -L))], .0145, M, True, (.42 if k % 4 == 1 else .56 if k % 5 == 0 else None))
    for s in (1, -1):
        for k in range(3):
            o = V((s * (.100 + .004 * k), -.018 + .016 * k, .128 - .008 * k)); L = (.33, .41, .37)[k] + (.03 if s > 0 else 0); x = s * (.030 + .020 * k)
            loc_([o, o + V((s * .020, -.010, -.09)), o + V((s * .018 + x * .4, -.052, -.21)), o + V((-s * .004 + x, -.082 + .006 * k, -.33)), o + V((-s * .012 + x, -.080 + .008 * k, -L))], .0132, M, True, (.40, None, .52, None)[k])
        if s > 0: p = V((.112, -.112, -.150)); [ball(p + V((0, -.004, -.010 * q)), (.010 - .003 * q, .008 - .002 * q, .010), 'shell', M, .0016, 12, 8) for q in (0, 1)]
# ================================================================ the body
TOR = [(.78, 0, .004, .120, .100, .110), (.84, 0, .004, .138, .106, .116), (.92, 0, .002, .144, .110, .118), (1.00, 0, -.002, .142, .110, .114), (1.08, 0, -.004, .138, .106, .106), (1.18, 0, -.008, .146, .112, .104), (1.28, 0, -.008, .158, .116, .108), (1.36, 0, -.004, .160, .108, .108), (1.42, 0, .004, .142, .088, .098), (1.46, 0, .008, .098, .068, .076), (1.49, 0, .010, .062, .054, .058), (1.53, 0, .010, .048, .046, .048), (1.60, 0, .008, .046, .046, .048)]
def body(M):
    t = Surf(TOR, .15, M, 2.2); S = t.loc; t.mesh('shirt', 48, 56, .94, 1.445, e=.004); t.mesh('trous', 48, 14, .80, 1.00, e=.006); t.mesh('skin', 40, 16, 1.36, 1.60, e=.0015, ink=0); Z = .15 * math.pi
    patch(S, smooth([(0, 1.300), (.045, 1.400), (.070, 1.462), (.030, 1.470), (-.030, 1.470), (-.070, 1.462), (-.045, 1.400)], 5), 'skin', .0055, .001, 0, .008, M, 0); trim(S, [(-.072, 1.462), (-.046, 1.400), (0, 1.298), (.046, 1.400), (.072, 1.462)], 'sash', .0048, .007, M, False)
    # necklace: a cord with five small stones, one from every realm
    Ne = lambda a: S(.112 * math.sin(a), 1.452 - .118 * math.cos(a) ** 2 * (1 if math.cos(a) > 0 else 0), .014); tube([Ne(-.86 + 1.72 * i / 40) for i in range(41)], .0030, 'bag', M, False, 6, .0012)
    for k, m in enumerate(('r_earth', 'r_fire', 'r_water', 'r_wind', 'r_space')): p = Ne(-.62 + .31 * k) + V((0, -.006, -.012)); ball(p, (.0135, .0095, .0160), m, M, .0022); tube([p + V((0, 0, .017)), p + V((0, 0, .012))], .0075, 'gold', M, False, 8, .0012)
    # wide sash
    for z, m, r in ((1.045, 'sash', .020), (1.015, 'sash', .021), (.983, 'sash', .020)): trim(S, [(-Z + 2 * Z * i / 60, z + .008 * math.sin(i / 60 * T)) for i in range(61)], m, r, .010, M, False)
    for x, L, w in ((-.075, .26, .032), (-.045, .20, .028)): Q = [S(x, .985, .034), S(x - .012, .90, .046), S(x - .02, .985 - L, .05)]; sheet(lambda u, v, Q=Q, w=w: V(J.cr([tuple(q) for q in Q], v * 2)) + V(((.5 - u) * 2 * w * (.55 + .6 * v), -.004 * math.sin(u * 9), 0)), 'sash', 8, 12, M)
    ball(S(-.060, 1.000, .034), (.024, .018, .022), 'sash', M)
    # the long travelling coat: open in front, high collar, wide hem
    Kt = Surf([(.30, 0, .030, .300, .235, .275), (.42, 0, .026, .276, .214, .250), (.60, 0, .018, .236, .182, .212), (.80, 0, .010, .196, .152, .172), (.96, 0, .004, .170, .134, .142), (1.08, 0, .000, .160, .128, .130), (1.20, 0, -.002, .168, .134, .128), (1.30, 0, -.002, .180, .136, .130), (1.38, 0, .002, .180, .122, .126), (1.43, 0, .006, .156, .098, .112), (1.465, 0, .010, .112, .080, .090), (1.48, 0, .012, .090, .074, .078)], 1 / math.pi, M, 2.15)
    op = lambda z: .150 + .16 * max(0, (.95 - z) / .65) ** 1.1 - .035 * max(0, 1 - abs(z - 1.0) / .12) + .02 * max(0, (z - 1.30) / .18)          # half the opening, as a part of the way round (1 = back)
    fo = lambda u, z: .016 * max(0, (.95 - z) / .65) * math.sin(u * T * 7.5 + 1.2)
    def cloth(u, v, e=0, z0=.30): z = z0 + (1.48 - z0) * v; a = op(z); s = a + (2 - 2 * a) * u; return Kt.loc(s if s <= 1 else s - 2, z, e + fo(u, z))
    sheet(lambda u, v: cloth(u, v), 'coat', 110, 60, M, .0036); sheet(lambda u, v: cloth(1 - u, v, -.007), 'lining', 110, 60, M, 0)
    for u in (0, 1): tube([cloth(u, v / 60) for v in range(61)], .0062, 'sash', M, False, 8, .0018)
    tube([cloth(u / 120, 0) for u in range(121)], .0070, 'sash', M, False, 8, .0018)
    tube([cloth(u / 120, .070, .003) for u in range(121)], .0030, 'gold', M, False, 6, .0012)
    # waves sewn round the hem
    for i in range(13): u0 = .035 + .0755 * i; tube([cloth(u0 + .034 * (1 - k / 14) * math.cos(k / 14 * 7.2) + 0, .125 + .030 * (1 - k / 14) * math.sin(k / 14 * 7.2), .004) for k in range(15)] , [.0042 * (1 - .45 * k / 14) for k in range(15)], 'scale', M, False, 6, .0014)
    # a patch from every realm
    for u, v, m, r in ((.095, .30, 'r_fire', .036), (.905, .36, 'r_earth', .038), (.13, .50, 'r_wind', .030), (.42, .40, 'r_water', .050), (.60, .30, 'r_space', .050), (.52, .62, 'r_earth', .040)):
        L = 2 * (1 - op(.30 + 1.18 * v)) * .9; w = r / L * 1.6; h = r / 1.18; sg = [(u - w, v - h), (u + w * .9, v - h * .9), (u + w, v + h), (u - w * .92, v + h * .93)]; patch(lambda a, b, e: cloth(a, b, e), [(p[0], p[1]) for p in sg], m, .002, .004, 0, .010, M, .002, .008) if 0 else sheet(lambda a, b, sg=sg: cloth(sg[0][0] + (sg[1][0] - sg[0][0]) * a + (sg[3][0] - sg[0][0]) * b, sg[0][1] + (sg[3][1] - sg[0][1]) * b, .005), m, 8, 8, M, .0022)
        for k in range(12): q = k / 12 * 4; i = int(q); f = q - i; A, B = sg[i], sg[(i + 1) % 4]; p = (A[0] + (B[0] - A[0]) * f, A[1] + (B[1] - A[1]) * f); c = (u, v); tube([cloth(p[0] + (c[0] - p[0]) * z, p[1] + (c[1] - p[1]) * z, .007) for z in (-.14, .20)], .0024, 'shirt', M, False, 5, .0008)
    # collar
    A = [.62 + (T - 1.24) * k / 40 for k in range(41)]; Co = lambda a, h: V((math.sin(a) * (.088 + .034 * h), .012 - math.cos(a) * (.074 + .034 * h), 1.470 + h * (.055 - .020 * math.cos(a)))); sheet(lambda u, v: Co(A[0] + (A[-1] - A[0]) * u, v), 'coat', 40, 5, M); sheet(lambda u, v: (lambda a_: Co(a_, v) - V((math.sin(a_), -math.cos(a_), 0)) * .006)(A[-1] - (A[-1] - A[0]) * u), 'lining', 40, 5, M, 0); tube([Co(a, 1) for a in A], .0058, 'sash', M, False, 8, .0016)
    # bag strap and bag
    tube([S(.225, 1.432, .040), S(.165, 1.418, .046), S(.125, 1.365, .040), S(.070, 1.285, .026), S(0, 1.185, .020), S(-.080, 1.080, .024), S(-.150, .990, .036)], .0088, 'bag', M, False, 8)
def legs(M):
    for s in (1, -1):
        J.bone_('leg_' + ('p' if s > 0 else 'n')); X = TR((.080 * s, 0, 0)); Le = Surf([(.300, .018 * s, .004, .084, .086, .090), (.36, .016 * s, .004, .092, .094, .098), (.50, .010 * s, 0, .094, .096, .100), (.70, .002 * s, 0, .088, .092, .098), (.92, -.004 * s, 0, .070, .082, .088)], .09, M @ X, 2.2); Le.mesh('trous', 34, 28); W = .09 * math.pi; trim(Le.loc, [(-W + 2 * W * i / 36, .306) for i in range(37)], 'gold', .0055, .002, M @ X, False, .0016); folds(Le, [[(-.045, .40), (-.030, .50), (-.036, .62)], [(.040, .36), (.030, .43), (.034, .52)]], M @ X)
        Sh = Surf([(.060, .020 * s, .010, .030, .034, .036), (.10, .020 * s, .010, .029, .031, .034), (.18, .019 * s, .010, .036, .036, .044), (.26, .018 * s, .008, .044, .042, .052), (.32, .018 * s, .006, .046, .044, .050)], .035, M @ X, 2.1); Sh.mesh('skin', 26, 20)
        for r, z in enumerate((.098, .114, .130, .146, .162)):
            for k in range(7 - r): a = (k - (6 - r) / 2) * .021 + s * .030; q = .0110; patch(Sh.loc, smooth([(a - q * .8, z + q * .4), (a, z + q * .8), (a + q * .8, z + q * .4), (a + q * .5, z - q * .5), (a, z - q), (a - q * .5, z - q * .5)], 3), 'scale', .0012, .0015, .003, .006, M @ X, .0014)
        tube([Sh.loc(-.110 + .220 * i / 24, .082, .006) for i in range(25)], .0052, 'gold', M @ X, True, 8, .0014)
        J.bone_('foot_' + ('p' if s > 0 else 'n'))
        F = M @ X @ TR((.020 * s, 0, 0)) @ R(0, 0, 9 * s); ball((0, -.030, .046), (.040, .078, .030), 'skin', F); ball((0, .024, .044), (.034, .038, .036), 'skin', F)
        for k in range(5): ball(((-s) * (.029 - .0145 * k), -.104 + .0055 * k * k * .55, .036), (.0125 - .0012 * k, .020 - .0014 * k, .0125 - .001 * k), 'skin', F, .002, 14, 10)
        n = 40; O = [V((math.cos(a) * (.046 + .008 * max(0, -math.sin(a))), -.032 + math.sin(a) * .106, 0)) for a in [k / n * T for k in range(n)]]; bm = bmesh.new(); A = [bm.verts.new(p + V((0, 0, .022))) for p in O]; B = [bm.verts.new(p) for p in O]; bm.faces.new(A); bm.faces.new(B[::-1]); [bm.faces.new((B[i], B[(i + 1) % n], A[(i + 1) % n], A[i])) for i in range(n)]; bmesh.ops.recalc_face_normals(bm, faces=bm.faces); obj(bm, 'bag', F, None, False)
        for y0, y1 in ((-.070, -.046), (-.020, -.040)): tube([V((math.cos(a) * .046, y0 + (y1 - y0) * (a / math.pi), .026 + math.sin(a) * .054)) for a in [math.pi * k / 14 for k in range(15)]], .0072, 'bag', F, False, 8)
UP = [(-.30, 0, 0, .066, .066, .066), (-.24, 0, 0, .076, .076, .076), (-.15, 0, 0, .072, .074, .072), (-.06, 0, 0, .068, .072, .070), (.0, 0, 0, .062, .064, .064), (.035, 0, 0, .044, .046, .046), (.056, 0, 0, .012, .012, .012)]
FO = [(-.255, 0, 0, .025, .022, .022), (-.20, 0, 0, .029, .026, .026), (-.12, 0, 0, .036, .034, .034), (-.05, 0, 0, .040, .040, .040), (.0, 0, 0, .040, .040, .042), (.03, 0, 0, .028, .028, .030)]
def arm(Mu, Mf, Mh, s, curl):
    sd = 'p' if s > 0 else 'n'; J.bone_('upper_' + sd); u = Surf(UP, .066, Mu); u.mesh('coat', 28, 26); W = .066 * math.pi
    for z, m, r in ((-.292, 'sash', .0085), (-.250, 'gold', .0030)): trim(u.loc, [(-W + 2 * W * i / 30, z) for i in range(31)], m, r, .003, Mu, False, .0018)
    J.bone_('fore_' + sd); f = Surf(FO, .036, Mf); f.mesh('skin', 26, 26); W = .036 * math.pi; g = s * W / 2
    for r, z in enumerate((-.205, -.188, -.171, -.154, -.137, -.120)):
        for k in range(6 - r): a = g + (k - (5 - r) / 2) * .0185; q = .0105; patch(f.loc, smooth([(a - q * .8, z - q * .4), (a, z - q * .8), (a + q * .8, z - q * .4), (a + q * .5, z + q * .5), (a, z + q), (a - q * .5, z + q * .5)], 3), 'scale', .0010, .0015, .003, .006, Mf, .0014)
    for z, m in ((-.226, 'gold'), (-.238, 'shell')): trim(f.loc, [(-W + 2 * W * i / 26, z) for i in range(27)], m, .0048, .003, Mf, False, .0016)
    quiet(J.hand, Mh, s, curl, remap={'dark': 'skin'})
def jar(M):                                                                                                                                       # sea moss, home made
    rings = [(-.052, .036), (-.046, .046), (.020, .048), (.036, .040), (.044, .036), (.054, .036)]
    g = Surf([(-.046, 0, 0, .040, .040, .040), (-.02, 0, 0, .043, .043, .043), (.016, .0, 0, .043, .043, .043), (.022, 0, 0, .040, .040, .040)], .043, M); g.mesh('moss', 28, 10)
    for k in range(11): a = k * 2.4; r0 = .043; P = [V((math.cos(a + q * .34) * (r0 + .001), math.sin(a + q * .34) * (r0 + .001), -.036 + .010 * q + .006 * math.sin(k + q * 2))) for q in range(5)]; tube(P, [.0034, .0050, .0044, .0050, .0026], 'moss2' if k % 2 else 'r_earth', M, False, 7, .0010)
    G = Surf([(z, 0, 0, r, r, r) for z, r in rings], .046, M); o = G.mesh('jar', 30, 14, ink=.0026); m = o.data.materials[0]; N, L = m.node_tree.nodes, m.node_tree.links
    if J.GAME is None and not any(n.type == 'BSDF_TRANSPARENT' for n in N): e = [n for n in N if n.type == 'EMISSION'][0]; ot = [n for n in N if n.type == 'OUTPUT_MATERIAL'][0]; t = N.new('ShaderNodeBsdfTransparent'); x = N.new('ShaderNodeMixShader'); x.inputs[0].default_value = .16; L.new(t.outputs[0], x.inputs[1]); L.new(e.outputs[0], x.inputs[2]); L.new(x.outputs[0], ot.inputs[0])
    disc((0, 0, .058), (0, 0, 1), .041, .010, 'sash', M); tube([V((math.cos(a) * .039, math.sin(a) * .039, .043)) for a in [i / 26 * T for i in range(26)]], .0034, 'bag', M, True, 6, .0012)
    patch(lambda a, b, e: G.loc(a, b, e), [(-.030, -.030), (.030, -.030), (.030, .010), (-.030, .010)], 'shirt', .001, .0015, .002, .006, M, .0014); [tube([G.loc(-.020 + .010 * i, z + .004 * math.sin(i * 1.7), .004) for i in range(5)], .0022, 'tip', M, False, 6, 0) for z in (-.004, -.016)]
def stick(p, q):
    d = (q - p); P = [p, p + d * .25 + V((.010, 0, 0)), p + d * .5 + V((-.008, .004, 0)), p + d * .75 + V((.008, 0, 0)), q, q + V((.030, -.010, .050)), q + V((.080, -.016, .062)), q + V((.108, -.018, .030)), q + V((.086, -.018, .004))]; Q = smooth([tuple(x) for x in P], 8, False); n = len(Q); tube(Q, [.0165 if i < n * .6 else .0165 * (1 - .55 * (i / n - .6) / .4) for i in range(n)], 'wood', None, False, 10)
    for h in (.30, .62): c = p + d * h; ball(c + V((.012, -.008, 0)), (.012, .012, .016), 'wood', None)
    e = V(Q[-1]) + V((-.004, 0, -.006)); tube([e + V((0, 0, .008)), e + V((0, 0, -.040))], .0022, 'shirt', None, False, 5, .0010)
    for i in range(7): r = .022 * .78 ** i; a = i * .9; ball(e + V((.004 * math.cos(a), -.002, -.056 - .0105 * i)), (r, r, .0085), 'shell', None, .0018, 16, 8)
    tube([p + d * .905 + V((math.cos(a) * .019, math.sin(a) * .019, .004 * math.sin(2 * a))) for a in [i / 20 * T for i in range(20)]], .0052, 'sash', None, True, 6, .0014)
def build(pose):
    root = Matrix.Scale(.84, 4); J.bone_('body'); t = root @ TR((0, 0, .95)) @ R(8 if pose != 'plain' else 5, 0, 0) @ TR((0, 0, -.95)); body(t); legs(root); J.bone_('head'); hd = R(2, -5, 9) if pose != 'plain' else R(0); head(t @ TR((0, -.018, 1.515)) @ R(-6) @ hd @ Matrix.Scale(1.16, 4))
    al = (R(18, -14), R(-88, 0, -26), R(-4, 0, -10), .72); ar = (R(12, 22), R(-60, 0, 10), R(4, 0), 1.18)
    for s, (S, E_, H, c) in ((1, al), (-1, ar)):
        Mu = t @ TR((.170 * s, .004, 1.365)) @ S; Mf = Mu @ TR((0, 0, -.262)) @ E_; Mh = Mf @ TR((0, 0, -.252)) @ H; arm(Mu, Mf, Mh, s, c); MARK[s] = (Mu.translation.copy(), Mf.translation.copy(), Mh.translation.copy()); J.bone_('hand_' + ('p' if s > 0 else 'n')); g = Mh @ V((-.030 * s, 0, -.085))
        if s < 0: q = g + V((.0, 0, .30)); stick(V((g.x - .015, g.y - .02, .0)), q)
        else: jar(TR(g + V((-.012, -.018, .040))) @ Matrix.Scale(1.12, 4))
    J.bone_('body'); B = t @ TR((-.215, .010, .900)) @ R(0, 6, -78); b = Surf([(-.085, 0, 0, .070, .034, .034), (-.07, 0, 0, .084, .042, .042), (.03, 0, 0, .086, .044, .044), (.06, 0, 0, .076, .036, .036)], .06, B, 3); b.mesh('bag', 28, 14); patch(b.loc, smooth([(-.085, .058), (.085, .058), (.080, -.005), (.040, -.040), (-.040, -.040), (-.080, -.005)], 4), 'bag', .006, .006, .006, .010, B); ball(b.loc(0, -.025, .014), (.010, .008, .010), 'gold', B, .0018)
def rig(fine):                                                          # on the forest folk's bones, so every clip of theirs fits her
    import rig_common as K, rig_folk
    J.GAME = fine; J.MATS.clear(); J.PARTS.clear(); build('pose'); k = .84; B = [('root', (0, 0, 0), (0, 0, .15), None), ('body', (0, 0, .78 * k), (0, 0, 1.38 * k), 'root'), ('head', (0, -.10, 1.49 * k), (0, -.12, 1.80 * k), 'body'), ('nose', (0, -.20, 1.58 * k), (0, -.26, 1.57 * k), 'head'), ('hat', (0, -.09, 1.86 * k), (0, -.07, 2.0 * k), 'head')]
    for s, sd in ((1, 'p'), (-1, 'n')): a, b, c = MARK[s]; B += [('upper_' + sd, tuple(a), tuple(b), 'body'), ('fore_' + sd, tuple(b), tuple(c), 'upper_' + sd), ('hand_' + sd, tuple(c), tuple(c + (c - b).normalized() * .08), 'fore_' + sd), ('leg_' + sd, (.080 * s * k, 0, .80 * k), (.10 * s * k, 0, .09 * k), 'body'), ('foot_' + sd, (.10 * s * k, 0, .09 * k), (.11 * s * k, -.12 * k, .03 * k), 'leg_' + sd)]
    ar = K.make_armature('FolkRig', B); objs = []
    for o, b in J.PARTS:
        o.data.transform(o.matrix_world); o.matrix_world = Matrix(); names = {m.name.split('.')[0] for m in o.data.materials}
        if b == 'head' and names <= {'hair', 'tip', 'gold', 'shell'}:       # her long hair follows the head at the top and the body further down
            H_, Bo = o.vertex_groups.new(name='head'), o.vertex_groups.new(name='body')
            for v in o.data.vertices:
                w = max(0, min(1, (v.co.z - 1.10) / .20)); H_.add([v.index], w, 'REPLACE') if w > 0 else None; Bo.add([v.index], 1 - w, 'REPLACE') if w < 1 else None
        else: K.skin(o, ar, rigid=b)
        objs.append(o)
    me = K.join(objs, 'FolkGranny'); K.bind(me, ar); return ar, me
VIEWS = {'front': ('pose', (0, -6, .95), (0, 0, .84), 1.84), 'hero': ('pose', (1.6, -5.6, 1.00), (-.02, 0, .84), 1.84), 'back': ('pose', (-.6, 6, 1.02), (0, 0, .84), 1.84), 'side': ('pose', (-6, -.5, 1.0), (0, 0, .84), 1.84), 'face': ('pose', (.75, -3.4, 1.54), (.02, -.10, 1.46), .62), 'jar': ('pose', (.7, -3.2, 1.3), (.14, -.2, 1.0), .5)}
if __name__ == '__main__':
    a = sys.argv[1:]; J.build = build; J.VIEWS = VIEWS; J.shoot(a[0], a[1], *[int(x) for x in a[2:]])
