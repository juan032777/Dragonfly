import json,sys
from PIL import Image,ImageDraw,ImageFont,ImageFilter
src,js,out=sys.argv[1:4]; im=Image.open(src).convert('RGBA'); bg=Image.new('RGBA',im.size,(120,185,190,255)); bg.alpha_composite(im); im=bg; W,H=im.size; k=W/1000
J=json.load(open(js)); F=lambda s,b='Bold':ImageFont.truetype('/usr/share/fonts/truetype/google-fonts/Poppins-%s.ttf'%b,int(s*k))
from collections import OrderedDict
at=lambda key,dx=0,dy=0,t=0:(J[key][t][0]+dx*k,J[key][t][1]+dy*k)
L=[('START','Mossy Trail','the frog village',at('land',20,62),'#ffcf6b'),('','Tropical Beach','waves and palms',at('beach',-15,72),'#ffe08a'),('','Glowshroom Caves','dark and glowing',at('hollow',18,100),'#c08bff'),('','Giant Tree Climb','the Great Owl',at('heights',-150,-100),'#fff3b0'),('','River Rapids','fast way down',at('river',-70,-38),'#8fe3ff'),('','Ancient Forest','wind and old trees',at('anc',-5,-20),'#e8b04a'),('','Jungle Canopy','castle in the vines',at('keep',75,-150),'#ff9a3c'),('','Crab Cove','tides and crabs',at('cove',15,70),'#ff8a6b'),('','Enchanted Forest','moonlight ruins',at('ruins',10,66),'#d78bff'),('','Frog Bog','ponds and diving',at('drown',-25,84),'#5ac8ff'),('','Hollow Tree Run','tunnel shortcut',at('log',150,34),'#c99a66'),('','Treetop Sky Race','up in the clouds',(W*.70,H*.05),'#ffffff'),('!','Old Mossback','the big secret',at('tree',0,98),'#7dffb0')]
sh=Image.new('RGBA',im.size,(0,0,0,0)); ov=Image.new('RGBA',im.size,(0,0,0,0)); ds,d=ImageDraw.Draw(sh),ImageDraw.Draw(ov)
for n,t,s,(x,y),c in L:
    f,g=F(16.5),F(12.5,'Regular'); w=max(d.textlength(t,f),d.textlength(s,g)); bw=(5 if not n else 38 if len(n)<2 else 72)*k; tot=w+bw+22*k; h=44*k; x=min(max(x,tot/2+10*k),W-tot/2-10*k); y=min(max(y,h/2+8*k),H-h/2-8*k); x0,y0=x-tot/2,y-h/2
    ds.rounded_rectangle((x0,y0+4*k,x0+tot,y0+h+4*k),h/2,fill=(0,0,0,130)); d.rounded_rectangle((x0,y0,x0+tot,y0+h),h/2,fill=(20,30,48,232),outline=c,width=max(2,int(2*k)))
    if n and len(n)<2: d.ellipse((x0+6*k,y0+6*k,x0+38*k,y0+38*k),fill=c); d.text((x0+22*k,y0+22*k),n,font=F(19),fill='#141e30',anchor='mm')
    elif n: d.rounded_rectangle((x0+6*k,y0+8*k,x0+70*k,y0+36*k),14*k,fill=c); d.text((x0+38*k,y0+22*k),n,font=F(14.5),fill='#141e30',anchor='mm')
    tx=x0+bw+9*k; d.text((tx,y0+15.5*k),t,font=f,fill='white',anchor='lm'); d.text((tx,y0+32*k),s,font=g,fill='#c9d6ea',anchor='lm')
im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(5*k))); im.alpha_composite(ov); im.convert('RGB').save(out)
