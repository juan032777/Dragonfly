import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *; from sculpt import *; from rig_common import *
from designA import palette; from designNyxC2 import nyx_C2

TAIL = [(-0.02, 0.07), (-0.55, 0.07), (-1.05, 0.10), (-1.55, 0.20), (-2.05, 0.40), (-2.6, 0.74)]

def build_nyx(tri_target=40000):
    root = nyx_C2(palette())
    meshes = bake_to_meshes(root)
    tris = decimate(meshes, tri_target)
    B = [('root', (0, 0, -0.4), (0, 0, -0.2), None),
         ('thorax', (-0.02, 0, 0.1), (0.42, 0, 0.12), 'root'),
         ('head', (0.42, 0, 0.12), (0.85, 0, 0.2), 'thorax')]
    for i in range(5):
        (x0, z0), (x1, z1) = TAIL[i], TAIL[i + 1]
        B.append(('tail%d' % (i + 1), (x0, 0, z0), (x1, 0, z1), 'thorax' if i == 0 else 'tail%d' % i))
    for side, sy in (('L', -1), ('R', 1)):
        B.append(('wingF_' + side, (0.3, 0.12 * sy, 0.24), (0.42, 1.65 * sy, 0.62), 'thorax'))
        B.append(('wingB_' + side, (0.06, 0.12 * sy, 0.24), (-0.3, 1.55 * sy, 0.42), 'thorax'))
    arm = make_armature('NyxRig', B)
    head = {'antenna', 'antip', 'crown', 'crowngem', 'eye', 'pupil', 'mandible', 'shine', 'shine2'}
    thorax = {'chest', 'girth', 'joint', 'leg', 'leg2', 'saddle', 'saddleback', 'saddlerim', 'stirrup', 'stirrupstrap', 'thoraxplate', 'thoraxplate_trim'}
    wing = {'wing', 'wingroot', 'vein', 'cross', 'stigma'}
    def tail_bone(x):
        for i in range(5):
            if x >= TAIL[i + 1][0]: return 'tail%d' % (i + 1)
        return 'tail5'
    body_bones = ['head', 'thorax'] + ['tail%d' % i for i in range(1, 6)]
    for o in meshes:
        nm = o.name.split('.')[0]
        bb = [o.matrix_world @ Vector(c) for c in o.bound_box]; c = sum(bb, Vector()) / 8
        if nm in head: r = 'head'
        elif nm in thorax: r = 'thorax'
        elif nm in wing: r = ('wingF_' if c.x > 0.15 else 'wingB_') + ('L' if c.y < 0 else 'R')
        elif nm.startswith('tailplate'): r = tail_bone(c.x)
        elif nm in ('tailfin', 'tailglow'): r = 'tail5'
        else: r = None
        skin(o, arm, rigid=r, candidates=lambda p: body_bones, falloff=5.0)
    mesh = join(meshes, 'Nyx')
    bind(mesh, arm)
    return arm, mesh, tris

def wings(up_f, up_b, sweep=0.0, twist=0.0):
    """up_* = degrees the front/back wing tips rise; sweep = degrees the tips swing backwards;
    twist = degrees the leading edge tips up, so the wing surface shows from behind (3D levels)."""
    return {'wingF_L': ('w', -up_f, -twist, -sweep), 'wingF_R': ('w', up_f, -twist, sweep),
            'wingB_L': ('w', -up_b, -twist, -sweep * 0.7), 'wingB_R': ('w', up_b, -twist, sweep * 0.7)}

def tail(curl, sway):
    return {'tail%d' % i: ('w', 0, curl, sway) for i in range(2, 6)}

def nyx_actions(arm):
    import math as m
    def cyc(n, fn):
        return {f: fn(2 * m.pi * f / n) for f in range(0, n + 1, max(1, n // 8))}
    action(arm, 'Fly', 8, cyc(8, lambda a: {**wings(12 + 38 * m.cos(a), 12 + 38 * m.cos(a + 2.2), twist=28 + 8 * m.sin(a)), **tail(-2 * m.sin(a), 0),
                                           'root': ('loc', 0, 0.015 * m.sin(a), 0)}))
    action(arm, 'Hover', 12, cyc(12, lambda a: {**wings(22 * m.cos(a) + 6, 22 * m.cos(a + 2.4) + 6), **tail(-6 + 3 * m.sin(a), 2 * m.sin(a / 2)),
                                              'thorax': ('w', 0, -8, 0), 'root': ('loc', 0, 0.04 * m.sin(a), 0)}))
    action(arm, 'Dive', 12, cyc(12, lambda a: {**wings(8 + 3 * m.sin(a), 4 + 3 * m.sin(a + 1), sweep=40), **tail(3, 0),
                                             'thorax': ('w', 0, 25, 0), 'head': ('w', 0, 8, 0)}))
    action(arm, 'Glide', 30, cyc(30, lambda a: {**wings(10 + 2 * m.sin(a), 6 + 2 * m.sin(a + 1), sweep=-4), **tail(-2 * m.sin(a), 3 * m.sin(a)),
                                              'root': ('loc', 0, 0.03 * m.sin(a), 0)}))

if __name__ == '__main__':
    reset()
    arm, mesh, tris = build_nyx()
    nyx_actions(arm)
    print('NYX tris', tri_count([mesh]), 'bones', len(arm.data.bones), 'materials', len(mesh.data.materials), 'actions', [a.name for a in bpy.data.actions])
    bpy.ops.wm.save_as_mainfile(filepath='/home/claude/art/nyx_rig.blend')
