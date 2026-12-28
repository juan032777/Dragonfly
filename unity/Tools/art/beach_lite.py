# The game's copies of level 2's beach models: crabs, castle, gull, ring and rocks with one small picture of flat colours (BeachPalette.bytes, 64 x 2: colours, then glows, RGBA; shader RealmSuit).
# Usage: python3 beach_lite.py <Art/Environments/Realm> <Resources/Realm>      runs props_bucketcrab.py, props_castle.py and props_beach.py into a temp folder first
# Later parts add their models to NAMES (part 3 onwards: sling, shell, the castle's inside). Colours keep their place as long as new sets come last.
import sys, os, json, subprocess, tempfile
here = os.path.dirname(os.path.abspath(__file__)); out, res = sys.argv[1:3]; tmp = tempfile.mkdtemp()
NAMES = {'CrabBody': 0, 'CrabFace': 0, 'CrabArm': 0, 'CrabClaw': 0, 'CrabThumb': 0, 'CrabLegs': 0, 'CrabSandball': 0, 'CastleKeep': 9000, 'CastleGate': 0, 'CastleRun': 900, 'CastleFlag': 0, 'GullBody': 0, 'GullWing': 0, 'SwimRing': 0, 'ShelfRock': 0, 'ShelfLong': 0}
cols = []
for s, j in (('props_bucketcrab.py', 'Crab'), ('props_castle.py', 'Castle'), ('props_beach.py', 'Beach')): subprocess.run([sys.executable, os.path.join(here, s), tmp], check=True, stdout=subprocess.DEVNULL); cols += json.load(open(f'{tmp}/{j}_Materials.json'))['materials']
import bpy, math
from mathutils import Matrix, Vector
sys.path.insert(0, here); sys.argv = sys.argv[:1]
import props_wave as W, props_bucketcrab as C          # the crab's small parts put together, so one crab is 11 things to draw and not 17: three legs of a side; an eye with its brow
def join(name, parts, cols_):
    W.PRE = 'Crab_'; W.COL.clear(); W.COL.update({k: v if isinstance(v, tuple) else (v, 0) for k, v in cols_.items()}); bpy.ops.wm.read_factory_settings(use_empty=True); b = W.M(6)
    for fn, at, turn in parts:
        n0 = len(b.v); fn(b); m = Matrix.Rotation(math.radians(turn), 4, 'Z')
        for i in range(n0, len(b.v)): b.v[i] = m @ Vector(b.v[i]) + W.uu(*at)
    b.obj(name); bpy.ops.object.select_all(action='SELECT'); bpy.ops.export_scene.fbx(filepath=f'{tmp}/{name}.fbx', use_selection=True, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE')
join('CrabLegs', [(C.leg, p, 10 + j * 24) for j, p in enumerate(C.PARTS['legs'])], C.COL); join('CrabFace', [(C.eye, (0, 0, 0), 0), (C.brow, C.BROW, -14)], C.COL)
names = [c['name'] for c in cols]; assert len(names) <= 64, len(names); rgb = lambda h: [int(h[i:i + 2], 16) for i in (1, 3, 5)]
for name, want in NAMES.items():
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=f'{tmp}/{name}.fbx'); o = [q for q in bpy.data.objects if q.type == 'MESH'][0]; bpy.context.view_layer.objects.active = o; o.select_set(True); n0 = sum(len(p.vertices) - 2 for p in o.data.polygons)
    o.data.transform(o.matrix_world.inverted() @ Matrix.Rotation(math.pi, 4, 'Z') @ o.matrix_world)          # the wave kit's x and z come out the other way round in Unity
    if want and n0 > want: m = o.modifiers.new('d', 'DECIMATE'); m.ratio = want / n0; m.use_collapse_triangulate = True; bpy.ops.object.modifier_apply(modifier='d')
    mats = [s.material.name.split('.')[0] for s in o.material_slots]; uv = o.data.uv_layers[0] if o.data.uv_layers else o.data.uv_layers.new(name='UVMap')
    for p in o.data.polygons:
        u = (names.index(mats[p.material_index]) + .5) / 64; p.use_smooth = False
        for l in p.loop_indices: uv.data[l].uv = (u, .5)
    for p in o.data.polygons: p.material_index = 0
    o.data.materials.clear(); o.data.materials.append(bpy.data.materials.new('Realm')); bpy.ops.object.select_all(action='DESELECT'); o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=os.path.join(out, name + '.fbx'), use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
    print(name, n0, '->', sum(len(p.vertices) - 2 for p in o.data.polygons), [round(v, 2) for v in o.dimensions])
pad = lambda q: q + [0, 0, 0, 255] * (64 - len(names)); open(res + '/BeachPalette.bytes', 'wb').write(bytes(pad([v for c in cols for v in rgb(c['color']) + [255]]) + pad([v for c in cols for v in [int(x * min(1, c['glow'])) for x in rgb(c['color'])] + [255]]))); print(len(names), 'colours')
