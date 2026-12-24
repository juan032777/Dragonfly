# bakes the actors for "Goodbye, Bolt"
import sys; src=open('/tmp/gr/ibake.py').read(); exec(src[:src.index("n=round(I.END*24)+1")]); sm=I.sm; O='/tmp/gr/g/'
def snap(arm,mesh,seq,pre,out,extra=None):
    """seq: [(clip, frames)]"""
    V=[];N=[];X=[]; idx={}
    for c,n in seq:
        use(arm,c); idx[c]=(len(V),n)
        for f in range(n):
            bpy.context.scene.frame_set(f); e=mesh.evaluated_get(bpy.context.evaluated_depsgraph_get()); m=e.to_mesh(); q=np.empty(len(m.vertices)*3,np.float32); m.vertices.foreach_get('co',q); V.append(q.reshape(-1,3)); q=np.empty(len(m.corner_normals)*3,np.float32); m.corner_normals.foreach_get('vector',q); N.append(q.reshape(-1,3).astype(np.float16)); X.append(np.array(extra(),np.float32) if extra else np.zeros(1,np.float32))
            if len(V)==1: m.calc_loop_triangles(); T=len(m.loop_triangles); tv=np.empty(T*3,np.int32); m.loop_triangles.foreach_get('vertices',tv); tl=np.empty(T*3,np.int32); m.loop_triangles.foreach_get('loops',tl); mi=np.empty(T,np.int32); m.loop_triangles.foreach_get('material_index',mi)
            e.to_mesh_clear()
    np.savez(out,V=np.array(V),N=np.array(N),tv=tv,tl=tl,mi=mi,X=np.array(X),names=np.array([x.name.split('.')[0].replace(pre,'') for x in mesh.data.materials])); json.dump(idx,open(out[:-4]+'.json','w')); print('BAKED',out,len(V),T,[tuple(round(float(v),2) for v in (V[0].min(0)[k],V[0].max(0)[k])) for k in range(3)])
what=sys.argv[1:]
if 'bolt' in what:
    import rig_bolt as B; clear(); arm,mesh=B.build(); B.bolt_actions(arm); hb=arm.pose.bones['hand']; ta=arm.pose.bones['toast_a']; snap(arm,mesh,[('Roll',24),('Idle',48),('Scared',46),('Brave',45),('Pull',47),('Wave',80)],'Bolt_',O+'bolt.npz',lambda:[np.array(hb.matrix),np.array(ta.matrix@ta.bone.matrix_local.inverted())]); json.dump(dict(COL=B.COL,GLOW=B.GLOW),open(O+'boltm.json','w'))
if 'grey' in what:
    import rig_grey_d as D
    clear(); print('KIND',D.KIND); arm,mesh=D.build_grey('Scout'); D.grey_actions(arm); snap(arm,mesh,[('Run',16),('Idle',2)],'Grey_',O+'scout.npz'); json.dump(D.COL,open(O+'greym.json','w'))
if 'flex' in what:
    import rig_flex_d as FD, rig_flex_e as FE, rig_grey as G_
    clear(); FD.LIT=0; G_.M=FD.M; arm,m=FD.build(); FE.flex_e_actions(arm); W=lambda x,y=0,z=0:('w',x,y,z); Z0=('loc',0,0,0)
    sit=dict(thigh_p=W(-84,-12),thigh_n=W(-84,12),shin_p=W(72),shin_n=W(72))
    leap=dict(root=Z0,thigh_p=W(-78),shin_p=W(88),thigh_n=W(18),shin_n=W(46),spine=W(16),head=W(-14),upper_p=W(-120,-22),fore_p=W(-24),upper_n=W(34,34),fore_n=W(-36))
    land=dict(root=('loc',0,-.34,0),thigh_p=W(-74,-10),shin_p=W(104),thigh_n=W(-52,10),shin_n=W(96),foot_p=W(-28),foot_n=W(-34),spine=W(34),head=W(-34),upper_p=W(-40,-30),fore_p=W(-30),upper_n=W(-30,40),fore_n=W(-20))
    stand=dict(root=('loc',0,-.05,0),thigh_p=W(-14,-6),shin_p=W(20),thigh_n=W(10,6),shin_n=W(8),foot_p=W(-6),spine=W(2),head=W(-4),upper_p=W(6,-10),fore_p=W(-30),upper_n=W(6,10),fore_n=W(-24))
    call=dict(stand,spine=W(10),chest=W(0,0,-10),head=W(-6,0,6),upper_n=W(-92,6,-6),fore_n=W(-10),upper_p=W(16,-16),fore_p=W(-40)); beck=dict(call,upper_n=W(-74,4,-4),fore_n=W(-88))
    hit=dict(root=('loc',0,-.10,0),thigh_p=W(-6,-8),shin_p=W(26),thigh_n=W(-30,10),shin_n=W(62),spine=W(-20,0,-8),chest=W(-8),head=W(-22,0,10),upper_p=W(-30,-66),fore_p=W(-46),upper_n=W(-34,70),fore_n=W(-50))
    hurt=dict(root=('loc',0,-.24,0),thigh_p=W(-46,-10),shin_p=W(66),foot_p=W(-18),thigh_n=W(-22,12),shin_n=W(74),foot_n=W(-30),spine=W(38,0,-6),chest=W(10),head=W(-18,0,8),upper_n=W(-32,8),fore_n=W(-26),upper_p=W(-20,-34),fore_p=W(-40))
    drop=dict(sit,root=Z0,spine=W(-10,0,8),head=W(-8,0,-10),upper_p=W(-50,-46),fore_p=W(-30),upper_n=W(-110,20),fore_n=W(-20)); reach=dict(sit,root=Z0,spine=W(8,0,-8),chest=W(4,0,-14),head=W(-6,0,14),upper_n=W(-92,10,-10),fore_n=W(-6),upper_p=W(-40,-10),fore_p=W(-50)); arm_down=dict(reach,spine=W(12,0,-4),head=W(10,0,10),upper_n=W(-46,8,0),fore_n=W(-40))
    KA=[(0,leap),(.55,leap),(.68,land),(1.0,stand),(1.6,stand),(2.0,call),(2.25,beck),(2.5,call),(2.75,beck),(3.0,call),(3.35,call),(3.45,hit),(3.7,hit),(4.1,hurt),(4.9,hurt),(5.25,drop),(5.5,reach),(6.3,reach),(6.9,arm_down),(7.4,arm_down)]
    s0=dict(sit,root=Z0,spine=W(14,0,3),chest=W(6),head=W(14,6,12),upper_p=W(-58,0,-6),fore_p=W(-30),upper_n=W(-50,0,8),fore_n=W(-50)); up=dict(s0,spine=W(4),head=W(-8,0,0),upper_p=W(-52),fore_p=W(-52)); push=dict(s0,spine=W(20,0,4),head=W(-10,0,2),upper_p=W(-84,0,4),fore_p=W(-6),upper_n=W(-62,0,2),fore_n=W(-34))
    slump=dict(sit,root=Z0,spine=W(20,0,5),chest=W(8,0,6),head=W(16,12,24),upper_p=W(-58,0,-10),upper_n=W(-58,0,10),fore_p=W(-52,0,-24),fore_n=W(-52,0,24)); look=dict(s0,spine=W(4,0,-6),chest=W(0,0,-10),head=W(-10,0,-22),upper_n=W(-66,10,0),fore_n=W(-44)); look2=dict(look,spine=W(8,0,-5),head=W(2,4,-14)); wake=dict(look2,head=W(-8,2,-12))
    KC=[(0,s0),(.35,up),(.62,up),(.80,push),(1.6,push),(2.0,look),(3.0,look),(3.8,look2),(4.3,wake),(4.7,look2),(5.7,slump),(9,slump)]
    bn=[b.name for b in arm.pose.bones]
    def ev(KY,t,j=0):
        for (a,p),(b,q) in zip(KY,KY[1:]):
            if t<=b: k=sm(t,a,b); break
        o={}
        for x in bn: u,v=[y.get(x,Z0 if x=='root' else W(0)) for y in(p,q)]; o[x]=(u[0],)+tuple(i+(j_-i)*k for i,j_ in zip(u[1:],v[1:]))
        o['spine']=('w',o['spine'][1]+1.3*math.sin(t*2.6)+j*math.sin(t*33),o['spine'][2]+j*math.sin(t*41),o['spine'][3]); return o
    action(arm,'A',177,{f:ev(KA,f/24) for f in range(178)},loop=False); action(arm,'C',168,{f:ev(KC,f/24,.5 if f/24<2 else 0) for f in range(169)},loop=False); sh=arm.pose.bones['shin_p']; hn=arm.pose.bones['chest']
    snap(arm,m,[('Run',20),('A',177),('C',168)],'Flex_',O+'flex.npz',lambda:[np.array(sh.matrix),np.array(hn.matrix)])
