exec(open('/tmp/toonshow.py').read())
T=Matrix.Translation; Z=lambda a:Matrix.Rotation(math.radians(a),4,'Z'); K=lambda k:Matrix.Scale(k,4)
SUN.x,SUN.y,SUN.z=(.35,.3,.88); SHADE=(.42,.50,.72,1); LIT=(.95,1.0,1.02,1)
G=flat('g','#bfeef7'); n=G.node_tree.nodes; o=[q for q in n if q.type=='OUTPUT_MATERIAL'][0]; e=[q for q in n if q.type=='EMISSION'][0]; t=n.new('ShaderNodeBsdfTransparent'); x=n.new('ShaderNodeMixShader'); x.inputs[0].default_value=.055; G.node_tree.links.new(t.outputs[0],x.inputs[1]); G.node_tree.links.new(e.outputs[0],x.inputs[2]); G.node_tree.links.new(x.outputs[0],o.inputs[0])
def ad(n,M_=Matrix(),l=.012): return add(n,'Tunnel',M_,l)
def gl(n,M_=Matrix()): q=ad(n,M_,0); q.data.materials.clear(); q.data.materials.append(G)
# the lite models are turned 180: Unity (x,y,z) = Blender (-x,-z,y)
which=sys.argv[5]
if which=='hall':
    M_=T((0,5,0)); side=Matrix()
    for i in range(16):
        if i==3: ad('TunnelSideBay',M_); gl('TunnelSideGlass',M_)
        else: ad('TunnelBay',M_); gl('TunnelGlass',M_)
        ad('TunnelLampsOn' if i<9 else 'TunnelLampsOff',M_)
        if i==2:
            B=M_@T((2.7,-1.5,0))@Z(-150); ad('SwitchPost',B); ad('SwitchBulbOn',B); ad('SwitchLever',B@T((0,.26,1.63))@Matrix.Rotation(math.radians(-35),4,'X'))
        M_=M_@T((0,-5,0))@Z(4.5 if i>4 else 0)
    ad('SirenShadow',T((-1.2,-9.5,8.2))@Z(180)@K(1.1),0)
    for i in range(-1,4): ad('SeaFloor',T((0,-40*i,0)),0); ad('SeaStorm',T((0,-40*i,20)),0)
    r=__import__('random').Random(5)
    for i in range(46):
        y=-r.uniform(0,95); s_=r.choice((-1,1)); x=s_*(6.5+r.random()**1.5*22); n=r.choice(['SeaKelp','SeaKelp','SeaCoral','SeaCoral2','SeaStone','SeaStone']); ad(n,T((x,y,-1.6+max(0,abs(x)-9)*.13))@Z(r.random()*360)@K(r.uniform(.9,1.9)),0 if n=='SeaKelp' else .015)
    shoot((.7,9.2,1.9),(-1.0,-8,3.1),62,'#0f5f78',14)
else:
    ad('TunnelDome'); gl('DomeGlass'); ad('LeviathanShape',T((0,-18,0)),0); ad('LeviathanEyes',T((0,-18,0)),0)
    B=T((4.4,1.6,0))@Z(-150); ad('SwitchPost',B); ad('SwitchBulbOn',B); ad('SwitchLever',B@T((0,.26,1.63))@Matrix.Rotation(math.radians(-35),4,'X'))
    for i in range(-1,4): ad('SeaFloor',T((0,-40*i,0)),0); ad('SeaStorm',T((0,-40*i,34)),0)
    ad('GlassCrack',T((-1.6,-6.6,4.9)),0)
    ad('TunnelBay',T((0,12.4,0))); gl('TunnelGlass',T((0,12.4,0)))
    shoot((.6,9.0,1.6),(0,-8,5.4),74,'#0f4a60',14)
