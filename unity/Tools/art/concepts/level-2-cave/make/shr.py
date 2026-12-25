import sys,math,time,os; sys.path.insert(0,'/home/claude/dragonfly/unity/Tools/art'); os.environ['REALM_PNG']='1'
import bpy; from mathutils import Vector,Matrix
import props_ship as K; from props_realm import uu, PROPS, reset
S=None
def hx(h): h=h.lstrip('#'); return [((int(h[i:i+2],16)/255+.055)/1.055)**2.4 for i in(0,2,4)]
def start():
    global S; reset(); [bpy.data.objects.remove(o) for o in list(bpy.data.objects)]; S=bpy.context.scene; os.makedirs('/tmp/gr/shp',exist_ok=True); K.P.write_palette('/tmp/gr/shp')
    m=bpy.data.materials.new('Realm'); m.use_nodes=True; n=m.node_tree; b=n.nodes['Principled BSDF']; b.inputs['Roughness'].default_value=.5
    for f,s in (('Palette.png','Base Color'),('PaletteGlow.png','Emission Color')): t=n.nodes.new('ShaderNodeTexImage'); t.image=bpy.data.images.load('/tmp/gr/shp/'+f); t.interpolation='Closest'; n.links.new(t.outputs[0],b.inputs[s])
    b.inputs['Emission Strength'].default_value=GLOW
    return S
GLOW=1.45
def put(name,at=(0,0,0),yaw=0,scale=1,mat=None,seed=40):
    fn=K.SHIPS.get(name) or PROPS[name]; b=K.Ship(seed=seed); fn(b); import bmesh
    o=mesh(b,name); o.matrix_world=Matrix.Translation(uu(*at))@Matrix.Rotation(math.radians(-yaw),4,'Z')@Matrix.Scale(scale,4)
    if mat: o.data.materials.clear(); o.data.materials.append(mat)
    return o
def mesh(b,name):
    from props_realm import cell,CELLS
    me=bpy.data.meshes.new(name); me.from_pydata(b.v,[],[f[0] for f in b.f]); uv=me.uv_layers.new(name='UVMap')
    for p,(_,n,sh) in zip(me.polygons,b.f):
        x,y=cell(n,sh)
        for l in p.loop_indices: uv.data[l].uv=((x+.5)/CELLS,(y+.5)/CELLS)
    me.validate(); me.materials.append(bpy.data.materials['Realm']); o=bpy.data.objects.new(name,me); bpy.context.scene.collection.objects.link(o); print(name,sum(len(p.vertices)-2 for p in me.polygons)); return o
def area(p,t,e,c,s,shape=None): l=bpy.data.lights.new('a','AREA'); l.energy=e; l.color=hx(c); l.size=s; o=bpy.data.objects.new('a',l); o.visible_glossy=False; S.collection.objects.link(o); o.location=uu(*p); o.rotation_euler=(Vector(uu(*t))-Vector(uu(*p))).to_track_quat('-Z','Y').to_euler(); return o
def pt(p,e,c,r=.4): l=bpy.data.lights.new('p','POINT'); l.energy=e; l.color=hx(c); l.shadow_soft_size=r; o=bpy.data.objects.new('p',l); o.visible_glossy=False; S.collection.objects.link(o); o.location=uu(*p); return o
def world(c,k): w=bpy.data.worlds.new('w'); S.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(*hx(c),1); w.node_tree.nodes['Background'].inputs[1].default_value=k
def shoot(out,W,H,spp,cam,to,lens,film=True):
    c=bpy.data.cameras.new('c'); o=bpy.data.objects.new('c',c); S.collection.objects.link(o); S.camera=o; o.location=uu(*cam); o.rotation_euler=(Vector(uu(*to))-Vector(uu(*cam))).to_track_quat('-Z','Y').to_euler(); c.lens=lens; c.clip_end=2000
    S.render.engine='CYCLES'; S.cycles.samples=spp; S.cycles.use_denoising=True; S.cycles.max_bounces=5; S.render.resolution_x=W; S.render.resolution_y=H; S.render.film_transparent=film; S.view_settings.view_transform='Standard'; S.render.filepath=out; t=time.time(); bpy.ops.render.render(write_still=True); print('RENDER',time.time()-t)
def who(name,at,yaw=0,k=1.0):
    with bpy.data.libraries.load('/tmp/gr/shp/%s.blend'%name) as (a,b): b.objects=a.objects
    for o in b.objects: bpy.context.scene.collection.objects.link(o); o.matrix_world=Matrix.Translation(uu(*at))@Matrix.Rotation(math.radians(-yaw),4,'Z')@Matrix.Scale(k,4)
def flat(name,c,glow=0):
    m=bpy.data.materials.new(name); m.use_nodes=True; b=m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value=(*hx(c),1); b.inputs['Roughness'].default_value=.9
    if glow: b.inputs['Emission Color'].default_value=(*hx(c),1); b.inputs['Emission Strength'].default_value=glow
    return m
def moths(n,fn,seed=5,mat='Realm'):
    b=K.Ship(seed=seed); 
    for i in range(n): p,s=fn(b.rnd,i); b.tinymoth(p,(b.rnd.uniform(-1,1),b.rnd.uniform(-.2,1),b.rnd.uniform(-1,1)),s,b.rnd.uniform(0,6),b.rnd.choice(['mothlit','mothlit','mothw']))
    return mesh(b,'moths')
