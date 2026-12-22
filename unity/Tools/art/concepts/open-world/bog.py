import bpy,bmesh,math,random,sys,numpy as np,time
from mathutils import Vector,noise,Matrix
mode,out,W,H,spp=sys.argv[1],sys.argv[2],int(sys.argv[3]),int(sys.argv[4]),int(sys.argv[5])
random.seed(4); bpy.ops.wm.read_factory_settings(use_empty=True); S=bpy.context.scene; col=S.collection
wake=mode=='wake'
def hx(h,a=1):
    h=h.lstrip('#'); c=[int(h[i:i+2],16)/255 for i in(0,2,4)]; return tuple(((x+.055)/1.055)**2.4 if x>.04045 else x/12.92 for x in c)+(a,)
def mat(n,c,r=.8,e=None,es=0,alpha=1,metal=0):
    m=bpy.data.materials.new(n); m.use_nodes=True; b=m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value=hx(c); b.inputs['Roughness'].default_value=r; b.inputs['Metallic'].default_value=metal; b.inputs['Alpha'].default_value=alpha
    if e: b.inputs['Emission Color'].default_value=hx(e); b.inputs['Emission Strength'].default_value=es
    return m
def obj(n,me,m=None,loc=(0,0,0),rot=(0,0,0),sc=1):
    o=bpy.data.objects.new(n,me); col.objects.link(o); o.location=loc; o.rotation_euler=rot; o.scale=(sc,)*3 if not hasattr(sc,'__len__') else sc
    if m and not me.materials: me.materials.append(m)
    return o
def bm_mesh(n,f,smooth=False):
    b=bmesh.new(); f(b); me=bpy.data.meshes.new(n); b.to_mesh(me); b.free()
    for p in me.polygons: p.use_smooth=smooth
    return me
def ico(n,r=1,sub=2,j=0,sq=(1,1,1),smooth=False):
    def f(b):
        bmesh.ops.create_icosphere(b,subdivisions=sub,radius=r)
        for v in b.verts:
            k=1+j*noise.noise(v.co*1.7/r+Vector((len(n),3,1))); v.co=Vector((v.co.x*sq[0],v.co.y*sq[1],v.co.z*sq[2]))*k
    return bm_mesh(n,f,smooth)
def cone(n,r1,r2,h,seg=8,smooth=False):
    def f(b): bmesh.ops.create_cone(b,cap_ends=True,segments=seg,radius1=r1,radius2=r2,depth=h); bmesh.ops.translate(b,verts=b.verts,vec=(0,0,h/2))
    return bm_mesh(n,f,smooth)
def cube(n,s):
    def f(b): bmesh.ops.create_cube(b,size=1); [setattr(v,'co',Vector((v.co.x*s[0],v.co.y*s[1],v.co.z*s[2]+s[2]/2))) for v in b.verts]
    return bm_mesh(n,f)
def tube(pts,rs,m,n='tube',res=6):
    cu=bpy.data.curves.new(n,'CURVE'); cu.dimensions='3D'; cu.bevel_depth=1; cu.bevel_resolution=res//2; cu.use_fill_caps=True; sp=cu.splines.new('NURBS'); sp.points.add(len(pts)-1); sp.use_endpoint_u=True; sp.order_u=3
    for p,q,r in zip(sp.points,pts,rs): p.co=(*q,1); p.radius=r
    o=bpy.data.objects.new(n,cu); col.objects.link(o); cu.materials.append(m); return o
# ---------- land (1 unit = 50 m) ----------
P=dict(tree=(0,0),land=(-.9,-4.45),hollow=(-4.0,-1.2),heights=(-2.7,3.3),keep=(3.05,3.0),ruins=(4.25,-.7),drown=(2.45,-3.5),beach=(-3.75,-3.75),cove=(4.55,-3.05),log=(1.95,1.62),anc=(.35,3.3),river=(-1.55,1.95))
sm=lambda a,b,x:(lambda t:t*t*(3-2*t))(max(0,min(1,(x-a)/(b-a))))
dd=lambda x,y,k:math.hypot(x-P[k][0],y-P[k][1])
def ht(x,y):
    r=math.hypot(x,y); a=math.atan2(y,x); n=noise.noise(Vector((x*.9,y*.9,0))); n2=noise.noise(Vector((x*2.6,y*2.6,5))); n3=noise.noise(Vector((x*7,y*7,9)))
    h=.10+.13*n+.07*n2+.015*n3
    h+=sm(4.5,5.4,r)*(.55+.45*noise.noise(Vector((math.cos(a)*2.2,math.sin(a)*2.2,2)))+.25*n2)*(1-.8*sm(1.7,.6,dd(x,y,'land')))
    h+=2.15*(sm(1.65,1.25,dd(x,y,'heights'))*.42+sm(1.18,.88,dd(x,y,'heights')+.12*n2)*.33+sm(.72,.45,dd(x,y,'heights')+.1*n2)*.25)*(1+.05*n3)
    h+=1.15*sm(1.45,.35,dd(x,y,'hollow')+.15*n2)*(1+.2*n2)
    h=h*(1-sm(1.5,1.1,dd(x,y,'keep')))+sm(1.5,1.1,dd(x,y,'keep'))*(.50+.03*n2)
    k=sm(1.35,.95,dd(x,y,'ruins')); h=h*(1-k)+k*(.07+.02*n3)
    k=sm(1.0,.55,dd(x,y,'land')); h=h*(1-k)+k*.16
    k=sm(2.25,1.75,r); h=h*(1-k)+k*(-.35)
    k=sm(1.25,.75,dd(x,y,'drown')); h=h*(1-k)+k*(-.55)
    h=min(h,.05+.9*max(0,1-sm(1.5,.75,dd(x,y,'beach')))) if dd(x,y,'beach')<1.5 else h
    h=min(h,.05+.9*max(0,1-sm(1.15,.55,dd(x,y,'cove')))) if dd(x,y,'cove')<1.15 else h
    k=sm(.62,.25,math.hypot(x-4.75,y+3.35)); h=h*(1-k)-.4*k
    # river from the heights to the lake, and lake to the drowned forest
    for (x0,y0),(x1,y1),w in(((-2.1,2.25),(-1.0,1.35),.36),((1.1,-1.5),(2.2,-2.9),.26),((1.8,-.2),(3.4,-.6),.16),((-1.8,-.5),(-3.0,-1.0),.15)):
        L2=(x1-x0)**2+(y1-y0)**2; t=max(0,min(1,((x-x0)*(x1-x0)+(y-y0)*(y1-y0))/L2)); dx=math.hypot(x-x0-t*(x1-x0)+.12*n2,y-y0-t*(y1-y0)+.12*n); k=sm(w*1.9,w*.8,dx); h=h*(1-k)+k*(-.16)
    e=sm(5.55,6.25,r+.22*n+.1*n2); return h*(1-e)-.75*e
N=420; R=6.7; vs=[];fs=[];cs=[]
g=[-R+2*R*i/(N-1) for i in range(N)]; HH=np.array([[ht(x,y) for x in g] for y in g])
gx,gy=np.gradient(HH,g[1]-g[0]); sl=np.hypot(gx,gy)
C=lambda h:np.array(hx(h)[:3])
grass,grass2,moss,sand,rock,mud,deep,flag=C('#5fae3c'),C('#86c24a'),C('#3f7f35'),C('#e2cd8c'),C('#8d8577'),C('#5b5a34'),C('#1d5c58'),C('#b9b3a0')
for j in range(N):
    for i in range(N):
        x,y,h=g[i],g[j],HH[j,i]; vs.append((x,y,h)); q=.5+.5*noise.noise(Vector((x*1.5,y*1.5,8))); c=grass*(1-q)+grass2*q
        r=math.hypot(x,y); bog=sm(4.6,3.2,r); c=c*(1-.55*bog)+moss*.55*bog
        k=sm(.09,.02,h); c=c*(1-k)+(sand if r>5 else mud)*k; k=sm(-.02,-.3,h); c=c*(1-k)+deep*k
        k=sm(1.0,1.9,sl[j,i]); c=c*(1-k)+rock*(.75+.5*q)*k
        k=sm(1.1,.8,dd(x,y,'ruins'))*.5*(noise.noise(Vector((x*5,y*5,3)))>-.1); c=c*(1-k)+flag*k
        k=sm(1.3,1.0,dd(x,y,'keep'))*.55; c=c*(1-k)+C('#6b5a4a')*k
        k=max(sm(1.35,.95,dd(x,y,'beach')),sm(1.0,.7,dd(x,y,'cove')))*(h>-.1); c=c*(1-k)+sand*k
        k=sm(1.9,1.3,dd(x,y,'ruins'))*.45*(1-sm(1.1,.8,dd(x,y,'ruins'))); c=c*(1-k)+C('#7a62b8')*k
        # paths from the landing
        for a,b in(('land','tree'),('land','hollow'),('land','drown'),('hollow','heights'),('ruins','keep'),('drown','ruins'),('land','beach'),('ruins','cove')):
            ax,ay=P[a];bx,by=P[b]; L2=(bx-ax)**2+(by-ay)**2; t=((x-ax)*(bx-ax)+(y-ay)*(by-ay))/L2
            if 0<t<1:
                wv=.35*math.sin(t*9+len(a+b)); dx=abs((x-ax)*(by-ay)-(y-ay)*(bx-ax))/math.sqrt(L2); sgn=((x-ax)*(by-ay)-(y-ay)*(bx-ax))/math.sqrt(L2)-wv*math.sin(math.pi*t)
                k=sm(.085,.05,abs(sgn))*(h>.03); c=c*(1-k*.8)+C('#cdb27a')*k*.8
        cs.append((*c,1))
for j in range(N-1):
    for i in range(N-1):
        if min(HH[j,i],HH[j+1,i+1])>-.74: a=j*N+i; fs.append((a,a+1,a+N+1,a+N))
me=bpy.data.meshes.new('land'); me.from_pydata(vs,[],fs); ca=me.color_attributes.new('c','FLOAT_COLOR','POINT'); ca.data.foreach_set('color',np.array(cs).ravel())
for p in me.polygons: p.use_smooth=True
m=mat('land','#ffffff',.95); nt=m.node_tree; a=nt.nodes.new('ShaderNodeVertexColor'); a.layer_name='c'; nt.links.new(a.outputs[0],nt.nodes['Principled BSDF'].inputs[0]); obj('land',me,m)
# water
wm=mat('water','#2f9c96' if mode in('map','top') else '#2a8d92',.06,alpha=.72); b=wm.node_tree.nodes['Principled BSDF']; nz=wm.node_tree.nodes.new('ShaderNodeTexNoise'); nz.inputs['Scale'].default_value=9 if mode in('map','top') else 16; bu=wm.node_tree.nodes.new('ShaderNodeBump'); bu.inputs['Strength'].default_value=.12; bu.inputs['Distance'].default_value=.05; wm.node_tree.links.new(nz.outputs[0],bu.inputs['Height']); wm.node_tree.links.new(bu.outputs[0],b.inputs['Normal'])
wl=-.0
obj('water',bm_mesh('water',lambda b:bmesh.ops.create_circle(b,cap_ends=True,segments=96,radius=60)),wm,(0,0,wl))
gh=lambda x,y:ht(x,y)
# ---------- plants ----------
bark=mat('bark','#6a4a30'); dbark=mat('dbark','#8b8274'); L=[mat('l%d'%i,c) for i,c in enumerate(('#2f7d35','#4c9a3a','#77b43f','#2a6a4a'))]; lily=mat('lily','#58b84c'); pink=mat('pink','#ff9ccf',.5,'#ff7cc0',.5); stone=mat('stone','#b8b1a0'); mstone=mat('mstone','#8d947c'); wood=mat('wood','#93683c'); thorn=mat('thorn','#4a2f4f'); 
def protree(i):
    trunk=cone('tr%d'%i,.05,.03,.45,6); trunk.materials.append(bark); parts=[(trunk,(0,0,0),1)]
    b=bmesh.new(); b.from_mesh(trunk); 
    def add(me,loc,s,mi):
        t=bmesh.new(); t.from_mesh(me); t.transform(Matrix.Translation(loc)@Matrix.Scale(s,4)); tm=bpy.data.meshes.new('t'); t.to_mesh(tm); t.free(); nf=len(b.faces); b.from_mesh(tm); b.faces.ensure_lookup_table()
        for f in b.faces[nf:]: f.material_index=mi
    if i%2==0:
        for k in range(5): add(ico('bl%d%d'%(i,k),.2,2,.5),(random.uniform(-.13,.13),random.uniform(-.13,.13),.45+random.uniform(0,.22)),random.uniform(.7,1.1),1)
    else:
        for k in range(4): add(cone('pc%d%d'%(i,k),.24-.045*k,.03,.26,8),(0,0,.18+.15*k),1,1)
    me=bpy.data.meshes.new('tree%d'%i); b.to_mesh(me); b.free(); me.materials.append(bark); me.materials.append(L[i%4]); return me
T=[protree(i) for i in range(8)]
CAM=dict(map=(0,-99),top=(0,-99),wake=(1.0,-4.9),hud=(-.55,-5.6))[mode]; CX=lambda y:CAM[0]*min(1,max(0,(-y)/6))
def onpath(x,y):
    for a,b in(('land','tree'),('land','hollow'),('land','drown'),('hollow','heights'),('ruins','keep'),('drown','ruins'),('land','beach'),('ruins','cove')):
        ax,ay=P[a];bx,by=P[b]; L2=(bx-ax)**2+(by-ay)**2; t=((x-ax)*(bx-ax)+(y-ay)*(by-ay))/L2
        if 0<t<1 and abs(((x-ax)*(by-ay)-(y-ay)*(bx-ax))/math.sqrt(L2)-.35*math.sin(t*9+len(a+b))*math.sin(math.pi*t))<.24: return True
    return False
def recol(src,c,n):
    me=src.copy(); me.name=n; me.materials[1]=mat(n,c,.7,c,.12); return me
TE=[recol(T[i],c,'te%d'%i) for i,c in enumerate(('#8f6be0','#5f86e8','#b77be8','#4fb3c8'))]; TA=[recol(T[i],c,'ta%d'%i) for i,c in enumerate(('#c98a2e','#a9b23a','#d9a53c','#8c7a2c'))]
near=lambda x,y,ks,r:any(dd(x,y,k)<r for k in ks)
cnt=0
while cnt<(900 if mode in('map','top') else 1000):
    x,y=random.uniform(-6,6),random.uniform(-6,6); h=gh(x,y); r=math.hypot(x,y)
    if h<.07 or r>5.75 or near(x,y,('land',),.75) or dd(x,y,'ruins')<1.0 or dd(x,y,'keep')<1.35 or dd(x,y,'hollow')<.55: continue
    dens=.25+.75*(noise.noise(Vector((x*.8,y*.8,20)))>-.05); dens=1 if dd(x,y,'heights')<1.8 else dens
    if random.random()>dens: continue
    if abs(gh(x+.05,y)-h)+abs(gh(x,y+.05)-h)>.12: continue
    if dd(x,y,'beach')<1.25 or dd(x,y,'cove')<.95 or (abs(x-2.0)<.55 and -1.6<y-1.62<1.0) or dd(x,y,'river')<.85 or onpath(x,y) or (dd(x,y,'drown')<1.55 and y<P['drown'][1]+.4) or (dd(x,y,'hollow')<1.5 and y<P['hollow'][1]+.2) or (dd(x,y,'land')<1.05) or (dd(x,y,'ruins')<1.35 and y<0): continue
    if mode not in('map','top') and ((abs(x-CX(y))<.95 and y<-1.2) or math.hypot(x-CAM[0],y-CAM[1])<1.5): continue
    s=random.uniform(.42,.80)*(1.35 if dd(x,y,'heights')<1.7 else 1); _en=dd(x,y,'ruins')<1.95; _an=abs(x-.35)<1.5 and y>2.5; obj('tree',(TE if _en else TA if _an and random.random()<.55 else T)[random.randrange(8)%4 if _en or _an else random.randrange(8)],None,(x,y,h-.03),(random.uniform(-.06,.06),random.uniform(-.06,.06),random.uniform(0,6.3)),s); cnt+=1
pad=bm_mesh('pad',lambda b:bmesh.ops.create_circle(b,cap_ends=True,segments=14,radius=.085)); 
cnt=0
while cnt<330:
    x,y=random.uniform(-5,5),random.uniform(-5,5); h=gh(x,y)
    if h>-.03 or math.hypot(x,y)>4.7 or math.hypot(x,y)<1.45: continue
    if noise.noise(Vector((x*1.6,y*1.6,30)))<-.05: continue
    obj('pad',pad,lily,(x,y,.012),(0,0,random.uniform(0,6)),random.uniform(.5,1.5)); cnt+=1
    if random.random()<.2: obj('fl',ico('flw',.035,1,.3),pink,(x,y,.03))
rk=[ico('rk%d'%i,.12,2,.7) for i in range(4)]
for _ in range(170):
    x,y=random.uniform(-6,6),random.uniform(-6,6); h=gh(x,y)
    if -.2<h and math.hypot(x,y)<5.9: obj('rock',rk[_%4],mstone,(x,y,h),(random.random()*6,random.random()*6,0),random.uniform(.3,1.2))
# ---------- the Moon Tree on Old Mossback ----------
zr=.55 if wake else -.10
shell=ico('shell',1,5,0,(1.35,1.5,.62),True); sm_=mat('shellm','#ffffff',.9); nt=sm_.node_tree; b=nt.nodes['Principled BSDF']; v=nt.nodes.new('ShaderNodeTexVoronoi'); v.feature='DISTANCE_TO_EDGE'; v.inputs['Scale'].default_value=1.75; tc=nt.nodes.new('ShaderNodeTexCoord'); cr=nt.nodes.new('ShaderNodeValToRGB'); nt.links.new(tc.outputs['Object'],v.inputs['Vector']); nt.links.new(v.outputs[0],cr.inputs[0]); nt.links.new(cr.outputs[0],b.inputs[0]); e=cr.color_ramp.elements; e[0].color=hx('#4b3d2a'); e[0].position=.02; e[1].color=hx('#5d9a3f'); e[1].position=.16
bp=nt.nodes.new('ShaderNodeBump'); bp.inputs['Strength'].default_value=1; bp.inputs['Distance'].default_value=.12; nt.links.new(cr.outputs[0],bp.inputs['Height']); nt.links.new(bp.outputs[0],b.inputs['Normal'])
if wake: v2=nt.nodes.new('ShaderNodeMapRange'); v2.inputs[1].default_value=.0; v2.inputs[2].default_value=.05; v2.inputs[3].default_value=1.6; v2.inputs[4].default_value=0; nt.links.new(v.outputs[0],v2.inputs[0]); nt.links.new(v2.outputs[0],b.inputs['Emission Strength']); b.inputs['Emission Color'].default_value=hx('#7dffb0')
obj('shell',shell,sm_,(0,0,zr)); skin=mat('skin','#7c8a5a',.85); nt=skin.node_tree; vv=nt.nodes.new('ShaderNodeTexVoronoi'); vv.inputs['Scale'].default_value=9; bb=nt.nodes.new('ShaderNodeBump'); bb.inputs['Strength'].default_value=.6; bb.inputs['Distance'].default_value=.04; nt.links.new(vv.outputs[0],bb.inputs['Height']); nt.links.new(bb.outputs[0],nt.nodes['Principled BSDF'].inputs['Normal'])
if not wake: obj('rim',ico('rim',1,4,0,(1.5,1.66,.17) if not wake else (1.42,1.57,.10),True),skin if not wake else mat('rimm','#4b3d2a'),(0,0,zr+.02))
hz=zr+(.62 if wake else .06); hy=-2.25 if wake else -2.05
obj('head',ico('head',.42,4,.10,(.82,1.12,.72),True),skin,(0,hy,hz)); obj('snout',ico('snout',.28,4,.1,(.95,1.0,.62),True),skin,(0,hy-.33,hz-.06))
tube([(0,-1.2,zr),(0,-1.65,zr+(.12 if wake else 0)),(0,hy+.1,hz-.05)],[.34,.31,.29],skin)
obj('brow',ico('brow',.3,2,.4,(1,1.0,.35)),L[1],(0,hy+.10,hz+.25))
for s in(-1,1):
    if wake: obj('eye',ico('eye',.075,3,0,(1,1,1),True),mat('eye','#ffb020',.2,'#ffa51e',2.2),(s*.245,hy-.26,hz+.10)); obj('pup',ico('pup',.036,2,0,(1,1,1.5),True),mat('pup','#120c06',.2),(s*.285,hy-.312,hz+.105)); tube([(s*.30,hy-.05,hz+.17),(s*.33,hy-.24,hz+.21),(s*.23,hy-.38,hz+.15)],[.03,.045,.025],skin); tube([(0,hy-.640,hz-.10),(s*.10,hy-.632,hz-.10),(s*.20,hy-.56,hz-.09),(s*.285,hy-.40,hz-.065),(s*.335,hy-.22,hz-.02),(s*.35,hy-.12,hz+.03)],[.016,.018,.020,.020,.018,.006],mat('mth','#2b2a18')); obj('nos',ico('nos',.018,2),mat('ns','#2b2a18'),(s*.06,hy-.595,hz+.01))
    else: tube([(s*.29,hy-.05,hz+.12),(s*.31,hy-.17,hz+.06),(s*.25,hy-.29,hz+.10)],[.014,.02,.012],mat('lid','#3c4229'))
    for y,l in((-.95,.95),(1.0,.7)): obj('flip',ico('flip',.5,3,.1,(1.0*l+.2,.48,.16),True),skin,(s*(1.65 if not wake else 1.45),y,zr-(.05 if not wake else .32)),(0,s*(.12 if not wake else .62),s*(-.45 if y<0 else .5)))
for i in range(60):
    a=random.uniform(0,6.28); q=random.uniform(.35,.92); x,y=math.cos(a)*q*1.3,math.sin(a)*q*1.45
    z=zr+.62*math.sqrt(max(0,1-(x/1.35)**2-(y/1.5)**2)); obj('st',T[i%8],None,(x,y,z-.02),(0,0,a),random.uniform(.32,.6))
tz=zr+.55; mb=mat('mbark','#d9d2c4' if not wake else '#f3ead2',.7,*(('#ffe9b0',.35) if wake else ())); ml=mat('mleaf','#b9c6d8' if not wake else '#ffe08a',.6,'#9fb7e6' if not wake else '#ffb83a',.10 if not wake else .42)
tube([(0,0,tz-.1),(.05,.02,tz+.4),(-.06,0,tz+.95),(.02,0,tz+1.35)],[.24,.15,.13,.08],mb)
for i in range(6): a=i*1.047; tube([(0,0,tz+.12),(math.cos(a)*.22,math.sin(a)*.22,tz+.03),(math.cos(a)*.5,math.sin(a)*.5,tz-.10)],[.10,.06,.02],mb)
lf=[ico('mlf%d'%i,.23,2,.5) for i in range(4)]
for i in range(15):
    a=i*2.4; r=.25+.55*((i*7)%15)/15; z=tz+1.05+.55*(1-r)+random.uniform(-.08,.15); p=(math.cos(a)*r,math.sin(a)*r,z); tube([(0,0,tz+.7+.03*i%3*.1),(p[0]*.5,p[1]*.5,z-.18),p],[.05,.035,.015],mb); obj('ml',lf[i%4],ml,p,(0,0,a),random.uniform(.85,1.35))
gem=[('#7dff6a'),('#ff9a3c'),('#5ac8ff'),('#d78bff'),('#fff3b0')]
for i,g_ in enumerate(gem):      # five sockets / lights
    a=-math.pi/2+i*1.2566; p=(math.cos(a)*.62,math.sin(a)*.62,tz+.10+(.9 if wake else 0)); 
    if wake: obj('lt',ico('lt',.075,3,0,(1,1,1),True),mat('lt%d'%i,g_,.3,g_,1.6),p); ld=bpy.data.lights.new('l','POINT'); ld.energy=9; ld.color=hx(g_)[:3]; ld.shadow_soft_size=.1; obj('ll',ld,None,p)
    else: obj('sock',cone('sock',.07,.09,.13,8),stone,(p[0],p[1],tz-.03))
# ---------- places ----------
lamp=mat('lamp','#ffd98a',.4,'#ffbf4a',4 if wake else 2)
x0,y0=P['land']                       # Lantern Landing: frog huts on stilts
for i,(x,y,s) in enumerate(((-.36,.18,1),(.34,.26,1.15),(-.10,.52,1.0),(.52,-.16,.95))):
    X,Y=x0+x,y0+y; z=gh(X,Y); 
    for a in range(4): obj('leg',cone('leg',.012,.012,.16,5),wood,(X+.07*s*(1 if a%2 else -1),Y+.07*s*(1 if a>1 else -1),z))
    obj('hut',cone('hut',.13,.12,.15,10),wood,(X,Y,z+.13),(0,0,0),s); obj('roof',ico('roof',.21,3,.1,(1,1,.55),True),(mat('roofr','#d9573a') if i%2==0 else L[2]),(X,Y,z+.13+.15*s),(0,0,0),s); obj('w',ico('wn',.028,2),lamp,(X,Y-.125*s,z+.13+.08*s))
for i in range(9):
    a=i*.7; X,Y=x0+math.cos(a)*.72,y0+math.sin(a)*.6; z=gh(X,Y); obj('post',cone('post',.012,.010,.24,5),wood,(X,Y,z)); obj('lan',ico('lan',.036,2),lamp,(X,Y,z+.25))
x0,y0=P['hollow']                     # Glowcap Hollow
capm=[mat('cap%d'%i,c,.4,c,(.9 if wake else .35)) for i,c in enumerate(('#7a5cff','#2fd6d0','#ff6fb5'))]; stem=mat('stem','#efe6d2')
for i in range(15):
    a=random.uniform(0,6.28); q=random.uniform(.15,1.25); X,Y=x0+math.cos(a)*q,y0+math.sin(a)*q; z=gh(X,Y); s=random.uniform(.7,1.2)*(2.1 if i<5 else 1)
    if z<0: continue
    obj('stem',cone('stem',.045,.03,.3,8),stem,(X,Y,z-.02),(0,0,0),s); obj('cap',ico('cap',.17,3,.12,(1,1,.55),True),capm[i%3],(X,Y,z+.29*s),(0,0,0),s)
obj('mouth',ico('mouth',.30,3,.15,(1,.6,.95)),mat('dark','#0c0b1c',1),(x0+.35,y0-.80,gh(x0+.35,y0-.8)+.10)); obj('mgl',ico('mgl',.09,2),capm[1],(x0+.35,y0-1.02,gh(x0+.35,y0-1.0)+.05))
for a in range(9): t=math.pi*a/8; obj('arch',rk[a%4],mstone,(x0+.35+math.cos(t)*.34,y0-.92,gh(x0+.35,y0-.9)+.02+math.sin(t)*.36),(a,a,0),.85)
x0,y0=P['heights']                    # Owlwood Heights: great trees + nests + waterfall
for (x,y,s) in((0,.1,3.2),(-.55,-.3,2.5),(.5,-.35,2.6),(-.2,.65,2.4)):
    z=gh(x0+x,y0+y); obj('big',T[4 if s>3 else 0],None,(x0+x,y0+y,z-.05),(0,0,x*5),s)
    n=obj('nest',cone('nest',.10,.17,.09,10),wood,(x0+x+.14*s*.5,y0+y-.16*s*.5,z+.42*s)); [obj('egg',ico('egg',.045,2,0,(1,1,1.3),True),stem,(n.location.x+dx,n.location.y,n.location.z+.09)) for dx in(-.045,.045)]
fall=mat('fall','#eafcff',.3,'#cfF4ff',.5,.85); tube([(-2.42,2.55,1.28),(-2.28,2.30,1.22),(-2.18,2.12,.7),(-2.12,2.02,.0)],[.05,.09,.11,.15],fall); [obj('foam',ico('foam',.09,2,.4),fall,(-2.12+random.uniform(-.2,.2),2.0+random.uniform(-.12,.1),.02)) for _ in range(9)]
x0,y0=P['keep']                       # Bramble Keep
dst=mat('dst','#76706c'); ban=mat('ban','#c2353a')
for i in range(6):
    a=i*1.047+.5; X,Y=x0+math.cos(a)*.62,y0+math.sin(a)*.62; b=a+1.047; X2,Y2=x0+math.cos(b)*.62,y0+math.sin(b)*.62
    obj('tw',cone('tw',.12,.105,.55,10),dst,(X,Y,.46)); obj('twr',cone('twr',.15,.0,.24,10),ban,(X,Y,1.0))
    if i!=3: obj('wall',cube('wall',(.62,.07,.32)),dst,((X+X2)/2,(Y+Y2)/2,.46),(0,0,math.atan2(Y2-Y,X2-X)))
obj('kt',cone('kt',.24,.20,.95,12),dst,(x0,y0,.46)); obj('ktr',cone('ktr',.29,0,.42,12),ban,(x0,y0,1.40))
for i in range(26):
    a=i*.2417; q=.98+.13*math.sin(i*2.1); p=[(x0+math.cos(a+k*.13)*(q+.07*math.sin(k*2+i)),y0+math.sin(a+k*.13)*(q+.07*math.sin(k*2+i)),.44+.30*math.sin(math.pi*k/4)*(1+.3*math.sin(i))) for k in range(5)]; tube(p,[.05,.045,.04,.035,.02],thorn)
    for k in(1,2,3): obj('sp',cone('sp',.022,0,.10,5),thorn,p[k],(random.uniform(-1,1),random.uniform(-1,1),0))
x0,y0=P['ruins']                      # Sunken Ruins
for i in range(12):
    a=i*.5236; X,Y=x0+math.cos(a)*.80,y0+math.sin(a)*.72; h=random.choice((.22,.38,.55,.55)); obj('col',cone('col',.055,.05,h,9),stone,(X,Y,.05),(random.uniform(-.08,.08),random.uniform(-.08,.08),0)); 
    if h>.5: obj('cap2',cube('cp',(.15,.15,.05)),stone,(X,Y,.05+h))
for k,(s,z) in enumerate(((.95,.05),(.75,.15),(.55,.25))): obj('step',cube('step%d'%k,(s,s*.85,.10)),stone if k%2==0 else mstone,(x0,y0+.02,z))
for s in(-1,1): obj('pil',cube('pil',(.10,.12,.42)),stone,(x0+s*.17,y0,.35))
obj('lin',cube('lin',(.52,.16,.11)),stone,(x0,y0,.77)); obj('moon',ico('moon',.10,3,0,(1,.35,1),True),mat('moond','#bfe6ff',.3,'#8fd0ff',1.6),(x0,y0-.02,.98)); obj('door',cube('dr',(.24,.05,.40)),mat('drm','#264a6e',.4,'#3f8fd6',.6),(x0,y0,.35))
x0,y0=P['drown']                      # Drowned Forest
for i in range(17):
    a=random.uniform(0,6.28); q=random.uniform(.1,.95); X,Y=x0+math.cos(a)*q,y0+math.sin(a)*q; t=random.uniform(.25,.62); tube([(X,Y,-.5),(X+.02,Y,0),(X+random.uniform(-.08,.08),Y+random.uniform(-.06,.06),t)],[.045,.035,.012],dbark)
    for k in range(2): b=random.uniform(0,6.28); z=t*(.4+.25*k); tube([(X,Y,z),(X+math.cos(b)*.12,Y+math.sin(b)*.12,z+.10)],[.018,.005],dbark)
jl=mat('jl','#7ffcff',.3,'#4ff0ff',2.5)
for i in range(16): a=random.uniform(0,6.28); q=random.uniform(.1,.85); obj('jl',ico('jl',.04,2),jl,(x0+math.cos(a)*q,y0+math.sin(a)*q,-.05))
tube([(x0-.25,y0-.2,-.25),(x0-.05,y0-.05,-.02),(x0+.32,y0+.12,.16)],[.10,.16,.05],wood); obj('mast',cone('mast',.022,.012,.62,6),wood,(x0,y0,0),(.22,.18,0))
palmL=mat('palmL','#4fb548'); 
def palm(X,Y,s,lean):
    z=gh(X,Y); a=lean; top=Vector((X+math.cos(a)*.22*s,Y+math.sin(a)*.22*s,z+.62*s)); tube([(X,Y,z-.03),(X+math.cos(a)*.05*s,Y+math.sin(a)*.05*s,z+.32*s),tuple(top)],[.035*s,.027*s,.02*s],bark)
    for i in range(7):
        b=i*.898; d=Vector((math.cos(b),math.sin(b),0)); sd=Vector((-math.sin(b),math.cos(b),0)); pr=[(0,0,.012),(.13,.07,.05),(.26,.035,.09),(.36,-.07,.01)]
        vs_=[];[vs_.extend([tuple(top+(d*q+Vector((0,0,h_))+sd*w_)*s),tuple(top+(d*q+Vector((0,0,h_))-sd*w_)*s)]) for q,h_,w_ in pr]; m_=bpy.data.meshes.new('pl'); m_.from_pydata(vs_,[],[(2*j,2*j+1,2*j+3,2*j+2) for j in range(3)]); obj('pl',m_,palmL)
for (kx,ky,s_,l_) in((-4.35,-3.05,1.25,3.6),(-3.95,-2.95,1.0,2.4),(-2.95,-3.5,1.15,.4),(-3.1,-4.35,1.2,5.0),(-4.55,-3.55,1.05,3.4),(-2.75,-4.05,.95,5.6)): palm(kx,ky,s_,l_)
for (kx,ky,c_) in((-3.75,-3.75,'#ff5b5b'),(-3.35,-3.95,'#39b6ff'),(-4.05,-3.95,'#ffc73a')):
    obj('um',cone('um',.012,.012,.24,5),wood,(kx,ky,gh(kx,ky))); obj('umt',cone('umt',.19,.0,.10,9),mat('um'+c_,c_),(kx,ky,gh(kx,ky)+.20),(.12,.1,0))
for i in range(4): a=i*1.57+.78; obj('sc',cone('sc',.06,.055,.17,8),mat('scm','#e8c77a'),(-3.55+math.cos(a)*.12,-3.45+math.sin(a)*.12,gh(-3.55,-3.45))); obj('scr',cone('scr',.07,0,.09,8),mat('scm2','#d9ab58'),(-3.55+math.cos(a)*.12,-3.45+math.sin(a)*.12,gh(-3.55,-3.45)+.17))
crab=mat('crab','#ff5a36')
for i in range(8):
    X,Y=3.95+.13*i,-3.62+.05*i+.05*math.sin(i); z=max(gh(X,Y),0)+.05; obj('cr',ico('cr',.075,2,0,(1.25,.9,.65),True),crab,(X,Y,z)); [obj('cl',ico('cl',.026,1),crab,(X+s*.10,Y-.06,z+.03)) for s in(-1,1)]
for i in range(11): a=i*.571; obj('cvr',rk[i%4],mstone,(4.75+math.cos(a)*.66,-3.35+math.sin(a)*.60,.02),(a,a*2,0),1.3)
palm(4.25,-2.55,1.0,2.4); palm(4.75,-2.35,1.1,1.2); palm(5.15,-2.35,.95,.4)
# Hollow Tree Run: one huge fallen trunk you fly through
def shellmesh(b):
    n=20; m_=7; R0=[]
    for j in range(m_):
        X=-.95+1.9*j/(m_-1); 
        for rr in(.30,.225): R0.append([b.verts.new((X,math.cos(2*math.pi*i/n)*rr*(1+.10*math.sin(i*2.3+j)),math.sin(2*math.pi*i/n)*rr*(1+.10*math.sin(i*2.3+j)))) for i in range(n)])
    for j in range(m_-1):
        for q in(0,1):
            for i in range(n): b.faces.new((R0[2*j+q][i],R0[2*j+q][(i+1)%n],R0[2*j+2+q][(i+1)%n],R0[2*j+2+q][i]))
    for e_ in(0,2*(m_-1)):
        for i in range(n): b.faces.new((R0[e_][i],R0[e_][(i+1)%n],R0[e_+1][(i+1)%n],R0[e_+1][i]))
lz=max(gh(1.95,1.62),0)+.27; obj('log',bm_mesh('log',shellmesh),mat('logm','#8a5f38'),(1.95,1.62,lz),(0,-.04,-1.25),1.15); 
for i in range(9): t_=-.8+.2*i; obj('lm',ico('lm',.13,2,.5,(1,1,.45)),L[i%3],(1.95+math.cos(-1.25)*t_,1.62+math.sin(-1.25)*t_,lz+.34+.04*t_))
tube([(1.7,1.55,lz+.25),(1.62,1.45,lz+.5),(1.72,1.35,lz+.72)],[.07,.05,.02],bark)
isl=mat('isl','#9b8468')              # Drifting Isles
for (x,y,z,s) in((.45,3.9,2.45,1.05),(1.75,4.5,2.9,.75),(-.75,4.9,3.0,.62),(1.45,3.1,1.9,.45),(4.9,1.5,1.8,.55)):
    obj('is',ico('isle',.6,3,.35,(1,1,.22)),L[1],(x,y,z),(0,0,x),s); u=obj('isu',cone('isu',.02,.56,.62,9),isl,(x,y,z-.62*s),(0,0,x),s)
    for k in range(5): a=k*1.3; obj('it',T[k],None,(x+math.cos(a)*.3*s,y+math.sin(a)*.3*s,z+.08*s),(0,0,a),.55*s+.12)
    if s>.4: tube([(x+.2*s,y-.5*s,z),(x+.2*s,y-.62*s,z-.2),(x+.2*s,y-.64*s,z-.75)],[.03*s+.01,.05*s,.015],fall)
# ---------- light, sky ----------
w=bpy.data.worlds.new('w'); S.world=w; w.use_nodes=True; bg=w.node_tree.nodes['Background']
def sun(e,c,rot,ang=.03): l=bpy.data.lights.new('sun','SUN'); l.energy=e; l.color=hx(c)[:3]; l.angle=ang; obj('sun',l,None,(0,0,10),rot)
cam=bpy.data.cameras.new('c'); co=obj('cam',cam); S.camera=co
def look(a,b,lens): co.location=a; co.rotation_euler=(Vector(b)-Vector(a)).to_track_quat('-Z','Y').to_euler(); cam.lens=lens
if mode=='map': bg.inputs[0].default_value=hx('#a9d4f5'); bg.inputs[1].default_value=.75; sun(3.3,'#ffe6b8',(.85,.45,-.5)); look((0,-12.6,11.2),(0,.05,.35),45)
elif mode=='top':
    bg.inputs[0].default_value=hx('#a9d4f5'); bg.inputs[1].default_value=.8; sun(3.0,'#ffe6b8',(.6,.35,-.5)); co.location=(0,0,30); co.rotation_euler=(0,0,0); cam.type='ORTHO'; cam.ortho_scale=13.2
elif mode=='wake': bg.inputs[0].default_value=hx('#1c2a5c'); bg.inputs[1].default_value=.55; sun(1.5,'#8fb0ff',(.9,.5,.4)); look((1.0,-4.9,.60),(.12,-.6,1.30),29)
else: bg.inputs[0].default_value=hx('#bfe0f7'); bg.inputs[1].default_value=.7; sun(4.2,'#ffc27a',(1.15,.1,-1.1)); look((-.55,-5.6,1.75),(.1,0,.75),26)
exec(open(__import__('os').path.dirname(__import__('os').path.abspath(__file__))+'/extra.py').read())
S.render.engine='CYCLES'; S.cycles.samples=spp; S.cycles.use_denoising=True; S.cycles.max_bounces=5; S.cycles.transparent_max_bounces=6; S.render.resolution_x=W; S.render.resolution_y=H; S.render.film_transparent=True; S.view_settings.view_transform='Standard'; S.render.filepath=out; S.render.image_settings.color_mode='RGBA'
dump={k:None for k in P}
from bpy_extras.object_utils import world_to_camera_view as wc
bpy.context.view_layer.update()
import json; json.dump({k:[(lambda q:(q.x*W,(1-q.y)*H))(wc(S,co,Vector((*P[k],z))))for z in(0,1.2)] for k in P},open(out+'.json','w'))
t=time.time(); bpy.ops.render.render(write_still=True); print('RENDER',time.time()-t)
