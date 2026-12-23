# Flex, Design E (P, Dec 23: "Flex should just have 2 hands and carry those guns"). Design D with two real hands; the arm cannon became a slim
# blaster on his right glove that never runs out. Same skeleton plus bone hand_p; upper_p and fore_p now hang straight like the other arm.
# Usage: python3 rig_flex_e.py <folder>   writes FlexE.fbx and FlexE_Materials.json.
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
import rig_flex as C, rig_flex_d as D
from rig_common import *
D.TWO = True
from rig_flex_d import build, wings_out
def flex_e_actions(arm):
    """Design D's clips with both arms alive. Guns: the game points the arms itself; AimOne, AimTwo and AimBig show how they should look."""
    D.flex_d_actions(arm); ad = arm.animation_data
    for nm in ('Idle', 'Run', 'Walk', 'Jump', 'Fall', 'Glide', 'DoubleJump', 'Fire', 'Ride'):
        for t in [t for t in ad.nla_tracks if t.name == nm]: ad.nla_tracks.remove(t)
        bpy.data.actions.remove(bpy.data.actions[nm])
    W = lambda x, y=0, z=0: ('w', x, y, z)
    rest = {'upper_p': W(4, -5), 'upper_n': W(4, 5), 'fore_p': W(-16), 'fore_n': W(-16)}
    action(arm, 'Idle', 60, {0: rest, 30: {**rest, 'spine': (-2.5, 0, 0), 'head': (2, 0, 0), 'upper_p': W(5, -7), 'upper_n': W(5, 7)}, 60: rest})
    for nm, fr, G in (('Run', 20, C.RUN), ('Walk', 24, C.WALK)):
        keys = {}
        for i in range(9):
            k, n = i % 8, (i + 4) % 8; q = math.cos(i / 8 * math.tau)
            keys[round(fr * i / 8, 3)] = {'root': ('loc', 0, G['bob'][i % 4], 0), 'hips': W(2, G['side'] * math.sin(i / 8 * math.tau), G['hips'] * q), 'spine': W(G['lean'] * .6, 0, -G['hips'] * q * .7), 'chest': W(G['lean'] * .5, 0, -G['chest'] * q), 'head': W(-G['lean'] * .85, 0, (G['chest'] + G['hips'] * .4) * q * .8),
                'thigh_p': W(G['thigh'][k]), 'shin_p': W(G['knee'][k]), 'foot_p': W(G['foot'][k]), 'thigh_n': W(G['thigh'][n]), 'shin_n': W(G['knee'][n]), 'foot_n': W(G['foot'][n]),
                'upper_n': W(-G['arm'] * q + 6, 3, 4), 'fore_n': W(-G['elbow'] - 14 * q), 'upper_p': W(G['arm'] * q + 6, -3, -4), 'fore_p': W(-G['elbow'] + 14 * q)}
        action(arm, nm, fr, keys)
    L = {'thigh_p': (-45, 0, 0), 'shin_p': (70, 0, 0), 'thigh_n': (-10, 0, 0), 'shin_n': (30, 0, 0)}
    action(arm, 'Jump', 10, {0: rest, 10: {**L, 'spine': (-6, 0, 0), 'upper_n': W(-66, 8), 'fore_n': W(-30), 'upper_p': W(30, -14), 'fore_p': W(-40)}}, loop=False)
    tk = {'thigh_p': (-85, 0, 0), 'shin_p': (110, 0, 0), 'thigh_n': (-85, 0, 0), 'shin_n': (110, 0, 0), 'spine': (-25, 0, 0)}
    action(arm, 'DoubleJump', 12, {0: {**wings_out(0), **rest}, 3: {**wings_out(1, 24), 'thigh_p': (-60, 0, 0), 'shin_p': (80, 0, 0), 'thigh_n': (-60, 0, 0), 'shin_n': (80, 0, 0), 'spine': (-14, 0, 0), 'upper_n': W(-20, 40), 'upper_p': W(-20, -40), 'fore_n': W(-50), 'fore_p': W(-50)}, 7: {**wings_out(1, -14), **tk, 'upper_n': W(-34, 12), 'upper_p': W(-34, -12), 'fore_n': W(-70), 'fore_p': W(-70)}, 12: {**wings_out(.55), 'thigh_p': (-30, 0, 0), 'shin_p': (40, 0, 0), 'thigh_n': (-20, 0, 0), 'shin_n': (30, 0, 0), 'upper_n': W(0, 46), 'upper_p': W(0, -46), 'fore_n': W(-24), 'fore_p': W(-24)}}, loop=False)
    fl = lambda k, u, a: {**wings_out(k, u), 'thigh_p': (-18, 0, 0), 'shin_p': (28, 0, 0), 'thigh_n': (11, 0, 0), 'shin_n': (22, 0, 0), 'upper_n': W(0, a), 'upper_p': W(0, -a), 'fore_n': W(-22, 8), 'fore_p': W(-22, -8)}
    action(arm, 'Fall', 10, {0: fl(.55, 8, 48), 5: fl(.62, -8, 54), 10: fl(.55, 8, 48)}); gl = lambda u, a: {**fl(1, u, a), 'spine': W(8), 'head': W(-12), 'thigh_p': W(16), 'thigh_n': W(8), 'shin_p': W(18), 'shin_n': W(26)}; action(arm, 'Glide', 12, {0: gl(14, 66), 6: gl(-14, 70), 12: gl(14, 66)})
    fire = {'upper_p': W(-74, 0, 6), 'fore_p': W(-14, 0, 4), 'hand_p': W(-10), 'upper_n': W(6, 5), 'fore_n': W(-34), 'spine': W(0, 0, 0)}
    action(arm, 'Fire', 12, {0: rest, 2: fire, 4: {**fire, 'upper_p': W(-80, 0, 6), 'fore_p': W(-22, 0, 4), 'spine': W(-3)}, 8: fire, 12: {**rest, 'upper_p': W(-20, -4)}}, loop=False)      # the glove shot leaves at frame 3
    def ride(l): return {'thigh_p': W(-60, -22), 'thigh_n': W(-60, 22), 'shin_p': W(70), 'shin_n': W(70), 'foot_p': W(-10), 'foot_n': W(-10), 'spine': W(-8 - l), 'head': W(6 + l), 'upper_n': W(-35), 'fore_n': W(-35), 'upper_p': W(-35), 'fore_p': W(-35), 'root': ('loc', 0, .01 * l, 0)}
    action(arm, 'Ride', 30, {0: ride(0), 15: ride(2), 30: ride(0)})
    st = {'thigh_p': W(-10, -5), 'thigh_n': W(12, 5), 'shin_p': W(12), 'shin_n': W(10), 'foot_n': W(-14), 'root': ('loc', 0, -.03, 0)}
    hold = lambda f: {**st, 'spine': W(f)}
    action(arm, 'AimOne', 40, {0: {**hold(2), 'upper_p': W(-78, 0, 6), 'fore_p': W(-10, 0, 4), 'hand_p': W(-6), 'upper_n': W(6, 8), 'fore_n': W(-40)}, 40: {**hold(2), 'upper_p': W(-78, 0, 6), 'fore_p': W(-10, 0, 4), 'hand_p': W(-6), 'upper_n': W(6, 8), 'fore_n': W(-40)}})
    two = {**hold(3), 'upper_p': W(-70, 0, 4), 'fore_p': W(-18, 0, 2), 'hand_p': W(-6), 'upper_n': W(-70, 0, -4), 'fore_n': W(-18, 0, -2), 'hand_n': W(-6)}; action(arm, 'AimTwo', 40, {0: two, 40: two})
    big = {**hold(3), 'chest': W(0, 0, 14), 'head': W(0, 0, -14), 'upper_p': W(-26, -12, -10), 'fore_p': W(-62, 0, -14), 'hand_p': W(-4), 'upper_n': W(-62, 0, 26), 'fore_n': W(-26, 0, 34), 'hand_n': W(-4)}; action(arm, 'AimBig', 40, {0: big, 40: big})

if __name__ == '__main__':
    from kit import reset; from export_table import material_table
    out = sys.argv[-1]; reset()
    for a in list(bpy.data.actions): bpy.data.actions.remove(a)
    arm, mesh = build(); flex_e_actions(arm); export_fbx(os.path.join(out, 'FlexE.fbx'), arm, mesh); json.dump({'materials': material_table(mesh)}, open(os.path.join(out, 'FlexE_Materials.json'), 'w'), indent=1)
    print('EXPORTED', tri_count([mesh]), [round(v, 2) for v in mesh.dimensions], [a.name for a in bpy.data.actions])
