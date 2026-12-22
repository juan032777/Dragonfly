import json,math,sys
from PIL import Image,ImageDraw,ImageFont,ImageFilter
J=json.load(open('L/earth_realm.json')); T=Image.open('T.png').convert('RGBA'); S=1800; PX=S/1430; HB=640
bg=Image.new('RGBA',(S,S+HB),(18,26,42,255)); sea=Image.new('RGBA',(S,S),(58,160,155,255)); sea.alpha_composite(T); bg.paste(sea,(0,0)); im=bg; ov=Image.new('RGBA',im.size,(0,0,0,0)); d=ImageDraw.Draw(ov)
F=lambda s,b='Bold':ImageFont.truetype('/usr/share/fonts/truetype/google-fonts/Poppins-%s.ttf'%b,s); X=lambda x:S/2+x*PX; Y=lambda z:S/2-z*PX
for v in range(-700,701,100):
    a=95 if v==0 else 42; d.line((X(v),0,X(v),S),fill=(255,255,255,a),width=3 if v==0 else 2); d.line((0,Y(v),S,Y(v)),fill=(255,255,255,a),width=3 if v==0 else 2)
    if abs(v)<700 and v%200==0: d.text((X(v)+5,S-30),str(v),font=F(21),fill=(255,255,255,210)); d.text((8,Y(v)+3),str(v),font=F(21),fill=(255,255,255,210))
A={a['name']:a for a in J['areas']}
def dash(p,q,c,w):
    n=int(math.dist(p,q)/16)
    for i in range(0,n,2): f=lambda t:(p[0]+(q[0]-p[0])*t/n,p[1]+(q[1]-p[1])*t/n); d.line((*f(i),*f(min(n,i+1))),fill=c,width=w)
ground={'Mossy Trail':'8 m high','Frog Bog':'14 m deep','Glowshroom Caves':'57 m hill','Enchanted Forest':'4 m high','Jungle Canopy':'25 m high','Giant Tree Climb':'110 m cliff','Ancient Forest':'8 m high','Tropical Beach':'sea level','Crab Cove':'sea level, 8 m deep','Old Mossback':'45 m hill, 290 x 325 m'}
col={'START':'#ffcf6b','full':'#ffffff','small':'#ffe9a8','finale':'#7dffb0'}
for a,b in J['paths']: dash((X(A[a]['x']),Y(A[a]['z'])),(X(A[b]['x']),Y(A[b]['z'])),(255,225,140,235),5)
for r in J['rides']: p,q=[(X(c[0]),Y(c[1])) for c in(r['from_'],r['to'])]; d.line((*p,*q),fill=(90,225,255,255),width=9); an=math.atan2(q[1]-p[1],q[0]-p[0]); d.polygon([(q[0]+16*math.cos(an),q[1]+16*math.sin(an))]+[(q[0]+22*math.cos(an+s*2.4),q[1]+22*math.sin(an+s*2.4)) for s in(1,-1)],fill=(90,225,255,255))
def tag(x,y,t,sub,c,fs=30):
    w=max(d.textlength(t,F(fs)),d.textlength(sub,F(21,'Regular')))+36; h=fs+50 if sub else fs+22; x=min(max(x,w/2+8),S-w/2-8); d.rounded_rectangle((x-w/2,y-h/2,x+w/2,y+h/2),20,fill=(16,24,40,228),outline=c,width=3); d.text((x,y-(13 if sub else 0)),t,font=F(fs),fill='white',anchor='mm')
    if sub: d.text((x,y+20),sub,font=F(21,'Regular'),fill='#cfdcf0',anchor='mm')
for n,a in A.items():
    r=a['radius']*PX; c=col[a['kind']]; d.ellipse((X(a['x'])-r,Y(a['z'])-r,X(a['x'])+r,Y(a['z'])+r),outline=c,width=5)
off={'Mossy Trail':(0,70),'Frog Bog':(0,95),'Glowshroom Caves':(0,20),'Enchanted Forest':(10,-20),'Jungle Canopy':(20,55),'Giant Tree Climb':(-10,-60),'Ancient Forest':(0,30),'Tropical Beach':(0,80),'Crab Cove':(10,70),'Old Mossback':(0,-10)}
for n,a in A.items(): tag(X(a['x'])+off[n][0],Y(a['z'])+off[n][1],n,f"{a['x']}, {a['z']}  ·  {ground[n]}",col[a['kind']])
tag(X(-205),Y(225),'River Rapids','',(90,225,255),23); tag(X(215),Y(130),'Hollow Tree Run','',(90,225,255),23); tag(X(70),Y(560),'Treetop Sky Race','5 islands, 100 to 145 m up','#ffffff',26)
d.polygon([(S-70,30),(S-92,92),(S-70,76),(S-48,92)],fill='white'); d.text((S-70,112),'N',font=F(34),fill='white',anchor='mm')
y=S-78; x0=60; 
d.rounded_rectangle((x0-18,y-52,x0+200*PX+90,y+26),16,fill=(16,24,40,215)); d.line((x0,y,x0+200*PX,y),fill='white',width=6); [d.line((x0+k*PX,y-10,x0+k*PX,y+10),fill='white',width=5) for k in(0,100,200)]; d.text((x0+100*PX,y-28),'200 meters',font=F(26),fill='white',anchor='mm')
y=S+34; d.text((60,y),'Earth Realm: 1,300 meters across',font=F(56),fill='white'); y+=96
rows=[('Trip','Fly','With BOOST','Run'),('Across the whole realm','1:38','0:58','3:05 to 3:45'),('Mossy Trail to Old Mossback','0:37','0:22','1:24'),('Mossy Trail to Giant Tree Climb','1:05','0:38','2:27'),('Between neighbors','0:20 to 0:40','0:10 to 0:25','0:40 to 1:30')]
for i,r in enumerate(rows):
    for xx,t in zip((60,900,1190,1500),r): d.text((xx,y),t,font=F(31,'Bold' if i==0 else 'Regular'),fill='#7dffb0' if i==0 else 'white')
    y+=52
y+=14; d.line((60,y+18,130,y+18),fill=(255,225,140),width=6); d.text((146,y),'walking path',font=F(27,'Regular'),fill='#cfdcf0'); d.line((420,y+18,490,y+18),fill=(90,225,255),width=9); d.text((506,y),'ride / shortcut',font=F(27,'Regular'),fill='#cfdcf0'); d.ellipse((800,y+2,832,y+34),outline='white',width=5); d.text((848,y),'edge of an area',font=F(27,'Regular'),fill='#cfdcf0'); d.text((1160,y),'numbers: meters east, north of center',font=F(27,'Regular'),fill='#cfdcf0')
im.alpha_composite(ov); im=im.crop((0,0,S,y+70)); im.convert('RGB').save(sys.argv[1])
