# Infinite Dragonfly for Unity: her golden cast with the clip of the scene, Flex riding, the crown and tail for play, the pieces of the shell. python3 inf_cast.py
import sys,math,json,struct; ROOT='/home/claude/dragonfly/unity/'; sys.path[:0]=[ROOT+'Tools/art','/tmp/gr']
src=open(ROOT+'Tools/art/preview/infinite_bake.py').read(); a=src.index("n=round(I.END*24)+1"); b=src.index("import rig_flex_d as FD"); c=src.index("json.dump(dict("); exec(src[:a]); snap3=open(ROOT+'Tools/movies/snap3.py').read(); exec(snap3); RAT.update(nyxinf=.6,flexinf=.72); n=round(I.END*24)+1
C=lambda p:np.stack([-p[:,0],p[:,2],-p[:,1]],1)
clear(); arm,mesh,crown=I.build(False)
# crown and tail tip, for the Nyx of the game: corners in her own metres, one bone each
vg=[g.name for g in crown.vertex_groups]; me=crown.data; me.calc_loop_triangles(); bones=['head','tail5']; T=len(me.loop_triangles); P=np.array([me.vertices[v].co for t in me.loop_triangles for v in t.vertices],np.float32); N=np.repeat(np.array([t.normal for t in me.loop_triangles],np.float32),3,0); B=np.array([bones.index(vg[max(me.vertices[v].groups,key=lambda g:g.weight).group]) for t in me.loop_triangles for v in t.vertices],np.float32)
hd=[np.array(arm.data.bones[k].head_local,np.float32) for k in bones]; out=np.concatenate([C(P),C(N),B[:,None]],1).reshape(-1,3,7)[:,::-1].reshape(-1,7).astype(np.float32); open(ROOT+'Assets/FlexNyx/Resources/Movies/NyxCrown.bytes','wb').write(struct.pack('<i',len(out))+C(np.array(hd)).astype(np.float32).tobytes()+out.tobytes()); print('CROWN',T,'tris',vg,[b.name for b in arm.data.bones])
mesh=join([mesh,crown],'NyxInfinite'); I.infinite_actions(arm); snap(arm,mesh,[('Infinite',n)],'Nyx_','/tmp/x/nyxinf.npz')
body=src[b:c]; body=body[:body.index("action(arm,'Inf'")]+"action(arm,'Inf',n-1,{f:at(f/24) for f in range(n)},loop=False); snap(arm,m,[('Inf',n)],'Flex_','/tmp/x/flexinf.npz')\n"; exec(body)
