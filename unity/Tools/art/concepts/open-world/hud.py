import sys,math
from PIL import Image,ImageDraw,ImageFont
im=Image.open(sys.argv[1]).convert('RGBA'); W,H=im.size; k=W/430; ov=Image.new('RGBA',im.size,(0,0,0,0)); d=ImageDraw.Draw(ov); F=lambda s:ImageFont.truetype('/usr/share/fonts/truetype/google-fonts/Poppins-Bold.ttf',int(s*k))
def C(x,y,r,f,o='white',w=2): d.ellipse(((x-r)*k,(y-r)*k,(x+r)*k,(y+r)*k),fill=f,outline=o,width=int(w*k))
def heart(x,y,s,c): 
    p=[(x*k+s*k*16*math.sin(t)**3/16,y*k-s*k*(13*math.cos(t)-5*math.cos(2*t)-2*math.cos(3*t)-math.cos(4*t))/16) for t in [i*.063 for i in range(100)]]; d.polygon(p,fill=c); d.line(p+[p[0]],fill='white',width=int(1.8*k),joint='curve')
top=66
for i in range(4): heart(32+i*31,top,12,'#ff4d6a' if i<3 else (20,20,30,120))
for i,c in enumerate(('#7dff6a','#fff3b0',None,None,None)): C(28+i*23,top+32,8,c or (15,20,35,130),w=1.6)
def btn(x,y,r,f,t,s): C(x,y,r,f,(255,255,255,230),2.5); d.text((x*k,y*k),t,font=F(s),fill='white',anchor='mm',stroke_width=int(1*k),stroke_fill=(20,30,50,200))
x,y=390,top+8; C(x,y,25,(24,38,64,225),'#ffcf6b',2.5); mp=[(-13,-8),(-4,-12),(5,-8),(13,-12),(13,8),(5,12),(-4,8),(-13,12)]; d.polygon([((x+a)*k,(y+b)*k) for a,b in mp],fill='#f6e6bd')
for a,b0,b1 in((-4,-12,8),(5,-8,12)): d.line(((x+a)*k,(y+b0)*k,(x+a)*k,(y+b1)*k),fill='#b79a5c',width=int(1.6*k))
d.text((x*k,(y+36)*k),'MAP',font=F(11),fill='white',anchor='mm',stroke_width=int(1.4*k),stroke_fill=(20,30,50,220))
x=335; C(x,y,17,(24,38,64,200),(255,255,255,220),2); [d.rounded_rectangle(((x+a-2)*k,(y-6)*k,(x+a+2)*k,(y+6)*k),k,fill='white') for a in(-4,4)]
hy=H/k-120; C(92,hy,58,(255,255,255,45),(255,255,255,170),2.5); C(104,hy-20,25,(255,255,255,200),(255,255,255,255),1)
btn(350,hy+5,46,(255,96,52,215),'FIRE',19); btn(258,hy+38,31,(255,178,60,205),'BOOST',11.5); btn(268,hy-42,31,(74,190,110,205),'LAND',12.5)
im.alpha_composite(ov); im.convert('RGB').save(sys.argv[2])
