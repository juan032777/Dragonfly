# LEVEL 3 "Nobody Gets Left Behind" (P's yes: Dec 31, 2026, 10:59 am): the giant heron, Old Gulp's five babies, the mosquito, the log dam.
# Usage: python3 rig_heron.py <Art/Characters> <Art/Environments/Realm> <Resources/Realm>
#   Characters: HeronLite.fbx, FrogBabyGreen/Orange/Blue/Pink/Purple.fbx     Realm: MosquitoBody, MosquitoWing, LogDam, DamPeg, FrogTongue
#   one small picture of flat colours for all of them: HeronPalette.bytes (64 x 2: colours, then glows, RGBA; shader RealmSuit). Everybody faces Blender -Y like the other characters.
import sys, os, math, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector as V, Matrix
from kit import reset
import rig_common as K
T = Matrix.Translation; RX, RY, RZ = ((lambda a, ax=ax: Matrix.Rotation(math.radians(a), 4, ax)) for ax in 'XYZ')
COL = {'blue': '#5f7fae', 'navy': '#3b557f', 'sky': '#8fb0d8', 'white': '#f4f0ea', 'ink': '#1d2744', 'beak': '#f08a2a', 'beak2': '#d96f1c', 'yellow': '#ffd23a', 'mouth': '#b8354a', 'pure': '#ffffff', 'dark': '#141020', 'belly': '#e8f3b0', 'smile': '#1c3a1c',
       'Green': '#6cc04a', 'Green2': '#4c9a38', 'Orange': '#f2a33a', 'Orange2': '#cf7d20', 'Blue': '#58b9d6', 'Blue2': '#3a92b4', 'Pink': '#e88bb0', 'Pink2': '#c8638e', 'Purple': '#8d6fe0', 'Purple2': '#6a4dbd', 'tongue': '#f0688a',
       'mosq': '#6d6a86', 'mosq2': '#9c98b8', 'needle': '#2a2838', 'mwing': '#d9ecff', 'red': '#ff5a5a', 'log': '#7a4a2c', 'log2': '#936040', 'cut': '#e0b67c', 'moss': '#5fae45', 'rope': '#e6d2a0', 'peg': '#ffb03a'}
GLOW = {'yellow': .25, 'peg': .55, 'red': .35, 'pure': .12}; NAMES = list(COL); PARTS = []; BONE = 'body'
def at(b): globals()['BONE'] = b
def put(bm, c, M_=Matrix(), bone=None):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:]); me = bpy.data.meshes.new('o'); bm.to_mesh(me); bm.free(); me.transform(M_); uv = me.uv_layers.new(name='UVMap'); u = (NAMES.index(c) + .5) / 64
    for l in uv.data: l.uv = (u, .5)
    o = bpy.data.objects.new('o', me); bpy.context.collection.objects.link(o); PARTS.append((o, bone or BONE)); return o
def ball(c, r, col, M_=Matrix(), rot=None, u=14, v=9, bone=None): b = bmesh.new(); bmesh.ops.create_uvsphere(b, u_segments=u, v_segments=v, radius=1); bmesh.ops.transform(b, matrix=T(c) @ (rot or Matrix()) @ Matrix.Diagonal((*r, 1)), verts=b.verts); return put(b, col, M_, bone)
def spl(P, n=4):
    O = []; N = len(P)
    for i in range(N - 1):
        a, b, c, d = (V(P[max(0, min(N - 1, i + k))]) for k in (-1, 0, 1, 2)); O += [.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3) for t in (j / n for j in range(n))]
    return O + [V(P[-1])]
def tube(P, r, col, M_=Matrix(), n=9, sq=1.0, bone=None):
    P = [V(p) for p in P]; b = bmesh.new(); R = []; up = V((1, 0, 0)); N = len(P)
    for i, p in enumerate(P):
        t = (P[min(N - 1, i + 1)] - P[max(0, i - 1)]).normalized(); up = up if abs(up.dot(t)) < .98 else V((0, 0, 1)); up = (up - t * up.dot(t)).normalized(); w = t.cross(up); f = i / (N - 1) * (len(r) - 1); k = int(min(len(r) - 2, f)); q = r[k] + (r[k + 1] - r[k]) * (f - k); R.append([b.verts.new(p + (up * math.cos(a) + w * math.sin(a) * sq) * q) for a in [j / n * math.tau for j in range(n)]])
    for A, B in zip(R, R[1:]): [b.faces.new((A[k], A[(k + 1) % n], B[(k + 1) % n], B[k])) for k in range(n)]
    b.faces.new(R[0]); b.faces.new(R[-1]); return put(b, col, M_, bone)
def feather(p, d, L, w, col, nn, th=.05, M_=Matrix(), bone=None):
    p, d, nn = V(p), V(d).normalized(), V(nn).normalized(); s = d.cross(nn).normalized(); b = bmesh.new(); out = ((0, .55), (.35, .95), (.78, .95), (1, 0)); ring = [p + d * L * t + s * w * k for t, k in out] + [p + d * L * t - s * w * k for t, k in out[-2::-1]]; top = [b.verts.new(q + nn * th) for q in ring]; bot = [b.verts.new(q - nn * th) for q in ring]; n = len(ring); b.faces.new(top); b.faces.new(bot[::-1]); [b.faces.new((top[i], bot[i], bot[(i + 1) % n], top[(i + 1) % n])) for i in range(n)]; return put(b, col, M_, bone)
# ================================================================ the heron: 15 m from wingtip to wingtip, 9 m from beak to toes
NECK = [(0, 1.2, .15), (0, 2.0, .0), (0, 2.35, .75), (0, 1.9, 1.55), (0, 2.15, 2.35), (0, 2.85, 2.62)]
def heron_parts():
    at('body'); ball((0, -.2, 0), (1.15, 2.1, 1.05), 'blue', u=22, v=14); ball((0, .35, -.25), (.95, 1.45, .95), 'white', u=20, v=12); tube(spl(NECK, 5), [.72, .52, .42, .36, .34, .40], 'white', n=14, bone='NECK')
    for k in range(9): a = (k - 4) * .17; feather((math.sin(a) * .55, 1.55 + .1 * math.cos(a), .05), (math.sin(a) * .6, .25, -1), 1.25 - abs(k - 4) * .10, .13, 'white' if k % 2 else 'sky', (0, 1, .3), .03)
    at('head'); H = T((0, 3.05, 2.68)) @ RX(-14); ball((0, 0, 0), (.52, .72, .47), 'white', H, u=18, v=12)
    for s in (1, -1):
        ball((s * .36, .20, .12), (.20, .24, .21), 'yellow', H); ball((s * .47, .30, .12), (.09, .12, .12), 'dark', H, u=10, v=7); ball((s * .52, .38, .18), (.035, .035, .04), 'pure', H, u=6, v=5); tube(spl([(s * .16, .58, .33), (s * .36, .42, .36), (s * .52, .05, .34), (s * .46, -.6, .42), (s * .36, -1.1, .52)], 3), [.05, .13, .15, .13, .05], 'ink', H, 8)
        for k in range(2): tube(spl([(s * .18, -.55, .28), (s * (.30 + .1 * k), -1.3, .55 + .2 * k), (s * (.22 + .15 * k), -2.1, .42 + .42 * k)], 4), [.07, .09, .02], 'ink', H, 6)
    tube([(0, .5, .10), (0, 1.3, .13), (0, 3.0, .02)], [.27, .21, .015], 'beak', H, 10, .85); at('jaw'); tube([(0, .45, -.10), (0, 1.3, -.12), (0, 2.75, -.04)], [.24, .17, .012], 'beak2', H, 10, .75); ball((0, .70, -.01), (.15, .42, .08), 'mouth', H, u=10, v=6)
    J = {}
    for s, sd in ((1, 'p'), (-1, 'n')):
        A = V((s * .75, .55, .45)); f = math.radians(10); E = A + V((s * 3.1 * math.cos(f), .55, 3.1 * math.sin(f))); W = E + V((s * 3.0, -.55, .05)); J[sd] = (A, E, W); tube(spl([A, E, W], 5), [.50, .42, .34, .22], 'blue', n=10, bone='WING' + sd); pts = spl([A, E, W], 9); m = len(pts); nn = V((-s * math.sin(f * .6), 0, math.cos(f * .6)))
        for i, p in enumerate(pts):
            t = i / (m - 1); b = 'wing_' + sd if t < .5 else 'tip_' + sd; e = max(0, (t - .45) / .55) ** 1.6; feather(p + V((0, -.1, -.10)), (s * (.06 + .95 * e), -1 + .55 * max(0, (t - .6) / .4), -.10), 2.5 + .5 * math.sin(t * 3) + .9 * max(0, t - .6), .27, 'ink' if t > .42 else 'navy', nn, bone=b); feather(p + V((0, .05, .02)), (s * (.05 + .75 * e), -1 + .35 * max(0, (t - .6) / .4), -.04), 1.45, .25, 'blue', nn, bone=b); feather(p + V((0, .12, .12)), (s * (.05 + .6 * e), -1, 0), .80, .23, 'sky', nn, bone=b)
        at('leg_' + sd); tube(spl([(s * .35, -1.5, -.5), (s * .42, -2.7, -.75), (s * .40, -4.3, -.62)], 4), [.20, .12, .10], 'beak', n=8); [tube([(s * .40, -4.3, -.62), (s * .40 + k * .22, -4.9, -.70), (s * .40 + k * .30, -5.4, -.86)], [.09, .07, .02], 'beak', n=6) for k in (-1, 0, 1)]
    at('tail'); [feather((0, -1.9, .1), ((k - 2) * .20, -1, 0), 1.5, .24, 'navy', (0, 0, 1)) for k in range(5)]; return J
def finish(name, rig, B, turn=180, smooth=50):
    """All parts on one skeleton; NECK and WING tubes bend smoothly, the rest is rigid."""
    Q = RZ(turn); B = [(n, tuple(Q @ V(a)), tuple(Q @ V(b)), p) for n, a, b, p in B]; arm = K.make_armature(rig, B); objs = []
    for o, b in PARTS:
        o.data.transform(Q)
        if b == 'NECK': K.skin(o, arm, candidates=lambda p: ['body', 'neck1', 'neck2', 'neck3', 'neck4', 'head'], falloff=3)
        elif b.startswith('WING'): K.skin(o, arm, candidates=lambda p, s=b[-1]: ['wing_' + s, 'tip_' + s], falloff=5)
        else: K.skin(o, arm, rigid=b)
        objs.append(o)
    me = K.join(objs, name); K.bind(me, arm); dress(me, smooth); return arm, me
def dress(me, smooth):
    me.data.materials.clear(); me.data.materials.append(bpy.data.materials.new('HeronPalette')); [setattr(p, 'use_smooth', True) for p in me.data.polygons]; me.data.set_sharp_from_angle(angle=math.radians(smooth))
S = lambda f, n, k=1, o=0: math.sin(math.tau * k * f / n + o)
def heron(out):
    reset(); PARTS.clear(); J = heron_parts(); N = [V(p) for p in NECK]; B = [('root', (0, 0, 0), (0, .5, 0), None), ('body', (0, -.8, 0), (0, .8, 0), 'root'), ('neck1', N[0], N[1], 'body'), ('neck2', N[1], N[2], 'neck1'), ('neck3', N[2], N[3], 'neck2'), ('neck4', N[3], N[4], 'neck3'), ('head', N[4], (0, 3.05, 2.68), 'neck4'), ('jaw', (0, 3.35, 2.52), (0, 5.5, 2.0), 'head'), ('tail', (0, -1.8, .1), (0, -3.2, .1), 'body')]
    for s, sd in ((1, 'p'), (-1, 'n')): A, E, W = J[sd]; B += [('wing_' + sd, A, E, 'body'), ('tip_' + sd, E, W, 'wing_' + sd), ('leg_' + sd, (s * .35, -1.4, -.5), (s * .4, -4.3, -.62), 'body')]
    arm, me = finish('Heron', 'HeronRig', [(n, tuple(a), tuple(b), p) for n, a, b, p in B]); ALL = [b[0] for b in B if b[0] != 'root']
    # after the turn he faces -y: + about X lowers the beak, his p side is at -x
    def P(flap=0, tip=0, n=(0, 0, 0, 0), h=0, jaw=0, body=0, roll=0, yaw=0, legs=0, up=0, tail=0, twist=0, ny=(0, 0, 0, 0), fold=0):
        o = {b: ('w', 0, 0, 0) for b in ALL}; o['root'] = ('loc', 0, 0, 0); o['body'] = ('w', body, roll, yaw); o['wing_p'], o['wing_n'] = ('w', 0, flap, -fold), ('w', 0, -flap, fold); o['tip_p'], o['tip_n'] = ('w', 0, tip, 0), ('w', 0, -tip, 0); o['jaw'] = ('w', jaw, 0, 0); o['head'] = ('w', h, 0, twist); o['tail'] = ('w', tail, 0, 0); o['leg_p'] = o['leg_n'] = ('w', legs, 0, 0)
        for i in range(4): o['neck%d' % (i + 1)] = ('w', n[i], 0, ny[i])
        return o
    A = lambda name, L, ks, loop=True: K.action(arm, name, L, ks, loop)
    A('Fly', 32, {f: P(flap=26 * S(f, 32), tip=22 * S(f, 32, 1, -1.0), n=(2 * S(f, 32, 1, 1), 0, 0, -2 * S(f, 32, 1, 1)), body=2.5 * S(f, 32, 1, 1.6), tail=5 * S(f, 32, 1, 2), legs=2 * S(f, 32)) for f in range(0, 33, 4)})
    A('Glide', 60, {f: P(flap=8 + 2 * S(f, 60), tip=6 + 3 * S(f, 60, 1, 1), h=2 * S(f, 60, 1, 2)) for f in range(0, 61, 10)})
    bk = dict(n=(-28, -34, 22, 24), h=10); fw = dict(n=(30, 62, -48, -42), h=2)          # neck pulled back; neck shot out straight
    A('Stab', 40, {0: P(), 8: P(flap=20, tip=10, jaw=0, **bk), 20: P(flap=24, tip=12, jaw=6, **bk), 24: P(flap=-6, tip=-8, jaw=30, **fw), 28: P(flap=-8, tip=-6, jaw=0, **fw), 40: P()}, False)
    A('Stuck', 24, {f: P(flap=30 + 24 * S(f, 24, 3), tip=14 * S(f, 24, 3, -1), body=-10 + 6 * S(f, 24, 2), yaw=7 * S(f, 24, 1), legs=26 * S(f, 24, 2), n=(24, 52, -40, -36), h=2) for f in range(0, 25, 2)})
    A('Climb', 24, {f: P(flap=36 * S(f, 24), tip=26 * S(f, 24, 1, -1), body=-34, n=(10, 10, -5, 0), h=12) for f in range(0, 25, 3)})
    A('Dive', 30, {f: P(flap=-6, tip=-62, body=52 + 1.5 * S(f, 30, 3), n=(26, 54, -44, -38), h=2, legs=-8 + 2 * S(f, 30, 2)) for f in range(0, 31, 5)})
    A('Chase', 20, {f: P(flap=20 * S(f, 20), tip=20 * S(f, 20, 1, -1), n=(12 + 4 * S(f, 20), 26, -20, -16), h=2, jaw=12 + 12 * S(f, 20, 2)) for f in range(0, 21, 2)})
    A('Hit', 18, {0: P(), 4: P(flap=34, tip=30, body=-16, jaw=34, n=(-22, -20, -6, 8), h=-16), 18: P()}, False)
    A('Knot', 40, {f: P(flap=14 + 10 * S(f, 40, 4), tip=16 * S(f, 40, 4, 1), n=(20, 60, 78, 62), ny=(0, 34, 40, 26), h=30, twist=20 * S(f, 40, 2), jaw=10 + 8 * S(f, 40, 5), legs=20 * S(f, 40, 3)) for f in range(0, 41, 2)})
    A('Faint', 50, {0: P(jaw=38, n=(-10, -10, 0, 0), h=-14), 12: P(flap=40, tip=30, jaw=40, body=-22, n=(-26, -30, -10, 0), h=-20), 30: P(flap=-34, tip=-30, roll=30, body=10, n=(30, 40, 10, 20), h=30, jaw=22), 50: P(flap=-46, tip=-34, roll=70, body=20, n=(40, 50, 14, 24), h=34, jaw=26)}, False)
    A('Sad', 60, {f: P(flap=-14, tip=-4, fold=74, body=-24, n=(34, 24, 22, 20), h=22 + 3 * S(f, 60, 4), jaw=4 + 3 * S(f, 60, 4), legs=-62, tail=20) for f in range(0, 61, 5)})
    K.export_fbx(os.path.join(out, 'HeronLite.fbx'), arm, me); print('HERON', K.tri_count([me]), [round(v, 2) for v in me.dimensions])
# ================================================================ a baby frog, .55 m across so he reads on a phone; the belly touches z 0
def baby(out, c):
    reset(); PARTS.clear(); c2 = c + '2'; at('body'); ball((0, 0, .20), (.25, .24, .20), c, u=18, v=12); ball((0, .07, .15), (.20, .19, .14), 'belly', u=14, v=10)
    for x, y, z, r in ((.10, -.17, .27, .035), (-.06, -.205, .22, .045), (.0, -.12, .365, .035), (-.15, -.11, .29, .028)): ball((x, y, z), (r, r, r * .7), c2, u=8, v=6)
    for s in (1, -1): ball((s * .13, .10, .38), (.095, .09, .10), c, u=14, v=9); ball((s * .135, .155, .395), (.070, .055, .075), 'pure', u=12, v=8); ball((s * .128, .200, .395), (.036, .022, .045), 'dark', u=10, v=7); ball((s * .128 - .012, .219, .415), (.012, .008, .013), 'pure', u=6, v=4)
    at('lip'); tube(spl([(-.13, .215, .235), (-.06, .243, .20), (.06, .243, .20), (.13, .215, .235)], 4), [.007, .012, .007], 'smile', n=5)
    at('mouth'); ball((0, .11, .205), (.125, .10, .085), 'mouth', u=14, v=9); ball((0, .15, .165), (.08, .075, .035), 'tongue', u=10, v=6)          # slides out of his face for the croak
    at('sac'); ball((0, .10, .12), (.13, .10, .10), 'belly', u=14, v=9)          # the bubble at his throat
    for s, sd in ((1, 'p'), (-1, 'n')):
        at('leg_' + sd); ball((s * .27, -.04, .10), (.10, .16, .10), c, u=12, v=8); ball((s * .30, .13, .03), (.07, .11, .03), c, u=10, v=6)
        at('arm_' + sd); tube([(s * .17, .13, .14), (s * .22, .20, .09), (s * .22, .22, .04)], [.045, .042, .038], c, n=8); ball((s * .23, .25, .03), (.055, .055, .028), c, u=10, v=6)
    B = [('root', (0, 0, 0), (0, 0, .1), None), ('body', (0, 0, .05), (0, 0, .40), 'root'), ('mouth', (0, .10, .20), (0, .24, .20), 'body'), ('sac', (0, .08, .12), (0, .22, .12), 'body'), ('lip', (0, .12, .21), (0, .24, .21), 'body')]
    for s, sd in ((1, 'p'), (-1, 'n')): B += [('leg_' + sd, (s * .22, -.05, .12), (s * .30, .13, .03), 'body'), ('shoulder_' + sd, (s * .10, .08, .16), (s * .16, .11, .16), 'body'), ('arm_' + sd, (s * .16, .11, .16), (s * .22, .24, .03), 'shoulder_' + sd)]
    arm, me = finish('FrogBaby' + c, 'FrogBabyRig', B, smooth=70); ALL = [b[0] for b in B]
    inv = arm.data.bones; loc = lambda b, v: ('loc', *(inv[b].matrix_local.to_3x3().inverted() @ V(v))); fw = lambda b, d: loc(b, (0, -d, 0))[1:]
    def P(body=(0, 0, 0), y=0, arms=(0, 0, 0), legs=(0, 0, 0), open_=0, sac=0, arm2=None, reach=(0, 0, 0), reach2=None):
        o = {b: ('w', 0, 0, 0) for b in ALL}; o['root'] = ('loc', 0, y, 0); o['body'] = ('w', *body); a2 = arm2 or arms; o['arm_p'], o['arm_n'] = ('w', arms[0], -arms[1], -arms[2]), ('w', a2[0], a2[1], a2[2]); o['leg_p'], o['leg_n'] = ('w', legs[0], -legs[1], -legs[2]), ('w', legs[0], legs[1], legs[2]); r2 = reach2 or reach; o['shoulder_p'], o['shoulder_n'] = loc('shoulder_p', reach), loc('shoulder_n', (-r2[0], r2[1], r2[2])); o['lip'] = ('loc', *fw('lip', -.08 * (open_ > .5))); o['mouth'] = ('loc', *fw('mouth', .075 * open_)); o['sac'] = ('loc', *fw('sac', .11 * sac)); return o
    A = lambda name, L, ks, loop=True: K.action(arm, name, L, ks, loop); HIDE = (-168, 4, 0); HR = (.098, -.175, .165); OFF = (.02, -.12, .05); UPA = (-168, 28, 0)
    A('Sit', 60, {f: P(body=(2 * S(f, 60, 2), 3 * S(f, 60), 0), sac=.35 + .35 * S(f, 60, 2)) for f in range(0, 61, 6)})
    A('Hiccup', 20, {0: P(), 4: P(body=(8, 0, 0), sac=.6), 7: P(body=(-14, 0, 0), y=.10, open_=1, arms=(-40, 30, 0)), 11: P(body=(5, 0, 0), open_=.3), 20: P()}, False)
    A('Cheer', 24, {f: P(body=(-6 + 4 * S(f, 24, 2), 9 * S(f, 24), 0), y=.025 + .025 * S(f, 24, 2), arms=(UPA[0] + 12 * S(f, 24, 2), UPA[1], 0), reach=(-.08, -.02, .17), open_=1) for f in range(0, 25, 3)})
    A('Hide', 30, {f: P(body=(12, 1.6 * S(f, 30, 5), 0), arms=HIDE, reach=HR, legs=(0, 0, -14)) for f in range(0, 31, 2)})
    A('Peek', 40, {0: P(body=(12, 0, 0), arms=HIDE, reach=HR), 12: P(body=(6, 0, 0), arms=HIDE, reach=HR, arm2=(-120, 20, 0), reach2=OFF), 28: P(body=(6, 0, 0), arms=HIDE, reach=HR, arm2=(-120, 20, 0), reach2=OFF), 34: P(body=(14, 0, 0), arms=HIDE, reach=HR), 40: P(body=(12, 0, 0), arms=HIDE, reach=HR)}, False)
    A('Croak', 36, {0: P(), 10: P(body=(-10, 0, 0), sac=1), 14: P(body=(10, 0, 0), sac=1, open_=1), 26: P(body=(8, 0, 0), sac=.8, open_=1), 36: P()}, False)
    A('Tumble', 24, {f: P(body=(-360 * f / 24, 0, 0), arms=(-90 + 30 * S(f, 24, 2), 40, 0), legs=(20 * S(f, 24, 2), 30, 40), open_=1) for f in range(0, 25, 2)})
    A('LeanLeft', 30, {f: P(body=(4, 22 + 2 * S(f, 30), 0)) for f in range(0, 31, 10)}); A('LeanRight', 30, {f: P(body=(4, -22 + 2 * S(f, 30), 0)) for f in range(0, 31, 10)})
    K.export_fbx(os.path.join(out, 'FrogBaby%s.fbx' % c), arm, me); return K.tri_count([me])
# ================================================================ things without bones (Unity: y up, faces +z as the other Realm models)
def prop(out, name, fn, smooth=50):
    reset(); PARTS.clear(); fn(); me = K.join([o for o, _ in PARTS], name); me.data.transform(RZ(180)); dress(me, smooth); bpy.ops.object.select_all(action='SELECT'); bpy.ops.export_scene.fbx(filepath=os.path.join(out, name + '.fbx'), use_selection=True, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE'); print(name, K.tri_count([me]), [round(v, 2) for v in me.dimensions])
def mosquito():          # faces +y here, .9 m long, middle at 0
    ball((0, .10, .03), (.13, .16, .14), 'mosq'); tube(spl([(0, 0, .03), (0, -.22, .02), (0, -.48, -.12)], 3), [.09, .10, .03], 'mosq2', n=8); [tube([(0, -.12 - .11 * k, .025 - .03 * k * k), (0, -.16 - .11 * k, .018 - .03 * k * k - .01)], [.105 - .008 * k, .103 - .008 * k], 'mosq', n=8) for k in range(3)]; ball((0, .29, .02), (.10, .10, .10), 'mosq'); tube([(0, .36, .0), (0, .62, -.10)], [.020, .004], 'needle', n=6)
    for s in (1, -1):
        ball((s * .075, .33, .06), (.075, .07, .08), 'pure', u=10, v=7); ball((s * .085, .385, .055), (.032, .022, .038), 'red', u=8, v=6); tube([(s * .04, .33, .13), (s * .10, .42, .24), (s * .15, .50, .25)], [.010, .008, .004], 'needle', n=4)
        for k in range(3): tube([(s * .07, .16 - .09 * k, -.06), (s * .24, .20 - .15 * k, -.02), (s * .30, .18 - .19 * k, -.26)], [.013, .012, .006], 'needle', n=4)
def mwing(): feather((0, 0, 0), (1, -.35, .12), .55, .10, 'mwing', (0, 0, 1), .004)
def dam():               # 22 m wide, 6 m high, the water behind it (-y); six holes for the pegs in front
    r = random.Random(5)
    for row in range(6):
        z = .5 + .92 * row; x = -11.5 + r.uniform(-1, 1)
        while x < 11: L = r.uniform(5, 8.5); a = r.uniform(-.25, .25); y = r.uniform(-.25, .25); tube([(x, y, z), (x + L / 2, y + .1, z + a / 2 + .06), (x + L, y, z + a)], [.52, .55, .50], 'log' if (row + int(x)) % 2 else 'log2', n=10); [ball((e, y, z + (a if e > x else 0)), (.06, .40, .40), 'cut', u=8, v=8) for e in (x, x + L)]; (r.random() < .5) and ball((x + L * .5, y + .12, z + a / 2 + .50), (1.2, .42, .14), 'moss', u=10, v=6); x += L - .3
    for x in (-8, -3, 3, 8): tube([(x, .75, -1), (x + r.uniform(-.4, .4), .72, 6.6)], [.34, .26], 'log2', n=9)
    for x in (-5.5, 0, 5.5): tube(spl([(x - 1.2, .72, 1.2), (x, .95, 2.0), (x + 1.2, .72, 1.2)], 4), [.09, .10, .09], 'rope', n=6)
def peg(): tube([(0, -.3, 0), (0, .55, 0)], [.26, .30], 'peg', n=10); ball((0, .60, 0), (.42, .16, .42), 'peg', u=12, v=7); tube([(0, .30, 0), (0, .42, 0)], [.37, .37], 'rope', n=10)
def tongue(): tube([(0, 0, 0), (0, .9, 0)], [.05, .04], 'tongue', n=7); ball((0, .95, 0), (.09, .09, .075), 'tongue', u=10, v=7)
if __name__ == '__main__':
    ch, env, res = sys.argv[1:4]; heron(ch); print('BABY', [baby(ch, c) for c in ('Green', 'Orange', 'Blue', 'Pink', 'Purple')]); prop(env, 'MosquitoBody', mosquito); prop(env, 'MosquitoWing', mwing); prop(env, 'LogDam', dam, 45); prop(env, 'DamPeg', peg); prop(env, 'FrogTongue', tongue)
    rows = [], []
    for i in range(64): c = [int(COL[NAMES[i]][k:k + 2], 16) for k in (1, 3, 5)] if i < len(NAMES) else [0, 0, 0]; g = GLOW.get(NAMES[i], 0) if i < len(NAMES) else 0; rows[0].extend(c + [255]); rows[1].extend([int(v * g) for v in c] + [255])
    open(os.path.join(res, 'HeronPalette.bytes'), 'wb').write(bytes(rows[0] + rows[1])); print(len(NAMES), 'colours')
