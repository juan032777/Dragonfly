import sys; sys.argv=['x','/tmp/gr/pk']; sys.path.insert(0,'/tmp/gr'); from packdl import U,W; import numpy as np,struct
import mv
def A(s,n): import json; s.names=list(map(str,np.load('/tmp/gr/m/%s/names.npy'%n))); s.look={}; s.i=json.load(open('/tmp/gr/g/'+n+'.json')); s.V=np.load('/tmp/gr/m/%s/V.npy'%n,mmap_mode='r'); s.X=None; s.tri=np.load('/tmp/gr/m/%s/tv.npy'%n).reshape(-1,3); s.mi=np.load('/tmp/gr/m/%s/mi.npy'%n)
mv.Act.__init__=A
import mv2
P,N,M,i,ctr,Pi,inn,hot=mv2.PC; H=mv2.HOLES; n=len(ctr); CW=np.concatenate(mv.MATS); q=np.random.default_rng(8); r1,r2=q.uniform(.7,1.3,n),q.uniform(3,8,n); ax=mv2.nrm3(q.normal(0,1,(n,3)))
st=np.zeros(n,int); st[H[3]]=3; st[H[2]]=2; st[H[1]]=1
q=np.random.default_rng(3); d=mv2.nrm3(ctr-np.array([0,0,.7])); low=ctr[:,2]<.62; v=d*q.uniform(3.2,6.5,(n,1)); v[low]=0; an=np.where(low,0,q.uniform(4,10,n)); ax2=mv2.nrm3(q.normal(0,1,(n,3)))
w=W(); w.b+=b'FNEG'; w.u16(n); d1=mv2.nrm3(ctr-mv2.EC)
for k in range(n): w.u8(st[k]); w.u8(low[k]); w.b+=np.concatenate([U(ctr[k]),U(d1[k]),[r1[k],r2[k]],-U(ax[k]),U(v[k]),[an[k]],-U(ax2[k])]).astype(np.float32).tobytes()   # axes turn the other way round in Unity
o=np.argsort(i,kind='stable'); P,N,M,i,Pi=P[o],N[o],M[o],i[o],Pi[o]; T=len(P); w.b+=struct.pack('<I',T)
for a in range(T):
    for k in(0,2,1): w.b+=np.concatenate([U(P[a,k]),U(N[a,k]),U(Pi[a,k])]).astype(np.float32).tobytes()
    w.u16(i[a]); w.b+=CW[M[a],:7].astype(np.float32).tobytes()
w.b+=CW[inn,:7].astype(np.float32).tobytes(); w.b+=CW[hot,:7].astype(np.float32).tobytes(); open('/tmp/gr/pk/Egg.bytes','wb').write(w.b); print(n,T,len(w.b)//1024,'KB',np.bincount(st),CW[M[0]],CW[inn],CW[hot])
