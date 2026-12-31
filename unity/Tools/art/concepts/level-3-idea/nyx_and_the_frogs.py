import os
FR_=int(os.environ.get('FR','5')) if 'os' in globals() else 5
ZT=[.30,.26,.22,.18]
exec(open('/tmp/h3/heron.py').read().split("if __name__=='__main__'")[0])
# they fly toward the camera (+y), evening behind them
def fl(o,c): o.data.materials.append(MATS.setdefault(c,flat(c,c))); return o
bpy.ops.mesh.primitive_plane_add(size=1); w=bpy.context.object; w.scale=(3000,3000,1); w.location=(0,-1200,-7); fl(w,'#2f86b8')
def plane(x,y,z,sx,sy,c): bpy.ops.mesh.primitive_plane_add(size=1,location=(x,y,z)); o=bpy.context.object; o.scale=(sx,sy,1); return fl(o,c)
plane(0,-900,-6.95,3000,1000,'#5aa7c8')
for i in range(46):
    y=6-i*i*.42; ww=(1.2+i*.5)*R_.uniform(.6,1.2); plane(-26*(-y/520)*3.2+R_.uniform(-1,1)*(1+i*.18),y,-6.9+.001*i,ww*2,.16+i*.07,'#ffe2a6')
for i in range(80): y=9-R_.random()**1.6*170; plane(R_.uniform(-60,60)*(1-y/90),y,-6.88,R_.uniform(1,3.5)*(1-y/60),.09*(1-y/25),'#bfe6f0')
bpy.ops.mesh.primitive_uv_sphere_add(segments=64,ring_count=32,radius=56,location=(-150,-900,72)); fl(bpy.context.object,'#fff4cf')
bpy.ops.mesh.primitive_uv_sphere_add(segments=64,ring_count=32,radius=78,location=(-150,-930,72)); fl(bpy.context.object,'#ffd58c')
for x,y,z,r in((230,-900,250,46),(280,-900,238,34),(190,-900,236,30),(-330,-900,230,40),(-380,-900,220,28),(330,-900,96,28),(370,-900,92,20),(-40,-900,318,26),(0,-900,312,34)): bpy.ops.mesh.primitive_uv_sphere_add(segments=32,ring_count=16,radius=r,location=(x,y,z)); o=bpy.context.object; o.scale=(1.7,1,.42); fl(o,'#ffe6c4')
A_='/home/claude/dragonfly/unity/Assets/FlexNyx/Art/Environments/Realm/'; import shutil
[shutil.copy(A_+n+'.fbx',A+'/') for n in('RiverRock','RiverRock2','SeaArch','BankStone')]; shutil.copy('/home/claude/dragonfly/unity/Assets/FlexNyx/Resources/Realm/RapidsPalette.bytes',Rr+'/')
for n,x,y,a,k in(('RiverRock',-30,-22,20,1.5),('RiverRock2',-34,-40,80,2.4),('RiverRock',34,-60,140,3.0),('RiverRock2',-42,-70,40,3.0),('SeaArch',46,-120,20,1.5),('RiverRock',26,-70,10,2.0)): add(n,'Rapids',T((x,y,-7.2))@RZ(a)@K(k),.05*k)
HM=T((-6.2,-6.8,3.6))@RZ(-52)@RY(12)@RX(-7)@K(.82); heron(HM,24,22,.05)
F=T((1.7,.9,.9))@RZ(38)@RX(-10)@RY(-4); NK=F@K(1.12); no=char('Nyx_HD','Fly',FR_,NK,.014); char('Flex_HD','Ride',1,NK@T((.08,0,-.33))@RZ(90)@K(.8),.010)
inv=NK.inverted()@no.matrix_world; PV=[inv@v.co for v in no.data.vertices]
def top(x): c=[p.z for p in PV if abs(p.x-x)<.05 and abs(p.y)<.06]; return max(c) if c else 0
print('TOP',[(round(x*.1,1),round(top(x*.1),2)) for x in range(-30,10,2)])
G=[('#6cc04a',1.0),('#f2a33a',1.1),('#58b9d6',.95),('#e88bb0',1.05)]
for i,(c,q) in enumerate(G): x=-.95-.42*i; froglet(NK@T((x,.0,top(x)-.05))@RZ(-90)@RZ((40,62,30,54)[i])@K(.74*q),c,line=.012)
froglet(HM@T((0,3.05,2.68))@RX(-14)@T((0,1.75,-.12))@RZ(48)@K(1.7),'#8d6fe0',line=.014)
for i in range(16): a=R_.uniform(0,6.28); feather((-3.2+R_.uniform(-3,8),-3+R_.uniform(-6,3),R_.uniform(1,7)),(math.cos(a),.2,math.sin(a)),R_.uniform(.3,.55),.08,R_.choice([BB,BL,WH]),Matrix(),(0,1,0),.012,.01) if i<7 else None
shoot((1.2,10.4,1.0),(-1.55,0,2.25),50,'#ffcf96',SM)
