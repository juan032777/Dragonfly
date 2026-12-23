# The mystic fox (P, Dec 22-23): only out at night in the open worlds. Look waiting for P's OK. Faces Blender -Y, about 1.0 tall at the ears' tips.
# Usage: python3 rig_fox.py <folder>   writes MysticFox.fbx and MysticFox_Materials.json. One quiet colour family: moonlit ink and silver, with pale gold light.
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix
from kit import reset, mat
from rig_common import *
import rig_grey as G, rig_flex_d as F
from rig_grey import egg, limb, hoop, rings
from rig_flex_d import loft, cord
V = Vector; MM = {}
COL = {'fur': '#3a4566', 'fur2': '#54628a', 'ink': '#1a2036', 'silver': '#dfe6f2', 'glow': '#ffe9a8', 'eye': '#ffd873', 'dark': '#07090f', 'moon': '#ffefc4', 'wisp': '#bcd3ff', 'white': '#ffffff', 'leaf': '#6f9a72'}
def M(n):
    if n not in MM:
        c = COL[n]
        if n in ('glow', 'moon'): m = mat(n, c, rough=.3, emit={'glow': '#ffd56b', 'moon': '#ffdf9a'}[n], emit_str={'glow': 1.4, 'moon': .62}[n], coat=0)
        elif n == 'eye': m = mat(n, c, rough=.08, emit='#ffc23d', emit_str=1.0, coat=.5)
        elif n == 'white': m = mat(n, c, rough=.2, emit=c, emit_str=1.2, coat=0)
        elif n == 'wisp': m = mat(n, c, rough=.4, emit='#8fb4ff', emit_str=.75, coat=0); m.node_tree.nodes['Principled BSDF'].inputs['Alpha'].default_value = .50
        elif n == 'dark': m = mat(n, c, rough=.15, coat=.6)
        else: m = mat(n, c, rough=.62, coat=0)
        MM[n] = m
    return MM[n]
def cat(P, t):
    n = len(P) - 1; t = max(0, min(.99999, t)) * n; i = int(t); u = t - i; a, b, c, d = P[max(0, i - 1)], P[i], P[i + 1], P[min(n, i + 2)]
    return .5 * ((2 * b) + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u * u + (3 * b - a - 3 * c + d) * u ** 3)
def tube(name, secs, m, bone, n=14, smooth=True, cap=True):
    """secs: (centre, half width, half height, tangent)."""
    bm = bmesh.new(); R = []
    for c, w, h, t in secs:
        t = V(t).normalized(); s = t.cross(V((0, 0, 1))); s = s.normalized() if s.length > .05 else V((1, 0, 0)); u = s.cross(t); R.append([bm.verts.new(V(c) + s * math.cos(a) * w + u * math.sin(a) * h) for a in [math.tau * k / n for k in range(n)]])
    for A, B in zip(R, R[1:]):
        for k in range(n): bm.faces.new((A[k], A[(k + 1) % n], B[(k + 1) % n], B[k]))
    if cap: bm.faces.new(R[0][::-1]); bm.faces.new(R[-1])
    return G.put(name, bm, m, bone, smooth)
def tuft(name, b, d, L, w, m, bone, n_=(0, 0, 1), curl=(0, 0, 0)):
    """One pointed lock of fur: a flat leaf with a ridge."""
    b, d, nn, cu = V(b), V(d).normalized(), V(n_).normalized(), V(curl); s = d.cross(nn).normalized(); nn = s.cross(d); C = lambda t: b + d * L * t + cu * L * t * t
    bm = bmesh.new(); W = ((0, .55), (.28, 1), (.62, .72)); rows = [[bm.verts.new(C(t) - s * w * k), bm.verts.new(C(t) + nn * w * .42 * k), bm.verts.new(C(t) + s * w * k), bm.verts.new(C(t) - nn * w * .25 * k)] for t, k in W]; tip = bm.verts.new(C(1))
    for A, B in zip(rows, rows[1:]):
        for k in range(4): bm.faces.new((A[k], A[(k + 1) % 4], B[(k + 1) % 4], B[k]))
    for k in range(4): bm.faces.new((rows[-1][k], rows[-1][(k + 1) % 4], tip))
    bm.faces.new(rows[0][::-1]); return G.put(name, bm, m, bone, False)
TAILS = [[V(p) + V((0, -.095, .02)) for p in P] for P in (((0, .40, .50), (0, .60, .60), (0, .82, .86), (.02, .90, 1.18), (0, .78, 1.46), (-.02, .56, 1.60)),
                                      ((.03, .40, .48), (.14, .60, .54), (.36, .80, .72), (.54, .88, .98), (.60, .78, 1.24), (.52, .60, 1.40)),
                                      ((-.03, .40, .48), (-.14, .60, .54), (-.36, .80, .72), (-.54, .88, .98), (-.60, .78, 1.24), (-.52, .60, 1.40)))]
def build():
    import random; rnd = random.Random(5)
    MM.clear(); G.PARTS.clear(); G.M = M
    # body: slim, deep chest, tucked waist
    B = (((0, .355, .540), .050, .060), ((0, .300, .545), .098, .112), ((0, .190, .540), .100, .108), ((0, .060, .535), .088, .100), ((0, -.080, .525), .108, .142), ((0, -.220, .550), .112, .164), ((0, -.325, .615), .088, .130), ((0, -.400, .700), .070, .092), ((0, -.44, .775), .062, .074))
    C = [V(c) for c, *_ in B]; tube('soft_body', [(c, w, h, (V(B[min(i + 1, 8)][0]) - V(B[max(0, i - 1)][0]))) for i, (c, w, h) in enumerate(B)], 'fur', 'body', 20)
    ax = V((0, -.42, .91)).normalized(); fu = V((0, -.91, -.42)).normalized()                              # around the neck; fu = down the front of the chest
    for row, (c, R_, n, L) in enumerate(((V((0, -.300, .625)), .130, 25, .200), (V((0, -.345, .672)), .112, 23, .185), (V((0, -.385, .715)), .092, 21, .165), (V((0, -.415, .752)), .076, 17, .130))):
        for k in range(n):
            a = math.tau * (k + .5 * (row % 2)) / n; r = V((math.sin(a) * .92, 0, 0)) + fu * math.cos(a); fr = math.cos(a); d = -ax * .95 + r * .42 + V((0, .30 * (1 - fr) * .5, -.25 * max(0, fr))); tuft('ruff', c + r * R_, d, L * (1 + .35 * max(0, fr)) * (.9 + .2 * rnd.random()), .042, 'silver' if fr > .30 else ('fur2' if (k + row) % 2 else 'fur'), 'body' if row < 2 else 'neck', r, r * .10)
    for k in range(9): x = -.044 + .011 * k; tuft('bib', V((x, -.330 - .010 * (k % 2), .500)), (x * 2.0, -.12, -1), .165 - abs(x) * 1.1, .030, 'silver', 'body', (x * 4, -1, 0), (0, .10, 0))
    for k in range(9): y = -.31 + .070 * k; tuft('spine', (0, y, .735 - .042 * min(2, k) - .004 * k), (0, .85, .42), .125, .032, 'ink' if k % 2 else 'fur2', 'body', (0, -.4, 1))
    for k in range(10): s = -1 if k % 2 else 1; tuft('belly', (s * .035, -.18 + .048 * k, .388 + .012 * k), (s * .15, .7, -.55), .095, .026, 'silver', 'body', (0, 0, -1))
    # crescent moon and star freckles on her flanks
    for s in (-1, 1):
        c = V((s * .104, .205, .585)); ring = lambda r, x0, a0, a1, n: [c + V((s * .012 - s * .02 * abs(math.cos(a)) * 0, math.cos(a) * r + x0, math.sin(a) * r)) for a in [math.radians(a0 + (a1 - a0) * i / n) for i in range(n + 1)]]
        O_, I_ = ring(.050, 0, 60, 300, 12), ring(.041, .024, 78, 282, 12); bm = bmesh.new(); vo, vi = [bm.verts.new(p) for p in O_], [bm.verts.new(p) for p in I_]
        for i in range(12): bm.faces.new((vo[i], vo[i + 1], vi[i + 1], vi[i]))
        bmesh.ops.solidify(bm, geom=list(bm.faces), thickness=.012); G.put('crescent', bm, 'moon', 'body', False)
        for y, z, r in ((.110, .615, .0085), (.050, .585, .0060), (.005, .620, .0095), (-.055, .580, .0065), (-.110, .630, .0085)): q = .094 + .016 * (y < 0); egg('star', (s * (q - .25 * abs(z - .53) ** 1.3), y, z), (.005, r, r), 'glow', 'body', u=8, v=6)
    # head: long fine muzzle, silver cheeks, huge ears
    H = V((0, -.490, .845)); n0 = len(G.PARTS)
    tube('skull', [((0, .115, .005), .030, .030, (0, -1, 0)), ((0, .090, .010), .078, .072, (0, -1, 0)), ((0, .035, .014), .108, .096, (0, -1, 0)), ((0, -.025, .006), .102, .088, (0, -1, 0)), ((0, -.080, -.014), .070, .062, (0, -1, 0)), ((0, -.130, -.030), .042, .042, (0, -1, 0)), ((0, -.180, -.040), .027, .029, (0, -1, 0)), ((0, -.212, -.044), .017, .018, (0, -1, 0))], 'fur', 'head', 18)
    tube('jaw', [((0, -.020, -.052), .070, .032, (0, -1, 0)), ((0, -.080, -.058), .052, .026, (0, -1, 0)), ((0, -.140, -.062), .030, .020, (0, -1, 0)), ((0, -.196, -.061), .014, .012, (0, -1, 0))], 'silver', 'jaw', 14)
    egg('nose', (0, -.218, -.034), (.0165, .013, .012), 'dark', 'head', u=12, v=8); cord('mouth', [V((-.046, -.105, -.052)), V((-.022, -.168, -.055)), V((0, -.206, -.052)), V((.022, -.168, -.055)), V((.046, -.105, -.052))], [.0012, .0028, .0030, .0028, .0012], 'dark', 'head', n=5)
    loft('blaze', [[V((x * k, y - e, z + e * .8)) for x, y, z in ((0, -.196, -.018), (.013, -.140, .010), (.017, -.075, .046), (.010, -.020, .090), (0, .012, .108), (-.010, -.020, .090), (-.017, -.075, .046), (-.013, -.140, .010))] for e, k in ((-.004, 1), (.004, .8))], 'silver', 'head', 0)
    egg('moonmark', (0, -.047, .082), (.0085, .010, .013), 'moon', 'head', u=10, v=8)
    for s in (-1, 1):
        for k, (y, z, dz, L) in enumerate(((-.052, -.030, -.40, .115), (-.022, -.012, -.22, .135), (.006, .010, -.04, .130), (-.040, -.052, -.66, .100))): tuft('cheek', (s * .078, y, z), (s * .86, .52, dz), L, .032, 'silver' if k != 2 else 'fur2', 'head', (s * .5, -.8, .3))
        rot = Matrix.Rotation(math.radians(s * 34), 3, 'Z') @ Matrix.Rotation(math.radians(s * -20), 3, 'Y'); X = Matrix.Translation((s * .061, -.074, .020)) @ rot.to_4x4(); P = lambda x, y, z: X @ V((x, y, z))
        egg('eyerim', P(0, .003, 0), (.0410, .015, .0275), 'ink', 'head', rot=rot, u=16, v=10); egg('eye', P(0, -.002, 0), (.0335, .015, .0225), 'eye', 'head', rot=rot, u=16, v=10); egg('pupil', P(0, -.0118, 0), (.0100, .0070, .0185), 'dark', 'head', rot=rot, u=10, v=8); egg('glint', P(-.008, -.0175, .009), (.0060, .0030, .0070), 'white', 'head', rot=rot, u=8, v=6)
        cord('eyeline', [P(-s * .043, -.004, -.012), P(-s * .018, -.014, .020), P(s * .018, -.011, .025), P(s * .046, .006, .020), P(s * .078, .034, .034)], [.0015, .0052, .0056, .0042, .001], 'ink', 'head', n=6)
        for k in range(2): egg('browlight', (s * (.038 + .026 * k), -.052 + .016 * k, .074 - .003 * k), (.0060 - .0012 * k, .005, .0075 - .0015 * k), 'glow', 'head', u=8, v=6)
        b, t = V((s * .066, .026, .076)), V((s * .142, .050, .288)); out_ = V((s * .85, .10, -.28)).normalized()  # ears
        e = [b + V((s * -.044, -.010, -.004)), b + V((s * -.030, -.022, .110)), t, b + V((s * .072, .008, .098)), b + V((s * .056, .010, -.022)), b + V((s * .004, .038, -.020))]; f_ = V((0, -.020, 0)); loft('ear', [e, [p + V((0, .030, 0)) if i not in (2,) else p + V((0, .004, 0)) for i, p in enumerate(e)]], 'fur', 'ear_' + ('p' if s > 0 else 'n'), .003)
        loft('earin', [[b + V((s * -.026, -.022, .012)), b + V((s * -.014, -.030, .110)), t + V((s * -.006, -.008, -.034)), b + V((s * .050, -.004, .094)), b + V((s * .036, -.006, .000))], [b + V((s * -.018, -.026, .022)), b + V((s * -.006, -.033, .104)), t + V((s * -.008, -.010, -.060)), b + V((s * .040, -.009, .090)), b + V((s * .028, -.011, .012))]], 'silver', 'ear_' + ('p' if s > 0 else 'n'), 0)
        tuft('eartip', t + V((0, .002, -.045)), t - b, .105, .017, 'ink', 'ear_' + ('p' if s > 0 else 'n'), (0, -1, 0))
        for k in range(3): tuft('earfluff', b + V((s * (-.018 + .020 * k), -.026, .000)), (s * (.10 + .12 * k), -.18, 1), .085 - .012 * k, .012, 'white' if False else 'silver', 'ear_' + ('p' if s > 0 else 'n'), (0, -1, 0))
    for o, b in G.PARTS[n0:]: o.data.transform(Matrix.Translation(H) @ Matrix.Scale(1.14, 4))
    # legs: fine, ink-dark socks, glowing toe marks. One front paw lifted.
    LG = {'fp': ((.072, -.255, .520), (.080, -.235, .330), (.080, -.262, .165), (.080, -.262, .050)), 'fn': ((-.072, -.255, .520), (-.082, -.330, .365), (-.080, -.420, .285), (-.078, -.408, .195)), 'bp': ((.074, .235, .510), (.092, .130, .335), (.088, .300, .205), (.088, .262, .050)), 'bn': ((-.074, .250, .510), (-.092, .175, .335), (-.088, .350, .210), (-.088, .325, .050))}
    for k, (a, b, c, d) in LG.items():
        a, b, c, d = V(a), V(b), V(c), V(d); hind = k[0] == 'b'; sx_ = 1 if a.x > 0 else -1; egg('haunch', a + V((-.012 * sx_, .010 if hind else .005, -.010)), (.064, .112, .128) if hind else (.054, .082, .125), 'fur', 'up_' + k, rot=Matrix.Rotation(math.radians(-24 if hind else 14), 3, 'X'), u=18, v=12);  egg('knee', b, (.036 if hind else .033,) * 3, 'fur', 'lo_' + k, u=12, v=8); egg('hockball', c, (.026, .026, .028), 'fur', 'ft_' + k, u=12, v=8); limb('thigh', a, b, .084 if hind else .060, .040 if hind else .035, 'fur', 'up_' + k, n=14); limb('shin', b, c, .038 if hind else .034, .024, 'fur', 'lo_' + k, n=12); limb('cannon', c, d + V((0, 0, .0)), .0245, .022, 'ink', 'ft_' + k, n=12); fw = V((0, -1, 0)) if k != 'fn' else V((0, -.55, -.85)).normalized(); egg('paw', d + fw * .020 - V((0, 0, .022 if k != 'fn' else 0)), (.031, .046, .026), 'ink', 'ft_' + k, rot=(Matrix.Rotation(math.radians(55), 3, 'X') if k == 'fn' else None), u=14, v=10)
        sx = 1 if a.x > 0 else -1; up = V((0, 0, 1)) if k != 'fn' else V((0, -.85, .5))
        for q in (-1, 0, 1): egg('toe', d + fw * .056 + V((q * .017, 0, 0)) - V((0, 0, .026 if k != 'fn' else 0)), (.0105, .013, .012), 'ink', 'ft_' + k, u=8, v=6)
        for r in range(2): hoop('sockring', c.lerp(d, .30 + .22 * r), (d - c), .0255, .0036, 'glow', 'ft_' + k, n=14)
        for q in range(3): tuft('legtuft', a.lerp(b, .45 + .24 * q) + V((sx * .012, .030, 0)), (sx * .12, .55, -.85), .085 - .012 * q, .024, 'fur2' if q % 2 else 'fur', 'up_' + k, (sx, .3, .2))
        tuft('hock', c + V((0, .016, .02)), (0, .55, -.8), .062, .015, 'ink', 'lo_' + k, (0, 1, .3))
    # three tails like smoke: ink at the root, silver, then light
    for i, P in enumerate(TAILS):
        N = 15; R = lambda t: (.030 + .092 * math.sin(math.pi * min(1, t * .92 + .04)) ** .9) * (1 if i == 0 else .82) * (1 - .55 * max(0, (t - .6) / .4)); secs = []
        for j in range(N + 1): t = j / N * .93; secs.append((cat(P, t), R(t) * .74, R(t) * .74, cat(P, min(1, t + .03)) - cat(P, max(0, t - .03))))
        for lo, hi, m in ((0, 6, 'ink'), (6, 11, 'fur2'), (11, N, 'silver')): tube('soft_tail%d' % i, secs[lo:hi + 1], m, 't%d' % i, 12)
        for j in range(84):                                                                                # locks along the tail, longer toward the tip
            t = .07 + .87 * (j / 83); a = j * 2.399; c, d = cat(P, t), (cat(P, min(1, t + .03)) - cat(P, max(0, t - .03))).normalized(); s = d.cross(V((1, 0, .01))).normalized(); u = s.cross(d); nn = s * math.cos(a) + u * math.sin(a); m = ('ink' if t < .30 else 'fur' if t < .40 else 'fur2' if t < .54 else 'silver' if t < .82 else 'moon')
            tuft('lock', c + nn * R(t) * .66, d * 1.0 + nn * .30, .20 + .06 * t, .050 * (1 - .25 * t), m, 't%d_%d' % (i, 1 + int(t * 2.999)), nn)
        tip = cat(P, .95); d = (cat(P, 1) - cat(P, .92)).normalized(); [tuft('tip', tip, d + V((.22 * math.cos(q), .22 * math.sin(q), .1)), .25, .034, 'moon' if q_ % 2 else 'wisp', 't%d_3' % i, (math.cos(q), math.sin(q), .1)) for q_, q in enumerate([math.tau * z / 6 for z in range(6)])]
        egg('ember', cat(P, 1) + d * .18, (.018,) * 3, 'moon', 't%d_3' % i, u=10, v=8)
    J = [('root', (0, 0, 0), (0, 0, .15), None), ('body', (0, .32, .54), (0, -.28, .57), 'root'), ('neck', (0, -.30, .60), (0, -.44, .79), 'body'), ('head', (0, -.44, .82), (0, -.70, .80), 'neck'), ('jaw', (0, -.50, .795), (0, -.70, .775), 'head')]
    for s, sd in ((1, 'p'), (-1, 'n')): J.append(('ear_' + sd, tuple(H + V((s * .066, .026, .076)) * 1.14), tuple(H + V((s * .150, .050, .318)) * 1.14), 'head'))
    for k, (a, b, c, d) in LG.items(): J += [('up_' + k, a, b, 'body'), ('lo_' + k, b, c, 'up_' + k), ('ft_' + k, c, d, 'lo_' + k)]
    for i, P in enumerate(TAILS):
        for j in range(3): J.append(('t%d_%d' % (i, j + 1), tuple(cat(P, j / 3)), tuple(cat(P, (j + 1) / 3)), 'body' if j == 0 else 't%d_%d' % (i, j)))
    arm = make_armature('FoxRig', J)
    for o, b in G.PARTS:
        k = o.name.split('.')[0]
        if k == 'soft_body': skin(o, arm, candidates=lambda p: ['body', 'neck'])
        elif k.startswith('soft_tail'): skin(o, arm, candidates=lambda p, i=k[-1]: ['t%s_%d' % (i, j) for j in (1, 2, 3)])
        else: skin(o, arm, rigid=b)
    mesh = join([o for o, _ in G.PARTS], 'MysticFox'); bind(mesh, arm)
    for m in mesh.data.materials: m.name = 'Fox_' + m.name.split('.')[0]
    return arm, mesh

def fox_actions(arm):
    T = math.tau
    def base(p, amp=1, **k):
        o = {'root': ('loc', 0, 0, 0), 'body': ('w', 0, 0, 0), 'neck': ('w', 0, 0, 0), 'head': ('w', 0, 0, 0), 'jaw': ('w', 0, 0, 0), 'ear_p': ('w', 0, 0, 0), 'ear_n': ('w', 0, 0, 0)}
        for i in range(3):
            for j in range(1, 4): o['t%d_%d' % (i, j)] = ('w', amp * (3 + 2 * j) * math.sin(p - j * .8 + i * 1.9) * .6, 0, amp * (3 + 2.4 * j) * math.sin(p - j * .8 + i * 2.3))
        for q in ('up_', 'lo_', 'ft_'):
            for l in ('fp', 'fn', 'bp', 'bn'): o[q + l] = ('w', 0, 0, 0)
        o.update(k); return o
    down = {'up_fn': ('w', 24, 0, 0), 'lo_fn': ('w', -36, 0, 0), 'ft_fn': ('w', 8, 0, 0)}
    action(arm, 'Idle', 96, {f: base(T * f / 96, neck=('w', 1.5 * math.sin(T * f / 96), 0, 8 * math.sin(T * f / 96)), head=('w', 0, 7 * math.sin(T * f / 96 + .8), 4 * math.sin(T * f / 96)), ear_p=('w', 0, 9 if f == 36 else 0, 0), ear_n=('w', 0, -9 if f == 72 else 0, 0)) for f in range(0, 97, 12)})
    def gait(f, n, a, hop):
        o = base(T * f / n, .8, body=('w', 2.5 * math.sin(2 * T * f / n), 0, 0)); ph = {'fp': 0, 'bn': .10, 'fn': .5, 'bp': .60}
        for l, p0 in ph.items(): q = T * (f / n + p0); lift = max(0, math.cos(q)); o['up_' + l] = ('w', (12 if l == 'fn' else 0) - a * math.sin(q), 0, 0); o['lo_' + l] = ('w', (-18 if l == 'fn' else 0) + (-1 if l[0] == 'f' else 1) * a * 1.3 * lift, 0, 0); o['ft_' + l] = ('w', (1 if l[0] == 'f' else -1) * a * .7 * lift, 0, 0)
        o['root'] = ('loc', 0, hop * abs(math.sin(T * f / n)), 0); return o
    action(arm, 'Walk', 32, {f: gait(f, 32, 17, .012) for f in range(0, 33, 4)}); action(arm, 'Run', 16, {f: gait(f, 16, 34, .055) for f in range(0, 17, 2)})
    lk = lambda k: base(.5, 1, neck=('w', 0, 0, -30 * k), head=('w', -4 * k, 12 * k, -26 * k), ear_p=('w', -8 * k, 0, 0), ear_n=('w', -8 * k, 0, 0)); action(arm, 'LookBack', 60, {0: lk(0), 12: lk(1), 44: lk(1), 60: lk(0)}, loop=False)         # "follow me"

if __name__ == '__main__':
    from export_table import material_table
    out = sys.argv[-1]; reset()
    for a in list(bpy.data.actions): bpy.data.actions.remove(a)
    arm, mesh = build(); fox_actions(arm); export_fbx(os.path.join(out, 'MysticFox.fbx'), arm, mesh); json.dump({'materials': material_table(mesh)}, open(os.path.join(out, 'MysticFox_Materials.json'), 'w'), indent=1); print('EXPORTED', tri_count([mesh]), [round(v, 2) for v in mesh.dimensions])
