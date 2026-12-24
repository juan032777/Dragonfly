# 9. The Voice in the Water, then one year through Flex's window
from mv import *
END=31.5; YR=16.6; NX=nyx(); SI=siren(); FALL=place('falls',1.6); ROOM=place('room',1.2,.62,keep=lambda c:~((np.hypot(-c[:,0]-.55,c[:,2]-3.25)<1.10)&(-c[:,1]>3.8)&(-c[:,1]<4.10))); FX_=flex(); EL,GR,SP,TR=[folk(k) for k in('Elder','Granny','Sprout','Trickster')]
WD=sph('#6e4426',0,.1,8,5); MOON=(-40,92,300); PAD=(-1.75,.07,-7.9)
def box(c,sz,col):
    P=[];N=[]
    for ax in range(3):
        for sg in(-1,1):
            n=np.zeros(3); n[ax]=sg; a,b=[k for k in range(3) if k!=ax]; q=[]
            for u,v in((-1,-1),(1,-1),(1,1),(-1,1)): p=np.zeros(3); p[ax]=sg*.5; p[a]=u*.5; p[b]=v*.5; q.append(p)
            P+=[[q[0],q[1],q[2]],[q[0],q[2],q[3]]]; N+=[[n]*3]*2
    return np.array(P,F)*V3(*sz)+V3(*c),np.array(N,F),np.full(12,reg([[*hx(col),0,0,0,.12,0]]))
BARS=[box((-.55,-3.93,3.25),(.09,.08,2.3),'#6e4426'),box((-.55,-3.93,3.25),(2.3,.08,.09),'#6e4426')]; PANE=box((-.55,-4.03,3.25),(2.3,.04,2.3),'#101020')
C=lambda t:[k for a,k in((0,'a'),(5.0,'b'),(9.6,'c'),(12.8,'d'),(YR,'e')) if t>=a][-1]
def frame(fr):
    t=fr/FPS; c=C(t); m=lambda a,b,k:path(k,[(0,a),(1,b)])
    if c=='e': return year(t,fr)
    if c=='a': k=sm(t,0,5); cm=cam(m((-5.6,4.2,-19),(-1.0,2.6,-15),k),m((0,6.4,0),(-.4,2.6,-4),k),27,.004,fr); foc,ap=9,.4
    if c=='b': k=(t-5)/4.6; cm=cam(m((-3.2,1.4,-11.4),(-2.4,1.5,-11.0),k),m((.35,1.65,-6.4),(.5,1.9,-6.3),k),34,.004,fr); foc,ap=5.4,.9
    if c=='c': k=(t-9.6)/3.2; cm=cam(m((-.5,1.35,-10.2),(-.75,1.25,-9.8),k),m((-1.6,.95,-7.9),(-1.65,.92,-7.9),k),44,.003,fr); foc,ap=2.2,1.1
    if c=='d': k=(t-12.8)/3.8; cm=cam(m((1.1,1.9,-12.4),(1.4,3.0,-15.4),k),m((0,1.5,-6.6),(.2,2.6,-4),k),32,.004,fr); foc,ap=6,.6
    s=Shot(cm); s.put(FALL); o_,n_=SI.look['']; e_=SI.mat('','eye'); ke=s.CW[e_].copy(); s.CW[o_:o_+n_,:3]*=.20; s.CW[o_:o_+n_,3:6]*=.5; s.CW[e_,:3]=ke[:3]*.5; s.CW[e_,3:6]=hx('#ffc94a')*.30; doz=sm(t,11.0,12.6)
    bp=curve(t,[(0,(-7.5,3.8,-3.5)),(1.6,(-4.6,3.0,-6)),(3.0,(-2.6,2.2,-7.4)),(4.0,(-1.8,.95,-7.8)),(4.4,(-1.75,.72,-7.8)),(5.0,(-1.75,.66,-7.75)),(17,(-1.75,.62,-7.75))]); bp[1]-=.16*doz
    s.actor(NX,[('Fly',0,1.3,1),('Sad',4.1,1,1),('Look',5.6,1,1),('Hover',8.2,.8,1),('Doze',11.0,.7,1)],t,at(bp,path(t,[(0,(200,)),(3.8,(190,)),(4.6,(170,)),(5.8,(150,)),(9.6,(150,)),(9.7,(175,)),(17,(178,))])[0],.55,0,S_(t*8)*14*(1-sm(t,3.6,4.3))),'nyx')
    rs=sm(t,3.4,6.6); sx=(1.55,-3.3+2.88*rs,-6.2) if t<12.8 else (1.55,-.42,-6.2); M=at(sx,path(t,[(3,(150,)),(6.2,(170,)),(7.6,(226,)),(17,(222,))])[0],1.55); s.actor(SI,[('Idle',0,1,1),('Sing',7.0,.85,1)],t,M)
    s.lamp((-1.75,1.5,-8.7),'#ffcf80',.9,3); s.lamp((0,3,1),'#8fe8ff',5,12); s.lamp((2.6,3.6,-4.4),'#7fe6ff',2.8,6); s.lamp((-8.6,1.2,-7),'#7dffd0',3,7); s.lamp((8.8,1.2,-7),'#7dd0ff',3,7)
    s.render(lit(((3,9,8),'#b8e8ff',1.25),((-6,7,-8),'#aebfff',.55),((6,3,-4),'#7fd8ff',.35)),amb('#5a78c8',.46,'#2a5a70',.40),foc,ap,ext=8,ctr=(0,1.5,-6.5),bg=sky(cm,t+60,moon=MOON,mid='#2a4aa0'),haze=('#2a4a92',.6,60)); s.dof()
    q=np.random.default_rng(5); r=np.random.default_rng(fr); s.lines([(uu((x*.95,h,2.4-.5*S_(x*2))),uu((x*.95,h-1.4,2.35-.5*S_(x*2))),.045,b) for x,h,b in((q.uniform(-3.5,3.5),(q.uniform(0,20)-t*13*q.uniform(.8,1.2))%20,q.uniform(.15,.6)) for _ in range(90))],'#7fd8ff',(.9,1,1),.75)
    s.spark([(uu((q.uniform(-5,5)+.3*S_(t+i),q.uniform(.1,2.4)*((t*.4+q.random())%1),q.uniform(.6,2.6))),.11,.22) for i in range(46)],'#a8e8ff',(1,1,1),.5)
    def ring(x,z,R,b): 
        P=[uu((x+math.cos(a)*R,.04,z+S_(a)*R*.9)) for a in np.linspace(0,6.2832,41)]; return [(a,e,.035,b) for a,e in zip(P,P[1:])]
    sg=[]
    for x,z,t0 in((1.45,-6.3,3.6),(-1.75,-7.9,4.3)):
        for k in range(8):
            u=t-t0-k*1.3
            if 0<u<3: sg+=ring(x,z,.7+u*1.1,(1-u/3)*.55)
    if sg: s.lines(sg,'#7fe0ff',(.9,1,1),.8)
    if 7.4<t<16.6:
        N=[]
        for i in range(12):
            T=5.2; u=(t-7.4-i*.55)
            if u<0: continue
            u=(u%T)/T; p=curve(u,[(0,(.95,3.05,-6.5)),(.35,(.1,3.3,-7.0)),(.7,(-.9,2.4,-7.4)),(1,(-1.65,1.1,-7.8))]); N.append((uu((p[0]+.12*S_(t*2+i),p[1]+.16*S_(t*1.7+i*2),p[2])),.30,['#8ff0ff','#ffe08a','#c9a0ff'][i%3],10*S_(t+i),S_(math.pi*min(1,u))*.95))
        s.notes(N)
    q=np.random.default_rng(9); s.spark([(uu((q.uniform(-8,8)+S_(t*.5+i),q.uniform(.4,5)+.5*S_(t*.7+i*2),q.uniform(-13,-3))),.03,.35+.6*max(0,S_(t*1.7+i*1.9))) for i in range(34)],'#8ffff0',(.9,1,1),.8)
    s.shine(uu((-1.75,.95,-7.7)),.8,'#ffc860',.20,200,False); return post(s.f,t,fr,END,ex=1.22,fi=.9,fo_=0) if t<YR-.45 else post(s.f*(1-sm(t,YR-.45,YR-.05)),t,fr,END,ex=1.22,fi=0,fo_=0)
SE=[dict(sky=('#8fd0ff','#e8f6d0'),leaf='#4fae58',far='#3f8a5a',key='#fff0d0',kk=1.1,fill='#c8f0d0',amb='#b8a890',p='#ffb8d8'),dict(sky=('#4fb4ff','#ffe9a0'),leaf='#2f9a3f',far='#2f7a4a',key='#ffe2a0',kk=1.55,fill='#ffd890',amb='#c8ac80',p='#fff4a0'),dict(sky=('#d88a5a','#ffc070'),leaf='#e07a2a',far='#8a5a3a',key='#ffb060',kk=1.15,fill='#d08a70',amb='#a88468',p='#ff9a3a'),dict(sky=('#3a4a78','#9ab0d8'),leaf='#dfe8f8',far='#5a6a98',key='#b8ccff',kk=.75,fill='#8aa4e8',amb='#7a86b8',p='#ffffff'),dict(sky=('#5a2a58','#e87a6a'),leaf='#5a7a4a',far='#4a3a58',key='#ffb8a0',kk=.95,fill='#e08a90',amb='#9a8490',p='#ffb8d8')]
def year(t,fr):
    u=(t-YR); T=2.95; i=min(4,int(u/T)); f=u-i*T; k=sm(f,T-.7,T) if i<4 else 0; A_,B_=SE[i],SE[min(4,i+1)]; mc=lambda a,b:hx(a)*(1-k)+hx(b)*k; hexmix=lambda key:'#%02x%02x%02x'%tuple(int(round((v**(1/2.4)*1.055-.055)*255)) if v>0 else 0 for v in np.clip(mc(A_[key],B_[key]),0,1)); kk=A_['kk']*(1-k)+B_['kk']*k
    g=u/(END-YR); cm=cam(path(g,[(0,(-.2,3.15,-7.4)),(1,(.15,3.05,-3.6))]),path(g,[(0,(-.35,1.95,1)),(1,(-.15,2.25,1))]),32,.003,fr); s=Shot(cm); s.put(ROOM); [s.put(b) for b in BARS]
    s.actor(FX_,'Bed',t*.8,at((.25,1.12,.9),90,1.12,-80)); e=FX_.mat('','eye'); s.CW[e,3:6]*=.02; s.CW[e,:3]*=.25
    vis=lambda a,b:sm(u,a,a+.5)*(1-sm(u,b,b+.5))
    def who(ac,clip,p0,p1,yw,kz,a,b,look=''):      # comes in, stays, goes
        w=vis(a,b)
        if w>.02: p=path(w,[(0,p0),(1,p1)]); s.actor(ac,clip,t,at((p[0],abs(S_(w*9))*.06*(w<.98),p[2]),yw,kz))
    who(EL,'Talk',(-7.2,0,-.6),(-3.35,0,1.5),130,1.7,-.6,2.6); who(TR,'Idle',(6.5,0,-1),(2.75,0,1.0),240,1.75,-.6,2.2); who(SP,'Idle',(-5.6,0,-3.6),(-2.4,0,-1.1),150,1.75,2.9,5.4); who(GR,'Idle',(6.4,0,-2.6),(1.55,0,-1.1),205,1.7,5.7,8.4); who(EL,'Idle',(-7.2,0,-.6),(-3.35,0,1.4),130,1.7,8.6,11.6); who(GR,'Idle',(6.4,0,-2.6),(1.9,0,-.9),210,1.7,8.9,11.5); who(SP,'Idle',(-5.6,0,-3.6),(-2.5,0,-1.0),160,1.75,8.8,11.4)
    fl=.85+.1*S_(t*9)+.05*S_(t*23); s.lamp((-4.6,1.7,-.3),'#ffc070',3.4*fl*(1.3-.35*kk),6); s.lamp((.5,3.2,2.6),hexmix('sky'  ) if 0 else hexmix('fill'),2.6*kk,6)
    s.render(lit(((1.2,5,7),hexmix('key'),kk*.9),((-5,5,-6),'#ffd8a8',.50),((5,3,-4),hexmix('fill'),.30)),amb(hexmix('amb'),.55,'#6a4a38',.45),7.2-2.8*g,.5,ext=7,ctr=(0,1.5,.6))
    # what's outside: painted on the window, in metres round its middle
    n=cm[9:12]; fo=s.fo; dx=(XX+.5-W/2)/fo; dy=-(YY+.5-H/2)/fo; v=[n[j]+cm[3+j]*dx+cm[6+j]*dy for j in range(3)]; z=(-4.0-cm[1])/v[1]; X_=-(cm[0]+v[0]*z)-.55; Y_=cm[2]+v[2]*z-3.25; R2=np.hypot(X_,Y_); hole=((R2<1.12)&(s.ds>z*1-.10)&(z>0)).astype(F); hole=cv2.GaussianBlur(hole,(0,0),.7)*(R2<1.16)
    y=np.clip((Y_+1.1)/2.2,0,1)[...,None]; o=mc(A_['sky'][1],B_['sky'][1])*(1-y)+mc(A_['sky'][0],B_['sky'][0])*y
    sw=S_(t*.9)*.02; o=np.where((Y_<-.35+.09*np.sin(X_*7)+.05*np.sin(X_*17))[...,None],mc(A_['far'],B_['far']),o)
    leaf=mc(A_['leaf'],B_['leaf']); bare=(1-k)*(i==3)+k*(i==2)
    for cx,cy,r in((-.72,.52,.42),(-.38,.80,.34),(-.95,.10,.36),(.86,.66,.30),(1.0,.28,.30)): d=np.hypot(X_-cx-sw*(1+cy),(Y_-cy)*1.12)+.035*np.sin(np.arctan2(Y_-cy,X_-cx)*7+cx*9); q=np.clip((r*(1-.35*bare)-d)/.02,0,1)[...,None]*(1-.55*bare); o=o*(1-q)+leaf*(.72+.45*np.clip((Y_-cy)/r*.5+.5,0,1))[...,None]*q
    for x0,w,x1 in((-.74,.10,-.55),(.95,.07,.86)): d=np.abs(X_-(x0+(x1-x0)*np.clip((Y_+1)/2,0,1))); q=(np.clip((w*(1.1-.5*np.clip((Y_+1)/2,0,1))-d)/.015,0,1)*(Y_<.75))[...,None]; o=o*(1-q)+hx('#3a2418')*q
    if i==0: q=np.random.default_rng(1); [o.__iadd__(np.exp(-(((X_-.25-.10*S_(t+j)*j*.3)/(.10+.05*j))**2+((Y_+.30-.22*j)/.12)**2))[...,None]*hx('#5a4a58')*-.16*(1-k)) for j in range(5)]
    # ships land in winter, and stay
    ws=((u-2.4*T)/1.6); 
    if ws>0:
        for j,(sx,sy,sz) in enumerate(((.30,.42,.30),(-.18,.78,.18),(.62,.80,.15))):
            yy=sy+1.5*(1-sm(ws,j*.35,1+j*.35)); d=((X_-sx)/sz)**2+((Y_-yy)/(sz*.24))**2; q=np.clip((1-d)*6,0,1)[...,None]; dm=np.clip((1-((X_-sx)/(sz*.42))**2-((Y_-yy-sz*.16)/(sz*.26))**2)*6,0,1)[...,None]; o=o*(1-dm)+hx('#2a3448')*dm; o=o*(1-q)+hx('#4a5670')*q
            for l in range(5): lx=sx+(l-2)*sz*.36; o=o+np.exp(-((X_-lx)**2+(Y_-yy+sz*.05)**2)/(sz*.05)**2)[...,None]*hx('#7dff4a')*1.2
            bm=np.clip(1-np.abs(X_-sx)/(sz*(.25+.5*np.clip((yy-Y_)/1.2,0,1))),0,1)*(Y_<yy)*np.clip(1-(yy-Y_)/1.6,0,1); o=o+bm[...,None]*hx('#6fff3a')*.35
    if i==4 or (i==3 and k>0): o=o+hx('#ff3a28')*.10*(1 if i==4 else k)
    P_=np.random.default_rng(4); L=np.zeros((H,W),F); dens=[26,16,30,60,20][i]
    for j in range(dens):
        fx_,fs=P_.uniform(-1.1,1.1),P_.uniform(.25,.6)*(1 if i!=1 else -.12); px=fx_+.12*S_(t*1.7+j); py=1.1-((P_.uniform(0,2.2)+t*fs)%2.2); x,y_,zz=proj(cm,uu((px+.55,py+3.25,4.0)))
        if math.hypot(px,py)<1.1: cv2.circle(L,(int(x*16),int(y_*16)),int(max(1.3,fo/zz*(.024 if i!=1 else .013))*16),.95,-1,cv2.LINE_AA,4)
    o=o*(1-L[...,None])+mc(A_['p'],B_['p'])*L[...,None]*1.1; s.f=s.f*(1-hole[...,None])+o*hole[...,None]*(1.0 if i!=3 else .95)
    s.dof(); s.shine(uu((.55,3.25,3.6)),1.7,hexmix('fill'),.16*kk,500,False); s.shine(uu((-4.75,1.4,.6)),.8,'#ffb050',.45*fl,300,False)
    # light falls through the window into the dusty room
    q=np.random.default_rng(6); s.spark([(uu((q.uniform(-2.4,2.2)+.2*S_(t*.4+j),q.uniform(.6,3.6)+.15*S_(t*.6+j*2),q.uniform(-1.5,3))),.016,.25+.35*S_(t+j)**2) for j in range(26)],'#ffe8b0',(1,.95,.8),.5*kk)
    f=s.f*(sm(u,0,.6) if u<.6 else 1); return post(f,t,fr,END,ex=1.18,fi=0,fo_=.9)
if __name__=='__main__': main(frame,END,'f9')
