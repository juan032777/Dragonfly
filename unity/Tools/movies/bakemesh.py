# the films' sets -> light meshes for the phone: flat parts melted together, soft edges, colour + glow + soft shade in every corner
import bpy,numpy as np,sys,glob,os,struct,math; from mathutils.bvhtree import BVHTree; from mathutils import Vector
OUT=sys.argv[1]; only=sys.argv[2:]; os.makedirs(OUT,exist_ok=True); D='/tmp/gr/dl/mesh/'
COLL={'Hull':.14,'AimScout':.36,'AimTroop':.34,'Falls':.62,'NestShut':.62,'NestOpen':.62,'NestBoth':.62,'Bits09_0':.72,'ForestC':.8,'GreyShip':.8,'MyShip':.7,'Water':.45,'Hall':.8}
NOAO={'Water','Laser','Bars','Hull','GreyShip'}
def lo(d): z=np.load(d); return z['P'],z['N'],z['C']
def bake(n,P,C):
    if n=='DoorR': P=P[:,::-1]
    v,inv=np.unique(np.round(P.reshape(-1,3),4),axis=0,return_inverse=True); f=inv.reshape(-1,3); ok=(f[:,0]!=f[:,1])&(f[:,1]!=f[:,2])&(f[:,0]!=f[:,2]); f=f[ok]; C=C[ok]; uc,mi=np.unique(np.round(C[:,:7],3),axis=0,return_inverse=True); mi=mi.ravel()
    bpy.ops.wm.read_factory_settings(use_empty=True); me=bpy.data.meshes.new(n); me.from_pydata(v.tolist(),[],f.tolist()); [me.materials.append(bpy.data.materials.new('m%d'%i)) for i in range(len(uc))]; me.polygons.foreach_set('material_index',mi.astype(np.int32)); me.update(); o=bpy.data.objects.new(n,me); bpy.context.scene.collection.objects.link(o); n0=len(f)
    bpy.context.view_layer.objects.active=o
    m=o.modifiers.new('a','DECIMATE'); m.decimate_type='DISSOLVE'; m.angle_limit=math.radians(1.5 if n!='Hull' else 4); m.delimit={'MATERIAL','NORMAL'}; m.show_viewport=n!='StreamGrass'; m=o.modifiers.new('t','TRIANGULATE')
    if n in COLL: m=o.modifiers.new('c','DECIMATE'); m.ratio=COLL[n]
    e=o.evaluated_get(bpy.context.evaluated_depsgraph_get()); me=bpy.data.meshes.new_from_object(e); me.set_sharp_from_angle(angle=math.radians(34)); me.calc_loop_triangles(); T=len(me.loop_triangles); tl=np.empty(T*3,np.int32); me.loop_triangles.foreach_get('loops',tl); tv=np.empty(T*3,np.int32); me.loop_triangles.foreach_get('vertices',tv); tm=np.empty(T,np.int32); me.loop_triangles.foreach_get('material_index',tm); co=np.empty(len(me.vertices)*3,np.float32); me.vertices.foreach_get('co',co); co=co.reshape(-1,3); cn=np.empty(len(me.loops)*3,np.float32); me.corner_normals.foreach_get('vector',cn); cn=cn.reshape(-1,3)
    PP=co[tv]; NN=cn[tl]; mm=np.repeat(tm,3); K=np.concatenate([np.round(PP*1000),np.round(NN*40),mm[:,None]],1).astype(np.int64); _,ix,idx=np.unique(K,axis=0,return_index=True,return_inverse=True); idx=idx.ravel(); p,nr,c=PP[ix],NN[ix],uc[mm[ix]]
    ao=np.ones(len(p))
    if n not in NOAO:
        bv=BVHTree.FromPolygons([tuple(x) for x in co],[tuple(x) for x in tv.reshape(-1,3)]); rg=np.random.default_rng(1); d=rg.normal(0,1,(14,3)); d/=np.linalg.norm(d,axis=1)[:,None]; far=np.hypot(p[:,0],p[:,1])>(34 if n!='Hall' else 999); R=1.8
        for i in np.where(~far)[0]:
            a=nr[i]; s=0; w=0; b=Vector(p[i]+a*.03)
            for q in d:
                k=q+a*1.02; l=math.sqrt(k@k)
                if l<.05: continue
                h=bv.ray_cast(b,Vector(k/l),R); w+=1; s+=(1-h[3]/R) if h[0] is not None else 0
            ao[i]=max(.25,1-1.15*s/max(1,w))
    p=p*[-1,1,1]; p=p[:,[0,2,1]]*[1,1,-1]; nr=nr*[-1,1,1]; nr=nr[:,[0,2,1]]*[1,1,-1]; lo_=p.min(0); sc=float((p.max(0)-lo_).max())+1e-6; q=np.zeros((len(p),4),np.uint16); q[:,:3]=np.round((p-lo_)/sc*65535); q[:,3]=65535
    em=c[:,3:6].max(1); glow=em>.02; hue=np.where(glow[:,None],c[:,3:6]/np.maximum(em,1e-6)[:,None],c[:,:3]); al=np.where(glow,np.minimum(1,(c[:,:3]*hue).sum(1)/np.maximum((hue*hue).sum(1),1e-6)),1.); col=np.zeros((len(p),4),np.uint8); col[:,:3]=np.round(np.clip(hue,0,1)**(1/2.2)*255); col[:,3]=np.round(np.clip(ao,0,1)*255)
    uv=np.stack([np.clip(c[:,6],0,1),np.clip(np.where(glow,em,0)/4,0,1),np.clip(al,0,1),np.ones(len(p))],1); uv=np.round(uv*255).astype(np.uint8); ns=np.zeros((len(p),4),np.int8); ns[:,:3]=np.round(nr*127)
    vb=np.zeros(len(p),np.dtype([('p','<u2',4),('n','i1',4),('c','u1',4),('u','u1',4)])); vb['p'],vb['n'],vb['c'],vb['u']=q,ns,col,uv; I=idx.reshape(-1,3)[:,::-1].reshape(-1); 
    # triangles next to each other in memory
    big=len(p)>65535; b=b'FNMS'+struct.pack('<ffffII',sc,*map(float,lo_),len(p),len(I))+vb.tobytes()+I.astype(np.uint32 if big else np.uint16).tobytes(); open(OUT+'/%s.bytes'%n,'wb').write(b); print(n,n0,'->',T,'tris',len(p),'verts',len(b)//1024,'KB ao',round(float(ao.mean()),2),flush=True)
names=[os.path.basename(p)[:-4] for p in sorted(glob.glob(D+'*.npz'))]
key=lambda P,C: [tuple(x) for x in np.concatenate([np.round(P.mean(1)*50),np.round(C[:,:6]*20)],1).astype(int)]
for n in names:
    if only and n not in only: continue
    P,N,C=lo(D+n+'.npz')
    if n in('NestShut','NestOpen'):
        P2,_,C2=lo(D+('NestOpen' if n=='NestShut' else 'NestShut')+'.npz'); s=set(key(P2,C2)); k=np.array([q in s for q in key(P,C)]); print(n,'shared',k.sum(),'own',(~k).sum())
        if n=='NestShut' or only: bake('NestBoth',P[k],C[k])
        P,C=P[~k],C[~k]
    bake(n,P,C)
