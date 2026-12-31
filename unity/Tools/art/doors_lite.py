# Light copies of the carved doors for the game: fewer triangles, one small picture of flat colours (DoorsPalette.bytes, 64 x 2: colours, then glows, RGBA).
# Usage: python3 doors_lite.py <Art/Environments/Realm> <Resources/Realm> [beach]    (runs props_doors.py first; needs a temp folder). 'beach': level 2's doors, DoorsBeachPalette.bytes
# The game lights the squares of 'line' and 'gem' (their numbers are printed) when the doors are ready.
import sys, os, json, subprocess, tempfile
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
here = os.path.dirname(os.path.abspath(__file__)); out, res = sys.argv[1:3]; which = sys.argv[3:4]; tmp = tempfile.mkdtemp(); subprocess.run([sys.executable, os.path.join(here, 'props_doors.py'), tmp] + which, check=True, stdout=subprocess.DEVNULL)
import bpy
T = json.load(open(tmp + '/Doors_Materials.json')); names = list(T['colours']); KEEP = {'DoorMossyL': 5200, 'DoorMossyR': 4300, 'DoorMossyFrame': 4600, 'DoorMossyVines': 2000}
if which: KEEP = {'DoorBeachL': 4600, 'DoorBeachR': 4600, 'DoorBeachFrame': 5600, 'DoorBeachWeed': 2400}
rgb = lambda h: [int(h[i:i + 2], 16) for i in (1, 3, 5)]
for name, want in KEEP.items():
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=f'{tmp}/{name}.fbx'); o = [q for q in bpy.data.objects if q.type == 'MESH'][0]; bpy.context.view_layer.objects.active = o; o.select_set(True)
    if name == 'DoorBeachFrame': import props_wave as W_; print('turned outward', W_.outward(o))          # the driftwood was inside out: the ink line showed it (Dec 31)
    tris = sum(len(p.vertices) - 2 for p in o.data.polygons)
    if tris > want: m = o.modifiers.new('d', 'DECIMATE'); m.ratio = want / tris; m.delimit = {'MATERIAL'}; m.use_collapse_triangulate = True; bpy.ops.object.modifier_apply(modifier='d')
    mats = [s.material.name.split('.')[0] for s in o.material_slots]; uv = o.data.uv_layers[0] if o.data.uv_layers else o.data.uv_layers.new(name='UVMap')
    for p in o.data.polygons:
        u = (names.index(mats[p.material_index]) + .5) / 64
        for l in p.loop_indices: uv.data[l].uv = (u, .5)
    for p in o.data.polygons: p.material_index = 0
    o.data.materials.clear(); o.data.materials.append(bpy.data.materials.new('Realm')); bpy.ops.object.select_all(action='DESELECT'); o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=os.path.join(out, name + '.fbx'), use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
    print(name, tris, '->', sum(len(p.vertices) - 2 for p in o.data.polygons), [round(v, 2) for v in o.dimensions])
top = [v for n in names for v in rgb(T['colours'][n]) + [255]]; top += [0, 0, 0, 255] * (64 - len(names)); open(res + ('/DoorsBeachPalette.bytes' if which else '/DoorsPalette.bytes'), 'wb').write(bytes(top + [0, 0, 0, 255] * 64)); print({n: i for i, n in enumerate(names)})
