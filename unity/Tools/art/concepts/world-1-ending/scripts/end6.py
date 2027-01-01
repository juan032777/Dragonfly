exec(open('/tmp/l5/kinlib.py').read()); N2=lambda n,M_,l=.02: add(n,'KinProps',M_@RZ(180),l)
def leafbg(y=-14,n=5,k=2.2,z=0): [leafcloud(x,y,z+dz,k,LV,i+3,.04,12) for i,(x,dz) in enumerate(((-10,1),(10,.6),(-5,-1.4),(5,-1.2),(0,-2))[:n])]
def moonwood(BG='#1a1f45'):
    circ(9,-90,26,9,'#fff1c6'); circ(9,-91,26,13,'#333f7c'); [circ(R.uniform(-50,50),-92,R.uniform(0,60),R.uniform(.1,.3),'#cfd9ff') for _ in range(70)]
    for y,c,s,h in((-40,'#262f63',5.6,18),(-24,'#20285a',4.4,13)):
        x=-40
        while x<40: ww=R.uniform(.6,1.2)*(-y/26); quad([(x-ww,y,-1),(x+ww,y,-1),(x+ww*.6,y,h),(x-ww*.6,y,h)],c); circ(x,y+.1,h,2.6*(-y/26)+.6,c,1.5); x+=s*R.uniform(.8,1.3)
    quad([(-80,20,0),(80,20,0),(80,-60,0),(-80,-60,0)],'#232b58')
def mossbed(y=.6,w=5.5): blob(0,y,w,1.2,'#2f4a5c',.02); [ball((R.uniform(-w,w)*.9,y+R.uniform(-.9,.9),0),(R.uniform(.4,.9),.5,R.uniform(.12,.26)),R.choice(['#3a6a64','#2f5a58','#467a6c']),Matrix(),.016) for _ in range(16)]
if w=='g1':    # she stopped moving: Liora and the egg, close
    BG='#2a1d4a'; quad([(-60,-30,-30),(60,-30,-30),(60,-30,40),(-60,-30,40)],BG); halo(0,-20,2.4,10,(1,.72,.36),.035,7); [circ(R.uniform(-16,16),-19,R.uniform(1,11),R.uniform(.03,.07),'#fff0c8') for _ in range(40)]
    tube(spl([(-7,.4,.3),(-2.5,1.0,-.45),(2,1.1,-.5),(7,.2,.2)],8),[.6,.66,.66,.6],'#6b4a5e',Matrix(),.03,14)
    N2('EggNyx',T((-1.5,1.2,.05))@K(1.35)); kp('Liora','CryQuiet',6,T((1.7,1.0,1.05))@RZ(164)@K(1.95),2,.016)
    for i,(wh,x,y,z,a,c) in enumerate((('Honey',-4.0,2.6,.30,44,'LookUp'),('Brook',-5.6,1.6,.42,32,'CryQuiet'),('Fern',-3.7,-.4,.55,40,'CryQuiet'))): kp(wh,c,20+6*i,T((x,y,z))@RZ(a)@K(.78),1,.011)
    shoot((-.6,15,2.6),(-.6,0,2.0),39,BG,SM)
if w=='g2':    # a giant came crashing from the sky
    BG='#1a1f45'; moonwood(); mossbed()
    M_=T((4.0,-5.2,5.2))@RY(-38)
    for k,(l,r_,c) in enumerate(((11,2.3,'#ff5a2a'),(9,1.7,'#ff9a3c'),(7,1.0,'#ffe08a'))): d=V((math.sin(math.radians(38)),0,math.cos(math.radians(38)))); P0=V((4.0,-5.6+.05*k,5.2)); n=V((-d.z,0,d.x)); quad([P0+n*r_,P0+d*l*.4+n*r_*.9,P0+d*l,P0+d*l*.4-n*r_*.9,P0-n*r_],c)
    ball((0,0,0),(1.9,1.3,2.5),'#4a5068',M_,.05); ball((0,.5,-.9),(1.1,1.0,1.1),'#7fd8ff',M_,.03); [tube([(s*1.5,0,.6),(s*3.2,-.2,1.9)],[.6,.12],'#2b2f45',M_,.04,10) for s in(1,-1)]; [ball((s*.9,1.05,.6),(.25,.1,.25),'#ff4a3a',M_,.02) for s in(1,-1)]
    [ball((R.uniform(-3,8),R.uniform(-6,-2),R.uniform(1,9)),(R.uniform(.06,.2),)*3,R.choice(['#ff9a3c','#ffc25a','#4a5068']),Matrix(),.02) for _ in range(16)]; halo(3.4,-7,6.4,7.4,(1,.55,.25),.05,7)
    N2('EggNyx',T((1.9,1.4,.05))@K(1.05)); [N2(n,T((x,1.5,.02)),.016) for n,x in(('EggFern',3.3),('EggHoney',4.5),('EggBrook',5.7))]
    kp('Liora','Shout',10,T((-2.7,1.0,2.3))@RZ(18)@K(1.6),1,.015); [kp(wh,'CryQuiet' if i else 'LookUp',10+9*i,T((x,y,.42))@RZ(a)@K(.72),1,.011) for i,(wh,x,y,a) in enumerate((('Fern',-1.9,2.5,40),('Honey',-3.4,2.9,30),('Brook',-5.0,2.3,22)))]
    shoot((0,16,3.2),(0,0,3.2),43,BG,SM)
if w=='g3':    # We thought you died. Her wings stop
    BG='#f2a860'; dawn(0,12,17); nest(1,True,BR,NC,110)
    kp('Nyx','Grounded',10,T((2.6,2.2,.95))@RZ(140)@K(1.75),2,.016); blob(2.6,2.2,2.0,.5,'#5d4030',.15)
    for wh,c,f,x,y,a,k in(('Fern','CryQuiet',8,-1.7,.2,34,1.35),('Honey','CryHard',6,-3.6,2.3,40,1.35),('Brook','CryQuiet',30,-5.5,.3,30,1.3)): kp(wh,c,f,T((x,y,.15+.47*k))@RZ(a)@K(k),2,.014); blob(x,y,1.5,.4,'#5d4030',.15)
    petals(20); shoot((-.9,16,2.9),(-.9,0,2.2),42,BG,SM)
if w=='g4':    # That was me.
    BG='#f2a860'; circ(0,-90,10,34,'#ffc97a'); circ(0,-89,10,23,'#ffe7a8'); leafbg(z=-1.2)
    char('Flex_HD','Idle',8,T((3.3,1.6,-2.3))@RZ(-108)@K(2.6),.016); kp('Nyx','LookUp',34,T((-1.9,1.9,.9))@RZ(36)@K(2.1),2,.017); petals(26,z=(-1,5)); shoot((.4,15,2.0),(.4,0,1.75),32,BG,SM)
if w=='g5':    # only an empty shell
    BG='#1a1f45'; moonwood(); mossbed(); M_=T((6.4,-6,1.5))@RY(24); ball((0,0,0),(1.9,1.3,2.5),'#3a3f58',M_,.05); [puff(6.4+R.uniform(-1.2,1.2),-5.5,3.6+.9*k,.7+.16*k,'#4a5078',.02) for k in range(6)]
    halo(-1.9,.2,1.0,2.6,(1,.9,.5),.06); N2('EggNyxOpen',T((-1.9,1.5,.05))@K(1.35)); [spark((-1.9+R.uniform(-.8,.8),2.1,.9+R.uniform(0,1.6)),R.uniform(.05,.12)) for _ in range(12)]
    kp('Liora','LookUp',34,T((2.0,1.2,1.25))@RZ(160)@K(1.9),2,.016); halo(2.0,-1.2,1.8,3.0,(1,.9,.6),.03)
    shoot((.3,15.5,2.7),(.3,0,2.35),40,BG,SM)
if w=='g6':    # she sang every night, and that's how they found her
    BG='#141a3c'; circ(13,-90,24,8,'#fff1c6'); [circ(R.uniform(-50,50),-92,R.uniform(0,60),R.uniform(.1,.3),'#cfd9ff') for _ in range(80)]; [circ(-42+i*3.0,-60,-9+R.uniform(-1.5,1.5),4.6,('#232a55','#1d2349','#2a3263')[i%3],1.3) for i in range(29)]
    ball((-3.9,-9,7.6),(6.2,2.6,1.15),'#2b2f45',Matrix(),.05); ball((-3.9,-8.6,8.5),(2.7,1.6,1.05),'#454a68',Matrix(),.04); [ball((-3.9+math.cos(a)*5.5,-9+math.sin(a)*2.35,7.35),(.32,.2,.18),'#ff4a3a',Matrix(),.02) for a in[.25+k/7*2.64 for k in range(8)]]; ball((-3.9,-7.6,6.6),(1.7,1.0,.35),'#ff4a3a',Matrix(),.02)
    [shape([(-3.9+1.5*q,-7.4,6.5),(-3.9-1.5*q,-7.4,6.5),(-3.9-5.2*q,-7.3,-4),(-3.9+6.6*q,-7.3,-4)],(1,.32,.28),al) for q,al in((1,.14),(.62,.16))]
    tube(spl([(12,.6,-1.0),(5,.9,.35),(0,1.0,.75),(-4.2,.9,1.35),(-6.6,.6,2.3)],8),[.9,.7,.52,.34,.05],'#4a3a5e',Matrix(),.034,14); [leaf_ for leaf_ in ()]
    halo(-.6,-.8,2.3,3.2,(1,.9,.6),.05); kp('Liora','Hum',18,T((-.2,1.2,1.75))@RZ(150)@K(1.75),2,.016)
    [note(-2.9-.75*k,1.6,3.0+.35*math.sin(k*1.7)+.28*k,.85) for k in range(5)]; shoot((0,16,3.3),(0,0,3.1),42,BG,SM)
if w=='g7':    # the player finishes the lullaby
    BG='#f2a860'; dawn(0,15,15); nest(1,True,BR,NC,110)
    for wh,c,f,x,y,a,k in(('Nyx','Hum',18,0,2.9,90,1.45),('Fern','Hum',0,4.5,.6,128,1.3),('Honey','Hum',40,-4.4,.6,52,1.3),('Brook','Hum',60,-1.9,-2.3,78,1.2)): kp(wh,c,f,T((x,y,.15+.47*k))@RZ(a)@K(k),2,.014); blob(x,y,1.5,.4,'#5d4030',.15)
    char('Flex_HD','Idle',8,T((2.0,-2.0,.12))@RZ(180)@K(1.2),.013)
    C_=('#a78bea','#ffc24a','#6fb8ff','#7fe08a','#8f7cf0'); P=[(4.9,5.4),(2.9,6.1),(.9,5.6),(-1.1,6.2),(-3.1,5.6),(-5.1,6.0)]
    gl(P,.035,T((0,3.0,0)),'#fff8dc'); 
    for i,(x,z) in enumerate(P):
        r_=.44; quad([(x+math.cos(a)*r_,3.05,z+math.sin(a)*r_) for a in[j/40*math.tau for j in range(40)]],'#ffffff' if i!=3 else '#fff3a8'); quad([(x+math.cos(a)*r_*.86,3.1,z+math.sin(a)*r_*.86) for a in[j/40*math.tau for j in range(40)]],C_[i%5]); note(x+.02,3.2,z-.2,.62,'#ffffff')
    x,z=P[3]; [quad([(x+math.cos(a)*(q+.05),3.0,z+math.sin(a)*(q+.05)) for a in[j/50*math.tau for j in range(51)]]+[(x+math.cos(a)*q,3.0,z+math.sin(a)*q) for a in[j/50*math.tau for j in range(50,-1,-1)]],'#fff8dc') for q in(.60,.78)]
    petals(24,z=(.6,5)); shoot((0,17,3.9),(0,0,3.45),43,BG,SM)
if w=='g8':    # the gold scale
    BG='#f2a860'; circ(0,-90,10,34,'#ffc97a'); circ(0,-89,10,23,'#ffe7a8'); leafbg(z=-1.5)
    H_=kp('Nyx','Grounded',0,T((.9,1.2,1.35))@RZ(62)@K(3.0),1,.020); p=(T((.9,1.2,1.35))@RZ(62)@K(3.0))@V((.62,.06,-.13)); halo(p.x,p.y+.15,p.z,1.0,(1,.9,.45),.06,6); add('GoldScale','KinProps',T((p.x-.1,p.y+.75,p.z-.18))@RY(8)@K(2.5)@RZ(180),.014); tube(spl([(p.x-.85,p.y-.1,p.z+.55),(p.x-.3,p.y+.45,p.z+.34),(p.x,p.y+.5,p.z+.26),(p.x+.35,p.y+.45,p.z+.36),(p.x+.95,p.y-.1,p.z+.6)],6),[.03,.03],'#8a5a40',Matrix(),.01,6)
    kp('Honey','Nuzzle',10,T((-5.0,-.6,1.2))@RZ(20)@K(2.0),1,.016); [spark((p.x+R.uniform(-1.3,1.3),p.y+.8,p.z+R.uniform(-.7,1.0)),R.uniform(.05,.14),'#fff6d0') for _ in range(14)]; petals(18,z=(-1,5)); shoot((-.3,14.5,1.9),(-.3,0,1.55),31,BG,SM)
if w in('g9','g10'):    # the dark ship. She hears them
    BG='#14121f'; quad([(-60,-14,-20),(60,-14,-20),(60,-14,40),(-60,-14,40)],BG); quad([(-60,20,0),(60,20,0),(60,-14,0),(-60,-14,0)],'#1f1c30')
    for x in(-9,-5.5,5.5,9): tube([(x,-10,-1),(x*.96,-10,6),(x*.8,-10,12)],[.7,.6,.5],'#2a2740',Matrix(),.03,10); [ball((x*.97,-9.3,z),(.10,.06,.30),'#ff4a3a',Matrix(),0) for z in(1.6,3.4,5.2)]
    shape([(-2.6,-2,8.5),(2.6,-2,8.5),(4.6,-2,-.5),(-4.6,-2,-.5)],(1,.30,.26) if w=='g9' else (1,.85,.5),.10); up_=w=='g10'
    N2('ShipCage',T((0,0,.25))@K(1.0),.03); kp('Liora','HeadUp',6 if not up_ else 56,T((.1,.2,1.0))@RZ(112 if not up_ else 122)@K(1.02),2,.013); blob(0,0,2.3,.8,'#15121f',.52)
    if up_: halo(0,-1.5,2.0,2.7,(1,.88,.5),.07); [note(x,1.9,z,.7,'#ffe9a8') for x,z in((-2.6,3.1),(-3.5,3.6),(-4.4,3.3))]; gl([(-1.9,2.6),(-2.8,2.9),(-3.7,3.3),(-4.9,2.9)],.02,T((0,1.7,0)),'#ffe9a8')
    shoot((-.5,15,2.5),(-.5,0,2.1),33,BG,SM)
