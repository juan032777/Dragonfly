import os; os.system('cp /tmp/l4/w/*.fbx /tmp/bl/a2/; cp /tmp/l4/w/*.fbx /tmp/l4/c/; cp /tmp/l4/r/* /tmp/bl/r2/')
s=open('/tmp/l4/real.py').read(); exec(s[:s.index("W_=lambda")])
P_=lambda n,M_,l=.012: add(n,'Woods',M_@RZ(180),l)
C_=lambda n,c,f,M_,l=.010: one(n,'Woods',c,f,M_@RZ(180),l)
w=os.environ['W']
quad([(-60,-6,-9),(60,-6,-9),(60,-6,30),(-60,-6,30)],'#3b4674')
if w=='a':
    L=[('ShadowMoth','Fly',0,.68,.85,10),('ShadowMoth','Cling',10,.72,.85,35),('ShadowMoth','Burn',4,.68,.7,10),('RolyBeetle','Walk',4,1.1,.05,-50),('RolyBeetle','CurlUp',12,1.1,.05,-50),('RolyBeetle','Dizzy',8,1.1,.05,-30),
       ('WoodOwlet','Idle',20,1.1,0,-20),('WoodOwlet','Push',13,1.1,0,-50),('WoodOwlet','Fall',8,1.1,0,0),('WoodOwlet','Flail',4,1.1,0,0),('WoodOwlet','Dizzy',10,1.1,0,10),('WoodOwlet','Hit',3,1.05,0,-30)]
if w=='b':
    L=[('JungleMonkey','Idle',10,1,.05,-15),('JungleMonkey','Throw',8,1,.05,-15),('JungleMonkey','Throw',16,1,.05,-15),('JungleMonkey','Oops',20,1,.05,10),('JungleMonkey','Hang',10,1,1.75,10),('RotHand','Rise',5,.5,.0,-20),
       ('RotHand','Wave',10,.5,0,-20),('RotHand','Grab',11,.5,0,-50),('SneezeShroom','Sleep',10,.62,0,-10),('SneezeShroom','Ahh',44,.62,0,-10),('SneezeShroom','Sneeze',6,.62,0,-40),('SneezeShroom','Sneeze',9,.62,0,-40)]
if w in 'ab':
    for i,(n,c,f,k,z,a) in enumerate(L):
        x,y=5.3-2.12*(i%6),2.35*(1-i//6); quad([(x+1.0,-.9,y-.15),(x-1.0,-.9,y-.15),(x-1.0,-.9,y+2.0),(x+1.0,-.9,y+2.0)],'#4a4672' if (i+i//6)%2 else '#433f6d'); C_(n,c,f,T((x,0,y+z+.05))@RZ(a)@K(k))
    for y in(0,2.35): quad([(7,1.9,y-.15),(-7,1.9,y-.15),(-7,1.9,y-.60),(7,1.9,y-.60)],'#2c3560')
    shoot((0,30,2.15),(0,0,2.15),25,'#22305f',SM)
if w=='c':
    P_('MoonGate',T((2.9,0,0)),.02); P_('MoonGateLeaf',T((4.2,.0,0))@RZ(30),.014); P_('MoonGateLeaf',T((1.6,.0,0))@RZ(180),.014)
    P_('OldPainting',T((-3.6,-.5,-.1)),0); P_('SleepFlower',T((6.6,1.5,0))); P_('WakeFlower',T((-.4,2.2,0))); P_('BeetleBall',T((5.3,2.6,.5))@RZ(-20)); P_('WoodAcorn',T((3.6,2.8,.55))@RZ(30)@Matrix.Rotation(.6,4,'Y')); P_('JungleFruit',T((2.4,3,.35))@K(1.5)); P_('JungleBanana',T((1.5,3.1,.3))@K(1.3))
    quad([(-30,8,-.02),(30,8,-.02),(30,-6,-.02),(-30,-6,-.02)],'#4a4672'); shoot((0,24,4.6),(0,0,3.1),42,'#22305f',SM)
