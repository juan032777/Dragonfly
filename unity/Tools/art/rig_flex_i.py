# Flex, Design I (P, Dec 31, 2026, 5:33 am): Design H's dark armour with a half helmet that covers only the top, an anime face from the eyebrows down, friendlier; something on his back. Better boots, legs and gloves.
# IDEA, waiting for P's yes. Same skeleton and clips as Design E. Usage: python3 rig_flex_i.py <folder>
import sys, os, json, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
import rig_flex_h as HH, rig_flex_g as P
from rig_flex_h import D, E, G, F, V, grid
from rig_flex_g import H, prof, on, disc, ribbon
from rig_common import *
from kit import mat
P.HS = ((1.620, .024, .124, .000), (1.630, .054, .143, .024), (1.655, .088, .154, .060), (1.695, .119, .158, .102), (1.745, .141, .157, .144), (1.800, .152, .157, .168), (1.850, .160, .156, .180), (1.905, .161, .157, .184), (1.955, .150, .146, .172), (2.000, .116, .110, .132), (2.028, .055, .048, .060))
P.NEW.update(skin='#d99a6c', skin2='#b8734c', hair='#1b1430', hair2='#33245c', iris='#f06a00', irisd='#5a1a02', irisl='#ffb03a', white='#fbf8ff', pupil='#160a14', lip='#a8563f', blush='#e08a66')
SIDES = True          # the swept plates on the sides of the helmet
HH.LIFT = .034
HH.HDROP |= {'hiptank', 'hiptankglass', 'hiptankring', 'boot', 'bootb', 'bootc', 'sole', 'finger', 'thumb', 'knuckle', 'palm', 'handplate', 'handgem', 'scar'}
_m = HH.M
def M(n):
    if n in D.MM: return D.MM[n]
    if n in ('skin', 'skin2', 'hair', 'hair2', 'lip', 'white', 'iris', 'irisd', 'irisl', 'pupil', 'blush'): D.MM[n] = mat(n, P.NEW[n], rough=.6, coat=0, emit=P.NEW[n], emit_str={'skin': .10, 'skin2': .06, 'white': .30, 'iris': .35, 'irisl': .45, 'irisd': .12}.get(n, .03)); return D.MM[n]
    return _m(n)
HH.M = M
def eye(s):
    cx, cz = .0640 * s, 1.8060
    disc('eyewhite', cx, cz, .0405, .0262, .0020, 'white', 1.06, .12 * s, n=30); ix = cx - .003 * s
    disc('eyeiris', ix, cz + .001, .0226, .0268, .0036, 'irisd', n=26); disc('eyeiris2', ix, cz - .0050, .0188, .0195, .0046, 'iris', n=24); disc('eyeiris3', ix, cz - .0126, .0125, .0088, .0054, 'irisl', n=18); disc('eyepupil', ix, cz + .002, .0088, .0125, .0062, 'pupil', n=18)
    disc('eyelight', ix - .0085, cz + .0135, .0076, .0088, .0076, 'white', n=16); disc('eyelight', ix + .0088, cz - .0135, .0036, .0040, .0076, 'white', n=12)
    L = [(cx + s * x, cz + z) for x, z in ((-.041, -.0010), (-.034, .0130), (-.021, .0232), (-.004, .0290), (.014, .0300), (.031, .0245), (.043, .0135), (.055, .0110))]; ribbon('lash', L, [.003, .0085, .0110, .0125, .0130, .0135, .0130, .0015], .0050, 'pupil', .006)
    ribbon('lidline', [(cx + s * x, cz + z) for x, z in ((-.018, .0350), (.004, .0390), (.026, .0360))], [.0008, .0018, .0008], .0014, 'skin2', .002); ribbon('lidline', [(cx + s * x, cz + z) for x, z in ((-.020, -.0272), (.002, -.0292), (.028, -.0205))], [.0012, .0030, .0020], .0020, 'pupil', .002)
    ribbon('eyebrow', [(cx + s * x, cz + z) for x, z in ((-.043, .0410), (-.022, .0470), (.004, .0555), (.030, .0600), (.054, .0520))], [.0150, .0185, .0170, .0130, .0020], .0040, 'hair', .009)
def head_():
    cord, loft, hoop, egg = D.cord, D.loft, D.hoop, D.egg; T = math.tau; BZ = 1.893
    grid('headskin', lambda u, v: H(u * T, 1.620 + .408 * v), 48, 38, 'skin', 'head', wrap=True); D.limb('neckskin', (0, .02, 1.50), (0, .005, 1.72), .064, .060, 'skin2', 'neck', n=20)
    for s in (-1, 1): eye(s)
    bm = bmesh.new(); Nn = [(1.800, .006, .000), (1.780, .008, .008), (1.762, .012, .017), (1.750, .013, .021), (1.742, .009, .010), (1.738, .004, .001)]; R = []
    for z, w, o in Nn: f = prof(z)[1]; R.append([bm.verts.new(V((x, -(f + y), z))) for x, y in ((-w * 1.4, -.008), (-w * .8, o * .55), (-w * .25, o), (w * .25, o), (w * .8, o * .55), (w * 1.4, -.008))])
    for a, b in zip(R, R[1:]): [bm.faces.new((a[k], a[k + 1], b[k + 1], b[k])) for k in range(5)]
    bmesh.ops.subdivide_edges(bm, edges=bm.edges[:], cuts=1, smooth=1.0, use_grid_fill=True); G.put('nose', bm, 'skin', 'head'); ribbon('noseline', [(-.009, 1.7385), (0, 1.7365), (.009, 1.7385)], [.001, .0028, .001], .0040, 'skin2', .002)
    ribbon('mouth', [(-.030, 1.7015), (-.018, 1.6960), (-.002, 1.6940), (.016, 1.6965), (.031, 1.7035), (.041, 1.7105)], [.0014, .0040, .0046, .0050, .0052, .0014], .0016, 'lip', .001); ribbon('underlip', [(-.012, 1.6800), (0, 1.6785), (.012, 1.6800)], [.001, .0026, .001], .0010, 'skin2', .001)
    for s in (-1, 1):      # ears
        c = V((.158 * s, .022, 1.792)); egg('earskin', c, (.017, .030, .042), 'skin', 'head'); egg('earin', c + V((.010 * s, -.006, .003)), (.010, .017, .026), 'skin2', 'head')
    # hair: sharp anime locks in front of the ears, at the temples and in the neck
    def lock(a0, z0, a1, z1, w, e0, e1, m='hair'):
        def f(u, v): t = v; a = math.radians(a0 + (a1 - a0) * t ** 1.25); z = z0 + (z1 - z0) * t; ww = w * (1 - t) ** .8 * (1 + .5 * math.sin(t * 3)) + .0006; e = e0 + (e1 - e0) * t + .016 * (1 - (2 * u - 1) ** 2) * (1 - t * .6); return H(a + (u - .5) * 2 * ww / .16, z, e)
        grid('hair', f, 6, 10, m, 'head')
    for s in (-1, 1):
        for q in ((58, 1.905, 44, 1.822, .022, .010, .020), (70, 1.900, 63, 1.775, .026, .010, .018), (80, 1.895, 80, 1.735, .024, .012, .022), (103, 1.895, 112, 1.752, .030, .016, .034), (122, 1.895, 134, 1.715, .034, .016, .042), (142, 1.890, 152, 1.690, .036, .016, .046), (163, 1.885, 170, 1.668, .038, .016, .050)): lock(q[0] * s, q[1], q[2] * s, q[3], *q[4:])
        for q in ((94, 1.893, 101, 1.770, .020, .020, .042), (132, 1.890, 146, 1.735, .022, .030, .062), (154, 1.888, 164, 1.700, .022, .032, .066)): lock(q[0] * s, q[1], q[2] * s, q[3], *q[4:], 'hair2')
    lock(180, 1.885, 180, 1.655, .036, .018, .052)
    for q in ((14, 1.905, 27, 1.838, .013, .016, .030), (34, 1.905, 44, 1.846, .013, .014, .026)): lock(q[0], q[1], q[2], q[3], *q[4:])
    # the half helmet: one lean shell over the top. A V over the forehead, a short point in front of each ear, down to the neck behind
    KP = ((0, 1.872), (50, 1.903), (62, 1.880), (74, 1.838), (80, 1.842), (92, 1.884), (106, 1.888), (126, 1.860), (180, 1.834))
    def rim(a):
        d = abs(math.degrees(math.atan2(math.sin(a), math.cos(a))))
        for (a0, z0), (a1, z1) in zip(KP, KP[1:]):
            if d <= a1: k = (d - a0) / (a1 - a0); return z0 + (z1 - z0) * k
        return KP[-1][1]
    lean = lambda a, z, e: H(a, z, e) + V((0, .024 * max(0, (z - 1.90) / .13) * (1 if math.cos(a) > 0 else .3), 0))
    sh = lambda u, v, e=.027: (lambda a: lean(a, rim(a) + (2.0275 - rim(a)) * v, e))(u * T)
    grid('hshell', sh, 96, 16, 'red', 'head', True, thick=-.012); egg('hcap', (0, .016, 2.034), (.094, .088, .020), 'red', 'head'); cord('hrim', [sh(k / 96, 0, .029) for k in range(96)], .0100, 'steel', 'head', True, n=8); cord('hrimglow', [sh((k / 96) % 1, .055, .0275) for k in range(-13, 14)], [.0012 + .0042 * math.sin((k + 13) / 26 * math.pi) for k in range(-13, 14)], 'orange', 'head')
    for s in (-1, 1):
        def br(u, v, s=s): a = math.radians(70) * u; z0 = 1.889 + .046 * u; return lean(s * a, z0 + (.046 * max(0, 1 - u) ** .8 + .012) * v, .030 + .020 * max(0, 1 - u) ** 1.2 * (1 - .75 * v))
        grid('brow', br, 20, 6, 'blue', 'head', True, thick=-.012); cord('browedge', [br(i / 14, 1) for i in range(15)], .0040, 'steel', 'head')
        if not SIDES: continue
        bl = lambda t, h: lean(s * math.radians(46 + 116 * t), 1.948 - .040 * t + .010 * math.sin(t * math.pi), .029 + h - .006 * t); wz = lambda t: .001 + .020 * math.sin(min(1, t * 1.25) * math.pi * .5) * max(0, 1 - max(0, t - .55) / .45) ** .8
        grid('sideplate', lambda u, v: bl(u, .010 * max(0, 1 - (2 * v - 1) ** 2) ** .5) + V((0, 0, wz(u) * (2 * v - 1))), 24, 6, 'blue', 'head', True); cord('sideline', [bl(t / 10, .013) for t in range(1, 10)], [.0015, .0035, .0045, .005, .005, .005, .0045, .0035, .0015], 'violet', 'head')
    rg = [lean(0, z, e) for z, e in ((1.950, .024), (1.982, .028), (2.008, .031))] + [V((0, .016, 2.055))] + [lean(math.pi, z, .031) for z in (2.008, 1.97, 1.93, 1.885, 1.848)]; mid = V((0, .01, 1.86))
    loft('ridge', [[p + V((-w, 0, 0)), p + (p - mid).normalized() * .006, p + V((w, 0, 0)), p - (p - mid).normalized() * .014] for p, w in zip(rg, (.006, .020, .026, .028, .027, .025, .022, .018, .006))], 'blue', 'head', .002)
def gloves():
    cord = D.cord
    for sx, sd in ((-1, 'n'), (1, 'p')):
        E0, W0 = V((.34 * sx, .02, 1.22)), V((.37 * sx, -.06, .97)); gd = (W0 - E0).normalized(); ga = V((0, -1, 0)); hx_ = (gd - ga * gd.dot(ga)).normalized(); hy = ga.cross(hx_) * -sx; ha = W0 + gd * .058; Q = lambda x, y, z: ha + (hx_ * x + hy * y + ga * z) * 1.20; hb = 'hand_' + sd; rot = lambda a, b, c: __import__('mathutils').Matrix((a, b, c)).transposed()
        G.egg('gpalm', Q(-.012, -.034, 0), (.070, .034, .066), 'under', hb, rot=rot(hx_, hy, ga)); D.limb('gcuff', W0 - gd * .030, W0 + gd * .030, .056, .060, 'dblue', hb, n=18, mid=1.05); D.hoop('gcuffline', W0 + gd * .026, gd, .059, .0070, 'steel', hb, n=22)
        o = [Q(x, -.060, z) for x, z in ((-.052, -.040), (.022, -.056), (.036, 0), (.022, .056), (-.052, .040), (-.066, 0))]; c = sum(o, V((0, 0, 0))) / 6; D.loft('gplate', [o, [p + hy * -.016 for p in o], [c + (p - c) * .72 + hy * -.026 for p in o]], 'red', hb, .004); cord('gplateline', [p + hy * -.015 for p in o], .0045, 'steel', hb, True); G.egg('gjewel', c + hy * -.024, (.011, .011, .011), 'orange', hb, u=12, v=8)
        for i in range(4):
            z = (i - 1.5) * .0315; J = [Q(.030, -.046, z), Q(.066, -.030, z), Q(.066, .016, z * .97), Q(.032, .040, z * .94), Q(-.004, .034, z * .92)]; r = (.0160, .0172, .0168, .0150)[i]
            for k, (a, b) in enumerate(zip(J, J[1:])): D.limb('gfinger', a, b, r, r * .97, 'under', hb, n=12, mid=1.02); G.egg('gjoint', b, (r * 1.0,) * 3, 'under', hb, u=12, v=8)
            for k in (0, 1): a, b = J[k], J[k + 1]; d = (b - a).normalized(); n_ = d.cross(ga).normalized(); n_ = n_ if n_.dot(a - ha) + n_.dot(hx_) * .02 > 0 else -n_; m = (a + b) / 2 + n_ * r * .62; w = r * .98; L = (b - a).length * .40; q = [m + d * L + ga * w * .8, m + d * L - ga * w * .8, m - d * L - ga * w, m - d * L + ga * w]; D.loft('gfplate', [q, [p + n_ * r * .62 for p in q], [m + (p - m) * .6 + n_ * r * .86 for p in q]], 'dblue' if k else 'blue', hb, .002)
            G.egg('gknuckle', J[1] + hx_ * .004 - hy * .008, (r * 1.02,) * 3, 'steel', hb, u=12, v=8)
        T3 = [Q(-.034, -.030, .050), Q(.002, -.006, .074), Q(.030, .022, .064)]
        for a, b in zip(T3, T3[1:]): D.limb('gthumb', a, b, .0195, .0180, 'under', hb, n=12, mid=1.04); G.egg('gjoint', b, (.0182,) * 3, 'under', hb, u=12, v=8)
def boots():
    cord = D.cord; L = [(-.118, .044, .070), (-.106, .068, .120), (-.06, .080, .165), (.0, .084, .175), (.055, .086, .150), (.110, .090, .118), (.165, .088, .098), (.210, .074, .078), (.240, .050, .054), (.252, .022, .034)]; q = lambda t, p: math.copysign(abs(t) ** p, t)
    for sd, s in (('p', 1), ('n', -1)):
        td = V((.16 * s, -1, 0)).normalized(); sd_ = V((-td.y, td.x, 0)); c0 = V((.19 * s, .015, 0)); b = 'foot_' + sd
        def at(f):
            for (f0, w0, h0), (f1, w1, h1) in zip(L, L[1:]):
                if f <= f1: k = max(0, (f - f0) / (f1 - f0)); k = k * k * (3 - 2 * k) if 0 else k; return w0 + (w1 - w0) * k, h0 + (h1 - h0) * k
            return L[-1][1:]
        def pt(f, a, e=0.0): w, h = at(f); return c0 + td * f + sd_ * (q(math.cos(a), .72) * (w + e)) + V((0, 0, .020 + max(0, (h + e) * (.5 + .5 * q(math.sin(a), .72)))))
        grid('foot', lambda u, v: pt(-.118 + .370 * v, u * math.tau), 28, 26, 'under', b, wrap=True)
        for f0, f1, e0, e1, m, a0 in ((-.060, .060, .016, .012, 'blue', 8), (.040, .125, .013, .010, 'red', 6), (.105, .185, .010, .008, 'blue', 4), (.165, .2535, .010, .009, 'red', -40)):
            fn = lambda u, v, f0=f0, f1=f1, e0=e0, e1=e1, a0=a0: pt(f0 + (f1 - f0) * v + .018 * math.sin(math.pi * u) * (1 if v > .5 else 0) * (f1 < .25), math.radians(a0 + (180 - 2 * a0) * u), e0 + (e1 - e0) * v); grid('bootplate', fn, 20, 6, m, b, True, thick=-.008); cord('bootline', [fn(i / 16, 1) for i in range(17)], .0042, 'steel', b)
        G.egg('toecap2', c0 + td * .240 + V((0, 0, .046)), (.036, .030, .032), 'red', b)
        heel = lambda u, v: pt(-.119 + .050 * v, math.radians(-30 + 240 * u), .009); grid('heelplate', heel, 18, 5, 'dblue', b, True, thick=-.008)
        S = [[c0 + td * f + sd_ * (w * x) + V((0, 0, z)) for x, z in ((-1, 0), (-1, .026), (1, .026), (1, 0))] for f, w in ((-.126, .052), (-.09, .082), (.02, .094), (.13, .100), (.20, .086), (.245, .056), (.258, .030))]; D.loft('sole', S, 'steel', b, .003)
        a0 = V((.188 * s, .010, .165)); D.limb('ankle', a0 - V((0, 0, .045)), a0 + V((0, 0, .030)), .082, .086, 'under', 'shin_' + sd, n=20, mid=1.0)
def swell(k=1.13):
    A = {}
    for sd, s in (('p', 1), ('n', -1)): A['thigh_' + sd] = (V((.10 * s, 0, .98)), V((.15 * s, -.01, .55))); A['shin_' + sd] = (V((.15 * s, -.01, .55)), V((.19 * s, .01, .12)))
    for o, b in G.PARTS:
        if b in A:
            p, q = A[b]; d = (q - p).normalized()
            for v in o.data.vertices: c = p + d * (v.co - p).dot(d); v.co = c + (v.co - c) * k
def pack():
    # on his back: a slim armoured pack with his own light in the middle and the five places round it, like on his chest. It's what the player sees all the time.
    cord = D.cord; O = [(.0, 1.590), (.105, 1.565), (.150, 1.480), (.138, 1.340), (.080, 1.205), (0, 1.165), (-.080, 1.205), (-.138, 1.340), (-.150, 1.480), (-.105, 1.565)]; c = (0, 1.395)
    R = lambda k, y: [V((c[0] + (x - c[0]) * k, y, c[1] + (z - c[1]) * k)) for x, z in O]
    D.loft('pack', [R(1.0, .165), R(1.03, .215), R(.92, .262), R(.70, .282)], 'dblue', 'chest', .006); cord('packrim', R(1.03, .216), .0085, 'steel', 'chest', True); cord('packline', R(.70, .283), .0048, 'violet', 'chest', True)
    for s in (-1, 1):
        w = [(.046, 1.575), (.112, 1.548), (.146, 1.470), (.134, 1.355), (.104, 1.365), (.108, 1.450), (.082, 1.512)]; D.loft('packwing', [[V((x * s, y, z)) for x, z in w] for y in (.232, .304)], 'red', 'chest', .005)
        w = [(.128, 1.325), (.082, 1.215), (.020, 1.182), (.020, 1.225), (.064, 1.255), (.100, 1.335)]; D.loft('packwing', [[V((x * s, y, z)) for x, z in w] for y in (.232, .300)], 'blue', 'chest', .005)
        cord('packglow', [V((s * x, .3065, z)) for x, z in ((.118, 1.505), (.131, 1.460), (.122, 1.385))], [.002, .0055, .002], 'orange', 'chest'); cord('harness', [V((.100 * s, .200, 1.560)), V((.118 * s, .090, 1.622)), V((.128 * s, -.040, 1.608)), V((.150 * s, -.150, 1.545))], .013, 'under', 'chest', n=8)
    y = .292; G.egg('core2', (0, y, c[1]), (.036, .018, .036), 'glow', 'chest'); D.hoop('corering2', (0, y, c[1]), (0, 1, 0), .042, .0085, 'steel', 'chest', n=26)
    for k in range(5): a = math.pi / 2 + k / 5 * math.tau; q = V((math.cos(a) * .076, y - .001, c[1] + math.sin(a) * .076)); D.hoop('backring', q, (0, 1, 0), .0215, .0060, 'steel', 'chest', n=20); G.egg('backgem', q, (.0175, .012, .0175), 'gem%d' % k, 'chest', u=14, v=8)
_body, _straps, _shrink = HH.body, HH.straps, HH.shrink
def body():
    n0 = len(G.PARTS); _body(); drop = ('backred', 'backline', 'backring', 'backgem')
    for o, b in list(G.PARTS[n0:]):
        if o.name.split('.')[0] in drop: G.PARTS.remove((o, b)); bpy.data.objects.remove(o)
    pack(); gloves(); swell(); boots()
def build(): HH.head_, HH.body, HH.shrink = head_, body, (lambda n0: _shrink(n0, (.90, .90, .92))); return HH.build()
if __name__ == '__main__':
    from kit import reset; from export_table import material_table
    out = sys.argv[-1]; reset(); [bpy.data.actions.remove(a) for a in list(bpy.data.actions)]; arm, mesh = build(); E.flex_e_actions(arm); export_fbx(os.path.join(out, 'FlexI.fbx'), arm, mesh); json.dump({'materials': material_table(mesh)}, open(os.path.join(out, 'FlexI_Materials.json'), 'w'), indent=1); print('EXPORTED', tri_count([mesh]))
