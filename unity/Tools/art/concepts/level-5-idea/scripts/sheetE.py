from PIL import Image,ImageDraw,ImageFont
F=lambda s,b=1: ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans%s.ttf'%('-Bold' if b else ''),s)
C={'ending-1':[('e1','Somebody is humming','It is the END of her lullaby.'),('e2','Velada opens it herself','"They sang. I was so alone."')],
'ending-2':[('e3','Fern, Honey and Brook','Fern: "Wait. YOU\'RE the egg?!"'),('e4','Their mother Liora','She never stopped singing to her.')],
'ending-3':[('e5','Why she left','She led the ship AWAY from her children.'),('e6','Four of them','Honey: "You\'re tiny." Nyx: "I\'m AERODYNAMIC."')],
'ending-4':[('e7','Flex watches','"Must be nice. Having a family."'),('e8','The door to the fire','Nyx: "I\'m going to get our mom."')]}
for n,L in C.items():
    S=Image.new('RGB',(1240,len(L)*934+20),(24,28,58)); d=ImageDraw.Draw(S)
    for i,(f,t,x) in enumerate(L): y=20+i*934; S.paste(Image.open('f_'+f+'.png').convert('RGB').resize((1200,784),Image.LANCZOS),(20,y)); d.text((30,y+794),t,font=F(44),fill=(255,216,115)); d.text((30,y+854),x,font=F(33,0),fill=(240,240,255)); assert d.textlength(x,font=F(33,0))<1180,x
    S.save(n+'.jpg',quality=90)
