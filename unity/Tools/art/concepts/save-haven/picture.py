exec(open('/tmp/show6.py').read()); sys.path.insert(0,'/home/claude/dragonfly/unity/Tools/art'); import random, bmesh; import props_house as Q
which=sys.argv[5]; SUN.x,SUN.y,SUN.z=V((.45,-.62,.72)).normalized()
SH=(.60,.56,.80); HI=(1.0,1.0,.97)
_t=toon
def toon(name,col,em=(0,0,0),es=0,sh=SH,hi=HI,alpha=1): return _t(name,col,em,es,sh,hi,alpha)
hx=lambda h:[int(h[i:i+2],16)/255 for i in(1,3,5)]
W_OUT=Q.W.SOLID if hasattr(Q.W,'SOLID') else set()
def ho(n,M_=Matrix(),line=.018):
    b=Q.make(n); o=b.obj(n); Q.W.outward(o) if n=='HouseOut' else None
    for i,m in enumerate(o.data.materials): k=m.name.split('.')[0].replace('House_',''); c,g=Q.W.COL[k]; o.data.materials[i]=flat(k,c) if g else toon(k,hx(c))
    for p in o.data.polygons: p.use_smooth=True
    o.data.set_sharp_from_angle(angle=math.radians(60 if n=='HouseOut' else 42)); o.matrix_world=M_; k=len(o.data.materials)
    if line: o.data.materials.append(ink()); s=o.modifiers.new('i','SOLIDIFY'); s.thickness=line; s.offset=1; s.use_flip_normals=True; s.material_offset=k; s.use_rim=False
    return o
A_='/home/claude/dragonfly/unity/Assets/FlexNyx/Art/Environments/'; import shutil
shutil.copy('/tmp/rl/a/Jungle.fbx',A+'/')
for n in('Lantern','Bush','Fern','Flowers','GunRack','Mirror','Rock','Stump','Grass'): shutil.copy(('/tmp/rl/a/' if os.path.exists('/tmp/rl/a/'+n+'.fbx') else A_+'Realm/')+n+'.fbx',A+'/')
shutil.copy('/home/claude/dragonfly/unity/Assets/FlexNyx/Resources/Realm/Palette.bytes','/tmp/bl/r3/Palette.bytes')
SHADE=(.60,.56,.80,1); LIT=(1.0,1.0,.97,1)
if which=='out':
    ho('HouseOut'); ho('HouseDoor',line=0); add('Lantern','Realm',T((-2.35,-4.7,0))@RZ(180),.014); bpy.ops.mesh.primitive_uv_sphere_add(radius=.16,location=(-2.97,-4.86,1.66)); bpy.context.object.data.materials.append(flat('ll','#ffe28a'))
    bpy.ops.mesh.primitive_plane_add(size=400); bpy.context.object.data.materials.append(flat('gr','#7cc268'))
    def dsc(x,y,r,rr,c,z): b=bmesh.new(); vs=[b.verts.new((x+math.cos(i/48*6.2832)*r,y+math.sin(i/48*6.2832)*rr,z)) for i in range(48)]; b.faces.new(vs); me=bpy.data.meshes.new('d'); b.to_mesh(me); b.free(); o=bpy.data.objects.new('d',me); bpy.context.collection.objects.link(o); me.materials.append(MATS.setdefault(c,flat(c,c)))
    dsc(0,-.3,5.4,4.9,'#6ab25c',.004); dsc(0,-4.4,1.35,3.0,'#d8c48c',.008)
    char('Flex_HD','Idle',1,T((1.55,-5.0,0))@RZ(-14)@K(1.0),.010); char('Nyx_HD','Hover',6,T((-1.75,-4.6,3.0))@RZ(48)@K(.55),.010)
    R_=random.Random(3)
    for x,y,k in((3.6,-.8,1.0),(-3.9,.2,1.1),(4.6,1.6,1.5),(-5.4,2.4,1.6),(-7.5,5,2),(7.4,4,1.9)): add('Bush','Realm',T((x,y,0))@RZ(R_.random()*360)@K(k),.016)
    for i in range(9): a=R_.uniform(-2.6,2.6); add(R_.choice(['Flowers','Flowers','Fern','Grass']),'Realm',T((math.sin(a)*R_.uniform(4.0,5.6)*1.05,-math.cos(a)*4.6+.4,0))@RZ(R_.random()*360),0) if abs(a)>.45 else None
    for x,y,k in((-10,14,2.2),(-4,17,2.6),(3,18,2.4),(10,15,2.4),(16,17,2.6),(-17,17,2.6)): add('Jungle','Realm',T((x,y,-.5))@RZ(x*40)@K(k*.34),0)
    shoot((-1.6,-13.8,3.4),(-.15,-.6,2.75),40,'#9fd8ff',SM)
else:
    ho('HouseIn'); bpy.ops.mesh.primitive_plane_add(size=400); g=bpy.context.object; g.location.z=-.2; g.data.materials.append(flat('bgf','#2b2750'))
    add('Mirror','Realm',T((2.1,-.55,0))@RZ(-52)@K(.62),.012)
    J_=json.load(open(A_+'Guns/EnvMaterials.json'))['materials']; TG={m['name']:m for m in J_}
    def gun(n,M_):
        old=set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=A_+'Guns/'+n+'.fbx',use_anim=False); o=[q for q in bpy.data.objects if q not in old and q.type=='MESH'][0]; nm=[s.material.name.split('.')[0] for s in o.material_slots]
        for i,k in enumerate(nm): t=TG[k]; o.material_slots[i].material=toon(k,t['color'],t['emission'],t['emissionStrength'])
        o.matrix_world=M_@o.matrix_world; o.data.materials.append(ink()); s=o.modifiers.new('i','SOLIDIFY'); s.thickness=.008/o.matrix_world.to_scale().x; s.offset=1; s.use_flip_normals=True; s.material_offset=len(nm); s.use_rim=False
    A=2.28; c=Q.P_(-A,Q.R-.16,0); ou=-Q.P_(-A,1,0); yaw=math.degrees(math.atan2(math.sin(-A),math.cos(-A)))
    B_=lambda y,x: T((c.x+math.cos(-A)*x+ou.x*.13,c.z+math.sin(-A)*x+ou.z*.13,y))@RZ(yaw+90)
    gun('CometRifle',B_(1.60,.05)); gun('SparkPistol',B_(1.08,-.45)@K(1.25)); gun('GreyBlaster',B_(1.08,.35)@K(1.1))
    char('Flex_HD','Idle',1,T((-.15,-.75,.02))@RZ(12)@K(.92),.009); char('Nyx_HD','Happy',4,T((1.05,-1.5,.55))@RZ(-20)@K(.42),.007)
    shoot((0,-8.6,5.3),(.05,.15,.85),40,'#2b2750',SM)
