# 10. Half a Song: how they meet, and the first flight
from mv2 import *
END=73.4; NX=nyx(); FX_=flex(); FX3=Act('flex3').dye('',FLC,FLG,FLS); WIN=place('window',1.2,.62,keep=lambda c:np.abs(c[:,1])<150); FO=place('forest',keep=lambda c:(c[:,2]<30)&(np.abs(c[:,1])<150)&(np.hypot(c[:,0],c[:,1])>5.5)); MOON=(74,40,300); FLY=63.6
C=lambda t:[k for a,k in((0,'a'),(4.8,'b'),(8.4,'c'),(11.4,'d'),(16.0,'e'),(22.0,'f'),(26.6,'g'),(31.2,'k'),(37.3,'l'),(43.8,'n'),(52.1,'m'),(55.2,'h'),(FLY,'i'),(67.4,'j')) if t>=a][-1]
SUB=[(11.8,13.4,'N:Hmm-hmm-hmmm...'),(13.5,14.6,'N:and then it goes...'),(14.8,15.9,'N:Ugh. Every time.'),(22.6,24.6,'N:Wait. Wait, wait, wait.'),(24.8,26.4,'N:Do that again.'),(26.8,28.0,'F:Do what?'),(28.2,31.0,'N:The END! You did the end!\nNobody knows the end!'),(31.4,33.4,"F:I didn't know I knew it."),(33.8,37.0,'N:Somebody used to sing it to me,\nwhen I was little.'),(37.4,39.3,'N:I never found out who.'),(39.9,41.6,'F:I lost something too.'),(41.9,43.7,'F:There are five lights out there.'),(44.0,46.2,"F:I promised a friend\nI'd find them."),(46.5,48.2,'N:How many have you got?'),(48.6,49.9,'F:I had one.'),(50.3,52.0,'N:What happened to it?'),(52.5,54.9,'F:...I had it for about a minute.'),(55.4,58.4,"N:Okay. I help you find your lights,\nyou help me find my somebody."),(58.8,61.0,"F:Deal. I'm Flex. ...I think."),(61.3,63.3,"N:I'm Nyx. I'm sure. Hop on!")]
from f9 import box
BACK=[box((0,5.2,3),(20,.1,6.4),'#6a4a30')]+[box((9.5-1.06*i,5.0,3.0),(1.03,.2,6.2),['#c8ac80','#bfa276'][i%2]) for i in range(19)]+[box((0,0,5.95),(20,12,.2),'#5a3a22')]+[box((x,4.85,2.9),(.34,.2,5.8),'#6e4426') for x in(-6,-1.5,3,7)]+[box((s*9.4,0,2.9),(.2,10,5.8),'#b89a70') for s in(-1,1)]+[box((4.2,4.86,2.7),(2.2,.1,.12),'#9c6a3e')]+[box((3.5+.5*i,4.7,2.98),(.24,.2,.42),c) for i,c in enumerate(('#4a86b8','#3f8f5a','#e0a83a','#c8583a'))]
def disc(x,y,z,R,col,gl=0,r0=0,dz=0,n=40):      # his round window from the year before
    P=[]; f=lambda r,a,d:uu((x+r*math.cos(a),y+r*math.sin(a),z+d))
    for i in range(n):
        a,b=i/n*6.28319,(i+1)/n*6.28319
        if not r0: P+=[[f(0,0,0),f(R,b,0),f(R,a,0)]]
        else:
            for (ra,da),(rb,db) in(((r0,dz),(r0,0)),((r0,0),(R,0)),((R,0),(R,dz))): P+=[[f(ra,a,da),f(rb,b,db),f(rb,a,db)],[f(ra,a,da),f(ra,b,da),f(rb,b,db)]]
    P=np.array(P,F); N=np.cross(P[:,1]-P[:,0],P[:,2]-P[:,0]); N/=np.linalg.norm(N,axis=1)[:,None]+1e-9; N*=np.where((N@np.array(uu((0,0,-1)),F))<-.01,-1,1)[:,None]; return P,np.repeat(N[:,None],3,1).astype(F),np.full(len(P),reg([[*hx(col),*(hx(col)*gl),.1,0]]))
RX_,RY_,RZ_=-2.35,3.25,3.93
def poly(pts,col,dz=-.01):
    P=np.array([[uu((*q,RZ_+dz)) for q in(pts[0],pts[k+1],pts[k])] for k in range(1,len(pts)-1)],F); return P,np.tile(np.array(uu((0,0,-1)),F),(len(P),3,1)),np.full(len(P),reg([[*hx(col),*(hx(col)*.25),.05,0]]))
arc=lambda a0,a1,r=.97:[(RX_+r*math.cos(math.radians(a0+(a1-a0)*k/16)),RY_+r*math.sin(math.radians(a0+(a1-a0)*k/16))) for k in range(17)]
fir=lambda x,y,w,h,col,dz:[poly([(RX_+x-w*(1-.25*k),RY_+y+h*k*.28),(RX_+x+w*(1-.25*k),RY_+y+h*k*.28),(RX_+x,RY_+y+h*(.46+.27*k))],col,dz) for k in range(3)]
ROUND=[disc(RX_,RY_,RZ_,.97,'#23418f',.35),disc(RX_-.30,RY_+.42,RZ_-.01,.15,'#fff6d8',.9),poly(arc(198,342),'#1c4a4a',-.012)]+fir(-.42,-.36,.24,.72,'#17403c',-.016)+fir(.02,-.34,.18,.50,'#1f5648',-.014)+fir(.46,-.38,.27,.86,'#143a38',-.018)+[poly(arc(212,328),'#1f5a40',-.02),disc(RX_,RY_,RZ_-.10,1.08,'#6e3a22',0,.90,.12),box((-RX_,-RZ_+.05,RY_),(.08,.06,1.86),'#6e4426'),box((-RX_,-RZ_+.05,RY_),(1.86,.06,.08),'#6e4426'),box((5.45,-4.42,3),(10.,.05,6.2),'#4a3222')]
HUM=[(66,0),(62,.95),(64,1.4),(66,1.85),(67,2.3),(66,2.75),(64,3.6),(62,4.05)]      # the half the player taps
def frame(fr):
    t=fr/FPS; c=C(t); m=lambda a,b,k:path(k,[(0,a),(1,b)])
    if c in 'ij': return flight(t,fr)
    if c=='a': k=t/4.8; cm=cam(m((-4.4,2.5,-4.4),(-3.6,2.35,-3.6),k),m((-1.0,2.0,3),(.2,2.2,4),k),29,.003,fr); foc,ap=6.5,.4
    if c=='b': k=(t-4.8)/3.6; cm=cam(m((-3.35,2.75,-1.25),(-3.6,2.55,-.95),k),m((-4.2,1.35,.9),(-4.25,1.38,.9),k),40,.003,fr); foc,ap=2.2,1.
    if c=='c': k=(t-8.4)/3.0; cm=cam(m((-3.6,1.7,-3.9),(-3.0,1.8,-3.7),k),m((-2.9,1.35,.3),(-1.9,1.8,1.5),sm(k)),31,.004,fr); foc,ap=4.1,.8
    if c=='d': k=(t-11.4)/4.6; cm=cam(m((-1.9,2.6,-2.2),(-1.2,2.75,-1.3),k),m((1.3,2.5,4.6),(1.5,2.65,5.2),k),32,.003,fr); foc,ap=path(k,[(0,(5.4,)),(1,(7,))])[0],.8
    if c=='e': k=(t-16)/6.0; cm=cam(m((.95,2.35,5.7),(.62,2.45,5.0),k),m((.12,2.3,2.7),(.08,2.38,2.7),k),34,.003,fr); foc,ap=2.6,.9
    if c=='f': k=(t-22)/3.4; cm=cam(m((.1,3.0,2.5),(.25,2.95,2.9),k),m((2.0,2.95,5.9),(2.0,2.95,5.9),k),40,.004+.05*math.exp(-abs(t-22.7)*7),fr); foc,ap=3.4,.9
    if c=='g': k=(t-26.6)/4.6; cm=cam(m((-2.9,2.5,-.4),(-2.4,2.5,.05),k),m((.8,2.45,4),(.9,2.5,4),k),33,.003,fr); foc,ap=5.0,.6
    if c=='k': k=(t-31.2)/6.1; cm=cam(m((-.75,2.95,1.35),(-.50,2.95,1.75),k),m((1.75,2.75,5.7),(1.85,2.8,5.7),k),36,.003,fr); foc,ap=4.6,.9
    if c=='l': k=(t-37.3)/6.5; cm=cam(m((1.25,2.25,5.35),(.85,2.25,4.75),k),m((.12,2.05,2.75),(.08,2.10,2.75),k),36,.003,fr); foc,ap=2.5-.5*k,.9
    if c=='n': k=(t-43.8)/8.3; cm=cam(m((3.5,2.4,.5),(2.6,2.45,-.2),k),m((.75,2.4,4),(.95,2.5,4.2),k),31,.003,fr); foc,ap=4.8,.6
    if c=='m': k=(t-52.1)/3.1; cm=cam(m((.95,2.35,5.0),(.85,2.38,4.75),k),m((.10,2.22,2.7),(.10,2.25,2.7),k),38,.003,fr); foc,ap=2.2,.9
    if c=='h': k=(t-55.2)/8.4; cm=cam(m((-2.7,2.6,-.5),(-1.9,2.6,.0),k),m((.95,2.45,4),(1.15,2.55,4.2),k),32,.003,fr); foc,ap=5.0,.6
    s=Shot(cm); s.put(WIN); [s.put(b) for b in ROUND]; [s.put(b) for b in BACK] if c in 'elm' else 0; e=FX_.mat('','eye'); aw=sm(t,6.1,6.5) if t<7 else 1; bl=1-max(0,1-abs(t-6.75)/.10)-max(0,1-abs(t-7.3)/.09); q=max(.02,aw*max(.05,bl)); s.CW[e,3:6]*=q; s.CW[e,:3]*=.25+.75*q
    if t<8.4: s.actor(FX_,[('Bed',0,1,1),('Stir',5.6,1,0)],t,at((-2.4,1.12,.9),90,1.12,-80))
    elif t<11.4: s.actor(FX_,[('SitUp',8.4,1,0)],t,at((-3.1,-.14,.35),165,1.2))
    else:
        clip=[('Stand',0,1,1)] if t<16.8 else [('Stand',0,1,1),('Hum',16.8,1,0),('Stand',22,1,1),('Shrug',26.7,1,0),('Stand',29.0,1,1),('Shrug',31.2,1,0),('Stand',33.6,1,1),('Stand',50.,1,1),('Shrug',52.2,.8,0),('Stand',55.4,1,1),('Shrug',59.0,.9,0)] ; p=path(t,[(11.4,(-1.9,0,.9)),(13.2,(.1,0,2.75))]) if t<13.4 else (.1,0,2.75); 
        if t<13.2: clip=[('Run',0,.62,1),('Stand',12.9,1,1)]
        FM=at(p,path(t,[(11.4,(48,)),(13.2,(40,))])[0],1.25); (s.actor(FX3,[('Touch',39.0,1,0)],t,FM) if 39.0<=t<48.0 else s.actor(FX_,clip,t,FM)); (s.sockets(FX3 if 39.0<=t<48.0 else FX_,[0]*5,t,size=1.25))
    # Nyx: far off among the trees, then right outside, trying the song again and again
    if t<11.4: p=curve(t,[(0,(15,7.5,26)),(3,(9,5.6,17)),(6,(3,4.2,13)),(9,(-1.4,3.7,9)),(11.4,(1.2,3.2,7))]); y=path(t,[(0,(215,)),(5,(235,)),(8,(200,)),(11.4,(120,))])[0]; cl=[('Sing',0,1,1)]
    else: p=np.array((2.05,2.75,5.7))+np.array((.10*S_(t*1.3),.08*S_(t*2.1),0)); y=path(t,[(11.4,(150,)),(12.4,(158,)),(22.35,(158,)),(22.75,(288,)),(26.6,(284,)),(61.2,(280,)),(63.6,(276,))])[0]; hop=sm(t,61.2,61.5)*abs(S_((t-61.2)*7))*.22; p[1]+=hop+.35*math.exp(-abs(t-22.7)*5); cl=[('Sing',10,1,1),('Sad',13.9,1,1),('Shock',18.0,.01,1),('Look',18.4,.5,1),('Shock',22.3,1,1),('Talk',22.7,1,1),('Look',26.5,.9,1),('Talk',28.1,1.3,1),('Look',31.2,.8,1),('Talk',33.7,.8,1),('Sad',35.6,.9,1),('Talk',37.3,.7,1),('Look',39.6,.7,1),('Talk',46.4,1,1),('Look',48.3,.8,1),('Talk',50.2,1,1),('Look',52.1,.8,1),('Shock',54.0,.6,1),('Talk',55.3,1.1,1),('Look',58.6,.9,1),('Hover',60.4,1.2,1),('Talk',61.2,1.3,1)]
    s.actor(NX,cl,t,at(p,y,.98),'nyx')
    s.lamp((4.7,1.7,2.3),'#ffc070',3.4*(.9+.1*S_(t*9)),7); s.lamp((1.6,3.2,4.6),'#cfe0ff',1.6,6); s.lamp((-1,-.2,11),'#7dffd0',4,8); s.lamp((5.5,.2,11),'#7dd0ff',4,8); (s.lamp((-3.6,2.2,-.6),'#ffd8a0',1.3,4) if c in 'bc' else 0); (s.lamp((1.2,2.9,3.4),'#ffd9b0',1.6,4) if c in 'fghkn' else 0)
    L=lit(((-4,5,-6),'#ffd8a8',.75),((5,8,9),'#b4c8ff',.95),((4,3,-3),'#ffb880',.35)) if c not in 'elm' else lit(((4,5,8),'#c8d8ff',1.25),((-5,4,4),'#8fa8ff',.5),((0,3,-6),'#ffc890',.7))
    if c in 'fk': L=lit(((-3,5,-5),'#ffe0b8',1.15),((5,8,9),'#b4c8ff',.9),((4,3,-3),'#ffb880',.4))
    s.render(L,amb('#7a80b8',.5,'#6a4a3a',.42),foc,ap,ext=7,ctr=(0,1.8,3),bg=sky(cm,t+90,moon=MOON,mr=.07),haze=('#2c3f92',.6,80)); s.dof()
    N=[]      # her half is purple and blue
    if t<14 or c=='a':
        for i in range(8):
            u=(t+4-i*.6)%4.8/4.8; q=np.array(p)+np.array((.3+.5*S_(i*2),.55+1.5*u,-.4)); N.append((uu(q+np.array((.25*S_(t*2+i),0,0))),.34 if t>8 else .55,['#c9a0ff','#8fb4ff'][i%2],10*S_(t+i),S_(math.pi*u)*.95*(1-sm(t,13.0,13.7))))
    if 13.7<t<15.6: N.append((uu(np.array(p)+np.array((.7,.55-.9*(t-13.7)**2,-.5))),.30,'#8a90c8',(t-13.7)*60,.7*(1-sm(t,14.4,15.4))))
    # his half is gold: the notes the player taps
    if 16.9<t<25:
        for i,(n,a) in enumerate(HUM):
            w=t-17.15-a
            if w<0: continue
            u=min(1,w/2.6); q=path(u,[(0,(.30,2.45,3.1)),(.45,(-.25+.16*i,2.95+.14*math.cos(i*1.7),3.5)),(1,(1.9+.35*S_(i*2.1),3.4+.3*math.cos(i*1.7),5.3))]); q=q+np.array((.12*S_(t*2+i),.10*S_(t*1.6+i*2),0)); N.append((uu(q),.36,'#ffd050',9*S_(t+i),min(1,w/.2)*(1-sm(w,3.4,4.6))))
    s.notes(N); f=s.f
    if c=='f' and t<22.5: f=f+0
    im=post2(f,t,fr,END,SUB,ex=1.2,fi=1.0,fo_=0) if t<FLY-.3 else post2(f+sm(t,FLY-.3,FLY)*1.4*hx('#ffe2b0'),t,fr,END,(),ex=1.2,fi=0,fo_=0)
    if 16.4<t<22.2: im=stars(im,t)
    return im
def stars(im,t):
    """what the player sees: the second half of their own lullaby, as stars to tap"""
    k=sm(t,16.4,17.0)*(1-sm(t,21.8,22.2)); I=Image.fromarray(im).convert('RGBA'); L=Image.new('RGBA',I.size); d=ImageDraw.Draw(L); P=[(120+i*(W-240)/(len(HUM)-1),H-205-(n-64)*15) for i,(n,_) in enumerate(HUM)]; d.line(P,fill=(255,255,255,int(70*k)),width=4)
    for (x,y),(n,a) in zip(P,HUM):
        w=t-17.15-a; h=max(0,1-w/.5) if w>=0 else 0; near=max(0,1+w/.8) if w<0 else 0; r=17+13*h; c=(255,214,90) if w>=0 else (255,255,255)
        if near>0: q=22+44*(1-near); d.ellipse((x-q,y-q,x+q,y+q),outline=(255,226,140,int(220*k*near)),width=4)
        for j in range(4): g=r+7+8*j; d.ellipse((x-g,y-g,x+g,y+g),fill=None,outline=(*c,int((60+130*h)*k/(j+1.2))),width=3)
        d.ellipse((x-r,y-r,x+r,y+r),fill=(*c,int((235 if w>=0 else 150)*k)))
    d.text((W/2,H-88),'Tap the rest of your song',font=FT(34),anchor='mm',fill=(255,255,255,int(235*k*(1-sm(t,19.5,20.2)))),stroke_width=2,stroke_fill=(10,14,24,int(160*k*(1-sm(t,19.5,20.2))))); return np.array(Image.alpha_composite(I,L).convert('RGB'))
def flight(t,fr):
    u=t-FLY; c='i' if t<67.4 else 'j'; m=lambda a,b,k:path(k,[(0,a),(1,b)]); z=-70+15.5*u; y=13.0+2.0*S_(u*.9)+3.0*sm(u,0,2.2); x=2.5*S_(u*.8); yw=90+9*math.cos(u*.8); ro=15*math.cos(u*.8); P0=np.array((x,y,z)); d=np.array((math.cos(u*.8)*.13,.02,1))
    if c=='i': k=u/3.8; cm=cam(P0+m((3.6,.0,6.2),(-2.8,1.2,5.0),k),P0+np.array((0,.55,0)),36,.012,fr); foc=6
    else: k=sm(u,3.8,6.4); cm=cam(P0+m((2.6,1.6,-6.5),(0,2.5,-7.6),k),P0+np.array((0,.9,3.5)),31,.014,fr); foc=8
    s=Shot(cm); s.put(FO); s.put(FO,Mx(RZ(180),(0,0,0))); M=at(P0,yw,1.35,-6*math.cos(u*.9)*1,ro); M=Mx((M[:3,:3]/1.35)@RX(0)*1.35,M[:3,3])
    s.actor(NX,[('Fly',0,1.1,1)],t,M,'nyx'); s.actor(FX_,[('RideW',FLY-1.6,1,0)],t,M@Mx(RZ(90),(-.30,0,-.42)))
    sun=(26,17,300); s.render(lit(((3,5,-4),'#ffe8c8',.95),((26,34,120),'#ffd090',1.35),((-6,5,-2),'#a8b8ff',.45)),amb('#a898c0',.62,'#6a7a50',.45),foc,.28,ext=7,ctr=P0,bg=sky(cm,t,top='#3a5ab8',mid='#e8a890',lo='#ffd8a0',moon=sun,mr=.075,mcol='#fff0b8',stars=0,cl=('#c87a8a','#ffe8c8'),clk=.85,cov=.52),haze=('#f0b088',.68,95,.95)); s.dof()
    xx,yy,zz=proj(cm,cm[:3]+nrm(uu(sun))*600)
    if zz>0: q=np.hypot(XX-xx,YY-yy); s.f+=(np.exp(-(q/(W*.55))**2)*.34)[...,None]*hx('#ffc070')
    q=np.random.default_rng(3); s.spark([(uu((q.uniform(-14,14),q.uniform(2,17),z-9+((q.uniform(0,40)-u*3)%40))),.05,.4+.4*S_(t*2+i)) for i in range(46)],'#ffe09a',(1,1,.85),.7);
    L=np.zeros((H,W),F); r=np.random.default_rng(fr); vx,vy,_=proj(cm,cm[:3]+cm[9:12]*50)
    for _ in range(26): a=r.uniform(0,6.28); r0=r.uniform(.4,.95)*H; cv2.line(L,(int(vx+math.cos(a)*r0),int(vy+S_(a)*r0)),(int(vx+math.cos(a)*r0*1.12),int(vy+S_(a)*r0*1.12)),float(r.uniform(.04,.13)),1,cv2.LINE_AA)
    s.f+=L[...,None]*hx('#fff0d0')+max(0,1-u/.7)*1.4*hx('#ffe2b0'); return post2(s.f,t,fr,END,[(64.6,66.7,'N:WOOOO-HOOOO!'),(68.8,72.3,"S:I'd love to tell you\nI was happy for them.")],ex=1.12,fi=0,fo_=.9,vig=.22)
if __name__=='__main__': main(frame,END,'p9')
