import sys,math; sys.path.insert(0,'/home/claude/dragonfly/unity/Tools/art'); import bpy,json,numpy as np; from mathutils import Vector,Matrix; from kit import reset; import rig_bolt as R
reset(); [bpy.data.objects.remove(o) for o in list(bpy.data.objects)]; S=bpy.context.scene; arm,mesh=R.build(); R.bolt_actions(arm); [setattr(t,'mute',True) for t in arm.animation_data.nla_tracks]
def use(c):
    ac=bpy.data.actions[c]; arm.animation_data.action=ac
    try: arm.animation_data.action_slot=ac.slots[0]
    except Exception: pass
def freeze(n,c,f): use(c); S.frame_set(f); me=bpy.data.meshes.new_from_object(mesh.evaluated_get(bpy.context.evaluated_depsgraph_get())); o=bpy.data.objects.new(n,me); bpy.data.libraries.write(f'/tmp/gr/shp/{n}.blend',{o}); bpy.data.objects.remove(o)
for a in (('b_idle','Idle',0),('b_brave','Brave',44),('b_wave','Wave',14),('b_clean','Clean',8)): freeze(*a)
use('Brave'); S.frame_set(44); me=bpy.data.meshes.new_from_object(mesh.evaluated_get(bpy.context.evaluated_depsgraph_get())); gi=mesh.vertex_groups['toast_a'].index; keep={v.index for v in mesh.data.vertices if any(g.group==gi and g.weight>.5 for g in v.groups)}
import bmesh; bm=bmesh.new(); bm.from_mesh(me); bm.verts.ensure_lookup_table(); bmesh.ops.delete(bm,geom=[v for v in bm.verts if v.index not in keep],context='VERTS'); c=sum((v.co for v in bm.verts),Vector())/len(bm.verts); bmesh.ops.translate(bm,vec=-c,verts=bm.verts); bm.to_mesh(me); o=bpy.data.objects.new('b_toast',me); bpy.data.libraries.write('/tmp/gr/shp/b_toast.blend',{o}); bpy.data.objects.remove(o)
SEQ=[('Clean',0,40),('Scared',0,42),('Brave',0,45),('Pull',0,47),('Wave',0,72)]; V=[];N=[];low={}
for c,a,n in SEQ:
    use(c)
    for f in range(a,a+n):
        S.frame_set(f); e=mesh.evaluated_get(bpy.context.evaluated_depsgraph_get()); m=e.to_mesh(); q=np.empty(len(m.vertices)*3,np.float32); m.vertices.foreach_get('co',q); V.append(q.reshape(-1,3)); low[c]=min(low.get(c,9),float(V[-1][:,2].min())); q=np.empty(len(m.corner_normals)*3,np.float32); m.corner_normals.foreach_get('vector',q); N.append(q.reshape(-1,3).astype(np.float16))
        if len(V)==1: m.calc_loop_triangles(); T=len(m.loop_triangles); tv=np.empty(T*3,np.int32); m.loop_triangles.foreach_get('vertices',tv); tl=np.empty(T*3,np.int32); m.loop_triangles.foreach_get('loops',tl); mi=np.empty(T,np.int32); m.loop_triangles.foreach_get('material_index',mi)
        e.to_mesh_clear()
i0=0
for c,a,n in SEQ:
    if i0:
        for k in range(6): t=(k+1)/7; t=t*t*(3-2*t); V[i0+k]=V[i0-1]*(1-t)+V[i0+k]*t
    i0+=n
np.savez('/tmp/gr/rs/bolt.npz',V=np.array(V),N=np.array(N),tv=tv,tl=tl,mi=mi,names=np.array([x.name.split('.')[0].replace('Bolt_','') for x in mesh.data.materials])); print('LOW',low,len(V)); json.dump(dict(COL=R.COL,GLOW=R.GLOW,SEQ=SEQ),open('/tmp/gr/rs/bolt.json','w'))
