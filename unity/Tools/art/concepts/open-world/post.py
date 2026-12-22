import cv2,numpy as np,sys
mode,i,o=sys.argv[1:4]; im=cv2.imread(i,-1).astype(np.float32); H,W=im.shape[:2]; a=im[...,3:]/255; b=im[...,:3]*1.0
yy=np.linspace(0,1,H)[:,None,None]
def mix(c1,c2,t): return np.array(c1[::-1],np.float32)*(1-t)+np.array(c2[::-1],np.float32)*t
rng=np.random.default_rng(3)
if mode=='wake':
    sky=np.repeat(mix((10,14,48),(74,64,140),np.clip(yy*1.5,0,1)),W,1).copy()
    for _ in range(int(W*H/5200)):
        x,y=rng.integers(W),rng.integers(H); cv2.circle(sky,(int(x),int(y)),int(rng.integers(1,3))*W//1000 or 1,(255,240,225) if rng.random()<.35 else (170,150,140),-1,cv2.LINE_AA)
    mx,my,mr=int(W*.80),int(H*.14),int(W*.065); g=np.zeros((H,W),np.float32); g=np.zeros((H,W),np.uint8); cv2.circle(g,(mx,my),mr,255,-1,cv2.LINE_AA); g=g.astype(np.float32)/255; gg=cv2.GaussianBlur(g,(0,0),W*.05); sky+=gg[...,None]*np.array([210,190,150])*1.1; sky=sky*(1-g[...,None])+np.array([225,245,255])*g[...,None]
else:
    sky=np.repeat(mix((74,150,226),(226,240,250),np.clip(yy*2.1,0,1)),W,1).copy(); c=np.zeros((H,W),np.float32)
    for _ in range(9):
        cx,cy=rng.integers(W),rng.uniform(.06,.32)*H
        for k in range(9): cv2.ellipse(c,(int(cx+rng.normal()*W*.09),int(cy+rng.normal()*H*.008)),(int(W*rng.uniform(.03,.08)),int(W*rng.uniform(.015,.035))),0,0,360,1,-1)
    c=cv2.GaussianBlur(c,(0,0),W*.012)[...,None]*.75; sky=sky*(1-c)+np.array([255,252,248])*c
r=b*a+sky*(1-a)
if mode=='wake':
    br=np.clip(r-150,0,None)*(a>.3)*1.5; s=cv2.resize(br,(W//4,H//4)); gl=cv2.resize(cv2.GaussianBlur(s,(0,0),W*.006)*.9+cv2.GaussianBlur(s,(0,0),W*.022)*.9,(W,H)); r=r+gl
r=np.clip(r,0,255); m=r.mean(2,keepdims=True); r=np.clip(m+(r-m)*1.08,0,255); cv2.imwrite(o,r.astype(np.uint8))
