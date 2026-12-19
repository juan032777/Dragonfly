import sys; import os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *; from sculpt import *

def group(name, before, at, turn, scale=1.0):
    new = [o for o in bpy.data.objects if o not in before and o.parent is None]
    R = empty(name)
    for o in new:
        if o is not R: o.parent = R
    R.location = at; R.rotation_euler = (0, 0, math.radians(turn)); R.scale = (scale,) * 3
    return R

def visor_band(P, center, size, cut_y):
    v = ellipsoid('visor', center, size, m=P['visor'])
    c = box('vcut', (center[0], cut_y + 0.16, center[2]), (0.4, 0.16, 0.3), sub=0); c.hide_render = True; c.display_type = 'WIRE'
    b = v.modifiers.new('cut', 'BOOLEAN'); b.operation = 'DIFFERENCE'; b.object = c; v.modifiers.move(v.modifiers.find('cut'), 0)
    return v

# ---------------- B: chibi hero + chubby mascot Nyx ----------------
def flex_B(P, at, turn):
    before = set(bpy.data.objects)
    parts = [('ell', (0, 0, 0.78), (0.28, 0.21, 0.24)), ('ell', (0, 0, 0.55), (0.22, 0.17, 0.15))]
    for s in (-1, 1):
        parts += [('cap', (0.14 * s, 0, 0.5), (0.15 * s, 0, 0.16), 0.13), ('cap', (0.27 * s, 0, 0.88), (0.38 * s, -0.06, 0.6), 0.1)]
    body = meta_body('flexB', parts, 0.016, m=P['suit'])
    shell(body, 'chest', lambda c, n: c.z > 0.62 and n.y < 0.3, 0.014, 0.022, P['green'], P['gold'])
    shell(body, 'belly', lambda c, n: 0.48 < c.z < 0.62 and n.y < -0.2, 0.01, 0.015, P['gun'])
    for s in (-1, 1):
        ellipsoid('boot', (0.15 * s, -0.06, 0.09), (0.13, 0.19, 0.1), m=P['green'])
        ellipsoid('sole', (0.15 * s, -0.06, 0.03), (0.13, 0.19, 0.04), m=P['gun'])
        ellipsoid('glove', (0.4 * s, -0.08, 0.56), (0.1, 0.1, 0.1), m=P['green'])
        torus('cuff', (0.39 * s, -0.07, 0.63), 0.085, 0.016, m=P['gold'])
        ellipsoid('pauldron', (0.29 * s, 0, 0.95), (0.13, 0.13, 0.09), rot=(0, 25 * s, 0), m=P['gold'])
        for k, (ln, wd, up) in enumerate(((0.55, 0.2, 0.7), (0.45, 0.22, 0.3))):
            blade('hb', wing_outline(ln, wd), 0.008, P['blade'], (0.22 * s, 0.12 + 0.04 * k, 1.35 - 0.06 * k), (0.5 * s, 1.0, up), (1.0 * s, -0.2, 0.1))
    ellipsoid('helmet', (0, 0, 1.28), (0.33, 0.33, 0.31), m=P['green'])
    visor_band(P, (0, -0.02, 1.26), (0.335, 0.335, 0.11), 0.06)
    ellipsoid('crest', (0, 0.02, 1.6), (0.04, 0.2, 0.05), m=P['gold'])
    ellipsoid('core', (0, -0.215, 0.8), (0.05, 0.02, 0.05), m=P['visor'])
    torus('belt', (0, 0, 0.6), 0.2, 0.025, m=P['gold'], scale=(1, 0.8, 1))
    return group('FlexB', before, at, turn)

def nyx_B(P, at, turn):
    before = set(bpy.data.objects)
    ellipsoid('thorax', (0.05, 0, 0), (0.42, 0.36, 0.36), m=P['violet'])
    ellipsoid('belly', (0.08, 0, -0.14), (0.32, 0.26, 0.22), m=P['dviolet'])
    ellipsoid('head', (0.48, 0, 0.1), (0.26, 0.3, 0.26), m=P['violet'])
    for s in (-1, 1):
        ellipsoid('eye', (0.62, 0.2 * s, 0.2), (0.22, 0.22, 0.24), m=P['eye'])
        ellipsoid('pupil', (0.79, 0.25 * s, 0.2), (0.07, 0.08, 0.12), m=P['pupil'])
        ellipsoid('shine', (0.81, 0.27 * s, 0.3), (0.03, 0.03, 0.03), m=P['shine'], sub=0)
        ellipsoid('blush', (0.7, 0.3 * s, -0.02), (0.05, 0.03, 0.03), m=mat('blush', '#ff7ab8', emit='#ff4a9a', emit_str=0.5))
    pts = [(-0.3 - 0.95 * t, 0, 0.05 + 0.3 * t * t) for t in (0, 0.25, 0.5, 0.75, 1.0)]
    tube('tail', pts, [0.2, 0.17, 0.13, 0.1, 0.08], m=P['violet'], res=24)
    for i, t in enumerate((0.2, 0.45, 0.7)):
        torus('band', (-0.3 - 0.95 * t, 0, 0.05 + 0.3 * t * t), 0.19 - 0.1 * t, 0.015, rot=(0, 90, 0), m=P['gold'])
    for k, x in enumerate((0.25, 0.08, -0.08)):
        for s in (-1, 1):
            tube('leg', [(x, 0.2 * s, -0.25), (x + 0.05, 0.28 * s, -0.37), (x + 0.12, 0.25 * s, -0.42)], [0.035, 0.028, 0.02], m=P['leg'])
    for (wx, ln, wd, ang) in ((0.2, 1.1, 0.5, 16), (-0.02, 1.0, 0.55, -14)):
        for s in (-1, 1):
            o = flat_shape('wing', wing_outline(ln, wd, sweep=0.0), 0.006, m=P['wing'], loc=(wx, 0.2 * s, 0.3), rot=(20 * s, 0, 90 * s + ang * s), sub=1)
            flat_shape('stigma', [(0, 0), (0.12, 0.01), (0.12, 0.06), (0, 0.05)], 0.007, m=P['spot'], parent=o, loc=(ln * 0.78, wd * 0.15, 0), sub=0)
    ellipsoid('saddle', (0.02, 0, 0.33), (0.2, 0.18, 0.06), m=P['saddle'])
    torus('saddlerim', (0.02, 0, 0.34), 0.18, 0.014, m=P['gold'], scale=(1.1, 0.95, 1))
    return group('NyxB', before, at, turn)

# ---------------- C: carapace explorer + elegant long-tailed Nyx ----------------
def flex_C(P, at, turn):
    before = set(bpy.data.objects)
    parts = [('ell', (0, 0, 1.32), (0.3, 0.2, 0.24)), ('ell', (0, 0.01, 1.12), (0.2, 0.15, 0.18)), ('ell', (0, 0, 0.96), (0.24, 0.17, 0.15)),
             ('cap', (0, 0, 1.5), (0, 0, 1.6), 0.08)]
    for s in (-1, 1):
        parts += [('ball', (0.22 * s, 0, 1.44), 0.12), ('cap', (0.24 * s, 0, 1.42), (0.3 * s, 0.02, 1.16), 0.085),
                  ('cap', (0.3 * s, 0.02, 1.16), (0.32 * s, -0.08, 0.94), 0.075), ('ball', (0.32 * s, -0.09, 0.88), 0.08),
                  ('cap', (0.1 * s, 0, 0.94), (0.12 * s, 0.0, 0.52), 0.12), ('cap', (0.12 * s, 0, 0.52), (0.12 * s, 0.01, 0.1), 0.095),
                  ('ell', (0.12 * s, -0.05, 0.06), (0.11, 0.2, 0.09))]
    body = meta_body('flexC', parts, 0.015, m=P['suit'])
    # overlapping carapace bands on the torso, like a beetle's armor
    for i, (z0, z1) in enumerate(((1.36, 1.52), (1.24, 1.37), (1.12, 1.25), (1.02, 1.13))):
        shell(body, 'band%d' % i, lambda c, n, z0=z0, z1=z1: z0 < c.z < z1 and n.y < 0.5, 0.012 + 0.004 * (3 - i), 0.02, P['green'] if i % 2 == 0 else P['dgreen'], P['gold'])
    for s in (-1, 1):
        shell(body, 'leg%d' % s, lambda c, n, s=s: 0.15 < c.z < 0.88 and c.x * s > 0.02 and n.y < 0.45, 0.012, 0.018, P['green'], P['gold'])
        shell(body, 'arm%d' % s, lambda c, n, s=s: 0.92 < c.z < 1.4 and c.x * s > 0.22, 0.01, 0.016, P['dgreen'])
        ellipsoid('boot', (0.12 * s, -0.06, 0.07), (0.1, 0.19, 0.075), m=P['gun'])
        ellipsoid('pauldron', (0.26 * s, 0.0, 1.5), (0.16, 0.15, 0.09), rot=(0, 32 * s, 0), m=P['green'])
        ellipsoid('pauldron2', (0.29 * s, 0.0, 1.45), (0.13, 0.13, 0.06), rot=(0, 40 * s, 0), m=P['gold'])
        # elytra: folded beetle wing-cases on the back
        o = ellipsoid('elytra', (0.11 * s, 0.2, 1.15), (0.13, 0.06, 0.42), rot=(12, 8 * s, 6 * s), m=P['dgreen'])
        tube('elytra_rim', [(0.03 * s, 0.24, 1.55), (0.12 * s, 0.27, 1.2), (0.06 * s, 0.24, 0.76)], [0.012, 0.012, 0.012], m=P['gold'])
        tube('antenna', [(0.06 * s, -0.05, 1.86), (0.12 * s, -0.12, 2.05), (0.2 * s, -0.06, 2.15), (0.24 * s, 0.03, 2.1)], [0.012, 0.01, 0.008, 0.006], m=P['gold'])
        ellipsoid('antenna_tip', (0.24 * s, 0.03, 2.1), (0.025, 0.025, 0.025), m=P['visor'])
    ellipsoid('helmet', (0, 0.02, 1.74), (0.17, 0.18, 0.18), m=P['green'])
    ellipsoid('dome', (0, -0.08, 1.72), (0.135, 0.11, 0.12), m=mat('domevisor', '#ff9a10', rough=0.04, coat=1.0, emit='#ff7a00', emit_str=0.8))
    box('crest', (0, 0.06, 1.9), (0.015, 0.14, 0.035), m=P['gold'], bevel=0.6)
    torus('belt', (0, 0, 1.02), 0.2, 0.026, m=P['gold'], scale=(1, 0.78, 1))
    return group('FlexC', before, at, turn)

def nyx_C(P, at, turn):
    before = set(bpy.data.objects)
    ellipsoid('head', (0.55, 0, 0.05), (0.14, 0.17, 0.14), m=P['violet'])
    for s in (-1, 1):
        ellipsoid('eye', (0.6, 0.13 * s, 0.12), (0.15, 0.13, 0.15), rot=(0, 0, 18 * s), m=P['eye'])
        ellipsoid('pupil', (0.72, 0.16 * s, 0.12), (0.04, 0.04, 0.07), m=P['pupil'])
        tube('antenna', [(0.62, 0.05 * s, 0.22), (0.75, 0.12 * s, 0.4), (0.9, 0.2 * s, 0.45)], [0.012, 0.008, 0.004], m=P['gold'])
    ellipsoid('crown', (0.5, 0, 0.17), (0.09, 0.07, 0.04), m=P['gold'])
    ellipsoid('thorax', (0.15, 0, 0), (0.3, 0.17, 0.21), m=P['violet'])
    ellipsoid('chest', (0.17, 0, -0.08), (0.24, 0.12, 0.12), m=P['dviolet'])
    pts, rad = [], []
    for i in range(12):
        t = i / 11
        a = t * 2.2
        pts.append((-0.15 - 2.4 * t, 0, 0.0 + 0.55 * t ** 3)); rad.append(0.1 - 0.07 * t)
    tube('tail', pts, rad, m=P['violet'], res=30)
    for i in range(1, 11):
        t = i / 11
        torus('band', (-0.15 - 2.4 * t, 0, 0.55 * t ** 3), 0.1 - 0.07 * t, 0.008, rot=(0, 90 - 35 * t * t, 0), m=P['gold'])
    tube('tailfin', [(-2.55, 0, 0.55), (-2.68, 0, 0.72)], [0.02, 0.005], m=P['gold'])
    gwing = mat('gwing', '#ffe9c0', rough=0.04, coat=0.4, transmit=0.55, film=600, emit='#ffcf80', emit_str=0.3, alpha=0.6)
    for (wx, ln, wd, ang, sw) in ((0.26, 1.9, 0.3, 14, -0.03), (0.02, 1.8, 0.38, -12, 0.03)):
        for s in (-1, 1):
            o = flat_shape('wing', wing_outline(ln, wd, sweep=sw), 0.005, m=gwing, loc=(wx, 0.09 * s, 0.18), rot=(28 * s, 0, 90 * s + ang * s), sub=1)
            for vy, vr in ((0.27, 0.01), (0.05, 0.006), (-0.15, 0.005)):
                tube('vein', [(0.02, wd * vy * 0.6, 0), (ln * 0.5, wd * vy, 0), (ln * 0.95, wd * vy * 0.5, 0)], [vr, vr * 0.8, vr * 0.4], m=P['gold'], parent=o)
            flat_shape('stigma', [(0, 0), (0.14, 0.01), (0.14, 0.045), (0, 0.035)], 0.007, m=P['gold'], parent=o, loc=(ln * 0.82, wd * 0.18, 0), sub=0)
    for k, x in enumerate((0.3, 0.17, 0.04)):
        for s in (-1, 1):
            tube('leg', [(x, 0.08 * s, -0.15), (x + 0.03, 0.18 * s, -0.24), (x + 0.13, 0.15 * s, -0.3)], [0.02, 0.016, 0.009], m=P['leg'])
    ellipsoid('saddle', (0.12, 0, 0.19), (0.15, 0.13, 0.045), m=P['saddle'])
    torus('saddlerim', (0.12, 0, 0.2), 0.13, 0.011, m=P['gold'], scale=(1.1, 0.95, 1))
    return group('NyxC', before, at, turn)
