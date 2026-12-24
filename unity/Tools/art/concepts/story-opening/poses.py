import sys; sys.path.insert(0,'/home/claude/dragonfly/unity/Tools/art'); import bpy,math; from mathutils import Matrix; from kit import reset
from rig_common import action
import rig_flex_e as FE, rig_flex_d as FD, rig_nyx_d as ND, rig_folk as FK
W=lambda x,y=0,z=0:('w',x,y,z)
FP={'lie':dict(upper_p=W(4,-34),upper_n=W(4,34),fore_p=W(-14),fore_n=W(-14),head=W(-14),thigh_p=W(-3,-7),thigh_n=W(-3,7),shin_p=W(4),shin_n=W(4)),
 'bed':dict(upper_p=W(-16,-10,30),upper_n=W(-16,10,-30),fore_p=W(-62,0,30),fore_n=W(-62,0,-30),head=W(10,12),thigh_p=W(-5,-4),thigh_n=W(-3,4),shin_p=W(8),shin_n=W(4)),
 'slump':dict(thigh_p=W(-84,-12),thigh_n=W(-84,12),shin_p=W(72),shin_n=W(72),spine=W(20,0,5),chest=W(8,0,6),head=W(10,14,26),upper_p=W(-58,0,-10),upper_n=W(-58,0,10),fore_p=W(-52,0,-24),fore_n=W(-52,0,24)),
 'board':dict(thigh_p=W(-92,-10),shin_p=W(86),thigh_n=W(14,6),shin_n=W(16),spine=W(-10,0,-26),chest=W(-6,0,-20),head=W(-6,0,-34),upper_p=W(-120,-10),fore_p=W(-30),upper_n=W(20,42),fore_n=W(-60)),
 'run':None}
def save(n,mesh,rot=0):
    bpy.context.view_layer.update(); me=bpy.data.meshes.new_from_object(mesh.evaluated_get(bpy.context.evaluated_depsgraph_get())); me.transform(Matrix.Rotation(math.radians(rot),4,'Z')); o=bpy.data.objects.new(n,me); print(n,[(round(min(v.co[i] for v in me.vertices),2),round(max(v.co[i] for v in me.vertices),2)) for i in range(3)]); bpy.data.libraries.write(f'/tmp/gr/shp/{n}.blend',{o}); bpy.data.objects.remove(o)
def use(arm,name,f):
    [setattr(t,'mute',True) for t in arm.animation_data.nla_tracks]; ac=bpy.data.actions[name]; arm.animation_data.action=ac
    try: arm.animation_data.action_slot=ac.slots[0]
    except Exception: pass
    bpy.context.scene.frame_set(f)
def clear(): reset(); [bpy.data.objects.remove(o) for o in list(bpy.data.objects)]; [bpy.data.actions.remove(a) for a in list(bpy.data.actions)]
clear(); FD.LIT=0; arm,m=FD.build(); FE.flex_e_actions(arm)
for k,p in FP.items():
    if p: action(arm,'z'+k,2,{0:p,2:p}); use(arm,'z'+k,0)
    else: use(arm,'Run',4)
    save('x_'+k,m)
clear(); arm,m=ND.build(); ND.nyx_d_actions(arm)
for n,c,f in(('hover','Hover',4),('happy','Happy',10),('fly','Fly',2),('sad','Sad',10),('glide','Glide',0)): use(arm,c,f); save('y_'+n,m,-90)
for k in FK.KIND:
    clear(); arm,m=FK.build_folk(k); FK.folk_actions(arm); use(arm,'Idle',10); save('k_'+k,m); use(arm,'Talk',20); save('kt_'+k,m)
