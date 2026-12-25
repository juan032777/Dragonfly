import cv2,numpy as np,glob,sys
fs=sorted(glob.glob('spr/*.png')); fs=[f for f in fs if not any(k in f for k in sys.argv[1:])]; W=1800; x=y=rh=0; im=np.full((2600,W,3),(92,52,60),np.uint8)
for f in fs:
    a=cv2.imread(f,-1); a=cv2.resize(a,None,fx=.5,fy=.5,interpolation=cv2.INTER_AREA); h,w=a.shape[:2]
    if x+w>W: x=0; y+=rh+4; rh=0
    if y+h>im.shape[0]: break
    k=a[...,3:]/255.; im[y:y+h,x:x+w]=a[...,:3]*k+im[y:y+h,x:x+w]*(1-k); cv2.putText(im,f[4:-4],(x+2,y+10),0,.34,(255,255,255),1); x+=w+4; rh=max(rh,h)
cv2.imwrite('v.png',im[:y+rh])
