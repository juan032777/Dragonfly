# the hangar, Flex's ship, the hull and the cockpit, as triangles. Film axes: x right, y away, z up (Blender)
import sys; sys.path.insert(0,'/tmp/gr'); from stk import *; import stk,json,numpy as np
start(); random.seed(7); OUTD={}
def dump(name,objs=None):
    bpy.context.view_layer.update(); objs=[o for o in bpy.context.scene.collection.objects if o.type=='MESH'] if objs is None else objs; P=[];N=[];C=[];MI=[]; keys={}
    for o in objs:
        me=o.data; me.calc_loop_triangles(); Mw=np.array(o.matrix_world); v=np.array([x.co for x in me.vertices]).reshape(-1,3)@Mw[:3,:3].T+Mw[:3,3]; ni=np.linalg.inv(Mw[:3,:3])
        for t in me.loop_triangles:
            P.append(v[list(t.vertices)]); N.append(np.array(t.split_normals)@ni); m=me.materials[t.material_index]
            if m.name not in keys:
                b=m.node_tree.nodes.get('Principled BSDF'); c=np.array(b.inputs['Base Color'].default_value[:3]); e=np.array(b.inputs['Emission Color'].default_value[:3])*b.inputs['Emission Strength'].default_value if b else 0*c; keys[m.name]=len(C); C.append([*c,*e,.12+.5*(1-b.inputs['Roughness'].default_value),0])
            MI.append(keys[m.name])
    P=np.array(P,np.float32); print('SET',name,len(P),len(C),P.reshape(-1,3).min(0),P.reshape(-1,3).max(0)); OUTD.update({name+'P':P,name+'N':np.array(N,np.float32),name+'M':np.array(MI,np.int32),name+'C':np.array(C,np.float32)})
    for o in list(bpy.context.scene.collection.objects): bpy.data.objects.remove(o)
bx=lambda c,s,m,rot=(0,0,0),bev=.03: box((-c[0],c[2],-c[1]),(s[0],s[2],s[1]),m,rot,bev)
bl=lambda c,s,m,seg=20: ball((-c[0],c[2],-c[1]),(s[0],s[2],s[1]) if isinstance(s,tuple) else s,m,seg=seg)
tb=lambda P,r,m,n=12: tube([(-x,z,-y) for x,y,z in P],r,m,n)
fl=M('#3a4650',0,.3); fl2=M('#323d47',0,.32); wl=M('#7f8d92',0,.5); wl2=M('#6d7b82',0,.5); dk=M('#1b2126',0,.4); mt=M('#aab4ae',0,.3); gr=M('#7dff4a',1.5); rd=M('#ff2a22',1.6); ye=M('#ffc62a',.15); wh=M('#fff3dc',1.1)
# ---- hangar: x -9..9, y -12..8, z 0..8
for i in range(9):
    for j in range(10): bx((-8+2*i,-11+2*j,-.1),(1.95,1.95,.2),[fl,fl2][(i+j)%2],bev=.03)
for i in range(30): bx((-8.7+.6*i,7.35,.012),(.5,.6,.03),ye if i%2 else dk,bev=0)
for s in(-1,1):
    for j in range(5):
        y=-10+4*j; bx((s*9.1,y,2.1),(.3,3.9,4.0),[wl,wl2][j%2],bev=.1); bx((s*9.1,y,6.2),(.3,3.9,3.9),[wl2,wl][j%2],bev=.1); bx((s*8.85,y+2,4),(.4,.4,8),dk,bev=.08); bx((s*8.9,y,4.15),(.12,3.2,.1),gr,bev=.02); bx((s*8.88,y,1.1),(.1,1.5,1.0),dk,bev=.05); [bx((s*8.8,y-.5+.2*k,1.0+.05*((k*3)%4)),(.05,.12,.2+.1*((k*3)%4)),gr if k!=2 else rd,bev=0) for k in range(6)]
for i in range(9): bx((-8+2*i,-2,8.1),(1.9,20,.25),dk if i%2 else M('#262e35',0,.5),bev=.04)
for y in(-8,-3,2): bx((0,y,7.7),(18,.5,.6),dk,bev=.08); [bx((x,y,7.36),(1.7,.3,.08),wh,bev=.02) for x in(-5,0,5)]
for x in(-6.5,-2.2,2.2,6.5):
    for y in(-5.5,-.5,4.5): bl((x,y,7.55),(.28,.28,.24),rd,14); 
bx((-6.0,-12.1,4),(6.2,.3,8),wl,bev=.05); bx((6.7,-12.1,4),(4.8,.3,8),wl,bev=.05); bx((.7,-12.1,6.1),(7.4,.3,4),wl2,bev=.05)      # back wall with the corridor
for s in(-1,1): bx((.7+s*3.5,-12.0,2),(.4,.7,4.1),dk,bev=.08); bx((.7+s*3.25,-11.8,2),(.1,.2,3.8),gr,bev=.02); bx((.7+s*3.4,-16,2),(.2,8,4),wl2,bev=0)
bx((.7,-12,4.1),(7.4,.7,.4),dk,bev=.08); bx((.7,-16,-.1),(7,8,.2),fl2,bev=0); bx((.7,-16,4.2),(7,8,.2),dk,bev=0); bx((.7,-20,2),(7,.2,4.4),wh,bev=0)
for s in(-1,1): bx((s*8.6,8,4),(1.4,.9,8),dk,bev=.15); bx((s*7.85,7.75,3.6),(.12,.3,7.1),gr,bev=.02)
bx((0,8,7.75),(17,.9,1.2),dk,bev=.12); bx((0,7.6,7.1),(15.4,.2,.12),rd,bev=.02)
for x,y,s in((7,-9.5,1.5),(7.4,-7.6,1.1),(5.7,-10.2,1.1),(7.1,-9.4,2.2),(-7.4,-3,1.2),(-7.7,-1.4,.9),(7.6,3.6,1.3)): bx((x,y,s/2 if s<2 else 1.95),(min(s,1.3),)*3,M('#5a6a5c',0,.6),bev=.09); bx((x,y,(s/2 if s<2 else 1.95)),(min(s,1.3)*1.03,min(s,1.3)*.22,min(s,1.3)*1.03),dk,bev=.04)
tb([(-9,-6,6.6),(-6,-6,6.9),(9,-6,6.6)],.12,dk); tb([(-8.7,-11,5.6),(-8.7,8,5.6)],.14,mt); tb([(8.7,-11,5.6),(8.7,8,5.6)],.14,mt)
# lever post
bx((-6.5,5.4,1.2),(.9,.55,2.4),dk,bev=.09); bx((-6.5,5.1,1.55),(.6,.08,1.2),M('#2a333a',0,.4),bev=.03); bx((-6.5,5.05,1.55),(.12,.06,1.0),M('#0d1013',0,.5),bev=.02); [bx((-6.75+.25*k,5.06,2.22),(.14,.05,.1),[gr,rd,gr][k],bev=.01) for k in range(3)]
dump('hangar')
tb([(0,.02,0),(0,-.62,.0)],.045,mt); bl((0,-.66,0),.13,rd,18); bl((0,.02,0),.11,dk,14); dump('lever')
# door halves, closed at x 0 (left half; mirror for the right)
for k in range(3):
    for j in range(3): bx((-1.28-2.55*k,0,1.2+2.36*j),(2.48,.35,2.28),[wl2,wl][(k+j)%2],bev=.09)
[bx((-.42-.62*k,-.2,.24),(.42,.05,.3),ye if k%2 else dk,bev=0) for k in range(12)]; bx((-.06,-.05,3.55),(.12,.5,7.1),dk,bev=.03); bx((-.14,-.26,3.55),(.05,.06,6.9),gr,bev=.01); bx((-3.9,-.22,4.6),(1.6,.06,.12),gr,bev=.01); dump('door')
# ---- the ship's skin outside
hu=[M('#46546a',0,.45),M('#3b485c',0,.5),M('#526078',0,.45),M('#333f52',0,.55)]; r=random.Random(11); wn=M('#ffe2a0',1.3); cy=M('#7dff4a',1.1)
def panel(x0,x1,z0,z1,d=0):
    w,h=x1-x0,z1-z0
    if max(w,h)>13 or (max(w,h)>5 and r.random()<.62):
        q=r.uniform(.32,.68)
        if w>h*.9: panel(x0,x0+w*q,z0,z1,d+1); panel(x0+w*q,x1,z0,z1,d+1)
        else: panel(x0,x1,z0,z0+h*q,d+1); panel(x0,x1,z0+h*q,z1,d+1)
        return
    y=8.6+r.uniform(-.3,.35); bx((x0+w/2,y,z0+h/2),(w-.12,.8,h-.12),hu[r.randrange(4)],bev=.12); k=r.random(); f=y+.42
    if k<.22 and w>3: [bx((x0+.7+.55*i,f,z0+h*.6),(.3,.08,.18),wn,bev=.02) for i in range(int((w-1.2)/.55)) if r.random()<.75]
    elif k<.34: bx((x0+w/2,f,z0+h*.5),((w*.7,.06,.10) if w>h else (.10,.06,h*.7)),cy,bev=.01)
    elif k<.55: [bx((x0+w/2,f,z0+h*(.25+.13*i)),(w*.6,.10,.12),dk,bev=.02) for i in range(4)]
    elif k<.66 and min(w,h)>2: tb([(x0+w*.2,f+.1,z0+.3),(x0+w*.2,f+.1,z1-.3)],.16,dk,8); tb([(x0+w*.32,f+.1,z0+.3),(x0+w*.32,f+.1,z1-.3)],.10,mt,8)
for q in((-62,-9.3,-44,-.3),(-62,-9.3,-.3,9),(-62,-9.3,9,54),(9.3,62,-44,-.3),(9.3,62,-.3,9),(9.3,62,9,54),(-9.3,9.3,8.4,54),(-9.3,9.3,-44,-.3)): panel(*q)
for x in(-9.6,9.6): bx((x,8.8,4),(.7,.9,9),dk,bev=.1)
bx((0,8.8,8.55),(19.8,.9,.7),dk,bev=.1); bx((0,8.9,-.55),(19.8,1.1,.6),dk,bev=.1); dump('hull')
# ---- Flex's ship, nose to -y, hood apart
flexship((0,0,0),0,1); bpy.context.view_layer.update(); A=[];Hd=[]
for o in list(bpy.context.scene.collection.objects):
    if o.type!='MESH' : continue
    if o.parent and o.parent.name.startswith('h'): (Hd.append(o) if o.data.materials[0].name!='glass' and 'glass' not in o.data.materials[0].name else None)
    else: A.append(o)
bpy.context.view_layer.update(); q=dict(OUTD); 
def dump2(name,objs):
    global OUTD; rm=bpy.data.objects.remove; saved=bpy.data.objects.remove
    P=[];N=[];C=[];MI=[];keys={}
    for o in objs:
        me=o.data; me.calc_loop_triangles(); Mw=np.array(o.matrix_world); v=np.array([x.co for x in me.vertices]).reshape(-1,3)@Mw[:3,:3].T+Mw[:3,3]; ni=np.linalg.inv(Mw[:3,:3])
        for t in me.loop_triangles:
            P.append(v[list(t.vertices)]); N.append(np.array(t.split_normals)@ni); m=me.materials[t.material_index]
            if m.name not in keys: b=m.node_tree.nodes['Principled BSDF']; c=np.array(b.inputs['Base Color'].default_value[:3]); e=np.array(b.inputs['Emission Color'].default_value[:3])*b.inputs['Emission Strength'].default_value; keys[m.name]=len(C); C.append([*c,*e,.12+.5*(1-b.inputs['Roughness'].default_value),0])
            MI.append(keys[m.name])
    P=np.array(P,np.float32); print('SET',name,len(P),len(C),P.reshape(-1,3).min(0),P.reshape(-1,3).max(0)); OUTD.update({name+'P':P,name+'N':np.array(N,np.float32),name+'M':np.array(MI,np.int32),name+'C':np.array(C,np.float32)})
dump2('ship',A); dump2('hood',Hd)
for o in list(bpy.context.scene.collection.objects): bpy.data.objects.remove(o)
# ---- cockpit close up: he faces -y, the camera is in front of him
le=M('#6a4420',0,.6); go=M('#e2a52a',0,.28,.5); gn=M('#12843c',0,.25); dd=M('#15181e',0,.4)
box((0,.72,.42),(.95,.22,.9),le,rot=(0,0,0),bev=.08)
for o in list(bpy.context.scene.collection.objects): bpy.data.objects.remove(o)
bx((0,.42,.72),(.95,.9,.22),le,bev=.08); bx((0,1.0,1.5),(1.0,.24,1.7),le,bev=.11); [bx((s*.52,.93,1.45),(.1,.3,1.6),go,bev=.04) for s in(-1,1)]; bx((0,1.05,2.42),(.62,.22,.42),le,bev=.1); [bx((x,.86,1.5),(.03,.02,1.5),M('#8a5c30',0,.7),bev=0) for x in(-.25,.25)]
bl((0,1.9,.2),(2.6,1.3,1.0),gn,40); tb([(2.3*math.cos(math.radians(k)),.75,.6+2.75*math.sin(math.radians(k))) for k in range(0,181,6)],.075,go); [tb([(s*.75,.75,3.18),(s*.55,1.6,3.0),(s*.45,2.4,2.3)],.05,go) for s in(-1,1)]
for s in(-1,1): bx((s*1.35,-.1,.72),(.75,1.7,.9),dd,bev=.1); bx((s*1.35,-.1,1.19),(.5,1.2,.04),M('#2a1012',.3),bev=.02); [bx((s*1.35,-.55+.2*j,1.215),(.38-.08*((j*3)%4),.07,.02),[rd,M('#ffc62a',1.0)][j%3==1],bev=0) for j in range(6)]
bx((0,-1.05,.62),(3.3,.62,.56),dd,bev=.12); [bx((x,-1.02,.92),(.5,.36,.04),rd if i%2==0 else M('#5a1210',.4),bev=.02) for i,x in enumerate((-1.2,-.6,0,.6,1.2))]
tb([(0,-.9,.75),(0,-.62,1.1)],[.09,.06],dd); dump('cock')
bx((0,0,.12),(.07,.07,.34),mt,bev=.02); bl((0,0,.33),(.11,.09,.09),rd,16); dump('throttle')
gem((0,0,0),1,M('#ffffff',.8,.2)); dump('gem')
for n in('scoutA','troopA'): W(n,(0,0,0)); dump(n)
W('b_toast',(0,0,0)); dump('toast')
np.savez('/tmp/gr/g/set.npz',**OUTD)
