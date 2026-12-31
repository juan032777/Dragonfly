# Flex, Design K (P's three picks, Dec 31, 2026, 5:52 am: athletic teen with real muscle / the dark metal armour, sharp instead of round / keep the anime face, stronger jaw). Nothing on his back.
# IDEA, waiting for P's yes. Same skeleton and clips as Design E. Usage: python3 rig_flex_k.py <folder>
import sys, os, json, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
import rig_flex_i as I
from rig_flex_i import HH, P, D, E, G, F, V, grid, gloves, boots
from rig_common import *
KEEP = {'gbase', 'gcell', 'gring', 'gbarrel', 'gedge', 'gjet'}
class All(set):
    def __contains__(s, n): return n not in KEEP
qp = lambda t, p: math.copysign(abs(t) ** p, t)
TS = ((.90, .128, .100, .108), (.96, .168, .116, .134), (1.02, .172, .116, .130), (1.10, .164, .112, .118), (1.17, .166, .114, .116), (1.26, .186, .128, .130), (1.36, .216, .146, .146), (1.44, .234, .150, .150), (1.51, .226, .130, .140), (1.565, .168, .100, .116), (1.61, .086, .078, .086))      # height, half width, front, back
def tor(a, z, e=0.0):
    z = max(TS[0][0], min(TS[-1][0], z))
    for i, (p, q) in enumerate(zip(TS, TS[1:])):
        if z <= q[0]:
            t = (z - p[0]) / (q[0] - p[0]); o, n = TS[max(0, i - 1)], TS[min(len(TS) - 1, i + 2)]; w, f, b = [.5 * (2 * p[k] + (q[k] - o[k]) * t + (2 * o[k] - 5 * p[k] + 4 * q[k] - n[k]) * t * t + (3 * p[k] - o[k] - 3 * q[k] + n[k]) * t ** 3) for k in (1, 2, 3)]; break
    s, c = math.sin(a), math.cos(a); return V((qp(s, .86) * (w + e), -qp(c, .86) * ((f if c > 0 else b) + e), z))
def around(A, B, fr, prof, a, t, e=0.0):          # a point on a limb: a = angle from the front fr, t = along
    ax = (B - A).normalized(); f = (fr - ax * fr.dot(ax)).normalized(); s = ax.cross(f)
    for (t0, r0), (t1, r1) in zip(prof, prof[1:]):
        if t <= t1 or t1 == prof[-1][0]: k = max(0, min(1, (t - t0) / (t1 - t0))); k = k * k * (3 - 2 * k); r = r0 + (r1 - r0) * k; break
    return A.lerp(B, t) + (f * math.cos(a) + s * math.sin(a)) * (r + e)
def tubeof(name, A, B, fr, prof, m, bone, n=20, k=16): grid(name, lambda u, v: around(A, B, fr, prof, u * math.tau, prof[0][0] + (prof[-1][0] - prof[0][0]) * v), n, k, m, bone, wrap=True)
def rimline(fn, n, m, bone, r=.0050, v=(0, 1), sides=True):
    P_ = [fn(i / n, 0) for i in range(n + 1)] + ([fn(1, j / 8) for j in range(1, 8)] if sides else []) + [fn(1 - i / n, 1) for i in range(n + 1)] + ([fn(0, 1 - j / 8) for j in range(1, 8)] if sides else []); D.cord('rimline', P_, r, m, bone, True)
def body():
    neck()
    cord, T = D.cord, math.tau; R = math.radians
    grid('suit', lambda u, v: tor(u * T, .90 + .70 * v), 40, 36, 'under', 'chest', wrap=True)
    for z in (1.12, 1.165, 1.21): cord('suitline', [tor(R(a), z + .016 * math.cos(R(a)), .001) for a in range(-80, 81, 8)], .0030, 'dblue', 'spine')
    # chest: two plates that meet in a V down to the belt, a purple panel between them
    for s in (-1, 1):
        def cp(u, v, s=s):
            a = R(9 + 82 * u); top = 1.545 - .020 * u; low = 1.215 + .150 * u ** 1.1 + .030 * max(0, u - .8) / .2; return tor(s * a, low + (top - low) * v, .012 + .006 * math.sin(v * math.pi) + .022 * math.exp(-((u - .42) / .34) ** 2) * (max(0, math.sin(min(1, max(0, (v - .40) / .52)) * math.pi)) ** .7))
        grid('chestplate', cp, 18, 22, 'blue', 'chest', thick=-.010); rimline(cp, 18, 'steel', 'chest', .0052)
        cord('chestcut', [cp(.30 + .62 * i / 10, .30 + .22 * (i / 10)) + V((0, -.002, 0)) for i in range(11)], [.0012] + [.0036] * 9 + [.0012], 'violet', 'chest')
    mid = lambda u, v: tor(R(-10 + 20 * u) * (.35 + .65 * v), 1.185 + .345 * v, .016); grid('midplate', mid, 8, 20, 'red', 'chest', thick=-.008)
    Z = 1.418; em = lambda k, e: [tor(math.asin(max(-.9, min(.9, x * k / .19))), Z - .006 + z * k, e) for x, z in ((0, .100), (.062, .072), (.092, .010), (.066, -.062), (0, -.108), (-.066, -.062), (-.092, .010), (-.062, .072))]; D.loft('emblem', [em(1, .012), em(1, .034), em(.88, .040)], 'dblue', 'chest', .002); cord('emblemline', em(1, .035), .0046, 'violet', 'chest', True)
    c = tor(0, Z, .040); D.hoop('corering', c, (0, 1, 0), .034, .0075, 'steel', 'chest', n=26); G.egg('core', c, (.029, .016, .029), 'glow', 'chest')
    for k in range(5): a = math.pi / 2 + k / 5 * T; q = tor(math.cos(a) * .058 / .185, Z + math.sin(a) * .058, .043); D.hoop('socketring', q, (0, 1, 0), .0130, .0040, 'steel', 'chest', n=16); G.egg('socket%d' % k, q, (.0105, .008, .0105), 'gem%d' % k, 'chest', u=12, v=8)
    # high open collar
    def col(u, v): a = R(24 + 312 * u); k = min(1, abs(u - .5) * 2); return V((math.sin(a) * (.122 + .022 * v), .012 - math.cos(a) * (.104 + .020 * v), 1.550 + (.072 - .030 * k ** 3) * v + .006 * math.cos(a)))
    grid('collar', col, 36, 8, 'red', 'chest', thick=.009); cord('collarline', [col(i / 36, 1) for i in range(37)], .0060, 'violet', 'chest', n=8); cord('neckline', [V((math.sin(R(a)) * .090, .012 - math.cos(R(a)) * .084, 1.606)) for a in range(0, 360, 15)], .012, 'under', 'neck', True, n=8)
    # back plate with the same light
    for s in (-1, 1):
        def bp(u, v, s=s): a = R(180 - 5 - 78 * u); low = 1.235 + .130 * u; top = 1.535 - .010 * u; return tor(s * a, low + (top - low) * v, .012 + .008 * math.sin(v * math.pi))
        grid('backplate', bp, 16, 16, 'blue', 'chest', thick=-.010); rimline(bp, 16, 'steel', 'chest', .0050)
    # belt
    bl = lambda u, v: tor(u * T, .985 + .045 * v, .010); grid('belt', bl, 40, 3, 'dblue', 'hips', thick=-.010); [cord('beltline', [bl(i / 40, v) for i in range(40)], .0042, 'steel', 'hips', True) for v in (0, 1)]; bk = tor(0, 1.007, .016); D.loft('buckle', [[bk + V((x, y, z)) for x, z in ((0, .036), (.038, .012), (.030, -.022), (0, -.040), (-.030, -.022), (-.038, .012))] for y in (.006, -.012)], 'steel', 'hips', .004); G.egg('buckleglow', bk + V((0, -.014, 0)), (.012, .007, .016), 'orange', 'hips')
    for a, w in ((62, .034), (118, .040), (-62, .034), (-118, .040)): p = tor(R(a), .985, .026); n_ = V((p.x, p.y, 0)).normalized(); t_ = V((-n_.y, n_.x, 0)); D.loft('pouch', [[p + t_ * x * w * k + V((0, 0, z * .036 * k)) + n_ * y for x, z in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for y, k in ((-.016, 1), (.012, 1), (.020, .84))], 'under', 'hips', .005); cord('pouchline', [p + t_ * x * w + V((0, 0, .010)) + n_ * .015 for x in (-1, 1)], .0035, 'steel', 'hips')
    for sd, s in (('p', 1), ('n', -1)):
        out = V((s, -.18, 0)).normalized(); fr = V((.14 * s, -1, 0)).normalized()
        S0, E0, W0 = V((.27 * s, 0, 1.48)), V((.34 * s, .02, 1.22)), V((.37 * s, -.06, .97)); Hp, Kn, Fo = V((.10 * s, 0, .98)), V((.15 * s, -.01, .55)), V((.19 * s, .01, .12))
        UA = ((-.14, .060), (.08, .090), (.28, .084), (.52, .080), (.80, .062), (1.0, .056)); FA = ((-.02, .056), (.24, .071), (.55, .058), (1.0, .042)); TH = ((-.10, .084), (.06, .116), (.32, .120), (.70, .098), (1.0, .076)); SH = ((-.03, .074), (.10, .076), (.32, .090), (.62, .072), (1.0, .052))
        tubeof('arm', S0, E0, out, UA, 'under', 'upper_' + sd); tubeof('farm', E0, W0, out, FA, 'under', 'fore_' + sd); tubeof('leg', Hp, Kn, fr, TH, 'under', 'thigh_' + sd, 24, 18); tubeof('calf_', Kn, Fo, fr, SH, 'under', 'shin_' + sd, 24, 18); G.egg('elbow', E0, (.057,) * 3, 'under', 'upper_' + sd); G.egg('knee_', Kn, (.076,) * 3, 'under', 'thigh_' + sd)
        # shoulder: two sharp plates that hug the arm, long point down
        for m, r, L, W, dz, li in (('dblue', .100, .235, 84, -.052, 'steel'), ('blue', .108, .200, 92, -.018, 'steel'), ('red', .117, .150, 100, .020, 'violet')):
            def sp(u, v, r=r, L=L, W=W, dz=dz):
                k = abs(2 * u - 1); a = R(W * (2 * u - 1)) * (1 - .45 * v ** 2.2); ln = L * (1 - .55 * k ** 1.4); up = 1 - (1 - v) ** 2; base = S0 + V((-.046 * s, 0, .020 + dz)); d = out * math.cos(a) + V((0, -1, 0)) * math.sin(a); rr = r * (math.sin(min(1, v * 1.9) * math.pi / 2) ** .8) + .010 * v; return base + d * rr + V((.060 * s * v, 0, .050 * math.cos(min(1, v * 1.9) * math.pi / 2) - ln * max(0, v - .30) / .70 * .95))
            grid('shoulderplate', sp, 22, 16, m, 'shoulder_' + sd, thick=-.009); cord('shoulderline', [sp(0, j / 10) for j in range(4, 10)] + [sp(i / 22, 1) for i in range(23)] + [sp(1, 1 - j / 10) for j in range(1, 7)], .0052, li, 'shoulder_' + sd)
        if s < 0:
            b0 = lambda x, y: sp(.5 + x * 3.6, .42 - y * 3.0) + out * .004; ln = lambda Q, w: cord('nyxmark', [b0(x, y) for x, y in Q], w, 'mark', 'shoulder_' + sd, n=6)
            ln([(0, .034), (0, .010), (0, -.040)], [.0034, .0030, .0010]); [ln([(.002 * z, y0), (x1 * .6, y1 + .003), (x1, y1), (x1 * .6, y1 - .008), (.002 * z, y0 - .005)], .0015) for z, x1, y0, y1 in ((1, .034, .024, .034), (1, .030, .014, .008), (-1, -.034, .024, .034), (-1, -.030, .014, .008))]
        # forearm guard with a point over the elbow
        def fg(u, v): a = u * T; k = .5 + .5 * math.cos(a); t0 = .20 - .26 * k ** 3; t = t0 + (.88 - t0) * v; return around(E0, W0, out, ((-.10, .080), (.22, .083), (.60, .068), (.90, .058)), a, t, .002)
        grid('gauntlet', fg, 28, 14, 'blue', 'fore_' + sd, wrap=False, thick=-.007); [cord('gauntletline', [fg(i / 28, v) for i in range(28)], .0048, 'steel', 'fore_' + sd, True) for v in (0, 1)]
        gp = lambda u, v: around(E0, W0, out, ((-.10, .080), (.22, .083), (.60, .068), (.90, .058)), R(34 * (2 * u - 1)) * (.25 + .75 * math.sin(math.pi * min(.96, max(.04, v)))), .02 + .74 * v, .012); grid('gauntletplate', gp, 8, 14, 'red', 'fore_' + sd, thick=-.007); cord('gauntletglow', [around(E0, W0, out, FA, 0, t, .030) for t in (.16, .38, .62)], [.0015, .0042, .0015], 'orange', 'fore_' + sd)
        # thigh: a long plate on the outside
        ot = V((s, -.42, 0)).normalized(); tp = lambda u, v: around(Hp, Kn, ot, TH, R(74 * (2 * u - 1)) * (1 - .55 * v ** 2), .16 + (.64 - .16 * abs(2 * u - 1) ** 1.5) * v + .05 * abs(2 * u - 1), .011); grid('thighplate', tp, 14, 16, 'blue', 'thigh_' + sd, thick=-.008); rimline(tp, 14, 'steel', 'thigh_' + sd, .0046); cord('thighglow', [around(Hp, Kn, ot, TH, 0, t, .021) for t in (.28, .44, .62)], [.0012, .0036, .0012], 'violet', 'thigh_' + sd)
        cord('thighstrap', [around(Hp, Kn, fr, TH, k / 24 * T, .50, .004) for k in range(24)], .0085, 'dblue', 'thigh_' + sd, True, n=8)
        # upper arm: a pointed plate on the outside
        ap = lambda u, v: around(S0, E0, out, UA, R(66 * (2 * u - 1)) * (1 - .30 * v), .50 + (.40 - .13 * abs(2 * u - 1)) * v, .010); grid('armplate', ap, 14, 8, 'dblue', 'upper_' + sd, thick=-.007); rimline(ap, 14, 'steel', 'upper_' + sd, .0040)
        # back of the thigh
        hp = lambda u, v: around(Hp, Kn, -ot, TH, R(52 * (2 * u - 1)) * (1 - .45 * v), .20 + (.52 - .14 * abs(2 * u - 1)) * v, .009); grid('hamplate', hp, 12, 12, 'dblue', 'thigh_' + sd, thick=-.007); rimline(hp, 12, 'steel', 'thigh_' + sd, .0038)
        # sides of the waist: two slanted plates, his belly stays free
        for q0, q1, m in ((.0, .46, 'blue'), (.52, .98, 'dblue')):
            wp = lambda u, v, q0=q0, q1=q1: (lambda t: tor(s * R(38 + 74 * u - 10 * t), 1.300 - .245 * t - .052 * (1 - u) + .030 * u, .012))(q0 + (q1 - q0) * v); grid('waistplate', wp, 12, 6, m, 'spine', thick=-.007); rimline(wp, 12, 'steel', 'spine', .0040)
        # greave: knee point, shin, calf
        def gr(u, v): a = R(118 * (2 * u - 1)); k = 1 - abs(2 * u - 1); t0 = .16 - .24 * max(0, k - .45) / .55; t = t0 + (.90 - t0) * v; return around(Kn, Fo, fr, SH, a, t, .013 + .016 * max(0, k - .72) / .28 * (1 - .5 * v))
        grid('greave', gr, 30, 18, 'blue', 'shin_' + sd, thick=-.008); rimline(gr, 30, 'steel', 'shin_' + sd, .0048)
        sp2 = lambda u, v: around(Kn, Fo, fr, SH, R(30 * (2 * u - 1)) * max(.06, math.sin(math.pi * min(.97, .12 + .86 * v)) ** .7), -.13 + .66 * v, .031 - .006 * v); grid('shinred', sp2, 8, 16, 'red', 'shin_' + sd, thick=-.008); rimline(sp2, 8, 'steel', 'shin_' + sd, .0040); cord('shinglow', [around(Kn, Fo, fr, SH, 0, t, .036) for t in (.16, .30, .46)], [.0012, .0044, .0012], 'orange', 'shin_' + sd)
    gloves(); n0 = len(G.PARTS); boots()
    for o, b in G.PARTS[n0:]:
        s = 1 if b.endswith('_p') else -1; c = V((.19 * s, .015, 0)); k = V((.96, .98, .96)) if b.startswith('foot') else V((.90, .90, 1))
        for v in o.data.vertices: v.co = V((c.x + (v.co.x - c.x) * k.x, c.y + (v.co.y - c.y) * k.y, v.co.z * k.z))
    # hands a little smaller, the glove blaster closer to the arm
    for o, b in G.PARTS:
        if o.name.split('.')[0] in KEEP:
            E0, W0 = V((.34, .02, 1.22)), V((.37, -.06, .97)); d = (W0 - E0).normalized()
            for v in o.data.vertices: c = E0 + d * (v.co - E0).dot(d); r = v.co - c; v.co = c + r * .80 + d * ((c - E0).dot(d) * -.04)
        if b.startswith('hand'):
            s = 1 if b.endswith('_p') else -1; W0 = V((.37 * s, -.06, .97))
            for v in o.data.vertices: v.co = W0 + (v.co - W0) * .98
    if CAPE is not None: cape()
    else: emblemback()
CAPE = os.environ.get('CAPE')          # P, 5:44 am: nothing on his back needed. No cape unless asked for: CAPE=0 hangs, CAPE=1 flies
FLOW = float(CAPE or 0)
def emblemback():
    # his light and the five places on the back plate, flat against him
    cord, T = D.cord, math.tau; Z = 1.415; bk = lambda x, z, e: tor(math.pi - math.asin(max(-.9, min(.9, x / .19))), z, e); O = [(0, .100), (.062, .072), (.092, .010), (.066, -.062), (0, -.108), (-.066, -.062), (-.092, .010), (-.062, .072)]; em = lambda k, e: [bk(x * k, Z - .006 + z * k, e) for x, z in O]
    D.loft('emblemb', [em(1, .010), em(1, .028), em(.88, .034)], 'dblue', 'chest', .002); cord('emblembline', em(1, .029), .0046, 'violet', 'chest', True); c = bk(0, Z, .034); D.hoop('corering2', c, (0, 1, 0), .034, .0075, 'steel', 'chest', n=26); G.egg('core2', c, (.029, .016, .029), 'glow', 'chest')
    for k in range(5): a = math.pi / 2 + k / 5 * T; q = bk(math.cos(a) * .058, Z + math.sin(a) * .058, .036); D.hoop('backring', q, (0, 1, 0), .0130, .0040, 'steel', 'chest', n=16); G.egg('backgem', q, (.0105, .008, .0105), 'gem%d' % k, 'chest', u=12, v=8)
    sp = [tor(math.pi, z, .010) for z in (1.29, 1.24, 1.19, 1.14, 1.09)]
    for i, p in enumerate(sp): D.loft('spine_', [[p + V((x * (1 - .09 * i), y, z)) for x, z in ((0, .022), (.034, .010), (.026, -.018), (0, -.026), (-.026, -.018), (-.034, .010))] for y in (-.004, .010)], 'blue' if i % 2 == 0 else 'red', 'spine', .003)          # 1 = blown back, for riding
def cape():
    # split in two tails, dark purple, thin orange edge: what the player sees from behind
    cord = D.cord; ld = lambda s, u, v: V((s * (.012 + .030 * v ** 1.4 + (.150 + .070 * v ** .8) * u), .140 + .020 * (1 - u) + .135 * v ** 1.25 + .020 * math.sin(u * 5 + v * 3.2 + s) * v, 1.552 - .012 * u - (.990 - .115 * u + .055 * math.sin(u * math.pi)) * v))
    for s in (-1, 1):
        f = lambda u, v, s=s: ld(s, u, v) + V((s * .10 * FLOW * u * v, .016 * math.cos(u * 13) * v ** .8 + FLOW * (.62 * v ** 1.1 + .03 * math.sin(v * 7 + u * 2)), FLOW * (.62 * v ** 1.15 + .05 * math.sin(v * 6 + s) * v))); grid('cape', f, 26, 34, 'cape', 'chest', thick=-.006); cord('capeline', [f(0, j / 24) for j in range(3, 25)] + [f(i / 14, 1) for i in range(1, 15)] + [f(1, 1 - j / 24) for j in range(1, 22)], .0045, 'orange', 'chest', n=6)
        c = V((.115 * s, .118, 1.550)); G.egg('capepin', c, (.022, .016, .022), 'steel', 'chest'); G.egg('capepin2', c + V((0, .012, 0)), (.011, .008, .011), 'violet', 'chest')
    yk = lambda u, v: V((-.170 + .340 * u, .150 + .016 * math.sin(u * math.pi) + .018 * v, 1.560 - .050 * v - .010 * abs(2 * u - 1) - .040 * (1 - abs(2 * u - 1)) * v)); grid('capeyoke', yk, 20, 5, 'red', 'chest', thick=-.008); rimline(yk, 20, 'steel', 'chest', .0044)
    c = V((0, .190, 1.500)); D.hoop('corering2', c, (0, 1, 0), .026, .0060, 'steel', 'chest', n=24); G.egg('core2', c, (.022, .012, .022), 'glow', 'chest')
P.NEW['cape'] = '#1a0a33'; _M = HH.M
def M(n):
    if n == 'cape' and n not in D.MM: D.MM[n] = I.mat(n, '#1a0a33', rough=.85, coat=0)
    return _M(n)
def jaw():
    P.HS = ((1.620, .034, .126, .000), (1.630, .066, .146, .026), (1.655, .102, .156, .064), (1.695, .130, .159, .104), (1.745, .146, .157, .144)) + P.HS[5:]
def neck(): D.limb('neckskin2', (0, .022, 1.50), (0, .010, 1.70), .086, .078, 'skin2', 'neck', n=22)
def build():
    jaw()
    HH.M = M; HH.head_ = I.head_; HH.body = body; HH.shrink = lambda n0: I._shrink(n0, (.835, .86, .87)); HH.straps = lambda: None; old = HH.HDROP; HH.HDROP = All(); HH.LIFT = .012
    try: return HH.build()
    finally: HH.HDROP = old
if __name__ == '__main__':
    from kit import reset; from export_table import material_table
    out = sys.argv[-1]; reset(); [bpy.data.actions.remove(a) for a in list(bpy.data.actions)]; arm, mesh = build(); E.flex_e_actions(arm); export_fbx(os.path.join(out, 'FlexK.fbx'), arm, mesh); json.dump({'materials': material_table(mesh)}, open(os.path.join(out, 'FlexK_Materials.json'), 'w'), indent=1); print('EXPORTED', tri_count([mesh]))
