# writes down every camera and character move of a movie, for Unity. python3 rec.py <film> <name>
import sys,json,math; f,name=sys.argv[1:3]; sys.argv=['x']; import numpy as np
INV=lambda p:[round(float(v),3) for v in(-p[0],p[2],-p[1])]; D=lambda v:[round(float(q),4) for q in(-v[0],v[2],-v[1])]
W0=lambda M,nose:(INV(M[:3,3]),D(M[:3,:3]@np.array(nose)/np.cbrt(np.linalg.det(M[:3,:3]))),D(M[:3,2]/np.linalg.norm(M[:3,2])),round(float(np.cbrt(np.linalg.det(M[:3,:3]))),3))
FR=[]; cur=None
if f!='gm':
    import mv
    class Stop(Exception): pass
    _i=mv.Shot.__init__
    def init(s,cm): _i(s,cm); cur['cam']=dict(pos=INV(cm[:3]),fwd=D(cm[9:12]),up=D(cm[6:9]),fov=round(2*math.degrees(math.atan(mv.H*mv.SS/2/cm[12])),2))
    ids={}
    def actor(s,a,seq,t,M,look=''):
        n=[k for k,v in vars(m).items() if v is a]; n={'NX':'nyx','FX_':'flex','BO':'bolt','SC':'scout','CA':'captain','SI':'siren','EL':'elder','GR':'granny','SP':'sprout','TR':'trickster','OW':'owl'}.get(n[0] if n else '?','?') if not look or look=='nyx' else look
        if isinstance(seq,str): seq=[(seq,0,1,1)]
        i=max([k for k,q in enumerate(seq) if q[1]<=t] or [0]); c,t0,sp,lp=seq[i]; N=a.i[c][1]; u=(t-t0)*24*sp; u=u%N if lp else min(max(u,0),N-1); k=n; j=2
        while k in cur['a']: k=n+str(j); j+=1
        p,fw,up,sc=W0(M,(1,0,0) if n in('nyx','mom') or n.startswith('kid') else (0,-1,0)); cur['a'][k]=[p,fw,up,sc,c,round(u/24,3)]; X=a.X[a.i[c][0]+int(u)%N]; return [M@x for x in X] if X.ndim==3 else None
    def gem(s,p,k,i,spin=0,lamp=1.2,world=False): cur['g'][str(i)]=[[round(float(v),3) for v in p] if not world else INV(p),round(float(k),3)]; s.gems.append((mv.uu(p),k,'#ffffff'))
    def render(s,L,A,foc=8,ap=.5,*q,**k): cur['focus']=round(float(foc),2); L=np.array(L).reshape(3,6); cur['light']=[[D(l[:3]),[round(float(v),3) for v in l[3:]]] for l in L]; cur['lamps']=[[INV(l[:3]),[round(float(v),2) for v in l[3:6]],round(float(l[6]),1)] for l in s.L][:14]; raise Stop
    mv.Shot.__init__=init; mv.Shot.actor=actor; mv.Shot.gem=gem; mv.Shot.render=render; mv.Shot.put=lambda s,g,M=None:None
    m=__import__(f)
    if f in('fa','fb'): m.NEST=None
    for i in range(int(round(m.END*24))):
        cur=dict(cam=None,a={},g={})
        try: m.frame(i)
        except Stop: pass
        FR.append(cur)
    subs=getattr(m,'SUB',None); END=m.END
else:
    import gm as m
    for i in range(int(m.END*24)):
        t=i/24; cur=dict(cam=None,a={},g={}); s=m.shot(t)
        if s!='C':
            cm,foc,ap=m.camera(t,0); cur['cam']=dict(pos=INV(cm[:3]),fwd=D(cm[9:12]),up=D(cm[6:9]),fov=round(2*math.degrees(math.atan(1080/cm[12])),2)); cur['focus']=round(float(foc),2); mk=lambda p,y,k:m.Mx(m.RZ(y)@np.eye(3)*k,p)
            for n,q in(('flex',m.flex_at(t)),('bolt',m.bolt_at(t))):
                if q: p,y,(c,u),k=q; cur['a'][n]=[*W0(mk(p,y,k),(0,-1,0)),c,round(float(u)/24,3)]
            for j,(k,p,y,ph) in enumerate(m.greys(t)): cur['a']['grey%d'%j]=[*W0(mk(p,y,1.45),(0,-1,0)),'Run' if k=='run' else 'Aim '+k,round(t,3)]
            S=m.ship_at(t); cur['a']['ship']=[*W0(S*np.array([[1,1,1,1]]),(0,-1,0)),'hood %.0f'%m.hood_a(t),0]
        FR.append(cur)
    END=m.END
# only what changes, 24 times a second, rows instead of names
out=dict(name=name,seconds=END,fps=24,axes='Unity metres: x right, y up, z forward. fwd = where the nose points, up = its back',camera=[],focus=[],actors={},heartglows={},light=[],lamps=[]); last=None
for i,c in enumerate(FR):
    q=c['cam']; out['camera'].append([*q['pos'],*q['fwd'],*q['up'],q['fov']] if q else None); out['focus'].append(c.get('focus'))
    for n,a in c['a'].items(): out['actors'].setdefault(n,[]).append([i,*a[0],*a[1],*a[2],a[3],a[4],a[5]])
    for n,a in c['g'].items(): out['heartglows'].setdefault(n,[]).append([i,*a[0],a[1]])
    if c.get('light') and c['light']!=last: last=c['light']; out['light'].append([i,last]); 
    if c.get('lamps') and i%12==0: out['lamps'].append([i,c['lamps']])
p='/tmp/gr/mvout/%s.json'%name; json.dump(out,open(p,'w'),separators=(',',':')); import os; print(name,len(FR),sorted(out['actors']),os.path.getsize(p)//1024,'KB','cuts',sum(1 for a,b in zip(out['camera'],out['camera'][1:]) if a and b and np.linalg.norm(np.array(a[:3])-b[:3])>1.2))
