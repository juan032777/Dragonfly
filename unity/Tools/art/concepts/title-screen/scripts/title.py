src=open('/tmp/l5/boss.py').read(); exec(src[:src.index("\nif w=='p1'")]); exec(open('/tmp/l5/pose.py').read())
WIDE=W>H; R=random.Random(12); BG='#3a2a78'
lerp=lambda a,b,t:[a[i]+(b[i]-a[i])*t for i in range(3)]; h2=lambda c:[int(c[i:i+2],16) for i in(1,3,5)]; hx2=lambda c:'#%02x%02x%02x'%tuple(int(max(0,min(255,round(v)))) for v in c)
def grad(stops,t):
    for (a,ca),(b,cb) in zip(stops,stops[1:]):
        if t<=b: return hx2(lerp(h2(ca),h2(cb),(t-a)/(b-a)))
    return stops[-1][1]
S_=[(0,'#ffd48a'),(.10,'#ffb277'),(.22,'#e9806f'),(.38,'#a9578f'),(.56,'#6a3f9a'),(.78,'#3a2b7c'),(1,'#1f1a50')]
N_=120; z0,z1=-14,135
for k in range(N_): a=z0+(z1-z0)*k/N_; b=z0+(z1-z0)*(k+1.05)/N_; quad([(-170,-150,a),(170,-150,a),(170,-150,b),(-170,-150,b)],grad(S_,k/(N_-1)))
for i in range(150):
    x,z=R.uniform(-90,90),R.uniform(46,112); circ(x,-148,z,R.choice([.13,.18,.26,.38]),'#fff4d2')
MX,MZ,MR=(0,72,25) if not WIDE else (-37,35,22)
for r_,c,al in((1.42,(1,.84,.72),.10),(1.26,(1,.88,.74),.14),(1.12,(1,.92,.78),.22)): m=toon('mh%f'%r_,c,sh=(1,1,1),hi=(1,1,1),alpha=al); o=circ(MX,-146-r_,MZ,MR*r_,'#fff'+'fff'); o.data.materials.clear(); o.data.materials.append(m)
circ(MX,-145,MZ,MR,'#fff0c4')
for x,z,r_ in((-9,8,4.2),(7,-6,5.2),(3,11,2.6),(-5,-10,3.0),(13,5,2.4),(-14,-3,2.0)): circ(MX+x,-144.5,MZ+z,r_,'#f7dfa6')
# thin clouds with a clean edge
for x,z,l in ((62,46,17),(18,52,11),(-70,52,13)) if WIDE else ((-34,37,15),(30,46,17),(24,30,12),(-40,62,11),(44,72,10)):
    for k in range(5): circ(x+(k-2)*l*.36,-143+k*.05,z+(.9,1.7,2.4,1.5,.8)[k],(2.0,3.0,3.8,2.9,1.9)[k]*l/14,'#d9829a' if z<50 else '#8a5bb0',1.35)
    [circ(x+e*l,-142.4,z-.55,1.05,'#d9829a' if z<50 else '#8a5bb0') for e in(-1,1)]
    quad([(x-l,-142.5,z-1.6),(x+l,-142.5,z-1.6),(x+l,-142.5,z+.5),(x-l,-142.5,z+.5)],'#d9829a' if z<50 else '#8a5bb0')
def hill(y,z,a,c,k,ph): P=[(-170,y,-30)]+[(x,y,z+a*math.sin(x*k+ph)+a*.45*math.sin(x*k*2.7+ph*2)) for x in range(-170,171,3)]+[(170,y,-30)]; quad(P,c)
hill(-130,9.5,3.4,'#9c5a8c',.055,1); hill(-110,6.5,2.6,'#7a4a86',.07,2.4)
# Ceibah, far away, over all the others
CX=36 if not WIDE else 34; CB='#5b3a78'
tube(spl([(CX,-104,-4),(CX-.8,-104,14),(CX+.4,-104,30)],8),[5.4,3.3,2.8],CB,Matrix(),0,14)
for s,a in((1,9),(-1,8),(1,5)): tube(spl([(CX,-104,20),(CX+s*6,-104,26),(CX+s*a*1.5,-104,32)],6),[2,1.3,.5],CB,Matrix(),0,10)
for x,z,r_ in((0,38,11),(-11,34,8),(12,34.5,8.5),(-5,43,8),(7,43,7.5),(-17,31,5),(18,31.5,5)): ball((CX+x,-103,z),(r_*1.15,1,r_*.62),'#6d4590',Matrix(),0)
for x,z,r_ in((-3,42.5,6),(8,40,5),(-12,36.5,4.6),(14,36,4)): ball((CX+x,-101.5,z),(r_*1.1,.5,r_*.5),'#8a59a8',Matrix(),0)
def farwood(y,z,c,c2,n,h,seed):
    q=random.Random(seed); hill(y,z,.5,c,.11,seed)
    for i in range(n):
        x=-62+124*i/n+q.uniform(-2,2)
        if abs(x+1)<(7 if y>-60 else 10): continue
        k=q.uniform(.75,1.25)*h
        if q.random()<.45: [quad([(x-k*(.34-.07*j),y+.1+j*.02,z+k*(.25+.30*j)),(x+k*(.34-.07*j),y+.1+j*.02,z+k*(.25+.30*j)),(x,y+.1+j*.02,z+k*(.78+.27*j))],c if j%2 else c) for j in range(3)]; quad([(x-k*.04,y,z-1),(x+k*.04,y,z-1),(x+k*.04,y,z+k*.3),(x-k*.04,y,z+k*.3)],c)
        else: tube([(x,y,z-1),(x,y,z+k*.6)],[k*.07,k*.05],c,Matrix(),0,8); [ball((x+a*k,y+.2,z+b*k),(r_*k,.3,r_*k*.8),cc,Matrix(),0) for a,b,r_,cc in((0,.78,.34,c),(-.24,.64,.25,c),(.25,.66,.26,c),(-.08,.86,.19,c2))]
farwood(-84,3.2,'#4f3a78','#5f478a',26,15,3); farwood(-52,1.6,'#2f4a6e','#3b5c80',22,11,5)
# the ground and the path
quad([(-200,40,0),(200,40,0),(200,-52,0),(-200,-52,0)],'#3f7a5b')
px=lambda y:1.5*math.sin((y-4)*.16)+(.0 if y>0 else .9*math.sin(y*.07)); pw=lambda y:1.55+.35*math.sin(y*.5)
def strip(y0,y1,w0,c,z,n=90):
    L=[];R2=[]
    for i in range(n+1): y=y0+(y1-y0)*i/n; L.append((px(y)-pw(y)*w0,y,z)); R2.append((px(y)+pw(y)*w0,y,z))
    for i in range(n): quad([L[i],L[i+1],R2[i+1],R2[i]],c)
strip(14,-50,1.28,'#2f6350',.01); strip(14,-50,1.10,'#a8666a',.02); strip(14,-50,.96,'#e0937a',.03)
for i in range(70):
    y=R.uniform(-44,12); s=R.choice([-1,1]); x=px(y)+s*R.uniform(2.6,16); blob(x,y,R.uniform(.5,1.8),R.uniform(.25,.7),R.choice(['#4b8c62','#356c54','#549a66']),.012)
for i in range(27):
    y=11.2-i*1.35; x=px(y)+R.uniform(-.55,.55); r_=R.uniform(.34,.56); n=9; a0=R.uniform(0,1); P=[(x+math.cos(a0+k/n*math.tau)*r_*R.uniform(.9,1.1),y+math.sin(a0+k/n*math.tau)*r_*.72) for k in range(n)]
    quad([(a*1+0,b-.05,.035) for a,b in [(x+(p-x)*1.16,y+(q_-y)*1.16) for p,q_ in P]],'#8d5565'); quad([(a,b,.09) for a,b in P],'#8f7fa8'); quad([(x+(a-x)*.80-.03,y+(b-y)*.78-.03,.095) for a,b in P],'#a897bd')
def tuft(x,y,k,c,seed):
    q=random.Random(seed)
    for i in range(8): a=q.uniform(-.75,.75); h=q.uniform(.6,1.05)*k; blade([(x+i*.03*k,y+q.uniform(-.1,.1),0),(x+a*.35*k,y,h*.6),(x+a*.9*k,y,h)],lambda t:.15*k*math.sin(min(1,t*.8+.25)*math.pi)**.8+.006,c[i%len(c)],Matrix(),.012)
GR=['#58a060','#468a58','#74b866']
for i in range(210):
    y=R.uniform(-26,10.2); s=R.choice([-1,1]); x=px(y)+s*(pw(y)*1.15+R.uniform(.1,7.5)); tuft(x,y,R.uniform(.55,1.0),GR,i)
def shr(x,y,k,c,c2,seed=0,line=.03):
    """a big mushroom: a stem with a skirt, a round hat with spots that glow, light under the hat"""
    q=random.Random(seed); M_=T((x,y,0))@RY(q.uniform(-7,7))@K(k); tube(spl([(0,0,-.1),(.05,0,.55),(0,0,1.15)],6),[.20,.135,.12],'#e9dff2',M_,line/k,16); tube([(.0,0,.80),(0,0,.72)],[.13,.19],'#cdbde0',M_,line/k*.7,16); C=M_@T((0,0,1.05)); ball((0,0,.02),(.60,.60,.10),c2,C,line/k); dome(C@T((0,0,.03)),(.74,.74,.52),c,line/k)
    for a,e,r_ in((1.2,.35,.105),(1.95,.62,.085),(2.3,.22,.10),(1.55,.95,.075),(.72,.66,.08),(.45,.25,.07),(2.75,.55,.06)): ball((math.cos(a)*.74*math.cos(e),math.sin(a)*.74*math.cos(e),.03+.52*math.sin(e)),(r_,r_,r_*.75),'#fff3c8',C,0)
CY,VI_,PI_=('#35c9d6','#9ff3ee'),('#8a55e0','#cfa8ff'),('#f0679f','#ffc0d4')
big=[(-8.6,2,1.9,VI_),(-10.6,.5,2.6,CY),(-3.4,7.6,.85,PI_),(8.8,1,2.7,VI_),(6.6,3.6,1.5,PI_),(11,3.5,1.5,CY),(3.6,6.6,.8,CY),(-7.2,6.2,.8,CY)] if WIDE else [(-5.2,1.2,2.9,CY),(5.6,-.6,3.3,VI_),(-7.6,-4,3.0,PI_),(8.6,-5,2.9,CY),(4.3,4.6,1.35,PI_),(-4.0,5.6,1.25,VI_),(3.4,7.0,.72,CY),(-3.3,8.3,.62,PI_),(-4.6,8.6,.95,CY),(4.7,8.4,1.0,VI_)]
for i,(x,y,k,c) in enumerate(big): blob(x,y,.9*k,.34*k,'#2c5c4c',.016); shr(x,y,k,*c,i)
for i in range(38):
    y=R.uniform(-34,2); s=R.choice([-1,1]); x=px(y)+s*(pw(y)*1.3+R.uniform(.3,13)); shr(x,y,R.uniform(.5,1.15),*R.choice([CY,VI_,PI_,VI_,CY]),i+40,.022)
for x,y,k,cols,sd in((-6.6,3.6,1.15,('#3f8f5c','#57a866','#2f7552'),1),(6.9,3.2,1.25,('#3f8f5c','#57a866','#2f7552'),2),(-8.4,-1,1.5,('#2f7552','#3f8f5c'),3),(9.4,-1.5,1.4,('#2f7552','#3f8f5c'),4)): bush(x,y,k,cols,sd)
for i in range(26):
    y=R.uniform(-8,11); s=R.choice([-1,1]); x=px(y)+s*(pw(y)*1.2+R.uniform(.1,4)); c=R.choice(['#ffd45e','#ff8fb0','#f3ecff']); tube([(x,y,0),(x+.03,y,.34)],[.018,.014],'#3f8f5c',Matrix(),.008,6); [ball((x+.03+math.cos(a)*.075,y+.01,.38+math.sin(a)*.075),(.055,.03,.055),c,Matrix(),.007) for a in[k/5*math.tau for k in range(5)]]; ball((x+.03,y+.05,.38),(.035,.02,.035),'#a5622a',Matrix(),0)
# big trees on both sides, like a gate
BK1,BK2_='#5a3a5c','#42294a'
for x,y,r_,h,l,s in((-10.4,-3.5,1.5,24,-1.6,1),(11.0,-5,1.7,26,1.8,2)) if not WIDE else ((-21,-6,1.5,24,-1.6,1),(21,-6,1.7,26,1.8,2)):
    trunk(x,y,r_,h,BK1,BK2_,l,s,.045)
    sg=-1 if x>0 else 1
    for cx,cz,k,sd in((1.0,16.2,1.9,1),(3.3,17.6,1.8,2),(-1.4,18.0,2.2,3),(2.6,20.2,2.4,4),(.2,13.9,1.3,5),(5.6,20.6,1.9,6)): leafcloud(x+sg*cx,y+2+.25*sd,cz,k,['#2f6e5e','#3a8167','#275e55'],s*10+sd,.045,10)
# moths and sparks
def rnd(P,n=9):
    """a round closed line through soft corners"""
    m=len(P); O=[]
    for i in range(m):
        a,b,c=P[i],P[(i+1)%m],P[(i+2)%m]; p0=((a[0]+b[0])/2,(a[1]+b[1])/2); p2=((b[0]+c[0])/2,(b[1]+c[1])/2)
        for j in range(n): t=j/n; O.append(tuple((1-t)**2*p0[q]+2*t*(1-t)*b[q]+t*t*p2[q] for q in(0,1)))
    return O
def moth(x,y,z,k,a,gold=False):
    c1,c2,b_=('#ffc63a','#fff0a8','#fff6de') if gold else ('#4f6ef0','#ffd35a','#fff6ee'); M_=T((x,y,z))@RY(a)@K(k)
    for s in(1,-1):
        for P,c in(([(-.02,.02),(.10,.40),(.50,.62),(.84,.44),(.70,.02),(.24,-.10)],c1),([(-.02,.04),(.30,.06),(.62,-.16),(.48,-.56),(.14,-.46),(.02,-.16)],c1)):
            P=rnd(P); o=quad([M_@V((s*p[0],0,p[1])) for p in P],c); cx=sum(p[0] for p in P)/len(P); cz=sum(p[1] for p in P)/len(P); O=quad([M_@V((s*(cx+(p[0]-cx)*1.14),-.02,cz+(p[1]-cz)*1.16)) for p in P],'#1b1338')
        quad([M_@V((s*(.47+math.cos(t)*.10),.02,.28+math.sin(t)*.10)) for t in[j/16*math.tau for j in range(16)]],c2)
    ball((0,.05,-.02),(.085,.08,.20),b_,M_,.014/k); ball((0,.07,.19),(.085,.08,.08),b_,M_,.014/k); [tube([(s*.03,.07,.26),(s*.12,.07,.38)],[.012,.016],'#1b1338',M_,0,5) for s in(1,-1)]; [ball((s*.035,.145,.20),(.016,.012,.022),'#1b1338',M_,0) for s in(1,-1)]
if WIDE: [moth(*m_) for m_ in((-.9,8,2.5,.40,14),(-8.6,7,3.2,.42,-18,True),(7.6,7,2.3,.42,16),(.6,7,6.9,.40,-20,True))]
if not WIDE:
    for m_ in((-3.1,7,5.1,.55,14),(3.3,6.5,4.6,.62,-18,True),(-4.0,4,7.4,.52,-22),(4.2,3,8.8,.55,20),(1.6,9.5,1.9,.34,-12),(-1.9,8.8,2.5,.36,16,True)): moth(*m_)
for i in range(60): spark((R.uniform(-7,7),R.uniform(-6,10),R.uniform(.4,10)),R.uniform(.03,.10),R.choice(['#ffe9a0','#fff6d6']))
if os.environ.get('RID','1')=='1':
    if WIDE: riderp(T((-4.1,5,4.75))@RZ(108)@RY(2)@RX(-8)@K(1.45),'Fly',3,L=.010)
    else: riderp(T((.25,5,9.45))@RZ(126)@RY(float(os.environ.get('RY_','12')))@RX(float(os.environ.get('RX_','-8')))@K(2.0),'Fly',3,L=.010)
if WIDE: shoot((0,20,2.8),(0,0,4.9),52,BG,SM)
else: shoot((0,20,2.6),(0,0,6.3),54,BG,SM)
