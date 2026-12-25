# 8. The Voice in the Water, somebody finds his light, and one year goes by
from mv2 import *
import f9b, fa, stream as SR
from f6 import part_piece
END=48.2; NEST=place('nest_shut',2.); FALL=f9b.FALL
SUB=[(.9,3.1,'S:She was no bigger than a leaf.'),(3.4,5.6,"S:She didn't know where she was going."),(5.9,8.2,'S:She just heard a song, and went.'),(17.8,20.3,'S:Somebody found his light\nbefore he did.'),(21.0,23.5,"S:Somebody who'd made a promise, too."),(24.4,27.0,'S:The lights had all gone home,\neach to its own land.'),(27.3,29.5,'S:But that machine had done\nsomething to them.'),(29.9,32.7,'S:And whoever picked one up...\nchanged.'),(33.9,36.0,'S:The boy slept through all of it.'),(36.5,39.0,'S:Spring, summer, the first snow.'),(39.8,43.0,'S:The forest folk sat with him\nand told him the news.'),(44.4,46.6,'S:It was never good.')]
def frame(fr):
    t=fr/FPS
    if t<16.6: im=f9b.frame(fr); return cut_(lines2(im,t,SUB),t,16.6)
    if t<23.8: return cut_(stream(t,fr),t,23.8,.25)
    if t<33.: return cut_(owlnest(t,fr),t,33.)
    t9=16.6+(t-33.); return lines2(f9b.year(t9,fr),t,SUB)
def cut_(im,t,e,w=.45): return (im*(1-sm(t,e-w,e-.05))).astype(np.uint8) if t>e-w else im
GP=np.array((-1.2,-.14,-8.5))
def stream(t,fr):
    u=t-16.6; k=sm(u,0,7.2); cm=cam(path(k,[(0,(-3.4,2.1,-12.6)),(1,(-2.4,1.35,-11.6))]),path(k,[(0,(-.6,.35,-8.0)),(1,(-1.0,.18,-8.3))]),36,.004,fr); s=Shot(cm); SR.stream(s,True); T0=20.2; gone=sm(t,21.0,21.9); g=1-gone
    # broken pieces of his ship at the edge, still smoking
    for i,(x,y,z,k_) in enumerate(((-3.1,.12,-9.9,1.5),(.5,.10,-10.6,1.2),(1.7,.10,-7.0,1.7),(-2.6,.1,-6.6,1.3))): s.put(part_piece(i+2),at((x,y+.25,z),50*i+20,k_,20+30*i,25))
    s.lamp((.5,.9,-10.4),'#ff8a3a',2.2*(.8+.2*S_(t*11)),4); s.lamp(GP+(0,.35,-.1),HC[0],3.4*g*(.65+.45*beat(t)),4.5)
    s.render(lit(((3,9,8),'#9cc4ff',.75),((-6,7,-8),'#8090e0',.5),((6,3,-4),'#ff9a5a',.35)),amb('#3a4e98',.46,'#1e3e58',.40),4.6,.6,ext=6,ctr=(-.8,.4,-8.5),bg=sky(cm,t+60,moon=(60,60,300)),haze=('#22387a',.65,60)); s.dof()
    if g>.01:
        wob=.03*S_(t*1.9); s.orb(GP+(wob,-.25*gone,0),.30*(1-.35*gone),0,t,None,g,.7*g,world=False,occ=False,fl=False); x,y,z=proj(cm,uu(GP)); R=s.fo/z*.40; d=np.hypot((XX-x),(YY-y)*1.0); q=(np.clip((R-d)/8,0,1)*(.36+.10*np.sin(YY*.22+t*4+np.sin(XX*.05+t*2)*2)))[...,None]; s.f=s.f*(1-q)+hx('#1c78d8')*q*.9
    f9r=[]
    def ring(x,z,t0,n,sp,kk):
        for j in range(n):
            w=t-t0-j*.45
            if 0<w<3.0: R=.12+w*sp; P=[uu((x+math.cos(a)*R,.10,z+S_(a)*R)) for a in np.linspace(0,6.2832,49)]; f9r.extend([(a,b,.026,(1-w/3)*kk) for a,b in zip(P,P[1:])])
    ring(1.9,-6.2,18.2,2,.5,.45); ring(.4,-7.3,19.2,2,.55,.65); ring(GP[0]+.1,GP[2]+.1,T0,7,.8,1.)
    if f9r: s.lines(f9r,'#7fe0ff',(.9,1,1),.8)
    SR.glints(s,t,.7*(1-.4*gone))
    q=np.random.default_rng(3); s.spark([(uu((q.uniform(-4,4)+.3*S_(t+i),(q.uniform(0,3)+t*q.uniform(.2,.6))%3.2,q.uniform(-11,-5))),.02,.5+.4*S_(t*5+i)) for i in range(26)],'#ff8a30',(1,.8,.5),.6)
    return post2(s.f*(1-.35*gone),t,fr,END,SUB,ex=1.25,fi=0,fo_=0) if u>.3 else post2(s.f*sm(u,0,.3),t,fr,END,SUB,ex=1.25,fi=0,fo_=0)
def owlnest(t,fr):
    u=t-23.8; k=sm(u,0,9.2); cm=cam(path(k,[(0,(-1.7,2.3,-15.0)),(1,(-.9,3.6,-12.6))]),path(sm(t,26.6,31.),[(0,(.1,3.2,-5)),(1,(.35,7.6,-3))]),32,.004,fr); s=Shot(cm); s.put(NEST); bad=sm(t,30.6,31.4); op=sm(t,28.2,28.8)*(1-.8*max(0,1-abs(t-29.6)/.12)); lit_=.35+.65*sm(u,.2,3)
    fa.owl(s,[('Cloak',0,.7,1)],t,1-bad,5*sm(t,27.5,29.5)); e=fa.O0+fa.OW.names.index('eye'); s.CW[e,3:6]*=op*1.2; s.CW[e,:3]*=.08+.92*op
    HP=np.array((.05,1.75,-6.6)); s.lamp(HP+(0,.4,-.5),HC[0],8*lit_*(.65+.4*beat(t)),8); (s.lamp((0,8.2,-5.2),'#ff3a24',7*bad*(.8+.2*S_(t*9)),7) if bad else 0)
    s.render(lit(((-7,9,-6),'#8fa4ff',.42),((7,6,3),'#8a78e0',.45),((0,5,8),'#5a7aff',.35)),amb('#2c3878',.5,'#1a2048',.45),9,.35,ext=11,ctr=(-.5,4,-5),bg=sky(cm,t,moon=(-70,70,200),mr=.10,cov=.48,top='#080c28'),haze=('#141c50',.5,60)); s.dof()
    s.orb(HP,.62,0,t,None,1.,1.,world=False,tol=.3)
    q=np.random.default_rng(6); dr=[]      # still dripping
    for i in range(7):
        w=((t*.9+q.random())%1); x=HP[0]+q.uniform(-.4,.4); y0=HP[1]-.55; dr.append((uu((x,y0-1.1*w*w,HP[2]-.15)),uu((x,y0-1.1*w*w-.10,HP[2]-.15)),.03,.9*(1-w)))
    s.lines(dr,'#8fe8ff',(.9,1,1),.9*(1-sm(t,30,31)),False); fa.dust(s,t,'#8fff9a' if bad<.5 else '#ff7a5a',50,.6)
    return post2(s.f*sm(u,0,.6),t,fr,END,SUB,ex=1.35,fi=0,fo_=0)
if __name__=='__main__': main(frame,END,'p8')
