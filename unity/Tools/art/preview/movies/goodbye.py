# "Goodbye, Bolt": the first story scene made as a movie. python3 gm.py still t,t | one t out | seg a b out
import sys,os; sys.path.insert(0,'/tmp/gr')
from ifilm import *; import ifilm as Q
from PIL import Image,ImageDraw,ImageFont
lib=ctypes.CDLL('/tmp/gr/rs/r4.so'); Q.lib=lib; G_='/tmp/gr/g/'
def ld(n): z=load(G_+n+'.npz'); z.i=json.load(open(G_+n+'.json')); return z
FX_,BO,SC=ld('flex'),ld('bolt'),ld('scout'); SET=np.load(G_+'set.npz'); V3=lambda *a:np.array(a,F); nrm=lambda v:v/(np.linalg.norm(v)+1e-9); i3=lambda c:tuple(float(v) for v in c); END=32.0
gm=json.load(open(G_+'greym.json')); bmj=json.load(open(G_+'boltm.json')); G1='#6fff3a'
MATS=[]
def reg(C): i=sum(len(m) for m in MATS); MATS.append(C); return i
CFx=table(FX_.names,J['FC'],{'glow':('#ff6a10',1.0),'water':('#22bfff',1.1),'eye':('#ffc62e',1.35),'mark':('#bfffd8',.3),'wing':('#4dff96',.25)},SH); FXM=reg(CFx); EYE_I=FXM+list(FX_.names).index('eye')
CB=table(BO.names,bmj['COL'],{k:(bmj['COL'][k],v*.95) for k,v in bmj['GLOW'].items()},{'enamel':.55,'chrome':.9,'glass':.9,'steel':.5,'dark':.4}); BOM=reg(CB)
CS=table(SC.names,{**gm,'Scouttrim':'#3f7fd6','glow':G1},{'glow':(G1,1.1),'white':('#ffffff',.6)},{'glass':.8,'metal':.7,'eye':.9}); SCM=reg(CS)
st_={}
for n in('hangar','lever','door','hull','ship','hood','cock','throttle','gem','scoutA','troopA','toast'):
    P,N,M,C=SET[n+'P'].astype(F),SET[n+'N'].astype(F),SET[n+'M'],SET[n+'C'].copy(); C[:,3:6]*=.62
    if n in('hangar','hull','cock','door','ship'): (P,N),M=cut([P,N],0,1.3 if n!='hull' else 3.5,M)
    if n in('scoutA','troopA'): g=(C[:,3:6].sum(1)>.2)&(C[:,0]>C[:,1]*.9); C[g,:3]=hx(G1); C[g,3:6]=hx(G1)*1.1
    st_[n]=(P,N,M+reg(C))
SHIP0=sum(len(m) for m in MATS[:3]); LCOL=['#46e85a','#ff7a1e','#3fc8ff','#ffd83a','#a66bff']; GEMM=[reg(np.array([[*hx(c),*(hx(c)*.95),.8,0]],F)) for c in LCOL]; 
K_=1.25
def _gs():
    z=np.load('/tmp/gr/rs/props.npz'); P,N,M,Cc=[z['GreyShip'+k] for k in 'PNMC']; Cc=Cc.copy(); q=Cc[:,3:6].sum(1)>.05; Cc[q,:3]=hx(G1); Cc[q,3:6]=hx(G1)*1.2; return P.reshape(-1,3,3).astype(F),N.reshape(-1,3,3).astype(F),M+reg(Cc)
GSH=_gs(); CW=np.concatenate(MATS).astype(F)
# ---------------------------------------------------------------- the acting, by the clock
Tm=dict(s2=2.6,s3=4.4,s4=7.0,s5=9.0,s6=11.0,s7=13.2,cp=17.0,go=18.0,pov=20.2,face=25.2,out=29.2); order=[(0,'1'),(2.6,'2'),(4.4,'3'),(7.0,'4'),(9.0,'5'),(11.0,'6'),(13.2,'7'),(17.0,'8'),(18.0,'9'),(20.2,'A'),(25.2,'B'),(29.2,'C')]
FIRE,HIT=9.55,9.85
def shot(t): return [n for a,n in order if t+1e-6>=a][-1]
def lerp_path(t,K):
    for (a,p),(b,q) in zip(K,K[1:]):
        if t<=b: k=sm(t,a,b); return np.array(p,F)*(1-k)+np.array(q,F)*k
    return np.array(K[-1][1],F)
def lin(t,K):
    for (a,p),(b,q) in zip(K,K[1:]):
        if t<=b: k=min(1,max(0,(t-a)/(b-a))); return np.array(p,F)*(1-k)+np.array(q,F)*k
    return np.array(K[-1][1],F)
def lerp_soft(t,K): return (lin(t-.12,K)+2*lin(t,K)+lin(t+.12,K))/4
yawto=lambda d: math.degrees(math.atan2(d[0],-d[1]))      # native faces -y
STAND=V3(-1.12,-.95,1.93); SEAT=V3(0,-.72,1.42)      # beside and in his cockpit (ship nose points out, +y; mirrored from its own axes)
def ship_at(t):
    if t<18.0: return Mx(RZ(180),(0,0,0))
    u=t-18.0; up_=sm(u,.05,.75); g=max(0,u-.72); return Mx(RZ(180)@RX(4*up_*(1-sm(u,.7,1))-3*sm(u,.72,1.1))@RY(3*math.sin(u*9)*up_*math.exp(-g*4)),(0,.0+17*g*g+4*g,1.05*up_+.35*g))
def hood_a(t): return 58*sm(t,2.7,3.4)*(1-sm(t,12.5,13.1))
def flex_at(t):
    s=shot(t)
    if s=='1': p=lerp_soft(t,[(0,(1.3,-18.6,0)),(1.2,(1.1,-11.8,0)),(2.6,(-4.9,-6.6,0))]); k=sm(t,.95,1.5); return p,yawto((-.2,6.8))*(1-k)+yawto((-6,5.2))*k,('Run',(t*24*1.18)%20),1.1
    if t<3.55: p=lin(t,[(2.6,(-4.9,-6.6,0)),(3.55,(-2.75,-1.7,0))]); return p,yawto((2.15,4.9)),('Run',(t*24*1.18)%20),1.1
    if t<Tm['s3']: u=min(1,(t-3.55)/.62); p=V3(-2.75,-1.7,0)*(1-u)+STAND*u; p[2]+=1.35*4*u*(1-u)*.75; return p,yawto((1.0,.75))+(-30)*sm(t,4.1,4.4),('A',(t-3.55)*24),1.1
    if s in '45': return STAND,-62-(-18)*sm(t,7.6,8.3)*1,('A',max(1.0,t-6.4)*24),1.1
    if s=='6': k=sm(t,11.35,11.85); p=STAND*(1-k)+SEAT*k; p[2]+=.35*4*k*(1-k); return p,-46*(1-.35*k),('A',(t-6.4)*24),1.1-.12*k
    if s=='8': return V3(0,0,.12),0,('C',(t-17.0)*24),1.12
    if s=='B': return V3(0,0,.12),0,('C',(t-25.2+2.0)*24),1.12
    return None
def bolt_at(t):
    s=shot(t); R=lambda:('Roll',(t*24)%24)
    if s=='1': p,_,_,_=flex_at(t); return p+V3(-1.75+.25*math.sin(t*3),.25+.5*math.sin(t*1.7+1),0),flex_at(t)[1]+7*math.sin(t*5),R(),1.45
    if s=='2': p=lin(t,[(2.6,(-6.3,-5.6,0)),(4.4,(-7.2,2.2,0))]); return p,yawto((-.9,7.8)),R(),1.6
    if s=='3':
        if t<5.0: p=lerp_path(t,[(4.4,(-7.8,.2,0)),(5.0,(-7.45,4.4,0))]); return p,180*(1-sm(t,4.72,5.0)),R(),1.75
        if t<5.75: return V3(-7.45,4.4,0),0,('Scared',min(45,(t-5.0)*24*1.5)),1.75
        return V3(-7.45,4.4,0),0,('Pull',min(34,(t-5.75)*24*1.25)),1.75
    if s=='4' or s=='5' or s=='6': return lerp_path(t,[(7.0,(-7.2,4.3,0)),(8.2,(-5.4,4.0,0))]),lerp_path(t,[(7,(0,)),(8.1,(48,))])[0],('Idle',(t*24)%48),1.75
    if s=='7':
        y=lerp_path(t,[(13.2,(46,)),(14.05,(46,)),(14.3,(2,)),(14.75,(2,)),(15.05,(44,)),(15.25,(30,)),(15.4,(52,)),(15.55,(34,)),(15.7,(40,)),(17,(38,))])[0]; c=('Idle',(t*24)%48) if t<15.55 else ('Brave',min(44,(t-15.55)*24*1.15)); 
        if 14.05<t<14.8: c=('Scared',30+((t*24)%14))
        return V3(-5.4,4.0,0),y,c,1.75
    if s in '9A':
        if t<20.55: p=lerp_path(t,[(19.35,(-5.4,4.0,0)),(20.55,(0,7.25,0))]); return p,lerp_path(t,[(19.35,(40,)),(19.7,(120,)),(20.55,(172,))])[0],R(),1.75
        return V3(0,7.25,0),172+4*math.sin(t*1.1),('Wave',((t-20.55)*24)%80),1.75
    return None
def greys(t):
    s=shot(t); o=[]
    if s=='1':
        f=flex_at(t)[0]
        for k,(dx,dy) in enumerate(((1.4,-5.4),(-.6,-6.9),(2.3,-8.2))): o.append(('run',V3(f[0]+dx-.02*(t),f[1]+dy+.25*t,0),yawto((-5.9,11.8)),k*5))
    if s=='2':
        for k,(x,y) in enumerate(((-1.5,-13.0),(1.0,-14.0),(-.2,-16.5))): o.append(('run',V3(x-.5*(t-2.6),y+4.6*(t-2.6),0),yawto((-.8,5)),k*5))
    if s=='4': o+=[('scoutA',V3(3.6,-5.6,0),yawto((-4.7,4.8)),0),('troopA',V3(1.4,-7.6,0),yawto((-2.4,6)),3)] if t>7.6 else []
    if s=='5': o+=[('scoutA',V3(-3.7,-6.0,0),yawto((2.6,5.1)),0),('troopA',V3(-.6,-8.2,0),yawto((-.5,7)),2)]
    if s=='6': o+=[('troopA',V3(2.6,-7.5+1.2*(t-11),0),yawto((-2,6)),0)]
    if s=='7': o+=[('scoutA',V3(-1.6,-6.6,0),yawto((-1.5,9)),0),('troopA',V3(-4.4,-7.6,0),yawto((-.5,9)),4),('scoutA',V3(-7.0,-8.4,0),yawto((1,9)),8)]
    if s=='9': o+=[('scoutA',V3(4.8,-6.6,0),180,0),('troopA',V3(-3.6,-7.4,0),180,4)]
    if s=='A': o+=[('scoutA',V3(3.1,1.4,0),176,0),('troopA',V3(1.0,-1.6,0),180,4),('scoutA',V3(5.2,-2.4,0),184,8)]
    return o
def bolts(t):
    """alien shots: (start time, from, to, seconds)"""
    r=np.random.default_rng(5); o=[]; s=shot(t)
    if s=='1':
        for k in range(12): t0=-.2+k*.23; f=flex_at(min(2.59,max(0,t0+.3)))[0]; a=f+V3(1.0+r.normal()*.8,-6.0,1.5); b=f+V3(r.choice([-1,1])*r.uniform(1.0,2.6)-1,8,r.uniform(.8,2.6)); o.append((t0,a,b,.42))
    if s=='2':
        for k in range(7): t0=2.65+k*.25; a=V3(r.uniform(-1.5,1.5),-11,1.6); b=V3(r.uniform(-6.5,-3),6,r.uniform(1,3.4)); o.append((t0,a,b,.45))
    if s=='3':
        for k,t0 in enumerate((4.75,4.95,5.35,6.2)): o.append((t0,V3(-3,-9,1.6),V3(-8.6+.7*k,7.3,(2.6,2.2,3.0,2.8)[k]),.30))
    if s=='6': o+=[(11.3,V3(2.6,-7,1.6),V3(1.5,8,3.6),.4),(12.4,V3(2.6,-6,1.6),V3(-1.9,8,3.9),.4)]
    if s=='9': o+=[(18.4,V3(4.8,-6,1.6),V3(3.0,14,3.0),.4),(19.0,V3(-3.6,-7,1.6),V3(-2.6,14,2.4),.4)]
    if s=='A': o+=[(20.5,V3(3.1,1,1.6),V3(5.5,40,6),.6),(21.0,V3(1.0,-2,1.6),V3(3.5,44,7),.6)]
    return o
def camera(t,fr):
    s=shot(t); m=lambda a,b,k: mix(a,b,k)
    if s=='1': p=flex_at(t)[0]; k=t/2.6; return cam(p+V3(-2.1+1.3*k,5.0-.6*k,.66+.25*k),p+V3(-.92,0,1.25),31,.040,fr),4.4,.8
    if s=='2': k=sm(t,2.6,4.4); return cam(m((-7.9,.9,.75),(-6.1,2.6,1.25),k),m((-3.9,-4.0,1.3),(-1.0,-.8,2.55),sm(t,2.8,3.9)),27,.02+.10*math.exp(-abs(t-4.17)*14),fr),6,.6
    if s=='3': k=sm(t,4.4,7); q=sm(t,5.65,6.1); return cam(m((-6.2,.55,.95),(-6.35,1.15,1.05),k),m((-7.2,4.4,.95),(-6.95,4.6,1.15),q),36,.012+.05*math.exp(-abs(t-6.75)*16),fr),3.5,1.
    if s=='4': k=sm(t,7,9); return cam(m((3.4,-7.4,1.5),(2.3,-6.4,2.3),k),m((-.9,2,2.6),(-1.0,2,2.75),k),27,.012+.03*(1-sm(t,8.4,8.9)),fr),7.5,.5
    if s=='5':
        if t<HIT-.03: k=sm(t,9,9.8); return cam(m((-3.02,-8.7,1.85),(-3.0,-8.35,1.88),k),m((-2.75,-1.0,2.3),(-2.45,-1.0,2.35),k),42,.008,fr),(1.9 if t<9.3 else 6.7) if 0 else 6.9-4.9*(1-sm(t,9.25,9.5)),1.2
        k=sm(t,HIT,11); return cam(m((-3.7,1.5,2.35),(-3.1,1.2,2.55),k),m((-1.1,-.95,2.85),(-1.12,-.92,2.9),k),38,.16*math.exp(-(t-HIT)*5)+.012,fr),3.3,1.
    if s=='6': k=sm(t,11,13.2); return cam(m((-3.3,2.5,3.15),(-2.15,2.15,3.35),k),m((-.9,-.7,2.95),(-.12,-.6,2.75),k),38,.012,fr),4,.9
    if s=='7': k=sm(t,13.2,17); q=sm(t,15.5,16.6); return cam(m((-4.1,.35,1.15),(-4.5,1.45,.92),k),m((-5.35,4.0,1.02),(-5.38,4.0,1.12),q),42,.008,fr),3.6-1.0*k,1.3
    if s=='8': k=sm(t,17,18); return cam(m((1.35,-2.6,2.1),(1.05,-2.25,2.0),k),m((.05,-.1,1.62),(.0,-.2,1.6),k),34,.008+.03*sm(t,17.7,17.9),fr),2.7,.9
    if s=='9': sy=ship_at(t)[:3,3]; k=sm(t,18,19.5); return cam((3.7+.3*k,13.2,1.25),m((0,1,2.3),(-.3,4,2.6),k),30,.012+.13*math.exp(-abs(sy[1]-12)*.30)*(t>18.7)+.03*sm(t,18.6,18.8),fr),max(5,13.2-sy[1]),.4
    if s=='A': u=t-20.2; d=2.0*u+.95*u*u; return cam((1.5-.24*u,13.0+d,2.0+.10*u),m((.35,7.5,1.75),(0,7.5,2.0),u/5),36+20*sm(u,1.2,5),.010+.025*math.exp(-u*2),fr),5+d,.5
    if s=='B': k=sm(t,25.2,29.2); return cam(m((.55,-3.15,2.05),(.30,-2.35,1.98),k),m((.03,0,1.78),(.02,-.05,1.80),k),44,.006,fr),2.7-.5*k,1.
    k=(t-29.2)/2.8; return cam((0,-60,0),(0,0,2.5),30,.0,fr),60,.0
SUB=[(2.75,4.2,'Flex','Bolt! The door!'),(8.35,9.5,'Flex','Come on, buddy! Get in!'),(9.95,10.7,'Flex','AGH!'),(11.75,13.1,'Flex','Bolt... hurry...'),(26.2,28.0,'Flex','Thank you... Bolt...')]
FT=lambda s,n='SemiBold': ImageFont.truetype('/usr/share/fonts/truetype/google-fonts/Poppins-%s.ttf'%n,s)
def subtitle(im,t):
    for a,b,w,x in SUB:
        if a<=t<b:
            k=min(1,(t-a)/.12,(b-t)/.15); I=Image.fromarray(im).convert('RGBA'); L=Image.new('RGBA',I.size); d=ImageDraw.Draw(L); al=int(255*k); y=H-112; f=FT(42,'Medium'); d.text((W/2,y+3),x,font=f,anchor='mm',fill=(0,0,0,int(al*.55)),stroke_width=6,stroke_fill=(0,0,0,int(al*.35))); d.text((W/2,y),x,font=f,anchor='mm',fill=(255,255,255,al),stroke_width=2,stroke_fill=(10,14,24,al)); return np.array(Image.alpha_composite(I,L).convert('RGB'))
    return im
def night(t,cm,sp=0.,oy=0.):
    fo=cm[12]/SS; f=cm[9:12]; r=cm[3:6]; u=cm[6:9]; dx=(XX+.5-W/2)/fo; dy=-(YY+.5-H/2)/fo; dz=(f[2]+u[2]*dy)/np.sqrt(1+dx*dx+dy*dy); a=np.clip(dz*1.6+.35,0,1)[...,None]; top,mid,lo=hx('#0a1140'),hx('#28409c'),hx('#8a8fe0'); c=np.where(a>.5,mid+(top-mid)*(a-.5)*2,lo+(mid-lo)*a*2).astype(F)
    qs=np.random.default_rng(77)
    for _ in range(170):
        az,el,q=qs.uniform(-1.3,1.3),qs.uniform(-.1,1.0),qs.random(); s=1 if f[1]>0 else -1; p=cm[:3]+V3(math.sin(az)*math.cos(el),s*math.cos(az)*math.cos(el),math.sin(el))*500; x,y,z=proj(cm,p)
        if z>0 and 0<x<W and 0<y<H: cv2.circle(c,(int(x*16),int(y*16)),int((.8+1.3*q*q)*16),i3(hx('#ffffff')*(.35+.6*q)*(.75+.25*math.sin(t*5+q*40))),-1,cv2.LINE_AA,4)
    s=1 if f[1]>0 else -1; x,y,z=proj(cm,cm[:3]+V3(-150*s,480,215)*V3(1,s,1)); R=fo*.085
    if z>0: d=np.hypot(XX-x,YY-y); c+=np.exp(-(d/(R*2.6))**2)[...,None]*hx('#cfd8ff')*.45; k=np.clip((R-d)/1.5,0,1)[...,None]; c=c*(1-k)+k*hx('#fff4d8')*1.15
    o_=np.empty((H//2,W//2,3),F)
    for i,(sc,lo_) in enumerate(((1.7,.50),(2.6,.55))): fx.clouds(W//2,H//2,cf(.5),cf(.5),cf(0),cf(t*(.03+.03*i)+i*13+sp),cf(i*7.+oy*(1+.5*i)),cf(sc),cf(lo_-.03),cf(-.5),cf(-1.),0,pp(o_)); q=cv2.resize(o_,(W,H)); m,l=q[...,0:1],q[...,1:2]; cc=hx('#1d2a68')*(1-l)+hx('#a9b8f4')*l; k=m*.85*np.clip(.9-dz*1.5,0,1)[...,None]; c=c*(1-k)+cc*k
    return c
bolt3=lambda L_,c: L_[...,None]*V3(.9,1.05,.85)+glow(L_,c,0,((3,1.2),(9,.8),(24,.4)))
def frame(fr):
    t=fr/FPS; s=shot(t); cm,foc,ap=camera(t,fr); Ps=[];Ns=[];Ms=[]; ks=[]; CWt=CW.copy(); al_p=.5+.5*math.sin(t*7.5); lamps=[]
    def put(k,M=None,sc=1.,mo=0):
        P,N,m=st_[k] if isinstance(k,str) else k; 
        if M is not None: P=P@(M[:3,:3].T*sc)+M[:3,3]; N=N@M[:3,:3].T
        Ps.append(P.reshape(-1,9)); Ns.append(N.reshape(-1,9)); Ms.append(m+mo); ks.append(len(P))
    def actor(z,clip,f,M,mo):
        i0,n=z.i[clip]; f=min(max(0,f),n-1.001); a=int(f); k=f-a; b=a+1 if a+1<n else a; V=z.V[i0+a]*(1-k)+z.V[i0+b]*k; Nn=z.N[i0+a].astype(F); P=(V@M[:3,:3].T+M[:3,3])[z.tri]; N=(Nn@nrmR(M))[z.tl.reshape(-1,3)]; Ps.append(P.reshape(-1,9).astype(F)); Ns.append(N.reshape(-1,9).astype(F)); Ms.append(z.mi+mo); ks.append(len(P)); return z.X[i0+a]
    nrmR=lambda M:(M[:3,:3]/np.linalg.norm(M[:3,0])).T
    door=sm(t,7.15,8.75)*(1-sm(t,22.6,24.95)) if t<25.2 else 0; Mk=lambda p,y,k:Mx(RZ(y)@np.eye(3,dtype=F)*k,p)
    inside=s in '12345679'; fmat=None
    if inside or s=='A':
        put('hangar'); put('lever',Mx(RX(-(34-72*sm(t,6.27,6.60))),(-6.5,5.0,1.32))); 
        for sg in(-1,1): P,N,m=st_['door']; q=V3(1 if sg<0 else -1,1,1); put((P*q,N*q,m),Mx(np.eye(3,dtype=F),(sg*7.55*door,8.0 if 1 else 0,0)))
    if s in '9A': put('hull')
    MS=ship_at(t)
    if s in '1234567' or s=='9':
        put('ship',MS,K_); a=hood_a(t); P,N,m=st_['hood']; pv=V3(0,.2,1.62); R=RX(-a) ; Hm=((P-pv)@R.T+pv,N@R.T,m); put(Hm,MS,K_)
    fa=flex_at(t); fmp=None
    if fa:
        p,y,(c,f),k=fa; M=Mk(p,y,k); X=actor(FX_,c,f,M,FXM); fmp=(p,M,X)
        if s=='1': b=.02
    ba=bolt_at(t)
    if ba: p,y,(c,f),k=ba; Mb=Mk(p,y,k); XB=actor(BO,c,f,Mb,BOM)
    for k,p,y,ph in greys(t):
        if k=='run': actor(SC,'Run',(t*24*1.05+ph)%16,Mk(p,y,1.42),SCM)
        else: rk=.05*math.exp(-abs(t-FIRE-.02)*18) if s=='5' and ph==0 else 0; put(k,Mx(RZ(y+1.2*math.sin(t*1.7+ph)),p+V3(0,-rk,.012*math.sin(t*3+ph))),1.45)
    # the five Heartglows
    gems=[]
    if s in '12456' and fmp is not None:
        c0=fmp[0]; hide=sm(t,11.6,12.2)
        for i in range(5):
            a=t*2.4+i*1.2566; lag=flex_at(max(order[[o[1] for o in order].index(s)][0],t-.07*(i%3)))[0]; r_=(1.35 if s in '45' else 1.0)+.12*math.sin(t*3+i); q=lag+V3(math.cos(a)*r_*.95,math.sin(a)*r_*.8,1.35+.45*math.sin(a*1.3+i*2)); q=q*(1-hide)+(SEAT+V3(0,.5,.9))*hide
            gems.append((q,.155*(1-.6*hide),i))
    if s in '8B':
        for i,(x,y,z) in enumerate(((-.98,.30,1.40),(-.80,.42,1.98),(.80,.42,1.98),(.98,.30,1.40),(1.16,.36,1.72))): gems.append((V3(x,y,z+.03*math.sin(t*2+i)),.085,i))
    for q,k,i in gems: P,N,m=st_['gem']; put((P,N,m*0+GEMM[i]),Mx(RZ(t*60+i*40),q),k); lamps.append((*q,*(hx(LCOL[i])*(1.5 if s not in '8B' else .55)),3.0 if s not in '8B' else 1.5,0))
    if s in '8B': put('cock'); put('throttle',Mx(RX(24-52*sm(t,17.62,17.82)),(-.40,-.98,.86)))
    toast=None
    if s=='A' and t>20.9: u=t-20.9; k=1-math.exp(-u*.9); a=Mb[:3,3]+V3(0,0,1.75); b=cm[:3]+cm[9:12]*3.0+cm[3:6]*.55-cm[6:9]*.62; toast=(a*(1-k)+b*k+V3(0,0,.5*math.sin(math.pi*min(1,k))),1.0+.25*k,(u*50,18*math.sin(u),u*70))
    if s=='B': u=t-25.2; toast=(V3(-1.05+.42*sm(u,0,3.4)-.05*max(0,u-3.4),.42,2.55-.10*u+.03*math.sin(u*2)),.95,(12+10*math.sin(u*.8),14*u,-20+22*u*.6))
    if toast: q,k,(a,b,c)=toast; put('toast',Mx(RZ(b+180*(s=='A'))@RX(a)@RY(c),q),k)
    # light
    emg=.55+.45*al_p; red=hx('#ff2a1c'); flood=sm(t,7.2,8.7)
    if inside or s=='A':
        for x in(-6.5,-2.2,2.2,6.5):
            for y in(-5.5,-.5,4.5): lamps.append((x,y,6.9,*(red*3.4*emg),6.5,0))
        lamps.append((.7,-15,3.0,*(hx('#fff0d0')*4.0),9,0)); 
        for x in(-8.4,8.4):
            for y in(-6,0,5): lamps.append((x,y,3.2,*(hx(G1)*.55),4.5,0))
        L=lit(((-3,5,7),'#ffeede',1.05),((4,9,4),'#9cb8ff',.35+.95*flood*(door>.02)),((-5,-6,4),'#ffb0a0',.42)); A=np.concatenate([hx('#a0a8d0')*.62,hx('#8a7a80')*.42]).astype(F)
        if s in '37': L=lit(((3,-6,5),'#fff2de',1.75),((6,6,4),'#9cb8ff',.55+.9*flood),((-6,3,4),'#ff7a60',.75))
        if s in '56': L=lit(((-6,2,6),'#fff0dc',1.35),((3,8,4),'#9cb8ff',1.1),((2,-7,4),'#ff8a70',.7))
        if s=='9': L=lit(((4,7,8),'#c4d2ff',1.25),((-5,-3,5),'#ffd0b0',.5),((0,-6,3),'#ff9a80',.5))
        if s=='A': L=lit(((2,8,6),'#d4deff',1.25),((-6,5,3),'#a8bcff',.5),((0,-6,5),'#ffe0c0',.6)); lamps.append((-1.2,4.6,4.6,*(hx('#ffe6c0')*4.5),7,0))
    else: L=lit(((2,-5,4),'#ffe4d0',1.15),((-5,2,5),'#aebcff',.9+.25*math.sin(t*1.3)),((4,4,2),'#ff6a50',.35)); A=np.concatenate([hx('#7a88c8')*.55,hx('#a04a3c')*.45]).astype(F); lamps.append((0,-.9,1.0,*(red*(1.0 if s=='8' else 1.6*emg)),2.6,0))
    sm_f=[]      # flashes from shots
    blt=[]
    for t0,a,b,d in bolts(t):
        u=(t-t0)/d
        if 0<=u<1: p=a+(b-a)*u; blt.append((p,a+(b-a)*max(0,u-.10))); lamps.append((*p,*(hx(G1)*3.0),3.2,0))
        elif 1<=u<1+.28/d and s=='3': sm_f.append((b,(t-t0-d)/.28)); lamps.append((*b,*(hx(G1)*6*(1-(t-t0-d)/.28)),4,0))
    if s=='5' and FIRE<=t<FIRE+.12: lamps.append((-3.2,-5.0,1.7,*(hx(G1)*6),4,0))
    thr=0
    if s=='9': lamps.append((1.5,11.5,4.5,*(hx('#d0dcff')*7),11,0))
    if s=='9': u=t-18.0; thr=sm(u,0,.25)*.35+.65*sm(u,.6,.8); [lamps.append((*(MS@V3(x*K_,3.6*K_,.95*K_,1))[:3],*(hx('#ff9a30')*6*thr*(.85+.15*math.sin(t*60))),8,0)) for x in(-.62,.62)]
    # Flex's eyes go out
    if s in '8B': k=1. if s=='8' else 1-.93*sm(t,27.9,28.9)*1.0; bl_=1-.9*max(0,1-abs(t-27.05)/.10)-.9*max(0,1-abs(t-27.75)/.14); k*=max(.06,bl_) if s=='B' else 1; CWt[EYE_I,3:6]*=k; CWt[EYE_I,:3]*=.3+.7*k
    if s in '56' and t>=HIT: k=(.25 if (int(t*14)%3==0 and t<11.2) else 1.25 if t<HIT+.25 else .8); CWt[EYE_I,3:6]*=k
    if s=='C': return outro(t,fr)
    P,N=[np.ascontiguousarray(np.concatenate(q),F) for q in(Ps,Ns)]; Mi=np.concatenate(Ms).astype(np.int32); LA=np.array(sorted(lamps,key=lambda l:np.linalg.norm(np.array(l[:3])-cm[:3]-cm[9:12]*4))[:40],F).reshape(-1,8); lib.lamps(len(LA),pp(LA))
    w_,h_=W*SS,H*SS; out=np.empty((h_,w_,4),F); dp=np.empty((h_,w_),F); sc_=np.empty((h_,w_),F); foc3=cm[:3]+cm[9:12]*min(foc,9); ext=8. if s in '49' else 6.5 if s!='A' else 10.; ext=2.4 if s in '8B' else ext
    if s=='A': foc3=V3(-.5,5,2)
    lib.draw(len(Mi),pp(P),pp(N),pp(Mi),pp(np.zeros((len(P),9),F)),pp(np.zeros(len(P),np.int32)),pp(V3(9,0,0,0,0)),pp(np.ascontiguousarray(CWt)),pp(cm),w_,h_,pp(L),pp(A),cf(-999),2048,cf(ext),pp(foc3.astype(F)),pp(out),pp(dp),pp(sc_))
    o=cv2.resize(np.minimum(out,3),(W,H),interpolation=cv2.INTER_AREA); al=o[...,3:]; ds=np.ascontiguousarray(np.minimum(dp[::2,::2],dp[1::2,1::2])); c1=cm.copy(); c1[12:]/=SS; fo=c1[12]; bg=night(t,cm,oy=(t-25.2)*.5 if s=='B' else 0) if al.min()<1 else 0; f=bg*(1-al)+o[...,:3]
    if inside: hz=(1-np.exp(-np.minimum(ds,40)/46))[...,None]*al; f=f*(1-hz*.55)+hz*.55*(hx('#6a3a50')*.7*(.8+.2*al_p))      # a little haze
    # engines
    if thr>0:
        BA=np.zeros((H,W,1),F); sz=(.6+.4*thr)
        for x in(-.62,.62):
            e=(MS@V3(x*K_,2.72*K_,.95*K_,1))[:3]; d=nrm((MS[:3,:3]@V3(0,1,0))); v=np.empty((H,W),F); fx.beam(W,H,pp(c1),pp(e.astype(F)),pp(d.astype(F)),cf(.7+5.2*thr*thr),cf(.34*sz),cf(.20*sz),cf(t),pp(ds),pp(v)); st=lambda a,b:np.clip((v-a)/(b-a),0,1)[...,None]; A0,A1,A2,A3=st(0,.045),st(.20,.27),st(.42,.52),st(.62,.74); c=hx('#ff5208')*.9*(1-A1)+A1*hx('#ff9a12'); c=c*(1-A2)+A2*hx('#ffd04c')*1.12; c=c*(1-A3)+A3*hx('#fff6d2')*1.4; f=f*(1-A0)+c*A0; BA=np.maximum(BA,A0)
        g=cv2.resize(cv2.GaussianBlur(cv2.resize(BA[...,0],(W//4,H//4)),(0,0),14),(W,H))[...,None]; f=f+g*hx('#ff8a20')*.6
    # depth of field
    if ap>0:
        co=np.abs(1/np.maximum(ds,.3)-1/foc)*fo*.020*ap; co=np.where(ds>1e6,abs(1/foc)*fo*.020*ap,co); co=cv2.GaussianBlur(np.minimum(co,9).astype(F),(0,0),2.5); f=f.astype(F); b1=cv2.GaussianBlur(f,(0,0),1.8); hs_=cv2.resize(f,(W//2,H//2),interpolation=cv2.INTER_AREA); b2=cv2.resize(cv2.GaussianBlur(hs_,(0,0),2.4),(W,H)); k1=np.clip(co/1.8,0,1)[...,None]; k2=np.clip((co-1.8)/3.2,0,1)[...,None]; f=(f*(1-k1)+b1*k1)*(1-k2)+b2*k2
    # gems shine
    for q,k,i in gems:
        x,y,z=proj(cm,q)
        if z>.4 and 0<=x<W and 0<=y<H and ds[int(y),int(x)]>z-.4: r_=min(75,fo/z*k*2.6); x0,x1,y0,y1=[int(v) for v in(max(0,x-r_*2.4),min(W,x+r_*2.4),max(0,y-r_*2.4),min(H,y+r_*2.4))]; dd=(XX[y0:y1,x0:x1]-x)**2+(YY[y0:y1,x0:x1]-y)**2; f[y0:y1,x0:x1]+=np.exp(-dd/(r_*r_)*1.0)[...,None]*hx(LCOL[i])*.62
    # shots
    L_=np.zeros((H,W),F)
    def vis(p,x,y,z,m=.25): xi,yi=int(x),int(y); return not(0<=xi<W and 0<=yi<H) or ds[yi,xi]>z-m
    for p,q in blt:
        x,y,z=proj(cm,p); x1,y1,z1=proj(cm,q)
        if z>.5 and z1>.5 and vis(p,x,y,z): cv2.line(L_,(int(x*16),int(y*16)),(int(x1*16),int(y1*16)),1.,max(2,int(min(22,fo/z*.09))),cv2.LINE_AA,4)
    q=np.random.default_rng(fr)
    for p,u in sm_f:
        x,y,z=proj(cm,p); S_=fo/z
        for _ in range(16): a=q.uniform(0,6.28); r0=S_*(.08+.7*u*q.random()); cv2.line(L_,(int(x+math.cos(a)*r0),int(y+math.sin(a)*r0)),(int(x+math.cos(a)*(r0+S_*.16*(1-u))),int(y+math.sin(a)*(r0+S_*.16*(1-u)))),float(1-u),3,cv2.LINE_AA)
    if s=='5' and FIRE<=t<HIT: # the dart: time slows
        u=(t-FIRE)/(HIT-FIRE); a=V3(-3.15,-4.95,1.55); b=STAND+V3(-.2,-.2,.55); p=a+(b-a)*u; x,y,z=proj(cm,p); x1,y1,_=proj(cm,a+(b-a)*max(0,u-.35)); cv2.line(L_,(int(x*16),int(y*16)),(int(x1*16),int(y1*16)),1.,7,cv2.LINE_AA,4)
        if u<.35: x,y,z=proj(cm,a); [cv2.line(L_,(int(x),int(y)),(int(x+math.cos(k*.785+.3)*60*(1-u*2)),int(y+math.sin(k*.785+.3)*60*(1-u*2))),1.,5,cv2.LINE_AA) for k in range(8)]
    if s in '56' and HIT<=t<12.6 and fmp is not None:      # the poison crawls up him
        q9=np.random.default_rng(fr//2+77); k9=(1-sm(t,11.2,12.6)); Xc=fmp[1]@fmp[2][1]; Xl=fmp[1]@fmp[2][0]; a9=(Xl@V3(0,0,0,1))[:3]; b9=(Xc@V3(0,.25,0,1))[:3]; up9=sm(t,HIT,HIT+.9)
        for _ in range(9): p9=a9+(b9-a9)*q9.random()*(.25+.85*up9)+q9.normal(0,.16,3); r9=p9+q9.normal(0,.20,3); x,y,z=proj(cm,p9); x1,y1,z1=proj(cm,r9); bolt2(L_,(x,y),(x1,y1),q9,max(2,fo/z*.012),.22,6,float(k9*q9.uniform(.5,1)),.3)
    if s in '56' and t>=HIT and fmp is not None and t<12.0:      # stuck in his leg
        Xs=fmp[1]@fmp[2][0]; p=(Xs@V3(0,-.02,-.0,1))[:3]+V3(-.10,.02,.0); q2=p+V3(-.17,.10,.07); x,y,z=proj(cm,p); x1,y1,z1=proj(cm,q2); pu=.75+.25*math.sin(t*14)
        cv2.line(L_,(int(x*16),int(y*16)),(int(x1*16),int(y1*16)),float(pu),max(3,int(fo/z*.035)),cv2.LINE_AA,4)
        if t<HIT+.35: u=(t-HIT)/.35; [cv2.line(L_,(int(x+math.cos(a)*fo/z*.7*u),int(y+math.sin(a)*fo/z*.7*u)),(int(x+math.cos(a)*fo/z*(.7*u+.18*(1-u))),int(y+math.sin(a)*fo/z*(.7*u+.18*(1-u)))),float(1-u),4,cv2.LINE_AA) for a in q.uniform(0,6.28,14)]
    if L_.max()>0: f=f+bolt3(L_,hx(G1))
    # wind and dust when the door opens, and when he launches
    k=(sm(t,7.4,8.2)*(1-sm(t,8.8,9))*(s=='4'))+(sm(t,18.5,18.8) if s=='9' else 0)
    if k>0:
        L_=np.zeros((H,W),F); vx,vy,_=proj(cm,cm[:3]+cm[9:12]*50)
        for _ in range(46): a=q.uniform(0,6.28); r0=q.uniform(.15,.9)*H; ln=.10*r0; cv2.line(L_,(int(vx+math.cos(a)*r0),int(vy+math.sin(a)*r0)),(int(vx+math.cos(a)*(r0+ln)),int(vy+math.sin(a)*(r0+ln))),float(q.uniform(.05,.22)*k),1,cv2.LINE_AA)
        f=f+L_[...,None]*hx('#dfe6ff')
    if s=='5' and HIT<=t<HIT+.12: f=f+(1-(t-HIT)/.12)*.35*hx(G1)
    if s=='A' and t>24.6: pass
    if s=='B': v=sm(t,27.9,29.2); d=np.hypot((XX-W/2)/W,(YY-H/2)/H)[...,None]; f=f*(1-v*np.clip(.35+d*1.6,0,1))      # the edges close in as he falls asleep
    return post(f,t,fr)
def post(f,t,fr):
    s=cv2.resize(np.minimum(f,2.2)*np.clip((f.max(2,keepdims=True)-.92)/.5,0,1),(W//4,H//4),interpolation=cv2.INTER_AREA); f=f+sum(cv2.resize(cv2.GaussianBlur(s,(0,0),k),(W,H))*w for k,w in((1.6,.22),(5,.18),(15,.15))); d=np.hypot((XX-W/2)/W,(YY-H/2)/H)[...,None]; f=f*(1-.35*np.clip(d-.35,0,1)*1.8)
    if t<.35: f=f*sm(t,0,.35)
    if t>END-.9: f=f*(1-sm(t,END-.9,END-.1))
    f=np.clip(f*1.12,0,None); f=np.where(f>.8,.8+.2*np.tanh((f-.8)/.45),f); im=(np.clip(f,0,1)**(1/2.2)*255+np.random.default_rng(fr).random((H,W,1))).clip(0,255).astype(np.uint8); return subtitle(im,t)
def outro(t,fr):
    """outside: the little ship drifts away from the great dark one, then its nose drops toward the clouds"""
    u=t-29.2; cm=cam((0,-19+1.5*u,0),(0,0,.1),32,0,fr); f=night(t,cm,oy=.05*u); P=[];N=[];Mi=[]
    sk=sm(u,1.0,2.8); p=V3(-1.4+1.15*u,0,1.6-.12*u-2.4*sk*sk); M=Mx(RZ(90-0)@np.eye(3,dtype=F),p); R=RY(6+44*sk)@RZ(90)@RY(10*math.sin(u*2.0)+20*sk)
    for n in('ship','hood'): a,b,m=st_[n]; P.append((a@(R.T*1.0)+p).reshape(-1,9)); N.append((b@R.T).reshape(-1,9)); Mi.append(m)
    MS2=RX(-16)@RZ(30+u*5); P.append((GSH[0]@(MS2.T*2.5)+V3(-17-1.5*u,98,40+.6*u)).reshape(-1,9)); N.append((GSH[1]@MS2.T).reshape(-1,9)); Mi.append(GSH[2])
    P,N=[np.ascontiguousarray(np.concatenate(q),F) for q in(P,N)]; Mi=np.concatenate(Mi).astype(np.int32); bk=math.sin(t*9)>0; LA=np.array([[*(p+V3(0,-2,1.5)),*(hx('#ff2a1c')*(3 if bk else .3)),6,0]],F); lib.lamps(1,pp(LA)); w_,h_=W*SS,H*SS; out=np.empty((h_,w_,4),F); dp=np.empty((h_,w_),F); sc_=np.empty((h_,w_),F)
    lib.draw(len(Mi),pp(P),pp(N),pp(Mi),pp(np.zeros((len(P),9),F)),pp(np.zeros(len(P),np.int32)),pp(V3(9,0,0,0,0)),pp(np.ascontiguousarray(CW)),pp(cm),w_,h_,pp(lit(((-4,-4,6),'#d8e2ff',1.6),((5,2,2),'#8fa4ff',.9),((0,-6,-3),'#5a6ad0',.3))),pp(np.concatenate([hx('#7a86c8')*.45,hx('#4a4a90')*.4]).astype(F)),cf(-999),2048,cf(4.),pp(p.astype(F)),pp(out),pp(dp),pp(sc_)); o=cv2.resize(np.minimum(out,3),(W,H),interpolation=cv2.INTER_AREA); f=f*(1-o[...,3:])+o[...,:3]
    c1=cm.copy(); c1[12:]/=SS; ds=np.ascontiguousarray(np.minimum(dp[::2,::2],dp[1::2,1::2])); q=np.random.default_rng(int(t*9)); on=q.random()>.35+.5*sk; BA=np.zeros((H,W,1),F)
    for x_ in(-.62,.62):
        if not on: break
        e=(R@V3(x_,2.72,.95)+p); d=nrm(R@V3(0,1,0)); v=np.empty((H,W),F); fx.beam(W,H,pp(c1),pp(e.astype(F)),pp(d.astype(F)),cf(.5+1.6*q.random()*(1-.6*sk)),cf(.28),cf(.14),cf(t),pp(ds),pp(v)); st=lambda a,b:np.clip((v-a)/(b-a),0,1)[...,None]; A0,A1,A2=st(0,.045),st(.2,.27),st(.42,.52); c=hx('#ff5208')*.9*(1-A1)+A1*hx('#ff9a12'); c=c*(1-A2)+A2*hx('#ffd04c')*1.2; f=f*(1-A0)+c*A0; BA=np.maximum(BA,A0)
    f=f+cv2.GaussianBlur(BA[...,0],(0,0),18)[...,None]*hx('#ff8a20')*.8
    r7=np.random.default_rng(12); SM=np.zeros((H,W),F)      # smoke he leaves behind
    for i in range(26): a7=i/26; x,y,z=proj(cm,p-V3(1.6+7*a7,0,-.5-.9*a7*(1-sk)-3.2*a7*sk)+r7.normal(0,.10+.35*a7,3)); cv2.circle(SM,(int(x),int(y)),int(6+26*a7),float(.16*(1-a7)),-1,cv2.LINE_AA)
    f=f*(1-cv2.GaussianBlur(SM,(0,0),9)[...,None])+hx('#6a78b8')*.8*cv2.GaussianBlur(SM,(0,0),9)[...,None]
    x,y,z=proj(cm,p+V3(0,0,1.9)); L_=np.zeros((H,W),F); cv2.circle(L_,(int(x),int(y)),6,1. if bk else .1,-1,cv2.LINE_AA); f=f+glow(L_,hx('#ff2a1c'),1.,((4,1.5),(14,1.2),(40,.8)))
    L_=np.zeros((H,W),F); r=np.random.default_rng(3)
    for k in range(40): a=(r.random()+u*(.35+.5*sk)*r.uniform(.6,1.4))%1; x0,ln=r.uniform(0,W),r.uniform(20,90)*(.3+sk); y0=H*(1.1-1.2*a); cv2.line(L_,(int(x0),int(y0)),(int(x0-ln*.4),int(y0-ln)),float(.18*(.2+sk)),1,cv2.LINE_AA)
    return post(f+L_[...,None]*hx('#cfd8ff'),t,fr)
if __name__=='__main__':
    if sys.argv[1]=='still': I=[cv2.resize(frame(round(float(k)*FPS)),(432,540),interpolation=cv2.INTER_AREA) for k in sys.argv[2].split(',')]; n=6; I+=[I[0]*0]*(-len(I)%n); cv2.imwrite('/tmp/gr/st/m.jpg',np.vstack([np.hstack(I[k:k+n]) for k in range(0,len(I),n)])[...,::-1])
    elif sys.argv[1]=='one': cv2.imwrite(sys.argv[3],frame(round(float(sys.argv[2])*FPS))[...,::-1])
    else:
        a,b,o=int(sys.argv[2]),int(sys.argv[3]),sys.argv[4]; cv2.setNumThreads(1); p=subprocess.Popen(f'ffmpeg -y -v error -f rawvideo -pix_fmt rgb24 -s {W}x{H} -r {FPS} -i - -c:v libx264 -preset medium -crf 18 -pix_fmt yuv420p -threads 1 tmp_{o}'.split(),stdin=subprocess.PIPE); [p.stdin.write(frame(i).tobytes()) for i in range(a,b)]; p.stdin.close(); assert p.wait()==0; os.rename('tmp_'+o,o)
