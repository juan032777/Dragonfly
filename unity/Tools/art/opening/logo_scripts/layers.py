import bpy,bmesh,math,json,random,sys,numpy as np,time
from mathutils import Vector,Matrix
out,W,Hh,spp=sys.argv[1],*map(int,sys.argv[2:5]); only=sys.argv[5] if len(sys.argv)>5 else ''
bpy.ops.wm.read_factory_settings(use_empty=True); S=bpy.context.scene; random.seed(3); D='/tmp/gr/logo/'
P=lambda x,y,z=0:Vector(((x-504)/200,(531-y)/200,z)); H=np.load(D+'H.npz')      # 992 px picture -> about 5 units
def lin(c): c=c.lstrip('#'); return [((int(c[i:i+2],16)/255+.055)/1.055)**2.4 for i in(0,2,4)]+[1]
def pm(n,c,**k):
    m=bpy.data.materials.new(n); m.use_nodes=True; b=m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value=lin(c)
    for q,v in k.items(): b.inputs[q.replace('_',' ')].default_value=lin(v) if isinstance(v,str) else v
    return m
SET={'fire':(.30,.95,.35),'water':(.12,.42,1),'air':(.18,.30,1),'leaf':(.34,.30,.7),'rock':(.75,.10,.0)}     # roughness, own light, clear coat
for k,(ro,em,co) in SET.items():
    h=H['H_'+k]; ny,nx=h.shape; q=2; v=[P(i*q,j*q,float(h[j,i])) for j in range(ny) for i in range(nx)]
    import cv2; t=cv2.imread(D+f't_{k}.png',-1)[...,3]; t=cv2.dilate(t,np.ones((7,7),np.uint8))[::4,::4]>0; t=t[:ny,:nx]
    f=[(j*nx+i,(j+1)*nx+i,(j+1)*nx+i+1,j*nx+i+1) for j in range(ny-1) for i in range(nx-1) if t[j:j+2,i:i+2].any()]
    me=bpy.data.meshes.new(k); me.from_pydata(v,[],f); uv=me.uv_layers.new()
    L=np.zeros(len(me.loops),int); me.loops.foreach_get('vertex_index',L); U=np.empty(len(L)*2); U[0::2]=(L%nx+.0)/(nx-1)*((nx-1)*4/1984); U[1::2]=1-(L//nx)/(ny-1)*((ny-1)*4/2124); uv.data.foreach_set('uv',U)
    for p in me.polygons: p.use_smooth=True
    m=bpy.data.materials.new(k); m.use_nodes=True; n=m.node_tree; b=n.nodes['Principled BSDF']; tx=n.nodes.new('ShaderNodeTexImage'); tx.image=bpy.data.images.load(D+f't_{k}.png'); n.links.new(tx.outputs[0],b.inputs['Base Color']); n.links.new(tx.outputs[0],b.inputs['Emission Color']); n.links.new(tx.outputs[1],b.inputs['Alpha'])
    b.inputs['Emission Strength'].default_value=em; b.inputs['Roughness'].default_value=ro; b.inputs['Coat Weight'].default_value=co; b.inputs['Coat Roughness'].default_value=.08; me.materials.append(m); o=bpy.data.objects.new(k,me); S.collection.objects.link(o)
    o.location.z={'fire':.05,'water':0,'air':0,'leaf':.08,'rock':.0}[k]
T=json.load(open(D+'txt.json')); metal=pm('metal','#f6f8fc',Metallic=.55,Roughness=.2,Emission_Color='#dfe6f2',Emission_Strength=.34,Coat_Weight=.6); side=pm('side','#8d97a8',Metallic=1.0,Roughness=.3)
def grad(name,y0,y1):
    m=pm(name,'#ffffff',Metallic=.75,Roughness=.16,Coat_Weight=.5); n=m.node_tree; b=n.nodes['Principled BSDF']; g=n.nodes.new('ShaderNodeNewGeometry'); sp=n.nodes.new('ShaderNodeSeparateXYZ'); mr=n.nodes.new('ShaderNodeMapRange'); mr.inputs[1].default_value=y0; mr.inputs[2].default_value=y1; r=n.nodes.new('ShaderNodeValToRGB'); R=r.color_ramp
    R.elements[0].position=0; R.elements[0].color=lin('#a9b7cc'); R.elements[1].position=1; R.elements[1].color=lin('#ffffff')
    for p,c in ((.36,'#eef3fa'),(.47,'#8fa0b8'),(.53,'#c6d2e2'),(.75,'#f6f9fd')): e=R.elements.new(p); e.color=lin(c)
    n.links.new(g.outputs['Position'],sp.inputs[0]); n.links.new(sp.outputs[1],mr.inputs[0]); n.links.new(mr.outputs[0],r.inputs[0]); n.links.new(r.outputs[0],b.inputs['Base Color']); n.links.new(r.outputs[0],b.inputs['Emission Color']); b.inputs['Emission Strength'].default_value=.42; return m
GM={'e4':grad('m4',P(0,552)[1],P(0,300)[1]),'labs':grad('ml',P(0,1024)[1],P(0,908)[1])}
for k,dep,bev,z in (('e4',.16,.055,.12),('labs',.10,.034,.05)):
    cu=bpy.data.curves.new(k,'CURVE'); cu.dimensions='2D'; cu.fill_mode='BOTH'; cu.extrude=dep; cu.bevel_depth=bev; cu.bevel_resolution=3; cu.offset=-bev*.6
    for c in T[k]:
        s=cu.splines.new('POLY'); s.points.add(len(c)-1); s.use_cyclic_u=True
        for p,(x,y) in zip(s.points,c): p.co=(*P(x/2,y/2)[:2],0,1)
    cu.materials.append(GM[k]); o=bpy.data.objects.new(k,cu); S.collection.objects.link(o); o.location.z=z
def ball(x,y,z,r,m,sub=4,sc=(1,1,1),rough=0):
    bm=bmesh.new(); bmesh.ops.create_icosphere(bm,subdivisions=sub,radius=r); me=bpy.data.meshes.new('b'); bm.to_mesh(me); [setattr(p,'use_smooth',True) for p in me.polygons]; me.materials.append(m); o=bpy.data.objects.new('b',me); S.collection.objects.link(o); o.location=P(x,y,z); o.scale=sc; return o
glass=pm('glass','#2f9cff',Roughness=.05,Emission_Color='#1b78e6',Emission_Strength=.35,Coat_Weight=1.0); glassl=pm('glassl','#8fd8ff',Roughness=.05,Emission_Color='#4fb8ff',Emission_Strength=.6,Coat_Weight=1.0)
for x,y,r in ((876,208,37),(816,138,21),(630,80,10),(768,110,9),(900,270,8),(786,166,5),(838,172,5),(695,96,4),(934,232,4),(952,298,5),(926,350,4),(957,420,4),(868,152,4)): ball(x,y,.15,r/200,glass if r>12 else glassl)
def bub(m):
    n=m.node_tree; b=n.nodes['Principled BSDF']; lw=n.nodes.new('ShaderNodeLayerWeight'); lw.inputs[0].default_value=.35; r=n.nodes.new('ShaderNodeValToRGB'); r.color_ramp.elements[0].color=(.01,.10,.42,1); r.color_ramp.elements[1].color=(.35,.85,1,1); r.color_ramp.elements[1].position=.8; n.links.new(lw.outputs['Facing'],r.inputs[0]); n.links.new(r.outputs[0],b.inputs['Emission Color']); b.inputs['Emission Strength'].default_value=.9
bub(glass)
em1=pm('em','#ff7a2a',Emission_Color='#ff5a14',Emission_Strength=1.9); em2=pm('em2','#ffd27a',Emission_Color='#ff9a2e',Emission_Strength=2.6)
for x,y,r in ((458,76,10),(216,131,10),(157,196,9),(300,98,3.5),(84,274,4),(368,126,4),(400,77,2.5),(434,116,4),(574,64,4),(566,156,4),(564,173,3),(209,180,3),(330,130,3),(105,250,3),(180,110,3),(262,140,3.5),(490,46,3)): ball(x,y,.2,r/200,em1 if r>3.4 else em2,3)
air1=pm('a1','#dff1ff',Emission_Color='#7fc6ff',Emission_Strength=1.6)
for x,y,r in ((80,603,10),(445,840,11),(104,674,7),(233,777,6),(58,467,5),(71,565,3),(28,629,3),(524,828,5),(180,735,3),(492,845,3.5),(76,410,3),(541,846,3)): ball(x,y,.12,r/200,air1,3)
gl=pm('g1','#c8ff5a',Emission_Color='#a4f02a',Emission_Strength=2.4)
for x,y,r in ((908,674,9),(897,787,7),(603,858,4),(763,856,4),(937,609,3.5),(962,721,3.5),(714,868,3),(960,636,3),(928,690,5),(885,655,4),(800,828,4),(940,770,3)): ball(x,y,.14,r/200,gl,3)
def light(p,t,e,c,sx,sy=None):
    l=bpy.data.lights.new('a','AREA'); l.energy=e; l.color=lin(c)[:3]; l.size=sx
    if sy: l.shape='RECTANGLE'; l.size_y=sy
    o=bpy.data.objects.new('a',l); S.collection.objects.link(o); o.location=p; o.rotation_euler=(Vector(t)-Vector(p)).to_track_quat('-Z','Y').to_euler()
light((-3.5,5,5),(0,0,0),170,'#ffffff',4,1.6); light((4,3,4),(0,0,0),70,'#bcd8ff',2.5); light((0,-5.5,3.5),(0,-.5,0),60,'#ffe2c0',5,1); light((-5,-1,2),(0,0,0),45,'#ff9a50',1.5,4); light((5,-1,2),(0,0,0),45,'#8fff9a',1.5,4)
w=bpy.data.worlds.new('w'); S.world=w; w.use_nodes=True; n=w.node_tree; bg=n.nodes['Background']; g=n.nodes.new('ShaderNodeTexGradient'); tc=n.nodes.new('ShaderNodeTexCoord'); mp=n.nodes.new('ShaderNodeMapping'); mp.inputs['Rotation'].default_value=(0,0,math.radians(90)); r=n.nodes.new('ShaderNodeValToRGB'); mp.inputs['Location'].default_value=(.5,0,0)
r.color_ramp.elements[0].color=(.02,.03,.05,1); r.color_ramp.elements[0].position=.25; r.color_ramp.elements[1].color=(.75,.8,.9,1); r.color_ramp.elements[1].position=.8; e=r.color_ramp.elements.new(.5); e.color=(.28,.31,.38,1); n.links.new(tc.outputs['Generated'],mp.inputs[0]); n.links.new(mp.outputs[0],g.inputs[0]); n.links.new(g.outputs[0],r.inputs[0]); n.links.new(r.outputs[0],bg.inputs[0]); bg.inputs[1].default_value=.55
c=bpy.data.cameras.new('c'); o=bpy.data.objects.new('c',c); S.collection.objects.link(o); S.camera=o; o.location=(0,-.15,16); c.lens=50; c.sensor_fit='VERTICAL'; c.sensor_height=36; c.lens=36*16/5.75
lay=only; keep={'fire':['fire'],'water':['water'],'air':['air'],'leaf':['leaf'],'rock':['rock'],'e4':['e4'],'labs':['labs'],'balls':['b']}
if lay:
    for ob in S.objects:
        if ob.type in('MESH','CURVE'): ob.hide_render=not any(ob.name==q or ob.name.startswith(q+'.') for q in keep[lay])
S.render.engine='CYCLES'; S.cycles.samples=spp; S.cycles.use_denoising=True; S.cycles.max_bounces=6; S.cycles.transparent_max_bounces=16; S.render.resolution_x=W; S.render.resolution_y=Hh; S.render.film_transparent=True; S.view_settings.view_transform='Standard'; S.render.image_settings.file_format='PNG'; S.render.image_settings.color_depth='8'; S.render.filepath=out; bpy.ops.wm.save_as_mainfile(filepath=D+'logo.blend') if spp>60 else 0; t0=time.time(); bpy.ops.render.render(write_still=True); print('T',time.time()-t0)
