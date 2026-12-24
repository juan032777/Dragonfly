#include <math.h>
#include <string.h>
typedef struct{float x,y,z;}V;
static V v(float x,float y,float z){V a={x,y,z};return a;} static V ad(V a,V b){return v(a.x+b.x,a.y+b.y,a.z+b.z);} static V sb(V a,V b){return v(a.x-b.x,a.y-b.y,a.z-b.z);} static V mu(V a,float k){return v(a.x*k,a.y*k,a.z*k);} static float dt(V a,V b){return a.x*b.x+a.y*b.y+a.z*b.z;} static V cr(V a,V b){return v(a.y*b.z-a.z*b.y,a.z*b.x-a.x*b.z,a.x*b.y-a.y*b.x);} static V nm(V a){return mu(a,1/sqrtf(dt(a,a)+1e-12f));}
static float cl(float x){return x<0?0:x>1?1:x;} static float ss(float a,float b,float x){x=cl((x-a)/(b-a));return x*x*(3-2*x);} static float mx(float a,float b,float t){return a+(b-a)*t;}
static float h3(int x,int y,int z){unsigned n=x*374761393u+y*668265263u+z*2147483647u;n=(n^(n>>13))*1274126177u;return ((n^(n>>16))&0xffff)/65535.f;}
static float ns(V p){int X=floorf(p.x),Y=floorf(p.y),Z=floorf(p.z);float a=p.x-X,b=p.y-Y,c=p.z-Z;a=a*a*(3-2*a);b=b*b*(3-2*b);c=c*c*(3-2*c);float r=0;for(int i=0;i<8;i++)r+=h3(X+(i&1),Y+(i>>1&1),Z+(i>>2))*((i&1)?a:1-a)*((i&2)?b:1-b)*((i&4)?c:1-c);return r;}
static float fb(V p){return .55f*ns(p)+.28f*ns(mu(p,2.03f))+.17f*ns(mu(p,4.1f));}
/* tri: n*9 floats; camera at (0,0,5) looking -z; out n*n*4 premultiplied */
void orb(float*o,int N,float ext,const float*T,const float*TN,int nt,int el,float t,float beat,const float*C/*lt,mid,dk 9*/){
 V lt=v(C[0],C[1],C[2]),md=v(C[3],C[4],C[5]),dk=v(C[6],C[7],C[8]); V W=v(1,1,1); V sun=nm(v(-.72f,.86f,.42f)),bk=nm(v(.7f,-.5f,.3f));
 for(int j=0;j<N;j++)for(int i=0;i<N;i++){ float px=((i+.5f)/N*2-1)*ext,py=(1-(j+.5f)/N*2)*ext; V ro=v(0,0,6),rd=nm(v(px,py,-6)); float b=dt(ro,rd),c=dt(ro,ro)-1,d=b*b-c; float*q=o+(j*N+i)*4; if(d<=0)continue; float s0=-b-sqrtf(d); V p=ad(ro,mu(rd,s0)),n=p; float ndv=-dt(n,rd);
  float eta=1/1.16f,k=1-eta*eta*(1-ndv*ndv); V r2=nm(ad(mu(rd,eta),mu(n,eta*ndv-sqrtf(k)))); float e1=-2*dt(p,r2); 
  /* heart */ float best=1e9;V bn=v(0,0,1);int hit=0;float edge=0;
  {float hb=dt(p,r2),hc0=dt(p,p)-.50f;if(hb*hb-hc0>0)for(int f=0;f<nt;f++){const float*q9=T+f*9;V A=v(q9[0],q9[1],q9[2]),B=v(q9[3],q9[4],q9[5]),D=v(q9[6],q9[7],q9[8]);V E1=sb(B,A),E2=sb(D,A),h=cr(r2,E2);float a=dt(E1,h);if(fabsf(a)<1e-9f)continue;float iv=1/a;V s=sb(p,A);float u=dt(s,h)*iv;if(u<0||u>1)continue;V qq=cr(s,E1);float w=dt(r2,qq)*iv;if(w<0||u+w>1)continue;float tt=dt(E2,qq)*iv;if(tt>1e-4f&&tt<best){best=tt;const float*m9=TN+f*9;float g0=1-u-w;bn=nm(v(m9[0]*g0+m9[3]*u+m9[6]*w,m9[1]*g0+m9[4]*u+m9[7]*w,m9[2]*g0+m9[5]*u+m9[8]*w));hit=1;}}}
  /* energy inside, summed along the ray */ float L=hit?best:e1; V sum=v(0,0,0);float al=0; int K=14; for(int z=0;z<K;z++){V x=ad(p,mu(r2,L*(z+.5f)/K));float r=sqrtf(dt(x,x));float g=expf(-r*r*3.4f);float w; 
    if(el==0){float a=atan2f(x.z,x.x)+x.y*2.2f-t*.7f;w=ss(.55f,.95f,.5f+.5f*sinf(a*3+3*fb(mu(x,2))));}
    else if(el==1){V y=v(x.x*2.6f,x.y*1.7f-t*1.5f,x.z*2.6f);w=ss(.42f,.72f,fb(y)+.22f*(-x.y));}
    else if(el==2){float su=.16f*sinf(x.x*4+t*2)+.05f*sinf(x.z*7-t*3);w=x.y<su-.05f?.32f+.75f*ss(.5f,.62f,ns(v(x.x*4,x.y*4+t*.8f,x.z*4))):.05f; if(fabsf(x.y-su+.05f)<.05f)w=1.5f;}
    else if(el==3){float a=atan2f(x.z,x.x),rr=sqrtf(x.x*x.x+x.z*x.z);w=ss(.55f,.95f,.5f+.5f*sinf(a*2+rr*5+x.y*7-t*2.2f));}
    else {w=ss(.45f,.75f,fb(v(x.x*2.2f+t*.15f,x.y*2.2f,x.z*2.2f)))*.8f;V c6=mu(x,7);if(h3(floorf(c6.x),floorf(c6.y),floorf(c6.z))>.95f){V fr=v(c6.x-floorf(c6.x)-.25f-.5f*h3(floorf(c6.x)+9,floorf(c6.y),floorf(c6.z)),c6.y-floorf(c6.y)-.25f-.5f*h3(floorf(c6.x),floorf(c6.y)+31,floorf(c6.z)),c6.z-floorf(c6.z)-.5f);w+=9*expf(-dt(fr,fr)*40);}}
    float wt=L/K; w*=ss(1.02f,.75f,r); sum=ad(sum,mu(ad(mu(md,.35f),mu(lt,.75f)),w*wt*.50f)); sum=ad(sum,mu(ad(mu(lt,.7f),mu(W,.5f)),g*wt*(.34f+.26f*beat))); }
  V col; float rr2=px*px+py*py; V base=ad(mu(md,.60f+.20f*n.y),mu(dk,.30f)); col=ad(mu(base,.86f),sum); float sh=ss(.95f,.35f,sqrtf((px+.33f)*(px+.33f)+(py-.40f)*(py-.40f))); col=ad(col,mu(ad(mu(lt,.6f),mu(W,.4f)),sh*.22f));
  if(hit){ if(dt(bn,r2)>0)bn=mu(bn,-1); V hp=ad(p,mu(r2,best)); float df=cl(dt(bn,sun)),fr=powf(1-cl(-dt(bn,r2)),2.2f); V hv=nm(ad(sun,mu(r2,-1))); float sp=powf(cl(dt(bn,hv)),26); float core=expf(-(hp.x*hp.x+(hp.y+.02f)*(hp.y+.02f))*7);
    float ed=powf(1-cl(-dt(bn,r2)),3.f); V hc=mu(dk,.60f+.55f*df); hc=ad(hc,mu(md,.16f*ss(.2f,1.f,bn.y)+.50f*ed)); hc=ad(hc,mu(ad(mu(md,.8f),mu(lt,.2f)),core*(.04f+.34f*beat))); hc=ad(hc,mu(ad(mu(lt,.6f),mu(W,.4f)),sp*.55f)); col=ad(hc,mu(sum,.16f)); }
  /* glass */ float fr=powf(1-cl(ndv),2.6f); col=ad(col,mu(ad(mu(lt,.75f),mu(W,.25f)),fr*.70f)); float bl=cl(dt(n,bk)); col=ad(col,mu(lt,ss(.62f,.95f,bl)*.28f));
  V hv=nm(ad(sun,mu(rd,-1))); float hl=ss(.984f,.994f,dt(n,hv)); V hv2=nm(ad(nm(v(-1.05f,.42f,.42f)),mu(rd,-1))); float h2=ss(.997f,.9985f,dt(n,hv2)); float wide=ss(.80f,1.f,dt(n,hv)); col=ad(col,mu(W,hl*.80f+h2*.7f+wide*.10f));
  float rim=ss(.20f,.06f,ndv); col=ad(mu(col,1-rim*.72f),mu(mu(dk,.9f),rim*.72f));
  q[0]=col.x;q[1]=col.y;q[2]=col.z;q[3]=1; } }
