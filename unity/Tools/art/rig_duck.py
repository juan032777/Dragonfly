# THE TROPICAL BEACH OF LEVEL 2 (P's yes: Dec 31, 2026, 2:02 pm): the duck troopers, their parachutes, coconuts, palms and pineapples.
# Usage: python3 rig_duck.py <Art/Characters> <Art/Environments/Realm> <Resources/Realm>
#   Characters: DuckTrooper.fbx, DuckCaptain.fbx (red feather, same bones and clips)
#   Realm: DuckChuteRed/Yellow/Teal, BeachCoconut, CoconutPalm, CoconutPalmLean, PineapplePlant, PineappleOpen, PineappleTop
#   one picture of flat colours: DuckPalette.bytes (64 x 2, shader RealmSuit). Everything is modelled facing +y and turned round at the end, like rig_heron.py, whose helpers it uses.
import sys, os, math, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector as V, Matrix, Quaternion
from kit import reset
import rig_common as K, rig_heron as H
from rig_heron import T, RX, RY, RZ, ball, tube, spl, feather, put, PARTS, at
COL = {'green': '#2f9a63', 'green2': '#1f6f4b', 'chest': '#a5613a', 'cream': '#f6ead2', 'wing': '#c9b291', 'wing2': '#8f7458', 'bill': '#ffb02e', 'foot': '#e98a1e', 'coco': '#8a5a34', 'coco2': '#5f3a22', 'rim': '#fff3da', 'vine': '#5b7f3a', 'pure': '#ffffff', 'dark': '#141020', 'mouth': '#d8415a', 'red': '#ff5a4e',
       'fork': '#a9743f', 'fork2': '#7d5228', 'cred': '#ff6a55', 'cyel': '#ffc83a', 'cteal': '#4fc3b8', 'gold': '#ffd23a', 'rope': '#4a3a2c', 'trunk': '#a97a4f', 'trunk2': '#b98b5e', 'leaf': '#3fae54', 'leaf2': '#2c8b49', 'leaf3': '#7ccb4e', 'pine': '#e39a26', 'pine2': '#ffc93a', 'pine3': '#ffb62e', 'juice': '#fff0a8'}
GLOW = {'pure': .12, 'gold': .2, 'pine2': .10, 'red': .15}; H.NAMES[:] = list(COL); NAMES = H.NAMES
def dome(M_, r, col, u=16, v=10):
    b = bmesh.new(); bmesh.ops.create_uvsphere(b, u_segments=u, v_segments=v, radius=1); bmesh.ops.bisect_plane(b, geom=b.verts[:] + b.edges[:] + b.faces[:], plane_co=(0, 0, 0), plane_no=(0, 0, -1), clear_outer=True); bmesh.ops.holes_fill(b, edges=[e for e in b.edges if e.is_boundary]); bmesh.ops.transform(b, matrix=Matrix.Diagonal((*r, 1)), verts=b.verts); return put(b, col, M_)
def ring(c, R, r, col, M_=Matrix(), rot=Matrix(), sx=1, sy=1, n=18, m=6):
    c = V(c); q = rot.to_3x3(); P = [c + q @ V((math.cos(a) * R * sx, math.sin(a) * R * sy, 0)) for a in (k / n * math.tau for k in range(n))]; b = bmesh.new(); L = []
    for i, p in enumerate(P): t = (P[(i + 1) % n] - P[i - 1]).normalized(); u = (q @ V((0, 0, 1))).normalized(); w = t.cross(u); L.append([b.verts.new(p + (u * math.cos(a) + w * math.sin(a)) * r) for a in (k / m * math.tau for k in range(m))])
    for i in range(n): [b.faces.new((L[i][k], L[i][(k + 1) % m], L[(i + 1) % n][(k + 1) % m], L[(i + 1) % n][k])) for k in range(m)]
    return put(b, col, M_)
def blade(P, w, col, M_=Matrix(), nn=(0, 0, 1), th=.012):
    """a leaf along the points, w(t) = half its width; a little roof, both sides"""
    P = [V(p) for p in P]; N = len(P); b = bmesh.new(); A, B = [], []
    for i, p in enumerate(P):
        t = (P[min(N - 1, i + 1)] - P[max(0, i - 1)]).normalized(); s = t.cross(V(nn)).normalized(); u = s.cross(t).normalized(); q = w(i / (N - 1), i); A.append([b.verts.new(p + s * q - u * q * .35 + u * th), b.verts.new(p + u * th), b.verts.new(p - s * q - u * q * .35 + u * th)]); B.append([b.verts.new(p + s * q - u * q * .35 - u * th), b.verts.new(p - u * th), b.verts.new(p - s * q - u * q * .35 - u * th)])
    for i in range(N - 1):
        for k in (0, 1): b.faces.new((A[i][k], A[i][k + 1], A[i + 1][k + 1], A[i + 1][k])); b.faces.new((B[i][k], B[i + 1][k], B[i + 1][k + 1], B[i][k + 1]))
        b.faces.new((A[i][0], A[i + 1][0], B[i + 1][0], B[i][0])); b.faces.new((A[i][2], B[i][2], B[i + 1][2], A[i + 1][2]))
    return put(b, col, M_)
def slab(R, z0, z1, col, M_):
    b = bmesh.new(); t = [b.verts.new((x, y, z1(y))) for x, y in R]; o = [b.verts.new((x, y, z0)) for x, y in R]; n = len(R); b.faces.new(t); b.faces.new(o[::-1]); [b.faces.new((t[i], o[i], o[(i + 1) % n], t[(i + 1) % n])) for i in range(n)]; return put(b, col, M_)
# ================================================================ the duck, 1.45 m tall with his helmet
SH, EL, HA = (lambda s: V((s * .27, .03, .82))), (lambda s: V((s * .47, .07, .62))), (lambda s: V((s * .53, .24, .42)))
SL, PO, CO_ = V((.42, .52, .60)), V((.42, .45, .73)), V((0, .80, .60)); HEAD = T((0, .10, 1.12))
def bill(Q, col, th):
    b = bmesh.new(); R = []
    for y, w, h, z in ((.0, .115, .075, .0), (.08, .125, .065, -.012), (.17, .145, .050, -.014), (.26, .160, .040, .008), (.325, .125, .032, .026), (.345, .05, .02, .034)): R.append([b.verts.new((math.cos(a) * w, y, z + math.sin(a) * h * (th if math.sin(a) < 0 else 1))) for a in (k / 12 * math.tau for k in range(12))])
    for p, q in zip(R, R[1:]): [b.faces.new((p[k], p[(k + 1) % 12], q[(k + 1) % 12], q[k])) for k in range(12)]
    b.faces.new(R[0]); b.faces.new(R[-1]); return put(b, col, Q)
def duck_parts(captain):
    for s, sd in ((1, 'p'), (-1, 'n')):
        at('leg_' + sd); tube([(s * .15, 0, .36), (s * .16, .0, .20), (s * .165, -.01, .05)], [.055, .045, .04], 'foot', n=8); at('foot_' + sd); slab([(-.05, -.06), (.05, -.06), (.14, .20), (.07, .17), (0, .24), (-.07, .17), (-.14, .20)], 0, lambda y: .05 if y < .1 else .03, 'foot', T((s * .165, 0, 0)) @ RZ(-s * 14))
    at('body'); ball((0, 0, .58), (.34, .42, .34), 'cream', u=20, v=13); ball((0, .09, .67), (.315, .355, .27), 'chest', u=20, v=12); ring((0, .05, .66), .36, .034, 'vine', rot=RY(38) @ RX(8), sx=.97, sy=1.06); ring((0, .09, .935), .185, .045, 'rim')
    at('tail'); [feather((0, -.34, .62), ((k - 2) * .22, -1, .62), .34 - .03 * abs(k - 2), .08, 'green2' if k % 2 else 'cream', (0, -.5, 1), .02) for k in range(5)]; tube(spl([(0, -.42, .74), (0, -.60, .90), (0, -.56, 1.04), (0, -.47, .99)], 4), [.045, .04, .03, .01], 'green2', n=7)
    at('head'); h = HEAD; ball((0, 0, 0), (.245, .255, .245), 'green', h, u=18, v=12); ball((0, .02, -.09), (.235, .235, .19), 'green', h, u=16, v=9); bill(h @ T((0, .205, -.055)) @ RX(5), 'bill', .35); [ball((s * .055, .375, -.005), (.012, .02, .006), 'coco2', h, u=6, v=4) for s in (1, -1)]
    at('jaw'); bill(h @ T((0, .185, -.095)) @ RX(-4) @ Matrix.Scale(.88, 4), 'foot', .6); ball((0, .33, -.078), (.085, .12, .018), 'mouth', h, u=10, v=5)
    for s in (1, -1):
        E = h @ T((s * .112, .192, .052)) @ RZ(-s * 15); at('head'); ball((0, 0, 0), (.100, .062, .112), 'pure', E, u=14, v=9)
        at('look'); ball((-s * .018, .047, -.008), (.045, .022, .060), 'dark', E, u=10, v=7); ball((-s * .030, .066, .014), (.013, .007, .015), 'pure', E, u=6, v=4); tube([(s * .118, .040, .118), (0, .072, .082), (-s * .100, .072, .030)], [.018, .032, .022], 'green2', E, 7)
        at('xeyes'); [tube([V((math.cos(math.radians(a)) * q * .058, .066, math.sin(math.radians(a)) * q * .062)) for q in (-1, 1)], [.020, .020], 'dark', E, 6) for a in (45, -45)]
    at('helmet'); C = h @ T((0, -.02, .170)) @ RX(9); dome(C, (.292, .300, .245), 'coco', 20, 12); ring((0, 0, 0), .287, .030, 'rim', C, sy=1.03, n=20)
    [ball((x, 0, z), (.026, .014, .028), 'coco2', C @ T((0, .272, .105)) @ RX(22), u=8, v=5) for x, z in ((-.055, 0), (.055, 0), (0, -.075))]
    for k in range(5): a = k * 1.256; feather((math.cos(a) * .03, math.sin(a) * .03, .236), (math.cos(a) * .7, math.sin(a) * .7, 1), .10, .018, 'coco2', (math.cos(a), math.sin(a), 0), .006, C)
    if captain: tube(spl([(0, .10, .22), (0, .02, .40), (0, -.14, .50), (0, -.32, .46)], 4), [.03, .055, .05, .012], 'red', C, 8)
    for s in (1, -1): tube(spl([(s * .275, 0, .15), (s * .245, .09, -.10), (s * .10, .13, -.235), (0, .14, -.25)], 3), [.016, .016], 'coco2', h, 5, bone='head')
    for s, sd in ((1, 'p'), (-1, 'n')):
        A, E, W = SH(s), EL(s), HA(s); tube(spl([A, E, W], 5), [.088, .088, .066], 'wing', n=10, bone='WING' + sd); d = (W - E).normalized()
        for k in (-1, 0, 1): sd_ = d.cross(V((0, 1, .3))).normalized(); feather(W - d * .05, d + sd_ * k * .40, .17, .042, 'wing2' if k else 'wing', (0, 1, .3), .022, bone='tip_' + sd)
    # slingshot (bone `sling`), its rubber band and pouch (bone `pouch`)
    at('sling'); G = T(SL); tube([(0, 0, -.24), (0, 0, .05)], [.036, .042], 'fork', G, 8); tube([(0, 0, -.13), (0, 0, -.01)], [.047, .047], 'vine', G, 8)
    for s in (1, -1): tube(spl([(0, 0, .03), (s * .09, 0, .11), (s * .15, 0, .21), (s * .155, 0, .32)], 3), [.042, .036, .030, .030], 'fork', G, 8); tube([SL + V((s * .155, -.01, .28)), SL + V((s * .155, -.01, .28)).lerp(PO - SL + V((s * .07, 0, 0)), .5), PO + V((s * .07, 0, 0))], [.013, .012], 'red', n=6, bone='BAND')
    at('pouch'); ball(PO, (.085, .03, .055), 'fork2', u=10, v=6)
Z = RZ(180)
def rig(name, captain):
    reset(); PARTS.clear(); duck_parts(captain); q = lambda a: tuple(Z @ V(a)); hc = HEAD @ V((0, 0, 0))
    B = [('root', (0, 0, 0), (0, .2, 0), None), ('body', (0, 0, .36), (0, 0, .90), 'root'), ('head', (0, .08, .95), hc + V((0, 0, .1)), 'body'), ('jaw', hc + V((0, .17, -.09)), hc + V((0, .45, -.09)), 'head'), ('look', hc + V((0, .10, .05)), hc + V((0, .3, .05)), 'head'), ('xeyes', hc + V((0, .12, .05)), hc + V((0, .32, .05)), 'head'), ('helmet', hc + V((0, -.02, .17)), hc + V((0, -.02, .4)), 'head'), ('tail', (0, -.34, .64), (0, -.6, .8), 'body'), ('sling', SL, SL + V((0, 0, .3)), 'body'), ('pouch', PO, PO + V((0, -.1, 0)), 'body'), ('coco', CO_, CO_ + V((0, 0, .15)), 'body')]
    for s, sd in ((1, 'p'), (-1, 'n')): B += [('wing_' + sd, SH(s), EL(s), 'body'), ('tip_' + sd, EL(s), HA(s), 'wing_' + sd), ('leg_' + sd, (s * .15, 0, .36), (s * .165, -.01, .05), 'root'), ('foot_' + sd, (s * .165, -.01, .05), (s * .165, .2, .02), 'leg_' + sd)]
    arm = K.make_armature('DuckRig', [(n, q(a), q(b), p) for n, a, b, p in B]); objs = []
    for o, b in PARTS:
        if b == 'BAND':
            g, g2 = o.vertex_groups.new(name='sling'), o.vertex_groups.new(name='pouch'); a = SL.y - .01
            for v in o.data.vertices: t = max(0, min(1, (v.co.y - a) / (PO.y - a))); g.add([v.index], 1 - t, 'REPLACE'); g2.add([v.index], t, 'REPLACE')
        o.data.transform(Z)
        if b.startswith('WING'): K.skin(o, arm, candidates=lambda p, s=b[-1]: ['wing_' + s, 'tip_' + s], falloff=5)
        elif b != 'BAND': K.skin(o, arm, rigid=b)
        objs.append(o)
    me = K.join(objs, name); K.bind(me, arm); dress(me, 55); return arm, me
def dress(me, a):
    me.data.materials.clear(); me.data.materials.append(bpy.data.materials.new('DuckPalette')); [setattr(p, 'use_smooth', True) for p in me.data.polygons]; me.data.set_sharp_from_angle(angle=math.radians(a))
about = lambda p, R: T(V(p)) @ R.to_4x4() @ T(-V(p))
def aim(S, A, B_, W, pole):
    """two bones, shoulder S: turn them so that the hand is at W and the elbow points to `pole`"""
    l1, l2 = (A - S).length, (B_ - A).length; d = W - S; L = min(d.length, (l1 + l2) * .995); L = max(L, .05); more = min(.34, max(0, d.length - L)); d = d.normalized(); W = S + d * L; c = (l1 * l1 + L * L - l2 * l2) / (2 * l1 * L); c = max(-1, min(1, c)); o = V(pole) - d * V(pole).dot(d); o = o.normalized() if o.length > 1e-4 else V((0, 0, -1)); E = S + d * l1 * c + o * l1 * math.sqrt(1 - c * c)
    q1 = (A - S).rotation_difference(E - S); q2 = (B_ - A).rotation_difference(q1.inverted() @ (W - E)); return q1, q2, q1.inverted() @ (d * more)          # a cartoon arm may stretch a little
REST = dict(z=0, y=0, body=(0, 0, 0), head=(0, 0, 0), jaw=0, tail=0, legs=(0, 0), feet=(0, 0), lift=(0, 0), wide=0, hp=(.40, .30, .50), hn=(-.46, .22, .46), pole=(1, -.4, -.5), sl=(.40, .33, .56), slr=(-20, 0, 0), pull=None, co=(0, .5, .6), dizzy=0, hel=(0, 0))
def pose(k):
    k = {**REST, **k}; D = {}; e = lambda r: RZ(r[2]) @ RY(r[1]) @ RX(r[0]); D['root'] = T((0, k['y'], k['z'])); D['body'] = about((0, 0, .36), e(k['body']))
    D['head'] = about((0, .08, .95), e(k['head'])); D['jaw'] = about(HEAD @ V((0, .17, -.09)), RX(-k['jaw'])); D['tail'] = about((0, -.34, .64), e((k['tail'], 0, 0))); D['helmet'] = T((0, 0, k['hel'][0])) @ about(HEAD @ V((0, -.02, .17)), RY(k['hel'][1]))
    for s, sd, h in ((1, 'p', 'hp'), (-1, 'n', 'hn')): a, b, more = aim(SH(s), EL(s), HA(s), V(k[h]), (s * k['pole'][0], k['pole'][1], k['pole'][2])); D['wing_' + sd] = about(SH(s), a.to_matrix()); D['tip_' + sd] = T(more) @ about(EL(s), b.to_matrix())
    for i, (s, sd) in enumerate(((1, 'p'), (-1, 'n'))): D['leg_' + sd] = T((0, 0, k['lift'][i])) @ about((s * .15, 0, .36), RY(-s * k['wide']) @ RX(k['legs'][i])); D['foot_' + sd] = about((s * .165, -.01, .05), RX(k['feet'][i]))
    S = T(V(k['sl'])) @ e(k['slr']) @ T(-SL); D['sling'] = S; D['pouch'] = S if k['pull'] is None else T(V(k['pull']) - PO); D['coco'] = T(V(k['co']) - CO_); z = float(k['dizzy'] > .3); D['look'] = ('s', max(.001, 1 - z)); D['xeyes'] = ('s', max(.001, z)); return D
def mix(a, b, t):
    if a is None or b is None: return a if t < .5 else b
    return tuple(mix(x, y, t) for x, y in zip(a, b)) if isinstance(a, tuple) else a + (b - a) * t
def clip(arm, name, L, keys, loop=False, ease=True):
    """keys: frame -> pose words; every frame is written, so nothing swings between two keys"""
    if not arm.animation_data: arm.animation_data_create()
    act = bpy.data.actions.new(name); act.use_fake_user = True; arm.animation_data.action = act; F = keys if callable(keys) else None; K_ = None if F else sorted(keys.items()); Zi = Z.inverted()
    for f in range(L + 1):
        if F: k = {**REST, **F(f / L)}
        else:
            i = max(j for j, (g, _) in enumerate(K_) if g <= f); g, a = K_[i]; h, b = K_[min(len(K_) - 1, i + 1)]; t = 0 if h == g else (f - g) / (h - g); t = t * t * (3 - 2 * t) if ease else t; A, B = {**REST, **a}, {**REST, **b}; k = {n: mix(A[n], B[n], t) for n in REST}
        for n, d in pose(k).items():
            pb = arm.pose.bones[n]; pb.rotation_mode = 'QUATERNION'; pb.scale = (1, 1, 1)
            if d[0] == 's' if isinstance(d, tuple) else False: pb.scale = (d[1],) * 3; pb.location = (0, 0, 0); pb.rotation_quaternion = (1, 0, 0, 0)
            else:
                R = pb.bone.matrix_local; m = R.inverted() @ (Z @ d @ Zi) @ R; l, q, _ = m.decompose(); 
                if f and q.dot(pb.rotation_quaternion) < 0: q = -q
                pb.location = l; pb.rotation_quaternion = q
            pb.keyframe_insert('location', frame=f); pb.keyframe_insert('rotation_quaternion', frame=f); pb.keyframe_insert('scale', frame=f)
    act.frame_range = (0, L); tr = arm.animation_data.nla_tracks.new(); tr.name = name; tr.strips.new(name, 0, act); arm.animation_data.action = None
    for pb in arm.pose.bones: pb.matrix_basis = Matrix()
s_ = lambda t, k=1, o=0: math.sin(math.tau * k * t + o)
def clips(arm):
    A = lambda n, L, k, loop=False, ease=True: clip(arm, n, L, k, loop, ease); HOLD = dict(hp=(.30, .46, .62), sl=(.30, .53, .66), slr=(8, 0, 0), hn=(-.20, .42, .52), co=(-.13, .46, .62))          # slingshot in one hand, a coconut under the other wing
    A('Idle', 60, lambda t: dict(HOLD, body=(1.5 * s_(t, 2), 0, 0), head=(0, 0, 14 * s_(t)), tail=6 * s_(t, 4), z=0))
    A('March', 24, lambda t: dict(HOLD, z=.03 * abs(s_(t)), body=(-4, 7 * s_(t), 5 * s_(t)), head=(3, -5 * s_(t), -4 * s_(t)), legs=(42 * s_(t), -42 * s_(t)), lift=(.07 * max(0, s_(t, 1, 1.57)), .07 * max(0, -s_(t, 1, 1.57))), feet=(-30 * s_(t), 30 * s_(t)), tail=9 * s_(t, 2)))
    up = dict(hp=(.44, .04, 1.38), hn=(-.44, .04, 1.38), pole=(1, -.3, .15), sl=(.29, -.17, .56), slr=(0, -30, -60))          # slingshot in his belt
    A('Float', 40, lambda t: dict(up, body=(4 * s_(t), 5 * s_(t, 1, 1), 0), legs=(16 + 16 * s_(t), 16 - 16 * s_(t)), feet=(-26, -26), jaw=9 + 6 * s_(t, 2), head=(-10, 0, 12 * s_(t)), wide=4))
    A('Land', 20, {0: dict(up, legs=(18, 18)), 5: dict(up, hp=(.60, .2, .9), hn=(-.60, .2, .9), z=-.13, legs=(38, 38), lift=(.10, .10), feet=(-38, -38), body=(-14, 0, 0), hel=(.07, 0), jaw=14), 11: dict(HOLD, z=.02), 20: HOLD})
    draw = dict(hp=(.12, .74, .68), sl=(.10, .80, .70), slr=(0, 0, 0), wide=6, legs=(14, -14), feet=(-14, 14))
    A('Shoot', 44, {0: HOLD, 8: dict(draw, hn=(.06, .64, .84), pull=(.08, .68, .84), co=(.06, .69, .86)), 20: dict(draw, hn=(-.32, .22, .88), pull=(-.20, .36, .92), co=(-.20, .44, .92), body=(3, 0, 8), head=(0, 0, -8), pole=(1, -.6, .2)), 29: dict(draw, hn=(-.34, .20, .88), pull=(-.21, .33, .92), co=(-.21, .41, .92), body=(3, 0, 9), head=(0, 0, -9), pole=(1, -.6, .2)), 30: dict(draw, hn=(-.36, .16, .90), pull=(.10, .96, .92), co=(.1, 1.0, .92), body=(-4, 0, 4), jaw=22, pole=(1, -.6, .2)), 34: dict(draw, hn=(-.38, .16, .84), pull=(.10, .72, .86), co=(.1, 1.0, .92), jaw=20), 44: dict(HOLD, jaw=0)})
    belt = dict(sl=(.29, -.17, .56), slr=(0, -30, -60)); low = dict(belt, body=(-46, 0, 0), head=(20, 0, 0), hp=(.19, .60, .85), hn=(-.19, .60, .85), pole=(1, 0, .2), co=(0, .70, .87), wide=8, z=-.02)
    over = dict(belt, hp=(.19, -.01, 1.60), hn=(-.19, -.01, 1.60), pole=(1, -.2, 0), co=(0, 0, 1.76), body=(10, 0, 0), head=(-6, 0, 0), legs=(20, -20), feet=(-20, 20), jaw=14)
    A('PickUp', 34, {0: dict(HOLD), 13: low, 18: low, 25: dict(over, body=(-14, 0, 0), hp=(.19, .54, 1.30), hn=(-.19, .54, 1.30), co=(0, .62, 1.40), jaw=2), 34: dict(over, jaw=4)})
    A('Throw', 28, {0: dict(over, jaw=4), 9: dict(over, body=(20, 0, 0), hp=(.19, -.16, 1.55), hn=(-.19, -.16, 1.55), co=(0, -.18, 1.71)), 12: dict(over, body=(-8, 0, 0), hp=(.19, .36, 1.50), hn=(-.19, .36, 1.50), co=(0, .42, 1.63), jaw=20), 14: dict(belt, body=(-26, 0, 0), hp=(.18, .62, 1.14), hn=(-.18, .62, 1.14), co=(0, .80, 1.26), pole=(1, 0, -.4), jaw=26, legs=(-18, 20), feet=(18, -20), head=(12, 0, 0)), 18: dict(belt, body=(-32, 0, 0), hp=(.24, .60, .70), hn=(-.24, .60, .70), co=(0, 1.0, 1.1), jaw=22, head=(16, 0, 0)), 28: HOLD}, ease=False)
    A('Bump', 20, {0: HOLD, 4: dict(belt, y=.10, body=(-24, 0, 0), head=(-16, 0, 0), hp=(.56, .30, .96), hn=(-.56, .30, .96), jaw=24, hel=(.10, 8), legs=(-24, 12)), 10: dict(belt, y=.05, body=(12, 0, 0), hp=(.60, .10, .90), hn=(-.60, .10, .90), jaw=10, hel=(.0, -6)), 20: HOLD})
    sit = dict(belt, z=-.21, body=(12, 0, 0), legs=(82, 82), feet=(-14, -14), wide=16, hp=(.52, .22, .52), hn=(-.52, .22, .52), pole=(1, -.4, .2), dizzy=1, head=(-20, 0, 0), jaw=14, hel=(.045, -9))
    A('Bonk', 26, {0: HOLD, 4: dict(belt, z=.12, body=(-8, 0, 0), head=(-26, 0, 0), hp=(.60, .10, 1.0), hn=(-.60, .10, 1.0), jaw=26, hel=(.05, 0), dizzy=1), 13: dict(sit, z=-.25, body=(24, 0, 0), hel=(.09, 12)), 18: dict(sit, z=-.17), 26: sit})
    A('Dizzy', 48, lambda t: dict(sit, body=(12 + 5 * s_(t, 1, 1.57), 7 * s_(t), 0), head=(-20 + 6 * s_(t, 1, 1), 9 * s_(t, 1, .6), 0), jaw=12 + 5 * s_(t, 2)), True)
# ================================================================ things without bones
def prop(out, name, fn, smooth=50, turn=180): reset(); PARTS.clear(); at('body'); fn(); me = K.join([o for o, _ in PARTS], name); me.data.transform(RZ(turn)); dress(me, smooth); bpy.ops.object.select_all(action='SELECT'); bpy.ops.export_scene.fbx(filepath=os.path.join(out, name + '.fbx'), use_selection=True, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE'); print(name, K.tri_count([me]), [round(v, 2) for v in me.dimensions])
def chute(col, R=1.5, h=1.0, z0=2.65, n=10):
    m = 7; A = lambda i, j: (lambda a, t: V((math.cos(a) * R * math.sin(t) * (1 - .05 * math.cos(n * a)), math.sin(a) * R * math.sin(t) * (1 - .05 * math.cos(n * a)), z0 + h * math.cos(t) - (.10 * (1 - abs(math.sin(a * n / 2))) * (j / m) ** 6))))(i / (n * 3) * math.tau, j / m * math.pi * .52)
    for g in range(n):
        b = bmesh.new(); G = [[b.verts.new(A(g * 3 + i, j)) for j in range(m + 1)] for i in range(4)]
        for i in range(3): [b.faces.new((G[i][j], G[i][j + 1], G[i + 1][j + 1], G[i + 1][j])) for j in range(m)]
        bmesh.ops.remove_doubles(b, verts=b.verts[:], dist=1e-4); bmesh.ops.recalc_face_normals(b, faces=b.faces[:]); r = bmesh.ops.extrude_face_region(b, geom=b.faces[:]); bmesh.ops.translate(b, vec=(0, 0, -.035), verts=[v for v in r['geom'] if isinstance(v, bmesh.types.BMVert)]); put(b, (col, 'rim')[g % 2])
        p = A(g * 3, m); s = 1 if p.x > 0 else -1; tube([p, (s * .44, .04, 1.38)], [.013, .013], 'rope', n=4)
    ball((0, 0, z0 + h + .02), (.13, .13, .08), 'gold', u=8, v=5)
def coconut(): ball((0, 0, 0), (.2, .2, .216), 'coco', u=16, v=11); [ball((x * .2, .188, z * .2), (.031, .022, .033), 'coco2', u=8, v=5) for x, z in ((-.28, .22), (.28, .22), (0, -.18))]
def palm(H_, bend, seed, fr, L):
    q = random.Random(seed); P = spl([(0, 0, -.3), (bend[0] * .12, bend[1] * .12, H_ * .33), (bend[0] * .45, bend[1] * .45, H_ * .70), (bend[0], bend[1], H_)], 10); N = len(P); m = int(H_ * 1.9); f = lambda t: P[min(N - 1, int(t))].lerp(P[min(N - 1, int(t) + 1)], t - int(t))
    for k in range(m): a, c = f(k / m * (N - 1)), f((k + 1) / m * (N - 1)); r = .30 - .13 * k / m + (.12 if k == 0 else 0); tube([a, c + (c - a) * .12], [r * .90, r * 1.10], 'trunk2' if k % 2 else 'trunk', n=9)
    top = P[-1]; n = 13
    for k in range(fr):
        a = k / fr * math.tau + q.uniform(-.2, .2); d = V((math.cos(a), math.sin(a), .12 + .25 * (k % 2))).normalized(); l = L * q.uniform(.88, 1.08); sag = .62 + .16 * (1 - k % 2); Q = [top + d * l * t + V((0, 0, 1)) * (l * .34 * math.sin(t * 1.5) - l * sag * t * t) for t in (i / n for i in range(n + 1))]
        blade(Q, lambda t, i: .56 * (math.sin(min(1, t * 1.25 + .10) * math.pi * .5) * (1 - t ** 3.2) + .02) * (1 if i % 2 else .62), ('leaf', 'leaf2')[k % 2], th=.018); tube([p + V((0, 0, .04)) for p in Q[:-2]], [.05, .012], 'leaf3', n=4)
    print('   top', [round(v, 2) for v in top])
def crown(Q):
    for r, (m, l, o) in enumerate(((6, .42, .75), (6, .50, .45), (4, .56, .16))):
        for k in range(m): a = k / m * math.tau + r * .5; d = V((math.cos(a), math.sin(a), 0)); blade([d * (.05 + o * l * t * (.5 + .6 * t)) + V((0, 0, l * (t - .18 * o * t * t))) for t in (i / 3 for i in range(4))], lambda t, i: .062 * (1 - t ** 1.6) + .004, ('leaf2', 'leaf', 'leaf3')[r], Q)
def pineapple(open_):
    z0, hh, rr = .85, .46, .33
    for k in range(13): a = k / 13 * math.tau + .2; e = 1 if k % 2 else .75; d = V((math.cos(a), math.sin(a), 0)); blade([d * (.10 + e * .85 * t) + V((0, 0, .12 + e * (1.25 * t - 1.05 * t * t))) for t in (i / 5 for i in range(6))], lambda t, i: .085 * (1 - t ** 1.8) + .004, ('leaf2', 'leaf')[k % 2])
    ball((0, 0, z0), (rr, rr, hh), 'pine', u=16, v=11)
    for i in range(8):
        t = (i + .5) / 8; z = -math.cos(t * math.pi) * hh; r = rr * math.sin(t * math.pi); c = max(5, round(r / rr * 13))
        if open_ and i == 7: continue
        for j in range(c):
            a = (j + .5 * (i % 2)) / c * math.tau; nn = V((math.cos(a) * r / rr ** 2, math.sin(a) * r / rr ** 2, z / hh ** 2)).normalized(); o = nn.to_track_quat('Z', 'Y').to_matrix().to_4x4(); b = bmesh.new(); p = [b.verts.new((.072 * math.cos(g), .072 * math.sin(g), -.01)) for g in (h * math.tau / 6 for h in range(6))]; u = [b.verts.new((.045 * math.cos(g), .045 * math.sin(g), .032)) for g in (h * math.tau / 6 for h in range(6))]; b.faces.new(u); [b.faces.new((p[h], p[(h + 1) % 6], u[(h + 1) % 6], u[h])) for h in range(6)]; put(b, 'pine2' if (i + j) % 3 else 'pine3', T((r * math.cos(a), r * math.sin(a), z0 + z)) @ o)
    if open_: ball((0, 0, z0 + hh - .055), (.19, .19, .05), 'juice', u=14, v=6); ring((0, 0, z0 + hh - .05), .185, .03, 'pine2', n=14, m=5)
    else: crown(T((0, 0, z0 + hh - .05)))
def top(): ball((0, 0, -.02), (.20, .20, .10), 'pine2', u=14, v=8); ball((0, 0, -.075), (.165, .165, .06), 'juice', u=14, v=6); crown(Matrix())
if __name__ == '__main__':
    ch, env, res = sys.argv[1:4]
    for n, c in (('DuckTrooper', False), ('DuckCaptain', True)): arm, me = rig(n, c); clips(arm); K.export_fbx(os.path.join(ch, n + '.fbx'), arm, me); print(n, K.tri_count([me]), [round(v, 2) for v in me.dimensions])
    for n, c in (('Red', 'cred'), ('Yellow', 'cyel'), ('Teal', 'cteal')): prop(env, 'DuckChute' + n, lambda: chute(c), 40)
    prop(env, 'BeachCoconut', coconut, 60); prop(env, 'CoconutPalm', lambda: palm(7.2, (1.5, .4), 14, 9, 3.5), 35); prop(env, 'CoconutPalmLean', lambda: palm(6.4, (4.2, 0), 21, 10, 4.0), 35); prop(env, 'PineapplePlant', lambda: pineapple(False), 35); prop(env, 'PineappleOpen', lambda: pineapple(True), 35); prop(env, 'PineappleTop', top, 35)
    rows = [], []
    for i in range(64): c = [int(COL[NAMES[i]][k:k + 2], 16) for k in (1, 3, 5)] if i < len(NAMES) else [0, 0, 0]; g = GLOW.get(NAMES[i], 0) if i < len(NAMES) else 0; rows[0].extend(c + [255]); rows[1].extend([int(v * g) for v in c] + [255])
    open(os.path.join(res, 'DuckPalette.bytes'), 'wb').write(bytes(rows[0] + rows[1])); print(len(NAMES), 'colours')
