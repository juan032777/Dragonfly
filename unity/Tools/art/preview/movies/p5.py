# 5. Goodbye, Bolt: the green light, and the promise
from ck import *
import gm
gm.SUB=[]; gcam=gm.cam; END=49.0; BO=bolt(); HANG,LEV=part('hangar',1.3),part('lever'); DOORP=part('door',1.3); SCA,TRA=part('scoutA'),part('troopA')
SUB=[(.6,2.2,'F:That ship... I know that ship.'),(2.8,4.9,'F:Bolt, can you get the door?'),(7.4,9.4,'F:You did it! Come on, get in!'),(10.0,11.0,'F:Agh!'),(11.6,13.1,'F:My leg...'),(20.1,22.2,'F:What... what is this?'),(25.8,28.2,"F:There's more of them?\nFour more?"),(28.9,30.7,'F:And you want me to find them.'),(31.0,32.6,'F:Okay. Okay, I will.'),(32.9,34.3,'F:I promise.'),(34.7,36.6,"F:Now come on, there's room!"),(42.4,43.5,'F:...Bolt?'),(43.8,45.6,"F:I'm coming back for you!"),(45.9,48.2,"F:You hear me? I'm coming back!")]
POP=16.7; HITC=19.05
# where the new shots sit: (start, kind, old start, speed)
SEQ=[(0,'g',0,1),(15.5,'pop',0,1),(18.4,'hit',0,1),(22.5,'scr',0,1),(25.4,'ask',0,1),(34.5,'come',0,1),(36.7,'g',14.9,1),(38.8,'g',17.0,1),(39.8,'g',18.0,1),(42.0,'g',20.2,.78)]
_g=gm.flex_at
def gshot(T,fr,t0,o,sp,lv):
    gm.FPS=24/sp; f=int(round((o*24/sp)+(T-t0)*24)); t=f/gm.FPS; 
    for r in(0,): gm.CW[gm.FXM+list(gm.FX_.names).index('gem0'),:3]=hx('#12141c')*(1-lv)+hx(HC[0])*.8*lv; gm.CW[gm.FXM+list(gm.FX_.names).index('gem0'),3:6]=hx(HC[0])*lv*(.6+.6*beat(T))
    return gm.frame(f)
import types; src=open('/tmp/gr/gm.py').read()      # no crystals flying round him any more
def frame(fr):
    T=fr/FPS; t0,k,o,sp=[q for q in SEQ if T+1e-6>=q[0]][-1]; u=T-t0
    if k=='g': im=gshot(T,fr,t0,o,sp,1. if T>HITC else 0.)
    elif k in('pop','scr'): im=boltshot(T,u,fr,k)
    else: im=cockshot(T,u,fr,k)
    if T>END-.7: im=(im*(1-sm(T,END-.7,END-.1))).astype(np.uint8)
    return lines2(im,T,SUB)
def heart2(cx,cz,r,n=22): return [(cx+r*16*S_(a)**3/16.,cz+r*(13*math.cos(a)-5*math.cos(2*a)-2*math.cos(3*a)-math.cos(4*a)+2.5)/16.) for a in np.linspace(0,6.2832,n,endpoint=False)]
def boltshot(T,u,fr,k):
    e=sm(u,0,2.9); BP=V3(-5.4,4.0,0); yaw=40 if k=='pop' else 33
    if k=='pop': cm=gcam(V3(-4.25,.75,1.35)+V3(-.25,.35,.0)*e,V3(-5.38,4.0,1.25+.35*sm(u,1.0,1.5)),38,.006+.03*math.exp(-abs(T-POP)*9),fr); foc=3.2
    else: cm=gcam(V3(-4.25,1.75,.95)+V3(-.22,.35,-.02)*e,(-5.36,4.0,.80),36,.004,fr); foc=2.2
    s=Shot(cm); s.put(HANG); s.put(LEV,Mx(RX(38),(-6.5,5.0,1.32)))
    for p,y,P_ in((V3(-1.6,-6.6,0),0,SCA),(V3(-4.4,-7.6,0),0,TRA)): s.put(P_,Mx(RZ(180)*1.45,p))
    clip=[('Idle',T-5,1,1)] if k=='scr' or T<POP-.35 else [('Idle',10,1,1),('Brave',POP-.35,1.6,0),('Idle',POP+1.4,1,1)]
    M=Mx(RZ(yaw+(2.5*S_(T*31) if POP-.6<T<POP else 0)+(5*S_(T*4) if k=='scr' else 0))*1.75,BP); s.actor(BO,clip,T,M); scr=sm(u,.25,.55) if k=='scr' else 0
    if scr: 
        for n in('eye','eyehi','white','dim'): m=BO.mat('',n); s.CW[m,:3]=s.CW[m,:3]*(1-scr)+hx('#0a141c')*scr; s.CW[m,3:6]*=1-scr
    slot=(M@V3(0,0,.86,1))[:3]; g=(.35+.65*sm(T,15.6,16.5))*(T<POP) if k=='pop' else 0; (s.lampw(slot+V3(0,0,.12),HC[0],3.5*g*(.6+.5*beat(T,.75)),2.6) if g else 0); hp=None
    if k=='pop' and T>=POP: v=T-POP; hp=slot+V3(.15+1.9*v*v,-.25*v-1.6*v*v,.1+2.6*(1-math.exp(-2.6*v))*.62+.9*v*v); s.lampw(hp,HC[0],4,4)
    s.render(lit(((2,8,6),'#d4deff',1.05),((3,5,-6),'#ffe6cc',.95),((-6,5,3),'#ff8a70',.5)),amb('#a0a8d0',.62,'#8a7a80',.42),foc,1.,ext=4,ctr=(5.4,1,-4),bg=lambda c:sky(c,T,stars=80)); s.dof()
    if g: s.shine(slot+V3(0,0,.10),.55,HC[0],.9*g*(.6+.5*beat(T,.75)),260,False)
    if hp is not None:
        tr=[(slot+V3(.15+1.9*w*w,-.25*w-1.6*w*w,.1+2.6*(1-math.exp(-2.6*w))*.62+.9*w*w)) for w in[max(0,v-.03*j) for j in range(12)]]; s.lines([(a,b,.10*(1-j/12),1-j/12) for j,(a,b) in enumerate(zip(tr,tr[1:])) if j>1],HC[0],(.9,1,.85),.55,False); s.orb(hp,.21,0,T,1.,1.,1.2)
        if v<.35: q=np.random.default_rng(3); s.spark([(slot+nrm(q.normal(0,1,3)*V3(1,1,.3)+V3(0,0,1.2))*v*q.uniform(1.5,4),.03,1-v/.35) for _ in range(26)],'#ffe08a',(1,.95,.7))
    if scr:
        for i in range(5):
            a=sm(u,.45+.16*i,.65+.16*i); 
            if a<=0: continue
            pu=1+.10*beat(T) if i==0 else 1; P=[proj(s.cm,(M@np.append(V3(-.205+.106*i+.012,-.325,z),1).astype(F))[:3]+(M[:3,:3]@V3(x,0,0))) for x,z in heart2(0,.445,.046*pu)]; pts=np.array([[int(x*16),int(y*16)] for x,y,_ in P],np.int32); L=np.zeros((H,W),F)
            if i==0: cv2.fillPoly(L,[pts],float(a),cv2.LINE_AA,4); col=HC[0]
            else: cv2.polylines(L,[pts],True,float(a)*(.6+.4*(.5+.5*S_(T*6-i))),4,cv2.LINE_AA,4); col='#5fe0ff'
            s.f+=L[...,None]*(hx(col)*1.1)+glow(L,hx(col),((3,.6),(10,.5)))
    return post(s.f,T,fr,1e9,(),ex=1.14,fi=0,fo_=0)
def cockshot(T,u,fr,k):
    orbs=(); b=None
    if k=='hit':
        e=sm(u,0,4.1); cm=gcam(V3(-.35,-2.9,2.0)*(1-e)+V3(-.12,-1.75,1.84)*e,V3(0,-.05,1.70),36,.006+.05*math.exp(-abs(T-HITC)*7),fr); ct=T-HITC+.6; v=(T-18.4)/(HITC-18.4); lv=0. if T<HITC else 1.
        if v<1: q=path(v,[(0,(1.6,-2.4,2.6)),(1,(0,-.33,1.72))],False); orbs=[(np.array(q,F),.13,1.)]
        b=1. if HITC<=T<HITC+.35 else None
    elif k=='ask': e=sm(u,0,9.1); cm=gcam(V3(.55,-2.85,2.0)*(1-e)+V3(.20,-1.86,1.90)*e,V3(.02,0,1.76),40,.004,fr); ct=4.0+u; lv=1.
    else: cm=gcam((-.75-.05*u,-2.7,1.95),(.02,-.1,1.70),38,.006,fr); ct=12.5+u; lv=1.
    bl=1-sum(max(0,1-abs(T-x)/.08) for x in(21.3,27.2,30.1,33.6)); s=cock(cm,T,fr,FX3,[('Promise',T-ct,1,0)],lv,max(.06,bl),foc=float(np.linalg.norm(np.asarray(cm[0] if isinstance(cm,tuple) else cm[:3])-np.array([0,.12,1.72])))-.12,ap=.9,orbs=orbs,b=b)
    if k=='hit' and HITC<=T<HITC+.5: w=(T-HITC)/.5; c=s.sock[0][0][0]; s.shine(c,.5+w*.9,HC[0],1.3*(1-w),600,False); q=np.random.default_rng(6); s.spark([(c+nrm(q.normal(0,1,3)+V3(0,-1,0))*w*q.uniform(.2,.9),.018,1-w) for _ in range(40)],HC[0],(.95,1,.9))
    return post(s.f,T,fr,1e9,(),ex=1.14,fi=0,fo_=0)
if __name__=='__main__': main(frame,END,'p5')
