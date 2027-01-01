src=open('/tmp/l5/boss.py').read(); exec(src[:src.index("if w=='p1'")])
globals().update(SHADE=(.66,.52,.60,1),LIT=(1.10,1.0,.84,1)); R=random.Random(4)
BR=['#a97a4e','#8f6441','#c0925c','#7c5538']; LV=['#5fb35a','#7fca62','#4a9a52','#f6a0b8']
KIN=dict(Fern=((.05,.25,.10),(.25,.62,.28),(.62,.90,.52),((.75,.95,.45),(.35,.80,.45))),Honey=((.45,.22,.03),(.95,.62,.12),(1,.86,.5),((1,.9,.45),(1,.62,.2))),Brook=((.03,.14,.40),(.16,.48,.92),(.60,.85,1),((.65,.95,1),(.25,.6,1))),Liora=((.74,.56,.28),(.97,.86,.58),(1,.97,.85),((1,.98,.85),(1,.86,.55))))
def kin(who,clip,fr,M_,L=.014):
    a,b,c,(w0,w1)=KIN[who]; old={k:dict(v) for k,v in TAB.items() if k.startswith('Nyx')}
    for k,v in TAB.items():
        if not k.startswith('Nyx'): continue
        q=k.split('_',1)[1]; n={'dviolet':a,'violet':b,'lilac':c,'dark':tuple(x*.35 for x in a),'saddle':a,'saddle2':b}.get(q)
        if q in('iris','irisl'): n=b if q=='iris' else c
        if who=='Liora' and q in('iris','irisl'): n=(1,.62,.14) if q=='iris' else (1,.86,.4)
        if q=='eyeo': n=tuple(x*.6 for x in a)
        if q.startswith('wing'): t=int(q[-1])/5; n=tuple(w0[i]*(1-t)+w1[i]*t for i in range(3))
        if n: v['color']=list(n)+([1] if len(v['color'])>3 else []); v['emission']=[x*.5 for x in n] if v['emissionStrength'] else v['emission']
    o=char('Nyx_HD',clip,fr,M_,L); [TAB[k].update(v) for k,v in old.items()]; return o
def dawn(x=0,z=13,r=18): circ(x,-90,z,r*1.45,'#ffc97a'); circ(x,-89,z,r,'#ffe7a8'); [circ(-42+i*3.0,-60,-6+R.uniform(-1.5,1.5),4.6,('#5fa06a','#4c8f63','#79b56a')[i%3],1.3) for i in range(29)]
def petals(n=40,x=(-8,8),z=(.6,9)):
    for i in range(n): a=R.uniform(0,6.28); feather((R.uniform(*x),R.uniform(-3,5),R.uniform(*z)),(math.cos(a),.2,math.sin(a)),R.uniform(.14,.26),.08,R.choice(['#ffb6cc','#ffd3de','#9be07a']),Matrix(),(0,1,0),.010,.01)
def note(x,y,z,k=1,c='#fff3b8'): tube([(x,y,z),(x,y,z+.62*k)],[.03*k,.03*k],c,Matrix(),0,5); ball((x+.10*k,y,z),(.13*k,.03,.10*k),c,Matrix(),0); tube([(x,y,z+.62*k),(x-.22*k,y,z+.45*k)],[.04*k,.02*k],c,Matrix(),0,5)
BG='#f2a860'; NC='#7d5a3c'; e=w
def hollow(x,y,z,r):
    """a hole in the wood with the dark inside"""
    for k,c in enumerate(('#3a2418','#2a1912','#1d110d')): blob_=[(x+math.cos(a)*r*(1-.10*k)*1.25,y+.02*k,z+math.sin(a)*r*(1-.10*k)) for a in[j/40*math.tau for j in range(40)]]; quad(blob_,c)
    for k in range(18): a=k/18*math.tau; ball((x+math.cos(a)*r*1.33,y,z+math.sin(a)*r*1.06),(.42,.34,.36),('#9a6a44','#b5824f','#8a5c3a')[k%3],Matrix(),.022)
def woodwall(y=-2.2): 
    quad([(-30,y,-5),(30,y,-5),(30,y,20),(-30,y,20)],'#8a5c3a')
    for k in range(15): x=-11+k*1.6+R.uniform(-.2,.2); tube(spl([(x,y,-2),(x+R.uniform(-.4,.4),y+.1,2),(x+R.uniform(-.4,.4),y+.1,6),(x,y,12)],6),[R.uniform(.55,.9)]*2,('#9a6a44','#a8764c','#8f6140')[k%3],Matrix(),.03,10)
if e=='e1':    # the humming
    woodwall(); hollow(-3.9,-1.2,2.6,1.75); tube(spl([(-12,1.0,-.5),(-4,1.6,.1),(3,1.6,-.1),(12,1.0,-.6)],8),[.9,.85,.8,.9],'#7c5538',Matrix(),.034,16)
    for k in range(5): x=-5.3+k*.75; tube(spl([(x-.2,-.6,.6),(x+.15*(-1)**k,-.5,2.5),(x+.1,-.6,4.6)],6),[.15,.12,.14],('#b5824f','#a8764c')[k%2],Matrix(),.02,8)
    for c,x in(('#7fe08a',-4.9),('#ffd25a',-3.9),('#7ac4ff',-2.9)): halo(x,-.95,2.3,.75,tuple(hx(c)),.10,5); [ball((x+s*.17,-.85,2.4),(.11,.05,.14),'#fffbe8',Matrix(),0) for s in(1,-1)]
    P=[(-3.2,3.2),(-1.9,4.3),(-.4,4.0),(.9,4.9),(2.2,4.5)]; gl([(x,z-.25) for x,z in P],.03,T((0,1.0,0)),'#fff3b8'); [note(x,1.2,z,1.0) for x,z in P]
    char('Nyx_HD','Hover',5,T((2.9,1.6,3.3))@RZ(168)@K(1.45),.015); char('Flex_HD','Idle',8,T((1.0,2.9,.42))@RZ(-100)@K(1.25),.013); petals(20); shoot((.6,16,3.4),(.6,0,2.95),44,BG,SM)
if e=='e2':    # she opens it herself
    dawn(3); nest(1,True,BR,NC,150); owl('Watch',20,T((3.4,-4.2,.1))@RZ(160)@K(.72),mood='free') if 0 else owl('Calm',20,T((3.8,-4.6,.1))@RZ(160)@K(.70),mood='free')
    for k in range(16): a=k/16*math.pi; x=-3.9+math.cos(a)*2.5; tube(spl([(x,.2,-.2),(-3.9+math.cos(a)*2.2,-.6-.5*math.sin(a),1.8),(-3.9+math.cos(a)*(.9+.8*(k%2)),-1.0,3.3+.3*(k%3))],6),[.15,.12,.03],BR[k%4],Matrix(),.02,7)
    for s,x in((1,-.9),(-1,-6.9)): tube(spl([(-3.9+s*1.9,1.2,.1),(x,1.7,.8),(x+s*.5,1.9,2.0)],6),[.17,.13,.03],BR[1],Matrix(),.02,8); tube(spl([(-3.9+s*1.6,1.3,.05),(x-s*.3,2.0,.4),(x+s*.2,2.3,1.3)],6),[.15,.11,.03],BR[2],Matrix(),.02,8)
    blob(-3.9,.3,2.3,.9,'#3a2418',.16); kin('Fern','Hover',3,T((-2.3,.3,1.5))@RZ(38)@K(1.2)); kin('Honey','Hover',8,T((-3.9,1.5,1.0))@RZ(62)@K(1.15)); kin('Brook','Hover',11,T((-4.9,.2,2.4))@RZ(44)@K(1.15))
    petals(40); shoot((0,17.5,3.9),(0,0,3.7),45,BG,SM)
if e=='e3':    # nose to nose
    circ(0,-90,14,34,'#ffc97a'); circ(0,-89,14,24,'#ffe7a8'); [leafcloud(x,-14,z,2.2,LV,i+3,.04,12) for i,(x,z) in enumerate(((-10,1),(10,.6),(-5,-1.4),(5,-1.2),(0,-2)))]
    char('Nyx_HD','Hover',5,T((3.4,1.0,2.2))@RZ(152)@K(1.75),.015); kin('Fern','Hover',3,T((-3.5,.2,4.5))@RZ(22)@K(1.35)); kin('Honey','Hover',9,T((-2.6,1.2,2.6))@RZ(28)@K(1.40)); kin('Brook','Hover',6,T((-5.4,1.4,2.4))@RZ(24)@K(1.35)) if 0 else kin('Brook','Hover',6,T((-3.4,1.9,.75))@RZ(24)@K(1.3)); petals(30,z=(-.5,6)); shoot((0,16,3.0),(0,0,2.9),42,BG,SM)
if e=='e4':    # four eggs, one that stayed shut
    BG='#2a1d4a'; quad([(-60,-30,-30),(60,-30,-30),(60,-30,40),(-60,-30,40)],BG); [halo(0,-20,3.6,13,(1,.72,.36),.045,8)]; [circ(R.uniform(-16,16),-19,R.uniform(1,11),R.uniform(.03,.07),'#fff0c8') for _ in range(50)]
    for i in range(9): a=math.pi+i/8*math.pi; 
    tube(spl([(-5.5,.4,.2),(-2.5,1.3,-.35),(1.0,1.5,-.45),(4.2,1.0,-.2),(5.8,.2,.5)],8),[.55,.6,.62,.58,.4],'#6b4a5e',Matrix(),.03,14); [leaf_ for leaf_ in ()]
    for i,x in enumerate((3.9,2.2,.5)):
        c=('#7fe08a','#ffc24a','#6fb8ff')[i]; d=('#4fae60','#d9922a','#3f86d8')[i]; M_=T((x,1.5,.1)); b=bmesh.new(); bmesh.ops.create_uvsphere(b,u_segments=64,v_segments=40,radius=1); bmesh.ops.delete(b,geom=[v for v in b.verts if v.co.z>.12+.14*math.sin(7*math.atan2(v.co.y,v.co.x))],context='VERTS'); bmesh.ops.transform(b,matrix=Matrix.Diagonal((.55,.55,.72,1)),verts=b.verts); ob(b,c,M_@T((0,0,.5)),.02); ball((x,1.45,.55),(.47,.47,.10),d,Matrix(),0)
        tube([(x+.55,1.8,.0),(x+.75,1.9,.25),(x+.5,1.9,.3)],[.02,.16,.02],c,Matrix(),.014,5)
    ball((-1.9,1.6,.72),(.62,.58,.84),'#a78bea',Matrix(),.022); [ball((-1.9+x,2.12-abs(x)*.25,.72+z),(.09,.04,.07),'#7c5ccc',Matrix(),0) for x,z in((-.2,.3),(.18,.05),(-.1,-.3),(.3,.38),(-.34,-.02))]; halo(-1.9,.8,.75,1.9,(.72,.58,1),.07)
    kin('Liora','Hover',5,T((-1.2,-.6,3.7))@RY(18)@RZ(150)@K(1.75),.015) if 0 else kin('Liora','Hover',5,T((1.7,-.4,3.7))@RY(-20)@RZ(158)@K(1.7),.015)
    [note(-1.0-.55*k,1.4,2.2+.35*math.sin(k*1.7)+.1*k,.75) for k in range(4)]; shoot((0,15,2.7),(0,0,2.6),41,BG,SM)
if e=='e5':    # she leads them away
    BG='#141a3c'; circ(13,-90,24,8,'#fff1c6'); [circ(R.uniform(-50,50),-92,R.uniform(0,60),R.uniform(.1,.3),'#cfd9ff') for _ in range(80)]; [circ(-42+i*3.0,-60,-9+R.uniform(-1.5,1.5),4.6,('#232a55','#1d2349','#2a3263')[i%3],1.3) for i in range(29)]
    ball((4.6,-9,6.9),(5.6,2.6,1.15),'#2b2f45',Matrix(),.05); ball((4.6,-8.6,7.7),(2.5,1.6,1.05),'#454a68',Matrix(),.04); [ball((4.6+math.cos(a)*5.0,-9+math.sin(a)*2.35,6.65),(.30,.2,.18),'#ff4a3a',Matrix(),.02) for a in[.25+k/7*2.64 for k in range(8)]]; ball((4.6,-7.6,5.9),(1.5,1.0,.35),'#ff4a3a',Matrix(),.02)
    for k,al in((1,.13),(.6,.16)): shape([(4.9+.9*k,-7.4,5.7),(4.3-.9*k,-7.4,5.7),(-7.2-1.2*k,-7.3,-1.6),(-2.0+2.4*k,-7.3,-3.6)][::1],(1,.32,.28),al)
    halo(-3.9,-.5,3.0,3.0,(1,.90,.6),.07); kin('Liora','Hover',5,T((-3.4,1.2,2.9))@RY(14)@RZ(163)@K(1.5),.015)
    for k in range(4): z=2.5+.3*k; gl([(-.2+.3*k,z-.1),(1.6+.2*k,z-.5),(3.6,z-1.1),(6.5,z-1.6)],.035,T((0,1,0)),'#ffe9a8')
    for i,(x,c,g) in enumerate(((6.4,'#2c7a44',(.4,.9,.5)),(5.2,'#b57a1e',(1,.8,.3)),(4.1,'#2b62b0',(.4,.7,1)))): halo(x,1.7,.35,.55,g,.10,4); [ball((x+s*.13,2.0,.42),(.09,.05,.11),'#fffbe8',Matrix(),0) for s in(1,-1)]
    [bush(x,2.3,k,['#1f4a44','#193c3a','#2a5a50'],i) for i,(x,k) in enumerate(((7.2,1.0),(5.8,.8),(4.6,.75),(3.2,.9)))]; quad([(-40,20,-.1),(40,20,-.1),(40,-50,-.1),(-40,-50,-.1)],'#1a2145'); shoot((0,17,3.4),(0,0,3.5),44,BG,SM)
if e=='e6':    # all four
    dawn(0,13,20); nest(1,True,BR,NC,120); M6=lambda x,y,z,a,k=1.25,rx=0: T((x,y,z))@RZ(a)@RX(rx)@K(k)
    char('Nyx_HD','Hover',5,M6(.5,2.6,1.45,112,1.35),.015); kin('Fern','Hover',3,M6(3.3,1.4,1.9,152,1.45,8)); kin('Honey','Hover',8,M6(-2.5,1.6,1.7,30,1.40,-8)); kin('Brook','Hover',11,M6(-.3,-.6,3.3,64,1.35)); [spark((R.uniform(-3,3),3.6,R.uniform(.8,5)),R.uniform(.06,.16),'#fff6d0') for _ in range(20)]; petals(50); shoot((0,16,3.4),(0,0,2.9),40,BG,SM)
if e=='e7':    # Flex on the side, and her eye on him
    dawn(-5,10,17); nest(1,True,BR,NC,150); owl('Calm',20,T((3.9,-3.4,.1))@RZ(150)@K(.72),mood='free')
    tube(spl([(-2.6,3.3,-.6),(-1.4,3.4,.55),(.4,3.4,.75),(1.7,3.3,-.6)],8),[.5,.46,.44,.4],'#9a6a44',Matrix(),.03,14); char('Flex_HD','Ride',1,T((-.4,3.6,.72))@RZ(-118)@K(1.45),.014)
    for w_,x,y,z,a in(('Fern',-6.3,-5.2,4.0,20),('Honey',-7.6,-4.4,2.6,40),('Brook',-5.0,-6.2,2.9,10)): kin(w_,'Hover',4,T((x,y,z))@RZ(a)@K(.95))
    char('Nyx_HD','Hover',7,T((-3.9,-4.6,3.9))@RZ(190)@K(.9),.014); feather((-.55,4.1,3.95),(-.6,0,.5),.30,.10,'#ffb6cc',Matrix(),(0,1,0),.012,.01); petals(36); shoot((-.6,17.5,3.7),(-.6,0,3.55),45,BG,SM)
if e=='e8':    # the door to the fire
    BG='#3a4a86'; sky('#3a4a86',None,50); nest(1,True,BR,NC,150)
    quad([(math.cos(a)*4.0-1.6,-9.5,max(0,4.3+math.sin(a)*4.3)) for a in[j/60*math.tau for j in range(60)]],'#ff9a3c'); quad([(-1.6+math.cos(a)*2.6,-9.4,2.2+math.sin(a)*2.4) for a in[j/40*math.tau for j in range(40)]],'#ffc25a'); quad([(1.9,-9.3,0),(-.6,-9.3,4.6),(-1.1,-9.3,4.3),(-1.7,-9.3,4.7),(-5.1,-9.3,0)],'#5a2a3a'); quad([(-.6,-9.25,4.6),(-1.1,-9.25,4.3),(-1.7,-9.25,4.7),(-1.5,-9.25,3.3),(-1.0,-9.25,2.6),(-.9,-9.25,3.6)],'#ff5a2a')
    for q,r_ in((0,.85),(1,.55)): tube(spl([(3.2-q*.5,-8.8+q*.6,-.6),(3.4-q*.4,-8.8+q*.6,4),(1.6-q*.2,-8.8+q*.6,8.0-q*.4),(-1.6,-8.8+q*.6,9.2-q*.5),(-4.8+q*.2,-8.8+q*.6,8.0-q*.4),(-6.6+q*.4,-8.8+q*.6,4),(-6.4+q*.5,-8.8+q*.6,-.6)],9),[r_*1.2,r_,r_*.9,r_,r_*1.2],('#8a5c3a','#a8764c')[q],Matrix(),.034,14)
    [leafcloud(x,-8.4,z,.9,LV,i,.03,8) for i,(x,z) in enumerate(((2.6,8.3),(-5.8,8.2),(-1.6,9.9)))]
    owl('Calm',20,T((6.9,-6.4,.1))@RZ(150)@K(.66),mood='free'); rider(T((-1.1,1.0,3.3))@RZ(-104)@RY(-6)@K(1.25),'Glide',8)
    kin('Fern','Hover',3,T((3.4,2.6,2.6))@RZ(-140)@K(.95)); kin('Honey','Hover',8,T((-5.6,3.2,1.5))@RZ(-40)@K(.9)); kin('Brook','Hover',11,T((4.3,3.0,1.1))@RZ(-140)@K(.9)); petals(30); [ball((R.uniform(-5,3),-2,R.uniform(1,7)),(.05,.05,.05),'#ffb04a',Matrix(),0) for _ in range(26)]; shoot((0,17.5,3.9),(0,0,3.9),45,BG,SM)
