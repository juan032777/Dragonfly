# 2. The Lullaby
from mv2 import *
from f1 import FO,SHIPM,MOMP,tune,MOON
END=31.4; NX,BB=nyxes(); E0=(1.75,.75,-1.0); KP=[((-2.05,1.30,-2.1),156),((-.45,1.36,-2.75),172),((-3.15,1.42,-.9),142)]; H1,H2=20.7,21.7
SUB=[(.7,3.3,'S:Down in the forest, they had no idea.'),(3.6,6.9,'S:It was spring, and a mother\nwas singing to her eggs.'),(7.2,10.1,'S:The song tells the little ones\nwhich way is out.'),(10.7,13.1,"B:Mama, that one's not coming out."),(13.6,15.6,"M:She's just taking her time."),(16.0,17.7,"B:What if she can't?"),(18.1,20.3,"M:Then we'll sing a little louder."),(22.5,23.6,'M:Oh! There you are.'),(23.8,25.3,'M:Hello, you.'),(26.2,29.4,"S:I always want to stop there.\nIt's the happy part.")]
C=lambda t:[k for a,k in((0,'a'),(5.4,'b'),(10.4,'c'),(13.3,'d'),(15.8,'k'),(17.9,'D'),(21.5,'f'),(25.6,'e')) if t>=a][-1]
ROCK=(14.4,16.6,18.6,19.6,20.2,20.65,21.6)
def rock(t): return sum(math.exp(-(t-a)*2.6)*S_((t-a)*13)*9 for a in ROCK if t>a)
def family(s,t):
    lean=sm(t,13.4,14.4)*(1-sm(t,25.7,26.6)); p=path(t,[(13.4,MOMP),(14.6,(-.45,2.95,-.25)),(21.6,(-.45,2.95,-.25)),(22.6,(.10,2.72,-.55)),(25.6,(.10,2.72,-.55)),(26.6,MOMP)])
    s.actor(NX,[('Sing',0,1,1),('Look',10.6,.8,1),('Talk',13.5,1,1),('Look',15.7,.7,1),('Talk',17.9,.9,1),('Sing',19.8,1.15,1),('Shock',21.75,1,1),('Talk',22.4,1.,1),('Sing',25.5,1,1)],t,at(p,163+38*lean,1.75,5*lean),'mom')
    for i,(q,y) in enumerate(KP): fl=sm(t,10.2+i*.2,11+i*.2); s.actor(BB,[('Hover',-i*1.3,1.1,1),('Talk' if i==1 else 'Look',10.5,1,1),('Look' if i!=1 else 'Talk',15.8,1,1),('Hover',18.2,1.1,1),('Shock',21.8+i*.1,1,1),('Hover',23.2,1.2,1)],t,at((q[0]+.1*S_(t*1.1+i*2),q[1]+.08*S_(t*2.2+i),q[2]),y+(-14*fl if i!=1 else (55*fl*(1-sm(t,17.7,18.3)))),.42),'kid%d'%i)
    ME=at(E0,0,1.12,rock(t)*.5,rock(t)); egg(s,ME,[t-H1,t-H2,-1])
    if t>H1: inegg(s,BB,[('Look',H1-.4,.8,1),('Shock',H2+.05,1,1),('Look',H2+1.0,.9,1),('Hover',24.0,1,1)],t,ME,out=-.09+.07*sm(t,H2,H2+.5),wid=.20+.09*sm(t,H2,H2+.2))
def frame(fr):
    t=fr/FPS; c=C(t); m=lambda a,b,k:path(k,[(0,a),(1,b)])
    if c=='a': k=sm(t,.3,5.4); cm=cam(m((4,24,-25),(2.6,7.2,-17),k),m((-9,42,60),(.0,4.6,0),k),30,.006,fr); foc,ap=18,.25
    if c=='b': k=(t-5.4)/5.; cm=cam(m((1.7,3.9,-7.2),(.55,3.85,-6.2),k),m((-1.0,3.55,.2),(-1.15,3.55,.3),k),38,.006,fr); foc,ap=6.6,.9
    if c=='c': k=(t-10.4)/2.9; cm=cam(m((1.0,1.75,-5.6),(.6,1.7,-5.3),k),m((-1.0,1.5,-2.4),(-.9,1.52,-2.4),k),36,.005,fr); foc,ap=3.4,.9
    if c in 'dD': k=(t-13.3)/8.2; cm=cam(m((3.3,1.75,-6.6),(2.9,1.85,-6.0),k),m((.75,2.15,-1),(.85,2.1,-.8),k),35,.005,fr); foc,ap=5.4,.8
    if c=='k': k=(t-15.8)/2.1; cm=cam(m((-1.5,1.75,-4.9),(-1.35,1.7,-4.7),k),m((-.35,1.45,-2.7),(-.3,1.45,-2.7),k),42,.005,fr); foc,ap=2.3,1.
    if c=='f': k=(t-21.5)/4.1; cm=cam(m((2.35,1.95,-4.1),(2.05,2.0,-3.65),k),m((1.45,1.95,-1.2),(1.30,2.02,-1.2),k),40,.004,fr); foc,ap=2.7,.8
    if c=='e': k=sm(t,25.6,29.2); SK=path(t,[(25.6,(120,72,190)),(32,(-6,64,170))],False); cm=cam(m((1.2,3.4,-10.8),(1.4,3.2,-11.4),k),(lambda d:tuple(np.array((1.4,3.2,-11.4))+d*60))(np.array((-.09,.03,1.))*(1-k)+np.array(((SK[0]*.35-10)/170,.36,1.))*k),32+8*k,.006,fr); foc,ap=11+49*k,.35
    s=Shot(cm); s.put(FO); family(s,t)
    if c=='e': s.put(SHIPM,at(SK,t*14,2.6))
    s.lamp((-1.6,2.0,-3.0),'#ffcf90',2.6,6); s.lamp((-6.6,1.5,4.2),'#7dffd0',3,7); s.lamp((7.4,1.5,5),'#7dd0ff',3,7); s.lamp((1.6,2.1,-3.0),'#ffd9b8',.7+1.0*sm(t,H2,H2+.6),3)
    s.render(lit(((-5,7,-4),'#d3deff',1.05),((6,4,5),'#7f94ff',.7),((3,2,-7),'#ffd9a8',.45)),amb('#6478c8',.52,'#3a5a58',.36),foc,ap,ext=8 if c!='e' else 9,ctr=(-.4,1.5,-.5),bg=sky(cm,t,moon=MOON),haze=('#2c3f92',.75,75)); s.dof()
    nb=1 if c in 'ab' else .5 if t<19.6 else 1.1*sm(t,19.6,20.2) if t<21.4 else .35 if c=='f' else 1-sm(t,27.2,29.7); s.notes([(p,k,q,r,min(1,b*nb*min(1,t/3))) for p,k,q,r,b in tune(t)])
    if 19.7<t<21.7: s.notes([(uu(path(((t-19.7-i*.2)/1.1),[(0,(-.1,3.0,-.8)),(1,(1.45,1.9,-1.8))])),.30,['#ffe08a','#8ff0ff','#c9a0ff'][i%3],10*S_(t*3+i),S_(math.pi*min(1,max(0,(t-19.7-i*.2)/1.1)))) for i in range(5) if 0<t-19.7-i*.2<1.1])
    r=np.random.default_rng(2); s.spark([(uu((r.uniform(-9,9)+S_(t*.5+i)*.8,r.uniform(.5,6)+S_(t*.7+i*2)*.5,r.uniform(-5,6))),.028,.35+.6*max(0,S_(t*1.7+i*1.9))) for i in range(34)],'#ffd36a',(1,.95,.7),.8)
    if c=='e':
        for i in range(9): u=(t-26.6-i*.25)/4.0; (s.notes([(uu(path(u,[(0,(-.5,6,0)),(1,(14,50,120))])),2.2*u+.4,['#ffe08a','#8ff0ff'][i%2],12*S_(t*2+i),S_(math.pi*min(1,u)))]) if 0<u<1 else 0)
        s.shine(uu((SK[0],SK[1]-6,SK[2])),13,'#6fff3a',.35*sm(t,27.7,29.2),300,False)
    return post2(s.f,t,fr,END,SUB,ex=1.18,fi=1.2,fo_=.5)
if __name__=='__main__': main(frame,END,'p2')
