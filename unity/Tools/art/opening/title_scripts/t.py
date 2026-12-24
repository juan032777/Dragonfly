import bpy,math,sys,time; from mathutils import Vector,Matrix
out,W,Hh,spp,mode=sys.argv[1],*map(int,sys.argv[2:5]),sys.argv[5]
bpy.ops.wm.read_factory_settings(use_empty=True); S=bpy.context.scene; D='/tmp/gr/title/'
def lin(c): c=c.lstrip('#'); return [((int(c[i:i+2],16)/255+.055)/1.055)**2.4 for i in(0,2,4)]+[1]
def get(n):
    with bpy.data.libraries.load(D+n+'.blend') as (a,b): b.objects=a.objects
    o=b.objects[0]; S.collection.objects.link(o); return o
SZ=1.0; NY=Vector((0,.62,2.20)); 
root=Matrix.Translation(NY)@Matrix.Rotation(math.radians(8),4,'Z')@Matrix.Rotation(math.radians(-17),4,'X')@Matrix.Scale(1.36,4)
nyx=get('nyx'); nyx.matrix_world=root@Matrix.Rotation(math.radians(-90),4,'Z')
fx=get('flexr'); fx.matrix_world=root@Matrix.Translation((0,.30,-.42))
def mat(n,c,metal,rough,em=.0,ramp=None,y=None,coat=.8):
    m=bpy.data.materials.new(n); m.use_nodes=True; t=m.node_tree; b=t.nodes['Principled BSDF']; b.inputs['Base Color'].default_value=lin(c); b.inputs['Metallic'].default_value=metal; b.inputs['Roughness'].default_value=rough; b.inputs['Coat Weight'].default_value=coat; b.inputs['Emission Color'].default_value=lin(c); b.inputs['Emission Strength'].default_value=em
    if ramp:
        g=t.nodes.new('ShaderNodeNewGeometry'); s=t.nodes.new('ShaderNodeSeparateXYZ'); mr=t.nodes.new('ShaderNodeMapRange'); mr.inputs[1].default_value,mr.inputs[2].default_value=y; r=t.nodes.new('ShaderNodeValToRGB'); E=r.color_ramp.elements; E[0].position,E[0].color=ramp[0][0],lin(ramp[0][1]); E[1].position,E[1].color=ramp[-1][0],lin(ramp[-1][1])
        for p,c in ramp[1:-1]: e=E.new(p); e.color=lin(c)
        t.links.new(g.outputs['Position'],s.inputs[0]); t.links.new(s.outputs[2],mr.inputs[0]); t.links.new(mr.outputs[0],r.inputs[0]); t.links.new(r.outputs[0],b.inputs['Base Color']); t.links.new(r.outputs[0],b.inputs['Emission Color'])
    return m
from fontTools.ttLib import TTFont; from fontTools.pens.recordingPen import DecomposingRecordingPen; from shapely.geometry import Polygon,MultiPolygon; from shapely import affinity; from shapely.ops import unary_union
TT=TTFont(D+'cinzel-latin-900-normal.ttf'); GS=TT.getGlyphSet(); CM=TT.getBestCmap(); UP=TT['head'].unitsPerEm; CAP=TT['OS/2'].sCapHeight/UP
def glyph(ch):
    p=DecomposingRecordingPen(GS); GS[CM[ord(ch)]].draw(p); C=[]; q=[]
    for op,a in p.value:
        if op=='moveTo': q=[a[0]]
        elif op=='lineTo': q.append(a[0])
        elif op=='curveTo':
            p0=q[-1]; n=10; q+=[tuple((1-t)**3*p0[i]+3*(1-t)**2*t*a[0][i]+3*(1-t)*t*t*a[1][i]+t**3*a[2][i] for i in(0,1)) for t in [k/n for k in range(1,n+1)]]
        elif op=='qCurveTo':
            pts=list(a); 
            for i in range(len(pts)-1):
                p0=q[-1]; c=pts[i]; e=pts[i+1] if i==len(pts)-2 else ((c[0]+pts[i+1][0])/2,(c[1]+pts[i+1][1])/2); q+=[tuple((1-t)**2*p0[j]+2*(1-t)*t*c[j]+t*t*e[j] for j in(0,1)) for t in [k/7 for k in range(1,8)]]
        elif op in('closePath','endPath'): C.append(q)
    R=None
    for c in sorted(C,key=lambda c:-abs(Polygon(c).area)):      # outside first; the opposite direction cuts a hole
        P_=Polygon(c).buffer(0); sg=Polygon(c).exterior.is_ccw
        if R is None: R=P_; s0=sg
        else: R=R.union(P_) if sg==s0 else R.difference(P_)
    return R,GS[CM[ord(ch)]].width
SH={}
def shape(s,x,z,size,sp,arc,kern={}):
    X=0; G=[]
    for i,ch in enumerate(s):
        if ch==' ': X+=.27*UP*sp; continue
        g,w=glyph(ch); G.append(affinity.translate(g,X,0)); X+=w*sp+kern.get(s[i:i+2],0)*UP
    u=MultiPolygon([p for g in G for p in (g.geoms if hasattr(g,'geoms') else [g])]); a,_,b,_=u.bounds; k=size/UP; L=[]
    for g in G: q=affinity.translate(g,-(a+b)/2,-CAP*UP/2); q=affinity.scale(q,k,k,origin=(0,0)); L.append(affinity.translate(q,x,z-arc*(q.centroid.x)**2))
    return L
def text(L,d,y0,y1,bev,m,merge=True,r=1):
    G=[q.buffer(d+bev*.55,join_style=r,resolution=6).buffer(-bev*1.1,join_style=r,resolution=6).buffer(bev*.55,join_style=r,resolution=6) for q in L]; G=[unary_union(G)] if merge else G
    for g in G:
        for p in (g.geoms if hasattr(g,'geoms') else [g]):
            cu=bpy.data.curves.new('t','CURVE'); cu.dimensions='2D'; cu.fill_mode='BOTH'; cu.extrude=max(.001,(y1-y0)/2-bev); cu.bevel_depth=bev; cu.bevel_resolution=3
            for i_,ring in enumerate([p.exterior,*p.interiors]):
                e_=Polygon(ring).buffer(-bev if i_==0 else bev,join_style=r,mitre_limit=2.5,resolution=6).simplify(.0015); c=list(e_.geoms) if hasattr(e_,'geoms') else [e_]
                for e in c:
                    if e.is_empty: continue
                    e=list(e.exterior.coords)[:-1]; sp=cu.splines.new('POLY'); sp.points.add(len(e)-1); sp.use_cyclic_u=True
                    for q,(X,Z) in zip(sp.points,e): q.co=(X,Z,0,1)
            o=bpy.data.objects.new('t',cu); S.collection.objects.link(o); cu.materials.append(m); o.matrix_world=Matrix(((1,0,0,0),(0,0,-1,(y0+y1)/2),(0,1,0,0),(0,0,0,1)))
if mode!='pair':
    goldR=[(0,'#7a3f0a'),(.35,'#e79a2a'),(.52,'#fff0b0'),(.6,'#d98a1e'),(1,'#ffe08a')]
    def word(s,x,z,size,ramp,sp=1.0,kern={},fat=.012,rim=.05,dark=.085):
        h=size*CAP/2; L=shape(s,x,z,size,sp,0,kern); text(L,fat+dark,.02,.42,.04,mat('d'+s,'#160c2a',.35,.32,.05)); text(L,fat+rim,-.12,.30,.03,mat('g'+s,'#e8a531',1,.2,.14,goldR,(z-h,z+h))); text(L,fat,-.24,.1,.045,mat('f'+s,'#ffffff',.25,.16,.40,ramp,(z-h,z+h),1),False)
    word('FLEX',.02,.90,1.56,[(0,'#05401c'),(.40,'#0f9238'),(.52,'#35c957'),(.60,'#17a043'),(1,'#a4ff98')],.97)
    word('NYX',.55,-.42,1.56,[(0,'#26086e'),(.40,'#5f25d4'),(.52,'#a06bfb'),(.60,'#7636ea'),(1,'#86e4ff')],.97)
    word('&',-1.80,-.44,1.10,[(0,'#b4500a'),(.5,'#ff9d2a'),(1,'#fff0a8')])
    Lw=shape('WINGS OF THE WILD',0,-1.33,.385,1.08,0); text(Lw,.045,.0,.14,.015,mat('sd','#160c2a',.35,.35,.05)); text(Lw,.004,-.08,.05,.011,mat('sf','#ffffff',.5,.2,.48,[(0,'#e8a033'),(.5,'#fff3c4'),(1,'#ffffff')],(-1.47,-1.19)))
def area(p,t,e,c,s): l=bpy.data.lights.new('a','AREA'); l.energy=e; l.color=lin(c)[:3]; l.size=s; o=bpy.data.objects.new('a',l); S.collection.objects.link(o); o.location=p; o.rotation_euler=(Vector(t)-Vector(p)).to_track_quat('-Z','Y').to_euler()
area((-4,-6,6),(0,0,1.5),620,'#fff0d8',3); area((5,-5,2),(0,0,1),260,'#b8d0ff',3); area((-3,4,5),(0,.8,2.8),900,'#ffb45a',2.5); area((3.5,4,4.5),(0,.8,2.8),900,'#9a6bff',2.5); area((-1.2,-7,3.6),(0,.6,3.2),330,'#fff4e4',1.6); area((0,-5,-3),(0,0,0),150,'#ffc890',4)
if mode=='letters': nyx.hide_render=fx.hide_render=True
w=bpy.data.worlds.new('w'); S.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=lin('#8090b8'); w.node_tree.nodes['Background'].inputs[1].default_value=.55
c=bpy.data.cameras.new('c'); o=bpy.data.objects.new('c',c); S.collection.objects.link(o); S.camera=o; o.location=(0,-15,.7); T=Vector((0,0,1.02)); 
if mode=='pair': T=Vector((0,.9,3.1)); o.location=(0,-14,2.6)
o.rotation_euler=(T-o.location).to_track_quat('-Z','Y').to_euler(); c.sensor_fit='VERTICAL'; c.sensor_height=36; c.lens=36*15/(6.1 if mode!='pair' else 4)
S.render.engine='CYCLES'; S.cycles.samples=spp; S.cycles.use_denoising=True; S.cycles.max_bounces=6; S.render.resolution_x=W; S.render.resolution_y=Hh; S.render.film_transparent=True; S.view_settings.view_transform='Standard'; S.render.image_settings.file_format='PNG'; S.render.filepath=out; t=time.time(); bpy.ops.render.render(write_still=True); print('T',time.time()-t)
