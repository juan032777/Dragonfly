# second version: heart lights, sockets in Flex's armour, newborns, the breaking egg, coloured subtitles
import sys; sys.path.insert(0,'/tmp/gr/hg'); sys.path.insert(0,'/tmp/gr')
from mv import *; import mv; import hgl as HG
SNG='/tmp/gr/st/'
def beat(t,per=1.5): return HG.beat(t,per)
HC=['#6fee5c','#ff8a2c','#3cc8ff','#b9e4ff','#c07aff']; HD=[e[3] for e in HG.EL]
def orb2(R,e,t,b):
    o=HG.beat; HG.beat=lambda *_:b
    try: return HG.orb(R,e,t,2 if R>9 else 3)
    finally: HG.beat=o
def _orb(s,p,r,e,t,b=None,k=1.,rays=1.,near=True,fl=True,world=True,occ=True,maxr=330,tol=.03):
    """a Heartglow at a world point: r = size in metres, k = how alive (0 = dead and grey), rays = strength of the rays"""
    q=np.asarray(p,F) if world else uu(p); x,y,z=proj(s.cm,q)
    if z<.35: return
    R=min(maxr,s.fo/z*r); b=beat(t) if b is None else b
    if not(-R*5<x<W+R*5 and -R*5<y<H+R*5): return
    vis_=s.vis(x,y,z,r*1.3+tol+.02) if occ else True
    lt,md,dk=[HG.rgb(c) for c in HG.EL[e][1:]]; g=np.zeros((H,W,3),F)
    if k>.02 and vis_:
        HG.glow(g,x,y,R*(4.2+.5*b),md,(.40+.16*b)*k,2.2); HG.glow(g,x,y,R*2.0,md*.7+lt*.3,(.5+.3*b)*k,1.6)
        if rays>.02 and R>5: L=np.zeros((H,W,3),F); HG.rays(L,x,y,R,md,lt,t,b); g+=L*rays*k
        s.f+=np.clip(g,0,1.5)**1.9
    if R<2.5: 
        if vis_: s.f+=0
        return
    O,_=orb2(max(3,R),e,t,b); n=O.shape[0]; x0,y0=int(round(x-n/2)),int(round(y-n/2)); a,c,a1,c1=max(0,x0),max(0,y0),min(W,x0+n),min(H,y0+n)
    if a1<=a or c1<=c: return
    o=O[c-y0:c1-y0,a-x0:a1-x0]; al=o[...,3:]; col=np.clip(o[...,:3]/np.maximum(al,1e-3),0,1); gr=(col@V3(.3,.55,.15))[...,None]*V3(.42,.44,.52); col=(col*k+gr*(1-k))**2.2*(1.02+.22*b*k)
    if occ: al=al*(s.ds[c:c1,a:a1]>z-r*1.35-tol)[...,None]
    if fl and k>.3 and R>16:
        im=np.clip(s.f,0,1)**(1/2.2); i0=im.copy(); HG.element(im,x,y,R,e,t,False); s.f+=(im**2.2-i0**2.2)*k
    s.f[c:c1,a:a1]=s.f[c:c1,a:a1]*(1-al)+col*al
    if fl and k>.3 and R>16: im=np.clip(s.f,0,1)**(1/2.2); i0=im.copy(); HG.element(im,x,y,R,e,t,True); s.f+=(im**2.2-i0**2.2)*k
Shot.orb=_orb
def _sockets(s,a,lv,t,look='',size=1.,b=None):
    """call right after s.actor(Flex): lights the sockets. lv = five numbers 0..1. Returns their places; s.drawsockets() after dof paints the hearts"""
    if not hasattr(a,'sk'):
        V=np.array(a.V[0],float)[a.tri].mean(1); a.sk=[[np.where((a.mi==a.names.index('gem%d'%i))&((V[:,1]<0)==fr))[0] for fr in(True,False)] for i in range(5)]
    P=s.P[-1].reshape(-1,3,3); nd=nrm(np.mean([P[a.sk[i][0]].mean((0,1))-P[a.sk[i][1]].mean((0,1)) for i in range(5)],0)); o0=a.look[look][0]; o=[]; b=beat(t) if b is None else b
    for i in range(5):
        m=o0+a.names.index('gem%d'%i); s.CW[m,:3]=hx('#12141c')*(1-lv[i])+hx(HC[i])*lv[i]*.8; s.CW[m,3:6]=hx(HC[i])*lv[i]*(.45+.5*b); s.CW[m,6]=.9
        for sd in(0,1): j=a.sk[i][sd]; c=P[j].mean((0,1)); n=nd*(1 if sd==0 else -1); o.append((c,n,i,sd,lv[i]))
        if lv[i]>.05: s.lampw(o[-2][0]+o[-2][1]*.12,HC[i],1.1*lv[i]*(.6+.5*b),1.6)
    s.sock=(o,size,t,b); return o
def _drawsockets(s,rays=.35,r=.033):
    o,size,t,b=s.sock
    for c,n,i,sd,lv in o:
        if lv<.05: continue
        d=nrm(s.cm[:3]-c)
        if float(d@n)<.05: continue
        s.orb(c+n*.012*size,r*size,i,t,b,lv,rays*lv,fl=False,tol=.10*size)
Shot.sockets=_sockets; Shot.drawsockets=_drawsockets
# ---------------------------------------------------------------- newborn dragonflies: big head and eyes, tiny wings, short tail
class Baby:
    def __init__(s,a,head=1.42,eye=1.16,wing=.50,tail=.66):
        V=np.array(a.V[a.i['Hover'][0]],F); nm=lambda *k:np.unique(a.tri[np.isin(a.mi,[i for i,n in enumerate(a.names) if any(n.startswith(q) for q in k)])]); w=np.zeros(len(V),bool); w[nm('wing','vein')]=1; w|=(np.abs(V[:,1])>.33)&(V[:,2]>.12)&(V[:,0]<.5); s.w=w; s.sg=np.sign(V[:,1]); s.h=(V[:,0]>.40)&~w; s.t=(V[:,0]<-.30)&~w; e=np.zeros(len(V),bool); e[nm('eyeo','iris','irisl','pupil','white')]=1; s.e=[e&(V[:,1]>0),e&(V[:,1]<0)]; s.k=(head,eye,wing,tail); s.V=a.V; s.X=a.X; s.shape=a.V.shape; s.near=(V[:,0]<-.20)&(V[:,0]>-.34)&~w; s.nk=(V[:,0]>.34)&(V[:,0]<.44)&~w
    def __getitem__(s,i):
        v=np.array(s.V[i],F); hd,ey,wg,tl=s.k
        for m in s.e: c=v[m].mean(0); v[m]=c+(v[m]-c)*ey
        c=v[s.nk].mean(0); v[s.h]=c+(v[s.h]-c)*hd
        c=v[s.near].mean(0); v[s.t]=c+(v[s.t]-c)*tl
        for sg in(-1,1): m=s.w&(s.sg==sg); c=V3(.08,.10*sg,.30); v[m]=c+(v[m]-c)*wg
        return v
def nyxes():
    a=_f1.NX; b=Act.__new__(Act); b.__dict__.update(a.__dict__); b.V=Baby(a); return a,b
# ---------------------------------------------------------------- the egg, whole or breaking
import f1 as _f1
EGG=_f1.EGG
def _pieces():
    P,N,M=EGG; P,N,M=cutup(P,N,M,.10); c=np.ascontiguousarray(P.mean(1).astype(F)); q=np.empty(len(c),np.int32); lib.cells(len(c),pp(c),cf(3.6),pp(q)); u,i=np.unique(q,return_inverse=True); ctr=np.stack([np.bincount(i,c[:,k])/np.bincount(i) for k in range(3)],1).astype(F); inn=reg([[*hx('#8c6a9c'),*(hx('#7a4a30')*.10),.15,0]]); hot=reg([[*hx('#d8ffc8'),*(hx('#7dff5a')*.9),.2,0]]); return P,N,M,i,ctr,P-N*.035,inn,hot
PC=_pieces(); EC=V3(0,0,.78); HOLE=V3(.20,.56,1.10); FOOT=V3(-.27,.545,.62)
_d=lambda c:np.linalg.norm(PC[4]-c,axis=1); HOLES={0:np.zeros(len(PC[4]),bool),1:_d(HOLE)<.215,2:_d(HOLE)<.27,3:(_d(HOLE)<.33)|(_d(FOOT)<.17)}
def egg(s,M,ages,hot=0.):
    """ages: seconds since each step of the shell breaking (stage 1,2,3), below 0 = not yet. Broken pieces drop to the ground beside the egg."""
    P,N,m,i,ctr,Pi,inn,ht=PC; gone=np.zeros(len(ctr),bool); mv_=np.zeros((len(ctr),3),F); ang=np.zeros(len(ctr),F); q=np.random.default_rng(8); r1,r2=q.uniform(.7,1.3,len(ctr)),q.uniform(3,8,len(ctr)); lay=np.zeros(len(ctr),bool)
    for st in(1,2,3):
        a=ages[st-1]; new=HOLES[st]&~HOLES[st-1] if st>1 else HOLES[1]
        if a<=0: continue
        for c in np.where(new)[0]:
            d=nrm(ctr[c]-EC); w=max(0,a-.05*(c%4)); f=ctr[c,2]-.03; tf=math.sqrt(max(.01,2*f/6.)); u=min(w,tf); mv_[c]=d*V3(1,1,0)*1.1*r1[c]*u+V3(0,0,-3.*u*u); ang[c]=r2[c]*u
    if hot: s.CW[EGG[2].min():EGG[2].min()+2,3:6]+=hx('#5aff4a')*.20*hot; s.CW[inn,3:6]+=hx('#7dff5a')*.6*hot
    ax=nrm3(q.normal(0,1,(len(ctr),3))).astype(F); K=np.zeros((len(ax),3,3),F); K[:,0,1],K[:,0,2],K[:,1,0],K[:,1,2],K[:,2,0],K[:,2,1]=-ax[:,2],ax[:,1],ax[:,2],-ax[:,0],-ax[:,1],ax[:,0]; A=ang[:,None,None]; R=(np.eye(3,dtype=F)[None]+np.sin(A)*K+(1-np.cos(A))*(K@K)).astype(F); f_=lambda Q:(np.einsum('nij,nkj->nki',R[i],Q-ctr[i][:,None])+(ctr[i]+mv_[i])[:,None]).astype(F); Nn=np.einsum('nij,nkj->nki',R[i],N).astype(F); s.put((f_(P),Nn,m),M); s.put((f_(Pi)[:,::-1].copy(),-Nn[:,::-1].copy(),m*0+inn),M)
nrm3=lambda a:a/(np.linalg.norm(a,axis=1,keepdims=True)+1e-9)
def inegg(s,a,clip,t,ME,look='nyx',k=.44,wid=.33,out=0.,yaw=0,dy=(0,0,0),pitch=0):
    """Nyx curled up inside: her head at the hole; everything that would stick out of the egg is cut away"""
    h=HOLE; d=nrm(h-EC); rz=math.degrees(math.atan2(d[1],d[0])); R=RZ(rz+yaw)@RY(-8+pitch); hd=V3(.90,0,.27); org=h+d*(-.03+out)-R@(hd*k)+V3(*dy); M=ME@Mx(R*k,org); s.actor(a,clip,t,M,look); P=s.P[-1].reshape(-1,3,3); I=np.linalg.inv(ME); L=P.mean(1)@I[:3,:3].T+I[:3,3]; q=L-EC; e=np.sqrt((q[:,0]/.60)**2+(q[:,1]/.60)**2+(q[:,2]/.82)**2); al=(L-EC)@d; pr=np.linalg.norm((L-EC)-al[:,None]*d,axis=1); keep=(e<.93)|((al>.42)&(pr<wid)); s.P[-1]=s.P[-1][keep]; s.N[-1]=s.N[-1][keep]; s.M[-1]=s.M[-1][keep]
# ---------------------------------------------------------------- lines: S siren (italic), F Flex, N Nyx, M mother, B a baby, X the prompts
TINT={'S':(196,226,255),'F':(214,255,206),'N':(232,212,255),'M':(190,246,240),'B':(255,230,170),'O':(255,232,200)}
def post2(f,t,fr,END,subs=(),**k): return lines2(post(f,t,fr,END,(),**k),t,subs)
def lines2(im,t,subs):
    for a,b,x in subs:
        if a<=t<b:
            w,x=x[0],x[2:]; al=int(255*max(0,min(1,(t-a)/.16,(b-t)/.18))); fn=FT(40,'MediumItalic' if w=='S' else 'Medium'); I=Image.fromarray(im).convert('RGBA'); L=Image.new('RGBA',I.size); D=ImageDraw.Draw(L); rows=x.split('\n'); y0=H-112-52*(len(rows)-1)
            for j,q in enumerate(rows): y=y0+52*j; D.text((W/2,y+3),q,font=fn,anchor='mm',fill=(0,0,0,int(al*.55)),stroke_width=7,stroke_fill=(0,0,0,int(al*.40))); D.text((W/2,y),q,font=fn,anchor='mm',fill=(*TINT[w],al),stroke_width=2,stroke_fill=(8,10,22,al))
            im=np.array(Image.alpha_composite(I,L).convert('RGB'))
    return im
def script(rows,t0=0): return [(a+t0,b+t0,x) for a,b,x in rows]

def asleep(s,a,k,look='nyx',dim=.45):
    """eyes shut: the lids come down, then the eye itself takes the lid's colour; the whole little body goes darker"""
    a.V.k=(a.V.k[0],1.16-.16*sm(k,0,.5),*a.V.k[2:]); o,n=a.look[look]; lid=s.CW[a.mat(look,'violet')].copy(); q=sm(k,.35,.95)
    for nm in('eyeo','iris','irisl','pupil','white'): m=a.mat(look,nm); s.CW[m,:3]=s.CW[m,:3]*(1-q)+lid[:3]*q; s.CW[m,3:6]*=1-q; s.CW[m,6]*=1-.6*q
    s.CW[o:o+n,:3]*=1-dim*k; s.CW[o:o+n,3:6]*=1-.8*k
