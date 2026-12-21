# Earth hub props, low-poly and stylized, for the Unity hub island (one FBX per prop).
# Units are metres; each prop stands on its origin. Blender +Y becomes Unity -Z after import.
import sys, os, math, random, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix, noise
from kit import reset, mat

P = {  # Earth palette: lush greens with the world's bright #7dff5a accent, warm wood and mossy stone
    'leaf': '#3f9b3a', 'leaf2': '#5cbf45', 'leaf3': '#2e7a33', 'pine': '#2a6b3c', 'bark': '#6b4a2e', 'bark2': '#8a6440',
    'stone': '#8d8a7e', 'stone2': '#a8a392', 'moss': '#5a8f3a', 'gold': '#f0c040', 'glowcap': '#7dff5a',
    'cap': '#d8433a', 'cap2': '#f2e6c8', 'petal': '#ff7aa8', 'petal2': '#ffd04a', 'heart': '#ff4060', 'wood': '#9a6a3e',
    'paper': '#efe6cc', 'dark': '#1c140c', 'grass': '#5fae3e', 'rune': '#7dff5a',
}
MATS = {}
def M(name, **kw):
    if name not in MATS:
        kw.setdefault('rough', 0.75)
        MATS[name] = mat('Env_' + name, P.get(name, '#ffffff') if 'color' not in kw else kw.pop('color'), coat=0.0, **kw)
    return MATS[name]

def obj_from_bm(name, bm, material, smooth=False):
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); bpy.context.collection.objects.link(o)
    o.data.materials.append(material)
    for p in me.polygons: p.use_smooth = smooth
    return o

def jitter(bm, amount, seed, scale=1.0):
    rnd = random.Random(seed)
    off = Vector((rnd.random() * 50, rnd.random() * 50, rnd.random() * 50))
    for v in bm.verts:
        n = noise.noise_vector(v.co * scale + off)
        v.co += n * amount

def blob(name, loc, size, material, seed, rough=0.25, sub=2, smooth=True):
    bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=sub, radius=1.0)
    jitter(bm, rough, seed, 1.3)
    bmesh.ops.scale(bm, vec=size, verts=bm.verts); bmesh.ops.translate(bm, vec=loc, verts=bm.verts)
    return obj_from_bm(name, bm, material, smooth)

def cyl(name, loc, r1, r2, h, material, segs=8, smooth=True, rot=None, seed=None, rough=0.0):
    bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, segments=segs, radius1=r1, radius2=r2, depth=h)
    bmesh.ops.translate(bm, vec=(0, 0, h / 2), verts=bm.verts)
    if seed is not None: jitter(bm, rough, seed, 0.9)
    if rot: bmesh.ops.rotate(bm, cent=(0, 0, 0), matrix=rot, verts=bm.verts)
    bmesh.ops.translate(bm, vec=loc, verts=bm.verts)
    return obj_from_bm(name, bm, material, smooth)

def boxm(name, loc, size, material, rot=None):
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0)
    bmesh.ops.scale(bm, vec=size, verts=bm.verts)
    if rot: bmesh.ops.rotate(bm, cent=(0, 0, 0), matrix=rot, verts=bm.verts)
    bmesh.ops.translate(bm, vec=loc, verts=bm.verts)
    return obj_from_bm(name, bm, material, False)

def torus_m(name, loc, R, r, material, maj=24, mnr=8, rot=None):
    bpy.ops.mesh.primitive_torus_add(major_radius=R, minor_radius=r, major_segments=maj, minor_segments=mnr, location=(0, 0, 0))
    o = bpy.context.object; o.name = name
    if rot: o.data.transform(rot.to_4x4())
    o.data.transform(Matrix.Translation(loc))
    o.data.materials.append(material)
    for p in o.data.polygons: p.use_smooth = True
    return o

def join_export(name, out):
    objs = [o for o in bpy.context.scene.objects if o.type == 'MESH']
    for o in bpy.context.view_layer.objects: o.select_set(False)
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.object.join()
    o = bpy.context.object; o.name = name; o.data.name = name
    tris = sum(len(p.vertices) - 2 for p in o.data.polygons)
    bpy.ops.export_scene.fbx(filepath=os.path.join(out, name + '.fbx'), use_selection=True, object_types={'MESH'},
                             apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', mesh_smooth_type='FACE',
                             use_mesh_modifiers=True, path_mode='STRIP', bake_anim=False)
    return tris

R = lambda deg, axis: Matrix.Rotation(math.radians(deg), 3, axis)

# ---------------------------------------------------------------- props
def tree_oak(seed=1):
    rnd = random.Random(seed)
    cyl('trunk', (0, 0, 0), 0.55, 0.32, 4.2, M('bark'), segs=7, seed=seed, rough=0.08)
    cyl('branch', (0, 0, 3.0), 0.18, 0.1, 2.2, M('bark'), segs=5, rot=R(40, 'Y'))
    for i, (x, y, z, s) in enumerate([(0, 0, 5.4, 2.6), (1.4, 0.6, 4.8, 1.9), (-1.2, -0.8, 4.9, 2.0), (0.3, 1.3, 6.3, 1.6)]):
        blob('leaves', (x, y, z), (s, s, s * 0.85), M(['leaf', 'leaf2', 'leaf3'][i % 3]), seed * 10 + i, rough=0.28, sub=2)

def tree_pine(seed=2):
    cyl('trunk', (0, 0, 0), 0.38, 0.22, 2.4, M('bark2'), segs=6)
    for i, (z, r, h) in enumerate([(1.6, 2.6, 3.4), (3.6, 2.0, 3.0), (5.4, 1.4, 2.6), (7.0, 0.8, 2.0)]):
        cyl('needles', (0, 0, z), r, 0.05, h, M('pine'), segs=8, smooth=False, seed=seed * 7 + i, rough=0.12)

def bush(seed=3):
    for i, (x, y, z, s) in enumerate([(0, 0, 0.7, 1.1), (0.8, 0.3, 0.55, 0.8), (-0.7, -0.4, 0.5, 0.75)]):
        blob('bush', (x, y, z), (s, s, s * 0.8), M(['leaf2', 'leaf', 'leaf3'][i]), seed * 5 + i, rough=0.25, sub=1)

def rock(seed=4, big=False):
    s = (2.4, 1.9, 1.5) if big else (1.1, 0.9, 0.7)
    blob('rock', (0, 0, s[2] * 0.45), s, M('stone'), seed, rough=0.35, sub=1, smooth=False)
    blob('moss', (0.1 * s[0], 0, s[2] * 0.95), (s[0] * 0.6, s[1] * 0.55, s[2] * 0.25), M('moss'), seed + 1, rough=0.2, sub=1)

def mushroom(seed=5):
    for i, (x, y, h, r) in enumerate([(0, 0, 0.9, 0.55), (0.6, 0.3, 0.55, 0.35), (-0.4, 0.5, 0.4, 0.28)]):
        cyl('stem', (x, y, 0), r * 0.35, r * 0.28, h, M('cap2'), segs=6)
        blob('cap', (x, y, h), (r, r, r * 0.55), M('glowcap', emit='#7dff5a', emit_str=1.2), seed + i, rough=0.08, sub=1)

def flowers(seed=6):
    rnd = random.Random(seed)
    for i in range(5):
        x, y = rnd.uniform(-0.8, 0.8), rnd.uniform(-0.8, 0.8)
        h = rnd.uniform(0.35, 0.7)
        cyl('stem', (x, y, 0), 0.03, 0.025, h, M('grass'), segs=4, smooth=False)
        cyl('petals', (x, y, h), 0.16, 0.16, 0.05, M('petal' if i % 2 else 'petal2'), segs=6, smooth=False)

def grass(seed=7):
    rnd = random.Random(seed)
    for i in range(6):
        a = i / 6 * 2 * math.pi
        bm = bmesh.new()
        h = rnd.uniform(0.45, 0.8)
        v = [bm.verts.new(p) for p in [(-0.06, 0, 0), (0.06, 0, 0), (0.0, 0.05, h)]]
        bm.faces.new(v)
        bmesh.ops.rotate(bm, cent=(0, 0, 0), matrix=R(math.degrees(a), 'Z') @ R(rnd.uniform(-20, 20), 'X'), verts=bm.verts)
        bmesh.ops.translate(bm, vec=(math.cos(a) * 0.12, math.sin(a) * 0.12, 0), verts=bm.verts)
        obj_from_bm('blade', bm, M('grass'), False)

# ---------------------------------------------------------------- landmarks (same sizes as the gray boxes)
def stone_arch(seed=8):
    rnd = random.Random(seed)
    for side in (-6, 6):
        z = 0
        for k in range(5):
            h = rnd.uniform(2.2, 2.8)
            boxm('block', (side + rnd.uniform(-0.15, 0.15), 0, z + h / 2), (2.4, 2.4, h), M('stone2' if k % 2 else 'stone'), rot=R(rnd.uniform(-6, 6), 'Z'))
            z += h
        blob('moss', (side, 0, z), (1.5, 1.5, 0.4), M('moss'), seed + side, rough=0.15, sub=1)
    for k in range(9):
        a = math.pi * k / 8
        boxm('keystone', (-6.6 * math.cos(a), 0, 11.6 + 2.4 * math.sin(a)), (2.0, 2.6, 1.7), M('stone2' if k % 2 else 'stone'), rot=R(-math.degrees(a) + 90, 'Y'))
    blob('vines', (0, 0, 14.0), (4.5, 1.6, 0.6), M('leaf'), seed + 3, rough=0.2, sub=1)

def stump_door(seed=9):
    cyl('stump', (0, 0, 0), 4.0, 3.4, 8.5, M('bark'), segs=12, seed=seed, rough=0.25)
    cyl('roots', (0, 0, 0), 4.8, 3.9, 1.2, M('bark2'), segs=12, smooth=False, seed=seed + 1, rough=0.3)
    blob('roof', (0, 0, 8.6), (4.2, 4.2, 1.6), M('moss'), seed + 2, rough=0.3, sub=2)
    boxm('door', (0, -3.55, 2.3), (2.6, 0.5, 4.4), M('dark'))
    boxm('frame', (0, -3.6, 4.7), (3.2, 0.5, 0.5), M('wood'))
    cyl('lamp', (1.9, -3.7, 3.6), 0.25, 0.25, 0.5, M('gold', emit='#ffd060', emit_str=2.0), segs=6)

def ring_gate(seed=10):
    cyl('post', (0, 0, 0), 0.6, 0.45, 6.5, M('wood'), segs=7)
    torus_m('ring', (0, 0, 11), 6.0, 0.55, M('gold', metal=0.8, rough=0.3), rot=R(90, 'X'))
    for k in range(6):
        a = k / 6 * 2 * math.pi
        blob('leaf', (6 * math.cos(a), 0, 11 + 6 * math.sin(a)), (0.8, 0.5, 0.5), M('leaf2'), seed + k, rough=0.15, sub=1)

def boss_tower(seed=11):
    cyl('trunk', (0, 0, -2), 7.5, 5.0, 26, M('bark'), segs=14, seed=seed, rough=0.6)
    for k in range(5):
        a = k / 5 * 2 * math.pi
        cyl('root', (7 * math.cos(a), 7 * math.sin(a), -2), 2.2, 0.6, 7, M('bark2'), segs=6, rot=R(35, 'X') @ R(math.degrees(a) + 90, 'Z'))
    torus_m('nest', (0, 0, 24.5), 6.0, 1.6, M('wood'), maj=20, mnr=6)
    blob('glow', (0, 0, 25.5), (3.2, 3.2, 1.6), M('gold', emit='#ffb040', emit_str=2.5), seed + 7, rough=0.1, sub=2)
    for k in range(6):
        a = k / 6 * 2 * math.pi
        blob('crown', (7.5 * math.cos(a), 7.5 * math.sin(a), 22), (3.0, 3.0, 2.4), M('leaf3'), seed + 20 + k, rough=0.3, sub=1)

def shop_hut(seed=12):
    cyl('walls', (0, 0, 0), 3.4, 3.2, 4.8, M('cap2'), segs=10)
    blob('cap', (0, 0, 5.2), (4.6, 4.6, 2.2), M('cap'), seed, rough=0.12, sub=2)
    for k in range(6):
        a = k / 6 * 2 * math.pi + 0.3
        blob('spot', (3.0 * math.cos(a), 3.0 * math.sin(a), 6.0), (0.7, 0.7, 0.35), M('cap2'), seed + k, rough=0.05, sub=1)
    boxm('door', (3.3, 0, 1.6), (0.5, 2.2, 3.2), M('dark'))
    boxm('sign', (3.5, 0, 4.1), (0.25, 3.2, 0.9), M('gold'))
    cyl('lantern', (3.6, 1.6, 2.6), 0.22, 0.22, 0.5, M('gold', emit='#ffd060', emit_str=2.0), segs=6)

def lives_flower(seed=13):
    cyl('stem', (0, 0, 0), 0.35, 0.25, 2.4, M('grass'), segs=6)
    for k in range(8):
        a = k / 8 * 2 * math.pi
        blob('petal', (1.5 * math.cos(a), 1.5 * math.sin(a), 2.5), (1.2, 0.55, 0.18), M('petal'), seed + k, rough=0.05, sub=1).rotation_euler = (0, 0, 0)
    blob('heart', (0, 0, 2.65), (0.8, 0.8, 0.4), M('heart', emit='#ff4060', emit_str=0.8), seed + 9, rough=0.02, sub=2)
    for k in range(2):
        blob('leaf', ((-1) ** k * 0.9, 0, 0.9), (0.9, 0.35, 0.12), M('leaf2'), seed + 20 + k, rough=0.05, sub=1)

def board(seed=14):
    for x in (-1.4, 1.4): cyl('post', (x, 0, 0), 0.15, 0.13, 2.9, M('wood'), segs=6)
    boxm('board', (0, 0, 2.3), (3.6, 0.2, 1.6), M('wood'))
    for i, x in enumerate((-0.9, 0.0, 0.9)): boxm('note', (x, -0.12, 2.35), (0.7, 0.05, 0.9), M('paper'), rot=R((i - 1) * 6, 'Y'))
    boxm('roof', (0, 0, 3.25), (4.2, 0.9, 0.2), M('bark2'))

def start_pad(seed=15):
    cyl('base', (0, 0, -1.0), 9.2, 9.0, 1.4, M('stone2'), segs=24, smooth=False)
    for k in range(10):
        a = k / 10 * 2 * math.pi
        boxm('stone', (8.4 * math.cos(a), 8.4 * math.sin(a), 0.55), (1.6, 1.1, 0.5), M('stone'), rot=R(math.degrees(a), 'Z'))
    blob('moss', (2, 1, 0.45), (3, 2, 0.12), M('moss'), seed, rough=0.1, sub=1)
    cyl('rune', (0, 0, 0.38), 2.2, 2.2, 0.08, M('rune', emit='#7dff5a', emit_str=1.0), segs=16, smooth=False)

def portal(seed=16):
    for k in range(14):
        a = k / 14 * 2 * math.pi
        boxm('stone', (5.6 * math.cos(a), 0, 5.6 + 5.6 * math.sin(a)), (1.6, 1.6, 2.4), M('stone2' if k % 2 else 'stone'), rot=R(-math.degrees(a), 'Y'))
        if k % 2 == 0: boxm('rune', (5.6 * math.cos(a), -0.82, 5.6 + 5.6 * math.sin(a)), (0.5, 0.05, 0.9), M('rune', emit='#7dff5a', emit_str=2.0), rot=R(-math.degrees(a), 'Y'))
    blob('mist', (0, 0, 5.6), (4.4, 0.15, 4.4), M('rune', emit='#7dff5a', emit_str=1.2, alpha=0.5), seed, rough=0.05, sub=2)

PROPS = {'TreeOak': tree_oak, 'TreePine': tree_pine, 'Bush': bush, 'Rock': rock, 'RockBig': lambda: rock(40, True),
         'Mushrooms': mushroom, 'Flowers': flowers, 'Grass': grass,
         'StoneArch': stone_arch, 'StumpDoor': stump_door, 'RingGate': ring_gate, 'BossTower': boss_tower,
         'ShopHut': shop_hut, 'LivesFlower': lives_flower, 'Board': board, 'StartPad': start_pad, 'Portal': portal}

if __name__ == '__main__':
    out = sys.argv[-1]
    os.makedirs(out, exist_ok=True)
    table, report = {}, {}
    def srgb(c): return [round((12.92 * v if v <= 0.0031308 else 1.055 * v ** (1 / 2.4) - 0.055), 4) for v in c[:3]]
    for name, build in PROPS.items():
        reset(); MATS.clear()
        build()
        report[name] = join_export(name, out)
        for m in bpy.data.materials:
            if not m.name.startswith('Env_') or m.name in table: continue
            b = m.node_tree.nodes['Principled BSDF']; g = lambda k: b.inputs[k].default_value
            table[m.name] = {'name': m.name, 'color': srgb(g('Base Color')), 'metallic': round(g('Metallic'), 3),
                             'smoothness': round(min(0.95, (1 - g('Roughness')) * 0.6), 3), 'emission': srgb(g('Emission Color')),
                             'emissionStrength': round(g('Emission Strength'), 3), 'alpha': round(g('Alpha'), 3)}
    with open(os.path.join(out, 'EnvMaterials.json'), 'w') as f:
        json.dump({'materials': list(table.values())}, f, indent=1)
    print('PROPS', json.dumps(report))
