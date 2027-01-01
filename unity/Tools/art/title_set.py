# The title screen's place (concepts/title-screen, P's yes of Jan 1) as meshes for the game: runs the picture's own scene script with simple shapes in place of Blender's.
# python3 title_set.py   -> Assets/FlexNyx/Resources/Realm/TitleSetTall.bytes, TitleSetWide.bytes (read by Scripts/Gameplay/Realm/TitleSet.cs, drawn by TitleSet.shader)
# A file: parts (name, corners, triangles). A corner: place 3 floats, normal 4 signed bytes (w 127 = light and shade), colour 4 bytes, uv 2 floats (how far it sways, its own beat; sway -1 = a spark).
import os, math, random, struct, bpy
import numpy as np
from mathutils import Vector as V, Matrix
HERE=os.path.dirname(os.path.abspath(__file__)); OUT=HERE+'/../../Assets/FlexNyx/Resources/Realm/'
T=lambda p: Matrix.Translation(p); RX=lambda a: Matrix.Rotation(math.radians(a),4,'X'); RY=lambda a: Matrix.Rotation(math.radians(a),4,'Y'); RZ=lambda a: Matrix.Rotation(math.radians(a),4,'Z'); K=lambda k: Matrix.Scale(k,4)
INK=(20,13,42); CAM=V((0,20,2.7)); PARTS={}; NOW=['set']; SW=[0.]; EXTRA={}
def part(): return PARTS.setdefault(NOW[0],([],[]))
def rgb(c): return tuple(int(c[i:i+2],16) for i in(1,3,5)) if isinstance(c,str) else c if c is INK else tuple(int(255*q) for q in c)
def put(P,N,F,c,lit,alpha=255,uv=None):
    vs,ix=part(); n=len(vs); c=rgb(c)
    for i,(p,q) in enumerate(zip(P,N)): vs.append((-p[0],p[2],-p[1],-q[0],q[2],-q[1],127 if lit else 0,*c,alpha,*(uv[i] if uv else (0,0))))
    ix.extend((a+n,d+n,b+n) for a,b,d in F)
def solid(P,N,F,c,M_,line,uv=None):
    P=[M_@V(p) for p in P]; R3=M_.to_3x3().inverted().transposed(); N=[(R3@V(q)).normalized() for q in N]; put(P,N,F,c,True,uv=uv)
    if line: k=line*M_.to_scale().x; put([p+q*k for p,q in zip(P,N)],N,[(a,d,b) for a,b,d in F],INK,False,uv=uv)
class Ob:                                   # what quad and circ give back: the script swaps the colour of a few of them
    def __init__(s,n0,n1): s.data=s; s.materials=s; s.n0,s.n1,s.g=n0,n1,NOW[0]
    def clear(s): pass
    def append(s,m):
        vs=PARTS[s.g][0]
        for i in range(s.n0,s.n1): v=vs[i]; vs[i]=v[:7]+m+v[11:]
def toon(n,c,sh=None,hi=None,alpha=1): return (*rgb(c),int(alpha*255))
def quad(P,c):
    P=[V(p) for p in P]; n0=len(part()[0]); n=len(P)
    if n>8 and n<100: m=sum(P,V((0,0,0)))/n; Q=[m]+P; F=[(0,1+i,1+(i+1)%n) for i in range(n)]
    else: Q=P; F=[(0,i,i+1) for i in range(1,n-1)]
    nr=sum(((Q[b]-Q[a]).cross(Q[d]-Q[a]) for a,b,d in F),V((0,0,0))); nr.normalize()
    if nr.dot(CAM-Q[0])<0: F=[(a,d,b) for a,b,d in F]
    put(Q,[nr]*len(Q),F,c,False); return Ob(n0,len(part()[0]))
def circ(x,y,z,r,c,sx=1): n=8 if r<1 else 20 if r<6 else 72; return quad([(x+math.cos(a)*r*sx,y,z+math.sin(a)*r) for a in[k/n*math.tau for k in range(n)]],c)
def blob(x,y,rx,ry,c,z=.012): quad([(x+math.cos(a)*rx,y+math.sin(a)*ry,z) for a in[k/20*math.tau for k in range(20)]],c)
def spl(P,n):
    P=[V(p) for p in P]; O=[]
    for i in range(len(P)-1):
        a,b,c,d=P[max(0,i-1)],P[i],P[i+1],P[min(len(P)-1,i+2)]
        for j in range(n): u=j/n; O.append(.5*((2*b)+(c-a)*u+(2*a-5*b+4*c-d)*u*u+(3*b-a-3*c+d)*u**3))
    return O+[P[-1]]
def size(M_,r): return M_.to_scale().x*r
def tube(P,r,c,M_=Matrix(),line=0,n=8):
    P=[V(p) for p in P]; n=max(5,min(n,int(7+size(M_,max(r))*12)))
    if len(P)>9: P=[P[round(i*(len(P)-1)/8)] for i in range(9)]
    N=len(P); rr=[(lambda t:r[int(t)]+(r[min(len(r)-1,int(t)+1)]-r[int(t)])*(t-int(t)))(i/(N-1)*(len(r)-1)) for i in range(N)]; A=[];B=[];F=[]; t0=(P[1]-P[0]).normalized(); u=t0.cross(V((0,1,0)) if abs(t0.y)<.9 else V((1,0,0))).normalized()
    for i in range(N):
        t=(P[min(N-1,i+1)]-P[max(0,i-1)]).normalized(); u=(u-t*u.dot(t)).normalized(); w=t.cross(u)
        for k in range(n): a=k/n*math.tau; d=u*math.cos(a)+w*math.sin(a); A.append(P[i]+d*rr[i]); B.append(d)
    for i in range(N-1):
        for k in range(n): a,b,d,e=i*n+k,i*n+(k+1)%n,(i+1)*n+(k+1)%n,(i+1)*n+k; F+=[(a,b,d),(a,d,e)]
    A+=[P[0],P[-1]]; B+=[-(P[1]-P[0]).normalized(),(P[-1]-P[-2]).normalized()]; F+=[(N*n,(k+1)%n,k) for k in range(n)]+[(N*n+1,(N-1)*n+k,(N-1)*n+(k+1)%n) for k in range(n)]; solid(A,B,F,c,M_,line)
def sphere(r,u,v,lo):
    A=[];B=[];F=[]
    for j in range(v+1):
        e=lo+(math.pi/2-lo)*j/v
        for i in range(u): a=i/u*math.tau; d=V((math.cos(a)*math.cos(e),math.sin(a)*math.cos(e),math.sin(e))); A.append(V((d.x*r[0],d.y*r[1],d.z*r[2]))); B.append(V((d.x/r[0],d.y/r[1],d.z/r[2])).normalized())
    for j in range(v):
        for i in range(u): a,b,d,e=j*u+i,j*u+(i+1)%u,(j+1)*u+(i+1)%u,(j+1)*u+i; F+=[(a,b,d),(a,d,e)]
    return A,B,F
def ball(p,r,c,M_=Matrix(),line=0):
    s=size(M_,max(r)); u=6 if s<.06 else 8 if s<.5 else 12 if s<3 else 16; A,B,F=sphere(r,u,max(3,u//2),-math.pi/2); solid([V(p)+a for a in A],B,F,c,M_,line,[(SW[0],p[0]*.7+p[2])]*len(A) if SW[0] else None)
def dome(M_,r,c,line=0):
    u=12 if size(M_,r[0])<1 else 20; A,B,F=sphere(r,u,u//3,0); n=len(A); A+=[a.copy() for a in A[:u]]+[V((0,0,0))]; B+=[V((0,0,-1))]*(u+1); F+=[(n+u,n+(k+1)%u,n+k) for k in range(u)]; solid(A,B,F,c,M_,line)
def blade(P,w,c,M_=Matrix(),line=0):
    P=[M_@V(p) for p in P]; k=M_.to_scale().x; n=4; P=[P[0]+(P[0]-P[0])]+[P[round(i*(len(P)-1)/(n-1))] if len(P)>n else spl(P,2)[min(4,round(i*4/(n-1)))] for i in range(1,n)]; A=[];B=[];F=[];LA=[];uv=[];z0=P[0].z; ph=P[0].x*.9+P[0].y*.3
    for i,p in enumerate(P):
        t=(P[min(n-1,i+1)]-P[max(0,i-1)]).normalized(); s=t.cross(V((0,1,0))).normalized(); q=w(i/(n-1))*k*.55; L=line*k; e=s*q; o=V((0,q*.35,0)); A+=[p-e,p+o,p+o,p+e]; B+=[(V((0,1,0))-s*.9).normalized()]*2+[(V((0,1,0))+s*.9).normalized()]*2; LA+=[p-s*(q+L)-V((0,.02,0))+t*(L if i==n-1 else 0),p+s*(q+L)-V((0,.02,0))+t*(L if i==n-1 else 0)]; uv+=[(.11*(p.z-z0),ph)]*4
    for i in range(n-1): a=i*4; F+=[(a,a+1,a+5),(a,a+5,a+4),(a+2,a+3,a+7),(a+2,a+7,a+6)]
    f=(A[1]-A[0]).cross(A[5]-A[0]).y>0; F=F if f else [(a,d,b) for a,b,d in F]; put(A,B,F,c,True,uv=uv); G=[(a,a+1,a+3) for a in range(0,2*n-2,2)]+[(a,a+3,a+2) for a in range(0,2*n-2,2)]; G=G if f else [(a,d,b) for a,b,d in G]; put(LA,[V((0,1,0))]*len(LA),G,INK,False,uv=[uv[i*4] for i in range(n) for _ in(0,1)])
def trunk(x,y,r,H,col,col2,lean=0,seed=0,line=.03,M_=None,roots=5,top=False):
    q=random.Random(seed); Q=(M_ or T((x,y,0))); P=spl([(0,0,-.4),(q.uniform(-.2,.2)*r,0,H*.3),(lean*.5+q.uniform(-.3,.3)*r,0,H*.65),(lean,0,H)],7); tube(P,[r*1.35,r*1.02,r*.92,r*.86,r*.80],col,Q,line,18)
    for k in range(roots): a=k/roots*math.tau+q.uniform(-.3,.3)+.5; d=V((math.cos(a),math.sin(a),0)); L=r*q.uniform(1.7,2.5); tube(spl([d*r*.55+V((0,0,H*.10+r*.7)),d*r*1.05+V((0,0,r*.45)),d*L+V((0,0,-.12))],6),[r*.40,r*.30,r*.10],col,Q,line,10)
    for k in range(4): a=math.pi/2+q.uniform(-.9,.9); z0=q.uniform(.2,.75)*H; tube([V((math.cos(a)*r*.93+lean*.3*z0/H,math.sin(a)*r*.93,z0)),V((math.cos(a+.08)*r*.93+lean*.5*z0/H,math.sin(a)*r*.95,z0+H*.10)),V((math.cos(a-.05)*r*.92+lean*.6*z0/H,math.sin(a)*r*.93,z0+H*.2))],[.02,r*.055,.01],col2,Q,0,6)
def bush(x,y,k,cols,seed,line=.02):
    q=random.Random(seed)
    for i in range(9): a=i/9*math.tau+q.uniform(-.2,.2); d=V((math.cos(a),math.sin(a),0)); e=q.uniform(.8,1.15); P=[d*(e*1.3*t)+V((0,0,e*(1.9*t-1.35*t*t))) for t in[j/9 for j in range(10)]]; blade(P,lambda t:.30*math.sin(min(1,t*1.1+.06)*math.pi)**.7*(1-t*.3)+.01,cols[i%len(cols)],T((x,y,0))@K(k),line)
def leafcloud(x,y,z,k,cols,seed,line=.03,n=9):
    q=random.Random(seed); SW[0]=.05
    for i in range(n): ball((x+q.uniform(-1.5,1.5)*k,y+q.uniform(-.5,.5)*k,z+q.uniform(-.35,.45)*k),(q.uniform(.7,1.1)*k,.6*k,q.uniform(.45,.65)*k),cols[i%len(cols)],Matrix(),line)
    SW[0]=0.
def spark(p,r,c='#ffe07a'):      # the normal holds the way out from its middle
    P=[(0,0)]+[(math.cos(k*math.pi/4)*(r if k%2==0 else r*.28),math.sin(k*math.pi/4)*(r if k%2==0 else r*.28)) for k in range(8)]; vs,ix=part(); n=len(vs); ph=random.Random(p[0]*99+p[2]).uniform(0,40)
    for a,b in P: vs.append((-p[0],p[2],-p[1],-a/.11,b/.11,0,0,*rgb(c),255,-1,ph))
    ix.extend((n,n+1+(i+1)%8,n+1+i) for i in range(8)); ix.extend((n,n+1+i,n+1+(i+1)%8) for i in range(8))
def build(wide,name):
    PARTS.clear(); NOW[0]='set'; src=open(HERE+'/concepts/title-screen/scripts/title.py').read(); src=src[src.index("WIDE=W>H"):src.index("if os.environ.get('RID'")]
    a=src.index("for r_,c,al in((1.42"); b=src.index("# thin clouds"); moon=src[a:b]; src=src[:a]+"GROUP('moon',lambda:None)\n"+moon+"GROUP('set',lambda:None)\n"+src[b:]
    a=src.index("if WIDE: [moth(*m_)"); b=src.index("for i in range(60): spark"); moths=src[a:b]; src=src[:a]+src[b:]
    def GROUP(n,f): NOW[0]=n
    g=dict(globals()); g.update(W=1688 if wide else 1170,H=780 if wide else 2100,GROUP=GROUP); exec(src,g); MX,MZ=g['MX'],g['MZ']
    for n,gold in(('mothblue',False),('mothgold',True)): NOW[0]=n; g['moth'](0,0,0,1,0,gold)
    P={k:([tuple(v) for v in vs],ix) for k,(vs,ix) in PARTS.items()}; P['moon']=([(v[0]+MX,v[1]-MZ,v[2]-146,*v[3:]) for v in P['moon'][0]],P['moon'][1])
    # a moth: its wings apart from its body, so they can beat
    for n in('mothblue','mothgold'):
        vs,ix=P.pop(n); W_=[i for i,v in enumerate(vs) if abs(v[2])<.0301]; 
        for s,tag in((1,'right'),(-1,'left'),(0,'body')):
            keep=[t for t in ix if (0 if not all(i in set(W_) for i in t) else (1 if sum(vs[i][0] for i in t)>0 else -1))==s] if len(vs)<4000 else ix; u=sorted({i for t in keep for i in t}); m={o:k for k,o in enumerate(u)}; P[n+tag]=([vs[i] for i in u],[tuple(m[i] for i in t) for t in keep])
    # leaves out what is turned away from the camera all the way down the path, and the corners nobody uses then
    vs,ix=P['set']; q=np.array([v[:3] for v in vs]); t=np.array(ix); a,b,d=q[t[:,0]],q[t[:,1]],q[t[:,2]]; nr=np.cross(b-a,d-a); see=np.zeros(len(t),bool); mid=(a+b+d)/3
    for c in((-.6,2.1,-20),(.6,2.1,-20),(0,3.4,-10),(1,3.4,-2),(1,3.4,8)): see|=np.einsum('ij,ij->i',nr,np.array(c)-mid)>0
    t=t[see]; u=np.unique(t); m=np.zeros(len(vs),int); m[u]=np.arange(len(u)); P['set']=([vs[i] for i in u],m[t].tolist())
    with open(OUT+name,'wb') as f:
        f.write(struct.pack('<i',len(P)))
        for k,(vs,ix) in P.items():
            f.write(struct.pack('<i',len(k))+k.encode()+struct.pack('<ii',len(vs),len(ix)*3)); q=np.array(vs,dtype=np.float64); d=np.zeros(len(vs),dtype=[('p','<f4',3),('n','i1',4),('c','u1',4),('u','<f4',2)]); d['p']=q[:,:3]; d['n'][:,:3]=np.clip(np.round(q[:,3:6]*127),-127,127); d['n'][:,3]=q[:,6]; d['c']=q[:,7:11]; d['u']=q[:,11:13]; f.write(d.tobytes()); f.write(np.array(ix,dtype='<i4').tobytes()); print(name,k,len(vs),'corners',len(ix),'triangles')
    return P
if __name__=='__main__':
    for w,n in((False,'TitleSetTall.bytes'),(True,'TitleSetWide.bytes')): P=build(w,n); print(os.path.getsize(OUT+n))
