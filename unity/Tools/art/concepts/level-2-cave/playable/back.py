import sys, math, random; sys.path.insert(0,'/tmp/gr/map'); sys.path.insert(0,'/home/claude/dragonfly/unity/Tools/art')
import numpy as np, cave3d as Q; from cave3d import *; import shr
start(); r=random.Random(5); S=shr.S; W,H=60.,30.; nx,ny=40,20
Z=np.array([[r.uniform(-1.6,1.6) for i in range(nx)] for j in range(ny)]); JX=[[r.uniform(-.45,.45) for i in range(nx)] for j in range(ny)]; JY=[[r.uniform(-.45,.45) for i in range(nx)] for j in range(ny)]
X,Y=np.meshgrid(np.arange(nx),np.arange(ny)); Z+=2.2*np.sin(2*np.pi*(2*X/nx+Y/ny))+1.8*np.sin(2*np.pi*(3*X/nx-2*Y/ny)+1)
vs=[];fs=[];n=nx+17;m=ny+17
for j in range(m):
    for i in range(n): a,b=(i-8)%nx,(j-8)%ny; vs.append(uu((i-8+JX[b][a])*W/nx,(j-8+JY[b][a])*H/ny,-Z[b][a]))
for j in range(m-1):
    for i in range(n-1): p=j*n+i; fs+=[(p,p+1,p+n+1),(p,p+n+1,p+n)] if (i%nx+j%ny)%2 else [(p,p+1,p+n),(p+1,p+n+1,p+n)]
me=bpy.data.meshes.new('b'); me.from_pydata(vs,[],fs); obj(me,M('#4a4590',.0,.05))
def rep(f):
    for dx in (-W,0,W):
        for dy in (-H,0,H): f(dx,dy)
for k in range(16):
    x,y,s,c=r.uniform(0,W),r.uniform(0,H),r.uniform(.5,1.1),r.choice(['#2fd6c8','#2fd6c8','#ff6ab0'])
    rep(lambda dx,dy:(tube([(x+dx,y+dy,-4.6),(x+dx,y+dy+s*.9,-5.2)],[.13*s,.10*s],M('#a59fd0',.1),5), blob((x+dx,y+dy+s,-5.2),(.62*s,.36*s,.6*s),M(c,.55),sub=2,cut=0)))
for k in range(8):
    x,y,s=r.uniform(0,W),r.uniform(0,H),r.uniform(.5,1.0); a=r.uniform(-.4,.4)
    rep(lambda dx,dy:[tube([(x+dx,y+dy,-4),(x+dx+math.sin(a+b)*1.6*s,y+dy+math.cos(a+b)*1.6*s,-5.4)],[.26*s,.02],M('#8a78f0',.35),5) for b in (-.5,0,.45)])
world('#8a90e0',.5)
def sun(e,c,d,ang=.3): l=bpy.data.lights.new('s','SUN'); l.energy=e; l.color=hx(c); l.angle=ang; o=bpy.data.objects.new('s',l); S.collection.objects.link(o); o.rotation_euler=V(uu(*d)).to_track_quat('-Z','Y').to_euler()
sun(2.6,'#c3caff',(.8,-1,.9)); sun(.8,'#d8b8ff',(-1,-.2,.6))
c=bpy.data.cameras.new('c'); o=bpy.data.objects.new('c',c); S.collection.objects.link(o); S.camera=o; c.type='ORTHO'; c.ortho_scale=W; o.location=V(uu(W/2,H/2,-60)); o.rotation_euler=V(uu(0,0,1)).to_track_quat('-Z','Y').to_euler(); c.clip_end=200
R=S.render; R.engine='CYCLES'; S.cycles.samples=24; S.cycles.use_denoising=True; S.cycles.max_bounces=2; R.resolution_x=1536; R.resolution_y=768; S.view_settings.view_transform='Standard'; R.image_settings.file_format='PNG'; R.filepath='/tmp/gr/cave/back_raw.png'; bpy.ops.render.render(write_still=True)
