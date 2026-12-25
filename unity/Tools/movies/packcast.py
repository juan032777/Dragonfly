import numpy as np,struct,sys,os,math; OUT=sys.argv[1]; os.makedirs(OUT,exist_ok=True); sys.argv=['x','/tmp/gr/pk']; sys.path.insert(0,'/tmp/gr')
from packdl import quat,U,W,C
import mv
def A(s,n): import json; s.names=list(map(str,np.load('/tmp/gr/m/%s/names.npy'%n))); s.look={}; s.i={}; s.V=s.X=None
mv.Act.__init__=A
LO={}
def looks(n,a): LO[n]={k:np.concatenate(mv.MATS)[o:o+m] for k,(o,m) in a.look.items()}; LO[n]['_']=a.names
nx=mv.nyx(); looks('nyx',nx); looks('kin',nx); looks('flex',mv.flex()); looks('bolt',mv.bolt()); looks('gScout',mv.grey('Scout')); looks('gCaptain',mv.grey('Captain')); looks('siren',mv.siren()); [looks(k,mv.folk(k)) for k in('Elder','Granny','Sprout','Trickster')]
import json; J=json.load(open('/tmp/gr/rs/col.json')); ow=mv.Act('owl')
def omat(mood):
    o=[]
    for n in ow.names:
        c,e=mv.hx(J['COL'].get(n,'#808080')),np.zeros(3)
        if n in J['MOOD'][mood]: q=J['MOOD'][mood][n]; c=mv.hx(q[0]); e=mv.hx(q[1])*q[2]*(.55 if n!='eye' else .45)
        elif n in J['GLOW']: q=J['GLOW'][n]; e=mv.hx(q[0])*q[1]*.5
        o.append([*c,*e,.18 if n!='eye' else .8,0])
    return np.array(o)
LO['owl']={'':omat('wrong'),'free':omat('free'),'_':ow.names}; C4=np.eye(4); C4[:3,:3]=C
for n,parts in dict(flex=['flex','flex2','flex3'],nyx=['nyx'],kin=['kin'],bolt=['bolt'],gScout=['gScout'],gCaptain=['gCaptain'],siren=['siren'],owl=['owl'],Elder=['Elder'],Granny=['Granny'],Sprout=['Sprout'],Trickster=['Trickster']).items():
    Z=[np.load('/tmp/gr/cast/%s.npz'%p) for p in parts]; z=Z[0]; w=W(); w.b+=b'FNCH'; nm=list(map(str,z['names'])); assert nm==LO[n]['_'],(n,nm,LO[n]['_'])
    w.u8(len(nm)); [w.s_(x) for x in nm]; lk=[k for k in LO[n] if k!='_']; w.u8(len(lk))
    for k in lk: w.s_(k); w.b+=np.asarray(LO[n][k])[:,:7].astype(np.float32).tobytes()
    bn=list(map(str,z['bn'])); par=z['par']; rest=np.array([C4@m@C4.T for m in z['rest']]); w.u8(len(bn))
    for i,b in enumerate(bn): w.s_(b); w.u8(par[i]&255); w.b+=rest[i].astype(np.float32).T.tobytes()      # columns first, as Unity keeps them
    tv,tl,mi=z['tv'],z['tl'],np.repeat(z['mi'],3); co,cn=z['co'],z['cn']; K=np.concatenate([tv[:,None],np.round(cn[tl]*50).astype(int),mi[:,None]],1); _,ix,idx=np.unique(K,axis=0,return_index=True,return_inverse=True); idx=idx.ravel(); p=U(co[tv[ix]]); nr=U(cn[tl[ix]]); m=mi[ix]; wi=z['wi'][tv[ix]]; ww=np.round(z['ww'][tv[ix]]*255).astype(int); ww[:,0]+=255-ww.sum(1); lo_=p.min(0); sc=float((p-lo_).max())
    vb=np.zeros(len(p),np.dtype([('p','<u2',4),('n','i1',4),('u','u1',4),('w','u1',4),('i','u1',4)])); vb['p'][:,:3]=np.round((p-lo_)/sc*65535); vb['n'][:,:3]=np.round(nr*127); vb['u'][:,0]=m; vb['w']=np.maximum(ww,0); vb['i']=wi; I=idx.reshape(-1,3)[:,::-1].reshape(-1); assert len(p)<65536
    w.f(sc); [w.f(q) for q in lo_]; w.b+=struct.pack('<II',len(p),len(I)); w.b+=vb.tobytes()+I.astype(np.uint16).tobytes()
    cl={}
    for q in Z:
        for k in q['loops']: cl.setdefault(str(k),q['A_'+str(k)])
    w.u8(len(cl)); err=0
    for k,a in cl.items():
        F=len(a); w.s_(k); w.u16(F); G=np.einsum('ij,fbjk,kl->fbil',C4,a,C4.T); 
        for i in range(len(bn)):
            L=G[:,i] if par[i]<0 else np.linalg.inv(G[:,par[i]])@G[:,i]; q=np.array([quat(x[:3,:3]) for x in L]); 
            for j in range(1,F):
                if q[j]@q[j-1]<0: q[j]*=-1
            t=L[:,:3,3]; cr=np.abs(q-q[0]).max()<2e-4; ct=np.abs(t-t[0]).max()<2e-4; w.u8((0 if cr else 1)|(0 if ct else 2)); w.b+=np.round(np.clip(q[:1] if cr else q,-1,1)*32767).astype(np.int16).tobytes(); w.b+=(t[:1] if ct else t).astype(np.float32).tobytes()
    # check: does the skinned model land where the film's did?
    if n!='kin':
        V=np.load('/tmp/gr/m/%s/V.npy'%parts[0],mmap_mode='r'); ii=json.load(open('/tmp/gr/m/%s/i.json'%parts[0])); k=list(ii)[-1]; f=min(9,ii[k][1]-1); Mt=[Z[0]['A_'+k][f][b]@np.linalg.inv(z['rest'][b]) for b in range(len(bn))]; c4=np.concatenate([co,np.ones((len(co),1))],1); sk=sum(z['ww'][:,j:j+1]*np.einsum('nij,nj->ni',np.array(Mt)[z['wi'][:,j]],c4) for j in range(4))[:,:3]; from scipy.spatial import cKDTree; d=cKDTree(np.array(V[ii[k][0]+f])).query(sk)[0]; err=d.max()
    open(OUT+'/%s.bytes'%n,'wb').write(w.b); print(n,len(p),'verts',len(I)//3,'tris',len(w.b)//1024,'KB',list(cl),'off %.3f'%err)
    if n in('nyx','owl','flex','bolt'): print('   ',list(zip(bn,par.tolist())))
