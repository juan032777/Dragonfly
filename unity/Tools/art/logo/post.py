import cv2,numpy as np,sys
i=cv2.imread(sys.argv[1],-1).astype(np.float32)/255; a=i[...,3:]; c=i[...,:3]*1.0; h,w=c.shape[:2]; k=w/920
f=(c*a)**2.2; br=f*np.clip((f.max(2,keepdims=True)-.22)/.4,0,1); sat=(f.max(2,keepdims=True)-f.min(2,keepdims=True)); glow=np.zeros_like(f)
def bl(x,s):
    q=8 if s>20 else 2; y=cv2.resize(x,(w//q,h//q),interpolation=cv2.INTER_AREA); return cv2.resize(cv2.GaussianBlur(y,(0,0),s/q),(w,h),interpolation=cv2.INTER_CUBIC)
col=f*np.clip(sat*2.2,0,1); halo=bl(col,16*k)*.42+bl(col,40*k)*.34+bl(col,100*k)*.12; bloom=bl(br,5*k)*.22+bl(br,14*k)*.16
yy,xx=np.mgrid[:h,:w]; r=np.hypot((xx/w-.5),(yy/h-.42)*h/w); bg=np.array([.030,.018,.012],np.float32)*np.clip(1-r*1.5,0,1)[...,None]**1.6
o=(bg+halo)*(1-a)+f+bloom; o=np.clip(o,0,1)**(1/2.2); rng=np.random.default_rng(1); o+=rng.normal(0,.0035,o.shape[:2]+(1,)); cv2.imwrite(sys.argv[2],np.clip(o*255,0,255).astype(np.uint8),[1,94])
