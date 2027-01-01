from PIL import Image,ImageDraw,ImageFont
F=lambda s,b=1: ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans%s.ttf'%('-Bold' if b else ''),s)
C={'family-1':[('e1','Somebody is humming','It is the END of her lullaby.'),('e2','Velada opens it herself','"They sang. I was so alone. Forgive me."'),('e3','Fern, Honey and Brook','Fern: "Wait. YOU\'RE the egg?!"')],
'family-2':[('g1','She stopped moving','"Mama sang, and sang. And nothing."'),('g3','"We thought you died."','Her wings stop. No music. Ten seconds.'),('g2','The giant','"It came crashing down. Right next to us."')],
'family-3':[('g4','"...That was me."','Nyx: "You woke me up."'),('g5','Liora went back','Only an empty shell. So Nyx was ALIVE.'),('g6','She sang for her every night','That is how the dark ship found her.')],
'family-4':[('g7','YOU PLAY: finish the lullaby','One more voice each time.'),('e6','All four','Honey: "You\'re tiny." Nyx: "I\'m AERODYNAMIC."'),('g8','One of her gold scales','Nyx wears it. It glows when Mama is near.')],
'family-5':[('e7','Flex watches','"Must be nice. Having a family."'),('e8','The door to the fire','Flex: "WE\'RE going to get your mom, Wings."')],
'family-6':[('g9','Inside the dark ship','Somewhere far away...'),('g10','She heard them','She hums one note back. Black.')]}
for n,L in C.items():
    S=Image.new('RGB',(1240,len(L)*934+20),(24,28,58)); d=ImageDraw.Draw(S)
    for i,(f,t,x) in enumerate(L): y=20+i*934; S.paste(Image.open('f_'+f+'.png').convert('RGB').resize((1200,784),Image.LANCZOS),(20,y)); d.text((30,y+794),t,font=F(44),fill=(255,216,115)); d.text((30,y+854),x,font=F(33,0),fill=(240,240,255)); assert d.textlength(x,font=F(33,0))<1180,x
    S.save(n+'.jpg',quality=90)
