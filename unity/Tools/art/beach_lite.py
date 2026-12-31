# The game's copies of level 2's beach models: crabs, castle, gull, ring and rocks with one small picture of flat colours (BeachPalette.bytes, 64 x 2: colours, then glows, RGBA; shader RealmSuit).
# Usage: python3 beach_lite.py <Art/Environments/Realm> <Resources/Realm>      runs props_bucketcrab.py, props_castle.py and props_beach.py into a temp folder first
# CastleKeep is the light castle for far away, CastleNear the whole one without the sticks outside (in the game they go round the tower, one CastleStick each), CastleDeck the wooden walk on top.
# The rolling shell has its own picture, ShellPalette.bytes (the first one is nearly full). Colours keep their place as long as new sets come last.
import sys, os, json, subprocess, tempfile
here = os.path.dirname(os.path.abspath(__file__)); out, res = sys.argv[1:3]; tmp = tempfile.mkdtemp()
NAMES = {'CrabBody': 0, 'CrabFace': 0, 'CrabArm': 0, 'CrabClaw': 0, 'CrabThumb': 0, 'CrabLegs': 0, 'CrabSandball': 0, 'CrabBucketGreen': 0, 'CrabBucketBlue': 0, 'CrabBucketYellow': 0, 'CrabSpade': 0, 'CastleKeep': 9000, 'CastleNear': 0, 'CastleDeck': 0, 'CastleStick': 0, 'CastleGateSmashed': 0, 'CastleCrack': 0, 'CastleRubble': 0, 'CastleGate': 0, 'CastleRun': 0, 'CastleFlag': 0, 'GullBody': 0, 'GullWing': 0, 'SwimRing': 0, 'ShelfRock': 0, 'ShelfLong': 0}
cols = []
for s, j in (('props_bucketcrab.py', 'Crab'), ('props_castle.py', 'Castle'), ('props_beach.py', 'Beach')): subprocess.run([sys.executable, os.path.join(here, s), tmp], check=True, stdout=subprocess.DEVNULL); cols += json.load(open(f'{tmp}/{j}_Materials.json'))['materials']
import bpy, bmesh, math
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
import props_castle as K
def castle(name, fn):
    W.PRE = 'Castle_'; W.COL.clear(); W.COL.update({k: v if isinstance(v, tuple) else (v, 0) for k, v in K.COL.items()}); bpy.ops.wm.read_factory_settings(use_empty=True); b = W.M(11); fn(b); b.obj(name); bpy.ops.object.select_all(action='SELECT'); bpy.ops.export_scene.fbx(filepath=f'{tmp}/{name}.fbx', use_selection=True, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE')
def deck(b):
    """Planks on top of the wall, from -32 degrees round the sea side to 158 degrees; y 0 is where you stand."""
    a0, a1, n = math.radians(-32), math.radians(158), 62
    for i in range(n):
        a = a0 + (a1 - a0) * (i + .5) / n; r0, r1 = 13.55 + b.r.uniform(-.10, .06), 17.7; K.box(b, (math.cos(a) * (r0 + r1) / 2, -.14 + b.r.uniform(-.015, .015), math.sin(a) * (r0 + r1) / 2), (r1 - r0, .24, 15.6 * (a1 - a0) / n * 1.03), ['wood', 'cut', 'wood', 'wood2'][i % 4], -a)
        if i % 2 == 0: b.lump((math.cos(a) * 13.6, .0, math.sin(a) * 13.6), (.24, .13, .24), 'white', 1, .15)
        if i % 6 == 3: K.box(b, (math.cos(a) * 14.2, -1.1, math.sin(a) * 14.2), (.3, 1.9, .3), 'wood2', -a); K.box(b, (math.cos(a) * 15.6, -.45, math.sin(a) * 15.6), (3.9, .3, .3), 'wood2', -a)
def stick(b): K.box(b, (0, -.12, 0), (1.25, .22, 2.7), 'cut'); b.lump((0, -.12, 1.35), (.62, .11, .42), 'cut', 1, 0); K.box(b, (0, -.11, .2), (1.0, .235, .5), 'wood')
castle('CastleNear', lambda b: K.keep(b, False)); castle('CastleDeck', deck); castle('CastleStick', stick)
names = [c['name'] for c in cols]; assert len(names) <= 64, len(names); rgb = lambda h: [int(h[i:i + 2], 16) for i in (1, 3, 5)]
# Rounded light on round things, a clean edge where a thing really has one: the old flat faces broke the light into triangles and tore the ink line apart (black claws, the black spike). Degrees between two faces from which on an edge stays sharp.
SHARP = {'Crab': 62, 'Shelf': 40, 'Castle': 38, 'Gull': 50, 'Swim': 60, 'RollShell': 58, 'Shell': 40, 'Split': 48, 'Sea': 40, 'Cave': 50, 'Shaft': 48, 'Mush': 55, 'WaveFoam': 180, 'WaveTube': 180, 'WaveMouth': 180, 'WaveFront': 180, 'WaveSpray': 180, 'WaveWood': 40, 'WaveFish': 40, 'Tunnel': 35, 'Switch': 35, 'SeaFloor': 180, 'SeaStorm': 60, 'SeaStone': 45, 'SeaCoral': 35, 'Siren': 60, 'Shark': 50, 'River': 75, 'RiverLog': 60, 'RootArch': 100, 'FallGate': 62, 'BogTree': 100, 'ReedWall': 30, 'BankStone': 80, 'BogLily': 30, 'SeaArch': 75, 'HouseOut': 60, 'HouseIn': 42, 'HouseDoor': 30}
def soften(o, name):
    want = max(((len(k), v) for k, v in SHARP.items() if name.startswith(k)), default=(0, 0))[1]          # the longest name wins
    if not want: [setattr(p, 'use_smooth', False) for p in o.data.polygons]; return
    if not name.startswith(('MushStep', 'GullWing', 'CastleFlag', 'Leviathan', 'SeaKelp', 'GlassCrack')): bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=.0008); bm.to_mesh(o.data); bm.free()
    [setattr(p, 'use_smooth', True) for p in o.data.polygons]; o.data.set_sharp_from_angle(angle=math.radians(want))
def lite(NAMES, names):
    for name, want in NAMES.items():
        bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=f'{tmp}/{name}.fbx'); o = [q for q in bpy.data.objects if q.type == 'MESH'][0]; bpy.context.view_layer.objects.active = o; o.select_set(True); o.data.shape_keys and o.shape_key_clear(); n0 = sum(len(p.vertices) - 2 for p in o.data.polygons)
        o.data.transform(o.matrix_world.inverted() @ Matrix.Rotation(math.pi, 4, 'Z') @ o.matrix_world)          # the wave kit's x and z come out the other way round in Unity
        if want and n0 > want: m = o.modifiers.new('d', 'DECIMATE'); m.ratio = want / n0; m.use_collapse_triangulate = True; bpy.ops.object.modifier_apply(modifier='d')
        if name.startswith('MushStep'):          # an open fan: seen from both sides
            import bmesh; bm = bmesh.new(); bm.from_mesh(o.data); d = bmesh.ops.duplicate(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:]); bmesh.ops.reverse_faces(bm, faces=[g for g in d['geom'] if isinstance(g, bmesh.types.BMFace)]); bm.to_mesh(o.data); bm.free()
        mats = [s.material.name.split('.')[0] for s in o.material_slots]; uv = o.data.uv_layers[0] if o.data.uv_layers else o.data.uv_layers.new(name='UVMap')
        for p in o.data.polygons:
            u = (names.index(mats[p.material_index]) + .5) / 64
            for l in p.loop_indices: uv.data[l].uv = (u, .5)
        for p in o.data.polygons: p.material_index = 0
        soften(o, name)
        o.data.materials.clear(); o.data.materials.append(bpy.data.materials.new('Realm')); bpy.ops.object.select_all(action='DESELECT'); o.select_set(True)
        bpy.ops.export_scene.fbx(filepath=os.path.join(out, name + '.fbx'), use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
        print(name, n0, '->', sum(len(p.vertices) - 2 for p in o.data.polygons), [round(v, 2) for v in o.dimensions])
def picture(file, cols): pad = lambda q: q + [0, 0, 0, 255] * (64 - len(cols)); open(res + '/' + file, 'wb').write(bytes(pad([v for c in cols for v in rgb(c['color']) + [255]]) + pad([v for c in cols for v in [int(x * min(1, c['glow'])) for x in rgb(c['color'])] + [255]]))); print(file, len(cols), 'colours')
lite(NAMES, names); picture('BeachPalette.bytes', cols)
subprocess.run([sys.executable, os.path.join(here, 'props_rollshell.py'), tmp], check=True, stdout=subprocess.DEVNULL); cols = json.load(open(f'{tmp}/Shell_Materials.json'))['materials']
lite({'RollShell': 0, 'ShellHermit': 0, 'ShellGroove': 0, 'ShellPeg': 0, 'ShellPegBroken': 0}, [c['name'] for c in cols]); picture('ShellPalette.bytes', cols)
# The wave, the cliff and the cave where they are torn apart (props_wave.py, props_split.py); the mushrooms (props_mushrooms.py) with one picture for lit and one for dark.
cols = []
for s, j in (('props_wave.py', 'Wave'), ('props_split.py', 'Split')): subprocess.run([sys.executable, os.path.join(here, s), tmp], check=True, stdout=subprocess.DEVNULL); cols += json.load(open(f'{tmp}/{j}_Materials.json'))['materials']
lite({'WaveTube': 0, 'WaveMouth': 0, 'WaveFront': 12000, 'WaveFoam': 0, 'WaveSpray': 0, 'WaveWeed': 0, 'WaveWood': 0, 'WaveFish': 0, 'SeaCliff': 0, 'SplitCave': 0, 'SplitRock': 0, 'CaveSpike': 0, 'CaveSpikeUp': 0, 'CaveChunk': 0, 'CaveJelly': 0, 'ShaftPiece': 0, 'ShaftFork': 0, 'MushHill': 0}, [c['name'] for c in cols]); picture('WavePalette.bytes', cols)
subprocess.run([sys.executable, os.path.join(here, 'props_mushrooms.py'), tmp], check=True, stdout=subprocess.DEVNULL); cols = json.load(open(f'{tmp}/Mush_Materials.json'))['materials']; lit = [c for c in cols if not c['name'].endswith('_off')]; off = {c['name'][:-4]: c for c in cols if c['name'].endswith('_off')}
import props_mushrooms as Q          # the step folded up against the wall as a model of its own: simpler in the game than a blend shape
bpy.ops.wm.read_factory_settings(use_empty=True); W.COL.clear(); b = Q.make('MushStep', 1.0); b.obj('MushStepShut'); bpy.ops.object.select_all(action='SELECT'); bpy.ops.export_scene.fbx(filepath=f'{tmp}/MushStepShut.fbx', use_selection=True, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE')
lite({'MushSinger': 0, 'MushTiny': 0, 'MushStep': 0, 'MushStepShut': 0, 'MushBounce': 0}, [c['name'] for c in lit]); picture('MushPalette.bytes', lit); picture('MushOffPalette.bytes', [off.get(c['name'], c) for c in lit])
# The glass tunnel (props_tunnel.py) with a picture of its own.
subprocess.run([sys.executable, os.path.join(here, 'props_tunnel.py'), tmp], check=True, stdout=subprocess.DEVNULL); cols = json.load(open(f'{tmp}/Tunnel_Materials.json'))['materials']; import props_tunnel as U
lite({n: 0 for n in U.ALL}, [c['name'] for c in cols]); picture('TunnelPalette.bytes', cols)
# Level 3's river (props_rapids.py) with a picture of its own.
subprocess.run([sys.executable, os.path.join(here, 'props_rapids.py'), tmp], check=True, stdout=subprocess.DEVNULL); cols = json.load(open(f'{tmp}/Rapids_Materials.json'))['materials']; import props_rapids as K
lite({n: 0 for n in K.ALL}, [c['name'] for c in cols]); picture('RapidsPalette.bytes', cols)
# The Save Haven (props_house.py) with a picture of its own.
subprocess.run([sys.executable, os.path.join(here, 'props_house.py'), tmp], check=True, stdout=subprocess.DEVNULL); cols = json.load(open(f'{tmp}/House_Materials.json'))['materials']; import props_house as Y
lite({n: 0 for n in Y.ALL}, [c['name'] for c in cols]); picture('HousePalette.bytes', cols)
