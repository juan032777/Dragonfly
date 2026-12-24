# 8. The Spark: Nyx hatches, and nobody is there
from mv import *
import f1
from f1 import NX,FO,EGG
import f6
END=20.; MOON=(-62,96,330); E0=(1.75,.75,-1.0); TOUCH,BURST=5.0,8.9
SHARD=f6.part_piece(3); 
def pieces():
    P,N,M=EGG; P,N,M=cutup(P,N,M,.10); c=np.ascontiguousarray(P.mean(1).astype(F)); q=np.empty(len(c),np.int32); lib.cells(len(c),pp(c),cf(2.6),pp(q)); u,i=np.unique(q,return_inverse=True); ctr=np.stack([np.bincount(i,c[:,k])/np.bincount(i) for k in range(3)],1).astype(F); th=.035; Pi=P-N*th; gm=reg([[*hx('#ffd890'),*(hx('#ffb04a')*.9),.2,0]]); return P,N,M,i,ctr,Pi,gm
PC=pieces()
C=lambda t:[k for a,k in((0,'a'),(5.4,'b'),(BURST-.02,'c'),(12.6,'d'),(17.0,'e')) if t>=a][-1]
def frame(fr):
    t=fr/FPS; c=C(t); m=lambda a,b,k:path(k,[(0,a),(1,b)])
    if c=='a': k=t/5.4; cm=cam(m((3.2,2.0,-6.2),(2.9,1.75,-5.0),k),m((.6,2.4,0),(1.0,1.45,-1),sm(t,1.5,4.6)),36,.004,fr); foc,ap=4.6,.9
    if c=='b': k=(t-5.4)/3.5; cm=cam(m((1.2,1.95,-4.0),(1.35,1.9,-3.4),k),m((1.6,1.55,-1),(1.72,1.62,-1),k),42,.004+.016*k*k,fr); foc,ap=2.9,1.
    if c=='c': k=(t-BURST)/3.7; cm=cam(m((2.6,1.5,-5.6),(2.1,1.9,-4.9),k),m((1.6,2.0,-1),(1.5,2.75,-1),sm(k)),30,.004+.12*math.exp(-(t-BURST)*4),fr); foc,ap=4.5,.7
    if c=='d': k=(t-12.6)/4.4; cm=cam(m((2.2,2.95,-4.7),(2.05,2.85,-4.0),k),m((1.75,2.62,-1.2),(1.78,2.66,-1.2),k),40,.004,fr); foc,ap=3.0,1.1
    if c=='e': k=sm(t,17,20); cm=cam(m((.2,3.4,-6.5),(-.6,5.2,-9.5),k),m((1.8,2.4,0),(3.6,2.4,6),k),30,.004,fr); foc,ap=9,.4
    s=Shot(cm); s.put(FO); lit_=sm(t,TOUCH,TOUCH+2.5); rk=0
    for a in(5.6,6.5,7.2,7.7,8.1,8.4,8.65): u=t-a; rk+=(math.exp(-u*3.5)*S_(u*19)*(5+(a-5.6)*2.6) if 0<u else 0)
    ME=at(E0,0,1.12,rk*.6,rk)
    if t<BURST:
        P,N,M=EGG; b=s.CW; e0=EGG[2].min(); s.CW[e0:e0+2,3:6]+=hx('#ff9a3a')*.55*lit_*(.8+.2*S_(t*9)); s.put(EGG,ME)
    else:
        P,N,M,i,ctr,Pi,gm=PC; w=t-BURST; low=ctr[:,2]<.62; d=nrm3(ctr-V3(0,0,.7)); dr=(1-np.exp(-w*2.2))/2.2; q=np.random.default_rng(3); v=d*q.uniform(3.2,6.5,(len(ctr),1)); v[low]=0; mv=v*dr; mv[:,2]+=np.where(low,0,2.2*w-4.2*w*w).astype(F); mv[:,2]=np.maximum(mv[:,2],-(ctr[:,2]*1.0)+.02-.1); ang=np.where(low,0,q.uniform(4,10,len(ctr))*dr)[:,None]; ax=nrm3(q.normal(0,1,(len(ctr),3))).astype(F); K=np.zeros((len(ax),3,3),F); K[:,0,1],K[:,0,2],K[:,1,0],K[:,1,2],K[:,2,0],K[:,2,1]=-ax[:,2],ax[:,1],ax[:,2],-ax[:,0],-ax[:,1],ax[:,0]; R=(np.eye(3,dtype=F)[None]+np.sin(ang)[:,None]*K+(1-np.cos(ang))[:,None]*(K@K)).astype(F); f_=lambda P_:(np.einsum('nij,nkj->nki',R[i],P_-ctr[i][:,None])+(ctr[i]+mv[i])[:,None]).astype(F); Nn=np.einsum('nij,nkj->nki',R[i],N).astype(F); s.put((f_(P),Nn,M),ME); s.CW[gm,3:6]*=max(.12,math.exp(-w*.9)); s.put((f_(Pi),-Nn,M*0+gm),ME)
    # the little piece of his ship
    sp=curve(t,[(0,(-2.6,9.5,.5)),(1.6,(-1.0,6.2,-.6)),(3.2,(-.35,3.2,-1.5)),(3.95,(.05,1.12,-1.75)),(4.3,(.30,1.42,-1.75)),(TOUCH-.25,(.72,1.10,-1.7)),(TOUCH,(.98,1.12,-1.62)),(6,(.95,1.10,-1.65))]); al=1-sm(t,TOUCH+.1,TOUCH+1.6)
    MS=at(sp,t*150*(t<4.6),.62,t*110*(t<4.6)+20,30); s.put(SHARD,MS); g=np.array(sp)+(0,.10,-.10); s.put((GEM[0],GEM[1],GEM[2]*0+GEMM[1]),Mx(RZ(t*40)*.13*max(.05,al),uu(g))); s.lamp(g+(0,.1,-.3),'#ffb040',2.6*al,4)
    nyx_=None
    if t>BURST-.05:
        w=t-BURST; p=curve(t,[(BURST-.05,(1.75,1.3,-1.0)),(BURST+.55,(1.6,3.0,-1.0)),(BURST+1.5,(1.5,2.55,-1.1)),(12.6,(1.45,2.6,-1.0)),(16.6,(1.45,2.55,-1.0)),(17.6,(1.7,2.7,-.4)),(18.6,(2.6,2.35,2.6)),(19.3,(3.0,2.9,4.6)),(20.1,(4.3,2.5,8.4))]); y=path(t,[(BURST,(172,)),(BURST+.7,(250,)),(BURST+1.4,(190,)),(12.6,(222,)),(16.8,(228,)),(17.5,(95,)),(20,(75,))])[0]; wob=S_(t*7)*8*(1-sm(t,BURST+1.6,12))+S_(t*9)*9*sm(t,17.2,18)
        s.actor(NX,[('Shock',BURST-.1,1,1),('Hover',BURST+1.3,1,1),('Look',11.4,.8,1),('Sad',14.7,1,1),('Look',16.4,1.4,1),('Fly',17.3,1.3,1)],t,at(p,y,.92*sm(t,BURST-.06,BURST+.25)+.001,0,wob),'nyx'); nyx_=p
    glw=lit_*(1-sm(t,BURST+.2,BURST+2.2)); s.lamp((1.75,1.9,-2.2),'#ffb050',3.6*glw,5); s.lamp((-6.6,1.5,4.2),'#7dffd0',3,7); s.lamp((7.4,1.5,5),'#7dd0ff',3,7); s.lamp((1.75,2.6,-3.2),'#ffd8a8',1.1*sm(t,BURST+1,BURST+2),4)
    s.render(lit(((-5,7,-4),'#d3deff',.95),((6,4,5),'#ff9a5a',.75),((3,2,-7),'#ffd9a8',.30)),amb('#6478c8',.5,'#3a5a58',.36),foc,ap,ext=8,ctr=(.4,1.5,-.5),bg=sky(cm,t+30,moon=MOON),haze=('#2c3f92',.75,75)); x,y,z=proj(cm,uu((34,3,150))); hid=(s.ds>60).astype(F); s.f+=(np.exp(-(((XX-x)/(W*.34))**2+((YY-y)/(H*.16))**2))*hid)[...,None]*hx('#ff7a2a')*(.36+.06*S_(t*7)); s.dof()
    if al>0: s.shine(uu(g),.42,'#ffb040',.8*al,200,False)
    if t<4.6: s.lines([(uu(curve(max(0,t-.04*(j+1)),[(0,(-2.6,9.5,.5)),(1.6,(-1.0,6.2,-.6)),(3.2,(-.35,3.2,-1.5)),(3.95,(.05,1.12,-1.75)),(5,(.9,1.1,-1.7))])),uu(curve(max(0,t-.04*j),[(0,(-2.6,9.5,.5)),(1.6,(-1.0,6.2,-.6)),(3.2,(-.35,3.2,-1.5)),(3.95,(.05,1.12,-1.75)),(5,(.9,1.1,-1.7))])),.05*(1-j/14),1-j/14) for j in range(14)],'#ffa030',(1,.95,.7),.8)
    # the light runs into the shell: glowing cracks
    if TOUCH<t<BURST:
        q=np.random.default_rng(12); sg=[]; gr=sm(t,TOUCH+.1,BURST-.3)
        for k in range(9):
            a=1.95+q.uniform(-.25,.25); b=1.75+q.uniform(-.2,.2); 
            for j in range(16):
                a2=a+q.normal(0,.13)+(k-4)*.045; b2=b+q.uniform(-.17,.07)*(1 if k%3 else -1); 
                if j/16>gr: a,b=a2,b2; continue
                S1=lambda a,b:(ME@np.append(V3(math.cos(a)*.62*S_(b)*(1+.16*math.cos(b))*1.015,S_(a)*.62*S_(b)*(1+.16*math.cos(b))*1.015,-.84*math.cos(b)+.78),1).astype(F))[:3]; sg.append((S1(-a,3.1416-b),S1(-a2,3.1416-b2),.018,.6+.4*S_(t*13+k))); a,b=a2,b2
        s.lines(sg,'#ffa83a',(1,.97,.78),.55+.6*sm(t,7,BURST)); s.shine(uu((1.75,1.6,-1.4)),1.1,'#ffb050',.40*lit_*(.8+.2*S_(t*9)),400,False)
    if t>=BURST:
        w=t-BURST; s.f+=max(0,1-w/.30)*.8*hx('#ffe6b0'); s.shine(uu((1.75,2.0,-1.2)),2.4,'#ffc860',1.0*math.exp(-w*1.8),600,False); L=np.zeros((H,W),F); x,y,z=proj(cm,uu((1.75,1.9,-1)))
        if w<1.0: [cv2.line(L,(int(x+math.cos(a)*r0*(1+w*2)),int(y+S_(a)*r0*(1+w*2))),(int(x+math.cos(a)*(r0*(1+w*2)+190*(1-w))),int(y+S_(a)*(r0*(1+w*2)+190*(1-w)))),float(1-w),3,cv2.LINE_AA) for a,r0 in[(k*.349,150+30*(k%3)) for k in range(18)]]; s.f+=glow(L,hx('#ffd060'),((3,1.1),(10,.8)))
        q=np.random.default_rng(8); s.spark([(uu((1.75+math.cos(a)*r*(1-math.exp(-w*2)),1.6+h*(1-math.exp(-w*2))-.5*w*w*.3,-1+S_(a)*r*(1-math.exp(-w*2)))),.035,max(0,1-w/3.2)*(.6+.4*S_(t*9+a*5))) for a,r,h in zip(q.uniform(0,6.28,60),q.uniform(.6,3.2,60),q.uniform(-.2,3,60))],'#ffd060',(1,.97,.8))
    q=np.random.default_rng(7); s.spark([(uu((q.uniform(-10,10)+S_(t*.6+i)*.7,(q.uniform(0,9)-(t*.5*q.uniform(.6,1.2)))%9,q.uniform(-4,8))),.032,.5+.4*S_(t*5+i)) for i in range(30)],'#ff8a30',(1,.8,.5),.8*(1-.6*sm(t,10,16)))
    if t>17.6: s.notes([(uu((5+.3*S_(t+k)+k*.8,2.6+.4*S_(t*1.3+k)+k*.35,9+k*2.4)),.55,'#8ff0ff',8*S_(t+k),.75*sm(t,17.6+k*.25,18.3+k*.25)) for k in range(5)])
    return post(s.f,t,fr,END,[(13.0,14.2,'Hello?'),(15.0,16.3,'...Anybody?')],ex=1.18,fi=.8,fo_=.6)
nrm3=lambda a:a/(np.linalg.norm(a,axis=1,keepdims=True)+1e-9)
if __name__=='__main__': main(frame,END,'f8')
