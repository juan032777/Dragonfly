# a forest stream at night: used for the ambush and for the stolen light (never the siren's pond: that would give her away)
from mv2 import *
from f9 import box
FOR=place('forest',keep=lambda c:(c[:,2]<30)&(np.abs(c[:,1])<150)&(np.hypot(c[:,0],c[:,1])>9.0)); 
def _grass():
    P,N,M=FOR; a=np.linalg.norm(np.cross(P[:,1]-P[:,0],P[:,2]-P[:,0]),axis=1); k=(np.abs(P[...,2]).max(1)<.8)&(N[:,0,2]>.9)&(np.hypot(P.mean(1)[:,0],P.mean(1)[:,1])<40); m=np.bincount(M[k],a[k]).argmax(); g=[]
    for i in range(-26,26):
        for j in range(-26,26): q=[(i,j),(i+1,j),(i+1,j+1),(i,j+1)]; q=[(x*1.0,y*1.0+0,-.02) for x,y in q]; g+=[[q[0],q[1],q[2]],[q[0],q[2],q[3]]]
    g=np.array(g,F); n=np.zeros_like(g); n[...,2]=1; return g,n,np.full(len(g),m)
_c=FOR[0].mean(1); _k=~((_c[:,1]>5.4)&(_c[:,1]<12.4)&(np.abs(_c[:,0])<44)&(_c[:,2]<1.2)&(FOR[0].reshape(-1,9)[:,[2,5,8]].max(1)>.03)); FOR=tuple(q[_k] for q in FOR); GR=_grass(); FOR=tuple(np.concatenate(q) for q in zip(FOR,GR))
FOR2=(FOR[0]@RZ(180).T,FOR[1]@RZ(180).T,FOR[2])
def _water():
    n=44; xs=np.linspace(-44,44,n+1); P=[]; e=lambda x,s:-9.0+.9*S_(x*.35)+s*(2.9+.5*S_(x*.8+1))
    for a,b in zip(xs,xs[1:]): p=[uu((a,.10,e(a,-1))),uu((b,.10,e(b,-1))),uu((b,.10,e(b,1))),uu((a,.10,e(a,1)))]; P+=[[p[0],p[1],p[2]],[p[0],p[2],p[3]]]
    P=np.array(P,F); N=np.zeros_like(P); N[...,2]=1; w=(P,N,np.full(len(P),reg([[*hx('#1b58a6'),*(hx('#1b58a6')*.10),.85,0]]))); o=[w]
    bk=np.array(P); bk[...,2]-=.05; c=bk.reshape(-1,3); c[:,1]=(c[:,1]-9.0)*1.22+9.0; o.append((bk,N.copy(),np.full(len(P),reg([[*hx('#4a4436'),0,0,0,.2,0]])))); r=np.random.default_rng(5); st=[sph(k,0,.25,7,5) for k in('#7a86a0','#5f6a86','#8d97ac')]
    for i in range(90): x=r.uniform(-20,20); s=r.choice([-1,1]); z=e(x,s)+s*r.uniform(-.1,.6); q=st[i%3]; k=r.uniform(.10,.42); o.append((q[0]*V3(k*1.4,k,k*.7)+uu((x,.08,z)),q[1],q[2]))
    P,N,M=[np.concatenate(q) for q in zip(*o)]; return cutup(P.astype(F),N.astype(F),M,1.1)
WAT=_water()
def stream(s,back=False): s.put(FOR); s.put(WAT); (s.put(FOR2) if back else 0)
def glints(s,t,k=1.):
    q=np.random.default_rng(4); sg=[]
    for _ in range(70): x,z,b=q.uniform(-9,9),q.uniform(-11.2,-6.9),q.random(); w=max(0,S_(t*2.2+b*30+x*3)); l=.10+.22*b; sg.append((uu((x-l,.115,z)),uu((x+l,.115,z)),.014,.5*w))
    s.lines(sg,'#7fc4ff',(.85,.95,1),.7*k)
def rings(s,x,z,t0,t,n=5,gap=.55,k=1.,sp=1.2,y=.12):
    sg=[]
    for j in range(n):
        u=(t-t0-j*gap)
        if 0<u<3.2: R=.15+u*sp; P=[uu((x+math.cos(a)*R,y,z+math.sin(a)*R)) for a in np.linspace(0,6.2832,49)]; sg+=[(a,b,.03,(1-u/3.2)*k) for a,b in zip(P,P[1:])]
    if sg: s.lines(sg,'#7fe0ff',(.9,1,1),.8,False)
