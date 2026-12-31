exec(open('/tmp/l4/clips.py').read())
L=[('Gallop',4,1,'RUN'),('Jump',9,1,'JUMP'),('Duck',4,1,'DUCK'),('Dash',9,1,'DASH'),('Hit',8,0,'HIT'),('Scared',6,0,'SCARED'),('Trapped',34,0,'TRAPPED'),('Bow',38,0,'BOW')]
quad([(-60,60,-20),(60,60,-20),(60,-60,-20),(-60,-60,-20)],'#2c3a57')
fnt=bpy.data.fonts.load('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf') if os.path.exists('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf') else None
for i,(c,f,ride,n) in enumerate(L):
    x,z=6.6-4.4*(i%4),3.9-3.9*(i//4); quad([(x-2.05,-1.5,z-.55),(x+2.05,-1.5,z-.55),(x+2.05,-1.5,z+3.05),(x-2.05,-1.5,z+3.05)],'#3b4674' if (i+i//4)%2 else '#443f72'); quad([(x-2.05,-1.4,z-.55),(x+2.05,-1.4,z-.55),(x+2.05,-1.4,z+.02),(x-2.05,-1.4,z+.02)],'#565183')
    se=posed(c,f,T((x-.5,0,z))@RZ(-100)@K(1.5),.010); ride and char('Flex_HD','Ride',1,se@K(.4226),.007)
    cu=bpy.data.curves.new('t','FONT'); cu.body=n; cu.size=.34; cu.align_x='CENTER'; cu.font=fnt or cu.font; o=bpy.data.objects.new('t',cu); bpy.context.collection.objects.link(o); o.location=(x,1.2,z-.36); o.rotation_euler=(math.radians(90),0,math.pi); fl(o,'#ffd873')
    [spark((x+.2+R_.uniform(-.2,.9),1.0,z+R_.uniform(.2,1.1)),R_.uniform(.04,.10)) for _ in range(9)] if c=='Dash' else None
shoot((0,40,3.0),(0,0,3.0),26.5,'#22305f',SM)
