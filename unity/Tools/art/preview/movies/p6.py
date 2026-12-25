# 6. The Fall: he falls asleep, something blows up on the alien ship, the egg goes still
from ck import *
import f1,gm
from f1 import FO,SHIPM,MOMP,MOON
END=53.4; NX,BB=nyxes(); E0=(1.75,.75,-1.0); SHP,HOOD=part('ship',1.),part('hood'); gm.SUB=[]; gm.END=99.; CRASH=28.8
from p2 import KP
SUB=[(.9,3.3,'F:Stay awake. Stay awake.'),(4.0,6.3,'F:I promised. I...'),(7.6,10.2,"S:He tried. I'll give him that."),(12.6,15.2,'S:And up there, something went\nvery wrong for them.'),(15.6,17.6,"S:...I'll get to that, too."),(22.4,24.9,"M:That's it, sweetheart.\nOne more push."),(34.5,36.2,'B:Mama? She stopped.'),(36.8,37.9,'M:...I know.'),(38.4,40.0,'B:Are we leaving her?'),(40.4,42.6,'M:I have to get you somewhere safe.'),(43.4,45.9,'M:You were so close, little one.'),(47.0,48.9,"S:Don't be angry with her."),(49.3,52.3,'S:She had three others,\nand the sky was falling.')]
C=lambda t:[k for a,k in((0,'a'),(7.0,'o'),(9.8,'x'),(17.8,'d'),(21.6,'1'),(25.8,'2'),(29.5,'3'),(31.9,'4'),(37.9,'5'),(46.4,'6')) if t>=a][-1]
def frame(fr):
    t=fr/FPS; c=C(t)
    if c=='a':
        e=sm(t,0,7); per=1.5+1.3*sm(t,2,6.5); lid=1-.55*sm(t,1.5,2.4)*(1-sm(t,2.6,2.8))-.8*sm(t,3.2,4.0)*(1-sm(t,4.1,4.25))-.97*sm(t,4.9,6.1); s=cock(gm.cam(V3(.55,-3.0,2.05)*(1-e)+V3(.28,-2.3,1.95)*e,V3(.02,-.02,1.76),42,.006,fr),t,fr,FXG,[('C',-1.6,.75,0)],1.-.35*sm(t,4.8,6.6),max(.03,lid),foc=2.5,ap=.9,b=beat(t,per)*(1-.4*sm(t,4,6.5)),toast=Mx(RZ(12+10*S_(t*.8))@RX(14*t)@RY(-20+13*t),(-1.0+.30*sm(t,0,4),.42,2.55-.07*t+.03*S_(t*2)))@Mx(np.eye(3,dtype=F)*.95,(0,0,0)))
        d=np.hypot((XX-W/2)/W,(YY-H/2)/H)[...,None]; v=sm(t,4.6,6.8); s.f=s.f*(1-v*np.clip(.30+d*1.6,0,1)); return post2(s.f,t,fr,END,SUB,ex=1.14,fi=.5,fo_=0)
    if c=='o': gm.FPS=24; return lines2(gm.frame(int(round((29.2+(t-7.0))*24))),t,SUB)
    if c=='x': return shipblast(t,fr)
    if c=='d': return diving(t,fr)
    return nest(t,fr,c)
def shipblast(t,fr):
    u=t-9.8; m=lambda a,b,k:path(k,[(0,a),(1,b)]); B0=11.2; w=t-B0; cm=cam(m((-1.5,0,0),(1.0,.8,-3),u/8),m((1,9.5,90),(1.5,9.0,90),sm(u,0,8)),33,.02+.5*math.exp(-abs(w)*3)*(w>-.03),fr); s=Shot(cm); SP=np.array((3.,15,95)); M=at(SP,20+t*4,2.3,-10); s.put(SHIPM,M)
    fp=np.array((-5.2-.25*u,-1.0-.9*u-.12*u*u,27)); FMs=Mx(RZ(40)@RX(-24-6*u)@RY(20+25*S_(u*.8)),uu(fp)); s.put(SHP,FMs); s.put(HOOD,FMs)
    P0=np.array((-9.,14.0,80)); fl=math.exp(-max(0,w)*1.1)*(w>0); s.lamp(P0+(0,-3,-6),'#ffb050',60*fl+6*(w>0)*(.6+.4*S_(t*17)),50)
    s.render(lit(((-4,6,-5),'#cfdcff',1.1),((5,2,4),'#8fa4ff',.7),((-2,-3,-5),'#7f94ff',.4)),amb('#7a86c8',.5,'#5a5a8a',.42),60,0,ext=30,ctr=SP,bg=lambda c:sky(c,t,moon=(74,84,330),clk=.9,cov=.47,oy=-u*.05)); s.dof()
    if w>0:
        s.blast(uu(P0),13*(1-math.exp(-w*6))*(1 if w<1.4 else max(0,1-(w-1.4)/.8))+.1,t,min(1.25,w*.7),5.)
        if w<.35: s.f+=(1-w/.35)*.6*hx('#ffe0a8')
        if w>1: r=np.random.default_rng(3); s.spark([(uu(P0+np.array((r.normal(0,2),-((r.uniform(0,9)+w*4)%9),r.normal(0,1)))),.16,.8) for _ in range(26)],'#ff8a30',(1,.85,.5),.9)
        # three get away; the fourth is caught
        for e,(a,b) in {1:((-30,16,86),(-74,-34,150)),2:((-14,-4,84),(-10,-60,140)),3:((14,44,90),(86,40,170))}.items():
            q=lambda v:P0*(1-v)**2+2*v*(1-v)*np.array(a)+v*v*np.array(b); v=min(1.05,max(0,(w-.10-.12*e)/3.6))**.75
            if v<=0 or v>1.04: continue
            s.lines([(uu(q(max(0,v-.016*(j+1)))),uu(q(max(0,v-.016*j))),1.3*(1-j/16),(1-j/16)) for j in range(16)],HC[e],(1,1,1),.75,False); s.orb(q(v),3.6,e,t,None,1.,1.4,world=False,occ=False)
        v=sm(w,.3,1.5); g=sm(w,1.8,2.4); bk=sm(w,2.6,4.6); top=SP+np.array((0,-3.5,-3)); out=P0+np.array((7*v,-9*v-1.2*S_(w*2)*(1-bk),-6*v)); p=out*(1-bk)+(top+np.array((0,-1,-4)))*bk
        if g>0 and bk<1:
            x0,y0,_=proj(cm,uu(top)); x1,y1,_=proj(cm,uu(p)); L=np.zeros((H,W),F); n=V3(-(y1-y0),x1-x0); n=n/(np.linalg.norm(n)+1e-6); a_,b_=V3(x0,y0),V3(x1,y1); cv2.fillPoly(L,[np.array([(a_+n*8)*16,(b_+n*44)*16,(b_-n*44)*16,(a_-n*8)*16],np.int32)],1.,cv2.LINE_AA,4); s.f+=cv2.GaussianBlur(L,(0,0),3)[...,None]*hx('#6fff3a')*.75*g*(.8+.2*S_(t*21))
        if bk<.99: s.orb(p,3.4*(1-.4*bk),4,t,None,1.,1.*(1-bk),world=False,occ=False)
    return post2(s.f,t,fr,END,SUB,ex=1.16,fi=0,fo_=0)
def diving(t,fr):
    u=t-17.8; k=u/3.8; s=cock(gm.cam((.45,-3.1+.5*k,2.15),(0,0,1.68),40,.02+.03*k,fr),t,fr,FXG,[('C',t-6.6-.02*S_(t*9),1,0)],.55,.02,alarm=1.,foc=2.7,ap=.9,fire=sm(u,.6,2.6),b=beat(t,2.8)*.6,oy=-u*1.7,shake=2.6,toast=Mx(RZ(80*u)@RX(130*u)@RY(60*u),(-.8+.35*S_(u*1.6),.30,2.25+.3*S_(u*2.1)))@Mx(np.eye(3,dtype=F)*.95,(0,0,0)))
    r=np.random.default_rng(fr//2); L=np.zeros((H,W),F)
    for _ in range(26): x0=r.uniform(0,W); y0=r.uniform(-.2,1)*H; ln=r.uniform(90,260)*(.4+k); cv2.line(L,(int(x0),int(y0)),(int(x0+20),int(y0+ln)),float(r.uniform(.05,.2)),2,cv2.LINE_AA)
    s.f+=(L*(s.ds>4.2))[...,None]*hx('#ffe0c0')*1.4*(.3+k); q=np.random.default_rng(3); s.spark([(V3(q.uniform(-3,3),q.uniform(1.8,3),((q.uniform(0,6)+t*5*q.uniform(.7,1.3))%5)-.2),.03,.8) for _ in range(40)],'#ff8a30',(1,.85,.55),sm(u,.6,1.6))
    return post2(s.f,t,fr,END,SUB,ex=1.15,fi=0,fo_=0)
ROCK=(21.9,22.6,23.6,24.4,25.2,26.4)
def nest(t,fr,c):
    m=lambda a,b,k:path(k,[(0,a),(1,b)]); shk=.25*math.exp(-abs(t-CRASH)*3)
    if c=='1': k=(t-21.6)/4.2; cm=cam(m((2.75,1.75,-5.2),(2.45,1.85,-4.6),k),m((1.15,1.95,-1.1),(1.10,2.0,-1.1),k),38,.005,fr); foc,ap=3.6,.8
    if c=='2': k=(t-25.8)/3.7; cm=cam(m((1.4,1.6,-9.6),(.6,1.5,-9.0),k),m((1.6,9.2,12),(6.2,6.2,12),sm(t,26.6,28.8)),25,.006+shk,fr); foc,ap=12,.3
    if c=='3': k=(t-29.5)/2.4; cm=cam(m((2.6,2.6,-4.9),(2.0,2.45,-4.6),k),m((-1.6,2.2,-.6),(-1.5,2.2,-.6),k),36,.03*math.exp(-(t-29.5)*2)+.005,fr); foc,ap=5,1.
    if c=='4': k=(t-31.9)/6.; cm=cam(m((2.0,1.85,-3.6),(1.85,1.95,-3.1),k),m((1.52,1.80,-1.2),(1.50,1.86,-1.2),k),40,.003,fr); foc,ap=2.2,.9
    if c=='5': k=(t-37.9)/8.5; cm=cam(m((3.2,1.75,-5.6),(2.5,1.75,-4.6),k),m((.35,1.85,-.7),(.65,2.0,-.7),k),40,.004,fr); foc,ap=4.6,.9
    if c=='6': k=sm(t,46.4,53); cm=cam(m((2.7,1.55,-4.4),(3.4,2.2,-7.6),k),m((1.35,1.7,0),(.4,2.6,2),k),33,.004,fr); foc,ap=path(k,[(0,(3.6,)),(1,(7,))])[0],.9
    s=Shot(cm); s.put(FO); gone=sm(t,32.6,36.0); rk=sum(math.exp(-(t-a)*2.6)*S_((t-a)*13)*9 for a in ROCK if t>a)*(1-sm(t,28.8,30)); ME=at(E0,0,1.12,rk*.5,rk); egg(s,ME,[9,9,t-23.7])
    if gone<1 or c in '456': inegg(s,BB,[('Look',20,.9,1),('Shock',23.7,1,1),('Look',24.7,1.1,1),('Shock',28.7,1,1),('Sad',31.0,.8,1),('Doze',34.0,.6,0)],t,ME,out=-.02+.05*sm(t,23.7,24.1)-.13*gone,wid=.30-.03*gone,pitch=14*gone); asleep(s,BB,sm(t,33.0,34.8))
    lead=sm(t,46.6,47.8); mp=curve(t,[(21.6,(.10,2.72,-.55)),(25.6,(.10,2.72,-.55)),(28.4,(-1.7,3.2,.2)),(29.6,(-1.9,2.7,-.2)),(32,(-1.0,2.8,-.6)),(37.9,(-.62,2.75,-.55)),(42.4,(-.62,2.75,-.55)),(43.4,(-.12,2.52,-.65)),(45.6,(-.12,2.52,-.65)),(46.6,(-1.0,3.1,-.1)),(48.2,(-1.4,3.8,2.5)),(50.6,(-3.2,6.2,14)),(53.4,(-7,9.5,30))]); yw=path(t,[(21.6,(201,)),(25.6,(201,)),(26.8,(60,)),(29.6,(60,)),(31.4,(185,)),(33,(196,)),(38.2,(196,)),(38.8,(238,)),(42.2,(238,)),(42.8,(201,)),(45.8,(201,)),(47.2,(80,)),(47.8,(68,)),(53,(66,))])[0]; back=sm(t,48.2,48.6)*(1-sm(t,49.4,49.9)); tch=sm(t,42.7,43.4)*(1-sm(t,45.6,46.2))
    s.actor(NX,[('Sing',20,1,1),('Talk',22.2,1,1),('Look',25.4,1,1),('Shock',28.0,1,1),('Sad',31.0,1,1),('Talk',36.7,.6,1),('Sad',38.0,1,1),('Talk',40.3,.7,1),('Sad',42.6,1,1),('Talk',43.4,.55,1),('Sad',45.7,1,1),('Fly',47.0,1.1,1)],t,at(mp,yw+70*back,1.75,6*tch),'mom')
    for i,(q,y) in enumerate(KP):
        h=(-2.05+.55*i,1.45+.25*(i%2),-1.0-.5*i); g=[(-2.0,1.5,-1.7),(-.55,1.45,-2.0),(-2.6,1.9,-.9)][i]; a=46.8+i*.35; p=curve(t,[(21.6,q),(26.4,q),(28.6,h),(32,h),(37.9,g),(a,g),(a+2.2,(-3.8+i,5.2,9)),(a+5,(-7+i*1.4,8.4,28)),(a+7,(-8+i*1.4,9,36))]); s.actor(BB,[('Hover',i,1.1,1),('Shock',27.4+i*.15,1,1),('Sad',30.6+i*.3,1.1,1)]+([('Talk',38.3,1,1),('Sad',40.0,1.1,1)] if i==1 else [])+[('Fly',a,1.2,1)],t,at(p,path(t,[(21.6,(y,)),(26,(y,)),(27,(70,)),(29.4,(60,)),(31,(176,)),(38,(176,)),(38.3,(200 if i==1 else 176,)),(a,(170,)),(a+1.0,(66,))])[0],.42),'kid%d'%i)
    ball=None; u=(t-26.0)/(CRASH-26.0); bp=lambda v:path(v,[(0,(-30,62,150)),(1,(34,3,150))],False); fl=max(0,1-(t-CRASH)/1.6)*(t>=CRASH)
    if c=='2' and 0<=u<1: ball=bp(u)
    gl=sm(t,CRASH,CRASH+.2)*(.55+.12*S_(t*7)+.1*S_(t*11))*(1-.55*sm(t,32,46))
    s.lamp((-1.6,2.0,-3.0),'#ffcf90',2.4*(1-.75*sm(t,44,52)),6); s.lamp((-6.6,1.5,4.2),'#7dffd0',3,7); s.lamp((7.4,1.5,5),'#7dd0ff',3,7); s.lamp((1.6,2.1,-3.0),'#ffd9b8',1.5*(1-.65*gone),3)
    s.render(lit(((-5,7,-4),'#d3deff',.95),((6,4,5),'#7f94ff' if gl<.1 else '#ff9a5a',.7+.5*gl),((3,2,-7),'#ffd9a8',.42-.2*sm(t,44,52))),amb('#6478c8',.52+.3*fl,'#3a5a58',.36),foc,ap,ext=8,ctr=(-.4,1.5,-.5),bg=sky(cm,t,moon=MOON),haze=('#2c3f92',.75,75))
    if gl>0: x,y,z=proj(cm,uu((34,3,150))); hid=(s.ds>60).astype(F); s.f+=(np.exp(-(((XX-x)/(W*.34))**2+((YY-y)/(H*.20))**2))*hid)[...,None]*hx('#ff7a2a')*(.75*gl+1.4*fl)
    s.dof()
    if ball is not None:
        p=uu(ball); d=nrm(uu(bp(u+.02))-p); s.fire(p,-d,14+16*u,2.6,1.6,t*.5); s.shine(p,7,'#ffcf70',.9,260,False); q=np.random.default_rng(4)
        for i in range(5): v=max(0,u-.25-.1*i); w=q.uniform(-1,1); (s.lines([(uu(np.array(bp(u-.02*j-.03*i))+np.array((w*9*v,10*v*q.uniform(.2,1)-20*v*v,0))),uu(np.array(bp(u-.02*(j+1)-.03*i))+np.array((w*8*v,9*v,0))),.5*(1-j/5),1-j/5) for j in range(5)],'#ff9a30',(1,.9,.6),.7,False) if v>0 else 0)
    if CRASH<t<CRASH+2.8:      # his green light is knocked loose, and drops toward the stream
        v=(t-CRASH-.05)/2.3; q=lambda v:np.array((34,3,150))*(1-v)**2+2*v*(1-v)*np.array((2,86,140))+v*v*np.array((-34,-6,120)); v=max(0,min(1,v)); s.lines([(uu(q(max(0,v-.02*(j+1)))),uu(q(max(0,v-.02*j))),.9*(1-j/15),1-j/15) for j in range(15)],HC[0],(1,1,1),.8*(1-sm(v,.92,1)),False); s.orb(q(v),2.6,0,t,None,1.,1.2,world=False,occ=v>.6,tol=2)
    if CRASH<=t<CRASH+.25: s.f+=(1-(t-CRASH)/.25)*.22*hx('#ffc890')
    q=np.random.default_rng(7); s.spark([(uu((q.uniform(-9,9)+S_(t*.5+i)*.8,q.uniform(.5,6)+S_(t*.7+i*2)*.5,q.uniform(-5,6))),.028,(.35+.6*max(0,S_(t*1.7+i*1.9)))) for i in range(26)],'#ffd36a',(1,.95,.7),.7)
    if t>CRASH+.6: s.spark([(uu((q.uniform(-10,10)+S_(t*.6+i)*.7,(q.uniform(0,9)-(t*.55*q.uniform(.6,1.2)))%9,q.uniform(-4,8))),.035,.5+.4*S_(t*5+i)) for i in range(22)],'#ff8a30',(1,.8,.5),.8*sm(t,CRASH+.6,31.5))
    if c=='1': s.notes([(uu((.2+.3*S_(i*2.1),3.0+((t*.5+i*.33)%1)*1.2,-1.0)),.28,['#ffe08a','#8ff0ff','#c9a0ff'][i],10*S_(t+i),S_(math.pi*((t*.5+i*.33)%1))*.8) for i in range(3)])
    return post2(s.f,t,fr,END,SUB,ex=1.18,fi=0,fo_=.8)
if __name__=='__main__': main(frame,END,'p6')
