from PIL import Image,ImageDraw,ImageFont
F=lambda s,b=1: ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans%s.ttf'%('-Bold' if b else ''),s)
C=[('s01','Nyx gets stuck','"I\'m not big. The forest is SMALL."'),('s02','Flex tries to climb on','Heru takes one step. Mud. Twice.'),('s03','Heru gets trapped','YOU PLAY: shoot the three red roots.'),('s04','Heru gets close','He looks at the empty places on his armor.'),
('s05','Into his eye','One heart glows green. Heartbeat starts.'),('m1','The memory','Heartbeat first. Then a baby crying.'),('m2','Heru finds him','Alone, inside the glowing tree.'),('m3','He grabs his ear','The crying stops.'),
('m4','Heru curls up around him','The heartbeat gets slow and calm.'),('s06','Back in the woods','His eye is wet. Same heartbeat, now in Flex.'),('s07','He bows','"...What? Do I have something on me?"'),('s08','The ride','"Nice and slow." ... "WHOOAAA!"')]
for p in range(3):
    S=Image.new('RGB',(1240,4*(698+150)+30),(24,28,58)); d=ImageDraw.Draw(S)
    for i,(f,t,s) in enumerate(C[p*4:p*4+4]):
        y=20+i*848; S.paste(Image.open(f+'.png').convert('RGB').resize((1200,675),Image.LANCZOS),(20,y)); n=str(p*4+i+1); d.ellipse((28,y+688,108,y+768),fill=(255,216,115)); w=d.textlength(n,font=F(42)); d.text((68-w/2,y+702),n,font=F(42),fill=(24,28,58)); d.text((130,y+684),t,font=F(46),fill=(255,216,115)); d.text((130,y+744),s,font=F(36,0),fill=(240,240,255))
    S.save(f'opening-{p+1}.jpg',quality=90)
