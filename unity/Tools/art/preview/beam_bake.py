import sys; src=open('/tmp/gr/ibake.py').read(); a=src.index("n=round(I.END*24)+1"); b=src.index("import rig_flex_d as FD"); c=src.index("KY=["); 
exec(src[:a])
import rig_nyx_d as N; from rig_nyx import wings,tail
END=12.0; n=int(END*24)+1; sm=I.sm; mix=lambda a,b,k:a+(b-a)*k
def pose(t):
    b=math.tau*2.5*t; p=dict(uf=18+30*math.cos(b),ub=15+28*math.cos(b+1.5),sw=8.,tw=24+8*math.sin(b),tc=-3*math.sin(b),ts=3*math.sin(b*.4),th=4.,hd=2.,hz=0.,jaw=0.,lid=20.,low=14.,br=9.,ti=-11.,y=.03*math.sin(b),rl=0.)
    def to(k,**q):
        for m,v in q.items(): p[m]=mix(p[m],v,k)
    sh=lambda f,o=0: math.sin(t*f+o)*.6+math.sin(t*f*1.7+2*o+1)*.4
    # breathes in, then fires
    to(sm(t,.45,1.25)*(1-sm(t,1.46,1.56)),uf=52,ub=40,sw=-12,hd=-22,th=-13,tc=-10,jaw=13,lid=30,low=26)
    fire=max(sm(t,1.46,1.56)*(1-sm(t,4.42,4.62)),sm(t,4.72,4.85)*(1-sm(t,7.75,7.95)))
    to(fire,hd=7+.8*sh(61),jaw=34+2*sh(53),th=5+.6*sh(47),lid=22,low=24,br=14,ti=-15,tc=3-2*math.sin(b)); to(fire*.5,uf=16+30*math.cos(b),ub=12+26*math.cos(b+1.5),sw=2)
    r=math.exp(-max(0,t-1.5)*5)*(t>1.5); p['th']-=9*r; p['sw']+=16*r
    # boost: wings gather, then snap back
    to(sm(t,8.25,8.7)*(1-sm(t,8.8,8.95)),uf=58,ub=46,sw=-10,th=-12,hd=8,tc=-9); k=sm(t,8.8,8.95); f=math.tau*5*t; to(k,uf=12+9*math.cos(f),ub=6+8*math.cos(f+1),sw=36,tw=6,th=9,hd=-5,tc=1+1.5*math.sin(f),ts=2*math.sin(f*.3),jaw=3,lid=24,low=22,y=.008*math.sin(f))
    return {**wings(p['uf'],p['ub'],p['sw'],p['tw']),**tail(p['tc'],p['ts']),'thorax':('w',p['rl'],p['th'],0),'head':('w',0,p['hd'],p['hz']),'root':('loc',0,p['y'],0),**N.face(lid=p['lid'],low=p['low'],jaw=p['jaw'],brow=p['br'],tilt=p['ti'])}
if 'f' not in sys.argv:
    clear(); arm,mesh,crown=I.build(False); mesh=join([mesh,crown],'NyxInfinite'); action(arm,'Beam',n-1,{f:pose(f/24) for f in range(n)},loop=False); use(arm,'Beam'); pb=arm.pose.bones['thorax']; hb=arm.pose.bones['head']; print('BONES',[(x.name,[round(v,2) for v in x.bone.head_local],[round(v,2) for v in x.bone.tail_local]) for x in arm.pose.bones])
    for g in mesh.vertex_groups:
        if g.name in('jaw','head'): P=[v.co for v in mesh.data.vertices if any(q.group==g.index and q.weight>.5 for q in v.groups)]; m=max(P,key=lambda c:c.x); print('MOUTH',g.name,[round(v,3) for v in m])
    bake('/tmp/gr/rs/be.npz',arm,mesh,n,'Nyx_',lambda: [pb.matrix@pb.bone.matrix_local.inverted(),hb.matrix@hb.bone.matrix_local.inverted()])
src2=src[b:c]; exec(src2)
aim=dict(L,spine=W(2),chest=W(2),head=W(-2),upper_p=W(-88,0,4),fore_p=W(-4),upper_n=W(-40),fore_n=W(-34)); low=dict(L,spine=W(34),chest=W(8),head=W(-34),upper_p=W(-86),fore_p=W(-20),upper_n=W(-86),fore_n=W(-20)); point=dict(L,spine=W(-4),chest=W(0,0,-6),head=W(0),upper_n=W(-90,0,-4),fore_n=W(-4),upper_p=W(-36),fore_p=W(-34))
KY=[(0,ride),(1.2,ride),(1.5,point),(2.6,point),(2.75,aim),(8.1,aim),(8.5,low),(99,low)]
rest=src[src.index("bn=[b.name"):]; rest=rest[:rest.index("    s=math.sin; j=")]+"    s=math.sin; j=1.0*(1.5<t<8); o['spine']=(o['spine'][0],o['spine'][1]+j*s(t*37),o['spine'][2]+j*s(t*31),o['spine'][3]); return o\naction(arm,'Inf',n-1,{f:at(f/24) for f in range(n)},loop=False); use(arm,'Inf'); bake('/tmp/gr/rs/bf.npz',arm,m,n,'Flex_')\nhp=arm.pose.bones; print('HANDS',[x.name for x in hp])"
exec(rest)
