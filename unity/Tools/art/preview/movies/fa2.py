# The Great Owl, before the fight
from mv2 import *
END=18.4; MD='shut'; NX=nyx(); FX_=flex(); OW=Act('owl'); J=json.load(open('/tmp/gr/rs/col.json'))
def omat(mood):
    o=[]
    for n in OW.names:
        c,e=hx(J['COL'].get(n,'#808080')),np.zeros(3,F)
        if n in J['MOOD'][mood]: q=J['MOOD'][mood][n]; c=hx(q[0]); e=hx(q[1])*q[2]*(.55 if n!='eye' else .45)
        elif n in J['GLOW']: q=J['GLOW'][n]; e=hx(q[0])*q[1]*.5
        o.append([*c,*e,.18 if n!='eye' else .8,0])
    return np.array(o,F)
OW.look['']=(reg(omat('wrong')),len(OW.names)); O0=OW.look[''][0]; OM={k:omat(k) for k in('wrong','free')}; MOON=(-70,70,200)
HGP=(.15,2.45,-6.75)
def owl(s,seq,t,mood=0.,lean=0.,yaw=4,at_=(.4,.05,-1.0)): s.CW[O0:O0+len(OW.names)]=OM['wrong']*(1-mood)+OM['free']*mood; return s.actor(OW,seq,t,at(at_,180+yaw,1.12,lean))
def heart(s,p,k,t,lamp=5.): s.hp=(tuple(p),k); s.lamp((p[0],p[1],p[2]-.4),HC[0],lamp*(1.1+.5*beat(t)),9)
def hglow(s,p,r,b,t):
    q,k=s.hp
    if k>.02: s.shine(uu(q),1.9*k/.62,HC[0],.35*b,500,False); s.orb(q,k*.92,0,t,None,1.,1.1,world=False,tol=.12,maxr=200)
def dust(s,t,col='#8fff9a',n=60,k=.7): q=np.random.default_rng(5); s.spark([(uu((q.uniform(-9,9)+.4*S_(t*.5+i),(q.uniform(.5,16)+t*.35)%16,q.uniform(-12,3))),.045,.3+.5*max(0,S_(t*1.3+i*1.7))) for i in range(n)],col,(.95,1,.9),k)
C=lambda t:[k for a,k in((0,'a'),(4.8,'b'),(9.6,'c'),(13.9,'d')) if t>=a][-1]
def frame(fr):
    t=fr/FPS; c=C(t); m=lambda a,b,k:path(k,[(0,a),(1,b)])
    if c=='a': k=sm(t,0,4.8); cm=cam(m((-5.5,.9,-25),(-2.4,1.9,-20.4),k),m((-1.5,2.2,-6),(.2,7.0,0),k),28,.005,fr); foc,ap=16,.25
    if c=='b': k=(t-4.8)/4.8; cm=cam(m((-3.0,3.6,-13.6),(-2.2,4.2,-12.2),k),m((.3,7.9,-3),(.35,8.3,-3),k),32,.005,fr); foc,ap=10.5,.5
    if c=='c': k=(t-9.6)/4.3; cm=cam(m((-4.9,2.7,-17.0),(-4.4,2.7,-16.2),k),m((.1,6.0,-3),(-.2,5.6,-3),k),30,.005,fr); foc,ap=path(k,[(0,(4,)),(.4,(12,))])[0],.6
    if c=='d': k=(t-13.9)/5.1; cm=cam(m((.9,1.6,-8.6),(.5,1.6,-9.0),k),m((-3.0,2.0,-13.2),(-2.8,2.2,-13.2),k),30,.006+.03*sm(t,17.2,17.6),fr); foc,ap=4.4,.8
    s=Shot(cm); s.put(NEST); lean=9*sm(t,10.2,12.2)
    owl(s,[('Cloak',0,1,1)] if t<4.8 else [('Cloak',0,.7,1)],t,0,lean); heart(s,(HGP[0],HGP[1]+.08*S_(t*2),HGP[2]),.62,t,4.4)
    go=17.3; fy=sm(t,go,go+1.2); fp=np.array((-2.55,.12,-13.4)); npz_=curve(t,[(0,(-7.5,1.5,-19)),(2.6,(-4.9,3.2,-13.2)),(4,(-4.6,3.4,-12.4)),(4.75,(-4.6,3.4,-12.4)),(4.8,(-8.6,2.4,-10.5)),(9.6,(-8.6,2.4,-10.5)),(9.7,(-6.7,2.9,-11.0)),(13.7,(-6.7,3.0,-11.0)),(13.9,(-4.3,3.3,-12.6)),(16.0,(-4.2,3.2,-12.7)),(16.9,(-2.7,.95,-13.2)),(go,(-2.7,1.05,-13.3)),(18.3,(-1.4,4.6,-9)),(19.1,(0,8,-5))])
    rd=t>16.95; NM=at(npz_,path(t,[(0,(95,)),(13.9,(100,)),(16.6,(92,)),(17.4,(80,))])[0],1.15 if t>15.8 else .95,-22*fy); s.actor(NX,[('Hover',0,1,1),('Look',9.8,.8,1),('Hover',13.9,1,1),('Talk',16.0,1.2,1),('Fly',go,1.3,1)],t,NM,'nyx')
    if rd: s.actor(FX_,[('RideW',t if t<go else go,0,1)] if t<go else [('RideW',go-4.6,1,0)],t,NM@Mx(RZ(90),(-.30,0,-.42)))
    else:
        jp=sm(t,16.45,16.95); p=fp+np.array((-.15,1.5*4*jp*(1-jp)*.6+.75*jp,.1))*(jp>0); s.actor(FX_,[('Stand',0,1,1),('Shrug',14.3,1.1,0),('Stand',15.9,1,1),('Jump',16.45,1,0)],t,at(p,18-(200 if 0 else 0),1.12))
    if not rd: s.sockets(FX_,[0]*5,t,size=1.12)
    s.lamp((-1.2,2.2,-6.2),'#ff4a30',2.2,6); s.lamp((0,15,1),'#6dff8c',5,14); s.lamp((-1,1.2,-5),'#6dff8c',3,8); (s.lamp((-1.3,2.4,-11.2),'#ffe6cc',2.2,5) if c=='d' else 0)
    s.render(lit(((-7,9,-6),'#b4c6ff',1.15),((7,6,3),'#c79bff',.8),((0,5,8),'#6dff9a',.7)),amb('#5a68b0',.55,'#3a3a68',.45),foc,ap,ext=11,ctr=(-.5,4,-5),bg=sky(cm,t,moon=MOON,mr=.10,cov=.48,top='#0c1238'),haze=('#2a3070',.45,70)); s.dof()
    hglow(s,HGP,2.4,.75,t); dust(s,t); q=np.random.default_rng(fr//2); a=uu(HGP); s.lines([(a+nrm(d)*.75+q.normal(0,.05,3),a+nrm(d)*(1.0+.4*q.random())+q.normal(0,.1,3),.03,q.uniform(.4,1)) for d in q.normal(0,1,(9,3))],'#ff3a20',(1,.8,.7),.7,False)
    f=s.f; lum=f@V3(.3,.55,.15); f=f*.74+lum[...,None]*V3(.86,.95,1.12)*.26
    return post(f+sm(t,17.8,18.3)*1.6*hx('#d8ffe0'),t,fr,END,[(5.2,7.2,'This tree has been empty\nfor so long, little stranger.'),(7.4,9.4,'The light kept me company.'),(10.6,13.6,'...You smell like this forest.\nWhy do you smell like this forest?'),(14.2,16.2,'No idea. But that light isn\'t yours.'),(16.5,17.9,'Let\'s go, Nyx!')],ex=1.35,fi=.8,fo_=0)
NEST=place('nest_'+MD,2.) if __name__=='__main__' else None
if __name__=='__main__': main(frame,END,'fa2')
