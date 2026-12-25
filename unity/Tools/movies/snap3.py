# characters for Unity: light mesh + bones + every clip, as numbers
import os
RAT=dict(flex=.72,flex2=.72,flex3=.72,nyx=.6,siren=.22,owl=.5,gScout=.55,gCaptain=.55,bolt=.42,Elder=.45,Granny=.45,Sprout=.5,Trickster=.45,kin=.24)
def snap(arm,mesh,seq,pre,out,extra=None):
    name=os.path.basename(out)[:-4]
    if name=='scout': return
    bn=[b.name for b in arm.data.bones]; par=[bn.index(b.parent.name) if b.parent else -1 for b in arm.data.bones]; rest=np.array([np.array(b.matrix_local) for b in arm.data.bones],np.float64); A={}
    for c,n in seq:
        use(arm,c); L=[]
        for f in range(n): bpy.context.scene.frame_set(f); L.append([np.array(arm.pose.bones[b].matrix) for b in bn])
        A[c]=np.array(L,np.float64)
    arm.animation_data.action=None; 
    for t in arm.animation_data.nla_tracks: t.mute=True
    for b in arm.pose.bones: b.matrix_basis.identity()
    bpy.context.view_layer.update(); print('MODS',name,[m.type for m in mesh.modifiers],np.array(mesh.matrix_world).round(3).tolist()[0],len(bn))
    for tag in ([name] if name!='nyx' else ['nyx','kin']):
        [setattr(m,'show_viewport',False) for m in mesh.modifiers if m.type=='ARMATURE']; m=mesh.modifiers.new('dec','DECIMATE'); m.ratio=RAT[tag]; m.use_collapse_triangulate=True; e=mesh.evaluated_get(bpy.context.evaluated_depsgraph_get()); me=bpy.data.meshes.new_from_object(e,preserve_all_data_layers=True,depsgraph=bpy.context.evaluated_depsgraph_get()); mesh.modifiers.remove(m); me.set_sharp_from_angle(angle=math.radians(42)); me.calc_loop_triangles(); T=len(me.loop_triangles)
        g=lambda a,k,ty:(lambda q:(me.loop_triangles.foreach_get(k,q),q)[1])(np.empty(a,ty)); tv,tl,mi=g(T*3,'vertices',np.int32),g(T*3,'loops',np.int32),g(T,'material_index',np.int32); co=np.empty(len(me.vertices)*3,np.float32); me.vertices.foreach_get('co',co); co=co.reshape(-1,3); cn=np.empty(len(me.loops)*3,np.float32); me.corner_normals.foreach_get('vector',cn); cn=cn.reshape(-1,3); vg=[x.name for x in mesh.vertex_groups]; wi=np.zeros((len(co),4),np.int32); ww=np.zeros((len(co),4))
        for v in me.vertices:
            q=sorted([(x.weight,bn.index(vg[x.group])) for x in v.groups if vg[x.group] in bn],reverse=True)[:4]; s=sum(a for a,_ in q) or 1
            for k,(a,b) in enumerate(q): wi[v.index,k]=b; ww[v.index,k]=a/s
        np.savez('/tmp/gr/cast/%s.npz'%tag,co=co,cn=cn,tv=tv,tl=tl,mi=mi,wi=wi,ww=ww,bn=np.array(bn),par=np.array(par),rest=rest,names=np.array([x.name.split('.')[0].replace(pre,'') for x in mesh.data.materials]),loops=np.array([c for c,_ in seq]),**{'A_'+c:v for c,v in A.items()}); print('CAST',tag,T,'tris',len(co),flush=True)
