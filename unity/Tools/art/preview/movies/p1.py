# 1. The Ambush
from stream import *; import stream as SR
END=41.6; FX3=Act('flex3').dye('',FLC,FLG,FLS); FX2=flex(); MOON=(46,84,300)
SUB=[(1.,3.6,'S:You want to know how it started?'),(4.0,6.1,'S:...All right. Come closer.'),(6.7,8.5,'S:There were five lights.'),(8.7,10.7,'S:One for everything that grows.'),(10.9,12.3,'S:One for fire.'),(12.5,15.5,'S:One for the tide, one for the wind,\nand one for the stars.'),(16.0,19.4,'S:Take them away,\nand the world forgets how to live.'),(20.4,23.3,'S:So somebody had to keep them safe.\nThat was him.'),(23.6,26.0,'S:He carried them right over his heart.'),(26.8,29.2,"F:Almost there. I've got you."),(29.8,33.2,"S:He was moving them that night.\nNobody knew which way he'd go."),(35.0,36.9,'S:...Almost nobody.')]
C=lambda t:[k for a,k in((0,'a'),(6.3,'b'),(20,'c'),(26.2,'d'),(29.4,'e'),(33.6,'f'),(37.1,'g')) if t>=a][-1]
ON=[8.8,11.0,12.7,13.8,14.7]; pent=lambda i:(lambda a:(math.cos(a),math.sin(a)))(math.pi/2+i/5*math.tau)
class Bare(Shot):
    def __init__(s,cm,f): Shot.__init__(s,cm); s.f=f; s.ds=np.full((H,W),1e7,F); s.fo=cm[12]/SS
def frame(fr):
    t=fr/FPS; c=C(t); m=lambda a,b,k:path(k,[(0,a),(1,b)])
    if c=='a':
        cm=cam((0,1.5-.4*sm(t,3.6,6.3),-3.2),(0,0,0),34,.0,fr); y=np.clip((YY/H-.15),0,1)[...,None]; f=(hx('#050a1c')*(1-y)+hx('#0c1f3c')*y)*sm(t,.2,2.5); f=np.array(f*np.ones((H,W,3),F)); q=np.random.default_rng(4); s=Bare(cm,f)
        for _ in range(60): x,z,b=q.uniform(-2.4,2.4),q.uniform(-1.6,6),q.random(); X_,Y_,_z=proj(cm,uu((x,0,z))); w=.5+.5*S_(t*2.2+b*30+x*3); L=(2+6*b)*w; cv2.line(s.f,(int(X_-L),int(Y_)),(int(X_+L),int(Y_)),i3(hx('#9fc4ff')*(.10+.35*b*w)*sm(t,.5,3)),1,cv2.LINE_AA)
        SR.rings(s,0,0,.6,t,6,1.1,1.,.55,0.); return post2(s.f,t,fr,END,SUB,ex=1.15,fi=0,fo_=0)
    if c=='b':
        u=t-6.3; cm=cam((0,0,-6),(0,0,0),30,0,fr); f=sky(cm,t,top='#04061a',mid='#0a1236',lo='#18204c',clk=.25,stars=150)*sm(u,0,.6)*.8; s=Bare(cm,f); g=sm(t,16.3,17.8)*(1-sm(t,19.35,19.75)); z=1-.28*sm(t,19.3,20.0); rt=.0
        for i in range(5):
            x,y=pent(i); k=sm(t,ON[i],ON[i]+.5); p=sm(u,.2+i*.16,1.0+i*.16)
            if p<=0: continue
            s.orb((x*.98*z,y*.98*z+.12+.04*S_(t*1.3+i),0),.33*p*z*(1+.25*math.exp(-((t-ON[i]-.18)/.16)**2)),i,t,None if g<.5 else 0,max(.0,k*(1-g)),.8*(1+1.2*math.exp(-abs(t-ON[i]-.2)*4)),fl=k>.5 and g<.3,world=False)
        if g>0: s.f=s.f*(1-.55*g)
        return post2(s.f,t,fr,END,SUB,ex=1.1,fi=0,fo_=0)
    X=lambda t:-4.6+.92*(t-20.); w=t<26.2
    if c=='c': x=X(t); k=sm(t,20,26.2); cm=cam((x+1.0-.25*k,1.92+.10*k,-13.3-1.35-1.0*k),(x+.10,1.74+.06*k,-13.3),36,.006,fr); foc,ap=path(k,[(0,(1.45,)),(1,(2.4,))])[0],.8
    if c=='d': k=(t-26.2)/3.2; cm=cam(m((2.95,1.55,-15.2),(2.65,1.75,-14.9),k),m((1.1,2.0,-13.3),(1.1,2.05,-13.3),k),38,.004,fr); foc,ap=2.4,.9
    if c=='e': k=(t-29.4)/4.2; cm=cam(m((2.6,2.2,-23.0),(3.6,2.5,-22.6),k),m((1.4,2.8,-10),(2.6,2.8,-10),k),29,.004,fr); foc,ap=10,.3
    if c=='f': k=(t-33.6)/3.5; cm=cam(m((-.2,.75,-9.2+2.2),(-.1,.85,-6.6),k),m((1.6,.75,-13.3),(2.0,.8,-13.3),k),30,.004,fr); foc,ap=path(sm(t,33.8,35.0),[(0,(6.5,)),(1,(2.9,))])[0],1.0
    if c=='g': k=sm(t,37.1,40.4); cm=cam(m((4.4,.75,-16.6),(4.2,.6,-16.0),k),m((3.6,2.0,-13.3),(3.6,1.75,-13.3),k),32,.004+.03*sm(t,38.6,40),fr); foc,ap=3.4,.6
    s=Shot(cm); SR.stream(s,c=='f'); by=.03
    if c=='c': s.actor(FX3,'Walk',t*1.0,at((X(t),by,-13.3),118,1.25)); a=FX3
    if c=='d': s.actor(FX3,[('Guard',26.2,.42,0)],t,at((1.1,by,-13.3),145,1.25)); a=FX3
    if c in 'ef': x=1.1+.95*(t-29.2) if c=='e' else .6+.75*(t-33.6); s.actor(FX3,'Walk',t,at((x,by,-13.3),96,1.25)); a=FX3
    if c=='g': s.actor(FX3,[('Guard',37.1-1.4,1.0,0)],t,at((3.6,by,-13.3),165,1.25)); a=FX3
    hot=sm(t,38.0,39.0) if c=='g' else 0; b=beat(t,1.5 if c!='g' else .75); s.sockets(a,[1]*5,t,size=1.25,b=b)
    s.lamp((X(t)-1.5 if c in 'cd' else 1.,1.2,-15.6),'#ffcf98',1.1,5); s.lamp((-6.6,1.2,-4),'#7dffd0',3,7); s.lamp((6.4,1.2,-4),'#7dd0ff',3,7)
    if hot: s.lamp((3.6,6.5,-13.6),'#eafff0',9*hot,9)
    L=lit(((3,9,8),'#b8e8ff',1.25),((-6,7,-8),'#aebfff',.60),((6,3,-4),'#7fd8ff',.35)) if not hot else lit(((3,9,8),'#b8e8ff',1.25*(1-hot)),((.4,10,-1.5),'#f2fff4',.6+2.2*hot),((6,3,-4),'#7fd8ff',.35))
    s.render(L,amb('#5a78c8',.46+.25*hot,'#2a5a70',.40+.2*hot),foc,ap,ext=7,ctr=(X(t) if c=='c' else 2.5,1.5,-12.5),bg=sky(cm,t+20,moon=MOON),haze=('#2c3f92',.7,70)); s.dof(); s.drawsockets(.35 if c!='e' else .8)
    SR.glints(s,t)
    if c=='f': rings(s,.15,-8.8,34.2,t,5,.42,1.,.75)
    if c=='e': rings(s,.2,-9.2,31.6,t,3,.6,.7,.7)
    q=np.random.default_rng(9); s.spark([(uu((q.uniform(-8,8)+S_(t*.5+i),q.uniform(.4,5)+.5*S_(t*.7+i*2),q.uniform(-15,-3))),.03,.35+.6*max(0,S_(t*1.7+i*1.9))) for i in range(34)],'#8ffff0',(.9,1,1),.8*(1-hot))
    if hot:      # the light from the ship: a cone from above, dust rushing up
        x0,y0,_=proj(cm,uu((3.6,0,-13.3))); x1,y1,_=proj(cm,uu((3.6,14,-13.3))); w0=s.fo/3.6*1.9; u=np.clip((y0-YY)/max(1,y0-y1),0,1.4); wd=w0*(1-.55*np.clip(u,0,1)); cone=np.clip(1.25-np.abs(XX-(x0+(x1-x0)*u))/wd,0,1)**1.3*(YY<y0+30); s.f+=cone[...,None]*hx('#d8ffe4')*(.42*hot+.8*sm(t,39.6,40.5)); q=np.random.default_rng(2); s.spark([(uu((3.6+q.uniform(-1.5,1.5),((q.uniform(0,6)+t*q.uniform(1.5,4))%6),-13.3+q.uniform(-1,1))),.03,.8) for _ in range(46)],'#c8ffd8',(1,1,1),hot)
    f=s.f
    if t>40.1: f=f+sm(t,40.1,40.55)*3*V3(1,1,1)*(1 if t<40.8 else 0)
    if t>=40.8: f=f*0+V3(1,1,1)*3*(1-sm(t,40.8,41.0))
    return post2(f,t,fr,END,SUB,ex=1.22,fi=0,fo_=0)
if __name__=='__main__': main(frame,END,'p1')
