# bakes the cast for the story movies: nyx siren folk owl flex2 greys
import sys; W0=sys.argv[1:]; sys.argv=['x']; src=open('/tmp/gr/gbake.py').read(); exec(src[:src.index("what=sys.argv")]); S_=math.sin; tau=math.tau
def fnclip(arm,name,n,fn,loop=False): action(arm,name,n,{f:fn(f/24,f/n) for f in range(n+1)},loop=loop)
if 'nyx' in W0:
    import rig_nyx_d as N; from rig_nyx import wings,tail; clear(); arm,m=N.build()
    mx=lambda a,b,k:a+(b-a)*k
    def P(t,rate=2.5,amp=1.,**q):
        b=tau*rate*t; p=dict(uf=18+30*amp*math.cos(b),ub=15+28*amp*math.cos(b+1.5),sw=8.,tw=24+8*S_(b),tc=-3*S_(b),ts=3*S_(b*.4),th=4.,hd=2.,hx=0.,hz=0.,jaw=0.,lid=0.,low=0.,br=0.,ti=0.,y=.03*S_(b),rl=0.); p.update(q)
        return {**wings(p['uf'],p['ub'],p['sw'],p['tw']),**tail(p['tc'],p['ts']),'thorax':('w',p['rl'],p['th'],0),'head':('w',p['hx'],p['hd'],p['hz']),'root':('loc',0,p['y'],0),**N.face(lid=p['lid'],low=p['low'],jaw=p['jaw'],brow=p['br'],tilt=p['ti'])}
    bl=lambda t,*T: 62*max([0]+[max(0,1-abs(t-x)/.09) for x in T])
    fnclip(arm,'Hover',96,lambda t,u:P(t,th=6,hd=-3+2*S_(tau*u),hz=6*S_(tau*u),lid=bl(t,1.2,3.1),low=16,br=-6,jaw=6))
    fnclip(arm,'Sing',96,lambda t,u:P(t,th=-4,hd=-8+5*S_(tau*u*2),hx=7*S_(tau*u),hz=8*S_(tau*u),lid=26+14*S_(tau*u)+bl(t,2.),low=10,br=-4,jaw=9+8*S_(tau*u*4)+3*S_(tau*u*6+1),rl=5*S_(tau*u)))
    fnclip(arm,'Fly',48,lambda t,u:P(t,rate=3,th=8,hd=-6,lid=8,low=14,br=-4,jaw=6,ts=5*S_(tau*u)))
    fnclip(arm,'Sad',96,lambda t,u:P(t,rate=2.,amp=.8,th=-6,hd=17+2*S_(tau*u),hz=3*S_(tau*u),lid=30+bl(t,1.5),low=0,br=-6,ti=16,jaw=0,tc=8))
    fnclip(arm,'Look',96,lambda t,u:P(t,th=0,hd=-4+3*S_(tau*u*2),hz=24*max(-1,min(1,2.2*S_(tau*u))),hx=9*S_(tau*u+.6),lid=bl(t,.95,1.05,3.),low=0,br=-10,ti=6,jaw=3))
    fnclip(arm,'Shock',48,lambda t,u:P(t,rate=3.4,amp=.8,uf=44+16*math.cos(tau*3.4*t),ub=38+16*math.cos(tau*3.4*t+1),sw=-8,th=-14,hd=-10+S_(t*31)*.8,lid=-6,low=-6,br=-14,ti=8,jaw=16,tc=-12))
    fnclip(arm,'Talk',96,lambda t,u:P(t,th=2,hd=-2+4*S_(tau*u*3),hz=8*S_(tau*u*2),hx=5*S_(tau*u),lid=bl(t,1.7),low=10,br=-7,jaw=8+9*abs(S_(tau*u*9))*(.5+.5*S_(tau*u*2+.5))))
    fnclip(arm,'Doze',96,lambda t,u:P(t,rate=.0,amp=.0,uf=-20,ub=-24,sw=30,th=2+1.5*S_(tau*u),hd=14+1.5*S_(tau*u),lid=62,low=16,br=0,jaw=0,tc=22,ts=20,y=0))
    fnclip(arm,'Dive',48,lambda t,u:P(t,rate=0,amp=0,uf=16+3*S_(t*30),ub=10+3*S_(t*33),sw=34,th=12,hd=-8,low=20,br=8,ti=-6,jaw=8))
    bh=arm.pose.bones['head']; bt=arm.pose.bones['thorax']; snap(arm,m,[(k,n) for k,n in(('Hover',96),('Sing',96),('Fly',48),('Sad',96),('Look',96),('Shock',48),('Talk',96),('Doze',96),('Dive',48))],'Nyx_',O+'nyx.npz',lambda:[np.array(bh.matrix@bh.bone.matrix_local.inverted()),np.array(bt.matrix@bt.bone.matrix_local.inverted())]); json.dump(N.COL,open(O+'nyxm.json','w'))
if 'siren' in W0:
    import rig_siren as R; clear(); r=[getattr(R,k) for k in dir(R) if k.startswith('build')][0](); arm,m=r[0],r[1]; [getattr(R,k)(arm) for k in dir(R) if k.endswith('_actions')]; snap(arm,m,[('Idle',96),('Sing',96),('Slip',60)],'Siren_',O+'siren.npz'); print('MATN',[x.name for x in m.data.materials]); json.dump(dict(COL=getattr(R,'COL',{}),GLOW={k:list(v) if isinstance(v,(tuple,list)) else v for k,v in getattr(R,'GLOW',{}).items()}),open(O+'sirenm.json','w'))
if 'folk' in W0:
    import rig_folk as K
    for k in('Elder','Granny','Sprout','Trickster'): clear(); arm,m=K.build_folk(k); K.folk_actions(arm); snap(arm,m,[('Idle',80)]+([('Talk',60)] if k=='Elder' else []),'Folk_',O+k+'.npz'); print('MATN',[x.name for x in m.data.materials][:4])
    json.dump(dict(COL=K.COL),open(O+'folkm.json','w'))
if 'greys' in W0:
    import rig_grey_d as D
    for k in('Scout','Captain'): clear(); arm,m=D.build_grey(k); D.grey_actions(arm); snap(arm,m,[('Idle',60),('Hit',13),('Run',16),('Fall',10)],'Grey_',O+'g'+k+'.npz')
    json.dump(dict(COL=D.COL,KIND={k:v['trim'] for k,v in D.KIND.items()}),open(O+'greym2.json','w'))
if 'owl' in W0:
    import rig_owl as R; clear(); arm,m=R.build(); R.owl_actions(arm); bh=arm.pose.bones['head'] if 'head' in arm.pose.bones else arm.pose.bones[0]; snap(arm,m,[('Cloak',80),('Screech',50),('Calm',120),('Idle',80)],'GreatOwl_',O+'owl.npz',lambda:[np.array(bh.matrix)]); print('BONES',[b.name for b in arm.pose.bones])
if 'flex2' in W0:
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
    lie=dict(upper_p=W(4,-34),upper_n=W(4,34),fore_p=W(-14),fore_n=W(-14),head=W(-2,14),thigh_p=W(-3,-7),thigh_n=W(-3,7),shin_p=W(4),shin_n=W(4)); lie2=dict(lie,head=W(-16,-4)); strain=dict(lie,head=W(-24),spine=W(-14),chest=W(-10),upper_p=W(-4,-46),upper_n=W(-4,46),fore_p=W(-40),fore_n=W(-40)); snapd=dict(lie,head=W(-20),spine=W(26),chest=W(12),upper_p=W(-30,-92),upper_n=W(-30,92),fore_p=W(-20),fore_n=W(-20),thigh_p=W(-40,-10),shin_p=W(50),thigh_n=W(-20,10),shin_n=W(40))
    track('Table',264,[(0,lie),(3.2,lie),(4.2,lie2),(6.0,lie2),(6.6,strain),(7.6,strain),(7.75,snapd),(8.3,snapd),(11,snapd)],lambda t:sh(.9)(t) if 6.4<t<7.7 else br(t))
    stand=dict(root=('loc',0,-.03,0),thigh_p=W(-10,-6),shin_p=W(14),thigh_n=W(8,6),shin_n=W(8),upper_p=W(6,-10),fore_p=W(-26),upper_n=W(6,10),fore_n=W(-26)); grab_=dict(stand,spine=W(-8),chest=W(-10),head=W(-26),upper_p=W(-150,-26),fore_p=W(-20),upper_n=W(-150,26),fore_n=W(-20)); fist=dict(stand,spine=W(4),upper_p=W(-60,-30),fore_p=W(-90),upper_n=W(-60,30),fore_n=W(-90)); look=dict(stand,head=W(12,0,30),chest=W(0,0,14),upper_n=W(-20,20),fore_n=W(-60)); beck=dict(look,upper_n=W(-70,20,10),fore_n=W(-80))
    track('Grab',192,[(0,stand),(.6,grab_),(2.4,grab_),(2.9,fist),(3.6,fist),(4.1,look),(5,look),(5.4,beck),(5.7,look),(6.1,beck),(8,stand)],br)
    bed=dict(upper_p=W(-16,-10,30),upper_n=W(-16,10,-30),fore_p=W(-62,0,30),fore_n=W(-62,0,-30),head=W(10,12),thigh_p=W(-5,-4),thigh_n=W(-3,4),shin_p=W(8),shin_n=W(4)); bed2=dict(bed,head=W(2,-26)); sit=dict(thigh_p=W(-84,-8),thigh_n=W(-84,8),shin_p=W(10),shin_n=W(10),spine=W(6),chest=W(6),head=W(-4),upper_p=W(24,-20),fore_p=W(-14),upper_n=W(24,20),fore_n=W(-14))
    track('Bed',120,[(0,bed),(5,bed)],br); track('Stir',96,[(0,bed),(1.,bed2),(1.6,bed),(2.6,bed2),(4,bed2)],br); track('SitUp',72,[(0,dict(sit,head=W(18))),(1.0,sit),(1.5,dict(sit,head=W(-6,0,34),chest=W(0,0,12))),(3,dict(sit,head=W(-6,0,34),chest=W(0,0,12)))],br)
    win=dict(stand,spine=W(10),head=W(-16),upper_p=W(-52,-6),fore_p=W(-40),upper_n=W(-52,6),fore_n=W(-40)); hum=lambda a:dict(win,head=W(-20,a*8,a*5),chest=W(2,a*3,0)); reach=dict(win,upper_n=W(-96,6),fore_n=W(-10),head=W(-18)); shrug=dict(stand,upper_p=W(-30,-34),fore_p=W(-86,0,30),upper_n=W(-30,34),fore_n=W(-86,0,-30),head=W(-6,14))
    track('Hum',192,[(0,win)]+[(1+k*1.15,hum((-1)**k)) for k in range(6)]+[(8,win)],br); track('Shrug',120,[(0,win),(.6,shrug),(1.8,shrug),(2.4,win),(3.2,reach),(5,reach)],br); track('Stand',96,[(0,win),(4,win)],br)
    ride=dict(thigh_p=W(-60,-22),thigh_n=W(-60,22),shin_p=W(70),shin_n=W(70),foot_p=W(-10),foot_n=W(-10),root=Z0,spine=W(-4),head=W(4),upper_n=W(-42),fore_n=W(-35),upper_p=W(-42),fore_p=W(-35)); cheer=dict(ride,spine=W(-14),head=W(-12),upper_p=W(-165,-14),fore_p=W(-10)); point=dict(ride,spine=W(8),upper_n=W(-94,0,-4),fore_n=W(-4))
    track('RideW',168,[(0,ride),(1.5,ride),(2.0,cheer),(3.6,cheer),(4.2,ride),(5,point),(6.2,point),(7,ride)],br)
    hd=arm.pose.bones['head']; ch=arm.pose.bones['chest']; snap(arm,m,[('Table',264),('Grab',192),('Bed',48),('Stir',96),('SitUp',72),('Hum',192),('Shrug',120),('Stand',48),('RideW',168),('Run',20),('Jump',11),('Fall',10)],'Flex_',O+'flex2.npz',lambda:[np.array(hd.matrix),np.array(ch.matrix)])
