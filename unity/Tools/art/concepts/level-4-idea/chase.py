exec(open('/tmp/l4/wood.py').read())
# ground: path, moss edges
quad([(-300,30,0),(300,30,0),(300,-400,0),(-300,-400,0)],'#2c3a57'); quad([(-60,3.6,.01),(60,3.6,.01),(60,-2.0,.01),(-60,-2.0,.01)],'#4a4672'); quad([(-60,3.3,.014),(60,3.3,.014),(60,1.9,.014),(-60,1.9,.014)],'#565183')
for i in range(60): x=R_.uniform(-14,14); y=R_.choice([3.6,-2.0]); blob(x,y,R_.uniform(.4,1.2),.22,'#3f7a5a' if y>0 else '#37705a',.018)
# sky glow and moon
circ(-26,-150,76,27,'#3a4f8c'); circ(-26,-149,76,19,'#fff1c6')
for i in range(50): circ(R_.uniform(-75,75),-155,R_.uniform(55,105),R_.uniform(.12,.34),'#cfd9ff')
# far woods in quiet layers
for y,c,s,h in((-60,'#32447a',7.5,22),(-40,'#2c3a6b',5.6,16.5),(-24,'#273262',4.2,12.5)):
    x=-46
    while x<46:
        w=R_.uniform(.7,1.5)*(-y/26); quad([(x-w,y,-1),(x+w,y,-1),(x+w*.7,y,h),(x-w*.7,y,h)],c); x+=s*R_.uniform(.7,1.4)
    for k in range(26): xx=-48+k*3.9; circ(xx,y+.1,h+R_.uniform(-.8,.8)*(-y/40),2.6*(-y/40)+.6,c,1.5)
VI,VI2='#6b4a8f','#54397a'
# healthy trees ahead (right = -x)
trunk(-6.3,-3.6,.95,6.9,VI,'#8a68b0',-.3,1); trunk(-10.2,-7,1.2,7.6,VI2,'#7558a0',-.4,2); trunk(-3.0,-8.5,.95,8,VI2,'#7558a0',.4,3); trunk(1.4,-10,1.0,8.2,VI2,'#7558a0',0,4)
# the gray ones: falling behind him (left = +x)
GY,GY2,GD='#a5a6b4','#8b8c9e','#6b6c80'
def fall(x,y,z,r,H,a,s): M_=T((x,y,z))@RY(a); trunk(0,0,r,H,GY if s%2 else GY2,GD,.2,s,.032,M_,0); [tube([V((math.cos(b)*r*.8,math.sin(b)*r*.8,-.2)),V((math.cos(b)*r*.95,math.sin(b)*r*.95,-r*R_.uniform(.6,1.3)))],[r*.30,.02],'#cfc9b8',M_,.02,7) for b in[k/7*math.tau for k in range(7)]]; return M_
for a_ in((8.6,-1.6,.9,.72,8.3,-46,1),(9.4,-4.6,1.2,.95,9,-28,2),(6.4,-7.5,.6,.8,8.2,-11,3)):
    e=fall(*a_)@V((.2,0,a_[4])); leafcloud(e.x-.1,e.y,e.z+.2,1.15 if a_[6]==1 else 1.35,['#9a9bb0','#84859d','#b0b1c2'],a_[6]+60,.03,8)
# one that has already come down across the path behind him
M_=T((8.6,1.3,.55))@RZ(8)@RY(-86); trunk(0,0,.62,4.2,GY,GD,.1,7,.03,M_,0); ball((0,0,4.2),(.50,.50,.04),'#d8d2c0',M_,.02); ball((0,0,4.23),(.28,.28,.03),'#b3ac98',M_,0)
# red cracks glow: the poison
for p in(((6.2,-.95,2.3),(5.4,-.95,2.95),(5.1,-.95,3.0),(4.3,-.95,3.8)),((6.9,-3.75,4.6),(6.2,-3.7,5.4),(6.0,-3.7,6.0))): tube([V(q) for q in p],[.05,.09,.05,.01],'#ff3d5a',Matrix(),0,6)
# dust, flying wood, gray leaves
for i in range(34): x=R_.uniform(4.3,9.5); puff(x,R_.uniform(-1.4,.6),R_.uniform(.2,.5+(x-4.2)*.42),R_.uniform(.4,.8)*(.6+(x-4)*.13),R_.choice(['#c3b7c6','#d6cbd3','#ada2b6']))
for i in range(16): a=R_.uniform(0,6.28); x=R_.uniform(2.6,7.6); feather((x,R_.uniform(-.8,1.8),R_.uniform(.8,5.0)),(math.cos(a),0,math.sin(a)),R_.uniform(.2,.55),R_.uniform(.05,.09),R_.choice(['#cfc9b8',GY2,GD]),Matrix(),(0,1,0),.014,.04)
for i in range(46): a=R_.uniform(0,6.28); x=R_.uniform(-1,8); feather((x,R_.uniform(-3,2.6),R_.uniform(.6,7.6)),(math.cos(a),.2,math.sin(a)),R_.uniform(.14,.26),.06,R_.choice(['#9a9bb0','#b9bacb','#7b7c94']),Matrix(),(0,1,0),.010,.008)
# canopy, with a hole where Nyx is seen above it
LE=['#3d3f86','#4a4a99','#34377a']; [leafcloud(x,y,z,k,LE,i+20) for i,(x,y,z,k) in enumerate(((-6.4,-3.4,6.7,1.3),(-9.0,-4.5,7.0,1.4),(-3.1,-7.6,7.5,1.5),(.9,-9,7.7,1.6),(-6.2,-8,7.6,1.5)))]
char('Nyx_HD','Fly',5,T((-1.6,-2.4,8.9))@RZ(-162)@RY(5)@K(1.2),.013)
# the log ahead that she warns him about
M_=T((-5.7,-1.3,.60))@RZ(-14)@RX(-90); trunk(0,0,.62,3.6,VI,'#8a68b0',0,9,.026,M_,0); ball((0,0,3.6),(.52,.52,.05),'#e6c79a',M_,.022); [ringt(V((0,0,3.655)),q,.018,'#b98d62',M_,0) for q in(.17,.33)]; ball((-.1,-.52,1.5),(.35,.14,.9),'#57b08a',M_,.02)
def arrow(x,y,z,k):
    for g,c,dy in((1.16,'#141b3d',-.02),(1,'#ffd84a',0)): quad([(x+a*k*g,y+dy,z+b*k*g) for a,b in((-.16,-.42),(.16,-.42),(.16,.02),(.42,.02),(0,.52),(-.42,.02),(-.16,.02))],c)
arrow(-4.95,2.4,2.5,1.0)
# Heru and Flex
F=T((.2,.9,.80))@RZ(-114)@RX(9); S=2.65; fox(F@K(S),'Run',int(os.environ.get('FF','4'))); char('Flex_HD','Ride',1,F@T((0,.16,.83))@RX(10)@K(1.12),.011)
[blob(.2,.9,4.6-.7*k,1.05-.16*k,c,.0175+.0006*k) for k,c in enumerate(('#5b5478','#6a5f7c','#7a6b80'))]; blob(.2,.9,2.2,.5,'#453d5c',.021)
for q,a_ in[]:
    m=toon('gl%f'%q,(1,.86,.55),alpha=a_); o=circ(.2,-1.2,1.9,q,'#ffffff',1.1); o.data.materials.clear(); o.data.materials.append(m)
# his gold light on the ground and the sparks behind him
for i in range(5): x=1.9+i*1.15; [quad([(x+math.cos(a)*(r+w),.7+math.sin(a)*(r+w)*.42,.03+i*.001) for a in[k/40*math.tau for k in range(41)]]+[(x+math.cos(a)*r,.7+math.sin(a)*r*.42,.03+i*.001) for a in[k/40*math.tau for k in range(40,-1,-1)]],'#ffd873') for r,w in((.34,.055),(.56,.04))]
for i in range(44): x=1.0+R_.random()**1.3*6; spark((x,1.6+R_.uniform(-.6,1.0),R_.uniform(.25,2.6)),R_.uniform(.05,.17))
# plants
CO_=['#3f8f78','#2f7566','#57b08a']; [bush(x,y,k,CO_,i) for i,(x,y,k) in enumerate(((-3.9,-2.5,.95),(-8.2,-2.6,1.1),(2.6,-2.8,.9),(-1.0,-3.0,.8),(4.6,4.3,.6)))]; [shroom(x,y,k,c) for x,y,k,c in((-2.7,-2.4,1.1,'#5ad0d8'),(-4.5,-2.1,.7,'#c98af0'),(-7.3,-2.3,1.2,'#5ad0d8'),(1.6,-2.5,.8,'#c98af0'),(3.0,4.1,.8,'#5ad0d8'))]
for i in range(26): x,z=R_.uniform(-8,2),R_.uniform(.5,6); ball((x,R_.uniform(-3,1),z),(.035,.035,.035),'#ffe99a',Matrix(),0)
shoot((-.2,16.5,3.4),(-.2,0,4.75),46,'#22305f',SM)
