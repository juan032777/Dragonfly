# Infinite Dragonfly transformation. python3 ifilm.py still t,t,... | python3 ifilm.py seg a b out.mp4
import numpy as np,cv2,json,ctypes,math,sys,subprocess,os; sys.path.insert(0,'/home/claude/dragonfly/unity/Tools/art')
W,H,FPS,SS=864,1080,24,2; F=np.float32; lib=ctypes.CDLL('/tmp/gr/rs/r2.so'); J=json.load(open('/tmp/gr/rs/inf.json')); pp=lambda a:a.ctypes.data_as(ctypes.c_void_p)
CATCH,SHELL,SOLID,EYE,BURST,DASH,BACK,END=2.0,5.2,6.4,9.62,10.0,13.5,14.0,16.4
sm=lambda t,a=0.,b=1.:(lambda u:u*u*(3-2*u))(max(0.,min(1.,(t-a)/(b-a)))); hx=lambda h:np.array([((int(h[i:i+2],16)/255+.055)/1.055)**2.4 for i in(1,3,5)],F)
class Z: pass
def load(p): z=np.load(p); o=Z(); [setattr(o,k,z[k]) for k in z.files]; o.tri=o.tv.reshape(-1,3); return o
NY=load('/tmp/gr/rs/inf.npz'); FL=load('/tmp/gr/rs/inff.npz')
def table(names,col,glow,shine):
    o=[]
    for n in names: c=hx(col[n]) if n in col else hx('#fff0c0'); g=glow.get(n); e=hx(g[0])*g[1] if g else np.zeros(3,F); o.append([*c,*e,shine.get(n,.35),0])
    return np.array(o,F)
NG={'glow':('#ff6a10',1.0),'eyeo':('#0a3cc0',.22),'iris':('#1488ff',.6),'irisl':('#5fd0ff',.7),'white':('#ffffff',.9),'beetle':('#2fd060',.4),**{'wing%d'%i:(c,.30) for i,c in enumerate(('#ff9626','#ff6a40','#d050c0','#8a4dff','#4a6cff','#22b8ff'))}}
SH={'gold':.9,'violet':.5,'dviolet':.5,'lilac':.5,'eyeo':.8,'pupil':.6,'iris':.3,'spark':0,'white':0,'green':.5,'suit':.3,'gun':.4,'visor':.8,'vein':.5}
CN=table(NY.names,J['NC'],NG,SH); GO=J['GOLD']; CG=table(NY.names,{**J['NC'],**{k:v[0] for k,v in GO.items()}},{**NG,**{k:(v[1],v[2]*(.62 if k=='spark' else .8 if k in('iris','irisl','eyeo') else .30)) for k,v in GO.items() if v[1]}},SH); CF=table(FL.names,J['FC'],{'glow':('#ff6a10',1.0),'water':('#22bfff',1.1),'eye':('#ffc62e',1.2),'mark':('#bfffd8',.3),'wing':('#4dff96',.25)},SH)
SPK=[i for i,n in enumerate(NY.names) if n=='spark']; EYES=[list(NY.names).index(k) for k in('eyeo','iris','irisl','pupil','white')]
crown=np.isin(NY.mi,SPK); body=np.where(~crown)[0]; REST=NY.rest[NY.tri].reshape(-1,9)
# the pieces of the shell: which piece each triangle belongs to
f0=int(BURST*FPS); bt=body[~np.isin(NY.mi[body],EYES)]; ce=NY.rest[NY.tri[bt]].mean(1).astype(F); ids=np.empty(len(ce),np.int32); lib.cells(len(ce),pp(np.ascontiguousarray(ce)),ctypes.c_float(3.0),pp(ids)); uq,inv=np.unique(ids,return_inverse=True); print('pieces',len(uq),file=sys.stderr)
rg=np.random.default_rng(4)
def R_(ax,a):
    ax=np.asarray(ax,F); ax=ax/np.linalg.norm(ax); K=np.array([[0,-ax[2],ax[1]],[ax[2],0,-ax[0]],[-ax[1],ax[0],0]],F); return np.eye(3,dtype=F)+math.sin(a)*K+(1-math.cos(a))*K@K
def Mx(R,p): m=np.eye(4,dtype=F); m[:3,:3]=R; m[:3,3]=p; return m
RY=lambda d:R_((0,1,0),math.radians(d)); RX=lambda d:R_((1,0,0),math.radians(d)); RZ=lambda d:R_((0,0,1),math.radians(d))
def world(t):
    """Where she is and how she's turned. + pitch = nose down."""
    pit=-4*sm(t,1.2,2); pit+=36*sm(t,6.3,7.6)-0; rol=16*sm(t,6.3,7.8); z=.05*math.sin(t*2.2)*(1-sm(t,6,6.4)); x=0; yaw=0
    if t>7.6: pit+=2*math.sin((t-7.6)*1.3)*(t<BURST); rol+=3*math.sin((t-7.6)*1.1)*(t<BURST)
    if t>=BURST: k=sm(t,BURST,BURST+.18); pit=pit*(1-k)-9*k*(1-sm(t,11.8,12.6)); rol*=1-k; z+=.18*math.sin((t-BURST)*1.7)*sm(t,BURST,11); yaw=0
    if t>12.9: x=-.7*sm(t,12.9,13.45)+17*max(0,t-DASH)**1.7*2.2; z+=-.25*sm(t,12.9,13.4)+.5*max(0,t-DASH)*2; rol+=-26*sm(t,DASH,DASH+.35)
    if t>=BACK: u=t-BACK; x=-3.2*(1-sm(u,0,.55)); z=.22*math.sin(u*2.6); rol=17*math.sin(u*2.1); pit=2; yaw=7*math.cos(u*2.1)
    return Mx(RZ(yaw)@RY(pit)@RX(rol),(x,0,z))
def cam(a,b,l,sh=0,seed=0):
    r=np.random.default_rng(seed); j=r.normal(0,1,3)*sh; e=np.array(a,F)+j*.5; f=np.array(b,F)+j-e; f/=np.linalg.norm(f); r_=np.cross(f,[0,0,1]); r_/=np.linalg.norm(r_); u=np.cross(r_,f); return np.array([*e,*r_,*u,*f,l/36*H*SS,W*SS/2,H*SS/2],F)
mix=lambda a,b,k:np.array(a,float)*(1-k)+np.array(b,float)*k
def shotcam(t,fr):
    if t<2.3: k=sm(t,0,2.3); return cam(mix((2.6,-8.4,.7),(3.4,-7.4,.4),k),mix((.15,0,.42),(.15,0,.42),k),46,.012*(t>2.0),fr),'A'
    if t<SHELL: k=sm(t,2.3,SHELL); return cam(mix((6.6,-3.9,-.5),(5.0,-2.6,-.15),k),mix((-.2,0,.55),(.1,0,.55),k),50,.004+.022*(t-2.3)/2.9,fr),'B'
    if t<6.35: k=sm(t,SHELL,6.35); return cam(mix((.8,-7.8,1.5),(3.2,-7.0,1.3),k),(-.45,0,.42),44,.010,fr),'C'
    if t<7.75: k=(t-6.35)/1.4; d=k*k*4.6; return cam((3.4+k*.4,-5.4,3.3),(-.25-.1*k,0,.55-d*.12),44,.01,fr),'D'
    if t<BURST: k=(t-7.75)/(BURST-7.75); q=sm(t,EYE-.05,EYE+.05); Mw=world(t); lp=lambda a:(Mw@np.array([*a,1],F))[:3]; return cam(lp(mix((3.7,-1.9,.55),(2.75,-1.25,.38),sm(k))),lp((.42,0,.20)),56,.004+.010*k+.02*q,fr),'E'
    if t<11.75: k=sm(t,BURST,11.75); kick=.20*math.exp(-(t-BURST)*4.5); return cam(mix((6.0,-5.2,-1.5),(5.6,-4.2,-1.25),k),(-.35,0,.62),46-5*math.exp(-(t-BURST)*6),kick+.006,fr),'F'
    if t>=BACK: u=t-BACK; return cam((-6.6-.8*math.exp(-u*3),-1.1+.5*u,2.3),(1.2,0,.35),46,.03*math.exp(-u*2)+.012,fr),'H'
    k=sm(t,11.75,13.5); a=math.radians(-42+30*k); r=6.9-.5*k; return cam((r*math.cos(a),r*math.sin(a),-.65+.25*k),(-.05,0,.58),50,.006+.05*sm(t,DASH,DASH+.2),fr),'G'
def lit(*L):
    o=[]
    for d,c,k in L: v=np.array(d,F); v/=np.linalg.norm(v); o+=[*v,*(hx(c)*k)]
    return np.array(o,F)
def cloud(seed,scale):
    r=np.random.default_rng(seed); n=np.zeros((H,W*2),F)
    for o,a in((1,1),(2,.5),(4,.25),(8,.13)): q=r.random((max(3,int(5*o)),max(4,int(7*o*scale)))).astype(F); q[:,-1]=q[:,0]; n+=cv2.resize(q,(W*2,H),interpolation=cv2.INTER_CUBIC)*a
    return np.clip((n/1.88-.45)*2.9,0,1)
CL=[cloud(1,1.),cloud(7,1.4)]; CV=[np.concatenate([c,c[::-1]]) for c in CL]; YY,XX=np.mgrid[:H,:W].astype(F); NS=cloud(23,2.2)[:,:W]
def sky(t,sh):
    y=np.linspace(0,1,H,dtype=F)[:,None,None]; g=sm(t,BURST,BURST+.5); top,mid,lo=[hx(a)*(1-g)+hx(b)*g for a,b in(('#0a0f2c','#1a1238'),('#232a62','#48286e'),('#5c62a8','#c8606c'))]; u=np.clip(y*1.7,0,1); v=np.clip((y-.5)/.5,0,1); a=(top*(1-u)+mid*u); a=np.broadcast_to(a*(1-v)+lo*v,(H,W,3)).copy()
    for i,(sp,op) in enumerate(((90,.55),(210,.6))):
        if sh=='H': sp*=3
        if sh in 'DE' : v=int((t-6.35)*sp*(5.5 if sh=='D' else 7.5)); m=np.roll(CV[i],-v,0)[:H,:W]
        else: v=int(t*sp*(1.4 if sh=='A' else .55)); m=np.roll(CL[i],-v if sh!='A' else -v,1)[:,:W]
        w=(m*op*(np.clip((YY/H-.18)*1.7,.12,1) if sh not in 'DE' else .8))[...,None]; c=(hx('#5a64a8') if i==0 else hx('#8f92cc'))*(1-g)+(hx('#8a4a86') if i==0 else hx('#e8a088'))*g; a=a*(1-w)+w*c*(.75 if i==0 else .72)
    fl=max(0,1-abs(t-4.35)/.14)*.25+max(0,1-abs(t-8.4)/.14)*.16; return a+fl*hx('#c8d4ff')*(1-YY[...,None]/H*.6)
def geo(o,fr,M,idx=None):
    V=o.V[fr]@M[:3,:3].T+M[:3,3]; tr=o.tri if idx is None else o.tri[idx]; L=o.tl.reshape(-1,3) if idx is None else o.tl.reshape(-1,3)[idx]; return V[tr].reshape(-1,9),(o.N[fr].astype(F)[L]@M[:3,:3].T).reshape(-1,9)
SV=rg.normal(0,1,(len(uq),3)).astype(F); SP=rg.uniform(2,9,len(uq)); 
def shards(t):
    u=t-BURST; M=world(BURST-.001); P,N=geo(NY,f0-1,M,bt); P=P.reshape(-1,3,3).copy(); N=N.reshape(-1,3,3).copy(); c0=np.zeros((len(uq),3),F); ct=np.bincount(inv); tc=P.mean(1)
    for k in range(3): c0[:,k]=np.bincount(inv,tc[:,k])/ct
    o=np.array([.1,0,.2],F); d=c0-o; d/=np.linalg.norm(d,axis=1,keepdims=True)+1e-6; v=d*(4.2+2.2*np.abs(SV[:,:1]))+SV*.9; dr=(1-np.exp(-u*1.5))/1.5; mv=v*dr; mv[:,2]-=2.6*u*u; a=SP*dr*1.3; keep=np.ones(len(P),bool); sc=1-sm(u,.75,1.35)
    ax=SV/np.linalg.norm(SV,axis=1,keepdims=True); K=np.zeros((len(uq),3,3),F); K[:,0,1],K[:,0,2],K[:,1,0],K[:,1,2],K[:,2,0],K[:,2,1]=-ax[:,2],ax[:,1],ax[:,2],-ax[:,0],-ax[:,1],ax[:,0]; R=np.eye(3,dtype=F)[None]+np.sin(a)[:,None,None]*K+(1-np.cos(a))[:,None,None]*(K@K); R=R.astype(F)
    P=np.einsum('nij,nkj->nki',R[inv],P-c0[inv][:,None])*sc+c0[inv][:,None]+mv[inv][:,None]; N=np.einsum('nij,nkj->nki',R[inv],N); return P.reshape(-1,9).astype(F),N.reshape(-1,9).astype(F)
def proj(cm,p):
    d=np.asarray(p,F)-cm[:3]; z=d@cm[9:12]; fo=cm[12]/SS; return W/2+fo*(d@cm[3:6])/z,H/2-fo*(d@cm[6:9])/z,z
def bolt2(L,a,b,r,w,amp=.16,n=9,col=1.,fork=.3):
    a,b=np.array(a,float),np.array(b,float); d=b-a; ln=np.hypot(*d)+1e-6; p=np.array([-d[1],d[0]])/ln; k=np.linspace(0,1,n+1); of=np.concatenate([[0],r.normal(0,1,n-1)*ln*amp,[0]])*np.sin(np.pi*np.clip(k,.08,.92)); pts=a+d*k[:,None]+p*of[:,None]; q=np.round(pts*16).astype(np.int32); cv2.polylines(L,[q.reshape(-1,1,2)],False,float(col),max(1,int(round(w))),cv2.LINE_AA,4)
    for i in range(1,n):
        if r.random()<fork: e=pts[i]+(R2(r.uniform(-1,1))@d)*r.uniform(.12,.3); m=(pts[i]+e)/2+p*r.normal()*ln*.05; cv2.polylines(L,[np.round(np.array([pts[i],m,e])*16).astype(np.int32).reshape(-1,1,2)],False,float(col*.6),max(1,int(round(w*.55))),cv2.LINE_AA,4)
R2=lambda a:np.array([[math.cos(a),-math.sin(a)],[math.sin(a),math.cos(a)]])
def glow(L,c,core=1.0,spread=((3,.9),(9,.55),(26,.35))):
    s=cv2.resize(L,(W//2,H//2),interpolation=cv2.INTER_AREA); g=sum(cv2.resize(cv2.GaussianBlur(s,(0,0),k/2),(W,H))*w for k,w in spread); return L[...,None]*core+g[...,None]*c
VERT=rg.choice(np.unique(NY.tri[body]),400,replace=False)
def frame(fr):
    t=fr/FPS; fr_=min(fr,len(NY.V)-1); cm,sh=shotcam(t,fr); M=world(t); gold=t>=BURST+.03; g=sm(t,BURST,BURST+.4); r=np.random.default_rng(fr//2)      # lightning holds for two frames
    idx=np.arange(len(NY.tri)) if gold else body; P,N=geo(NY,fr_,M,idx); X=M@NY.X[fr_]@Mx(RZ(90),(-.30,0,-.42)); Pf,Nf=geo(FL,fr_,X); kd=np.where(np.isin(NY.mi[idx],EYES) & (t>EYE-.02),0,1) if not gold else np.zeros(len(idx),int); Ps=[P,Pf]; Ns=[N,Nf]; Ms=[NY.mi[idx],FL.mi+len(CN)]; Ks=[kd,np.full(len(Pf),2)]; Rs=[REST[idx],np.zeros((len(Pf),9),F)]
    u=t-BURST
    if 0<=u<1.35: a,b=shards(t); Ps.append(a); Ns.append(b); Ms.append(NY.mi[bt]); Ks.append(np.full(len(a),3)); Rs.append(REST[bt])
    P,N,Mi,K,R=[np.ascontiguousarray(np.concatenate(q),ty) for q,ty in((Ps,F),(Ns,F),(Ms,np.int32),(Ks,np.int32),(Rs,F))]; C=np.ascontiguousarray(np.concatenate([CG if gold else CN,CF]),F)
    if t>EYE-.02 and not gold: C=C.copy(); C[EYES[1],3:6]*=2.2; C[EYES[2],3:6]*=2.0
    wx=-3.6+5.2*sm(t,SHELL+.02,SOLID)**.85 if t<SOLID+.1 else 9; wx=-9 if t<SHELL else wx; cr=0
    if t>7.9: cr=.28*sm(t,7.95,8.1)+.42*sm(t,8.55,8.7)+.60*sm(t,9.05,9.2)+1.6*sm(t,9.35,9.95)
    pu=1+.35*math.sin(t*17); FXv=np.array([wx,cr,.0016+.0034*sm(t,8.5,9.95),(.85+.5*sm(t,9.2,10))*pu*.75,1.2],F)
    if gold: Ls=lit(((5,-5,5),'#fff2d8',.72),((-4,5,3),'#ffc890',.62),((2,-2,-6),'#ffc060',.28)); A=(hx('#a89cc0')*.46,hx('#c89a88')*.34)
    else: Ls=lit(((3,-5,6),'#d8e2ff',1.15),((-4,5,2),'#a070ff',.65),((5,2,-3),'#4a7aff',.45)); A=(hx('#6878c8')*.55,hx('#4a4a90')*.50)
    if t>CATCH and t<SHELL: Ls[3:6]*=1+.35*r.random()
    w_,h_=W*SS,H*SS; out=np.empty((h_,w_,4),F); dp=np.empty((h_,w_),F); sc_=np.empty((h_,w_),F); AA=np.concatenate(A).astype(F); ctr=(M@np.array([0,0,.4,1],F))[:3].astype(F)
    lib.draw(len(Mi),pp(P),pp(N),pp(Mi),pp(R),pp(K),pp(FXv),pp(C),pp(cm),w_,h_,pp(Ls),pp(AA),ctypes.c_float(-999),2048,ctypes.c_float(3.2),pp(ctr),pp(out),pp(dp),pp(sc_)); o=cv2.resize(np.minimum(out,3),(W,H),interpolation=cv2.INTER_AREA); al=o[...,3:]; bg=sky(t,sh); center=proj(cm,(M@np.array([.05,0,.35,1],F))[:3])
    # ---- behind her
    if gold:
        q=al[...,0]*(cv2.resize(sc_,(W,H),interpolation=cv2.INTER_AREA)>.9); s=cv2.resize(q,(W//4,H//4),interpolation=cv2.INTER_AREA); yo=np.roll(NS,-int(t*520),0); yo=cv2.resize(yo,(W//4,H//4)); fl=np.zeros_like(s); yy,xx=np.mgrid[:H//4,:W//4].astype(F)
        for k in range(7): d=4+k*6.5; fl=np.maximum(fl,cv2.remap(s,xx+(yo-.5)*k*2.6,yy+d*(.35+yo*1.1),cv2.INTER_LINEAR)*(1-k/8.5))
        au=cv2.resize(cv2.GaussianBlur(fl,(0,0),2.2),(W,H)); w2=cv2.resize(cv2.GaussianBlur(s,(0,0),16),(W,H)); pw=g*(1+.10*math.sin(t*21)); bg=bg+au[...,None]*hx('#ffa81a')*.62*pw+w2[...,None]*hx('#ff9018')*.55*pw
    if t<CATCH+.12 and t>.2:      # the thunderbird's golden bolt, waiting
        ob=np.array([1.55+4.2*(1-sm(t,.2,1.95)),-.05,.05+.55*(1-sm(t,.2,1.9))]); px,py,z=proj(cm,ob); s=.40*cm[12]/SS/z; d=np.hypot(XX-px,YY-py); k=1-sm(t,CATCH,CATCH+.12); bl=np.exp(-(d/(s*.42))**2)*2.2+np.exp(-(d/(s*1.3))**2)*.55+np.exp(-(d/(s*3.2))**2)*.22; OB=(px,py,s,bl*k)
    if sh=='H':
        L=np.zeros((H,W),F)
        for q,wd,c in((0,30,.55),(.16,9,.9),(-.16,9,.9)):
            pts=[]
            for k in range(26):
                b=k/25*.9; Mw=world(max(BACK+.0,t-b*.55)); pt=(Mw@np.array([-.3-b*8.0,q*(1+b),.28,1],F))[:3]; x,y,d=proj(cm,pt)
                if d>.6: pts.append((x,y,d))
            for (x0,y0,d0),(x1,y1,d1) in zip(pts,pts[1:]): cv2.line(L,(int(x0*16),int(y0*16)),(int(x1*16),int(y1*16)),float(c),max(1,int(wd*4/d1)),cv2.LINE_AA,4)
        bg=bg+glow(L*.55,hx('#ffb020'),.0,((4,.9),(14,.7),(40,.4)))+L[...,None]*.35*hx('#ffe090')
    f=bg*(1-al)+o[...,:3]
    if t<CATCH+.12 and t>.2:
        f=f+OB[3][...,None]*hx('#ffc840'); L=np.zeros((H,W),F)
        for _ in range(5): a=r.uniform(0,6.28); q=OB[2]*r.uniform(1.1,2.3); bolt2(L,OB[:2],(OB[0]+math.cos(a)*q,OB[1]+math.sin(a)*q),r,2,.13,6)
        f=f+glow(L,hx('#ffd050'))*(1-sm(t,CATCH,CATCH+.12))
    # ---- lightning on her
    n=0; col=hx('#6fb4ff'); amp=1
    if CATCH<t<SHELL+.9: n=3+int(6*sm(t,2.1,4.8)); amp=1-sm(t,SHELL+.2,SHELL+.9)
    if gold: n=1; col=hx('#5fb8ff'); amp=g*.6
    if n and amp>0:
        V=NY.V[fr_][VERT]@M[:3,:3].T+M[:3,3]; px,py,z=proj(cm,V); L=np.zeros((H,W),F); w=max(1.6,3.0*6.5/center[2])
        for _ in range(n):
            i=r.integers(400); d=np.linalg.norm(V-V[i],axis=1); c=np.where((d>.45)&(d<1.5))[0]
            if len(c): j=r.choice(c); bolt2(L,(px[i],py[i]),(px[j],py[j]),r,w*r.uniform(.6,1.1),.15,8,1,.25)
        f=f+glow(L,col)*amp
        if not gold and t<SHELL: f=f+al*hx('#4a80ff')*.16*sm(t,2.1,4.8)*(.5+.5*r.random())
    # ---- small soft lightning close round her body, and sharp four-pointed stars that circle her (both from the HTML game)
    if gold:
        q=np.random.default_rng(1000+fr//2); L=np.zeros((H,W),F); fo=cm[12]/SS
        for i in range(17):
            a=i/17*6.283+t*.5; bx=[-2.1,-1.5,-.9,-.35,.2,.7,1.0][i%7]; p=np.array([bx+q.normal()*.12,math.cos(a*2.3+i)*(.62+.25*q.random()),.25+math.sin(a*2.3+i)*(.62+.25*q.random()),1],F)
            if q.random()<.28: continue
            x,y,z=proj(cm,(M@p)[:3]); 
            if z<.6: continue
            ln=fo/z*q.uniform(.20,.42); th=q.uniform(0,6.283); bolt2(L,(x-math.cos(th)*ln*.5,y-math.sin(th)*ln*.5),(x+math.cos(th)*ln*.5,y+math.sin(th)*ln*.5),q,max(1.5,2.2*6/z),.20,5,q.uniform(.55,1),.2)
        f=f+(L[...,None]*np.array([.75,.9,1.0],F)+glow(L,hx('#4aa8ff'),0,((3,1.1),(8,.7),(20,.3))))*g
        L=np.zeros((H,W),F); back=np.zeros((H,W),F); u_=t-BURST; con=1-sm(u_,.10,1.5); far=sm(u_,0,.28)*con
        for i in range(15):
            extra=i>=9
            if extra and con<=.02 and t<BACK: continue
            fs=t*60; ang=fs*(.020+(i%9)*.003)*.62+i*6.283/9+math.sin(fs*.015+i)*.4; rr=1.60+math.sin(fs*.045+i*1.2)*.42+(i%9)*.055+far*3.2; fl=.62+.38*math.sin(fs*.10+i*2.7); sz=(.095+.040*math.sin(fs*.08+i*1.6))*(1+far*.7)
            p=np.array([math.cos(ang)*rr*1.05-.25,math.sin(ang)*rr,.45+math.sin(ang*1.0+i*1.9)*(.75+far*1.4),1],F)
            if t>=BACK and extra: c=((t-BACK)*1.6+i*.37)%1; p=np.array([-.8-c*5.5,math.sin(i*2.1)*(.5+c*.9),.35+math.cos(i*2.9)*(.4+c*.7),1],F); fl*=(1-c)*min(1,c*6); sz*=1.15
            x,y,z=proj(cm,(M@p)[:3]) if not(t>=BACK and extra) else proj(cm,(world(max(BACK,t-c*.35))@p)[:3])
            if z<.8 or fl<=.03: continue
            r0=min(64,fo/z*sz*1.9); ro=t*1.5+i*.7; pt=[]
            for k in range(8): a=ro+k*math.pi/4; w=r0 if k%2==0 else r0*.115*1.41; pt.append((x+math.cos(a)*w,y+math.sin(a)*w))
            xi,yi=int(x),int(y); hid=0<=xi<W and 0<=yi<H and dp[yi*SS,xi*SS]<z-.1; tgt=back if hid else L; lay=np.zeros((H,W),np.uint8); cv2.fillPoly(lay,[np.round(np.array(pt)*16).astype(np.int32)],255,cv2.LINE_AA,4); np.maximum(tgt,lay.astype(F)/255*fl*(1.0),out=tgt)
        L=L+back*(1-al[...,0]); f=f*(1-L[...,None]*.7)+L[...,None]*np.array([1.15,1.10,.92],F)*g+glow(L,hx('#ffd050'),0,((3,.8),(9,.6),(24,.35)))*g
    # ---- sparks rising round the gold one
    if gold and t<DASH+.2:
        L=np.zeros((H,W),F); q=np.random.default_rng(9)
        for i in range(70):
            a,b,c,s=q.uniform(-2.2,1.6),q.uniform(-1.8,1.8),q.random(),q.uniform(.7,1.6); z=(c+t*s*.55)%1; p=(M@np.array([a,b,-1.4+4.2*z,1],F))[:3]; x,y,d=proj(cm,p)
            if d>.5: cv2.line(L,(int(x*16),int(y*16)),(int(x*16),int((y+9*s)*16)),float(math.sin(z*math.pi)*(.5+.5*math.sin(t*9+i))),2,cv2.LINE_AA,4)
        f=f+glow(L,hx('#ffc850'),1,((3,.8),(9,.35)))*g
    # ---- falling: streaks of air
    if sh in 'DE' or t>DASH:
        L=np.zeros((H,W),F); q=np.random.default_rng(fr)
        for _ in range(16 if sh in 'DE' else 40):
            if t>DASH: a=q.uniform(0,6.28); rr=q.uniform(.25,.9)*H; p=(W/2+math.cos(a)*rr,H*.45+math.sin(a)*rr); e=(W/2+math.cos(a)*rr*1.35,H*.45+math.sin(a)*rr*1.35)
            else: x,y=q.uniform(0,W),q.uniform(-60,H); p=(x,y); e=(x+4,y+q.uniform(60,200))
            cv2.line(L,(int(p[0]),int(p[1])),(int(e[0]),int(e[1])),float(q.uniform(.08,.3)),1,cv2.LINE_AA)
        f=f+L[...,None]*(1-al*.7)*(hx('#ffe0a0')*1.2 if gold else 1)
    # ---- the strike
    if 0<=u<.42:
        k=math.exp(-u*6.5); L=np.zeros((H,W),F); q=np.random.default_rng(int(u*FPS)//2+50); x,y,_=center; bolt2(L,(x+90,-40),(x,y),q,13*k+2,.075,15,1.6,.7); bolt2(L,(x-150,-40),(x-20,y),q,5*k+1,.09,13,.9,.4); f=f+glow(L,hx('#ffe9b0'),1.4,((5,1.2),(18,1.0),(60,.8)))*k; d=np.hypot(XX-x,(YY-y)); rr=u*2300; ring=np.exp(-((d-rr)/(26+rr*.05))**2)*k*1.0; f=f+(ring+np.exp(-(d/230)**2)*k*1.3)[...,None]*hx('#ffd070')
        fl=max(0,1-u/.24); f=f*(1-fl*.80)+np.array([1.05,1.0,.86],F)*fl*.80      # one flash only
    if CATCH<=t<CATCH+.35: k=1-(t-CATCH)/.35; f=f+k*.5*hx('#ffe2a0')
    if DASH+.16<t<BACK+.5: k=sm(t,DASH+.16,DASH+.36) if t<BACK else 1-sm(t,BACK,BACK+.42); f=f*(1-k)+k*np.array([1.0,.80,.30],F)
    mxv=f.max(2,keepdims=True); br=np.minimum(f,2.2)*np.clip((mxv-(.92 if gold else .72))/.5,0,1); s=cv2.resize(br,(W//4,H//4),interpolation=cv2.INTER_AREA); f=f+sum(cv2.resize(cv2.GaussianBlur(s,(0,0),k),(W,H))*w for k,w in((1.6,.22),(5,.18),(15,.15)))
    if sh=='H':      # her golden streak
        pass
    if t<.35: f=f*sm(t,0,.35)
    if t>END-.5: f=f*(1-sm(t,END-.5,END-.05))
    f=np.clip(f,0,None); f=np.where(f>.8,.8+.2*np.tanh((f-.8)/.45),f); return (np.clip(f,0,1)**(1/2.2)*255+np.random.default_rng(fr).random((H,W,1))).clip(0,255).astype(np.uint8)
if __name__=='__main__':
    if sys.argv[1]=='still':
        I=[cv2.resize(frame(round(float(k)*FPS)),(432,540),interpolation=cv2.INTER_AREA) for k in sys.argv[2].split(',')]; n=6; I+=[I[0]*0]*(-len(I)%n); cv2.imwrite('/tmp/gr/st/m.jpg',np.vstack([np.hstack(I[k:k+n]) for k in range(0,len(I),n)])[...,::-1])
    elif sys.argv[1]=='one': cv2.imwrite(sys.argv[3],frame(round(float(sys.argv[2])*FPS))[...,::-1])
    else:
        a,b,o=int(sys.argv[2]),int(sys.argv[3]),sys.argv[4]; cv2.setNumThreads(1); p=subprocess.Popen(f'ffmpeg -y -v error -f rawvideo -pix_fmt rgb24 -s {W}x{H} -r {FPS} -i - -c:v libx264 -preset medium -crf 18 -pix_fmt yuv420p -threads 1 tmp_{o}'.split(),stdin=subprocess.PIPE); [p.stdin.write(frame(i).tobytes()) for i in range(a,b)]; p.stdin.close(); assert p.wait()==0; os.rename('tmp_'+o,o)
