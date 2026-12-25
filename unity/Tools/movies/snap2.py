import os
def snap(arm,mesh,seq,pre,out,extra=None):
    d='/tmp/gr/m/%s/'%os.path.basename(out)[:-4]; os.makedirs(d,exist_ok=True); tot=sum(n for _,n in seq); V=None; X=[]; idx={}; k=0
    for c,n in seq:
        use(arm,c); idx[c]=(k,n)
        for f in range(n):
            bpy.context.scene.frame_set(f); e=mesh.evaluated_get(bpy.context.evaluated_depsgraph_get()); m=e.to_mesh(); q=np.empty(len(m.vertices)*3,np.float32); m.vertices.foreach_get('co',q)
            if V is None:
                V=np.lib.format.open_memmap(d+'V.npy','w+',np.float32,(tot,len(m.vertices),3)); m.calc_loop_triangles(); T=len(m.loop_triangles); tv=np.empty(T*3,np.int32); m.loop_triangles.foreach_get('vertices',tv); mi=np.empty(T,np.int32); m.loop_triangles.foreach_get('material_index',mi)
            V[k]=q.reshape(-1,3); X.append(np.array(extra(),np.float32) if extra else np.zeros(1,np.float32)); k+=1; e.to_mesh_clear()
    V.flush(); np.save(d+'X.npy',np.array(X)); np.save(d+'tv.npy',tv); np.save(d+'mi.npy',mi); np.save(d+'names.npy',np.array([x.name.split('.')[0].replace(pre,'') for x in mesh.data.materials])); json.dump(idx,open(d+'i.json','w')); json.dump(idx,open(out[:-4]+'.json','w')); print('BAKED',out,tot,T,flush=True)
