# The movie maker for the story scenes: actors, sets, lamps, camera, fire, lightning, notes, depth of field, subtitles.
import numpy as np,cv2,json,ctypes,math,sys,subprocess,os; sys.path.insert(0,'/tmp/gr'); from PIL import Image,ImageDraw,ImageFont
W,H,FPS,SS=864,1080,24,2; F=np.float32; lib=ctypes.CDLL('/tmp/gr/rs/r4.so'); fx=ctypes.CDLL('/tmp/gr/rs/fx.so'); cf=ctypes.c_float; pp=lambda a:a.ctypes.data_as(ctypes.c_void_p); G='/tmp/gr/g/'
sm=lambda t,a=0.,b=1.:(lambda u:u*u*(3-2*u))(max(0.,min(1.,(t-a)/(b-a)))); hx=lambda h:np.array([((int(h[i:i+2],16)/255+.055)/1.055)**2.4 for i in(1,3,5)],F); V3=lambda *a:np.array(a,F); nrm=lambda v:v/(np.linalg.norm(v)+1e-9); i3=lambda c:tuple(float(v) for v in c); YY,XX=np.mgrid[:H,:W].astype(F); S_=math.sin
def R_(ax,a): ax=np.asarray(ax,F); ax=ax/np.linalg.norm(ax); K=np.array([[0,-ax[2],ax[1]],[ax[2],0,-ax[0]],[-ax[1],ax[0],0]],F); return np.eye(3,dtype=F)+math.sin(a)*K+(1-math.cos(a))*K@K
RX,RY,RZ=[(lambda ax:(lambda d:R_(ax,math.radians(d))))(a) for a in((1,0,0),(0,1,0),(0,0,1))]
def Mx(R,p): m=np.eye(4,dtype=F); m[:3,:3]=R; m[:3,3]=p; return m
uu=lambda p:V3(-p[0],-p[2],p[1])      # scene axes: x right, y up, z away from the camera
def at(p,yaw=0,k=1.,pitch=0,roll=0): return Mx(RZ(-yaw)@RX(pitch)@RY(roll)*k,uu(p))
def cam(a,b,l,sh=0,seed=0,roll=0):
    r=np.random.default_rng(seed); j=r.normal(0,1,3)*sh; e=uu(a)+j*.5; f=nrm(uu(b)+j-e); r_=nrm(np.cross(f,[0,0,1])); u=np.cross(r_,f)
    if roll: c,s=math.cos(math.radians(roll)),math.sin(math.radians(roll)); r_,u=r_*c+u*s,u*c-r_*s
    return np.array([*e,*r_,*u,*f,l/36*H*SS,W*SS/2,H*SS/2],F)
def proj(cm,p): d=np.asarray(p,F)-cm[:3]; z=float(d@cm[9:12]); z_=z if abs(z)>1e-3 else 1e-3; fo=cm[12]/SS; return W/2+fo*float(d@cm[3:6])/z_,H/2-fo*float(d@cm[6:9])/z_,z
def path(t,K,soft=True):
    if t<=K[0][0]: return np.array(K[0][1],float)
    for (a,p),(b,q) in zip(K,K[1:]):
        if t<=b: k=sm(t,a,b) if soft else (t-a)/(b-a); return np.array(p,float)*(1-k)+np.array(q,float)*k
    return np.array(K[-1][1],float)
def curve(t,K):
    """smooth through all the points"""
    T=[k for k,_ in K]; P=[np.array(p,float) for _,p in K]; t=min(max(t,T[0]),T[-1]-1e-6); i=max(k for k in range(len(T)-1) if T[k]<=t); u=(t-T[i])/(T[i+1]-T[i]); h=T[i+1]-T[i]; m=lambda j:(P[min(j+1,len(P)-1)]-P[max(j-1,0)])/(T[min(j+1,len(P)-1)]-T[max(j-1,0)]); return (2*u**3-3*u*u+1)*P[i]+(u**3-2*u*u+u)*h*m(i)+(-2*u**3+3*u*u)*P[i+1]+(u**3-u*u)*h*m(i+1)
def lit(*L):
    o=[]
    for d,c,k in L: o+=[*nrm(uu(d)),*(hx(c)*k)]
    return np.array(o,F)
amb=lambda a,ka,b,kb:np.concatenate([hx(a)*ka,hx(b)*kb]).astype(F)
# ---------------------------------------------------------------- colours and actors
MATS=[]
def reg(C): i=sum(len(m) for m in MATS); MATS.append(np.asarray(C,F)); return i
def table(names,col,glow,shine): return np.array([[*(hx(col[n]) if n in col else hx('#fff0c0')),*(hx(glow[n][0])*glow[n][1] if n in glow else np.zeros(3)),shine.get(n,.3),0] for n in map(str,names)],F)
class Act:
    def __init__(s,n): d='/tmp/gr/m/%s/'%n; s.V=np.load(d+'V.npy',mmap_mode='r'); s.N=np.load(d+'N.npy',mmap_mode='r'); s.X=np.load(d+'X.npy'); s.tri=np.load(d+'tv.npy').reshape(-1,3); s.tl=np.load(d+'tl.npy').reshape(-1,3); s.mi=np.load(d+'mi.npy'); s.names=list(map(str,np.load(d+'names.npy'))); s.i=json.load(open(G+n+'.json')); s.look={}
    def dye(s,key,col,glow={},shine={}): s.look[key]=(reg(table(s.names,col,glow,shine)),len(s.names)); return s
    def mat(s,key,n): return s.look[key][0]+s.names.index(n)
def nyx():
    a=Act('nyx'); C=json.load(open(G+'nyxm.json')); g={'glow':('#ff6a10',1.0),'eyeo':('#0a3cc0',.22),'iris':('#1488ff',.6),'irisl':('#5fd0ff',.7),'white':('#ffffff',.9),'beetle':('#2fd060',.4),**{'wing%d'%i:(c,.30) for i,c in enumerate(('#ff9626','#ff6a40','#d050c0','#8a4dff','#4a6cff','#22b8ff'))}}; sh={'gold':.8,'violet':.5,'dviolet':.5,'lilac':.5,'eyeo':.8,'pupil':.6,'vein':.5}
    MOM=dict(dviolet='#0a3a5c',violet='#1286a8',lilac='#8fe6ea',dark='#041019',wing0='#ffd98a',wing1='#b8f0d0',wing2='#6fe0d8',wing3='#4fc4ea',wing4='#4a94f0',wing5='#7fb0ff',saddle='#12506a',saddle2='#1c7690',beetle='#1286a8'); KIDS=[dict(dviolet='#0f4a34',violet='#2ea86a',lilac='#b6f2c0',wing2='#8fe6a0',wing3='#5fd0a0',wing4='#3fb0a0',saddle='#1c6a44',saddle2='#2a8a58',beetle='#2ea86a'),dict(dviolet='#5c2a0a',violet='#e08a1e',lilac='#ffe0a0',wing2='#ffc060',wing3='#ffa850',wing4='#f08a50',saddle='#8a4a14',saddle2='#a8601e',beetle='#e08a1e'),dict(dviolet='#0a2a6c',violet='#2f6ae0',lilac='#b4d4ff',wing2='#7fb0ff',wing3='#5f94ff',wing4='#4a80f0',saddle='#1c3f8a',saddle2='#2a58a8',beetle='#2f6ae0')]
    dyeg=lambda c:{**g,**{k:(c[k],.30) for k in c if k.startswith('wing')}}; a.dye('nyx',C,g,sh); a.dye('mom',{**C,**MOM},dyeg(MOM),sh); [a.dye('kid%d'%i,{**C,**k},dyeg(k),sh) for i,k in enumerate(KIDS)]; return a
FLC=json.load(open('/tmp/gr/rs/inf.json'))['FC']; FLG={'glow':('#ff6a10',1.0),'water':('#22bfff',1.1),'eye':('#ffc62e',1.35),'mark':('#bfffd8',.3),'wing':('#4dff96',.25)}; FLS={'gold':.9,'green':.5,'suit':.3,'gun':.4,'visor':.8}
flex=lambda n='flex2':Act(n).dye('',FLC,FLG,FLS)
def bolt(): b=json.load(open(G+'boltm.json')); return Act('bolt').dye('',b['COL'],{k:(b['COL'][k],v*.95) for k,v in b['GLOW'].items()},{'enamel':.55,'chrome':.9,'glass':.9,'steel':.5,'dark':.4})
def grey(k='Scout'): j=json.load(open(G+'greym2.json')); return Act('g'+k).dye('',{**j['COL'],k+'trim':j['KIND'][k],'glow':'#6fff3a'},{'glow':('#6fff3a',1.1),'white':('#ffffff',.6)},{'glass':.8,'metal':.7,'eye':.9})
folk=lambda k:Act(k).dye('',json.load(open(G+'folkm.json'))['COL'],{'glow':('#ffd060',1.3),'white':('#ffffff',.4)},{})
def siren(): j=json.load(open(G+'sirenm.json')); return Act('siren').dye('',j['COL'],{k:(v[0],v[1]*.8) if isinstance(v,list) else v for k,v in j['GLOW'].items()},{'pearl':.7,'eye':.9,'teal':.4,'skin':.35})
SETZ=np.load(G+'set.npz')
def cutup(P,N,M,mx):      # small triangles only, so nothing pops out near the camera
    while 1:
        e=np.stack([np.linalg.norm(P[:,(k+1)%3]-P[:,k],axis=1) for k in range(3)],1); m=e.max(1)>mx
        if not m.any(): return P,N,M
        k=e[m].argmax(1); i=np.arange(m.sum()); O=[]
        for q in(P,N): a,b,c=[q[m][i,(k+j)%3] for j in range(3)]; h=(a+b)/2; O.append(np.concatenate([q[~m],np.stack([a,h,c],1),np.stack([h,b,c],1)]))
        M=np.concatenate([M[~m],M[m],M[m]]); P,N=O
def part(n,mx=0,glow=.62): P,N,M,C=[SETZ[n+k] for k in 'PNMC']; C=C.copy(); C[:,3:6]*=glow; P,N=P.astype(F),N.astype(F); (P,N,M)=cutup(P,N,M,mx) if mx else (P,N,M); return P,N,M+reg(C)
def place(n,mx=1.5,glow=.62,keep=None):
    z=np.load(G+'s_%s.npz'%n); P,N,M,C=z['P'],z['N'],z['M'],z['C'].copy(); C[:,3:6]*=glow
    if keep: k=keep(P.mean(1)); P,N,M=P[k],N[k],M[k]
    if mx: d=np.linalg.norm(P.mean(1)[:,:2],axis=1)<30; a=cutup(P[d],N[d],M[d],mx); P,N,M=[np.concatenate([x[~d],y]) for x,y in zip((P,N,M),a)]
    return P,N,M+reg(C)
ball_=None
def sph(col,glow=0,shine=.2,n=14,m=9):
    P=[]; f=lambda a,b:(math.cos(a)*math.sin(b),math.sin(a)*math.sin(b),math.cos(b))
    for i in range(n):
        for j in range(m): a0,a1,b0,b1=i/n*6.2832,(i+1)/n*6.2832,j/m*3.14159,(j+1)/m*3.14159; q=[f(a0,b0),f(a1,b0),f(a1,b1),f(a0,b1)]; P+=[[q[0],q[1],q[2]],[q[0],q[2],q[3]]]
    P=np.array(P,F); return P,P.copy(),np.full(len(P),reg([[*hx(col),*(hx(col)*glow),shine,0]]))
LCOL=['#46e85a','#ff7a1e','#3fc8ff','#ffd83a','#a66bff']; GEM=part('gem'); GEMM=[reg([[*hx(c),*(hx(c)*.95),.8,0]]) for c in LCOL]
# ---------------------------------------------------------------- one picture
class Shot:
    def __init__(s,cm): s.cm=cm; s.P=[];s.N=[];s.M=[];s.K=[];s.L=[];s.gems=[]; s.CW=np.concatenate(MATS).astype(F)
    def put(s,g,M=None):
        P,N,m=g
        if M is not None: R=M[:3,:3]; k=np.cbrt(abs(np.linalg.det(R)))+1e-9; P=P@R.T+M[:3,3]; N=N@(R/k).T
        s.P.append(P.reshape(-1,9)); s.N.append(N.reshape(-1,9)); s.M.append(m)
    def actor(s,a,seq,t,M,look=''):
        """seq: a clip name, or [(clip, start, speed, loops)]: crossfades between them. Returns the bones' matrices in the world."""
        if isinstance(seq,str): seq=[(seq,0,1,1)]
        i=max([k for k,q in enumerate(seq) if q[1]<=t] or [0])
        def get(q):
            c,t0,sp,lp=q; i0,n=a.i[c]; f=(t-t0)*24*sp; f=f%n if lp else min(max(f,0),n-1); j=int(f)%n; k=f-int(f); j2=(j+1)%n if lp else min(j+1,n-1); return a.V[i0+j]*(1-k)+a.V[i0+j2]*k,a.N[i0+j].astype(F),a.X[i0+j]
        V,N,X=get(seq[i]); u=(t-seq[i][1])/.3
        if i and u<1: u=u*u*(3-2*u); V2,N2,X2=get(seq[i-1]); V=V2*(1-u)+V*u; N=N2*(1-u)+N*u; X=X2*(1-u)+X*u
        R=M[:3,:3]; k=np.cbrt(np.linalg.det(R)); s.P.append((V@R.T+M[:3,3])[a.tri].reshape(-1,9).astype(F)); s.N.append((N@(R/k).T)[a.tl].reshape(-1,9).astype(F)); s.M.append(a.mi+a.look[look][0]); return [M@x for x in X] if X.ndim==3 else None
    def lamp(s,p,col,k,reach): s.L.append((*uu(p),*(hx(col)*k),reach,0))
    def lampw(s,p,col,k,reach): s.L.append((*p,*(hx(col)*k),reach,0))
    def gem(s,p,k,i,spin=0,lamp=1.2,world=False): q=p if world else uu(p); s.put((GEM[0],GEM[1],GEM[2]*0+GEMM[i]),Mx(RZ(spin)*k,q)); s.gems.append((q,k,LCOL[i])); s.lampw(q,LCOL[i],lamp,3.)
    def render(s,L,A,foc=8,ap=.5,ext=8,ctr=None,bg=None,haze=None,sm_=2048):
        cm=s.cm; P,N=[np.ascontiguousarray(np.concatenate(q),F) for q in(s.P,s.N)]; M=np.concatenate(s.M).astype(np.int32); LA=np.array(sorted(s.L,key=lambda l:np.linalg.norm(np.array(l[:3])-cm[:3]-cm[9:12]*min(foc,8)))[:26],F).reshape(-1,8); LA=np.ascontiguousarray(LA); lib.lamps(len(LA),pp(LA)); w_,h_=W*SS,H*SS; out=np.empty((h_,w_,4),F); dp=np.empty((h_,w_),F); sc=np.empty((h_,w_),F); c3=(cm[:3]+cm[9:12]*min(foc,30) if ctr is None else uu(ctr)).astype(F)
        # throw away what the camera can't see and that can't throw a shadow into view
        c=P.reshape(-1,3,3).mean(1); d=c-cm[:3]; z=d@cm[9:12]; r=np.abs(P.reshape(-1,3,3)-c[:,None]).max((1,2)); lim=(np.abs(d@cm[3:6])<z*W*SS/2/cm[12]*1.05+r*2+.5)&(np.abs(d@cm[6:9])<z*H*SS/2/cm[12]*1.05+r*2+.5)&(z>-r); near=np.linalg.norm(c-c3,axis=1)<ext*1.6; k=lim|near; P,N,M=[np.ascontiguousarray(q[k]) for q in(P,N,M)]; n=len(M)
        lib.draw(n,pp(P),pp(N),pp(M),pp(np.zeros((n,9),F)),pp(np.zeros(n,np.int32)),pp(V3(9,0,0,0,0)),pp(np.ascontiguousarray(s.CW)),pp(cm),w_,h_,pp(L),pp(A),cf(-999),sm_,cf(ext),pp(c3),pp(out),pp(dp),pp(sc))
        o=cv2.resize(np.minimum(out,3),(W,H),interpolation=cv2.INTER_AREA); al=o[...,3:]; s.ds=np.ascontiguousarray(np.minimum(dp[::2,::2],dp[1::2,1::2])); s.c1=cm.copy(); s.c1[12:]/=SS; s.fo=s.c1[12]; f=o[...,:3]; s.al=al
        if haze is not None: c,k,d=haze[:3]; q=((1-np.exp(-np.minimum(s.ds,400)/d))*k)[...,None]; f=f*(1-q)+hx(c)*(haze[3] if len(haze)>3 else 1.)*q*al
        if bg is not None: f=(bg(cm) if callable(bg) else bg)*(1-al)+f
        s.f=f; s.foc=foc; s.ap=ap; return s
    def dof(s):
        foc,ap,ds,fo,f=s.foc,s.ap,s.ds,s.fo,s.f
        if ap>0: co=np.where(ds>1e6,abs(1/foc),np.abs(1/np.maximum(ds,.3)-1/foc))*fo*.020*ap; co=cv2.GaussianBlur(np.minimum(co,9).astype(F),(0,0),2.5); f=f.astype(F); b1=cv2.GaussianBlur(f,(0,0),1.8); q=cv2.resize(f,(W//2,H//2),interpolation=cv2.INTER_AREA); b2=cv2.resize(cv2.GaussianBlur(q,(0,0),2.4),(W,H)); k1=np.clip(co/1.8,0,1)[...,None]; k2=np.clip((co-1.8)/3.2,0,1)[...,None]; s.f=(f*(1-k1)+b1*k1)*(1-k2)+b2*k2
        for q,k,c in s.gems: s.shine(q,k*2.6,c,.62,75)
        return s
    def vis(s,x,y,z,m=.35): xi,yi=int(x),int(y); return z>.4 and (not(0<=xi<W and 0<=yi<H) or s.ds[yi,xi]>z-m)
    def shine(s,p,r,c,k,mx=400,test=True):
        """a soft light round a point in the world"""
        x,y,z=proj(s.cm,p)
        if z<.4 or (test and not s.vis(x,y,z,.6)) : return
        r=min(mx,s.fo/z*r); a,b,c0,d=[int(v) for v in(max(0,x-r*2.4),min(W,x+r*2.4),max(0,y-r*2.4),min(H,y+r*2.4))]
        if b>a and d>c0: s.f[c0:d,a:b]+=np.exp(-((XX[c0:d,a:b]-x)**2+(YY[c0:d,a:b]-y)**2)/(r*r+1e-6))[...,None]*hx(c)*k
    def spark(s,pts,c,core=(1,1,1),k=1.):
        """pts: [(world point, size in m, brightness)]"""
        L=np.zeros((H,W),F)
        for p,r,b in pts:
            x,y,z=proj(s.cm,p)
            if s.vis(x,y,z) and -50<x<W+50 and -50<y<H+50: q=max(1.,min(24,s.fo/z*r)); T=np.zeros_like(L[:1,:1]); cv2.circle(L,(int(x*16),int(y*16)),int(q*16),float(b),-1,cv2.LINE_AA,4)
        if L.max()>0: s.f+=L[...,None]*V3(*core)*.9*k+glow(L,hx(c),((3,1.2),(10,.8),(26,.35)))*k
    def lines(s,segs,c,core=(1,1,1),k=1.,test=True):
        """segs: [(world a, world b, width m, brightness)]"""
        L=np.zeros((H,W),F)
        for a,b,w,q in segs:
            x,y,z=proj(s.cm,a); x1,y1,z1=proj(s.cm,b)
            if z>.4 and z1>.4 and (not test or s.vis(x,y,z)) and max(abs(x),abs(y),abs(x1),abs(y1))<4000: cv2.line(L,(int(x*16),int(y*16)),(int(x1*16),int(y1*16)),float(q),max(1,int(min(26,s.fo/z*w))),cv2.LINE_AA,4)
        if L.max()>0: s.f+=L[...,None]*V3(*core)*k+glow(L,hx(c),((3,1.2),(9,.8),(24,.4)))*k
    def fire(s,o,d,L,r0,r1,t,k=1.):
        v=np.empty((H,W),F); fx.beam(W,H,pp(s.c1),pp(np.asarray(o,F)),pp(nrm(np.asarray(d,F)).astype(F)),cf(L),cf(r0),cf(r1),cf(t),pp(s.ds),pp(v)); s.flame(v,k)
    def flame(s,v,k=1.,back=None):
        A,c=bands(v); A=A*k; 
        if back is not None: A=A*back
        g=cv2.resize(cv2.GaussianBlur(cv2.resize(A[...,0],(W//4,H//4)),(0,0),14),(W,H))[...,None]; s.f=(s.f+g*hx('#ff8a20')*.6)*(1-A)+c*A
    def blast(s,p,R,t,age,seed):
        x,y,z=proj(s.cm,p)
        if z<.5: return
        v=np.empty((H//2,W//2),F); fx.burst(W//2,H//2,cf(x/2),cf(y/2),cf(max(2,min(1400,s.fo/z*R))/2),cf(t),cf(age),cf(seed),pp(v)); s.flame(cv2.resize(v,(W,H),interpolation=cv2.INTER_CUBIC))
    def notes(s,N_):
        """glowing music notes. N_: [(world point, size m, colour, tilt degrees, brightness)]"""
        for p,k,c,ro,b in N_:
            x,y,z=proj(s.cm,p)
            if b<=.01 or not s.vis(x,y,z): continue
            r=min(90,s.fo/z*k); R=int(r*1.6)+3; L=np.zeros((R*2,R*2),F); ca,sa=math.cos(math.radians(ro)),math.sin(math.radians(ro)); T=lambda a,e:(int((R+(a*ca-e*sa)*r)*16),int((R+(a*sa+e*ca)*r)*16)); cv2.ellipse(L,T(-.12,.42),(int(.24*r*16),int(.18*r*16)),ro-20,0,360,1.,-1,cv2.LINE_AA,4); w=max(1,int(r*.075)); cv2.line(L,T(.09,.38),T(.09,-.62),1.,w,cv2.LINE_AA,4); cv2.polylines(L,[np.array([T(.09,-.62),T(.30,-.40),T(.38,-.16)],np.int32)],False,1.,max(1,int(w*1.5)),cv2.LINE_AA,4)
            q=np.zeros((H,W),F); x0,y0=int(x)-R,int(y)-R; a,e,f_,g=max(0,x0),max(0,y0),min(W,x0+2*R),min(H,y0+2*R)
            if f_<=a or g<=e: continue
            q[e:g,a:f_]=L[e-y0:g-y0,a-x0:f_-x0]*b; s.f=s.f*(1-q[...,None]*.6)+q[...,None]*(hx(c)*.5+.55)+glow(q,hx(c),((3,.8),(10,.6),(22,.3)))
def glow(L,c,ks): 
    q=cv2.resize(L,(W//4,H//4),interpolation=cv2.INTER_AREA); o=np.zeros((H,W),F)
    for k,w in ks: o+=(cv2.GaussianBlur(L,(0,0),k) if k<5 else cv2.resize(cv2.GaussianBlur(q,(0,0),k/4),(W,H)))*w
    return o[...,None]*c
def bands(v): st=lambda p,q:np.clip((v-p)/(q-p),0,1)[...,None]; A0,A1,A2,A3=st(0,.045),st(.20,.27),st(.42,.52),st(.68,.8); c=hx('#ff5208')*.9*(1-A1)+A1*hx('#ff9a12'); c=c*(1-A2)+A2*hx('#ffd04c')*1.12; return A0,c*(1-A3)+A3*hx('#fff6d2')*1.4
def sky(cm,t,top='#0a1140',mid='#28409c',lo='#8a8fe0',moon=None,mr=.085,cl=('#1d2a68','#a9b8f4'),clk=.85,stars=170,oy=0.,ox=0.,cov=.50,seed=77,low=1.5,mcol='#fff4d8'):
    fo=cm[12]/SS; f=cm[9:12]; r=cm[3:6]; u=cm[6:9]; dx=(XX+.5-W/2)/fo; dy=-(YY+.5-H/2)/fo; dz=(f[2]+u[2]*dy+r[2]*dx)/np.sqrt(1+dx*dx+dy*dy); a=np.clip(dz*1.6+.35,0,1)[...,None]; a1,b1,c1=hx(top),hx(mid),hx(lo); c=np.where(a>.5,b1+(a1-b1)*(a-.5)*2,c1+(b1-c1)*a*2).astype(F); qs=np.random.default_rng(seed); az0=math.atan2(f[0],f[1])
    for _ in range(stars):
        az,el,q=az0*0+qs.uniform(-3.14,3.14),qs.uniform(-.05,1.35),qs.random(); p=cm[:3]+V3(math.sin(az)*math.cos(el),math.cos(az)*math.cos(el),math.sin(el))*500; x,y,z=proj(cm,p)
        if z>0 and 0<x<W and 0<y<H: cv2.circle(c,(int(x*16),int(y*16)),int((.8+1.3*q*q)*16),i3(hx('#ffffff')*(.35+.6*q)*(.75+.25*S_(t*5+q*40))),-1,cv2.LINE_AA,4)
    if moon is not None:
        x,y,z=proj(cm,cm[:3]+nrm(uu(moon))*600); R=fo*mr
        if z>0: d=np.hypot(XX-x,YY-y); c+=np.exp(-(d/(R*2.6))**2)[...,None]*hx(mcol)*.40; k=np.clip((R-d)/1.5,0,1)[...,None]; c=c*(1-k)+k*hx(mcol)*1.15
    if clk>0:
        o_=np.empty((H//2,W//2,3),F); sh=(math.atan2(f[0],f[1])*2.2 if abs(f[2])<.95 else 0)
        for i,(sc,lo_) in enumerate(((1.7,cov),(2.6,cov+.05))): fx.clouds(W//2,H//2,cf(.5),cf(.5),cf(0),cf(t*(.03+.03*i)+i*13+ox*(1+.4*i)+sh),cf(i*7.+(oy-f[2]*1.1)*(1+.5*i)),cf(sc),cf(lo_-.03),cf(-.5),cf(-1.),0,pp(o_)); q=cv2.resize(o_,(W,H)); m,l=q[...,0:1],q[...,1:2]; cc=hx(cl[0])*(1-l)+hx(cl[1])*l; k=m*clk*np.clip(.9-dz*low,0,1)[...,None]; c=c*(1-k)+cc*k
    return c
FT=lambda s,n='Medium': ImageFont.truetype('/usr/share/fonts/truetype/google-fonts/Poppins-%s.ttf'%n,s)
def post(f,t,fr,END,subs=(),ex=1.12,fi=.35,fo_=.6,vig=.35,tint=None):
    s=cv2.resize(np.minimum(f,2.2)*np.clip((f.max(2,keepdims=True)-.92)/.5,0,1),(W//4,H//4),interpolation=cv2.INTER_AREA); f=f+sum(cv2.resize(cv2.GaussianBlur(s,(0,0),k),(W,H))*w for k,w in((1.6,.22),(5,.18),(15,.15))); d=np.hypot((XX-W/2)/W,(YY-H/2)/H)[...,None]; f=f*(1-vig*np.clip(d-.35,0,1)*1.8)
    if fi and t<fi: f=f*sm(t,0,fi)
    if fo_ and t>END-fo_-.08: f=f*(1-sm(t,END-fo_-.08,END-.08))
    f=np.clip(f*ex,0,None); f=np.where(f>.8,.8+.2*np.tanh((f-.8)/.45),f); im=(np.clip(f,0,1)**(1/2.2)*255+np.random.default_rng(fr).random((H,W,1))).clip(0,255).astype(np.uint8)
    for a,b,x in subs:
        if a<=t<b:
            k=min(1,(t-a)/.12,(b-t)/.15); I=Image.fromarray(im).convert('RGBA'); L=Image.new('RGBA',I.size); D=ImageDraw.Draw(L); al=int(255*max(0,k)); fn=FT(42); rows=x.split('\n'); y0=H-112-52*(len(rows)-1)
            for j,q in enumerate(rows): y=y0+52*j; D.text((W/2,y+3),q,font=fn,anchor='mm',fill=(0,0,0,int(al*.55)),stroke_width=6,stroke_fill=(0,0,0,int(al*.35))); D.text((W/2,y),q,font=fn,anchor='mm',fill=(255,255,255,al),stroke_width=2,stroke_fill=(10,14,24,al))
            im=np.array(Image.alpha_composite(I,L).convert('RGB'))
    return im
def main(frame,END,name):
    a=sys.argv
    if a[1]=='still': I=[cv2.resize(frame(round(float(k)*FPS)),(432,540),interpolation=cv2.INTER_AREA) for k in a[2].split(',')]; n=6; I+=[I[0]*0]*(-len(I)%n); cv2.imwrite('/tmp/gr/st/%s.jpg'%name,np.vstack([np.hstack(I[k:k+n]) for k in range(0,len(I),n)])[...,::-1])
    elif a[1]=='one': cv2.imwrite(a[3],frame(round(float(a[2])*FPS))[...,::-1])
    else:      # every n-th piece, so two runs share the work and nothing is lost if one stops
        cv2.setNumThreads(1); os.makedirs('/tmp/gr/out/'+name,exist_ok=True); N=int(round(END*FPS)); B=48
        for i in range(0,N,B):
            o='/tmp/gr/out/%s/%04d.mp4'%(name,i); lk=o+'.lock'
            if os.path.exists(o): continue
            try: os.close(os.open(lk,os.O_CREAT|os.O_EXCL))
            except FileExistsError: continue
            p=subprocess.Popen(f'ffmpeg -y -v error -f rawvideo -pix_fmt rgb24 -s {W}x{H} -r {FPS} -i - -c:v libx264 -preset medium -crf 18 -pix_fmt yuv420p -threads 1 {o}.tmp.mp4'.split(),stdin=subprocess.PIPE); [p.stdin.write(frame(k).tobytes()) for k in range(i,min(N,i+B))]; p.stdin.close(); assert p.wait()==0; os.rename(o+'.tmp.mp4',o)
