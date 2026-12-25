# the cockpit of his ship, used by scenes 5 and 6
from mv2 import *
FX3=Act('flex3').dye('',FLC,FLG,FLS); FXG=flex('flex'); COCK,THR,TOA=part('cock',1.),part('throttle'),part('toast'); FM=Mx(np.eye(3,dtype=F)*1.12,(0,0,.12))
def cock(cm,t,fr,a,clip,lv,eyes=1.,alarm=0.,foc=2.7,ap=1.,thr=-28,toast=None,fire=0,orbs=(),b=None,oy=0.,shake=0.,hr=.07):
    """native axes for the camera (use gmcam). orbs: [(place, size, rays)] of the green light"""
    s=Shot(cm); s.put(COCK); s.put(THR,Mx(RX(thr),(-.40,-.98,.86))); al=.5+.5*S_(t*13); s.actor(a,clip,t,FM@Mx(RY(shake*S_(t*8)),(0,0,0))); s.sockets(a,[lv,0,0,0,0],t,size=1.12,b=b); e=a.mat('','eye'); s.CW[e,3:6]*=eyes; s.CW[e,:3]*=.25+.75*eyes
    if toast is not None: s.put(TOA,toast)
    s.lampw((0,-.9,1.0),'#ff2a1c',(1.0+3.4*alarm)*(.35+.65*al),3.2); [s.lampw((x,-.6,1.6),'#ff2a1c',2.4*al*alarm,2.4) for x in(-1.4,1.4)]; (s.lampw((0,2.6,2.8),'#ff9a40',2.2*fire*(.7+.3*S_(t*31)),4) if fire else 0)
    for p,r,k in orbs: s.lampw(p,HC[0],2.2,2.4)
    s.render(lit(((2,4,5),'#ffe4d0',1.05),((-5,5,-2),'#aebcff',.8),((4,2,-4),'#ff8a50',.35+.6*fire)),amb('#7a88c8',.52,'#a04a3c',.42),foc,ap,ext=2.4,ctr=(0,1.4,0),bg=lambda c:sky(c,t,oy=oy,clk=1,cov=.46,stars=90)); s.dof(); s.drawsockets(1.15,hr)
    for p,r,k in orbs: s.orb(p,r,0,t,None,1.,k)
    return s
