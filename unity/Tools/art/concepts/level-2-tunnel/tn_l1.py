
def swimmer(O=V((3.0,9.6,7.6)),k=.92):
    m=smat('sw','#04202c',.9,fog=False); b=B(); sp=lambda t:O+V((1.9-4.6*t,.55*math.sin(t*5.2+.5)*(.35+t),.5-1.0*t))*k
    prof=lambda t:(.17+.17*math.sin(min(1,t/.16)*math.pi/2) if t<.16 else .34-.11*math.sin((t-.16)/.2*math.pi) if t<.36 else .36*(1-(t-.36)/.64)**.75+.05)*k
    N=28; R=[]
    for q in range(N+1):
        t=q/N; p=sp(t); r=prof(t); R.append([p+V((0,math.cos(a)*r,math.sin(a)*r)) for a in [u*math.tau/8 for u in range(8)]])
    for q in range(N): [b.quad(R[q][u],R[q][(u+1)%8],R[q+1][(u+1)%8],R[q+1][u],'m') for u in range(8)]
    def leaf(p,ang,L,w,bend=.25):
        P=[p+V((-math.cos(ang+bend*u/7)*L*u/7,math.sin(ang+bend*u/7)*L*u/7,0)) for u in range(8)]
        for u in range(7): f=lambda x:w*math.sin(math.pi*min(1,(x/7)**.75))+.01; n=V((math.sin(ang),math.cos(ang),0)); b.quad(P[u]-n*f(u),P[u]+n*f(u),P[u+1]+n*f(u+1),P[u+1]-n*f(u+1),'m')
    e=sp(1); [leaf(e,a,1.55*k,.30*k,s) for a,s in((.62,.55),(-.62,-.55),(.18,.1),(-.18,-.1))]; leaf(sp(.42)+V((0,.25*k,0)),.7,.8*k,.16*k)
    h=sp(0)+V((.34,.13,0))*k; bpy.ops.mesh.primitive_uv_sphere_add(segments=16,ring_count=10,radius=.31*k,location=uu(*h)); o=bpy.context.object; o.scale=(1.15,1,1); o.data.materials.append(m); bpy.ops.object.shade_smooth()
    for w in range(9): leaf(h+V((-.05,.22-.05*w,0))*k,.42-.10*w,(1.75-.08*w)*k,.075*k,-.5+.08*w)
    sh=sp(.10); [b.beam([sh+V((0,.1*z_,0)),sh+V((-.55,-.38 if z_<0 else .40,0))*k,sh+V((-1.15,-.42 if z_<0 else .52,0))*k],[V((0,0,1))]*3,.13*k,.1*k,'m') for z_ in(-1,)]; b.done(dict(m=m))

FD=62; world('#46c3cf','#0a3550',1.0,.6); camera((-.7,1.75,-7.6),(1.3,3.35,8),23)
h=bed(cols=('#2b7f86','#35938f','#226d78')); surface(22,'#2596a8','#b8fbf4',1.0)
tunnel(-9,87,5,on=lambda z:z<=22)
scenery(h,95,5.0)
for x,z,s in((-16,34,.35),(12,50,.4),(-34,60,.4),(34,34,.3)): shaft(x,z,-2,24,1.6,6,'#a8fff4',s)
switch(-2.75,2.2,-38,True); flexman('Idle',4,-1.35,1.2,205)
swimmer(); halo(2.6,16,24,10,'#b8fff4',.8,1.5)
K_.crab((2.1,.06,15),20,.8)
sc.frame_set(4)
