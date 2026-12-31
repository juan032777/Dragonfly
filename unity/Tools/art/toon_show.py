# before / after pictures with the game's cartoon light
import bpy, sys, math, os; from mathutils import Vector as V, Matrix
out,W,H=sys.argv[1],int(sys.argv[2]),int(sys.argv[3]); MODE=sys.argv[4]
A,Rr=('/tmp/bl/a','/tmp/bl/r') if MODE=='old' else ('/tmp/bl/a2','/tmp/bl/r2')
SUN=V((-.45,-.55,.70)).normalized()
MATS={}; SHADE=(.60,.52,.70,1); LIT=(1.02,1,.96,1)
def pal(f):
    d=open(f'{Rr}/{f}Palette.bytes','rb').read(); return d
def lin(c): return ((c/255)/12.92 if c/255<=.04045 else ((c/255+.055)/1.055)**2.4)
def mat(p):
    if p in MATS: return MATS[p]
    big=p=='Realm'
    if big: d=open('/tmp/bl/r3/Palette.bytes','rb').read(); q='/tmp/bl/realm.ppm'; open(q,'wb').write(b'P6 32 32 255\n'+bytes(v for y in range(31,-1,-1) for x in range(32) for v in d[(y*32+x)*4:(y*32+x)*4+3]))
    else: d=pal(p); q=f'/tmp/bl/{p}_{MODE}.ppm'; open(q,'wb').write(b'P6 64 2 255\n'+bytes(v for r in range(2) for i in range(64) for v in d[i*4:i*4+3]))
    gd=bytes(64*4) if big else d[256:]; open(q[:-4]+'_g.ppm','wb').write(b'P6 64 2 255\n'+bytes(v for r in range(2) for i in range(64) for v in gd[i*4:i*4+3])); os.system(f'convert {q[:-4]}_g.ppm {q[:-4]}_g.png')
    os.system(f'convert {q} {q[:-4]}.png'); im=bpy.data.images.load(q[:-4]+'.png')
    m=bpy.data.materials.new(p); m.use_nodes=True; N=m.node_tree.nodes; L=m.node_tree.links; N.clear()
    uv=N.new('ShaderNodeUVMap'); t=N.new('ShaderNodeTexImage'); t.image=im; t.interpolation='Closest'; L.new(uv.outputs[0],t.inputs[0])
    g=N.new('ShaderNodeNewGeometry'); dt=N.new('ShaderNodeVectorMath'); dt.operation='DOT_PRODUCT'; dt.inputs[1].default_value=SUN; L.new(g.outputs['Normal'],dt.inputs[0])
    r=N.new('ShaderNodeMapRange'); r.inputs[1].default_value=.14; r.inputs[2].default_value=.18; L.new(dt.outputs['Value'],r.inputs[0])
    mx=N.new('ShaderNodeMix'); mx.data_type='RGBA'; mx.inputs[6].default_value=SHADE; mx.inputs[7].default_value=LIT; L.new(r.outputs[0],mx.inputs[0])
    mu=N.new('ShaderNodeMix'); mu.data_type='RGBA'; mu.blend_type='MULTIPLY'; mu.inputs[0].default_value=1; L.new(t.outputs[0],mu.inputs[6]); L.new(mx.outputs[2],mu.inputs[7])
    e=N.new('ShaderNodeEmission'); L.new(mu.outputs[2],e.inputs[0]); o=N.new('ShaderNodeOutputMaterial'); CULL=1; tp=N.new('ShaderNodeBsdfTransparent'); xx=N.new('ShaderNodeMixShader'); L.new(g.outputs['Backfacing'],xx.inputs[0]); L.new(e.outputs[0],xx.inputs[1]); L.new(tp.outputs[0],xx.inputs[2]); gl=N.new('ShaderNodeTexImage'); gl.image=bpy.data.images.load(q[:-4]+'_g.png'); gl.interpolation='Closest'; L.new(uv.outputs[0],gl.inputs[0]); ag=N.new('ShaderNodeMix'); ag.data_type='RGBA'; ag.blend_type='ADD'; ag.inputs[0].default_value=1; L.new(mu.outputs[2],ag.inputs[6]); L.new(gl.outputs[0],ag.inputs[7]); L.new(ag.outputs[2],e.inputs[0]); L.new(xx.outputs[0],o.inputs[0]); MATS[p]=m; return m
def ink():
    if 'ink' in MATS: return MATS['ink']
    m=bpy.data.materials.new('ink'); m.use_nodes=True; N=m.node_tree.nodes; L=m.node_tree.links; N.clear(); g=N.new('ShaderNodeNewGeometry'); e=N.new('ShaderNodeEmission'); e.inputs[0].default_value=(.012,.008,.03,1); t=N.new('ShaderNodeBsdfTransparent'); x=N.new('ShaderNodeMixShader'); L.new(g.outputs['Backfacing'],x.inputs[0]); L.new(e.outputs[0],x.inputs[1]); L.new(t.outputs[0],x.inputs[2]); o=N.new('ShaderNodeOutputMaterial'); L.new(x.outputs[0],o.inputs[0]); MATS['ink']=m; return m
def flat(name,c):
    m=bpy.data.materials.new(name); m.use_nodes=True; N=m.node_tree.nodes; L=m.node_tree.links; N.clear(); e=N.new('ShaderNodeEmission'); h=c.lstrip('#'); e.inputs[0].default_value=[lin(int(h[i:i+2],16)) for i in(0,2,4)]+[1]; o=N.new('ShaderNodeOutputMaterial'); L.new(e.outputs[0],o.inputs[0]); return m
def add(name,p,M_=Matrix(),line=.013):
    old=set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=f'{A}/{name}.fbx'); o=[q for q in bpy.data.objects if q not in old and q.type=='MESH'][0]
    o.matrix_world=M_@o.matrix_world; o.data.materials.clear(); o.data.materials.append(mat(p)); 
    if line: o.data.materials.append(ink()); s=o.modifiers.new('i','SOLIDIFY'); s.thickness=line/ max(1e-6,o.matrix_world.to_scale().x); s.offset=1; s.use_flip_normals=True; s.material_offset=1; s.use_rim=False
    return o
def shoot(eye,at,ang,bg='#a9d4f2',sm=16):
    s=bpy.context.scene; c=bpy.data.cameras.new('c'); o=bpy.data.objects.new('c',c); s.collection.objects.link(o); s.camera=o; o.location=eye; o.rotation_euler=(V(at)-V(eye)).to_track_quat('-Z','Y').to_euler(); c.angle=math.radians(ang); c.clip_end=2000
    w=bpy.data.worlds.new('w'); s.world=w; w.use_nodes=True; h=bg.lstrip('#'); w.node_tree.nodes['Background'].inputs[0].default_value=[lin(int(h[i:i+2],16)) for i in(0,2,4)]+[1]
    s.render.engine='CYCLES'; s.cycles.samples=sm; s.cycles.use_denoising=False; s.cycles.max_bounces=1; s.cycles.transparent_max_bounces=12; s.view_settings.view_transform='Standard'; s.render.resolution_x=W; s.render.resolution_y=H; s.render.filepath=out; bpy.ops.render.render(write_still=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
