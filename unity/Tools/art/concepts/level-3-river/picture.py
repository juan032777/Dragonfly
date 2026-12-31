exec(open('/tmp/show6.py').read()); import random, bmesh; R_=random.Random(8)
SUN.x,SUN.y,SUN.z=V((-.55,-.35,.62)).normalized(); SHADE=(.56,.55,.82,1); LIT=(1.04,.98,.90,1)
cx=lambda y: 9*math.sin(-y*.030)+4*math.sin(-y*.011)         # river to -y, camera at +y; unity z = -blender y
def ad(n,x,z,a=0,k=1,l=.03,y=0): return add(n,'Rapids',T((x,-z,y))@RZ(a)@K(k),l)
def ribbon(off0,off1,z,col,n=150,step=2.0):
    b=bmesh.new(); A=[]; B=[]
    for i in range(n): y=12-i*step; A.append(b.verts.new((cx(y)+off0(y),y,z))); B.append(b.verts.new((cx(y)+off1(y),y,z)))
    [b.faces.new((A[i],B[i],B[i+1],A[i+1])) for i in range(n-1)]; me=bpy.data.meshes.new('r'); b.to_mesh(me); b.free(); o=bpy.data.objects.new('r',me); bpy.context.collection.objects.link(o); me.materials.append(MATS.setdefault(col,flat(col,col)))
w=lambda y: 11+1.2*math.sin(y*.21)
ribbon(lambda y:-400,lambda y:400,-.03,'#6fb457'); ribbon(lambda y:-w(y)-3.4,lambda y:w(y+9)+3.4,-.02,'#e2c88f'); ribbon(lambda y:-w(y)-.7,lambda y:w(y+9)+.7,-.01,'#eafcff'); ribbon(lambda y:-w(y),lambda y:w(y+9),0,'#3fb2d6'); ribbon(lambda y:-w(y)*.62+.8*math.sin(y*.3),lambda y:w(y)*.55+.8*math.sin(y*.4),.01,'#2f9cc9')
for i in range(60):
    y=4-R_.random()*190; x=cx(y)+R_.uniform(-8,8); b=bmesh.new(); L=R_.uniform(1.5,4); q=[b.verts.new((x+dx,y+dy,.03)) for dx,dy in((0,0),(.14,-L*.5),(0,-L),(-.14,-L*.5))]; b.faces.new(q); me=bpy.data.meshes.new('s'); b.to_mesh(me); b.free(); o=bpy.data.objects.new('s',me); bpy.context.collection.objects.link(o); me.materials.append(MATS.setdefault('#d6f6ff',flat('#d6f6ff','#d6f6ff')))
c=lambda z: cx(-z)
ad('RiverLog',c(27),27,6); ad('RiverRock',c(21)+7.4,21,20); ad('RiverRock2',c(44)-6,44,80); ad('RootArch',c(70),70,-6); ad('FallGate',c(108),108,4,1.1,.05)
for z,x in((15,-7),(17,-5),(52,7),(54,4.4)): ad('BogLilyFlower' if int(z)%2 else 'BogLily',c(z)+x,z,z*40,1.1)
for i in range(26):
    z=2+i*7+R_.uniform(-2,2); s=-1 if i%2 else 1; ad('BogTree',c(z)+s*(18+R_.random()*8),z,R_.random()*360,R_.uniform(.85,1.35),.04,-.5)
    ad('BogTree',c(z)-s*(34+R_.random()*22),z+4,R_.random()*360,R_.uniform(1.0,1.5),0,-.5)
for i in range(18): z=3+i*8; s=1 if i%2 else -1; ad(R_.choice(['ReedWall','ReedWall','BankStone']),c(z)+s*13.2,z,R_.random()*360,R_.uniform(.7,1.0),.015)
F=T((c(9)+.2,-9,5.0))@RZ(-90)@RZ(9)@RX(-7); char('Nyx_HD','Fly',5,F,.014); 
for x,z,y,a in((c(33)-3.4,33,3.4,70),(c(39)+1.5,39,3.4,-80)): add('RiverFish','Rapids',T((x,-z,y))@RZ(a)@RX(35)@K(1.5),.014)
char('Flex_HD','Ride',1,F@T((.08,0,-.33))@RZ(90)@K(.8),.010)
for x,y,r in((-90,-330,70),(10,-380,90),(110,-340,80),(-190,-330,80),(210,-350,90)): bpy.ops.mesh.primitive_uv_sphere_add(segments=48,ring_count=24,radius=r,location=(x,y,-r*.45)); bpy.context.object.data.materials.append(MATS.setdefault('hl',flat('hl','#8fbf9c')))
bpy.ops.mesh.primitive_uv_sphere_add(segments=64,ring_count=32,radius=26,location=(-60,-560,95)); bpy.context.object.data.materials.append(flat('sun','#fff6d8'))
for x,y,z,r in((60,-520,150,26),(85,-520,146,20),(38,-520,144,18),(-120,-520,190,22),(-145,-520,186,16),(130,-520,80,16),(150,-520,78,12)): bpy.ops.mesh.primitive_uv_sphere_add(segments=32,ring_count=16,radius=r,location=(x,y,z)); o=bpy.context.object; o.scale=(1.5,1,.5); o.data.materials.append(MATS.setdefault('cl',flat('cl','#fff0d6')))
shoot((c(9)+1.0,-1.6,7.4),(c(24)*.72,-30,3.9),64,'#ffd9a0',SM)
