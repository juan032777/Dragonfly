# the films' sets back into the numbers the film scripts read
import bpy,numpy as np,glob
D={}
for f in sorted(glob.glob('/home/claude/dragonfly/unity/Tools/art/movies/sets/*.fbx')):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=f)
    for o in bpy.data.objects:
        if o.type!='MESH': continue
        me=o.data; me.calc_loop_triangles(); n=len(me.loop_triangles); W=np.array(o.matrix_world); v=np.empty(len(me.vertices)*3,np.float32); me.vertices.foreach_get('co',v); v=v.reshape(-1,3)@W[:3,:3].T+W[:3,3]; t=np.empty(n*3,np.int32); me.loop_triangles.foreach_get('vertices',t); P=v[t].reshape(-1,3,3).astype(np.float32); m=np.empty(n,np.int32); me.loop_triangles.foreach_get('material_index',m); fn=np.cross(P[:,1]-P[:,0],P[:,2]-P[:,0]); fn/=np.linalg.norm(fn,axis=1,keepdims=True)+1e-12; N=np.repeat(fn[:,None],3,1).astype(np.float32); C=[]
        for x in me.materials: b=x.node_tree.nodes['Principled BSDF'].inputs; e=b['Emission Strength'].default_value; C.append([*b['Base Color'].default_value[:3],*[q*e for q in b['Emission Color'].default_value[:3]],1-b['Roughness'].default_value,0])
        C=np.array(C,np.float32); nm=o.name
        if 'goodbye' in f: D.update({nm+'P':P,nm+'N':N,nm+'M':m,nm+'C':C})
        else: np.savez('/tmp/gr/g/s_%s.npz'%nm,P=P,N=N,M=m,C=C)
        print(nm,n,'em',C[:,3:6].max().round(2),'sh',C[:,6].min().round(2),C[:,6].max().round(2))
np.savez('/tmp/gr/g/set.npz',**D)
