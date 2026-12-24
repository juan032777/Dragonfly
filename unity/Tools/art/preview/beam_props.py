import bpy,numpy as np,os
R='/home/claude/dragonfly/unity/Assets/FlexNyx/Art/Environments/Realm/'; Q='/home/claude/dragonfly/unity/Assets/FlexNyx/Resources/Realm/'
A,B=[np.frombuffer(open(Q+f,'rb').read(),np.uint8) for f in('Palette.bytes','PaletteGlow.bytes')]; n=int((len(A)/4)**.5); print('pal',len(A),n); A=A.reshape(-1,n,4) if n*n*4==len(A) else A; B=B.reshape(A.shape); lin=lambda c:((c/255+.055)/1.055)**2.4
D={}
for k in('GreyShip','SkyIsle','Pine','OakLight','ElderGold'):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=R+k+'.fbx'); T=[];NN=[];C=[]
    for o in bpy.data.objects:
        if o.type!='MESH': continue
        m=o.data; m.calc_loop_triangles(); M=np.array(o.matrix_world); v=np.array([x.co for x in m.vertices])@M[:3,:3].T+M[:3,3]; uv=np.array([x.uv for x in m.uv_layers[0].data])
        for t in m.loop_triangles: T.append(v[list(t.vertices)].ravel()); q=np.array(t.split_normals)@np.linalg.inv(M[:3,:3]); NN.append(q.ravel()); u=uv[list(t.loops)].mean(0); y,x=min(A.shape[0]-1,int(u[1]%1*A.shape[0])),min(A.shape[1]-1,int(u[0]%1*A.shape[1])); C.append([*A[y,x,:3],*B[y,x,:3]])
    T=np.array(T,np.float32);C=np.array(C); uq,mi=np.unique(C,axis=0,return_inverse=True); c=np.zeros((len(uq),8),np.float32); c[:,:3]=lin(uq[:,:3]); c[:,3:6]=lin(uq[:,3:])*1.2; c[:,6]=.25; P=T.reshape(-1,3); print(k,len(T),len(uq),P.min(0),P.max(0)); D.update({k+'P':T,k+'N':np.array(NN,np.float32),k+'M':mi.ravel().astype(np.int32),k+'C':c})
np.savez('/tmp/gr/rs/props.npz',**D)
