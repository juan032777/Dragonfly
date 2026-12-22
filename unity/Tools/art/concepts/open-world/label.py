import json,sys
from PIL import Image,ImageDraw,ImageFont,ImageFilter
src,js,out=sys.argv[1:4]; im=Image.open(src).convert('RGBA'); bg=Image.new('RGBA',im.size,(120,185,190,255)); bg.alpha_composite(im); im=bg; W,H=im.size; k=W/1000
J=json.load(open(js)); F=lambda s,b='Bold':ImageFont.truetype('/usr/share/fonts/truetype/google-fonts/Poppins-%s.ttf'%b,int(s*k))
from collections import OrderedDict
at=lambda key,dx=0,dy=0,t=0:(J[key][t][0]+dx*k,J[key][t][1]+dy*k)
L=[('START','Lantern Landing','frog village',at('land',10,58),'#ffcf6b'),('1','Glowcap Hollow','dark caves',at('hollow',10,104),'#7dff6a'),('2','Owlwood Heights','cliffs and nests',at('heights',-150,-95),'#fff3b0'),('3','Bramble Keep','enemy castle',at('keep',70,-150),'#ff9a3c'),('4','Sunken Ruins','puzzle temple',at('ruins',10,62),'#d78bff'),('5','Drowned Forest','underwater',at('drown',20,75),'#5ac8ff'),('?','Drifting Isles','bonus treasure',(W*.745,H*.06),'#ffffff'),('!','Old Mossback','the big secret',at('tree',0,98),'#7dffb0')]
sh=Image.new('RGBA',im.size,(0,0,0,0)); ov=Image.new('RGBA',im.size,(0,0,0,0)); ds,d=ImageDraw.Draw(sh),ImageDraw.Draw(ov)
for n,t,s,(x,y),c in L:
    f,g=F(19),F(14,'Regular'); w=max(d.textlength(t,f),d.textlength(s,g)); bw=(42 if len(n)<2 else 74)*k; tot=w+bw+22*k; h=50*k; x=min(max(x,tot/2+10*k),W-tot/2-10*k); y=min(max(y,h/2+8*k),H-h/2-8*k); x0,y0=x-tot/2,y-h/2
    ds.rounded_rectangle((x0,y0+4*k,x0+tot,y0+h+4*k),h/2,fill=(0,0,0,130)); d.rounded_rectangle((x0,y0,x0+tot,y0+h),h/2,fill=(20,30,48,232),outline=c,width=max(2,int(2*k)))
    if len(n)<2: d.ellipse((x0+7*k,y0+7*k,x0+43*k,y0+43*k),fill=c); q=F(21)
    else: d.rounded_rectangle((x0+7*k,y0+9*k,x0+74*k,y0+41*k),16*k,fill=c); q=F(16)
    d.text((x0+(25 if len(n)<2 else 40.5)*k,y0+25*k),n,font=q,fill='#141e30',anchor='mm'); tx=x0+bw+9*k; d.text((tx,y0+17*k),t,font=f,fill='white',anchor='lm'); d.text((tx,y0+36*k),s,font=g,fill='#c9d6ea',anchor='lm')
im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(5*k))); im.alpha_composite(ov); im.convert('RGB').save(out)
