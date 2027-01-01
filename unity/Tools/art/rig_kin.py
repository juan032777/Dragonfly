# WORLD 1's ENDING (P's yes: Dec 31, 2026, 11:32 pm): Nyx's family. One model, Nyx's own (rig_nyx_d.py, same bones, same clips), lighter, with clips for feelings; every one of them is only another small picture of colours.
# Usage: python3 rig_kin.py <Art/Characters> <Art/Environments/Realm> <Resources/Realm>
#   Characters/KinLite.fbx    Resources/Realm: KinFernPalette, KinHoneyPalette, KinBrookPalette, KinLioraPalette, KinNyxPalette (.bytes, 64 x 2)    Realm: Tear, GoldScale, EggShell, NyxEgg, TwigCage, ShipCage
# They face Unity like Nyx does. The clips also work on Nyx.fbx and Nyx_HD.fbx: same bones, same names.
import sys, os, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import night_lite as N, rig_nyx_d as D
from rig_common import *
from rig_nyx import wings, tail
S = lambda f, n, k=1, o=0: math.sin(math.tau * k * f / n + o); w3 = lambda x=0, y=0, z=0: ('w', x, y, z); up = lambda z: ('loc', 0, z, 0); F = D.face
def feel(arm):
    D.nyx_d_actions(arm); loop = lambda n, e, fn, st=6: action(arm, n, e, {f: fn(f, e) for f in range(0, e + 1, st)})
    SAD = dict(brow=-26, tilt=24); SW = 38
    droop = lambda a=0: wings(-9 + a, -15 + a, sweep=SW)          # her wings have stopped and hang down
    ground = lambda f, n: {**droop(1.5 * S(f, n)), **tail(-5 + .6 * S(f, n), 0), 'root': up(.012 * S(f, n)), 'thorax': w3(0, 2 + S(f, n), 0), 'head': w3(0, 8 + 1.5 * S(f, n, 1, -.6), 0), **F(lid=18, **SAD)}
    hover = lambda f: {**wings(22 * math.cos(math.tau * f / 12) + 6, 22 * math.cos(math.tau * f / 12 + 2.4) + 6), **tail(-6, 0), 'thorax': w3(0, -8, 0)}
    action(arm, 'WingsStop', 48, {0: hover(0), 3: hover(3), 6: hover(6), 10: hover(0), 15: {**hover(6), **F(lid=-10, brow=-20)}, 21: {**wings(14, 10), **tail(-5, 0), **F(lid=-10, brow=-24, tilt=10)}, 30: {**wings(-6, -14, sweep=12), **tail(-5, 0), 'head': w3(0, 3, 0), **F(lid=4, brow=-26, tilt=20)}, 40: {**ground(0, 60), 'thorax': w3(0, 5, 0)}, 48: ground(0, 60)}, loop=False)          # code lets her sink in the same 2 s
    loop('Grounded', 60, ground)
    loop('CryQuiet', 72, lambda f, n: {**droop(1.2 * S(f, n, 2)), **tail(-7, 0), 'root': up(.012 * S(f, n, 6)), 'thorax': w3(0, 6 + 1.2 * S(f, n, 6), 0), 'head': w3(0, 20 + 1.6 * S(f, n, 6, .8) + 2 * S(f, n), 3 * S(f, n)), **F(lid=46 + 6 * S(f, n), jaw=3, **SAD)}, 3)
    loop('CryHard', 48, lambda f, n: {**droop(3 * S(f, n, 4)), **tail(-8, 0), 'root': up(.025 * S(f, n, 4)), 'thorax': w3(0, 8 + 3 * S(f, n, 4), 0), 'head': w3(0, 14 + 4 * S(f, n, 4, .8), 4 * S(f, n)), **F(lid=74, jaw=15 + 6 * S(f, n, 4, 1.5), **SAD)}, 2)
    action(arm, 'LookUp', 36, {0: ground(0, 60), 14: {**ground(0, 60), 'head': w3(0, -12, 0), **F(lid=6, **SAD)}, 36: {**ground(0, 60), 'head': w3(0, -14, 0), **F(lid=4, jaw=3, **SAD)}}, loop=False)
    loop('Hum', 72, lambda f, n: {**wings(-4 + 3 * S(f, n), -10 + 3 * S(f, n, 1, .5), sweep=16), **tail(-4, 2 * S(f, n)), 'thorax': w3(3 * S(f, n), 0, 0), 'head': w3(7 * S(f, n), 2 + 2 * S(f, n, 2), 0), **F(lid=62, jaw=5 + 2 * S(f, n, 2), brow=-22, tilt=14)})
    loop('Nuzzle', 60, lambda f, n: {**wings(6 + 2 * S(f, n), 0 + 2 * S(f, n), sweep=52), **tail(-6, 3 * S(f, n)), 'thorax': w3(4, 0, 0), 'head': w3(12 + 5 * S(f, n), 3 + 3 * S(f, n, 2), 10 + 4 * S(f, n)), **F(lid=50, low=40, brow=-20, tilt=12)})
    action(arm, 'HeadUp', 60, {0: {**ground(0, 60), 'head': w3(0, 30, 0), **F(lid=74, **SAD)}, 18: {**ground(0, 60), 'head': w3(0, 28, 0), **F(lid=30, **SAD)}, 34: {**ground(0, 60), 'head': w3(0, -6, 0), **F(lid=-6, brow=-24, tilt=12)}, 60: {**ground(0, 60), 'head': w3(0, -10, 0), **F(lid=0, brow=-26, tilt=18)}}, loop=False)          # Liora hears them
KIN = dict(Nyx=None, Fern=('#0f4a22', '#3f9f4a', '#a2e886', ('#c4f27a', '#4fc872'), '#ffb52e', '#ffdc8a'), Honey=('#713a08', '#f29c1e', '#ffdd86', ('#ffe67a', '#ff9c34'), '#8a4a10', '#ffb84a'), Brook=('#08246a', '#2a7bea', '#9ad8ff', ('#a8f2ff', '#3f98ff'), '#1fb8d8', '#a0f4ff'), Liora=('#b98d48', '#f7dc96', '#fff6d8', ('#fffbe0', '#ffdc8c'), '#ff9e24', '#ffdb66'))
hx = lambda h: [int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)]
def tint(who, name, c):
    if who == 'Nyx': return c
    a, b, l, (w0, w1), i1, i2 = KIN[who]; q = name.split('_', 1)[1]; A, B, L = hx(a), hx(b), hx(l)
    if q.startswith('wing'): t = int(q[-1]) / 5; return [x + (y - x) * t for x, y in zip(hx(w0), hx(w1))]
    return {'dviolet': A, 'violet': B, 'lilac': L, 'dark': [v * .35 for v in A], 'saddle': A, 'saddle2': B, 'eyeo': [v * .55 for v in A], 'iris': hx(i1), 'irisl': hx(i2)}.get(q, c)
def props(env):
    import rig_duck as DK, rig_woods as W, random, bpy
    from rig_woods import ball, tube, plate, spl, T, RX, RY, RZ, V
    W.NAMES[:] = []; W.COL.clear(); W.SAME.clear(); col = W.col
    def dress(me, a): me.data.materials.clear(); me.data.materials.append(bpy.data.materials.new('KinPropsPalette')); [setattr(p, 'use_smooth', True) for p in me.data.polygons]; me.data.set_sharp_from_angle(angle=math.radians(a))
    DK.dress = dress
    def tear(): ball((0, 0, 0), (.05, .045, .05), '#bfeaff', u=14, v=9); tube([(0, 0, .02), (0, 0, .07), (0, 0, .13)], [.044, .024, .002], '#bfeaff', n=12); ball((-.016, .036, .012), (.013, .010, .017), '#ffffff', u=8, v=5)
    def scale():          # one scale from her wing, 0.3 m
        P = [(0, -.16), (.075, -.085), (.088, .03), (.05, .12), (0, .15), (-.05, .12), (-.088, .03), (-.075, -.085)]; plate([(x, z) for x, z in P], .012, '#ffe08a'); tube([(x, .0, z) for x, z in P + P[:2]], [.011, .011], '#fff6c8', n=6); [ball((x, .016, z), (.022, .006, .034), '#fffbe0', u=8, v=4) for x, z in ((-.03, .055), )]
    def shell(c, d):
        import bmesh, rig_heron as H
        n = 42; m = 8; b = bmesh.new(); prof = lambda j, a: (math.sin(j / m * math.pi * .52), -math.cos(j / m * math.pi * .52)); G = []
        for i in range(n):
            a = i / n * math.tau; row = []
            for j in range(m + 1): r, z = prof(j, a); z += (.16 * (abs((i / 3) % 2 - 1) * 2 - 1) if j == m else 0); row.append(b.verts.new((math.cos(a) * r * .46, math.sin(a) * r * .46, .62 + z * .62)))
            G.append(row)
        for i in range(n):
            for j in range(m):
                q = [G[i][j], G[(i + 1) % n][j], G[(i + 1) % n][j + 1], G[i][j + 1]]
                if j == 0: q = [q[0], q[2], q[3]]
                b.faces.new(q)
        bmesh.ops.remove_doubles(b, verts=b.verts[:], dist=1e-4); bmesh.ops.recalc_face_normals(b, faces=b.faces[:]); bmesh.ops.solidify(b, geom=b.faces[:], thickness=.04); H.put(b, col(c)); [plate([(x + .62 + .2 * s, .02), (x + .78 + .2 * s, .05), (x + .68 + .2 * s, .20)], .1 * s, d) for x, s in ((0, 0), (.1, 1))]
    def egg():
        ball((0, 0, .68), (.50, .50, .68), '#a78bea', u=24, v=16)
        for a, z in ((1.2, .9), (1.9, .6), (1.5, .35), (.7, .7), (2.5, .95), (4.2, .8), (5.1, .5), (3.6, .45)): k = math.sqrt(max(0, 1 - ((z - .68) / .68) ** 2)); ball((math.cos(a) * .485 * k, math.sin(a) * .485 * k, z), (.07, .07, .06), '#7c5ccc', u=8, v=6)
    def twigcage():          # the branches round them, 5 m wide; she bends them open: hide it and show the nest
        q = random.Random(4)
        for k in range(22): a = k / 22 * math.tau + q.uniform(-.06, .06); d = V((math.cos(a), math.sin(a), 0)); s = V((-d.y, d.x, 0)) * q.uniform(-.5, .5); tube(spl([d * 2.3 + V((0, 0, -.2)), d * 2.45 + V((0, 0, 1.1)) + s * .4, d * 1.7 + V((0, 0, 2.4)) + s, d * .5 + V((0, 0, 3.1)) + s], 4), [.15, .13, .10, .03], ('#a97a4e', '#8f6441', '#c0925c', '#7c5538')[k % 4], n=6)
        W.ring((0, 0, .9), 2.42, .09, '#7c5538', n=28, m=5); W.ring((0, 0, 1.9), 2.12, .08, '#8f6441', n=28, m=5)
    def shipcage():          # in the dark ship, 4 m wide
        ME, MD, RE = '#4a5068', '#2b2f45', '#ff4a3a'; ball((0, 0, .0), (2.2, 2.2, .22), MD, u=32, v=8); ball((0, 0, 3.7), (2.2, 2.2, .28), MD, u=32, v=8); W.ring((0, 0, .18), 2.05, .10, RE, n=36, m=6); W.ring((0, 0, 3.5), 2.05, .10, RE, n=36, m=6)
        for k in range(14): a = k / 14 * math.tau; tube([(math.cos(a) * 1.95, math.sin(a) * 1.95, .1), (math.cos(a) * 1.95, math.sin(a) * 1.95, 3.6)], [.07, .07], ME, n=6)
        tube([(0, 0, 3.8), (0, 0, 6.0)], [.35, .30], MD, n=12)
    for n, f, a in (('Tear', tear, 60), ('GoldScale', scale, 40), ('EggFern', lambda: shell('#7fe08a', '#4fae60'), 40), ('EggHoney', lambda: shell('#ffc24a', '#d9922a'), 40), ('EggBrook', lambda: shell('#6fb8ff', '#3f86d8'), 40), ('EggNyxOpen', lambda: shell('#a78bea', '#7c5ccc'), 40), ('EggNyx', egg, 60), ('TwigCage', twigcage, 50), ('ShipCage', shipcage, 50)): DK.prop(env, n, f, a)
    G = {'#ff4a3a': .8, '#ffe08a': .6, '#fffbe0': .7, '#fff6c8': .7, '#bfeaff': .3, '#a78bea': .12}; rows = [], []
    for i in range(64): c0 = W.NAMES[i] if i < len(W.NAMES) else '#000000'; c = [int(c0[k:k + 2], 16) for k in (1, 3, 5)]; rows[0].extend(c + [255]); rows[1].extend([int(v * G.get(c0, 0)) for v in c] + [255])
    return bytes(rows[0] + rows[1])
_mt = N.material_table
def mt(mesh):          # the cells of her wings are see-through (second material)
    t = _mt(mesh); [e.__setitem__('alpha', .5) for e in t if '_wing' in e['name']]; return t
N.material_table = mt; N.CELLS.clear(); N.WHO['KinLite'] = (D.build, feel, 20000)
if __name__ == '__main__':
    ch, env, res = sys.argv[1:4]; N.lite('KinLite', ch, True); assert len(N.CELLS) <= 64
    for who in KIN:
        rows = [], []
        for i in range(64):
            name, c, e, s = N.CELLS[i] if i < len(N.CELLS) else ('Nyx_', [0, 0, 0], [0, 0, 0], 0); c2 = tint(who, name, c) if i < len(N.CELLS) else c; rows[0].extend([int(v * 255) for v in c2[:3]] + [255]); rows[1].extend([min(255, int(v * 255 * min(1, s * .6))) for v in e[:3]] + [255])
        open(os.path.join(res, 'Kin%sPalette.bytes' % who), 'wb').write(bytes(rows[0] + rows[1]))
    open(os.path.join(res, 'KinPropsPalette.bytes'), 'wb').write(props(env)); print(len(N.CELLS), [c[0] for c in N.CELLS])
