import os
exec(open('/tmp/dk/base.py').read().split("if __name__=='__main__'")[0])
GR,GD,CH,CR,WG,WD,BI,B2,CO,CD,CI,ST='#2f9a63','#1f6f4b','#a5613a','#f6ead2','#c9b291','#8f7458','#ffb02e','#e98a1e','#8a5a34','#5f3a22','#fff3da','#5b7f3a'
def dome(M_,r,col,line,cut=0.0,inner=CI):
    b=bmesh.new(); bmesh.ops.create_uvsphere(b,u_segments=32,v_segments=20,radius=1); bmesh.ops.bisect_plane(b,geom=b.verts[:]+b.edges[:]+b.faces[:],plane_co=(0,0,cut),plane_no=(0,0,-1),clear_outer=True); bmesh.ops.holes_fill(b,edges=[e for e in b.edges if e.is_boundary]); bmesh.ops.transform(b,matrix=Matrix.Diagonal((*r,1)),verts=b.verts); return ob(b,col,M_,line)
def ringt(c,R,r,col,M_,line,rot=Matrix(),sx=1,sy=1,n=40):
    P=[c+(rot@V((math.cos(a)*R*sx,math.sin(a)*R*sy,0))) for a in[k/n*math.tau for k in range(n)]]; b=bmesh.new(); L=[]
    for i,p in enumerate(P):
        t=(P[(i+1)%n]-P[i-1]).normalized(); u=(rot@V((0,0,1))).normalized(); w=t.cross(u); L.append([b.verts.new(p+(u*math.cos(a)+w*math.sin(a))*r) for a in[k_/10*math.tau for k_ in range(10)]])
    for i in range(n): [b.faces.new((L[i][k],L[i][(k+1)%10],L[(i+1)%n][(k+1)%10],L[(i+1)%n][k])) for k in range(10)]
    return ob(b,col,M_,line)
def blade(P,w,col,M_,line=.015,nn=(0,0,1),th=.012):
    """flat leaf along the points; w(t) half width"""
    P=[V(p) for p in P]; N=len(P); b=bmesh.new(); T_,B_=[],[]
    for i,p in enumerate(P):
        t=(P[min(N-1,i+1)]-P[max(0,i-1)]).normalized(); s=t.cross(V(nn)).normalized(); u=s.cross(t).normalized(); q=w(i/(N-1)); T_.append([b.verts.new(p+s*q-u*q*.35+u*th),b.verts.new(p+u*th),b.verts.new(p-s*q-u*q*.35+u*th)]); B_.append([b.verts.new(p+s*q-u*q*.35-u*th),b.verts.new(p-u*th),b.verts.new(p-s*q-u*q*.35-u*th)])
    for i in range(N-1):
        for k in(0,1): b.faces.new((T_[i][k],T_[i][k+1],T_[i+1][k+1],T_[i+1][k])); b.faces.new((B_[i][k],B_[i+1][k],B_[i+1][k+1],B_[i][k+1]))
        b.faces.new((T_[i][0],T_[i+1][0],B_[i+1][0],B_[i][0])); b.faces.new((T_[i][2],B_[i][2],B_[i+1][2],T_[i+1][2]))
    for e in(0,N-1): b.faces.new((T_[e][0],B_[e][0],B_[e][1],T_[e][1])); b.faces.new((T_[e][1],B_[e][1],B_[e][2],T_[e][2]))
    return ob(b,col,M_,line,False)
def foot(c,yaw,M_,line,up=0):
    Q=M_@T(c)@RZ(yaw)@RX(up); b=bmesh.new(); R=[(-.05,-.05),(.05,-.05),(.14,.20),(.07,.17),(0,.24),(-.07,.17),(-.14,.20)]; t=[b.verts.new((x,y,.045 if y<.1 else .03)) for x,y in R]; o=[b.verts.new((x,y,0)) for x,y in R]; b.faces.new(t); b.faces.new(o[::-1]); n=len(R); [b.faces.new((t[i],o[i],o[(i+1)%n],t[(i+1)%n])) for i in range(n)]; ob(b,B2,Q,line,False)
def cocoface(M_,s=1):
    for x,z in((-.055,.0),(.055,.0),(0,-.075)): ball((x*s,0,z*s),(.026*s,.012*s,.028*s),CD,M_,0)
def duck(M_,mode='march',line=.014,step=0,look=0,lead=False):
    """Duck trooper, faces +y, about 1.45 m tall with helmet. march / chute / bonk"""
    L=[(-.17,.10,.04+.10*(step>0)),(.17,.10,.04+.10*(step<0))]
    if mode=='march': L=[(-.16,.20*step,.13*max(0,step)),(.16,-.20*step,.13*max(0,-step))]
    if mode=='chute': L=[(-.19,.20,-.06),(.19,.26,-.02)]
    if mode=='bonk': L=[(-.24,.55,.20),(.24,.55,.20)]
    if mode in('sling','throw'): L=[(-.18,.22,.04),(.18,-.16,.04)]
    if mode=='pick': L=[(-.20,.06,.04),(.20,.06,.04)]
    B=(M_@T((0,0,.36))@RX({'pick':-40,'throw':9,'sling':0}[mode])@T((0,0,-.36))) if mode in('pick','throw','sling') else M_ if mode!='bonk' else M_@T((0,-.05,-.20))@RX(12)
    for s,p in zip((-1,1),L):
        tube([(s*.15,.0,.34),(s*.16,(p[1])*.6,.20+p[2]*.6),(p[0],p[1]-.02,p[2]+.03)],[.052,.045,.04],B2,M_,line); foot((p[0],p[1],p[2]),-s*14,M_,line,{'chute':-22,'bonk':68}.get(mode,16 if p[2]>.05 else 0))
    ball((0,0,.58),(.34,.42,.34),CR,B,line); ball((0,.09,.67),(.315,.355,.27),CH,B,line*.8)
    for k in range(5): feather((0,-.34,.62),((k-2)*.22,-1,.62),.34-.03*abs(k-2),.08,GD if k%2 else CR,B,(0,-.5,1),line*.8,.02)
    tube(spl([(0,-.42,.74),(0,-.60,.90),(0,-.56,1.04),(0,-.47,.99)],6),[.045,.04,.03,.01],GD,B,line*.8)
    # strap of vine across the chest, with a shell for a badge
    ringt(V((0,.05,.66)),.36,.034,ST,B,line*.7,RY(38).to_3x3()@RX(8).to_3x3(),.97,1.06)
    ringt(V((0,.09,.935)),.185,.045,'#fffaf0',B,line*.8)
    H=B@T((0,.10,1.12))@RZ(look)@RX({'bonk':-10,'pick':24,'throw':-8}.get(mode,0)); ball((0,0,0),(.245,.255,.245),GR,H,line); ball((0,.02,-.09),(.235,.235,.19),GR,H,line*.6)
    # bill: wide and a little turned up; open when he shouts
    jaw={'march':10,'chute':22,'bonk':16,'throw':24,'sling':6,'pick':8}[mode]
    def bill(Q,col,th):
        b=bmesh.new(); prof=[(.0,.115,.075,.0),(.08,.125,.065,-.012),(.17,.145,.050,-.014),(.26,.160,.040,.008),(.325,.125,.032,.026),(.345,.05,.02,.034)]; R=[]
        for y,w,h,z in prof: R.append([b.verts.new((math.cos(a)*w,y,z+math.sin(a)*h*(th if math.sin(a)<0 else 1))) for a in[k/18*math.tau for k in range(18)]])
        for p,q in zip(R,R[1:]): [b.faces.new((p[k],p[(k+1)%18],q[(k+1)%18],q[k])) for k in range(18)]
        b.faces.new(R[0]); b.faces.new(R[-1]); ob(b,col,Q,line)
    bill(H@T((0,.205,-.055))@RX(5),BI,.35); bill(H@T((0,.185,-.095))@RX(-jaw)@K(.88),B2,.6)
    if mode in('chute','bonk','throw'): ball((0,.33,-.095),(.075,.11,.02),'#d8415a',H@T((0,.0,.0))@RX(-jaw*.35),0)
    for s in(1,-1): ball((s*.055,.375,.012),(.012,.02,.006),CD,H,0)
    for s in(1,-1):
        E=H@T((s*.112,.192,.052))@RZ(-s*15)
        ball((0,0,0),(.100,.062,.112),'#ffffff',E,line*.75)
        if mode=='bonk':
            for a in(45,-45): tube([V((math.cos(math.radians(a))*q*.055,.062,math.sin(math.radians(a))*q*.062)) for q in(-1,1)],[.014,.014],'#141020',E,0,8)
        else:
            ball((-s*.018,.047,-.008),(.045,.022,.060),'#141020',E,0); ball((-s*.018-.012,.064,.014),(.013,.007,.015),'#ffffff',E,0)
            tube([(s*.118,.040,.118),(0,.072,.082),(-s*.100,.072,.030)],[.018,.032,.022],GD,E,line*.6)
    C=H@T((0,-.02,.170))@RX(9 if mode!='bonk' else 20)@(RY(-14) if mode=='bonk' else Matrix()); dome(C,(.292,.300,.245),CO,line); ringt(V((0,0,.0)),.287,.030,CI,C,line*.8,sy=1.03)
    cocoface(C@T((0,.272,.105))@RX(22),1.0)
    for k in range(7): a=k*.9; feather((math.cos(a)*.03,math.sin(a)*.03,.236),(math.cos(a)*.7,math.sin(a)*.7,1),.10,.016,CD,C,(math.cos(a),math.sin(a),0),line*.5,.006)
    if lead: tube(spl([(0,.10,.22),(0,.02,.40),(0,-.14,.50),(0,-.32,.46)],6),[.03,.055,.05,.012],'#ff5a4e',C,line*.8)
    for s in(1,-1): tube(spl([(s*.275,.0,.15),(s*.245,.09,-.10),(s*.10,.13,-.235),(0,.14,-.25)],6),[.016,.016],CD,H,line*.4,8)
    # wings for arms
    def arm(s,A,E_,Wp,spread=1):
        tube(spl([A,E_,Wp],8),[.088,.088,.066],WG,B,line); d=(V(Wp)-V(E_)).normalized()
        for k in(-1,0,1): sd=d.cross(V((0,1,.3))).normalized(); feather(V(Wp)-d*.05,d+sd*k*.42*spread,.17,.042,WD if k else WG,B,(0,1,.3),line*.8,.022)
    if mode=='march':
        arm(1,(.27,.04,.82),(.44,.12,.62),(.30,.34,.52)); arm(-1,(-.27,.04,.82),(-.44,.18,.62),(-.33,.46,.72)); sling(B@T((-.30,.50,.72))@RZ(-8)@RX(-8),None,line); coconut((.17,.45,.62),.165,B,line*.9,(.1,1,.1))
    elif mode=='sling':
        arm(1,(.27,.04,.82),(.30,.42,.70),(-.14,.76,.66)); arm(-1,(-.27,.02,.82),(-.56,-.20,.88),(-.36,.20,.88)); sling(B@T((-.22,.84,.68)),V((-.08,-.46,.22)),line); coconut((-.30,.44,.90),.15,B,line*.9,(-.6,1,.2))
    elif mode=='pick':
        for s in(1,-1): arm(s,(s*.27,.06,.80),(s*.44,.36,.68),(s*.20,.72,.60),.8)
        coconut((0,.77,.70),.20,B,line,(.0,1,.5))
    elif mode=='throw':
        for s in(1,-1): arm(s,(s*.27,.0,.83),(s*.50,-.02,1.14),(s*.22,-.05,1.70),.6)
        coconut((0,-.04,1.86),.22,B,line,(.1,1,-.1))
    elif mode=='chute':
        for s in(1,-1): arm(s,(s*.27,.0,.83),(s*.46,.04,1.02),(s*.44,.04,1.36),.7)
    else:
        for s in(1,-1): arm(s,(s*.27,.0,.82),(s*.52,.10,.74),(s*.74,.20,.60),1.2)
        for k in range(5): a=k/5*math.tau; star(H@V((math.cos(a)*.46,math.sin(a)*.46,.50+.05*math.sin(a*2))),.085)
def star(p,r):
    b=bmesh.new(); P=[(math.sin(k*math.pi/5)*(r if k%2==0 else r*.45),math.cos(k*math.pi/5)*(r if k%2==0 else r*.45)) for k in range(10)]; f=[b.verts.new((x,.02,z)) for x,z in P]; g=[b.verts.new((x,-.02,z)) for x,z in P]; b.faces.new(f); b.faces.new(g[::-1]); [b.faces.new((f[i],g[i],g[(i+1)%10],f[(i+1)%10])) for i in range(10)]; ob(b,'#ffd84a',T(p),.012,False)
def sling(G,pull,line):
    W1,W2='#a9743f','#7d5228'; tube([(0,0,-.24),(0,0,.05)],[.036,.042],W1,G,line,12); tube([(0,0,-.13),(0,0,-.01)],[.047,.047],ST,G,line*.5,12)
    for s in(1,-1): tube(spl([(0,0,.03),(s*.09,0,.11),(s*.15,0,.21),(s*.155,0,.32)],6),[.042,.036,.030,.030],W1,G,line,12); ringt(V((s*.155,0,.28)),.032,.012,'#ff5a4e',G,line*.4)
    e=pull if pull else V((0,-.05,.13))
    for s in(1,-1): tube(spl([(s*.155,-.01,.28),(V((s*.155,0,.28))+e)*.5-(V((0,0,0)) if pull else V((0,.03,.05))),e+V((s*.07,0,0))],6),[.013,.011],'#ff5a4e',G,line*.4,8)
    ball(e,(.085,.03,.055),W2,G,line*.6)
def popper(G,line):
    BA,BK='#d9c36a','#a98d3c'; tube([(0,-.30,0),(0,.50,0)],[.062,.066],BA,G,line,18)
    for y in(-.12,.12,.36): ringt(V((0,y,0)),.064,.014,BK,G,line*.5,RX(90).to_3x3())
    ringt(V((0,.50,0)),.066,.022,'#ff5a4e',G,line*.6,RX(90).to_3x3()); ball((0,.505,0),(.05,.004,.05),CD,G,0)
    ball((0,-.36,-.02),(.115,.13,.115),CO,G,line); 
def chute(M_,cols=('#ff6a55','#fff3da'),line=.02,R=1.5,h=1.0,n=10):
    m=12; A=lambda i,j:(lambda a,t:V((math.cos(a)*R*math.sin(t)*(1-.05*math.cos(n*a)),math.sin(a)*R*math.sin(t)*(1-.05*math.cos(n*a)),h*math.cos(t)-(.10*(1-abs(math.sin(a*n/2)))*(j/m)**6))))(i/(n*6)*math.tau,j/m*math.pi*.52)
    for g in range(n):
        b=bmesh.new(); G=[[b.verts.new(A(g*6+i,j)) for j in range(m+1)] for i in range(7)]
        for i in range(6): [b.faces.new((G[i][j],G[i][j+1],G[i+1][j+1],G[i+1][j])) for j in range(m)]
        bmesh.ops.remove_doubles(b,verts=b.verts[:],dist=1e-4); bmesh.ops.recalc_face_normals(b,faces=b.faces[:])
        r=bmesh.ops.extrude_face_region(b,geom=b.faces[:]); bmesh.ops.translate(b,vec=(0,0,-.035),verts=[v for v in r['geom'] if isinstance(v,bmesh.types.BMVert)]); ob(b,cols[g%2],M_,line,True)
    ball((0,0,h+.02),(.13,.13,.08),'#ffd23a',M_,line)
    return [M_@A(g*6,m) for g in range(n)]
def drop(M_,cols,swing=0,line=.014):
    """a trooper hanging from his chute; M_ is where his feet are"""
    Q=M_@T((0,0,2.9))@RY(swing)@T((0,0,-2.9)); E=chute(Q@T((0,0,2.75)),cols,line*1.3); D=Q; duck(D,'chute',line)
    for i,p in enumerate(E): s=1 if (D.inverted()@p).x>0 else -1; tube([p,D@V((s*.45,.05,1.45))],[.012,.012],'#4a3a2c',Matrix(),0,6)

# ---------- plants ----------
def coconut(c,r,M_=Matrix(),line=.016,face=(0,1,0)):
    q=V(face).normalized().to_track_quat('Y','Z').to_matrix().to_4x4(); ball((0,0,0),(r,r,r*1.08),CO,M_@T(c)@q,line); [ball((x*r,.95*r,z*r),(.15*r,.10*r,.16*r),CD,M_@T(c)@q,0) for x,z in((-.28,.22),(.28,.22),(0,-.18))]
G1,G2,G3='#3fae54','#2c8b49','#7ccb4e'
def frond(p,d,L,sag,M_,col,line=.02,w=.55,n=26):
    d=V(d).normalized(); P=[V(p)+d*L*t+V((0,0,1))*(L*.34*math.sin(t*1.5)-L*sag*t*t) for t in[i/n for i in range(n+1)]]
    wd=lambda t:w*(math.sin(min(1,t*1.25+.10)*math.pi*.5)*(1-t**3.2)+.02)*(1.0 if int(round(t*n))%2 else .62); blade(P,wd,col,M_,line); tube(P[:-2],[.055,.012],G3,M_@T((0,0,.03)),0,6)
def palm(M_,H=7,bend=(1.6,.3),seed=0,fr=9,L=3.4,nuts=3,line=.03,facing=(0,1,0)):
    q=random.Random(seed); P=spl([(0,0,-.3),(bend[0]*.12,bend[1]*.12,H*.33),(bend[0]*.45,bend[1]*.45,H*.70),(bend[0],bend[1],H)],10); N=len(P)
    b=[]; m=int(H*2.2)
    for k in range(m):       # a trunk of rings, each one a little cup
        t0,t1=k/m*(N-1),(k+1)/m*(N-1); f=lambda t:P[min(N-1,int(t))].lerp(P[min(N-1,int(t)+1)],t-int(t)); a,c=f(t0),f(t1); r=.30-.13*k/m+(.12 if k==0 else 0); tube([a,c+(c-a)*.12],[r*.90,r*1.10],'#b98b5e' if k%2 else '#a97a4f',M_,line,14)
    top=P[-1]
    for k in range(fr): a=k/fr*math.tau+q.uniform(-.2,.2); frond(top,(math.cos(a),math.sin(a),.12+.25*(k%2)),L*q.uniform(.88,1.08),.62+.16*(1-k%2),M_,(G1,G2)[k%2],line,.52)
    for k in range(nuts): a=q.uniform(0,6.28) if nuts>4 else math.pi/2+(k-(nuts-1)/2)*.9; coconut(top+V((math.cos(a)*.30,math.sin(a)*.30,-.30-.08*(k%2))),.24,M_,line,(math.cos(a),math.sin(a),-.1))
    return M_@top
def pineapple(M_,s=1,line=.016,opened=False,plant=True):
    q=random.Random(3)
    if plant:
        for k in range(13): a=k/13*math.tau+.2; e=1.0 if k%2 else .75; d=V((math.cos(a),math.sin(a),0)); P=[d*(.10+e*.85*t)+V((0,0,.12+e*(1.25*t-1.05*t*t))) for t in[i/8 for i in range(9)]]; blade(P,lambda t:.085*(1-t**1.8)+.004,(G2,'#3f9f63')[k%2],M_,line)
    z0=.85; hh=.46; rr=.33
    ball((0,0,z0),(rr,rr,hh),'#e39a26',M_,line)
    rows=8
    for i in range(rows):
        t=(i+.5)/rows; z=math.cos(t*math.pi)*hh*-1; r=rr*math.sin(t*math.pi); c=max(5,int(round(r/rr*13)))
        for j in range(c): a=(j+.5*(i%2))/c*math.tau; nn=V((math.cos(a)*r/rr**2,math.sin(a)*r/rr**2,z/hh**2)).normalized(); o=nn.to_track_quat('Z','Y').to_matrix().to_4x4()@RZ(45); ball((r*math.cos(a),r*math.sin(a),z0+z),(.062,.062,.038),'#ffc93a' if (i+j)%3 else '#ffb62e',M_,line*.35,o)
    Q=M_@T((0,0,z0+hh-.05)) if not opened else M_@T((.22,-.05,z0+hh+.36))@RY(26)
    if opened: ball((0,0,-.02),(.20,.20,.10),'#ffc93a',Q,line); ball((0,0,-.075),(.165,.165,.06),'#fff0a8',Q,0)
    for ring,(m,l,o) in enumerate(((6,.42,.75),(6,.50,.45),(4,.56,.16))):
        for k in range(m): a=k/m*math.tau+ring*.5; d=V((math.cos(a),math.sin(a),0)); P=[d*(.05+o*l*t*(.5+.6*t))+V((0,0,l*(t-.18*o*t*t))) for t in[i/6 for i in range(7)]]; blade(P,lambda t:.062*(1-t**1.6)+.004,(G2,G1,G3)[ring],Q,line*.9)
