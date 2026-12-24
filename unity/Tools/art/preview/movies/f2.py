# 2. The Alien Ship: the song wakes him
from mv import *
END=26.; LAB=place('lab',1.2,.45); BARS=place('bars',0,.55); FX_=flex(); BO=bolt(); SC,CA=grey('Scout'),grey('Captain'); TOA=part('toast')
C=lambda t:[k for a,k in((0,'a'),(4.4,'b'),(8.6,'c'),(11.6,'d'),(15.4,'e'),(18.6,'f'),(23.2,'g')) if t>=a][-1]
SNAP=17.1; WAKE=13.2; TB=(0,.62,-.75)
gemp=lambda i:(lambda a:(math.cos(a)*1.9,4.45,.5+S_(a)*1.9))(math.radians(-90+i*72))
def flexat(t):
    if t<18.6: return at(TB,180,1.2,-48),'Table',(t-SNAP)+7.62 if t>SNAP-1.2 else (0.5+ (t%3) if t<WAKE else min(6.2,3.3+(t-WAKE)*1.0))
    if t<23.2: return at((0,.02,-2.6),180-22*sm(t,22,22.8),1.2),'Grab',(t-18.75)*1.32
    k=(t-23.2)/2.8; return at((.3+3.6*k,.02,-2.4-3.9*k),137,1.2),'Run',0
def frame(fr):
    t=fr/FPS; c=C(t); m=lambda a,b,k:path(k,[(0,a),(1,b)]); awake=sm(t,WAKE,WAKE+1.2); alarm=t>SNAP+.4
    if c=='a': k=sm(t,0,4.4); cm=cam(m((-3.6,3.3,-3.4),(-3.3,3.2,-8.2),k),m((-6.7,3.7,8),(-1.4,2.3,.6),k),30,.006,fr); foc,ap=path(k,[(0,(11,)),(1,(9,))])[0],.5
    if c=='b': k=(t-4.4)/4.2; cm=cam(m((2.7,2.3,-5.9),(1.5,3.0,-5.6),k),m((-.1,2.2,0),(0,3.1,.3),k),29,.006,fr); foc,ap=6,.6
    if c=='c': k=(t-8.6)/3.0; cm=cam(m((-1.9,.95,-4.6),(-2.2,.9,-4.0),k),m((-3.0,1.0,-.7),(-2.95,1.05,-.7),k),38,.006,fr); foc,ap=4,1.1
    if c=='d': k=(t-11.6)/3.8; cm=(lambda h:cam(m(h+(.50,.75,-1.55),h+(.16,.62,-1.20),k),h,46,.004,fr))(np.array((lambda p:(-p[0],p[2],-p[1]))((at(TB,180,1.2,-48)@FX_.X[FX_.i['Table'][0]][0]@V3(0,.17,-.04,1))[:3]))); foc,ap=1.6,.7
    if c=='e': k=(t-15.4)/3.2; q=t>SNAP; cm=cam(m((-1.3,1.7,-6.3),(-1.0,1.8,-6.9),k),(0,2.0,-.2),32,.010+.12*math.exp(-(t-SNAP)*5)*q,fr); foc,ap=6,.6
    if c=='f': k=(t-18.6)/4.6; cm=cam(m((.9,1.0,-7.2),(-.6,1.3,-7.6),k),m((0,2.9,-1),(-.9,1.8,-1.5),sm(t,19.8,22.)),27,.012,fr); foc,ap=5.6,.5
    if c=='g': k=(t-23.2)/2.8; cm=cam((-.9+1.2*k,1.0,-6.85),(.0+3.0*k,1.35,-2.4-1.2*k),25,.03,fr); foc,ap=5.5,.6
    s=Shot(cm); s.put(LAB); (s.put(BARS) if t<SNAP else 0); M,clip,ct=flexat(t)
    s.actor(FX_,[(clip,t-ct if clip!='Run' else 23.2,1 if clip!='Run' else 1.15,clip=='Run')],t,M)
    e=[FX_.mat('','eye')]; bl=1-max(0,1-abs(t-WAKE-.55)/.09)-max(0,1-abs(t-WAKE-.8)/.09)*.8; q=max(.02,awake*max(.05,bl)); s.CW[e,3:6]*=q; s.CW[e,:3]*=.2+.8*q
    # the greys: working, then startled
    hit=t>SNAP+.05
    s.actor(SC,[('Idle',0,1,1),('Hit',SNAP+.1,1,0)],t,at((-2.35-(1.6*sm(t,SNAP+.1,SNAP+.6) if hit else 0),.5*S_(math.pi*sm(t,SNAP+.1,SNAP+.6)),1.0+.6*sm(t,SNAP+.1,SNAP+.6)),135,1.6,-26*sm(t,SNAP+.15,SNAP+.5)))
    s.actor(SC,[('Idle',-1,1,1),('Hit',SNAP+.18,1,0)],t,at((3.2+(1.4*sm(t,SNAP+.15,SNAP+.7) if hit else 0),.4*S_(math.pi*sm(t,SNAP+.15,SNAP+.7)),.7+.8*sm(t,SNAP+.15,SNAP+.7)),222,1.6,-20*sm(t,SNAP+.2,SNAP+.6)))
    lean=sm(t,14.2,15.6)*(1-sm(t,SNAP,SNAP+.2)); s.actor(CA,[('Idle',0,1,1),('Hit',SNAP+.1,1,0)],t,at(path(t,[(14,(3.9,0,1.6)),(15.6,(1.55,0,-.35)),(SNAP,(1.55,0,-.35)),(SNAP+.7,(4.2,0,2.8))]),path(t,[(14,(205,)),(15.6,(262,))])[0],1.4,10*lean))
    bx,by=(-3.1,-.7) if t<22 else path(t,[(22,(-3.1,-.7)),(23.1,(-2.3,-2.6)),(26,(3.4,-7.2))],True); s.actor(BO,[('Clean' if 'Clean' in BO.i else 'Idle',0,1,1),('Scared',SNAP+.12,1,0),('Idle',19.6,1,1),('Roll',22.0,1,1)],t,at((bx,0,by),path(t,[(9.7,(168,)),(10.4,(206,)),(11.6,(206,)),(11.7,(160,)),(19.4,(160,)),(20.2,(196,)),(22,(196,)),(22.6,(134,))])[0]+(5*S_(t*3) if t<9 else 0),1.5))
    # Heartglows: hum back at him, then fly to him
    up_=sm(t,18.95,19.6)
    for i in range(5):
        a=np.array(gemp(i)); ctr=(M@V3(0,0,1.25,1))[:3]; ctr=np.array([-ctr[0],ctr[2],-ctr[1]]); g=t*2.4+i*1.2566; b=ctr+np.array((math.cos(g)*1.15,.25+.45*S_(g*1.3+i*2),S_(g)*.9)); p=a*(1-up_)+b*up_; pu=.7+.3*S_(t*2.2+i)*(1-awake)+.45*awake*(.5+.5*S_(t*5.2+i*.4)); s.gem(p,.40*(1-up_)+.20*up_,i,spin=t*(20+60*up_),lamp=1.5*pu)
    r=np.random.default_rng(fr//2); red=(1-awake)
    L=lit(((-2,7,-4),'#f2fff6',.95),((5,4,3),'#8dff9a',.35),((-5,3,-6),'#a9c4ff',.45)) if not alarm else lit(((-2,7,-4),'#ffd9cc',.8),((5,4,3),'#ff4a30',.35+.45*(.5+.5*S_(t*8))),((-5,3,-6),'#a9c4ff',.5)); A=amb('#8aa4a8',.52,'#4a5a50',.40); 
    if c=='d': L=lit(((1,6,-4),'#e8fff0',.8),((4,2,1),'#ffb070',.5),((-4,3,-1),'#7dc8ff',.6))
    for x in(-5,5): s.lamp((x,2.0,6.8),'#7dff4a',2.2,6)
    if alarm: [s.lamp((x,6.5,2),'#ff2a1c',4*(.5+.5*S_(t*8)),8) for x in(-4,4)]
    s.render(L,A,foc,ap,ext=6.5,ctr=(0,1.5,-.6),bg=sky(cm,t,clk=0) if 0 else None,haze=('#3a5048',.35,40)); s.dof()
    # red sparks of the machine that's hurting the lights
    if red>.02 and t<18.9:
        sg=[]
        for i in range(5):
            a=uu(gemp(i))
            for k in range(3): d=nrm(r.normal(0,1,3)); p=a+d*.35; [sg.append((p+d*.15*j+r.normal(0,.04,3),p+d*.15*(j+1)+r.normal(0,.04,3),.022,red*r.uniform(.5,1))) for j in range(4)]
        s.lines(sg,'#ff2a20',(1,.75,.7),1.,False)
    # the song comes in through the window
    if t<13.6:
        N=[]; 
        for i in range(12):
            T=7.5; u=((t+2.5+i*T/12)%T)/T; p=curve(u,[(0,(-6.9,3.75,7.6)),(.3,(-5.6,3.4,4.5)),(.6,(-3.2,3.0,1.4)),(.85,(-1.0,2.6,-.4)),(1,(0,2.1,-.7))]); N.append((uu((p[0],p[1]+.18*S_(t*2.4+i*2),p[2])),.30,['#8ff0ff','#ffe08a','#c9a0ff'][i%3],10*S_(t*2+i),S_(math.pi*min(1,u*1.02))*.95*min(1,t/1)))
        s.notes(N)
    if awake>0 and t<18.6:      # they answer
        u=t-WAKE; [s.shine(uu(gemp(i)),.9+.5*S_(t*5.2+i*.4),LCOL[i],.35*awake,200) for i in range(5)]
    if SNAP<=t<SNAP+.5:      # the green bars break
        u=t-SNAP; q=np.random.default_rng(4); s.spark([((M@V3(0,-.4,1.1,1))[:3]+nrm(q.normal(0,1,3))*u*q.uniform(2,6)+V3(0,0,-3*u*u),.05,1-u*2) for _ in range(44)],'#7dff4a',(.9,1,.8)); s.f+=max(0,1-u/.12)*.30*hx('#a4ff7a')
    if 18.95<t<19.8: u=(t-18.95)/.85; [s.lines([(uu(gemp(i)),uu(np.array(gemp(i))*(1-up_)+np.array((0,2.2,-2.4))*up_),.05,S_(math.pi*u))],LCOL[i],(1,1,1),.9,False) for i in range(5)]
    return post(s.f,t,fr,END,[(16.0,17.0,'Okay.'),(17.7,18.6,'Not today.'),(20.9,22.0,'You coming, buddy?')],ex=1.2,fi=.5,fo_=.35)
if __name__=='__main__': main(frame,END,'f2')
