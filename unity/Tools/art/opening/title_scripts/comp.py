import cv2,numpy as np,sys
W,H=1080,1920; lin=lambda x:np.maximum(x,0)**2.2; hx=lambda c:np.float32([int(c[i:i+2],16)/255 for i in(5,3,1)])
yy,xx=np.mgrid[:H,:W].astype(np.float32); v=(yy/H)[...,None]
st=[(0,'#0c0f33'),(.22,'#23206a'),(.42,'#6a3a94'),(.60,'#e0786a'),(.72,'#ffc27a'),(1,'#ffd9a0')]; sky=np.zeros((H,W,3),np.float32)
for (a,c),(b,d) in zip(st,st[1:]): t=np.clip((v-a)/(b-a),0,1); sky=np.where(v>=a,lin(hx(c))*(1-t)+lin(hx(d))*t,sky)
mx,my,R=540,430,300; d=np.hypot(xx-mx,yy-my); g=cv2.GaussianBlur(np.random.default_rng(4).normal(0,1,(H,W)).astype(np.float32),(0,0),46); g/=g.std(); disc=np.clip((R-d)/2.5+.5,0,1)[...,None]; sky=sky*(1-disc)+disc*lin(hx('#ffe9b8'))*(.98+.10*np.clip(g,-1.5,1.5))[...,None]; sky+=(np.exp(-np.maximum(d-R,0)/150)*.42)[...,None]*lin(hx('#ffcf90'))*(1-disc)
rng=np.random.default_rng(2)
for _ in range(170):
    x,y=rng.integers(0,W),int(rng.random()**1.4*900); r=rng.uniform(.6,1.7)
    if np.hypot(x-mx,y-my)>R+25: q=np.exp(-((xx[max(0,y-6):y+7,max(0,x-6):x+7]-x)**2+(yy[max(0,y-6):y+7,max(0,x-6):x+7]-y)**2)/r**2); sky[max(0,y-6):y+7,max(0,x-6):x+7]+=q[...,None]*rng.uniform(.3,1)
b=cv2.imread('bg.png',-1).astype(np.float32)/255; z=cv2.imread('bg_z.png',-1).astype(np.float32)/255; a=b[...,3:]; f=lin(b[...,:3]); hz=np.clip(z[...,:1]*1.0,0,.80)*.78*a; haze=lin(hx('#8a5cc0'))*np.clip(1.5-v*1.1,0,1)+lin(hx('#ffb27a'))*np.clip(v*1.4-.45,0,1); o=sky*(1-a)+(f*(1-hz)+haze*hz)*a
o*=1-.38*np.clip((np.hypot((xx-540)/760,(yy-900)/1180)-.55)*1.4,0,1)[...,None]
t=cv2.imread('a.png',-1).astype(np.float32)/255; t=cv2.resize(t,None,fx=1040/t.shape[1],fy=1040/t.shape[1],interpolation=cv2.INTER_AREA); h,w=t.shape[:2]; Y,X=95,20; T=np.zeros((H,W,4),np.float32); T[Y:Y+h,X:X+w]=t; ta=T[...,3:]; tc=lin(T[...,:3])
sh=cv2.GaussianBlur(np.roll(ta[...,0],(14,0),(0,1)),(0,0),22)[...,None]; o*=1-.55*np.clip(sh*1.15,0,1)*np.clip((v-.29)/.05,0,1); halo=cv2.GaussianBlur(ta[...,0]*1.0,(0,0),60)[...,None]*lin(hx('#ffb870'))*.10*np.clip((v-.29)/.05,0,1); o+=halo
o=o*(1-ta)+tc*ta
def bloom(o,th,k): br=o*np.clip((o.max(2,keepdims=True)-th)/.5,0,1); return sum(cv2.resize(cv2.GaussianBlur(cv2.resize(br,(W//4,H//4),interpolation=cv2.INTER_AREA),(0,0),s/4),(W,H))*q for s,q in((6,.20),(20,.16),(60,.10)))*k
o+=bloom(o,.62,.8); o=np.clip(o,0,1)**(1/2.2)*255
from PIL import Image,ImageDraw,ImageFont,ImageFilter
im=Image.fromarray(np.clip(o[...,::-1]+rng.normal(0,.7,(H,W,1)),0,255).astype(np.uint8)); F=ImageFont.truetype('cinzel-latin-900-normal.ttf',50); tx='TAP TO START'; L=Image.new('RGBA',im.size,(0,0,0,0)); D=ImageDraw.Draw(L); ws=[D.textlength(c,font=F)+7 for c in tx]; x=540-sum(ws)/2
for c,wd in zip(tx,ws): D.text((x,1745),c,font=F,fill=(255,246,220,255)); x+=wd
s=Image.new('RGBA',im.size,(20,10,30,0)); s.putalpha(L.split()[3].filter(ImageFilter.GaussianBlur(13)).point(lambda p:min(255,int(p*4)))); im=im.convert('RGBA'); im.alpha_composite(s); im.alpha_composite(L); im.convert('RGB').save('title.jpg',quality=94)
