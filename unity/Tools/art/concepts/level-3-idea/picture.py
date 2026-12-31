import json
exec(open('/tmp/toonshow.py').read())
C_=lambda n:'/home/claude/dragonfly/unity/Assets/FlexNyx/Art/Characters/'+n+'.fbx'; T=Matrix.Translation; RZ=lambda a:Matrix.Rotation(math.radians(a),4,'Z'); RX=lambda a:Matrix.Rotation(math.radians(a),4,'X'); RY=lambda a:Matrix.Rotation(math.radians(a),4,'Y'); K=lambda k:Matrix.Scale(k,4)
SUN.x,SUN.y,SUN.z=V((-.55,.35,.75)).normalized()
def toon(name,col,em=(0,0,0),es=0,sh=(.40,.42,.72),hi=(1.0,1.02,1.12),alpha=1):
    m=bpy.data.materials.new(name); m.use_nodes=True; N=m.node_tree.nodes; L=m.node_tree.links; N.clear(); g=N.new('ShaderNodeNewGeometry'); d=N.new('ShaderNodeVectorMath'); d.operation='DOT_PRODUCT'; d.inputs[1].default_value=SUN; L.new(g.outputs['Normal'],d.inputs[0]); r=N.new('ShaderNodeMapRange'); r.inputs[1].default_value=.10; r.inputs[2].default_value=.14; L.new(d.outputs['Value'],r.inputs[0]); x=N.new('ShaderNodeMix'); x.data_type='RGBA'; c=[lin(v*255) if False else v**2.2 for v in col[:3]]
    x.inputs[6].default_value=[c[i]*sh[i]+em[i]**2.2*min(es,1) for i in range(3)]+[1]; x.inputs[7].default_value=[c[i]*hi[i]+em[i]**2.2*min(es,1) for i in range(3)]+[1]; L.new(r.outputs[0],x.inputs[0]); e=N.new('ShaderNodeEmission'); L.new(x.outputs[2],e.inputs[0]); o=N.new('ShaderNodeOutputMaterial')
    if alpha<1: t=N.new('ShaderNodeBsdfTransparent'); q=N.new('ShaderNodeMixShader'); q.inputs[0].default_value=alpha; L.new(t.outputs[0],q.inputs[1]); L.new(e.outputs[0],q.inputs[2]); L.new(q.outputs[0],o.inputs[0])
    else: L.new(e.outputs[0],o.inputs[0])
    return m
TAB={m['name']:m for m in json.load(open(C_('x').replace('x.fbx','CharacterMaterials.json')))['materials']}
def char(n,clip,fr,M_,line=.010,pal_=None):
    old=set(bpy.data.objects); oa=set(bpy.data.actions); bpy.ops.import_scene.fbx(filepath=C_(n)); new=[o for o in bpy.data.objects if o not in old]; a=[o for o in new if o.type=='ARMATURE'][0]; me=[o for o in new if o.type=='MESH'][0]
    act=[q for q in bpy.data.actions if q not in oa and q.name.split('|')[-1].split('.')[0]==clip][0]; a.animation_data_create(); a.animation_data.action=act
    try: a.animation_data.action_slot=act.slots[0]
    except Exception: pass
    bpy.context.scene.frame_set(fr); bpy.context.view_layer.update(); e=bpy.context.evaluated_depsgraph_get(); dm=bpy.data.meshes.new_from_object(me.evaluated_get(e)); W_=me.matrix_world.copy(); names=[s.material.name.split('.')[0] for s in me.material_slots]
    o=bpy.data.objects.new(n,dm); bpy.context.collection.objects.link(o); o.matrix_world=M_@W_; [bpy.data.objects.remove(q) for q in new]; ix=[p.material_index for p in dm.polygons]; dm.materials.clear(); see=[]
    for i,k in enumerate(names):
        if pal_: dm.materials.append(mat(pal_)); continue
        t=TAB.get(k) or TAB.get(k.replace('_HD','')) or dict(color=[.5,.5,.5],emission=[0,0,0],emissionStrength=0,alpha=1); w='_wing' in k and k[-1].isdigit(); dm.materials.append(toon(k,t['color'],t['emission'],t['emissionStrength']*(.6 if w else 1),alpha=.5 if w else 1)); 
        if w: see.append(i)
    if not pal_: dm.polygons.foreach_set('material_index',ix)
    if see:
        w2=dm.copy(); o2=bpy.data.objects.new(n+'w',w2); bpy.context.collection.objects.link(o2); o2.matrix_world=o.matrix_world
        for q,keep in((dm,False),(w2,True)): b=__import__('bmesh').new(); b.from_mesh(q); __import__('bmesh').ops.delete(b,geom=[f for f in b.faces if (f.material_index in see)!=keep],context='FACES'); b.to_mesh(q); b.free()
    k0=len(dm.materials); dm.materials.append(ink()); s=o.modifiers.new('i','SOLIDIFY'); s.thickness=line/o.matrix_world.to_scale().x; s.offset=1; s.use_flip_normals=True; s.material_offset=k0; s.use_rim=False; s.thickness_clamp=0; return o
exec(open('/tmp/show6.py').read())
import bmesh, random; R_=random.Random(4)
S=2.0          # the fox big enough to ride
F=T((.2,0,.55))@RZ(138)@RX(-6); 
char('MysticFoxLite','Run',4,F@K(S),.012,'Night'); char('Flex_HD','Ride',1,F@T((0,.10,.62))@K(.86),.010)
char('Nyx_HD','Fly',5,T((3.3,-3.4,4.5))@RZ(48)@RY(12)@K(.85),.012)
def disc(r0,r1,at,m,n=40,z=0):
    b=bmesh.new(); A=[b.verts.new((math.cos(i/n*6.2832)*r0,math.sin(i/n*6.2832)*r0,0)) for i in range(n)]; B=[b.verts.new((math.cos(i/n*6.2832)*r1,math.sin(i/n*6.2832)*r1,0)) for i in range(n)]; [b.faces.new((A[i],B[i],B[(i+1)%n],A[(i+1)%n])) for i in range(n)]; me=bpy.data.meshes.new('d'); b.to_mesh(me); b.free(); o=bpy.data.objects.new('d',me); bpy.context.collection.objects.link(o); o.location=at; me.materials.append(m); return o
bpy.ops.mesh.primitive_plane_add(size=1); w=bpy.context.object; w.scale=(900,900,1); w.location=(0,-300,0); w.data.materials.append(flat('w','#2c4a78'))
G=flat('gold','#ffd873'); 
for i,(x,y,k) in enumerate(((.75,.95,.62),(-.55,-.75,.8),(-2.3,-2.1,1.0),(-4.1,-4.0,1.15),(-6.0,-6.4,1.3))): [disc(r*k,(r+.10-.02*j)*k,(x,y,.13+.002*j),G) for j,r in enumerate((.55,.85,1.15))] 
# moon and its road on the water
def bill(r,at,c): o=disc(.01,r,at,flat('m'+c,c),64); o.rotation_euler=(math.radians(90),0,0); return o
bill(17,(18,-190,62),'#46608f'); bill(12.5,(18,-189,62),'#fff3cf')
for i in range(22):
    y=-6-i*i*.24-i*2; ww=(1.3+i*.34)*R_.uniform(.5,1.1); x=18*(-y/190)+R_.uniform(-.6,.6)*(1+i*.12); bpy.ops.mesh.primitive_plane_add(size=1); o=bpy.context.object; o.scale=(ww*2,.16+i*.05,1); o.location=(x,y,.02); o.data.materials.append(MATS.setdefault('road',flat('road','#e9dba8')))
A_='/home/claude/dragonfly/unity/Assets/FlexNyx/Art/Environments/Realm/'
import shutil; [shutil.copy(A_+n+'.fbx',A+'/') for n in('LilyPad','LilyFlower','Reeds','FloatLog','FrogParty') if os.path.exists(A_+n+'.fbx')]; shutil.copy('/home/claude/dragonfly/unity/Assets/FlexNyx/Resources/Realm/Palette.bytes','/tmp/bl/r3/Palette.bytes')
SH=SHADE; SHADE=(.30,.38,.62,1); LIT=(.62,.74,.98,1)
def pr(n,x,y,k=1,a=0,l=.02): add(n,'Realm',T((x,y,.03))@RZ(a)@K(k),l)
for i,(x,y,k) in enumerate(((-.55,-.75,.62),(.75,.95,.6),(-2.3,-2.1,.7),(2.9,-3.4,1.1),(1.0,-5.0,1.0),(-1.6,-7.4,1.3),(3.7,1.6,.8),(-4.1,-4.0,.85),(5.2,-7.5,1.4),(-5.6,-6.0,1.2),(.4,-10,1.3),(-3.6,-12,1.4),(3.0,-13,1.5),(8,-12,1.3),(-9,-11,1.4))): pr('LilyFlower' if i%4==2 else 'LilyPad',x,y,k,i*67)
for i in range(70): s_=R_.choice((-1,1)); y=-R_.uniform(1,46); pr('Reeds',s_*(6.2+R_.random()**1.4*16-y*.10),y,R_.uniform(1.2,2.2),R_.random()*360,0)
T9=0
for i,(x,y,k) in enumerate(((-24,-62,2.0),(-34,-74,2.4),(-15,-80,1.8),(40,-84,2.4),(54,-78,2.6),(-46,-66,2.4),(64,-90,2.6),(4,-100,1.6),(-28,-95,2.4),(-60,-92,2.8))): add('Jungle','Realm',T((x,y,-1))@RZ(i*50)@K(k),0)
char('GiantFrogLite',FROG,1,T((-8.2,-20,-1.6))@RZ(FY)@K(FK),.04,'Giants') if FROG else None
# mist and fireflies
for y,c,h in((-58,'#5b7aa8',5.0),(-52,'#47679a',2.4)):
    bpy.ops.mesh.primitive_plane_add(size=1); o=bpy.context.object; o.scale=(400,h,1); o.rotation_euler=(math.radians(90),0,0); o.location=(0,y,h/2); m=flat('mist%d'%y,c); o.data.materials.append(m)
for i in range(42): bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2,radius=R_.uniform(.03,.07),location=(R_.uniform(-9,9),R_.uniform(-22,2),R_.uniform(.5,5.5))); bpy.context.object.data.materials.append(MATS.setdefault('ff',flat('ff','#fff3a0')))
for i in range(70): a=R_.uniform(-1.1,1.1); bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1,radius=R_.uniform(.25,.7),location=(260*math.sin(a),-260*math.cos(a),R_.uniform(40,190))); bpy.context.object.data.materials.append(MATS.setdefault('st',flat('st','#c9d8ff')))
shoot((-1.3,7.9,2.0),(-.25,0,2.45),49,'#1d2f5e',SM)
