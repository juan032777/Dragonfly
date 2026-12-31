# HERU, THE MYTHICAL STARLIGHT, for riding in level 4 (P's yes: Dec 31, 2026, 2:39 pm). Same look as the fox of the open world (rig_fox.py), more triangles because he stands close, new moves, and a bone `seat` for Flex.
# Usage: python3 rig_heru.py <Art/Characters> <Resources/Realm>      writes HeruLite.fbx (colours: the same NightPalette.bytes, it is only read). MysticFoxLite.fbx stays as it is.
import sys, os, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
from mathutils import Vector as V, Matrix
from kit import reset
import types
import rig_common as K, rig_duck as D, night_lite as N
from rig_heron import T, RX, RY, RZ
LG = {'fp': ((.072, -.255, .520), (.080, -.235, .330), (.080, -.262, .165), (.080, -.262, .050)), 'fn': ((-.072, -.255, .520), (-.080, -.235, .330), (-.080, -.262, .165), (-.080, -.262, .050)), 'bp': ((.074, .235, .510), (.092, .130, .335), (.088, .300, .205), (.088, .262, .050)), 'bn': ((-.074, .235, .510), (-.092, .130, .335), (-.088, .300, .205), (-.088, .262, .050))}
LEGS = ('fp', 'fn', 'bp', 'bn'); STAND = {'fp': V((.080, -.270, .050)), 'fn': V((-.080, -.270, .050)), 'bp': V((.088, .290, .050)), 'bn': V((-.088, .290, .050))}
# the open-world fox is modelled with one paw lifted and his hind legs apart; for running he is built standing evenly on all four
_s = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'rig_fox.py')).read(); _i = _s.index("    LG = {'fp'"); _j = _s.index('\n', _i); _s = _s[:_i] + '    LG = ' + repr(LG) + _s[_j:]; _s = _s.replace("k != 'fn'", 'True').replace("k == 'fn'", 'False'); F = types.ModuleType('rig_fox_even'); F.__file__ = __file__; exec(compile(_s, 'rig_fox_even', 'exec'), F.__dict__)
about = lambda p, R: T(V(p)) @ R.to_4x4() @ T(-V(p)); e = lambda r: RZ(r[2]) @ RY(r[1]) @ RX(r[0])
Z0 = (0., 0., 0.); REST = dict(at=Z0, body=Z0, neck=Z0, head=Z0, jaw=0., ears=(0., 0.), legs=((0., 0., 0.),) * 4, tail=(0., 0., 0.), wrap=0., wave=1., ph=0.)          # legs: how far back, how high, tilt of the paw
def pose(k):
    k = {**REST, **k}; O = {'root': T(V(k['at'])), 'body': about((0, 0, .54), e(k['body'])), 'neck': about((0, -.30, .60), e(k['neck'])), 'head': about((0, -.44, .82), e(k['head'])), 'jaw': about((0, -.50, .795), RX(k['jaw'])), 'seat': Matrix()}
    for s, sd in ((1, 'p'), (-1, 'n')): O['ear_' + sd] = about((s * .075, -.46, .93), RX(-k['ears'][0]) @ RY(s * k['ears'][1]))
    inv = (O['root'] @ O['body']).inverted()
    for l, (back, up, tilt) in zip(LEGS, k['legs']):
        a, b, c, d = (V(q) for q in LG[l]); hind = l[0] == 'b'; w = STAND[l] + V((0, back, up)); fo = RX(-tilt).to_3x3() @ V((0, .036 if hind else 0, .150 if hind else .115)); d2, c2 = inv @ w, inv @ (w + fo)
        q1, q2, more = D.aim(a, b, c, c2, (0, -1, .1) if hind else (0, 1, -.1) if l == 'fp' else (0, 1, -.1)); q3 = (d - c).rotation_difference((q1 @ q2).inverted() @ (d2 - c2)); O['up_' + l] = about(a, q1.to_matrix()); O['lo_' + l] = T(more) @ about(b, q2.to_matrix()); O['ft_' + l] = about(c, q3.to_matrix())
    for i, P in enumerate(F.TAILS):
        side = (0, 1, -1)[i]
        if k['wrap'] > .5:          # lying down: the tails go round to his right side and forward along the ground
            q = Matrix.Identity(3)
            for j, (x, y, z) in enumerate((((-.62, .62, -.10), (-.95, -.30, -.02), (-.30, -.95, .02)), ((-.35, .85, -.12), (-1.0, .15, -.06), (-.62, -.78, .02)), ((-.80, .40, .14), (-.72, -.66, .08), (-.05, -1.0, -.02)))[i]):
                h = F.cat(P, j / 3); u = (F.cat(P, (j + 1) / 3) - h).normalized(); w = V((x, y, z + .03 * math.sin(k['ph'] + i + j))).normalized(); a = u.rotation_difference(q.inverted() @ w).to_matrix(); O['t%d_%d' % (i, j + 1)] = about(h, a); q = q @ a
            continue
        for j in range(1, 4): p = k['ph'] - j * .8; m = k['wave']; O['t%d_%d' % (i, j)] = about(F.cat(P, (j - 1) / 3), RZ(m * (3 + 2.4 * j) * math.sin(p + i * 2.3)) @ RX(k['tail'][j - 1] + m * (2 + 1.4 * j) * math.sin(p + i * 1.9)))
    return O
s_ = lambda t, k=1, o=0: math.sin(math.tau * k * t + o)
def step(t, reach, lift, on=.42):
    """one leg over one stride: on the ground from front to back, then through the air to the front"""
    t %= 1
    if t < on: u = t / on; return (-reach + 2 * reach * u, 0., 0.)
    u = (t - on) / (1 - on); c = .5 - .5 * math.cos(math.pi * u); return (reach - 2 * reach * c, lift * math.sin(math.pi * u), 42 * math.sin(math.tau * u * .85))
def gallop(t, reach=.26, lift=.15, hop=.05, pitch=7, low=0., **more):
    L = tuple(step(t + o, reach, lift) for o in (.50, .60, .0, .10)); k = dict(at=(0, 0, hop * max(-.3, s_(t, 1, 1.0)) - low), body=(pitch * s_(t, 1, -.4), 1.5 * s_(t), 0), neck=(-pitch * .7 * s_(t, 1, -.4), 0, 0), head=(-2 * s_(t, 1, .4), 0, 0), legs=L, tail=(-14 + 6 * s_(t), -14 + 8 * s_(t, 1, -.8), -10 + 10 * s_(t, 1, -1.6)), wave=.8, ph=math.tau * t); k.update(more); return k
def clips(arm):
    A = lambda n, L, k, loop=False, ease=True: D.clip(arm, n, L, k, loop, ease); four = lambda f, b: (f, f, b, b)
    A('Idle', 96, lambda t: dict(ph=math.tau * t, neck=(1.5 * s_(t), 0, 8 * s_(t)), head=(0, 6 * s_(t, 1, .8), 4 * s_(t)), ears=(0, 8 * max(0, s_(t, 3)) ** 8)), True)
    A('Walk', 32, lambda t: dict(legs=tuple(step(t + o, .13, .07, .62) for o in (.0, .5, .25, .75)), at=(0, 0, .008 * s_(t, 2)), body=(0, 2 * s_(t), 0), neck=(2 * s_(t, 2), 0, 0), ph=math.tau * t), True)
    A('Gallop', 16, lambda t: gallop(t), True)
    A('Dash', 12, lambda t: gallop(t, .32, .12, .03, 5, .055, neck=(36 - 4 * s_(t), 0, 0), head=(-10, 0, 0), ears=(52, 0), tail=(-34 + 4 * s_(t), -34, -26), wave=.5), True)          # head down, everything goes to pieces in front of him
    A('Duck', 16, lambda t: gallop(t, .20, .07, .012, 2, .165, neck=(48, 0, 0), head=(-34, 0, 0), ears=(66, 0), tail=(-38, -36, -22), wave=.4), True)
    A('Scared', 14, lambda t: gallop(t, .25, .16, .06, 9, .03, head=(-6, 8 * s_(t), 20 * s_(t)), ears=(70, 24), jaw=12 + 6 * s_(t, 2), tail=(-48, -40, 4), wave=1.2), True)
    fly = dict(body=(-12, 0, 0), legs=((-.16, .20, 50), (-.10, .24, 60), (.26, .10, 50), (.30, .14, 60)), neck=(4, 0, 0), ears=(20, 0), tail=(-24, -20, -16)); squat = dict(at=(0, 0, -.13), body=(4, 0, 0), neck=(14, 0, 0), head=(-8, 0, 0), ears=(24, 0), tail=(-10, 10, 10))
    A('Jump', 14, {0: {}, 4: squat, 9: dict(fly, at=(0, 0, .05), body=(-22, 0, 0), legs=((-.12, .22, 60), (-.08, .24, 60), (.22, .0, 40), (.24, .0, 40))), 14: fly})
    A('Air', 24, lambda t: dict(fly, body=(-6 + 5 * s_(t), 0, 0), ph=math.tau * t, tail=(-24 + 6 * s_(t), -20 + 6 * s_(t, 1, -.8), -16), wave=1.3), True)
    A('Land', 12, {0: dict(fly, body=(10, 0, 0), legs=((-.14, .08, 10), (-.10, .10, 10), (.12, .16, 40), (.14, .18, 40))), 4: dict(at=(0, 0, -.15), body=(7, 0, 0), neck=(18, 0, 0), head=(-14, 0, 0), legs=((-.04, 0, 0), (-.02, 0, 0), (-.04, 0, 0), (-.02, 0, 0)), tail=(10, 14, 14)), 12: {}})
    A('Skid', 22, {0: gallop(.5), 6: dict(at=(0, 0, -.11), body=(-9, 0, 0), neck=(-14, 0, 0), head=(12, 0, 0), ears=(30, 10), jaw=10, legs=((-.20, 0, -10), (-.16, 0, -10), (-.16, 0, 0), (-.12, 0, 0)), tail=(14, 18, 18)), 14: dict(at=(0, 0, -.10), body=(-8, 0, 0), neck=(-10, 0, 0), legs=((-.19, 0, -10), (-.15, 0, -10), (-.15, 0, 0), (-.11, 0, 0)), tail=(10, 12, 12)), 22: {}})
    A('Hit', 24, {0: {}, 7: dict(body=(-34, 0, 0), at=(0, 0, .02), neck=(-10, 0, 0), head=(16, 0, 10), jaw=30, ears=(60, 20), legs=((-.10, .40, 60), (-.02, .34, 70), (-.10, 0, 0), (-.06, 0, 0)), tail=(-20, -12, 0)), 12: dict(body=(-30, 5, 0), at=(0, 0, .02), neck=(-6, 0, 0), head=(10, 0, -14), jaw=24, ears=(60, 20), legs=((-.04, .34, 70), (-.12, .40, 60), (-.10, 0, 0), (-.06, 0, 0)), tail=(-22, -14, 0)), 24: dict(ears=(50, 20), head=(-4, 0, 0))})
    A('SideStep', 20, {0: dict(neck=(0, 0, 10)), 6: dict(at=(.10, 0, .04), body=(0, -5, 0), legs=((0, .10, 20), (0, .02, 0), (0, .10, 20), (0, .02, 0)), neck=(-4, 0, -18), head=(0, 8, -8), tail=(8, 6, 0)), 12: dict(at=(.02, 0, -.02), body=(0, 3, 0), legs=((0, 0, 0), (0, .06, 10), (0, 0, 0), (0, .06, 10)), neck=(-6, 0, -26), head=(4, 10, -14)), 20: dict(neck=(-6, 0, -26), head=(4, 12, -16))})          # and looks at the boy in the mud
    A('Trapped', 48, lambda t: dict(at=(.025 * s_(t, 2), .03 * s_(t, 1), -.10 + .03 * s_(t, 3)), body=(5 * s_(t, 2, 1), 7 * s_(t, 2), 5 * s_(t)), neck=(8 + 16 * s_(t, 2, .5), 0, 20 * s_(t)), head=(10 * s_(t, 2), 10 * s_(t, 2, 1), 12 * s_(t, 1, 1)), jaw=16 + 12 * s_(t, 2), ears=(60, 14), legs=((-.06, .05 * max(0, s_(t, 2)), 0), (-.02, .05 * max(0, -s_(t, 2)), 0), (.03, 0, 0), (.0, 0, 0)), tail=(-30 + 14 * s_(t, 2), -16 + 16 * s_(t, 2, -.8), 14 * s_(t, 2, -1.6)), wave=1.8, ph=math.tau * 2 * t), True)
    near = dict(at=(0, -.05, -.03), body=(4, 0, 0), neck=(34, 0, 0), head=(-26, 0, 0), ears=(-8, 0), ph=.6)
    A('Sniff', 60, {0: {}, 14: near, 20: dict(near, head=(-22, 5, 4)), 26: dict(near, head=(-29, -4, -4)), 32: dict(near, head=(-23, 4, 3)), 48: dict(near, head=(-24, 0, 0), ears=(6, 6)), 60: dict(near, head=(-24, 0, 0), ears=(6, 6))})          # holds still at the end: the look into his eye goes here
    bow = dict(at=(0, .0, -.105), body=(20, 0, 0), neck=(30, 0, 0), head=(18, 0, 0), ears=(26, 6), legs=((-.20, 0, -30), (.02, .0, 40), (0, 0, 0), (0, 0, 0)), tail=(-16, -10, 0), wave=.5)
    A('Bow', 40, {0: near, 20: bow, 40: dict(bow, wave=.7, ph=.8)}); A('BowStay', 64, lambda t: dict(bow, wave=.6, ph=math.tau * t, neck=(30 + 1.5 * s_(t), 0, 0)), True); A('Rise', 24, {0: bow, 24: {}})
    curl = dict(at=(0, 0, -.375), body=(0, 7, 0), neck=(26, 0, -40), head=(20, 6, -58), ears=(6, 4), legs=((-.16, .0, 84), (-.10, .0, 84), (-.20, .0, 84), (-.26, .0, 84)), wrap=1.)          # lies curled round something small on his right side
    A('Curl', 96, lambda t: dict(curl, at=(0, 0, -.375 + .008 * s_(t, 2)), head=(20 + 2 * s_(t), 6 + 3 * s_(t, 1, 1), -58), wave=.35, ph=math.tau * t), True); A('LieDown', 40, {0: {}, 40: curl})
    A('LookBack', 60, {0: {}, 12: dict(neck=(0, 0, -34), head=(-4, 12, -34), ears=(8, 0)), 44: dict(neck=(0, 0, -34), head=(-4, 12, -34), ears=(8, 0)), 60: {}})
def build():
    arm, mesh = F.build(); bpy.context.view_layer.objects.active = arm; bpy.ops.object.mode_set(mode='EDIT'); b = arm.data.edit_bones.new('seat'); b.head = (0, .06, .313); b.tail = (0, .06, .40); b.parent = arm.data.edit_bones['body']; bpy.ops.object.mode_set(mode='OBJECT'); return arm, mesh
if __name__ == '__main__':
    out, res = sys.argv[1:3]; D.pose, D.REST, D.Z = pose, REST, Matrix(); N.WHO.clear(); N.WHO['HeruLite'] = (build, clips, 15000); N.SMOOTH['HeruLite'] = 40; N.lite('HeruLite', out, True)
    d = open(os.path.join(res, 'NightPalette.bytes'), 'rb').read(); bad = [c[0] for i, c in enumerate(N.CELLS) if any(abs(int(v * 255) - d[i * 4 + q]) > 2 for q, v in enumerate(c[1][:3]))]; print('colours that do not fit the picture in the game:', bad)
