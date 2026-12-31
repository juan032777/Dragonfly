import os
exec(open('/tmp/dk/parts.py').read())
A='/tmp/bl/a2'
def fl(o,c): o.data.materials.append(MATS.setdefault(c,flat(c,c))); return o
def quad(P,c): b=bmesh.new(); b.faces.new([b.verts.new(p) for p in P]); me=bpy.data.meshes.new('q'); b.to_mesh(me); b.free(); o=bpy.data.objects.new('q',me); bpy.context.collection.objects.link(o); return fl(o,c)
def blob(x,y,rx,ry,c,z=.012): quad([(x+math.cos(a)*rx,y+math.sin(a)*ry,z) for a in[k/36*math.tau for k in range(36)]],c)
def circ(x,y,z,r,c,sx=1): o=quad([(x+math.cos(a)*r*sx,y,z+math.sin(a)*r) for a in[k/64*math.tau for k in range(64)]],c); return o
def trunk(x,y,r,H,col,col2,lean=0,seed=0,line=.03,M_=None,roots=5,top=False):
    q=random.Random(seed); Q=(M_ or T((x,y,0))); P=spl([(0,0,-.4),(q.uniform(-.2,.2)*r,0,H*.3),(lean*.5+q.uniform(-.3,.3)*r,0,H*.65),(lean,0,H)],7)
    tube(P,[r*1.35,r*1.02,r*.92,r*.86,r*.80],col,Q,line,18)
    for k in range(roots): a=k/roots*math.tau+q.uniform(-.3,.3)+.5; d=V((math.cos(a),math.sin(a),0)); L=r*q.uniform(1.7,2.5); tube(spl([d*r*.55+V((0,0,H*.10+r*.7)),d*r*1.05+V((0,0,r*.45)),d*L+V((0,0,-.12))],6),[r*.40,r*.30,r*.10],col,Q,line,10)
    for k in range(4): a=math.pi/2+q.uniform(-.9,.9); z0=q.uniform(.2,.75)*H; tube([V((math.cos(a)*r*.93+lean*.3*z0/H,math.sin(a)*r*.93,z0)),V((math.cos(a+.08)*r*.93+lean*.5*z0/H,math.sin(a)*r*.95,z0+H*.10)),V((math.cos(a-.05)*r*.92+lean*.6*z0/H,math.sin(a)*r*.93,z0+H*.2))],[.02,r*.055,.01],col2,Q,0,6)
    return Q@P[-1]
def shroom(x,y,k,c,line=.02):
    M_=T((x,y,0))@K(k); tube([(0,0,-.1),(.04,0,.4),(0,0,.7)],[.13,.10,.09],'#cfc6e6',M_,line/k,10); C=M_@T((0,0,.62)); dome(C,(.48,.48,.36),c,line/k); [ball((math.cos(a)*.30,math.sin(a)*.30,.24),(.06,.06,.05),'#f4ecff',C,0) for a in(.9,1.7,2.4)]
def bush(x,y,k,cols,seed,line=.02):
    q=random.Random(seed)
    for i in range(9): a=i/9*math.tau+q.uniform(-.2,.2); d=V((math.cos(a),math.sin(a),0)); e=q.uniform(.8,1.15); P=[d*(e*1.3*t)+V((0,0,e*(1.9*t-1.35*t*t))) for t in[j/9 for j in range(10)]]; blade(P,lambda t:.30*math.sin(min(1,t*1.1+.06)*math.pi)**.7*(1-t*.3)+.01,cols[i%len(cols)],T((x,y,0))@K(k),line)
def puff(x,y,z,r,c,line=.03): ball((x,y,z),(r,r*.7,r),c,Matrix(),line)
def leafcloud(x,y,z,k,cols,seed,line=.03,n=9):
    q=random.Random(seed)
    for i in range(n): ball((x+q.uniform(-1.5,1.5)*k,y+q.uniform(-.5,.5)*k,z+q.uniform(-.35,.45)*k),(q.uniform(.7,1.1)*k,.6*k,q.uniform(.45,.65)*k),cols[i%len(cols)],Matrix(),line)
def spark(p,r,c='#ffe07a'):
    b=bmesh.new(); R=[(math.cos(k*math.pi/4)*(r if k%2==0 else r*.28),math.sin(k*math.pi/4)*(r if k%2==0 else r*.28)) for k in range(8)]; b.faces.new([b.verts.new((x,0,z)) for x,z in R]); me=bpy.data.meshes.new('s'); b.to_mesh(me); b.free(); o=bpy.data.objects.new('s',me); bpy.context.collection.objects.link(o); o.location=p; fl(o,c)
def fox(M_,clip,fr,line=.012): return char('MysticFoxLite',clip,fr,M_,line,'Night')
