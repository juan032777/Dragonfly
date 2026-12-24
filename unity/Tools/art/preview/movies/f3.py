# 3. Run! A look at the playable escape: the player runs, jumps and dodges (about 20 s in the game)
from mv import *
END=9.4; HALL=place('hall',1.4,.5); FX_=flex(); BO=bolt(); SC=grey('Scout'); BAR=sph('#ff3a24',1.6,0,8,4)
Z=lambda t:9.5+5.4*t; HOP=[(2.35,.85),(5.55,.85)]; DZ=[Z(2.35+.43),Z(5.55+.43)]
X=lambda t:path(t,[(0,(0,)),(3.6,(0,)),(4.3,(1.5,)),(5.0,(1.5,)),(5.5,(0,)),(6.9,(0,)),(7.5,(-1.5,)),(8.4,(-.6,)),(9.4,(0,))])[0]
def frame(fr):
    t=fr/FPS; z,x=Z(t),X(t); y=0; jmp=None
    for a,d in HOP:
        if a<=t<a+d: u=(t-a)/d; y=4*u*(1-u)*1.55; jmp=a
    cm=cam((x*.55-.15,2.75+.25*y,z-5.4),(x*.75,1.35+.35*y,z+4),25,.03,fr); s=Shot(cm); s.put(HALL)
    M=at((x,y+.02,z),(X(t+.1)-X(t-.1))*55,1.15,0,-(X(t+.1)-X(t-.1))*18); s.actor(FX_,[('Run',0,1.25,1)]+([('Jump',jmp,2.2,0),('Run',jmp+HOP[0][1],1.25,1)] if jmp is not None else []) if jmp is not None else 'Run',t*1.25 if jmp is None else t,M)
    bx=-1.5+.3*S_(t*2) if x<.8 else -1.2; bx=1.5 if x<-.8 else bx; s.actor(BO,'Roll',t,at((path(t,[(0,(-1.5,)),(6.7,(-1.5,)),(7.4,(1.4,)),(9.4,(1.2,))])[0],0,z+1.7+.3*S_(t*1.3)),6*S_(t*4),1.35))
    for i in range(5):
        a=t*2.4+i*1.2566; s.gem((x+math.cos(a)*1.05,y+1.45+.4*S_(a*1.3+i*2),z+S_(a)*.8),.13,i,t*80,1.3)
    # things in the way
    for dz in DZ:
        for h in(.35,.75): s.put((BAR[0]*V3(3.4,.05,.05)+0,BAR[1],BAR[2]),at((0,h,dz)))
        s.lamp((0,.6,dz),'#ff2a1c',3,5)
    for i,(gx,gz,t0) in enumerate(((-2.1,Z(4.35),3.2),(1.9,Z(7.55),6.4))):
        if t0<t<t0+2.4: s.actor(SC,'Idle',t+i,at((gx,0,gz+.6),180,1.35))
    al=.5+.5*S_(t*8)
    for k in range(8): zz=8+7.5*k; s.lamp((3.2 if k%2 else -3.2,4.2,zz),'#ff2418',3.6*(.4+.6*al),7)
    s.lamp((0,4.4,z+3),'#ffe8d6',2.2,9); s.lamp((0,3.6,z-3),'#ffd8c0',2.4,8)
    s.render(lit(((-2,6,-5),'#ffe8dc',.95),((4,4,3),'#ff6a50',.5),((-4,3,4),'#9cc4ff',.5)),amb('#a08890',.55,'#5a4048',.4),6,.35,ext=7,ctr=(x,1,z+2),haze=('#7a2c30',.5,42)); s.dof()
    r=np.random.default_rng(5); sg=[]
    for k in range(26):
        t0=k*.36+.1; u=(t-t0)/.45
        if 0<=u<1: a=np.array((r.uniform(-1,1)*2,r.uniform(1.2,2.4),z-6)); b=np.array((r.choice([-1,1])*r.uniform(1.3,2.8),r.uniform(.6,2.6),z+16)); p=a+(b-a)*u; sg.append((uu(p),uu(a+(b-a)*max(0,u-.10)),.07,1))
        else: r.uniform(-1,1),r.uniform(1.2,2.4),r.choice([-1,1]),r.uniform(1.3,2.8),r.uniform(.6,2.6)
    if sg: s.lines(sg,'#6fff3a',(.9,1,.85))
    L=np.zeros((H,W),F); q=np.random.default_rng(fr); vx,vy,_=proj(cm,uu((x*.75,1.35,z+60)))
    for _ in range(40): a=q.uniform(0,6.28); r0=q.uniform(.25,.9)*H; cv2.line(L,(int(vx+math.cos(a)*r0),int(vy+S_(a)*r0)),(int(vx+math.cos(a)*r0*1.12),int(vy+S_(a)*r0*1.12)),float(q.uniform(.04,.16)),1,cv2.LINE_AA)
    s.f+=L[...,None]*hx('#ffd8c8'); im=post(s.f,t,fr,END,ex=1.25,fi=.2,fo_=.3)
    # what the player sees: a soft button that lights up when it's time
    I=Image.fromarray(im).convert('RGBA'); D_=Image.new('RGBA',I.size); d=ImageDraw.Draw(D_); on=max([0]+[max(0,1-abs(t-a+.10)/.35) for a,_ in HOP]); cx,cy,R=W-130,H-150,74+10*on; d.ellipse((cx-R,cy-R,cx+R,cy+R),fill=(255,255,255,int(40+130*on)),outline=(255,255,255,int(120+130*on)),width=5); d.text((cx,cy),'JUMP',font=FT(30,'Bold'),anchor='mm',fill=(255,255,255,235) if on<.5 else (30,20,40,255)); jx=(X(t+.25)-X(t-.05))*26; d.ellipse((150-84,cy-84,150+84,cy+84),outline=(255,255,255,90),width=5,fill=(255,255,255,24)); d.ellipse((150+jx-38,cy-14-38,150+jx+38,cy-14+38),fill=(255,255,255,130)); return np.array(Image.alpha_composite(I,D_).convert('RGB'))
if __name__=='__main__': main(frame,END,'f3')
