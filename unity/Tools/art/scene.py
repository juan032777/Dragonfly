import sys; import os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *; from sculpt import *; from designA import palette, nyx_A; from flexA2 import flex_A2; from designBC import *; from designC2 import flex_C2; from designNyxC2 import nyx_C2
opt = sys.argv[1]; out = sys.argv[2]; res = int(sys.argv[3]) if len(sys.argv) > 3 else 900; spp = int(sys.argv[4]) if len(sys.argv) > 4 else 48
reset()
w = bpy.data.worlds.new('W'); bpy.context.scene.world = w; w.use_nodes = True
w.node_tree.nodes['Background'].inputs['Color'].default_value = hexcol('#2a4434'); w.node_tree.nodes['Background'].inputs['Strength'].default_value = 0.5
bpy.ops.mesh.primitive_plane_add(size=30); bpy.context.object.data.materials.append(mat('floor', '#1f3326', rough=0.7, coat=0.0))
bpy.ops.mesh.primitive_plane_add(size=30, location=(0, 6, 0), rotation=(math.radians(90), 0, 0)); bpy.context.object.data.materials.append(mat('back', '#2c4a38', rough=0.9, coat=0))
P = palette()
def group_scale(o, k):
    o.scale = (k, k, k); return o
if opt == 'A': flex_A2(P, (0.75, -0.55, 0), -22); nyx_A(P, (-0.55, 0.5, 1.25), -32, 1.0)
if opt == 'B': flex_B(P, (0.8, -0.6, 0), -22); nyx_B(P, (-0.6, 0.4, 1.15), -32)
if opt == 'C2': flex_C2(P, (0.8, -0.55, 0), -24); group_scale(nyx_C(P, (-0.75, 1.3, 1.45), -24), 1.1)
if opt == 'C3': flex_C2(P, (0.8, -0.55, 0), -24); nyx_C2(P, (-0.75, 1.45, 1.45), -28, 1.25)
if opt == 'C': flex_C(P, (0.8, -0.55, 0), -22); nyx_C(P, (-0.35, 0.6, 1.35), -32, ) if False else group_scale(nyx_C(P, (-0.75, 1.3, 1.45), -24), 1.1)
light('key', (4, -5, 5), 2200, '#fff2dc', 4)
light('rim', (-3, 5, 4), 2600, '#b58cff', 3)
light('rim2', (4, 4, 3), 1100, '#8affc0', 3)
light('fill', (-5, -5, 2), 700, '#9fd8ff', 6)
camera((0.9, -5.6, 1.9), (0.0, 0.1, 1.1), 42)
render(out, res, int(res * 0.845), spp, sys.argv[5] if len(sys.argv) > 5 else 'AgX')
