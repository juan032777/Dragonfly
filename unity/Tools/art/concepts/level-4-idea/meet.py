exec(open('/tmp/l4/wood.py').read())
quad([(-300,30,0),(300,30,0),(300,-400,0),(-300,-400,0)],'#2c3a57'); quad([(-60,4.2,.01),(60,4.2,.01),(60,-2.4,.01),(-60,-2.4,.01)],'#4a4672')
for i in range(60): x=R_.uniform(-14,14); y=R_.choice([4.2,-2.4]); blob(x,y,R_.uniform(.4,1.2),.22,'#3f7a5a' if y>0 else '#37705a',.018)
circ(2,-150,70,24,'#3a4f8c'); circ(2,-149,70,17,'#fff1c6')
for i in range(50): circ(R_.uniform(-75,75),-155,R_.uniform(50,100),R_.uniform(.12,.34),'#cfd9ff')
for y,c,s,h in((-60,'#32447a',7.5,20),(-40,'#2c3a6b',5.6,15.5),(-24,'#273262',4.2,11.5)):
    x=-46
    while x<46:
        w=R_.uniform(.7,1.5)*(-y/26); quad([(x-w,y,-1),(x+w,y,-1),(x+w*.7,y,h),(x-w*.7,y,h)],c); x+=s*R_.uniform(.7,1.4)
    for k in range(26): xx=-48+k*3.9; circ(xx,y+.1,h+R_.uniform(-.8,.8)*(-y/40),2.6*(-y/40)+.6,c,1.5)
VI,VI2='#6b4a8f','#54397a'
trunk(-6.6,-2.6,1.05,7,VI,'#8a68b0',.3,1); trunk(6.4,-2.8,1.15,7,VI,'#8a68b0',-.3,2); trunk(-3.9,-8.5,1.0,8,VI2,'#7558a0',.4,3); trunk(4.0,-9,1.0,8,VI2,'#7558a0',0,4); trunk(-10,-7,1.2,8,VI2,'#7558a0',0,5); trunk(10,-7,1.2,8,VI2,'#7558a0',0,6)
LE=['#3d3f86','#4a4a99','#34377a']; [leafcloud(x,y,z,k,LE,i+20) for i,(x,y,z,k) in enumerate(((-6.6,-2.6,6.6,1.5),(6.6,-2.8,6.6,1.5),(-4.6,-8,7.2,1.3),(4.8,-8.5,7.2,1.3),(-9.5,-5,7.0,1.5),(9.5,-5,7,1.5)))]
# the moonbeam through the hole that Nyx looks down through
for q,a_ in((2.9,.07),(2.2,.08),(1.5,.09)):
    m=toon('bm%f'%q,(1,.95,.78),alpha=a_); o=quad([(q*.35,-1.6,14),(-q*.35,-1.6,14),(-q*1.5,-1.6,.02),(q*1.5,-1.6,.02)],'#ffffff'); o.data.materials.clear(); o.data.materials.append(m)
[blob(0,.6,5.2-.8*k,1.5-.22*k,c,.0175+.0006*k) for k,c in enumerate(('#5b5680','#6f6890','#8a80a0'))]
char('Nyx_HD','Hover',6,T((0,-2.6,8.1))@RZ(196)@RX(0)@K(.95),.013)
# Heru bows, Flex holds out his hand
S=2.6; F=T((-1.55,.4,.0))@RZ(100)@RX(0); fox(F@K(S),os.environ.get('FC','Idle'),int(os.environ.get('FF','20'))); blob(-1.45,.4,2.1,.5,'#4a4468',.021)
G=T((2.45,.9,0))@RZ(-104); char('Flex_HD','AimOne',10,G@K(1.18),.012); blob(2.45,.9,.9,.3,'#4a4468',.021)
# the bit of thorn he took out of his paw, dropped; gold rings under the paws
for x in(-.55,-2.45): [quad([(x+math.cos(a)*(r+w),.5+math.sin(a)*(r+w)*.42,.03) for a in[k/40*math.tau for k in range(41)]]+[(x+math.cos(a)*r,.5+math.sin(a)*r*.42,.03) for a in[k/40*math.tau for k in range(40,-1,-1)]],'#ffd873') for r,w in((.42,.055),(.72,.04))]
for i in range(34): spark((R_.uniform(-4.6,2.2),1.5+R_.uniform(-.8,1),R_.uniform(.2,4.6)),R_.uniform(.04,.13))
# the broken gray roots that had caught him
for i,(x,y,a,l,h) in enumerate(((-4.3,1.7,12,1.5,.75),(-3.3,2.9,-14,1.2,.45),(.5,2.6,16,1.0,.5),(-5.4,.5,-10,1.4,1.1))):
    M_=T((x,y,0))@RZ(a); P=[(-l*.7,0,-.1),(-l*.45,.1,h*.6),(-l*.05,-.05,h),(l*.35,.05,h*.55),(l*.6,0,h*.12),(l*.9,.05,h*.05)]; tube(spl(P,6),[.17,.16,.14,.11,.07,.02],'#a5a6b4',M_,.020,10); S_=spl(P,6); tube([p+V((0,.135,.0)) for p in S_[4:18]],[.01,.035,.03,.01],'#ff3d5a',M_,0,5)
CO_=['#3f8f78','#2f7566','#57b08a']; [bush(x,y,k,CO_,i) for i,(x,y,k) in enumerate(((-5.2,-1.8,1.0),(5.0,-2.0,1.0),(2.0,-3.0,.8),(-7.4,2.6,.8),(7.0,2.8,.8)))]; [shroom(x,y,k,c) for x,y,k,c in((-4.2,-1.9,1.1,'#5ad0d8'),(4.0,-2.0,1.0,'#c98af0'),(5.8,-1.4,1.2,'#5ad0d8'),(-6.0,-1.2,.8,'#c98af0'),(5.7,2.5,.8,'#5ad0d8'))]
for i in range(34): ball((R_.uniform(-7,7),R_.uniform(-3,1.5),R_.uniform(.5,6)),(.035,.035,.035),'#ffe99a',Matrix(),0)
shoot((0,16.5,3.0),(0,0,4.35),44,'#22305f',SM)
