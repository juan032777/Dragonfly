# tiles -> dark deep rock, webp; sprites -> atlas; writes data.js
import cv2,numpy as np,json,glob,os,shutil,re
os.makedirs('img',exist_ok=True); [os.remove(f) for f in glob.glob('img/*.webp')]
J=json.load(open('tiles.json')); PX=J['px']; Q=4.; X0=min(t[0] for t in J['tiles'])-400; X1=max(t[0]+t[1] for t in J['tiles'])+400; HT=max(t[2] for t in J['tiles'])+400; HB=min(t[2]-t[3] for t in J['tiles'])-400
G=np.full((int((HT-HB)/Q),int((X1-X0)/Q)),255,np.uint8); im={}
for i,(x,w,h,d) in enumerate(J['tiles']):
    a=cv2.imread(f'tiles_raw/{i}.png',-1)[:round(d*PX),:round(w*PX)]; im[i]=a; m=cv2.resize(a[...,3],(round(w/Q),round(d/Q)),interpolation=cv2.INTER_AREA); m[m<128]=0; r,c=int((HT-h)/Q),int((x-X0)/Q); G[r:r+m.shape[0],c:c+m.shape[1]]=m
D=cv2.distanceTransform((G>127).astype(np.uint8),cv2.DIST_L2,5)*Q; D=cv2.GaussianBlur(D,(0,0),5); T=[]; tot=0
for i,(x,w,h,d) in enumerate(J['tiles']):
    a=im[i]; H,W=a.shape[:2]; r,c=(HT-h)/Q,(x-X0)/Q; A=np.float32([[1/(PX*Q),0,c],[0,1/(PX*Q),r]]); q=cv2.warpAffine(D,A,(W,H),flags=cv2.INTER_LINEAR|cv2.WARP_INVERSE_MAP); k=np.clip((q-34)/170,0,1); k=(k*k*(3-2*k))[...,None]; al=a[...,3:].astype(np.float32)/255
    rgb=a[...,:3].astype(np.float32); hsv=rgb*np.float32([.97,.90,.93]); rgb=hsv*(1-k)+np.float32([64,22,25])*k; o=np.dstack([np.clip(rgb,0,255),a[...,3]]).astype(np.uint8)
    if al.max()==0: continue
    if (q[:: 8,:: 8]>204).all() : continue
    f=f'img/t{i}.webp'; cv2.imwrite(f,o,[cv2.IMWRITE_WEBP_QUALITY,80]); tot+=os.path.getsize(f); T.append(dict(x=round(x,2),h1=round(h,2),w=round(W/PX,2),h=round(H/PX,2),u=f't{i}.webp'))
print(len(T),'tiles',tot/1e6,'MB')
F=[]; 
for f in sorted(glob.glob('spr/*.png')):
    n=f[4:-4]
    if n=='nyx_face': continue
    a=cv2.imread(f,-1); ax,ay=[v*2.4 for v in json.load(open(f[:-3]+'json'))]
    if n.startswith('flex'): b=a[...,:3].astype(np.float32)/255; a[...,:3]=(np.clip(b**.82*1.10,0,1)*255).astype(np.uint8)
    ys,xs=np.where(a[...,3]>4); x0,x1,y0,y1=max(0,xs.min()-1),xs.max()+2,max(0,ys.min()-1),ys.max()+2; a=a[y0:y1,x0:x1]
    if n.startswith('echo'): a=cv2.resize(a,None,fx=.75,fy=.75,interpolation=cv2.INTER_AREA)       # drawn big: still sharp enough
    s=.75 if n.startswith('echo') else 1; F.append((n,a,(ax-x0)*s,(ay-y0)*s,1/s))
def crop(n,x0,y0,x1,y1,s): a=cv2.imread(f'spr/{n}.png',-1)[y0:y1,x0:x1]; a=cv2.resize(a,None,fx=s,fy=s,interpolation=cv2.INTER_AREA); return a
a=cv2.imread('spr/nyx_face.png',-1)[150:380,100:330]; c=cv2.resize(a,(100,100),interpolation=cv2.INTER_AREA); F.append(('nyx_face',c,50,50,1))
c=cv2.imread('spr/echo0.png',-1); c=c[90:460,int(190*2.4)-135:int(190*2.4)+135]; c=cv2.resize(c,None,fx=.2,fy=.2,interpolation=cv2.INTER_AREA); F.append(('echo_icon',c,c.shape[1]/2,c.shape[0]/2,1))
F.sort(key=lambda q:-q[1].shape[0]); W=2048; pg=[]; f={}; x=y=rh=0; cur=np.zeros((2048,W,4),np.uint8)
for n,a,ax,ay,k in F:
    h,w=a.shape[:2]
    if x+w+2>W: x=0; y+=rh+2; rh=0
    if y+h>2048: pg.append(cur); cur=np.zeros((2048,W,4),np.uint8); x=y=rh=0
    cur[y:y+h,x:x+w]=a; f[n]=[len(pg),x,y,w,h,round(ax,1),round(ay,1)]+([k] if k!=1 else []); x+=w+2; rh=max(rh,h)
cur=cur[:y+rh+2]; pg.append(cur)
for i,p in enumerate(pg): cv2.imwrite(f'img/a{i}.webp',p,[cv2.IMWRITE_WEBP_QUALITY,88]); print('atlas',p.shape,os.path.getsize(f'img/a{i}.webp')/1e6)
b=cv2.imread('back_raw.png'); lum=b.max(2).astype(np.float32); sat=(b.max(2)-b.min(2)).astype(np.float32)/np.maximum(lum,1); w=cv2.GaussianBlur(np.float32((lum>78)&(sat<.62)),(0,0),1.5)[...,None]; b=(b*(1-w)+np.float32([80,58,56])*w).astype(np.uint8); b=cv2.GaussianBlur(b,(0,0),2.2); g=cv2.cvtColor(b,cv2.COLOR_BGR2GRAY)[...,None]; b=(b*.72+g*.28); m=b.mean((0,1)); b=np.clip((m+(b-m)*.72)*np.array([.80,.82,.80]),0,255).astype(np.uint8); cv2.imwrite('img/back.webp',b,[cv2.IMWRITE_WEBP_QUALITY,78])
B=re.search(r'^BANDS\s*=\s*(.*)$',open('terrain.py').read(),re.M).group(1); B=eval(B); snd={os.path.basename(q)[:-4]:'snd/'+os.path.basename(q) for q in sorted(glob.glob('snd/*.mp3'))}; ml=json.load(open('snd/len.json'))
open('data.js','w').write('window.ATLAS='+json.dumps(dict(s=1/2.4,im=[f'img/a{i}.webp' for i in range(len(pg))],f=f),separators=(',',':'))+';window.TILESET='+json.dumps(dict(dir='img/',t=T,b=B),separators=(',',':'))+';window.BACK="img/back.webp";window.SOUNDS='+json.dumps(snd)+';window.MLEN='+json.dumps(ml)+';')
