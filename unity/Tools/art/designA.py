import sys; import os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *

def palette():
    return dict(
        green=mat('green', '#2ea343', rough=0.25, coat=1.0),
        dgreen=mat('dgreen', '#17602a', rough=0.3, coat=0.9),
        gun=mat('gun', '#59626e', metal=0.9, rough=0.3, coat=0.3),
        suit=mat('suit', '#1b2027', rough=0.6, coat=0.1),
        gold=mat('gold', '#e8b03a', metal=1.0, rough=0.2, coat=0.3),
        visor=mat('visor', '#ffb21a', rough=0.05, coat=1.0, emit='#ff9a00', emit_str=3.0),
        blade=mat('blade', '#d6ffe4', rough=0.05, coat=0.6, transmit=0.7, film=430, emit='#7dffb0', emit_str=0.25, alpha=0.85),
        violet=mat('violet', '#8040e0', rough=0.18, coat=1.0),
        dviolet=mat('dviolet', '#43208a', rough=0.22, coat=1.0),
        eye=mat('eye', '#38b0ff', rough=0.04, coat=1.0, emit='#1a70ff', emit_str=0.9),
        pupil=mat('pupil', '#0a1a40', rough=0.1, coat=1.0),
        leg=mat('leg', '#2a2040', rough=0.35, coat=0.6),
        wing=mat('wing', '#e6e0ff', rough=0.03, coat=0.4, transmit=0.6, film=540, emit='#b8a8ff', emit_str=0.35, alpha=0.62),
        vein=mat('vein', '#3a2a66', metal=0.3, rough=0.3),
        spot=mat('spot', '#5a1fa0', rough=0.2, coat=1.0, emit='#7a30ff', emit_str=0.4),
        saddle=mat('saddle', '#6a3a1e', rough=0.45, coat=0.5),
        shine=mat('shine', '#ffffff', emit='#ffffff', emit_str=6),
    )

def flex_A(P, loc, rotz):
    R = empty('FlexA', loc, (0, 0, rotz))
    for s in (-1, 1):
        x = 0.11 * s
        # legs: dark suit underneath, armor on top
        tube('leg', [(x, 0, 0.1), (x, 0, 0.5), (x * 0.95, 0, 0.92)], [0.06, 0.07, 0.085], m=P['suit'], parent=R)
        ellipsoid('boot', (x, -0.05, 0.07), (0.085, 0.165, 0.07), m=P['gun'], parent=R)
        ellipsoid('bootcap', (x, -0.15, 0.08), (0.06, 0.06, 0.05), m=P['gold'], parent=R)
        box('shin', (x, -0.015, 0.3), (0.07, 0.07, 0.17), m=P['green'], parent=R, bevel=0.55)
        ellipsoid('knee', (x, -0.07, 0.5), (0.06, 0.05, 0.055), m=P['gold'], parent=R)
        box('thigh', (x * 1.02, -0.02, 0.72), (0.072, 0.07, 0.14), m=P['dgreen'], parent=R, bevel=0.55)
        # arms
        ellipsoid('pauldron', (0.27 * s, 0.0, 1.47), (0.12, 0.12, 0.085), rot=(0, 28 * s, 0), m=P['green'], parent=R)
        ellipsoid('pauldron2', (0.3 * s, 0.0, 1.42), (0.1, 0.1, 0.06), rot=(0, 35 * s, 0), m=P['gold'], parent=R)
        tube('arm', [(0.27 * s, 0, 1.42), (0.32 * s, 0.0, 1.2), (0.33 * s, -0.04, 1.0), (0.32 * s, -0.07, 0.86)], [0.05, 0.05, 0.045, 0.04], m=P['suit'], parent=R)
        box('gauntlet', (0.33 * s, -0.045, 1.0), (0.055, 0.058, 0.11), rot=(-12, 0, 0), m=P['green'], parent=R, bevel=0.55)
        torus('cuff', (0.33 * s, -0.03, 1.1), 0.056, 0.01, rot=(-12, 0, 0), m=P['gold'], parent=R)
        ellipsoid('hand', (0.325 * s, -0.08, 0.84), (0.048, 0.045, 0.06), m=P['gun'], parent=R)
        # helmet wing blades: two per side, swept back like dragonfly wings
        for k, (ln, wd, up) in enumerate(((0.62, 0.15, 28), (0.5, 0.17, 8))):
            flat_shape('helmblade', wing_outline(ln, wd, sweep=0.02), 0.006, m=P['blade'], parent=R,
                       loc=(0.13 * s, 0.05 + k * 0.03, 1.8 - k * 0.04), rot=(0, -up * s, 90 + 70 * s), sub=1)
    # gauntlet wing fin on the left arm
    flat_shape('gfin', wing_outline(0.3, 0.1), 0.008, m=P['blade'], parent=R, loc=(-0.38, -0.03, 1.02), rot=(80, 0, 200), sub=1)
    # torso: V-shaped chest, narrow waist
    ellipsoid('pelvis', (0, 0, 0.95), (0.17, 0.12, 0.1), m=P['gun'], parent=R)
    torus('belt', (0, 0, 1.0), 0.165, 0.022, m=P['gold'], parent=R, scale=(1, 0.74, 1))
    ellipsoid('buckle', (0, -0.125, 1.0), (0.04, 0.02, 0.03), m=P['visor'], parent=R)
    ellipsoid('waist', (0, 0, 1.1), (0.135, 0.1, 0.12), m=P['suit'], parent=R)
    ellipsoid('chest', (0, 0, 1.32), (0.235, 0.15, 0.17), m=P['green'], parent=R)
    ellipsoid('chestV', (0, -0.075, 1.27), (0.15, 0.08, 0.13), rot=(10, 0, 0), m=P['dgreen'], parent=R)
    ellipsoid('emblem', (0, -0.155, 1.32), (0.025, 0.015, 0.045), m=P['gold'], parent=R)
    for s in (-1, 1):
        flat_shape('emblemwing', wing_outline(0.1, 0.035), 0.005, m=P['gold'], parent=R, loc=(0.008 * s, -0.16, 1.34), rot=(90, 0, 15 if s > 0 else 165), sub=1)
    tube('neck', [(0, 0, 1.45), (0, 0, 1.56)], [0.05, 0.05], m=P['suit'], parent=R)
    # helmet with a wraparound visor
    ellipsoid('helmet', (0, 0.01, 1.7), (0.15, 0.165, 0.165), m=P['green'], parent=R)
    v = ellipsoid('visor', (0, 0.0, 1.69), (0.158, 0.172, 0.05), m=P['visor'], parent=R)
    cut = bpy.data.objects.new('visorcut', None)
    box_c = box('vcut', (0, 0.15, 1.69), (0.3, 0.15, 0.2), m=None, parent=R, sub=0)
    box_c.hide_render = True; box_c.display_type = 'WIRE'
    b = v.modifiers.new('cut', 'BOOLEAN'); b.operation = 'DIFFERENCE'; b.object = box_c
    v.modifiers.move(v.modifiers.find('cut'), 0)
    box('crest', (0, 0.03, 1.86), (0.014, 0.12, 0.03), m=P['gold'], parent=R, bevel=0.6)
    ellipsoid('chin', (0, -0.09, 1.6), (0.09, 0.07, 0.045), m=P['gun'], parent=R)
    return R

def nyx_A(P, loc, rotz, scale=1.0, saddle=True):
    R = empty('NyxA', loc, (0, 0, rotz)); R.scale = (scale, scale, scale)
    ellipsoid('head', (0.5, 0, 0.03), (0.15, 0.18, 0.15), m=P['violet'], parent=R)
    for s in (-1, 1):
        ellipsoid('eye', (0.58, 0.14 * s, 0.1), (0.165, 0.16, 0.165), m=P['eye'], parent=R)
        ellipsoid('pupil', (0.7, 0.19 * s, 0.1), (0.06, 0.05, 0.08), m=P['pupil'], parent=R)
        ellipsoid('eyeshine', (0.71, 0.2 * s, 0.17), (0.025, 0.025, 0.025), m=P['shine'], parent=R, sub=0)
    ellipsoid('mouth', (0.63, 0, -0.07), (0.05, 0.07, 0.04), m=P['dviolet'], parent=R)
    ellipsoid('thorax', (0.13, 0, 0), (0.32, 0.2, 0.23), m=P['violet'], parent=R)
    ellipsoid('chestplate', (0.15, 0, -0.1), (0.24, 0.14, 0.14), m=P['dviolet'], parent=R)
    # smooth tapered tail with thin gold bands
    pts, radii = [], []
    for i in range(9):
        t = i / 8
        pts.append((-0.15 - t * 2.1, 0, 0.02 + 0.22 * t ** 2.0)); radii.append(0.12 - 0.075 * t ** 0.9)
    tube('tail', pts, radii, m=P['violet'], parent=R, res=24)
    for i in range(1, 9):
        t = i / 9.0
        x = -0.15 - t * 2.1; z = 0.02 + 0.22 * t ** 2.0; r = 0.12 - 0.075 * t ** 0.9
        torus('band', (x, 0, z), r * 1.0, 0.009, rot=(0, 90 - 12 * t, 0), m=P['gold'] if i % 2 else P['dviolet'], parent=R)
    for s in (-1, 1):
        tube('cercus', [(-2.22, 0, 0.24), (-2.36, 0.05 * s, 0.3)], [0.022, 0.006], m=P['leg'], parent=R)
    # short legs tucked forward under the thorax
    for k, x in enumerate((0.3, 0.16, 0.02)):
        for s in (-1, 1):
            tube('leg', [(x, 0.09 * s, -0.17), (x + 0.03, 0.2 * s, -0.26), (x + 0.14, 0.17 * s, -0.33)], [0.024, 0.018, 0.01], m=P['leg'], parent=R)
    # four glassy veined wings
    for (wx, length, width, ang, sw) in ((0.24, 1.7, 0.34, 14, -0.03), (0.0, 1.6, 0.42, -12, 0.03)):
        for s in (-1, 1):
            o = flat_shape('wing', wing_outline(length, width, sweep=sw), 0.005, m=P['wing'], parent=R,
                           loc=(wx, 0.1 * s, 0.2), rot=(14 * s, 0, 90 * s + ang * s), sub=1)
            flat_shape('stigma', [(0, 0), (0.13, 0.01), (0.13, 0.05), (0, 0.04)], 0.007, m=P['spot'], parent=o, loc=(length * 0.8, width * 0.18, 0), sub=0)
            for vy, vr in ((0.27, 0.010), (0.05, 0.007), (-0.15, 0.006)):
                tube('vein', [(0.02, width * vy * 0.6, 0), (length * 0.5, width * vy, 0), (length * 0.95, width * vy * 0.5, 0)], [vr, vr * 0.8, vr * 0.4], m=P['vein'], parent=o)
            for q in range(1, 7):
                xq = length * q / 7.5
                tube('cross', [(xq, width * 0.28, 0), (xq + 0.02, -width * 0.2, 0)], [0.003, 0.003], m=P['vein'], parent=o)
    if saddle:
        ellipsoid('saddle', (0.12, 0, 0.21), (0.17, 0.15, 0.05), m=P['saddle'], parent=R)
        torus('saddlerim', (0.12, 0, 0.22), 0.15, 0.012, m=P['gold'], parent=R, scale=(1.1, 0.95, 1))
    return R
