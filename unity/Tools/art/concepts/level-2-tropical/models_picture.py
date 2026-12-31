# the real game models, posed with their own clips and bones
import sys,os,math; sys.argv=['x',sys.argv[1],sys.argv[2],sys.argv[3],'new']
os.system('cp /tmp/dk/e/*.fbx /tmp/bl/a2/; cp /tmp/dk/r/* /tmp/bl/r2/')
exec(open('/tmp/toonshow.py').read()); T=Matrix.Translation; RZ=lambda a:Matrix.Rotation(math.radians(a),4,'Z'); K=lambda k:Matrix.Scale(k,4)
SUN.x,SUN.y,SUN.z=V((-.45,-.62,.62)).normalized(); SHADE=(.62,.56,.80,1)
def bl(x,y,a,c):
    b=__import__('bmesh').new(); b.faces.new([b.verts.new((x+math.cos(q)*a,y+math.sin(q)*c,.01)) for q in[k/36*math.tau for k in range(36)]]); me=bpy.data.meshes.new('p'); b.to_mesh(me); b.free(); o=bpy.data.objects.new('p',me); bpy.context.collection.objects.link(o); me.materials.append(MATS.setdefault('bl',flat('bl','#dcb983')))
def duck(n,clip,fr,M_,coco=False,sh=True):
    old=set(bpy.data.objects); oa=set(bpy.data.actions); bpy.ops.import_scene.fbx(filepath=f'/tmp/dk/c/{n}.fbx'); new=[o for o in bpy.data.objects if o not in old]; a=[o for o in new if o.type=='ARMATURE'][0]; me=[o for o in new if o.type=='MESH'][0]; act=[q for q in bpy.data.actions if q not in oa and q.name.split('|')[-1].split('.')[0]==clip][0]; a.animation_data_create(); a.animation_data.action=act; a.animation_data.action_slot=act.slots[0]
    bpy.context.scene.frame_set(fr); bpy.context.view_layer.update(); dm=bpy.data.meshes.new_from_object(me.evaluated_get(bpy.context.evaluated_depsgraph_get())); W_=me.matrix_world.copy(); c=(a.matrix_world@a.pose.bones['coco'].head).copy()
    o=bpy.data.objects.new(n,dm); bpy.context.collection.objects.link(o); o.matrix_world=M_@W_; [bpy.data.objects.remove(q) for q in new]; dm.materials.clear(); dm.materials.append(mat('Duck')); dm.materials.append(ink()); s=o.modifiers.new('i','SOLIDIFY'); s.thickness=.013/o.matrix_world.to_scale().x; s.offset=1; s.use_flip_normals=True; s.material_offset=1; s.use_rim=False; s.thickness_clamp=0
    if coco: add('BeachCoconut','Duck',M_@T(c)@K(coco),.013)
    if sh: p=M_.translation; bl(p.x,p.y,.62,.27)
G=lambda n,M_,l=.014: add(n,'Duck',M_,l)
bpy.ops.mesh.primitive_plane_add(size=400,location=(0,170,0)); bpy.context.object.data.materials.append(flat('g','#f6dfa6'))
if os.environ.get('SET')=='moves':
    L=[('DuckCaptain','March',5,-40,.75),('DuckTrooper','PickUp',16,-40,1),('DuckTrooper','Throw',9,-40,1),('DuckTrooper','Throw',14,-50,1),('DuckTrooper','Shoot',26,-55,.75)]
    for i,(n,c,f,a,k) in enumerate(L): duck(n,c,f,T((-4.0+2.05*i,-.6,0))@RZ(a),k)
    duck('DuckTrooper','Bump',4,T((-3.2,4.6,0))@RZ(-40)); duck('DuckTrooper','Bonk',6,T((-1.05,4.6,0))@RZ(-20)); G('BeachCoconut',T((-1.05,4.6,1.95)),.013); duck('DuckTrooper','Dizzy',10,T((1.1,4.6,0))@RZ(-10)); M_=T((3.7,4.6,.9))@RZ(10); duck('DuckTrooper','Float',12,M_,sh=False); G('DuckChuteRed',M_,.016); bl(3.7,4.6,.6,.25)
    shoot((0,-13.4,3.7),(0,1.5,1.72),44,'#86d2ee',10)
else:
    G('CoconutPalm',T((-6.4,3,0))@RZ(180),.03); G('CoconutPalmLean',T((6.6,3.4,0)),.03); bl(-6.2,3,1.3,.5); bl(5,3.4,2.2,.5)
    for x,y in((-4.75,2.45),(-5.2,2.4)): G('BeachCoconut',T((x-.0,y,6.85)),.02)
    G('PineapplePlant',T((-3.0,.5,0))); bl(-3,.5,.9,.4); G('PineappleOpen',T((-.6,.3,0))); bl(-.6,.3,.9,.4); G('PineappleTop',T((-.2,.3,1.95))@Matrix.Rotation(math.radians(24),4,'Y')); G('BeachCoconut',T((1.3,0,.2))); bl(1.3,0,.3,.13)
    for n,x,y,z in(('Red',2.6,2.5,2.5),('Yellow',-.6,5,3.6),('Teal',-2.8,6,4.8)): duck('DuckTrooper','Float',6+int(x*3)%30,T((x,y,z)),sh=False); G('DuckChute'+n,T((x,y,z)),.018)
    shoot((0,-15,3.4),(0,1.5,3.6),45,'#86d2ee',10)
