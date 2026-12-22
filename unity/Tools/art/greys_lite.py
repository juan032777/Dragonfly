# Light copies of the five Grey soldiers for the game: the same rig and clips, about a third of the triangles, and ONE picture of flat
# colours instead of 11-13 materials (plus the glass), so eight at a time draw fast on a phone.
# Usage: python3 greys_lite.py <Art/Characters> <Resources/Realm>   writes GreyScoutLite.fbx ... and GreyPalette.bytes (16 x 1 colours, then 16 x 1 glows, RGBA).
import sys, os, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
if os.environ.get('D'): import rig_grey_d as G      # D=1 python3 greys_lite.py ... = the new look (Design D)
else: import rig_grey as G
from kit import reset
from rig_common import *
KINDS = ['Scout', 'Trooper', 'Shield', 'Sniper', 'Captain']; BASE = ['suit', 'suit2', 'dark', 'metal', 'skin', 'skindk', 'eye', 'glow', 'white', 'gold', 'red']
CELLS = BASE + ['trim' + k for k in KINDS]
def lite(kind, out, target=7600):
    reset(); G.MM.clear(); G.PARTS.clear()
    for a in list(bpy.data.actions): bpy.data.actions.remove(a)
    keep = G.build_grey(kind); arm, mesh = keep; before = tri_count([mesh])
    pal = bpy.data.materials.new('GreyPalette'); glass = bpy.data.materials.new('GreyGlass'); names = [m.name.replace('Grey_', '') for m in mesh.data.materials]
    uv = mesh.data.uv_layers.new(name='UVMap') if not mesh.data.uv_layers else mesh.data.uv_layers[0]; which = []
    # heavy parts lose triangles, small ones keep theirs: one decimate over the joined mesh, colours kept by the material border
    mod = mesh.modifiers.new('dec', 'DECIMATE'); mod.ratio = target / before; mod.delimit = {'MATERIAL'}; mod.use_collapse_triangulate = True
    while mesh.modifiers[0].name != 'dec': bpy.context.view_layer.objects.active = mesh; bpy.ops.object.modifier_move_up(modifier='dec')
    bpy.context.view_layer.objects.active = mesh; bpy.ops.object.modifier_apply(modifier='dec')
    uv = mesh.data.uv_layers[0]
    for p in mesh.data.polygons:
        n = names[p.material_index]
        if n.startswith(kind): n = 'trim' + kind
        which.append(1 if n == 'glass' else 0); i = CELLS.index(n) if n != 'glass' else 0
        for l in p.loop_indices: uv.data[l].uv = ((i + .5) / 16, .5)
    mesh.data.materials.clear(); mesh.data.materials.append(pal); mesh.data.materials.append(glass)
    for p, w in zip(mesh.data.polygons, which): p.material_index = w
    G.grey_actions(arm); export_fbx(os.path.join(out, 'Grey%sLite.fbx' % kind), arm, mesh); print('LITE', kind, before, '->', tri_count([mesh]))
if __name__ == '__main__':
    out, res = sys.argv[1:3]; rgb = lambda s: [int(s[i:i + 2], 16) for i in (1, 3, 5)]; rows = [], []
    for n in CELLS:
        c = rgb(G.KIND[n[4:]]['trim'] if n.startswith('trim') else G.COL[n]); g = {'glow': 1.0, 'white': .8}.get(n, 0); rows[0].extend(c + [255]); rows[1].extend([int(v * g) for v in c] + [255])
    open(os.path.join(res, 'GreyPalette.bytes'), 'wb').write(bytes(rows[0] + rows[1]))
    for k in KINDS: lite(k, out)
