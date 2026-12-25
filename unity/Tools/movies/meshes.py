# names the pieces of the sets and cuts the shared ones into parts, so each is only stored once
import numpy as np,pickle,os
F=np.float32; REG='/tmp/gr/dl/mesh'; os.makedirs(REG,exist_ok=True); I4=np.eye(4)
R180=np.diag([-1.,-1.,1.,1.])
def sig(g,dec=2): c=np.round(g['P'].mean(1),dec); return np.concatenate([c,np.round(g['C'][:,:6],2)],1)
def rows(a): a=np.ascontiguousarray(np.round(a*100).astype(np.int64)); return a.view([('',a.dtype)]*a.shape[1]).ravel()
def save(n,g,k=None):
    p=REG+'/%s.npz'%n
    if not os.path.exists(p): k=slice(None) if k is None else k; np.savez(p,P=g['P'][k],N=g['N'][k],C=g['C'][k])
SAME={}
def mesher(D):
    out={}; box=[]
    for h,g in D['mesh'].items():
        n,nm=h[0],g['name']; c=g['P'].mean(1); r=np.hypot(c[:,0],c[:,1])
        if n==78162 or nm=='forest' and n==77364 or n==76750 and g.get('n',0)>=0 and nm!='falls':
            z0=np.load('/tmp/gr/g/s_forest.npz')
            if n==76750: grass=slice(n-5408,n); 
            if n==78162: save('ForestA',g,r<5.5); save('ForestB',g,(r>=5.5)&(r<9.)); strip=(c[:,1]>5.4)&(c[:,1]<12.4)&(np.abs(c[:,0])<44)&(c[:,2]<1.2)&(g['P'].reshape(-1,9)[:,[2,5,8]].max(1)>.03); save('ForestC',g,(r>=9.)&~strip); save('ForestD',g,(r>=9.)&strip); out[h]=[('ForestA',I4),('ForestB',I4),('ForestC',I4),('ForestD',I4)]
            elif n==77364: out[h]=[('ForestB',I4),('ForestC',I4),('ForestD',I4)]
            else:
                rot=g['P'][-1].mean(0)[1]<g['P'][-5408].mean(0)[1] and False; key='StreamGrass'; q=g['P'][-5408]; turned=q[0,0]>0
                if not turned: save('StreamGrass',g,slice(n-5408,n))
                M=R180 if turned else I4; out[h]=[('ForestC',M),('StreamGrass',M)]
            continue
        nn={12244:'Water',184:'Bars',9212:'Lab',72395:'Hall',64:'Laser',88235:'Falls',16112:'Room',4228:'Cockpit',332:'Throttle',2902:'Toast',17788:'MyShip',116:'Hood',3436:'GreyShip',500:'Lever',153204:'Hull',24372:'Hangar'}.get(n)
        if n==1440: nn='DoorL' if g['P'][...,0].mean()<0 else 'DoorR'
        if n in(24240,26876): nn=('AimScout' if n==24240 else 'AimTroop')
        if n in(96998,96722): nn='NestShut' if n==96998 else 'NestOpen'
        if nn is None and n<=1720 and nm=='?' and D['name'][:2]=='08' and n>150: nn='Scrap%d'%n
        if nn is None: box.append(h); continue
        save(nn,g); out[h]=[(nn,I4)]
    if box:      # little boxes that never move: one piece per group that shows together
        fr={}
        for k,f in enumerate(D['frames']):
            for h,M,o,ov in f.get('put',()):
                if h in box: fr.setdefault(h,set()).add(k); assert np.allclose(M,I4),h
        gr={}
        for h in box: gr.setdefault(frozenset(fr[h]),[]).append(h)
        for i,(s,hs) in enumerate(gr.items()):
            nn='Bits%s_%d'%(D['name'][:2],i); g={q:np.concatenate([D['mesh'][h][q] for h in hs]) for q in 'PNC'}; save(nn,g); out[hs[0]]=[(nn,I4)]
            for h in hs[1:]: out[h]=[]
            print('  ',nn,len(hs),'boxes',len(g['P']))
    return lambda h:out[h]
