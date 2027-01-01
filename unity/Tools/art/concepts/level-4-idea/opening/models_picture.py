import os; os.system('cp /tmp/l4/e/*.fbx /tmp/bl/a2/; cp /tmp/l4/r/* /tmp/bl/r2/')
exec(open('/tmp/l4/lib.py').read())
def one(file,pal,clip,fr,M_,line=.012):
    old=set(bpy.data.objects); oa=set(bpy.data.actions); bpy.ops.import_scene.fbx(filepath=f'/tmp/l4/c/{file}.fbx'); new=[o for o in bpy.data.objects if o not in old]; a=[o for o in new if o.type=='ARMATURE'][0]; me=[o for o in new if o.type=='MESH'][0]; act=[q for q in bpy.data.actions if q not in oa and q.name.split('|')[-1].split('.')[0]==clip][0]; a.animation_data_create(); a.animation_data.action=act; a.animation_data.action_slot=act.slots[0]
    bpy.context.scene.frame_set(fr+1); bpy.context.view_layer.update(); dm=bpy.data.meshes.new_from_object(me.evaluated_get(bpy.context.evaluated_depsgraph_get())); W_=me.matrix_world.copy(); o=bpy.data.objects.new('h',dm); bpy.context.collection.objects.link(o); o.matrix_world=M_@W_; [bpy.data.objects.remove(q) for q in new]; dm.materials.clear(); dm.materials.append(mat(pal)); dm.materials.append(ink()); s=o.modifiers.new('i','SOLIDIFY'); s.thickness=line/o.matrix_world.to_scale().x; s.offset=1; s.use_flip_normals=True; s.material_offset=1; s.use_rim=False; s.thickness_clamp=0
W_=lambda n,M_,l=.02: add(n,'Wood',M_@RZ(180),l)
S_=os.environ['S']
if S_=='baby':
    quad([(-60,60,0),(60,60,0),(60,-60,0),(-60,-60,0)],'#6d7a37')
    for i,(c,f) in enumerate((('Cry',6),('Notice',20),('Hold',10),('Laugh',5),('Sleep',10),('Cry',22))): one('LeafBaby','Wood',c,f,T((2.5-2.5*(i%3),-1.2 if i<3 else 2.0,0))@RZ(180 if i!=5 else 20)@K(1.35),.008)
    shoot((.1,12,6.5),(.1,.35,.45),32,'#e8c070',SM)
if S_=='room':
    warm(); W_('HeartRoom',Matrix(),0); W_('HeartRoots',Matrix(),.03)
    Cl=os.environ.get('M','sleep')
    if Cl=='sleep': posed('Curl',10,T((.15,0,0))@RZ(-90)@K(2.4),.014); one('LeafBaby','Wood','Sleep',10,T((.20,1.15,.50))@RZ(180)@K(1.35),.008); dust(40); shoot((.15,10.0,3.0),(.15,0,1.55),33,'#3a2018',SM)
    else: posed('Bow',38,T((-1.63,.05,0))@RZ(98)@K(2.3),.013); one('LeafBaby','Wood','Hold',10,T((.52,.66,.36))@RZ(180)@K(1.35),.008); [ball((x,y,0),(a,.55,b),c,Matrix(),.014) for x,y,a,b,c in((.95,.72,.85,.46,'#94a548'),(1.6,.5,.6,.34,'#7f8f3e'),(.2,.75,.5,.26,'#7f8f3e'))]; dust(40); shoot((-.1,10.0,2.6),(-.1,0,1.45),36,'#3a2018',SM)
if S_=='trees':
    night(False,-3,60)
    W_('WoodTree',T((-6.6,-1.2,0)),.028); W_('WoodTreeB',T((-3.0,-6.5,0)),.032)
    W_('GrayStump',T((6.3,-1.0,0)),.024); W_('GrayTree',T((6.3,-1.0,.45))@RY(-38),.028); W_('GrayTreeB',T((2.2,-5.5,0)),.03); W_('GrayStump',T((2.2,-5.5,0)),.024)
    W_('GrayLog',T((1.7,2.0,0))@RZ(64),.022); W_('MossLog',T((-3.9,2.0,0))@RZ(-58),.022)
    W_('RotArch',T((-1.1,2.1,0)),.020); W_('RotHook',T((-7.9,1.9,0)),.022); W_('RotArchBroken',T((4.7,2.8,0))@RZ(10),.020)
    shoot((-.3,18.5,4.2),(-.3,0,4.0),46,'#22305f',SM)
