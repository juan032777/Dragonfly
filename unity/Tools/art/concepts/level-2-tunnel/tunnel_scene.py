import sys,os,math,json,random; sys.path.insert(0,'/home/claude/dragonfly/unity/Tools/art')
src=open(''+os.path.dirname(os.path.abspath(__file__))+'/tunnel_base.py').read().split("rn=random.Random(5)")[0].replace('import bpy, random, props_captain as Q; W=Q.W;','import bpy, random, props_bucketcrab as K_, props_wave as W;'); exec(src)
import bmesh; from mathutils import noise
rn=random.Random(7); hx=W.hx; uu=W.uu; FOG=dict(l1='#0b4a66',eyes='#071826',run='#0a2436',dome='#071826')[which if which in('l1','eyes','run') else 'l1']; FD=dict(l1=38,eyes=26,run=34).get(which,38)
def smat(n,c,rough=.8,em=0,ec=None,fog=True,metal=0,alpha=None):
    m=bpy.data.materials.new(n); m.use_nodes=True; t=m.node_tree; b=t.nodes['Principled BSDF']; b.inputs['Base Color'].default_value=hx(c)+[1]; b.inputs['Roughness'].default_value=rough; b.inputs['Metallic'].default_value=metal; b.inputs['Emission Color'].default_value=hx(ec or c)+[1]; b.inputs['Emission Strength'].default_value=em
    if fog:
        cd=t.nodes.new('ShaderNodeCameraData'); d=t.nodes.new('ShaderNodeMath'); d.operation='DIVIDE'; d.inputs[1].default_value=-FD; e=t.nodes.new('ShaderNodeMath'); e.operation='EXPONENT'; f=t.nodes.new('ShaderNodeEmission'); f.inputs[0].default_value=hx(FOG)+[1]; mx=t.nodes.new('ShaderNodeMixShader'); d.inputs[1].default_value=-(FD if fog is True else fog); t.links.new(cd.outputs['View Distance'],d.inputs[0]); t.links.new(d.outputs[0],e.inputs[0]); t.links.new(e.outputs[0],mx.inputs[0]); t.links.new(f.outputs[0],mx.inputs[1]); t.links.new(b.outputs[0],mx.inputs[2]); t.links.new(mx.outputs[0],t.nodes['Material Output'].inputs[0])
    return m
def glass(tint='#cfeef7',g=.5):
    m=bpy.data.materials.new('glass'); m.use_nodes=True; t=m.node_tree; o=t.nodes['Material Output']; tr=t.nodes.new('ShaderNodeBsdfTransparent'); tr.inputs[0].default_value=hx(tint)+[1]; gl=t.nodes.new('ShaderNodeBsdfGlossy'); gl.inputs['Roughness'].default_value=.06; lw=t.nodes.new('ShaderNodeLayerWeight'); lw.inputs[0].default_value=.22; mu=t.nodes.new('ShaderNodeMath'); mu.operation='MULTIPLY'; mu.inputs[1].default_value=g; mx=t.nodes.new('ShaderNodeMixShader'); t.links.new(lw.outputs['Fresnel'],mu.inputs[0]); t.links.new(mu.outputs[0],mx.inputs[0]); t.links.new(tr.outputs[0],mx.inputs[1]); t.links.new(gl.outputs[0],mx.inputs[2]); t.links.new(mx.outputs[0],o.inputs[0]); return m
def glow(n,c,s): m=bpy.data.materials.new(n); m.use_nodes=True; t=m.node_tree; e=t.nodes.new('ShaderNodeEmission'); e.inputs[0].default_value=hx(c)+[1]; e.inputs[1].default_value=s; t.links.new(e.outputs[0],t.nodes['Material Output'].inputs[0]); return m
def soft(n,c,s,pw=2.2):      # round soft light on a card
    m=bpy.data.materials.new(n); m.use_nodes=True; t=m.node_tree; co=t.nodes.new('ShaderNodeTexCoord'); g=t.nodes.new('ShaderNodeTexGradient'); g.gradient_type='SPHERICAL'; mp=t.nodes.new('ShaderNodeMapping'); mp.inputs['Location'].default_value=(-1,-1,0); mp.inputs['Scale'].default_value=(2,2,0); p=t.nodes.new('ShaderNodeMath'); p.operation='POWER'; p.inputs[1].default_value=pw; e=t.nodes.new('ShaderNodeEmission'); e.inputs[0].default_value=hx(c)+[1]; e.inputs[1].default_value=s; tr=t.nodes.new('ShaderNodeBsdfTransparent'); mx=t.nodes.new('ShaderNodeMixShader'); ad=t.nodes.new('ShaderNodeAddShader'); em0=t.nodes.new('ShaderNodeBsdfTransparent')
    t.links.new(co.outputs['UV'],mp.inputs[0]); t.links.new(mp.outputs[0],g.inputs[0]); t.links.new(g.outputs[0],p.inputs[0]); mu=t.nodes.new('ShaderNodeMath'); mu.operation='MULTIPLY'; mu.inputs[1].default_value=s; t.links.new(p.outputs[0],mu.inputs[0]); t.links.new(mu.outputs[0],e.inputs[1]); t.links.new(tr.outputs[0],ad.inputs[0]); t.links.new(e.outputs[0],ad.inputs[1]); t.links.new(ad.outputs[0],t.nodes['Material Output'].inputs[0]); return m
CAMP=[Vector((0,0,0))]
def halo(x,y,z,r,c,s,pw=2.2): bpy.ops.mesh.primitive_plane_add(size=2*r,location=uu(x,y,z)); o=bpy.context.object; o.rotation_euler=(CAMP[0]-o.location).to_track_quat('Z','Y').to_euler(); o.data.materials.append(soft('halo',c,s,pw)); o.visible_shadow=False; o.visible_glossy=False; o.visible_diffuse=False; return o
def lamp(x,y,z,e,c,r=.12): l=bpy.data.lights.new('l','POINT'); l.energy=e; l.color=hx(c); l.shadow_soft_size=r; o=bpy.data.objects.new('l',l); C.objects.link(o); o.location=uu(x,y,z); return o
V=Vector
class Dots:
    def __init__(s): s.v=[];s.f=[];s.m=[]; bm=bmesh.new(); bmesh.ops.create_icosphere(bm,subdivisions=1,radius=1); s.bv=[v.co.copy() for v in bm.verts]; s.bf=[tuple(v.index for v in f.verts) for f in bm.faces]; bm.free()
    def add(s,p,r,m,k=1): n=len(s.v); E_=Euler((rn.random()*3,rn.random()*3,0)).to_matrix(); s.v+=[p+E_@V((c.x*r,c.y*r,c.z*r*k)) for c in s.bv]; s.f+=[tuple(n+q for q in f) for f in s.bf]; s.m+=[m]*len(s.bf)
    def done(s,ms): me=bpy.data.meshes.new('d'); me.from_pydata(s.v,[],s.f); [me.materials.append(m) for m in ms]; me.polygons.foreach_set('material_index',s.m); me.polygons.foreach_set('use_smooth',[True]*len(s.m)); o=bpy.data.objects.new('d',me); C.objects.link(o)
class B:
    def __init__(s): s.v=[]; s.f=[]; s.m=[]
    def quad(s,a,b,c,d,m): n=len(s.v); s.v+=[uu(*p) for p in(a,b,c,d)]; s.f.append((n,n+1,n+2,n+3)); s.m.append(m)
    def tri(s,a,b,c,m): n=len(s.v); s.v+=[uu(*p) for p in(a,b,c)]; s.f.append((n,n+1,n+2)); s.m.append(m)
    def beam(s,pts,ups,w,h,m):     # box section along points; ups = outward direction
        R=[]
        for i,p in enumerate(pts):
            d=(pts[min(i+1,len(pts)-1)]-pts[max(i-1,0)]).normalized(); u=ups[i]; sd=d.cross(u).normalized(); R.append([p+sd*w/2+u*h/2,p-sd*w/2+u*h/2,p-sd*w/2-u*h/2,p+sd*w/2-u*h/2])
        for i in range(len(R)-1):
            for k in range(4): s.quad(R[i][k],R[i][(k+1)%4],R[i+1][(k+1)%4],R[i+1][k],m)
        for q in(R[0],R[-1]): s.quad(*q,m)
    def done(s,mats): me=bpy.data.meshes.new('b'); me.from_pydata(s.v,[],s.f); ms=list(dict.fromkeys(s.m)); [me.materials.append(mats[k]) for k in ms]; [p.__setattr__('material_index',ms.index(k)) for p,k in zip(me.polygons,s.m)]; o=bpy.data.objects.new('b',me); C.objects.link(o); bm=bmesh.new(); bm.from_mesh(me); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.to_mesh(me); bm.free(); return o
MT=dict(brass=smat('brass','#b9853a',.35,0,metal=.75,fog=110),brass2=smat('brass2','#7d5a2c',.45,0,metal=.7,fog=110),verd=smat('verd','#2f8a78',.7,fog=110),stone=smat('stone','#2b5570',.3,fog=110),stone2=smat('stone2','#356682',.3,fog=110),stone3=smat('stone3','#234a64',.3,fog=110),inlay=smat('inlay','#e0b050',.3,.0,metal=.8),glass=glass('#dcf5fb',.22),on=glow('on','#ffd58a',9),off=smat('off','#51483a',.4),red=glow('red','#ff2a1c',9),dark=smat('dark','#0a1420',.9),lite=glow('lite','#5fe0ff',1.6))
R0=3.9; CY=1.6
def path(z): k=max(0,z-6)/62; x=34*math.sin(min(k,1)*math.pi/2)**2; return V((x,0,z))
def frame(z): p=path(z); d=(path(z+.4)-path(z-.4)).normalized(); r=V((0,1,0)).cross(d).normalized(); return p,d,r
def arc(z,a,R=R0): p,d,r=frame(z); return p+r*math.cos(a)*R+V((0,CY+math.sin(a)*R,0))
A0=-math.asin(CY/R0); A1=math.pi-A0; NA=12
def tunnel(z0,z1,step=4.0,on=lambda z:True,broken=(),red=False,gap=()):
    b=B(); n=int((z1-z0)/step); sub=2
    for i in range(n+1):
        z=z0+i*step; pts=[arc(z,A0+(A1-A0)*k/16) for k in range(17)]; ups=[(q-(frame(z)[0]+V((0,CY,0)))).normalized() for q in pts]; b.beam(pts,ups,.24,.26,'brass'); b.beam([q+u*.17 for q,u in zip(pts,ups)],ups,.38,.08,'brass2')
        p,d,r=frame(z); lit='red' if red else 'on' if on(z) else 'off'
        for sd in(-1,1):       # foot, bracket and lamp
            f=p+r*sd*3.42; b.beam([f+V((0,-.1,0)),f+V((0,.95,0))],[r*-sd]*2,.62,.42,'brass2'); b.beam([f+V((0,.95,0)),f+V((0,1.07,0))],[r*-sd]*2,.74,.54,'brass')
            a=math.radians(38) if sd>0 else math.pi-math.radians(38); q=arc(z,a,R0-.42); u=(q-(p+V((0,CY,0)))).normalized()
            bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2,radius=.21,location=uu(*q)); bpy.context.object.data.materials.append(MT[lit]); bpy.context.object.visible_shadow=False; b.beam([q+u*.18,q+u*.36],[d]*2,.34,.34,'brass')
            if lit!='off':
                if z<34: lamp(q.x-u.x*.3,q.y-u.y*.3,q.z,(150 if red else 190),'#ff2a1c' if red else '#ffc271')
                halo(q.x,q.y,q.z,1.25 if not red else 1.5,'#ff3a20' if red else '#ffb75a',.75)
        # crown: a shell
        t=arc(z,math.pi/2,R0-.12); 
        for k in range(5): a=math.radians(-60+30*k); b.beam([t,t+(r*math.sin(a)+V((0,-math.cos(a),0)))*.55],[d]*2,.16,.12,'inlay' if k%2==0 else 'brass')
        if i==n: break
        for j in range(sub):      # floor
            za,zb=z+step*j/sub,z+step*(j+1)/sub; pa,da,ra=frame(za); pb,db,rb=frame(zb); W_=[-3.5,-2.1,-.7,.7,2.1,3.5]
            for k in range(5): m=['stone','stone2','stone3'][(k*7+i*3+j*5)%3]; g=.035; b.quad(pa+ra*(W_[k]+g)+da*g,pa+ra*(W_[k+1]-g)+da*g,pb+rb*(W_[k+1]-g)-db*g,pb+rb*(W_[k]+g)-db*g,m)
            for sd in(-1,1): b.quad(pa+ra*sd*2.02+V((0,.012,0)),pa+ra*sd*2.18+V((0,.012,0)),pb+rb*sd*2.18+V((0,.012,0)),pb+rb*sd*2.02+V((0,.012,0)),('red' if red else 'inlay'))
            b.quad(pa-ra*3.7+V((0,-.03,0)),pa+ra*3.7+V((0,-.03,0)),pb+rb*3.7+V((0,-.03,0)),pb-rb*3.7+V((0,-.03,0)),'dark')
        for k in range(NA):          # panes
            a,a2=A0+(A1-A0)*k/NA,A0+(A1-A0)*(k+1)/NA
            for j in range(sub):
                if (i,k) in gap: continue
                za,zb=z+step*j/sub,z+step*(j+1)/sub; b.quad(arc(za,a),arc(za,a2),arc(zb,a2),arc(zb,a),'glass')
        for k in range(2,NA-1,2):         # thin bars along
            a=A0+(A1-A0)*k/NA; P=[arc(z+step*j/4,a) for j in range(5)]; b.beam(P,[(q-frame(z)[0]-V((0,CY,0))).normalized() for q in P],.09,.09,'verd' if k%4 else 'brass')
    o=b.done(MT); return o
def world(top,low,e,amb):
    w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; n=w.node_tree; bg=n.nodes['Background']; co=n.nodes.new('ShaderNodeTexCoord'); sp=n.nodes.new('ShaderNodeSeparateXYZ'); r=n.nodes.new('ShaderNodeValToRGB'); mr=n.nodes.new('ShaderNodeMapRange'); mr.inputs[1].default_value=-.15; mr.inputs[2].default_value=.8; n.links.new(co.outputs['Generated'],sp.inputs[0]); n.links.new(sp.outputs[2],mr.inputs[0]); n.links.new(mr.outputs[0],r.inputs[0]); r.color_ramp.elements[0].color=hx(low)+[1]; r.color_ramp.elements[1].color=hx(top)+[1]; n.links.new(r.outputs[0],bg.inputs[0]); lp=n.nodes.new('ShaderNodeLightPath'); mx=n.nodes.new('ShaderNodeMix'); mx.inputs[2].default_value=amb; mx.inputs[3].default_value=e; n.links.new(lp.outputs['Is Camera Ray'],mx.inputs[0]); n.links.new(mx.outputs[0],bg.inputs[1])
def bed(y=-1.6,cols=('#1d5a68','#246b74','#184c5e'),flatw=5.0):
    ms=[smat('bed%d'%i,c,.95) for i,c in enumerate(cols)]; b=B(); N=46; X0,X1,Z0,Z1=-60,90,-14,130
    def h(x,z): d=abs(x-path(z).x); return y+2.6*noise.noise(V((x*.07,z*.07,3)))+1.2*noise.noise(V((x*.2,z*.2,9)))+max(0,d-12)*.10-(2.2 if d<flatw else 0)
    P=[[V((X0+(X1-X0)*i/N+rn.uniform(-1,1),0,Z0+(Z1-Z0)*j/N+rn.uniform(-1,1))) for i in range(N+1)] for j in range(N+1)]
    for r in P:
        for p in r: p.y=min(h(p.x,p.z),-.5 if abs(p.x-path(p.z).x)<6 else 99)
    for j in range(N):
        for i in range(N): q=(P[j][i],P[j][i+1],P[j+1][i+1],P[j+1][i]); b.tri(q[0],q[1],q[2],'b%d'%rn.randrange(3)); b.tri(q[0],q[2],q[3],'b%d'%rn.randrange(3))
    b.done({'b%d'%i:m for i,m in enumerate(ms)}); return h
def boulder(x,y,z,s,ms):
    bm=bmesh.new(); bmesh.ops.create_icosphere(bm,subdivisions=2,radius=1); o_=V((rn.random()*40,0,0))
    for v in bm.verts: v.co*=1+.5*noise.noise(v.co*1.3+o_)
    me=bpy.data.meshes.new('r'); [f.__setattr__('material_index',rn.randrange(len(ms))) for f in bm.faces]; bm.to_mesh(me); bm.free(); [me.materials.append(m) for m in ms]; o=bpy.data.objects.new('r',me); C.objects.link(o); o.location=uu(x,y,z); o.scale=(s[0],s[2],s[1]); o.rotation_euler=(0,0,rn.random()*6); return o
def kelp(x,y,z,h,ms,n=5):
    b=B()
    for _ in range(n):
        bx,bz=x+rn.uniform(-.7,.7),z+rn.uniform(-.7,.7); H_=h*rn.uniform(.6,1.1); ph=rn.random()*6; lean=rn.uniform(.5,1.4); P=[V((bx+math.sin(t/9*4+ph)*.55*t/9+lean*(t/9)**2*2,y+H_*t/9,bz+math.cos(t/9*3+ph)*.3)) for t in range(10)]
        for t in range(9):
            w0,w1=[.24*math.sin(math.pi*min(.97,(k/9)*.9+.12)) for k in(t,t+1)]; s=V((1,0,.3)); b.quad(P[t]-s*w0,P[t]+s*w0,P[t+1]+s*w1,P[t+1]-s*w1,rn.choice(('a','b')))
    b.done({'a':ms[0],'b':ms[1]})
def coral(x,y,z,s,m):
    b=B()
    def br(p,d,L,w,k):
        q=p+d*L; b.beam([p,q],[d.orthogonal().normalized()]*2,w,w,'c')
        if k: [br(q,(d+V((rn.uniform(-.8,.8),rn.uniform(0,.5),rn.uniform(-.8,.8)))).normalized(),L*.75,w*.72,k-1) for _ in range(rn.choice((2,3)))]
    [br(V((x,y,z)),V((rn.uniform(-.5,.5),1,rn.uniform(-.5,.5))).normalized(),.55*s,.17*s,3) for _ in range(3)]; b.done({'c':m})
def surface(y,c0,c1,em):       # the storm above
    b=B(); N=50; ms={'s%d'%i:smat('s%d'%i,c0,.5,em*(.35+.4*i),c1 if i>1 else c0) for i in range(4)}; P=[[V((-90+200*i/N,0,-30+190*j/N)) for i in range(N+1)] for j in range(N+1)]
    for r in P:
        for p in r: p.y=y+3.2*noise.noise(V((p.x*.05,p.z*.09,1)))*1.6+1.3*noise.noise(V((p.x*.17,p.z*.2,5)))
    for j in range(N):
        for i in range(N):
            q=(P[j][i],P[j][i+1],P[j+1][i+1],P[j+1][i])
            for t in((q[0],q[1],q[2]),(q[0],q[2],q[3])): h=(sum(v.y for v in t)/3-y)/2.4; b.tri(*t,'s%d'%max(0,min(3,int(1.6+h*1.6+rn.uniform(-.4,.4)))))
    o=b.done(ms); o.visible_shadow=False
def shaft(x,z,y0,y1,r0,r1,c,s):
    m=bpy.data.materials.new('sh'); m.use_nodes=True; t=m.node_tree; e=t.nodes.new('ShaderNodeEmission'); e.inputs[0].default_value=hx(c)+[1]; tr=t.nodes.new('ShaderNodeBsdfTransparent'); ad=t.nodes.new('ShaderNodeAddShader'); co=t.nodes.new('ShaderNodeTexCoord'); sp=t.nodes.new('ShaderNodeSeparateXYZ'); lw=t.nodes.new('ShaderNodeLayerWeight'); lw.inputs[0].default_value=.5; iv=t.nodes.new('ShaderNodeMath'); iv.operation='SUBTRACT'; iv.inputs[0].default_value=1; pw=t.nodes.new('ShaderNodeMath'); pw.operation='POWER'; pw.inputs[1].default_value=2.5; m1=t.nodes.new('ShaderNodeMath'); m1.operation='MULTIPLY'; m2=t.nodes.new('ShaderNodeMath'); m2.operation='MULTIPLY'; m2.inputs[1].default_value=s
    t.links.new(co.outputs['Generated'],sp.inputs[0]); t.links.new(lw.outputs['Facing'],iv.inputs[1]); t.links.new(iv.outputs[0],pw.inputs[0]); t.links.new(pw.outputs[0],m1.inputs[0]); t.links.new(sp.outputs[2],m1.inputs[1]); t.links.new(m1.outputs[0],m2.inputs[0]); t.links.new(m2.outputs[0],e.inputs[1]); t.links.new(tr.outputs[0],ad.inputs[0]); t.links.new(e.outputs[0],ad.inputs[1]); t.links.new(ad.outputs[0],t.nodes['Material Output'].inputs[0])
    bpy.ops.mesh.primitive_cone_add(vertices=24,radius1=r1,radius2=r0,depth=y1-y0,location=uu(x,(y0+y1)/2,z),end_fill_type='NOTHING'); o=bpy.context.object; bpy.ops.object.shade_smooth(); o.rotation_euler=(.10,.16,0); o.data.materials.append(m); o.visible_shadow=False; o.visible_diffuse=False; o.visible_glossy=False
def switch(x,z,yaw,up=True,lit=True):      # a big brass lever on a post
    b=B(); c,s=math.cos(math.radians(yaw)),math.sin(math.radians(yaw)); T=lambda a,h,d:V((x+a*c+d*s,h,z-a*s+d*c)); f=(T(0,0,1)-T(0,0,0)); 
    b.beam([T(0,0,0),T(0,.22,0)],[f]*2,.95,.8,'brass2'); b.beam([T(0,.22,0),T(0,1.35,0)],[f]*2,.5,.42,'verd'); b.beam([T(0,1.3,-.02),T(0,1.95,-.02)],[f]*2,.95,.5,'brass'); b.beam([T(0,1.42,-.28),T(0,1.84,-.28)],[f]*2,.62,.06,'dark')
    e=T(.05,2.42 if up else 1.05,-.62); b.beam([T(.05,1.63,-.24),e],[T(1,0,0)-T(0,0,0)]*2,.11,.11,'inlay'); o=b.done(MT)
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2,radius=.17,location=uu(*e)); bpy.context.object.data.materials.append(MT['red2']); q=T(0,2.16,.05); bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2,radius=.2,location=uu(*q)); bpy.context.object.data.materials.append(MT['on' if lit else 'off'])
    if lit: lamp(q.x,q.y+.35,q.z-.3,60,'#ffc271'); halo(q.x,q.y,q.z-.1,.9,'#ffb75a',.8)
MT['red2']=smat('red2','#d8352a',.3)
def shadowman(n,clip,fr,x,y,z,k,rot,c='#06202c',em=0):
    a,me=char(n,clip,fr); m=smat('shd',c,.9,em); [me.material_slots.__getitem__(i).__setattr__('material',m) for i in range(len(me.material_slots))]; e=bpy.data.objects.new('e',None); C.objects.link(e); e.location=uu(x,y,z); e.rotation_euler=Euler([math.radians(q) for q in rot],'XYZ'); e.scale=(k,)*3; a.parent=e; return a,me
def bubbles(x,y,z,n,sp,r=.07):
    m=smat('bub','#c9f4ff',.1,.5)
    for _ in range(n): bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2,radius=r*rn.uniform(.4,1.6),location=uu(x+rn.gauss(0,sp[0]),y+rn.gauss(0,sp[1]),z+rn.gauss(0,sp[2]))); bpy.context.object.data.materials.append(m)
def camera(p,q,lens): CAMP[0]=uu(*p); cam(p,q,lens)
def scenery(h,n=60,near=5.5,kc=('#2a8a5a','#46a85c')):
    RK=[smat('rk%d'%i,c,.95) for i,c in enumerate(('#2b5f72','#23506a','#377486'))]; KM=[smat('k%d'%i,c,.8) for i,c in enumerate(kc)]; CO=[smat('co%d'%i,c,.7,.12) for i,c in enumerate(('#ff7e6b','#ffb14e','#c77bff','#ff6fa8','#57e0c8'))]
    for i in range(n):
        z=rn.uniform(2,95); sd=rn.choice((-1,1)); d=near+rn.random()**1.6*30; x=path(z).x+sd*d; y=h(x,z); t=rn.random()
        if t<.38: s=rn.uniform(.8,2.6)*(1+d/22); boulder(x,y+s*.2,z,(s,s*rn.uniform(.7,1.5),s),RK)
        elif t<.70: kelp(x,y,z,rn.uniform(3,8),KM)
        else: coral(x,y,z,rn.uniform(1.0,2.2),rn.choice(CO))
def flexman(clip,fr,x,z,yaw,k=1.0): a,me=char('Flex',clip,fr); put(a,x,0,z,yaw,k); return a,me
SEE=dict(l1=1,eyes=1,run=1); H,VV=1200,1050
exec(open(os.path.dirname(os.path.abspath(__file__))+'/tn_%s.py'%which).read())
sc.render.engine='CYCLES'; sc.cycles.samples=S; sc.cycles.use_denoising=True; sc.cycles.max_bounces=6; sc.cycles.transparent_max_bounces=40; sc.cycles.sample_clamp_indirect=4; sc.cycles.caustics_reflective=False; sc.render.resolution_x=H; sc.render.resolution_y=VV; sc.render.resolution_percentage=int(K*100); sc.view_settings.view_transform='Standard'; sc.render.filepath=f'/tmp/tn_{which}.png'; bpy.ops.render.render(write_still=True)
