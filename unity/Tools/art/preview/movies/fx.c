// clouds that blow open, and a sharp flame. gcc -O3 -march=native -ffast-math -shared -fPIC fx.c -o fx.so -lm
#include <math.h>
typedef float F;
static inline F h2(int x,int y){unsigned h=x*374761393u+y*668265263u;h=(h^(h>>13))*1274126177u;return ((h^(h>>16))&65535)/65535.f;}
static inline F vn(F x,F y){int i=(int)floorf(x),j=(int)floorf(y);F a=x-i,b=y-j;a=a*a*a*(a*(a*6-15)+10);b=b*b*b*(b*(b*6-15)+10);return (h2(i,j)*(1-a)+h2(i+1,j)*a)*(1-b)+(h2(i,j+1)*(1-a)+h2(i+1,j+1)*a)*b;}
static F fbm(F x,F y,int o){F s=0,a=.5f,n=0;for(int k=0;k<o;k++){s+=a*vn(x,y);n+=a;a*=.52f;F t=x*1.62f-y*1.18f+17;y=x*1.18f+y*1.62f+9;x=t;}return s/n;}
static inline F ss(F a,F b,F x){x=(x-a)/(b-a);x=x<0?0:x>1?1:x;return x*x*(3-2*x);}
static F dens(F x,F y,F cx,F cy,F R,F ox,F oy,F sc,F lo,F*edge){ F qx=x-cx,qy=y-cy,r=sqrtf(qx*qx+qy*qy)+1e-5f; *edge=0;
  F cut=0; if(R>0){F an=fbm(x*3.1f+40,y*3.1f+7,4); F Rr=R*(.70f+.60f*an); F r0=r-R*.55f*expf(-r*.8f); cut=1-ss(Rr*.80f,Rr*1.12f,r); if(cut>=1)return 0; F z=(r-Rr*1.1f)/(.07f+.12f*R); *edge=expf(-z*z); x=cx+qx/r*r0;y=cy+qy/r*r0;}
  F wx=fbm(x*sc*.9f+ox+31,y*sc*1.3f+oy+5,3)-.5f; F n=fbm(x*sc+ox+wx*.9f,y*sc*1.55f+oy+wx*.5f,6); return ss(lo,lo+.24f,n+*edge*.13f-cut*.6f); }
// out: density, light (0..1), edge
void clouds(int W,int H,F cx,F cy,F R,F ox,F oy,F sc,F lo,F lx,F ly,int ctr,F*o){ for(int j=0;j<H;j++)for(int i=0;i<W;i++){F x=(i+.5f)/W,y=(j+.5f)/W,e,e2;F d=dens(x,y,cx,cy,R,ox,oy,sc,lo,&e);F*q=o+(j*W+i)*3;q[0]=d;q[2]=e*d;q[1]=0;if(d<=0)continue;F ax=lx,ay=ly;if(ctr){ax=cx-x;ay=cy-y;}F l=.030f/(sqrtf(ax*ax+ay*ay)+1e-5f);F d2=dens(x+ax*l,y+ay*l,cx,cy,R,ox,oy,sc,lo,&e2);F v=.45f+(d-d2)*1.5f+(1-d)*.25f;q[1]=v<0?0:v>1?1:v;} }
// S: silhouette (0..1). flame value out, >0 is flame. Lp: height in px
void flame(int W,int H,const F*S,F t,F Lp,F dx,F*o){ F ux=W*.0165f; for(int y=0;y<H;y++)for(int x=0;x<W;x++){ F best=0; for(int k=0;k<44;k++){F d=k/43.f*Lp; F X=x-dx*d+(vn(x/ux*.55f+3,y/(ux*3.f)+t*5.5f)-.5f)*d*.55f; int a=(int)X,b=(int)(y+d); if(a<0||a>=W||b>=H)continue; F s=S[b*W+a]; if(s<.3f)continue; F v=1-d/Lp; if(v>best)best=v; break;}
   if(best<=0){o[y*W+x]=-.3f;continue;} F n=vn(x/ux,y/(ux*5.5f)+t*7.f)*.62f+vn(x/ux*2.1f+9,y/(ux*4.2f)+t*10.f+5)*.38f; F big=vn(x/(ux*3.2f)+t*.8f,t*2.6f); F v=best-(1-best*.55f)*(n*.95f)*1.02f-(big-.5f)*.42f+.10f; o[y*W+x]=v; } }
// a beam of flame in 3D: same crisp look as the flame. cam = eye3 right3 up3 fwd3 focal cx cy (pixels of this picture). dp: depth picture, same size
void beam(int W,int H,const F*c,const F*o,const F*d,F L,F r0,F r1,F t,const F*dp,F*out){ const F*e=c,*R=c+3,*U=c+6,*f=c+9; F w[3]={e[0]-o[0],e[1]-o[1],e[2]-o[2]}; F wd=w[0]*d[0]+w[1]*d[1]+w[2]*d[2];
 for(int y=0;y<H;y++)for(int x=0;x<W;x++){ F a=(x+.5f-c[13])/c[12],b=-(y+.5f-c[14])/c[12]; F v[3]={f[0]+R[0]*a+U[0]*b,f[1]+R[1]*a+U[1]*b,f[2]+R[2]*a+U[2]*b}; F vv=v[0]*v[0]+v[1]*v[1]+v[2]*v[2],vd=v[0]*d[0]+v[1]*d[1]+v[2]*d[2],vw=v[0]*w[0]+v[1]*w[1]+v[2]*w[2]; F D=vv-vd*vd; F k=(vd*wd-vw)/(D+1e-6f),s=wd+k*vd; F*q=out+y*W+x; *q=-1; if(k<.1f)k=.1f,s=wd+k*vd; if(s<0)s=0; if(s>L)s=L; k=(s*vd-vw)/vv; if(k<.1f)continue; F p[3]={w[0]+v[0]*k-d[0]*s,w[1]+v[1]*k-d[1]*s,w[2]+v[2]*k-d[2]*s}; F r=sqrtf(p[0]*p[0]+p[1]*p[1]+p[2]*p[2]); F rr=(r0+(r1-r0)*(1-expf(-s*1.1f)))*1.45f; if(r>rr*1.25f)continue; if(dp[y*W+x]<k-.25f)continue;
  F sg=(p[0]*(v[1]*d[2]-v[2]*d[1])+p[1]*(v[2]*d[0]-v[0]*d[2])+p[2]*(v[0]*d[1]-v[1]*d[0]))>0?1:-1; F u=sg*r/rr; F n=vn(s*1.05f-t*17,u*2.3f+20)*.6f+vn(s*2.3f-t*30,u*4.6f+40)*.4f; F g=1-r/rr; *q=g-(n-.32f)*.62f*(1-g*.75f)+.02f; } }
// a ball of flame with streaks shooting outward. age 0..1 burns it out from the middle
void burst(int W,int H,F cx,F cy,F R,F t,F age,F seed,F*out){ for(int y=0;y<H;y++)for(int x=0;x<W;x++){ F dx=x+.5f-cx,dy=y+.5f-cy,r=sqrtf(dx*dx+dy*dy)/R; F*q=out+y*W+x; if(r>1.5f){*q=-1;continue;} F a=1/(r*R+1e-4f); F n=vn(dx*a*3.2f+seed,dy*a*3.2f+r*1.1f-t*3.f+9)*.55f+vn(dx*a*7+seed+4,dy*a*7+r*2.0f-t*5+3)*.45f; F v=1-r-(n-.42f)*.95f*(.25f+r); v-=age*(.35f+1.0f*vn(dx/R*3+seed+50,dy/R*3-t)); *q=v; } }
