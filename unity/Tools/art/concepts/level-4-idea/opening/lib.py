exec(open('/tmp/l4/clips.py').read())
def warm(): globals().update(SHADE=(.66,.52,.60,1),LIT=(1.10,1.0,.84,1))
def ovals(*a,**k): pass
def oval(rx,rz,y,c,seed,cz=3.3,w=.05): q=random.Random(seed); f=[(q.uniform(-1,1),q.uniform(0,6.28)) for _ in range(6)]; quad([(math.cos(a)*rx*(1+w*sum(p*math.sin((k+2)*a+o) for k,(p,o) in enumerate(f))/2),y,cz+math.sin(a)*rz*(1+w*sum(p*math.sin((k+2)*a+o) for k,(p,o) in enumerate(f))/2)) for a in[i/90*math.tau for i in range(90)]],c)
def room(clear=2.9):
    warm()
    quad([(-40,-14,-5),(40,-14,-5),(40,-14,30),(-40,-14,30)],'#3a2018')
    for i,(rx,rz,c) in enumerate(((11.5,9.6,'#4d2c1d'),(9.9,8.3,'#643a22'),(8.4,7.1,'#7f4c27'),(6.9,5.9,'#a0652d'),(5.5,4.8,'#c48636'),(4.2,3.7,'#e2ab4b'),(3.0,2.7,'#f6cd73'),(1.9,1.7,'#fff0ba'))): oval(rx,rz,-13+i*.25,c,i+3)
    for i in range(60):          # grain
        a=R_.uniform(0,6.28); r=R_.uniform(4.6,11); w=R_.uniform(.10,.35); c=R_.choice(['#8d552a','#b0722f','#5b341f']); P=[(math.cos(a+t*w)*r,-10.9,3.3+math.sin(a+t*w)*r*.85) for t in(-1,-.5,0,.5,1)]; tube(P,[.004,.045,.004],c,Matrix(),0,5)
    RO,RO2='#7a4a2b','#5d3620'
    for s,c in((1,RO),(-1,RO)):
        tube(spl([(s*8.2,-2.6,8.5),(s*6.9,-2.2,5.6),(s*6.3,-1.8,3.2),(s*5.2,-1.2,1.2),(s*3.6,-.9,.25),(s*2.2,-1.0,-.2)],8),[1.25,1.05,.95,.80,.55,.22],c,Matrix(),.035,20)
        tube(spl([(s*7.6,.2,6.4),(s*6.2,.5,3.4),(s*5.5,1.0,1.4),(s*4.3,1.7,.35),(s*3.0,2.3,-.1)],8),[.62,.50,.44,.32,.10],RO2,Matrix(),.03,16)
        for k in range(3): tube(spl([(s*(7.3-.2*k),-1.45+.2*k,7.4),(s*(6.35-.35*k),-.95+.1*k,4.2),(s*(5.6-.3*k),-.6,2.0),(s*(4.4-.3*k),-.35,.75)],6),[.02,.055,.045,.01],'#ffc65a',Matrix(),0,6)
    
    quad([(-60,60,0),(60,60,0),(60,-8,0),(-60,-8,0)],'#6d7a37')
    for i in range(120):
        x,y=R_.uniform(-7,7),R_.uniform(-5,3.6); 
        if abs(x)<clear and -1.0<y<2.0: continue
        k=R_.uniform(.25,.75); ball((x,y,0),(k,k*.7,k*R_.uniform(.25,.5)),R_.choice(['#7f8f3e','#94a548','#6f8038','#a9b652']),Matrix(),.014)
    for i in range(16): x,y=R_.choice([-1,1])*R_.uniform(2.9,5.6),R_.uniform(.2,3.0); tube([(x,y,.1),(x+.05,y,.55)],[.025,.02],'#8fa24a',Matrix(),.01,6); [ball((x+.05+math.cos(a)*.10,y+.02,.62+math.sin(a)*.10),(.085,.04,.085),R_.choice(['#fff3cf','#ffd98a']),Matrix(),.008) for a in[k/5*math.tau for k in range(5)]]; ball((x+.05,y+.07,.62),(.05,.03,.05),'#f0a030',Matrix(),.006)
    blob(0,.7,2.9,1.2,'#56612d',.02)
    

def dust(n=90):
    for i in range(n): p=(R_.uniform(-5.5,5.5),R_.uniform(-3,2.4),R_.uniform(.5,6.6)); r=R_.uniform(.012,.040); ball(p,(r,r,r),R_.choice(['#fff3c0','#ffe08a']),Matrix(),0)
    for i in range(16): spark((R_.uniform(-3.2,3.2),1.9,R_.uniform(1.6,5)),R_.uniform(.04,.10),'#fff6d0')
SK,SK2,HA_,LE_='#e0a074','#c9855c','#2a2150','#6fa24a'
LOCKS=[(-.02,.06,.245,-.19,.172,.135,.055),(.0,.08,.245,-.115,.222,.120,.058),(.02,.08,.245,-.035,.240,.112,.058),(.03,.08,.245,.045,.240,.128,.056),(.04,.07,.245,.120,.220,.112,.056),(.05,.05,.245,.195,.170,.120,.052),(-.17,.0,.15,-.262,.075,-.060,.050),(.17,.0,.15,.262,.075,-.050,.050),(-.15,-.10,.10,-.250,-.090,-.120,.055),(.15,-.10,.10,.250,-.090,-.110,.055),(-.06,-.16,.05,-.110,-.215,-.170,.060),(.06,-.16,.05,.110,-.215,-.165,.060),(.0,-.17,.05,.0,-.240,-.180,.060),(-.02,.02,.22,-.175,.03,.330,.060),(.0,.03,.23,-.055,.05,.385,.060),(.03,.03,.23,.090,.05,.370,.058),(.06,.0,.21,.205,.02,.300,.056),(.0,-.10,.18,.04,-.250,.270,.060)]
def baby(M_,mood='happy',head=(26,30,6),handR=(-.42,.20,.42),handL=(-.05,.42,.02),line=.012,arms=True):
    """a baby in a leaf, lying with the head toward -x; M_ = under his neck. mood: happy, cry, sleep"""
    BH=M_@T((0,.10,.20))@RZ(head[0])@RY(head[1])@RX(head[2]); L=line
    ball((0,0,0),(.255,.235,.245),SK,BH,L); ball((0,.06,-.08),(.215,.185,.165),SK,BH,0)
    for s in(1,-1):
        ball((s*.25,-.01,-.03),(.045,.035,.06),SK,BH,L*.8)
        if mood=='happy':
            ball((s*.105,.198,-.005),(.068,.040,.082),'#ffffff',BH,L*.7); ball((s*.105-.020,.224,-.002),(.046,.022,.060),'#ff8a1f',BH,0); ball((s*.105-.022,.238,-.004),(.028,.014,.038),'#141020',BH,0); ball((s*.105-.036,.247,.022),(.014,.008,.016),'#ffffff',BH,0)
            tube(spl([(s*.060,.222,.108),(s*.110,.212,.126),(s*.165,.180,.110)],5),[.008,.013,.006],HA_,BH,0,6)
        else:
            tube(spl([(s*.050,.238,.012),(s*.105,.236,-.018),(s*.160,.204,.010)],6),[.007,.013,.007],'#2a1420',BH,0,6) if mood!='cry' else [tube([V((s*.158,.212,z_)),V((s*.105,.236,.004)),V((s*.052,.242,.0))],[.007,.014,.012],'#2a1420',BH,0,6) for z_ in(.040,-.034)]
            if mood=='cry': tube(spl([(s*.045,.232,.128),(s*.100,.226,.104),(s*.165,.190,.066)],5),[.014,.013,.005],HA_,BH,0,6); [ball((s*(.135+.022*k),.222-.022*k,-.045-.052*k),(.020,.014,.030),'#c9f1ff',BH,L*.4) for k in range(3)]
            else: tube(spl([(s*.060,.228,.092),(s*.110,.216,.104),(s*.165,.182,.092)],5),[.006,.011,.005],HA_,BH,0,6)
        ball((s*.165,.175,-.095),(.045,.02,.030),'#ec8f72',BH,0)
    ball((0,.245,-.055),(.022,.018,.016),SK2,BH,0)
    if mood=='cry': ball((0,.196,-.138),(.100,.044,.078),'#7c2b34',BH,L*.7); ball((0,.222,-.178),(.056,.022,.030),'#ef8a8a',BH,0)
    elif mood=='happy': ball((0,.222,-.128),(.062,.022,.040),'#7c2b34',BH,L*.5); ball((0,.236,-.150),(.036,.012,.018),'#ef8a8a',BH,0); ball((.155,.205,-.080),(.014,.010,.022),'#c9f1ff',BH,L*.4)
    else: tube(spl([(-.045,.232,-.118),(0,.236,-.134),(.045,.232,-.118)],5),[.005,.009,.005],'#5a2028',BH,0,6)
    ball((0,-.045,.055),(.262,.235,.232),HA_,BH,L*.8)
    for a,b,c,x,y,z,w in LOCKS: m=(V((a,b,c))+V((x,y,z)))/2; m+=m.normalized()*(.045 if z<.25 else .0); tube(spl([(a,b,c),m,(x,y,z)],4),[w,w*(.92 if z<.25 else .62),.003],HA_,BH,L*.7,9)
    B2=M_@T((.44,.0,-.10))@RY(66)@RZ(6); ball((0,0,0),(.25,.225,.36),LE_,B2,L)
    for k in range(4): a=.35+k*.42; blade([(math.cos(a)*.235,math.sin(a)*.215,-.30),(math.cos(a)*.262,math.sin(a)*.240,.0),(math.cos(a)*.20,math.sin(a)*.19,.27),(math.cos(a)*.10,math.sin(a)*.14,.38)],lambda t:.085*math.sin(min(1,t*.9+.12)*math.pi)+.004,('#86b856','#5d8f3f')[k%2],B2,L*.7,(math.cos(a),math.sin(a),0),.008)
    if arms:
        for S_,Hh in(((.08,.17,.02),handR),((.30,.17,.0),handL)):
            S_,Hh=V(S_),V(Hh); mid=(S_+Hh)/2+V((0,.10,-.02)); d=(Hh-S_).normalized(); tube(spl([S_,mid,Hh],6),[.062,.056,.046],SK,M_,L*.9,12); ball(Hh+d*.03,(.060,.050,.058),SK,M_,L*.8); [ball(Hh+d*.075+V((0,.012,-.035+.024*k)),(.028,.024,.016),SK,M_,L*.6) for k in range(4)]

def night(trees=True,mx=2,mz=70):
    global VI,VI2,LE
    quad([(-300,30,0),(300,30,0),(300,-400,0),(-300,-400,0)],'#2c3a57'); quad([(-60,4.2,.01),(60,4.2,.01),(60,-2.4,.01),(-60,-2.4,.01)],'#4a4672')
    for i in range(60): x=R_.uniform(-14,14); y=R_.choice([4.2,-2.4]); blob(x,y,R_.uniform(.4,1.2),.22,'#3f7a5a' if y>0 else '#37705a',.018)
    circ(mx,-150,mz,24,'#3a4f8c'); circ(mx,-149,mz,17,'#fff1c6')
    for i in range(50): circ(R_.uniform(-75,75),-155,R_.uniform(50,100),R_.uniform(.12,.34),'#cfd9ff')
    for y,c,s,h in((-60,'#32447a',7.5,20),(-40,'#2c3a6b',5.6,15.5),(-24,'#273262',4.2,11.5)):
        x=-46
        while x<46:
            w=R_.uniform(.7,1.5)*(-y/26); quad([(x-w,y,-1),(x+w,y,-1),(x+w*.7,y,h),(x-w*.7,y,h)],c); x+=s*R_.uniform(.7,1.4)
        for k in range(26): xx=-48+k*3.9; circ(xx,y+.1,h+R_.uniform(-.8,.8)*(-y/40),2.6*(-y/40)+.6,c,1.5)
    VI,VI2='#6b4a8f','#54397a'
    if trees:
        trunk(-6.6,-2.6,1.05,7,VI,'#8a68b0',.3,1); trunk(6.4,-2.8,1.15,7,VI,'#8a68b0',-.3,2); trunk(-3.9,-8.5,1.0,8,VI2,'#7558a0',.4,3); trunk(4.0,-9,1.0,8,VI2,'#7558a0',0,4); trunk(-10,-7,1.2,8,VI2,'#7558a0',0,5); trunk(10,-7,1.2,8,VI2,'#7558a0',0,6)
    LE=['#3d3f86','#4a4a99','#34377a']
    if trees: [leafcloud(x,y,z,k,LE,i+20) for i,(x,y,z,k) in enumerate(((-6.6,-2.6,6.6,1.5),(6.6,-2.8,6.6,1.5),(-4.6,-8,7.2,1.3),(4.8,-8.5,7.2,1.3),(-9.5,-5,7.0,1.5),(9.5,-5,7,1.5)))]

CO_=['#3f8f78','#2f7566','#57b08a']
def plants(B,S): [bush(x,y,k,CO_,i) for i,(x,y,k) in enumerate(B)]; [shroom(x,y,k,c) for x,y,k,c in S]
def flies(n=30): [ball((R_.uniform(-7,7),R_.uniform(-3,1.5),R_.uniform(.5,6)),(.035,.035,.035),'#ffe99a',Matrix(),0) for _ in range(n)]
def root(x,y,a,l,h,red=True,line=.02,r=1.0):
    M_=T((x,y,0))@RZ(a); P=spl([(-l*.7,0,-.1),(-l*.45,.1,h*.6),(-l*.05,-.05,h),(l*.35,.05,h*.55),(l*.6,0,h*.12),(l*.9,.05,h*.05)],6); tube(P,[.17*r,.16*r,.14*r,.11*r,.07*r,.02],'#a5a6b4',M_,line,12); tube([p+V((0,.135*r,0)) for p in P[4:20]],[.01,.035,.03,.01],'#ff3d5a',M_,0,5) if red else None
def curl_root(P,r=.13,line=.02): Q=spl(P,8); tube(Q,[r*1.15,r,r*.85,r*.55,.02],'#a5a6b4',Matrix(),line,12); tube([p+V((0,r*.96,.01)) for p in Q[3:-5]],[.008,.03,.03,.008],'#ff3d5a',Matrix(),0,5)
def shotblue(p,r=1.0,d=(1,0,0)): p=V(p); [ball(p+V((0,q,0)),(r_*1.5*r,r_*r,r_*r),c,Matrix(),.012 if q==0 else 0) for r_,c,q in((.17,'#2f8dff',0),(.115,'#8fe6ff',.1),(.06,'#ffffff',.18))]; [tube([p+V((.30*r,0,k*.08*r)),p+V((.72*r,.02,k*.08*r))],[.022,.005],'#8fe6ff',Matrix(),0,6) for k in(-1,0,1)]
def heartrings(x,y,z,R): 
    for r in R: quad([(x+math.cos(a)*r*1.02,y,z+math.sin(a)*r*1.02) for a in[k/60*math.tau for k in range(61)]]+[(x+math.cos(a)*(r-.05),y,z+math.sin(a)*(r-.05)) for a in[k/60*math.tau for k in range(60,-1,-1)]],'#fff6d0')
