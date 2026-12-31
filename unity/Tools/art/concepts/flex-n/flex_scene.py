import sys,os,math; sys.path.insert(0,'/home/claude/dragonfly/unity/Tools/art')
import bpy, importlib; F=importlib.import_module(os.environ.get('RIG','rig_flex_h')); from mathutils import Vector
from kit import reset
which=sys.argv[1]; S=int(sys.argv[2]); K=float(sys.argv[3]); reset(); [bpy.data.actions.remove(a) for a in list(bpy.data.actions)]
sc=bpy.context.scene; arm,me=F.build(); F.E.flex_e_actions(arm)
def hx(h): return [((int(h[i:i+2],16)/255)**2.2) for i in(1,3,5)]
X=lambda x,y=0,z=0:('w',x,y,z)
HERO={'thigh_p':X(-7,-9,-8),'thigh_n':X(6,9,10),'shin_p':X(9),'shin_n':X(7),'foot_p':X(-3,4),'foot_n':X(-10,-4),'hips':X(0,0,-6),'spine':X(3,0,5),'chest':X(-3,0,8),'head':X(5,0,-14),'upper_p':X(8,-13,0),'upper_n':X(-6,13,0),'fore_p':X(-34,0,14),'fore_n':X(-30,0,-14),'root':('loc',0,-.022,0)}
F.action(arm,'Hero',10,{0:HERO,10:HERO}); ad=arm.animation_data
def clip(n,f):
    for t in ad.nla_tracks: t.mute=True
    a=bpy.data.actions[n]; ad.action=a
    try: ad.action_slot=a.slots[0]
    except Exception: pass
    sc.frame_set(f)
# ---- real materials (for the picture; the game would need them as one painted texture)
def N(t,k,**v):
    n=t.nodes.new(k)
    for a,b in v.items(): setattr(n,a,b)
    return n
def real(m,c,metal,r0,r1,wear=1.0,dirt=.8,kind='metal'):
    m.use_nodes=True; t=m.node_tree; t.nodes.clear(); L=t.links.new; o=N(t,'ShaderNodeOutputMaterial'); b=N(t,'ShaderNodeBsdfPrincipled'); L(b.outputs[0],o.inputs[0]); co=N(t,'ShaderNodeTexCoord').outputs['Object']
    def noise(sc_,det=6,rough=.6,stretch=None):
        n=N(t,'ShaderNodeTexNoise'); n.inputs['Scale'].default_value=sc_; n.inputs['Detail'].default_value=det; n.inputs['Roughness'].default_value=rough
        if stretch: mp=N(t,'ShaderNodeMapping'); mp.inputs['Scale'].default_value=stretch; mp.inputs['Rotation'].default_value=(.5,.7,.3); L(co,mp.inputs[0]); L(mp.outputs[0],n.inputs['Vector'])
        else: L(co,n.inputs['Vector'])
        return n.outputs['Fac']
    def rmp(x,a,b_): mr=N(t,'ShaderNodeMapRange'); mr.inputs[1].default_value=a; mr.inputs[2].default_value=b_; L(x,mr.inputs[0]); return mr.outputs[0]
    def mth(op,x,y): n=N(t,'ShaderNodeMath',operation=op); (L(x,n.inputs[0]) if not isinstance(x,(int,float)) else setattr(n.inputs[0],'default_value',x)); (L(y,n.inputs[1]) if not isinstance(y,(int,float)) else setattr(n.inputs[1],'default_value',y)); n.use_clamp=True; return n.outputs[0]
    def mix(f,a,b_,mode='MIX'):
        n=N(t,'ShaderNodeMix',data_type='RGBA',blend_type=mode); (L(f,n.inputs[0]) if not isinstance(f,(int,float)) else setattr(n.inputs[0],'default_value',f))
        for q,i in((a,6),(b_,7)): (setattr(n.inputs[i],'default_value',list(q)+[1]) if isinstance(q,(list,tuple)) else L(q,n.inputs[i]))
        return n.outputs[2]
    C=hx(c); big=rmp(noise(7,5),.35,.68); fine=noise(90,8,.7); scr=rmp(noise(26,4,.55,(1,14,1.2)),.66,.74); scr2=rmp(noise(34,4,.55,(13,1,1)),.68,.75)
    col=mix(big,[q*.62 for q in C],[min(1,q*1.12) for q in C])
    ao=N(t,'ShaderNodeAmbientOcclusion',samples=6); ao.inputs['Distance'].default_value=.045; cav=rmp(ao.outputs['AO'],.25,.95); col=mix(mth('MULTIPLY',mth('SUBTRACT',1.0,cav),dirt),col,[.004,.004,.006])
    if kind=='metal':
        bv=N(t,'ShaderNodeBevel',samples=4); bv.inputs[0].default_value=.0055; ge=N(t,'ShaderNodeNewGeometry'); d=N(t,'ShaderNodeVectorMath',operation='DOT_PRODUCT'); L(bv.outputs[0],d.inputs[0]); L(ge.outputs['Normal'],d.inputs[1]); ed=mth('MULTIPLY',rmp(mth('SUBTRACT',1.0,d.outputs['Value']),.006,.06),rmp(noise(38,6,.7),.40,.62)); ws=mth('MULTIPLY',mth('MAXIMUM',ed,mth('MULTIPLY',mth('MAXIMUM',scr,scr2),.34)),wear)
        col=mix(ws,col,hx('#9aa2b2')); L(bv.outputs[0],(bp:=N(t,'ShaderNodeBump')).inputs['Normal'])
    else: bp=N(t,'ShaderNodeBump'); ws=None
    L(col,b.inputs['Base Color']); b.inputs['Metallic'].default_value=metal; mr=N(t,'ShaderNodeMapRange'); mr.inputs[1].default_value=.3; mr.inputs[2].default_value=.7; mr.inputs[3].default_value=r0; mr.inputs[4].default_value=r1; L(mth('ADD',mth('MULTIPLY',fine,.55),mth('MULTIPLY',big,.40)),mr.inputs[0]); L(mr.outputs[0],b.inputs['Roughness'])
    if kind=='metal': bp.inputs['Strength'].default_value=.10; bp.inputs['Distance'].default_value=.004; L(noise(55,6,.6),bp.inputs['Height'])
    else:
        w1=N(t,'ShaderNodeTexWave',bands_direction='Z'); w1.inputs['Scale'].default_value=62; w2=N(t,'ShaderNodeTexWave',bands_direction='DIAGONAL'); w2.inputs['Scale'].default_value=62; L(co,w1.inputs[0]); L(co,w2.inputs[0]); bp.inputs['Strength'].default_value=.55; bp.inputs['Distance'].default_value=.003; L(mth('MULTIPLY',w1.outputs['Fac'],w2.outputs['Fac']),bp.inputs['Height'])
    L(bp.outputs[0],b.inputs['Normal']); return b
def light_mat(m,c,s,c2=None):
    m.use_nodes=True; tr=m.node_tree; tr.nodes.clear(); L=tr.links.new; o=N(tr,'ShaderNodeOutputMaterial'); b=N(tr,'ShaderNodeBsdfPrincipled'); L(b.outputs[0],o.inputs[0]); lw=N(tr,'ShaderNodeLayerWeight'); lw.inputs[0].default_value=.45; r=N(tr,'ShaderNodeValToRGB'); r.color_ramp.elements[0].color=hx(c2 or c)+[1]; r.color_ramp.elements[1].color=[q*.12 for q in hx(c)]+[1]; r.color_ramp.elements[1].position=.85; L(lw.outputs['Facing'],r.inputs[0]); L(r.outputs[0],b.inputs['Emission Color']); b.inputs['Emission Strength'].default_value=s; b.inputs['Base Color'].default_value=[.01,.01,.01,1]; b.inputs['Roughness'].default_value=.25
SCH=os.environ.get('SCH','dark'); TR=globals().get('TR',{})
if SCH=='dark': TAB=dict(red=('#2b115e',.92,.32,.58),dred=('#0b0b10',.9,.38,.62),blue=('#0c2763',.93,.30,.56),dblue=('#10131d',.92,.34,.60),steel=('#3e4452',1,.30,.52),gun=('#0d0f15',.9,.38,.62)); TAB['gold']=('#c4560e',.92,.30,.50); GL,VL=('#ff3a00',1.1,'#ff6a00'),('#4a10e0',1.0,'#6a20ff')
else: TAB=dict(red=('#560810',.93,.34,.60),dred=('#0b0b10',.9,.38,.62),blue=('#0b1f4e',.94,.32,.58),dblue=('#10131d',.92,.34,.60),steel=('#3e4452',1,.30,.52),gun=('#0d0f15',.9,.38,.62)); GL,VL=('#ff3a00',1.1,'#ff6a00'),('#4a10e0',.9,'#6a20ff')
for m in me.data.materials:
    n=m.name.replace('Flex_','').split('.')[0]
    if n in TAB: c,mt,a,b_=TAB[n]; real(m,c,mt,a,b_,.85)
    elif n in('under','suit'): real(m,'#0c0d12',0,.70,.92,0,.6,'cloth')
    elif n=='cape': real(m,'#210c46',0,.70,.9,0,.5,'cloth')
    elif n=='visor': real(m,'#06070c',.3,.42,.55,0,.2)
    elif n=='wing': light_mat(m,'#3a12a0',.7,'#6a3cff')
    elif n in('orange','glow'): light_mat(m,*GL)
    elif n=='violet': light_mat(m,*VL)
    elif n=='mark': real(m,'#8f86a8',.8,.35,.6,.0,.3)
    elif n=='water': light_mat(m,'#0a3cff',.8,'#1a6cff')
mo=me.modifiers.new('bv','BEVEL'); mo.width=.0035; mo.segments=2; mo.limit_method='ANGLE'; mo.angle_limit=math.radians(24); mo.harden_normals=False
# ---- light like a film: big soft strips, dark room
def area(p,t,e,c,sx,sy): l=bpy.data.lights.new('a','AREA'); l.shape='RECTANGLE'; l.energy=e; l.color=hx(c); l.size=sx; l.size_y=sy; o=bpy.data.objects.new('a',l); bpy.context.collection.objects.link(o); o.location=p; o.rotation_euler=(Vector(t)-Vector(p)).to_track_quat('-Z','Y').to_euler()
back=which=='back'; q=-1 if back else 1
w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=hx('#6a7690')+[1]; w.node_tree.nodes['Background'].inputs[1].default_value=.22
area((-2.2*q,-2.6*q,2.9),(0,0,1.25),172,'#fff4ea',1.1,2.2); area((2.9*q,-1.6*q,1.5),(0,0,1.1),70,'#cfdcff',.7,2.6); area((2.0*q,2.3*q,2.2),(0,0,1.2),190,'#dfe8ff',.5,2.4); area((-2.1*q,2.3*q,1.9),(0,0,1.2),170,'#dfe8ff',.5,2.4); area((0,-1.0*q,3.6),(0,0,1.4),40,'#ffffff',1.6,.6)
area((.9*q,-5.2*q,2.6),(0,0,1.1),100,'#eef0ff',2.6,2.6)   # near the camera
def cam(p,qv,lens): c=bpy.data.cameras.new('c'); c.lens=lens; c.sensor_fit='VERTICAL'; o=bpy.data.objects.new('c',c); bpy.context.collection.objects.link(o); o.location=p; o.rotation_euler=(Vector(qv)-Vector(p)).to_track_quat('-Z','Y').to_euler(); sc.camera=o
H,VV=900,1250
if which=='ride':
    import json; A='/home/claude/dragonfly/unity/Assets/FlexNyx/Art/Characters/'; before=set(bpy.data.objects); acts=set(bpy.data.actions); bpy.ops.import_scene.fbx(filepath=A+'Nyx_HD.fbx'); new=set(bpy.data.objects)-before; na=[o for o in new if o.type=='ARMATURE'][0]; nm=[o for o in new if o.type=='MESH'][0]
    tab={m['name']:m for m in json.load(open(A+'CharacterMaterials.json'))['materials']}; lin=lambda c:[max(0,v)**2.2 for v in c]+[1]
    RN=dict(violet=('#3d1a86',.9,.30,.56),dviolet=('#140a34',.9,.34,.6),gold=('#8a5a1c',1,.28,.5),lilac=('#5a47a0',.85,.32,.55),vein=('#6a4414',.9,.35,.6),dark=('#0a0812',.5,.45,.7),saddle=('#1c0f0a',0,.5,.8),saddle2=('#2c170d',0,.5,.8))
    for m in nm.data.materials:
        n=m.name.split('.')[0].replace('_HD','').replace('Nyx_',''); e=tab.get('Nyx_'+n); b=m.node_tree.nodes.get('Principled BSDF')
        if n in RN: real(m,*RN[n],.6)
        elif n=='glow': light_mat(m,'#ff3a00',1.1,'#ff6a00')
        elif e and b: b.inputs['Base Color'].default_value=lin(e['color']); b.inputs['Roughness'].default_value=1-e['smoothness']*.9; b.inputs['Emission Color'].default_value=lin(e['emission']); b.inputs['Emission Strength'].default_value=min(1.0,e['emissionStrength'])*(.45 if n.startswith('wing') else .7); b.inputs['Alpha'].default_value=e['alpha']
    a=[a for a in bpy.data.actions if a not in acts and a.name.split('|')[-1].split('.')[0]=='Fly'][0]; na.animation_data_create(); na.animation_data.action=a; na.animation_data.action_slot=a.slots[0]
    Q={'thigh_p':X(-60,-22),'thigh_n':X(-60,22),'shin_p':X(70),'shin_n':X(70),'foot_p':X(-10),'foot_n':X(-10),'spine':X(9),'chest':X(7),'head':X(-10,0,14),'upper_n':X(-2,-10.4),'upper_p':X(-2,10.4),'fore_n':X(-50,-26),'fore_p':X(-50,26),'hand_n':X(-14),'hand_p':X(-14)}
    F.action(arm,'Hold',10,{0:Q,10:Q}); clip('Hold',6); s=bpy.data.objects.new('seat',None); bpy.context.collection.objects.link(s); s.location=(.08,0,-.33); s.scale=(.8,)*3; s.rotation_euler=(0,0,math.radians(90)); arm.parent=s
    [bpy.data.objects.remove(o) for o in list(bpy.data.objects) if o.type=='LIGHT']
    area((3.6,-3.6,4.2),(0,0,.5),420,'#fff4ea',1.6,3); area((4.6,2.6,1.6),(0,0,.5),150,'#cfdcff',1.4,3); area((-3.6,3.2,3.4),(0,0,.7),520,'#dfe8ff',1,3.4); area((-3.8,-3.0,2.4),(0,0,.6),420,'#dfe8ff',1,3.4); w.node_tree.nodes['Background'].inputs[1].default_value=.3
    H,VV=1400,1000; cam((2.9,-3.1,1.45),(-.05,0,.50),46)
if which=='front': clip('Hero',5); cam((-1.0,-5.0,1.05),(0,0,1.02),55)
elif which=='back': clip('Hero',5); cam((1.4,4.8,1.5),(0,0,1.02),55)
elif which=='head': H,VV=1200,1000; clip('Hero',5); cam((-.62,-2.3,1.62),(.0,0,1.64),80)
sc.render.engine='CYCLES'; sc.cycles.samples=S; sc.cycles.use_denoising=True; sc.render.film_transparent=True; sc.render.resolution_x=H; sc.render.resolution_y=VV; sc.render.resolution_percentage=int(K*100); sc.view_settings.view_transform='AgX'; sc.view_settings.look='AgX - Medium High Contrast'; sc.render.filepath=f"/tmp/{os.environ.get('OUT','hx')}_{which}.png"; bpy.ops.render.render(write_still=True)
