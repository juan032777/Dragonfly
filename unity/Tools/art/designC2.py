import sys; import os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from mathutils import Vector
from kit import *; from sculpt import *; from designBC import group

def flex_C2(P, at=(0, 0, 0), turn=0):
    before = set(bpy.data.objects)
    glow = mat('glow', '#ff5a00', rough=0.1, coat=0.2, emit='#ff6000', emit_str=1.1)
    water = mat('water', '#3fc8ff', rough=0.05, coat=1.0, emit='#18b0ff', emit_str=2.4)
    tint = mat('tint', '#0a1216', metal=0.3, rough=0.06, coat=1.0)
    # hero proportions: broad chest, narrow waist, longer legs, wide stance
    parts = [('ell', (0, 0, 1.38), (0.33, 0.21, 0.25)), ('ell', (0, 0.01, 1.16), (0.18, 0.14, 0.17)), ('ell', (0, 0, 1.0), (0.23, 0.16, 0.14)),
             ('cap', (0, 0, 1.56), (0, 0, 1.66), 0.08)]
    for s in (-1, 1):
        parts += [('ball', (0.25 * s, 0, 1.5), 0.13),
                  ('cap', (0.1 * s, 0, 0.98), (0.15 * s, -0.01, 0.55), 0.125), ('cap', (0.15 * s, -0.01, 0.55), (0.19 * s, 0.01, 0.2), 0.095)]
    # left arm hangs with a clenched fist; right arm raised forward with the cannon
    parts += [('cap', (-0.27, 0, 1.48), (-0.34, 0.02, 1.22), 0.085),
              ('cap', (0.27, 0, 1.48), (0.35, 0.03, 1.22), 0.085)]
    body = meta_body('flexC2', parts, 0.014, m=P['suit'])
    # overlapping carapace bands on the torso, gold-trimmed
    for i, (z0, z1) in enumerate(((1.42, 1.6), (1.29, 1.43), (1.16, 1.3), (1.05, 1.17))):
        shell(body, 'band%d' % i, lambda c, n, z0=z0, z1=z1: z0 < c.z < z1 and n.y < 0.5, 0.012 + 0.005 * (3 - i), 0.02,
              P['green'] if i % 2 == 0 else P['dgreen'], glow if i < 2 else P['gold'], trim_r=0.011 if i < 2 else 0.006)
    for s in (-1, 1):
        shell(body, 'thigh%d' % s, lambda c, n, s=s: 0.58 < c.z < 0.92 and c.x * s > 0.03 and n.y < 0.45, 0.012, 0.018, P['green'], P['gold'])
        shell(body, 'shin%d' % s, lambda c, n, s=s: 0.37 < c.z < 0.52 and c.x * s > 0.05 and n.y < 0.45, 0.012, 0.018, P['dgreen'], P['gold'])
        # angular knee guard
        box('knee', (0.155 * s, -0.1, 0.55), (0.06, 0.03, 0.07), rot=(-12, 0, 0), m=P['green'], bevel=0.6)
        box('kneetrim', (0.155 * s, -0.125, 0.585), (0.05, 0.012, 0.02), rot=(-12, 0, 0), m=P['gold'], bevel=0.6)
        # real boots: shaft, cuff, shaped foot, toe cap, sole, heel, straps
        bx = 0.19 * s
        tube('bootshaft', [(bx, 0.005, 0.08), (bx, 0.005, 0.22), (bx * 0.99, 0.0, 0.38)], [0.088, 0.09, 0.1], m=P['dgreen'])
        torus('bootcuff', (bx * 0.99, 0.0, 0.38), 0.1, 0.016, m=P['gold'])
        box('bootfoot', (bx, -0.09, 0.075), (0.074, 0.13, 0.058), rot=(6, 0, 0), m=P['dgreen'], bevel=0.55)
        box('boottoe', (bx, -0.2, 0.06), (0.066, 0.05, 0.042), rot=(14, 0, 0), m=P['gold'], bevel=0.7)
        box('sole', (bx, -0.07, 0.016), (0.08, 0.185, 0.016), m=P['gun'], bevel=0.5)
        box('heel', (bx, 0.06, 0.035), (0.072, 0.045, 0.035), m=P['gun'], bevel=0.4)
        for zy in ((-0.04, 0.12), (0.0, 0.2)):
            torus('strap', (bx, zy[0], zy[1]), 0.086, 0.011, rot=(90 if zy[0] < -0.02 else 0, 0, 0), m=P['gold'], scale=(1, 0.95 if zy[0] < -0.02 else 1, 0.7 if zy[0] < -0.02 else 1))
        box('shinplate', (bx, -0.085, 0.27), (0.05, 0.02, 0.09), rot=(-6, 0, 0), m=P['green'], bevel=0.6)
        tube('bootglow', [(bx, -0.108, 0.2), (bx, -0.106, 0.34)], [0.005, 0.005], m=glow)
        # big layered pauldrons with a horn spike
        box('pauldron', (0.3 * s, 0.0, 1.58), (0.17, 0.16, 0.05), rot=(0, 30 * s, 0), m=P['green'], bevel=0.9)
        box('pauldron2', (0.35 * s, 0.0, 1.52), (0.15, 0.15, 0.04), rot=(0, 40 * s, 0), m=P['dgreen'], bevel=0.9)
        box('pauldron3', (0.39 * s, 0.0, 1.46), (0.12, 0.14, 0.025), rot=(0, 50 * s, 0), m=P['gold'], bevel=0.9)
        torus('ptrim', (0.3 * s, 0.0, 1.585), 0.165, 0.01, rot=(0, 30 * s, 0), m=P['gold'], scale=(1.0, 0.95, 1))
        tube('pspike', [(0.36 * s, 0.0, 1.64), (0.44 * s, 0.02, 1.74), (0.5 * s, 0.06, 1.78)], [0.035, 0.018, 0.004], m=P['gold'])
        # elytra on the back
        ellipsoid('elytra', (0.13 * s, 0.22, 1.18), (0.15, 0.06, 0.46), rot=(12, 8 * s, 6 * s), m=P['dgreen'])
        tube('elytra_rim', [(0.03 * s, 0.26, 1.62), (0.14 * s, 0.29, 1.22), (0.07 * s, 0.26, 0.76)], [0.012, 0.012, 0.012], m=P['gold'])
        tube('elytra_glow', [(0.06 * s, 0.285, 1.5), (0.13 * s, 0.3, 1.2), (0.08 * s, 0.285, 0.9)], [0.006, 0.006, 0.006], m=glow)
        # antennae swept back like a racing helmet, glowing tips
        tube('antenna', [(0.07 * s, 0.02, 1.93), (0.12 * s, 0.14, 2.02), (0.17 * s, 0.32, 2.05), (0.2 * s, 0.46, 2.02)], [0.014, 0.011, 0.008, 0.005], m=P['gold'])
        ellipsoid('antenna_tip', (0.2 * s, 0.46, 2.02), (0.022, 0.022, 0.022), m=glow)
        # energy lines down the chest and thighs
        tube('tline', [(0.15 * s, -0.14, 0.86), (0.16 * s, -0.15, 0.72), (0.17 * s, -0.13, 0.6)], [0.005, 0.005, 0.005], m=glow)
    ellipsoid('core', (0, -0.235, 1.4), (0.045, 0.02, 0.045), m=glow)
    torus('corering', (0, -0.228, 1.4), 0.055, 0.01, rot=(90, 0, 0), m=P['gold'])
    torus('belt', (0, 0, 1.06), 0.22, 0.028, m=P['gold'], scale=(1, 0.75, 1))
    ellipsoid('buckle', (0, -0.165, 1.06), (0.05, 0.02, 0.035), m=glow)
    # left fist (clenched) with a gold knuckle guard
    tube('lforearm', [(-0.34, 0.02, 1.22), (-0.36, -0.03, 1.08), (-0.37, -0.06, 0.97)], [0.07, 0.065, 0.055], m=P['suit'])
    box('lgaunt', (-0.36, -0.035, 1.07), (0.07, 0.072, 0.1), rot=(18, 0, 4), m=P['green'], bevel=0.6)
    box('lgauntplate', (-0.405, -0.04, 1.08), (0.02, 0.06, 0.085), rot=(18, 0, 4), m=P['dgreen'], bevel=0.6)
    torus('lwrist', (-0.37, -0.065, 0.985), 0.062, 0.013, rot=(18, 0, 0), m=P['gold'])
    tube('lgauntglow', [(-0.43, -0.02, 1.13), (-0.425, -0.06, 1.03)], [0.005, 0.005], m=glow)
    # clenched fist: palm block, four curled fingers, thumb across, gold knuckle plate
    box('palm', (-0.375, -0.085, 0.915), (0.05, 0.04, 0.05), rot=(10, 0, 0), m=P['gun'], bevel=0.5)
    for k in range(4):
        box('finger', (-0.41 + k * 0.023, -0.122, 0.905), (0.011, 0.018, 0.022), rot=(10, 0, 0), m=P['gun'], bevel=0.7)
    box('thumb', (-0.385, -0.135, 0.88), (0.035, 0.012, 0.012), rot=(0, 0, 10), m=P['gun'], bevel=0.7)
    box('knuckleplate', (-0.375, -0.142, 0.925), (0.048, 0.01, 0.014), rot=(10, 0, 0), m=P['gold'], bevel=0.6)
    # right arm cannon: forearm pointing forward
    tube('rforearm', [(0.35, 0.03, 1.22), (0.37, -0.1, 1.17), (0.38, -0.22, 1.14)], [0.07, 0.07, 0.065], m=P['suit'])
    tube('cannon', [(0.36, 0.02, 1.2), (0.375, -0.15, 1.16), (0.385, -0.36, 1.13)], [0.105, 0.1, 0.085], m=P['green'])
    for k, y in enumerate((-0.05, -0.17, -0.29)):
        torus('cring', (0.372 + 0.006 * k, y, 1.18 - 0.02 * k), 0.098 - 0.006 * k, 0.012, rot=(90, 0, 0), m=P['gold'])
    tube('nozzle', [(0.385, -0.36, 1.13), (0.388, -0.42, 1.125)], [0.07, 0.06], m=P['gun'])
    ellipsoid('jet', (0.388, -0.425, 1.125), (0.045, 0.012, 0.045), m=water)
    tube('tank', [(0.45, 0.02, 1.21), (0.46, -0.2, 1.17)], [0.035, 0.03], m=water)
    tube('hiptank', [(0.27, 0.06, 0.92), (0.28, 0.06, 1.08)], [0.055, 0.055], m=P['gun'])
    tube('hiptankglass', [(0.31, 0.04, 0.94), (0.315, 0.04, 1.06)], [0.025, 0.025], m=water)
    torus('hiptankring', (0.275, 0.06, 1.0), 0.058, 0.01, m=P['gold'])
    tube('hose', [(0.4, 0.06, 1.17), (0.42, 0.12, 1.08), (0.34, 0.12, 1.06), (0.29, 0.08, 1.07)], [0.016, 0.016, 0.016, 0.016], m=P['suit'])
    for px in (-0.17, -0.06):
        box('pouch', (px, -0.13 + 0.03 * (px < -0.1), 0.98), (0.045, 0.03, 0.05), m=P['dgreen'], bevel=0.5)
        box('pouchflap', (px, -0.145 + 0.03 * (px < -0.1), 1.015), (0.047, 0.02, 0.018), m=P['gold'], bevel=0.5)
    # helmet: dark faceplate with a sharp glowing eye slit, beetle horn, cheek guards
    ellipsoid('helmet', (0, 0.02, 1.82), (0.175, 0.185, 0.18), m=P['green'])
    fp = ellipsoid('faceplate', (0, -0.035, 1.79), (0.158, 0.16, 0.13), m=tint)
    c = box('fpcut', (0, 0.12, 1.79), (0.3, 0.12, 0.3), sub=0); c.hide_render = True; c.display_type = 'WIRE'
    b = fp.modifiers.new('cut', 'BOOLEAN'); b.operation = 'DIFFERENCE'; b.object = c; fp.modifiers.move(fp.modifiers.find('cut'), 0)
    for s in (-1, 1):
        # V-shaped eye slit: two angled glowing bars meeting at the centre
        box('cheek', (0.13 * s, -0.08, 1.72), (0.02, 0.075, 0.045), rot=(-15, 0, 30 * s), m=P['gold'], bevel=0.7)
    dimglow = mat('dimglow', '#ff6a00', rough=0.1, emit='#ff6a00', emit_str=0.6)
    ellipsoid('jaw', (0, -0.13, 1.68), (0.1, 0.06, 0.04), m=P['gun'])
    # faceplate edge: points on the faceplate surface where it meets the helmet shell
    fc, fs = Vector((0, -0.035, 1.79)), Vector((0.158, 0.16, 0.13))
    hc, hs = Vector((0, 0.02, 1.82)), Vector((0.175, 0.185, 0.18))
    inside = lambda q: ((q.x - hc.x) / hs.x) ** 2 + ((q.y - hc.y) / hs.y) ** 2 + ((q.z - hc.z) / hs.z) ** 2 < 1.0
    edge = []
    for i in range(72):
        phi = 2 * math.pi * i / 72
        found = None
        for j in range(1, 400):
            th = (math.pi / 2) * j / 400      # 0 = straight ahead (-Y), pi/2 = side
            d = Vector((math.sin(th) * math.cos(phi), -math.cos(th), math.sin(th) * math.sin(phi)))
            q = Vector((fc.x + fs.x * d.x, fc.y + fs.y * d.y, fc.z + fs.z * d.z))
            if q.y > 0.0: break                 # the faceplate is cut at y = 0
            if inside(q):
                found = q; break
        if found: edge.append(found + (found - fc).normalized() * 0.004)
    if len(edge) > 8:
        cu = bpy.data.curves.new('visoredge', 'CURVE'); cu.dimensions = '3D'; cu.bevel_depth = 0.0065; cu.bevel_resolution = 3
        sp = cu.splines.new('NURBS'); sp.points.add(len(edge) - 1)
        for pt, c in zip(sp.points, edge): pt.co = (c.x, c.y, c.z, 1)
        sp.use_cyclic_u = True; sp.order_u = 4; cu.resolution_u = 6
        eo = bpy.data.objects.new('visoredge', cu); bpy.context.collection.objects.link(eo); eo.data.materials.append(glow)
    tube('horn', [(0, -0.14, 1.9), (0, -0.19, 1.99), (0, -0.16, 2.1), (0, -0.08, 2.17)], [0.05, 0.038, 0.022, 0.006], m=P['green'])
    tube('hornedge', [(0, -0.17, 1.9), (0, -0.215, 1.99), (0, -0.18, 2.09)], [0.012, 0.01, 0.005], m=P['gold'])
    box('crest', (0, 0.08, 1.98), (0.016, 0.14, 0.035), m=P['gold'], bevel=0.6)
    return group('FlexC2', before, at, turn)
