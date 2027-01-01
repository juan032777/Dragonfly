from PIL import Image,ImageDraw,ImageFont
F=lambda s,b=1: ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans%s.ttf'%('-Bold' if b else ''),s)
C=[('e_moth','Shadow moths','They eat light. DASH burns them off Heru.'),('e_beetle','Roly beetles','Hit the first one, the rest go down.'),('e_root','Gray roots','Red glow first. Then it grabs.'),('e_owl','Red-eyed owlets','They roll acorns. Gerald falls off.'),('e_monkey','Jungle monkeys','Shoot the fruit back. Oops, his banana!'),('e_sneeze','The sneezing mushroom','Light on his nose... AH-CHOO!')]
for p in range(2):
    S=Image.new('RGB',(1040,3*(700+140)+20),(24,28,58)); d=ImageDraw.Draw(S)
    for i,(f,t,x) in enumerate(C[p*3:p*3+3]): y=20+i*840; S.paste(Image.open(f+'.png').convert('RGB'),(20,y)); d.text((30,y+706),t,font=F(44),fill=(255,216,115)); d.text((30,y+762),x,font=F(33,0),fill=(240,240,255))
    S.save(f'enemies-{p+1}.jpg',quality=90)
