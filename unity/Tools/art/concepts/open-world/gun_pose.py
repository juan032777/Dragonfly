R_=mode=='flexr'
aim('chest',(.0,-.02,1.6))
h=(-.27,0,1.48)
el=aim('upper_n',(-.52,-.16,1.30) if not R_ else (-.52,-.10,1.27)); ha=aim('fore_n',(-.36,-.62,1.42) if not R_ else (-.34,-.36,1.30)); tip=aim('hand_n',tuple(ha+Vector((.01,-1,.04)))); print('hand',ha,tip)
p=ha.lerp(tip,.45)
gun(G.comet_rifle if R_ else G.spark_pistol,Matrix.Translation(p+Vector((0,0,.0)))@Matrix.Rotation(math.radians(-6),4,'Z')@Matrix.Rotation(math.radians(-2),4,'X'))
if R_: e2=aim('upper_p',(.36,-.22,1.24)); aim('fore_p',(-.18,-.72,1.27))
aim('upper_p',(.45,.05,1.2)) if not R_ else None
aim('thigh_n',(-.26,-.14,.55)); aim('shin_n',(-.30,-.02,.1)); aim('foot_n',(-.36,-.5,-.03)); aim('thigh_p',(.24,.10,.55)); aim('shin_p',(.30,.28,.1)); aim('foot_p',(.42,-.1,-.03))
look((-2.3,-3.0,1.35),(-.06,-.22,.98),52)
area((-2.4,-2.6,3),(0,0,1.1),190,'#fff2e0',1.6); area((2.4,1.8,2.2),(0,0,1.2),260,'#5fa8ff',1.2); area((-1.8,2.4,1),(0,0,1.1),110,'#ff9a5a',1); area((0,-3.2,.4),(0,0,1),25,'#a8c4ff',2)
