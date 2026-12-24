# Story opening storyboard: shared parts. Game axes (x right, y up, z forward), metres.
from shr import *; import shr, random, bmesh
from mathutils import noise
Q=lambda: bpy.context.scene.collection.objects
def mat(n,c,glow=0,rough=.45,metal=0,alpha=1):
    m=bpy.data.materials.new(n); m.use_nodes=True; b=m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value=(*hx(c),1); b.inputs['Roughness'].default_value=rough; b.inputs['Metallic'].default_value=metal
    if glow: b.inputs['Emission Color'].default_value=(*hx(c),1); b.inputs['Emission Strength'].default_value=glow
    if alpha<1: b.inputs['Alpha'].default_value=alpha
    return m
_m={}
def M(c,glow=0,rough=.45,metal=0,alpha=1):
    k=(c,glow,rough,metal,alpha)
    if k not in _m: _m[k]=mat('s%d'%len(_m),*k)
    return _m[k]
G=None
def link(o,smooth=True):
    Q().link(o)
    if smooth:
        for p in o.data.polygons: p.use_smooth=True
    if G is not None: o.parent=G
    return o
def group(at,yaw=0,k=1,pitch=0,roll=0):
    global G; e=bpy.data.objects.new('g',None); Q().link(e); e.matrix_world=Matrix.Translation(uu(*at))@Matrix.Rotation(math.radians(-yaw),4,'Z')@Matrix.Rotation(math.radians(pitch),4,'X')@Matrix.Rotation(math.radians(roll),4,'Y')@Matrix.Scale(k,4); G=e; return e
def end():
    global G; G=None
def bm_(fn,m,smooth=True):
    bm=bmesh.new(); fn(bm); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); me=bpy.data.meshes.new('m'); bm.to_mesh(me); bm.free(); me.materials.append(m); return link(bpy.data.objects.new('o',me),smooth)
def ball(c,s,m,rot=(0,0,0),seg=28,cut=None):
    s=s if isinstance(s,tuple) else (s,)*3
    def f(bm):
        bmesh.ops.create_uvsphere(bm,u_segments=seg,v_segments=seg//2,radius=1)
        if cut: bmesh.ops.bisect_plane(bm,geom=bm.verts[:]+bm.edges[:]+bm.faces[:],plane_co=(0,0,cut[0]),plane_no=(0,0,cut[1]),clear_outer=True)
        for v in bm.verts: v.co=Vector((v.co.x*s[0],v.co.y*s[2],v.co.z*s[1]))
    o=bm_(f,m); o.matrix_local=Matrix.Translation(uu(*c))@R3(rot); return o
def R3(r): return Matrix.Rotation(math.radians(-r[1]),4,'Z')@Matrix.Rotation(math.radians(r[0]),4,'X')@Matrix.Rotation(math.radians(r[2]),4,'Y')
def box(c,s,m,rot=(0,0,0),bev=.03):
    def f(bm):
        bmesh.ops.create_cube(bm,size=1); bmesh.ops.scale(bm,vec=(s[0],s[2],s[1]),verts=bm.verts)
        if bev: bmesh.ops.bevel(bm,geom=bm.edges[:],offset=min(bev,min(s)*.45),segments=2,affect='EDGES',profile=.6)
    o=bm_(f,m,False); o.matrix_local=Matrix.Translation(uu(*c))@R3(rot); return o
def tube(P,r,m,n=12):
    P=[Vector(uu(*p)) for p in P]; r=r if isinstance(r,(list,tuple)) else [r]*len(P)
    def f(bm):
        rings=[]; up=None
        for i,p in enumerate(P):
            t=(P[min(i+1,len(P)-1)]-P[max(i-1,0)]).normalized(); u=t.orthogonal().normalized() if up is None else (up-t*up.dot(t)).normalized(); up=u; w=t.cross(u)
            rings.append([bm.verts.new(p+(u*math.cos(a)+w*math.sin(a))*max(r[i],1e-4)) for a in [k*6.2832/n for k in range(n)]])
        for A,B in zip(rings,rings[1:]):
            for k in range(n): bm.faces.new((A[k],A[(k+1)%n],B[(k+1)%n],B[k]))
        bm.faces.new(rings[0]); bm.faces.new(rings[-1])
    return bm_(f,m)
def ring(c,R,r,m,rot=(0,0,0),n=40,a0=0,a1=360):
    pts=[(math.cos(math.radians(a0+(a1-a0)*k/n))*R,0,math.sin(math.radians(a0+(a1-a0)*k/n))*R) for k in range(n+1)]; o=tube(pts,r,m,10); o.matrix_local=Matrix.Translation(uu(*c))@R3(rot); return o
def gem(c,k,m,rot=(0,0,0)):
    def f(bm):
        n=6; top=bm.verts.new((0,0,1.25)); bot=bm.verts.new((0,0,-1.25)); r=[bm.verts.new((math.cos(i*6.2832/n)*.7,math.sin(i*6.2832/n)*.7,.28)) for i in range(n)]; s=[bm.verts.new((math.cos(i*6.2832/n)*.7,math.sin(i*6.2832/n)*.7,-.28)) for i in range(n)]
        for i in range(n): j=(i+1)%n; bm.faces.new((r[i],r[j],top)); bm.faces.new((s[j],s[i],bot)); bm.faces.new((r[i],s[i],s[j],r[j]))
    o=bm_(f,m,False); o.matrix_local=Matrix.Translation(uu(*c))@R3(rot)@Matrix.Scale(k,4); return o
LIGHTS=['#46e85a','#ff7a1e','#3fc8ff','#ffd83a','#a66bff']      # Earth, Fire, Ice, Water/Storm gold, Shadow
def gemmat(c,g=2.2): return M(c,g,.2)
def glowball(c,r,col,g=1.4):      # soft light round a gem: a see-through ball brighter in the middle
    m=bpy.data.materials.new('halo'); m.use_nodes=True; n=m.node_tree; n.nodes.clear(); L=n.links.new; o=n.nodes.new('ShaderNodeOutputMaterial'); mx=n.nodes.new('ShaderNodeAddShader'); t=n.nodes.new('ShaderNodeBsdfTransparent'); e=n.nodes.new('ShaderNodeEmission'); e.inputs[0].default_value=(*hx(col),1)
    lw=n.nodes.new('ShaderNodeLayerWeight'); lw.inputs[0].default_value=.5; s=n.nodes.new('ShaderNodeMath'); s.operation='SUBTRACT'; s.inputs[0].default_value=1; L(lw.outputs['Facing'],s.inputs[1]); p=n.nodes.new('ShaderNodeMath'); p.operation='POWER'; p.inputs[1].default_value=3; L(s.outputs[0],p.inputs[0]); q=n.nodes.new('ShaderNodeMath'); q.operation='MULTIPLY'; q.inputs[1].default_value=g; L(p.outputs[0],q.inputs[0]); L(q.outputs[0],e.inputs[1]); L(t.outputs[0],mx.inputs[0]); L(e.outputs[0],mx.inputs[1]); L(mx.outputs[0],o.inputs[0])
    b=ball(c,r,m,seg=40); b.visible_shadow=False; b.visible_diffuse=False; b.visible_glossy=False; return b
def W(name,at,yaw=0,k=1,pitch=0,roll=0,recol=None):
    with bpy.data.libraries.load('/tmp/gr/shp/%s.blend'%name) as (a,b): b.objects=a.objects
    T=Matrix.Translation(uu(*at))@Matrix.Rotation(math.radians(-yaw),4,'Z')@Matrix.Rotation(math.radians(pitch),4,'X')@Matrix.Rotation(math.radians(roll),4,'Y')@Matrix.Scale(k,4)
    for o in b.objects: Q().link(o); o.matrix_world=T
    o=b.objects[0]
    if recol:
        for i,m in enumerate(o.data.materials):
            key=m.name.split('.')[0].split('_')[1]
            if key in recol: q=m.copy(); s=q.node_tree.nodes['Principled BSDF']; c=(*hx(recol[key]),1); s.inputs['Base Color'].default_value=c; s.inputs['Emission Color'].default_value=c; o.data.materials[i]=q
    return o
def green():      # alien machines glow acid green
    for m in bpy.data.materials:
        if m.name.startswith(('Grey_glow','Env_xglow')): b=m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value=(*hx('#a4ff5e'),1); b.inputs['Emission Color'].default_value=(*hx('#62f02c'),1); b.inputs['Emission Strength'].default_value=1.6
def skyw(top,mid,low,k=1,stars=0):
    w=bpy.data.worlds.new('w'); shr.S.world=w; w.use_nodes=True; n=w.node_tree; L=n.links.new; bg=n.nodes['Background']; tc=n.nodes.new('ShaderNodeTexCoord'); sp=n.nodes.new('ShaderNodeSeparateXYZ'); r=n.nodes.new('ShaderNodeValToRGB'); mp=n.nodes.new('ShaderNodeMapRange'); mp.inputs[1].default_value=-.25; mp.inputs[2].default_value=.75
    L(tc.outputs['Generated'],sp.inputs[0]); L(sp.outputs[2],mp.inputs[0]); L(mp.outputs[0],r.inputs[0]); e=r.color_ramp.elements; e[0].position=.2; e[0].color=(*hx(low),1); e[1].position=.95; e[1].color=(*hx(top),1); x=e.new(.45); x.color=(*hx(mid),1); L(r.outputs[0],bg.inputs[0]); bg.inputs[1].default_value=k
def stars(n,seed=3,R=900,lo=-.1):
    r=random.Random(seed); ms=[M('#ffffff',2.4),M('#bcd4ff',1.8),M('#ffe9c0',1.8)]
    for i,m in enumerate(ms):
        def f(bm):
            for k in range(n//3):
                a=r.uniform(0,6.2832); z=r.uniform(lo,1); q=math.sqrt(max(0,1-z*z)); bmesh.ops.create_icosphere(bm,subdivisions=1,radius=r.choice([.7,.9,1.1,1.7]),matrix=Matrix.Translation((math.cos(a)*q*R,math.sin(a)*q*R,z*R)))
        o=bm_(f,m); o.visible_diffuse=False
def cloud(c,s,m,seed=0,n=9):
    r=random.Random(seed)
    for k in range(n): a=r.uniform(-1,1); ball((c[0]+a*s*1.3,c[1]+r.uniform(-.1,.22)*s*(1-abs(a)),c[2]+r.uniform(-.3,.3)*s),(s*r.uniform(.4,.6)*(1.15-abs(a)*.6),s*r.uniform(.22,.34)*(1.15-abs(a)*.6),s*.4),m,seg=20)
def inst(src,at,yaw,k,tilt=0): o=bpy.data.objects.new('i',src.data); Q().link(o); o.matrix_world=Matrix.Translation(uu(*at))@Matrix.Rotation(math.radians(yaw),4,'Z')@Matrix.Rotation(math.radians(tilt),4,'X')@Matrix.Scale(k,4); return o
def ground(c1='#24563a',c2='#2d6644',R=140,h=1.2,seed=0,flatr=6):
    bm=bmesh.new(); bmesh.ops.create_grid(bm,x_segments=130,y_segments=130,size=R)
    for v in bm.verts: r=math.hypot(v.co.x,v.co.y); v.co.z=min(1,max(0,(r-flatr)/20))*(h*noise.noise(v.co*.04+Vector((seed,0,0)))+.3*h*noise.noise(v.co*.2))
    me=bpy.data.meshes.new('g'); bm.to_mesh(me); me.materials.append(M(c1,0,.9)); me.materials.append(M(c2,0,.9))
    for p in me.polygons: p.material_index=noise.noise(p.center*.12)>.05
    o=bpy.data.objects.new('g',me); Q().link(o); return o
def lib(*n): return {x:put(x,(0,-900,0),seed=11+i) for i,x in enumerate(n)}
# ---------- new designs ----------
MOM=dict(dviolet='#0a3a5c',violet='#1286a8',lilac='#8fe6ea',dark='#041019',wing0='#ffd98a',wing1='#b8f0d0',wing2='#6fe0d8',wing3='#4fc4ea',wing4='#4a94f0',wing5='#7fb0ff',saddle='#12506a',saddle2='#1c7690',beetle='#1286a8')
KIDS=[dict(dviolet='#0f4a34',violet='#2ea86a',lilac='#b6f2c0',wing2='#8fe6a0',wing3='#5fd0a0',wing4='#3fb0a0',saddle='#1c6a44',saddle2='#2a8a58',beetle='#2ea86a'),dict(dviolet='#5c2a0a',violet='#e08a1e',lilac='#ffe0a0',wing2='#ffc060',wing3='#ffa850',wing4='#f08a50',saddle='#8a4a14',saddle2='#a8601e',beetle='#e08a1e'),dict(dviolet='#0a2a6c',violet='#2f6ae0',lilac='#b4d4ff',wing2='#7fb0ff',wing3='#5f94ff',wing4='#4a80f0',saddle='#1c3f8a',saddle2='#2a58a8',beetle='#2f6ae0')]
def egg(at,k=1,yaw=0,tilt=0,crack=False,glow=.0):
    group(at,yaw,k,tilt); shell=M('#6a4bd0',glow,.35); top=M('#8f6cf0',glow,.35); sp=M('#ffb23e',.7 if not glow else 1.6,.4)
    def f(bm):
        n,m=28,20
        R=[[bm.verts.new((math.cos(a*6.2832/n)*.62*math.sin(math.pi*j/m)*(1-.16*(1-2*j/m)),math.sin(a*6.2832/n)*.62*math.sin(math.pi*j/m)*(1-.16*(1-2*j/m)),-.84*math.cos(math.pi*(j/m))*1)) for a in range(n)] for j in range(1,m)]
        for v in [v for r in R for v in r]: v.co.x*=1-.16*v.co.z; v.co.y*=1-.16*v.co.z; v.co.z+=.78
        for A,B in zip(R,R[1:]): [bm.faces.new((A[i],A[(i+1)%n],B[(i+1)%n],B[i])) for i in range(n)]
        bm.faces.new(R[0]); bm.faces.new(R[-1])
    bm_(f,shell); r=random.Random(4)
    def sr(y): z=y-.78; return .62*math.sqrt(max(0,1-(z/.84)**2))*(1-.16*z)*.97
    for i in range(26):
        y=r.uniform(.12,1.4); a=r.uniform(0,6.28); s=r.uniform(.03,.075); q=sr(y); ball((math.cos(a)*q,y,math.sin(a)*q),(s,s,s),sp if i%3 else top,seg=12)
    end()
def flexship(at,yaw=0,k=1,pitch=0,roll=0,open_=False,fire=False,dead=False):
    """Flex's own ship, the Little Beetle: green shell, gold trim, horn on the nose, orange engines. Nose toward +z."""
    group(at,yaw,k,pitch,roll); g=M('#12843c',0,.25); dg=M('#0a4a26',0,.3); go=M('#e2a52a',0,.28,.5); bk=M('#15181e',0,.4); gl=M('#ffa030',2.2 if not dead else .3); gls=mat('glass','#ffd98a',.12,.05,0,.28)
    ball((0,1.05,0),(1.25,.72,2.55),dg); ball((0,1.02,.15),(1.36,.44,2.3),go,seg=40); ball((0,1.0,.15),(1.34,.40,2.36),dg,seg=40)
    for s in (-1,1):      # two shell halves over the back
        ball((s*.52,1.28,-.85),(.86,.80,1.75),g,rot=(6,s*9,0)); tube([(s*.1,2.02,.1),(s*.13,2.10,-.8),(s*.2,1.86,-1.9),(s*.3,1.25,-2.55)],[.03,.05,.05,.03],go)
        tube([(s*1.28,1.55,.35),(s*1.38,1.62,-.6),(s*1.2,1.45,-1.8)],[.02,.05,.02],go)
        # wings: short and swept
        P=[(s*1.0,1.0,.6),(s*3.0,.78,-.9),(s*3.15,.80,-1.7),(s*1.1,1.0,-1.3)]
        def f(bm):
            a=[bm.verts.new(Vector(uu(x,y+.10,z))) for x,y,z in P]; b=[bm.verts.new(Vector(uu(x,y-.06,z))) for x,y,z in P]; bm.faces.new(a); bm.faces.new(b); [bm.faces.new((a[i],a[(i+1)%4],b[(i+1)%4],b[i])) for i in range(4)]; bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bmesh.ops.bevel(bm,geom=bm.edges[:],offset=.04,segments=2,affect='EDGES')
        bm_(f,g,False); tube([(s*1.2,1.05,.55),(s*3.05,.83,-.92)],.055,go); tube([(s*3.06,.80,-.75),(s*3.1,.81,-1.95)],[.09,.09],go); ball((s*3.08,.80,-.7),(.11,.11,.16),gl)
        tube([(s*.62,.95,-2.0),(s*.62,.95,-2.75)],[.36,.30],bk,20); ring((s*.62,.95,-2.75),.31,.05,go,rot=(90,0,0)); ball((s*.62,.95,-2.74),(.26,.26,.08),gl)
        tube([(s*.7,.7,.9),(s*1.0,.3,1.0),(s*1.0,.04,1.05)],[.09,.07,.06],bk); ball((s*1.0,.05,1.08),(.2,.06,.28),go)
        ball((s*.62,1.02,2.02),(.16,.13,.14),gl); ring((s*.62,1.02,2.0),.17,.035,go,rot=(90,s*20,0))
    tube([(0,.6,-1.4),(0,.1,-1.7)],[.1,.06],bk); ball((0,.05,-1.7),(.2,.06,.28),go)
    tube([(0,1.35,2.15),(0,1.75,2.6),(0,2.3,2.72),(0,2.75,2.5)],[.20,.16,.10,.015],go,16)      # horn, like his helmet
    # cockpit
    ball((0,1.45,.75),(.62,.30,.95),bk); ring((0,1.60,.75),.66,.06,go,rot=(0,0,0)).scale=(1,1.45,1); box((0,1.75,.12),(.62,.75,.14),M('#5a3a1c',0,.7),rot=(-10,0,0),bev=.06)
    hood=group_child((0,1.62,-.2 if open_ else .75),(-58 if open_ else 0)); 
    o=ball((0,0,.9 if open_ else 0),(.62,.62,.95),gls,cut=(0,-1)); o.parent=hood; o.visible_shadow=False
    r=tube([(0,.0,1.85 if open_ else .95),(0,.35,1.7 if open_ else .8),(0,.60,.9 if open_ else 0),(0,.5,.3 if open_ else -.6),(0,0,-.05 if open_ else -.95)],.03,go); r.parent=hood
    end()
def group_child(c,pitch): e=bpy.data.objects.new('h',None); Q().link(e); e.parent=G; e.matrix_local=Matrix.Translation(uu(*c))@Matrix.Rotation(math.radians(pitch),4,'X'); return e
def rbox(c,s,m,bev,seg=5,rot=(0,0,0)):      # a soft box
    def f(bm):
        bmesh.ops.create_cube(bm,size=1); bmesh.ops.scale(bm,vec=(s[0],s[2],s[1]),verts=bm.verts); bmesh.ops.bevel(bm,geom=bm.edges[:],offset=bev,segments=seg,affect='EDGES',profile=.5)
    o=bm_(f,m); o.matrix_local=Matrix.Translation(uu(*c))@R3(rot); return o
def toast(c,k=1,rot=(0,0,0)):
    global G; old=G; e=bpy.data.objects.new('t',None); Q().link(e); e.parent=old; e.matrix_local=Matrix.Translation(uu(*c))@R3(rot)@Matrix.Scale(k,4); G=e
    cr=M('#a8642a',0,.8); br=M('#e8b468',0,.9)
    for w,m,t in((1,cr,.075),(.84,br,.095)): rbox((0,-.02,0),(.44*w,.40*w,t),m,.035,3); [ball((s*.125,.17*w,0),(.125*w,.095*w,t*.5),m) for s in(-1,1)]
    G=old
def bolt(at,yaw=0,k=1,roll=0,pop=0,wave=False,brave=False):
    """Bolt: an Earth toaster the Greys took, didn't understand, and wired up as a cleaning robot. Butter-yellow enamel, dents, one good eye and one that flickers,
    a brush skirt, a lever that is his arm on one side, a scrap arm with a mop on the other. Faces +z. pop: how far the toast is up."""
    group(at,yaw,k,0,roll); w=M('#f4c84a',0,.28,.05); cream=M('#fff1cf',0,.35); d=M('#5a626a',0,.45,.3); st=M('#c9d2d4',0,.2,.75); eye=M('#6ff0ff',2.4); dim=M('#2f7f8c',.6); bk=M('#12161b',0,.25); hot=M('#ff7a1e',2.2); gr=M('#7dff4a',1.8)
    rbox((0,.50,0),(.98,.62,.60),w,.17,6); rbox((0,.235,0),(1.02,.10,.64),st,.045,3); rbox((0,.785,0),(.84,.06,.46),st,.028,3)
    for z in(-.105,.105): rbox((0,.80,z),(.62,.05,.11),hot,.02,2)
    for z,q in((.105,1),(-.105,.55)): toast((0,.70+.34*pop*q,z),1.12,(0,0,5 if z>0 else -7))
    rbox((0,.52,.285),(.66,.36,.06),bk,.028,4)      # his face: a dark glass panel
    ball((-.15,.55,.315),(.10,.11,.03),eye); ball((.16,.545,.315),(.078,.088,.028),dim); ball((-.12,.59,.342),(.028,.028,.01),M('#ffffff',3)); 
    if brave: box((-.15,.675,.33),(.17,.028,.02),eye,rot=(0,0,-16),bev=.005); box((.16,.655,.33),(.15,.026,.02),eye,rot=(0,0,18),bev=.005); tube([(-.07,.41,.325),(0,.42,.33),(.07,.41,.325)],.012,eye)
    else: tube([(-.10,.42,.322),(-.04,.395,.33),(.04,.395,.33),(.10,.42,.322)],.012,eye)
    for x in(-.40,.40): ball((x,.40,.27),(.035,.035,.03),st)
    box((.30,.66,.302),(.15,.10,.012),d,rot=(0,0,-9),bev=.004); [ball((.30+dx,.66+dy,.31),.012,st,seg=8) for dx in(-.055,.055) for dy in(-.032,.032)]      # a patch over his dent
    rbox((.505,.52,0),(.05,.36,.10),bk,.02,2); y=.64 if not pop else .69; tube([(.50,y,0),(.62,y,0)],.028,d); rbox((.68,y,0),(.15,.085,.20),M('#e2543a',0,.35),.035,3)      # the lever
    ax=[(-.49,.50,.02),(-.66,.60,.06),(-.70,.86,.10)] if wave else [(-.49,.50,.02),(-.68,.40,.10),(-.72,.22,.18)]
    ball(ax[0],.06,d); tube(ax,[.036,.032,.028],d); ball(ax[1],.045,st)
    if wave: ball((-.70,.90,.10),.055,w); [ball((-.70+dx,1.0+dy,.10),(.03,.06,.03),w) for dx,dy in((-.052,-.01),(0,.015),(.052,-.01))]; ball((-.63,.92,.10),(.045,.026,.026),w)
    else: tube([(-.72,.24,.18),(-.72,.08,.22)],.018,M('#8a5a34',0,.7)); [tube([(-.72,.13,.22),(-.72+math.cos(a)*.10,.0,.24+math.sin(a)*.11)],[.03,.012],M('#a8ecd0',0,.9),5) for a in[j*.7 for j in range(9)]]
    tube([(-.30,.80,-.2),(-.32,1.02,-.24),(-.26,1.12,-.24)],.012,d); ball((-.26,1.13,-.24),.04,gr)      # the aliens' antenna, stuck on
    rr=random.Random(2)
    for i in range(64):
        a=i*6.2832/64; ex,ez=math.cos(a),math.sin(a); q=1/max(abs(ex)/.46,abs(ez)/.27); q=min(q,.5); tube([(ex*q,.20,ez*q),(ex*q*1.14,-.0+rr.uniform(0,.025),ez*q*1.16)],[.024,.009],M(['#7fd0b0','#a8ecd0'][i%2],0,.8),5)
    end()
def note(at,k,c,yaw=0,roll=0):
    group(at,yaw,k,0,roll); m=M(c,1.8); ball((0,0,0),(.16,.12,.06),m,rot=(0,0,20)); tube([(.14,.03,0),(.14,.62,0)],.022,m); tube([(.14,.62,0),(.26,.5,0),(.30,.34,0)],[.045,.04,.01],m); end()
def note2(at,k,c,yaw=0,roll=0):
    group(at,yaw,k,0,roll); m=M(c,1.8); [ball((x,0,0),(.15,.11,.06),m,rot=(0,0,20)) for x in(0,.42)]; [tube([(x+.13,.03,0),(x+.13,.6,0)],.022,m) for x in(0,.42)]; box((.34,.6,0),(.46,.09,.045),m,bev=.01); end()
