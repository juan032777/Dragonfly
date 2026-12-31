# The wreck of Flex's own ship for "The Crash Site", a year old and grown over; and Auntie's bowl of sea moss on the river bank (P's yes, Dec 31, 2026, 10:54 am).
# Usage: python3 props_wreck.py <Art/Environments/Realm> <Resources/Realm>   writes FlexWreck, FlexWreckWing, SeaMossBowl, SeaMossBowlEmpty and WreckPalette.bytes (64 x 2, shader RealmSuit)
# Drawn with +y = the nose (the prop tool turns it: the nose points to -z in Unity, toward the camera of the scene). Ground at 0, already tilted and half in the earth.
import sys, os, math, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import rig_heron as H
from rig_heron import V, T, RX, RY, RZ, ball, tube, spl, feather, bmesh, put, Matrix
COL = {'green': '#2f9e4a', 'green2': '#1f7a3a', 'under': '#1c4a34', 'gold': '#e0a83a', 'gold2': '#a87424', 'black': '#23262e', 'glass': '#8fc4c8', 'glass2': '#5d9098', 'seat': '#6a4527', 'lamp': '#7a5a34', 'scorch': '#3a3230', 'moss': '#6fae45', 'moss2': '#4f8c3c', 'leaf': '#3f9a4d', 'vine': '#4a6b2f', 'earth': '#6b4c34', 'earth2': '#543a28',
       'f_pink': '#f08ab8', 'f_white': '#fff6ec', 'f_yellow': '#ffd24a', 'f_blue': '#7fa8f0', 'wood': '#9a6a3e', 'wood2': '#7a5030', 'sea': '#e0b040', 'sea2': '#9a4f78', 'sea3': '#5fae45', 'stone': '#8f97a4', 'stone2': '#737c8c', 'spark': '#8dffc0'}
H.COL.clear(); H.COL.update(COL); H.NAMES[:] = list(COL); R = random.Random(7)
def flower(p, c, k=1.0, n=V((0, 0, 1))):
    p = V(p); q = n.to_track_quat('Z', 'Y').to_matrix().to_4x4(); M = T(p) @ q @ Matrix.Scale(k, 4)
    for i in range(5): a = math.tau * i / 5; ball((math.cos(a) * .075, math.sin(a) * .075, .03), (.060, .060, .022), c, M, u=8, v=5)
    ball((0, 0, .045), (.040, .040, .030), 'f_yellow' if c != 'f_yellow' else 'f_white', M, u=8, v=5)
def wing(s):              # its root at 0, pointing out along s*x
    P = [(0, .9, .0), (s * 2.0, -.45, -.10), (s * 2.15, -1.25, -.09), (0, -1.0, 0)]; b = bmesh.new(); a = [b.verts.new(V((x, y, z + .09))) for x, y, z in P]; c = [b.verts.new(V((x, y, z - .07))) for x, y, z in P]; b.faces.new(a); b.faces.new(c[::-1]); [b.faces.new((a[i], c[i], c[(i + 1) % 4], a[(i + 1) % 4])) for i in range(4)]; bmesh.ops.bevel(b, geom=b.edges[:], offset=.035, segments=2, affect='EDGES'); return b, P
def ship():
    M = T((0, .1, .62)) @ RX(-15) @ RY(13)          # nose down in the ground, leaning to one side
    ball((0, 0, .02), (1.25, 2.50, .68), 'under', M, u=24, v=14); ball((0, .12, .02), (1.36, 2.28, .30), 'gold', M, u=26, v=10); ball((0, .12, .0), (1.33, 2.34, .27), 'under', M, u=26, v=10)
    for s in (1, -1):
        ball((s * .52, -.85, .24), (.86, 1.75, .78), 'green', M, RX(-6) @ RZ(s * -9), u=20, v=13); tube(spl([(s * .10, .10, 1.00), (s * .13, -.8, 1.07), (s * .2, -1.9, .84), (s * .3, -2.5, .25)], 4), [.03, .055, .055, .03], 'gold', M, 8); tube(spl([(s * 1.28, .35, .52), (s * 1.38, -.6, .60), (s * 1.2, -1.8, .42)], 4), [.02, .055, .02], 'gold', M, 8)
        tube([(s * .62, -2.0, -.07), (s * .62, -2.78, -.07)], [.37, .31], 'black', M, 14); tube([(s * .62 + .31 * math.cos(a), -2.78, -.07 + .31 * math.sin(a)) for a in [math.tau * k / 16 for k in range(17)]], [.05, .05], 'gold2', M, 6); ball((s * .62, -2.80, -.07), (.24, .05, .24), 'scorch', M, u=12, v=6)
        ball((s * .62, 2.02, .02), (.16, .14, .13), 'lamp', M, u=12, v=8); tube([(s * .62 + .17 * math.cos(a), 2.03, .02 + .16 * math.sin(a)) for a in [math.tau * k / 14 for k in range(15)]], [.035, .035], 'gold', M, 6)
    tube(spl([(0, 2.10, .30), (0, 2.52, .68), (0, 2.66, 1.05)], 5), [.20, .17, .13], 'gold', M, 12); ball((0, 2.67, 1.07), (.12, .10, .05), 'gold2', M, RX(20), u=9, v=5)          # the horn is broken off
    for x, y, z, a, r in ((-.75, 1.35, .30, 0, .36), (.85, .95, .34, 20, .30), (-.2, -2.0, .92, 0, .34), (.95, -1.3, .80, 10, .28)): ball((x, y, z), (r, r * 1.2, .10), 'scorch', M, RY(-x * 38), u=10, v=5)
    # the cockpit: open, glass broken, seat still there
    ball((0, .75, .42), (.64, 1.00, .30), 'black', M, u=20, v=10); tube([(.68 * math.cos(a), .75 + .98 * math.sin(a), .60) for a in [math.tau * k / 24 for k in range(25)]], [.065, .065], 'gold', M, 7); ball((0, .10, .78), (.33, .10, .40), 'seat', M, RX(12), u=12, v=8); ball((0, .42, .55), (.33, .32, .10), 'seat', M, u=12, v=7)
    tube([(0, 1.25, .60), (0, 1.10, .85)], [.035, .035], 'gold2', M, 6); tube([(-.18, 1.10, .85), (.18, 1.08, .90)], [.045, .045], 'black', M, 7)
    ball((.24, 1.48, .66), (.05, .05, .035), 'spark', M, u=8, v=6); [ball((-.30 + .13 * k, 1.52 - .02 * abs(k - 2), .65), (.035, .035, .025), 'lamp', M, u=7, v=5) for k in range(4)]          # the one light that still blinks
    for a0, h, w in ((28, .50, .20), (62, .34, .16), (118, .42, .22), (152, .28, .15), (205, .24, .14), (335, .36, .15)):
        a = math.radians(a0); p = V((.64 * math.cos(a), .75 + .94 * math.sin(a), .62)); t = V((-math.sin(a), math.cos(a), 0)); inn = V((-math.cos(a), -math.sin(a), 0)); b = bmesh.new(); q = [p - t * w, p + t * w, p + t * w * .25 + V((0, 0, h)) + inn * .16, p - t * w * .55 + V((0, 0, h * .55)) + inn * .08]; f = [b.verts.new(x) for x in q] + [b.verts.new(x + inn * .025) for x in q]; b.faces.new(f[:4]); b.faces.new(f[4:][::-1]); [b.faces.new((f[i], f[i + 4], f[(i + 1) % 4 + 4], f[(i + 1) % 4])) for i in range(4)]; put(b, 'glass' if a0 % 4 else 'glass2', M)
    b, P = wing(-1); put(b, 'green2', M @ T((-1.0, .3, .0)) @ RY(10)); tube([(-1.1, 1.08, .02), (-3.0, -.10, .22)], [.06, .06], 'gold', M, 7)          # this wing is still on
    for k in range(5): tube([(1.02 + .05 * k, .85 - .42 * k, -.02), (1.32 + .12 * (k % 2), .80 - .42 * k, -.06 + .05 * (k % 3))], [.05, .015], 'black', M, 5)          # torn off here
    # a year of forest: earth pushed up at the nose, moss, vines, flowers
    for i in range(15): a = math.radians(-20 + 220 * i / 14); r = R.uniform(.45, .75); ball((math.cos(a) * 1.75, 1.35 + math.sin(a) * 1.45, .02), (r, r * .9, r * .62), 'earth' if i % 3 else 'earth2', u=10, v=7)
    for i in range(12): a = math.radians(-15 + 210 * i / 11); ball((math.cos(a) * 1.72, 1.35 + math.sin(a) * 1.42, .32), (.42, .38, .12), 'moss' if i % 2 else 'moss2', u=10, v=6)
    for x, y, z, r in ((.50, -1.0, 1.00, .52), (-.65, -.35, .92, .40), (-.55, -1.85, .83, .46), (.95, -.25, .72, .34), (.15, 1.75, .56, .32), (-1.0, .55, .30, .30), (1.0, -1.9, .50, .36), (-2.1, -.35, .24, .42)): ball((x, y, z), (r, r * 1.15, .10), 'moss' if r > .38 else 'moss2', M, RY(x * 34 if abs(x) < 1.6 else 0) @ RX(-max(0, -y - 1.2) * -24), u=12, v=6)
    for P_ in ([(1.35, -2.2, -.3), (1.10, -1.5, .55), (.55, -.9, 1.08), (-.10, -.45, 1.06), (-.70, .10, .82), (-1.15, .55, .35), (-1.45, .8, -.25)], [(-1.4, -2.0, -.3), (-1.0, -1.7, .62), (-.30, -1.5, 1.04), (.35, -1.75, .96), (.95, -1.55, .72), (1.45, -1.2, -.1)]):
        Q = spl(P_, 5); tube(Q, [.055, .050, .045, .035], 'vine', M, 7)
        for i in range(2, len(Q) - 2, 2): d = V((R.uniform(-1, 1), R.uniform(-1, 1), .35)); feather(Q[i] + V((0, 0, .03)), d, R.uniform(.20, .30), .075, 'leaf', (0, 0, 1), .008, M)
    n0 = len(H.PARTS)
    for x, y, z, c, k in ((.45, -1.05, 1.13, 'f_pink', 1.5), (.75, -.80, 1.00, 'f_white', 1.2), (.25, -1.35, 1.12, 'f_blue', 1.2), (-.62, -.30, 1.05, 'f_white', 1.5), (-.85, -.55, .95, 'f_pink', 1.1), (-.55, -1.75, .98, 'f_yellow', 1.4), (-.25, -2.05, .90, 'f_blue', 1.1), (.15, 1.72, .70, 'f_pink', 1.2), (.98, -.22, .85, 'f_yellow', 1.2), (-2.05, -.30, .36, 'f_white', 1.3), (-2.3, -.55, .34, 'f_pink', 1.0), (.10, .28, .72, 'f_white', 1.1)): flower(M @ V((x, y, z)), c, k, (M.to_3x3() @ V((x * .35, 0, 1))).normalized())
    for i in range(9): a = math.radians(-10 + 200 * i / 8); flower((math.cos(a) * 1.80, 1.35 + math.sin(a) * 1.55, .46), ('f_pink', 'f_white', 'f_blue', 'f_yellow')[i % 4], R.uniform(1.0, 1.5))
def loose():
    M = T((0, 0, .12)) @ RY(-6) @ RX(5); b, P = wing(1); put(b, 'green2', M); tube([(.0, .92, .02), (2.02, -.46, -.08)], [.06, .06], 'gold', M, 7); tube([(2.08, -.35, -.09), (2.16, -1.45, -.08)], [.09, .09], 'gold', M, 8); ball((.75, -.35, .09), (.55, .45, .09), 'moss', M, u=12, v=6); ball((1.55, -.70, .06), (.32, .28, .08), 'moss2', M, u=10, v=6); [flower(M @ V((x, y, .17)), c, k) for x, y, c, k in ((.65, -.25, 'f_white', 1.4), (.95, -.50, 'f_pink', 1.1), (1.55, -.68, 'f_blue', 1.3))]; [ball((x, y, .04), (.35, .30, .12), 'earth', u=9, v=6) for x, y in ((-.1, .4), (0, -.6), (2.1, -1.2))]
def bowl(full):           # .42 m wide, on a flat stone
    def f():
        ball((0, 0, .035), (.34, .29, .055), 'stone', u=14, v=7); ball((.05, -.02, .062), (.25, .21, .035), 'stone2', u=12, v=6); P = [(.09, .09), (.15, .115), (.195, .165), (.212, .225), (.190, .228), (.172, .175), (.13, .130), (.02, .118)]; b = bmesh.new(); n = 22; G = [[b.verts.new((math.cos(k / n * math.tau) * r, math.sin(k / n * math.tau) * r, z)) for k in range(n)] for r, z in P]
        for A, B in zip(G, G[1:]): [b.faces.new((A[k], A[(k + 1) % n], B[(k + 1) % n], B[k])) for k in range(n)]
        b.faces.new(G[0]); b.faces.new(G[-1]); put(b, 'wood'); tube([(math.cos(a) * .201, math.sin(a) * .201, .226) for a in [k / 22 * math.tau for k in range(23)]], [.014, .014], 'wood2', n=6)
        for k in range(3): a = k * 2.1 + .4; tube(spl([(math.cos(a + d) * (.196 + .002), math.sin(a + d) * .198, .165 + dz) for d, dz in ((0, 0), (.16, .022), (.32, 0), (.48, .022), (.64, 0))], 3), [.006, .006], 'sea', n=5)
        if full:
            ball((0, 0, .185), (.165, .165, .045), 'sea', u=16, v=8); r = random.Random(3)
            for k in range(20): a = r.uniform(0, 6.28); q = r.uniform(.02, .12); p = V((math.cos(a) * q, math.sin(a) * q, .215)); d = V((math.cos(a + 1.3), math.sin(a + 1.3), 0)); tube(spl([p - d * .05, p + V((0, 0, .030)), p + d * .05 + V((0, 0, .004)), p + d * .09 + V((0, 0, .022))], 3), [.010, .015, .013, .005], ('sea', 'sea2', 'sea3')[k % 3], n=6)
            flower((.10, .11, .235), 'f_white', .55)
        else: [ball((x, y, .128), (.012, .010, .006), c, u=6, v=4) for x, y, c in ((.05, .02, 'sea'), (-.06, .04, 'sea2'), (.0, -.07, 'sea3'))]
    return f
if __name__ == '__main__':
    env, res = sys.argv[1:3]; H.dress.__globals__  # same tools, own colours
    d0 = H.dress; H.dress = lambda me, s: (d0(me, s), setattr(me.data.materials[0], 'name', 'WreckPalette')); H.prop(env, 'FlexWreck', ship, 45); H.prop(env, 'FlexWreckWing', loose, 45); H.prop(env, 'SeaMossBowl', bowl(True), 50); H.prop(env, 'SeaMossBowlEmpty', bowl(False), 50)
    rows = [], []; N = H.NAMES
    for i in range(64): c = [int(COL[N[i]][k:k + 2], 16) for k in (1, 3, 5)] if i < len(N) else [0, 0, 0]; g = {'spark': .6}.get(N[i], 0) if i < len(N) else 0; rows[0].extend(c + [255]); rows[1].extend([int(v * g) for v in c] + [255])
    open(os.path.join(res, 'WreckPalette.bytes'), 'wb').write(bytes(rows[0] + rows[1])); print(len(N), 'colours')
