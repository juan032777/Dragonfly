import cv2,numpy as np
from scipy import ndimage as nd
im=cv2.imread('original.png',cv2.IMREAD_UNCHANGED).astype(np.float32); a=im[...,3:]/255; rgb=(im[...,:3]*a)
def up2(x):
    y=cv2.resize(x,None,fx=2,fy=2,interpolation=cv2.INTER_CUBIC); y=np.clip(y,0,255).astype(np.uint8); y=cv2.medianBlur(y,5); g=cv2.GaussianBlur(y,(0,0),1.6); return np.clip(cv2.addWeighted(y,1.7,g,-.7,0),0,255).astype(np.float32)
x=rgb
for _ in range(2): x=up2(x)
x=cv2.bilateralFilter(x.astype(np.uint8),9,28,7); cv2.imwrite('up.png',x)
h=cv2.cvtColor(x,cv2.COLOR_BGR2HSV); H,S,V=[h[...,i].astype(int) for i in range(3)]; B,G,R=[x[...,i].astype(int) for i in range(3)]
yy,xx=np.mgrid[:x.shape[0],:x.shape[1]]; X=xx/2; Y=yy/2      # in the 992 px picture
def clean(m,k=7,keep=1,minA=4000,holes=True):
    m=cv2.morphologyEx(m.astype(np.uint8),cv2.MORPH_OPEN,np.ones((k,k),np.uint8)); n,l,s,_=cv2.connectedComponentsWithStats(m); o=np.zeros_like(m)
    for i in range(1,n):
        if s[i,4]>minA: o[l==i]=1
    o=(nd.binary_fill_holes(o) if holes else o).astype(np.float32); return cv2.GaussianBlur(o,(0,0),4)>.5
M={}
text=(S<60)&(V>120)&(X>325)&(X<728)&(Y>300)&(Y<552); M['e4']=clean(text,5,holes=False); M['labs']=clean((V>100)&(Y>900),5,minA=1500,holes=False)
M['fire']=clean((R>150)&(R>B+70)&(X<570)&(Y<535),7)
M['water']=clean((B>150)&(B>R+30)&(X>525)&(Y<505)&~((X>800)&(Y<250)&(X-520>(Y+70)*1.7)),7)
M['leaf']=clean((G>90)&(G>B+45)&(G>=R-6)&(X>565)&(Y>385)&(Y<835)&(X<905),7)
M['air']=clean((V>95)&(X<548)&(Y>440)&(Y<825)&(B>=R-10),7)
M['rock']=clean((V>45)&(R>B+12)&(R>G+5)&(X>600)&(Y>675)&(Y<842)&(X<905),7,minA=3000)&~M['leaf']
np.savez_compressed('m.npz',**M); c=(x*.35).astype(np.uint8)
for (k,m),q in zip(M.items(),[(255,255,255),(200,200,200),(0,120,255),(255,120,0),(0,255,60),(255,220,200),(60,90,140)]): cs,_=cv2.findContours(m.astype(np.uint8),cv2.RETR_CCOMP,cv2.CHAIN_APPROX_NONE); c[m]=x[m]; cv2.drawContours(c,cs,-1,q,3); print(k,m.sum(),len(cs))
cv2.imwrite('seg.jpg',cv2.resize(c,None,fx=.55,fy=.55,interpolation=cv2.INTER_AREA))
