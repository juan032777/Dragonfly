# python3 anim.py still t1,t2,..   |   python3 anim.py seg first last out.mp4      (30 fps, 1080x1920)
import cv2,numpy as np,sys,re,subprocess,math
from scipy.spatial import cKDTree
cv2.setNumThreads(1 if sys.argv[1]=='seg' else 2); W,H,FPS,END=1080,1920,30,7.0; CW,CH,Y0=1080,1220,350; K=212.2/200
px=lambda x,y:(540+(x-504)*K,Y0+610-((531-y)/200+.15)*212.2)
HIT,T={ },dict(fire=(.45,1.25),water=(1.15,1.85),leaf=(1.75,2.45),air=(2.45,3.2)); THIT=3.75; ROCK=(2.32,2.46,2.60)
def E3(x): x=min(1,max(0,x)); return 1-(1-x)**3
def IO(x): x=min(1,max(0,x)); return x*x*(3-2*x)
def BK(x,s=1.7): x=min(1,max(0,x))-1; return x*x*((s+1)*x+s)+1
def load(n):
    i=cv2.imread(f'L_{n}.png',-1).astype(np.float32)/255; i[...,:3]*=i[...,3:]; return i
def crop(i,pad=30):
    ys,xs=np.where(i[...,3]>.01); a,b,c,d=max(0,ys.min()-pad),min(CH,ys.max()+pad),max(0,xs.min()-pad),min(CW,xs.max()+pad); return i[a:b,c:d].copy(),c,a+Y0
LINE=dict(fire=[(272,517),(210,440),(168,370),(190,290),(260,235),(340,230),(430,185),(500,140),(532,90),(505,32)],water=[(560,180),(640,185),(720,220),(800,285),(860,360),(905,430),(921,490)],leaf=[(576,826),(610,740),(680,660),(760,600),(825,530),(842,460),(810,393)],
 air=[(95,480),(130,560),(200,650),(290,720),(390,760),(480,750),(525,690),(500,640),(440,615),(370,620),(345,655),(375,690),(410,665),(390,650)])
HOT=dict(fire=(.25,.75,1.0),water=(1,.85,.45),leaf=(.35,1,.75),air=(1,.95,.85))      # BGR
L={}
def resample(P,n=240):
    P=np.array([px(*p) for p in P]); d=np.r_[0,np.cumsum(np.hypot(*np.diff(P,axis=0).T))]; s=np.linspace(0,d[-1],n); Q=np.c_[np.interp(s,d,P[:,0]),np.interp(s,d,P[:,1])]; 
    for _ in range(3): Q[4:-4]=np.stack([np.convolve(Q[:,k],np.ones(9)/9,'valid') for k in(0,1)],1)
    return Q
for k in LINE:
    i,x,y=crop(load(k)); C=resample(LINE[k]); yy,xx=np.mgrid[:i.shape[0]:4,:i.shape[1]:4]; _,j=cKDTree(C).query(np.c_[xx.ravel()+x,yy.ravel()+y]); u=cv2.GaussianBlur((j/239).reshape(xx.shape).astype(np.float32),(0,0),3); L[k]=dict(i=i,x=x,y=y,C=C,u=cv2.resize(u,(i.shape[1],i.shape[0])),yy=np.mgrid[:i.shape[0],:i.shape[1]].astype(np.float32))
for k,o in L.items():      # a ragged, tongue-like edge while it grows
    h,w=o['u'].shape; r=np.random.default_rng(len(k)+3); q=lambda n:cv2.resize(r.normal(0,1,(max(3,h//n),max(3,w//n))).astype(np.float32),(w,h),interpolation=cv2.INTER_CUBIC); o['un']=np.clip(o['u']+(.030*q(46)+.014*q(16))*dict(fire=1.5,water=1.1,leaf=.35,air=1.0)[k],0,1.02).astype(np.float32)
rk,rx,ry=crop(load('rock')); n,lab=cv2.connectedComponents((cv2.erode((rk[...,3]>.6).astype(np.uint8),np.ones((9,9)))).astype(np.uint8)); xs=np.arange(rk.shape[1])+rx; cut=[px(712,0)[0],px(838,0)[0]]; RK=[]
yyr,xxr=np.mgrid[:rk.shape[0],:rk.shape[1]]; U=(xxr+rx-540)/K+504; Vv=531-(960-(yyr+ry))/K+0; Vv=531+((yyr+ry-Y0-610)/212.2+.15)*0+ (yyr+ry-px(0,531)[1])/K
D1=((U-702)-(Vv-797)*.95)*K; D2=((U-808)-(Vv-768)*1.7)*K
for m in(1-np.clip(D1/2+.5,0,1),np.clip(D1/2+.5,0,1)*(1-np.clip(D2/2+.5,0,1)),np.clip(D2/2+.5,0,1)): RK.append(rk*m[...,None].astype(np.float32))
e4,ex,ey=crop(load('e4'),60); lb,lx,ly=crop(load('labs'),20); n,lab=cv2.connectedComponents((lb[...,3]>.02).astype(np.uint8)); LT=sorted([(np.where((lab==j).any(0))[0].min(),j) for j in range(1,n) if (lab==j).sum()>500]); LT=[lb*(lab==j)[...,None] for _,j in LT]; assert len(LT)==4
BL=load('balls'); balls=[]; src=open('logo3d.py').read()
for grp,(q,ts) in zip(re.findall(r'for x,y,r in \((\(.*?\))\): ball',src),((.7,'water'),(.7,'fire'),(.7,'air'),(.7,'leaf'))):
    for x,y,r in eval('['+grp+']'):
        z=.18; f=16/(16-z); X,Y=px(x,y); X=540+(X-540)*f; Y=960+(Y-960)*f; j=np.argmin(np.hypot(*(L[ts]['C']-(X,Y)).T))/239; a,b=T[ts]; balls.append((X,Y,r*K*f,a+(b-a)*(.15+.85*j)+.05,ts))
NY=[cv2.imread(f'N{i}.png',-1).astype(np.float32)/255 for i in range(8)]
for i in NY: i[...,:3]*=i[...,3:]
def spr(r):
    n=int(r*3)*2+1; g=np.mgrid[:n,:n]-n//2; d=np.hypot(*g)/r; return (np.exp(-d*d*1.6)+.25*np.exp(-d*d*.35)).astype(np.float32)
SP={}
def dot(buf,x,y,r,col):
    r=max(.8,round(r*2)/2); 
    if r not in SP: SP[r]=spr(r)
    s=SP[r]; n=s.shape[0]//2; x,y=int(round(x)),int(round(y)); a,b,c,d=max(0,y-n),min(H,y+n+1),max(0,x-n),min(W,x+n+1)
    if a>=b or c>=d: return
    buf[a:b,c:d]+=s[a-y+n:b-y+n,c-x+n:d-x+n,None]*np.float32(col)
R=np.random.default_rng(5); PT=[]      # born, life, x, y, vx, vy, drag, gravity, radius, colour
def add(t,l,x,y,vx,vy,k,g,r,c): PT.append((t,l,x,y,vx,vy,k,g,r,c))
CC=dict(fire=[(.05,.30,1),(.10,.55,1),(.35,.85,1)],water=[(1,.55,.12),(1,.8,.35),(1,.95,.7)],leaf=[(.1,.9,.45),(.25,1,.8)],air=[(1,.9,.8),(1,.75,.5)])
for k,n in(('fire',190),('water',150),('leaf',90),('air',130)):
    a,b=T[k]; C=L[k]['C']
    for _ in range(n):
        s=R.random(); i=int(IO(s)*236)+1; d=C[min(239,i+2)]-C[i-1]; d/=np.hypot(*d)+1e-6; v=R.uniform(60,420); th=R.normal(0,.9); ca,sa=math.cos(th),math.sin(th); add(a+(b-a)*s,R.uniform(.35,1.1),*(C[i]+R.normal(0,16,2)),(d[0]*ca-d[1]*sa)*v,(d[0]*sa+d[1]*ca)*v,3.2,{'fire':-160,'water':420,'leaf':130,'air':0}[k],R.uniform(1.2,3.6),CC[k][R.integers(len(CC[k]))])
for j in range(26): a=R.uniform(0,6.28); add(R.uniform(.05,.45),.5,*(L['fire']['C'][0]+R.normal(0,3,2)),math.cos(a)*R.uniform(30,190),math.sin(a)*R.uniform(30,190)-60,3,120,R.uniform(1,2.4),CC['fire'][R.integers(3)])
RC=[(625+45,835),(770,830),(880,790)]
for t,(x,y) in zip(ROCK,RC):
    X,Y=px(x,y)
    for _ in range(26): add(t,R.uniform(.3,.8),X+R.normal(0,35),Y+R.normal(0,5),R.normal(0,170),-R.uniform(30,230),3,520,R.uniform(1,3),(.25,.42,.62))
cx,cy=px(526,426)
for _ in range(210): a=R.uniform(0,6.28); v=R.uniform(180,1350); add(THIT,R.uniform(.35,1.25),cx+math.cos(a)*60,cy+math.sin(a)*40,math.cos(a)*v,math.sin(a)*v*.9,3.4,60,R.uniform(1.1,3.6),[CC['fire'][2],CC['water'][1],CC['leaf'][1],(1,1,1)][R.integers(4)])
NP=np.array([(-190,1330),(60,1500),(420,1600),(770,1540),(915,1260),(920,900),(925,480),(985,-190)],float); NT=(5.0,6.05)
def cat(P,u):
    u=min(.9999,max(0,u))*(len(P)-1); i=int(u); f=u-i; p=[P[min(len(P)-1,max(0,i+j))] for j in(-1,0,1,2)]; return .5*((2*p[1])+(-p[0]+p[2])*f+(2*p[0]-5*p[1]+4*p[2]-p[3])*f*f+(-p[0]+3*p[1]-3*p[2]+p[3])*f**3)
for j in range(230): s=R.random(); p=cat(NP,s); q=cat(NP,min(1,s+.01))-p; add(NT[0]+s*(NT[1]-NT[0])+.03,R.uniform(.35,1.1),*(p+R.normal(0,15,2)),q[0]*3+R.normal(0,45),q[1]*3+R.normal(0,45),2.6,-50,R.uniform(1.2,3.8),[(1,.45,.75),(.35,.8,1),(1,.85,.5),(1,1,1)][R.integers(4)])
CV=[]
for k in LINE:
    for _ in range(26): p=L[k]['C'][R.integers(10,230)]; CV.append((3.18+R.uniform(0,.25),p,CC[k][R.integers(len(CC[k]))],R.uniform(1.4,3.2),R.uniform(-70,70)))
def over(f,i,x,y,g=1.0,al=1.0):
    h,w=i.shape[:2]; a,b,c,d=max(0,y),min(H,y+h),max(0,x),min(W,x+w)
    if a>=b or c>=d: return
    s=i[a-y:b-y,c-x:d-x]; t=f[a:b,c:d]; t*=1-s[...,3:]*al; t+=s[...,:3]*(g*al)
def warp(i,sc,rot=0,dx=0,dy=0):
    h,w=i.shape[:2]; m=cv2.getRotationMatrix2D((w/2,h/2),rot,sc); m[0,2]+=dx; m[1,2]+=dy; return cv2.warpAffine(i,m,(w,h),flags=cv2.INTER_LINEAR)
yy,xx=np.mgrid[:H,:W].astype(np.float32); _r=np.hypot((xx/W-.5),(yy-930)/W); BG=np.float32([.030,.018,.012])*(np.clip(1-_r*1.5,0,1)**1.6)[...,None]; NZ=np.random.default_rng(1).normal(0,.0042,(H,W,1)).astype(np.float32)
def RM(i,a,b,_=1): return cv2.remap(i,np.asarray(a,np.float32),np.asarray(b,np.float32),1)
def halo(x,s,q): y=cv2.resize(x,(W//q,H//q),interpolation=cv2.INTER_AREA); return cv2.GaussianBlur(y,(0,0),s/q)
def frame(t):
    f=np.zeros((H,W,3),np.float32); A=np.zeros((H,W,3),np.float32); hit=t-THIT; pul=1.1*math.exp(-hit*3.2) if hit>0 else 0; dim=1-.28*IO((t-3.2)/.45) if hit<0 else 1
    for k in('rock','leaf','water','air','fire'):
        if k=='rock':
            if t>2.9: over(f,rk,rx,ry,dim+pul*.7); continue
            for t0,r in zip(ROCK,RK):
                s=(t-t0+.18)/.18
                if s>0: over(f,r,rx,ry-int(230*(1-min(1,s)**2)) if s<1 else ry+int(4*math.exp(-(t-t0)*14)),dim+pul*.7,min(1,s*2.5))
            continue
        a,b=T[k]; 
        if t<a: continue
        o=L[k]; e=IO((t-a)/(b-a)); p=e*1.16; u=o['u']; i=o['i']; YY,XX=o['yy']; st=1-IO((t-a)/(b-a+.35))
        if k=='fire': amp=1.6+16*st; g=np.clip(u*1.4,.15,1.2); dx=amp*g*(np.sin(YY*.035+t*9)+.6*np.sin(YY*.071+t*15.5)); dy=amp*.5*g*np.sin(XX*.05+t*11); i=RM(i,XX+dx,YY+dy,1)
        elif k=='water': amp=1.0+15*st; i=RM(i,XX+amp*.5*np.sin(YY*.03+t*7),YY+amp*np.sin(XX*.028-t*8),1)
        elif k=='leaf' : amp=.8+12*st; i=RM(i,XX+amp*u*np.sin(t*3+YY*.006),YY+amp*.6*u*np.sin(t*2.3+1),1)
        else:
            X,Y=px(388,660); X-=o['x']; Y-=o['y']; d=np.hypot(XX-X,YY-Y); an=-(1.5*st**1.5+.02*math.sin(t*2.6))*np.exp(-d/190); c,s=np.cos(an),np.sin(an); i=RM(i,(X+(XX-X)*c-(YY-Y)*s).astype(np.float32),(Y+(XX-X)*s+(YY-Y)*c).astype(np.float32),1)
        i=np.clip(np.nan_to_num(i,nan=0.,posinf=0.,neginf=0.),0,1) if not np.isfinite(i.sum()) or i.max()>1.001 else i; u=o['un'] if e<1 else u; m=np.clip((p-u)/.05,0,1)
        if e<1: i=i*m[...,None]
        band=np.exp(-((u-p+.05)/.05)**2)*i[...,3]*(1-IO((t-b)/.2)); q=(t*.55+{'fire':0,'water':.35,'leaf':.7,'air':1.05}[k])%1.9-.35; sh=np.exp(-((u-q)/.09)**2)*i[...,3]*(.30 if e>=1 else 0)
        i=i.copy() if i is o['i'] else i; g=dim+pul*.55+(.05*math.sin(t*17)+.04*math.sin(t*29) if k=='fire' else 0); i[...,:3]*=g; i[...,:3]+=(band*1.3+sh*IO((t-b)/.4))[...,None]*np.float32(HOT[k]); over(f,i,o['x'],o['y'])
    for n,(X,Y,r,t0,ts) in enumerate(balls):
        s=(t-t0)/.32
        if s<=0: continue
        s=BK(s,2.4); q=int(r+7); X0,Y0_=int(X),int(Y); c=BL[max(0,Y0_-350-q):Y0_-350+q+1,max(0,X0-q):X0+q+1]; c=warp(c,s) if s<.999 else c; over(f,c,max(0,X0-q)+int(round(1.6*math.sin(t*1.7+n))),Y0_-q+int(round(3*math.sin(t*1.3+n*1.9))),dim+pul*.5)
    s=(t-THIT+.17)/.17
    if s>0:
        if s<1:
            for w in(0,.12,.24): v=min(1,max(0,s-w)); i=cv2.resize(e4,None,fx=(q:=1+1.5*(1-v*v)),fy=q,interpolation=cv2.INTER_LINEAR); over(f,i,int(ex+e4.shape[1]/2-i.shape[1]/2),int(ey+e4.shape[0]/2-i.shape[0]/2),1.0,.33*min(1,s*1.4))
        else: over(f,e4,ex,ey,1+.95*math.exp(-hit*5))
    for n,l in enumerate(LT):
        s=(t-THIT-.22-n*.075)/.34
        if s>0: over(f,l,lx,ly+int(round(70*(1-BK(s,1.4)))),1+.9*math.exp(-max(0,s*.34)*6),min(1,s*2.2))
    s=(t-4.62)/.62
    if 0<s<1:
        for i,x,y in((e4,ex,ey),(lb,lx,ly)): h,w=i.shape[:2]; yv,xv=np.mgrid[:h,:w].astype(np.float32); q=xv+x+(yv+y-1000)*.45-(-60+s*1250); b=(np.exp(-(q/34)**2)+.5*np.exp(-((q+75)/12)**2))*i[...,3]*.85; f[y:y+h,x:x+w]+=b[...,None]
    # light: sparks, streams to the middle, ring, Nyx's trail
    for t0,l,x,y,vx,vy,k,g,r,c in PT:
        d=t-t0
        if 0<=d<l:
            q=1-d/l; e=(1-math.exp(-k*d))/k; X,Y=x+vx*e,y+vy*e+g*d*d/2; sp=math.exp(-k*d)/FPS; w=q**1.3*(.75+.25*math.sin(t*31+x)); n=3 if math.hypot(vx,vy)*sp>5 else 1
            for j in range(n): dot(A,X-vx*sp*j/3,Y-vy*sp*j/3,r*(.5+.5*q),[v*w*(1.15/n+.1) for v in c])
    for t0,p,c,r,sw in CV:
        s=(t-t0)/(THIT-.04-t0)
        if 0<s<1:
            for j in range(4): e=max(0,s-j*.035)**2.2; X=p[0]+(cx-p[0])*e; Y=p[1]+(cy-p[1])*e; n=math.sin(e*math.pi)*sw; dot(A,X+n*(cy-p[1])/400,Y-n*(cx-p[0])/400,r*(1-.12*j),[v*(.9-.2*j)*min(1,s*4) for v in c])
    if 3.3<t<THIT: g=((t-3.3)/(THIT-3.3))**2; y=np.exp(-((xx[::4,::4]-cx)**2+(yy[::4,::4]-cy)**2)/(2*(30+60*g)**2))*g*.8; A+=cv2.resize(y,(W,H))[...,None]*np.float32([1,.95,.85])
    if 0<=hit<.7:
        s=hit/.7; r=70+760*E3(s); d=np.hypot(xx[::2,::2]-cx,(yy[::2,::2]-cy)*1.04); y=np.exp(-((d-r)/(7+26*s))**2)*(1-s)**1.6*.62+np.exp(-(d/230)**2)*.5*math.exp(-hit*9); A+=cv2.resize(y.astype(np.float32),(W,H))[...,None]*np.float32([1,.93,.82])
    s=(t-NT[0])/(NT[1]-NT[0])
    if 0<s<1.5:
        for j in range(70):
            q=s-j*.0065
            if 0<q<1: X,Y=cat(NP,q); w=(1-j/70)**1.5; dot(A,X,Y,3+11*w,[v*.17*w for v in((1,.55,.8) if j<26 else (.45,.75,1))])
    k1=1-IO((t-6.25)/.6)      # everything but the sparkles fades out
    if t>6.25: f*=k1
    F=np.minimum(np.maximum(f,0)**2.2,4); mx=F.max(2,keepdims=True); mn=F.min(2,keepdims=True); col=np.minimum(F*np.clip((mx-mn)*2.2,0,1),1.3); br=np.minimum(F,1.6)*np.clip((mx-.22)/.4,0,1); k=W/920*1.0
    G=halo(col,40*k,8)*.34+cv2.resize(halo(col,16*k,4),(W//8,H//8),interpolation=cv2.INTER_AREA)*.42+halo(col,100*k,8)*.12; G=cv2.resize(G,(W,H),interpolation=cv2.INTER_CUBIC); al=np.clip(mx*30,0,1); gl=cv2.resize(halo(br,5*k,2),(W,H))*.22+cv2.resize(halo(br,14*k,4),(W,H))*.16
    Al=A*A*.9+A*.25; o=BG*min(1,max(0,(t-.2)/2.5))*k1+G*(1-al)+F+gl+Al+cv2.resize(halo(Al,18,4),(W,H))*.5
    if NT[0]<t<NT[1]:
        X,Y=cat(NP,s); d=cat(NP,min(1,s+.01))-cat(NP,max(0,s-.01)); a=math.degrees(math.atan2(-d[1],d[0])); i=NY[int(t*FPS)*3%8]; i=warp(i,.66-.12*s,a*.85); h=i.shape[0]; o=np.maximum(o,0); g=o**(1/2.2); over(g,i,int(X-h/2),int(Y-h/2),1.12); o=g**2.2
    dx=dy=0; z=1.0
    if hit>0: q=13*math.exp(-hit*7); dx=q*math.sin(hit*71); dy=q*math.cos(hit*59); z=1+.035*math.exp(-hit*6)
    for r0 in ROCK:
        d=t-r0
        if 0<d<.3: dy+=4*math.exp(-d*16)*math.cos(d*70)
    if t>THIT: z*=1+.012*IO((t-THIT)/3)
    if dx or dy or z!=1: o=cv2.warpAffine(o,np.float32([[z,0,W/2*(1-z)+dx],[0,z,960*(1-z)+dy]]),(W,H),flags=cv2.INTER_LINEAR)
    if t>6.7: o*=1-IO((t-6.7)/.27)
    o=np.clip(o,0,1)**(1/2.2)+np.roll(NZ,(int(t*997)%H,int(t*571)%W),(0,1))*min(1,max(0,(6.98-t)*4)); return np.clip(o*255+.5,0,255).astype(np.uint8)
if __name__=='__main__':
    if sys.argv[1]=='still':
        ts=[float(x) for x in sys.argv[2].split(',')]; import time; a=time.time(); I=[cv2.resize(frame(t),(405,720),interpolation=cv2.INTER_AREA) for t in ts]; print((time.time()-a)/len(ts),'s a frame'); n=5; I+=[I[0]*0]*(-len(I)%n); cv2.imwrite('st.jpg',np.vstack([np.hstack(I[j:j+n]) for j in range(0,len(I),n)]),[1,88])
    else:
        a,b,out=int(sys.argv[2]),int(sys.argv[3]),sys.argv[4]; p=subprocess.Popen(f'ffmpeg -y -v error -f rawvideo -pix_fmt rgb24 -s {W}x{H} -r {FPS} -i - -c:v libx264 -preset fast -crf 16 -pix_fmt yuv420p -colorspace bt709 -color_primaries bt709 -color_trc bt709 -vf scale=out_color_matrix=bt709 -threads 1 tmp_{out}'.split(),stdin=subprocess.PIPE)
        for i in range(a,b): p.stdin.write(cv2.cvtColor(frame(i/FPS),cv2.COLOR_BGR2RGB).tobytes())
        p.stdin.close(); assert p.wait()==0; import os; os.rename('tmp_'+out,out)
