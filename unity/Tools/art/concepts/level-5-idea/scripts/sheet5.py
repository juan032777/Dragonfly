from PIL import Image,ImageDraw,ImageFont
F=lambda s,b=1: ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans%s.ttf'%('-Bold' if b else ''),s)
C={'level-5-models-1':[('climb','Ceibah, sick'),('bloom','The same tree, healed'),('hand','The branch that catches him'),('small','Door, bed, feathers, numbers')],'level-5-models-2':[('nest','The nest and the gust'),('eyes','Eyes in the dark'),('stun','Dizzy: now shoot the clamps'),('almost','"Six." She almost hugs him.')]}
for n,L in C.items():
    S=Image.new('RGB',(1240,4*860+20),(24,28,58)); d=ImageDraw.Draw(S)
    for i,(f,t) in enumerate(L): y=20+i*860; S.paste(Image.open('g_'+f+'.png').convert('RGB').resize((1200,784),Image.LANCZOS),(20,y)); d.text((30,y+790),t,font=F(40),fill=(255,216,115))
    S.save(n+'.jpg',quality=88)
