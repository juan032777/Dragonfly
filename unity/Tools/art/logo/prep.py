import cv2,numpy as np
from scipy import ndimage as nd
from scipy.interpolate import splprep,splev
x=cv2.imread('up.png'); m=np.load('m.npz'); M={k:m[k].copy() for k in m.files}; h,w=x.shape[:2]
def cr(P,corners=(),n=24):      # smooth closed line through the points; sharp at the corners
    P=np.array(P,float); N=len(P); c=sorted(corners) or [0]; out=[]
    for a,b in zip(c,c[1:]+[c[0]+N]):
        q=P[[i%N for i in range(a,b+1)]]
        if len(q)<4: q=np.array([q[0]+(q[-1]-q[0])*t for t in np.linspace(0,1,4)]) if len(q)==2 else np.array([q[0],(q[0]+q[1])/2,q[1],(q[1]+q[2])/2,q[2]])
        t,_=splprep(q.T,s=len(q)*2,k=3); out.append(np.array(splev(np.linspace(0,1,n*len(q)),t)).T)
    return np.vstack(out)
def fill(*L):
    o=np.zeros((h,w),np.uint8)
    for p in L: cv2.fillPoly(o,[np.round(p*2).astype(np.int32)],1)
    return o>0
fireA=cr([(503,30),(533,62),(551,110),(543,165),(512,214),(455,256),(390,298),(330,342),(286,392),(264,440),(265,482),(278,521),(225,488),(172,442),(138,388),(126,332),(134,285),(157,248),(200,205),(255,180),(352,157),(330,178),(322,192),(360,182),(412,160),(460,132),(498,92),(508,60)],(0,11,20,22))
water=cr([(588,113),(645,118),(705,146),(775,193),(842,262),(890,342),(917,420),(922,493),(900,455),(860,402),(800,348),(730,302),(655,268),(592,250),(528,250),(560,214),(581,168)],(0,7,14))
air=cr([(90,500),(100,560),(130,628),(182,700),(252,758),(332,798),(412,818),(480,818),(541,800),(546,740),(544,690),(530,640),(500,612),(455,596),(405,590),(355,582),(270,558),(188,515),(113,446),(112,500),(108,530)],(0,8,18))
M['fire']=fill(fireA); M['water']=fill(water); M['air']=fill(air)
leaf=cr([(808,391),(850,425),(886,470),(899,525),(892,595),(860,660),(800,713),(722,745),(637,760),(665,723),(712,692),(753,666),(700,686),(652,722),(612,775),(575,828),(580,765),(610,700),(655,645),(710,603),(760,562),(797,510),(810,455)],(0,8,11,15)); sl=cr([(652,583),(622,612),(590,665),(566,715),(558,752),(580,712),(608,664),(636,620)],(0,4)); M['leaf']=fill(leaf)
r=nd.binary_closing(M['rock'],iterations=30)&~M['leaf']; r=r|(fill(np.array([(655,815),(700,800),(760,800),(760,832),(700,836),(650,836)],float))&False); M['rock']=cv2.GaussianBlur(nd.binary_fill_holes(r).astype(np.float32),(0,0),4)>.5
P={'fire':(78,.36),'water':(60,.27),'air':(84,.36),'leaf':(56,.27),'rock':(30,.26)}; out={}
lum=cv2.GaussianBlur(cv2.cvtColor(x,cv2.COLOR_BGR2GRAY).astype(np.float32)/255,(0,0),5)
for k,(D,hh) in P.items():
    d=nd.distance_transform_edt(M[k]); t=np.clip(d/(D*2),0,1); H=(1-(1-t)**2.0)*hh; H=cv2.GaussianBlur(H.astype(np.float32),(0,0),7)*M[k]+(.30 if k=='rock' else .07)*(lum-.4)*np.clip(d/26,0,1); out['H_'+k]=H[::4,::4]
    al=cv2.GaussianBlur(M[k].astype(np.float32),(0,0),1.3); c=x.copy()
    # paint spreads outwards, so no black rim at the edge
    v=x.max(2); ok=nd.binary_erosion(M[k],iterations=(26 if k=='water' else 7))&((v>(150 if k=='water' else 70)) if k!='rock' else (v>40)); idx=nd.distance_transform_edt(~ok,return_distances=False,return_indices=True); rim=~nd.binary_erosion(M[k],iterations=(26 if k=='water' else 9))
    c=np.where((rim)[...,None],cv2.GaussianBlur(x[idx[0],idx[1]],(0,0),2),x).astype(np.uint8); c=np.clip(c*1.45+8,0,255).astype(np.uint8) if k=='rock' else c; cv2.imwrite(f't_{k}.png',np.dstack([c,(al*255).astype(np.uint8)]))
import json; cs={}
for k in('e4','labs'):
    q,hi=cv2.findContours(M[k].astype(np.uint8),cv2.RETR_CCOMP,cv2.CHAIN_APPROX_NONE); cs[k]=[cv2.approxPolyDP(c,1.6,True)[:,0].tolist() for c in q if cv2.contourArea(c)>300]; print(k,[len(c) for c in cs[k]])
json.dump(cs,open('txt.json','w')); np.savez('H.npz',**out)
p=np.zeros_like(x)
for k in P: t=cv2.imread(f't_{k}.png',-1).astype(np.float32); a=t[...,3:]/255; p=(p*(1-a)+t[...,:3]*a).astype(np.uint8)
cv2.imwrite('p.jpg',cv2.resize(p,None,fx=.5,fy=.5,interpolation=cv2.INTER_AREA))
