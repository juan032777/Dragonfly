import sys,math,os,time; sys.path.insert(0,'/home/claude/dragonfly/unity/Tools/art'); import bpy; from mathutils import Vector,Matrix,Quaternion; from kit import reset; import rig_owl as O
W,H,FPS=640,800,24; reset(); [bpy.data.objects.remove(o) for o in list(bpy.data.objects)]; S=bpy.context.scene; arm,mesh=O.build(); O.owl_actions(arm); [setattr(t,'mute',True) for t in arm.animation_data.nla_tracks]
SH={'dark':('wrong',[('Cloak',0,40),('Screech',4,44),('Shoot',0,38),('Stomp',2,40)]),'fly':('wrong',[('Fly',0,64),('Glide',0,20)]),'dive':('wrong',[('Dive',0,26),('Fall',0,34)]),'calm':('free',[('Calm',36,76)])}
seq=[q for _,x in SH.values() for q in x];  uu=lambda x,y,z:Vector((-x,-z,y)); BO=arm.pose.bones
def grab(cl):
    ac=bpy.data.actions[cl]; arm.animation_data.action=ac
    try: arm.animation_data.action_slot=ac.slots[0]
    except Exception: pass
    n=int(ac.frame_range[1]); r=[]
    for f in range(n+1): S.frame_set(f); r.append({b.name:(b.location.copy(),b.rotation_euler.to_quaternion()) for b in BO})
    return r
P={c:grab(c) for c in {q[0] for q in seq}}; arm.animation_data.action=None
for b in BO: b.rotation_mode='QUATERNION'

import numpy as np
os.makedirs('/tmp/gr/rs',exist_ok=True)
for shot,(md,seq) in SH.items():
    tl=[]
    for i,(c,a,n) in enumerate(seq):
        for k in range(n): L=len(P[c])-1; loop=c in('Cloak','Fly','Glide','Dive','Fall','Calm','Idle'); q=a+k; q=q%L if loop else min(q,L); tl.append((c,q,i,k))
    def pose(j):
        c,q,i,k=tl[j]; A=P[c][q]; BL=9
        if i and k<BL:
            pc,pa,pn=seq[i-1]; L=len(P[pc])-1; pq=pa+pn+k; pq=pq%L if pc in('Cloak','Fly','Glide','Dive','Fall') else min(pq,L); t=(k+1)/(BL+1); t=t*t*(3-2*t); B=P[pc][pq]
            for b in BO: b.location=B[b.name][0].lerp(A[b.name][0],t); b.rotation_quaternion=B[b.name][1].slerp(A[b.name][1],t)
        else:
            for b in BO: b.location,b.rotation_quaternion=A[b.name]
    V=[];Nn=[]
    for j in range(len(tl)):
        pose(j); bpy.context.view_layer.update(); e=mesh.evaluated_get(bpy.context.evaluated_depsgraph_get()); m=e.to_mesh(); a=np.empty(len(m.vertices)*3,np.float32); m.vertices.foreach_get('co',a); V.append(a.reshape(-1,3)); b=np.empty(len(m.loops)*3,np.float32); m.corner_normals.foreach_get('vector',b); Nn.append(b.reshape(-1,3).astype(np.float16))
        if j==0: m.calc_loop_triangles(); T=len(m.loop_triangles); tv=np.empty(T*3,np.int32); m.loop_triangles.foreach_get('vertices',tv); tlp=np.empty(T*3,np.int32); m.loop_triangles.foreach_get('loops',tlp); mi=np.empty(T,np.int32); m.loop_triangles.foreach_get('material_index',mi)
        e.to_mesh_clear()
    np.savez('/tmp/gr/rs/'+shot+'.npz',V=np.array(V),N=np.array(Nn),tv=tv,tl=tlp,mi=mi,names=np.array([x.name.split('.')[0].replace('GreatOwl_','') for x in mesh.data.materials])); print('S',shot,len(tl),T)
import json; from rig_giants import COL,GLOW
json.dump({'COL':COL,'GLOW':{k:list(v) for k,v in GLOW.items()},'MOOD':O.MOOD},open('/tmp/gr/rs/col.json','w'))
