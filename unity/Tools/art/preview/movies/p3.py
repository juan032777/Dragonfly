# 3. The Alien Ship: Bolt has already stolen one light
from mv2 import *
END=41.; LAB=place('lab',1.2,.45); BARS=place('bars',0,.55); FX_=flex(); BO=bolt(); SC,CA=grey('Scout'),grey('Captain')
SNAP=31.6; WAKE=13.0; TB=(0,.62,-.75); G0=36.2
C=lambda t:[k for a,k in((0,'a'),(4.4,'b'),(8.8,'B'),(11.8,'d'),(19.0,'c'),(26.0,'h'),(30.6,'e'),(33.4,'f'),(38.2,'g')) if t>=a][-1]
SUB=[(1.2,4.2,'S:But a song like that carries.'),(4.7,8.4,'S:And far above the clouds,\nsomebody was listening.'),(13.9,15.6,"F:...Who's singing?"),(15.9,17.3,'F:Where am I?'),(17.5,18.8,'F:Who am...'),(19.4,21.0,'F:Hey. Hey, little guy.'),(21.2,23.2,'F:What have you got there?'),(24.5,26.0,"F:Okay. I didn't see anything."),(33.9,35.2,'F:Was that you?'),(36.4,38.0,'F:...I like you.'),(38.3,40.0,'F:Come on!')]
gemp=lambda i:(lambda a:(math.cos(a)*1.9,4.45,.5+S_(a)*1.9))(math.radians(-90+i*72))
def flexat(t):
    if t<SNAP+1.6: return at(TB,180,1.2,-48),'Table',(t-SNAP)+7.62 if t>SNAP-1.2 else (.5+(t%3) if t<WAKE else min(6.2,3.3+(t-WAKE)*1.0))
    if t<38.2: return at((0,.02,-2.6),180+34*sm(t,33.4,34.0),1.2),'Grab',2.9+(t-33.2)*.75
    k=(t-38.2)/2.8; return at((.3+3.6*k,.02,-2.4-3.9*k),137,1.2),'Run',0
def frame(fr):
    t=fr/FPS; c=C(t); m=lambda a,b,k:path(k,[(0,a),(1,b)]); awake=sm(t,WAKE,WAKE+1.2); alarm=t>28.3
    hd=lambda:np.array((lambda p:(-p[0],p[2],-p[1]))((at(TB,180,1.2,-48)@FX_.X[FX_.i['Table'][0]][0]@V3(0,.17,-.04,1))[:3]))
    if c=='a': k=sm(t,0,4.4); cm=cam(m((-3.6,3.3,-3.4),(-3.3,3.2,-8.2),k),m((-6.7,3.7,8),(-1.4,2.3,.6),k),30,.006,fr); foc,ap=path(k,[(0,(11,)),(1,(9,))])[0],.5
    if c=='b': k=(t-4.4)/4.4; cm=cam(m((2.7,2.3,-5.9),(1.9,2.7,-6.4),k),m((-.1,2.2,0),(0,3.2,.3),k),28,.006,fr); foc,ap=6,.6
    if c=='B': k=(t-8.8)/3.0; cm=cam(m((-1.7,3.0,-5.2),(-1.4,3.1,-5.0),k),m((.2,3.9,.3),(.1,4.0,-.2),k),34,.004,fr); foc,ap=5,.6
    if c=='d': k=(t-11.8)/7.2; h=hd(); cm=cam(m(h+(.55,.80,-1.75),h+(.12,.58,-1.25),k),h,46,.004,fr); foc,ap=1.7,.7
    if c=='c': k=(t-19.)/7.; cm=cam(m((-1.7,1.05,-4.7),(-2.0,1.0,-4.1),k),m((-3.0,1.05,-.7),(-2.9,1.12,-.7),k),38,.005,fr); foc,ap=4,1.
    if c=='h': k=(t-26.)/4.6; cm=cam(m((3.5,1.5,-7.2),(3.0,1.6,-6.6),k),m((.9,2.3,.2),(.6,3.0,-.2),sm(k)),33,.005+.02*alarm,fr); foc,ap=6.6,.5
    if c=='e': k=(t-30.6)/2.8; q=t>SNAP; cm=cam(m((-1.3,1.7,-6.3),(-1.0,1.8,-6.9),k),(0,2.0,-.2),32,.012+.12*math.exp(-(t-SNAP)*5)*q,fr); foc,ap=6,.6
    if c=='f': k=(t-33.4)/4.8; cm=cam(m((1.35,1.7,-5.9),(1.0,1.6,-6.3),k),m((-.9,1.45,-2.2),(-1.0,1.4,-2.2),k),32,.010,fr); foc,ap=4.2,.6
    if c=='g': k=(t-38.2)/2.8; cm=cam((-.9+1.2*k,1.0,-6.85),(.0+3.0*k,1.35,-2.4-1.2*k),25,.03,fr); foc,ap=5.5,.6
    s=Shot(cm); s.put(LAB); (s.put(BARS) if t<SNAP else 0); M,clip,ct=flexat(t)
    s.actor(FX_,[(clip,t-ct if clip=='Table' else 33.2-2.9/.75 if clip=='Grab' else 38.2,1 if clip=='Table' else .75 if clip=='Grab' else 1.15,clip=='Run')],t,M); s.sockets(FX_,[0]*5,t)
    e=[FX_.mat('','eye')]; bl=1-sum(max(0,1-abs(t-WAKE-x)/.09) for x in(.55,.85,2.6,4.6)); q=max(.02,awake*max(.05,bl)); s.CW[e,3:6]*=q; s.CW[e,:3]*=.2+.8*q
    hit=t>SNAP+.05
    s.actor(SC,[('Idle',0,1,1),('Hit',SNAP+.1,1,0)],t,at((-2.35-(1.6*sm(t,SNAP+.1,SNAP+.6) if hit else 0) if t<18.9 or t>26 else -5.2,.5*S_(math.pi*sm(t,SNAP+.1,SNAP+.6)),1.0+.6*sm(t,SNAP+.1,SNAP+.6)),135,1.6,-26*sm(t,SNAP+.15,SNAP+.5)))
    s.actor(SC,[('Idle',-1,1,1),('Hit',SNAP+.18,1,0)],t,at((3.2+(1.4*sm(t,SNAP+.15,SNAP+.7) if hit else 0),.4*S_(math.pi*sm(t,SNAP+.15,SNAP+.7)),.7+.8*sm(t,SNAP+.15,SNAP+.7)) if c!='h' else (2.9,0,2.4),222,1.6,-20*sm(t,SNAP+.2,SNAP+.6)))
    # the captain counts the lights: one is gone
    cp=path(t,[(26,(3.9,0,2.2)),(27.6,(1.75,0,.9)),(SNAP,(1.75,0,.9)),(SNAP+.7,(4.2,0,2.8))]); s.actor(CA,[('Idle',0,1,1),('Hit',SNAP+.1,1,0)],t,at(cp,path(t,[(26,(235,)),(27.6,(200,)),(28.0,(200,)),(28.4,(150,)),(29.2,(150,)),(29.7,(215,)),(SNAP,(225,))])[0],1.4,-14*sm(t,27.4,27.9)*(1-sm(t,28.4,28.7))+.0))
    bx,by=(-3.1,-.7) if t<34 else path(t,[(34,(-3.1,-.7)),(35.0,(-1.9,-2.7)),(38.2,(-1.9,-2.7)),(41,(3.9,-7.0))],True)
    look=path(t,[(9.7,(168,)),(20.9,(168,)),(21.3,(188,)),(22.6,(188,)),(22.9,(232,)),(23.3,(232,)),(23.6,(140,)),(24.0,(140,)),(24.3,(186,)),(26,(186,)),(34,(150,)),(34.9,(130,)),(35.1,(196,)),(38.2,(196,)),(38.7,(134,))])[0]
    X=s.actor(BO,[('Clean' if 'Clean' in BO.i else 'Idle',0,1,1),('Scared',21.0,.8,0),('Idle',24.2,1,1),('Scared',28.6,1,0),('Idle',33.0,1,1),('Brave',35.6,.8,0),('Idle',37.6,1,1),('Roll',38.2,1,1)],t,at((bx,0,by),look+(5*S_(t*3) if t<20.8 else 0),1.5))
    slot=np.array((bx,1.52,by)); gl=(1-.75*sm(t,24.0,24.3)); s.lamp(slot+(0,.2,-.1),'#6fee5c',1.7*gl*(.6+.5*beat(t)),1.8)
    for i in range(1,5): pu=.55+.45*S_(t*2.2+i); s.lamp(gemp(i),HC[i],1.5*pu,3.4)
    r=np.random.default_rng(fr//2); hurt=.35+.65*(1-awake)
    L=lit(((-2,7,-4),'#f2fff6',.95),((5,4,3),'#8dff9a',.35),((-5,3,-6),'#a9c4ff',.45)) if not alarm else lit(((-2,7,-4),'#ffd9cc',.8),((5,4,3),'#ff4a30',.35+.45*(.5+.5*S_(t*8))),((-5,3,-6),'#a9c4ff',.5))
    if c=='d': L=lit(((1,6,-4),'#e8fff0',.8),((4,2,1),'#ffb070',.5),((-4,3,-1),'#7dc8ff',.6))
    for x in(-5,5): s.lamp((x,2.0,6.8),'#7dff4a',2.2,6)
    if alarm: [s.lamp((x,6.5,2),'#ff2a1c',4*(.5+.5*S_(t*8)),8) for x in(-4,4)]
    s.render(L,amb('#8aa4a8',.52,'#4a5a50',.40),foc,ap,ext=6.5,ctr=(0,1.5,-.6),haze=('#3a5048',.35,40)); s.dof()
    # the machine: four lights, being hurt, and one empty place
    for i in range(1,5): j=.03*r.normal(0,1,2)*hurt; g=gemp(i); s.orb((g[0]+j[0],g[1]+j[1],g[2]),.36,i,t,beat(t+i*.2,1.1),.80,.6,world=False)
    g=gemp(0); q=.35+.65*(.5+.5*S_(t*9)) if t>26 else .25; P=[uu((g[0]+math.cos(a)*.40,g[1]+S_(a)*.40,g[2])) for a in np.linspace(0,6.2832,33)]; s.lines([(a,b,.035,q) for k,(a,b) in enumerate(zip(P,P[1:])) if k%4<2],'#ff3a24' if t>26 else '#6fff3a',(1,.8,.7),.8)
    if t<SNAP+1.6 or c in 'f':
        sg=[]
        for i in range(1,5):
            a=uu(gemp(i))
            for k in range(3): d=nrm(r.normal(0,1,3)); p=a+d*.38; [sg.append((p+d*.15*j+r.normal(0,.04,3),p+d*.15*(j+1)+r.normal(0,.04,3),.022,hurt*r.uniform(.5,1))) for j in range(4)]
        s.lines(sg,'#ff2a20',(1,.75,.7),1.,False)
    if gl>.3 or c in 'cfg': s.shine(uu(slot+(0,.05,-.05)),.42,'#6fee5c',.55*gl*(.6+.6*beat(t)),200,False)
    pk=sm(t,21.15,21.45)*(1-sm(t,24.0,24.25))+.8*sm(t,35.7,36.0)*(1-sm(t,37.5,37.7))
    if pk>.02: s.orb(slot+np.array((0,-.10+.40*pk,.02)),.20,0,t,None,1.,.8,world=False,tol=.25)
    if t<14.6:
        N=[]
        for i in range(12): T=7.5; u=((t+2.5+i*T/12)%T)/T; p=curve(u,[(0,(-6.9,3.75,7.6)),(.3,(-5.6,3.4,4.5)),(.6,(-3.2,3.0,1.4)),(.85,(-1.0,2.6,-.4)),(1,(0,2.1,-.7))]); N.append((uu((p[0],p[1]+.18*S_(t*2.4+i*2),p[2])),.30,['#8ff0ff','#ffe08a','#c9a0ff'][i%3],10*S_(t*2+i),S_(math.pi*min(1,u*1.02))*.95*min(1,t/1)*(1-sm(t,13.8,14.6))))
        s.notes(N)
    if SNAP<=t<SNAP+.5: u=t-SNAP; q=np.random.default_rng(4); s.spark([((M@V3(0,-.4,1.1,1))[:3]+nrm(q.normal(0,1,3))*u*q.uniform(2,6)+V3(0,0,-3*u*u),.05,1-u*2) for _ in range(44)],'#7dff4a',(.9,1,.8)); s.f+=max(0,1-u/.12)*.30*hx('#a4ff7a')
    return post2(s.f,t,fr,END,SUB,ex=1.2,fi=.5,fo_=.3)
if __name__=='__main__': main(frame,END,'p3')
