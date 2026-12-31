# Flex, Design H: the armoured version (P, Dec 31, 2026, 5:07 am: "keep the armor vibe with a face covering"; the colour is the most important thing). Dark metal in deep red and blue, purple and orange only as thin lines. His face is covered, his eyes are never seen.
# IDEA, waiting for P's yes. Our own design: visor and a beetle jaw, no hood, no ninja mask. Same skeleton and clips as Design E. Usage: python3 rig_flex_h.py <folder>
import sys, os, json, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
import rig_flex_g as P
from rig_flex_g import D, E, G, F, V, H, grid
from rig_common import *
from kit import mat
COLS = {'red': ('#8a0d18', .62, .34), 'dred': ('#4a0a11', .6, .40), 'blue': ('#103683', .68, .32), 'dblue': ('#0a1a40', .65, .38), 'green': ('#08090d', .7, .4), 'dgreen': ('#08090d', .7, .4), 'steel': ('#59617a', .9, .34), 'under': ('#0e1018', .1, .75), 'violet': ('#6a35d8', .5, .35), 'orange': ('#f07a1c', .5, .35), 'glassy': ('#06080e', .4, .10)}
P.NEW.update({k: v[0] for k, v in COLS.items()}); D.COL['suit'] = '#0e1018'; D.COL['gun'] = '#262b3a'; _m = P.M
def M(n):
    if n in D.MM: return D.MM[n]
    if n not in COLS: return _m(n)
    c, me, r = COLS[n]; D.MM[n] = mat(n, c, metal=me, rough=r, coat=.25 if me > .6 else 0, emit='#ff6a10' if n == 'orange' else None, emit_str=.25 if n == 'orange' else 0); return D.MM[n]
HMAP = {'chest': 'dblue', 'breast': 'blue', 'breastrim': 'steel', 'gill': 'orange', 'collarbone': 'steel', 'corering': 'steel', 'socketring': 'steel', 'ab': ('blue', 'dblue'), 'abrim': 'steel', 'beltrim': 'steel', 'buckle': 'red', 'tasset': ('red', 'dblue'), 'tassetrim': 'steel', 'pouchflap': 'dblue', 'hiptankring': 'steel',
        'thigh': 'blue', 'thighb': 'dblue', 'cop': 'red', 'shin': 'blue', 'calf': 'dblue', 'shinplate': 'red', 'boot': 'dred', 'bootb': 'red', 'bootc': 'dred', 'upperarm': 'blue', 'gaunt': 'red', 'gauntb': 'dblue', 'handplate': 'red', 'knuckle': 'steel', 'gbase': 'dblue', 'gring': 'steel', 'gedge': 'steel', 'edge': 'steel', 'handgem': 'orange', 'gauntglow': 'violet', 'thighglow': 'violet', 'shinglow': 'orange'}
HDROP = {'helmet', 'face', 'eye', 'brow', 'cheek', 'cheekrim', 'chin', 'ear', 'earring', 'earglow', 'keel', 'backglow', 'horn', 'hornedge', 'hornbase', 'kneespike', 'pspike', 'neck', 'gauntfin', 'heelspur', 'elytra', 'elytra_rim', 'elytraplate', 'elytra_glow', 'hindwing', 'wingrim', 'vein', 'clasp', 'clasprim', 'backring', 'backgem', 'pauldron', 'prim', 'pglow', 'mark', 'scar', 'suitwaist', 'collarbone', 'gill'}
def head():
    n0 = len(G.PARTS); head_(); shrink(n0)
def head_():
    grid('headskin', lambda u, v: H(u * math.tau, 1.622 + .406 * v), 32, 24, 'under', 'head', wrap=True); D.limb('neckskin', (0, .02, 1.50), (0, .005, 1.72), .078, .074, 'under', 'neck', n=18)
    for k in range(3): D.hoop('neckline', (0, .008, 1.600 + .024 * k), (0, 0, 1), .080, .010, 'steel' if k == 1 else 'under', 'neck')
    cord, loft, hoop, egg = D.cord, D.loft, D.hoop, D.egg; T = math.tau; SA = math.radians(66); BZ = 1.900
    # shell: faceted, a sharp ridge from the brow to the neck
    keel = lambda a, z, e: H(a, z, e + .016 * max(0, 1 - abs(math.atan2(math.sin(a), math.cos(a))) / .16) * (1 if z > 1.89 else 0) + .014 * max(0, 1 - abs(math.atan2(math.sin(a - math.pi), math.cos(a - math.pi))) / .16))
    grid('hshell', lambda u, v: keel(u * T, BZ + (2.0275 - BZ) * v, .022), 56, 12, 'red', 'head', True, thick=-.012)
    grid('hshell', lambda u, v: keel(SA + (T - 2 * SA) * u, BZ + (1.688 + .026 * (1 - abs(2 * u - 1)) - BZ) * v, .022), 48, 12, 'red', 'head', True, thick=-.012)
    egg('hcap', (0, .004, 2.030), (.100, .092, .020), 'red', 'head')
    rg = [keel(0, z, .030) for z in (1.905, 1.945, 1.985, 2.012)] + [V((0, .004, 2.056))] + [keel(math.pi, z, .030) for z in (2.012, 1.98, 1.93, 1.87, 1.80, 1.735)]
    loft('ridge', [[p + V((-w, 0, 0)), p + (p - V((0, .01, 1.84))).normalized() * .012, p + V((w, 0, 0)), p - (p - V((0, .01, 1.84))).normalized() * .012] for p, w in zip(rg, (.012, .020, .024, .025, .025, .025, .024, .022, .020, .016, .008))], 'blue', 'head', .002)
    for s in (-1, 1): cord('sideline', [H(s * math.radians(a), z, .026) for a, z in ((30, 1.935), (60, 1.950), (95, 1.945), (130, 1.915), (152, 1.86))], [.002, .0055, .0055, .0055, .002], 'violet', 'head')
    # visor, low and angry; brow plates over it
    MA = math.radians(70); lo = lambda k: 1.786 + .012 * k; hi = lambda k: 1.846 + .044 * k ** 1.2
    grid('visor', lambda u, v: H(MA * (2 * u - 1), lo(abs(2 * u - 1)) + (hi(abs(2 * u - 1)) + .02 - lo(abs(2 * u - 1))) * v, .020 + .016 * (1 - abs(2 * u - 1)) ** 1.3), 28, 5, 'glassy', 'head', True, thick=-.010)
    for s in (-1, 1):
        def br(u, v, s=s): k = u; z0, z1 = hi(k), 1.925 + .012 * math.sin(k * 3); return H(s * MA * (.0 + 1.0 * k), z0 + (z1 - z0) * v, .034 + .026 * (1 - k) ** 1.5 * (1 - v * .55) - .008 * v)
        grid('brow', br, 18, 6, 'blue', 'head', True, thick=-.014); cord('browline', [br(i / 10, 0) for i in range(11)], [.0065 - .0004 * i for i in range(11)], 'orange', 'head')
    # the jaw: a centre piece and two plates on each side that close like a beetle's
    def jaw(a0, a1, zb0, zb1, zt0, zt1, e0, e1, m, s, nm='jaw'):
        fn = lambda u, v: (lambda a, zb, zt: H(s * math.radians(a), zb + (zt - zb) * v, e0 + (e1 - e0) * u + .010 * math.sin(v * math.pi)))(a0 + (a1 - a0) * u, zb0 + (zb1 - zb0) * u, zt0 + (zt1 - zt0) * u); grid(nm, fn, 10, 10, m, 'head', True, thick=-.014); return fn
    for s in (-1, 1):
        a = jaw(0, 23, 1.622, 1.630, 1.796, 1.772, .066, .050, 'red', s, 'chinplate'); b = jaw(14, 47, 1.630, 1.656, 1.758, 1.776, .034, .036, 'blue', s); c = jaw(40, 76, 1.655, 1.690, 1.780, 1.815, .020, .030, 'dblue', s)
        cord('jawline', [a(i / 6, 1) for i in range(7)], .0050, 'orange', 'head'); cord('jawline', [a(1, i / 6) for i in range(7)], .0040, 'steel', 'head')
        cord('jawline', [b(i / 6, 1) for i in range(7)], .0050, 'steel', 'head'); cord('jawline', [c(i / 6, 1) for i in range(7)], .0050, 'steel', 'head')
        for k in range(3): cord('jawvent', [b(.46, .28 + .20 * k) + V((0, -.004, 0)), b(.90, .34 + .20 * k) + V((0, -.004, 0))], .0058, 'glassy', 'head')
        q = V((.186 * s, .014, 1.800)); D.limb('earcup', q - V((.024 * s, 0, 0)), q + V((.012 * s, 0, 0)), .050, .046, 'steel', 'head', n=8, mid=1.0); hoop('earline', q + V((.011 * s, 0, 0)), (1, 0, 0), .030, .0055, 'violet', 'head', n=18); D.egg('earcore', q + V((.010 * s, 0, 0)), (.008, .018, .018), 'orange', 'head')
LIFT = .014
def shrink(n0, k=(.80, .84, .86), base=1.615):
    for o, b in G.PARTS[n0:]:
        if b == 'head':
            for v in o.data.vertices: v.co = V((v.co.x * k[0], (v.co.y - .01) * k[1] + .004, base + LIFT + (v.co.z - base) * k[2]))
def body():
    cord = D.cord; q = lambda t: math.copysign(abs(t) ** .72, t)
    def plate(u, v):
        a = math.radians(10 + 160 * u); z = 1.215 + .345 * v; w = .168 + .090 * min(1, v * 1.4) - .072 * max(0, v - .68) / .32; d = .150 + .044 * min(1, v * 1.5) - .040 * max(0, v - .7) / .3; return V((q(math.cos(a)) * w, .004 + q(math.sin(a)) * d + .014 * max(0, 1 - abs(2 * u - 1) / .12), z))
    grid('backplate', plate, 32, 12, 'blue', 'chest', True, thick=-.014); cord('backplaterim', [plate(i / 16, 0) for i in range(17)] + [plate(1, j / 6) for j in range(1, 6)] + [plate(1 - i / 16, 1) for i in range(17)] + [plate(0, 1 - j / 6) for j in range(1, 6)], .0095, 'steel', 'chest', True)
    bk = lambda x, z, e: (lambda v: plate(min((i / 200 for i in range(201)), key=lambda u: abs(plate(u, v).x - x)), v) + V((0, e, 0)))((z - 1.215) / .345)
    for s in (-1, 1): sh = [bk(x * s, z, .016) for x, z in ((.030, 1.535), (.150, 1.520), (.205, 1.430), (.120, 1.365), (.034, 1.460))]; D.loft('backred', [sh, [p + V((0, .030, 0)) for p in sh]], 'red', 'chest', .004); cord('backline', [bk(x * s, z, .026) for x, z in ((.040, 1.440), (.118, 1.350), (.120, 1.250))], .0050, 'violet', 'chest')
    for k in range(5): a = math.pi / 2 + k / 5 * math.tau; c = bk(math.cos(a) * .062, 1.400 + math.sin(a) * .062, .036); D.hoop('backring', c, (0, 1, 0), .0245, .0070, 'steel', 'chest', n=18); G.egg('backgem', c, (.020, .013, .020), 'gem%d' % k, 'chest', u=14, v=8)
    # shoulders: three close plates, no horns
    for sd, s in (('p', 1), ('n', -1)):
        c = V((.262 * s, .002, 1.492)); bn = 'shoulder_' + sd; fw = V((0, -1, 0))
        for i, (tl, r, m) in enumerate(((.90, .140, 'red'), (.30, .136, 'blue'), (-.12, .124, 'dblue'))):
            nx = V((s, 0, tl)).normalized(); up = nx.cross(fw) * -s; up = up if up.z > 0 else -up; o = c + V((.012 * i * s, 0, -.040 * i))
            cap = lambda u, v, nx=nx, up=up, o=o, r=r: (lambda a, t: o + (nx * math.cos(t) + (fw * math.cos(a) + up * math.sin(a)) * math.sin(t)) * r)(u * math.tau, math.radians(74) * v)
            grid('shoulder', lambda u, v: cap(u, max(.04, 1 - v)), 28, 8, m, bn, True, wrap=True); cord('shoulderrim', [cap(k / 24, 1) for k in range(24)], .0070, 'steel' if i else 'violet', bn, True)
        if s < 0:
            nx = V((s, 0, .90)).normalized(); up = nx.cross(fw) * -s; up = up if up.z > 0 else -up; m = lambda x, y, e=.0015: c + (nx * math.cos(math.hypot(x, y) / .115) + (fw * (x / (math.hypot(x, y) + 1e-6)) + up * (y / (math.hypot(x, y) + 1e-6))) * math.sin(math.hypot(x, y) / .115)) * (.140 + e); ln = lambda Q, w: cord('nyxmark', [m(x, y) for x, y in Q], w, 'mark', bn, n=6)
            ln([(.004, .040), (-.002, .016), (.003, -.010), (-.004, -.034), (.001, -.054)], [.0040, .0037, .0032, .0026, .0014]); G.egg('nyxmark', m(.004, .046, .002), (.0062,) * 3, 'mark', bn, u=10, v=6)
            for y0, y1, x1 in ((.030, .044, .056), (.020, .006, .052), (.030, .047, -.053), (.020, .002, -.056)): z = math.copysign(1, x1); ln([(.004 * z, y0), (x1 * .55, (y0 + y1) / 2 + .009), (x1 * .97, y1 + .004), (x1 * .92, y1 - .008), (x1 * .50, (y0 + y1) / 2 - .010), (.004 * z, y0 - .006)], .0017)
def straps():
    # black leather straps with steel buckles, and rivets along the breast plates
    for sd, s in (('p', 1), ('n', -1)):
        Hp, Kn = V((.10 * s, 0, .98)), V((.15 * s, -.01, .55)); c = Hp.lerp(Kn, .52); ax = (Kn - Hp).normalized(); D.limb('leather', c - ax * .017, c + ax * .017, .1215, .1200, 'under', 'thigh_' + sd, n=16, mid=1.0); o = V((.35 * s, -1, 0)).normalized(); D.box('buckle2', tuple(c + o * .122), (.046, .016, .044), 'steel', 'thigh_' + sd); D.box('buckle3', tuple(c + o * .129), (.024, .010, .022), 'under', 'thigh_' + sd)
        S0, E0 = V((.27 * s, 0, 1.48)), V((.34 * s, .02, 1.22)); c = S0.lerp(E0, .70); ax = (E0 - S0).normalized(); D.limb('leather', c - ax * .013, c + ax * .013, .0905, .0885, 'under', 'upper_' + sd, n=16, mid=1.0); o = V((.75 * s, -.65, 0)).normalized(); D.box('buckle2', tuple(c + o * .090), (.034, .014, .032), 'steel', 'upper_' + sd)
def build():
    keep = (P.DROP, dict(F.MAP), P.M, dict(P.THIN), P.head, P.clothes, P.backs, P.feet); P.DROP = HDROP; F.MAP.clear(); F.MAP.update(HMAP); D.M = G.M = F.M = P.M = M; P.THIN.clear(); P.THIN.update(steel=.72, violet=.80, orange=.85); P.head, P.clothes, P.backs, P.feet = head, straps, body, (lambda: None); P.KEEPKNEE = True
    try: return P.build()
    finally: P.DROP, _, P.M, _, P.head, P.clothes, P.backs, P.feet = keep
if __name__ == '__main__':
    from kit import reset; from export_table import material_table
    out = sys.argv[-1]; reset(); [bpy.data.actions.remove(a) for a in list(bpy.data.actions)]; arm, mesh = build(); E.flex_e_actions(arm); export_fbx(os.path.join(out, 'FlexH.fbx'), arm, mesh); json.dump({'materials': material_table(mesh)}, open(os.path.join(out, 'FlexH_Materials.json'), 'w'), indent=1); print('EXPORTED', tri_count([mesh]))
