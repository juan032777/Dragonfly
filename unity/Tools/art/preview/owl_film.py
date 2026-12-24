# python3 film.py still shot:frame,...  |  film.py seg first last out.mp4
import numpy as np,cv2,json,ctypes,math,sys,subprocess,os
W,H,FPS,SS=864,1080,24,2; lib=ctypes.CDLL('/tmp/gr/rs/r.so'); J=json.load(open('/tmp/gr/rs/col.json')); hx=lambda h:np.array([((int(h[i:i+2],16)/255+.055)/1.055)**2.4 for i in(1,3,5)],np.float32); F=np.float32
uu=lambda x,y,z:np.array([-x,-z,y],F); D={}
def data(s):
    if s not in D: z=np.load(f'/tmp/gr/rs/{s}.npz'); D[s]={k:z[k] for k in z.files}
    return D[s]
CL=data('clamp')
def mats(names,mood):
    o=[]
    for n in names:
        c=hx(J['COL'].get(n,'#808080')); e=np.zeros(3,F); g=J['GLOW'].get(n); 
        if g: e=hx(g[0])*g[1]*.55
        if mood and n in J['MOOD'][mood]: q=J['MOOD'][mood][n]; c=hx(q[0]); e=hx(q[1])*q[2]*(.55 if n!='eye' else .4)
        o.append([*c,*e,{'eye':.22,'opupil':.12,'owhite':.3,'beak':.35,'claw':.4,'cm1':.6,'cm2':.4}.get(n,0),0])
    return np.array(o,F)
def cam(a,b,l): e=uu(*a); f=uu(*b)-e; f/=np.linalg.norm(f); r=np.cross(f,[0,0,1]); r/=np.linalg.norm(r); u=np.cross(r,f); return np.array([*e,*r,*u,*f,l/36*H*SS,W*SS/2,H*SS/2],F)
def lit(*L):
    o=[]
    for d,c,k in L: v=uu(*d); v/=np.linalg.norm(v); o+=[*v,*(hx(c)*k)]
    return np.array(o,F)
pp=lambda a:a.ctypes.data_as(ctypes.c_void_p)
def render(P,N,M,C,cm,Ls,A,floor,ctr,ext=16):
    w,h=W*SS,H*SS; out=np.empty((h,w,4),F); dp=np.empty((h,w),F); sh=np.empty((h,w),F); P=np.ascontiguousarray(P,F); N=np.ascontiguousarray(N,F); M=np.ascontiguousarray(M,np.int32); A=np.concatenate(A).astype(F); ctr=np.asarray(ctr,F)
    lib.draw(len(M),pp(P),pp(N),pp(M),pp(C),pp(cm),w,h,pp(Ls),pp(A),ctypes.c_float(floor),2048,ctypes.c_float(ext),pp(ctr),pp(out),pp(dp),pp(sh)); return cv2.resize(np.minimum(out,3),(W,H),interpolation=cv2.INTER_AREA),cv2.resize(sh,(W,H),interpolation=cv2.INTER_AREA)
def geo(s,j,yaw=0,k=1,at=(0,0,0)):
    d=data(s); a=math.radians(yaw); R=np.array([[math.cos(a),-math.sin(a),0],[math.sin(a),math.cos(a),0],[0,0,1]],F); V=d['V'][j]@R.T*k+uu(*at); N=d['N'][j].astype(F)@R.T; return V[d['tv']].reshape(-1,3,3),N[d['tl']].reshape(-1,3,3),d['mi']
def star_sky(top,mid,lo,seed=3,off=0):
    yy=np.linspace(0,1,H,dtype=F)[:,None,None]; t=np.clip(yy*2,0,1); a=hx(top)*(1-t)+hx(mid)*t; u=np.clip((yy-.45)/.55,0,1); a=np.broadcast_to(a*(1-u)+hx(lo)*u,(H,W,3)).copy(); r=np.random.default_rng(seed)
    for _ in range(140): x,y=r.integers(3,W-3),3+int(r.random()*H*.6); a[y-1:y+2,x-1:x+2]+=np.float32([[.08,.3,.08],[.3,1,.3],[.08,.3,.08]])[...,None]*r.uniform(.25,.9)
    return a
PL={}
def plate(n):
    if n not in PL: i=cv2.cvtColor(cv2.imread(f'/tmp/gr/pl_{n}.png',-1),cv2.COLOR_BGRA2RGBA).astype(F)/255; a=i[...,3:]; s=star_sky(*(('#0a1030','#2a2f70','#6a6ab0') if n=='dark' else ('#160c30','#4a2560','#c0607a'))); PL[n]=s*(1-a)+i[...,:3]**2.2*a
    return PL[n]
def cloud(seed,scale):
    r=np.random.default_rng(seed); n=np.zeros((H,W*2),F)
    for o,a in((1,1),(2,.5),(4,.25),(8,.12)): q=r.random((max(3,int(5*o)),max(4,int(7*o*scale)))).astype(F); q[:,-1]=q[:,0]; n+=cv2.resize(q,(W*2,H),interpolation=cv2.INTER_CUBIC)*a
    return np.clip((n/1.87-.47)*3.2,0,1)
CD=None; YX=None; CV_=None
sm=lambda t:(lambda t:t*t*(3-2*t))(max(0,min(1,t)))
def shot(s,j):
    global CD,YX,CV_
    n=len(data(s)['V']); u=j/(n-1); t=j/FPS
    if s in('dark','calm'):
        md='wrong' if s=='dark' else 'free'; at=(.4 if s=='dark' else .3,.05,-1.0); P,N,M=geo(s,j,180-4 if s=='dark' else 180+6,1.12,at); C=mats(data(s)['names'],md)
        if s=='dark':
            bob=.04*math.sin(t*2); a=math.radians(30); P2=CL['P']*1.15+uu(1.9,1.0+bob,-5.4); P=np.concatenate([P,P2]); N=np.concatenate([N,CL['N']]); M=np.concatenate([M,CL['mi']+len(C)]); C=np.concatenate([C,mats(CL['names'],None)])
            Ls=lit(((-24,30,-26),'#c4d2ff',1.75),((24,18,-10),'#c79bff',.55),((3,-1.5,-9),'#ff5a3a',.16)); A=(hx('#5f74c0')*.62,hx('#4a5a55')*.42); cm=cam((-2.6,2.4,-25.5),(.2,6.9,0),28)
        else: Ls=lit(((-16,18,-24),'#ffe2c4',1.45),((14,10,-14),'#c8b4ff',.6),((0,6,14),'#ff8a35',1.0)); A=(hx('#8a78a8')*.50,hx('#7a4a38')*.5); cm=cam((-1.5,2.4,-21.5),(.1,6.9,0),30)
        o,sh=render(P,N,M,C,cm,Ls,A,.10,uu(at[0],6,at[2])); bg=plate(s); a=o[...,3:]; f=bg*(1-a)*np.where(a>.99,1,(.30+.70*sh[...,None]))+o[...,:3]
        if s=='dark':
            k=1-.90*(1-sm((j-34)/9)) if j<44 else 1; glow=np.zeros_like(f); em=(o[...,0]>1.35*np.maximum(o[...,1],o[...,2])+.12)[...,None]*a; f=f*(k+(1-k)*np.clip(cv2.GaussianBlur(em.astype(F),(0,0),1.2),0,1).reshape(H,W,1)*.95)
            if j>=82 and j<128: feathers(f,j-82-14,cm)
            if 142<=j<156: q=(j-146)
        z=1+.03*u; sx=sy=0
        if s=='dark':
            if 46<=j<76: q=min(1,(j-46)/8)*max(0,1-(j-46)/30); sx,sy=5*q*math.sin(j*2.9),5*q*math.cos(j*2.3)
            if j>=145: q=math.exp(-(j-145)*.28); sx,sy=5*q*math.sin(j*3),16*q*math.cos(j*2.6)
        f=cv2.warpAffine(f,F([[z,0,W/2*(1-z)+sx],[0,z,H/2*(1-z)+sy]]),(W,H),borderMode=cv2.BORDER_REPLICATE)
    else:
        if CD is None: CD=[cloud(1,1.0),cloud(7,1.4)]; CV_=[np.concatenate([c,c[::-1]]) for c in CD]; YX=np.mgrid[:H,:W].astype(F)
        P,N,M=geo(s,j); C=mats(data(s)['names'],'wrong'); dv=s=='dive'; fall=dv and j>=26; bg=star_sky('#0a1236','#2c3a86','#7a6cb8').copy(); mxx,myy=(610,300) if not dv else (240,260); d=np.hypot(YX[1]-mxx,YX[0]-myy); disc=np.clip((112-d)/1.6+.5,0,1)[...,None]; bg=bg*(1-disc)+disc*hx('#fff0cc')*.98+(np.exp(-np.maximum(d-112,0)/90)*.34)[...,None]*hx('#ffdca0')*(1-disc)
        for i,(c,sp,op) in enumerate(zip(CD,(3.2,7.5),(.42,.5))):
            if dv: v=int(j*(26 if j<26 else 16)*(1+i)); m=np.roll(CV_[i],-v,0)[:H,:W]
            else: m=np.roll(c,int(-j*sp),1)[:,:W]
            m=(m*op*(np.clip((YX[0]/H-.30)*1.9,0,1) if not dv else .8))[...,None]; bg=bg*(1-m)+m*(hx('#8f8ad0') if i==0 else hx('#c0a8dc'))*.62
        if not dv: a_=math.radians(38-88*sm(u)); r=27-3.5*math.sin(u*math.pi); cm=cam((math.sin(a_)*-r,4.6-7.5*math.sin(u*math.pi*1.15)+2*u,-math.cos(a_)*r*-1),(0,4.9,1.0),39)
        else: cm=cam((-10,15,-17),(0,4.6,.8),37) if not fall else cam((-9,10,22),(0,5.4,0),32)
        Ls=lit(((-10,22,14) if not dv else (-14,22,-10),'#e4e6ff',1.9),((18,4,16),'#ff9ad0',.40),((-6,-14,12),'#7fa0ff',.55)); A=(hx('#6f80d0')*.72,hx('#5a5aa0')*.62); o,sh=render(P,N,M,C,cm,Ls,A,-999,(0,0,5)); a=o[...,3:]; f=bg*(1-a)+o[...,:3]
        if dv:
            r=np.random.default_rng(j); L_=np.zeros((H,W),F)
            for _ in range(26): x=int(r.integers(0,W)); y=int(r.integers(0,H)); q=int(r.integers(60,190)); cv2.line(L_,(x,y),(x+(0 if fall else 0),y+q),float(r.uniform(.1,.4)),1,cv2.LINE_AA)
            f+=L_[...,None]*.5
    mxv=f.max(2,keepdims=True); br=np.minimum(f,2)*np.clip((mxv-.55)/.5,0,1); sml=cv2.resize(br,(W//4,H//4),interpolation=cv2.INTER_AREA); f=f+sum(cv2.resize(cv2.GaussianBlur(sml,(0,0),q),(W,H))*w for q,w in((1.6,.22),(5,.20),(14,.16))); return f
FE=None
def feathers(f,k,cm):
    """The feathers she throws: from her wings towards us."""
    if k<0 or k>24: return
    r=np.random.default_rng(12); e,R_,U,Fw=cm[:3],cm[3:6],cm[6:9],cm[9:12]; fo=cm[12]/SS
    for i in range(12):
        s=-1 if i%2 else 1; a=uu(s*r.uniform(2.5,8.5),r.uniform(3.5,8.5),-3); b=uu(s*r.uniform(-1.5,6.5)-1.5,.15 if i%3 else r.uniform(2,4),r.uniform(-17,-9) if i%3 else -30); u=min(1,(k-r.uniform(0,4))/8)
        if u<=0: continue
        if u>=1 and not i%3: continue
        p=a+(b-a)*u; d=(b-a); d=d/np.linalg.norm(d); L_=.85; pts=[]
        for q,w in((-1,0),(-.3,.17),(.5,.19),(1,0),(.5,-.19),(-.3,-.17)):
            side=np.cross(d,[0,0,1]); side/=np.linalg.norm(side)+1e-6; v=p+d*q*L_+side*w*1.2-e+ (np.array([0,0,.55]) if u>=1 else 0); z=v@Fw
            if z<1: break
            pts.append([W/2+fo*(v@R_)/z,H/2-fo*(v@U)/z])
        if len(pts)==6: q=np.round(np.array(pts)*16).astype(np.int32); lay=np.zeros((H,W),np.uint8); cv2.fillPoly(lay,[q],255,cv2.LINE_AA,4); m=(lay.astype(F)/255)[...,None]; f[:]=f*(1-m)+m*np.array([.62,.36,.16],F)*(1.0 if i%2 else .75); m2=np.zeros((H,W),np.uint8); cv2.line(m2,tuple(q[0]),tuple(q[3]),255,1,cv2.LINE_AA,4); f+=(m2.astype(F)/255)[...,None]*np.array([.9,.45,.2],F)*.7
TL=[('dark',j) for j in range(162)]+[('fly',j) for j in range(84)]+[('dive',j) for j in range(60)]+[('calm',j) for j in range(76)]
def out(i):
    s,j=TL[i]; f=shot(s,j); n=sum(1 for q in TL if q[0]==s); k=1
    if s=='dark' and j>=156: f=f*(1-(j-156)/6*.85)
    if s=='fly' and j<4: f=f*(.3+j*.17)
    if s=='dive' and j>=52: f=f*(1-(j-52)/8)
    if s=='calm': f=f*min(1,j/9)*min(1,(n-1-j)/12)
    if s=='dark' and j<5: f=f*(j/5)
    if s=='dive' and 24<=j<28: f=f+(1-abs(j-26)/2.5)*.10
    return (np.clip(f,0,1)**(1/2.2)*255+np.random.default_rng(i).random((H,W,1))).astype(np.uint8)
if __name__=='__main__':
    if sys.argv[1]=='still':
        import time; T=[int(x) for x in sys.argv[2].split(',')]; t0=time.time(); I=[cv2.resize(out(i),(384,480),interpolation=cv2.INTER_AREA) for i in T]; print((time.time()-t0)/len(T),'s'); n=6; I+=[I[0]*0]*(-len(I)%n); cv2.imwrite('/tmp/gr/m.jpg',np.vstack([np.hstack(I[k:k+n]) for k in range(0,len(I),n)])[...,::-1])
    else:
        a,b,o=int(sys.argv[2]),int(sys.argv[3]),sys.argv[4]; cv2.setNumThreads(1); p=subprocess.Popen(f'ffmpeg -y -v error -f rawvideo -pix_fmt rgb24 -s {W}x{H} -r {FPS} -i - -c:v libx264 -preset medium -crf 19 -pix_fmt yuv420p -threads 1 tmp_{o}'.split(),stdin=subprocess.PIPE)
        for i in range(a,min(b,len(TL))): p.stdin.write(out(i).tobytes())
        p.stdin.close(); assert p.wait()==0; os.rename('tmp_'+o,o)
