import os,json
exec(open('/tmp/l4/crit.py').read()); R=random.Random(5); w=os.environ['W']
def gl(P,w=.035,M_=Matrix(),c='#ffe48a',n=5): tube(spl([(p[0],0,p[1]) for p in P],n),[w*.5,w,w,w*.5],c,M_,0,6)
D_='/tmp/l4/owl/'; J=json.load(open(D_+'GreatOwl_Materials.json')); COL={m['name']:tuple(m['color'][:3]) for m in J['materials']}
def load(file,clip,fr,M_,mood='wrong',line=.035,tint=None,hide=(),soft=None):
    old=set(bpy.data.objects); oa=set(bpy.data.actions); bpy.ops.import_scene.fbx(filepath=D_+file+'.fbx'); new=[o for o in bpy.data.objects if o not in old]; a=[o for o in new if o.type=='ARMATURE'][0]; me=[o for o in new if o.type=='MESH'][0]; act=[q for q in bpy.data.actions if q not in oa and q.name.split('|')[-1].split('.')[0]==clip][0]; a.animation_data_create(); a.animation_data.action=act; a.animation_data.action_slot=act.slots[0]
    bpy.context.scene.frame_set(fr+1)
    if soft:
        B={b.name:b.matrix_basis.copy() for b in a.pose.bones}; ac=[q for q in bpy.data.actions if q not in oa and q.name.split('|')[-1].split('.')[0]=='Calm'][0]; a.animation_data.action=ac; a.animation_data.action_slot=ac.slots[0]; bpy.context.scene.frame_set(21); bpy.context.view_layer.update(); F_={b.name:b.matrix_basis.copy() for b in a.pose.bones if b.name.split('_')[0] in('brow','lid','pup','bup','jaw')}; a.animation_data_clear()
        for b in a.pose.bones: b.matrix_basis=F_.get(b.name,B[b.name])
    if hide: a.animation_data_clear(); [setattr(a.pose.bones[b],'scale',(.001,)*3) for b in hide]
    bpy.context.view_layer.update(); dm=bpy.data.meshes.new_from_object(me.evaluated_get(bpy.context.evaluated_depsgraph_get())); W0=me.matrix_world.copy(); o=bpy.data.objects.new('owl',dm); bpy.context.collection.objects.link(o); o.matrix_world=M_@W0; [bpy.data.objects.remove(q) for q in new]; c2=dict(COL); c2.update({k:hx(v['colour']) for k,v in J['moods'][mood].items()})
    for i,m in enumerate(list(dm.materials)):
        n=m.name.split('.')[0]; c=tuple(c2.get(n,(.5,.3,.2))[:3]); glow_=n.endswith(('_eye','_crack','_hg','_cml','_omoon','_owhite'))
        if tint and not(glow_ and tint[1]): c=tint[0]
        dm.materials[i]=toon('o%s%s%s'%(n,mood,tint),c,sh=(1,1,1) if glow_ or tint else (.50,.46,.74),hi=(1,1,1) if glow_ or tint else (1.06,1,.96))
    n=len(dm.materials)
    if line: dm.materials.append(ink()); s=o.modifiers.new('i','SOLIDIFY'); s.thickness=line/o.matrix_world.to_scale().x; s.offset=1; s.use_flip_normals=True; s.material_offset=n; s.use_rim=False; s.thickness_clamp=0
    return o
owl=lambda clip,fr,M_,**k: load('GreatOwl',clip,fr,M_,**k)
heart=lambda M_,gone=(),**k: load('HeartglowClamp','Still',0,M_,line=.02,hide=gone,**k)
def halo(x,y,z,r,c,a=.05,n=7):
    for k in range(n): m=toon('g%f%f%f'%(x,r,k),c,sh=(1,1,1),hi=(1,1,1),alpha=a); o=circ(x,y+.002*k,z,r*(1-k/n*.85),'#ffffff'); o.data.materials.clear(); o.data.materials.append(m)
def shape(P,c,a): m=toon('s%f%s'%(R.random(),c),c,sh=(1,1,1),hi=(1,1,1),alpha=a); o=quad(P,'#ffffff'); o.data.materials.clear(); o.data.materials.append(m)
def sky(c,moon=(0,20,14),stars=60,cover=None,mc='#fff1c6',mg='#3a4f8c'):
    if moon: circ(moon[0],-90,moon[1],moon[2]*1.4,mg); circ(moon[0],-89,moon[1],moon[2],mc)
    if cover: circ(moon[0]+cover[0],-88,moon[1]+cover[1],moon[2]*1.03,c)
    for i in range(stars): x,z=R.uniform(-60,60),R.uniform(0,70); (None if moon and math.hypot(x-moon[0],z-moon[1])<moon[2]*1.5 else circ(x,-92,z,R.uniform(.10,.30),'#cfd9ff'))
TW=['#7a5868','#67495f','#8d6a70','#573e58']
def nest(dark=1,rim=True,tw=TW,fl_='#45324f',n=210):
    q=random.Random(3); quad([(-26,16,0),(26,16,0),(26,-15,0),(-26,-15,0)],fl_); 
    for i in range(n):
        x,y=q.uniform(-13,13),q.uniform(-13,11); a=q.gauss(0,.55); L_=q.uniform(1.2,3.4); r=q.uniform(.05,.15); d=V((math.cos(a),math.sin(a)*.8,0)); tube([V((x,y,r*.2))-d*L_/2,V((x,y,r*.2+q.uniform(.02,.12))),V((x,y,r*.2))+d*L_/2],[r*.6,r,r*.4],q.choice(tw),Matrix(),.016,6)
    if rim:
        for i in range(70):
            a=math.pi*(1+q.random()); ra=q.uniform(13.5,16); c=V((math.cos(a)*ra*1.05,math.sin(a)*ra,0)); t=V((-math.sin(a),math.cos(a),0)); h=q.uniform(.1,2.3); L_=q.uniform(3,6); r=q.uniform(.12,.30); tube([c-t*L_/2+V((0,0,h+q.uniform(-.9,.9))),c*1.02+V((0,0,h+.2)),c+t*L_/2+V((0,0,h+q.uniform(-.9,.9)))],[r*.5,r,r*.3],q.choice(tw),Matrix(),.03,7)
def quill(M_,k=1.0,red=True,L=.018):
    M_=M_@T((0,0,1.5*k))@RY(180)
    """one of her feathers, as long as Flex is tall"""
    feather((0,0,0),(0,0,1),2.0*k,.26*k,'#8a5a40',M_,(0,1,0),L,.03); feather((0,.04,.95*k),(0,0,1),1.02*k,.20*k,'#e9cfa2',M_,(0,1,0),0,.012); tube([(0,.05,-.45*k),(0,.06,.8*k),(0,.05,1.9*k)],[.045*k,.035*k,.008],'#f4e6c8',M_,L*.5,6)
    if red: tube([(0,.07,.15*k),(.07*k,.075,.6*k),(-.05*k,.075,1.0*k),(.03*k,.07,1.5*k)],[.01,.035*k,.03*k,.008],'#ff3d3a',M_,0,5)
def flex(clip,fr,x,y,a,k=1.25,sh='#33243f',L=.013): blob(x,y,.95,.36,sh,.15); return char('Flex_HD',clip,fr,T((x,y,.12))@RZ(a)@K(k),L)
def rider(M_,clip='Fly',fr=4,fc='Ride',ff=1,seat=(.02,0,.02),k=.60,L=.014): char('Nyx_HD',clip,fr,M_,L); char('Flex_HD',fc,ff,M_@T(seat)@RZ(90)@K(k),L*.9)
def beam(a,b,r0,r1,c=(.45,.92,1)):
    a,b=V(a),V(b); d=(b-a); n=V((-d.z,0,d.x)).normalized()
    for k,al in((1,.20),(.66,.28),(.30,.5)): shape([a+n*r0*k,b+n*r1*k,b-n*r1*k,a-n*r0*k],c,al)
    for t in(.25,.5,.75): p=a+d*t; rr=r0+(r1-r0)*t; tube([p+n*rr*1.05+V((0,.05,0)),p+d.normalized()*.16+V((0,.05,0)),p-n*rr*1.05+V((0,.05,0))],[.012,.035,.012],'#eaffff',Matrix(),0,5)
def wind(P,w=.07,c='#dfe9ff'): tube(spl(P,8),[.005,w,w*.8,.005],c,Matrix(),0,6)
def leaves(n,x=(-8,8),z=(.5,8),y=(-3,4),c=('#9a9bb0','#b9bacb','#7b7c94'),s=(.16,.34)):
    for i in range(n): a=R.uniform(0,6.28); feather((R.uniform(*x),R.uniform(*y),R.uniform(*z)),(math.cos(a),.2,math.sin(a)),R.uniform(*s),.08,R.choice(c),Matrix(),(0,1,0),.012,.01)
NB='#1d2a55'
if w=='p1':    # Ancient Forest: on foot, against the wind
    sky('#39405f',(7,26,11),40,mg='#5a638c',mc='#e9e6dc')
    quad([(-300,30,0),(300,30,0),(300,-400,0),(-300,-400,0)],'#474c66'); quad([(-60,4.0,.01),(60,4.0,.01),(60,-2.4,.01),(-60,-2.4,.01)],'#6a6a80')
    # Ceibah, far ahead, sick from the top down
    trunk(-17,-70,3.4,24,'#6b6f92','#7d80a3',0,3,0,None,7); [circ(-17+a,-69.5+.1*i,24+b,r_,cc,1.25) for i,(a,b,r_,cc) in enumerate(((-6.5,-1,4.6,'#74789c'),(6.5,-1,4.6,'#74789c'),(0,3,6.0,'#8084a8'),(-3.5,.5,3.6,'#8c90b2'),(4.2,1.5,3.6,'#8c90b2')))]
    halo(-17,-68.6,26,6,(1,.25,.22),.12,6); circ(-17,-68,26,1.0,'#ff5a4a')
    for y,c,s,h in((-40,'#50546f',6.5,15),(-24,'#454961',5.2,11)):
        x=-40
        while x<46:
            ww=R.uniform(.6,1.2)*(-y/26)
            if not(-18<x<-2 if y<-30 else -13<x<0): quad([(x-ww,y,-1),(x+ww,y,-1),(x+ww*.6,y,h),(x-ww*.6,y,h)],c); [tube([(x,y+.1,h*t),(x+sg*2.2,y+.1,h*t+1.6),(x+sg*3.0,y+.1,h*t+3.0)],[ww*.35,ww*.2,.03],c,Matrix(),0,6) for t,sg in((.55,1),(.72,-1))]
            x+=s*R.uniform(.7,1.4)
    G1,G2=('#a5a6b4','#6b6c80'),('#8b8c9e','#62637a')
    for x,y,r,H_,l,s in((6.2,-3.0,1.1,9,.4,1),(2.6,-6.5,.8,9,-.3,2),(-8.6,-3.4,1.1,9,-.6,3)):
        e=trunk(x,y,r,H_,*(G1 if s%2 else G2),l,s); tube([(x-.3,y+r*.95,1.0),(x+.1,y+r*.98,1.9),(x-.15,y+r*.96,2.6),(x+.15,y+r*.9,3.6)],[.02,.08,.06,.01],'#ff3d3a',Matrix(),0,5)
        for sg,z in((1,4.6),(-1,5.6)): tube(spl([(x,y,z),(x+sg*1.4,y+.4,z+.9),(x+sg*2.4,y+.5,z+.8),(x+sg*3.0,y+.5,z+1.7)],6),[r*.34,r*.22,r*.12,.02],G1[0],Matrix(),.024,9)
    for x,y,a_,l,h in((3.7,.3,10,1.2,.9),(-5.2,.1,-12,1.3,1.1)): root(x,y,a_,l,h)
    one_=None
    for k in range(9): z=1.0+k*.78; x=-7.5+R.uniform(0,3); wind([(x,1.5,z),(x+3,1.6,z+R.uniform(-.3,.3)),(x+6,1.5,z+R.uniform(-.2,.4)),(x+8.5,1.4,z+R.uniform(.1,.7))],.045)
    leaves(46,z=(.6,7.5)); blob(.5,1.6,1.0,.3,'#4b4c62',.02); char('Flex_HD','Run',5,T((.5,1.6,0))@RZ(-98)@RX(0)@K(1.35),.014)
    char('Nyx_HD','Fly',4,T((3.4,.2,4.4))@RZ(-168)@RY(6)@K(1.0),.013)
    for x,y,z,k in((-7.0,-2.0,6.2,.8),): owlet(T((-5.15,.25,1.12))@RZ(-14),1.0)
    shoot((0,15.5,3.3),(0,0,3.55),46,'#39405f',SM)
if w=='p2':    # up Ceibah on Nyx
    sky(NB,(13,22,16),60)
    owl('Glide',8,T((9.6,-60,11.6))@RZ(180)@RX(-20)@RY(12)@K(.92),line=0,tint=((.10,.12,.27),True))
    BK,BK2='#8d8497','#665f77'
    M_=T((-6.4,-3.5,-9))@RY(5); trunk(0,0,5.0,34,BK,BK2,0,8,.05,M_,0)
    for k in range(11): a=math.radians(20+k*14); tube(spl([(math.cos(a)*4.7,math.sin(a)*4.6,2),(math.cos(a+.05)*4.75,math.sin(a+.05)*4.6,11),(math.cos(a-.04)*4.6,math.sin(a-.04)*4.5,20),(math.cos(a)*4.5,math.sin(a)*4.4,30)],6),[.16,.30,.24,.12],('#a39aac','#7b738a')[k%2],M_,.03,9)
    for k in range(3): x0=-2.5-2.6*k; tube(spl([(x0,1.30+.25*k,-6),(x0-.4,1.45+.25*k,0),(x0+.35,1.5+.25*k,4),(x0-.1,1.45+.2*k,7.5),(x0+.3,1.4,12)],7),[.03,.13,.10,.14,.03],'#ff3d3a',Matrix(),0,6)
    for z,l,x in((.4,3.0,-2.0),(5.2,3.6,-2.2)):
        P=spl([(x-2,.2,z-.9),(x+.6,.9,z-.15),(x+l*.7,1.1,z+.05),(x+l+.9,1.0,z+.5)],8); tube(P,[.75,.55,.42,.08],BK,Matrix(),.034,14); [ball((p.x,p.y+.05,p.z+.35),(.42,.34,.12),'#7f86a0',Matrix(),.014) for p in P[7:18:4]]
    owlet(T((.5,1.15,5.62))@RZ(-20),1.05); M2=T((-.5,1.2,.66)); 
    rider(T((2.7,2.6,1.2))@RY(36)@RZ(-150)@RX(14)@K(1.6),'Glide',8)
    [wind([(4.6+.5*k,2.0,-1.2+.4*k),(4.2+.4*k,2.0,-.1+.4*k),(3.9+.35*k,2.0,.9+.35*k),(3.6+.3*k,2.0,1.5+.3*k)],.035) for k in range(4)]; leaves(34,x=(-2,8),z=(-2,8.5))
    shoot((.6,15.5,1.2),(.6,0,3.4),46,NB,SM)
if w=='p3':    # the scene: the moon goes out
    sky('#141a3c',(0,17,15.5),70,cover=(7.2,2.2)); nest(); owl('Cloak',10,T((0,-7,.1))@RZ(180)@K(.80)); halo(2.3,-4.6,1.3,2.6,(.45,1,.62),.05); heart(T((2.3,-3.2,1.0))@RZ(20)@K(1.25)); flex('Idle',8,-.9,4.6,18,1.30); char('Nyx_HD','Hover',5,T((-4.4,3.4,3.3))@RZ(-20)@K(1.25),.014)
    shoot((0,17.5,4.2),(0,0,3.75),47,'#141a3c',SM)
MO=lambda: sky('#22305f',(0,19,15),60)
if w=='a1':    # feather storm, throw one back
    MO(); nest(); owl('Shoot',19,T((.6,-7.5,.1))@RZ(180)@K(.80)); heart(T((3.1,-3.6,1.0))@RZ(20)@K(1.25))
    for x,y,z,a_ in((4.6,1.5,4.6,200),(2.2,3.6,5.6,188),(-1.1,1.6,6.3,176),(6.6,1.8,4.9,212)): quill(T((x,y,z))@RY(a_)@RX(-8),.95); q=V((math.sin(math.radians(a_)),0,math.cos(math.radians(a_)))); [tube([V((x,y-.1,z))-q*(.3+.1*abs(k))+V((.16*k,0,0)),V((x,y-.1,z))-q*(1.5-.2*abs(k))+V((.16*k,0,0))],[.03,.004],'#ffb3a0',Matrix(),0,5) for k in(-1,0,1)]
    for x,y,a_ in((5.6,2.6,14),(1.9,1.6,-10)): quill(T((x,y,1.45))@RY(180+a_)@T((0,0,0)),.95); blob(x-.1,y,.45,.18,'#33243f',.16)
    flex('Fire',3,-3.3,5.6,42,1.30); beam((-2.55,5.2,1.95),(-.35,2.6,2.75),.10,.85); quill(T((-.9,2.9,2.1))@RY(38),.95,red=False)
    shoot((0,17.5,4.2),(0,0,3.75),47,'#22305f',SM)
if w=='a2':    # gust: hide behind the root
    MO(); nest(); owl('Screech',19,T((.8,-8.5,.1))@RZ(180)@K(.76)); heart(T((3.3,-4.2,1.0))@RZ(20)@K(1.2))
    tube(spl([(-7.8,2.6,-.6),(-6.6,2.9,1.6),(-4.4,3.0,2.9),(-2.5,3.0,1.9),(-1.5,2.8,-.6)],9),[.9,.85,.75,.70,.62],'#8d8497',Matrix(),.032,16); [tube(spl([(-7.2+.2*k,3.4,1.0+.1*k),(-5.9+.2*k,3.72,2.35-.05*k),(-4.3,3.72,2.95-.25*k),(-2.9-.1*k,3.6,2.0-.1*k)],7),[.01,.05,.05,.01],'#665f77',Matrix(),0,6) for k in range(3)]
    flex('Idle',20,-4.2,4.3,-30,1.25)
    for k in range(15):
        a=math.radians(-8+k*15.5); r0,r1=2.7+.5*(k%2),6.6+1.3*((k*7)%3)/2; cz=5.2
        if math.sin(a)*r1+cz<.6: r1=max(r0+1,(cz-.6)/-math.sin(a))
        if -1.0<math.cos(a)<-.72 and math.sin(a)<.1: continue
        P=[(.8+math.cos(a+b)*q,2.2,cz+math.sin(a+b)*q*.85) for q,b in((r0,0),(r0+(r1-r0)*.35,.05),(r0+(r1-r0)*.7,.02),(r1,.10))]; wind(P,.10)
    leaves(30,x=(-3,8),z=(1,8),c=('#c9b7a6','#8a5a40','#e9cfa2'),s=(.25,.5))
    shoot((0,17.5,4.2),(0,0,3.75),47,'#22305f',SM)
if w=='a3':    # stomp: watch the shadow
    MO(); nest(); owl('Stomp',20,T((.9,-4.4,.7))@RZ(180)@K(.62)); heart(T((6.6,-5.5,1.0))@RZ(20)@K(1.15))
    blob(.9,-.6,4.3,3.2,'#ff3d3a',.20); blob(.9,-.6,4.05,2.98,'#241a33',.24); blob(.9,-.6,2.8,2.0,'#170f22',.27)
    flex('Run',7,-4.5,3.4,-96,1.35); [wind([(-3.6+.2*k,4.9,.5+.42*k),(-3.0+.2*k,4.9,.5+.42*k),(-2.4+.2*k,4.9,.5+.42*k),(-1.7+.2*k,4.9,.52+.42*k)],.04) for k in range(5)]
    shoot((0,17.5,4.2),(0,0,3.75),47,'#22305f',SM)
if w=='b1':    # round 2: fake eyes
    DK='#0c1024'; quad([(-40,16,0),(40,16,0),(40,-40,0),(-40,-40,0)],'#141530'); nest(1,True,['#1e1c3c','#191834','#232147'],'#141530'); 
    def pair(x,y,z,k,real=False):
        for s in(1,-1):
            M_=T((x+s*.78*k,y,z))@RY(s*0)@K(k); halo(x+s*.78*k,y-.3,z,1.05*k,(1,.15,.12),.07,5); ball((0,0,0),(.56,.18,.56),'#ff4a30',M_,0); ball((0,.15,0),(.24,.08,.27),'#14060c',M_,0); ball((-.13,.24,.17),(.09,.03,.10),'#ffe9df',M_,0)
            L0,L1=(((.06,-.10) if s<0 else (-.10,.06)) if real else ((.62,.26) if s<0 else (.26,.62))); cut=lambda a:L0+(L1-L0)*(a+.6)/1.2
            quad([(x+s*.78*k+a*k,y+.40*k,z+max(b,cut(a))*k) for a,b in[(math.cos(t)*.60,math.sin(t)*.60) for t in[j/60*math.tau for j in range(60)]]],DK)
            if real: pass; tube([(x+s*.78*k-.60*k,y+.42*k,z+L0*k),(x+s*.78*k+.60*k,y+.42*k,z+L1*k)],[.03,.03],'#6b3a30',Matrix(),0,5)
            else: quad([(x+s*.78*k+a*k,y+.40*k,z+b*k) for a,b in((0,0),(.001,0),(0,.001))],DK)
    for x,y,z,k in((5.9,-5,3.4,.95),(-6.3,-6,5.9,.9),(3.1,-7,7.3,.8),(-6.3,-2,2.3,.85)): pair(x,y,z,k)
    pair(-.5,-4,4.7,1.35,True)
    halo(.2,3.4,1.5,2.3,(.55,.55,1),.022); flex('Idle',8,.2,4.6,6,1.30,'#0c0d20'); shoot((0,17.5,4.2),(0,0,3.75),47,DK,SM)
if w=='b2':    # a clamp breaks: shoot the machine
    sky('#1f5a58',(0,19,15),50,mc='#f4ffe4',mg='#3f8f78'); nest(1,True,['#7c8068','#6a7361','#93917a','#56635a'],'#3c5550'); owl('Idle',30,T((-.4,-8.2,.1))@RZ(180)@RY(-5)@RX(6)@K(.80)); halo(2.9,-13,2.6,8.5,(.55,1,.65),.05); heart(T((3.0,-1.6,2.1))@RZ(95)@RY(8)@K(1.75),('clamp1',))
    for k in range(16): a=k/16*math.tau+.1; r0=1.85; tube([(3.0+math.cos(a)*r0,-1.2,2.3+math.sin(a)*r0*.9),(3.0+math.cos(a)*(r0+R.uniform(.7,1.5)),-1.2,2.3+math.sin(a)*(r0+1)*.95)],[.07,.008],'#e8ffd8',Matrix(),0,5)
    M_=T((5.2,1.2,5.9))@RY(-130)@K(1.35); tube(spl([(.55,0,-.75),(.05,0,-.45),(-.10,0,0),(.05,0,.45),(.55,0,.75)],6),[.10,.17,.20,.17,.10],'#8a90a8',M_,.02,10); ball((-.28,.06,0),(.16,.14,.16),'#ff3d3a',M_,.014); [spark((5.2+R.uniform(-1,1),1.6,5.8+R.uniform(-1,1)),R.uniform(.08,.22),'#ffe07a') for _ in range(14)]
    flex('Fire',3,-4.6,4.6,58,1.30); [shotblue((-2.5+1.5*k,4.6-1.2*k,1.95+.05*k),1.25) for k in range(3)]
    shoot((0,17.5,4.2),(0,0,3.75),47,'#1f5a58',SM)
if w=='b3':    # the sky
    sky(NB,(-8,17,13),70); 
    for i in range(26): x=-34+i*2.7; circ(x,-60,-9+R.uniform(-1.5,1.5),4.2,('#3d3f86','#34377a','#2f3270')[i%3],1.3)
    owl('Fly',8,T((-1.2,-8,1.9))@RZ(160)@RX(-16)@RY(-10)@K(.74)); heart(T((-1.6,-3.6,.55))@RZ(20)@K(1.2))
    rider(T((4.0,3.4,1.5))@RY(12)@RZ(-146)@RX(12)@K(1.5),'Fly',4)
    for x,y,z,a_ in((-3.6,1.5,2.9,150),(2.9,2,6.6,200),(6.4,1,6.4,212)): quill(T((x,y,z))@RY(a_),.9); q=V((math.sin(math.radians(a_)),0,math.cos(math.radians(a_)))); [tube([V((x+.16*k,y-.1,z))-q*.4,V((x+.16*k,y-.1,z))-q*(1.5-.2*abs(k))],[.03,.004],'#ffb3a0',Matrix(),0,5) for k in(-1,0,1)]
    [shotblue((2.6-1.0*k,2.6-1.5*k,3.1+.1*k),1.0) for k in range(2)]
    owlet(T((-6.0,1,4.9))@RZ(-30),1.1,True); owlet(T((-4.6,.5,1.0))@RZ(10),.95,True); leaves(50,z=(-.5,9)); shoot((0,17.5,4.2),(0,0,3.75),47,NB,SM)
if w=='c1':    # the dive through the middle of the tree
    BG='#2a1a33'; quad([(-60,-30,-40),(60,-30,-40),(60,-30,60),(-60,-30,60)],BG)
    for i,(hw,c) in enumerate(((9.5,'#3a2440'),(7.6,'#4b2e49'),(5.9,'#623b4f'),(4.3,'#7f4c52'),(2.9,'#a3634f'))): quad([(-hw,-29+i*.2,-30),(hw,-29+i*.2,-30),(hw*1.0,-29+i*.2,40),(-hw,-29+i*.2,40)],c)
    for s in(1,-1):
        tube(spl([(s*9.4,-3,-10),(s*8.3,-2.6,-4),(s*9.0,-2.4,2),(s*8.2,-2.6,8),(s*9.2,-3,16)],8),[2.0,1.8,2.1,1.9,2.0],'#8d5a4a',Matrix(),.04,18); tube(spl([(s*7.0,.6,-10),(s*7.3,.4,-3),(s*6.6,.3,3),(s*7.3,.4,9),(s*6.8,.5,16)],8),[.5,.65,.5,.7,.5],'#6f4340',Matrix(),.034,14); tube(spl([(s*7.3,-.2,-9),(s*6.35,-.5,-2),(s*6.9,-.4,4),(s*6.2,-.5,12)],8),[.02,.12,.10,.02],'#ff3d3a',Matrix(),0,6)
    for x,z,a_,L_ in((5.3,4.3,-64,3.2),(-5.2,-1.6,100,2.8)): M_=T((x,-.5,z))@RY(a_); tube([(0,0,-2.4),(.1,0,0),(0,0,L_*.45)],[.55,.48,.34],'#8d5a4a',M_,.03,12); [tube([(a*.18,b*.18,L_*.45-.1),(a*.3,b*.3,L_*.45+.5)],[.14,.01],'#e6b98a',M_,.014,6) for a,b in((1,0),(-1,0),(0,1),(.5,-.8))]
    V_=os.environ.get('V','1'); owl('Dive',8,T((.2,-2.5,3.9))@(RY(float(os.environ.get('Q','66')))@RZ(float(os.environ.get('Z','125'))))@K(.52)); halo(2.9,-4.5,.2,2.8,(.45,1,.6),.07); heart(T((2.8,-.6,.2))@K(1.15))
    rider(T((-3.5,2.4,5.5))@RY(40)@RZ(-16)@RX(-14)@K(1.05),'Glide',8)
    for k in range(16): x=R.uniform(-6,6.2); z=R.uniform(0,9); tube([(x,2.2,z),(x,2.2,z+R.uniform(1.2,2.6))],[.03,.004],'#f6e6d8',Matrix(),0,5)
    for i in range(12): a=R.uniform(0,6.28); feather((R.uniform(-5.5,5.5),1.5,R.uniform(-2,9)),(math.cos(a),0,math.sin(a)),R.uniform(.3,.6),.09,'#c08a5a',Matrix(),(0,1,0),.014,.04)
    shoot((0,17.5,3.2),(0,0,3.4),42,BG,SM)
if w=='c2':    # don't shoot, catch her
    sky('#2b3568',(7,22,11),70); [circ(-34+i*2.7,-60,-9+R.uniform(-1.5,1.5),4.2,('#3d3f86','#34377a','#2f3270')[i%3],1.3) for i in range(26)]
    beam((5.05,-8,7.25),(-1.5,-9.5,2.0),.16,4.9); owl('Fall',10,T((-1.6,-5.0,.6))@RY(float(os.environ.get('Q','0')))@RX(-35)@RZ(262)@K(.56))
    rider(T((4.3,2.4,6.1))@RY(-22)@RZ(-150)@RX(14)@K(1.25),'Glide',8)
    for i in range(16): x=R.uniform(-7,5); z=R.uniform(4,9.5); M_=T((x,R.uniform(-2,2),z))@RY(R.uniform(0,360)); feather((0,0,0),(0,0,1),R.uniform(.5,.95),.13,R.choice(['#8a5a40','#e9cfa2','#b98a5c']),M_,(0,1,0),.014,.02)
    [tube([(x,0,z),(x,0,z+1.8)],[.03,.004],'#dfe9ff',Matrix(),0,5) for x,z in((-6.6,2),(-5.6,5),(2.6,-.6),(3.4,1.4),(-7.2,-.4),(1.6,7.6))]; shoot((0,17.5,4.2),(0,0,3.75),47,'#2b3568',SM)
if w=='c3':    # she is free, Ceibah blooms
    globals().update(SHADE=(.66,.52,.60,1),LIT=(1.10,1.0,.84,1))
    BG='#f2a860'; circ(0,-90,13,26,'#ffc97a'); circ(0,-89,13,18,'#ffe7a8'); [circ(-36+i*3.0,-60,-5+R.uniform(-1.5,1.5),4.6,('#5fa06a','#4c8f63','#79b56a')[i%3],1.3) for i in range(26)]
    nest(1,True,['#a97a4e','#8f6441','#c0925c','#7c5538'],'#7d5a3c',170); 
    LV=['#5fb35a','#7fca62','#4a9a52','#f6a0b8']; 
    for s in(1,-1): tube(spl([(s*10.5,-4,-1),(s*8.6,-4,4),(s*7.6,-4,8),(s*4.5,-4.2,10.8)],8),[1.1,.9,.7,.4],'#9a6a44',Matrix(),.04,14); [leafcloud(s*x,-3.6,z,k,LV,i+4,.03,12) for i,(x,z,k) in enumerate(((8.6,8.2,1.25),(5.6,10.2,1.2),(9.5,5.2,1.0),(2.4,11.0,1.0)))]
    owl('Calm',20,T((1.1,-5.5,.1))@RZ(186)@K(.74),mood='free'); [owlet(T((x,y,.1))@RZ(a_),k,False) if 0 else None for x,y,a_,k in()]
    def good(M_): owlet(M_,1.0,False); 
    pass
    for x,y,a_,k in((4.6,-2.2,24,1.15),(5.9,-1.2,30,.95),(-2.2,-3.2,-24,1.05)): owlet(T((x,y,.12))@RZ(a_),k,True)
    flex('Idle',8,-3.6,4.6,150,1.35,'#5d4030'); char('Nyx_HD','Hover',5,T((-5.9,1.4,5.2))@RZ(14)@K(1.15),.014); halo(-3.6,3.0,1.9,2.2,(.7,1,.6),.09,5); ball((-3.55,5.35,2.0),(.16,.12,.19),'#7dffa0',Matrix(),.012)
    P=[(-1.0,3.6,4.4),(-1.9,4.6,4.0),(-3.2,5.2,3.8),(-4.9,5.0,3.1),(-4.4,5.4,2.4),(-3.6,5.5,2.05)]; tube(spl(P,8),[.01,.05,.06,.03],'#c6ffcf',Matrix(),0,6); [spark((p.x+R.uniform(-.2,.2),5.7,p.z+R.uniform(-.2,.2)),R.uniform(.06,.15),'#eaffd8') for p in spl(P,4)]
    for i in range(46): a=R.uniform(0,6.28); feather((R.uniform(-8,8),R.uniform(-3,5),R.uniform(.6,9)),(math.cos(a),.2,math.sin(a)),R.uniform(.14,.26),.08,R.choice(['#ffb6cc','#ffd3de','#9be07a']),Matrix(),(0,1,0),.010,.01)
    shoot((0,17.5,4.2),(0,0,3.75),47,BG,SM)

def W_(n,M_,l=.02): add(n,'Wood',M_@RZ(180),l)
BK,BK2='#8d8497','#665f77'
if w=='m1':    # he puts his hand on the bark
    sky(NB,(13,19,13),60); quad([(-60,20,0),(60,20,0),(60,-60,0),(-60,-60,0)],'#4c4a68')
    for x,y,h in((9,-22,12),(4.5,-26,13),(13,-18,12)): trunk(x,y,.9,h,'#3a4370','#323b66',.2,int(x),0)
    M_=T((-7.0,-1.2,-1)); trunk(0,0,5.0,20,BK,BK2,0,8,.05,M_,0)
    for k in range(9): a=math.radians(8+k*15); tube(spl([(math.cos(a)*4.75,math.sin(a)*4.6,0),(math.cos(a+.05)*4.8,math.sin(a+.05)*4.6,4),(math.cos(a-.04)*4.6,math.sin(a-.04)*4.5,8),(math.cos(a)*4.5,math.sin(a)*4.4,16)],6),[.30,.30,.24,.2],('#a39aac','#7b738a')[k%2],M_,.03,9)
    for P,rr in(([(-4.5,2.6,2.4),(-2.6,3.6,1.2),(.2,3.9,.45),(2.6,4.2,.1),(4.0,4.5,-.3)],(1.0,.8,.5,.28,.05)),([(-3.5,-.5,2.2),(-1.0,-1.6,.9),(2.5,-2.2,.3),(5.5,-2.6,-.2)],(1.0,.7,.45,.1))): tube(spl(P,8),rr,BK,Matrix(),.034,14)
    hx0,hz0=float(os.environ.get('HXX','-1.32')),2.60
    for k in range(6): m=toon('hg%d'%k,(1,.80,.36),sh=(1,1,1),hi=(1,1,1),alpha=.13); o=circ(hx0-.1,3.95,hz0,.4+.42*k,'#ffffff'); o.data.materials.clear(); o.data.materials.append(m)
    for k in range(13): a=math.radians(70+k*26); 
    for k,(a,L_) in enumerate(((100,3.6),(128,2.6),(74,2.5),(160,2.2),(200,2.4),(235,2.4),(265,2.2))): a=math.radians(a); d=V((math.cos(a),0,math.sin(a))); n=V((-d.z,0,d.x)); b0=V((hx0-.15,4.0,hz0)); tube(spl([b0+d*.25,b0+d*L_*.4+n*.16,b0+d*L_*.7-n*.14,b0+d*L_],6),[.09,.065,.045,.005],'#ffd873',Matrix(),0,6)
    char('Flex_HD','Fire',3,T((-.25,5.0,.02))@RZ(-90)@K(1.7),.014); blob(-.25,5.0,1.2,.4,'#37354f',.02); char('Nyx_HD','Hover',5,T((5.0,1.6,3.5))@RZ(-164)@K(1.1),.014)
    [spark((hx0+R.uniform(-1.2,1.8),4.6,hz0+R.uniform(-1.2,1.8)),R.uniform(.05,.13)) for _ in range(20)]
    shoot((.9,16.5,2.9),(.7,0,2.55),41,NB,SM)
if w=='m2':    # the branch that moves
    sky(NB,(8,17,15),70); [circ(-34+i*2.7,-60,-10+R.uniform(-1.5,1.5),4.2,('#3d3f86','#34377a','#2f3270')[i%3],1.3) for i in range(26)]
    M_=T((-9.6,-3.0,-9)); trunk(0,0,5.0,34,BK,BK2,0,8,.05,M_,0)
    for k in range(9): a=math.radians(10+k*15); tube(spl([(math.cos(a)*4.7,math.sin(a)*4.6,2),(math.cos(a+.05)*4.75,math.sin(a+.05)*4.6,11),(math.cos(a-.04)*4.6,math.sin(a-.04)*4.5,20),(math.cos(a)*4.5,math.sin(a)*4.4,30)],6),[.16,.30,.24,.12],('#a39aac','#7b738a')[k%2],M_,.03,9)
    tube(spl([(-6.2,1.0,.4),(-4.0,1.4,.6),(-1.8,1.5,.55),(.2,1.5,.75),(1.9,1.4,1.6),(2.5,1.3,3.0),(1.9,1.2,3.9)],9),[1.05,.85,.70,.60,.46,.30,.10],BK,Matrix(),.036,16)
    for P in([(-.6,1.9,.9),(-.9,2.9,.7),(-.5,3.5,1.3),(-.2,3.5,1.9)],[(.9,1.8,1.1),(1.1,2.9,1.1),(1.2,3.4,1.8),(.9,3.3,2.4)],[(2.3,1.5,2.4),(3.3,1.7,2.9),(3.5,1.6,3.7)]): tube(spl(P,7),[.34,.26,.17,.04],BK,Matrix(),.03,10)
    G=['#7fca62','#5fb35a']; [blade(spl([(x,y,z),(x+dx*.5,y+.05,z+dz*.6),(x+dx,y+.05,z+dz)],6),lambda t:.20*math.sin(min(1,t+.05)*math.pi)+.01,G[i%2],Matrix(),.016,(0,1,.2)) for i,(x,y,z,dx,dz) in enumerate(((1.9,1.3,3.9,-.5,.7),(1.9,1.3,3.9,.1,.9),(3.5,1.7,3.7,.5,.6),(3.5,1.7,3.7,-.2,.8),(-.2,3.5,1.9,-.3,.6),(.9,3.35,2.4,.35,.6)))]
    gl([(-5.2,.9),(-3.4,1.05),(-1.6,.95),(.1,1.15),(1.6,1.85),(2.25,3.0)],.07,T((0,2.28,-.1)),'#ffd873'); 
    char('Flex_HD','Fall',5,T((.1,1.9,1.35))@RZ(-60)@RX(-34)@K(1.5),.014); [tube([(x,2.5,z),(x,2.5,z+h)],[.035,.005],'#dfe9ff',Matrix(),0,5) for x,z,h in((-.5,5.4,2.0),(.2,5.8,2.4),(.9,5.5,1.9))]
    char('Nyx_HD','Hover',5,T((5.6,.6,5.4))@RY(-14)@RZ(-160)@K(1.15),.014); leaves(26,x=(-3,8),z=(-2,8.5),c=('#9a9bb0','#b9bacb','#7fca62')); shoot((0,17.5,3.6),(0,0,3.5),43,NB,SM)
if w=='m3':    # the room in the middle of her: an empty little bed
    warm(); W_('HeartRoom',Matrix(),0); W_('HeartRoots',Matrix(),.03)
    LF,LF2='#7f9a4a','#5f7a3c'; B_=T((.55,.7,.0)); ball((0,0,.16),(1.02,.62,.20),'#94a548',B_,.018)
    for k in range(9): a=k/9*math.tau; d=V((math.cos(a),math.sin(a)*.62,0)); blade([d*.35+V((0,0,.28)),d*.85+V((0,0,.34)),d*1.12+V((0,0,.62)),d*1.16+V((0,0,.86))],lambda t:.30*math.sin(min(1,t*.85+.14)*math.pi)+.01,(LF,LF2)[k%2],B_,.016,(0,.3,1),.012)
    ball((-.02,.05,.36),(.46,.26,.07),'#6f5a34',B_,0)
    quill(T((1.75,.25,1.85))@RY(24)@RY(180),1.0,red=False,L=.014)
    halo(.55,-.3,.9,1.7,(1,.90,.5),.07); char('Flex_HD','Idle',14,T((-1.5,.9,0))@RZ(64)@K(1.12),.011); blob(-1.5,.9,.7,.28,'#56612d',.02); 
    gl([(-.55,0),(-.25,.06),(0,.02)],.0001); dust(46); shoot((.05,10.0,2.7),(.05,0,1.60),36,'#3a2018',SM)
if w=='m4':    # she closes her wing round him
    globals().update(SHADE=(.66,.52,.60,1),LIT=(1.10,1.0,.84,1)); BG='#f2a860'; circ(0,-90,15,30,'#ffc97a'); circ(0,-89,15,21,'#ffe7a8'); [circ(-36+i*3.0,-60,-6+R.uniform(-1.5,1.5),4.6,('#5fa06a','#4c8f63','#79b56a')[i%3],1.3) for i in range(26)]
    nest(1,True,['#a97a4e','#8f6441','#c0925c','#7c5538'],'#7d5a3c',150); owl('Cloak',10,T((0,-2.5,.1))@RZ(180)@K(.74),mood='free',soft=True)
    char('Flex_HD','Idle',8,T((.1,1.9,.12))@RZ(180)@K(1.15),.013); blob(.1,1.9,.9,.34,'#5d4030',.15); owlet(T((2.9,1.6,.12))@RZ(-20),1.1,True); owlet(T((-3.0,1.4,.12))@RZ(20),1.0,True); owlet(T((4.2,.6,.12))@RZ(-20),.9,True)
    for i in range(44): a=R.uniform(0,6.28); feather((R.uniform(-8,8),R.uniform(-3,5),R.uniform(.6,9)),(math.cos(a),.2,math.sin(a)),R.uniform(.14,.26),.08,R.choice(['#ffb6cc','#ffd3de','#9be07a']),Matrix(),(0,1,0),.010,.01)
    shoot((0,17.5,3.8),(0,0,3.9),42,BG,SM)

if w=='m5':    # old numbers in the bark
    quad([(-40,-1,-20),(40,-1,-20),(40,-1,30),(-40,-1,30)],'#8d8497')
    for k in range(13): x=-9+k*1.5+R.uniform(-.3,.3); tube(spl([(x,-.9,-2),(x+R.uniform(-.3,.3),-.75,1),(x+R.uniform(-.3,.3),-.8,4),(x+R.uniform(-.3,.3),-.9,9)],7),[R.uniform(.45,.8),R.uniform(.5,.8),R.uniform(.45,.8),R.uniform(.5,.8)],('#8d8497','#978e9f','#857c90')[k%3],Matrix(),.03,10)
    DG={'2':[(-.3,.55),(-.1,.85),(.25,.72),(.2,.35),(-.3,-.1),(-.28,-.12),(.35,-.1)],'3':[(-.3,.75),(.1,.85),(.28,.6),(.0,.4),(.3,.2),(.15,-.12),(-.3,-.02)],'5':[(.3,.85),(-.25,.82),(-.28,.45),(.1,.5),(.32,.2),(.1,-.12),(-.3,-.02)],'8':[(0,.40),(-.24,.62),(0,.86),(.24,.62),(0,.40),(-.28,.12),(0,-.12),(.28,.12),(0,.40)]}
    def carve(P,w_=.075): gl(P,w_,T((.03,.02,-.03)),'#c9b7c0',6); gl(P,w_*.86,T((0,.08,0)),'#3a2d42',6)
    for d,x,z,k in(('2',3.6,.9,1.0),('3',2.1,2.5,1.05),('5',.5,3.75,1.15),('8',-1.2,4.95,1.2)):
        carve([(x-a*k,z+b*k) for a,b in DG[d]]); [carve([(x-.7*k-.04+.0*q,z+.2*k+q*.32),(x-.9*k,z+.28*k+q*.32)],.03) for q in(0,)] if 0 else None
    # a child's drawing: a big owl, a small boy on her wing
    X,Z=4.6,4.4; g=lambda P,w_=.05: carve([(X-a,Z+b) for a,b in P],w_); cir=lambda cx,cz,r_: [(cx+math.cos(t)*r_,cz+math.sin(t)*r_) for t in[j/10*math.tau for j in range(11)]]
    g([(-.75,-.7),(-.85,.2),(-.6,.9),(-.72,1.35),(-.3,1.08),(.3,1.08),(.72,1.35),(.6,.9),(.85,.2),(.75,-.7),(0,-.95),(-.75,-.7)]); g(cir(-.28,.62,.2)); g(cir(.28,.62,.2)); g([(-.08,.45),(0,.25),(.08,.45)],.04); [g([(-.3+.3*k,-.1),(-.15+.3*k,-.3),(0+.3*k,-.1)],.035) for k in(0,1)]; g(cir(1.35,.05,.16),.04); g([(1.35,-.1),(1.35,-.5)],.04); g([(1.1,-.2),(1.35,-.28),(1.62,-.05)],.04); g([(1.2,-.85),(1.35,-.5),(1.52,-.85)],.04)
    [spark((R.uniform(-3,5),.9,R.uniform(.5,7)),R.uniform(.04,.10)) for _ in range(18)]
    tube(spl([(-9,.3,-.9),(-4,.9,-.45),(1,1.0,-.35),(5,.9,-.55),(9,.4,-1.1)],8),[.8,.75,.7,.7,.8],'#7f768b',Matrix(),.034,16)
    flex('Idle',8,-3.4,1.5,28,1.5,'#5f586c'); [blade(spl([(x,1.2,z),(x+.15,1.3,z+.25),(x+.1,1.3,z+.6)],6),lambda t:.14*math.sin(min(1,t+.05)*math.pi)+.01,'#7fca62',Matrix(),.014,(0,1,.2)) for x,z in((-5.6,.1),(-5.9,.1),(5.6,.05))]
    shoot((0,15,3.2),(0,0,3.05),43,'#8d8497',SM)
