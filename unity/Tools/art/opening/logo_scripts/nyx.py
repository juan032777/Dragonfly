import sys; sys.path.insert(0,'/home/claude/dragonfly/unity/Tools/art')
import bpy,math; from mathutils import Matrix,Vector; from kit import reset
import rig_nyx_d as R; reset(); arm,mesh=R.build(); S=bpy.context.scene; R.nyx_d_actions(arm); ac=[a for a in bpy.data.actions if a.name=='Fly'][0]; print('FR',ac.frame_range[:],[a.name for a in bpy.data.actions])
for t in arm.animation_data.nla_tracks: t.mute=True
arm.animation_data.action=ac
try: arm.animation_data.action_slot=ac.slots[0]
except Exception: pass
def lin(c): c=c.lstrip('#'); return [((int(c[i:i+2],16)/255+.055)/1.055)**2.4 for i in(0,2,4)]
def light(p,e,c,s): l=bpy.data.lights.new('a','AREA'); l.energy=e; l.color=lin(c); l.size=s; o=bpy.data.objects.new('a',l); S.collection.objects.link(o); o.location=p; o.rotation_euler=(-Vector(p)).to_track_quat('-Z','Y').to_euler()
light((3,-5,5),700,'#fff1d8',3); light((-5,-3,2),420,'#a8c8ff',3); light((0,4,4),600,'#d9b0ff',3); w=bpy.data.worlds.new('w'); S.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.35,.42,.6,1); w.node_tree.nodes['Background'].inputs[1].default_value=.7
r=bpy.data.objects.new('r',None); S.collection.objects.link(r); arm.parent=r; bpy.context.view_layer.update(); S.frame_set(1)
dg=bpy.context.evaluated_depsgraph_get(); me=mesh.evaluated_get(dg).to_mesh(); v=[mesh.matrix_world@p.co for p in me.vertices]; bb=[(min(q[i] for q in v),max(q[i] for q in v)) for i in range(3)]; print('BB',bb); cc=Vector([sum(b)/2 for b in bb]); arm.location-=cc
import os; yaw=float(os.environ.get('YAW','60')); r.rotation_euler=(0,0,math.radians(yaw)); R_=max(b[1]-b[0] for b in bb)
c=bpy.data.cameras.new('c'); o=bpy.data.objects.new('c',c); S.collection.objects.link(o); S.camera=o; o.location=(0,-14,3.2); o.rotation_euler=(-o.location).to_track_quat('-Z','Y').to_euler(); c.type='ORTHO'; c.ortho_scale=R_*1.15
S.render.engine='CYCLES'; S.cycles.samples=32; S.cycles.use_denoising=True; S.render.resolution_x=S.render.resolution_y=440; S.render.film_transparent=True; S.view_settings.view_transform='Standard'; S.render.image_settings.file_format='PNG'
a,b=ac.frame_range; n=int(sys.argv[1])
for i in range(n): S.frame_set(round(a+(b-a)*i/n)); S.render.filepath=f'/tmp/gr/logo/N{i}.png'; bpy.ops.render.render(write_still=True)
