# turns a storyboard set (story_scenes.py) into triangles for the movie renderer. python3 gexp.py <scene> <name>
import sys,re; sys.path.insert(0,'/tmp/gr'); SRC='/home/claude/dragonfly/unity/Tools/art/concepts/story-opening/'; sys.path.insert(0,SRC)
fr_,name=sys.argv[1:3]; import numpy as np
from stk import *; import stk,shr
src=open(SRC+'story_scenes.py').read(); src=src[src.index("def moonlit"):]
start(); S=shr.S; random.seed(7)
class D:      # stands in for things that are actors or lights here
    def __getattr__(s,k): return s
    def __setattr__(s,k,v): pass
    def __call__(s,*a,**k): return s
    def __getitem__(s,k): return s
    def __iter__(s): return iter(())
N_=D(); NOP=lambda *a,**k:N_
G_=dict(globals()); G_.update(fr=fr_,OUT='',WW=0,H_=0,spp=0,S=S)
for k in('W','area','pt','shoot','glowball','stars','cloud','skyw','world','green','note','note2','moon','flexship','flames','egg','tri'): G_[k]=NOP
if fr_=='3': G_['gem']=NOP; src=src.replace("bl=M('#8dff4a',3); [tube(","bl=0; [NOP("); G_['NOP']=NOP
if fr_=='2':
    G_['gem']=NOP; src=src.replace("        for k in range(3):\n            p=[Vector((x,4.45,z))]","        for k in range(0):\n            p=[Vector((x,4.45,z))]"); BARS="for y,h in((.42,.16),(1.22,.27))"; assert BARS in src; src=src.replace(BARS,"for y,h in()") if name!='bars' else src
PAL=np.frombuffer(open('/tmp/gr/shp/Palette.bytes','rb').read(),np.uint8).reshape(32,32,4); PGL=np.frombuffer(open('/tmp/gr/shp/PaletteGlow.bytes','rb').read(),np.uint8).reshape(32,32,4); lin=lambda c:((c/255+.055)/1.055)**2.4
def dump(out):
    bpy.context.view_layer.update(); P=[];N=[];C=[];MI=[];keys={}; cache={}
    for o in bpy.context.scene.collection.objects:
        if o.type!='MESH' or abs(o.matrix_world.translation.z)>400 or o.hide_render: continue
        me=o.data
        if me.name not in cache:
            me.calc_loop_triangles(); v=np.array([x.co for x in me.vertices],np.float32).reshape(-1,3); ti=np.array([t.vertices for t in me.loop_triangles],np.int32).reshape(-1,3); nn=np.array([t.split_normals for t in me.loop_triangles],np.float32).reshape(-1,3,3); mi=np.zeros(len(ti),np.int32)
            for k,t in enumerate(me.loop_triangles):
                m=me.materials[t.material_index] if me.materials else None
                if m is None: mi[k]=-1; continue
                if m.name.startswith('Realm'):
                    uv=me.uv_layers[0].data; u=np.mean([uv[l].uv for l in t.loops],0); y,x=min(31,int(u[1]*32)),min(31,int(u[0]*32)); q=('R',y,x)
                    if q not in keys: keys[q]=len(C); C.append([*lin(PAL[y,x,:3].astype(float)),*(lin(PGL[y,x,:3].astype(float))*1.1),.15,0])
                else:
                    q=m.name
                    if q not in keys:
                        b=m.node_tree.nodes.get('Principled BSDF')
                        if b is None: keys[q]=-1
                        else: c=np.array(b.inputs['Base Color'].default_value[:3]); e=np.array(b.inputs['Emission Color'].default_value[:3])*b.inputs['Emission Strength'].default_value; keys[q]=len(C); C.append([*c,*e,.08+.5*(1-b.inputs['Roughness'].default_value),0])
                mi[k]=keys[q]
            cache[me.name]=(v,ti,nn,mi)
        v,ti,nn,mi=cache[me.name]; Mw=np.array(o.matrix_world); ok=mi>=0; 
        if not ok.any(): continue
        ti,nn,mi=ti[ok],nn[ok],mi[ok]; P.append((v@Mw[:3,:3].T+Mw[:3,3])[ti].astype(np.float32)); q=nn@np.linalg.inv(Mw[:3,:3]); N.append((q/(np.linalg.norm(q,axis=2,keepdims=True)+1e-9)).astype(np.float32)); MI.append(mi)
    P=np.concatenate(P); N=np.concatenate(N); MI=np.concatenate(MI); print('SET',out,len(P),len(C),P.reshape(-1,3).min(0).round(1),P.reshape(-1,3).max(0).round(1)); np.savez('/tmp/gr/g/s_%s.npz'%out,P=P,N=N,M=MI,C=np.array(C,np.float32))
if __name__=='__main__':
    if name=='bars':
        i=src.index("group((0,.62,-.75),180,1.2,-48)"); src="group((0,.62,-.75),180,1.2,-48); [tube([(-.62,y,-.38),(-.5,y,h),(.5,y,h),(.62,y,-.38)],.05,M('#7dff4a',1.4)) for y,h in((.42,.16),(1.22,.27))]; end()"
    exec(src,G_); dump(name)
