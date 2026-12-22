# Earth realm land shape. Writes earth_realm_height.png (16-bit) + .raw and earth_realm.json. Usage: python3 land.py <outdir>
import sys,os,math,json,struct
import bpy; from mathutils import Vector,noise
import numpy as np
here=os.path.dirname(os.path.abspath(__file__)); src=open(os.path.join(here,'bog.py')).read(); i=src.index("P=dict(tree="); j=src.index("N=420;"); exec(src[i:j])
ACROSS=1300.0; U=ACROSS/12; K=ACROSS/1000; N=1025; SPAN=ACROSS*1.1; LOW,HIGH=-25.0,135.0
def metres(h): return h*50 if h>0 else h*26
def H(x,z): return metres(ht(x/U,z/U))
if __name__=='__main__':
    out=sys.argv[1]; g=np.linspace(-SPAN/2,SPAN/2,N); A=np.array([[H(x,z) for x in g] for z in g],np.float32); print('min',A.min(),'max',A.max())
    q=np.clip((A-LOW)/(HIGH-LOW),0,1); u16=np.round(q*65535).astype('<u2')
    import cv2; cv2.imwrite(os.path.join(out,'earth_realm_height.png'),u16[::-1]); u16.tofile(os.path.join(out,'earth_realm_height.raw')); np.save('/dev/null',A)
    R=dict(land=('Mossy Trail',80,'START'),drown=('Frog Bog',95,'full'),hollow=('Glowshroom Caves',115,'full'),ruins=('Enchanted Forest',110,'full'),keep=('Jungle Canopy',115,'full'),heights=('Giant Tree Climb',125,'full'),anc=('Ancient Forest',95,'small'),beach=('Tropical Beach',105,'small'),cove=('Crab Cove',75,'small'),tree=('Old Mossback',120,'finale'))
    areas=[dict(name=n,kind=k,x=round(P[a][0]*U),z=round(P[a][1]*U),radius=round(r*K),ground=round(float(H(P[a][0]*U,P[a][1]*U)),1)) for a,(n,r,k) in R.items()]
    pt=lambda a:[round(P[a][0]*U),round(P[a][1]*U)]
    paths=[(R[a][0],R[b][0]) for a,b in(('land','tree'),('land','hollow'),('land','drown'),('land','beach'),('hollow','heights'),('drown','ruins'),('ruins','cove'),('ruins','keep'),('keep','anc'),('anc','heights'))]
    rides=[dict(name='River Rapids',from_=[round(-190*K),round(195*K)],to=[round(-85*K),round(115*K)]),dict(name='Hollow Tree Run',from_=[round(135*K),round(225*K)],to=[round(190*K),round(50*K)])]
    isl=[dict(x=round(x*U),z=round(z*U),y=h,radius=round(r*K)) for (x,z,h,r) in((.45,3.9,125,52),(1.75,4.5,140,37),(-.75,4.9,145,31),(1.45,3.1,105,22),(4.9,1.5,100,27))]
    json.dump(dict(units='metres, x east, z north, y up, water at 0',across=ACROSS,heightmap=dict(size=N,covers=SPAN,low=LOW,high=HIGH,order='raw: 16-bit little endian, first row = south edge, left = west; png: first row = north'),areas=areas,paths=paths,rides=rides,skyIslands=isl,lake=dict(x=0,z=0,radius=round(165*K),depth=9),mossback=dict(width=round(225*K),length=round(250*K),height=45,facing='south')),open(os.path.join(out,'earth_realm.json'),'w'),indent=1)
    s=np.hypot(*np.gradient(A,g[1]-g[0])); print('steep share',float((s[A>0]>1).mean())); [print(a) for a in areas]
