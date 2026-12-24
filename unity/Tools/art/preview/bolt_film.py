import numpy as np,cv2,json,ctypes,math,sys,subprocess
W,H,FPS,SS=800,800,24,2; F=np.float32; lib=ctypes.CDLL('/tmp/gr/rs/r.so'); J=json.load(open('/tmp/gr/rs/bolt.json')); z=np.load('/tmp/gr/rs/bolt.npz'); D={k:z[k] for k in z.files}; pp=lambda a:a.ctypes.data_as(ctypes.c_void_p)
hx=lambda h:np.array([((int(h[i:i+2],16)/255+.055)/1.055)**2.4 for i in(1,3,5)],F)
C=[]
for n in D['names']:
    c=hx(J['COL'][n]); g=J['GLOW'].get(n); e=c*g*.7 if g else c*0; c=c*.35 if g else c
    if n=='chrome': c=hx('#9fabb6')
    C.append([*c,*e,{'enamel':.55,'glass':.7,'chrome':1.5,'steel':.6,'hose':.4,'knob':.8}.get(n,0),0])
C=np.array(C,F)
def cam(a,b,l): e=np.array(a,F); f=np.array(b,F)-e; f/=np.linalg.norm(f); r=np.cross(f,[0,0,1]); r/=np.linalg.norm(r); u=np.cross(r,f); return np.array([*e,*r,*u,*f,l/36*H*SS,W*SS/2,H*SS/2],F)
def lit(*L):
    o=[]
    for d,c,k in L: v=np.array(d,F); v/=np.linalg.norm(v); o+=[*v,*(hx(c)*k)]
    return np.array(o,F)
Ls=lit(((-2.4,-3.0,3.6),'#fff0d8',1.02),((3.4,-1.2,1.2),'#9fc0ff',.38),((1.2,3.0,2.4),'#ffc080',.75)); A=np.concatenate([hx('#a9b8e0')*.42,hx('#4a4a68')*.45]).astype(F)
yy,xx=np.mgrid[:H,:W].astype(F); g=np.exp(-(((xx-W*.5)/(W*.55))**2+((yy-H*.60)/(H*.48))**2))[...,None]; BG=hx('#161a2e')*(1-g)+hx('#4a5688')*g
def frame(i):
    V=D['V'][i]; P=np.ascontiguousarray(V[D['tv']],F); N=np.ascontiguousarray(D['N'][i].astype(F)[D['tl']],F); M=np.ascontiguousarray(D['mi'],np.int32); a=.16*math.sin(i/246*6.2832); cm=cam((math.sin(a-.13)*3.5,-math.cos(a-.13)*3.5,1.12),(.12,0,.52),76); w,h=W*SS,H*SS; out=np.empty((h,w,4),F); dp=np.empty((h,w),F); sh=np.empty((h,w),F); ctr=np.array([0,0,.4],F)
    lib.draw(len(M),pp(P),pp(N),pp(M),pp(C),pp(cm),w,h,pp(Ls),pp(A),ctypes.c_float(0),2048,ctypes.c_float(1.3),pp(ctr),pp(out),pp(dp),pp(sh)); o=cv2.resize(np.minimum(out,3),(W,H),interpolation=cv2.INTER_AREA); s=cv2.resize(sh,(W,H),interpolation=cv2.INTER_AREA)[...,None]
    al=o[...,3:]; f=BG*(.42+.58*np.clip(s,0,1))*(1-al)+o[...,:3]; m=f.max(2,keepdims=True); br=np.minimum(f,2)*np.clip((m-.75)/.5,0,1); q=cv2.resize(br,(W//4,H//4),interpolation=cv2.INTER_AREA); f=f+sum(cv2.resize(cv2.GaussianBlur(q,(0,0),k),(W,H))*v for k,v in((1.6,.20),(5,.16),(14,.10)))
    return (np.clip(f,0,1)**(1/2.2)*255+np.random.default_rng(i).random((H,W,1))).astype(np.uint8)
if sys.argv[1]=='still':
    I=[cv2.resize(frame(int(k)),(400,400),interpolation=cv2.INTER_AREA) for k in sys.argv[2].split(',')]; n=4; I+=[I[0]*0]*(-len(I)%n); cv2.imwrite('/tmp/gr/st/m.jpg',np.vstack([np.hstack(I[k:k+n]) for k in range(0,len(I),n)])[...,::-1])
else:
    p=subprocess.Popen(f'ffmpeg -y -v error -f rawvideo -pix_fmt rgb24 -s {W}x{H} -r {FPS} -i - -c:v libx264 -preset medium -crf 18 -pix_fmt yuv420p -movflags +faststart {sys.argv[1]}'.split(),stdin=subprocess.PIPE); [p.stdin.write(frame(i).tobytes()) for i in range(len(D['V']))]; p.stdin.close(); assert p.wait()==0
