# Writes down everything the film scripts draw (camera, lights, sets, characters, effects, fades) so Unity can play it live. python3 rec3.py <film> <name>
import sys,math,os,pickle,re,types; f,name=sys.argv[1:3]; sys.argv=['x']; import numpy as np
F=np.float32; cur=None; MESH={}; IDK={}; KEEP=[]; ODD={}
class Img:                                  # stands in for the picture: only remembers how bright, how flashed
    def __init__(s,g=1.,fl=None): s.g=float(g); s.fl=np.zeros(3) if fl is None else np.array(fl,float)
    def __mul__(s,k):
        if np.ndim(k)==0: return Img(s.g*float(k),s.fl*float(k))
        ODD['mul']=ODD.get('mul',0)+1; return s
    __rmul__=__mul__
    def __add__(s,o):
        if isinstance(o,Img): return Img(max(s.g,o.g),s.fl+o.fl)
        o=np.asarray(o)
        if o.ndim==0 or o.shape==(3,): return Img(s.g,s.fl+o)
        ODD['add']=ODD.get('add',0)+1; return s
    __radd__=__iadd__=__add__; __imul__=__mul__
    def max(s,*a,**k): return np.zeros((2,2))
class Out:                                  # the finished picture: only later fades count
    def __mul__(s,k): 
        if np.ndim(k)==0: cur['ofade']=cur.get('ofade',1.)*float(k)
        else: ODD['omul']=1
        return s
    __rmul__=__mul__
    def astype(s,*a): return s
OUT=Out()
import mv
def sky(cm,t,**k): 
    if cur is not None: cur['sky']=dict(k,t=float(t))
    return Img()
def post(f_,t,fr,END,subs=(),ex=1.12,fi=.35,fo_=.6,vig=.35,tint=None):
    k=1.
    if fi and t<fi: k*=mv.sm(t,0,fi)
    if fo_ and t>END-fo_-.08: k*=1-mv.sm(t,END-fo_-.08,END-.08)
    cur['post']=(ex*f_.g if isinstance(f_,Img) else ex,vig,k); cur['flash']=(f_.fl/max(1e-3,1)).tolist() if isinstance(f_,Img) else [0,0,0]; return OUT
mv.sky=sky; mv.post=post; mv.glow=lambda *a,**k:Img(0)
_place,_part=mv.place,mv.part
def place(n,mx=0,glow=.62,keep=None): r=_place(n,0,glow,keep); NAMES[id(r[0])]=n; return r
def part(n,mx=0,glow=.62): r=_part(n,0,glow); NAMES[id(r[0])]=n; return r
NAMES={}; mv.place,mv.part=place,part
class A_(mv.Act):
    def __init__(s,n): import json; d='/tmp/gr/m/%s/'%n; s.V=np.load(d+'V.npy',mmap_mode='r'); s.X=np.load(d+'X.npy'); s.tri=np.load(d+'tv.npy').reshape(-1,3); s.mi=np.load(d+'mi.npy'); s.names=list(map(str,np.load(d+'names.npy'))); s.i=json.load(open('/tmp/gr/g/'+n+'.json')); s.look={}; s.file=n; s.N=None; s.tl=s.tri
mv.Act=A_
S=mv.Shot
def base():
    n=len(mv.MATS)
    if base.n!=n: base.c=np.concatenate(mv.MATS).astype(F); base.n=n
    return base.c
base.n=-1
def init(s,cm): s.cm=np.array(cm); s.P=[];s.N=[];s.M=[];s.K=[];s.L=[];s.gems=[]; s.CW=base().copy(); s.f=Img(); s.ds=np.full((4,4),1e7,F); s.fo=cm[12]/mv.SS; cur['cam']=np.array(cm,float); cur['shot']=s
def key(g,CW=None):
    a=g[0]; i=id(a)
    if i in IDK: return IDK[i]
    a=np.asarray(a,F).reshape(-1,3,3); C=(base() if CW is None else CW)[np.asarray(g[2]).reshape(-1)].astype(F); h=(len(a),hash(np.round(a[::max(1,len(a)//400)],3).tobytes()+np.round(C[::max(1,len(a)//400)],2).tobytes()))
    if h not in MESH: MESH[h]=dict(P=a.copy(),N=np.asarray(g[1],F).reshape(-1,3,3).copy(),M=np.array(g[2]).reshape(-1).astype(int),name=NAMES.get(i,'?'),n=0,C=C); MESH[h]['u']=np.unique(MESH[h]['M'])
    if len(a)>50 or i in NAMES: IDK[i]=h; KEEP.append(g[0])
    return h
def put(s,g,M=None):
    h=key(g); MESH[h]['n']+=1; off=int(np.asarray(g[2]).reshape(-1)[0]-MESH[h]['M'][0]); s.put_=getattr(s,'put_',[]); s.put_.append((h,np.eye(4,dtype=F) if M is None else np.array(M,F),off))
def actor(s,a,seq,t,M,look=''):
    if isinstance(seq,str): seq=[(seq,0,1,1)]
    i=max([k for k,q in enumerate(seq) if q[1]<=t] or [0])
    def fr_(q): c,t0,sp,lp=q; i0,n=a.i[c]; f=(t-t0)*24*sp; return c,(f%n if lp else min(max(f,0),n-1)),n,i0,lp
    c,f0,n,i0,lp=fr_(seq[i]); j=int(f0)%n; k=f0-int(f0); j2=(j+1)%n if lp else min(j+1,n-1); X=a.X[i0+j]; e=dict(who=a.file,look=look,M=np.array(M,F),c=c,s=f0/24.,w=1.,c2=None,s2=0.); V=a.V[i0+j]*(1-k)+a.V[i0+j2]*k; u=(t-seq[i][1])/.3
    if i and u<1: u=max(0,u); u=u*u*(3-2*u); d,f1,n1,i1,_=fr_(seq[i-1]); e.update(w=u,c2=d,s2=f1/24.); V=a.V[i1+int(f1)%n1]*(1-u)+V*u; X=a.X[i1+int(f1)%n1]*(1-u)+X*u
    if hasattr(a.V,'k'): e['baby']=tuple(map(float,a.V.k))
    e['look_rng']=a.look[look]; e['names']=a.names; R=M[:3,:3]; s.P.append((V@R.T+M[:3,3])[a.tri].reshape(-1,9).astype(F)); s.M.append(a.mi); s.N.append(np.zeros(1)); cur['act'].append(e); return [M@x for x in X] if X.ndim==3 else None
S.__init__=init; S.put=put; S.actor=actor
I3=lambda c:[float(v) for v in c]
def render(s,L,A,foc=8,ap=.5,ext=8,ctr=None,bg=None,haze=None,sm_=2048):
    cm=s.cm; LA=s.L
    if callable(bg): bg(cm)
    cur.update(foc=float(foc),ap=float(ap),ext=float(ext),ctr=I3((cm[:3]+cm[9:12]*min(foc,30)) if ctr is None else mv.uu(ctr)),light=np.array(L,float),amb=np.array(A,float),lamps=np.array(LA,float).reshape(-1,8),haze=None if haze is None else (*mv.hx(haze[0]),*haze[1:3],haze[3] if len(haze)>3 else 1.),bg=bg is not None)
    B=base(); ch=np.abs(s.CW-B[:len(s.CW)]).max(1)>.003; cur['put']=[]
    for h,M,off in getattr(s,'put_',[]): u=MESH[h]['u']+off; q=u[ch[u]]; cur['put'].append((h,M,off,{int(k-off):s.CW[k].copy() for k in q}))
    for e in cur['act']: o,n=e.pop('look_rng'); nm=e.pop('names'); e['mat']={nm[k]:s.CW[o+k].copy() for k in range(n) if ch[o+k]}
    s.f=Img(); s.foc=foc; s.ap=ap; return s
S.render=render; S.dof=lambda s:s; S.vis=lambda s,*a:True
def E(kind,*a): cur['fx'].append((kind,sys._getframe(2).f_lineno,*a))
S.shine=lambda s,p,r,c,k,mx=400,test=True: E('shine',I3(p),float(r),mv.hx(c).tolist(),float(k),float(mx),bool(test))
S.spark=lambda s,pts,c,core=(1,1,1),k=1.: E('spark',np.array([[*p,r,b] for p,r,b in pts],F).reshape(-1,5),mv.hx(c).tolist(),I3(core),float(k))
S.lines=lambda s,segs,c,core=(1,1,1),k=1.,test=True: E('lines',np.array([[*a,*b,w,q] for a,b,w,q in segs],F).reshape(-1,8),mv.hx(c).tolist(),I3(core),float(k),bool(test)) if len(segs) else None
S.fire=lambda s,o,d,L,r0,r1,t,k=1.: E('fire',I3(o),I3(mv.nrm(np.asarray(d,F))),float(L),float(r0),float(r1),float(t),float(k))
S.blast=lambda s,p,R,t,age,seed: E('blast',I3(p),float(R),float(t),float(age),float(seed))
S.notes=lambda s,N_: E('notes',np.array([[*p,k,*mv.hx(c),ro,b] for p,k,c,ro,b in N_],F).reshape(-1,9)) if len(N_) else None
S.L2=lambda s,segs,c,k=1.,dep=0.: E('l2',np.array(segs,F).reshape(-1,6),mv.hx(c).tolist() if isinstance(c,str) else I3(c),float(k),float(dep))
S.X=lambda s,n,*v: E('x',n,[float(q) for q in v])
import mv2
S=mv.Shot
def orb(s,p,r,e,t,b=None,k=1.,rays=1.,near=True,fl=True,world=True,occ=True,maxr=330,tol=.03):
    E('orb',I3(p if world else mv.uu(p)),float(r),int(e),float(mv2.beat(t) if b is None else b),float(k),float(rays),bool(fl),bool(occ),float(maxr))
_sock=mv2._sockets
def sockets(s,a,lv,t,look='',size=1.,b=None): o=_sock(s,a,lv,t,look,size,b); cur['act'][-1]['sock']=([float(v) for v in lv],float(mv2.beat(t) if b is None else b),float(size)); return o
def drawsockets(s,rays=.35,r=.033): cur['dsock']=(float(rays),float(r))
S.orb=orb; S.sockets=sockets; S.drawsockets=drawsockets
def egg(s,M,ages,hot=0.): cur['egg']=(np.array(M,F),[float(a) for a in ages],float(hot))
def inegg(s,a,clip,t,ME,look='nyx',k=.44,wid=.33,out=0.,yaw=0,dy=(0,0,0),pitch=0):
    h=mv2.HOLE; d=mv.nrm(h-mv2.EC); rz=math.degrees(math.atan2(d[1],d[0])); R=mv.RZ(rz+yaw)@mv.RY(-8+pitch); hd=mv.V3(.90,0,.27); org=h+d*(-.03+out)-R@(hd*k)+mv.V3(*dy); s.actor(a,clip,t,ME@mv.Mx(R*k,org),look); cur['act'][-1]['inegg']=(np.array(ME,F),float(wid))
_asleep=mv2.asleep
def asleep(s,a,k,look='nyx',dim=.45): cur['act'][-1]['sleep']=float(k); _asleep(s,a,k,look,dim)
def post2(f_,t,fr,END,subs=(),**k): return post(f_,t,fr,END,**k)
mv2.egg,mv2.inegg,mv2.asleep,mv2.post2=egg,inegg,asleep,post2; mv2.sky,mv2.post,mv2.glow=sky,post,mv.glow; mv2.lines2=lambda im,*a:im; mv2.place,mv2.part,mv2.Act=place,part,A_
# ---- small changes to the scripts' own words, so what they paint by hand is written down too
RAY="0"
PAT={
'p1':[("f=(hx('#050a1c')*(1-y)+hx('#0c1f3c')*y)*sm(t,.2,2.5); f=np.array(f*np.ones((H,W,3),F))","f=Img(1); cur['sky']=dict(grad=1,t=t,k=sm(t,.2,2.5))"),
 ("X_,Y_,_z=proj(cm,uu((x,0,z)))","X_,Y_,_z=proj(cm,uu((x,0,z)))"),("cv2.line(s.f,(int(X_-L),int(Y_)),(int(X_+L),int(Y_)),i3(hx('#9fc4ff')*(.10+.35*b*w)*sm(t,.5,3)),1,cv2.LINE_AA)","s.L2([(X_-L,Y_,X_+L,Y_,1.2,(.10+.35*b*w)*sm(t,.5,3))],'#9fc4ff')"),
 ("f=sky(cm,t,top='#04061a',mid='#0a1236',lo='#18204c',clk=.25,stars=150)*sm(u,0,.6)*.8","f=sky(cm,t,top='#04061a',mid='#0a1236',lo='#18204c',clk=.25,stars=150); cur['sky']['k']=sm(u,0,.6)*.8"),
 ("s.f+=cone[...,None]*hx('#d8ffe4')*(.42*hot+.8*sm(t,39.6,40.5))","s.X('cone',hot,.42*hot+.8*sm(t,39.6,40.5))"),("cone=np.clip(1.25-np.abs(XX-(x0+(x1-x0)*u))/wd,0,1)**1.3*(YY<y0+30)","cone=0")],
'p2':[],'p3':[],
'p4':[("cv2.line(L,(int(vx+math.cos(a)*r0),int(vy+S_(a)*r0)),(int(vx+math.cos(a)*r0*1.12),int(vy+S_(a)*r0*1.12)),float(q.uniform(.04,.16)),1,cv2.LINE_AA)","s.L2([(vx+math.cos(a)*r0,vy+S_(a)*r0,vx+math.cos(a)*r0*1.12,vy+S_(a)*r0*1.12,1.2,q.uniform(.04,.16))],'#ffd8c8')"),("s.f+=L[...,None]*hx('#ffd8c8')","0")],
'p5':[("P=[proj(s.cm,(M@np.append(V3(-.205+.106*i+.012,-.325,z),1).astype(F))[:3]+(M[:3,:3]@V3(x,0,0))) for x,z in heart2(0,.445,.046*pu)]; pts=np.array([[int(x*16),int(y*16)] for x,y,_ in P],np.int32); L=np.zeros((H,W),F)","HP=lambda q:[(M@np.append(V3(-.205+.106*i+.012,-.345,z),1).astype(F))[:3]+(M[:3,:3]@V3(x,0,0)) for x,z in heart2(0,.445,.046*q)]; P=HP(pu); wm=4./s.fo*1.9"),
 ("cv2.fillPoly(L,[pts],float(a),cv2.LINE_AA,4); col=HC[0]","s.lines([(p,q,.012,a*.7) for z_ in(.12,.28,.44,.6,.76,.92) for Q in[HP(pu*z_)] for p,q in zip(Q,Q[1:]+Q[:1])],'#1c4018',tuple(hx(HC[0])*1.1),1.,False); col=HC[0]"),
 ("cv2.polylines(L,[pts],True,float(a)*(.6+.4*(.5+.5*S_(T*6-i))),4,cv2.LINE_AA,4); col='#5fe0ff'","col='#5fe0ff'; s.lines([(p,q,wm,float(a)*(.6+.4*(.5+.5*S_(T*6-i)))) for p,q in zip(P,P[1:]+P[:1])],col,tuple(hx(col)*1.1),1.,False)"),
 ("s.f+=L[...,None]*(hx(col)*1.1)+glow(L,hx(col),((3,.6),(10,.5)))","pass"),
 ("gm.CW[gm.FXM+list(gm.FX_.names).index('gem0'),:3]=hx('#12141c')*(1-lv)+hx(HC[0])*.8*lv; gm.CW[gm.FXM+list(gm.FX_.names).index('gem0'),3:6]=hx(HC[0])*lv*(.6+.6*beat(T))","gm.LV=(lv,beat(T))"),
 ("return gm.frame(f)","return gmframe(f,T)")],
'p6':[("s.f=s.f*(1-v*np.clip(.30+d*1.6,0,1))","s.X('shut',v,.30,1.6)"),("gm.FPS=24; return lines2(gm.frame(int(round((29.2+(t-7.0))*24))),t,SUB)","gm.FPS=24; gm.LV=(1.,beat(t)); return gmframe(int(round((29.2+(t-7.0))*24)),t)"),
 ("L=np.zeros((H,W),F); n=V3(-(y1-y0),x1-x0); n=n/(np.linalg.norm(n)+1e-6); a_,b_=V3(x0,y0),V3(x1,y1); cv2.fillPoly(L,[np.array([(a_+n*8)*16,(b_+n*44)*16,(b_-n*44)*16,(a_-n*8)*16],np.int32)],1.,cv2.LINE_AA,4); s.f+=cv2.GaussianBlur(L,(0,0),3)[...,None]*hx('#6fff3a')*.75*g*(.8+.2*S_(t*21))","s.X('beam',*uu(top),*uu(p),8.*2,44.*2,.75*g*(.8+.2*S_(t*21)))"),
 ("cv2.line(L,(int(x0),int(y0)),(int(x0+20),int(y0+ln)),float(r.uniform(.05,.2)),2,cv2.LINE_AA)","s.L2([(x0,y0,x0+20,y0+ln,2.4,r.uniform(.05,.2)*1.4*(.3+k))],'#ffe0c0',1.,4.2)"),("s.f+=(L*(s.ds>4.2))[...,None]*hx('#ffe0c0')*1.4*(.3+k)","0"),
 ("s.f+=(np.exp(-(((XX-x)/(W*.34))**2+((YY-y)/(H*.20))**2))*hid)[...,None]*hx('#ff7a2a')*(.75*gl+1.4*fl)","s.X('horizon',*uu((34,3,150)),.34,.20,.75*gl+1.4*fl)")],
'p7':[("s.f+=(np.exp(-(((XX-x)/(W*.34))**2+((YY-y)/(H*.16))**2))*hid)[...,None]*hx('#ff7a2a')*(.36+.06*S_(t*7))","s.X('horizon',*uu((34,3,150)),.34,.16,.36+.06*S_(t*7))"),
 ("[cv2.line(L,(int(x+math.cos(a)*r0*(1+w*2)),int(y+S_(a)*r0*(1+w*2))),(int(x+math.cos(a)*(r0*(1+w*2)+190*(1-w))),int(y+S_(a)*(r0*(1+w*2)+190*(1-w)))),float(1-w),3,cv2.LINE_AA) for a,r0 in[(k*.349,150+30*(k%3)) for k in range(18)]]; s.f+=glow(L,hx('#a0ff70'),((3,1.1),(10,.8)))","s.L2([(x+math.cos(a)*r0*(1+w*2),y+S_(a)*r0*(1+w*2),x+math.cos(a)*(r0*(1+w*2)+190*(1-w)),y+S_(a)*(r0*(1+w*2)+190*(1-w)),9.,(1-w)*.55) for a,r0 in[(k*.349,150+30*(k%3)) for k in range(18)]],'#a0ff70')"),
 ("P,N,M,i,ctr,Pi,inn,hot=PC; kp=~HOLES[3][i];","cur['burst']=(np.array(ME,F),t-BURST,0.); P,N,M,i,ctr,Pi,inn,hot=PC; kp=~HOLES[3][i];"),("s.put((f_(P),Nn,M[kp]),ME);","0;"),("s.put((f_(Pi),-Nn,M[kp]*0+hot),ME)","0")],
'p8':[("s.put(part_piece(i+2),","s.put(part_piece((16,259,229,48)[i]),"),("def cut_(im,t,e,w=.45): return (im*(1-sm(t,e-w,e-.05))).astype(np.uint8) if t>e-w else im","def cut_(im,t,e,w=.45): return (im*(1-sm(t,e-w,e-.05))).astype(np.uint8) if t>e-w else im"),
 ("s.f=s.f*(1-q)+hx('#1c78d8')*q*.9","s.X('under',*uu(GP),.40)"),],
'p9':[("cv2.line(L,(int(vx+math.cos(a)*r0),int(vy+S_(a)*r0)),(int(vx+math.cos(a)*r0*1.12),int(vy+S_(a)*r0*1.12)),float(r.uniform(.04,.13)),1,cv2.LINE_AA)","s.L2([(vx+math.cos(a)*r0,vy+S_(a)*r0,vx+math.cos(a)*r0*1.12,vy+S_(a)*r0*1.12,1.2,r.uniform(.04,.13))],'#fff0d0')"),
 ("s.f+=L[...,None]*hx('#fff0d0')+max(0,1-u/.7)*1.4*hx('#ffe2b0')","s.f=s.f+max(0,1-u/.7)*1.4*hx('#ffe2b0')"),("s.f+=(np.exp(-(q/(W*.55))**2)*.34)[...,None]*hx('#ffc070')","s.X('sun',*(cm[:3]+nrm(uu(sun))*400),.55,.34)"),
 ("def stars(im,t):","def stars(im,t): return im\ndef stars_(im,t):")],
'fa2':[("f=s.f; lum=f@V3(.3,.55,.15); f=f*.74+lum[...,None]*V3(.86,.95,1.12)*.26","f=s.f; s.X('grade',.26)")],
'fb2':[("lum=f@V3(.3,.55,.15); gy=f*.18+lum[...,None]*V3(.78,.9,1.12)*.82*.85; x,y,_=proj(cm,uu(g)); R=max(0,t-FREE)*620; q=np.clip((np.hypot(XX-x,YY-y)-R)/150,0,1)[...,None] if t>FREE else np.clip((np.hypot(XX-x,YY-y)-90)/200,0,1)[...,None]; f=f*(1-q)+gy*q+np.exp(-((np.hypot(XX-x,YY-y)-R-60)/70)**2)[...,None]*hx('#8fffa0')*.35*(t>FREE)","s.X('wake',*uu(g),max(0,t-FREE)*620,t>FREE)"),
 ("s.f+=np.exp(-((dd-60-w*900)/(16+w*40))**2)[...,None]*hx('#c0ffb0')*math.exp(-w*2.2)","s.X('ring',*p0,60+w*900,16+w*40,math.exp(-w*2.2))"),("if hole.max()>0:","s.X('doors',t)\n    if 0:"),("hole=cv2.GaussianBlur(ins,(0,0),1.)[...,None]","0"),("ins=(","ins=0 and (")],
'f9b':[("    n=cm[9:12]; fo=s.fo;","    s.X('year',t); L_=np.random.default_rng(4); return yearend(s,t,fr,u,kk,fl,hexmix,cm)\n    n=cm[9:12]; fo=s.fo;")],
'f6':[],'f8':[],'f9':[],'f3':[],'f1':[],'fa':[],'ck':[],'stream':[],'gm':[]}
def yearend(s,t,fr,u,kk,fl,hexmix,cm):
    from mv import uu,sm
    s.shine(uu((.55,3.25,3.6)),1.7,hexmix('fill'),.16*kk,500,False); s.shine(uu((-4.75,1.4,.6)),.8,'#ffb050',.45*fl,300,False); S_=math.sin
    q=np.random.default_rng(6); s.spark([(uu((q.uniform(-2.4,2.2)+.2*S_(t*.4+j),q.uniform(.6,3.6)+.15*S_(t*.6+j*2),q.uniform(-1.5,3))),.016,.25+.35*S_(t+j)**2) for j in range(26)],'#ffe8b0',(1,.95,.8),.5*kk)
    return post(s.f*(sm(u,0,.6) if u<.6 else 1),t,fr,31.5,ex=1.18,fi=0,fo_=.9)
import importlib.abc,importlib.util
class Fnd(importlib.abc.MetaPathFinder,importlib.abc.Loader):
    def find_spec(s,n,path,target=None): return importlib.util.spec_from_loader(n,s) if n in PAT else None
    def create_module(s,spec): return None
    def exec_module(s,m):
        n=m.__name__; src=open('/tmp/gr/%s.py'%n).read()
        for a,b in PAT[n]:
            assert src.count(a)>=1,(n,a[:70]); src=src.replace(a,b)
        if n=='gm': src=gmsrc(src)
        m.__dict__.update(Img=Img,cur_=None,gmframe=gmframe,yearend=yearend); src=re.sub(r"\bcur\[","REC().cur[",src) if n!='gm' else src; m.__dict__['REC']=lambda:sys.modules['__main__']
        exec(compile(src,'/tmp/gr/%s.py'%n,'exec'),m.__dict__)
sys.meta_path.insert(0,Fnd())
# ---- the first film's own engine
def gmsrc(src):
    src=src.replace("FX_,BO,SC=ld('flex'),ld('bolt'),ld('scout')","FX_,BO,SC=[REC().gact(n) for n in('flex','bolt','scout')]")
    src=src.replace("if n in('hangar','hull','cock','door','ship'): (P,N),M=cut(","if 0: (P,N),M=cut(")
    i=src.index("def frame(fr):"); a=src[:i]; b=src[i:]
    b=b.replace("Ps.append(P.reshape(-1,9)); Ns.append(N.reshape(-1,9)); Ms.append(m+mo); ks.append(len(P))","0",1).replace("P,N,m=st_[k] if isinstance(k,str) else k;","P,N,m=st_[k] if isinstance(k,str) else k; REC().gput((P,N,m),M,sc); return",1)
    k0=b.index("    def actor(z,clip,f,M,mo):"); k1=b.index("    nrmR=lambda M"); b=b[:k0]+"    actor=REC().gactor\n"+b[k1:]
    b=b.replace("P,N,m=st_['door']; q=V3(1 if sg<0 else -1,1,1); put((P*q,N*q,m),","P,N,m=st_['door']; q=V3(1 if sg<0 else -1,1,1); REC().NAMES['next']='door%d'%sg; put((P*q,N*q,m),")
    b=b.replace("Hm=((P-pv)@R.T+pv,N@R.T,m); put(Hm,MS,K_)","REC().gput((P,N,m),Mx(MS[:3,:3]*K_,MS[:3,3])@Mx(R,pv)@Mx(np.eye(3,dtype=F),-pv),1.)")
    c0=b.index("    P,N=[np.ascontiguousarray(np.concatenate(q),F) for q in(Ps,Ns)]; Mi="); c1=b.index("def post(f,t,fr):"); b=b[:c0]+"    ext=8. if s in '49' else 6.5 if s!='A' else 10.; ext=2.4 if s in '8B' else ext; return REC().gdone(globals(),locals())\n"+b[c1:]
    d0=b.index("def outro(t,fr):"); d1=b.index("if __name__=='__main__':"); b=b[:d0]+"def outro(t,fr): return REC().gout(globals(),t,fr)\n"+b[d1:]
    return a+b
def gact(n): a=A_(n); a.mi=a.mi; return a
GP=[]
def gput(g,M,sc):
    m=np.eye(4,dtype=F) if M is None else np.array(M,F).copy(); m[:3,:3]*=sc; h=key(g,sys.modules['gm'].CW); MESH[h]['n']+=1; GP.append((h,m,0,{}))
def gactor(z,clip,f,M,mo):
    i0,n=z.i[clip]; f=min(max(0,f),n-1.001); cur['act'].append(dict(who=z.file,look='',M=np.array(M,F),c=clip,s=f/24.,w=1.,c2=None,s2=0.,mat={})); return z.X[i0+int(f)]
def gmframe(f,T):
    import gm; GP.clear(); cur['gm']=1; cur['T']=T; gm.frame(f); return OUT
def gdone(G,L):
    gm=sys.modules['gm']; t,s,cm,foc,ap=[L[k] for k in('t','s','cm','foc','ap')]; V3=gm.V3; sm=gm.sm; fo=cm[12]/2; nrm=gm.nrm
    q=mv.Shot.__new__(mv.Shot); q.cm=cm; q.fo=fo
    LA=L['lamps']; ins=L['inside']; pu=.7*(.8+.2*L['al_p'])
    cur.update(cam=np.array(cm,float),foc=float(foc),ap=float(ap),ext=float(L['ext']),ctr=I3((-.5,5,2) if s=='A' else cm[:3]+cm[9:12]*min(foc,9)),light=np.array(L['L'],float),amb=np.array(L['A'],float),lamps=np.array(LA,float).reshape(-1,8),haze=(*(gm.hx('#6a3a50')*pu),.55,46.,1.) if ins else None,bg=True,sky=dict(t=float(t),moon=(150,215,-480) if cm[10]>0 else (-150,215,480),nside=1),put=list(GP),flash=[0,0,0],post=(1.12,.35,1. if t>=.35 or cur['T']>.4 else sm(t,0,.35)))
    fa=L['fmp']
    for e in cur['act']:
        if e['who']=='flex':
            e['sock']=([gm.LV[0],0,0,0,0],gm.LV[1],1.12)
            if s in '56' and t>=gm.HIT: e['mat']['eyek']=(.25 if (int(t*14)%3==0 and t<11.2) else 1.25 if t<gm.HIT+.25 else .8)
    G1='#6fff3a'; core=(.9,1.05,.85)
    if L['blt']: q.lines([(p,a,.09,1.) for p,a in L['blt']],G1,core)
    r=np.random.default_rng(L['fr']); R,U=cm[3:6],cm[6:9]; dirv=lambda a:R*math.cos(a)-U*math.sin(a)
    for p,u in L['sm_f']:
        sg=[]
        for _ in range(16): a=r.uniform(0,6.28); r0=.08+.7*u*r.random(); sg.append((p+dirv(a)*r0,p+dirv(a)*(r0+.16*(1-u)),.02,1-u))
        q.lines(sg,G1,core,1.,False)
    if s=='5' and gm.FIRE<=t<gm.HIT:
        u=(t-gm.FIRE)/(gm.HIT-gm.FIRE); a=V3(-3.15,-4.95,1.55); b=gm.STAND+V3(-.2,-.2,.55); q.lines([(a+(b-a)*u,a+(b-a)*max(0,u-.35),.035,1.)],G1,core,1.,False); z=float((a-cm[:3])@cm[9:12])
        if u<.35: q.lines([(a,a+dirv(k*.785+.3)*60*(1-u*2)*z/fo,5*z/fo,1.) for k in range(8)],G1,core,1.,False)
    if s in '56' and gm.HIT<=t<12.6 and fa is not None:
        q9=np.random.default_rng(L['fr']//2+77); k9=1-sm(t,11.2,12.6); Xc=fa[1]@fa[2][1]; Xl=fa[1]@fa[2][0]; a9=(Xl@V3(0,0,0,1))[:3]; b9=(Xc@V3(0,.25,0,1))[:3]; up9=sm(t,gm.HIT,gm.HIT+.9); sg=[]
        for _ in range(9):
            p9=a9+(b9-a9)*q9.random()*(.25+.85*up9)+q9.normal(0,.16,3); r9=p9+q9.normal(0,.20,3); K=np.linspace(0,1,6); pts=[p9+(r9-p9)*k_+q9.normal(0,.03,3)*(0<k_<1) for k_ in K]; b_=k9*q9.uniform(.5,1); sg+=[(a,b,.014,b_) for a,b in zip(pts,pts[1:])]
        q.lines(sg,G1,core,1.,False)
    if s in '56' and gm.HIT<=t<12.0 and fa is not None:
        Xs=fa[1]@fa[2][0]; p=(Xs@V3(0,-.02,0,1))[:3]+V3(-.10,.02,0); q.lines([(p,p+V3(-.17,.10,.07),.035,.75+.25*math.sin(t*14))],G1,core,1.,False)
        if t<gm.HIT+.35: u=(t-gm.HIT)/.35; q.lines([(p+dirv(a)*.7*u,p+dirv(a)*(.7*u+.18*(1-u)),.02,1-u) for a in r.uniform(0,6.28,14)],G1,core,1.,False)
    k=(sm(t,7.4,8.2)*(1-sm(t,8.8,9))*(s=='4'))+(sm(t,18.5,18.8) if s=='9' else 0)
    if k>0:
        vx,vy,_=gm.proj(cm,cm[:3]+cm[9:12]*50); sg=[]
        for _ in range(46): a=r.uniform(0,6.28); r0=r.uniform(.15,.9)*1080; ln=1.10; sg.append((vx+math.cos(a)*r0,vy+math.sin(a)*r0,vx+math.cos(a)*r0*ln,vy+math.sin(a)*r0*ln,1.2,r.uniform(.05,.22)*k))
        q.L2(sg,'#dfe6ff')
    if s=='5' and gm.HIT<=t<gm.HIT+.12: cur['flash']=((1-(t-gm.HIT)/.12)*.35*gm.hx(G1)).tolist()
    if L['thr']>0:
        thr=L['thr']; MS=L['MS']; K_=gm.K_; sz=.6+.4*thr
        for x in(-.62,.62): e=(MS@V3(x*K_,2.72*K_,.95*K_,1))[:3]; q.fire(e,MS[:3,:3]@V3(0,1,0),.7+5.2*thr*thr,.34*sz,.20*sz,t)
    return OUT
def gout(G,t,fr):
    gm=sys.modules['gm']; V3=gm.V3; sm=gm.sm; hx=gm.hx; u=t-29.2; cm=gm.cam((0,-19+1.5*u,0),(0,0,.1),32,0,fr); sk=sm(u,1.0,2.8); p=V3(-1.4+1.15*u,0,1.6-.12*u-2.4*sk*sk); R=gm.RY(6+44*sk)@gm.RZ(90)@gm.RY(10*math.sin(u*2.0)+20*sk); q=mv.Shot.__new__(mv.Shot); q.cm=cm; q.fo=cm[12]/2; GP.clear(); cur['act']=[]
    for n in('ship','hood'): gput(gm.st_[n],gm.Mx(R,p),1.)
    MS2=gm.RX(-16)@gm.RZ(30+u*5); NAMES[id(gm.GSH[0])]='greyship'; gput(gm.GSH,gm.Mx(MS2*2.5,V3(-17-1.5*u,98,40+.6*u)),1.); bk=math.sin(t*9)>0
    cur.update(cam=np.array(cm,float),foc=20.,ap=0.,ext=4.,ctr=I3(p),light=np.array(gm.lit(((-4,-4,6),'#d8e2ff',1.6),((5,2,2),'#8fa4ff',.9),((0,-6,-3),'#5a6ad0',.3)),float),amb=np.concatenate([hx('#7a86c8')*.45,hx('#4a4a90')*.4]),lamps=np.array([[*(p+V3(0,-2,1.5)),*(hx('#ff2a1c')*(3 if bk else .3)),6,0]]),haze=None,bg=True,sky=dict(t=float(t),oy=.05*u,moon=(150,215,-480),nside=1),put=list(GP),flash=[0,0,0],post=(1.12,.35,1.))
    r=np.random.default_rng(int(t*9)); on=r.random()>.35+.5*sk; 
    if on:
        for x_ in(-.62,.62): q.fire(R@V3(x_,2.72,.95)+p,R@V3(0,1,0),.5+1.6*r.random()*(1-.6*sk),.28,.14,t)
    r7=np.random.default_rng(12)
    for i in range(26): a7=i/26; c=p-V3(1.6+7*a7,0,-.5-.9*a7*(1-sk)-3.2*a7*sk)+r7.normal(0,.10+.35*a7,3); q.X('smoke',*c,(6+26*a7+6)*19/q.fo,.16*(1-a7))
    q.spark([(p+V3(0,0,1.9),.05,1. if bk else .1)],'#ff2a1c',(1,.5,.4),1.6); r=np.random.default_rng(3); sg=[]
    for k in range(40): a=(r.random()+u*(.35+.5*sk)*r.uniform(.6,1.4))%1; x0,ln=r.uniform(0,864),r.uniform(20,90)*(.3+sk); y0=1080*(1.1-1.2*a); sg.append((x0,y0,x0-ln*.4,y0-ln,1.2,.18*(.2+sk)))
    q.L2(sg,'#cfd8ff'); return OUT
if __name__=='__main__':
    sys.modules['__main__'].cur=None
    cur=dict(act=[],fx=[]); m=__import__(f)
    if f=='fb2': m.NEST=place('nest_open')
    if f=='fa2': m.NEST=place('nest_shut')
    END=getattr(m,'END2',m.END); FR=[]; import time; t0=time.time(); st=int(os.environ.get('STEP','1'))
    for i in range(0,int(round(END*24)),st):
        cur=dict(act=[],fx=[],f=i); m.frame(i); cur.pop('shot',None); FR.append(cur)
    SU=[(a,b,x) for a,b,x in getattr(m,'SUB',[])]
    if f=='fa2': SU=[(5.2,7.2,'O:This tree has been empty\nfor so long, little stranger.'),(7.4,9.4,'O:The light kept me company.'),(10.6,13.6,'O:...You smell like this forest.\nWhy do you smell like this forest?'),(14.2,16.2,"F:No idea. But that light isn't yours."),(16.5,17.9,"F:Let's go, Nyx!")]
    pickle.dump(dict(name=name,end=END,frames=FR,mesh=MESH,sub=SU),open('/tmp/gr/dl/%s.pkl'%name,'wb')); print(name,len(FR),'frames',round(time.time()-t0),'s','odd',ODD); [print('  mesh',h[0],g['name'],g['n']) for h,g in MESH.items()]
