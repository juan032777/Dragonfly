# bakes the cast for the story movies: nyx siren folk owl flex2 greys
import sys; W0=sys.argv[1:]; sys.argv=['x']; src=open('/tmp/gr/gbake.py').read(); exec(src[:src.index("what=sys.argv")]); S_=math.sin; tau=math.tau
from rig_common import export_fbx
def snap(arm,mesh,seq,pre,out,extra=None):
    keep={c for c,_ in seq}; ad=arm.animation_data
    for t in list(ad.nla_tracks):
        if t.name not in keep or t.name in OLDC: ad.nla_tracks.remove(t)
    [setattr(t,'mute',False) for t in ad.nla_tracks]; [bpy.data.actions.remove(a) for a in list(bpy.data.actions) if a.name not in keep or a.name in OLDC]; ad.action=None; p='/tmp/gr/mvout/'+NAME[out.split('/')[-1][:-4]]+'.fbx'; export_fbx(p,arm,mesh); print('FBX',p,[a.name for a in bpy.data.actions])
NAME=dict(flex3='FlexMovie2'); OLDC={'Run','Jump','Fall'}

def fnclip(arm,name,n,fn,loop=False): action(arm,name,n,{f:fn(f/24,f/n) for f in range(n+1)},loop=loop)
if 1:
    import rig_flex_d as FD, rig_flex_e as FE, rig_grey as G_
    clear(); FD.LIT=0; G_.M=FD.M; arm,m=FD.build(); FE.flex_e_actions(arm); W=lambda x,y=0,z=0:('w',x,y,z); Z0=('loc',0,0,0); bn=[b.name for b in arm.pose.bones]
    def track(name,n,KY,extra=None):
        def ev(t,u):
            t=min(max(t,KY[0][0]),KY[-1][0]-1e-6)
            for (a,p),(b,q) in zip(KY,KY[1:]):
                if t<=b: k=sm(t,a,b); break
            o={}
            for x in bn: A,B=[y.get(x,Z0 if x=='root' else W(0)) for y in(p,q)]; o[x]=(A[0],)+tuple(i+(j-i)*k for i,j in zip(A[1:],B[1:]))
            for x,(ax,ay,az) in (extra(t) if extra else {}).items(): v=o[x]; o[x]=(v[0],v[1]+ax,v[2]+ay,v[3]+az)
            return o
        fnclip(arm,name,n,ev)
    br=lambda t:{'chest':(1.4*S_(t*2.2),0,0),'spine':(.8*S_(t*2.2),0,0)}; sh=lambda a:(lambda t:{'spine':(a*S_(t*37),a*S_(t*31),0),'head':(a*S_(t*41),0,a*S_(t*29))})

    stand=dict(root=('loc',0,-.03,0),thigh_p=W(-10,-6),shin_p=W(14),thigh_n=W(8,6),shin_n=W(8),upper_p=W(6,-10),fore_p=W(-26),upper_n=W(6,10),fore_n=W(-26))
    def walk(t,u):
        a=tau*u; c,s_=math.cos(a),math.sin(a); k=lambda q:max(0,q)
        return dict(root=('loc',0,-.035+.03*abs(s_),0),thigh_p=W(-22*c-6,-3),thigh_n=W(22*c-6,3),shin_p=W(12+40*k(s_)),shin_n=W(12+40*k(-s_)),foot_p=W(8*c),foot_n=W(-8*c),spine=W(4,0,3*c),chest=W(2,0,-6*c),head=W(8+2*S_(a*2),0,3*c),upper_p=W(16*c,-10),fore_p=W(-28-8*c),upper_n=W(-47,7,20),fore_n=W(-55,1,34))
    fnclip(arm,'Walk',32,walk,loop=True)
    hold=dict(stand,head=W(26),spine=W(6),upper_n=W(-47,7,20),fore_n=W(-55,1,34)); up=dict(stand,head=W(-34),spine=W(-8),upper_n=W(-47,7,20),fore_n=W(-55,1,34)); alert=dict(stand,head=W(-2,0,34),chest=W(0,0,12),upper_n=W(-47,7,20),fore_n=W(-55,1,34))
    guard=dict(root=('loc',0,-.20,0),thigh_p=W(-46,-10),shin_p=W(60),foot_p=W(-14),thigh_n=W(-20,10),shin_n=W(54),foot_n=W(-26),spine=W(20),chest=W(8),head=W(-34),upper_n=W(-66,3,30),fore_n=W(-36,0,30),upper_p=W(-74,0,-34),fore_p=W(-22,14,-14))
    track('Guard',144,[(0,hold),(1.4,hold),(1.8,alert),(2.9,alert),(3.2,up),(3.9,up),(4.25,guard),(6,guard)],br)
    sit=dict(root=Z0,thigh_p=W(-84,-12),thigh_n=W(-84,12),shin_p=W(72),shin_n=W(72)); s0=dict(sit,spine=W(6),chest=W(2),head=W(0),upper_p=W(-52,0,-6),fore_p=W(-40),upper_n=W(-50,0,8),fore_n=W(-50)); jolt=dict(s0,spine=W(-14),chest=W(-8),head=W(-4),upper_p=W(-40,-50),fore_p=W(-50),upper_n=W(-40,50),fore_n=W(-50))
    down=dict(s0,spine=W(10),head=W(34),upper_n=W(-47,7,20),fore_n=W(-55,1,34)); out_=dict(s0,spine=W(6),head=W(4,0,-24),chest=W(0,0,-8),upper_n=W(-47,7,20),fore_n=W(-55,1,34)); heart=dict(s0,spine=W(4),head=W(12,0,-20),chest=W(0,0,-8),upper_n=W(-47,7,20),fore_n=W(-55,1,34)); nod=dict(heart,head=W(24,0,-18)); beck=dict(s0,spine=W(10,0,-8),chest=W(4,0,-12),head=W(0,0,-26),upper_n=W(-86,8,-8),fore_n=W(-16)); beck2=dict(beck,fore_n=W(-84))
    track('Promise',432,[(0,s0),(.45,s0),(.6,jolt),(1.1,jolt),(1.6,down),(3.4,down),(4.0,out_),(6.6,out_),(7.0,down),(7.8,down),(8.3,heart),(9.2,heart),(9.5,nod),(9.9,heart),(10.2,nod),(10.6,heart),(12.2,heart),(12.7,beck),(13.0,beck2),(13.3,beck),(13.6,beck2),(13.9,beck),(15,beck),(15.6,out_),(18,out_)],br)
    win=dict(stand,spine=W(10),head=W(-16),upper_p=W(-52,-6),fore_p=W(-40),upper_n=W(-52,6),fore_n=W(-40)); touch=dict(stand,spine=W(6),head=W(26),upper_n=W(-47,7,20),fore_n=W(-55,1,34),upper_p=W(-20,-8),fore_p=W(-30)); tl=dict(touch,head=W(-6,0,6)); sh_=dict(stand,upper_p=W(-30,-34),fore_p=W(-86,0,30),upper_n=W(-30,34),fore_n=W(-86,0,-30),head=W(-6,14))
    track('Touch',240,[(0,win),(.7,touch),(3.2,touch),(3.8,tl),(6.6,tl),(7.2,sh_),(8.6,sh_),(9.2,win),(10,win)],br)
    bed_=[]
    hd=arm.pose.bones['head']; ch=arm.pose.bones['chest']; snap(arm,m,[('Walk',32),('Guard',144),('Promise',432),('Touch',240)],'Flex_',O+'flex3.npz',lambda:[np.array(hd.matrix),np.array(ch.matrix)])
