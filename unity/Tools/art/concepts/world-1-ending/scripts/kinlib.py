import os
if not os.environ.get('NC'): os.system('cp /tmp/l6/c/*.fbx /tmp/l4/c/; cp /tmp/l6/w/*.fbx /tmp/bl/a2/; cp /tmp/l6/r/* /tmp/bl/r2/')
src=open('/tmp/l5/end5.py').read(); exec(src[:src.index("if e=='e1':")])
GL={}
def glass(pal,a=.55):
    if pal in GL: return GL[pal]
    m=mat(pal).copy(); t=m.node_tree; o=[n for n in t.nodes if n.type=='OUTPUT_MATERIAL'][0]; s=o.inputs[0].links[0].from_socket; tr=t.nodes.new('ShaderNodeBsdfTransparent'); x=t.nodes.new('ShaderNodeMixShader'); x.inputs[0].default_value=a; t.links.new(tr.outputs[0],x.inputs[1]); t.links.new(s,x.inputs[2]); t.links.new(x.outputs[0],o.inputs[0]); GL[pal]=m; return m
DROP='#bfeaff'
def kp(who,clip,fr,M_,tears=0,line=.013,a=.55):
    """one of the family in a pose of the real model; tears: 0 none, 1 in the eyes, 2 running"""
    old=set(bpy.data.objects); oa=set(bpy.data.actions); bpy.ops.import_scene.fbx(filepath='/tmp/l4/c/KinLite.fbx'); new=[o for o in bpy.data.objects if o not in old]; ar=[o for o in new if o.type=='ARMATURE'][0]; me=[o for o in new if o.type=='MESH'][0]; act=[q for q in bpy.data.actions if q not in oa and q.name.split('|')[-1].split('.')[0]==clip][0]; ar.animation_data_create(); ar.animation_data.action=act; ar.animation_data.action_slot=act.slots[0]
    bpy.context.scene.frame_set(fr+1); bpy.context.view_layer.update(); W0=me.matrix_world.copy(); pb=ar.pose.bones['head']; HD=ar.matrix_world@pb.matrix@pb.bone.matrix_local.inverted()@ar.matrix_world.inverted()
    dm=bpy.data.meshes.new_from_object(me.evaluated_get(bpy.context.evaluated_depsgraph_get())); o=bpy.data.objects.new('kin',dm); bpy.context.collection.objects.link(o); o.matrix_world=M_@W0; VG={g.index:g.name for g in me.vertex_groups}; [bpy.data.objects.remove(q) for q in new]; ix=[f.material_index for f in dm.polygons]; dm.materials.clear(); pal='Kin'+who; dm.materials.append(mat(pal)); dm.materials.append(glass(pal,a)); dm.materials.append(ink()); dm.materials.append(ink()); dm.polygons.foreach_set('material_index',ix)
    wg={g for g,n_ in VG.items() if n_.startswith('wing')}; isw=[all(v.groups and max(v.groups,key=lambda g:g.weight).group in wg for v in (dm.vertices[q] for q in f.vertices)) for f in dm.polygons]
    w2=dm.copy(); o2=bpy.data.objects.new('kinw',w2); bpy.context.collection.objects.link(o2); o2.matrix_world=o.matrix_world
    for q_,keep in((dm,False),(w2,True)): b=bmesh.new(); b.from_mesh(q_); b.faces.ensure_lookup_table(); bmesh.ops.delete(b,geom=[f for i,f in enumerate(b.faces) if isw[i]!=keep],context='FACES'); b.to_mesh(q_); b.free()
    b=bmesh.new(); b.from_mesh(w2); seen=set(); kill=[]
    for f in b.faces:
        if f.material_index!=1: continue
        c=f.calc_center_median(); key=(round(c.x,3),round(c.y,3),round(c.z,3))
        near=[(key[0]+i*.001,key[1]+j_*.001,key[2]+k_*.001) for i in(-1,0,1) for j_ in(-1,0,1) for k_ in(-1,0,1)]; near=[tuple(round(v,3) for v in q) for q in near]
        (kill.append(f) if any(q in seen for q in near) else seen.add(key))
    print('CELLS',len(seen),len(kill)); bmesh.ops.delete(b,geom=kill,context='FACES'); b.to_mesh(w2); b.free()
    PB=open('/tmp/bl/r2/%sPalette.bytes'%pal,'rb').read(); i2=[f.material_index for f in w2.polygons]; w2.materials.clear(); base={}; w2.materials.append(mat(pal)); uv=w2.uv_layers[0].data
    for f in w2.polygons:
        u=int(uv[f.loop_start].uv[0]*64)
        if i2[f.index]==1:
            if u not in base: base[u]=len(w2.materials); w2.materials.append(toon('kw%s%d'%(pal,u),[PB[u*4+i]/255 for i in range(3)],alpha=a))
            f.material_index=base[u]
        else: f.material_index=0
    s=o.modifiers.new('i','SOLIDIFY'); s.thickness=line/o.matrix_world.to_scale().x; s.offset=1; s.use_flip_normals=True; s.material_offset=2; s.use_rim=False; s.thickness_clamp=0; H_=M_@HD; k=M_.to_scale().x
    if tears:
        q=lambda x,sd,y,z: H_@V((x,sd*y,z))
        for sd in(1,-1):
            tube(spl([q(.800,sd,.170,.040),q(.775,sd,.245,.022),q(.720,sd,.290,.045)],5),[.006*k,.020*k,.006*k],DROP,Matrix(),line*.35,8)
            if tears>1: tube(spl([q(.772,sd,.250,.02),q(.765,sd,.243,-.07),q(.735,sd,.215,-.15)],6),[.013*k,.017*k,.019*k],DROP,Matrix(),line*.4,8)
            z=-.19 if tears>1 else -.045; x=.735 if tears>1 else .775; y=.212 if tears>1 else .252; r=.040*k; p=q(x,sd,y,z); ball(p,(r,r,r),DROP,Matrix(),line*.55); ball(p+V((0,0,r*.9)),(r*.55,r*.55,r*.75),DROP,Matrix(),0); ball(p+V((-r*.25,r*.85,r*.2)),(r*.28,r*.2,r*.3),'#ffffff',Matrix(),0)
    return H_
