from PIL import Image,ImageDraw,ImageFont
F=lambda s,b=1: ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans%s.ttf'%('-Bold' if b else ''),s)
C=[('t_q1','Heru talks... in your head','FLEX: "You can TALK?!"   HERU: "I can think. Loudly."'),('t_q2','The boy from Ceibah','HERU: "He guarded all five hearts. Now he is lost."'),('t_q3','He shows him the face','FLEX: "Poor kid. We\'ll find him."   HERU: "...Look closer."'),('t_q4','The Great Owl','HERU: "We must find him, to save\u2014"   CRASH! NYX: "RUN!"')]
for p in range(2):
    S=Image.new('RGB',(1240,2*(784+150)+20),(24,28,58)); d=ImageDraw.Draw(S)
    for i,(f,t,x) in enumerate(C[p*2:p*2+2]): y=20+i*934; S.paste(Image.open(f+'.png').convert('RGB').resize((1200,784),Image.LANCZOS),(20,y)); d.text((30,y+794),t,font=F(44),fill=(255,216,115)); d.text((30,y+854),x,font=F(33,0),fill=(240,240,255))
    S.save(f'herus-story-{p+1}.jpg',quality=90)
