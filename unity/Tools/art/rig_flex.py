import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *; from sculpt import *; from rig_common import *
from designA import palette; from designC2 import flex_C2

def build_flex(tri_target=38000):
    P = palette()
    root = flex_C2(P)
    meshes = bake_to_meshes(root)
    tris = decimate(meshes, tri_target)
    B = [('root', (0, 0, 0), (0, 0, 0.25), None),
         ('hips', (0, 0, 0.98), (0, 0, 1.12), 'root'),
         ('spine', (0, 0, 1.12), (0, 0, 1.32), 'hips'),
         ('chest', (0, 0, 1.32), (0, 0, 1.55), 'spine'),
         ('neck', (0, 0, 1.55), (0, 0, 1.66), 'chest'),
         ('head', (0, 0, 1.66), (0, 0, 1.98), 'neck'),
         ('shoulder_p', (0.08, 0, 1.48), (0.25, 0, 1.5), 'chest'),
         ('upper_p', (0.27, 0, 1.48), (0.35, 0.03, 1.22), 'shoulder_p'),
         ('fore_p', (0.35, 0.03, 1.22), (0.38, -0.22, 1.14), 'upper_p'),
         ('shoulder_n', (-0.08, 0, 1.48), (-0.25, 0, 1.5), 'chest'),
         ('upper_n', (-0.27, 0, 1.48), (-0.34, 0.02, 1.22), 'shoulder_n'),
         ('fore_n', (-0.34, 0.02, 1.22), (-0.37, -0.06, 0.97), 'upper_n'),
         ('hand_n', (-0.37, -0.06, 0.97), (-0.375, -0.1, 0.88), 'fore_n')]
    for s, sx in (('p', 1), ('n', -1)):
        B += [('thigh_' + s, (0.1 * sx, 0, 0.98), (0.15 * sx, -0.01, 0.55), 'hips'),
              ('shin_' + s, (0.15 * sx, -0.01, 0.55), (0.19 * sx, 0.01, 0.12), 'thigh_' + s),
              ('foot_' + s, (0.19 * sx, 0.0, 0.1), (0.19 * sx, -0.18, 0.04), 'shin_' + s)]
    arm = make_armature('FlexRig', B)
    head = {'helmet', 'faceplate', 'visoredge', 'horn', 'hornedge', 'crest', 'antenna', 'antenna_tip', 'cheek', 'jaw'}
    chest = {'elytra', 'elytra_rim', 'elytra_glow', 'core', 'corering'}
    shoulder = {'pauldron', 'pauldron2', 'pauldron3', 'ptrim', 'pspike'}
    hips = {'belt', 'buckle', 'pouch', 'pouchflap', 'hiptank', 'hiptankglass', 'hiptankring', 'hose'}
    cannon = {'rforearm', 'cannon', 'cring', 'nozzle', 'jet', 'tank'}
    forearm_n = {'lforearm', 'lgaunt', 'lgauntplate', 'lwrist', 'lgauntglow'}
    hand_n = {'palm', 'finger', 'thumb', 'knuckleplate'}
    shin = {'knee', 'kneetrim', 'bootshaft', 'bootcuff', 'strap', 'shinplate', 'bootglow'}
    foot = {'bootfoot', 'boottoe', 'sole', 'heel'}
    def cands(p):
        s = 'p' if p.x > 0 else 'n'
        if p.z < 1.0 and abs(p.x) < 0.32: return ['hips', 'thigh_' + s, 'shin_' + s, 'foot_' + s]
        if abs(p.x) > 0.21 and p.z > 0.85: return ['chest', 'shoulder_' + s, 'upper_' + s, 'fore_' + s] + (['hand_n'] if s == 'n' else [])
        return ['hips', 'spine', 'chest', 'neck', 'head']
    for o in meshes:
        nm = o.name.split('.')[0]
        c = o.matrix_world @ (sum((v.co for v in o.data.vertices), Vector()) / max(1, len(o.data.vertices)))
        s = 'p' if c.x > 0 else 'n'
        rigid = ('head' if nm in head else 'chest' if nm in chest else ('shoulder_' + s) if nm in shoulder else
                 'hips' if nm in hips else 'fore_p' if nm in cannon else 'fore_n' if nm in forearm_n else
                 'hand_n' if nm in hand_n else ('shin_' + s) if nm in shin else ('foot_' + s) if nm in foot else
                 ('thigh_' + s) if (nm == 'tline' or nm.startswith('thigh')) else ('shin_' + s) if nm.startswith('shin') else
                 'chest' if nm.startswith('band') else None)
        skin(o, arm, rigid=rigid, candidates=cands)
    mesh = join(meshes, 'Flex')
    bind(mesh, arm)
    return arm, mesh, tris

def flex_actions(arm):
    def mirror(d):  # leg swing helper: (p, n)
        return d
    action(arm, 'Idle', 60, {
        0: {'spine': (0, 0, 0), 'head': (0, 0, 0)},
        30: {'spine': (-2.5, 0, 0), 'head': (2, 0, 0), 'upper_n': (0, 0, 3)},
        60: {'spine': (0, 0, 0), 'head': (0, 0, 0)}})
    run = {}
    for f, ph in ((0, 1), (5, 0), (10, -1), (15, 0), (20, 1)):
        run[f] = {'thigh_p': (-38 * ph, 0, 0), 'thigh_n': (38 * ph, 0, 0),
                  'shin_p': (max(0, 55 * ph) + 10, 0, 0), 'shin_n': (max(0, -55 * ph) + 10, 0, 0),
                  'upper_n': (-30 * ph, 0, 0), 'spine': (-10, 0, 3 * ph), 'root': ('loc', 0, 0.03 * abs(ph), 0)}
    action(arm, 'Run', 20, run)
    action(arm, 'Jump', 10, {0: {'thigh_p': (0, 0, 0)},
        10: {'thigh_p': (-45, 0, 0), 'shin_p': (70, 0, 0), 'thigh_n': (-10, 0, 0), 'shin_n': (30, 0, 0), 'upper_n': (-70, 0, 0), 'spine': (-6, 0, 0)}}, loop=False)
    action(arm, 'Fall', 10, {0: {'thigh_p': (-15, 0, 0), 'shin_p': (25, 0, 0), 'thigh_n': (10, 0, 0), 'shin_n': (20, 0, 0), 'upper_n': (0, 0, -40)},
        10: {'thigh_p': (-20, 0, 0), 'shin_p': (30, 0, 0), 'thigh_n': (12, 0, 0), 'shin_n': (25, 0, 0), 'upper_n': (0, 0, -45)}})
    action(arm, 'DoubleJump', 12, {0: {'spine': (0, 0, 0)},
        6: {'thigh_p': (-85, 0, 0), 'shin_p': (110, 0, 0), 'thigh_n': (-85, 0, 0), 'shin_n': (110, 0, 0), 'spine': (-25, 0, 0), 'upper_n': (-40, 0, 0)},
        12: {'thigh_p': (-30, 0, 0), 'shin_p': (40, 0, 0), 'thigh_n': (-20, 0, 0), 'shin_n': (30, 0, 0)}}, loop=False)
    action(arm, 'Fire', 8, {0: {'fore_p': (0, 0, 0)}, 2: {'fore_p': (12, 0, 0), 'upper_p': (6, 0, 0), 'spine': (3, 0, 0)}, 8: {'fore_p': (0, 0, 0)}}, loop=False)
    def ride(lean):
        return {'thigh_p': ('w', -60, -22, 0), 'thigh_n': ('w', -60, 22, 0), 'shin_p': ('w', 70, 0, 0), 'shin_n': ('w', 70, 0, 0),
                'foot_p': ('w', -10, 0, 0), 'foot_n': ('w', -10, 0, 0), 'spine': ('w', -8 - lean, 0, 0), 'head': ('w', 6 + lean, 0, 0),
                'upper_n': ('w', -35, 0, 0), 'fore_n': ('w', -35, 0, 0), 'upper_p': ('w', -22, 0, 0), 'root': ('loc', 0, 0.01 * lean, 0)}
    action(arm, 'Ride', 30, {0: ride(0), 15: ride(2), 30: ride(0)})

if __name__ == '__main__':
    reset()
    arm, mesh, tris = build_flex()
    flex_actions(arm)
    print('FLEX tris', tri_count([mesh]), 'bones', len(arm.data.bones), 'materials', len(mesh.data.materials), 'actions', [a.name for a in bpy.data.actions])
    bpy.ops.wm.save_as_mainfile(filepath='/home/claude/art/flex_rig.blend')
