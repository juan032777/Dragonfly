# LEVEL 4, the creatures and the puzzle pieces (P's yes: Dec 31, 2026, 9:20 pm). Same shapes as in the pictures enemies-1/2.jpg and the-old-painting.jpg.
# Usage: python3 rig_woods.py <Art/Characters> <Art/Environments/Realm> <Resources/Realm>
#   Characters: ShadowMoth, RolyBeetle, WoodOwlet, JungleMonkey, RotHand, SneezeShroom    Realm: BeetleBall, WoodAcorn, JungleFruit, JungleBanana, SleepFlower, WakeFlower, MoonGate, MoonGateLeaf, OldPainting
#   colours: WoodsPalette.bytes (64 x 2, shader RealmSuit). Everybody is modelled facing +y and turned round at the end.
import sys, os, math, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector as V, Matrix
from kit import reset
import rig_common as K, rig_heron as H, rig_duck as D
from rig_heron import T, RX, RY, RZ, PARTS, at, spl
S_ = lambda k: Matrix.Scale(k, 4); COL = {}; NAMES = H.NAMES; NAMES[:] = []
GLOW = {'#ff3d5a': .8, '#cfe0ff': .5, '#8f7fe0': .15, '#ffd873': .7, '#ffd84a': .1, '#bff0ff': .6, '#fff6d0': .5, '#4fbf6a': .5, '#4aa8e0': .5, '#e8622e': .5, '#9a6be0': .5, '#ffffff': .1, '#ffd23a': .2, '#7fc84a': .15}
SAME = {'#a99bf0': '#8f7fe0', '#e8dcc6': '#f0dcb6', '#ffe9c4': '#f4e3bd', '#f3e6cf': '#f4e3bd', '#ffd9c4': '#f5d3a4', '#c9843c': '#c98a3e', '#ffd84a': '#ffd23a', '#fff6d0': '#f6f3e6', '#565580': '#5f5c84', '#6f6e96': '#6f688c', '#7a5a1e': '#7a5230', '#5f3a22': '#6b4634', '#8a5a28': '#7a5230', '#f2b39a': '#f0a98c', '#4a3428': '#4a1f3a'}          # only 64 colours fit
def col(c):
    c = SAME.get(c, c)
    if c not in COL: COL[c] = c; NAMES.append(c)
    return c
def ball(c, r, cl, M_=Matrix(), rot=None, u=12, v=8, bone=None): return H.ball(c, r, col(cl), M_, rot, u, v, bone)
def tube(P, r, cl, M_=Matrix(), n=7, bone=None): return H.tube(P, r, col(cl), M_, n, 1., bone)
def feather(p, d, L, w, cl, M_=Matrix(), nn=(0, 1, 0), th=.02, bone=None): return H.feather(p, d, L, w, col(cl), nn, th, M_, bone)
def dome(M_, r, cl, u=16, v=10): return D.dome(M_, r, col(cl), u, v)
def ring(c, R, r, cl, M_=Matrix(), rot=Matrix(), sx=1, sy=1, n=18, m=5): return D.ring(c, R, r, col(cl), M_, rot, sx, sy, n, m)
def plate(pts, z, cl, M_=Matrix(), back=True):
    """a flat cut-out standing upright, looking to +y; pts are (x, height)"""
    b = bmesh.new(); f = [b.verts.new((x, z, y)) for x, y in pts]; n = len(pts)
    if back: g = [b.verts.new((x, z - .05, y)) for x, y in pts]; b.faces.new(f); b.faces.new(g[::-1]); [b.faces.new((f[i], g[i], g[(i + 1) % n], f[(i + 1) % n])) for i in range(n)]
    else: b.faces.new(f)
    o = H.put(b, col(cl), M_)
    if not back and sum(p.normal.y for p in o.data.polygons) < 0: [p.flip() for p in o.data.polygons]
    return o
def eye(M_, r, iris='#ffd23a', look=(0, 0), white='#ffffff', p=.5): ball((0, 0, 0), (r, r * .62, r * 1.08), white, M_, u=14, v=9); ball((look[0] * r, .47 * r, look[1] * r), (r * .60, r * .26, r * .66), iris, M_, u=12, v=7); ball((look[0] * r, .60 * r, look[1] * r), (r * p * .72, r * .18, r * p * .84), '#141020', M_, u=10, v=6); ball((look[0] * r - .20 * r, .74 * r, look[1] * r + .24 * r), (r * .16, r * .08, r * .18), '#ffffff', M_, u=6, v=4)
# ---------- one small engine for all: a clip says for every bone how it is turned (degrees), moved and how big it is, measured from the modelled pose
Z = RZ(180); s_ = D.s_; PIV = {}; e = lambda r: RZ(r[2]) @ RY(r[1]) @ RX(r[0])
def pose(k):
    O = {n: Matrix() for n in PIV}
    for n, a in k['P'].items(): a = tuple(a) + (0,) * (6 - len(a)) if not isinstance(a, float) else a; O[n] = ('s', max(.001, a)) if isinstance(a, float) else T(V(a[3:6])) @ T(V(PIV[n])) @ e(a[:3]) @ T(-V(PIV[n]))
    return O
def kf(keys):
    """frames -> poses, soft in between; numbers alone are sizes and jump"""
    F = sorted(keys.items()); end = F[-1][0]
    def f(t):
        x = t * end; i = max(j for j, (g, _) in enumerate(F) if g <= x + 1e-6); g, A = F[i]; h, B = F[min(len(F) - 1, i + 1)]; u = 0 if h == g else (x - g) / (h - g); u = u * u * (3 - 2 * u); O = {}
        for n in set(A) | set(B):
            a, b = A.get(n), B.get(n); q = a if a is not None else b
            if isinstance(q, float): O[n] = (a if a is not None else 1.) if u < .5 else (b if b is not None else 1.)
            else: a = tuple(a or ()) + (0,) * (6 - len(a or ())); b = tuple(b or ()) + (0,) * (6 - len(b or ())); O[n] = tuple(p + (r - p) * u for p, r in zip(a, b))
        return O
    return f, end
def make(out, name, parts, bones, clips, smooth=55):
    reset(); PARTS.clear(); parts(); PIV.clear(); PIV.update({n: p for n, p, _ in bones}); q = lambda a: tuple(Z @ V(a)); arm = K.make_armature(name + 'Rig', [(n, q(p), q(V(p) + V((0, 0, .15))), par) for n, p, par in bones]); objs = []
    for o, b in PARTS: o.data.transform(Z); K.skin(o, arm, rigid=b); objs.append(o)
    me = K.join(objs, name); K.bind(me, arm); dress(me, smooth); D.pose, D.REST, D.Z = pose, {'P': {}}, Z
    for n, c in clips.items():
        if isinstance(c, dict): f, L = kf(c); loop = False
        else: L, f = c; loop = True
        D.clip(arm, n, L, (lambda t, f=f: {'P': f(t)}), loop)
    K.export_fbx(os.path.join(out, name + '.fbx'), arm, me); print('OK', name, K.tri_count([me]), [round(v, 2) for v in me.dimensions], list(clips))
def dress(me, a): me.data.materials.clear(); me.data.materials.append(bpy.data.materials.new('WoodsPalette')); [setattr(p, 'use_smooth', True) for p in me.data.polygons]; me.data.set_sharp_from_angle(angle=math.radians(a))
D.dress = dress
# ================================================================ the shadow moth, 2.8 m from tip to tip (use 0.4 to 0.6)
def moth():
    D1, D2, D3 = '#2a2150', '#3d3070', '#171131'
    for s, sd in ((1, 'p'), (-1, 'n')):
        at('wing_' + sd); W = T((s * .10, -.06, .10))
        for pts, c, z in (([(0, .05), (.35, .62), (.95, .95), (1.42, .78), (1.28, .42), (1.34, .12), (1.02, .02), (.72, -.12), (.2, -.15)], D2, .03), ([(.05, -.05), (.55, -.10), (.98, -.28), (.92, -.62), (.70, -.58), (.58, -.98), (.38, -.72), (.16, -.60)], D1, -.01)): Q = [(s * q.x, q.y) for q in spl([(x, y, 0) for x, y in pts] + [(*pts[0], 0)], 3)][:-1]; plate(Q, z, c, W)
        for (x, z_), r, y0 in (((.92, .50), .21, .036), ((.62, -.42), .14, -.004)): [(ball((s * x, y0 + .006 * i, z_), (r * q, .008, r * q), c, W, u=14, v=4), ball((s * x, y0 - .066 - .006 * i, z_), (r * q, .008, r * q), c, W, u=14, v=4)) for i, (q, c) in enumerate(((1, '#8f7fe0'), (.72, D3), (.36, '#cfe0ff')))]
        for a in ((.2, .25, .95, .72), (.3, .12, 1.15, .22)): tube([(s * a[0], .04, a[1]), (s * (a[0] + a[2]) / 2, .045, (a[1] + a[3]) / 2 + .05), (s * a[2], .04, a[3])], [.012, .022, .006], '#5a4a9c', W, 5)
        at('head'); tube(spl([(s * .08, .10, .42), (s * .20, .16, .66), (s * .40, .16, .78), (s * .52, .14, .70)], 4), [.024, .02, .03], D3); [feather((s * (.16 + .085 * i), .16, .60 + .055 * i - .012 * i * i), (s * .3, 0, 1), .12, .022, '#8f7fe0', th=.008) for i in range(5)]
        eye(T((s * .105, .20, .335)) @ RZ(-s * 12), .105, '#cfe0ff', (-s * .08, -.05), p=.62); tube([(s * .20, .245, .47), (s * .06, .285, .42)], [.02, .026], D3)
    at('head'); ball((0, .06, .32), (.235, .21, .20), D1, u=16, v=10); ball((0, .265, .215), (.035, .015, .028), '#141020')
    at('body'); ball((0, 0, -.28), (.17, .17, .36), D1); [ring((0, 0, -.18 - .13 * i), .165 - .02 * i, .03, '#5a4a9c', n=12, m=4) for i in range(3)]; ball((0, .02, .06), (.27, .22, .20), '#8f7fe0', u=16, v=9)
    for i in range(11): a = i / 11 * math.tau; feather((math.cos(a) * .17, .10 + .05 * math.sin(a), .04 + math.sin(a) * .08), (math.cos(a), .25, math.sin(a) - .35), .17, .05, ('#a99bf0', '#8f7fe0')[i % 2])
def w2(a, b=0): return {'wing_p': (0, 0, -a, 0, 0, b), 'wing_n': (0, 0, a, 0, 0, b)}
MOTH = ([('root', (0, 0, 0), None), ('body', (0, 0, 0), 'root'), ('head', (0, .03, .18), 'body'), ('wing_p', (.10, -.06, .10), 'body'), ('wing_n', (-.10, -.06, .10), 'body')],
        {'Fly': (14, lambda t: {**w2(14 + 42 * s_(t)), 'body': (6 * s_(t, 1, 1), 0, 0, 0, 0, -.07 * s_(t)), 'head': (-5 * s_(t, 1, 1), 0, 0)}), 'Cling': (40, lambda t: {**w2(-62 + 7 * s_(t, 2)), 'body': (24 + 4 * s_(t, 4), 0, 3 * s_(t)), 'head': (14 + 8 * s_(t, 4), 0, 0)}),
         'Burn': {0: {**w2(-62), 'body': (24, 0, 0)}, 4: {**w2(70), 'body': (-30, 0, 0, 0, -.2, .25), 'head': (-24, 0, 0)}, 9: {**w2(-40), 'body': (-60, 30, 60, 0, -.6, .5)}, 18: {**w2(60), 'body': (-150, 60, 200, 0, -1.3, .2)}}})
# ================================================================ the roly beetle, 1.2 m long; BeetleBall is the same one rolled up (1 m)
def beetle():
    S1, S2, S3, N_ = '#2fa39a', '#1f7f7d', '#6fd6c4', '#39406e'
    for i in range(5):
        at('shell%d' % i); y = .42 - .27 * i; r = .40 - .02 * abs(i - 1.5) ** 1.5; dome(T((0, y, .10)) @ RX(-4), (r * 1.05, .21, r * 1.22), (S1, S2)[i % 2]); tube(spl([(-r * .5, y + .13, .10 + r * 1.02), (0, y + .15, .10 + r * 1.16), (r * .5, y + .13, .10 + r * 1.02)], 3), [.01, .03, .01], S3, n=5)
    at('head'); ball((0, .66, .30), (.24, .20, .22), N_, u=14, v=9); tube(spl([(-.09, .85, .24), (0, .87, .19), (.09, .85, .24)], 3), [.008, .018, .008], '#141020', n=5)
    for s, sd in ((1, 'p'), (-1, 'n')):
        at('head'); eye(T((s * .12, .80, .42)) @ RZ(-s * 12), .105, '#ffd23a', (-s * .2, 0)); tube(spl([(s * .10, .74, .50), (s * .22, .90, .72), (s * .36, 1.02, .70)], 4), [.02, .016, .03], N_, n=5)
        for i in range(4): at('leg%d%s' % (i, sd)); tube([(s * .30, .45 - .27 * i, .14), (s * .50, .48 - .27 * i, .10), (s * .54, .50 - .27 * i, .0)], [.035, .03, .02], N_, n=5)
def beetleball():
    S1, S2, S3 = '#2fa39a', '#1f7f7d', '#6fd6c4'; M_ = T((0, 0, -.5)); at('body'); ball((0, 0, .5), (.5, .5, .5), S1, M_, u=24, v=16); [ring((0, 0, .5), .503, .032, S2, M_, RX(-70 + 35 * i), n=28, m=5) for i in range(5)]
    for s in (1, -1): ball((s * .44, 0, .5), (.10, .24, .24), S3, M_, u=14, v=8); eye(M_ @ T((s * .11, .47, .60)), .085, '#ffd23a')
    tube(spl([(-.07, .505, .42), (0, .515, .37), (.07, .505, .42)], 3), [.008, .016, .008], '#141020', M_, 5)
def legs(t, a=24): return {'leg%d%s' % (i, sd): (0, 0, a * s_(t, 1, i * 1.6 + (3.14 if sd == 'n' else 0)), 0, 0, .03 * max(0, s_(t, 1, i * 1.6 + 1.57 + (3.14 if sd == 'n' else 0)))) for i in range(4) for sd in 'pn'}
BEETLE = ([('root', (0, 0, 0), None)] + [('shell%d' % i, (0, .42 - .27 * i, .10), 'root') for i in range(5)] + [('head', (0, .52, .28), 'root')] + [('leg%d%s' % (i, sd), (s * .30, .45 - .27 * i, .14), 'root') for i in range(4) for s, sd in ((1, 'p'), (-1, 'n'))],
          {'Walk': (16, lambda t: {**legs(t), **{'shell%d' % i: (3 * s_(t, 1, -i), 0, 0, 0, 0, .012 * s_(t, 1, -i)) for i in range(5)}, 'head': (4 * s_(t, 1, 1), 0, 5 * s_(t))}),
           'CurlUp': {0: {}, 5: {'root': (0, 0, 0, 0, 0, .16), 'head': (-28, 0, 0)}, 12: {'root': (0, 0, 0, 0, 0, .34), 'shell0': (-40, 0, 0, 0, -.16, -.10), 'shell1': (-16, 0, 0, 0, -.06, .0), 'shell3': (26, 0, 0, 0, .10, -.02), 'shell4': (60, 0, 0, 0, .22, -.16), 'head': (-78, 0, 0, 0, -.26, -.22)}},          # show BeetleBall from the last frame on
           'Dizzy': (40, lambda t: {'root': (0, 180 + 9 * s_(t), 20 * s_(t, 1, 1), 0, 0, .62), **legs(t * 3 % 1, 34), 'head': (10 * s_(t, 2), 0, 12 * s_(t))})})          # on his back, legs in the air
# ================================================================ the owlet on foot, 1 m tall; bones red / calm swap his eyes
def owlet():
    B1, B2, CR = '#8a5f45', '#6b4634', '#f0dcb6'; at('body'); ball((0, 0, .48), (.40, .36, .44), B1, u=18, v=12); ball((0, .10, .42), (.31, .29, .34), CR, u=16, v=10); [feather((((i % 3) - 1) * .14, .385 - .03 * abs((i % 3) - 1), .56 - .13 * (i // 3)), (0, .05, -1), .13, .06, '#d9b98a', th=.01) for i in range(6)]
    for s, sd in ((1, 'p'), (-1, 'n')):
        h = T((s * .165, .26, .72)) @ RZ(-s * 12); at('head'); ball((0, -.03, 0), (.21, .10, .21), CR, h, u=16, v=9); feather((s * .24, .02, .88), (s * .5, 0, 1), .26, .08, B2, th=.03)
        at('red'); eye(h @ T((0, .05, 0)), .135, '#ff3d5a', (-s * .12, 0), '#ffe3df', .34); tube([(s * .36, .28, .93), (s * .05, .40, .80)], [.03, .045], B2); at('calm'); eye(h @ T((0, .05, 0)), .135, '#ffd23a', (-s * .12, .12), p=.55); tube([(s * .36, .28, .98), (s * .05, .40, .90)], [.03, .045], B2)
        at('wing_' + sd); W = T((s * .37, 0, .55)) @ RY(s * 22); [feather((0, .02 - .07 * i, 0), (s * .15, -.1 * i, -1), .42 - .05 * i, .10, (B2, B1)[i % 2], W, (s, 0, 0), .025) for i in range(3)]; at('foot_' + sd); [tube([(s * .15, .06, .08), (s * .15 + q * .06, .20, .03)], [.035, .025], '#ffb02e', n=5) for q in (-1, 0, 1)]
    at('head'); ball((0, .0, .70), (.34, .30, .24), B1, u=16, v=9); tube([(0, .34, .70), (0, .49, .66), (0, .47, .60)], [.055, .045, .01], '#ffb02e')
def acorn(): at('body'); M_ = S_(.5); ball((0, 0, -.1), (.78, .78, .95), '#c98a3e', M_, u=18, v=12); dome(T((0, 0, .09)), (.46, .46, .33), '#7a5230', 18, 10); tube([(0, 0, .8), (.08, 0, 1.12)], [.12, .08], '#5f3a22', M_, 6); tube([(0, 0, -1.0), (0, 0, -1.2)], [.10, .01], '#8a5a28', M_, 5)
RED, CALM = {'red': 1., 'calm': .001}, {'red': .001, 'calm': 1.}; wg = lambda a, f=0: {'wing_p': (f, -a, 0), 'wing_n': (f, a, 0)}
def hop(t, E): u = max(0., math.sin(math.pi * min(1, t * 1.35))); return {**E, 'root': (-8 * u, 0, 0, 0, 0, .34 * u), 'body': (0,) * 6, **wg(70 * u), 'foot_p': (-30 * u, 0, 0), 'foot_n': (-30 * u, 0, 0), 'head': (6 * s_(t), 0, 0)}
OWL = ([('root', (0, 0, 0), None), ('body', (0, 0, .2), 'root'), ('head', (0, 0, .66), 'body'), ('red', (0, .2, .72), 'head'), ('calm', (0, .2, .72), 'head'), ('wing_p', (.36, 0, .58), 'body'), ('wing_n', (-.36, 0, .58), 'body'), ('foot_p', (.15, 0, .08), 'root'), ('foot_n', (-.15, 0, .08), 'root')],
       {'Idle': (64, lambda t: {**RED, 'head': (0, 14 * s_(t), 26 * s_(t, 1, 1)), 'body': (2 * s_(t, 2), 0, 0), **wg(3 + 3 * s_(t, 2))}), 'Hop': (18, lambda t: hop(t, RED)), 'GeraldHop': (18, lambda t: hop(t, CALM)),
        'Push': {0: RED, 8: {**RED, 'root': (14, 0, 0, 0, -.10, 0), **wg(14, 40)}, 13: {**RED, 'root': (-20, 0, 0, 0, .16, 0), **wg(8, -70), 'head': (8, 0, 0)}, 22: RED},          # the acorn starts to roll at 13
        'Fall': {0: {**CALM, **wg(6)}, 6: {**CALM, 'root': (0, 18, 0), **wg(110)}, 10: {**CALM, 'root': (0, -20, 0), **wg(125)}, 14: {**CALM, 'root': (0, 30, 0), **wg(100)}, 24: {**CALM, 'root': (0, 165, 0, .45, 0, .2), **wg(130)}},          # Gerald on his stump; then code lets him drop
        'Flail': (10, lambda t: {**CALM, 'root': (0, 172 + 8 * s_(t), 0, 0, 0, .9), **wg(105 + 45 * s_(t)), 'foot_p': (40 * s_(t), 0, 0), 'foot_n': (-40 * s_(t), 0, 0)}), 'Dizzy': (40, lambda t: {**CALM, 'body': (4 * s_(t), 9 * s_(t, 1, 1), 0), 'head': (8 * s_(t, 1, 1), 12 * s_(t, 1, 2), 0), **wg(16)}),
        'Hit': {0: RED, 3: {**CALM, 'root': (26, 0, 0, 0, -.2, .3), **wg(120)}, 12: {**CALM, 'root': (70, 0, 160, 0, -.8, .5), **wg(90)}, 20: {**CALM, 'root': (80, 0, 330, 0, -1.3, .0), **wg(60)}}})
# ================================================================ the monkey, 1.3 m, sits on a branch; bones cross / oops swap his face
def monkey():
    F1, F2, FA = '#b5622e', '#8c4722', '#f5d3a4'; h = T((0, .05, .95)); at('body'); ball((0, 0, .42), (.27, .24, .32), F1, u=16, v=10); ball((0, .08, .40), (.19, .18, .23), FA, u=14, v=8); at('head'); ball((0, 0, 0), (.31, .28, .28), F1, h, u=18, v=12); ball((0, .10, -.08), (.235, .215, .16), FA, h, u=16, v=9); [feather((q * .05, .02, .24), (q * .5, .2, 1), .20, .05, F2, h, th=.03) for q in (-1, 0, 1)]
    at('cross'); ball((0, .285, -.125), (.11, .035, .045), '#7c2b34', h); ball((0, .312, -.108), (.085, .012, .014), '#ffffff', h, u=8, v=4); at('oops'); ball((0, .275, -.135), (.065, .035, .085), '#7c2b34', h)
    for s, sd in ((1, 'p'), (-1, 'n')):
        at('head'); ball((s * .33, -.02, .02), (.12, .06, .13), F1, h); ball((s * .335, .03, .02), (.075, .03, .085), FA, h); ball((s * .11, .20, .07), (.125, .10, .13), FA, h); ball((s * .03, .315, -.045), (.012, .012, .014), F2, h, u=6, v=4)
        at('cross'); eye(h @ T((s * .11, .255, .075)) @ RZ(-s * 8), .085, '#7fc84a'); tube([(s * .19, .275, .215), (s * .04, .33, .165)], [.016, .026], F2, h, 5); at('oops'); eye(h @ T((s * .11, .255, .075)) @ RZ(-s * 8), .112, '#7fc84a', p=.26); tube([(s * .18, .27, .235), (s * .05, .30, .275)], [.016, .022], F2, h, 5)
        at('arm_' + sd); tube(spl([(s * .22, .02, .62), (s * .36, .05, .56), (s * .46, .12, .46)], 3), [.085, .075, .068], F1, n=8); at('fore_' + sd); tube(spl([(s * .46, .12, .46), (s * .46, .26, .38), (s * .40, .38, .30)], 3), [.07, .066, .06], F1, n=8); ball((s * .40, .42, .28), (.085, .08, .085), FA, u=10, v=7)
        at('leg_' + sd); tube(spl([(s * .14, .0, .18), (s * .34, .20, .14), (s * .30, .34, .0)], 4), [.10, .08, .06], F1, n=8); ball((s * .31, .40, -.01), (.075, .12, .05), FA, u=10, v=6)
    Q = spl([(0, -.20, .24), (.25, -.34, .10), (.62, -.32, .25), (.74, -.28, .62), (.55, -.26, .84), (.40, -.26, .70)], 6); at('tail1'); tube(Q[:16], [.06, .05], F1, n=8); at('tail2'); tube(Q[15:], [.05, .03], F1, n=8)
CROSS, OOPS = {'cross': 1., 'oops': .001}, {'cross': .001, 'oops': 1.}; tl = lambda t, a=1: {'tail1': (0, 8 * a * s_(t), 10 * a * s_(t, 1, .6)), 'tail2': (0, 14 * a * s_(t, 1, -1), 0)}
up = {'arm_n': (0, 120, 0), 'fore_n': (-70, 0, 0)}; wow = {**OOPS, 'arm_p': (30, -62, 0), 'fore_p': (76, 0, 62), 'arm_n': (30, 62, 0), 'fore_n': (76, 0, -62)}
MONKEY = ([('root', (0, 0, 0), None), ('body', (0, 0, .2), 'root'), ('head', (0, .02, .74), 'body'), ('cross', (0, .28, .95), 'head'), ('oops', (0, .28, .95), 'head')] + [q for s, sd in ((1, 'p'), (-1, 'n')) for q in (('arm_' + sd, (s * .22, .02, .62), 'body'), ('fore_' + sd, (s * .46, .12, .46), 'arm_' + sd), ('leg_' + sd, (s * .14, 0, .18), 'root'))] + [('tail1', (0, -.2, .24), 'body'), ('tail2', Q_ := (.735, -.283, .605), 'tail1'), ('hand', (-.40, .42, .28), 'fore_n')],
          {'Idle': (60, lambda t: {**CROSS, 'body': (2 * s_(t, 2), 3 * s_(t), 0), 'head': (0, 8 * s_(t), 18 * s_(t, 1, 1)), **tl(t), 'arm_p': (6 * s_(t), 0, 0), 'arm_n': (-6 * s_(t), 0, 0)}),
           'Throw': {0: CROSS, 8: {**CROSS, **up, 'body': (14, 0, -14), 'head': (-6, 0, 10)}, 13: {**CROSS, **up, 'body': (18, 0, -18)}, 16: {**CROSS, 'arm_n': (-66, 84, 0), 'fore_n': (-4, 0, 0), 'body': (-16, 0, 14), 'head': (6, 0, -8)}, 28: CROSS},          # the fruit leaves the bone `hand` at 15
           'Oops': {0: {**OOPS, 'arm_n': (-66, 84, 0), 'body': (-16, 0, 14)}, 6: {**OOPS, 'arm_n': (-30, 50, 0), 'head': (4, 0, 0)}, 14: {**wow, 'head': (-6, 0, 0)}, 40: {**wow, 'head': (-6, 0, 0)}}, 'OopsStay': (36, lambda t: {**wow, 'head': (-6, 6 * s_(t), 9 * s_(t, 2)), 'body': (0, 4 * s_(t), 0), **tl(t, .4)}),
           'Hit': {0: {**OOPS}, 4: {**OOPS, 'root': (30, 0, 0, 0, -.1, .1), 'arm_p': (0, -90, 0), 'arm_n': (0, 90, 0)}, 16: {**OOPS, 'root': (0, 140, 0, 0, 0, .2), 'arm_p': (0, -120, 0), 'arm_n': (0, 120, 0), 'tail1': (0, 0, 0)}, 24: {**OOPS, 'root': (0, 178, 0, 0, 0, -.15), 'arm_p': (0, -130, 0), 'arm_n': (0, 130, 0)}}, 'Hang': (44, lambda t: {**OOPS, 'root': (7 * s_(t, 1, 1), 178 + 9 * s_(t), 0, 0, 0, -.15), 'arm_p': (0, -130 + 10 * s_(t, 2), 0), 'arm_n': (0, 130 - 10 * s_(t, 2), 0), 'head': (8 * s_(t, 1, 1), 0, 0)})})          # hangs on his tail, head down
def fruit(): at('body'); ball((0, 0, 0), (.20, .20, .19), '#e2574c', u=16, v=11); tube([(0, 0, .17), (.02, 0, .26)], [.018, .012], '#5f3a22', n=5); feather((0, 0, .20), (1, 0, .5), .16, .05, '#57b08a', th=.012)
def banana(): at('body'); M_ = S_(.62); tube(spl([(-.5, 0, .22), (-.3, 0, -.06), (0, 0, -.17), (.3, 0, -.06), (.5, 0, .22)], 5), [.05, .13, .16, .13, .05], '#ffd84a', M_, 9); [ball((s * .52, 0, .26), (.05, .05, .06), '#7a5a1e', M_, u=8, v=5) for s in (1, -1)]
# ================================================================ the gray hand, 3 m high
FI = [(-.75, 2.55, (-.55, 0, -.35)), (-.25, 2.95, (-.10, .25, -.3)), (.25, 2.85, (.25, .3, -.35)), (.62, 2.35, (.45, .2, -.35))]
def hand():
    G, R_ = '#a5a6b4', '#ff3d5a'; vein = lambda P, r, b: [tube([p + V((0, q * r * .97, 0)) for p in P], [.008, .035, .03, .008], R_, n=5, bone=b) for q in (1, -1)]
    at('dirt'); [ball((math.cos(a) * .55, math.sin(a) * .5, .05), (.22, .20, .16), '#6b6c80', u=8, v=5) for a in (k / 9 * math.tau for k in range(9))]
    at('arm'); P = spl([(0, 0, -1.2), (-.05, 0, -.3), (-.25, 0, .8), (0, 0, 1.75)], 5); tube(P, [.36, .33, .30, .27], G, n=14); vein(P[7:-2], .29, 'arm'); ball((0, .03, 1.72), (.34, .25, .32), G, u=14, v=9)
    for i, (dx, zz, tip) in enumerate(FI):
        b = V((dx, .2, zz)); P = spl([(0, 0, 1.55), (dx * .7, .05, 2.2), b], 5); tube(P, [.155, .135, .10], G, n=10, bone='fin%d' % i); vein(P[4:], .12, 'fin%d' % i); Q = spl([b, b + V((tip[0] * .5, .12, .02)), b + V((tip[0], .30 + tip[1], tip[2]))], 5); tube(Q, [.10, .08, .012], G, n=10, bone='tip%d' % i); ball(b, (.10, .10, .10), G, bone='tip%d' % i, u=10, v=6)
fg = lambda a, b: {**{'fin%d' % i: (-a, -FI[i][0] * a * .35, 0) for i in range(4)}, **{'tip%d' % i: (-b, 0, 0) for i in range(4)}}
deep = {'arm': (0, 0, 0, 0, 0, -3.1)}
HAND = ([('root', (0, 0, 0), None), ('dirt', (0, 0, 0), 'root'), ('arm', (0, 0, 0), 'root')] + [('fin%d' % i, (0, 0, 1.62), 'arm') for i in range(4)] + [('tip%d' % i, (FI[i][0], .2, FI[i][1]), 'fin%d' % i) for i in range(4)],
        {'Rise': {0: {**deep, **fg(20, 60)}, 10: {'arm': (-6, 0, 0, 0, 0, .15), **fg(-14, -20)}, 16: fg(0, 0)}, 'Wave': (36, lambda t: {'arm': (5 * s_(t), 6 * s_(t, 1, 1), 8 * s_(t)), **{'fin%d' % i: (-8 * s_(t, 2, -i * .7), 0, 0) for i in range(4)}, **{'tip%d' % i: (-16 * s_(t, 2, -i * .7 - .6), 0, 0) for i in range(4)}}),
         'Grab': {0: {}, 6: {'arm': (14, 0, 0), **fg(-20, -30)}, 11: {'arm': (-44, 0, 0), **fg(52, 74)}, 20: {'arm': (-40, 0, 0), **fg(50, 70)}, 32: {}}, 'Sink': {0: {}, 5: {'arm': (0, 0, 10), **fg(-26, -30)}, 16: {**deep, **fg(30, 70)}}, 'Hit': {0: {}, 3: {'arm': (22, 8, 0), **fg(-34, -46)}, 18: {**deep, 'arm': (0, 0, 40, 0, 0, -3.1), **fg(40, 80)}}})
# ================================================================ the sneezing mushroom, 2.7 m; bones shut / wide swap his eyes, mouth grows
def sneezer():
    ST = '#e8dcc6'; at('body'); tube(spl([(0, 0, -.1), (-.05, 0, .5), (.03, 0, 1.15), (0, 0, 1.6)], 4), [.78, .70, .62, .55], ST, n=20); at('nose'); ball((.02, .84, .80), (.27, .40, .25), '#f0a98c', u=18, v=12); ball((-.06, 1.16, .90), (.07, .05, .05), '#ffd9c4', u=8, v=5)
    for s in (1, -1):
        at('shut'); tube(spl([(s * .18, .63, 1.10), (s * .33, .62, 1.02), (s * .48, .52, 1.08)], 4), [.016, .032, .014], '#4a3428', n=5); at('wide'); eye(T((s * .30, .55, 1.06)) @ RZ(-s * 20), .15, '#7fc84a', p=.4); at('brow'); tube([(s * .14, .66, 1.28), (s * .50, .54, 1.36)], [.05, .035], '#b39a76', n=6); at('body'); ball((s * .50, .50, .72), (.14, .06, .10), '#f2b39a', u=10, v=6)
    at('mouth'); ball((.02, .70, .42), (.20, .08, .15), '#7c2b34', u=14, v=8); ball((.02, .765, .35), (.11, .04, .055), '#ef8a8a', u=10, v=5); at('cap'); C = T((.02, 0, 1.42)) @ RY(-7); dome(C, (1.38, 1.30, .95), '#e39a3c', 32, 16); ring((0, 0, 0), 1.33, .085, '#f3e6cf', C, n=36, m=6)
    for x, z, r in ((-.55, .55, .20), (.15, .72, .26), (.72, .42, .17), (-.98, .22, .13), (-.15, .30, .12), (.42, .20, .10)):
        for q in (1, -1): y = q * 1.30 * math.sqrt(max(.02, 1 - (x / 1.38) ** 2 - (z / .95) ** 2)); n_ = V((x / 1.9, y / 1.7, z / .9)).normalized(); ball((x, y, z), (r, r, .05), '#ffe9c4', C, n_.to_track_quat('Z', 'Y').to_matrix().to_4x4(), 14, 5)
SH, WI = {'shut': 1., 'wide': .001}, {'shut': .001, 'wide': 1.}
def tick(t, a): return {**(SH if t < .35 else WI), 'nose': (7 * a * s_(t, 6), 0, 9 * a * s_(t, 6, 1)), 'brow': (0, 0, 0, 0, 0, .05 * a), 'cap': (-3 * a * t, 0, 0, 0, 0, .05 * a * t), 'body': (4 * a * t, 0, 0)}
SHROOM = ([('root', (0, 0, 0), None), ('body', (0, 0, 0), 'root'), ('cap', (0, 0, 1.42), 'body'), ('nose', (0, .6, .8), 'body'), ('shut', (0, .6, 1.06), 'body'), ('wide', (0, .5, 1.06), 'body'), ('brow', (0, .6, 1.3), 'body'), ('mouth', (0, .68, .45), 'body')],
          {'Sleep': (72, lambda t: {**SH, 'body': (1.5 * s_(t), 0, 0), 'cap': (2 * s_(t, 1, .5), 0, 0, 0, 0, .025 * s_(t)), 'nose': (2 * s_(t, 1, 1), 0, 0), 'mouth': .5 + .12 * s_(t)}), 'Tickle': (40, lambda t: {**SH, 'nose': (6 * s_(t, 4), 0, 10 * s_(t, 4, 1)), 'mouth': .5, 'brow': (0, 0, 6 * s_(t, 2))}),
           'Ahh': (48, lambda t: {**tick(t, 1), 'mouth': .6 + .7 * t}), 'Sneeze': {0: {**WI, 'body': (6, 0, 0), 'cap': (-4, 0, 0, 0, 0, .06)}, 6: {**WI, 'body': (16, 0, 0), 'cap': (-10, 0, 0, 0, 0, .22)}, 9: {**SH, 'body': (-20, 0, 0), 'cap': (16, 0, 0, 0, .1, -.06), 'nose': (20, 0, 0, 0, .18, 0)}, 14: {**SH, 'body': (-12, 0, 0), 'cap': (8, 0, 0)}, 20: {**WI, 'body': (4, 0, 0), 'cap': (-4, 0, 0, 0, 0, .05)}, 34: SH}})          # the blast leaves at 9
# ================================================================ things
def flower(open_):
    at('body'); L1, L2 = '#3f8f78', '#57b08a'; tube(spl([(0, 0, -.1), (.06, 0, .5), (0, 0, 1.05)], 4), [.10, .08, .09], L1, n=8); [D.blade([(0, 0, .05), (s * .35, 0, .28), (s * .75, 0, .30), (s * 1.0, 0, .12)], lambda t, i: .16 * math.sin(min(1, t + .15) * math.pi) + .01, col(L2)) for s in (1, -1)]
    if open_:          # a plate to stand on, 1.9 m wide, top at 1.2 m
        for k in range(8): a = k / 8 * math.tau; d = V((math.cos(a), math.sin(a), 0)); D.blade([d * .18 + V((0, 0, 1.10)), d * .5 + V((0, 0, 1.17)), d * .8 + V((0, 0, 1.20)), d * .98 + V((0, 0, 1.28))], lambda t, i: .30 * math.sin(min(1, t * .85 + .22) * math.pi) ** .6 + .01, col(('#ff8fc0', '#ffb3d6')[k % 2]), th=.03)
        ball((0, 0, 1.12), (.36, .36, .12), '#ffd873', u=18, v=8); [ball((math.cos(a) * .24, math.sin(a) * .24, 1.20), (.05, .05, .05), '#fff6d0', u=7, v=5) for a in (k / 7 * math.tau for k in range(7))]
    else:
        H_ = T((0, 0, 1.0)) @ RX(-26); ball((0, 0, .30), (.24, .24, .38), '#c76a9a', H_, u=14, v=10)
        for k in range(6): a = k / 6 * math.tau; d = V((math.cos(a), math.sin(a), 0)); D.blade([d * .14, d * .29 + V((0, 0, .22)), d * .24 + V((0, 0, .50)), V((0, 0, .74))], lambda t, i: .15 * math.sin(min(1, t * .9 + .1) * math.pi) + .008, col(('#ff8fc0', '#e57bb0')[k % 2]), H_, (d.x, d.y, .2), .02)
        for s in (1, -1): tube(spl([(s * .05, .285, .30), (s * .10, .285, .275), (s * .15, .262, .30)], 3), [.006, .014, .006], '#4a1f3a', H_, 5)
def gate():          # the frame, 4.4 m wide, 5 m high; the way through is 2.6 m wide
    at('body'); A, B, C = '#6f6e96', '#565580', '#8a89b0'
    for s in (1, -1): [H.put(box((.9, .9, .98)), col((A, C)[k % 2]), T((s * 1.75, 0, .5 + k * 1.0))) for k in range(3)]; H.put(box((1.1, 1.1, .3)), col(B), T((s * 1.75, 0, .1)))
    for k in range(7): a = math.radians(0 + 30 * k); H.put(box((.98, .86, .92)), col((C, A)[k % 2]), T((math.cos(a) * 1.75, 0, 3.0 + math.sin(a) * 1.75)) @ RY(90 - math.degrees(a)))
    for q in (1, -1): ball((0, q * .46, 4.75), (.36, .06, .36), '#ffd873', u=20, v=6); ball((.13, q * .50, 4.80), (.30, .05, .30), A, u=20, v=6)
def box(s): b = bmesh.new(); bmesh.ops.create_cube(b, size=1); bmesh.ops.transform(b, matrix=Matrix.Diagonal((*s, 1)), verts=b.verts); bmesh.ops.bevel(b, geom=b.edges[:], offset=.05, segments=1, affect='EDGES'); return b
def leaf():          # one wing of the door, 1.3 m wide, its hinge is at 0 and it reaches to +x; turn a second one by 180 for the other side
    at('body'); n = 10; P = [(0, 0), (1.3, 0), (1.3, 4.3)] + [(1.3 - 1.3 * math.sin(k / n * math.pi / 2), 3.0 + 1.3 * math.cos(k / n * math.pi / 2)) for k in range(1, n + 1)]
    plate(P, .10, '#3a4f8c'); plate(P, -.05, '#3a4f8c'); M_ = Matrix()
    for q in (1, -1): [ball((1.3 - r_ * math.sin(a), q * .115, 2.1 + r_ * math.cos(a)), (.05, .025, .05), '#ffd873', u=8, v=4) for r_, N in ((.85, 9),) for a in (k / (N - 1) * math.pi for k in range(N))]; ball((.55, q * .11, 3.35), (.10, .03, .10), '#fff6d0', u=10, v=5); ball((.35, q * .11, .8), (.07, .03, .07), '#fff6d0', u=10, v=5)
def painting():          # a round piece of wall, 8.4 m wide, 6.8 m high, look at it from +y
    at('body'); R = random.Random(4); Y = [0.]; cx, cz = 0., 3.5
    def ov(x, y, z, a, b, c, rot=0, n=24): plate([(x + math.cos(t) * a * math.cos(rot) - math.sin(t) * b * math.sin(rot), z + math.cos(t) * a * math.sin(rot) + math.sin(t) * b * math.cos(rot)) for t in (k / n * math.tau for k in range(n))], y, c, back=False)
    def stroke(P, w, c, y, n=6, taper=True):
        P = spl([(p[0], 0, p[1]) for p in P], n); N = len(P); A_, B_ = [], []
        for i, p in enumerate(P): d = (P[min(N - 1, i + 1)] - P[max(0, i - 1)]).normalized(); s = V((-d.z, 0, d.x)); q = w * (1 if not taper else .35 + .65 * math.sin(math.pi * (i / (N - 1)) ** .8)) * (1 + .10 * math.sin(i * 1.7)); A_.append(p + s * q); B_.append(p - s * q)
        b = bmesh.new(); u = [b.verts.new((p.x, y, p.z)) for p in A_]; l = [b.verts.new((p.x, y, p.z)) for p in B_]; [b.faces.new((u[i], u[i + 1], l[i + 1], l[i])) for i in range(N - 1)]; o = H.put(b, col(c)); [p.flip() for p in o.data.polygons if p.normal.y < 0]
    for k, c in enumerate(('#5f5c84', '#6f688c', '#837693', '#9a8798')): ov(0, .002 * k, cz + .1, 4.2 - .28 * k, 3.4 - .24 * k, c, n=48)
    RE, CR, DK, F1, F2, F3, OC, GO = '#b4532f', '#f4e3bd', '#2e1f2c', '#3a4670', '#2f3a5e', '#54628a', '#e0a04a', '#ffd873'; plate([(-.55, 1.15), (-.36, 2.2), (-.42, 3.4), (-.7, 4.3), (.7, 4.3), (.42, 3.4), (.36, 2.2), (.55, 1.15)][::-1], .02, RE, back=False)
    for s in (1, -1):
        for P, w in (([(.25, 3.5), (.9, 4.4), (1.7, 4.9), (2.5, 4.8), (2.75, 4.25), (2.35, 3.95), (2.1, 4.25)], .13), ([(.2, 4.0), (.6, 5.0), (1.2, 5.65), (1.85, 5.75), (2.05, 5.35), (1.75, 5.15)], .11), ([(.3, 1.5), (.9, 1.15), (1.7, 1.02), (2.3, 1.12)], .13), ([(.1, 4.2), (.18, 5.1), (.55, 5.95), (.95, 6.15)], .09)): stroke([(s * x, z) for x, z in P], w, RE, .022)
    for i in range(40): a = R.uniform(.15, 2.99); d = R.uniform(1.6, 3.0); ov(math.cos(a) * d * 1.05, .026 + .0003 * i, 3.75 + math.sin(a) * d * .88, .13, .055, R.choice([OC, CR, '#c9843c']), R.uniform(0, 3), 10)
    for i, c in enumerate(('#e8622e', '#4aa8e0', '#4fbf6a', '#f6f3e6', '#9a6be0')): a = math.pi * (.5 + (2 - i) * .19 * -1); x, z = math.cos(a) * 1.95, 3.55 + math.sin(a) * 1.75; ov(x, .042, z, .21, .21, CR); ov(x, .046, z, .15, .15, c); [stroke([(x + math.cos(b) * .27, z + math.sin(b) * .27), (x + math.cos(b) * .36, z + math.sin(b) * .36)], .016, CR, .042, 2, False) for b in (k / 8 * math.tau for k in range(8))]
    Z0 = 1.72; m = lambda P: [(x, Z0 + z) for x, z in P]; stroke(m([(1.05, .15), (.55, .62), (-.25, .62), (-.95, .30), (-1.28, -.18)]), .34, F1, .034, 8)
    for k, c in enumerate((F2, F3, F1)): stroke(m([(1.05, .15 - .05 * k), (1.50 + .06 * k, -.25), (1.1, -.62 - .07 * k), (.2, -.66 - .10 * k), (-.55 + .25 * k, -.55 - .10 * k)]), .20, c, .038 + .004 * k, 8); ov(-.45 + .25 * k, .052 + .003 * k, Z0 - .56 - .10 * k, .24, .10, CR, -.15, 16)
    fl = lambda P, c, y: plate(m(P), y, c, back=False); fl([(-1.0, .32), (-.72, .12), (-.98, -.18), (-1.62, -.30), (-1.36, .14)], F1, .052); fl([(-1.05, .24), (-.92, .74), (-.76, .20)], F2, .054); fl([(-1.28, .16), (-1.26, .64), (-1.03, .26)], F2, .054); stroke(m([(-1.24, .03), (-1.13, -.03), (-1.02, .02)]), .016, GO, .058, 3, False); ov(.55, .050, Z0 + .50, .15, .15, GO); ov(.61, .054, Z0 + .53, .12, .13, F1); [ov(x, .054, Z0 + z, .035, .035, GO, n=10) for x, z in ((.2, .60), (-.02, .66), (-.24, .60), (-.44, .66))]
    ov(.18, .060, Z0 - .14, .40, .20, OC, .08); ov(-.30, .066, Z0 - .02, .20, .19, CR); [fl([(-.30 + math.cos(a - .28) * .17, math.sin(a - .28) * .17), (-.30 + math.cos(a) * .31, math.sin(a) * .31), (-.30 + math.cos(a + .28) * .17, math.sin(a + .28) * .17)], DK, .070) for a in (.35, .85, 1.35, 1.85, 2.35)]; fl([(-.30 + math.cos(a) * .19, math.sin(a) * .175) for a in (.1 + k / 12 * 2.6 for k in range(13))], DK, .071); [stroke(m([(-.30 + x - .045, -.05), (-.30 + x, -.075), (-.30 + x + .045, -.05)]), .010, DK, .074, 3, False) for x in (-.07, .07)]
    for i in range(20): x, z = R.uniform(-3.4, 3.4), R.uniform(1.2, 6.0); plate([(x + math.cos(a) * R.uniform(.05, .15), z + math.sin(a) * R.uniform(.05, .13)) for a in (k / 6 * math.tau for k in range(6))], .078, R.choice(['#5f5c84', '#565580']), back=False)
if __name__ == '__main__':
    ch, env, res = sys.argv[1:4]
    for n, f, (b, c) in (('ShadowMoth', moth, MOTH), ('RolyBeetle', beetle, BEETLE), ('WoodOwlet', owlet, OWL), ('JungleMonkey', monkey, MONKEY), ('RotHand', hand, HAND), ('SneezeShroom', sneezer, SHROOM)): make(ch, n, f, b, c)
    for n, f, a in (('BeetleBall', beetleball, 50), ('WoodAcorn', acorn, 50), ('JungleFruit', fruit, 50), ('JungleBanana', banana, 50), ('SleepFlower', lambda: flower(False), 45), ('WakeFlower', lambda: flower(True), 45), ('MoonGate', gate, 30), ('MoonGateLeaf', leaf, 30), ('OldPainting', painting, 30)): D.prop(env, n, f, a)
    assert len(NAMES) <= 64, len(NAMES); rows = [], []
    for i in range(64): c = [int(NAMES[i][k:k + 2], 16) for k in (1, 3, 5)] if i < len(NAMES) else [0, 0, 0]; g = GLOW.get(NAMES[i], 0) if i < len(NAMES) else 0; rows[0].extend(c + [255]); rows[1].extend([int(v * g) for v in c] + [255])
    open(os.path.join(res, 'WoodsPalette.bytes'), 'wb').write(bytes(rows[0] + rows[1])); print('OK', len(NAMES), 'colours')
