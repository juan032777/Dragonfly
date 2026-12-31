FOG='#0a2a3c'; FD=34; world('#14506a','#04121e',1.0,.35); R=8.2; CZ=8.0; camera((-.9,1.2,-1.5),(.45,5.75,14),21)
for m in list(bpy.data.materials):
    for n in (m.node_tree.nodes if m.node_tree else []):
        if n.type=='EMISSION' and any(l.to_node.type=='MIX_SHADER' for l in n.outputs[0].links): n.inputs[0].default_value=hx(FOG)+[1]
path=lambda z: V((0,0,z))
h=bed(cols=('#1c5668','#23646f','#174757'),flatw=9.5); surface(30,'#0e4358','#2f8b9c',.5)
b=B(); c=V((0,0,CZ)); NM=12
def dp(a,e,r=R): return c+V((math.cos(a)*math.cos(e)*r,1.0+math.sin(e)*r*.86,math.sin(a)*math.cos(e)*r))
for i in range(NM):
    a=math.tau*(i+.5)/NM
    if math.sin(a)<-.5: continue
    P=[dp(a,math.radians(e)) for e in range(-6,91,8)]; b.beam(P,[(q-c).normalized() for q in P],.24,.26,'brass'); b.beam([q+(q-c).normalized()*.17 for q in P],[(q-c).normalized() for q in P],.40,.08,'brass2')
    q=dp(a,math.radians(14),R-.45); o_=(q-c).normalized(); front=math.sin(a)>-.35
    if front:
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2,radius=.19,location=uu(*q)); bpy.context.object.data.materials.append(MT['on']); bpy.context.object.visible_shadow=False; lamp(q.x-o_.x*.3,q.y,q.z-o_.z*.3,75,'#ffc271'); halo(q.x,q.y,q.z,.95,'#ffb75a',.6)
    f=c+V((math.cos(a)*(R-.45),0,math.sin(a)*(R-.45))); b.beam([f+V((0,-.1,0)),f+V((0,1.0,0))],[V((-math.cos(a),0,-math.sin(a)))]*2,.7,.5,'brass2'); b.beam([f+V((0,1,0)),f+V((0,1.13,0))],[V((-math.cos(a),0,-math.sin(a)))]*2,.84,.62,'brass')
for e in (-4,28,56): P=[dp(math.radians(-15+210*k/44),math.radians(e)) for k in range(45)]; b.beam(P,[(q-c).normalized() for q in P],.13,.13,'verd' if e==28 else 'brass')
for i in range(NM*2):
    if math.sin(math.tau*(i+.5)/(NM*2))<-.45: continue
    for j in range(8): a,a2=math.tau*(i+.0)/(NM*2),math.tau*(i+1)/(NM*2); e,e2=[math.radians(-5+95*k/8) for k in(j,j+1)]; b.quad(dp(a,e),dp(a2,e),dp(a2,e2),dp(a,e2),'glass')
RI=[0,1.7,3.4,5.1,6.6,8.0]
for j in range(5):
    n=[8,12,18,24,30][j]
    for i in range(n): a,a2=math.tau*i/n+.012*(6-j)*.5,math.tau*(i+1)/n; r1,r2=RI[j]+.04,RI[j+1]; f=lambda r,a: c+V((math.cos(a)*r,0,math.sin(a)*r)); b.quad(f(r1,a),f(r1,a2),f(r2,a2),f(r2,a),'inlay' if j==2 and i%3==0 else ['stone','stone2','stone3'][(i*5+j)%3])
b.quad(*[c+V((x,-.04,z)) for x,z in((-8,-8),(8,-8),(8,8),(-8,8))],'dark'); b.quad(*[V((x,-.0,z)) for x,z in((-3.5,-9),(3.5,-9),(3.5,1),(-3.5,1))],'stone2'); b.done(MT)
scenery(h,40,10)
# the Leviathan, only half seen
halo(0,22,72,60,'#3fb3c4',.62,1.2); halo(-15,30,64,24,'#c9fff4',.95,1.6); halo(17,14,66,20,'#5fd0d8',.45,1.6)
LV=[smat('lv%d'%i,c_,r_,0,fog=170) for i,(c_,r_) in enumerate((('#0b2430',.42),('#0f2f3c',.36),('#081b26',.5)))]; LM={'l%d'%i:m for i,m in enumerate(LV)}
LM.update(tong=smat('tong','#8a1f2c',.3,.03,fog=170),gum=smat('gum','#3a0a10',.35,0,fog=170),tooth=smat('tooth','#d8dcc4',.35,.03,fog=170),red=glow('er','#ff1206',5.5),core=glow('ec','#ff6a2a',7),slit=glow('es','#050000',1),fin=smat('fin','#123a44',.6,0,fog=170))
BK=smat('bk','#03090f',1,0,fog=420); BK.node_tree.nodes['Principled BSDF'].inputs['Specular IOR Level'].default_value=0
for k_ in ('l0','l1','l2','gum','tong','tooth','fin'): LM[k_]=BK
E0=V((.3,0,26)); b=B(); pk=lambda:'l%d'%rn.randrange(3)
def loft(ST,up):
    R=[]
    for z,w,yt,yb in ST:
        h=yt-yb; half=[(0,yt),(.38,yt-.10*h),(.80,yt-.34*h),(1.0,yt-.70*h),(.93,yb),(.55,yb+.22*h),(0,yb+.30*h)] if up else [(0,yb),(.40,yb+.06*h),(.82,yb+.34*h),(1.0,yb+.72*h),(.92,yt),(.55,yt-.24*h),(0,yt-.32*h)]
        R.append([E0+V((x*w,y,z)) for x,y in half]+[E0+V((-x*w,y,z)) for x,y in half[-2:0:-1]])
    n=len(R[0])
    for a in range(len(R)-1):
        for k in range(n): m='gum' if k in(4,5,6,7) else pk(); A,B_,C_,D=R[a][k],R[a][(k+1)%n],R[a+1][(k+1)%n],R[a+1][k]; b.tri(A,B_,C_,m); b.tri(A,C_,D,m)
    for k in range(1,n-1): b.tri(R[0][0],R[0][k],R[0][k+1],pk())
def itp(ST,z):
    for p,q in zip(ST,ST[1:]):
        if p[0]<=z<=q[0]: t=(z-p[0])/(q[0]-p[0]); return [p[i]+(q[i]-p[i])*t for i in range(4)]
UP=[(-9.6,.8,8.0,7.0),(-8.8,2.0,8.9,6.5),(-7.2,2.5,9.2,6.8),(-5.2,2.7,9.7,7.1),(-3.2,3.5,11.0,7.0),(-1.2,5.0,12.9,6.7),(1.5,6.2,14.0,6.5),(6,5.6,13.6,6.2)]
LO=[(-8.4,.8,2.7,1.7),(-7.4,1.9,3.1,1.3),(-5,2.4,3.6,1.3),(-2,3.4,4.5,1.7),(1.5,5.0,5.8,2.4),(5,5.2,6.6,3.2)]
loft(UP,True); loft(LO,False)
def spike(p,d,L,w,m,n=5,bend=V((0,0,0))):
    d=d.normalized(); u=d.orthogonal().normalized(); v=d.cross(u); P=[p+d*L*t+bend*L*t*t for t in(0,.35,.7,1)]; W_=[w,w*.8,w*.42,.01]
    for q in range(3):
        for k in range(n): a,a2=k*math.tau/n,(k+1)*math.tau/n; f=lambda P_,r,a:P_+(u*math.cos(a)+v*math.sin(a))*r; b.quad(f(P[q],W_[q],a),f(P[q],W_[q],a2),f(P[q+1],W_[q+1],a2),f(P[q+1],W_[q+1],a),m if isinstance(m,str) else m())
for s_ in(-1,1):
    for k in range(12):
        z=-9.0+k*.74; _,w,yt,yb=itp(UP,z); L=(2.5 if k in(1,4) else 1.0+.7*((k*7)%3)/2)*(1-.03*k); spike(E0+V((s_*w*.90,yb+.12,z)),V((s_*.06,-1,-.10)),L*.01,.01,'tooth',5,V((-s_*.05,0,.16)))
    for k in range(10):
        z=-8.0+k*.8; _,w,yt,yb=itp(LO,z); L=2.0 if k in(0,3) else .8+.6*((k*5)%3)/2; spike(E0+V((s_*w*.88,yt-.12,z)),V((s_*.10,1,-.12)),L*.01,.01,'tooth',5)
    for k,(x,y,z,dx,dy,dz,L,w) in enumerate(((3.0,13.6,0,.42,.75,.55,8.5,1.05),(5.4,11.8,1.0,.90,.45,.6,7.5,.95),(6.0,8.6,2.0,1.0,.02,.6,5.6,.75),(1.2,13.8,-.6,.10,.8,.5,4.0,.55),(5.0,4.4,1.8,.95,-.30,.4,4.2,.6))): spike(E0+V((s_*x,y,z)),V((s_*dx,dy,dz)),L,w,pk,6,V((-s_*.12,.22,0)))
    spike(E0+V((s_*1.0,10.6,-4.6)),V((s_*.35,.8,.3)),1.3,.35,pk); spike(E0+V((s_*1.2,9.5,-7.4)),V((s_*.3,.9,.3)),1.0,.3,pk)
    # brow: a heavy ridge that comes down to the middle
    BR=[E0+V((s_*x,y,z)) for x,y,z in((.9,9.95,-4.9),(2.2,10.75,-4.5),(3.7,11.75,-3.6),(5.4,12.9,-1.9),(6.8,14.3,.4))]; b.beam(BR,[V((0,1,-.3)).normalized()]*5,1.5,.75,'l2')
    # eye: a narrow burning slit under it
    c0=E0+V((s_*2.95,10.15,-4.62)); ax=V((s_*.86,.50,.30)).normalized(); ay=V((-s_*.50,.86,.05)).normalized(); nf=V((0,0,-1)); N_=18
    lens=lambda L,H_,off:[c0+ax*(L*math.cos(q*math.tau/N_))+ay*(H_*math.sin(q*math.tau/N_)*(abs(math.sin(q*math.tau/N_))**.25)*(1 if math.sin(q*math.tau/N_)<0 else .62))+nf*off for q in range(N_)]
    for L,H_,off,m in((1.42,.62,.0,'red'),(.80,.46,.05,'core'),(.115,.60,.10,'slit')): P=lens(L,H_,off); [b.tri(c0+nf*off,P[q],P[(q+1)%N_],m) for q in range(N_)]
    PL=[c0+V((s_*.9,.1,.35))+ax*(3.1*math.cos(q*math.tau/14))+ay*(1.9*math.sin(q*math.tau/14)) for q in range(14)]; [b.tri(c0+V((s_*.9,.1,.35)),PL[q],PL[(q+1)%14],'l0') for q in range(14)]
    p=c0; halo(p.x,p.y,p.z-1.0,3.2,'#ff1a08',.42,1.8); lamp(p.x*.5,6.2,12.5,70,'#ff2010',.5)
    # frill at the cheek
    root=E0+V((s_*5.6,9.0,2.6)); tips=[root+V((s_*math.cos(a)*L,math.sin(a)*L,1.5)) for a,L in((1.15,7.0),(.72,8.2),(.30,8.0),(-.12,6.8),(-.52,5.0))]
    for q in range(4): mid=root+((tips[q]+tips[q+1])/2-root)*.72; b.tri(root,tips[q],mid,'fin'); b.tri(root,mid,tips[q+1],'fin')
    for t_ in tips: spike(root,t_-root,(t_-root).length*1.06,.28,pk,4)
# throat, glowing a little
[b.tri(E0+V((0,6.4,3.6)),E0+V((math.cos(q*math.tau/12)*4.6,6.6+math.sin(q*math.tau/12)*5.6,3.2)),E0+V((math.cos((q+1)*math.tau/12)*4.6,6.6+math.sin((q+1)*math.tau/12)*5.6,3.2)),'gum') for q in range(12)]
# tongue
for q in range(6): z0,z1=[3-1.75*k for k in(q,q+1)]; f=lambda z,x:E0+V((x*(1.5-.16*(3-z)*.6),3.9+.12*(3-z)*(.5+.1*(3-z))-abs(x)*.25,z)); [b.quad(f(z0,x),f(z0,x+1),f(z1,x+1),f(z1,x),'tong') for x in(-1,0)]
b.done(LM)
# light from the dome on teeth and jaw, cold light of the storm from behind


b=B(); [b.tri(E0+V((0,12.1,3.4)),E0+V((math.cos(q*math.tau/16)*7.6,12.1+math.sin(q*math.tau/16)*4.3,3.4)),E0+V((math.cos((q+1)*math.tau/16)*7.6,12.1+math.sin((q+1)*math.tau/16)*4.3,3.4)),'l0') for q in range(16)]; b.done(LM)
# the body, loop after loop in the dark
b=B()
def coil(P,r0,r1):
    N=len(P)-1; R=[]
    for q,p in enumerate(P):
        d=(P[min(q+1,N)]-P[max(q-1,0)]).normalized(); u=d.cross(V((0,0,1))).normalized(); v=d.cross(u); r=r0+(r1-r0)*q/N; R.append([p+(u*math.cos(k*math.tau/9)+v*math.sin(k*math.tau/9))*r for k in range(9)])
        if q%2==0 and q<N: o_=u if u.y>0 else -u; spike(p+o_*r*.8,o_+d*-.5,r*1.0,r*.28,pk,4)
    for q in range(N): [b.quad(R[q][k],R[q][(k+1)%9],R[q+1][(k+1)%9],R[q+1][k],pk()) for k in range(9)]
coil([V((13+13*math.cos(t),12+13*math.sin(t),46+t)) for t in[2.7-k*.22 for k in range(17)]],3.9,2.6)
coil([V((-21+11*math.cos(t),8+12*math.sin(t),52-t)) for t in[.2+k*.24 for k in range(15)]],3.0,2.0)
b.done(LM)
switch(-4.7,6.6,-30,True); a,_=flexman('Idle',10,-2.15,4.6,168); lamp(-3.4,3.6,1.4,190,'#ffdba6',.6); lamp(2.2,3.4,1.2,70,'#9fe0ff',.6)
def chest(x,z,yaw,k):
    b=B(); cy,sy=math.cos(math.radians(yaw)),math.sin(math.radians(yaw)); T=lambda a,h,d:V((x+(a*cy+d*sy)*k,h*k,z+(-a*sy+d*cy)*k)); bx=lambda x0,x1,y0,y1,z0,z1,m:[b.quad(*[T(*q) for q in f],m) for f in(((x0,y0,z0),(x1,y0,z0),(x1,y1,z0),(x0,y1,z0)),((x0,y0,z1),(x1,y0,z1),(x1,y1,z1),(x0,y1,z1)),((x0,y0,z0),(x0,y0,z1),(x0,y1,z1),(x0,y1,z0)),((x1,y0,z0),(x1,y0,z1),(x1,y1,z1),(x1,y1,z0)),((x0,y1,z0),(x1,y1,z0),(x1,y1,z1),(x0,y1,z1)))]
    bx(-.8,.8,0,.62,-.45,.45,'wd'); [bx(q-.09,q+.09,-.01,.64,-.48,.48,'inlay') for q in(-.68,0,.68)]; bx(-.83,.83,.56,.68,-.48,.48,'inlay'); 
    for i in range(6): t0,t1=math.radians(62+20*i),math.radians(82+20*i); P=lambda t,q,r=.5:T(q,.68+math.sin(t)*r*1.0,.45+math.cos(t)*r+.12); b.quad(P(t0,-.8),P(t0,.8),P(t1,.8),P(t1,-.8),'wd'); [b.quad(P(t0,q-.09,.53),P(t0,q+.09,.53),P(t1,q+.09,.53),P(t1,q-.09,.53),'inlay') for q in(-.68,0,.68)]
    o=b.done(dict(MT,wd=smat('wd','#8a4a28',.6,fog=110)))
    G=smat('coin','#ffc93a',.25,.5,fog=False,metal=.6); [(bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1,radius=.13*k*rn.uniform(.7,1.2),location=uu(*T(rn.uniform(-.68,.68),.66+rn.uniform(-.05,.16),rn.uniform(-.34,.34)))),bpy.context.object.data.materials.append(G)) for _ in range(46)]; p=T(0,1.0,-.1); lamp(*p,70,'#ffd060'); halo(p.x,p.y,p.z-.3,1.3,'#ffd060',.5)
chest(4.0,6.7,24,1.1)
sc.frame_set(10)
