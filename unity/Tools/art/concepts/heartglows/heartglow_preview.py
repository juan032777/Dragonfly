import numpy as np,cv2,ctypes,math,sys; F=np.float32; lib=ctypes.CDLL('/tmp/gr/hg/orb.so'); fp=ctypes.POINTER(ctypes.c_float)
rgb=lambda s:np.array([int(s[i:i+2],16)/255 for i in(1,3,5)],F)
# light, middle (the HTML game's own colours), deep
EL=[('Earth','#dcffc8','#6fee5c','#176b22'),('Fire','#ffe9a8','#ff8a2c','#93260a'),('Water','#d4fbff','#3cc8ff','#123c94'),('Wind','#ffffff','#b9e4ff','#454ca6'),('Space','#f8dcff','#c07aff','#472a9e')]
def heart(sway,beat):
    # a soft round heart, like the one inside the HTML game's orb
    n=44; a=np.linspace(0,2*np.pi,n,endpoint=False); x=16*np.sin(a)**3; y=13*np.cos(a)-5*np.cos(2*a)-2*np.cos(3*a)-np.cos(4*a); O=np.stack([x*1.02,y+2.2],1)/17.; m=5; r=np.arange(m+1); k=np.cos(r/m*np.pi/2)**.85; k[-1]=0; z=np.sin(r/m*np.pi/2)*.50
    from scipy.ndimage import gaussian_filter1d as gf; OR=[np.where(1,gf(O,.9+q*1.5,axis=0,mode='wrap'),0) for q in range(m+1)]; V=[]; I=[]
    for sg in(1,):
        base=sum(len(q) for q in V); V+=[np.concatenate([OR[q_]*kk+np.array([0,.10*(1-kk)]),np.full((n,1),zz*sg)],1) for q_,(kk,zz) in enumerate(zip(k,z))]
        for q in range(m):
            for i in range(n): j=(i+1)%n; A,B=base+q*n,base+(q+1)*n; I+=[[A+i,A+j,B+j],[A+i,B+j,B+i]]
    V=np.concatenate(V)*.57*(1+.10*beat); I=np.array(I); T=V[I]; fn=np.cross(T[:,1]-T[:,0],T[:,2]-T[:,0]); fn*=np.sign((fn*(T.mean(1)-[0,.03,-.3])).sum(1))[:,None]+1e-9
    _,key=np.unique(np.round(V,4),axis=0,return_inverse=True); key=key.ravel(); N=np.zeros((key.max()+1,3)); [np.add.at(N,key[I[:,q]],fn) for q in range(3)]; N=N[key][I]; c,s=math.cos(sway),math.sin(sway); M=np.array([[c,0,-s],[0,1,0],[s,0,c]]); return (T@M).astype(F).copy(),(N@M).astype(F).copy()
def beat(t,per=1.5): u=(t%per)/per; g=lambda c,w:math.exp(-((u-c)/w)**2); return min(1,g(.10,.055)+.65*g(.27,.06))
def orb(R,e,t,ss=2):
    N=int(R*2*1.03)*ss; b=beat(t+e*.0); T,TN=heart(.42*math.sin(t*2*math.pi/6),b); o=np.zeros((N,N,4),F); C=np.concatenate([rgb(c) for c in EL[e][1:]]).astype(F); lib.orb(o.ctypes.data_as(fp),N,ctypes.c_float(1.03),T.ctypes.data_as(fp),TN.ctypes.data_as(fp),len(T),e,ctypes.c_float(t),ctypes.c_float(b),C.ctypes.data_as(fp)); o[...,:3]=np.clip(o[...,:3],0,1); return cv2.resize(o,(N//ss,N//ss),interpolation=cv2.INTER_AREA),b
def glow(im,x,y,r,c,a,p=2.0):
    x0,x1=max(0,int(x-r)),min(im.shape[1],int(x+r)+1); y0,y1=max(0,int(y-r)),min(im.shape[0],int(y+r)+1)
    if x1<=x0 or y1<=y0: return
    Y,X=np.mgrid[y0:y1,x0:x1].astype(F); d=np.clip(1-np.sqrt((X-x)**2+(Y-y)**2)/r,0,1)**p*a; im[y0:y1,x0:x1]+=d[...,None]*c
def poly(im,pts,c,a):
    pts=np.array(pts); r=8; x0,y0=np.floor(pts.min(0)).astype(int)-2; x1,y1=np.ceil(pts.max(0)).astype(int)+3; x0,y0=max(0,x0),max(0,y0); x1,y1=min(im.shape[1],x1),min(im.shape[0],y1)
    if x1<=x0 or y1<=y0: return
    m=np.zeros((y1-y0,x1-x0),np.uint8); cv2.fillPoly(m,[np.round((pts-[x0,y0])*16).astype(np.int32)],255,cv2.LINE_AA,4); m=m[...,None]/F(255)*a; im[y0:y1,x0:x1]=im[y0:y1,x0:x1]*(1-m)+c*m
def rays(im,x,y,R,md,lt,t,b):
    H=int(R*3.6); q=np.zeros((2*H//2,2*H//2),F); Y,X=np.mgrid[-H:H:2,-H:H:2].astype(F); q=q[:X.shape[0],:X.shape[1]]; d=np.sqrt(X*X+Y*Y)/R; a=np.arctan2(Y,X)
    for k,ph,sp,ln,w,g in((8,0,.4,3.3+.25*b,.17,.62),(8,.39,-.4,2.3+.35*b,.13,.42)):
        th=(a-ph-t*sp*2*math.pi/8/.4/6*1)*k/2/math.pi; f=np.abs(th-np.round(th))/k*2*math.pi*d; wd=w*np.clip(1-(d-.8)/(ln-.8),0,1); q+=np.clip(1-f/(wd+1e-4),0,1)**1.1*np.clip(1-(d-.7)/(ln-.7),0,1)**1.3*g
    q=cv2.resize(q,(2*H,2*H)); x0,y0=int(x-H),int(y-H); X0,Y0=max(0,x0),max(0,y0); X1,Y1=min(im.shape[1],x0+2*H),min(im.shape[0],y0+2*H); q=q[Y0-y0:Y1-y0,X0-x0:X1-x0,None]; im[Y0:Y1,X0:X1]+=q*(md*.65+lt*.35)
def element(im,x,y,R,e,t,front):
    n0,lt,md,dk=EL[e]; lt,md,dk=rgb(lt),rgb(md),rgb(dk); rn=np.random.default_rng(e+3)
    for i in range(12):
        s=rn.uniform(0,1,5); a=s[0]*6.283+t*2*math.pi/6*(1 if e!=3 else 2); 
        if e in(1,2):                                   # embers and bubbles rise
            u=(s[1]+t/3*(1 if s[2]<.5 else 2)/2)%1; px=x+math.cos(s[0]*6.283)*R*(1.0+.35*s[3])+math.sin(t*2*math.pi/3+i)*R*.08; py=y+R*(1.1-2.8*u); z=math.sin(s[0]*6.283); al=math.sin(u*math.pi)
        else: rad=R*(1.36+.45*s[1]); px=x+math.cos(a)*rad; py=y+math.sin(a)*rad*.38+(s[3]-.5)*R*1.1; z=math.sin(a); al=1
        if (z>0)!=front: continue
        q=R*(.075+.05*s[4])*(1+.25*z); r=a*1.7+i
        if e==0: c_,s_=math.cos(r),math.sin(r); L=[(-1.5,0),(-.5,-.62),(.6,-.5),(1.6,0),(.6,.5),(-.5,.62)]; P=[(px+(u*c_-v*s_)*q,py+(u*s_+v*c_)*q) for u,v in L]; glow(im,px,py,q*3,md,.35); poly(im,P,md*.75+lt*.25,al); poly(im,[P[0],P[1],P[2],P[3]],lt,al*.8)
        elif e==1: glow(im,px,py,q*3.2,md,.6*al); w=q*.75; poly(im,[(px,py-w*1.8),(px+w*.7,py),(px,py+w*.8),(px-w*.7,py)],lt,al)
        elif e==2: glow(im,px,py,q*2.4,md,.3*al); im[:]=im; cv_ring(im,px,py,q*.95,lt,al); glow(im,px-q*.35,py-q*.35,q*.45,np.ones(3,F),al)
        elif e==3: glow(im,px,py,q*2.6,md,.35); [poly(im,[(px+math.cos(r*.4+k*math.pi/3+j)*q*l,py+math.sin(r*.4+k*math.pi/3+j)*q*l) for j,l in((0,1.35),(.55,.35),(-.55,.35))][:3],np.ones(3,F),.95) for k in range(6)]
        else: w=q*(1.0+.35*math.sin(t*2*math.pi/1.5+i)); glow(im,px,py,q*3,md,.5); poly(im,[(px+math.cos(k*math.pi/4)*w*(1.9 if k%2==0 else .42),py+math.sin(k*math.pi/4)*w*(1.9 if k%2==0 else .42)) for k in range(8)],np.ones(3,F),.97)
def cv_ring(im,x,y,r,c,a):
    h=int(r+4); x0,y0=int(x)-h,int(y)-h
    if x0<0 or y0<0 or x0+2*h>im.shape[1] or y0+2*h>im.shape[0]: return
    Y,X=np.mgrid[y0:y0+2*h,x0:x0+2*h].astype(F); d=np.abs(np.sqrt((X-x)**2+(Y-y)**2)-r); m=(np.clip(1.6-d,0,1)*a)[...,None]; im[y0:y0+2*h,x0:x0+2*h]=im[y0:y0+2*h,x0:x0+2*h]*(1-m)+c*m
def draw(im,x,y,R,e,t):
    lt,md,dk=[rgb(c) for c in EL[e][1:]]; O,b=orb(R,e,t); glow(im,x,y,R*(4.4+.4*b),md,.42+.12*b,2.2); glow(im,x,y,R*2.1,md*.7+lt*.3,.55+.25*b,1.6); rays(im,x,y,R,md,lt,t,b); element(im,x,y,R,e,t,False); n=O.shape[0]; x0,y0=int(round(x-n/2)),int(round(y-n/2)); s=im[y0:y0+n,x0:x0+n]; im[y0:y0+n,x0:x0+n]=s*(1-O[...,3:])+O[...,:3]*1.0; element(im,x,y,R,e,t,True)
def bg(w,h):
    Y=np.linspace(0,1,h)[:,None,None]; im=(rgb('#0b0d22')*(1-Y)+rgb('#1d1f45')*Y).astype(F)*np.ones((h,w,1),F); return im

from PIL import Image,ImageDraw,ImageFont
FT=lambda z,b='Bold':ImageFont.truetype('/usr/share/fonts/truetype/google-fonts/Poppins-%s.ttf'%b,z)
W,H=1080,1500; POS=[(290,560),(790,560),(540,885),(290,1210),(790,1210)]; WORD=['Leaves','Embers','Bubbles','Snowflakes','Stars']
def lay():
    a=Image.new('RGBA',(W,H)); d=ImageDraw.Draw(a); d.text((W/2,52),'HTML game',font=FT(34),fill='#ffffff',anchor='mm'); d.text((W/2,345),'New',font=FT(34),fill='#ffffff',anchor='mm')
    for (x,y),e,w in zip(POS,EL,WORD): d.text((x,y+176),e[0],font=FT(34),fill=e[1],anchor='mm',stroke_width=5,stroke_fill='#12142c')
    a=np.asarray(a).astype(F)/255; return a
O_=cv2.imread('orig.png')[2:350,:,::-1].astype(F)/255; O_=cv2.resize(O_,(1080,int(348*1080/1600)),interpolation=cv2.INTER_AREA); LAY=lay()
def frame(t):
    im=np.full((H,W,3),rgb('#12142c'),F); im[82:82+O_.shape[0]]=O_
    for (x,y),e in zip(POS,range(5)): draw(im,x,y,98,e,t)
    k=np.clip((np.arange(H)-300)/150.,0,1)[:,None,None]**1.3; im=im*k+rgb('#12142c')*(1-k); im[82:82+O_.shape[0]]=O_; im=np.clip(im,0,1); a=LAY[...,3:]; return ((im*(1-a)+LAY[...,:3]*a)*255+.5).astype(np.uint8)
if __name__=='__main__':
    if sys.argv[1]=='still': cv2.imwrite('sheet.png',frame(float(sys.argv[2]))[...,::-1])
    else:
        import subprocess; a,b=int(sys.argv[2]),int(sys.argv[3]); p=subprocess.Popen(['ffmpeg','-y','-v','error','-f','rawvideo','-pix_fmt','rgb24','-s','%dx%d'%(W,H),'-r','24','-i','-','-c:v','libx264','-crf','18','-preset','veryfast','-pix_fmt','yuv420p',sys.argv[4]],stdin=subprocess.PIPE); [p.stdin.write(frame(i/24).tobytes()) for i in range(a,b)]; p.stdin.close(); p.wait()
