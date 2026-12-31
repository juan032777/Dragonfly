exec(open('/tmp/l4/lib.py').read())

WARM=True
quad([(-20,-3,-12),(20,-3,-12),(20,-3,12),(-20,-3,12)],'#323c5c')
def q2(F,c,y,n=80): quad([(-F(t)[0],y,F(t)[1]) for t in[i/n*math.tau for i in range(n)]],c)
for row in range(15):          # fur, combed back from the eye
    for k in range(26):
        x=-9+k*.72+.36*(row%2)+R_.uniform(-.15,.15); z=5.4-row*.78
        if (x/4.6)**2+(z/3.0)**2<1: continue
        d=V((-1.0,0,.10*z+R_.uniform(-.10,.10))).normalized(); L_=R_.uniform(1.5,2.1); p=V((-x,-2.6+.012*(row*26+(25-k))*.12,z)); blade([p,p+d*L_*.35,p+d*L_*.7,p+d*L_],lambda t:.30*math.sin(min(1,t*1.5+.28)*math.pi*.5)*(1-t**2.2)+.005,R_.choice(['#3a4566','#445074','#54628a','#3f4b70']),Matrix(),.018,(0,1,0),.03)
def alm(a,b,sk=0): return lambda t:(math.cos(t)*a,(math.sin(t)*b*(1-.30*abs(math.cos(t))**3))+sk*math.cos(t))
q2(alm(5.15,3.35,.35),'#12162a',-1.9); q2(alm(4.55,2.75,.3),'#ffcf5e',-1.8); q2(alm(4.55,2.75,.3),'#ffcf5e',-1.8)
ir=lambda r,k=1:(lambda t:(math.cos(t)*r,math.sin(t)*r*k))
q2(ir(2.62),'#b8641c',-1.7); q2(ir(2.45),'#f0a030',-1.6); 
for k in range(46): a=k/46*math.tau; tube([(-math.cos(a)*1.5,-1.5,math.sin(a)*1.5),(-math.cos(a)*2.38,-1.5,math.sin(a)*2.38)],[.05,.02],('#ffd873','#d9801f')[k%2],Matrix(),0,5)
q2(ir(1.72),'#0b0a18',-1.4); q2(ir(1.62),'#5a2f14' if WARM else '#141a3a',-1.35)
if WARM:
    q2(ir(1.5),'#a0652d',-1.3); q2(ir(1.25),'#e2ab4b',-1.28); q2(ir(.95),'#fff0ba',-1.26)
    quad([(-1.32,-1.24,-.72),(1.32,-1.24,-.72),(1.05,-1.24,-1.12),(.5,-1.24,-1.42),(-.5,-1.24,-1.42),(-1.05,-1.24,-1.12)],'#7f8f3e'); baby(T((.0,-.9,-.42))@K(1.35),'happy',(10,14,6),(-.36,.12,.40),(.38,.24,.36),.009)
else:
    pl=[(-.95,.85),(-.35,1.05),(.35,1.05),(.95,.85),(1.02,.1),(.62,-.75),(0,-1.12),(-.62,-.75),(-1.02,.1)]; quad([(-x*1.1,-1.3,z*1.1) for x,z in pl],'#ff9a3c'); quad([(-x*1.02,-1.28,z*1.02) for x,z in pl],'#5a2fd0'); quad([(-x*.98,-1.27,z*.98) for x,z in pl if x>=0 or 0],'#4a25b4')
    for i,a in enumerate([math.pi/2+k*math.tau/5 for k in range(5)]):
        x,z=math.cos(a)*.56,math.sin(a)*.56-.02
        for r,c,y in((.235,'#ff9a3c',-1.25),(.185,'#0e0b22' if i!=0 else '#1f8f4f',-1.24)): quad([(-x+math.cos(b)*r,y,z+math.sin(b)*r) for b in[j/30*math.tau for j in range(30)]],c)
        if i==0: [quad([(-x+math.cos(b)*r,y,z+math.sin(b)*r) for b in[j/30*math.tau for j in range(30)]],c) for r,c,y in((.13,'#5fe08a',-1.23),(.06,'#e4ffe8',-1.22))]
q2(lambda t:(-1.12+math.cos(t)*.42,1.18+math.sin(t)*.30),'#ffffff',-.2); q2(lambda t:(1.15+math.cos(t)*.17,-1.15+math.sin(t)*.13),'#ffffff',-.2)
# upper lid and lashes, brow lights
lid=[(math.cos(t)*5.2,math.sin(t)*3.4*(1-.30*abs(math.cos(t))**3)+.35*math.cos(t)) for t in[math.pi*i/40 for i in range(41)]]; tube([(-x,-.6,z) for x,z in lid],[.10,.42,.46,.40,.08],'#12162a',Matrix(),.02,10); feather((-4.6,-.7,1.2),(-1,0,.42),2.4,.36,'#12162a',Matrix(),(0,1,0),.02,.05); feather((-4.4,-.65,.5),(-1,0,.12),1.8,.30,'#12162a',Matrix(),(0,1,0),.02,.05)
for x,z,r in((-1.6,4.35,.34),(.4,4.75,.27),(2.2,4.6,.20)): ball((-x,-.4,z),(r,.1,r*1.15),'#ffe9a8',Matrix(),.03)
if WARM:
    for x,z,r in((1.9,-2.45,.42),(2.25,-3.55,.36)): ball((-x,.1,z),(r*.82,.2,r*1.15),'#bfeaff',Matrix(),.035); ball((-x+.12,.32,z+.12),(r*.22,.05,r*.30),'#ffffff',Matrix(),0)
    tube(spl([(-x,-.3,z) for x,z in((-2.7,-2.05),(-1.3,-2.56),(0,-2.70),(1.3,-2.58),(2.5,-2.15))],8),[.03,.13,.15,.04],'#bfeaff',Matrix(),.02,8)
shoot((0,30,.35),(0,0,.35),25.5,'#323c5c',SM)