# 7. The Spark
from mv2 import *
import f1; from f1 import FO; from f8 import SHARD
END=26.0; NX,BB=nyxes(); MOON=(-62,96,330); E0=(1.75,.75,-1.0); TOUCH,BURST=7.0,14.6
SUB=[(1.0,3.7,'S:So that should have been\nthe end of it.'),(4.0,6.2,'S:One quiet egg in the dark.'),(7.9,10.6,"S:But he'd been carrying\nthe light of the whole world."),(10.9,13.2,'S:And some of it got away from him.'),(18.9,20.4,'N:...Hello?'),(21.6,23.3,'N:Mama?')]
C=lambda t:[k for a,k in((0,'a'),(7.5,'b'),(BURST-.02,'c'),(18.4,'d'),(23.6,'e')) if t>=a][-1]
SPK=[(0,(-3.4,12.5,.5)),(2.4,(-1.6,8.2,-.4)),(4.4,(-.6,4.6,-1.3)),(5.8,(.35,2.75,-1.9)),(TOUCH,(1.42,1.98,-1.72)),(9,(1.45,1.95,-1.62))]
BEAT=(7.3,8.7,10.0,11.2,12.2,13.0,13.6,14.1,14.4)
pulse=lambda t:max([0]+[math.exp(-(t-a)*4.5)+.6*math.exp(-abs(t-a-.2)*9)*(t>a+.05) for a in BEAT if t>=a])
def frame(fr):
    t=fr/FPS; c=C(t); m=lambda a,b,k:path(k,[(0,a),(1,b)])
    if c=='a': k=t/7.5; cm=cam(m((4.0,2.3,-8.0),(2.7,1.95,-4.9),k),m((.6,3.3,0),(1.2,1.75,-1),sm(t,2.0,6.6)),36,.004,fr); foc,ap=5.0-.8*k,.9
    if c=='b': k=(t-7.5)/7.1; cm=cam(m((2.15,1.95,-4.0),(1.85,2.0,-3.05),k),m((1.55,1.78,-1.2),(1.52,1.86,-1.2),k),42,.003+.014*k*k,fr); foc,ap=2.4,.9
    if c=='c': k=(t-BURST)/3.8; cm=cam(m((2.5,1.5,-5.0),(2.0,2.0,-3.9),k),m((1.6,2.0,-1),(1.5,2.45,-1),sm(k)),32,.004+.12*math.exp(-(t-BURST)*4),fr); foc,ap=3.6,.7
    if c=='d': k=(t-18.4)/5.2; cm=cam(m((2.05,2.55,-3.3),(1.85,2.48,-2.75),k),m((1.68,2.44,-1.2),(1.66,2.46,-1.2),k),40,.003,fr); foc,ap=1.9-.30*k,.9
    if c=='e': k=sm(t,23.6,26); cm=cam(m((.2,3.0,-6.0),(-.4,4.6,-8.8),k),m((1.8,2.4,0),(3.6,2.4,6),k),30,.004,fr); foc,ap=9,.4
    s=Shot(cm); s.put(FO); lit_=sm(t,TOUCH,TOUCH+3.5); pu=pulse(t); rk=sum(math.exp(-(t-a)*3.5)*S_((t-a)*19)*(2.0+(a-7)*1.3) for a in BEAT if t>a); ME=at(E0,0,1.12,rk*.6,rk)
    if t<BURST:
        egg(s,ME,[99,99,99],hot=lit_*(.35+.65*pu)); wk=sm(t,11.7,12.7); inegg(s,BB,[('Doze',0,1,1),('Look',11.8,1,1),('Shock',13.8,1,1)],t,ME,out=-.15+.15*wk,wid=.27+.03*wk,pitch=14*(1-wk)); asleep(s,BB,1-wk)
    else:
        BB.V.k=(1.42,1.16,.50,.66); P,N,M,i,ctr,Pi,inn,hot=PC; kp=~HOLES[3][i]; w=t-BURST; low=ctr[:,2]<.62; d=nrm3(ctr-V3(0,0,.7)); dr=(1-np.exp(-w*2.2))/2.2; q=np.random.default_rng(3); v=d*q.uniform(3.2,6.5,(len(ctr),1)); v[low]=0; mv_=v*dr; mv_[:,2]+=np.where(low,0,2.2*w-4.2*w*w).astype(F); mv_[:,2]=np.maximum(mv_[:,2],-ctr[:,2]-.08); ang=np.where(low,0,q.uniform(4,10,len(ctr))*dr)[:,None]; ax=nrm3(q.normal(0,1,(len(ctr),3))).astype(F); K=np.zeros((len(ax),3,3),F); K[:,0,1],K[:,0,2],K[:,1,0],K[:,1,2],K[:,2,0],K[:,2,1]=-ax[:,2],ax[:,1],ax[:,2],-ax[:,0],-ax[:,1],ax[:,0]; R=(np.eye(3,dtype=F)[None]+np.sin(ang)[:,None]*K+(1-np.cos(ang))[:,None]*(K@K)).astype(F); f_=lambda P_:(np.einsum('nij,nkj->nki',R[i[kp]],P_[kp]-ctr[i[kp]][:,None])+(ctr[i[kp]]+mv_[i[kp]])[:,None]).astype(F); Nn=np.einsum('nij,nkj->nki',R[i[kp]],N[kp]).astype(F); s.put((f_(P),Nn,M[kp]),ME); s.CW[hot,3:6]*=max(.06,math.exp(-w*.9)); s.put((f_(Pi),-Nn,M[kp]*0+hot),ME)
        p=curve(t,[(BURST-.05,(1.62,1.75,-1.2)),(BURST+.5,(1.55,2.95,-1.2)),(BURST+1.4,(1.5,2.30,-1.15)),(18.4,(1.48,2.36,-1.15)),(23.0,(1.48,2.32,-1.15)),(23.9,(1.7,2.5,-.4)),(24.8,(2.6,2.2,2.6)),(25.4,(3.0,2.7,4.6)),(26.2,(4.3,2.3,8.4))]); y=path(t,[(BURST,(200,)),(BURST+.6,(270,)),(BURST+1.4,(205,)),(18.4,(236,)),(19.8,(228,)),(20.8,(262,)),(23.1,(258,)),(23.8,(95,)),(26,(75,))])[0]; wob=S_(t*7)*8*(1-sm(t,BURST+1.6,18))+S_(t*9)*9*sm(t,23.4,24)
        s.actor(BB,[('Shock',BURST-.1,1,1),('Hover',BURST+1.3,1.2,1),('Look',16.8,.8,1),('Sad',21.0,1,1),('Look',23.0,1.4,1),('Fly',23.6,1.3,1)],t,at(p,y,.47*(1+.12*math.exp(-max(0,w-.1)*3)),0,wob),'nyx')
    sp=curve(t,SPK) if t<TOUCH else np.array(SPK[4][1]); al=1-sm(t,TOUCH+.1,TOUCH+1.0); s.lamp(sp,HC[0],3.0*al,4)
    glw=lit_*(1-sm(t,BURST+.2,BURST+2.2)); s.lamp((1.6,2.0,-2.5),'#8dff7a',3.0*glw*(.35+.65*pu),4.5); s.lamp((-6.6,1.5,4.2),'#7dffd0',3,7); s.lamp((7.4,1.5,5),'#7dd0ff',3,7); s.lamp((1.75,2.6,-3.2),'#ffd8a8',.9+.4*sm(t,BURST+1,BURST+2),4)
    s.render(lit(((-5,7,-4),'#d3deff',.95),((6,4,5),'#ff9a5a',.75),((3,2,-7),'#ffd9a8',.30)),amb('#6478c8',.5,'#3a5a58',.36),foc,ap,ext=8,ctr=(.4,1.5,-.5),bg=sky(cm,t+30,moon=MOON),haze=('#2c3f92',.75,75)); x,y,z=proj(cm,uu((34,3,150))); hid=(s.ds>60).astype(F); s.f+=(np.exp(-(((XX-x)/(W*.34))**2+((YY-y)/(H*.16))**2))*hid)[...,None]*hx('#ff7a2a')*(.36+.06*S_(t*7)); s.dof()
    if al>0 and t<TOUCH+1:
        s.lines([(uu(curve(max(0,min(t,TOUCH)-.05*(j+1)),SPK)),uu(curve(max(0,min(t,TOUCH)-.05*j),SPK)),.05*(1-j/16),1-j/16) for j in range(16)],HC[0],(.95,1,.9),.8*al); s.orb(sp,.10*max(.3,al),0,t,None,al,1.2,world=False,fl=False,tol=.3)
    if TOUCH<t<BURST:      # the light runs into the shell
        q=np.random.default_rng(12); sg=[]; gr=sm(t,TOUCH+.1,BURST-.3)
        for k in range(11):
            a=1.35+q.uniform(-.3,.3); b=1.45+q.uniform(-.2,.2)
            for j in range(18):
                a2=a+q.normal(0,.13)+(k-5)*.055; b2=b+q.uniform(-.17,.07)*(1 if k%3 else -1)
                if j/18>gr: a,b=a2,b2; continue
                S1=lambda a,b:V3(math.cos(a)*.62*S_(b)*(1+.16*math.cos(b))*1.015,S_(a)*.62*S_(b)*(1+.16*math.cos(b))*1.015,-.84*math.cos(b)+.78); p1,p2=S1(-a+math.pi,3.1416-b),S1(-a2+math.pi,3.1416-b2); p1[1]=abs(p1[1]); p2[1]=abs(p2[1])
                if min(np.linalg.norm(p1-HOLE),np.linalg.norm(p2-HOLE))>.33 and min(np.linalg.norm(p1-FOOT),np.linalg.norm(p2-FOOT))>.2: sg.append(((ME@np.append(p1,1).astype(F))[:3],(ME@np.append(p2,1).astype(F))[:3],.018,.35+.65*pu))
                a,b=a2,b2
        s.lines(sg,'#6fff4a',(.95,1,.85),.5+.6*sm(t,11,BURST)); s.shine(uu((1.6,1.8,-1.6)),1.0,'#7dff5a',.42*lit_*(.25+.75*pu),400,False)
    if t>=BURST:
        w=t-BURST; s.f+=max(0,1-w/.30)*.8*hx('#e8ffd0'); s.shine(uu((1.75,2.0,-1.2)),2.2,'#9dff70',1.0*math.exp(-w*1.8),600,False); L=np.zeros((H,W),F); x,y,z=proj(cm,uu((1.75,1.9,-1)))
        if w<1.0: [cv2.line(L,(int(x+math.cos(a)*r0*(1+w*2)),int(y+S_(a)*r0*(1+w*2))),(int(x+math.cos(a)*(r0*(1+w*2)+190*(1-w))),int(y+S_(a)*(r0*(1+w*2)+190*(1-w)))),float(1-w),3,cv2.LINE_AA) for a,r0 in[(k*.349,150+30*(k%3)) for k in range(18)]]; s.f+=glow(L,hx('#a0ff70'),((3,1.1),(10,.8)))
        q=np.random.default_rng(8); s.spark([(uu((1.75+math.cos(a)*r*(1-math.exp(-w*2)),1.6+h*(1-math.exp(-w*2))-.15*w*w,-1+S_(a)*r*(1-math.exp(-w*2)))),.032,max(0,1-w/3.2)*(.6+.4*S_(t*9+a*5))) for a,r,h in zip(q.uniform(0,6.28,60),q.uniform(.6,3.2,60),q.uniform(-.2,3,60))],'#a8ff70',(1,1,.85))
    q=np.random.default_rng(7); s.spark([(uu((q.uniform(-10,10)+S_(t*.6+i)*.7,(q.uniform(0,9)-(t*.5*q.uniform(.6,1.2)))%9,q.uniform(-4,8))),.032,.5+.4*S_(t*5+i)) for i in range(30)],'#ff8a30',(1,.8,.5),.8*(1-.6*sm(t,15,22)))
    if t>23.6: s.notes([(uu((5+.3*S_(t+k)+k*.8,2.6+.4*S_(t*1.3+k)+k*.35,9+k*2.4)),.55,'#8ff0ff',8*S_(t+k),.75*sm(t,23.6+k*.25,24.3+k*.25)) for k in range(5)])
    return post2(s.f,t,fr,END,SUB,ex=1.18,fi=.8,fo_=.6)
if __name__=='__main__': main(frame,END,'p7')
