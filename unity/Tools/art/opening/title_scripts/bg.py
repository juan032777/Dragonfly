import sys,random; sys.path.insert(0,'/tmp/gr'); from shr import *; import shr; from mathutils import noise; import bmesh
out,W,H,spp=sys.argv[1],*map(int,sys.argv[2:5]); start(); S=shr.S; random.seed(9)
LIB={}
def inst(n,at,yaw=0,k=1):
    if n not in LIB: LIB[n]=put(n,(0,-500,0),seed=11+len(LIB)).data
    o=bpy.data.objects.new('i',LIB[n]); S.collection.objects.link(o); o.matrix_world=Matrix.Translation(uu(*at))@Matrix.Rotation(math.radians(yaw),4,'Z')@Matrix.Scale(k,4); return o
def hill(x,z): return .9*noise.noise(Vector((x*.05,z*.05,0)))*min(1,max(0,(z-4)/14))+.1*noise.noise(Vector((x*.4,z*.4,0)))+max(0,abs(x)-3)*.10
bm=bmesh.new(); bmesh.ops.create_grid(bm,x_segments=200,y_segments=200,size=90)
for v in bm.verts: v.co.z=hill(-v.co.x,-v.co.y)
me=bpy.data.meshes.new('g'); bm.to_mesh(me); [me.materials.append(flat('g%d'%i,c)) for i,c in enumerate(('#3f8048','#3f8048'))]
for p in me.polygons: p.material_index=int(noise.noise(p.center*.2)>0); p.use_smooth=True
S.collection.objects.link(bpy.data.objects.new('g',me))
pa=lambda z:1.6*math.sin(z*.12)
vs,fs=[],[]
for i in range(170):
    z=-11+i*.25; c=pa(z); w=1.0+.18*noise.noise(Vector((z*.7,0,0))); w2=1.0+.18*noise.noise(Vector((z*.7,9,0)))
    for x in (c-w,c-w*.5,c,c+w2*.5,c+w2): vs.append(uu(x,hill(x,z)+.03+(.03 if abs(x-c)<.8 else 0),z))
    if i: fs+=[((i-1)*5+k,(i-1)*5+k+1,i*5+k+1,i*5+k) for k in range(4)]
me=bpy.data.meshes.new('path'); me.from_pydata(vs,[],fs); me.materials.append(flat('pa','#c09a6a')); [setattr(p,'use_smooth',True) for p in me.polygons]; S.collection.objects.link(bpy.data.objects.new('path',me))
for i in range(60):
    z=-10+i*.55; x=pa(z)+random.uniform(-.7,.7); r_=random.uniform(.14,.30); bmm=bmesh.new(); bmesh.ops.create_cone(bmm,cap_ends=True,segments=7,radius1=r_,radius2=r_*.86,depth=.09); mm=bpy.data.meshes.new('pv'); bmm.to_mesh(mm); mm.materials.append(flat('st','#8f8a92')); q=bpy.data.objects.new('pv',mm); S.collection.objects.link(q); q.location=uu(x,hill(x,z)+.08,z); q.rotation_euler.z=random.uniform(0,6)
for i in range(2600):
    z=random.uniform(-10.5,30); x=random.uniform(-9-z*.3,9+z*.3); inst('Grass',(x,hill(x,z)-.03,z),random.uniform(0,360),random.uniform(.5,1.2)) if abs(x-pa(z))>1.1 else None
for i in range(130):
    z=random.uniform(-9,24); x=random.uniform(-9,9); inst(random.choice(['Flowers','Fern','GlowCluster','GlowCluster','Fern']),(x,hill(x,z)-.03,z),random.uniform(0,360),random.uniform(.6,1.1)) if abs(x-pa(z))>1.5 else None
for x,z,k in((-8.5,9,1.25),(8.7,8,1.3),(-10,16,1.5),(10.5,17,1.5),(-13,25,1.7),(13,27,1.8)): inst(random.choice(['Oak','Pine','Oak']),(x,hill(x,z)-.4,z),random.uniform(0,360),k)
for i in range(110):
    z=random.uniform(30,75); x=random.uniform(-45,45); inst(random.choice(['Oak','Pine','Pine','MoonPurple','MoonBlue']),(x,hill(x,z)-.6,z),random.uniform(0,360),random.uniform(.9,1.6)) if abs(x)>4+z*.05 else None
for x,z,n in((-4.6,5,'ShroomCyan'),(5.0,7,'ShroomCyan'),(-6,13,'ShroomCyan')):
    try: inst(n,(x,hill(x,z)-.2,z),x*40,.45)
    except Exception as e: print('no',n)
b=K.Ship(seed=3); [b.egg((x,y,z),(q,q,q),'lamp',1,bias=1) for x,y,z,q in [(random.uniform(-9,9),random.uniform(.3,9),random.uniform(-2,22),random.uniform(.025,.06)) for _ in range(150)]]; mesh(b,'flies')
world('#5a5fb4',.8); area((-30,40,70),(0,0,10),90000,'#ffc98a',18); area((26,26,-14),(0,2,10),26000,'#9fb0ff',14); area((-14,9,-12),(0,1,3),2600,'#ffd9a8',6); pt((0,2.5,20),1500,'#ffcf7a',2); pt((-4.6,2.2,4),120,'#6ff0ff',.5); pt((5,2.4,6),120,'#6ff0ff',.5)
S.world.mist_settings.start=8; S.world.mist_settings.depth=75; S.view_layers[0].use_pass_mist=True; S.render.image_settings.file_format='PNG'
S.use_nodes=False; shoot(out,W,H,spp,(0,2.1,-12),(0,9.4,20),24)
# depth haze picture
import numpy as np
m=bpy.data.materials.new('z'); m.use_nodes=True; n=m.node_tree; n.nodes.clear(); cd=n.nodes.new('ShaderNodeCameraData'); mr=n.nodes.new('ShaderNodeMapRange'); mr.inputs[1].default_value=14; mr.inputs[2].default_value=85; e=n.nodes.new('ShaderNodeEmission'); o=n.nodes.new('ShaderNodeOutputMaterial'); n.links.new(cd.outputs['View Distance'],mr.inputs[0]); n.links.new(mr.outputs[0],e.inputs[0]); n.links.new(e.outputs[0],o.inputs[0]); S.view_layers[0].material_override=m; S.cycles.samples=4; S.cycles.use_denoising=False; S.view_settings.view_transform='Raw'; S.render.filepath=out.replace('.png','_z.png'); bpy.ops.render.render(write_still=True)
