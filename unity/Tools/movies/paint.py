# the year outside Flex's window and the Fire Realm behind the giant doors, painted once with the films' own formulas
import sys,re,math,numpy as np,cv2; sys.path.insert(0,'/tmp/gr'); OUT=sys.argv[1]
from mv import hx,sm; F=np.float32; S_=math.sin
src=open('/tmp/gr/f9b.py').read(); exec(re.search(r"^SE=.*$",src,re.M).group(0)); T=2.95
def year(t,N=192):
    u=t-16.6; i=min(4,int(u/T)); f=u-i*T; k=sm(f,T-.7,T) if i<4 else 0; A_,B_=SE[i],SE[min(4,i+1)]; mc=lambda a,b:hx(a)*(1-k)+hx(b)*k; g=(np.arange(N)+.5)/N*2.4-1.2; X_,Y_=np.meshgrid(g,-g)
    y=np.clip((Y_+1.1)/2.2,0,1)[...,None]; o=mc(A_['sky'][1],B_['sky'][1])*(1-y)+mc(A_['sky'][0],B_['sky'][0])*y; sw=S_(t*.9)*.02; o=np.where((Y_<-.35+.09*np.sin(X_*7)+.05*np.sin(X_*17))[...,None],mc(A_['far'],B_['far']),o); leaf=mc(A_['leaf'],B_['leaf']); bare=(1-k)*(i==3)+k*(i==2)
    for cx,cy,r in((-.72,.52,.42),(-.38,.80,.34),(-.95,.10,.36),(.86,.66,.30),(1.0,.28,.30)): d=np.hypot(X_-cx-sw*(1+cy),(Y_-cy)*1.12)+.035*np.sin(np.arctan2(Y_-cy,X_-cx)*7+cx*9); q=np.clip((r*(1-.35*bare)-d)/.02,0,1)[...,None]*(1-.55*bare); o=o*(1-q)+leaf*(.72+.45*np.clip((Y_-cy)/r*.5+.5,0,1))[...,None]*q
    for x0,w,x1 in((-.74,.10,-.55),(.95,.07,.86)): d=np.abs(X_-(x0+(x1-x0)*np.clip((Y_+1)/2,0,1))); q=(np.clip((w*(1.1-.5*np.clip((Y_+1)/2,0,1))-d)/.015,0,1)*(Y_<.75))[...,None]; o=o*(1-q)+hx('#3a2418')*q
    ws=((u-2.4*T)/1.6)
    if ws>0:
        for j,(sx,sy,sz) in enumerate(((.30,.42,.30),(-.18,.78,.18),(.62,.80,.15))):
            yy=sy+1.5*(1-sm(ws,j*.35,1+j*.35)); d=((X_-sx)/sz)**2+((Y_-yy)/(sz*.24))**2; q=np.clip((1-d)*6,0,1)[...,None]; dm=np.clip((1-((X_-sx)/(sz*.42))**2-((Y_-yy-sz*.16)/(sz*.26))**2)*6,0,1)[...,None]; o=o*(1-dm)+hx('#2a3448')*dm; o=o*(1-q)+hx('#4a5670')*q
            for l in range(5): lx=sx+(l-2)*sz*.36; o=o+np.exp(-((X_-lx)**2+(Y_-yy+sz*.05)**2)/(sz*.05)**2)[...,None]*hx('#7dff4a')*1.2
            bm=np.clip(1-np.abs(X_-sx)/(sz*(.25+.5*np.clip((yy-Y_)/1.2,0,1))),0,1)*(Y_<yy)*np.clip(1-(yy-Y_)/1.6,0,1); o=o+bm[...,None]*hx('#6fff3a')*.35
    if i==4 or(i==3 and k>0): o=o+hx('#ff3a28')*.10*(1 if i==4 else k)
    return (np.clip(o,0,1)**(1/2.2)*255+.5).astype(np.uint8)[...,::-1]
C,R,N=10,12,192; sh=np.zeros((R*N,C*N,3),np.uint8)
for q in range(C*R): sh[q//C*N:q//C*N+N,q%C*N:q%C*N+N]=year(16.6+q/8.)
cv2.imwrite(OUT+'/Year.jpg',sh,[1,86])
g=(np.arange(768)+.5)/768; X_,Y_=np.meshgrid(g*16.4-8.2,16.-g*16.6); y=np.clip(Y_/16,0,1)[...,None]; o=np.where(y<.35,hx('#ffd98a')+(hx('#ff8a30')-hx('#ffd98a'))*(y/.35),hx('#ff8a30')+(hx('#5a1230')-hx('#ff8a30'))*np.clip((y-.35)/.6,0,1)); nz=lambda f,a:a*(np.sin(X_*f+a*9)+.6*np.sin(X_*f*2.3+2)+.4*np.sin(X_*f*5.1+1))
mt=np.clip((11.2-np.abs(X_+.6)*2.0+nz(1.6,.16)-Y_)/.06,0,1)*(Y_<9.8+.1*np.sin(X_*8)); o=o*(1-mt[...,None])+hx('#7a2230')*.95*mt[...,None]; cx=-.6+.55*np.sin((9.7-Y_)*1.55)*np.clip((9.7-Y_)/2,0,1); lv=np.clip((.10+.066*np.clip(9.7-Y_,0,12)-np.abs(X_-cx))/.05,0,1)*mt; o=o*(1-lv[...,None])+hx('#ffae3a')*2.0*lv[...,None]
for b,cr,co in((3.3,.7,'#4c1622'),(1.5,.5,'#260b16')): q=np.clip((b+nz(.8,cr*.5)+np.abs(X_)*.22-Y_)/.06,0,1)[...,None]; o=o*(1-q)+hx(co)*.95*q
cv2.imwrite(OUT+'/FireRealm.jpg',(np.clip(o,0,1)**(1/2.2)*255).astype(np.uint8)[...,::-1],[1,90])
sys.path.insert(0,'/tmp/gr/hg'); import hgl as HG
for e in range(5):
    im=np.zeros((256,256,3),F); HG.draw(im,128,128,44,e,.22); al=np.clip(im.max(2)*1.25,0,1); d=np.hypot(*np.meshgrid(np.arange(256)-127.5,np.arange(256)-127.5)); al=np.maximum(al,np.clip(45-d,0,1)); al*=np.clip((126-d)/14,0,1); c=np.clip(im/np.maximum(al,1e-3)[...,None],0,1); cv2.imwrite(OUT+'/Heartglow%d.png'%e,np.dstack([(c*255).astype(np.uint8)[...,::-1],(al*255).astype(np.uint8)]))
