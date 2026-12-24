# The flame beam and the gold boost. python3 bm.py still t,t | one t out | seg a b out
import sys,os; sys.path.insert(0,'/tmp/gr'); _=os.dup(2)
from ifilm import *; import ifilm as Q
NY=load('/tmp/gr/rs/be.npz'); FL=load('/tmp/gr/rs/bf.npz'); PR=np.load('/tmp/gr/rs/props.npz'); END=12.0
FIRE,CUT1,KILL1,KILL2,CUT2,CUT3,GO,RAM=1.5,2.6,3.85,4.12,4.6,8.1,8.85,10.35
i3=lambda c:tuple(float(v) for v in c); V3=lambda *a:np.array(a,F); nrm=lambda v:v/(np.linalg.norm(v)+1e-9)
# ---------------------------------------------------------------- things in the world
def prop(k): return PR[k+'P'].reshape(-1,3,3),PR[k+'N'].reshape(-1,3,3),PR[k+'M'],PR[k+'C'].copy()
MATS=[];
def reg(C): i=sum(len(m) for m in MATS); MATS.append(C); return i
S_P,S_N,S_M,S_C=prop('GreyShip'); S_M=S_M+reg(S_C); S_P=S_P-np.array([0,0,1.2],F)
(sp,sn),sm_=cut([S_P,S_N],0,2.2,S_M); ce_=np.ascontiguousarray(sp.mean(1).astype(F)); sid=np.empty(len(ce_),np.int32); lib.cells(len(ce_),pp(ce_),cf(.24),pp(sid)); uu_,sinv=np.unique(sid,return_inverse=True); sc0=np.stack([np.bincount(sinv,ce_[:,k])/np.bincount(sinv) for k in range(3)],1).astype(F); q_=np.random.default_rng(5); sax=q_.normal(0,1,(len(uu_),3)).astype(F); ssp=q_.uniform(3,10,len(uu_))
I_=prop('SkyIsle'); im=I_[2]+reg(I_[3]); TR_=[]
for k in('Pine','OakLight','ElderGold'): p=prop(k); TR_.append((p[0],p[1],p[2]+reg(p[3])))
def isle(seed):
    r=np.random.default_rng(seed); s=r.uniform(.13,.24); P=[I_[0]*np.array([s,s,s*.62],F)]; N=[I_[1]]; M=[im]
    for _ in range(r.integers(6,10)): k=TR_[r.integers(3)]; a=r.uniform(0,6.28); d=r.uniform(.05,.72)*46*s; z=r.uniform(.20,.32); R=RZ(r.uniform(0,360)); P.append(k[0]@R.T*z+np.array([math.cos(a)*d,math.sin(a)*d,0],F)); N.append(k[1]@R.T); M.append(k[2])
    return np.concatenate(P).astype(F),np.concatenate(N).astype(F),np.concatenate(M)
ISL=[isle(k) for k in range(6)]; CW=np.concatenate(MATS); WM=len(CG)+len(CF)
def travel(t): return 13*t+max(0,t-GO)*47+ -0
def isles(t,sh):
    o=[]; tr=travel(t); L=88.; r=np.random.default_rng(3); 
    if sh in 'AC':
        for k in range(5): x=(k*46-tr*.9+300)%230-90; o.append((k,V3(x,62+13*(k%3),-13-9*(k%2)+(6 if sh=='C' else 0))))
    else:
        for k in range(10):
            a=r.uniform(-1,1); s=1 if k%2 else -1; x=(k*30.-tr+3000)%300-14; o.append((k%6,V3(x,s*(17+13*abs(a)),(-15 if k%4<2 else -7)+9*r.random())))
    return o
W_=lambda t:V3(math.sin(t*1.7)*.6,math.sin(t*1.3)*.5,math.sin(t*2.1)*.35)
SHIPS=[('C',KILL1,.15,lambda t:V3(1.9,0,1.3)+W_(t)*.5),('C',KILL2,.15,lambda t:V3(5.1,.3,3.7)+W_(t+2)*.4),
       ('B',5.45,.17,lambda t:V3(21,-5.4,1.6)+W_(t)),('B',6.35,.17,lambda t:V3(24,5.2,4.2)+W_(t+3)),('B',7.65,.30,lambda t:V3(31,-1.0,1.6)+W_(t+5)),('D',RAM,.34,lambda t:V3(1.9+max(0,RAM-t)*48,0,.45+min(3.4,max(0,RAM-t)*4.5)))]
def aim(t):
    if t<CUT1: return V3(40,0,-3)
    if t<CUT2: return SHIPS[1][3](t)
    if t<CUT3: a=[(4.6,2),(5.5,2),(5.95,3),(6.4,3),(6.85,4),(9,4)]; 
    else: return V3(40,0,0)
    for (x,i),(y,j) in zip(a,a[1:]):
        if t<=y: k=sm(t,x,y); return SHIPS[i][3](t)*(1-k)+SHIPS[j][3](t)*k
def world(t):
    p=V3(0,0,.05*math.sin(t*2.2)); 
    if CUT1<=t<CUT2: p=V3(-3.5,0,-2.9+.1*math.sin(t*3))
    d=nrm(aim(t)-p); yaw=math.degrees(math.atan2(d[1],d[0])); pit=-math.degrees(math.asin(d[2])); rol=0
    if CUT2<=t<CUT3: d2=nrm(aim(t+.12)-p); rol=-(math.degrees(math.atan2(d2[1],d2[0]))-yaw)*3; yaw*=.85; p=p+V3(0,-.0,0)
    if t>=CUT3: yaw=5*math.sin((t-CUT3)*1.9)*(1-sm(t,9.9,10.2)+sm(t,10.6,11.2)); rol=-14*math.sin((t-CUT3)*1.9+.9)*(1-sm(t,9.9,10.2)+sm(t,10.6,11.2)); pit=0; p=p+V3(-.5*sm(t,8.3,GO)+2.0*math.exp(-max(0,t-GO)*1.6)*sm(t,GO,GO+.12),.5*math.sin((t-CUT3)*1.9)*(1-sm(t,9.9,10.25)+sm(t,10.7,11.4)),0)
    rc=math.exp(-max(0,t-FIRE)*6)*(t>FIRE); p=p-V3(.28*rc,0,0); return Mx(RZ(yaw)@RY(pit)@RX(rol),p)
def shotcam(t,fr):
    if t<CUT1: k=sm(t,0,2.6); b=sm(t,FIRE,FIRE+.15); return cam(mix((4.7,-4.3,.15),(4.5,-4.9,-.15),k),mix((.35,0,.42),(.95,0,.38),b),50-7*b,.004+.05*b*math.exp(-(t-FIRE)*2)+.012*b,fr),'A'
    if t<CUT2: k=sm(t,CUT1,CUT2); u=max(0,t-KILL1); return cam(mix((-1,-22.5,-1.2),(1.6,-21,.2),k),(.75,0,.6),43,.02+.16*math.exp(-u*5)*(t>KILL1),fr),'C'
    if t<CUT3: k=(t-CUT2)/(CUT3-CUT2); sk=sum(math.exp(-(t-T)*5) for z,T,_,_ in SHIPS[2:5] if t>T); return cam((-7.0+.5*k,-1.9+3.2*sm(k),2.5),(3.0,0,.95),42,.014+.06*sk,fr),'B'
    g=sm(t,GO,GO+.35); u=max(0,t-GO); sk=math.exp(-u*3)*(t>GO)+1.6*math.exp(-max(0,t-RAM)*4)*(t>RAM); return cam((-7.0+1.0*g,.7*math.cos(t*1.1),2.1-.5*g),(2.5,0,.75),42-12*g+3*sm(t,9.6,11.5),.010+.018*g+.07*sk,fr),'D'
def sky(t,sh,ct):
    y=np.linspace(0,1,H,dtype=F)[:,None,None]; top,mid,lo=hx('#1a1238'),hx('#4c2a72'),hx('#d0686c'); u=np.clip(y*1.7,0,1); v=np.clip((y-.45)/.5,0,1); a=top*(1-u)+mid*u; a=np.broadcast_to(a*(1-v)+lo*v,(H,W,3)).copy(); w,h=W//2,H//2; o_=np.empty((h,w,3),F); vx,vy=ct
    qs=np.random.default_rng(77)
    for _ in range(90): x,yy,q=qs.uniform(0,W),qs.uniform(0,H*.6),qs.random(); cv2.circle(a,(int(x*16),int(yy*16)),int((.7+q*q)*16),i3(hx('#ffe9d0')*(.3+.4*q)*(.7+.3*math.sin(t*5+q*40))),-1,cv2.LINE_AA,4)
    if sh in 'BD':
        d=np.hypot(XX/W-vx,YY/W-vy); an=np.arctan2(YY/W-vy,XX/W-vx); ry=((.5+.5*np.sin(an*9+t*.35))**2*.6+(.5+.5*np.sin(an*5-t*.22+1))**3*.6)*np.exp(-d*2.2); a=a+ry[...,None]*hx('#ffb040')*.22+np.exp(-(d/.20)**2)[...,None]*hx('#ffb860')*.45
    ph=(t*.16+max(0,t-GO)*.62) if sh in 'BD' else 0
    LY=[(3.6*2**(-2.4*((ph+k/3)%1)),math.sin(math.pi*((ph+k/3)%1))**.7,k*13.+int(ph+k/3)*5.,(ph+k/3)%1) for k in range(3)] if sh in 'BD' else [(1.9,.75,0.,0),(2.9,.92,13.,0)]; LY.sort(key=lambda q:q[3])
    for i,(sc,op,sd,_) in enumerate(LY):
        if sh in 'BD': ox,oy,lo_=sd+50-vx*sc,sd+50-vy*sc*1.55,.50
        else: ox,oy,lo_=t*(.10+.12*i)*sc+sd+ord(sh),sd*.5+3,.47+.05*i
        fx.clouds(w,h,cf(vx),cf(vy),cf(0),cf(ox),cf(oy),cf(sc),cf(lo_),cf(.3),cf(-1.),0,pp(o_)); q=cv2.resize(o_,(W,H)); m,l=q[...,0:1],q[...,1:2]; dk,lt=(hx('#40245e'),hx('#d0708a')) if i%2==0 else (hx('#5a2c62'),hx('#ffb27a')); c=dk*(1-l)+lt*l*.95; dd=1
        if sh in 'BD': dd=np.clip((np.hypot(XX/W-vx,YY/W-vy)-.10)/.32,0,1)[...,None]
        k=m*op*dd*np.clip(.55+YY/H*.6,0,1)[...,None]; a=a*(1-k)+c*k
    return a
def bands(v,a=0.,core=True):
    st=lambda p,q:np.clip((v-p)/(q-p),0,1)[...,None]; A0,A1,A2,A3=st(.0,.045),st(.20,.27),st(.42,.52),st(.72,.86); c=hx('#ff5208')*.9*(1-A1)+A1*hx('#ff9a12'); c=c*(1-A2)+A2*hx('#ffd04c')*1.12
    if core: c=c*(1-A3)+A3*hx('#fff6d2')*1.45
    return A0,c
def up(v): return cv2.resize(v,(W,H),interpolation=cv2.INTER_CUBIC)
def blast(f,x,y,R,t,age,seed):
    v=np.empty((H//2,W//2),F); fx.burst(W//2,H//2,cf(x/2),cf(y/2),cf(max(R,2)/2),cf(t),cf(age),cf(seed),pp(v)); A,c=bands(up(v)); g=cv2.resize(cv2.GaussianBlur(cv2.resize(A[...,0],(W//4,H//4)),(0,0),16),(W,H))[...,None]; return (f+g*hx('#ff9020')*.5)*(1-A)+c*A
def frame(fr):
    t=fr/FPS; f_=min(fr,len(NY.V)-1); cm,sh=shotcam(t,fr); M=world(t); r=np.random.default_rng(fr//2); X=M@NY.X[f_][0]@Mx(RZ(90),(-.30,0,-.42)); hd=M@NY.X[f_][1]; mouth=(hd@V3(.97,0,.035,1))[:3]
    idx=np.arange(len(NY.tri)); P,N=geo(NY,f_,M,idx); Pf,Nf=geo(FL,f_,X); Ps=[P,Pf]; Ns=[N,Nf]; Ms=[NY.mi,FL.mi+len(CN)]; ks=[0,2]
    def put(p,n,m): Ps.append(p.reshape(-1,9)); Ns.append(n.reshape(-1,9)); Ms.append(m+WM); ks.append(6)
    for k,p in isles(t,sh): a=ISL[k]; put(a[0]+p,a[1],a[2])
    alive=[]; dead=[]
    for i,(z,T,s,at) in enumerate(SHIPS):
        if z!=sh: continue
        p=at(min(t,T)); 
        if t<T:
            R=RX(7*math.sin(t*2+i))@RY((-14 if sh!='C' else 0)+6*math.sin(t*1.6+i*2))@RZ(t*40+i*50); jit=0
            alive.append((i,p,s,T)); hot=sm(t,T-.8,T); p=p+r.normal(0,1,3).astype(F)*.05*hot*(sh!='D'); put(S_P@R.T*s+p,S_N@R.T,S_M)
        elif t<T+1.4:
            u=t-T; dead.append((i,p,s,u)); d=nrm(sc0)if 0 else sc0/(np.linalg.norm(sc0,axis=1,keepdims=True)+1e-6); dr=(1-math.exp(-u*1.8))/1.8; mv=(d*7+sax*1.8)*dr*(1.0 if s<.25 else 1.8)
            mv[:,0]+=(3*u if sh!='D' else -46*u); mv[:,2]-=2.5*u*u; ax=sax/np.linalg.norm(sax,axis=1,keepdims=True); a=(ssp*dr*1.6)[:,None]; K=np.zeros((len(ax),3,3),F); K[:,0,1],K[:,0,2],K[:,1,0],K[:,1,2],K[:,2,0],K[:,2,1]=-ax[:,2],ax[:,1],ax[:,2],-ax[:,0],-ax[:,1],ax[:,0]; R=(np.eye(3,dtype=F)[None]+np.sin(a)[:,None]*K+(1-np.cos(a))[:,None]*(K@K)).astype(F); k=1-sm(u,.8,1.4)
            put((np.einsum('nij,nkj->nki',R[sinv],sp-sc0[sinv][:,None])*k*s+(sc0[sinv]*s+mv[sinv]+p)[:,None]).astype(F),np.einsum('nij,nkj->nki',R[sinv],sn).astype(F),sm_)
    P,N=[np.ascontiguousarray(np.concatenate(q),F) for q in(Ps,Ns)]; Mi=np.concatenate(Ms).astype(np.int32); K=np.concatenate([np.full(len(p),k) for p,k in zip(Ps,ks)]).astype(np.int32); C=np.concatenate([CG,CF,CW]).astype(F); R0=np.zeros((len(P),9),F)
    # ---- the beam
    d=nrm(aim(t)-mouth); on=[(FIRE,4.45),(4.75,7.8)]; bt_=None
    for a,b in on:
        if a<=t<b+.12: bt_=(t-a,b-t)
    beam=bt_ is not None; L=0
    if beam:
        L=min(70,bt_[0]*95+.3); hit=None
        for i,p,s,T in alive:
            w=p-mouth; q=float(w@d); off=np.linalg.norm(w-d*q)
            if off<12.5*s*.55 and q-6*s<L and (hit is None or q<hit[0]): hit=(q-5.0*s,i,p,s,T)
        if hit: L=max(.5,hit[0])
        thin=sm(bt_[1],-.12,.02)*(.35+.65*sm(bt_[0],0,.10))
    flick=.85+.15*math.sin(t*71); fl=flick*(1 if beam else 0)
    Ls=lit(((3,-5,6) if sh!='C' else (-1,-5,6),'#fff2d8',.85),((-4,5,3),'#ffb890',.62),(d if beam else (2,-2,-6),'#ff9a38',.95*fl if beam else .28)); A=np.concatenate([hx('#a89cc0')*.46,hx('#c89a88')*.36]).astype(F)
    w_,h_=W*SS,H*SS; out=np.empty((h_,w_,4),F); dp=np.empty((h_,w_),F); sc_=np.empty((h_,w_),F); ctr=(M@V3(0,0,.4,1))[:3].astype(F); ids=K.copy(); FXv=V3(9,0,0,0,0)
    lib.draw(len(Mi),pp(P),pp(N),pp(Mi),pp(R0),pp(K),pp(FXv),pp(np.ascontiguousarray(C)),pp(cm),w_,h_,pp(Ls),pp(A),cf(-999),2048,cf(3.2),pp(ctr),pp(out),pp(dp),pp(sc_))
    o=cv2.resize(np.minimum(out,3),(W,H),interpolation=cv2.INTER_AREA); al=o[...,3:]; ds=np.ascontiguousarray(np.minimum(dp[::2,::2],dp[1::2,1::2])); c1=cm.copy(); c1[12:]/=SS; vp=proj(cm,cm[:3]+V3(100,0,3)) if sh in 'BD' else (W/2,H*.4,1); bg=sky(t,sh,(vp[0]/W,vp[1]/W)); center=proj(cm,(M@V3(.05,0,.35,1))[:3]); fo=c1[12]
    fg=np.clip((ds-26)/(150 if sh in 'BD' else 90),0,.82)[...,None]; near=(cv2.resize(sc_,(W,H),interpolation=cv2.INTER_AREA)>.9).astype(F)*al[...,0]      # sc_ marks her and Flex only
    o[...,:3]=o[...,:3]*(1-fg)+hx('#a85a80')*.95*fg*al
    f=bg*(1-al)+o[...,:3]
    # ---- her flame, drawn behind her but in front of the world
    boost=sm(t,GO,GO+.15); chg=sm(t,.45,1.4)*(1-sm(t,FIRE,FIRE+.3))+sm(t,8.25,GO)*(1-sm(t,GO,GO+.3)); s=np.ascontiguousarray(cv2.dilate(cv2.resize(near,(W//2,H//2),interpolation=cv2.INTER_AREA),np.ones((5,5),np.uint8)).astype(F)); Lp=min(fo/center[2]*(.92+.5*chg-.42*boost),430)*(.93+.07*math.sin(t*19))/2; v=np.empty_like(s); fx.flame(W//2,H//2,pp(s),cf(t),cf(Lp),cf(-1.0 if sh=='C' else -.25 if sh=='A' else 0),pp(v)); v=up(cv2.GaussianBlur(v,(0,0),.8)); st=lambda a,b:np.clip((v-a)/(b-a),0,1)[...,None]
    A0,A1,A2=st(0,.05),st(.27,.36),st(.60,.76); fc=hx('#ff5a08')*.85*(1-A1)+A1*hx('#ff9d14')*.95; fc=fc*(1-A2)+A2*hx('#ffcf4a')*1.05; w2=cv2.resize(cv2.GaussianBlur(cv2.resize(A0[...,0],(W//4,H//4)),(0,0),13),(W,H))[...,None]; hide=near[...,None]; a_=A0*(.80+.15*A1); f=(f+w2*hx('#ff8a18')*.28*(1-hide))*(1-a_*(1-hide))+fc*a_*(1-hide)
    # ---- gold trail
    if sh in 'BD' :
        Ld=np.zeros((H,W),F); ln=3.2+7*boost
        for q,wd,c in((0,30,.55),(.16,9,.9),(-.16,9,.9)):
            pts=[]
            for k in range(26):
                b=k/25; Mw=world(max(CUT2 if sh=='B' else CUT3,t-b*.45)); x,y,z=proj(cm,(Mw@V3(-.3-b*ln,q*(1+b),.28,1))[:3])
                if z>.6: pts.append((x,y,z))
            for (x0,y0,d0),(x1,y1,d1) in zip(pts,pts[1:]): cv2.line(Ld,(int(x0*16),int(y0*16)),(int(x1*16),int(y1*16)),float(c),max(1,int(wd*4/d1)),cv2.LINE_AA,4)
        Ld*=(1-hide[...,0]); f=f+(glow(Ld*.55,hx('#ffb020'),.0,((4,.9),(14,.7),(40,.4)))+Ld[...,None]*.35*hx('#ffe090'))*(.55+.45*boost)
    # ---- alien shots, and Flex's
    Lp_=np.zeros((H,W),F); Lc=np.zeros((H,W),F)
    if sh=='B':
        for i,(z,T,s_,at) in enumerate(SHIPS[2:5]):
            for k in range(14):
                t0=CUT2+.1+k*.42+i*.14; u=t-t0
                if 0<=u<1.1 and t0<T-.15: a=at(t0); q=np.random.default_rng(i*50+k).normal(0,1,3)*V3(.2,1.6,1.0); b=V3(-6,0,1)+nrm(q)*2.6*V3(0,1,.8); p=a+(b-a)*u/1.1; e=a+(b-a)*(u-.045)/1.1; x,y,zz=proj(cm,p); x1,y1,z1=proj(cm,e); 
                else: continue
                if zz>.8 and z1>.8: cv2.line(Lp_,(int(x*16),int(y*16)),(int(x1*16),int(y1*16)),1.,max(2,int(min(26,fo/zz*.16))),cv2.LINE_AA,4)
        for k in range(20):
            t0=CUT2+.25+k*.17; u=t-t0
            if 0<=u<.55 and t0<7.6:
                a=(world(t0)@V3(.45,-.42,.72,1))[:3]; dd=nrm(aim(t0)-a); 
                if u*62>np.linalg.norm(aim(t0)-a): continue
                x,y,zz=proj(cm,a+dd*u*62); x1,y1,z1=proj(cm,a+dd*max(0,u*62-1.1))
                if zz>.8: cv2.line(Lc,(int(x*16),int(y*16)),(int(x1*16),int(y1*16)),1.,max(2,int(fo/zz*.10)),cv2.LINE_AA,4)
        f=f+Lp_[...,None]*V3(1,.75,.95)+glow(Lp_,hx('#ff3fa4'),0,((4,1.2),(11,.8),(26,.4)))+Lc[...,None]*V3(.8,1,1)+glow(Lc,hx('#28d8ff'),0,((4,1.2),(11,.8)))
    # ---- breathing in: sparks and lightning pulled to her mouth
    mx_,my_,mz=proj(cm,mouth)
    if .5<t<FIRE+.05:
        k=sm(t,.5,1.45); L_=np.zeros((H,W),F); sz=fo/mz; q=np.random.default_rng(8)
        for i in range(60):
            a=q.uniform(0,6.283); ph=(t*q.uniform(1.6,2.6)+q.random())%1; e=(1-ph)**1.5; R=sz*1.7*q.uniform(.6,1.1); p0=(mx_+math.cos(a+ph)*R*e,my_+math.sin(a+ph)*R*e); e2=max(0,(1-ph+.09))**1.5; p1=(mx_+math.cos(a+ph-.09)*R*e2,my_+math.sin(a+ph-.09)*R*e2); cv2.line(L_,(int(p0[0]*16),int(p0[1]*16)),(int(p1[0]*16),int(p1[1]*16)),float(min(1,ph*3)*k),2,cv2.LINE_AA,4)
        f=f+glow(L_,hx('#ffb830'),1.0,((3,.9),(9,.5))); L_=np.zeros((H,W),F)
        for _ in range(int(1+5*k)): a=r.uniform(0,6.28); R=sz*r.uniform(.35,.8)*k; bolt2(L_,(mx_,my_),(mx_+math.cos(a)*R,my_+math.sin(a)*R),r,2.4,.16,7)
        f=f+(L_[...,None]*V3(.8,.92,1)+glow(L_,hx('#4aa8ff'),0,((3,1.1),(9,.7),(22,.3))))*k; f=blast(f,mx_,my_,sz*.30*k*(1+.12*math.sin(t*40)),t*2,0,3.)
    if beam:
        rb=.27 if sh!='C' else .34; r0,r1=.085*thin,rb*thin*(1+.07*math.sin(t*47)); v=np.empty((H,W),F); fx.beam(W,H,pp(c1),pp(mouth.astype(F)),pp(d.astype(F)),cf(L),cf(r0),cf(r1),cf(t),pp(ds),pp(v)); BA,bc=bands(np.where(v>.42,.42+(v-.42)*.66,v)); u1=nrm(np.cross(d,V3(0,0,1))); u2=np.cross(u1,d); Lf=np.zeros((H,W),F); Lb=np.zeros((H,W),F); n=int(min(L,60)/.30)
        for j in range(4):
            q=np.random.default_rng(fr//2*7+j); prev=None
            for k in range(n+1):
                s_=.25+k*.30; 
                if s_>L: break
                a=(s_*1.25 if j%2 else -s_*1.0)+j*1.57+t*11*(1 if j%2 else -1)+q.normal()*.38; rr=(r0+(r1-r0)*(1-math.exp(-s_*1.1)))*(1.30+.20*q.normal())+.03; rad=u1*math.cos(a)*rr+u2*math.sin(a)*rr; p=mouth+d*s_+rad; x,y,z=proj(cm,p); 
                if z<.5: prev=None; continue
                front=float(rad@(cm[:3]-p))>0; xi,yi=int(x),int(y); vis=not(0<=xi<W and 0<=yi<H) or ds[yi,xi]>z-.3
                if prev is not None and vis and abs(x)<4000 and abs(y)<4000:
                    wd=max(1,int(round(min(9,(3.4 if j<2 else 2.2)*7/z)))); T_=Lf if front else Lb; md=((prev[0]+x)/2+q.normal()*abs(x-prev[0])*.22,(prev[1]+y)/2+q.normal()*max(abs(y-prev[1]),fo/z*.05)*.5); cv2.polylines(T_,[np.round(np.array([prev,md,(x,y)])*16).astype(np.int32).reshape(-1,1,2)],False,1. if j<2 else .8,wd,cv2.LINE_AA,4)
                    if q.random()<.12: a2=q.uniform(0,6.28); ln=fo/z*q.uniform(.3,.7); bolt2(T_,(x,y),(x+math.cos(a2)*ln,y+math.sin(a2)*ln),q,max(1,wd*.6),.2,5,.8,.2)
                prev=(x,y)
        bol=lambda L_:L_[...,None]*V3(.85,.95,1.05)+glow(L_,hx('#3f9cff'),0,((3,1.2),(9,.75),(24,.35)))
        g=cv2.resize(cv2.GaussianBlur(cv2.resize(BA[...,0],(W//4,H//4)),(0,0),12),(W,H))[...,None]; f=f+bol(Lb)*.8; f=(f+g*hx('#ff8a20')*.75)*(1-BA)+bc*BA; f=f+bol(Lf); f=blast(f,mx_,my_,fo/mz*(.20+.30*math.exp(-bt_[0]*9))*thin,t*2,0,3.) if mz>.6 and (sh!='B') else f
        if hit and L>=hit[0]-.01 and hit[0]>.5:
            x,y,z=proj(cm,mouth+d*(L+.1)); _,i,p,s_,T=hit; R=fo/z*s_*(4.6+1.6*sm(t,T-.7,T)); f=blast(f,x,y,R,t*2.2,.10,7.+i); L_=np.zeros((H,W),F); px,py,_=proj(cm,p); q=np.random.default_rng(fr//2+9); S_=fo/z*s_*12
            for _ in range(7): a,b=q.uniform(0,6.28,2); bolt2(L_,(px+math.cos(a)*S_*q.uniform(.1,1),py+math.sin(a)*S_*.35),(px+math.cos(b)*S_*1.05,py+math.sin(b)*S_*.42),q,max(1.5,2.6*min(2,12/z)),.14,8,1,.3)
            f=f+bol(L_); L_=np.zeros((H,W),F)
            for k in range(26): a=q.uniform(0,6.28); ph=q.random(); R1=R*(.6+2.0*ph); cv2.line(L_,(int(x+math.cos(a)*R1),int(y+math.sin(a)*R1)),(int(x+math.cos(a)*(R1+R*.28)),int(y+math.sin(a)*(R1+R*.28))),float(1-ph),2,cv2.LINE_AA)
            f=f+glow(L_,hx('#ffb830'),1.,((3,.8),(8,.4)))
    # ---- explosions
    for i,p,s_,u in dead:
        q_p=p+V3(3*u if sh!='D' else 1.5,0,0); x,y,z=proj(cm,q_p)
        if z<.8 or u>1.0: continue
        S_=fo/max(z,2.2)*s_; k=1-math.exp(-u*9); f0_=f; f=blast(f,x,y,min(S_*(5+12*k),560 if sh=='D' else 1300),t*.8,u*(2.6 if sh=='D' else 1.35),20.+i*3); f=f0_*near[...,None]+f*(1-near[...,None]) if sh=='D' else f; dd=np.hypot(XX-x,(YY-y)*(1.0)); rr=S_*(4+62*(1-math.exp(-u*3.2))); ring=np.exp(-((dd-rr)/(3+S_*.45))**2)*math.exp(-u*4.2); f=f+ring[...,None]*hx('#ffdf90')*.9+np.exp(-(dd/(S_*11))**2)[...,None]*hx('#ffe0a0')*1.2*math.exp(-u*11)
        L_=np.zeros((H,W),F); q=np.random.default_rng(i+60)
        for k in range(46): a=q.uniform(0,6.28); vv=q.uniform(10,34)*S_; e=1-math.exp(-u*3); x0,y0=x+math.cos(a)*vv*e,y+math.sin(a)*vv*e+60*u*u; cv2.line(L_,(int(x0),int(y0)),(int(x0-math.cos(a)*vv*.10*(1-e)-1),int(y0-math.sin(a)*vv*.10*(1-e))),float(max(0,1-u*1.1)),3,cv2.LINE_AA)
        f=f+glow(L_,hx('#ffb830'),1.,((3,.9),(8,.5)))
    # ---- small lightning and the stars that circle her
    q=np.random.default_rng(1000+fr//2); L_=np.zeros((H,W),F)
    for i in range(15):
        a=i/15*6.283+t*.5; bx=[-2.1,-1.5,-.9,-.35,.2,.7][i%6]; p=V3(bx+q.normal()*.12,math.cos(a*2.3+i)*(.62+.25*q.random()),.25+math.sin(a*2.3+i)*(.62+.25*q.random()),1)
        if q.random()<.30: continue
        x,y,z=proj(cm,(M@p)[:3])
        if z>.6: ln=fo/z*q.uniform(.20,.42); th=q.uniform(0,6.283); bolt2(L_,(x-math.cos(th)*ln*.5,y-math.sin(th)*ln*.5),(x+math.cos(th)*ln*.5,y+math.sin(th)*ln*.5),q,max(1.2,2.2*6/z),.20,5,q.uniform(.55,1),.2)
    f=f+L_[...,None]*V3(.75,.9,1)+glow(L_,hx('#4aa8ff'),0,((3,1.1),(8,.7),(20,.3))); L_=np.zeros((H,W),F)
    for i in range(9):
        fs=t*60; ang=fs*(.020+i*.003)*.62+i*6.283/9; rr=1.6+math.sin(fs*.045+i*1.2)*.42+i*.055; fl_=.62+.38*math.sin(fs*.10+i*2.7); sz=.095+.040*math.sin(fs*.08+i*1.6); x,y,z=proj(cm,(M@V3(math.cos(ang)*rr*1.05-.25-1.3*boost,math.sin(ang)*rr,.45+math.sin(ang+i*1.9)*.75,1))[:3])
        if z<.8: continue
        r0_=min(56,fo/z*sz*1.9); ro=t*1.5+i*.7; pt=[(x+math.cos(ro+k*math.pi/4)*(r0_ if k%2==0 else r0_*.162),y+math.sin(ro+k*math.pi/4)*(r0_ if k%2==0 else r0_*.162)) for k in range(8)]; xi,yi=int(x),int(y)
        if 0<=xi<W and 0<=yi<H and ds[yi,xi]<z-.1: continue
        lay=np.zeros((H,W),np.uint8); cv2.fillPoly(lay,[np.round(np.array(pt)*16).astype(np.int32)],255,cv2.LINE_AA,4); np.maximum(L_,lay.astype(F)/255*fl_,out=L_)
    f=f*(1-L_[...,None]*.7)+L_[...,None]*V3(1.15,1.10,.92)+glow(L_,hx('#ffd050'),0,((3,.8),(9,.6),(24,.35)))
    # ---- boost: shock rings, streaks of air
    if sh=='D':
        L_=np.zeros((H,W),F); q=np.random.default_rng(fr); m=int(10+170*boost)
        for _ in range(m): a=q.uniform(0,6.28); rr=q.uniform(.16,.95)*H; ln=(.03+.42*boost*q.random())*rr; ca,sa=math.cos(a),math.sin(a); cv2.line(L_,(int(vp[0]+ca*rr),int(vp[1]+sa*rr)),(int(vp[0]+ca*(rr+ln)),int(vp[1]+sa*(rr+ln))),float(q.uniform(.08,.42)*(.35+.65*boost)),1 if q.random()<.7 else 2,cv2.LINE_AA)
        f=f+L_[...,None]*(1-near[...,None]*.85)*hx('#ffe6b8')*1.2
        for t0 in(GO,GO+.13):
            u=t-t0
            if 0<=u<.6: x,y,_=center; dd=np.hypot(XX-x,(YY-y)); rr=70+u*1900; f=f+(np.exp(-((dd-rr)/(10+rr*.06))**2)*math.exp(-u*5))[...,None]*hx('#ffd890')*1.1
        if GO<=t<GO+.2: f=f+(1-(t-GO)/.2)*.35*hx('#ffd070')
    if FIRE<=t<FIRE+.18: k=1-(t-FIRE)/.18; f=f+np.exp(-((np.hypot(XX-mx_,YY-my_))/300)**2)[...,None]*k*1.3*hx('#ffdf90')
    s=cv2.resize(np.minimum(f,2.2)*np.clip((f.max(2,keepdims=True)-.92)/.5,0,1),(W//4,H//4),interpolation=cv2.INTER_AREA); f=f+sum(cv2.resize(cv2.GaussianBlur(s,(0,0),k),(W,H))*w for k,w in((1.6,.20),(5,.16),(15,.13)))
    if t<.3: f=f*sm(t,0,.3)
    if t>END-.55: f=f*(1-sm(t,END-.55,END-.05))
    f=np.clip(f,0,None); f=np.where(f>.8,.8+.2*np.tanh((f-.8)/.45),f); return (np.clip(f,0,1)**(1/2.2)*255+np.random.default_rng(fr).random((H,W,1))).clip(0,255).astype(np.uint8)
if __name__=='__main__':
    if sys.argv[1]=='still': I=[cv2.resize(frame(round(float(k)*FPS)),(432,540),interpolation=cv2.INTER_AREA) for k in sys.argv[2].split(',')]; n=6; I+=[I[0]*0]*(-len(I)%n); cv2.imwrite('/tmp/gr/st/m.jpg',np.vstack([np.hstack(I[k:k+n]) for k in range(0,len(I),n)])[...,::-1])
    elif sys.argv[1]=='one': cv2.imwrite(sys.argv[3],frame(round(float(sys.argv[2])*FPS))[...,::-1])
    else:
        a,b,o=int(sys.argv[2]),int(sys.argv[3]),sys.argv[4]; cv2.setNumThreads(1); p=subprocess.Popen(f'ffmpeg -y -v error -f rawvideo -pix_fmt rgb24 -s {W}x{H} -r {FPS} -i - -c:v libx264 -preset medium -crf 18 -pix_fmt yuv420p -threads 1 tmp_{o}'.split(),stdin=subprocess.PIPE); [p.stdin.write(frame(i).tobytes()) for i in range(a,b)]; p.stdin.close(); assert p.wait()==0; os.rename('tmp_'+o,o)
