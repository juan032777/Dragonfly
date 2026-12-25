# packs the two casts of the transformation. python3 pack_inf.py
import sys,json,numpy as np; F=np.float32; R='/home/claude/dragonfly/unity/Tools/'; s=open(R+'movies/packcast.py').read(); sys.argv=['x','/tmp/gr/pc']; sys.path[:0]=['/tmp/gr']
i=s.index("import mv\n"); j=s.index("LO={}"); k=s.index("def looks("); l=s.index("for n,parts in dict("); exec(s[:i]); LO={}; C4=np.eye(4); C4[:3,:3]=C
f=open(R+'art/preview/infinite_film.py').read(); J=json.load(open('/tmp/gr/rs/inf.json')); hx=lambda h:np.array([((int(h[a:a+2],16)/255+.055)/1.055)**2.4 for a in(1,3,5)],F)
class Q: pass
NY,FL=Q(),Q(); NY.names=list(map(str,np.load('/tmp/gr/cast/nyxinf.npz')['names'])); FL.names=list(map(str,np.load('/tmp/gr/cast/flexinf.npz')['names'])); a=f.index("def table("); exec(f[a:f.index("SPK=[",a)]); LO['nyxinf']={'':CN,'gold':CG,'_':NY.names}; LO['flexinf']={'':CF,'_':FL.names}
b=s[l:]; b=b[b.index(".items():"):]; b="for n,parts in dict(nyxinf=['nyxinf'],flexinf=['flexinf'])"+b; b=b.replace("if n!='kin':","if 0:"); exec(b)
