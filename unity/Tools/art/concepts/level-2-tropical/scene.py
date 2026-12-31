import os
exec(open('/tmp/dk/parts.py').read())
A='/tmp/bl/a2'; SHADE_=0
def fl(o,c): o.data.materials.append(MATS.setdefault(c,flat(c,c))); return o
def poly(P,z,c): b=bmesh.new(); b.faces.new([b.verts.new((x,y,z)) for x,y in P]); me=bpy.data.meshes.new('p'); b.to_mesh(me); b.free(); o=bpy.data.objects.new('p',me); bpy.context.collection.objects.link(o); return fl(o,c)
def blob(x,y,rx,ry,c='#dcb983',z=.012,rot=0): poly([(x+math.cos(a)*rx*math.cos(rot)-math.sin(a)*ry*math.sin(rot),y+math.cos(a)*rx*math.sin(rot)+math.sin(a)*ry*math.cos(rot)) for a in[k/36*math.tau for k in range(36)]],z,c)
# ground, wet sand, foam, sea (the sea is on the left of the picture, +x)
poly([(-400,30),(400,30),(400,-900),(-400,-900)],0,'#f6dfa6')
sh=lambda y:7.6+1.1*math.sin(y*.16)+.5*math.sin(y*.41+1)-max(0,-y-30)*.10   # shore line
ys=[26-.8*i for i in range(160)]
def sea(off,z,c,far): poly([(sh(y)+off(y),y) for y in ys]+[(-600,ys[-1]-2),(-600,-900),(900,-900),(900,30)],z,c)
sea(lambda y:-1.5+.2*math.sin(y),.004,'#e3c288',0); sea(lambda y:-.35+.25*math.sin(y*1.3),.008,'#fffdf2',0); sea(lambda y:.10+.28*math.sin(y*1.3+.6),.012,'#8fe3df',0); sea(lambda y:2.2+.6*math.sin(y*.7),.016,'#3fc4d3',0); sea(lambda y:6.5+1.2*math.sin(y*.35),.020,'#239fc6',0); sea(lambda y:20+3*math.sin(y*.2),.024,'#1c84b8',0)
for i in range(70): y=16-R_.random()*110; x=sh(y)+R_.uniform(1.5,46); w=R_.uniform(.5,2.0)*(1-y/70); poly([(x-w,y),(x,y+.05-y*.002),(x+w,y),(x,y-.05)],.03,'#c9f3f0')
for x,y,z,r in((330,-880,205,44),(275,-880,190,30),(385,-880,192,30),(60,-880,300,40),(5,-880,290,26),(-330,-880,235,40),(-280,-880,225,26)): bpy.ops.mesh.primitive_uv_sphere_add(segments=32,ring_count=16,radius=r,location=(x,y,z)); o=bpy.context.object; o.scale=(1.7,1,.40); fl(o,'#e4f7fb')
blob(6,-160,44,34,'#f6dfa6',.6); blob(6,-160,50,40,'#fffdf2',.4)
for n,p,l in(('CastleNear',T((6,-165,1)),.16),('CastleGate',T((6,-147.4,1)),.12),('CastleFlag',T((6,-165,19))@K(2),.09)): add(n,'Beach',p,l)
# jungle on the right
for x,y,k,s in((-9,-14,.95,3),(-12.5,-20,1.1,4),(-9.5,-27,1.0,5),(-14.5,-33,1.25,6),(-11,-42,1.1,8),(-17,-50,1.4,9),(-13.5,-62,1.2,10),(-19,-70,1.4,11)): palm(T((x,y,0))@RZ(R_.uniform(-20,30))@K(k),7.6,(1.5,.5),s,9,3.6,3,.03+.0012*-y); blob(x+.6,y,1.4,.7)
def bush(x,y,k,seed):
    q=random.Random(seed)
    for i in range(9): a=i/9*math.tau+q.uniform(-.2,.2); d=V((math.cos(a),math.sin(a),0)); e=q.uniform(.8,1.15); P=[d*(e*1.3*t)+V((0,0,e*(1.9*t-1.35*t*t))) for t in[j/9 for j in range(10)]]; blade(P,lambda t:.34*math.sin(min(1,t*1.1+.06)*math.pi)**.7*(1-t*.3)+.01,(G1,G2,'#35a08a')[(i+seed)%3],T((x,y,0))@K(k),.02+.0008*-y)
for i,(x,y,k) in enumerate(((-6.9,-8,1.1),(-8.6,-11,1.4),(-7.6,-18,1.2),(-8.6,-24,1.6),(-9.6,-31,1.5),(-9.0,-38,1.5),(-11,-48,1.8),(-7.4,.8,1.15))): bush(x,y,k,i); blob(x,y,1.5*k,.6*k)
def flower(p,c,s=1):
    for k in range(5): a=k/5*math.tau; ball(V(p)+V((math.cos(a)*.13*s,.03,math.sin(a)*.13*s)),(.105*s,.04*s,.085*s),c,Matrix(),.01,RY(-math.degrees(a)))
    ball(V(p)+V((0,.09*s,0)),(.05*s,.09*s,.05*s),'#ffd84a',Matrix(),.007)
for p,c in(((-6.6,-7.0,.95),'#ff6fa3'),((-7.3,-7.2,1.35),'#ff8a4a'),((-7.0,1.7,.75),'#ff6fa3'),((-7.9,-9.9,1.5),'#ff6fa3'),((-7.0,-16.9,1.3),'#ff8a4a')): flower(p,c,1.25)
# the palm that leans over the path: he shoots it and the nuts come down
top=palm(T((-5.6,-3.4,0)),6.4,(4.2,1.0),21,11,4.0,2,.03); blob(-3.5,-3.4,2.6,.5)
# the left palm in front
palm(T((8.3,-9.5,0))@K(1.0),7.4,(-1.3,.2),14,9,3.5,3,.032)
# pineapples
pineapple(T((-5.35,1.0,0))@RZ(20)@K(1.05),1,.016); blob(-5.35,1.0,1.0,.45)
pineapple(T((4.02,3.7,0))@K(1.0),1,.016,True); blob(4.02,3.7,1.0,.45); pineapple(T((-6.0,-4.6,0))@K(1.0),1,.018); blob(-6.0,-4.6,1.0,.45)
for x,y,z,a in((3.45,3.6,2.62,20),(4.45,3.5,3.15,-30),(3.75,3.4,3.35,10)):
    O=T((x,y,z))@RZ(a)@K(1.25)
    ball((0,0,0),(.045,.05,.11),'#6b4a1e',O,.012)
    for s in(1,-1): ball((s*.13,0,.06),(.13,.02,.11),'#ffd23a',O,.012,RY(-s*25)); ball((s*.09,0,-.08),(.08,.02,.075),'#ffb02e',O,.012,RY(s*20))
# Flex, his shot, Nyx
SM_=SM; FX=T((2.35,3.0,0))@RZ(-112); char('Flex_HD',os.environ.get('CL','AimOne'),int(os.environ.get('FR','10')),FX,.012); blob(2.3,3.05,.95,.36)
char('Nyx_HD','Hover',6,T((3.3,-1.8,4.15))@RZ(-122)@RX(-6)@K(.80),.013)
B0,B1=V((1.2,3.42,1.63)),V((.86,3.2,1.62))
for r_,c,q in((.17,'#2f8dff',0),(.115,'#8fe6ff',.05),(.06,'#ffffff',.10)): ball(B1+V((0,q*2,0)),(r_*1.5,r_,r_),c,Matrix(),.012 if q==0 else 0)
for k in(-1,0,1): tube([B1+V((.30,0,k*.08)),B1+V((.62+.1*(k==0),.02,k*.08))],[.022,.005],'#8fe6ff',Matrix(),0,6)
Z=RZ
coconut((1.25,.6,3.02),.17,Matrix(),.015,(.8,1,-.2)); [tube([(1.02-.02*k,.6,3.06+.10*k),(.45-.05*abs(k),.6,3.02+.10*k-.05)],[.022,.004],'#ffffff',Matrix(),0,6) for k in(-1,0,1)]
exec(open('/tmp/show1.py').read()[open('/tmp/show1.py').read().index('def crab'):open('/tmp/show1.py').read().index('crab((0,1.2')]); crab((-4.0,-23,0),8,.95); blob(-4.0,-23,1.6,.4)
# ducks: the captain walks in front, the others bump into each other behind him
D=[(-.25,1.9,-62,1,1,1),(-1.8,.65,-60,1,-1,0),(-3.15,-.6,-56,1,1,0)]
for i,(x,y,a,k,s,l) in enumerate(D): duck(T((x,y,0))@RZ(a)@K(1.06),('sling','march','throw')[i],.014,s,(6,18,14)[i],bool(l)); blob(x,y,.62,.26)
duck(T((-2.75,4.3,0))@RZ(8)@K(1.08),'bonk',.015,0,-6); blob(-2.75,4.4,.95,.42)
coconut((-3.75,4.5,.23),.24,Matrix(),.016,(.5,1,.2)); blob(-3.8,4.5,.34,.15)
coconut((-2.2,2.6,2.75),.24,Matrix(),.016,(-.3,1,-.5)); coconut((-1.35,-.6,4.2),.24,Matrix(),.016,(.3,1,-.3))
for x,y,z in((-2.2,2.6,2.75),(-1.35,-.6,4.2)):
    for k in(-1,0,1): tube([(x+k*.15,y,z+.42+(k==0)*.08),(x+k*.13,y,z+.85+(k==0)*.25)],[.012,.022],'#ffffff',Matrix(),0,6)
drop(T((1.75,-10.5,3.3))@RZ(-20),('#ff6a55','#fff3da'),7,.022); drop(T((-1.4,-22,5.6))@RZ(-10),('#ffc83a','#fff3da'),-8,.034); drop(T((9.5,-32,13.5))@RZ(-20),('#ff6a55','#fff3da'),5,.040); drop(T((1.5,-52,17))@RZ(-10),('#4fc3b8','#fff3da'),5,.06)
blob(1.75,-10.5,.9,.3); blob(-1.4,-22,1,.3)
exec(open('/tmp/dk/extra.py').read()) if os.path.exists('/tmp/dk/extra.py') else None
shoot((.15,14.0,2.5),(.05,0,2.75),51,'#86d2ee',SM)
