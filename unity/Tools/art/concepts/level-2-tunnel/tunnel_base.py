import sys,os,math,json; sys.path.insert(0,'/home/claude/dragonfly/unity/Tools/art')
import bpy, random, props_captain as Q; W=Q.W; from mathutils import Vector, Matrix, Euler
A='/home/claude/dragonfly/unity/Assets/FlexNyx/Art/'; which=sys.argv[1]; S=int(sys.argv[2]) if len(sys.argv)>2 else 32; K=float(sys.argv[3]) if len(sys.argv)>3 else .6
bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene; C=bpy.context.collection
def lin(c): return [max(0,v)**2.2 for v in c]+[1]
def char(n,clip,fr):
    before=set(bpy.data.objects); acts=set(bpy.data.actions); bpy.ops.import_scene.fbx(filepath=A+f'Characters/{n}.fbx'); new=set(bpy.data.objects)-before; tab={m['name']:m for m in json.load(open(A+'Characters/CharacterMaterials.json'))['materials']}
    arm=[o for o in new if o.type=='ARMATURE'][0]; me=[o for o in new if o.type=='MESH'][0]
    for m in me.data.materials:
        e=tab.get(m.name.split('.')[0]) or tab.get(m.name.split('.')[0].replace('_HD','')); b=m.node_tree.nodes.get('Principled BSDF')
        if e and b: b.inputs['Base Color'].default_value=lin(e['color']); b.inputs['Metallic'].default_value=min(.45,e['metallic']); b.inputs['Roughness'].default_value=1-e['smoothness']*.9; b.inputs['Emission Color'].default_value=lin(e['emission']); b.inputs['Emission Strength'].default_value=min(1.6,e['emissionStrength']); b.inputs['Alpha'].default_value=e['alpha']
    a=[a for a in bpy.data.actions if a not in acts and a.name.split('|')[-1].split('.')[0]==clip][0]; arm.animation_data_create(); arm.animation_data.action=a
    try: arm.animation_data.action_slot=a.slots[0]
    except Exception: pass
    return arm,me
def put(o,x,y,z,yaw=0,k=1,roll=0,pitch=0): e=bpy.data.objects.new('e',None); C.objects.link(e); e.location=W.uu(x,y,z); e.rotation_euler=Euler((math.radians(roll),math.radians(pitch),math.radians(yaw))); e.scale=(k,)*3; o.parent=e; return e
def obj(n,x,y,z,k=1,yaw=0): o=Q.make(n).obj(n); o.location=W.uu(x,y,z); o.scale=(k,)*3; o.rotation_euler=(0,0,math.radians(yaw)); return o
def flat(n,c,rough=.9,em=0): m=bpy.data.materials.new(n); m.use_nodes=True; b=m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value=W.hx(c)+[1]; b.inputs['Roughness'].default_value=rough; b.inputs['Emission Color'].default_value=W.hx(c)+[1]; b.inputs['Emission Strength'].default_value=em; return m
def sun(d,e,c): l=bpy.data.lights.new('s','SUN'); l.energy=e; l.color=W.hx(c); l.angle=.02; o=bpy.data.objects.new('s',l); C.objects.link(o); o.rotation_euler=(-W.uu(*d)).to_track_quat('-Z','Y').to_euler()
def sky(top,low,e):
    w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; n=w.node_tree; bg=n.nodes['Background']; g=n.nodes.new('ShaderNodeTexGradient'); mp=n.nodes.new('ShaderNodeMapping'); co=n.nodes.new('ShaderNodeTexCoord'); r=n.nodes.new('ShaderNodeValToRGB'); mp.inputs['Rotation'].default_value=(0,math.radians(90),0); n.links.new(co.outputs['Generated'],mp.inputs[0]); n.links.new(mp.outputs[0],g.inputs[0]); n.links.new(g.outputs[0],r.inputs[0]); n.links.new(r.outputs[0],bg.inputs[0]); r.color_ramp.elements[0].color=W.hx(low)+[1]; r.color_ramp.elements[1].color=W.hx(top)+[1]; r.color_ramp.elements[1].position=.75; bg.inputs[1].default_value=e
def cam(p,q,lens): c=bpy.data.cameras.new('c'); c.lens=lens; c.sensor_fit='VERTICAL'; o=bpy.data.objects.new('c',c); C.objects.link(o); o.location=W.uu(*p); o.rotation_euler=(W.uu(*q)-W.uu(*p)).to_track_quat('-Z','Y').to_euler(); sc.camera=o; c.clip_end=2000; return c
def pal(o):
    import numpy as np; from PIL import Image
    a=np.frombuffer(open(A+'../Resources/Realm/Palette.bytes','rb').read(),np.uint8); n=int((len(a)//4)**.5); Image.fromarray(a.reshape(n,n,4)[::-1,:,:3].copy()).resize((n*8,n*8),0).save('/tmp/pal.png'); m=bpy.data.materials.new('pal'); m.use_nodes=True; tx=m.node_tree.nodes.new('ShaderNodeTexImage'); tx.image=bpy.data.images.load('/tmp/pal.png'); tx.interpolation='Closest'; m.node_tree.links.new(tx.outputs[0],m.node_tree.nodes['Principled BSDF'].inputs['Base Color']); o.data.materials.clear(); o.data.materials.append(m)
def realm(n,x,y,z,k=1,yaw=0): bpy.ops.import_scene.fbx(filepath=A+f'Environments/Realm/{n}.fbx'); o=[q for q in bpy.context.selected_objects if q.type=='MESH'][0]; pal(o); e=bpy.data.objects.new('e',None); C.objects.link(e); e.location=W.uu(x,y,z); e.scale=(k,)*3; e.rotation_euler=(0,0,math.radians(yaw)); o.parent=e; return o
def rider(x,y,z,yaw,k=1,roll=0,pitch=0,clip='Fly',fr=6):
    na,_=char('Nyx',clip,fr); fa,_=char('Flex','Ride',fr); e=put(na,x,y,z,yaw,k,roll,pitch); s=bpy.data.objects.new('seat',None); C.objects.link(s); s.parent=e; s.location=SEAT; s.scale=(SK,)*3; s.rotation_euler=(0,0,math.radians(90)); fa.parent=s; sc.frame_set(fr); return e
SEAT=(0.08,0.0,-0.33); SK=0.8


rn=random.Random(5)
def ground(fn,x0,x1,z0,z1,n,cols):
    import bmesh; bm=bmesh.new(); G=[]
    for j in range(n+1): G.append([bm.verts.new(W.uu(x0+(x1-x0)*i/n+rn.uniform(-.3,.3),0,z0+(z1-z0)*j/n+rn.uniform(-.3,.3))) for i in range(n+1)])
    for r in G:
        for v in r: v.co.z=fn(v.co.x,v.co.y)
    ms=[flat('g%d'%i,c,r) for i,(c,r) in enumerate(cols)]
    for j in range(n):
        for i in range(n):
            q=(G[j][i],G[j][i+1],G[j+1][i+1],G[j+1][i])
            for t in ((q[0],q[1],q[2]),(q[0],q[2],q[3])): f=bm.faces.new(t); h=sum(v.co.z for v in t)/3; f.material_index=(rn.choice((0,1)) if h>.12 else rn.choice((2,3)))
    me=bpy.data.meshes.new('g'); bm.to_mesh(me); bm.free(); [me.materials.append(m) for m in ms]; o=bpy.data.objects.new('g',me); C.objects.link(o)
def rock(x,y,z,s,c=('#8b7a86','#74657a','#a08c92')):
    import bmesh; bm=bmesh.new(); bmesh.ops.create_icosphere(bm,subdivisions=2,radius=1); 
    for v in bm.verts: v.co*=rn.uniform(.82,1.16)
    me=bpy.data.meshes.new('r'); [f.__setattr__('material_index',rn.randrange(3)) for f in bm.faces]; bm.to_mesh(me); bm.free(); [me.materials.append(RM[i]) for i in range(3)]; o=bpy.data.objects.new('r',me); C.objects.link(o); o.location=W.uu(x,y,z); o.scale=(s[0],s[2],s[1]); o.rotation_euler=(0,0,rn.random()*6); return o
RM=[flat('rk%d'%i,c) for i,c in enumerate(('#8f7b83','#75657a','#a89299'))]
def sea(y,c='#22a9d6',r=.18,foam=True):
    bpy.ops.mesh.primitive_plane_add(size=1); o=bpy.context.object; o.scale=(900,900,1); o.location=W.uu(0,y,0); m=flat('sea%.1f'%y,c,r); o.data.materials.append(m); return o
FO=flat('foam','#f4fdff',.6,.25); DR=flat('drop','#f2fdff',.2,.3)
def ring(x,y,z,rx,rz,n=40,s=.35):
    for i in range(n): a=i/n*6.283; bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1,radius=s*rn.uniform(.5,1.2),location=W.uu(x+math.cos(a)*rx*rn.uniform(.94,1.08),y,z+math.sin(a)*rz*rn.uniform(.94,1.08))); o=bpy.context.object; o.scale=(1.3,1.0,.35); o.data.materials.append(FO)
def splash(x,y,z,n,s,up=2.0):
    for _ in range(n): a=rn.random()*6.28; d=rn.random()**.6*s; bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1,radius=rn.uniform(.05,.16)*s**.5,location=W.uu(x+math.cos(a)*d,y+rn.random()*up*s,z+math.sin(a)*d)); bpy.context.object.data.materials.append(DR)
def cliffs(z=34):
    for x,h,w in ((-40,17,12),(-27,12,9),(-54,23,14),(27,13,9),(40,19,12),(55,24,14),(-17,6,6),(17.5,7,6)): rock(x,h*.35,z+abs(x)*-.25+rn.uniform(-2,2),(w,h,w*.9)); rock(x+rn.uniform(-3,3),h*.95,z+abs(x)*-.25+3,(w*.7,h*.35,w*.6))
H,VV=1000,1500; F=5
if which=='test':
    H,VV=1100,1000; sky('#5fb5ea','#ffe9c9',1.0); sun((-.5,.8,-.8),4.2,'#fff0d2'); m=flat('fl','#e8cd9c'); bpy.ops.mesh.primitive_plane_add(size=400); bpy.context.object.data.materials.append(m); Q.captain((0,0,0),0,1.0); fa,_=char('Flex','Idle',4); put(fa,-5.4,0,-5.5,180,1.0); sc.frame_set(5); cam((-4,4.8,-24),(0,6.4,0),30)
elif which=='side':
    H,VV=1100,900; sky('#5fb5ea','#ffe9c9',1.0); sun((-.8,.8,-.5),4.2,'#fff0d2'); m=flat('fl','#e8cd9c'); bpy.ops.mesh.primitive_plane_add(size=400); bpy.context.object.data.materials.append(m); Q.captain((0,0,0),50,1.0); cam((0,6,-26),(0,6,0),30)
elif which=='tinyt':
    H,VV=900,900; sky('#5fb5ea','#ffe9c9',1.0); sun((-.5,.8,-.8),4.2,'#fff0d2'); m=flat('fl','#e8cd9c'); bpy.ops.mesh.primitive_plane_add(size=400); bpy.context.object.data.materials.append(m); Q.tiny((0,0,0),12); cam((-.2,1.1,-4.2),(0,.75,0),38)
sc.render.engine='CYCLES'; sc.cycles.samples=S; sc.cycles.use_denoising=True; sc.cycles.max_bounces=5; sc.render.resolution_x=H; sc.render.resolution_y=VV; sc.render.resolution_percentage=int(K*100); sc.view_settings.view_transform='Standard'; sc.render.filepath=f'/tmp/cp_{which}.png'; bpy.ops.render.render(write_still=True)
