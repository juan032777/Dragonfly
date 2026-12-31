FOG='#0a2a3c'; FD=34; world('#14506a','#04121e',1.0,.35); R=8.2; CZ=8.0; camera((-1.5,1.35,-1.6),(.25,4.9,14),19)
for m in list(bpy.data.materials):
    for n in (m.node_tree.nodes if m.node_tree else []):
        if n.type=='EMISSION' and any(l.to_node.type=='MIX_SHADER' for l in n.outputs[0].links): n.inputs[0].default_value=hx(FOG)+[1]
path=lambda z: V((0,0,z))
h=bed(cols=('#1c5668','#23646f','#174757'),flatw=9.5); surface(30,'#0e4358','#2f8b9c',.5)
b=B(); c=V((0,0,CZ)); NM=14
def dp(a,e,r=R): return c+V((math.cos(a)*math.cos(e)*r,1.0+math.sin(e)*r*.86,math.sin(a)*math.cos(e)*r))
for i in range(NM):
    a=math.tau*(i+.5)/NM
    if math.sin(a)<-.5: continue
    P=[dp(a,math.radians(e)) for e in range(-6,91,8)]; b.beam(P,[(q-c).normalized() for q in P],.24,.26,'brass'); b.beam([q+(q-c).normalized()*.17 for q in P],[(q-c).normalized() for q in P],.40,.08,'brass2')
    q=dp(a,math.radians(33),R-.45); o_=(q-c).normalized(); front=math.sin(a)>-.35
    if front:
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2,radius=.19,location=uu(*q)); bpy.context.object.data.materials.append(MT['on']); bpy.context.object.visible_shadow=False; lamp(q.x-o_.x*.3,q.y,q.z-o_.z*.3,75,'#ffc271'); halo(q.x,q.y,q.z,.95,'#ffb75a',.6)
    f=c+V((math.cos(a)*(R-.45),0,math.sin(a)*(R-.45))); b.beam([f+V((0,-.1,0)),f+V((0,1.0,0))],[V((-math.cos(a),0,-math.sin(a)))]*2,.7,.5,'brass2'); b.beam([f+V((0,1,0)),f+V((0,1.13,0))],[V((-math.cos(a),0,-math.sin(a)))]*2,.84,.62,'brass')
for e in (-4,28,56): P=[dp(math.radians(-12.86+205.72*k/44),math.radians(e)) for k in range(45)]; b.beam(P,[(q-c).normalized() for q in P],.13,.13,'verd' if e==28 else 'brass')
for i in range(NM*2):
    if math.sin(math.tau*(i+.5)/(NM*2))<-.45: continue
    for j in range(8): a,a2=math.tau*(i+.0)/(NM*2),math.tau*(i+1)/(NM*2); e,e2=[math.radians(-5+95*k/8) for k in(j,j+1)]; b.quad(dp(a,e),dp(a2,e),dp(a2,e2),dp(a,e2),'glass')
RI=[0,1.7,3.4,5.1,6.6,8.0]
for j in range(5):
    n=[8,12,18,24,30][j]
    for i in range(n): a,a2=math.tau*i/n+.012*(6-j)*.5,math.tau*(i+1)/n; r1,r2=RI[j]+.04,RI[j+1]; f=lambda r,a: c+V((math.cos(a)*r,0,math.sin(a)*r)); b.quad(f(r1,a),f(r1,a2),f(r2,a2),f(r2,a),'inlay' if j==2 and i%3==0 else ['stone','stone2','stone3'][(i*5+j)%3])
b.quad(*[c+V((x,-.04,z)) for x,z in((-8,-8),(8,-8),(8,8),(-8,8))],'dark'); b.quad(*[V((x,-.0,z)) for x,z in((-3.5,-9),(3.5,-9),(3.5,1),(-3.5,1))],'stone2'); b.done(MT)
scenery(h,40,10)
# somebody big
halo(2,17,60,44,'#4fc3cf',.75,1.3); halo(-9,24,58,20,'#c9fff4',.7,1.8)
EY=V((.05,9.9,22)); LV=[smat('lv%d'%i,c_,.45,0,fog=150) for i,c_ in enumerate(('#06141f','#0a1c2a','#04101a'))]
def lump(x,y,z,s,rx=0,rz=0,k=.35,sub=3):
    bm=bmesh.new(); bmesh.ops.create_icosphere(bm,subdivisions=sub,radius=1); o0=V((rn.random()*30,0,0))
    for v in bm.verts: v.co*=1+k*noise.noise(v.co*1.6+o0)
    me=bpy.data.meshes.new('l'); [f.__setattr__('material_index',rn.randrange(3)) for f in bm.faces]; bm.to_mesh(me); bm.free(); [me.materials.append(m) for m in LV]; o=bpy.data.objects.new('l',me); C.objects.link(o); o.location=uu(x,y,z); o.scale=(s[0],s[2],s[1]); o.rotation_euler=(rx,0,rz); return o
lump(EY.x,EY.y+.6,EY.z+8.6,(13.5,8.2,7)); lump(EY.x,EY.y-3.4,EY.z+3.6,(9.5,4.2,6)); lump(EY.x,EY.y-6.2,EY.z+4.5,(8.0,2.4,5))
def horn(x0,y0,z0,dx,dy,L,w):
    b=B(); P=[V((x0+dx*L*t,y0+dy*L*t+math.sin(t*2.6)*L*.16,z0+t*2.5)) for t in[i/9 for i in range(10)]]
    for i in range(9):
        r1,r2=w*(1-i/9)**.8+.03,w*(1-(i+1)/9)**.8+.03; A=lambda p,r:[p+V((math.cos(k*math.tau/6)*r,math.sin(k*math.tau/6)*r,0)) for k in range(6)]; a_,b_=A(P[i],r1),A(P[i+1],r2)
        for k in range(6): b.quad(a_[k],a_[(k+1)%6],b_[(k+1)%6],b_[k],'l%d'%(k%3))
    b.done({'l%d'%i:m for i,m in enumerate(LV)})
for s in(-1,1):
    horn(EY.x+s*7.5,EY.y+5.2,EY.z+4,s*.62,.8,9.5,1.7); horn(EY.x+s*11.5,EY.y+.8,EY.z+5,s*.97,.2,8.5,1.3); horn(EY.x+s*2.6,EY.y+7.4,EY.z+4,s*.25,.95,5.5,1.0)
    ex=EY.x+s*4.3; 
    me=bmesh.new(); bmesh.ops.create_icosphere(me,subdivisions=4,radius=1); m_=bpy.data.meshes.new('eye'); 
    for f in me.faces: f.smooth=True
    me.to_mesh(m_); me.free(); m_.materials.append(EM:=globals().get('EM') or glow('eye','#ff1408',3.0)); o=bpy.data.objects.new('eye',m_); C.objects.link(o); o.location=uu(ex,EY.y,EY.z); o.scale=(2.55,.9,1.75); o.rotation_euler=(0,-s*math.radians(16),0)
    b=B(); r=math.radians(16)*s; T=lambda u,v,d=0: V((ex+u*math.cos(r)-v*math.sin(r),EY.y+u*math.sin(r)+v*math.cos(r),EY.z-1.15+d))
    ring_=[T(.30+math.cos(k*math.tau/20)*1.18,math.sin(k*math.tau/20)*1.32) for k in range(20)]; ctr=T(.30,0,-.02); [b.tri(ctr,ring_[k],ring_[(k+1)%20],'iris') for k in range(20)]
    sl=[(0,1.28),(.27,.4),(.27,-.4),(0,-1.28),(-.27,-.4),(-.27,.4)]; [b.tri(T(.30,0,-.09),T(sl[k][0]+.30,sl[k][1],-.07),T(sl[(k+1)%6][0]+.30,sl[(k+1)%6][1],-.07),'slit') for k in range(6)]
    b.done(dict(iris=glow('iris%d'%s,'#ffb02a',3.0),slit=glow('slit%d'%s,'#120204',1)))
    r2=math.radians(20)*s; U=lambda u,v,d: V((ex+u*math.cos(r2)-v*math.sin(r2),EY.y+u*math.sin(r2)+v*math.cos(r2),EY.z+d)); b=B(); b.beam([U(-3.0*s,1.55,-1.6),U(-1.2*s,1.75,-1.9),U(1.0*s,1.85,-1.8),U(3.2*s,2.0,-1.0)],[V((0,1,0))]*4,1.6,1.5,'l0'); b.done({'l0':LV[2]})
    halo(ex,EY.y,EY.z-2.2,5.6,'#ff2a18',.34,1.7); lamp(ex*.6,5.6,12.2,170,'#ff2a18',.6)
switch(-3.5,6.4,-30,True); a,_=flexman('Idle',10,-.5,3.7,176); lamp(-2.6,3.6,.4,170,'#ffdba6',.6); lamp(2.2,3.4,1.2,70,'#9fe0ff',.6)
def chest(x,z,yaw,k):
    b=B(); cy,sy=math.cos(math.radians(yaw)),math.sin(math.radians(yaw)); T=lambda a,h,d:V((x+(a*cy+d*sy)*k,h*k,z+(-a*sy+d*cy)*k)); bx=lambda x0,x1,y0,y1,z0,z1,m:[b.quad(*[T(*q) for q in f],m) for f in(((x0,y0,z0),(x1,y0,z0),(x1,y1,z0),(x0,y1,z0)),((x0,y0,z1),(x1,y0,z1),(x1,y1,z1),(x0,y1,z1)),((x0,y0,z0),(x0,y0,z1),(x0,y1,z1),(x0,y1,z0)),((x1,y0,z0),(x1,y0,z1),(x1,y1,z1),(x1,y1,z0)),((x0,y1,z0),(x1,y1,z0),(x1,y1,z1),(x0,y1,z1)))]
    bx(-.8,.8,0,.62,-.45,.45,'wd'); [bx(q-.09,q+.09,-.01,.64,-.48,.48,'inlay') for q in(-.68,0,.68)]; bx(-.83,.83,.56,.68,-.48,.48,'inlay'); 
    for i in range(6): t0,t1=math.radians(62+20*i),math.radians(82+20*i); P=lambda t,q,r=.5:T(q,.68+math.sin(t)*r*1.0,.45+math.cos(t)*r+.12); b.quad(P(t0,-.8),P(t0,.8),P(t1,.8),P(t1,-.8),'wd'); [b.quad(P(t0,q-.09,.53),P(t0,q+.09,.53),P(t1,q+.09,.53),P(t1,q-.09,.53),'inlay') for q in(-.68,0,.68)]
    o=b.done(dict(MT,wd=smat('wd','#8a4a28',.6,fog=110)))
    G=smat('coin','#ffc93a',.25,.5,fog=False,metal=.6); [(bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1,radius=.13*k*rn.uniform(.7,1.2),location=uu(*T(rn.uniform(-.68,.68),.66+rn.uniform(-.05,.16),rn.uniform(-.34,.34)))),bpy.context.object.data.materials.append(G)) for _ in range(46)]; p=T(0,1.0,-.1); lamp(*p,70,'#ffd060'); halo(p.x,p.y,p.z-.3,1.3,'#ffd060',.5)
chest(3.7,6.6,24,1.15)
sc.frame_set(10)
