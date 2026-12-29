# The game's copy of the Hornet (props_hornet.py): fewer triangles, one small picture of flat colours (HornetPalette.bytes, 64 x 2: colours, then glows, RGBA; shader RealmSuit) and its icon.
# Usage: python3 hornet_lite.py <Art/Environments/Realm> <Resources/Realm>      writes Hornet.fbx, HornetWingL.fbx, HornetWingR.fbx, HornetPalette.bytes, GunIcons3.png
# The first five colours are the glowing stripes on the tail, body to tip: the game darkens them one by one as the load runs out.
# Hinges of the wings in Unity: (-+0.034, 0.205, -0.030), L is Blender's -x and so Unity's +x.
import sys, os, json, subprocess, tempfile, math
here = os.path.dirname(os.path.abspath(__file__)); out, res = sys.argv[1:3]; tmp = tempfile.mkdtemp(); subprocess.run([sys.executable, os.path.join(here, 'props_hornet.py'), tmp], check=True, stdout=subprocess.DEVNULL)
import bpy, numpy as np, cv2
from mathutils import Vector
tab = {m['name'].replace('Env_', ''): m for m in json.load(open(tmp + '/EnvMaterials.json'))['materials']}; names = ['hstripe%d' % i for i in range(1, 6)] + sorted(n for n in tab if not n.startswith('hstripe')); assert len(names) <= 64
def load(n):
    bpy.ops.import_scene.fbx(filepath=f'{tmp}/{n}.fbx', use_anim=False); o = [x for x in bpy.context.selected_objects if x.type == 'MESH'][0]; bpy.context.view_layer.objects.active = o; bpy.ops.object.transform_apply(location=True, rotation=True, scale=True); return o
for n, want in (('Hornet', 3000), ('HornetWingL', 120), ('HornetWingR', 120)):
    bpy.ops.wm.read_factory_settings(use_empty=True); o = load(n); tris = sum(len(p.vertices) - 2 for p in o.data.polygons)
    if tris > want: m = o.modifiers.new('d', 'DECIMATE'); m.ratio = want / tris; bpy.ops.object.modifier_apply(modifier='d')
    mats = [s.material.name.split('.')[0].replace('Env_', '') for s in o.material_slots]; uv = o.data.uv_layers[0] if o.data.uv_layers else o.data.uv_layers.new(name='UVMap')
    for p in o.data.polygons:
        for l in p.loop_indices: uv.data[l].uv = ((names.index(mats[p.material_index]) + .5) / 64, .5)
    for p in o.data.polygons: p.material_index = 0
    o.data.materials.clear(); o.data.materials.append(bpy.data.materials.new('Realm')); o.name = n
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.ops.export_scene.fbx(filepath=os.path.join(out, n + '.fbx'), use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
    print(n, tris, '->', sum(len(p.vertices) - 2 for p in o.data.polygons), [round(v, 3) for v in o.dimensions], [round(min(v.co[k] for v in o.data.vertices), 3) for k in range(3)])
pad = lambda q: q + [0, 0, 0, 255] * (64 - len(names)); b8 = lambda v: max(0, min(255, int(round(v * 255))))
open(res + '/HornetPalette.bytes', 'wb').write(bytes(pad([v for n in names for v in [b8(c) for c in tab[n]['color']] + [255]]) + pad([v for n in names for v in [b8(c * min(1, tab[n]['emissionStrength'] * .55)) for c in tab[n]['emission']] + [255]]))); print(len(names), 'colours', names)
# the icon, like the other found guns: from the side, a light rim round it
bpy.ops.wm.read_factory_settings(use_empty=True); S = bpy.context.scene; pts = []
for n, at in (('Hornet', (0, 0, 0)), ('HornetWingL', (-.034, .030, .205)), ('HornetWingR', (.034, .030, .205))):
    o = load(n); o.location = at; bpy.context.view_layer.update(); pts += [o.matrix_world @ v.co for v in o.data.vertices]
    for s in o.material_slots:
        e = tab[s.material.name.split('.')[0].replace('Env_', '')]; m = s.material; m.use_nodes = True; q = m.node_tree.nodes['Principled BSDF']; lin = lambda c: [v ** 2.2 for v in c] + [1]; q.inputs['Base Color'].default_value = lin(e['color']); q.inputs['Metallic'].default_value = min(.3, e['metallic']); q.inputs['Emission Color'].default_value = lin(e['emission']); q.inputs['Emission Strength'].default_value = min(.8, e['emissionStrength']); q.inputs['Alpha'].default_value = 1
v = Vector((-1, -.25, .25)).normalized(); q = v.to_track_quat('Z', 'Y') @ __import__('mathutils').Quaternion((0, 0, 1), math.radians(14)); m = q.to_matrix(); r, u = m @ Vector((1, 0, 0)), m @ Vector((0, 1, 0)); xs = [p.dot(r) for p in pts]; ys = [p.dot(u) for p in pts]; c = r * (max(xs) + min(xs)) / 2 + u * (max(ys) + min(ys)) / 2
cam = bpy.data.cameras.new('c'); cam.type = 'ORTHO'; cam.ortho_scale = max(max(xs) - min(xs), max(ys) - min(ys)) * 1.06; o = bpy.data.objects.new('c', cam); S.collection.objects.link(o); o.location = c + v * 5; o.rotation_mode = 'QUATERNION'; o.rotation_quaternion = q; S.camera = o
for e, d in ((3.2, (.5, .6, 1)), (1.4, (-1, .2, .3))): l = bpy.data.lights.new('s', 'SUN'); l.energy = e; lo = bpy.data.objects.new('s', l); S.collection.objects.link(lo); lo.rotation_euler = (m @ Vector(d)).to_track_quat('Z', 'Y').to_euler()
w = bpy.data.worlds.new('w'); S.world = w; w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value = (.8, .9, 1, 1); w.node_tree.nodes['Background'].inputs[1].default_value = .7
S.render.engine = 'CYCLES'; S.cycles.samples = 24; S.render.film_transparent = True; S.render.resolution_x = S.render.resolution_y = 112; S.view_settings.view_transform = 'Standard'; S.render.filepath = tmp + '/i.png'; bpy.ops.render.render(write_still=True)
im = cv2.imread(tmp + '/i.png', cv2.IMREAD_UNCHANGED); o = np.zeros((128, 128, 4), np.uint8); o[8:120, 8:120] = im; a = o[..., 3]; rim = cv2.dilate(a, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (7, 7))); k = a[..., None] / 255.; o[..., :3] = (o[..., :3] * k + 255 * (1 - k)).astype(np.uint8); o[..., 3] = np.maximum(a, (rim * .9).astype(np.uint8)); cv2.imwrite(res + '/GunIcons3.png', o)
