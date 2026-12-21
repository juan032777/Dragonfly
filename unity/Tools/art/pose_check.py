# Render a contact sheet of action poses from a rig .blend
import sys, bpy, math
from mathutils import Vector
blend, out, picks = sys.argv[-3], sys.argv[-2], sys.argv[-1].split(',')
bpy.ops.wm.open_mainfile(filepath=blend)
sc = bpy.context.scene
arm = [o for o in sc.objects if o.type == 'ARMATURE'][0]
mesh = [o for o in sc.objects if o.type == 'MESH'][0]
for o in list(sc.objects):
    if o.type in ('CAMERA', 'LIGHT'): bpy.data.objects.remove(o)
for tr in list(arm.animation_data.nla_tracks): tr.mute = True
bb = [mesh.matrix_world @ Vector(c) for c in mesh.bound_box]
ctr = sum(bb, Vector()) / 8; size = max((b - ctr).length for b in bb)
cam = bpy.data.objects.new('cam', bpy.data.cameras.new('cam')); sc.collection.objects.link(cam); sc.camera = cam
d = Vector((1.0, -1.6, 0.45)).normalized() * size * 3.4
cam.location = ctr + d; cam.rotation_euler = (-d).to_track_quat('-Z', 'Y').to_euler(); cam.data.lens = 50
for i, (rot, e) in enumerate((((50, 0, 30), 3.5), ((60, 0, -140), 1.6))):
    L = bpy.data.objects.new('L%d' % i, bpy.data.lights.new('L%d' % i, 'SUN')); L.data.energy = e
    L.rotation_euler = [math.radians(a) for a in rot]; sc.collection.objects.link(L)
sc.world = sc.world or bpy.data.worlds.new('w'); sc.world.use_nodes = True
sc.world.node_tree.nodes['Background'].inputs[0].default_value = (.55, .62, .7, 1); sc.world.node_tree.nodes['Background'].inputs[1].default_value = .6
sc.render.engine = 'BLENDER_EEVEE' if 'BLENDER_EEVEE' in [e.identifier for e in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else 'BLENDER_EEVEE_NEXT'
sc.render.resolution_x = sc.render.resolution_y = 420; sc.view_settings.view_transform = 'Standard'
for p in picks:
    name, f = p.split(':')
    arm.animation_data.action = bpy.data.actions[name]; sc.frame_set(int(f))
    sc.render.filepath = '%s_%s_%s.png' % (out, name, f); bpy.ops.render.render(write_still=True)
