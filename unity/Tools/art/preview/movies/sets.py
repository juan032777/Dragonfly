import bpy,numpy as np,sys,json; G='/tmp/gr/g/'
from io_scene_fbx import export_fbx_bin as _
def save(name,parts):
    bpy.ops.wm.read_factory_settings(use_empty=True); obs=[]
    for on,P,M,C in parts:
        if not len(P): continue
        v,inv=np.unique(np.round(P.reshape(-1,3),4),axis=0,return_inverse=True); f=inv.reshape(-1,3); ok=(f[:,0]!=f[:,1])&(f[:,1]!=f[:,2])&(f[:,0]!=f[:,2]); f=f[ok]; m=M.reshape(-1)[ok].astype(int); me=bpy.data.meshes.new(on); me.from_pydata(v.tolist(),[],f.tolist()); used=sorted(set(m)); ix={}
        for u in used:
            c=C[u]; key=tuple(np.round(c[:7],2)); 
            if key in ix.values(): pass
            s=np.clip(c[:3],0,1); e=c[3:6]; nm='%s_%d'%(name,u); mt=bpy.data.materials.new(nm); mt.use_nodes=True; b=mt.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value=(*map(float,s),1); b.inputs['Roughness'].default_value=float(1-min(.9,c[6])); g=float(e.max())
            if g>.01: b.inputs['Emission Color'].default_value=(*[float(x/g) for x in e],1); b.inputs['Emission Strength'].default_value=g
            ix[u]=len(me.materials); me.materials.append(mt)
        me.polygons.foreach_set('material_index',np.array([ix[k] for k in m],np.int32)); me.update(); o=bpy.data.objects.new(on,me); bpy.context.scene.collection.objects.link(o); obs.append((on,len(f),len(used)))
    p='/tmp/gr/mvout/sets/%s.fbx'%name; bpy.ops.export_scene.fbx(filepath=p,object_types={'MESH'},apply_scale_options='FBX_SCALE_ALL',axis_forward='-Z',axis_up='Y',mesh_smooth_type='FACE',path_mode='STRIP'); import os; print(name,obs,os.path.getsize(p)//1024,'KB')
Z=np.load(G+'set.npz'); names=sorted({k[:-1] for k in Z.files}); print(names)
for n in('forest','lab','bars','hall','falls','room','window','nest_open','nest_shut'):
    z=np.load(G+'s_%s.npz'%n); P=z['P'].reshape(-1,3,3); far=np.linalg.norm(P.mean(1)[:,:2],axis=1)<150; save('Set_'+n,[(n,P[far],z['M'].reshape(-1)[far],z['C'])])
save('Set_goodbye',[(n,Z[n+'P'].reshape(-1,3,3),Z[n+'M'],Z[n+'C']) for n in names if n+'P' in Z.files])
