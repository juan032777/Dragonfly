FOG='#0c3044'; FD=52
path=lambda z: V((9*math.sin(min(max(0,z-4)/26,1)*math.pi/2)**2,0,z))
for m in list(bpy.data.materials):
    for n in (m.node_tree.nodes if m.node_tree else []):
        if n.type=='EMISSION' and any(l.to_node.type=='MIX_SHADER' for l in n.outputs[0].links): n.inputs[0].default_value=hx(FOG)+[1]
world('#1d6c84','#051a2a',1.0,.42); camera((-.35,1.6,-4.4),(.9,2.55,8),21)
h=bed(cols=('#1c5668','#23646f','#174757')); surface(22,'#125269','#3f9fae',.6)
gap={(2,9),(3,2),(4,8)}; tunnel(-9,26,5,red=True,gap=gap); scenery(h,60,5.2)
CK=glow('ck','#e8fbff',1.7); JT=smat('jet','#cdf3ff',.25,.55,fog=90); JD=smat('jd','#5cc3e6',.2,.3,fog=90)
def crack(z,a,s,n=13):
    b=B(); G=lambda t,q:arc(z+math.cos(t)*q*s,a+math.sin(t)*q*s/R0,R0-.05); RY=[]
    def ln(p,q,w0,w1): nn=(p-frame(z)[0]-V((0,CY,0))).normalized(); sd=(q-p).cross(nn).normalized(); b.quad(p-sd*w0,p+sd*w0,q+sd*w1,q-sd*w1,'ck')
    for i in range(n):
        t=math.tau*(i+rn.uniform(-.3,.3))/n; L=rn.uniform(.55,1.5); K_n=6; P=[]
        for k in range(K_n+1): P.append((t+rn.uniform(-.09,.09)*(k>0),L*k/K_n))
        for k in range(K_n): ln(G(*P[k]),G(*P[k+1]),.017*(1-k/K_n)+.004,.017*(1-(k+1)/K_n)+.003)
        RY.append((t,L))
        if rn.random()<.6: t2,q2=P[3]; ln(G(t2,q2),G(t2+rn.choice((-1,1))*.45,q2+.35),.010,.003)
    for q in(.16,.32,.52):
        for i in range(n):
            (t,L),(t2,L2)=RY[i],RY[(i+1)%n]
            if L>q and L2>q and rn.random()<.8: ln(G(t,q*rn.uniform(.9,1.1)),G(t2+(math.tau if i==n-1 else 0),q*rn.uniform(.9,1.1)),.008,.008)
    b.done(dict(ck=CK))
for z,a,s in((3.0,2.25,1.5),(3.4,.95,1.6),(7.8,1.75,1.7),(12.5,1.2,1.6),(12.5,2.4,1.6),(18,1.6,1.6)): crack(z,a,s)
D_=Dots()
def jet(z,a,s):
    p=arc(z,a); d,r=frame(z)[1:]; to=(frame(z)[0]+V((0,.0,0))-p); to=V((to.x*.72,to.y,to.z))+d*.8
    for i in range(int(900*s)):
        t=rn.random()**.8; sp=.10+.55*t; q=p+to*t+V((0,1.5*t*(1-t)*1.4,0))+V((rn.gauss(0,1),rn.gauss(0,1),rn.gauss(0,1)))*sp*.42*s; D_.add(uu(*q),rn.uniform(.02,.075)*s*(1.2-t*.4),0 if rn.random()<.62 else 1,rn.uniform(1,1.9))
    for i in range(int(110*s)): q=p+to+V((rn.gauss(0,.8),abs(rn.gauss(0,.35)),rn.gauss(0,.8))); D_.add(uu(q.x,max(.05,q.y),q.z),rn.uniform(.025,.075),0)
jet(4.6,A0+(A1-A0)*9.6/12,1.0); jet(8.5,A0+(A1-A0)*2.4/12,1.0); jet(14,A0+(A1-A0)*8.6/12,1.1)
# water on the floor, catching up
b=B(); N=70
def wy(x,z): return .07+.42*max(0,min(1,(-.6-z)/3.2))**1.2+.16*noise.noise(V((x*.9,z*1.2,2)))*min(1,max(0,(1.2-z)/2))
M_=74
for j in range(N):
    for i in range(M_):
        x0,x1=-3.6+7.2*i/M_,-3.6+7.2*(i+1)/M_; z0,z1=-5.6+6.6*j/N,-5.6+6.6*(j+1)/N; f=lambda x,z:V((x+path(z).x,wy(x,z),z)); ed=.35+.55*math.sin(x0*1.7)+.25*math.sin(x0*4.3+1)
        if z1>ed: continue
        m='fo' if z1>ed-.32 or noise.noise(V((x0*1.6,z0*1.6,7)))>.42 else ('wa' if noise.noise(V((x0*.8,z0*2,1)))>0 else 'wb'); b.tri(f(x0,z0),f(x1,z0),f(x1,z1),m); b.tri(f(x0,z0),f(x1,z1),f(x0,z1),m)
b.done(dict(fo=smat('fo','#dff8ff',.6,.12),wa=smat('wa','#2aa6cf',.12,.10),wb=smat('wb','#1b86b6',.12,.10)))
for i in range(260): x=rn.uniform(-3.2,3.2); z=rn.uniform(-2.2,.9); D_.add(uu(x,wy(x,z)+abs(rn.gauss(0,.2)),z),rn.uniform(.015,.05),0)
D_.done([JT,JD])
# the cave
e=path(26); RK=[smat('cv%d'%i,c_,.95,fog=90) for i,c_ in enumerate(('#4a4a86','#3b3b70','#5a5a9c'))]; p,d,r=frame(26)
for k in range(22): a=math.radians(-30+240*k/21); q=p+r*math.cos(a)*5.9+V((0,CY+math.sin(a)*5.7,0))+d*rn.uniform(0,1.5); s=rn.uniform(1.5,2.3); boulder(q.x,q.y,q.z,(s,s,s),RK)
for k in range(14): a=math.radians(200*k/13-10); q=p+r*math.cos(a)*4.6+V((0,CY+math.sin(a)*4.4,0))+d*4; s=rn.uniform(1.2,1.7); boulder(q.x,q.y,q.z,(s,s,s),RK)
ML=glow('ml','#54e6ff',3.2); MS=smat('mst','#d6e6ff',.8,.3,fog=False)
for sx,sz,s in((-2.0,2.5,1.5),(1.9,3.5,1.9),(-.6,6,1.2)):
    q=p+r*sx+d*sz; bpy.ops.mesh.primitive_cone_add(vertices=8,radius1=.28*s,radius2=.17*s,depth=1.3*s,location=uu(q.x,.65*s,q.z)); bpy.context.object.data.materials.append(MS); bpy.ops.mesh.primitive_uv_sphere_add(segments=12,ring_count=7,radius=.85*s,location=uu(q.x,1.3*s,q.z)); o=bpy.context.object; o.scale=(1,1,.62); o.data.materials.append(ML); lamp(q.x-d.x*1.6,1.6*s,q.z-d.z*1.6,420,'#54e6ff',.5)
q=p+d*3; halo(q.x,2.4,q.z,6.0,'#43d8ff',.7,1.6)
flexman('Run',6,.25,1.1,184,1.0); lamp(-1.6,3.4,-1.2,120,'#bfe9ff',.6)
sc.frame_set(6)
