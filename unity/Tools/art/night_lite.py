# Light copies of the night characters for the game: the siren, the mystic fox and the four forest folk. Same rigs and clips, far fewer triangles,
# and ONE picture of flat colours for all of them (like greys_lite.py). Second material = the see-through parts (veils, glass).
# Granny is Auntie Sea Moss now and has her own script: run auntie_lite.py AFTER this one (it writes FolkGrannyLite.fbx and colour cells 42 to 63 again).
# Usage: python3 night_lite.py <Art/Characters> <Resources/Realm> [names]   writes FolkElderLite.fbx ... and NightPalette.bytes (64 x 2: colours, then glows, RGBA)
import sys, os, json, re
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
from kit import reset
from rig_common import *
from export_table import material_table
import rig_fox, rig_folk, rig_siren
WHO = {'MysticFoxLite': (rig_fox.build, rig_fox.fox_actions, 9000), 'SirenLite': (rig_siren.build, rig_siren.siren_actions, 15000)}
for k in rig_folk.KIND: WHO['Folk%sLite' % k] = (lambda k=k: rig_folk.build_folk(k), rig_folk.folk_actions, 8600)
CELLS = []          # filled in the same order every time, so the picture always fits every model
SMOOTH = {}          # name: degrees from which on an edge stays sharp (pod_lite.py)
def cell(m, table):
    if m not in [c[0] for c in CELLS]: CELLS.append((m, table[m]['color'], table[m]['emission'], table[m]['emissionStrength']))
    return [c[0] for c in CELLS].index(m)
def lite(name, out, write):
    build, acts, target = WHO[name]; reset()
    for a in list(bpy.data.actions): bpy.data.actions.remove(a)
    arm, mesh = build(); table = {t['name']: t for t in material_table(mesh)}; names = [m.name for m in mesh.data.materials]; idx = [cell(n, table) for n in names]
    if not write: return
    before = tri_count([mesh]); clear = {i for i, n in enumerate(names) if table[n]['alpha'] < .6 and 'wisp' not in n}
    mod = mesh.modifiers.new('dec', 'DECIMATE'); mod.ratio = target / before; mod.delimit = {'MATERIAL'}; mod.use_collapse_triangulate = True; bpy.context.view_layer.objects.active = mesh
    while mesh.modifiers[0].name != 'dec': bpy.ops.object.modifier_move_up(modifier='dec')
    bpy.ops.object.modifier_apply(modifier='dec'); uv = mesh.data.uv_layers[0] if mesh.data.uv_layers else mesh.data.uv_layers.new(name='UVMap'); which = []
    for p in mesh.data.polygons:
        which.append(1 if p.material_index in clear else 0); u = (idx[p.material_index] + .5) / 64
        for l in p.loop_indices: uv.data[l].uv = (u, .5)
    mesh.data.materials.clear(); mesh.data.materials.append(bpy.data.materials.new('NightPalette')); mesh.data.materials.append(bpy.data.materials.new('NightGlass'))
    for p, w in zip(mesh.data.polygons, which): p.material_index = w
    if name in SMOOTH: import math; [setattr(p, 'use_smooth', True) for p in mesh.data.polygons]; mesh.data.set_sharp_from_angle(angle=math.radians(SMOOTH[name]))          # rounded light for the cartoon look
    acts(arm); export_fbx(os.path.join(out, name + '.fbx'), arm, mesh); print('LITE', name, before, '->', tri_count([mesh]), 'size', [round(v, 2) for v in mesh.dimensions])
if __name__ == '__main__':
    out, res = sys.argv[1:3]; want = sys.argv[3].split(',') if len(sys.argv) > 3 else list(WHO)
    for n in WHO: lite(n, out, n in want)
    assert len(CELLS) <= 64; rows = [], []
    for i in range(64):
        c, e, s = (CELLS[i][1:] if i < len(CELLS) else ([0, 0, 0], [0, 0, 0], 0)); rows[0].extend([int(v * 255) for v in c] + [255]); rows[1].extend([min(255, int(v * 255 * min(1, s * .75))) for v in e] + [255])
    open(os.path.join(res, 'NightPalette.bytes'), 'wb').write(bytes(rows[0] + rows[1])); print(len(CELLS), 'colours')
