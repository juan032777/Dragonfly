exec(open('/tmp/l4/lib.py').read())

night(True,-3,66); se=posed('Jump',9,T((-.3,.8,.75))@RZ(-114)@K(2.75),.013); char('Flex_HD','Ride',1,se@K(.42)@RX(-24),.012); blob(-.3,.9,2.1,.4,'#38345c',.02)
char('Nyx_HD','Fly',5,T((-2.6,-3.0,6.55))@RZ(-162)@RY(4)@K(.95),.013)
[tube([(2.2+R_.uniform(0,1.5),R_.uniform(-.5,1.6),z),(4.4+R_.uniform(0,2.8),0,z+R_.uniform(-.05,.05))],[.03,.006],'#ffe07a',Matrix(),0,5) for z in[.5+.32*k for k in range(11) if k in(0,2,5,7,10)]]; [spark((R_.uniform(1.2,6.4),1.5,R_.uniform(.2,3.6)),R_.uniform(.06,.2)) for _ in range(38)]; [puff(R_.uniform(1.4,4.8),1.0,R_.uniform(.0,.2),R_.uniform(.12,.30),R_.choice(['#6a5f7c','#7a7090']),.014) for _ in range(10)]
plants(((-5.4,-1.8,1.0),(5.4,-2.0,1.0)),((-4.4,-1.8,1.1,'#5ad0d8'),(4.6,-1.4,.9,'#c98af0'),(-6.0,2.6,.8,'#5ad0d8'))); flies()
shoot((-.2,14.8,3.2),(-.2,0,3.35),47,'#22305f',SM)