# The skin "Little Echo": Nyx in a bat costume with big ears and white eyebrows, level 2's prize for all three goals (P said yes, Dec 27, 10:31 pm). Made by the building chat.
# Usage: python3 skin_littleecho.py <Resources/Looks> [picture.png]    writes NyxLittleEcho.fbx and LittleEcho_Look.json (same way as skin_glowshroom.py; Flex has no half)
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, rig_echo as E, skin_glowshroom as G
from mathutils import Vector as V, Matrix
from rig_common import *
T = math.tau
NYX = {'violet': ('#6f55b5', .02, 1, 0), 'dviolet': ('#4b3585', .02, 1, 0), 'lilac': ('#bba6ec', .05, 1, 0), 'gold': ('#efe6d8', .02, 1, 0), 'glow': ('#ff8fdc', 1.1, 1, 0), 'dark': ('#1d1236', 0, 1, 0), 'saddle': ('#4a2f7c', 0, 1, 0), 'saddle2': ('#8a70cf', 0, 1, 0), 'beetle': ('#e58fc4', .3, 1, 0), 'vein': ('#7d62c0', .1, 1, 0), 'tongue': ('#d96b93', 0, 1, 0),
       'wing0': ('#a78be0', .16, .8, 0), 'wing1': ('#8760b4', .14, .8, 0), 'wing2': ('#69509f', .12, .8, 0), 'wing3': ('#58408f', .12, .8, 0), 'wing4': ('#69509f', .12, .8, 0), 'wing5': ('#8a70cf', .15, .8, 0)}
COL = {'fur': '#6f55b5', 'furd': '#4b3585', 'pink': '#e58fc4', 'pink2': '#c56aa8', 'white': '#f6f2ff', 'white2': '#d6cbf2', 'claw': '#efe6d8', 'gem': '#ff8fdc'}; GL = {'gem': .8, 'white': .10}
def use(): E.PRE = 'LittleEcho_'; E.S = 1.0; E.MM.clear(); E.PARTS.clear(); E.COL.clear(); E.COL.update(COL); E.GLOW.clear(); E.GLOW.update(GL)
def parts():
    for s in (1, -1):
        a = V((.50, s * .135, .33)); d = V((-.10, s * .30, 1)).normalized(); P = lambda t, f=0: a + d * (.62 * t) + V((f - .10 * t * t, 0, 0)); prof = [(0, .070), (.16, .115), (.36, .135), (.58, .112), (.80, .066), (1, .006)]          # the big ears, cupped, pink inside
        E.loft([(P(t), w, .020) for t, w in prof], ('fur', 'furd', 'fur', 'fur', 'furd'), 'head', n=10, up=(1, 0, 0)); E.loft([(P(.05 + t * .85, .017), w * .70, .010) for t, w in prof], ('pink', 'pink2', 'pink', 'pink', 'pink2'), 'head', n=8, up=(1, 0, 0))
        for i in range(4): E.tuft(a + V((.03, s * (-.05 + .035 * i), .0)), (.35, s * (-.3 + .25 * i), 1), .13, .026, 'white' if i % 2 else 'white2', 'head')
        for i in range(4): E.tuft(V((.735 - .012 * i, s * (.075 + .028 * i), .335 + .006 * i)), (.42, s * 1.0, .42 - .06 * i), .25 - .025 * i, .028, 'white' if i % 2 == 0 else 'white2', 'head', droop=.55)          # Old Echo's eyebrows
    c = V((.45, -.262, .56)); E.loft([(c + V((0, math.cos(q / 8 * T) * .030, math.sin(q / 8 * T) * .030)), .007, .007) for q in range(9)], 'claw', 'head', n=5, up=(1, 0, 0)); E.loft([(c + V((0, 0, -.03)), .008, .008), (c + V((0, 0, -.06)), .026, .026), (c + V((0, 0, -.125)), .003, .003)], 'gem', 'head', n=6)
    for k, (x, r, L) in enumerate(((.415, .205, .15), (.365, .245, .17), (.31, .265, .16))):          # her white shawl
        n = 18
        for i in range(n): a = (i + .5 * (k % 2)) / n * T; q = V((0, math.sin(a), math.cos(a))); E.tuft(V((x, 0, .075)) + q * r * .66, q * .8 + V((-.75, 0, 0)), L, .040, 'white' if (i + k) % 3 else 'white2', 'thorax', up=(1, 0, 0))
def make(pic=None):
    bpy.ops.wm.read_factory_settings(use_empty=True); arm, mesh, acts = G.load('Nyx'); arm.animation_data_clear(); [bpy.data.actions.remove(a) for a in acts]
    if not pic: bpy.data.objects.remove(mesh)
    for pb in arm.pose.bones: pb.matrix_basis = Matrix()
    bpy.context.view_layer.update(); use(); parts(); inv = arm.matrix_world.inverted()
    for o, b in E.PARTS: skin(o, arm, rigid=b)
    m = join([o for o, _ in E.PARTS], 'NyxLittleEcho'); [setattr(p, 'use_smooth', False) for p in m.data.polygons]; bind(m, arm); m.matrix_parent_inverse = inv; return arm, mesh, m
if __name__ == '__main__':
    out = sys.argv[1]; arm, _, m = make(); print('Nyx', tri_count([m]), len(m.data.materials)); export_fbx(os.path.join(out, 'NyxLittleEcho.fbx'), arm, m)
    J = {'Nyx': [{'material': 'Nyx_' + n, 'color': q[0], 'glow': q[1], 'alpha': q[2], 'metal': q[3], 'pulse': False} for n, q in NYX.items()], 'Flex': [], 'parts': [{'material': 'LittleEcho_' + n, 'color': c, 'glow': GL.get(n, 0), 'pulse': False} for n, c in COL.items()]}; json.dump(J, open(os.path.join(out, 'LittleEcho_Look.json'), 'w'), indent=1)
    if len(sys.argv) > 2:
        arm, mesh, m = make(True); G.NYX = NYX; G.colour(mesh, 'Nyx'); s = bpy.context.scene; s.render.engine = 'CYCLES'; s.cycles.samples = 12; s.render.resolution_x = 900; s.render.resolution_y = 560; s.world = bpy.data.worlds.new('w'); s.world.use_nodes = True; s.world.node_tree.nodes['Background'].inputs[0].default_value = (.35, .45, .6, 1)
        L = bpy.data.objects.new('l', bpy.data.lights.new('l', 'SUN')); L.data.energy = 3; L.rotation_euler = (.7, .3, 1.2); s.collection.objects.link(L); C = bpy.data.objects.new('c', bpy.data.cameras.new('c')); s.collection.objects.link(C); C.location = (3.0, -1.9, 1.15); C.data.lens = 60; C.rotation_euler = (V((.25, 0, .2)) - C.location).to_track_quat('-Z', 'Y').to_euler(); s.camera = C; s.render.filepath = sys.argv[2]; bpy.ops.render.render(write_still=True)
