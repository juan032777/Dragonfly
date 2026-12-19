import sys; import os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *; from sculpt import *; from designA import palette; from designC2 import flex_C2
view = sys.argv[1]
reset()
w = bpy.data.worlds.new('W'); bpy.context.scene.world = w; w.use_nodes = True
w.node_tree.nodes['Background'].inputs['Color'].default_value = hexcol('#22382b'); w.node_tree.nodes['Background'].inputs['Strength'].default_value = 0.6
bpy.ops.mesh.primitive_plane_add(size=30); bpy.context.object.data.materials.append(mat('floor', '#1f3326', rough=0.7, coat=0.0))
P = palette(); flex_C2(P)
light('key', (3, -5, 4), 1600, '#fff2dc', 4); light('rim', (-3, 4, 3), 1800, '#b58cff', 3); light('rim2', (3, 4, 3), 900, '#8affc0', 3)
if view == 'front': camera((1.4, -4.6, 1.4), (0, 0, 1.12), 45)
elif view == 'head': camera((0.55, -1.7, 1.95), (0.02, 0, 1.84), 50)
else: camera((-2.2, 4.0, 1.6), (0, 0, 1.15), 45)
render('/home/claude/art/v_%s.png' % view, 600, 800, 48)
