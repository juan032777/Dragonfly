# 1. The Lullaby
from mv import *
END=25.; NX=nyx(); FO=place('forest',keep=lambda c:(c[:,2]<30)&(np.abs(c[:,1])<150)); EGG=None
C=lambda t:[k for a,k in((0,'a'),(4.6,'b'),(9.4,'c'),(12.8,'d'),(18.4,'e')) if t>=a][-1]; MOON=(-62,96,330)
MOMP=(-1.35,3.35,.6); KP=[((-2.45,1.62,-2.0),-14+170),((-.55,1.68,-2.75),174),((-3.55,1.75,-.5),140)]
def eggmesh():
    n,m=30,22; P=[]; sr=lambda b:(.62*math.sin(b)*(1-.16*math.cos(b)),-.84*math.cos(b)); g=lambda a,b:(lambda r,z:(math.cos(a)*r*(1-.16*z*0),math.sin(a)*r,z+.78))(*[(.62*math.sin(b)*(1+.16*math.cos(b))),-.84*math.cos(b)]); N=[]
    for i in range(n):
        for j in range(m):
            q=[(i/n*6.2832,j/m*3.14159),((i+1)/n*6.2832,j/m*3.14159),((i+1)/n*6.2832,(j+1)/m*3.14159),(i/n*6.2832,(j+1)/m*3.14159)]; p=[g(*x) for x in q]; nn=[(math.cos(a)*math.sin(b),math.sin(a)*math.sin(b),-math.cos(b)) for a,b in q]; P+=[[p[0],p[1],p[2]],[p[0],p[2],p[3]]]; N+=[[nn[0],nn[1],nn[2]],[nn[0],nn[2],nn[3]]]
    P=np.array(P,F); N=np.array(N,F); r=np.random.default_rng(4); c=P.mean(1); M=np.zeros(len(P),int); mats=reg([[*hx('#6a4bd0'),*(hx('#6a4bd0')*.05),.45,0],[*hx('#8f6cf0'),*(hx('#8f6cf0')*.06),.45,0]]); M[:]=(c[:,2]>1.05).astype(int)
    out=[(P,N,M+mats)]; sp=sph('#ffb23e',.5,.2,8,5)
    for _ in range(26): b=r.uniform(.5,2.7); a=r.uniform(0,6.28); s=r.uniform(.03,.075); p=g(a,b); out.append((sp[0]*s+V3(*p)*V3(.985,.985,1),sp[1],sp[2]))
    return [np.concatenate(q) for q in zip(*out)]
EGG=eggmesh(); SHIPM=None
def loadship():
    z=np.load('/tmp/gr/rs/props.npz'); P,N,M,Cc=[z['GreyShip'+k] for k in 'PNMC']; Cc=Cc.copy(); q=Cc[:,3:6].sum(1)>.05; Cc[q,:3]=hx('#6fff3a'); Cc[q,3:6]=hx('#6fff3a')*1.3; return P.reshape(-1,3,3),N.reshape(-1,3,3),M+reg(Cc)
SHIPM=loadship()
def rock(t):
    k=0
    for a in(13.6,15.2,16.4,17.2): u=t-a; k+=(math.exp(-u*2.6)*S_(u*13)*11 if u>0 else 0)
    return k
def family(s,t):
    lean=sm(t,14.2,15.2)*(1-sm(t,17.4,18.3)); p=path(t,[(14.2,MOMP),(15.4,(-.55,3.0,-.35)),(17.3,(-.55,3.0,-.35)),(18.4,MOMP)]); s.actor(NX,[('Sing',0,1,1),('Look',14.3,.8,0),('Sing',17.6,1,1)],t,at(p,163+38*lean,1.75,4*lean),'mom')
    for i,(q,y) in enumerate(KP): z=sm(t,8.5+i*.5,11+i*.5); s.actor(NX,[('Hover',-i*1.3,1,1),('Doze',9.2+i*.7,.7,1)],t,at((q[0],q[1]-.42*z,q[2]),y+8*S_(t*.8+i)*(1-z),.6),'kid%d'%i)
    s.put(EGG,at((1.75,.75,-1.0),0,1.12,rock(t)*.5,rock(t)))
def tune(t,n=16):
    o=[]; r=np.random.default_rng(6)
    for i in range(n):
        T=2.6; ph=((t+i*T*3/n)%(T*3))/(T*3); a=i*2.4; b=S_(math.pi*min(1,ph*1.1))*.95; p=(MOMP[0]+.5+ (ph*4.6+.3)*math.cos(a)*.8,MOMP[1]+.6+ph*3.2+.2*S_(t*2+i),MOMP[2]-1+S_(a)*1.2); o.append((uu(p),.62+.2*r.random(),['#ffe08a','#8ff0ff','#c9a0ff'][i%3],10*S_(t*1.6+i),b))
    return o
def frame(fr):
    t=fr/FPS; c=C(t); m=lambda a,b,k:path(k,[(0,a),(1,b)])
    if c=='a': k=sm(t,.3,4.6); cm=cam(m((4,24,-25),(2.6,7.2,-17),k),m((-9,42,60),(.0,4.6,0),k),30,.006,fr); foc,ap=18,.25
    if c=='b': k=(t-4.6)/4.8; cm=cam(m((1.7,3.9,-7.2),(.55,3.85,-6.2),k),m((-1.0,3.55,.2),(-1.15,3.55,.3),k),38,.006,fr); foc,ap=6.6,.9
    if c=='c': k=(t-9.4)/3.4; cm=cam(m((2.7,2.35,-3.9),(2.0,2.2,-3.7),k),m((-1.1,1.55,-2.1),(-1.5,1.4,-2.0),k),40,.005,fr); foc,ap=4.9,1.1
    if c=='d': k=(t-12.8)/5.6; cm=cam(m((2.9,1.55,-5.3),(2.35,1.75,-4.7),k),m((1.55,1.75,-1),(1.1,2.15,-.8),sm(t,13.8,15.6)),40,.006,fr); foc,ap=4.2,1.1
    if c=='e': k=sm(t,18.4,22.2); SK=path(t,[(18.4,(120,72,190)),(25,(-6,64,170))],False); cm=cam(m((1.2,3.4,-10.8),(1.4,3.2,-11.4),k),(lambda d:tuple(np.array((1.4,3.2,-11.4))+d*60))(np.array((-.09,.03,1.))*(1-k)+np.array(((SK[0]*.35-10)/170,.36,1.))*k),mix_(32,40,k),.006,fr); foc,ap=mix_(11,60,k),.35
    s=Shot(cm); s.put(FO); family(s,t); sk=path(t,[(18.4,(120,72,190)),(25,(-6,64,170))],False) if c=='e' else (200,60,200)
    if c=='e': s.put(SHIPM,at(sk,t*14,2.6))
    s.lamp((-1.6,2.0,-3.0),'#ffcf90',2.6,6); s.lamp((-6.6,1.5,4.2),'#7dffd0',3,7); s.lamp((7.4,1.5,5),'#7dd0ff',3,7); s.lamp((1.75,1.8,-2.4),'#c9a0ff',.6+.5*abs(rock(t))/10,3)
    L=lit(((-5,7,-4),'#d3deff',1.05),((6,4,5),'#7f94ff',.7),((3,2,-7),'#ffd9a8',.45)); A=amb('#6478c8',.52,'#3a5a58',.36); s.render(L,A,foc,ap,ext=8 if c!='e' else 9,ctr=(-.4,1.5,-.5),bg=sky(cm,t,moon=MOON),haze=('#2c3f92',.75,75)); s.dof()
    nb=1 if c in 'ab' else .8 if c=='c' else .55 if c=='d' else 1-sm(t,20,22.5); s.notes([(p,k,q,r,b*nb*min(1,t/3)) for p,k,q,r,b in tune(t)])
    r=np.random.default_rng(2); s.spark([(uu((r.uniform(-9,9)+S_(t*.5+i)*.8,r.uniform(.5,6)+S_(t*.7+i*2)*.5,r.uniform(-5,6))),.028,.35+.6*max(0,S_(t*1.7+i*1.9))) for i in range(34)],'#ffd36a',(1,.95,.7),.8)
    if c=='e':      # the notes reach the ship; its lights sweep down
        for i in range(9): u=(t-19.4-i*.25)/4.0; (s.notes([(uu(path(u,[(0,(-.5,6,0)),(1,(14,50,120))])),2.2*u+.4,['#ffe08a','#8ff0ff'][i%2],12*S_(t*2+i),S_(math.pi*min(1,u)))]) if 0<u<1 else 0)
        s.shine(uu((sk[0],sk[1]-6,sk[2])),13,'#6fff3a',.35*sm(t,20.5,22),300,False)
    return post(s.f,t,fr,END,ex=1.18,fi=1.2,fo_=.5)
mix_=lambda a,b,k:a+(b-a)*k
if __name__=='__main__': main(frame,END,'f1')
