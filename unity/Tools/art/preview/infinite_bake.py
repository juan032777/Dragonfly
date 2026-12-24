import sys,math; sys.path.insert(0,'/home/claude/dragonfly/unity/Tools/art'); import bpy,json,numpy as np; from mathutils import Vector,Matrix; from kit import reset; import rig_nyx_infinite as I
from rig_common import action,join
S=bpy.context.scene
def clear(): reset(); [bpy.data.objects.remove(o) for o in list(bpy.data.objects)]; [bpy.data.actions.remove(a) for a in list(bpy.data.actions)]
def use(arm,n):
    [setattr(x,'mute',True) for x in arm.animation_data.nla_tracks]; ac=bpy.data.actions[n]; arm.animation_data.action=ac
    try: arm.animation_data.action_slot=ac.slots[0]
    except Exception: pass
def bake(out,arm,mesh,n,pre,extra=None):
    V=[];N=[];X=[]; d={}
    rest=np.empty(len(mesh.data.vertices)*3,np.float32); mesh.data.vertices.foreach_get('co',rest); d['rest']=rest.reshape(-1,3)
    for f in range(n):
        bpy.context.scene.frame_set(f); e=mesh.evaluated_get(bpy.context.evaluated_depsgraph_get()); m=e.to_mesh(); q=np.empty(len(m.vertices)*3,np.float32); m.vertices.foreach_get('co',q); V.append(q.reshape(-1,3)); q=np.empty(len(m.corner_normals)*3,np.float32); m.corner_normals.foreach_get('vector',q); N.append(q.reshape(-1,3).astype(np.float16))
        if extra: X.append(np.array(extra(),np.float32))
        if f==0: m.calc_loop_triangles(); T=len(m.loop_triangles); tv=np.empty(T*3,np.int32); m.loop_triangles.foreach_get('vertices',tv); tl=np.empty(T*3,np.int32); m.loop_triangles.foreach_get('loops',tl); mi=np.empty(T,np.int32); m.loop_triangles.foreach_get('material_index',mi)
        e.to_mesh_clear()
    d.update(V=np.array(V),N=np.array(N),tv=tv,tl=tl,mi=mi,names=np.array([x.name.split('.')[0].replace(pre,'') for x in mesh.data.materials])); 
    if extra: d['X']=np.array(X)
    np.savez(out,**d); print('BAKED',out,len(V),T)
n=round(I.END*24)+1
clear(); arm,mesh,crown=I.build(False); mesh=join([mesh,crown],'NyxInfinite'); I.infinite_actions(arm); use(arm,'Infinite'); pb=arm.pose.bones['thorax']; bake('/tmp/gr/rs/inf.npz',arm,mesh,n,'Nyx_',lambda: pb.matrix@pb.bone.matrix_local.inverted())
import rig_flex_d as FD, rig_flex_e as FE
clear(); FD.LIT=0; import rig_grey as G_; G_.M=FD.M; arm,m=FD.build(); FE.flex_e_actions(arm); W=lambda x,y=0,z=0:('w',x,y,z); L=dict(thigh_p=W(-60,-22),thigh_n=W(-60,22),shin_p=W(70),shin_n=W(70),foot_p=W(-10),foot_n=W(-10),root=('loc',0,0,0))
ride=dict(L,spine=W(-8),head=W(6),upper_n=W(-35),fore_n=W(-35),upper_p=W(-35),fore_p=W(-35)); shield=dict(L,spine=W(6),chest=W(4),head=W(-4,0,10),upper_p=W(-88,0,-30),fore_p=W(-64,0,-20),upper_n=W(-26),fore_n=W(-40)); call=dict(L,spine=W(30),chest=W(8),head=W(-30),upper_p=W(-74,0,6),fore_p=W(-14),upper_n=W(-66,0,-6),fore_n=W(-20)); cling=dict(L,spine=W(44),chest=W(10),head=W(-34),upper_p=W(-96,0,6),fore_p=W(-10),upper_n=W(-96,0,-6),fore_n=W(-10)); cheer=dict(L,spine=W(-16),chest=W(-6),head=W(-10),upper_p=W(-168,-12),fore_p=W(-10),upper_n=W(-30,6),fore_n=W(-60)); dash=dict(L,spine=W(26),chest=W(6),head=W(-24),upper_p=W(-70),fore_p=W(-20),upper_n=W(-70),fore_n=W(-20))
KY=[(0,ride),(2.0,ride),(2.35,shield),(3.6,shield),(3.95,call),(6.2,call),(6.6,cling),(9.9,cling),(10.12,shield),(11.2,shield),(11.8,cheer),(12.9,cheer),(13.3,dash),(99,dash)]; bn=[b.name for b in arm.pose.bones]
def at(t):
    for (a,p),(b,q) in zip(KY,KY[1:]):
        if t<=b: k=I.sm(t,a,b); break
    o={}
    for x in bn:
        u,v=p.get(x,W(0)),q.get(x,W(0)); 
        if x=='root': u,v=p['root'],q['root']
        o[x]=(u[0],)+tuple(i+(j-i)*k for i,j in zip(u[1:],v[1:]))
    s=math.sin; j=1.6*(I.sm(t,2.2,2.6)-I.sm(t,5.4,5.9))+1.2*I.sm(t,6.5,6.8)*(1-I.sm(t,9.9,10)); o['spine']=(o['spine'][0],o['spine'][1]+j*s(t*37),o['spine'][2]+j*s(t*31),o['spine'][3]); return o
action(arm,'Inf',n-1,{f:at(f/24) for f in range(n)},loop=False); use(arm,'Inf'); bake('/tmp/gr/rs/inff.npz',arm,m,n,'Flex_')
json.dump(dict(NC=__import__('rig_nyx_d').COL,FC=FD.COL,GOLD=I.GOLD,FM=[]),open('/tmp/gr/rs/inf.json','w'))
