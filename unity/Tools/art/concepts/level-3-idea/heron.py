import sys,os; sys.argv=['x',sys.argv[1],sys.argv[2],sys.argv[3],'new']; SUNV=(-.50,.62,.62)
exec(open('/tmp/show6.py').read()); import random, bmesh; R_=random.Random(8)
SUN.x,SUN.y,SUN.z=V(SUNV).normalized(); SHADE=(.60,.56,.84,1); LIT=(1.04,.98,.90,1)
hx=lambda h:[int(h[i:i+2],16)/255 for i in(1,3,5)]; TM={}
def tm(h):
    if h not in TM: TM[h]=toon('t'+h,hx(h),sh=(.52,.50,.80),hi=(1.05,1.0,.94))
    return TM[h]
def ob(bm,c,M_=Matrix(),line=.03,smooth=True):
    bmesh.ops.recalc_face_normals(bm,faces=bm.faces[:]); me=bpy.data.meshes.new('o'); bm.to_mesh(me); bm.free(); o=bpy.data.objects.new('o',me); bpy.context.collection.objects.link(o); o.matrix_world=M_; me.materials.append(tm(c)); me.materials.append(ink())
    for p in me.polygons: p.use_smooth=smooth
    if line: s=o.modifiers.new('i','SOLIDIFY'); s.thickness=line/M_.to_scale().x; s.offset=1; s.use_flip_normals=True; s.material_offset=1; s.use_rim=False
    return o
def ball(c,r,col,M_=Matrix(),line=.03,rot=None):
    b=bmesh.new(); bmesh.ops.create_uvsphere(b,u_segments=28,v_segments=18,radius=1); q=Matrix.Diagonal((*r,1)); bmesh.ops.transform(b,matrix=T(c)@(rot or Matrix())@q,verts=b.verts); return ob(b,col,M_,line)
def spl(P,n=8):
    O=[]; N=len(P)
    for i in range(N-1):
        a,b_,c,d=(V(P[max(0,min(N-1,i+k))]) for k in(-1,0,1,2))
        for j in range(n): t=j/n; O.append(.5*(2*b_+(c-a)*t+(2*a-5*b_+4*c-d)*t*t+(3*b_-a-3*c+d)*t**3))
    return O+[V(P[-1])]
def tube(P,r,col,M_=Matrix(),line=.03,n=16,sq=1.0):
    P=[V(p) for p in P]; b=bmesh.new(); R=[]; up=None; N=len(P)
    for i,p in enumerate(P):
        t=(P[min(N-1,i+1)]-P[max(0,i-1)]).normalized(); up=(V((1,0,0)) if up is None else up); up=(up-t*up.dot(t)).normalized(); w=t.cross(up); f=i/(N-1)*(len(r)-1); k=int(min(len(r)-2,f)); q=r[k]+(r[k+1]-r[k])*(f-k); R.append([b.verts.new(p+(up*math.cos(a)+w*math.sin(a)*sq)*q) for a in[k_/n*math.tau for k_ in range(n)]])
    for A_,B_ in zip(R,R[1:]): [b.faces.new((A_[k],A_[(k+1)%n],B_[(k+1)%n],B_[k])) for k in range(n)]
    b.faces.new(R[0]); b.faces.new(R[-1]); return ob(b,col,M_,line)
def feather(p,d,L,w,col,M_,nn,line=.03,th=.05):
    p,d,nn=V(p),V(d).normalized(),V(nn).normalized(); s=d.cross(nn).normalized(); b=bmesh.new(); out=[]
    for t,k in((0,.55),(.35,.95),(.7,1.0),(.88,.72),(1,.0)): out.append((t,k))
    ring=[p+d*L*t+s*w*k for t,k in out]+[p+d*L*t-s*w*k for t,k in out[-2::-1]]; top=[b.verts.new(q+nn*th) for q in ring]; bot=[b.verts.new(q-nn*th) for q in ring]; n=len(ring); b.faces.new(top); b.faces.new(bot[::-1]); [b.faces.new((top[i],bot[i],bot[(i+1)%n],top[(i+1)%n])) for i in range(n)]; return ob(b,col,M_,line,False)
BL,BD,BB,WH,NA,OR,YE='#5f7fae','#3b557f','#8fb0d8','#f4f0ea','#1d2744','#f08a2a','#ffd23a'
def heron(M_,flap=22,jaw=16,line=.05):
    """Faces +y, about 15 m from wingtip to wingtip."""
    ball((0,-.2,0),(1.15,2.1,1.05),BL,M_,line); ball((0,.35,-.25),(.95,1.45,.95),WH,M_,line)
    N=spl([(0,1.2,.15),(0,2.0,.0),(0,2.35,.75),(0,1.9,1.55),(0,2.15,2.35),(0,2.85,2.62)],7); tube(N,[.72,.52,.42,.36,.34,.40],WH,M_,line)
    for k in range(9): a=(k-4)*.17; feather((math.sin(a)*.55,1.55+.1*math.cos(a),.05),(math.sin(a)*.6,.25,-1),1.25-abs(k-4)*.10,.13,WH if k%2 else BB,M_,(0,1,.3),line*.7,.03)
    H=T((0,3.05,2.68))@RX(-14); ball((0,0,0),(.52,.72,.47),WH,M_@H,line)
    for s in(1,-1):
        ball((s*.36,.20,.12),(.20,.24,.21),YE,M_@H,line*.7); ball((s*.47,.30,.12),(.09,.12,.12),NA,M_@H,0); ball((s*.52,.38,.18),(.035,.035,.04),'#ffffff',M_@H,0)
        tube(spl([(s*.16,.58,.33),(s*.36,.42,.36),(s*.52,.05,.34),(s*.46,-.6,.42),(s*.36,-1.1,.52)],5),[.05,.13,.15,.13,.05],NA,M_@H,line*.7)
        for k in range(2): tube(spl([(s*.18,-.55,.28),(s*(.30+.1*k),-1.3,.55+.2*k),(s*(.22+.15*k),-2.1,.42+.42*k)],6),[.07,.09,.02],NA,M_@H,line*.7)
    tube([(0,.5,.02),(0,1.3,.06),(0,3.0,-.06)],[.27,.21,.015],OR,M_@H@T((0,0,.08))@RX(jaw*.45),line,14,.85); tube([(0,.45,-.10),(0,1.3,-.12),(0,2.75,-.04)],[.24,.17,.012],'#d96f1c',M_@H@RX(-jaw*.75),line,14,.75); ball((0,.62,-.05),(.17,.45,.10),'#b8354a',M_@H@RX(-jaw*.6),0)
    for s in(1,-1):          # wings: arm, then a row of covers and long dark fingers
        A=V((s*.75,.55,.45)); f=math.radians(flap); E_=A+V((s*3.1*math.cos(f),.55,3.1*math.sin(f))); W_=E_+V((s*3.0*math.cos(f*.25),-.55,3.0*math.sin(f*.25)-.1)); tube(spl([A,E_,W_],8),[.50,.42,.34,.22],BL,M_,line)
        pts=spl([A,E_,W_],12); m=len(pts); nn=V((-s*math.sin(f*.6),0,math.cos(f*.6)))
        for i in range(0,m,1):
            t=i/(m-1); p=pts[i]; d=V((s*(.06+.95*max(0,(t-.45)/.55)**1.6),-1+.55*max(0,(t-.6)/.4),-.10)); feather(p+V((0,-.1,-.10)),d,2.5+.5*math.sin(t*3)+.9*max(0,t-.6),.25,NA if t>.42 else BD,M_,nn,line*.8)
        for i in range(0,m,1): t=i/(m-1); d=V((s*(.05+.75*max(0,(t-.45)/.55)**1.6),-1+.35*max(0,(t-.6)/.4),-.04)); feather(pts[i]+V((0,.05,.02)),d,1.45,.23,BL,M_,nn,line*.7)
        for i in range(0,m,1): t=i/(m-1); d=V((s*(.05+.6*max(0,(t-.45)/.55)**1.6),-1,.0)); feather(pts[i]+V((0,.12,.12)),d,.80,.21,BB,M_,nn,line*.6)
        tube(spl([(s*.35,-1.5,-.5),(s*.42,-2.7,-.75),(s*.40,-4.3,-.62)],6),[.20,.12,.10],OR,M_,line*.8)
        for k in(-1,0,1): tube([(s*.40,-4.3,-.62),(s*.40+k*.22,-4.9,-.70),(s*.40+k*.30,-5.4,-.86)],[.09,.07,.02],OR,M_,line*.7)
    for k in range(5): feather((0,-1.9,.1),((k-2)*.20,-1,.0),1.5,.24,BD,M_,(0,0,1),line*.8)
def froglet(M_,c='#6cc04a',belly='#e8f3b0',line=.014,wide=1.0):
    """A handful of frog, faces +y, about .5 across."""
    ball((0,0,.20),(.25,.24,.20),c,M_,line); ball((0,.07,.15),(.20,.19,.14),belly,M_,0)
    for s in(1,-1):
        ball((s*.13,.10,.38),(.095,.09,.10),c,M_,line); ball((s*.135,.155,.395),(.070,.055,.075),'#ffffff',M_,0); ball((s*.128,.200,.395),(.036,.022,.045),'#141020',M_,0); ball((s*.128-.012,.219,.415),(.012,.008,.013),'#ffffff',M_,0)
        ball((s*.27,-.04,.10),(.10,.16,.10),c,M_,line); ball((s*.30,.13,.03),(.07,.11,.03),c,M_,line); tube([(s*.17,.13,.14),(s*.22,.22,.04)],[.045,.04],c,M_,line); ball((s*.23,.25,.03),(.05,.05,.025),c,M_,line)
    tube(spl([(-.13*wide,.215,.235),(-.06,.243,.20),(.06,.243,.20),(.13*wide,.215,.235)],5),[.007,.012,.007],'#1c3a1c',M_,0,6)
if __name__=='__main__' and os.environ.get('TEST'):
    heron(Matrix()); froglet(T((3.6,4,-1.2))@K(2.2)); shoot((9,15,2.2),(0,.6,.8),44,'#a9d4f2',6)
