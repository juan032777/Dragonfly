exec(open('/tmp/l4/crit.py').read())
SHADE=(.60,.55,.80,1)
# a round room of old stone; the wall with the painting
quad([(-30,-1,-3),(30,-1,-3),(30,-1,20),(-30,-1,20)],'#4b4a6e'); quad([(-30,30,0),(30,30,0),(30,-1,0),(-30,-1,0)],'#37365a')
R=R_
for row in range(8):
    x=-9+R.uniform(0,1.2)
    while x<9: w=R.uniform(1.3,2.4); quad([(x+.05,-.99,row*1.05+.04),(x+w-.05,-.99,row*1.05+.04),(x+w-.05,-.99,row*1.05+1.0),(x+.05,-.99,row*1.05+1.0)],R.choice(['#55547c','#504f76','#5a5983','#4f4d72'])); x+=w
def oval2(x,y,z,a,b,c,rot=0,n=48): quad([(x+math.cos(t)*a*math.cos(rot)-math.sin(t)*b*math.sin(rot),y,z+math.cos(t)*a*math.sin(rot)+math.sin(t)*b*math.cos(rot)) for t in[k/n*math.tau for k in range(n)]],c)
def st(P,w,c,y=-.9,n=8): P=spl([(p[0],0,p[1]) for p in P],n); N=len(P); b=bmesh.new(); L=[]; 
def stroke(P,w,c,y=-.90,n=8,taper=True):
    P=spl([(p[0],0,p[1]) for p in P],n); N=len(P); A_,B_=[],[]
    for i,p in enumerate(P):
        d=(P[min(N-1,i+1)]-P[max(0,i-1)]).normalized(); s=V((-d.z,0,d.x)); q=w*(1 if not taper else (.35+.65*math.sin(math.pi*(i/(N-1))**.8)))*(1+.10*math.sin(i*1.7)); A_.append(p+s*q); B_.append(p-s*q)
    me=bpy.data.meshes.new('s'); me.from_pydata([(v.x,y,v.z) for v in A_+B_],[],[(i,i+1,N+i+1,N+i) for i in range(N-1)]); o=bpy.data.objects.new('s',me); bpy.context.collection.objects.link(o); fl(o,c)
OC,RE,CR_,DK,GO='#e0a04a','#b4532f','#f4e3bd','#2e1f2c','#ffd873'
[oval2(-.55,-.98+.002*k,3.6,4.3-.28*k,3.45-.24*k,c) for k,c in enumerate(('#5f5c84','#6f688c','#837693','#9a8798'))]          # where the light falls
# the tree: trunk, roots, branches that curl, five hearts in it
quad([(x-.55,-.95,z) for x,z in((-.55,1.15),(-.36,2.2),(-.42,3.4),(-.7,4.3),(.7,4.3),(.42,3.4),(.36,2.2),(.55,1.15))],RE)
for s in(1,-1):
    for P,w in(([(.25,3.5),(.9,4.4),(1.7,4.9),(2.5,4.8),(2.75,4.25),(2.35,3.95),(2.1,4.25)],.13),([(.2,4.0),(.6,5.0),(1.2,5.65),(1.85,5.75),(2.05,5.35),(1.75,5.15)],.11),([(.3,1.5),(.9,1.15),(1.7,1.02),(2.3,1.12)],.13),([(.1,4.2),(.18,5.1),(.55,5.95),(.95,6.15)],.09)): stroke([(-.55+s*x,z) for x,z in P],w,RE,-.945)
for i in range(44): a=R.uniform(.15,2.99); d=R.uniform(1.6,3.0); x,z=-.55+math.cos(a)*d*1.05,3.75+math.sin(a)*d*.92; oval2(x,-.94,z,.13,.055,R.choice([OC,CR_,'#c9843c']),R.uniform(0,3))
for i in range(5): a=math.pi*(.5+(i-2)*.19); x,z=-.55+math.cos(a)*1.95,3.55+math.sin(a)*1.75; oval2(x,-.93,z,.21,.21,CR_); oval2(x,-.925,z,.15,.15,('#e8622e','#4aa8e0','#4fbf6a','#f6f3e6','#9a6be0')[i]); [stroke([(x+math.cos(b)*.27,z+math.sin(b)*.27),(x+math.cos(b)*.36,z+math.sin(b)*.36)],.016,CR_,-.925,3,False) for b in[k/8*math.tau for k in range(8)]]
# the fox, asleep round the child: one big curl, three tails
X0,Z0=-.55,1.72
stroke([(X0+1.05,Z0+.15),(X0+.55,Z0+.62),(X0-.25,Z0+.62),(X0-.95,Z0+.30),(X0-1.28,Z0-.18)],.34,'#3a4670',-.91,10)
for k,c in enumerate(('#2f3a5e','#54628a','#3a4670')): stroke([(X0+1.05,Z0+.15-.05*k),(X0+1.50+.06*k,Z0-.25),(X0+1.1,Z0-.62-.07*k),(X0+.2,Z0-.66-.10*k),(X0-.55+.25*k,Z0-.55-.10*k)],.20,c,-.905+.004*k,10); [oval2(X0-.45+.25*k,-.885+.004*k,Z0-.56-.10*k,.24,.10,CR_,-.15)]
quad([(X0-1.0,-.89,Z0+.32),(X0-.72,-.89,Z0+.12),(X0-.98,-.89,Z0-.18),(X0-1.62,-.89,Z0-.30),(X0-1.36,-.89,Z0+.14)],'#3a4670'); quad([(X0-1.05,-.888,Z0+.24),(X0-.92,-.888,Z0+.74),(X0-.76,-.888,Z0+.20)],'#2f3a5e'); quad([(X0-1.28,-.888,Z0+.16),(X0-1.26,-.888,Z0+.64),(X0-1.03,-.888,Z0+.26)],'#2f3a5e')
stroke([(X0-1.24,Z0+.03),(X0-1.13,Z0-.03),(X0-1.02,Z0+.02)],.016,GO,-.88,4,False); oval2(X0+.55,-.885,Z0+.50,.15,.15,GO); oval2(X0+.61,-.88,Z0+.53,.12,.13,'#3a4670'); [oval2(X0+x,-.88,Z0+z,.035,.035,GO) for x,z in((.2,.60),(-.02,.66),(-.24,.60),(-.44,.66))]
# the child between his tails: only a small cream shape with dark spiky hair
oval2(X0+.18,-.875,Z0-.14,.40,.20,OC,.08); oval2(X0-.30,-.87,Z0-.02,.20,.19,CR_); [quad([(X0-.30+math.cos(a-.28)*.17,-.866,Z0+math.sin(a-.28)*.17),(X0-.30+math.cos(a)*.31,-.866,Z0+math.sin(a)*.31),(X0-.30+math.cos(a+.28)*.17,-.866,Z0+math.sin(a+.28)*.17)],DK) for a in(.35,.85,1.35,1.85,2.35)]; quad([(X0-.30+math.cos(a)*.19,-.865,Z0+math.sin(a)*.175) for a in[.1+k/12*2.6 for k in range(13)]],DK)
[stroke([(X0-.30+x-.045,Z0-.05),(X0-.30+x,Z0-.075),(X0-.30+x+.045,Z0-.05)],.010,DK,-.86,4,False) for x in(-.07,.07)]
# old: cracks, flakes, moss
for P in([(2.6,6.6),(2.2,5.7),(2.5,5.0),(2.1,4.3)],[(-4.3,2.9),(-3.7,2.5),(-3.5,1.8),(-3.0,1.4)],[(1.9,.6),(1.6,1.2),(1.9,1.6)]): stroke(P,.045,'#33324f',-.86,6)
for i in range(26): x,z=R.uniform(-4,3),R.uniform(.9,6.3); quad([(x+math.cos(a)*R.uniform(.05,.15),-.855,z+math.sin(a)*R.uniform(.05,.13)) for a in[k/6*math.tau for k in range(6)]],R.choice(['#55547c','#5a5983']))
for x,z,k in((-5.2,0,.9),(4.8,0,1.0),(-4.1,0,.5),(3.7,.0,.55)): bush(x,-.3,k,['#3f8f78','#2f7566','#57b08a'],int(x*3)%7)
# the light comes in from the right through the moon door, three mirrors long
F=T((2.35,2.3,0))@RZ(20)@K(1.18); char('Flex_HD','Idle',14,F,.012); blob(2.35,2.3,.85,.3,'#2a294a',.02)
for i in range(26): ball((R.uniform(-5,3),R.uniform(0,1.5),R.uniform(.5,6)),(.03,.03,.03),'#ffe9a8',Matrix(),0)
shoot((.15,13.5,2.9),(.15,0,3.1),42,'#22305f',SM)
