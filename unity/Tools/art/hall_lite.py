# The game's copies of the crystal hall in the shaft (props_hall.py): one small picture of flat colours (HallPalette.bytes, 64 x 2: colours, then glows, RGBA).
# Usage: python3 hall_lite.py <Art/Environments/Realm> <Resources/Realm>
# The gate mushroom comes in two parts, simpler in the game than a blend shape: GateStem (origin on the wall, scale y to make it longer: 9.8 m at 1) and GateCap (origin where the stem ends, moves along +y).
import sys, os, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, props_hall as H, props_wave as W
from mathutils import Matrix
OPEN = 12.3 - 2.5; STEM = 12 * 18          # where the cap sits when open; the stem's vertices come first
def part(cap):
    b = H.make('GateShroom'); keep = lambda f: (min(f) >= STEM) == cap; b.f = [q for q in b.f if keep(q[0])]
    used = sorted({i for q in b.f for i in q[0]}); at = {i: k for k, i in enumerate(used)}; b.v = [b.v[i] - (W.uu(0, OPEN, 0) if cap else W.uu(0, 0, 0)) for i in used]; b.uv = [b.uv[i] for i in used]; b.f = [(tuple(at[i] for i in q[0]), q[1]) for q in b.f]; return b
if __name__ == '__main__':
    out, res = sys.argv[1:3]; names = list(H.COL); assert len(names) <= 64
    for n in ('HallIn', 'HallPiece', 'HallOut', 'HallCrystalA', 'HallCrystalB', 'HallCrystalC', 'GateStem', 'GateCap', 'RoofChunk'):
        bpy.ops.wm.read_factory_settings(use_empty=True); b = part(n == 'GateCap') if n.startswith('Gate') else H.make(n); o = b.obj(n); o = o or bpy.data.objects[0]; bpy.context.view_layer.objects.active = o; o.select_set(True)
        o.data.transform(Matrix.Rotation(math.pi, 4, 'Z'))          # the wave kit's x and z come out the other way round in Unity
        mats = [s.material.name.split('.')[0].replace('Hall_', '') for s in o.material_slots]; uv = o.data.uv_layers[0] if o.data.uv_layers else o.data.uv_layers.new(name='UVMap')
        for p in o.data.polygons:
            u = (names.index(mats[p.material_index]) + .5) / 64; p.use_smooth = False
            for l in p.loop_indices: uv.data[l].uv = (u, .5)
        for p in o.data.polygons: p.material_index = 0
        o.data.materials.clear(); o.data.materials.append(bpy.data.materials.new('Realm'))
        bpy.ops.export_scene.fbx(filepath=os.path.join(out, n + '.fbx'), use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
        print(n, sum(len(p.vertices) - 2 for p in o.data.polygons), [round(v, 2) for v in o.dimensions])
    rgb = lambda h: [int(h[i:i + 2], 16) for i in (1, 3, 5)]; pad = lambda q: q + [0, 0, 0, 255] * (64 - len(names)); C = [H.COL[n] for n in names]
    open(res + '/HallPalette.bytes', 'wb').write(bytes(pad([v for c, _ in C for v in rgb(c) + [255]]) + pad([v for c, g in C for v in [int(x * min(1, g)) for x in rgb(c)] + [255]]))); print(len(names), 'colours')
