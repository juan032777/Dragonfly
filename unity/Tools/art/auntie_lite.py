# Auntie Sea Moss for the game: takes the place of the old Granny (FolkGrannyLite.fbx), same bones and clip names, so no code has to change but her height.
# Usage (AFTER night_lite.py, if that one ran): python3 auntie_lite.py <Art/Characters> <Resources/Realm>
# Her 22 colours go into the free cells 42 to 63 of NightPalette.bytes; nobody else's colours move.
import sys, os, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
from kit import reset
import rig_common as K, rig_folk, rig_auntie as A
FINE, TARGET, FIRST, GLASS = .42, 15000, 42, None
NAMES = ['skin', 'skinsh', 'lipc', 'white', 'ink', 'iris', 'hair', 'tip', 'coat', 'sash', 'shirt', 'trous', 'gold', 'wood', 'scale', 'shell', 'moss', 'bag', 'r_fire', 'r_earth', 'r_water', 'r_space']
SAME = {'lining': 'sash', 'lipd': 'lipc', 'brow': 'white', 'iris2': 'gold', 'iris3': 'shirt', 'moss2': 'r_space', 'r_wind': 'white', 'jar': 'white'}; LIGHT = {'iris': .35, 'white': .10}
if __name__ == '__main__':
    out, res = sys.argv[1:3]; reset(); [bpy.data.actions.remove(a) for a in list(bpy.data.actions)]; arm, me = A.rig(FINE); before = K.tri_count([me]); names = [m.name.split('.')[0] for m in me.data.materials]; names = [{v: k for k, v in A.J.GN.items()}.get(n, n) if n not in NAMES and n not in SAME else n for n in names]
    if before > TARGET:
        mod = me.modifiers.new('dec', 'DECIMATE'); mod.ratio = TARGET / before; mod.use_collapse_triangulate = True; bpy.context.view_layer.objects.active = me
        while me.modifiers[0].name != 'dec': bpy.ops.object.modifier_move_up(modifier='dec')
        bpy.ops.object.modifier_apply(modifier='dec')
    uv = me.data.uv_layers[0] if me.data.uv_layers else me.data.uv_layers.new(name='UVMap'); gl = []
    for p in me.data.polygons:
        n = names[p.material_index]; gl.append(1 if n == 'jar' else 0); c = FIRST + NAMES.index(SAME.get(n, n))
        for l in p.loop_indices: uv.data[l].uv = ((c + .5) / 64, .5)
    me.data.materials.clear(); [me.data.materials.append(bpy.data.materials.new(n)) for n in ('NightPalette', 'NightGlass')]
    for p, g in zip(me.data.polygons, gl): p.material_index = g; p.use_smooth = True
    me.data.set_sharp_from_angle(angle=math.radians(62)); rig_folk.folk_actions(arm); K.export_fbx(os.path.join(out, 'FolkGrannyLite.fbx'), arm, me); print('AUNTIE', before, '->', K.tri_count([me]), [round(v, 2) for v in me.dimensions])
    f = os.path.join(res, 'NightPalette.bytes'); b = bytearray(open(f, 'rb').read()); assert len(b) == 512
    for i, n in enumerate(NAMES):
        c = [int(A.C[n][0][k:k + 2], 16) for k in (1, 3, 5)]; o = (FIRST + i) * 4; b[o:o + 4] = bytes(c + [255]); b[256 + o:260 + o] = bytes([int(v * LIGHT.get(n, 0)) for v in c] + [255])
    open(f, 'wb').write(bytes(b))
