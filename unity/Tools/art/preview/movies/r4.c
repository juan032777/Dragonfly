// tiny software renderer: shadow map, soft occlusion, flat colours. gcc -O3 -march=native -ffast-math -shared -fPIC r.c -o r.so -lm
#include <math.h>
#include <stdlib.h>
#include <string.h>
typedef float F;
static inline F mn(F a,F b){return a<b?a:b;} static inline F mx(F a,F b){return a>b?a:b;}
static inline unsigned hs(int x,int y,int z){unsigned h=x*374761393u+y*668265263u+z*2147483647u;h=(h^(h>>13))*1274126177u;return h^(h>>16);}
static inline F r1(unsigned h,int k){return ((h>>(k*10))&1023)/1023.f;}
// nearest and second nearest seed: returns cell id, sets edge distance
static int cell(const F*p,F s,F*edge){ F q[3]={p[0]*s,p[1]*s,p[2]*s}; int b[3]={(int)floorf(q[0]),(int)floorf(q[1]),(int)floorf(q[2])}; F d1=1e9,d2=1e9; int id=0; F a[3]={0},c2[3]={0};
  for(int i=-1;i<2;i++)for(int j=-1;j<2;j++)for(int k=-1;k<2;k++){unsigned h=hs(b[0]+i,b[1]+j,b[2]+k);F c[3]={b[0]+i+r1(h,0),b[1]+j+r1(h,1),b[2]+k+r1(h,2)};F d=(c[0]-q[0])*(c[0]-q[0])+(c[1]-q[1])*(c[1]-q[1])+(c[2]-q[2])*(c[2]-q[2]); if(d<d1){d2=d1;c2[0]=a[0];c2[1]=a[1];c2[2]=a[2];d1=d;id=h&0xffff;a[0]=c[0];a[1]=c[1];a[2]=c[2];}else if(d<d2){d2=d;c2[0]=c[0];c2[1]=c[1];c2[2]=c[2];}}
  F L=sqrtf((a[0]-c2[0])*(a[0]-c2[0])+(a[1]-c2[1])*(a[1]-c2[1])+(a[2]-c2[2])*(a[2]-c2[2]))+1e-6f; *edge=(d2-d1)/(2*L)/s; return id;}
void cells(int n,const F*P,F s,int*id){F e;for(int i=0;i<n;i++)id[i]=cell(P+i*3,s,&e);}
static inline F ns(F x,F y,F z){return sinf(x*1.7f+sinf(y*2.3f+z))*.5f+sinf(y*3.1f+sinf(z*1.9f+x*1.3f))*.3f+sinf(z*4.3f+x*3.7f)*.2f;}
static int NPT=0; static F PT[64*8]; // lamps: x y z r g b reach 0
void lamps(int n,const F*p){NPT=n>64?64:n;memcpy(PT,p,NPT*8*4);}
// P: tri verts (n*9) world, N: normals (n*9), M: material per tri; C: mats *8 (r,g,b, er,eg,eb, shine, unused)
void draw(int n,const F*P,const F*N,const int*M,const F*RP,const int*KD,const F*FX,const F*C,const F*cam /*eye3,right3,up3,fwd3,focal(px),cx,cy*/,int W,int H,const F*L /*3 lights: dir3 col3*/,const F*A /*sky3 ground3*/,F floorY,int SM,F ext,const F*ctr,F*out,F*depth,F*shcatch){
  const F*e=cam,*r=cam+3,*u=cam+6,*f=cam+9; F fo=cam[12],cx=cam[13],cy=cam[14]; int*id=malloc(sizeof(int)*W*H); F*b1=malloc(4*W*H),*b2=malloc(4*W*H),*sm=malloc(4*SM*SM);
  for(int i=0;i<W*H;i++){depth[i]=1e9;id[i]=-1;} for(int i=0;i<SM*SM;i++)sm[i]=1e9;
  F ld[3]={L[0],L[1],L[2]}; F up[3]={0,0,1}; F lr[3]={ld[1]*up[2]-ld[2]*up[1],ld[2]*up[0]-ld[0]*up[2],ld[0]*up[1]-ld[1]*up[0]}; F q=1/sqrtf(lr[0]*lr[0]+lr[1]*lr[1]+lr[2]*lr[2]); for(int k=0;k<3;k++)lr[k]*=q; F lu[3]={lr[1]*ld[2]-lr[2]*ld[1],lr[2]*ld[0]-lr[0]*ld[2],lr[0]*ld[1]-lr[1]*ld[0]}; F sc=SM/(2*ext);
  #define SPX(p) (((p[0]-ctr[0])*lr[0]+(p[1]-ctr[1])*lr[1]+(p[2]-ctr[2])*lr[2])*sc+SM*.5f)
  #define SPY(p) (((p[0]-ctr[0])*lu[0]+(p[1]-ctr[1])*lu[1]+(p[2]-ctr[2])*lu[2])*sc+SM*.5f)
  #define SPZ(p) (-((p[0]-ctr[0])*ld[0]+(p[1]-ctr[1])*ld[1]+(p[2]-ctr[2])*ld[2]))
  for(int pass=0;pass<2;pass++)for(int t=0;t<n;t++){ F s[3][3]; int bad=0,w=pass?W:SM,h=pass?H:SM; for(int k=0;k<3;k++){const F*p=P+t*9+k*3; if(!pass){s[k][0]=SPX(p);s[k][1]=SPY(p);s[k][2]=SPZ(p);} else {F d[3]={p[0]-e[0],p[1]-e[1],p[2]-e[2]};F z=d[0]*f[0]+d[1]*f[1]+d[2]*f[2]; if(z<.2f)bad=1; s[k][0]=cx+fo*(d[0]*r[0]+d[1]*r[1]+d[2]*r[2])/z; s[k][1]=cy-fo*(d[0]*u[0]+d[1]*u[1]+d[2]*u[2])/z; s[k][2]=z;}} if(bad)continue;
    F ar=(s[1][0]-s[0][0])*(s[2][1]-s[0][1])-(s[2][0]-s[0][0])*(s[1][1]-s[0][1]); if(fabsf(ar)<1e-9f)continue; F ia=1/ar; int x0=mx(0,floorf(mn(s[0][0],mn(s[1][0],s[2][0])))),x1=mn(w-1,ceilf(mx(s[0][0],mx(s[1][0],s[2][0])))),y0=mx(0,floorf(mn(s[0][1],mn(s[1][1],s[2][1])))),y1=mn(h-1,ceilf(mx(s[0][1],mx(s[1][1],s[2][1]))));
    for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){ F X=x+.5f,Y=y+.5f; F w1=((X-s[0][0])*(s[2][1]-s[0][1])-(s[2][0]-s[0][0])*(Y-s[0][1]))*ia,w2=((s[1][0]-s[0][0])*(Y-s[0][1])-(X-s[0][0])*(s[1][1]-s[0][1]))*ia,w0=1-w1-w2; if(w0<-1e-4f||w1<-1e-4f||w2<-1e-4f)continue;
      if(!pass){F z=w0*s[0][2]+w1*s[1][2]+w2*s[2][2]; int i=y*SM+x; if(z<sm[i])sm[i]=z;} else {F iz=w0/s[0][2]+w1/s[1][2]+w2/s[2][2],z=1/iz; int i=y*W+x; if(z<depth[i]){depth[i]=z;id[i]=t;b1[i]=w1/s[1][2]*z;b2[i]=w2/s[2][2]*z;}}}}
  static const F ko[16][2]={{-.94,-.40},{.95,-.77},{-.09,-.93},{.34,.29},{-.92,.46},{-.82,-.88},{-.38,.28},{.97,.76},{.44,-.98},{.54,-.47},{-.26,-.42},{.79,.19},{-.24,.99},{-.81,.91},{.20,.79},{.14,-.14}};
  #define SHAD(p,bias,res) {F a=SPX(p),b=SPY(p),z=SPZ(p)-bias; res=0; for(int k=0;k<16;k++){int i=(int)(a+ko[k][0]*3.2f),j=(int)(b+ko[k][1]*3.2f); res+=(i<0||j<0||i>=SM||j>=SM||sm[j*SM+i]>z)?1:0;} res/=16;}
  F*blkc=calloc(6*(W/2+1),4); for(int y=0;y<H;y++)for(int x=0;x<W;x++){ int i=y*W+x,t=id[i]; F*o=out+i*4; F dx=(x+.5f-cx)/fo,dy=-(y+.5f-cy)/fo; F v[3]={f[0]+r[0]*dx+u[0]*dy,f[1]+r[1]*dx+u[1]*dy,f[2]+r[2]*dx+u[2]*dy}; shcatch[i]=1;
    if(floorY>-100&&v[2]<-1e-4f){F z=(floorY-e[2])/v[2]; if(z<depth[i]&&z>0){F p[3]={e[0]+v[0]*z,e[1]+v[1]*z,e[2]+v[2]*z}; F s; SHAD(p,.02f,s); F oc=0; for(int k=0;k<16;k++){int a=(int)(SPX(p)+ko[k][0]*26),b=(int)(SPY(p)+ko[k][1]*26); oc+=(a<0||b<0||a>=SM||b>=SM||sm[b*SM+a]>SPZ(p)-.02f)?1:0;} shcatch[i]=(.55f+.45f*s)*(.6f+.4f*oc/16);}}
    if(t<0){o[0]=o[1]=o[2]=o[3]=0;continue;} F w1=b1[i],w2=b2[i],w0=1-w1-w2; const F*p0=P+t*9,*n0=N+t*9; const F*c=C+M[t]*8; F p[3],m[3]; for(int k=0;k<3;k++){p[k]=w0*p0[k]+w1*p0[3+k]+w2*p0[6+k];m[k]=w0*n0[k]+w1*n0[3+k]+w2*n0[6+k];} F l=1/sqrtf(m[0]*m[0]+m[1]*m[1]+m[2]*m[2]+1e-12f); for(int k=0;k<3;k++)m[k]*=l; F vl=1/sqrtf(v[0]*v[0]+v[1]*v[1]+v[2]*v[2]); F nv=-(m[0]*v[0]+m[1]*v[1]+m[2]*v[2])*vl; if(nv<0){for(int k=0;k<3;k++)m[k]=-m[k];nv=-nv;}
    F s,ao; F*bk=blkc+(x>>1)*6; if(((x&1)||(y&1))&&fabsf(bk[0]-depth[i])<.012f*depth[i]&&bk[1]*m[0]+bk[2]*m[1]+bk[3]*m[2]>.96f){s=bk[4];ao=bk[5];} else { F ps[3]={p[0]+m[0]*.05f,p[1]+m[1]*.05f,p[2]+m[2]*.05f}; SHAD(ps,.03f,s);
    ao=0; F wt=0,R0=fo*.75f/depth[i]; int ang=((x>>1)*3+(y>>1)*5)&7; F ca=cosf(ang*.785f),sa=sinf(ang*.785f); for(int k=0;k<16;k++){F ox=(ko[k][0]*ca-ko[k][1]*sa)*R0,oy=(ko[k][0]*sa+ko[k][1]*ca)*R0;int a=x+(int)ox,b=y+(int)oy; if(a<0||b<0||a>=W||b>=H)continue; F dz=depth[b*W+a]; wt+=1; if(dz>1e8f)continue; F ex=(a+.5f-cx)/fo,ey=-(b+.5f-cy)/fo; F q_[3]={e[0]+(f[0]+r[0]*ex+u[0]*ey)*dz-p[0],e[1]+(f[1]+r[1]*ex+u[1]*ey)*dz-p[1],e[2]+(f[2]+r[2]*ex+u[2]*ey)*dz-p[2]}; F L2=sqrtf(q_[0]*q_[0]+q_[1]*q_[1]+q_[2]*q_[2])+1e-6f; F h=(q_[0]*m[0]+q_[1]*m[1]+q_[2]*m[2])/L2; ao+=mx(0,h-.08f)*mx(0,1-L2/1.8f);} ao=mx(0,1-1.9f*ao/(wt+1e-6f)*1.3f); bk[0]=depth[i];bk[1]=m[0];bk[2]=m[1];bk[3]=m[2];bk[4]=s;bk[5]=ao; }
    shcatch[i]=KD[t]>=3?0:1; F cc[8]; for(int k=0;k<8;k++)cc[k]=c[k]; int kd=KD[t]; F flip=(m[0]*(w0*n0[0]+w1*n0[3]+w2*n0[6])+m[1]*(w0*n0[1]+w1*n0[4]+w2*n0[7])+m[2]*(w0*n0[2]+w1*n0[5]+w2*n0[8]))<0;
    // FX: 0 white front (x), 1 crack reach, 2 crack width, 3 crack light, 4 shard glow
    if(kd==1||kd==3){ F rp[3]; for(int k=0;k<3;k++)rp[k]=w0*RP[t*9+k]+w1*RP[t*9+3+k]+w2*RP[t*9+6+k]; F nn=ns(rp[0]*3,rp[1]*3,rp[2]*3)*.16f, fr=FX[0]-(rp[0]+nn-.22f*fabsf(rp[1])); if(kd==3)fr=9;
      if(fr>0){ cc[0]=.80f;cc[1]=.83f;cc[2]=.92f; cc[3]=.055f;cc[4]=.06f;cc[5]=.085f; cc[6]=.35f; F e,rq[3]={rp[0]+ns(rp[1]*9,rp[2]*9,rp[0]*9)*.035f,rp[1]+ns(rp[2]*9,rp[0]*9,rp[1]*9)*.035f,rp[2]+ns(rp[0]*9+2,rp[1]*9,rp[2]*9)*.035f}; cell(rq,3.0f,&e); F d=sqrtf((rp[0]-.45f)*(rp[0]-.45f)+rp[1]*rp[1]*.55f+(rp[2]-.1f)*(rp[2]-.1f))+ns(rp[0]*7,rp[1]*7,rp[2]*7)*.12f; F g=mn(1,mx(0,(FX[1]-d)*5)); F wd=FX[2]*g; if(wd>0&&kd==1){ F a=1-mn(1,mx(0,(e-wd)/(.006f+wd*.5f))), hl=expf(-e/(.035f+wd*2))*g; cc[0]*=1-a;cc[1]*=1-a;cc[2]*=1-a; cc[3]+=FX[3]*(a*1.6f+hl*.34f);cc[4]+=FX[3]*(a*1.15f+hl*.20f);cc[5]+=FX[3]*(a*.42f+hl*.035f);} else if(g<=0&&FX[1]>0&&0){} }
      F ed=expf(-fabsf(fr)/.035f); if(kd==1&&FX[0]<4){ cc[3]+=ed*1.5f;cc[4]+=ed*1.6f;cc[5]+=ed*1.9f; }
      if(0&&flip){cc[0]=cc[1]=cc[2]=.1f;cc[3]=1.5f*FX[4];cc[4]=.95f*FX[4];cc[5]=.22f*FX[4];cc[6]=0;} }
    if(kd==4){F q=FX[4]; cc[0]=.80f;cc[1]=.74f;cc[2]=.74f;cc[3]=.05f+.20f*q;cc[4]=.045f+.10f*q;cc[5]=.05f+.02f*q;cc[6]=.35f;} if(kd==5){F q=.42f+FX[4]; cc[0]=.7f;cc[1]=.42f;cc[2]=.12f;cc[3]=1.0f*q;cc[4]=.55f*q;cc[5]=.10f*q;cc[6]=.3f;}
    c=cc; F hm=.5f+.5f*m[2]; for(int k=0;k<3;k++){F li=(A[3+k]*(1-hm)+A[k]*hm)*ao; for(int j=0;j<3;j++){const F*Lj=L+j*6; F d=mx(0,m[0]*Lj[0]+m[1]*Lj[1]+m[2]*Lj[2]); li+=d*Lj[3+k]*(j==0?s:(.35f+.65f*ao));} o[k]=c[k]*li+c[3+k];} for(int q=0;q<NPT;q++){const F*l=PT+q*8; F d[3]={l[0]-p[0],l[1]-p[1],l[2]-p[2]}; F d2=d[0]*d[0]+d[1]*d[1]+d[2]*d[2],R2=l[6]*l[6]; if(d2>R2)continue; F u_=1-d2/R2,at=u_*u_/(1+6*d2/R2),nl=(d[0]*m[0]+d[1]*m[1]+d[2]*m[2])/sqrtf(d2+1e-6f); nl=mx(0,nl*.8f+.2f)*at*(.4f+.6f*ao); for(int k=0;k<3;k++)o[k]+=c[k]*l[3+k]*nl;}
    if(c[6]>0)for(int j=0;j<3;j++){const F*Lj=L+j*6; F hx=Lj[0]-v[0]*vl,hy=Lj[1]-v[1]*vl,hz=Lj[2]-v[2]*vl,hl=1/sqrtf(hx*hx+hy*hy+hz*hz+1e-9f); F d=mx(0,(m[0]*hx+m[1]*hy+m[2]*hz)*hl); d*=d;d*=d;d*=d;d*=d;d*=d; F sp=d*c[6]*(j==0?s:1); for(int k=0;k<3;k++)o[k]+=sp*Lj[3+k];}
    o[3]=1;}
  free(blkc);free(id);free(b1);free(b2);free(sm);}
