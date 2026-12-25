# writes down every camera and character move of the second version, for Unity. python3 rec2.py <film> <name>
import sys,json,math,os; f,name=sys.argv[1:3]; sys.argv=['x']; import numpy as np
import mv,mv2
r3=lambda p:[round(float(v),3) for v in p]; INV=lambda p:r3((-p[0],p[2],-p[1])); D=lambda v:[round(float(q),4) for q in(-v[0],v[2],-v[1])]
def W0(M,nose): k=float(np.cbrt(np.linalg.det(M[:3,:3]))); return INV(M[:3,3]),D(M[:3,:3]@np.array(nose)/k),D(M[:3,2]/np.linalg.norm(M[:3,2])),round(k,3)
cur=None; Z=np.zeros((mv.H,mv.W,3),np.float32); MODS=[]
def nm(a):
    for m in MODS:
        for k,v in vars(m).items():
            if v is a: return {'NX':'nyx','_n':'nyx','BB':'babynyx','FX_':'flex','FX3':'flex','FX2':'flex','FXG':'flex','BO':'bolt','SC':'scout','CA':'captain','SI':'siren','EL':'elder','GR':'granny','SP':'sprout','TR':'trickster','OW':'owl'}.get(k,k)
    return '?'
def camrow(cm): return dict(pos=INV(cm[:3]),fwd=D(cm[9:12]),up=D(cm[6:9]),fov=round(2*math.degrees(math.atan(mv.H*mv.SS/2/cm[12])),2))
def init(s,cm): s.cm=cm; s.P=[];s.N=[];s.M=[];s.L=[];s.gems=[]; s.CW=np.zeros((4000,8),np.float32); s.f=Z.copy(); s.ds=np.full((mv.H,mv.W),1e7,np.float32); s.fo=cm[12]/mv.SS; cur['cam']=camrow(cm)
def actor(s,a,seq,t,M,look=''):
    n=nm(a); n=look if look in('mom','kid0','kid1','kid2') else n; seq=[(seq,0,1,1)] if isinstance(seq,str) else seq; i=max([k for k,q in enumerate(seq) if q[1]<=t] or [0]); c,t0,sp,lp=seq[i]; N=a.i[c][1]; u=(t-t0)*24*sp; u=u%N if lp else min(max(u,0),N-1); k=n; j=2
    while k in cur['a']: k=n+str(j); j+=1
    cur['a'][k]=[*W0(M,(1,0,0) if n in('nyx','mom','babynyx') or n.startswith('kid') else (0,-1,0)),c,round(u/24,3)]; X=a.X[a.i[c][0]+int(u)%N]; s.last=M; return [M@x for x in X] if X.ndim==3 else None
def orb(s,p,r,e,t,b=None,k=1.,rays=1.,world=True,**q): cur['g'].append([INV(p) if world else r3(p),round(float(r),3),int(e),round(float(k),2)])
def sockets(s,a,lv,t,look='',size=1.,b=None): cur['sock']=[round(float(v),2) for v in lv]; p=(s.last@np.array([0,-.26,1.4,1]))[:3]; o=[(p,np.array([0,-1.,0]),i//2,i%2,0) for i in range(10)]; s.sock=(o,size,t,b); return o
def render(s,L,A,foc=8,ap=.5,*q,**k): cur['focus']=round(float(foc),2); L=np.array(L).reshape(3,6); cur['light']=[[D(l[:3]),r3(l[3:])] for l in L]; cur['lamps']=[[INV(l[:3]),[round(float(v),2) for v in l[3:6]],round(float(l[6]),1)] for l in s.L][:14]; return s
S=mv.Shot; S.__init__=init; S.actor=actor; S.orb=orb; S.sockets=sockets; S.render=render; S.put=lambda s,*q,**k:None
for n in('dof','drawsockets','shine','spark','lines','fire','flame','blast','notes'): setattr(S,n,lambda s,*q,**k:s)
mv2.egg=lambda s,M,ages,hot=0.: cur.__setitem__('egg',[INV(M[:3,3]),round(float(np.cbrt(np.linalg.det(M[:3,:3]))),3),sum(a>0 for a in ages),round(float(hot),2),round(math.degrees(math.asin(max(-1,min(1,M[0,2]/np.linalg.norm(M[:3,2]))))),1)])
def inegg(s,a,clip,t,ME,look='nyx',k=.44,**q): c=[x for x in clip if x[1]<=t] or clip[:1]; cur['inegg']=[c[-1][0],round(t-c[-1][1],2),round(float(q.get('out',0)),3)]
mv2.inegg=inegg; mv2.asleep=lambda s,a,k,*q,**w: cur.__setitem__('eyes_shut',round(float(k),2))
for m in(mv,mv2): m.sky=lambda *q,**k:0; m.post=lambda f,*q,**k:Z; m.glow=lambda *q,**k:0
mv2.post2=lambda f,*q,**k:Z.astype(np.uint8); mv2.lines2=lambda im,*q:im
import gm
def gmrec(fr):
    t=fr/gm.FPS; s=gm.shot(t)
    if s=='C': cur['cam']=None; return Z
    cm,foc,ap=gm.camera(t,0); cur['cam']=camrow(cm); cur['focus']=round(float(foc),2); mk=lambda p,y,k:gm.Mx(gm.RZ(y)@np.eye(3)*k,p)
    for n,q in(('flex',gm.flex_at(t)),('bolt',gm.bolt_at(t))):
        if q: p,y,(c,u),k=q; cur['a'][n]=[*W0(mk(p,y,k),(0,-1,0)),c,round(float(u)/24,3)]
    for j,(k,p,y,ph) in enumerate(gm.greys(t)): cur['a']['grey%d'%j]=[*W0(mk(p,y,1.45),(0,-1,0)),'Run' if k=='run' else 'Aim '+k,round(t,3)]
    cur['a']['ship']=[*W0(gm.ship_at(t),(0,-1,0)),'hood %.0f'%gm.hood_a(t),0]; return Z
gm.frame=gmrec
m=__import__(f); MODS=[m]+[sys.modules[k] for k in('f9b','fa','fa2','ck','f6','stream','mv2') if k in sys.modules]
if f=='fb2': m.NEST=None
END=getattr(m,'END2',m.END); out=dict(name=name,seconds=END,fps=24,axes='Unity metres: x right, y up, z forward',camera=[],focus=[],actors={},heartglows=[],sockets=[],egg=[],light=[],lamps=[],subtitles=[dict(start=a,end=b,who={'S':'Siren (narrator)','F':'Flex','N':'Nyx','M':'Mother','B':'Baby','O':'Great Owl'}.get(x[0] if x[1]==':' else '',''),text=x[2:] if x[1]==':' else x) for a,b,x in getattr(m,'SUB',[])]); ls=le=lk=None
for i in range(int(round(END*24))):
    cur=dict(cam=None,a={},g=[]); m.frame(i); q=cur['cam']; out['camera'].append([*q['pos'],*q['fwd'],*q['up'],q['fov']] if q else None); out['focus'].append(cur.get('focus'))
    for n,a in cur['a'].items(): out['actors'].setdefault(n,[]).append([i,*a[0],*a[1],*a[2],a[3],a[4],a[5]])
    for g in cur['g']: out['heartglows'].append([i,*g[0],*g[1:]])
    if cur.get('sock')!=ls: ls=cur.get('sock'); out['sockets'].append([i,ls])
    e=[cur.get('egg'),cur.get('inegg'),cur.get('eyes_shut')]
    if e[0]: out['egg'].append([i,*e])
    if cur.get('light') and cur['light']!=lk: lk=cur['light']; out['light'].append([i,lk])
    if cur.get('lamps') and i%12==0: out['lamps'].append([i,cur['lamps']])
p='/tmp/gr/mv2out/%s.json'%name; json.dump(out,open(p,'w'),separators=(',',':')); print(name,len(out['camera']),sorted(out['actors']),len(out['heartglows']),os.path.getsize(p)//1024,'KB')
