from PIL import Image,ImageDraw,ImageFont
F=lambda s,b=1: ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans%s.ttf'%('-Bold' if b else ''),s)
C={'level-5-1':[('p1','GROUND: the Ancient Forest','Against the wind. Hide behind the trunks.'),('m1','SCENE: the warm bark','He touches her. She glows. Nyx: "It likes you."'),('p2','FLIGHT: round the trunk','Her shadow crosses the moon.')],
'level-5-2':[('m2','SCENE: the branch that moves','Flex: "...Did that tree just catch me?"'),('m5','GROUND: numbers in the bark','Flex: "Two?! Out of WHAT?"'),('m3','SCENE: the little empty bed','One big feather. Flex: "Why do I know this place?"')],
'boss-1':[('p3','SCENE: the moon goes out','It plays straight into the fight.'),('a1','Feather storm','Grab one with the beam. Throw it back.'),('a2','The gust','Get behind a root.')],
'boss-2':[('a3','The stomp','Watch the shadow. Get out of the ring.'),('b1','Round 2: fake eyes','Only the real ones blink.'),('b2','The clamps','Shoot the machine, never her. Three rounds.')],
'boss-3':[('b3','FLIGHT: the sky','Dodge her feathers. The owlets are scared.'),('c1','The dive','Down through the middle of the tree.'),('c2','Don\'t shoot. Catch her.','Hold the beam and slow her down.')],
'boss-4':[('c3','The heart comes home','She is free, and Ceibah blooms.'),('m4','SCENE: she knows him','Velada: "Six."  Flex: "...Six what?"')]}
for n,L in C.items():
    S=Image.new('RGB',(1240,len(L)*934+20),(24,28,58)); d=ImageDraw.Draw(S)
    for i,(f,t,x) in enumerate(L): y=20+i*934; S.paste(Image.open('f_'+f+'.png').convert('RGB').resize((1200,784),Image.LANCZOS),(20,y)); d.text((30,y+794),t,font=F(44),fill=(255,216,115)); d.text((30,y+854),x,font=F(33,0),fill=(240,240,255)); assert d.textlength(x,font=F(33,0))<1180,x
    S.save(n+'.jpg',quality=90)
