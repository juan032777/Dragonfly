import os,json
os.system('cp /tmp/l4/w/*.fbx /tmp/bl/a2/; cp /tmp/l4/r/* /tmp/bl/r2/')
exec(open('/tmp/l4/crit.py').read()); R=random.Random(9)
def stone(light=1,hole=False):
    [quad([(a,-1.6,c_),(b_,-1.6,c_),(b_,-1.6,d_),(a,-1.6,d_)],'#3c3b5e') for a,b_,c_,d_ in(((-30,30,-3,20),) if not hole else ((-30,-4.9,-3,20),(4.6,30,-3,20),(-5,5,-3,3.1)))]; quad([(-30,30,0),(30,30,0),(30,-1.6,0),(-30,-1.6,0)],'#37365a')
    for row in range(9):
        x=-11+R.uniform(0,1.2)
        while x<11:
            w=R.uniform(1.3,2.4); z=row*1.05
            if not(hole and abs(x+w/2+.3)<4.6+R.uniform(-.6,.6) and z>3.4+R.uniform(-.5,.9)): quad([(x+.05,-1.58,z+.04),(x+w-.05,-1.58,z+.04),(x+w-.05,-1.58,z+1.0),(x+.05,-1.58,z+1.0)],R.choice(['#48476c','#434266','#4c4b72','#424064']))
            x+=w
def painting(M_): add('OldPainting','Woods',M_@RZ(180),0)
def glow(x,y,z,r,c=(1,.86,.5),a=.05,n=7):
    for k in range(n): m=toon('g%f%f%f'%(x,r,k),c,alpha=a); o=circ(x,y+.001*k,z,r*(1-k/n*.85),'#ffffff'); o.data.materials.clear(); o.data.materials.append(m)
def gl(P,w=.035,M_=Matrix(),c='#ffe48a',n=5): tube(spl([(p[0],0,p[1]) for p in P],n),[w*.5,w,w,w*.5],c,M_,0,6)
def dot(x,z,r,c,M_=Matrix()): ball((x,0,z),(r,r*.4,r),c,M_,0)
def lit(M_,kind,c='#ffe48a',holes=0):
    g=lambda P,w=.032: gl(P,w,M_,c)
    spikes=lambda x,z,s: g([(x-.24*s,z+.05*s),(x-.30*s,z+.24*s),(x-.14*s,z+.20*s),(x-.12*s,z+.38*s),(x+.02*s,z+.24*s),(x+.10*s,z+.40*s),(x+.15*s,z+.20*s),(x+.30*s,z+.25*s),(x+.24*s,z+.03*s)])
    face=lambda x,z,s: (g([(x-.24*s,z+.05*s),(x-.20*s,z-.18*s),(x,z-.27*s),(x+.20*s,z-.18*s),(x+.24*s,z+.03*s)]),spikes(x,z,s))
    if kind=='baby': face(0,.75,1.15); g([(-.20,.42),(-.34,.10),(-.20,-.28),(0,-.42),(.20,-.28),(.34,.10),(.20,.42)]); g([(-.28,.05),(0,-.12),(.28,.10)]); g([(-.12,.72),(-.06,.69),(0,.72)],.018); g([(.06,.72),(.12,.69),(.18,.72)],.018)
    if kind=='boy': face(0,1.05,1.0); g([(0,.78),(.02,.40),(0,.10)]); g([(0,.62),(-.30,.86),(-.52,1.02)]); g([(0,.62),(.30,.78),(.55,.70)]); g([(0,.10),(-.28,-.10),(-.20,-.42)]); g([(0,.10),(.30,-.02),(.52,-.25)])
    if kind=='hero':
        face(0,1.55,.95); g([(-.34,1.20),(-.30,.72),(-.18,.42),(.18,.42),(.30,.72),(.34,1.20),(0,1.28),(-.34,1.20)]); g([(-.34,1.16),(-.55,.84),(-.34,.60)]); g([(.34,1.16),(.55,.84),(.34,.60)]); g([(-.14,.42),(-.20,.0),(-.20,-.42)]); g([(.14,.42),(.20,.0),(.20,-.42)])
        for k,cc in enumerate(('#4fbf6a','#f6f3e6','#9a6be0','#ff8a3c','#4aa8e0')): a=math.pi/2+k*math.tau/5; dot(math.cos(a)*.16,.90+math.sin(a)*.16,.06,cc,M_)
def holo(o,c=(1,.80,.36),**k):
    """a picture of light: the model in gold, light and shade only"""
    dm=o.data; n=len(dm.materials)-1; g=toon('ho%s'%(c,),c)
    for q in range(n): dm.materials[q]=g
    return o
def one(file,pal,clip,fr,M_,line=.012):
    old=set(bpy.data.objects); oa=set(bpy.data.actions); bpy.ops.import_scene.fbx(filepath=f'/tmp/l4/c/{file}.fbx'); new=[o for o in bpy.data.objects if o not in old]; a=[o for o in new if o.type=='ARMATURE'][0]; me=[o for o in new if o.type=='MESH'][0]; act=[q for q in bpy.data.actions if q not in oa and q.name.split('|')[-1].split('.')[0]==clip][0]; a.animation_data_create(); a.animation_data.action=act; a.animation_data.action_slot=act.slots[0]
    bpy.context.scene.frame_set(fr+1); bpy.context.view_layer.update(); dm=bpy.data.meshes.new_from_object(me.evaluated_get(bpy.context.evaluated_depsgraph_get())); W_=me.matrix_world.copy(); o=bpy.data.objects.new('h',dm); bpy.context.collection.objects.link(o); o.matrix_world=M_@W_; [bpy.data.objects.remove(q) for q in new]; dm.materials.clear(); dm.materials.append(mat(pal)); dm.materials.append(ink()); s=o.modifiers.new('i','SOLIDIFY'); s.thickness=line/o.matrix_world.to_scale().x; s.offset=1; s.use_flip_normals=True; s.material_offset=1; s.use_rim=False; s.thickness_clamp=0
os.system('cp /tmp/l4/e/*.fbx /tmp/bl/a2/')
def newest(f): old=set(bpy.data.objects); f(); return [o for o in bpy.data.objects if o not in old and o.type=='MESH'][0]
w=os.environ['W']; VO='#ffe48a'
if w=='q1':
    stone(); painting(T((.2,-1.2,.1))@K(.98)); posed('LookBack',0,T((-3.0,1.4,0))@RZ(118)@K(2.35),.013); blob(-2.9,1.4,1.8,.4,'#2a294a',.02)
    char('Flex_HD','Hurt' if os.environ.get('H') else 'Idle',int(os.environ.get('FR','8')),T((2.95,1.9,0))@RZ(-72)@K(1.15),.012); blob(2.95,1.9,.85,.3,'#2a294a',.02)
    [gl([(-1.6+.05*k,2.25+.16*k),(-.1,2.50+.24*k),(1.3,2.48+.22*k),(2.5-.05*k,2.18+.14*k)],.022,T((0,1.7,0))) for k in range(3)]
    [spark((-1.9+R.uniform(-1,4.6),1.9,2.3+R.uniform(-.9,1.5)),R.uniform(.04,.10)) for _ in range(22)]; shoot((0,14.5,2.7),(0,0,2.95),41,'#22305f',SM)
if w=='q2':
    stone(); glow(.3,-1.2,3.6,5.2,a=.016); posed('Idle',20,T((-3.9,1.2,0))@RZ(112)@K(2.2),.013); blob(-3.8,1.2,1.7,.4,'#2a294a',.02); char('Flex_HD','Idle',8,T((4.35,1.7,0))@RZ(-70)@K(1.1),.012); blob(4.35,1.7,.8,.3,'#2a294a',.02)
    holo(newest(lambda: posed('Curl',10,T((3.0,-.2,2.45))@RZ(-90)@K(1.25),.012)),(.80,.52,.18)); holo(newest(lambda: one('LeafBaby','Wood','Sleep',10,T((3.03,.45,2.78))@RZ(180)@K(.74),.010)))
    holo(newest(lambda: char('Flex_HD','Run',9,T((.75,.2,2.50))@RZ(-112)@K(.86),.012)),(.94,.68,.27)); [tube([(1.55+.12*k,.3,2.9+.32*k),(2.0+.12*k,.3,2.9+.32*k)],[.018,.006],'#ffe48a',Matrix(),0,5) for k in range(3)]
    holo(newest(lambda: char('Flex_HD','Idle',8,T((-1.55,.2,2.40))@RZ(-172)@K(1.38),.014))); [(ball((-1.57+math.cos(a)*.21,.72,4.30+math.sin(a)*.21),(.088,.04,.088),cc,Matrix(),.010)) for a,cc in zip([math.pi/2+k*math.tau/5 for k in range(5)],('#4fbf6a','#ffffff','#9a6be0','#ff5a2a','#4aa8e0'))]; glow(-1.57,.60,4.30,.75,a=.05)
    gl([(-2.2,2.1),(-1.2,1.95),(.4,1.9),(2.0,1.95),(3.7,2.1)],.018,T((0,.5,0))); [spark((R.uniform(-2.4,3.2),.9,R.uniform(1.5,5.0)),R.uniform(.03,.10)) for _ in range(46)]; shoot((.1,14.5,2.7),(.1,0,2.95),41,'#22305f',SM)
if w=='q3':
    stone(); glow(.1,-1.2,3.7,4.6,a=.022); F=T((.1,.2,3.75))@K(1.0)
    fillq=lambda P,y,c,n=6: quad([(q.x+.1,y,q.z+3.75) for q in spl([(p[0],0,p[1]) for p in P]+[(P[0][0],0,P[0][1])],n)][:-1],c)
    fc=[(-1.12,.9),(-1.16,-.1),(-1.0,-.75),(-.62,-1.25),(0,-1.62),(.62,-1.25),(1.0,-.75),(1.16,-.1),(1.12,.9)]; fillq(fc,-.12,'#d99a3a'); gl(fc,.055,F)
    for s in(1,-1): ea=[(s*1.14,.0),(s*1.38,.12),(s*1.36,-.34),(s*1.08,-.52)]; quad([(x+.1,-.16,z+3.75) for x,z in ea],'#c4862f'); gl(ea,.05,F,n=4)
    pts=[(-1.24,-.28),(-1.52,.35),(-1.40,1.0),(-1.78,1.42),(-1.18,1.62),(-1.15,2.25),(-.62,1.98),(-.12,2.55),(.28,2.02),(.95,2.35),(1.02,1.72),(1.72,1.55),(1.36,1.02),(1.52,.35),(1.24,-.28),(1.06,.52),(.84,.02),(.62,.62),(.34,-.06),(.10,.60),(-.18,-.10),(-.42,.60),(-.68,.0),(-.88,.58)]
    quad([(x+.1,.0,z+3.75) for x,z in pts],'#a8692a'); [tube([V((a[0]+.1,.06,a[1]+3.75)),V((b_[0]+.1,.06,b_[1]+3.75))],[.05,.05],'#fff0b8',Matrix(),0,6) for a,b_ in zip(pts,pts[1:]+pts[:1])]
    eyep=lambda s:[(s*.18,-.30),(s*.34,-.10),(s*.62,-.04),(s*.90,-.18),(s*.80,-.46),(s*.52,-.56),(s*.28,-.48)]
    fillq(eyep(1),.02,'#ffffff'); [ball((.1+.54,.06+.03*k,3.75-.29),(r_,.03,r_*1.12),c,Matrix(),0) for k,(r_,c) in enumerate(((.235,'#b8480e'),(.205,'#ff8a1f'),(.10,'#2a1008')))]; ball((.1+.46,.20,3.75-.18),(.065,.03,.075),'#ffffff',Matrix(),0); ball((.1+.62,.20,3.75-.40),(.03,.03,.035),'#ffe0a0',Matrix(),0); gl([(.14,-.26),(.36,-.05),(.64,.02),(.96,-.14)],.07,F@T((0,.15,0)),'#5a2f14'); gl([(.22,.16),(.55,.26),(.92,.12)],.06,F@T((0,-.10,0)),'#5a2f14')
    gl([(-.14,-.26),(-.36,-.07),(-.60,-.02)],.05,F@T((0,.15,0)),'#fff0b8'); [spark((.1-.55+math.cos(a)*R.uniform(.1,.36),.5,3.45+math.sin(a)*R.uniform(.08,.24)),R.uniform(.05,.10),'#fff6d0') for a in[k/12*math.tau for k in range(12)]]
    [spark((.1+R.uniform(-.7,.7)*1.0,.5,2.72+R.uniform(-.2,.15)),R.uniform(.04,.10)) for _ in range(14)]; [spark((R.uniform(-3,3.2),.7,R.uniform(1.2,6)),R.uniform(.03,.10)) for _ in range(40)]
    posed('LookBack',20,T((-3.5,1.5,0))@RZ(150)@K(2.1),.013); blob(-3.5,1.5,1.5,.4,'#2a294a',.02); char('Flex_HD','Idle',14,T((3.1,2.4,0))@RZ(-28)@K(1.15),.012); blob(3.1,2.4,.85,.3,'#2a294a',.02); shoot((0,14.5,2.7),(0,0,3.1),42,'#22305f',SM)
if w=='q4':
    circ(1,-90,42,20,'#3a4f8c'); circ(1,-89,42,14,'#fff1c6'); stone(hole=True); [leafcloud(x,-3,z,1.2,['#9a9bb0','#84859d','#b0b1c2'],i+5) for i,(x,z) in enumerate(((-6.4,8.2),(6.6,8.0)))]
    D_='/tmp/l4/owl/'; J=json.load(open(D_+'GreatOwl_Materials.json')); mood=J['moods']['wrong']; cols={m['name']:m['color'] for m in J['materials']}
    it=mood if isinstance(mood,list) else [dict(name=k,**(v if isinstance(v,dict) else {'color':v})) for k,v in mood.items()]
    for m in it: cols[m['name'] if m['name'].startswith('GreatOwl') else 'GreatOwl_'+m['name']]=m.get('color',[1,.1,.2])
    old=set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=D_+'GreatOwl.fbx'); new=[o for o in bpy.data.objects if o not in old]; a=[o for o in new if o.type=='ARMATURE'][0]; me=[o for o in new if o.type=='MESH'][0]; act=[q for q in bpy.data.actions if q.name.split('|')[-1].split('.')[0]==os.environ.get('OC','Glide')][0]; a.animation_data_create(); a.animation_data.action=act; a.animation_data.action_slot=act.slots[0]; bpy.context.scene.frame_set(8); bpy.context.view_layer.update(); dm=bpy.data.meshes.new_from_object(me.evaluated_get(bpy.context.evaluated_depsgraph_get())); W0=me.matrix_world.copy(); o=bpy.data.objects.new('owl',dm); bpy.context.collection.objects.link(o); o.matrix_world=T((.5,-4.5,2.9))@RZ(180)@RX(float(os.environ.get('OX','-20')))@RY(8)@K(.45)@W0; [bpy.data.objects.remove(q) for q in new]
    for i,m in enumerate(list(dm.materials)): n=m.name.split('.')[0]; c=cols.get(n,(.5,.3,.2)); dm.materials[i]=toon('ow'+n,tuple(c[:3]))
    n=len(dm.materials); dm.materials.append(ink()); s=o.modifiers.new('i','SOLIDIFY'); s.thickness=.035/o.matrix_world.to_scale().x; s.offset=1; s.use_flip_normals=True; s.material_offset=n; s.use_rim=False; s.thickness_clamp=0
    for i in range(20):
        x=R.choice([-1,1])*R.uniform(2.4,6.0); z=R.uniform(2.2,6.8); k=R.uniform(.35,.95); b=bmesh.new(); bmesh.ops.create_cube(b,size=k); bmesh.ops.transform(b,matrix=Matrix.Diagonal((1.5,1,.95,1)),verts=b.verts); ob(b,R.choice(['#5b5a86','#6a6996','#504f76']),T((x,R.uniform(-1,.8),z))@RZ(R.uniform(0,90))@RY(R.uniform(0,90)),.018,False)
    for x,z,a_,r in((-4.6,3.9,62,.42),(4.6,4.5,-50,.5)): M_=T((x,.3,z))@RY(a_)@T((0,0,-2)); trunk(0,0,r,4,'#a5a6b4','#6b6c80',.1,3,.028,M_,0)
    for i in range(46): puff(R.uniform(-6.5,6.5),R.uniform(-1.2,-.3),R.uniform(-.1,.55),R.uniform(.25,.62),R.choice(['#7d7a9b','#8a87a8','#6f6c8e']),0)
    [spark((R.uniform(-2.5,3),.9,R.uniform(1.5,5)),R.uniform(.05,.14)) for _ in range(24)]
    se=posed('Gallop',4,T((-.3,2.0,.1))@RZ(-118)@K(2.2),.013); char('Flex_HD','Ride',1,se@K(.4226)@T((0,0,.9))@RX(12)@T((0,0,-.9)),.011); blob(-.3,2.0,1.8,.42,'#2a294a',.02); shoot((0,14.5,2.7),(0,0,3.25),44,'#22305f',SM)
