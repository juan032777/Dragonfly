from stk import *; import stk
fr=sys.argv[1]; H_=int(sys.argv[2]); spp=int(sys.argv[3]); start(); S=shr.S; random.seed(7); OUT='/tmp/gr/st/%s.png'%fr; WW=H_*3//2
def moonlit(k=1): skyw('#0b1440','#23348a','#5a6fc8',.55*k); stars(260)
def moon(at,r): o=ball(at,r,M('#fff2cf',1.15),seg=48); o.visible_diffuse=False; glowball(at,r*1.7,'#ffe9b8',.55)
def treesring(L,names,n,r0,r1,a0=0,a1=360,kk=(.7,1.2),seed=1):
    r=random.Random(seed)
    for i in range(n): a=math.radians(r.uniform(a0,a1)); q=r.uniform(r0,r1); inst(L[r.choice(names)],(math.cos(a)*q,-.3,math.sin(a)*q),r.uniform(0,360),r.uniform(*kk))
def grassy(L,n,R,seed=2,avoid=2.5,c=(0,0)):
    r=random.Random(seed)
    for i in range(n):
        x,z=r.uniform(-R,R)+c[0],r.uniform(-R,R)+c[1]
        if math.hypot(x,z)<avoid: continue
        inst(L['Flowers' if i%9==0 else 'Grass'],(x,0,z),r.uniform(0,360),r.uniform(.5,1))
if fr=='1':
    moonlit(); ground(); L=lib('Grass','Flowers','Oak','Pine','ElderOrange','Fern','Bush','GlowCluster'); grassy(L,700,17,avoid=4.6)
    treesring(L,['Oak','Pine','Pine'],46,17,34,112,178); treesring(L,['Oak','Pine','Pine'],40,17,34,2,58,seed=4); treesring(L,['Oak','Pine','Pine'],60,48,80,50,120,(.6,.95),seed=5); put('Nest',(0,.3,0),20,.78)
    for x,z,k in((-6.6,4.5,1.6),(7.6,5.6,1.4),(6.4,-3.6,.9),(-6.0,-2.6,1)): inst(L['GlowCluster'],(x,0,z),x*40,k)
    W('y_happy',(-1.35,3.35,.6),163,1.75,recol=MOM)
    for i,(x,y,z,yaw,p) in enumerate(((-2.45,1.62,-2.0,-14,'y_happy'),(-.55,1.68,-2.75,4,'y_hover'),(-3.55,1.75,-.5,-30,'y_happy'))): W(p,(x,y,z),yaw+170,.6,recol=KIDS[i])
    egg((1.75,.75,-1.0),1.12,20,0)
    for x,y,z,k,c,f in((.9,3.5,-1,.75,'#ffe08a',note2),(2.1,4.3,-1,.7,'#8ff0ff',note),(-4.5,3.3,-1,.7,'#8ff0ff',note),(3.4,3.3,-1,.55,'#ffe08a',note)): f((x,y,z),k,c,180,x*6)
    moon((-62,96,330),24); g=put('GreyShip',(33,45,120),20,1.15); green()
    cm=M('#7486d8',.12,.9); [cloud((x,y,z),s,cm,i) for i,(x,y,z,s) in enumerate(((14,32,112,13),(54,33,108,13),(35,28,104,15),(-90,48,190,30),(-40,60,230,24)))]
    pt((33,38,108),60000,'#8cff5a',4); area((-14,16,8),(0,1.5,0),7000,'#c8d8ff',5); area((6,7,-10),(-.5,2.3,0),1500,'#ffd9a0',4); pt((1.6,2.0,-3.0),40,'#ffcf90',.4); area((8,8,10),(0,2,0),2400,'#6f8cff',6)
    shoot(OUT,WW,H_,spp,(.6,4.3,-12.6),(.25,4.35,0),30,False)
if fr=='2':
    # the lab: a round table under the machine that holds the five Heartglows
    world('#22343a',.35); fl=M('#2f3a40',0,.35); wl=M('#8b978f',0,.5); dk=M('#1b2126',0,.4); gr=M('#7dff4a',2.0); rd=M('#ff2a22',2.6); st_=M('#aab4ae',0,.3,.4)
    box((0,-.1,2),(18,.2,18),fl); box((0,4,8.2),(18,8,.3),wl); [box((s*8,4,2),(.3,8,18),wl) for s in(-1,1)]; box((0,8,2),(18,.3,18),dk)
    for x in(-6,-3,0,3,6): box((x,4,7.95),(.5,8,.35),dk,bev=.1); 
    for x in(-4.5,-1.5,1.5,4.5): box((x,1.0,7.98),(2.3,.12,.1),gr,bev=.02); box((x,3.9,7.97),(1.7,1.1,.12),dk); box((x,3.9,7.9),(1.4,.8,.08),M('#1d5a2a',.5)); [box((x-.5+i*.2,3.62+.09*((i*7+int(x*2))%5),7.84),(.1,.12+.18*((i*7+int(x*2))%5),.03),gr if i!=3 else rd,bev=0) for i in range(6)]
    for x in range(-8,9,2): box((x,.01,2),(.05,.03,18),dk,bev=0)
    tube([(0,0,1.1),(0,.35,1.1),(0,1.3,1.0)],[.9,.45,.35],dk,24); ring((0,.02,0),2.5,.05,gr)
    group((0,.62,-.75),180,1.2,-48); box((0,1.1,-.50),(1.7,2.7,.2),st_,bev=.09); [box((s*.78,1.1,-.37),(.05,2.4,.03),gr,bev=0) for s in(-1,1)]; [tube([(-.62,y,-.38),(-.5,y,h),(.5,y,h),(.62,y,-.38)],.05,M('#7dff4a',1.4)) for y,h in((.42,.16),(1.22,.27))]; end()
    W('x_lie',(0,.62,-.75),180,1.2,-48)
    # the machine
    tube([(0,8,.5),(0,5.6,.5)],[.8,1.0],dk,24); ring((0,5.0,.5),1.9,.16,st_); ring((0,5.55,.5),1.3,.12,dk); tube([(0,5.7,.5),(0,5.0,.5),(0,4.5,.5)],[.7,.5,.05],st_,20); ball((0,4.45,.5),.12,rd)
    for i in range(5):
        a=math.radians(-90+i*72); x,z=math.cos(a)*1.9,.5+math.sin(a)*1.9; tube([(math.cos(a)*.6,5.6,.5+math.sin(a)*.6),(x*.8,5.9,.5+(z-.5)*.8),(x,5.4,z)],.07,dk); gem((x,4.45,z),.40,gemmat(LIGHTS[i],.95)); glowball((x,4.45,z),.72,LIGHTS[i],.22); [tube([(x+dx,5.1,z+dz),(x+dx*1.35,4.7,z+dz*1.35),(x+dx,4.42,z+dz)],[.05,.05,.02],st_,8) for dx,dz in((.36,0),(-.36,0),(0,.36))]; pt((x*1.1,4.1,z),26,LIGHTS[i],.25)
        r=random.Random(i)      # red sparks: this is the tampering
        for k in range(3):
            p=[Vector((x,4.45,z))]; t=Vector((r.uniform(-1,1),r.uniform(-1,.5),r.uniform(-1,0))).normalized()
            for q in range(5): p.append(p[-1]+t*.17+Vector((r.uniform(-.1,.1),r.uniform(-.1,.1),0)))
            tube([tuple(v) for v in p],[.03,.028,.025,.02,.015,.004],rd,5)
    W('scoutI',(-2.35,0,1.0),135,1.6); W('scoutH',(2.35,0,.7),222,1.6); W('captain',(3.9,0,2.2),205,1.4)
    bolt((-3.1,.03,-.7),158,1.3)
    ball((-6.9,3.75,7.98),(.95,.95,.1),M('#1c2c78',.7)); ring((-6.9,3.75,7.95),1.0,.12,dk,rot=(90,0,0)); [ball((-6.9+x,3.75+y,7.86),.035,M('#ffffff',2),seg=8) for x,y in((-.4,.3),(.2,.5),(.45,-.1),(-.2,-.4),(.1,.05))]
    for x,y,z,k,f,c in((-5.9,3.35,6.0,.62,note,'#8ff0ff'),(-4.9,2.95,4.5,.62,note2,'#ffe08a'),(-3.6,2.75,3.0,.52,note,'#8ff0ff'),(-2.75,3.05,1.2,.42,note,'#ffe08a')): f((x,y,z),k,c,180,x*6)
    green()
    area((0,7.5,-1),(0,1,0),420,'#eafff2',3); area((-5,5,-7),(0,1.5,0),420,'#cfe6ff',4); area((6,4,-5),(0,1.5,0),220,'#ffc9a0',3); pt((-2.0,1.4,-3.2),24,'#fff0d8',.4); area((0,5,7),(0,1.5,0),260,'#8dff6a',4)
    shoot(OUT,WW,H_,spp,(-.9,2.9,-9.6),(-.3,2.45,.4),36,False)
def recol_world(pairs):      # alarm: the ship's green strips turn red
    pass
if fr=='3':
    import props_ship as K; put('ShipInside'); world('#3a1418',.55); green()
    rd=M('#ff2a22',3)
    for z in (17,21.5,26,30.5,35,39.5):
        for s in(-1,1): ball((s*3.7,4.3,z),(.22,.28,.22),rd); ring((s*3.72,4.3,z),.26,.05,M('#1b2126'),rot=(0,0,90)); pt((s*3.1,4.2,z),130,'#ff2418',.3)
    for z in(18,27,36): pt((0,5.0,z),80,'#ffe2d0',.6)
if fr=='3':
    X=W('x_run',(.1,.12,22.6),180-6,1.12)
    for i,(x,y,z) in enumerate(((-.85,1.95,22.0),(-1.05,1.25,22.5),(1.05,2.1,22.2),(1.2,1.35,22.4),(.15,2.95,22.9))): gem((x,y,z),.24,gemmat(LIGHTS[i],1.0),rot=(12*i,0,20-10*i)); glowball((x,y,z),.42,LIGHTS[i],.22); pt((x,y,z-.3),14,LIGHTS[i],.2)
    W('scoutA',(-2.1,0,27.2),176,1.25); W('troopA',(1.7,0,28.6),184,1.3); W('scoutA',(-.7,0,31.5),180,1.25); W('captain',(1.0,0,33.5),182,1.2)
    bl=M('#8dff4a',3); [tube([p,q],[.06,.02],bl,8) for p,q in(((-1.35,2.7,24.6),(-1.75,2.35,26.0)),((1.9,1.0,23.4),(1.95,1.35,25.4)),((-2.35,.9,22.0),(-2.4,1.2,24)))]
    green(); area((0,3.4,17.6),(0,1.4,22.6),330,'#ffe8d6',2.2); area((-3,3.5,25.5),(0,1.3,22.6),420,'#ff4a34',1.5); area((0,4.5,24.5),(0,1,29),260,'#d8ffe0',2)
    shoot(OUT,WW,H_,spp,(-1.0,.95,17.9),(.15,1.95,24),25,False)
def tri(at,k,yaw=0,glow=2.4,roll=0):      # a warning sign
    group(at,yaw,k,0,roll); r=M('#ff2a22',glow); P=[(0,.62,0),(.6,-.42,0),(-.6,-.42,0),(0,.62,0)]; [tube([a,b],.065,r) for a,b in zip(P,P[1:])]; [ball(p,.065,r) for p in P[:3]]; tube([(0,.28,0),(0,-.08,0)],[.07,.045],r); ball((0,-.25,0),.065,r); end()
def flames(p0,d,L,r,seed=0,n=26,sm=True):      # fire and smoke streaming back from p0 along d
    q=random.Random(seed); d=Vector(d).normalized(); cs=[M('#fff0a0',2.2),M('#ffb02a',2),M('#ff6a14',1.7),M('#d8361a',1.1)]; sk=[M('#4a4258',.0,1),M('#383248',0,1)]
    for i in range(n):
        t=(i+q.random())/n; j=Vector((q.uniform(-1,1),q.uniform(-1,1),q.uniform(-1,1)))*r*(.25+1.0*t); p=Vector(p0)+d*L*t+j; s=r*(.75-.35*t)*q.uniform(.7,1.2)
        o=ball(tuple(p),(s*.8,s*.8,s*.8),cs[min(3,int(t*4))],seg=12); o.visible_diffuse=False
    if sm:
        for i in range(n*2): t=(i+q.random())/n/2; j=Vector((q.uniform(-1,1),q.uniform(-1,1),q.uniform(-1,1)))*r*(.5+1.3*t); p=Vector(p0)+d*L*(.55+1.5*t)+j; ball(tuple(p),r*(.45+.75*t)*q.uniform(.7,1.2),sk[i%2],seg=12)
if fr=='4':
    skyw('#0b1440','#23348a','#5a6fc8',.5); stars(500,lo=-.3); moon((-120,75,420),34); cm=M('#7486d8',.16,.9); [cloud((x,y,z),s,cm,i) for i,(x,y,z,s) in enumerate(((-60,-14,120,40),(20,-20,110,46),(95,-12,130,40),(-120,-6,170,46),(40,0,200,30)))]
    fl=M('#39444b',0,.3); wl=M('#8b978f',0,.5); dk=M('#1b2126',0,.4); gr=M('#7dff4a',2.0); rd=M('#ff2a22',2.6); ye=M('#ffc62a',.3)
    box((0,-.15,1),(20,.3,14),fl,bev=0); [box((x,.012,1),(.05,.02,14),dk,bev=0) for x in range(-10,11,2)]; [box((x,.02,7.4),(.55,.03,.7),ye if i%2 else dk,rot=(0,0,0),bev=0) for i,x in enumerate([-9.6+.62*k for k in range(32)])]
    for s in(-1,1): box((s*9.4,4,4),(.5,8,9),wl); box((s*8.8,4,7.9),(1.3,8,.7),dk,bev=.2); box((s*8.1,4,7.9),(.1,7,.5),gr if s<0 else rd)
    box((0,8.1,4),(19,1.5,9),dk); box((0,7.3,7.8),(17,.12,.4),rd)
    for x in(-6,-2,2,6): ball((x,7.25,4.5),(.3,.25,.3),rd); pt((x,6.7,4.0),170,'#ff3a28',.3)
    flexship((-.6,.05,2.2),258,1.18,open_=True); box((-1.05,.22,-.05),(1.3,.44,.8),dk,bev=.06); box((-1.05,.45,-.05),(1.2,.03,.7),gr,bev=0)
    W('x_board',(-1.05,.46,-.02),12,1.08)
    # the dart in his standing leg, and its trail back to the gun
    dx=(-.92,1.0,-.24); da=M('#9dff4a',3.2); tube([dx,(dx[0]+.34,dx[1]+.03,dx[2]-.14)],[.012,.05],da,8); tube([(dx[0]+.34,dx[1]+.03,dx[2]-.14),(dx[0]+.52,dx[1]+.045,dx[2]-.21)],[.10,.06],M('#ff2a22',2.4),6); glowball((dx[0]+.3,dx[1],dx[2]-.1),.24,'#8dff4a',.5); pt((dx[0]+.2,dx[1]+.05,dx[2]-.4),6,'#8dff4a',.1)
    W('scoutA',(3.7,0,-1.2),-72,1.5); tube([(.1,1.05,-.55),(2.6,1.45,-.95)],[.012,.03],M('#c8ff8a',1.6),6); W('troopA',(5.3,0,.9),-80,1.45); W('scoutH',(5.9,0,3.4),-90,1.4)
    bolt((-5.0,.03,.3),158,1.6,0,.9,False,True); box((-5.9,1.25,1.7),(.75,2.5,.5),dk,bev=.08); box((-5.9,1.95,1.43),(.5,.7,.06),gr); tube([(-5.9,2.2,1.4),(-5.72,2.75,1.15)],.06,M('#aab4ae',0,.3)); ball((-5.7,2.82,1.13),.15,rd); green()
    area((-3,6.8,-5),(-.8,1.4,1),1500,'#ffe2cc',3); area((6,5,-6),(1,1,0),420,'#ff6a50',3); area((-6,5,7.5),(-.5,1.3,1),900,'#a8c0ff',4); pt((-4.6,2.4,-1.0),50,'#eafff0',.4); area((2,3,-7),(3.5,1,-1),160,'#d8ffe0',2)
    shoot(OUT,WW,H_,spp,(.2,2.5,-9.9),(-.3,2.35,1),29,False)
if fr=='5':
    skyw('#0b1440','#2a3c98','#7a8fe0',.6); r=random.Random(5)
    for i in range(70):      # stars streak upward: he is falling
        a=r.uniform(-1,1)*60; y=r.uniform(-30,48); L=r.uniform(3,9); o=tube([(a,y,r.uniform(45,70)),(a+L*.22,y+L,55)],[.05,.13],M(r.choice(['#ffffff','#bcd4ff']),1.7),5)
    cm=M('#7486d8',.2,.9); [cloud((x,y,z),s,cm,i) for i,(x,y,z,s) in enumerate(((-30,22,60,14),(34,8,64,13),(-26,-8,58,12)))]
    dk=M('#15181e',0,.4); go=M('#e2a52a',0,.28,.5); gn=M('#12843c',0,.25); rd=M('#ff2a22',2.6); le=M('#6a4420',0,.6)
    W('x_slump',(0,.12,.12),180,1.12,recol=dict(eye='#2a1c06'))
    box((0,.72,.42),(.95,.22,.9),le,bev=.08); box((0,1.5,.98),(1.0,1.7,.24),le,rot=(-8,0,0),bev=.11); [box((s*.52,1.45,.92),(.1,1.6,.3),go,rot=(-8,0,0),bev=.04) for s in(-1,1)]; box((0,2.42,1.08),(.62,.42,.22),le,rot=(-8,0,0),bev=.1); [box((x,1.5,.85),(.03,1.5,.02),M('#8a5c30',0,.7),rot=(-8,0,0),bev=0) for x in(-.25,.25)]
    # the back shell and canopy ribs
    ball((0,.2,1.9),(2.6,1.0,1.3),gn); tube([(2.3*math.cos(math.radians(k)),.6+2.75*math.sin(math.radians(k)),.55) for k in range(0,181,6)],.075,go); [tube([(s*.75,3.18,.55),(s*.55,3.0,1.6),(s*.45,2.3,2.4)],.05,go) for s in(-1,1)]
    # side consoles and dashboard full of warnings
    for s in(-1,1):
        box((s*1.35,.72,-.1),(.75,.9,1.7),dk,bev=.1); box((s*1.35,1.19,-.1),(.5,.04,1.2),M('#2a1012',.3),bev=.02); [box((s*1.35,1.215,-.55+.2*j),(.38-.08*((j*3)%4),.02,.07),[rd,M('#ffc62a',1.4)][j%3==1],bev=0) for j in range(6)]
    box((0,.68,-1.05),(3.3,.62,.62),dk,rot=(0,0,0),bev=.12); [box((x,1.03,-1.02),(.5,.04,.36),rd if i%2==0 else M('#5a1210',.5),bev=.02) for i,x in enumerate((-1.2,-.6,0,.6,1.2))]
    tube([(0,.75,-.9),(0,1.15,-.62)],[.09,.06],dk); ring((0,1.27,-.58),.36,.05,go,rot=(68,0,0)); tube([(-.34,1.27,-.58),(.34,1.27,-.58)],.03,go); 
    for x,y,z,k,yw in((-1.3,2.12,-.2,.46,12),(1.3,2.12,-.2,.46,-12)): tri((x,y,z),k,180+yw)
    [glowball((x,y,.45),.17,LIGHTS[i],.5) or gem((x,y,.45),.13,gemmat(LIGHTS[i],1.1)) for i,(x,y) in enumerate(((-.95,1.42),(-.78,1.25),(.78,1.25),(.95,1.42),(.88,1.62)))]
    area((0,2.7,-2.6),(0,1.5,0),75,'#ffb8a0',1.6); area((-2.2,3.6,-1.6),(0,1.4,0),260,'#c8d4ff',1.4); area((1.8,3.4,2.6),(0,1.6,0),240,'#a8b8ff',1.6); pt((0,1.35,-1.0),9,'#ff3a28',.25); pt((-1.5,1.6,-.6),14,'#ff3a28',.2); pt((1.5,1.6,-.6),14,'#ff3a28',.2)
    shoot(OUT,WW,H_,spp,(.45,2.35,-4.5),(0,1.88,.2),35,False)
if fr=='6':
    moonlit(); ground(); L=lib('Grass','Flowers','Oak','Pine','Fern','GlowCluster'); grassy(L,520,17,avoid=4.4); treesring(L,['Oak','Pine','Pine'],46,19,38,112,178); treesring(L,['Oak','Pine','Pine'],40,19,38,2,62,seed=4); treesring(L,['Oak','Pine','Pine'],70,55,90,45,130,(.6,.95),seed=5)
    put('Nest',(-3.9,.0,2.4),20,.62); egg((-3.9,.5,1.9),1.2,20,6)
    fs=(3.5,18.5,30); d=(-.62,.76,.2); flexship(fs,118,1.55,42,12); flames((fs[0]-2.4,fs[1]+3.2,fs[2]),d,13,1.35,3,34)
    ends=((-17.5,28.5,30),(12,12.5,32),(-9.5,17.5,31),(20.5,16.5,33),(11,28.5,34))
    for i,e in enumerate(ends):
        a=Vector(fs)+Vector((0,1.5,0)); b=Vector(e); mid=(a+b)/2+Vector((0,2.6,0)); P=[tuple((1-t)**2*a+2*t*(1-t)*mid+t*t*b) for t in [k/12 for k in range(3,13)]]; o=tube(P,[.02+.16*k/9 for k in range(10)],M(LIGHTS[i],1.6),8); gem(e,.85,gemmat(LIGHTS[i],1.2),rot=(0,0,20*i)); glowball(e,2.0,LIGHTS[i],.45)
    pt((fs[0],fs[1]+1,fs[2]-5),9000,'#ff9a3a',2)
    W('y_fly',(4.4,3.6,5.5),58,1.45,-8,recol=MOM); [W('y_fly',(x,y,z),yw,.6,-6,recol=KIDS[i]) for i,(x,y,z,yw) in enumerate(((1.5,2.4,2.6,62),(3.4,1.9,2.0,50),(5.6,2.3,3.0,60)))]
    moon((-150,150,330),20); put('GreyShip',(60,76,120),20,1.0); green(); cm=M('#7486d8',.12,.9); [cloud((x,y,z),s,cm,i) for i,(x,y,z,s) in enumerate(((46,64,112,12),(74,65,108,12)))]
    area((-12,14,-8),(-1,1.5,1),4200,'#c8d8ff',5); pt((-2.8,2.8,-1.2),110,'#ffcf90',.4); area((10,16,14),(0,2,2),4200,'#ff9a50',5); area((9,6,-8),(4,3,4),700,'#c8d8ff',4)
    shoot(OUT,WW,H_,spp,(-.4,2.4,-10.5),(.2,6.1,3),27,False)
if fr=='7':
    skyw('#0b1030','#2a2c70','#8a4a5a',.5); stars(260); ground(); L=lib('Grass','Flowers','Oak','Pine','Fern','GlowCluster'); grassy(L,420,13,avoid=3.4); treesring(L,['Oak','Pine','Pine'],90,20,55,15,165)
    put('Nest',(0,-.35,.3),20,.62); [ball((3.2+random.uniform(-1.6,1.6),random.uniform(2,16),46+random.uniform(-2,2)),random.uniform(1.0,2.2),M('#3a3048',0,1),seg=12) for k in range(24)]; pt((4,4,36),16000,'#ff7a2a',3)
    # the shell: lower half with a jagged edge, and pieces flying off
    sh=mat('shell','#7a55dc',.25,.35); inn=M('#ffe9a8',1.5); r=random.Random(8); n=26
    def f(bm):
        R=[]
        for j in range(9):
            row=[]
            for a in range(n):
                t=.06+j/8*(.47+.10*(1 if a%2 else -1)*(j==8)); q=.98*math.sin(math.pi*t)*(1+.12*math.cos(math.pi*t)); row.append(bm.verts.new((math.cos(a*6.2832/n)*q,math.sin(a*6.2832/n)*q,1.05-1.25*math.cos(math.pi*t))))
            R.append(row)
        for A,B in zip(R,R[1:]): [bm.faces.new((A[i],A[(i+1)%n],B[(i+1)%n],B[i])) for i in range(n)]
        bm.faces.new(R[0])
    bm_(f,sh); ball((0,1.05,0),(.86,.12,.86),inn); [ball((math.cos(a)*q,y,math.sin(a)*q),.075,M('#ffb23e',1.2)) for a,y,q in((-1.9,.55,.90),(-1.3,.8,.965),(-1.0,.42,.83),(-2.4,.8,.965),(-1.65,.28,.70),(-.6,.7,.95))]
    for k in range(15):
        a=r.uniform(0,6.28); q=r.uniform(1.3,2.5); p=(math.cos(a)*q,1.7+r.uniform(-.3,2.4),math.sin(a)*q*.6)
        def g_(bm): v=[bm.verts.new((r.uniform(-.24,.24),r.uniform(-.05,.05),r.uniform(-.2,.2))) for _ in range(5)]; bmesh.ops.convex_hull(bm,input=v)
        o=bm_(g_,sh,False); o.matrix_local=Matrix.Translation(uu(*p))@R3((r.uniform(0,360),r.uniform(0,360),0))
    W('y_happy',(0,2.45,.1),172,1.25,-14,recol=dict(violet='#5a35f0'))
    glowball((0,2.1,4.6),3.3,'#ffc860',.75)
    for k in range(18): a=k*6.2832/18; q0,q1=1.75,r.uniform(2.5,3.5); o=tube([(math.cos(a)*q0,1.9+math.sin(a)*q0,1.2),(math.cos(a)*q1,1.9+math.sin(a)*q1,1.3)],[.045,.004],M('#ffe08a',1.8),6); o.visible_diffuse=False
    # the little piece of Flex's ship, still holding a bit of the light
    group((-2.0,1.2,-1.5),200,1.25,20,28); 
    def f2(bm): v=[bm.verts.new(c) for c in((-.42,-.04,-.22),(.30,-.05,-.30),(.46,.0,.10),(.05,.05,.34),(-.36,.03,.20),(-.30,-.12,-.1),(.2,-.13,.05))]; bmesh.ops.convex_hull(bm,input=v)
    bm_(f2,M('#12843c',0,.25),False); tube([(-.40,.24,.06),(.04,.36,-.02),(.44,.12,.02)],.04,M('#e2a52a',0,.28,.5)); gem((0,.02,.16),.15,gemmat('#ffb02a',2)); end(); glowball((-2.0,1.2,-.2),.85,'#ffb02a',.5); pt((-2.0,1.4,-2.2),14,'#ffb02a',.15)
    pt((0,1.3,-1.3),26,'#ffd27a',.3); area((-6,8,-6),(0,2,0),900,'#c8d8ff',4); area((4,5,-8),(0,2,0),700,'#ffe2b0',3); area((5,7,8),(0,2,0),1500,'#ff8a50',4)
    shoot(OUT,WW,H_,spp,(.3,2.75,-9.0),(0,2.2,0),38,False)
if fr=='8':
    world('#3a3048',.45); wd=M('#8a5a34',0,.7); w2=M('#9c6a3e',0,.7); w3=M('#6e4426',0,.75); pl=M('#e6cfa4',0,.9)
    for i in range(20): box((-9.5+i,-.05,1),(.97,.1,12),[wd,w2][i%2],bev=.03)
    for i in range(16): box((-9+i*1.2,2.8,4.2),(1.16,5.6,.25),[pl,M('#dcc394',0,.9)][i%2],bev=.03)
    for x in(-6.2,-1.9,3.0,6.2): box((x,2.8,4.0),(.34,5.6,.34),w3,bev=.06)
    box((0,5.7,1),(20,.1,8),w3); box((0,5.0,3.95),(20,.36,.4),w3,bev=.06); [box((x,5.4,1),(.3,.34,7),w3,bev=.06) for x in(-5,-1.9,1.2,4.3)]
    # round window: outside, the world is slowly turning red
    ball((.55,3.25,4.05),(1.15,1.15,.06),M('#2a1640',.35)); sky2=M('#7a1f3a',.75); ball((.55,3.0,4.0),(1.02,.8,.05),sky2); ball((1.0,3.65,3.96),(.24,.24,.03),M('#ffb09a',1.3)); [box((.55+x,2.55+h/2,3.94),(.12,h,.03),M('#180c1c',0,1),bev=0) for x,h in((-.7,.7),(-.45,1.0),(.62,.8))]; tube([(.45,2.25,3.93),(.5,3.1,3.93),(.35,3.75,3.93)],[.2,.12,.03],M('#180c1c',0,1)); [ball((.45+x,y,3.92),(s,s*.6,.03),M('#180c1c',0,1)) for x,y,s in((-.25,3.55,.32),(.3,3.35,.28),(0,3.8,.3))]; [ball((.36+x,3.55,3.88),.05,M('#ff3a28',3)) for x in(0,.16)]
    ring((.55,3.25,3.95),1.2,.13,w3,rot=(90,0,0)); box((.55,3.25,3.93),(.09,2.3,.08),w3); box((.55,3.25,3.93),(2.3,.09,.08),w3)
    # bed, long side to us, his head on the left
    bw=M('#7a4c2a',0,.7); box((-.65,.42,.9),(3.7,.34,1.9),bw,bev=.08); box((-.65,.74,.9),(3.5,.34,1.75),M('#f2e6cc',0,.9),bev=.14); [box((-2.55,1.0,.9),(.22,2.0,2.05),bw,bev=.1),box((1.2,.75,.9),(.2,1.3,2.0),bw,bev=.1)]
    ball((-1.95,1.06,.9),(.52,.2,.72),M('#fff4dc',0,.9))
    W('x_bed',(.25,1.12,.9),90,1.12,-80,recol=dict(eye='#2a1c06'))
    # patchwork blanket over his legs
    cols=['#3f8f5a','#e0a83a','#c8583a','#4a86b8','#d8c08a']; 
    for i in range(6):
        for j in range(5): a=math.radians(-80+40*j); y,z=1.02+.40*math.cos(a),.9+.92*math.sin(a); box((-.72+i*.36,y,z),(.355,.05,.62),M(cols[(i*2+j)%5],0,.95),rot=(math.degrees(a)*.62 if 0 else -math.degrees(a)*.0,0,0) if j==2 else ((-1 if j<2 else 1)*(24 if j in(1,3) else 72),0,0),bev=.02)
    W('kt_Elder',(-3.35,0,1.5),130,1.7); W('kt_Granny',(1.35,0,-1.2),205,1.7); W('k_Sprout',(-2.6,0,-1.1),150,1.75); W('k_Trickster',(2.75,0,1.0),240,1.75)
    W('y_hover',(-.3,2.5,.5),195,.85)
    # table, soup, lantern, flowers, and the marks that show how much she grew
    box((-4.7,.95,.6),(1.2,.12,1.1),w2); tube([(-4.7,.9,.6),(-4.7,0,.6)],[.12,.25],w3); 
    group((-4.75,1.02,.6),0,1); tube([(0,0,0),(0,.1,0)],.24,w3,8); [tube([(math.cos(a)*.21,.1,math.sin(a)*.21),(math.cos(a)*.21,.62,math.sin(a)*.21)],.02,w3,6) for a in(.8,2.4,3.9,5.5)]; tube([(0,.62,0),(0,.8,0)],[.26,.06],w3,8); ball((0,.35,0),(.13,.2,.13),M('#ffd070',4)); end(); pt((-4.6,1.6,-.1),60,'#ffc070',.25)
    [box((3.0,1.0+i*.32,3.8),(.26,.035,.04),M('#ffe2a0',.3),bev=0) for i in range(6)]
    box((4.7,2.3,3.9),(2.2,.12,.6),w2); [ball((3.95+i*.5,2.36+.2,3.8),(.17,.22,.17),M(c,0,.3)) for i,c in enumerate(('#4a86b8','#3f8f5a','#e0a83a','#c8583a'))]; ring((-.2,.03,-.9),1.9,.12,M('#c8583a',0,.95)); ball((-.2,.0,-.9),(1.85,.03,1.85),M('#e0b860',0,.95))
    note((-1.2,3.25,.6),.42,'#ffe08a',180,-8); note2((-2.2,3.0,.6),.38,'#8ff0ff',180,8); note((.75,2.35,.4),.34,'#ffe08a',180,10)
    area((-5,4.8,-4),(-.5,1.2,.8),420,'#ffd8a0',2.5); area((5,4.5,-4),(.5,1.2,.8),200,'#ffc890',3); pt((.4,3.2,3.2),50,'#ff4a50',.5); area((0,5.0,1),(0,1,1),120,'#fff0d0',2)
    shoot(OUT,WW,H_,spp,(-.2,3.2,-7.5),(-.35,1.9,1),32,False)
if fr=='A':      # the siren finds the baby dragonfly
    moonlit(.8); ground('#1f4a3a','#28584a',90,1.0,0,14); L=lib('Grass','Flowers','Oak','Pine','GlowCluster','Fern','LilyPad','LilyFlower','Reeds','Boulder'); put('NightCliff',(0,0,6)); treesring(L,['Pine','Pine','Oak'],40,22,40,60,120,seed=6)
    for s in(-1,1): treesring(L,['Pine','Oak'],14,17,27,0 if s>0 else 150,30 if s>0 else 180,seed=8+s)
    wm=mat('pool','#1b8fb0',.22,.06); ball((0,-.42,-6),(12.5,.5,11.5),wm,seg=48)
    fm=mat('fall','#3fa8d8',.32,.3,0,.8); fm2=mat('fall2','#b8ecff',.55,.3,0,.85); r=random.Random(3)
    for i in range(26): x=-3.6+7.2*i/25; z=3.6-.7*math.sin(i*1.7); tube([(x*.86,23,z+1.4),(x*.9,20,z),(x,8,z-.3),(x*1.05,-.1,z-.5)],[.16,.24,.24,.32],fm if i%3 else fm2,8)
    for k in range(110): ball((r.uniform(-4.6,4.6),r.uniform(-.1,.45),r.uniform(1.6,3.2)),r.uniform(.12,.3),mat('foam','#bfeaf8',.12,.9) if k==0 else bpy.data.materials['foam'],seg=12)
    for i,(R0,z) in enumerate(((1.25,-6.4),(1.9,-6.4),(2.7,-6.4))): ring((1.35,.03,z),R0,.022,M('#a8f0ff',.9))
    W('si',(1.55,-.42,-6.2),215,1.55); inst(L['LilyPad'],(-1.75,.07,-7.9),20,.85); W('y_hover',(-1.75,.62,-7.75),128,.55,0); glowball((-1.75,.8,-6.2),1.3,'#ffc860',.4); pt((-1.75,1.5,-8.7),12,'#ffcf80',.2)
    for a in range(9): q=.75+.12*(a%2); ang=a*.7+.3; tube([(-1.75+math.cos(ang)*q,.12,-7.9+math.sin(ang)*q),(-1.75+math.cos(ang)*(q+.16),.2+.1*(a%3),-7.9+math.sin(ang)*(q+.16))],[.09,.01],M('#7a55dc',.15,.35),5)
    for x,z,k in((-4.6,-9.6,1.1),(4.9,-9.8,1),(3.6,-11,.8),(-5.6,-5,1.2)): inst(L['LilyFlower' if x>0 else 'LilyPad'],(x,.08,z),x*40,k)
    for x,z in((-6.6,-10.5),(-7.1,-9.6),(6.8,-10.2),(7.2,-9.2),(-6.0,-11.4),(6.2,-11.5)): inst(L['Reeds'],(x,0,z),x*30,1.0)
    for x,z,k in((-8.6,-7,1.3),(8.8,-7,1.4),(-7.6,-12,1),(7.8,-12.2,1)): inst(L['GlowCluster'],(x,.2,z),x*40,k)
    for x,y,k,c,f in((.05,3.55,.5,'#8ff0ff',note),(-.9,3.0,.42,'#ffe08a',note2),(-1.9,2.5,.36,'#8ff0ff',note)): f((x,y,-6.6),k,c,180,x*10)
    pt((0,3,1),380,'#8fe8ff',2); pt((1.5,2.6,-9.4),90,'#cfeeff',.5); area((-10,12,-14),(0,1.5,-6),2600,'#c8d8ff',5); area((8,5,-13),(1,1.5,-6),700,'#a8f0ff',3); area((4,7,2),(1,2,-6),900,'#8fd8ff',3)
    shoot(OUT,WW,H_,spp,(.1,2.6,-15.6),(.62,2.05,-6),33,False)
if fr=='B':      # how they meet: he finishes her song at the window
    moonlit(1); ground('#24563a','#2d6644',90,1.0,0,10).location.z=-.5; L=lib('Grass','Flowers','Oak','Pine','GlowCluster'); treesring(L,['Oak','Pine','Pine'],26,22,40,50,69); treesring(L,['Oak','Pine','Pine'],16,24,40,84,97,seed=9); treesring(L,['Oak','Pine','Pine'],50,20,40,100,130,seed=4); treesring(L,['Pine'],30,50,70,60,120,(.6,.8),seed=5); [inst(L['GlowCluster'],(x,-.4,z),x*50,1.8) for x,z in((-1,11),(4.5,10),(6.5,13))]; moon((74,40,300),15)
    wd=M('#8a5a34',0,.7); w2=M('#9c6a3e',0,.7); w3=M('#6e4426',0,.75); pl=[M('#e6cfa4',0,.9),M('#dcc394',0,.9)]
    for i in range(20): box((-9.5+i,-.05,-.5),(.97,.1,9.4),[wd,w2][i%2],bev=.03)
    X0,X1,Y0,Y1=-.7,3.7,1.25,4.35
    for i in range(16):
        x=-9+i*1.1+.0; a,b=x-.53,x+.53
        if b<X0+.1 or a>X1-.1: box((x,2.8,4.1),(1.06,5.8,.22),pl[i%2],bev=.03)
        else: box((x,Y0/2,4.1),(1.06,Y0,.22),pl[i%2],bev=.03); box((x,(Y1+5.7)/2,4.1),(1.06,5.7-Y1,.22),pl[i%2],bev=.03)
    for x in(X0,X1): box((x,(Y0+Y1)/2,3.98),(.24,Y1-Y0+.3,.44),w3,bev=.06)
    for y in(Y0,Y1): box(((X0+X1)/2,y,3.96),(X1-X0+.5,.24,.5),w3,bev=.06)
    for s,x in((-1,X0),(1,X1)): box((x+s*.62,(Y0+Y1)/2,4.85),(1.5,Y1-Y0-.1,.1),w2,rot=(0,s*52,0),bev=.03)
    for x in(-4.6,6.4): box((x,2.8,3.9),(.34,5.8,.34),w3,bev=.06)
    box((0,5.25,3.85),(20,.36,.4),w3,bev=.06); box((0,5.9,0),(20,.1,9),w3)
    bw=M('#7a4c2a',0,.7); box((-3.3,.42,.9),(3.7,.34,1.9),bw,bev=.08); box((-3.3,.74,.9),(3.5,.34,1.75),M('#f2e6cc',0,.9),bev=.14); box((-5.2,1.0,.9),(.22,2.0,2.05),bw,bev=.1); box((-1.45,.75,.9),(.2,1.3,2.0),bw,bev=.1); ball((-4.6,1.06,.9),(.5,.2,.7),M('#fff4dc',0,.9))
    cols=['#3f8f5a','#e0a83a','#c8583a','#4a86b8','#d8c08a']; r=random.Random(3)
    for i in range(5):      # the blanket he threw off, sliding to the floor
        for j,(y,z,t) in enumerate(((.97,.9,0),(.95,.35,8),(.72,-.08,70),(.36,-.2,82),(.08,-.42,12))): box((-3.2+i*.36,y,z),(.355,.05,.42),M(cols[(i*2+j)%5],0,.95),rot=(-t,0,0),bev=.02)
    W('fidle',(-.45,0,2.0),34,1.4); W('y_happy',(2.05,2.75,5.7),212,.98)
    note2((.95,3.75,4.6),.46,'#ffe08a',180,8); note((1.55,4.05,4.9),.36,'#ffe08a',180,-6); note((-1.15,3.3,1.9),.42,'#2fb8e8',180,-8); note2((-1.85,3.75,1.9),.42,'#2fb8e8',180,6)
    group((-1.45,.95+.45,1.75),0,.001); end()
    box((4.9,.95,3.2),(1.3,.12,1.0),w2); tube([(4.9,.9,3.2),(4.9,0,3.2)],[.12,.25],w3)
    group((4.85,1.02,3.1),0,1.1); tube([(0,0,0),(0,.1,0)],.24,w3,8); [tube([(math.cos(a)*.21,.1,math.sin(a)*.21),(math.cos(a)*.21,.62,math.sin(a)*.21)],.02,w3,6) for a in(.8,2.4,3.9,5.5)]; tube([(0,.62,0),(0,.8,0)],[.26,.06],w3,8); ball((0,.35,0),(.13,.2,.13),M('#ffd070',4)); end(); pt((4.7,1.7,2.3),75,'#ffc070',.25)
    area((-5,4.8,-4),(-1,1.6,2.4),200,'#ffd8a0',2.5); area((4.5,4.6,-4),(0,1.8,2.4),170,'#ffc890',2.5); area((5,9,12),(0,1.5,2),1300,'#a8c0ff',4); pt((1.2,2.6,2.6),16,'#ffe2b8',.5); area((2.4,3.9,4.5),(2.05,2.7,5.9),45,'#fff0d8',1.5); area((3,8,2),(3,0,12),900,'#a8c0ff',5)
    shoot(OUT,WW,H_,spp,(.1,2.75,-6.0),(.2,2.4,3),33,False)

if fr=='D':      # Bolt's card: front, and brave with the toast up
    world('#4a5570',.8); fl=M('#2a3040',0,.5); box((0,-.2,0),(40,.2,40),fl,bev=0); box((0,5,5),(40,14,.2),M('#222838',0,.8),bev=0)
    bolt((-1.0,.02,0),168,1.35); bolt((1.15,.02,0),205,1.35,0,1,True,True)
    area((-4,5,-5),(0,.7,0),520,'#fff2dc',2.5); area((5,4,-4),(0,.7,0),260,'#bcd4ff',2.5); area((0,4,4),(0,.8,0),420,'#ffd9a0',2); pt((0,.8,-3.2),12,'#ffffff',.5)
    shoot(OUT,WW,H_,spp,(0,1.75,-6.2),(.08,.95,0),50,False)
if fr=='C':      # the goodbye: the doorway getting smaller
    skyw('#0b1440','#23348a','#5a6fc8',.5); stars(600,lo=-.5); dk=M('#2b343c',0,.45); hu=M('#7d8a88',0,.5); hu2=M('#6a7674',0,.5); gr=M('#7dff4a',2); rd=M('#ff2a22',2.6); lt=M('#fff3dc',1.15); fl=M('#39444b',0,.3)
    r=random.Random(4)
    for x0,x1,y0,y1 in((-16,-3.2,-7,12),(3.2,16,-7,12),(-3.2,3.2,4.3,12),(-3.2,3.2,-7,-.15)):      # the ship's skin round the opening
        nx,ny=max(1,round((x1-x0)/3.2)),max(1,round((y1-y0)/2.4))
        for i in range(nx):
            for j in range(ny): w,h=(x1-x0)/nx,(y1-y0)/ny; box((x0+w*(i+.5),y0+h*(j+.5),.4+r.uniform(-.05,.05)),(w-.07,h-.07,.5),[hu,hu2,hu][r.randrange(3)],bev=.06)
    for s in(-1,1): box((s*3.25,2.1,.1),(.3,4.7,.7),dk,bev=.08); box((s*3.06,2.1,-.2),(.1,4.3,.1),gr); box((s*3.6,2.0,5),(.4,5,9),hu)
    box((0,4.4,.1),(6.8,.35,.7),dk,bev=.08); box((0,-.1,4.4),(6.6,.2,9.4),fl,bev=0); box((0,4.6,5),(7,.3,9),dk); box((0,2,9.4),(7,5,.2),lt,bev=0)
    for x in(-9,8.5): [ball((x+dx,6.5,.05),(.55,.4,.15),gr) for dx in(-1.1,1.1)]; box((x,-3.5,.1),(4.5,.16,.12),gr)
    bolt((-1.0,.02,.15),180,1.75,0,1,True,False)
    W('scoutA',(2.2,0,4.6),190,1.35); W('troopA',(1.35,0,7.4),178,1.5); green()
    toast((1.7,-.9,-2.5),1.0,(20,30,40))
    e=group((.7,.62,-9.9),0,1); go=M('#e2a52a',0,.28,.5); tube([(1.02*math.cos(math.radians(a)),1.02*math.sin(math.radians(a))*.98,0) for a in range(-10,191,5)],.045,go); ball((0,-.34,.1),(1.35,.32,.4),M('#12843c',0,.25)); end()
    cm=M('#7486d8',.16,.9); [cloud(c,s,cm,i) for i,(c,s) in enumerate((((-9,-6.4,-1),4),((8,-6.6,-2),4.5),((0,-7.4,-1.5),4)))]
    pt((0,3.6,5.5),520,'#fff0d8',.6); pt((0,2.6,1.6),60,'#ffdcae',.4); area((-9,9,-14),(0,1,0),2600,'#a8bcff',6); area((1.5,1.2,-7),(-.3,.8,.1),120,'#ffd9b0',1.2)
    shoot(OUT,WW,H_,spp,(.7,1.0,-11.4),(.1,1.35,0),36,False)
