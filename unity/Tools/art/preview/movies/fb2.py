# The Forest Wakes, after the fight
from mv2 import *
import fa2 as fa
from fa2 import NX,FX_,owl,heart,hglow,dust,MOON
END=30.; END2=36.4; NEST=None; FREE=3.2
C=lambda t:[k for a,k in((0,'a'),(7.0,'b'),(14.2,'c'),(17.6,'d'),(24.2,'e')) if t>=a][-1]
SUB=[(7.9,10.2,'O:Forgive me. I was lonely.'),(10.6,13.4,'O:Somebody left it for me.\nI never saw who.'),(13.8,15.7,'O:The floor was wet.'),(16.2,18.3,'O:Another light fell\ntoward the Fire Realm...'),(18.5,20.3,'O:...and a dark ship followed it.'),(24.4,26.4,'N:One Heartglow! Four to go!'),(27.0,28.4,'N:Flex... I left the forest.'),(28.6,30.4,'N:I LEFT THE FOREST!'),(31.2,32.2,'F:You did.'),(33.0,35.6,'F:Not bad for your first day out.')]
def frame(fr): T=fr/FPS; t=T if T<7.6 else 7.6+(T-7.6)*.5 if T<20.4 else T-6.4; return lines2(old(t,fr),T,SUB)
def old(t,fr):
    c=C(t); m=lambda a,b,k:path(k,[(0,a),(1,b)]); wake=sm(t,FREE,FREE+3.0)
    if c=='a': k=sm(t,.8,6.6); cm=cam(m((-1.6,2.2,-17.2),(-7.5,6.5,-24),k),m((.2,5.0,-2),(0,6.4,0),k),29,.004+.10*math.exp(-abs(t-FREE)*3)*(t>FREE-.05),fr); foc,ap=15,.25
    if c=='b': k=(t-7)/7.2; cm=cam(m((-3.0,3.7,-13.6),(-2.2,4.4,-12.0),k),m((.2,7.9,-3),(.25,8.3,-3),k),32,.004,fr); foc,ap=10.6,.5
    if c=='c': k=(t-14.2)/3.4; cm=cam(m((-.4,1.6,-9.2),(-.9,1.7,-9.9),k),m((-1.9,2.0,-12.6),(-1.95,1.85,-12.5),k),38,.004,fr); foc,ap=3.4,1.
    if c=='d': k=(t-17.6)/6.6; cm=cam(m((1.2,2.0,-7.4),(.4,2.4,-7.0),k),m((-1.4,2.5,-12.2),(-1.2,2.9,-12.2),k),33,.005,fr); foc,ap=5.4,.7
    if c=='e': k=(t-24.2)/5.8; cm=cam(m((-2.6,2.6,-20.2),(-1.2,3.4,-19.6),k),m((-.6,3.8,-6),(-.3,6.2,8),k),30,.004,fr); foc,ap=path(k,[(0,(7.5,)),(1,(13,))])[0],.45
    s=Shot(cm); s.put(NEST); bow=10*sm(t,7.4,8.6)*(1-sm(t,12.2,13.4)); 
    owl(s,[('Cloak',0,.8,1),('Calm',2.2,1,1)],t,sm(t,FREE,FREE+1.6),bow,4 if c!='e' else 30,(.4,.05,-1.0) if c!='e' else (7.0,.05,-.5))
    fp=np.array((-1.9,.12,-12.4)); g=curve(t,[(0,fa.HGP),(1.6,fa.HGP),(FREE,(.3,7.8,-7.2)),(6.9,(.2,9.2,-7.6)),(7.0,(1.7,6.4,-7.0)),(12.5,(1.2,5.2,-8.2)),(14.2,(-.2,4.0,-10.2)),(15.4,(-1.35,2.75,-11.7)),(16.2,(-1.55,2.35,-11.62)),(17.6,(-1.55,2.35,-11.62)),(18.2,(-1.1,3.1,-11.6)),(24.2,(-1.0,3.2,-11.7)),(30,(-1.0,3.2,-11.7))]); kz=.62 if t<13 else .62-.44*sm(t,13.5,15.4)
    ride=t>=24.2; hx_=0
    if not ride:
        spin=sm(t,21.9,23.7)*360; np_=np.array((.7,2.35,-10.9)) if c in 'bc' else np.array((-.1,2.6,-11.6)); np_=np_+np.array((.12*S_(t*1.3),.10*S_(t*2.2)+.9*S_(math.pi*sm(t,21.9,23.7)),0)); NM=at(np_ if t>1.0 else np_,path(t,[(0,(20,)),(7,(20,)),(14.2,(200,)),(17.6,(70,)),(20.2,(62,)),(24,(66,))])[0]+spin,.80); s.actor(NX,[('Look',0,1,1),('Hover',4.0,1,1),('Look',14.0,1,1),('Talk',17.9,1.1,1),('Look',20.0,.6,1),('Shock',22.0,1,1),('Hover',23.4,1.2,1)],t,NM,'nyx')
        s.actor(FX_,[('Stand',0,1,1),('Shrug',12.0,1.0,0),('Stand',17.8,1,1)] if t<17.8 else [('Stand',0,1,1)],t if t<14 or t>17.8 else min(t,16.0) if 0 else t,at(fp,path(t,[(0,(8,)),(14,(8,)),(15,(38,)),(17.8,(70,)),(24,(70,))])[0],1.05))
    else:
        u=t-24.2; p=curve(t,[(24.2,(-2.2,2.5,-13.6)),(26.2,(-1.6,3.0,-11)),(28.2,(-1.0,4.6,-1)),(30,(-.4,7.0,13))]); NM=at(p,path(t,[(24.2,(75,)),(26.4,(86,)),(30,(90,))])[0],1.0,0,6*S_(t*1.6)); s.actor(NX,[('Hover',24,1,1),('Fly',26.2,1.1,1)],t,NM,'nyx'); s.actor(FX_,[('RideW',24.2-.2,.35,0)],t,NM@Mx(RZ(90),(-.30,0,-.42))); q=(NM@V3(.4,-.55,1.6,1))[:3]; g=(-q[0],q[2],-q[1]); kz=.17
    in_=sm(t,16.2,16.9); so=s.sockets(FX_,[sm(t,16.75,17.0),0,0,0,0],t,size=1.05)[0][0]; so=np.array((-so[0],so[2],-so[1])); g=np.array(g)*(1-in_)+so*in_; kz=(kz*(1-in_)+.04*in_)*(t<17.0)
    heart(s,g,kz,t,4.4 if t<7 else 1.5 if t<14.2 else .7)
    op=1; s.lamp((-.6,8,9.6),'#ff8a35',6,16); s.lamp((0,2.5,4),'#ffa050',4,10); warm=wake
    s.render(lit(((-7,9,-6),'#b4c6ff' if warm<.5 else '#ffe2c0',1.10+.25*warm),((7,6,3),'#c79bff',.75),((0,6,9),'#ff9a50',.45+.55*warm)),amb('#6a78c0',.55+.12*warm,'#5a4a58',.45),foc,ap,ext=11,ctr=(-.5,4,-5),bg=sky(cm,t,moon=MOON,mr=.10,cov=.48,top='#0c1238' if warm<.5 else '#1a1c5a',mid='#28409c' if warm<.5 else '#5a4aa8',lo='#8a8fe0' if warm<.5 else '#ffa890'),haze=('#2a3070' if warm<.5 else '#6a4a80',.45,70))
    # through the open doors: the Fire Realm
    n=cm[9:12]; dx=(XX+.5-W/2)/s.fo; dy=-(YY+.5-H/2)/s.fo; v=[n[j]+cm[3+j]*dx+cm[6+j]*dy for j in range(3)]; z=(-11.5-cm[1])/np.where(np.abs(v[1])<1e-5,1e-5,v[1]); X_=-(cm[0]+v[0]*z); Y_=cm[2]+v[2]*z; ins=((np.abs(X_)<8.2)&(Y_>-.6)&(z>0)&(((X_/8.0)**2+(np.maximum(0,Y_-6.5)/9.5)**2)<1)&(s.ds>z-.4)).astype(F); hole=cv2.GaussianBlur(ins,(0,0),1.)[...,None]
    if hole.max()>0:
        y=np.clip(Y_/16,0,1)[...,None]; o=np.where(y<.35,hx('#ffd98a')+(hx('#ff8a30')-hx('#ffd98a'))*(y/.35),hx('#ff8a30')+(hx('#5a1230')-hx('#ff8a30'))*np.clip((y-.35)/.6,0,1)); nz=lambda f,a:a*(np.sin(X_*f+a*9)+.6*np.sin(X_*f*2.3+2)+.4*np.sin(X_*f*5.1+1))
        mt=np.clip((11.2-np.abs(X_+.6)*2.0+nz(1.6,.16)-Y_)/.06,0,1)*(Y_<9.8+.1*np.sin(X_*8)); o=o*(1-mt[...,None])+hx('#7a2230')*.95*mt[...,None]; cx=-.6+.55*np.sin((9.7-Y_)*1.55)*np.clip((9.7-Y_)/2,0,1); lv=np.clip((.10+.066*np.clip(9.7-Y_,0,12)-np.abs(X_-cx))/.05,0,1)*mt; o=o*(1-lv[...,None])+hx('#ffae3a')*(2.0+.3*S_(t*2))*lv[...,None]
        for b,cr,co in((3.3,.7,'#4c1622'),(1.5,.5,'#260b16')): q=np.clip((b+nz(.8,cr*.5)+np.abs(X_)*.22-Y_)/.06,0,1)[...,None]; o=o*(1-q)+hx(co)*.95*q
        s.f=s.f*(1-hole)+o*hole*.95
    s.dof(); (s.drawsockets(1.1,.07) if t>16.7 else 0); (s.shine(uu(so),.9,HC[0],1.4*max(0,1-abs(t-16.95)/.3),400,False) if 16.6<t<17.3 else 0); hglow(s,g,2.4*kz/.62*(1 if t<7 else .62),.7 if t<7 else .42,t); dust(s,t,'#8fff9a' if t<20 else '#ffd070',60); q=np.random.default_rng(6); s.spark([(uu((q.uniform(-7,7)+.5*S_(t+i),(q.uniform(0,14)+t*.9*q.uniform(.5,1.2))%14,q.uniform(-6,9))),.05,.7) for i in range(34)],'#ff8a30',(1,.85,.5),.8*wake)
    if FREE-.02<=t<FREE+1.4:
        w=t-FREE; q=np.random.default_rng(9); p0=uu((.3,7.8,-7.2)); s.spark([(p0+nrm(d)*(1-math.exp(-w*2.4))*r,.09,1-w/1.4) for d,r in zip(q.normal(0,1,(90,3)),q.uniform(2,8,90))],'#6dff8c',(1,1,.85)); s.f+=max(0,1-w/.35)*.9*hx('#d8ffc0'); x,y,_=proj(cm,p0); dd=np.hypot(XX-x,YY-y); s.f+=np.exp(-((dd-60-w*900)/(16+w*40))**2)[...,None]*hx('#c0ffb0')*math.exp(-w*2.2)
    f=s.f
    if t<FREE+3:      # the colour comes back, spreading out from the light
        lum=f@V3(.3,.55,.15); gy=f*.18+lum[...,None]*V3(.78,.9,1.12)*.82*.85; x,y,_=proj(cm,uu(g)); R=max(0,t-FREE)*620; q=np.clip((np.hypot(XX-x,YY-y)-R)/150,0,1)[...,None] if t>FREE else np.clip((np.hypot(XX-x,YY-y)-90)/200,0,1)[...,None]; f=f*(1-q)+gy*q+np.exp(-((np.hypot(XX-x,YY-y)-R-60)/70)**2)[...,None]*hx('#8fffa0')*.35*(t>FREE)
    return post(f,t,fr,END,(),ex=1.28,fi=.7,fo_=1.0)
if __name__=='__main__': NEST=place('nest_open',2.); main(frame,END2,'fb2')
