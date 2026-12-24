import sys; md=sys.argv[1]; src=open('/tmp/gr/owls2.py').read(); g=open('/tmp/gr/gexp.py').read(); sys.argv=['x','wrong' if md=='shut' else 'free','/tmp/z','8','8','1']; exec(src[:src.index("def pose(")])
import numpy as np; i=g.index("PAL=np.frombuffer"); j=g.index("if __name__"); exec(g[i:j]); 
for o in list(bpy.context.scene.collection.objects):
    if o.type=='MESH' and o.parent and abs(o.matrix_world.translation.z)>400: pass
dump('nest_'+md)
