# 6 and 7. Asleep, and the Fall
from mv import *
import f1
from f1 import NX,FO,EGG,KP,MOMP
END=27.; FX_=flex('flex'); SHP,HOOD,COCK,THR,TOA=part('ship',1.),part('hood'),part('cock',1.),part('throttle'),part('toast'); MOON=(-62,96,330)
C=lambda t:[k for a,k in((0,'a'),(4.4,'b'),(9.2,'c'),(12.8,'d'),(15.2,'e'),(21.6,'f')) if t>=a][-1]; BREAK=6.6; CRASH=12.4
def ship(s,p,R,k=1.):
    M=Mx(R*k,uu(p)); s.put(SHP,M); s.put(HOOD,M); return M
def frame(fr):
    t=fr/FPS; c=C(t); m=lambda a,b,k:path(k,[(0,a),(1,b)]); subs=[]
    if c=='a': return cockpit(t,fr)
    if c=='b': return dive(t,fr)
    r=np.random.default_rng(2); shk=.25*math.exp(-abs(t-CRASH)*3)
    if c=='c': k=(t-9.2)/3.6; cm=cam(m((1.4,1.6,-9.6),(.6,1.5,-9.0),k),m((.2,8.6,10),(5.5,5.6,12),sm(t,10,12.4)),25,.006+shk,fr); foc,ap=12,.3
    if c=='d': k=(t-12.8)/2.4; cm=cam(m((2.6,2.6,-4.9),(2.0,2.45,-4.6),k),m((-1.6,2.4,-.6),(-1.5,2.35,-.6),k),36,.03*math.exp(-(t-12.8)*2)+.005,fr); foc,ap=5,1.
    if c=='e': k=(t-15.2)/6.4; cm=cam(m((3.4,1.75,-4.6),(2.6,1.65,-4.3),k),m((.9,1.8,-.7),(1.0,1.95,-.7),k),40,.004,fr); foc,ap=4.4,1.1
    if c=='f': k=sm(t,21.6,27); cm=cam(m((2.9,1.3,-4.4),(3.4,2.2,-7.6),k),m((1.2,1.7,0),(.4,2.6,2),k),33,.004,fr); foc,ap=path(k,[(0,(3.8,)),(1,(7,))])[0],.9
    s=Shot(cm); s.put(FO); still=sm(t,14.0,15.4); s.put(EGG,at((1.75,.75,-1.0),0,1.12,0,f1.rock(13.6+(t-9.6)) *(1-still) if t<14.5 else 0))
    lead=sm(t,21.9,23.0); mp=curve(t,[(9.2,MOMP),(12.4,(-1.7,3.2,.2)),(13.2,(-1.9,2.7,-.2)),(15.2,(-1.2,2.8,-.6)),(16.6,(-.62,2.75,-.55)),(20.4,(-.62,2.75,-.55)),(21.7,(-1.1,3.1,-.1)),(23.2,(-1.4,3.8,2.5)),(25,(-3.2,6.2,14)),(27,(-7,9.5,30))]); yw=path(t,[(9.2,(150,)),(10.4,(60,)),(13.2,(60,)),(15.0,(185,)),(16.8,(196,)),(21.0,(196,)),(22.4,(80,)),(23,(68,)),(27,(66,))])[0]; back=sm(t,23.0,23.35)*(1-sm(t,24.0,24.4))
    s.actor(NX,[('Hover',0,1,1),('Look',9.9,1,1),('Shock',11.3,1,1),('Sad',14.4,1,1),('Sing',17.0,.7,1),('Sad',19.6,1,1),('Fly',22.6,1.1,1)],t,at(mp,yw+70*back,1.75,6*sm(t,16,17)*(1-lead)),'mom')
    for i,(q,y) in enumerate(KP):
        a=22.3+i*.35; p=curve(t,[(9.2,q),(11.6,q),(13.0,(-2.3+.5*i,1.75+.3*(i%2),-.9-.4*i)),(a,(-2.3+.5*i,1.75+.3*(i%2),-.9-.4*i)),(a+2.2,(-3.8+i,5.2,9)),(a+5,(-7+i*1.4,8.4,28))]); s.actor(NX,[('Hover',i,1,1),('Shock',11.2+i*.15,1,1),('Sad',14.2+i*.4,1,1),('Fly',a,1.2,1)],t,at(p,path(t,[(9.2,(y,)),(11,(70,)),(13,(60,)),(14.4,(176,)),(a,(176,)),(a+1.0,(66,))])[0],.6),'kid%d'%i)
    fl=0; ball=None
    if c in 'cd': u=(t-9.6)/(CRASH-9.6); p0=path(u,[(0,(-30,62,150)),(1,(34,3,150))],False); ball=p0 if 0<=u<1 else None; fl=max(0,1-(t-CRASH)/1.6)*(t>=CRASH)
    gl=sm(t,CRASH,CRASH+.2)*(.55+.12*S_(t*7)+.1*S_(t*11))*(1-.55*sm(t,16,26))
    s.lamp((-1.6,2.0,-3.0),'#ffcf90',2.4*(1-.75*sm(t,20,26)),6); s.lamp((-6.6,1.5,4.2),'#7dffd0',3,7); s.lamp((7.4,1.5,5),'#7dd0ff',3,7); s.lamp((1.75,1.9,-2.6),'#c9a0ff',.75,3.)
    s.render(lit(((-5,7,-4),'#d3deff',.95),((6,4,5),'#7f94ff' if gl<.1 else '#ff9a5a',.7+.5*gl),((3,2,-7),'#ffd9a8',.40-.2*sm(t,20,26))),amb('#6478c8',.52+.3*fl,'#3a5a58',.36),foc,ap,ext=8,ctr=(-.4,1.5,-.5),bg=sky(cm,t,moon=MOON,cl=('#1d2a68','#a9b8f4')),haze=('#2c3f92',.75,75))
    if gl>0: x,y,z=proj(cm,uu((34,3,150))); hid=(s.ds>60).astype(F); s.f+=(np.exp(-(((XX-x)/(W*.34))**2+((YY-y)/(H*.20))**2))*hid)[...,None]*hx('#ff7a2a')*(.75*gl+1.4*fl)
    s.dof()
    if ball is not None:
        p=uu(ball); d=nrm(uu(path(u+.02,[(0,(-30,62,150)),(1,(34,3,150))],False))-p); s.fire(p,-d,14+16*u,2.6,1.6,t*.5); s.shine(p,7,'#ffcf70',.9,260,False)
        # the five lights scatter over the sky
    if 9.9<t<14.5:
        for i in range(5):
            u=(t-10.0-i*.08)/3.0; a=[(-60,60,190),(-24,78,210),(24,84,220),(66,70,200),(80,44,190)][i]
            if u<=0: continue
            q=lambda v:uu(path(1,[(0,(0,0,0)),(1,(0,0,0))])+np.array((-18,50,150))*(1-v)**2+2*v*(1-v)*np.array((a[0]*.4-5,a[1]*1.25+16,170))+v*v*np.array((a[0]*1.7,a[1]-50*v,a[2])))
            v=min(1,u)**.8; s.lines([(q(max(0,v-.012*(j+1)*2)),q(max(0,v-.012*j*2)),1.0*(1-j/14),(1-j/14)*(1-sm(u,.8,1.1))) for j in range(14)],LCOL[i],(1,1,1),.8,False); s.shine(q(v),2.4,LCOL[i],.8*(1-sm(u,.85,1.15)),120,False)
    # the last note
    if 17.2<t<22: s.notes([(uu((-.1+.25*S_(k)+(.18*S_(t*1.4+k)),3.0+(t-17.2-k*.62)*.42,-1.1)),.34,['#ffe08a','#8ff0ff'][k%2],9*S_(t+k),S_(math.pi*min(1,max(0,(t-17.2-k*.62)/2.6)))*.95) for k in range(5) if 0<t-17.2-k*.62<2.6])
    q=np.random.default_rng(7); s.spark([(uu((q.uniform(-9,9)+S_(t*.5+i)*.8,q.uniform(.5,6)+S_(t*.7+i*2)*.5,q.uniform(-5,6))),.028,(.35+.6*max(0,S_(t*1.7+i*1.9)))) for i in range(26)],'#ffd36a',(1,.95,.7),.7)
    if t>CRASH+.6: s.spark([(uu((q.uniform(-10,10)+S_(t*.6+i)*.7,(q.uniform(0,9)-(t*.55*q.uniform(.6,1.2)))%9,q.uniform(-4,8))),.035,.5+.4*S_(t*5+i)) for i in range(22)],'#ff8a30',(1,.8,.5),.8*sm(t,CRASH+.6,15))
    if CRASH<=t<CRASH+.25: s.f+=(1-(t-CRASH)/.25)*.22*hx('#ffc890')
    return post(s.f,t,fr,END,[(18.0,20.6,'Sleep now, little one...')],ex=1.18,fi=0,fo_=.8)
def cockpit(t,fr):
    k=t/4.4; al=.5+.5*S_(t*13); sh=.02+.035*sm(t,1.4,4.4); cm=cam((-.55-.1*k,2.15-.05*k,3.3-.6*k),(.02,1.72,0),40,sh,fr,roll=6*S_(t*1.7)+10*sm(t,.6,3)); s=Shot(cm); s.put(COCK,at((0,0,0),180)@Mx(RZ(180),(0,0,0))); s.put(THR,Mx(RX(-28),(-.40,-.98,.86)))
    # the cockpit was made facing the camera already
    s.P=[];s.N=[];s.M=[]; s.put(COCK); s.put(THR,Mx(RX(-28),(-.40,-.98,.86)))
    M=Mx(np.eye(3,dtype=F)*1.12,(0,0,.12)); s.actor(FX_,[('C',-6.6+.02*S_(t*9),1,0)],t,M@Mx(RY(2.5*S_(t*8)*sm(t,.8,2)),(0,0,0)))
    e=FX_.mat('','eye'); s.CW[e,3:6]*=.02; s.CW[e,:3]*=.25
    for i,(x,y,z) in enumerate(((-.98,.30,1.40),(-.80,.42,1.98),(.80,.42,1.98),(.98,.30,1.40),(1.16,.36,1.72))): j=.04*sm(t,1,4); s.gem(V3(x+j*S_(t*21+i),y,z+j*S_(t*27+i*2)),.085,i,t*90,.6,True)
    u=t; s.put(TOA,Mx(RZ(14*u)@RX(40*u)@RY(-20+60*u),(-.95+.25*S_(u*1.3),.30-.12*u,2.30+.28*S_(u*2.1)))@Mx(np.eye(3,dtype=F)*.95,(0,0,0)))
    s.lampw((0,-.9,1.0),'#ff2a1c',4.2*(.35+.65*al),3.2); s.lampw((-1.4,-.6,1.6),'#ff2a1c',2.4*al,2.4); s.lampw((1.4,-.6,1.6),'#ff2a1c',2.4*al,2.4); s.lampw((0,2.6,2.8),'#ff9a40',2.2*sm(t,1.8,3.4)*(.7+.3*S_(t*31)),4)
    s.render(lit(((2,4,5),'#ffe4d0',.9),((-5,5,-2),'#aebcff',.7+.4*S_(t*2.2)),((4,2,-4),'#ff8a50',.5+.5*sm(t,1.8,3.4))),amb('#7a88c8',.45,'#a04a3c',.45),2.8,1.,ext=2.4,ctr=(0,1.4,0),bg=lambda c:sky(c,t,oy=-t*1.7,clk=1,cov=.44,stars=60)); s.dof(); r=np.random.default_rng(fr//2); 
    L=np.zeros((H,W),F)      # air rushing past the glass, and flames licking up
    for _ in range(26): x0=r.uniform(0,W); y0=r.uniform(-.2,1)*H; ln=r.uniform(90,260)*(.4+k); cv2.line(L,(int(x0),int(y0)),(int(x0+20),int(y0+ln)),float(r.uniform(.05,.2)),2,cv2.LINE_AA)
    hid=(s.ds>4.2).astype(F); s.f+=(L*hid)[...,None]*hx('#ffe0c0')*1.4*(.3+k)
    if t>1.8: q=np.random.default_rng(3); s.spark([(V3(q.uniform(-3,3),q.uniform(1.8,3),((q.uniform(0,6)+t*5*q.uniform(.7,1.3))%5)-.2),.03,.8) for _ in range(40)],'#ff8a30',(1,.85,.55),sm(t,1.8,2.6))
    return post(s.f,t,fr,END,ex=1.15,fi=.6,fo_=0)
def dive(t,fr):
    u=t-4.4; bk=t>BREAK; w=t-BREAK; k=sm(t,4.4,9.2); cm=cam(path(k,[(0,(-7,-2.0,-11)),(1,(-4,3.0,-15))]),path(k,[(0,(0,.5,0)),(1,(1.5,-1.5,0))]),30,.03+.22*math.exp(-abs(w)*4)*(w>-.05),fr,roll=-6); s=Shot(cm); p=np.array((0,0.5*S_(t*3),0))+(np.array((1.2,-1.6,1))*max(0,w)*1.2 if bk else 0); R=RZ(-60)@RX(38+5*S_(t*5))@RY(22*S_(t*2.3)+w*50*(w>0)); M=ship(s,p,R); d=nrm(R@V3(0,1,0)); sp=[]
    s.lamp((p[0],p[1]+2,p[2]-3),'#ff8a30',5*(.7+.3*S_(t*37)),12)
    if bk:      # pieces of the hull
        q=np.random.default_rng(9)
        for i in range(15): v=nrm(q.normal(0,1,3))*q.uniform(3,8); a=uu(p*0)+v*w*(1.3 if i else 1)+d*w*7; m_=part_piece(i); s.put(m_,Mx(RX(q.uniform(100,400)*w)@RZ(q.uniform(100,400)*w)*q.uniform(.5,1.1),a))
    s.render(lit(((-4,6,-5),'#cfdcff',1.15),((5,2,4),'#8fa4ff',.7),((-2,-3,-5),'#ff9a50',.6)),amb('#7a86c8',.5,'#8a5a5a',.42),18,.25,ext=9,ctr=p,bg=lambda c:sky(c,t,moon=(-40,60,330),oy=-u*1.5,ox=u*.4,cov=.45,clk=.95)); s.dof()
    e=M@V3(.62,2.7,.95,1); e2=M@V3(-.62,2.7,.95,1); g=1 if t>5.0 else .5; [s.fire(x[:3],d+V3(0,0,.35),(4.5+1.5*S_(t*19))*g*(1.5 if bk else 1),.42,.62 if bk else .34,t+i) for i,x in enumerate((e,e2))]
    q=np.random.default_rng(5); s.spark([(M[:3,3]+d*((q.uniform(0,22)+t*20*q.uniform(.6,1.2))%22)+q.normal(0,1,3)*(.5+1.2*q.random()),.07,q.uniform(.3,1)) for _ in range(70)],'#ff8a30',(1,.85,.5))
    if bk:
        if w<.9: s.blast(uu(p),5.2*(1-math.exp(-w*8))+.5,t,w*1.25,5.)
        for i in range(5):
            a=[(-1,.55,-.1),(-.35,1,.3),(.45,.95,-.2),(1,.6,.35),(.9,-.1,-.4)][i]; f_=lambda v:uu(np.array(a)*(1-math.exp(-v*1.5))*17+np.array((0,1.4*v*v,0))); v=max(0,w); s.lines([(f_(max(0,v-.03*(j+1))),f_(max(0,v-.03*j)),.34*(1-j/20),1-j/20) for j in range(20)],LCOL[i],(1,1,1),.9,False); s.shine(f_(v),1.1,LCOL[i],.95,170,False)
        if w<.3: s.f+=(1-w/.3)*.55*hx('#ffe0a8')
    L=np.zeros((H,W),F); r=np.random.default_rng(fr); vx,vy,_=proj(cm,cm[:3]+uu((5,-5,3))*10)
    for _ in range(34): x0,y0=r.uniform(0,W),r.uniform(0,H); ln=r.uniform(40,170); cv2.line(L,(int(x0),int(y0)),(int(x0-ln*.55),int(y0-ln*.8)),float(r.uniform(.05,.2)),1,cv2.LINE_AA)
    s.f+=L[...,None]*hx('#dfe6ff'); return post(s.f,t,fr,END,ex=1.15,fi=0,fo_=0)
_pc={}
def part_piece(i):
    if i not in _pc:
        q=np.random.default_rng(i); P,N,M=SHP; c=P.mean(1); o=c[q.integers(len(c))]; k=np.linalg.norm(c-o,axis=1)<q.uniform(.35,.8); _pc[i]=(P[k]-o.astype(F),N[k],M[k])
    return _pc[i]
if __name__=='__main__': main(frame,END,'f6')
