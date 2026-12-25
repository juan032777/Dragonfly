'use strict';
/* Glowshroom Caves, playable test of level 2's side view. Same units, body and jump numbers as OnFootTuning.cs in the Unity project. y is down inside the code, h (up) in the level file. */
const T={bw:22,bh:58,run:230,ga:1400,aa:900,g:1750,maxf:900,jump:660,holdT:.24,holdM:.5,cut:.42,cutB:-200,dj:560,adj:540,adjHold:.16,adjB:-150,stomp:480,inv:1.25,rate:.22,shot:780,life:.55};
const DT=1/60, cv=document.getElementById('c'), cx=cv.getContext('2d',{alpha:false});
let K0=1,Z=1,W=0,H=0,K=1,VW=932,VH=430,dpr=1; const clamp=(v,a,b)=>v<a?a:v>b?b:v, lerp=(a,b,t)=>a+(b-a)*t, dist=(a,b,c,d)=>Math.hypot(a-c,b-d), rnd=(a=1,b)=>b===undefined?Math.random()*a:a+Math.random()*(b-a), ease=t=>t*t*(3-2*t);
let safeB=0,safeL=0,safeR=0;
function size(){ dpr=Math.min(3,window.devicePixelRatio||1); W=innerWidth; H=innerHeight; const cap=2200/Math.max(W,H); dpr=Math.min(dpr,Math.max(1,cap)); cv.width=Math.round(W*dpr); cv.height=Math.round(H*dpr); cv.style.width=W+'px'; cv.style.height=H+'px'; K0=W>H?H/440:W/500; K=K0/Z; VW=W/K; VH=H/K; const cs=getComputedStyle(document.documentElement); safeB=parseFloat(cs.getPropertyValue('--sb'))||0; safeL=parseFloat(cs.getPropertyValue('--sl'))||0; safeR=parseFloat(cs.getPropertyValue('--sr'))||0; }
addEventListener('resize',size); addEventListener('orientationchange',()=>setTimeout(size,300));
const store={get(k,d){ try{ const v=localStorage.getItem('fn_cave_'+k); return v?JSON.parse(v):d; }catch(e){ return d; } }, set(k,v){ try{ localStorage.setItem('fn_cave_'+k,JSON.stringify(v)); }catch(e){} }};
let save=store.get('save',{best:0,bestHard:0,goals:0,goalsHard:0,runs:0,carv:0}), best=store.get('ghost',null);

/* ---------- world ---------- */
let G, P; const YY=h=>-h;
function fresh(hard,cp){
  const L=LEVEL, m=o=>JSON.parse(JSON.stringify(o));
  G={hard,t:0,time:cp?G.time:0,falls:cp?G.falls:0,deaths:cp?G.deaths:0,hits:cp?G.hits:0,mothN:cp?G.mothN:0,carv:cp?G.carv:0,state:'play',fx:[],parts:[],shots:[],rings:[],cam:{x:0,y:0,sh:0},notes:cp?G.notes:{},cp:cp||null,rec:cp?G.rec:[],roads:cp?G.roads:0,chain:0,hint:null,hintT:0,slow:1,flash:0,
    caps:m(L.caps).map(c=>({...c,t:0,sq:0,dur:c.dur*(hard?.68:1)})), spiders:m(L.spiders).map((s,i)=>({...s,x0:s.x,d:i%2?1:-1,hp:2,dead:0,a:rnd(6)})), bats:m(L.bats).map(b=>({...b,wake:b.awake?1:0,wt:0,dead:0,a:rnd(6),cx:b.x,cy:b.h})), tites:m(L.tites).map(t=>({...t,s:0,t:0,y:0,vy:0})), conch:m(L.conch).map(c=>({...c,a:c.ang,uses:0,cool:0,sq:0})), crumble:L.crumble.map(c=>({x:c[0],w:c[1],h:c[2],t:0,s:0})), movers:m(L.movers).map(c=>({...c,x:c.x0,d:Math.sign(c.x1-c.x0),dx:0})),
    lamps:L.lamps.map(l=>({x:l[0],h:l[1],on:0})), moths:cp?G.moths:L.moths.map(q=>({x:q[0],h:q[1],got:0,a:rnd(6),s:1})), chest:m(L.chest).map(c=>({x:c[0],h:c[1],n:c[2],open:0})), hole:cp?G.hole:0, door:cp?G.door:0, cr:cp?G.cr:[{x:L.puzzle.c1[0],h:L.puzzle.c1[1],s:0,sq:0,a:0},{x:L.puzzle.c2[0],h:L.puzzle.c2[1],s:1,sq:0,a:0}], beam:0, sleepy:{x:11230,h:60,up:0,got:cp?G.sleepy.got:0},
    nl:{x:L.nyxlight.x0,on:0,sw:0,done:0}, echo:{x:L.echo.x0+400,h:L.echo.h,s:'roam',t:0,on:0,tx:0,th:0,cd:1.2,tilt:0,vis:0,seen:cp?G.echo.seen:0}, tide:{on:0,h:LEVEL.tide.h-140,t:0}, boss:null, fake:[0,0], quake:0};
  if(hard) for(const s of G.spiders) s.hp=3;
  if(cp) for(const l of G.lamps) if(l.x<=cp.x+1) l.on=1;
  const s=cp||{x:120,h:0}; P={x:s.x,y:YY(s.h),vx:0,vy:0,face:1,ground:true,hold:false,pressT:0,holdT:9,flutter:true,canCut:false,inv:0,hp:hard?4:6,max:hard?4:6,sx:s.x,sy:YY(s.h),carry:0,conch:null,fly:null,fireT:0,shootT:0,stepT:0,py:YY(s.h),anim:0,djT:9,landT:9,dead:0,noise:0,coy:0,buf:0,out:0};
  if(!cp){ Z=1; K=K0; VW=W/K; VH=H/K; } G.cam.x=Math.max(-8,P.x-VW*.4); G.cam.y=P.y-VH*.6; if(!cp&&!hard&&G.ghost===undefined) G.ghostI=0;
}
const sBk={}; let SOL=[]; function bucket(){ SOL=LEVEL.solids.map(s=>({x0:s.x0,x1:s.x1,y0:YY(s.h1),y1:YY(s.h0),brk:s.brk,door:s.door,thin:s.thin})); for(const k in sBk) delete sBk[k]; for(const s of SOL) for(let i=Math.floor((s.x0-60)/400);i<=Math.floor((s.x1+60)/400);i++) (sBk[i]=sBk[i]||[]).push(s); }
const near=x=>sBk[Math.floor(x/400)]||[], solid=s=>!(s.brk&&G.hole)&&!(s.door&&G.door>=1);
const lit=g=>G.caps.some(c=>c.grp===g&&c.t>0), litT=g=>G.caps.reduce((m,c)=>c.grp===g?Math.max(m,c.t):m,0);
function* tops(){ for(const l of LEVEL.ledges) yield {x:l[0],w:l[1],y:YY(l[2]),k:'l'}; for(const l of LEVEL.glow) if(litT(l[3])>0) yield {x:l[0],w:l[1],y:YY(l[2]),k:'g'}; for(const c of G.crumble) if(c.s<2) yield {x:c.x,w:c.w,y:YY(c.h),k:'c',o:c}; for(const m of G.movers) yield {x:m.x-m.w/2,w:m.w,y:YY(m.h),k:'m',o:m}; }

/* ---------- input ---------- */
const I={ax:0,jump:false,fire:false,stick:null,sx:0,sy:0,ids:{}}, keys={};
function press(){ if(!G||G.state!=='play') return; P.hold=true; P.pressT=0; if(P.carry>0||P.dead) return; if(P.conch){ launch(P.conch); return; }
  if(P.ground||P.coy>0){ P.vy=-T.jump; P.ground=false; P.coy=0; P.holdT=0; P.flutter=true; P.canCut=true; sfx('jump',.5,rnd(.96,1.06)); dust(P.x,P.y,5); }
  else if(P.flutter&&!P.fly){ P.flutter=false; P.canCut=false; P.vy=-T.dj; P.djT=0; P.holdT=9; sfx('flap',.6,1.1); puff(P.x,P.y-20,8,'#b8ffd2'); } else P.buf=.12; }
function release(){ if(P&&P.hold&&P.canCut&&P.vy<T.cutB) P.vy*=T.cut; if(P){ P.hold=false; P.canCut=false; } }
addEventListener('keydown',e=>{ if(e.repeat) return; keys[e.code]=1; unlock(); if(G&&G.state!=='play'&&(e.code==='Space'||e.code==='Enter')){ uiKey(); return; } if(['Space','ArrowUp','KeyW','KeyZ'].includes(e.code)) press(); if(['KeyX','KeyF','ShiftLeft','KeyJ'].includes(e.code)) I.fire=true; if(e.code==='Escape'||e.code==='KeyP') pause(); if(['Space','ArrowUp','ArrowDown','ArrowLeft','ArrowRight'].includes(e.code)) e.preventDefault(); });
addEventListener('keyup',e=>{ keys[e.code]=0; if(['Space','ArrowUp','KeyW','KeyZ'].includes(e.code)) release(); if(['KeyX','KeyF','ShiftLeft','KeyJ'].includes(e.code)) I.fire=false; });
let UI={jump:[0,0,0],fire:[0,0,0],pause:[0,0,0]};
function layout(){ const s=Math.min(1.15,Math.max(.86,Math.min(W,H)/400)), b=Math.max(18,safeB+8); UI.jump=[W-62*s-14-safeR,H-62*s-b,54*s]; UI.fire=[W-168*s-14-safeR,H-46*s-b,40*s]; UI.pause=[W-30-safeR,30+(W<H?safeT():0),20]; }
const safeT=()=>parseFloat(getComputedStyle(document.documentElement).getPropertyValue('--st'))||0;
const inC=(x,y,c,m=1.25)=>dist(x,y,c[0],c[1])<c[2]*m;
cv.addEventListener('touchstart',e=>{ e.preventDefault(); unlock(); for(const t of e.changedTouches){ const x=t.clientX,y=t.clientY; if(G.state!=='play'){ tapUI(x,y); continue; } if(inC(x,y,UI.pause,1.6)){ pause(); continue; } if(x<W*.45){ I.ids[t.identifier]='s'; I.stick=t.identifier; I.sx=x; I.sy=y; I.ax=0; I.px=x; I.py=y; } else { const f=dist(x,y,UI.fire[0],UI.fire[1])/UI.fire[2]<dist(x,y,UI.jump[0],UI.jump[1])/UI.jump[2]; I.ids[t.identifier]=f?'f':'j'; if(f) I.fire=true; else press(); } } },{passive:false});
cv.addEventListener('touchmove',e=>{ e.preventDefault(); for(const t of e.changedTouches) if(t.identifier===I.stick){ let d=(t.clientX-I.sx); if(Math.abs(d)>52){ I.sx+=d-Math.sign(d)*52; d=Math.sign(d)*52; } I.ax=clamp(d/34,-1,1); I.px=t.clientX; I.py=t.clientY; } },{passive:false});
const tend=e=>{ e.preventDefault(); for(const t of e.changedTouches){ const k=I.ids[t.identifier]; delete I.ids[t.identifier]; if(k==='s'&&I.stick===t.identifier){ I.stick=null; I.ax=0; } if(k==='j') release(); if(k==='f') I.fire=false; } }; cv.addEventListener('touchend',tend,{passive:false}); cv.addEventListener('touchcancel',tend,{passive:false});
cv.addEventListener('mousedown',e=>{ unlock(); if(G.state!=='play') tapUI(e.clientX,e.clientY); else if(inC(e.clientX,e.clientY,UI.pause,1.6)) pause(); });
document.addEventListener('visibilitychange',()=>{ if(document.hidden&&G&&G.state==='play') pause(); });

/* ---------- small effects ---------- */
function dust(x,y,n){ for(let i=0;i<n;i++) G.parts.push({x:x+rnd(-10,10),y,vx:rnd(-60,60),vy:rnd(-70,-10),t:0,l:rnd(.25,.5),r:rnd(2,5),c:'#9d93d8',g:120}); }
function puff(x,y,n,c,sp=120,r=4){ for(let i=0;i<n;i++){ const a=rnd(6.283),v=rnd(.4,1)*sp; G.parts.push({x,y,vx:Math.cos(a)*v,vy:Math.sin(a)*v,t:0,l:rnd(.3,.6),r:rnd(r*.5,r),c,g:0}); } }
function chunks(x,y,n,c){ for(let i=0;i<n;i++) G.parts.push({x:x+rnd(-20,20),y:y-rnd(20),vx:rnd(-190,190),vy:rnd(-320,-60),t:0,l:rnd(.5,.9),r:rnd(4,9),c,g:1200,sq:1}); }
const word=(x,y,t,c='#fff',s=20)=>G.fx.push({x,y,t:0,w:t,c,s}); const shake=v=>{ G.cam.sh=Math.max(G.cam.sh,v); };
const ring=(x,y,r,c,l=.7,w=5)=>G.rings.push({x,y,r,c,t:0,l,w});
const vib=n=>{ try{ navigator.vibrate&&navigator.vibrate(n); }catch(e){} };

/* ---------- things that happen ---------- */
function light(c){ const was=c.t>0; c.t=c.dur; c.sq=1; if(!was||c.boom){ sfx('boom',c.boom?.75:.5,c.boom?.9:1.25); shake(c.boom?5:2.5); } const y=YY(c.h+55*c.k); ring(c.x,y,c.boom?330:190,'#8ff7ea',.8,6); ring(c.x,y,c.boom?230:130,'#ffe98f',.6,4); puff(c.x,y,10,'#8ff7ea',160); for(const b of G.bats) if(b.grp&&b.grp===c.grp&&!b.wake){ b.wake=.001; b.wt=rnd(.15,.45); sfx('bat',.35,rnd(.9,1.2)); } if(c.grp==='z') wakeSleepy(); noise(c.x,c.h+40,1,c); if(G.boss) bossNoise(c); }
function wakeSleepy(){ const s=G.sleepy; if(s.up>0) return; s.up=2.6; sfx('bat',.6,1.5); word(s.x,YY(s.h+120),'!!!','#ffb0d6',30); if(!s.got){ s.got=1; for(let i=0;i<6;i++) G.moths.push({x:s.x-70+i*28,h:120+Math.sin(i)*20,got:0,a:rnd(6),s:0,extra:1}); } }
function noise(x,h,loud,src){ const e=G.echo; if(!e.on||G.boss) return; P.noise=1; if(e.s==='roam'&&(e.cd<=0||src)){ e.s='lock'; e.t=0; e.tx=clamp(x,LEVEL.echo.x0,LEVEL.echo.x1); e.th=h; e.src=src||null; sfx('screech',.55,1); ring(x,YY(h),120,'#ff9f8f',.6,5); } }
function hurt(n,kx){ if(P.inv>0||P.dead||P.carry>0||G.state!=='play') return false; P.hp-=n; P.inv=G.hard?.85:T.inv; G.hits++; P.vy=-330; P.vx=kx*210; P.ground=false; P.conch=null; P.fly=null; sfx('hurt',.7,1); shake(7); vib(40); puff(P.x,P.y-30,12,'#ff8a7a',190); G.flash=.25; if(P.hp<=0) die(); return true; }
function die(){ P.dead=.01; P.hp=0; P.vy=-460; P.vx=0; G.deaths++; sfx('gameover',.6,1); }
function fall(){ G.falls++; P.hp-=1; sfx('whoosh',.6,.8); shake(4); if(P.hp<=0){ die(); P.dead=.7; return; } P.carry=.85; P.cx=P.x; P.cy=P.y; P.vx=P.vy=0; P.conch=null; P.fly=null; P.inv=1.4; if(G.tide.on){ G.tide.on=0; G.tide.h=LEVEL.tide.h-140; P.sx=15220; P.sy=YY(60); } sfx('mothgold',.5,.8); }
function moth(m){ m.got=1; G.mothN+=1; G.chain=G.chainT>0?Math.min(14,G.chain+1):0; G.chainT=.7; sfx('moth',.4,Math.pow(2,[0,2,4,7,9,12,14,16,19,21,24,24,24,24,24][G.chain]/12)); puff(m.x,YY(m.h),5,'#fff3b8',80,3); }
function stomp(e,y,pts){ P.vy=-T.stomp; P.flutter=true; P.canCut=false; P.holdT=.12; P.ground=false; P.djT=9; G.combo=(G.combo||0)+1; const n=G.combo; sfx('pop',.6,.9+n*.09); puff(e.x,y,12,'#ffd1dc',170); vib(15); if(n>1){ word(e.x,y-24,'x'+n,'#ffdb5c',18+n*3); for(let i=0;i<Math.min(3,n-1);i++) G.moths.push({x:e.x+rnd(-20,20),h:-y+40+i*22,got:0,a:rnd(6),s:0,extra:1,home:.35}); } }
function solve(c,to,ang){ const dx=Math.abs(to[0]-c.x), dh=to[1]-c.h, a=Math.abs(Math.cos(ang*Math.PI/180)), tn=Math.tan((ang>90?180-ang:ang)*Math.PI/180), q=dx*tn-dh; const v=Math.sqrt(T.g*dx*dx/(2*a*a*Math.max(40,q))); return {vx:Math.sign(to[0]-c.x)*v*a,vy:-v*Math.sin((ang>90?180-ang:ang)*Math.PI/180),T:dx/(v*a)}; }
function launch(c){ let v; P.conch=null; c.cool=.45; c.sq=1; const alt=c.alt&&c.uses%2===1; if(c.spin){ const good=48, off=Math.abs(c.a-good); if(off<20) v=solve(c,c.to,good); else { const r=c.a*Math.PI/180; v={vx:Math.cos(r)*640,vy:-Math.sin(r)*640,T:.5}; } } else v=alt?solve(c,c.alt,124):solve(c,c.to,c.ang); c.uses++; P.x=c.x; P.y=YY(c.h)+20; P.vx=v.vx; P.vy=v.vy; P.fly={t:v.T*.93}; P.ground=false; P.flutter=true; P.canCut=false; P.holdT=9; P.hold=false; if(v.vx) P.face=Math.sign(v.vx); sfx('honk',.8,c.spin?1.12:1); word(c.x,YY(c.h+70),alt?'KNOOOH!':'HOOONK!','#ffcfa0',28); shake(5); ring(c.x,YY(c.h),150,'#ffcfa0',.5,5); puff(c.x+Math.sign(v.vx)*40,YY(c.h+40),14,'#ffe0c4',240); vib(25); noise(c.x,c.h,1); }

/* ---------- one step ---------- */
function step(){
  const g=G,p=P; g.t+=DT; if(g.state!=='play') return; if(g.chainT>0) g.chainT-=DT; g.time+=DT; if(g.flash>0) g.flash-=DT;
  let ax=I.ax; if(keys.ArrowLeft||keys.KeyA) ax=-1; if(keys.ArrowRight||keys.KeyD) ax=1; if(I.bot!==undefined) ax=I.bot; if(Math.abs(ax)<.18) ax=0;
  for(const m of g.movers){ const o=m.x; m.x+=m.d*m.spd*DT; const a=Math.min(m.x0,m.x1),b=Math.max(m.x0,m.x1); if(m.x>b){ m.x=b; m.d=-1; } if(m.x<a){ m.x=a; m.d=1; } m.dx=m.x-o; }
  world();
  if(p.dead){ p.dead+=DT; p.vy=Math.min(900,p.vy+T.g*.7*DT); p.y+=p.vy*DT; if(p.dead>1.5){ fresh(g.hard,g.cp||{x:120,h:0}); G.fade=1; } camera(); return; }
  if(p.inv>0) p.inv-=DT; if(p.noise>0) p.noise-=DT*2; p.djT+=DT; p.landT+=DT; p.shootT-=DT; if(p.fireT>0) p.fireT-=DT; if(p.coy>0) p.coy-=DT; if(p.buf>0) p.buf-=DT;
  if(g.rec&&!g.hard&&Math.round(g.time*60)%5===0&&g.rec.length<14000) g.rec.push(Math.round(p.x),Math.round(-p.y),p.face>0?1:0);
  if(p.carry>0){ p.carry-=DT; const t=ease(1-p.carry/.85); p.x=lerp(p.cx,p.sx,t); p.y=lerp(p.cy,p.sy-26,t)-Math.sin(t*3.14)*70; for(let i=0;i<2;i++) g.parts.push({x:p.x+rnd(-26,26),y:p.y-rnd(60),vx:rnd(-20,20),vy:rnd(-30,30),t:0,l:.5,r:3,c:'#fff3b8',g:0}); if(p.carry<=0){ p.vy=40; p.vx=0; } camera(); return; }
  if(p.conch){ const c=p.conch; p.x+=(c.x-p.x)*.35; p.y+=(YY(c.h)+22-p.y)*.35; p.vx=p.vy=0; fire(); camera(); return; }
  if(p.hold){ p.pressT+=DT; if(!p.ground&&p.flutter&&!p.fly&&p.pressT>T.adjHold&&p.vy>T.adjB&&p.vy<250){ p.flutter=false; p.canCut=false; p.vy=-T.adj; p.djT=0; p.holdT=9; sfx('flap',.55,1.1); puff(p.x,p.y-20,8,'#b8ffd2'); } }
  if(p.fly){ p.fly.t-=DT; if(p.fly.t<=0) p.fly=null; }
  if(!p.fly){ const tg=ax*T.run, a=(p.ground?T.ga:T.aa)*DT; if(p.vx<tg) p.vx=Math.min(tg,p.vx+a); else if(p.vx>tg) p.vx=Math.max(tg,p.vx-a); } if(ax>.1) p.face=1; else if(ax<-.1) p.face=-1;
  const hw=T.bw/2; p.x+=p.vx*DT; if(p.x<14) { p.x=14; p.vx=Math.max(0,p.vx); }
  for(const s of near(p.x)){ if(!solid(s)||!(p.x+hw>s.x0&&p.x-hw<s.x1&&p.y-2>s.y0&&p.y-T.bh<s.y1-1)) continue; const l=p.x+hw-s.x0, r=s.x1-(p.x-hw); if(Math.min(l,r)>40&&s.x1-s.x0>90) continue; if(l<=r) p.x=s.x0-hw; else p.x=s.x1+hw; p.vx=0; if(p.fly) p.fly=null; }
  let gr=T.g; if(p.hold&&p.vy<0&&p.holdT<T.holdT){ gr*=T.holdM; p.holdT+=DT; } p.py=p.y; const was=p.ground, vy0=p.vy; p.vy=Math.min(T.maxf,p.vy+gr*DT); p.y+=p.vy*DT; let land=null;
  for(const s of near(p.x)){ if(!solid(s)||!(p.x+hw>s.x0&&p.x-hw<s.x1)) continue; if(p.vy>=0&&p.py<=s.y0+1&&p.y>=s.y0){ p.y=s.y0; p.vy=0; land={k:'s'}; } else if(p.vy<0&&p.py-T.bh>=s.y1-1&&p.y-T.bh<s.y1){ p.y=s.y1+T.bh; p.vy=60; } }
  for(const o of tops()) if(p.x+hw>o.x&&p.x-hw<o.x+o.w&&p.vy>=0&&p.py<=o.y+2&&p.y>=o.y){ p.y=o.y; p.vy=0; land=o; }
  p.ground=!!land; if(land){ p.flutter=true; p.fly=null; g.combo=0; if(land.k==='m'){ p.x+=land.o.dx; } if(land.k==='c'&&land.o.s===0){ land.o.s=1; land.o.t=0; sfx('crack',.35,1.3); }
    if(!was){ p.landT=0; dust(p.x,p.y,4); if(vy0>250) sfx('step',.4,.8); if(onGravel()) gravelNoise(1); } if(land.k==='s'||land.k==='l'){ p.st=(p.st||0)+DT; if(p.st>.18&&!g.tide.on&&safeHere()){ p.sx=p.x; p.sy=p.y; } } else p.st=0; if(p.buf>0){ p.buf=0; press(); p.hold=p.hold&&true; } } else { p.st=0; if(was&&p.vy>=0) p.coy=.08; }
  if(p.ground&&Math.abs(p.vx)>40){ p.anim+=Math.abs(p.vx)*DT; p.stepT+=Math.abs(p.vx)*DT; if(p.stepT>62){ p.stepT=0; if(onGravel()) gravelNoise(0); else sfx('step',.16,rnd(.9,1.15)); } }
  hits(); fire(); camera();
  for(const q of LEVEL.notes) if(!g.notes[q.x0]&&p.x>q.x0&&p.x<q.x1){ g.notes[q.x0]=1; g.hint=q; g.hintT=0; sfx('chirp',.4,1); }
  if(g.hint){ g.hintT+=DT; if(g.hintT>4.6) g.hint=null; }
  if(p.x>5000&&p.x<7200) g.roads|=(p.y<YY(400)?2:1);
}
const onGravel=()=>LEVEL.gravel.some(q=>P.x>q[0]&&P.x<q[1]&&Math.abs(-P.y-q[2])<4);
function gravelNoise(b){ sfx('gravel',b?.7:.45,rnd(.9,1.1)); for(let i=0;i<4;i++) G.parts.push({x:P.x+rnd(-14,14),y:P.y,vx:rnd(-90,90),vy:rnd(-150,-40),t:0,l:.4,r:3,c:'#efe6c8',g:900}); ring(P.x,P.y-10,60,'#fff0c0',.4,4); noise(P.x,-P.y,1); }
function safeHere(){ for(const s of near(P.x)) if(s.brk&&P.x>s.x0-20&&P.x<s.x1+20) return false; for(const w of LEVEL.water) if(P.x>w[0]&&P.x<w[1]) return false; return true; }

function world(){ const g=G,p=P,h=-p.y;
  for(const c of g.caps){ if(c.t>0){ const o=c.t; c.t-=DT; if(o>2&&c.t<=2&&c.kind==='glow') c.warn=1; if(c.t<=0) sfx('ting',.15,.6); } if(c.sq>0) c.sq=Math.max(0,c.sq-DT*3); }
  for(const c of g.crumble){ if(c.s===1){ c.t+=DT; if(c.t>.62){ c.s=2; c.t=0; sfx('shatter',.4,1.2); chunks(c.x+c.w/2,YY(c.h),9,'#a98fff'); } } else if(c.s===2){ c.t+=DT; if(c.t>2.6&&!(p.x>c.x-20&&p.x<c.x+c.w+20&&Math.abs(h-c.h)<60)){ c.s=0; c.t=0; } } }
  for(const s of g.spiders){ if(s.dead){ s.dead+=DT; continue; } s.a+=DT*7; if(Math.abs(s.x0-p.x)>1300) continue; s.froze=0; if(s.dark) for(const c of g.caps) if(c.t>0&&c.kind==='glow'&&Math.abs(c.x-s.x)<330&&Math.abs(c.h-s.h)<150) s.froze=1; if(s.r&&!s.froze){ s.x+=s.d*(s.slow?34:g.hard?74:56)*DT; if(s.x>s.x0+s.r){ s.d=-1; } if(s.x<s.x0-s.r) s.d=1; } if(s.hit>0) s.hit-=DT; }
  for(const b of g.bats){ if(b.dead){ b.dead+=DT; if(b.dead>2.2){ b.dead=0; b.wt=.3; b.cx=b.x; b.cy=b.h+120; } else { b.vy=(b.vy||0)+900*DT; b.cy-=b.vy*DT; } continue; } b.a+=DT*(b.wake?15:2); if(b.wake){ if(b.wt>0) b.wt-=DT; else { b.wake=Math.min(1,b.wake+DT*2.2); b.vy=0; const tx=b.x+Math.sin(g.t*1.1+b.x)*14, th=b.h+Math.sin(g.t*2.1+b.x)*9; b.cx+=(tx-b.cx)*.08; b.cy+=(th-b.cy)*.08; } } else { b.cx=b.x; b.cy=roofAt(b.x,b.h)-34; } }
  for(const t of g.tites){ const auto=t.phase!==undefined; if(t.s===0){ t.t+=DT; if(auto?((g.t+t.phase*1.15)%2.3<DT&&Math.abs(t.x-p.x)<900):(Math.abs(p.x-t.x)<62&&h<t.top&&h>=t.floor-5&&t.t>.3)){ t.s=1; t.t=0; if(Math.abs(t.x-p.x)<500) sfx('crack',.3,.9); } } else if(t.s===1){ t.t+=DT; if(t.t>(auto?.55:.6)){ t.s=2; t.y=0; t.vy=0; } } else if(t.s===2){ t.vy+=1500*DT; t.y+=t.vy*DT; if(t.y>t.top-t.floor-78){ t.s=3; t.t=0; const y=YY(t.floor); chunks(t.x,y,9,'#8f86c9'); if(Math.abs(t.x-p.x)<600){ sfx('shatter',.5,.8); shake(4); } if(t.breaks&&!g.hole){ g.hole=1; sfx('boom',.7,.7); chunks(t.x-30,y+20,14,'#a79be6'); chunks(t.x+30,y+20,14,'#ffdb5c'); shake(9); } } } else { t.t+=DT; if(t.t>(auto?.9:2.4)){ t.s=0; t.t=0; t.grow=0; } } if(t.s===0) t.grow=Math.min(1,(t.grow===undefined?1:t.grow)+DT*2.5); }
  for(const c of g.conch){ if(c.cool>0) c.cool-=DT; if(c.sq>0) c.sq=Math.max(0,c.sq-DT*2.4); if(c.spin) c.a=20+62*Math.sin(g.t*(g.hard?2.3:1.65)); else { const t=c.alt&&c.uses%2===1?124:c.ang; c.a+=(t-c.a)*.12; } }
  for(const l of g.lamps) if(!l.on&&Math.abs(p.x-l.x)<34&&Math.abs(h-l.h)<70&&!p.dead){ l.on=.01; g.cp={x:l.x+8,h:l.h}; if(p.hp<p.max) p.hp=Math.min(p.max,p.hp+2); sfx('chime',.6,1); word(l.x,YY(l.h+120),'Saved!','#ffcf6a',22); puff(l.x,YY(l.h+70),14,'#ffcf6a',150); } else if(l.on>0&&l.on<1) l.on=Math.min(1,l.on+DT*2);
  for(const m of g.moths){ if(m.got) continue; m.s=Math.min(1,m.s+DT*4); m.a+=DT*9; const dx=p.x-m.x, dy=p.y-30-YY(m.h), d=Math.hypot(dx,dy); if(m.home){ m.home-=DT; if(m.home<=0) m.home=-1; } if((d<62||m.home===-1)&&!p.dead&&m.s>.6){ m.x+=dx/d*Math.min(d,420*DT); m.h-=dy/d*Math.min(d,420*DT); } if(d<24&&!p.dead&&m.s>.6) moth(m); }
  LEVEL.carv.forEach((c,i)=>{ const b=1<<c[2]; if(!(g.carv&b)&&dist(p.x,p.y-30,c[0],YY(c[1]))<46){ g.carv|=b; sfx('clear',.6,1.1); word(c[0],YY(c[1]+60),'Hidden carving!','#ffdb5c',24); puff(c[0],YY(c[1]),26,'#ffdb5c',260,6); ring(c[0],YY(c[1]),180,'#ffdb5c',.9,6); vib(60); } });
  for(const c of g.chest) if(!c.open&&Math.abs(p.x-c.x)<34&&Math.abs(h-c.h)<60){ c.open=.01; sfx('chime',.6,1.3); for(let i=0;i<c.n;i++) g.moths.push({x:c.x-50+i*9,h:c.h+70+Math.sin(i*1.7)*30,got:0,a:rnd(6),s:0,extra:1,home:.5+i*.04}); } else if(c.open&&c.open<1) c.open=Math.min(1,c.open+DT*3);
  const s=g.sleepy; if(s.up>0) s.up-=DT;
  // puzzle
  for(const c of g.cr){ if(c.sq>0) c.sq=Math.max(0,c.sq-DT*3); const tg=[-1.0,0,1.0][c.s]*(c===g.cr[0]?1:1); c.a+=(tg-c.a)*.18; } if(lit('p')&&!g.door){ g.beam=Math.min(3,g.beam+DT*4); if(g.beam>=1&&g.cr[0].s!==1) g.beam=Math.min(g.beam,2); if(g.beam>=3&&g.cr[1].s===0){ g.door=.001; sfx('clear',.6,.9); sfx('boom',.5,.7); shake(6); word(11020,YY(330),'Open!','#8ff7ea',28); } } else if(!g.door) g.beam=0; if(g.door>0&&g.door<1) g.door=Math.min(1,g.door+DT*.9);
  // fake walls
  LEVEL.fakes.forEach((f,i)=>{ const inn=p.x>14630&&p.x<15050&&h<210&&h>=50; g.fake[i]+=((inn?1:0)-g.fake[i])*.12; });
  nyxLight(); echo(); tide(); boss();
  for(const q of g.parts){ q.t+=DT; q.vy+=(q.g||0)*DT; q.x+=q.vx*DT; q.y+=q.vy*DT; } g.parts=g.parts.filter(q=>q.t<q.l); for(const q of g.fx) q.t+=DT; g.fx=g.fx.filter(q=>q.t<1.1); for(const q of g.rings) q.t+=DT; g.rings=g.rings.filter(q=>q.t<q.l); if(g.fade>0) g.fade-=DT*1.6;
}
function roofAt(x,h){ let m=1e9; for(const s of near(x)) if(x>=s.x0&&x<=s.x1&&-s.y1>=h) m=Math.min(m,-s.y1); return m>1e8?h+160:m; }

function hits(){ const g=G,p=P,h=-p.y,hw=T.bw/2;
  for(const c of g.caps){ const top=c.h+(c.kind==='bounce'?62:72)*c.k, r=46*c.k; if(Math.abs(p.x-c.x)<r&&p.vy>0&&-p.py>=top-6&&h<=top+4){ if(c.kind==='bounce'){ p.y=YY(top); p.vy=-c.v; p.ground=false; p.flutter=true; p.canCut=false; p.holdT=9; p.pressT=0; p.fly=null; p.djT=9; c.t=1.2; c.sq=1; sfx('bounce',.6,rnd(.95,1.1)); ring(c.x,YY(top),70,'#ff9fce',.4,5); puff(c.x,YY(top),7,'#ffb0d6',120); vib(12); if(c.loud) noise(c.x,c.h+30,1,c); } else if(c.t<=0||c.boom){ p.y=YY(top); p.vy=-430; p.flutter=true; p.ground=false; p.canCut=false; p.holdT=9; light(c); } } }
  for(const s of g.spiders){ if(s.dead||Math.abs(s.x-p.x)>60) continue; const top=s.h+44; if(Math.abs(s.x-p.x)<34&&h<top+6&&h>s.h-30){ if(p.vy>0&&-p.py>=top-16){ s.dead=.01; stomp(s,YY(top)); } else if(!s.froze) hurt(1,Math.sign(p.x-s.x)||1); } }
  for(const b of g.bats){ if(b.dead||b.wake<.5||Math.abs(b.cx-p.x)>60) continue; const top=b.cy+20; if(Math.abs(b.cx-p.x)<42&&h<top+8&&h>b.cy-60){ if(p.vy>0&&-p.py>=top-22){ b.dead=.01; b.vy=60; p.y=YY(top); stomp({x:b.cx},YY(top)); } else if(p.vy>-100||h<b.cy-30) hurt(1,Math.sign(p.x-b.cx)||1); } }
  for(const t of g.tites) if(t.s===2&&Math.abs(t.x-p.x)<26){ const tip=t.top-t.y-85; if(h+T.bh>tip&&h<tip+90) hurt(1,Math.sign(p.x-t.x)||1); }
  for(const s of LEVEL.spikes) if(p.x>s[0]&&p.x<s[1]&&h<s[2]+22&&h>s[2]-40){ puff(p.x,p.y-20,10,'#c9b8ff',160); fall(); return; }
  for(const w of LEVEL.water) if(p.x>w[0]&&p.x<w[1]&&h<w[2]-26&&h>w[2]-260){ for(let i=0;i<14;i++) g.parts.push({x:p.x+rnd(-20,20),y:YY(w[2]),vx:rnd(-120,120),vy:rnd(-360,-120),t:0,l:.7,r:4,c:'#9fe4ff',g:900}); sfx('splash',.6,1); fall(); return; }
  if(h<-520){ fall(); return; }
  for(const c of g.conch) if(c.cool<=0&&!p.conch&&dist(p.x,p.y-30,c.x,YY(c.h))<46+(p.fly?14:0)){ p.conch=c; p.fly=null; c.cool=0; sfx('pop',.4,.7); p.flutter=true; g.combo=0; p.hold=false; }
  for(const c of g.cr) if(Math.abs(p.x-c.x)<34&&p.vy>0&&-p.py>=c.h+44&&h<=c.h+54){ p.y=YY(c.h+54); p.vy=-430; p.flutter=true; p.ground=false; p.canCut=false; p.holdT=9; if(!g.door){ c.s=(c.s+1)%3; c.sq=1; g.beam=Math.min(g.beam,1); sfx('ting',.6,[.8,1,1.25][c.s]); puff(c.x,YY(c.h+50),8,'#c9b8ff',130); } }
}
function fire(){ const g=G,p=P; if((I.fire)&&p.fireT<=0&&!p.conch){ p.fireT=T.rate; p.shootT=.28; g.shots.push({x:p.x+p.face*24,y:p.y-37,vx:p.face*T.shot,vy:0,t:0}); sfx('shot',.3,rnd(.95,1.08)); }
  for(const s of g.shots){ s.t+=DT; let tg=null,bd=300; for(const c of g.caps) if(c.kind==='glow'){ const dx=c.x-s.x,dy=YY(c.h+50*c.k)-s.y; if(dx*s.vx>0&&Math.abs(dy)<150&&Math.abs(dx)<bd&&c.t<c.dur*.8){ bd=Math.abs(dx); tg=[dx,dy]; } } if(tg) s.vy+=((tg[1]/Math.max(60,Math.abs(tg[0]))*T.shot)-s.vy)*.22; s.x+=s.vx*DT; s.y+=s.vy*DT; let hit=false;
    for(const c of g.caps) if(c.kind==='glow'&&Math.abs(s.x-c.x)<40*c.k&&Math.abs(s.y-YY(c.h+45*c.k))<48*c.k){ if(c.t<c.dur-.4) light(c); hit=true; break; }
    if(!hit) for(const e of g.spiders) if(!e.dead&&Math.abs(s.x-e.x)<32&&s.y>YY(e.h+50)&&s.y<YY(e.h-4)){ hit=true; e.hp--; e.hit=.12; if(e.hp<=0){ e.dead=.01; sfx('pop',.5,1.2); puff(e.x,YY(e.h+25),12,'#ffb0c4',170); g.moths.push({x:e.x,h:e.h+50,got:0,a:0,s:0,extra:1,home:.4}); } else sfx('tap',.3,1.3); }
    if(!hit) for(const e of g.bats) if(!e.dead&&e.wake>=.5&&dist(s.x,s.y,e.cx,YY(e.cy))<34){ hit=true; e.dead=.01; e.vy=0; sfx('bat',.4,1.3); }
    if(!hit&&g.boss) hit=bossShot(s); const sl=g.sleepy; if(!hit&&Math.abs(s.x-sl.x)<28&&s.y>YY(130)&&s.y<YY(56)){ hit=true; wakeSleepy(); }
    if(!hit) for(const q of near(s.x)) if(solid(q)&&s.x>q.x0&&s.x<q.x1&&s.y>q.y0&&s.y<q.y1){ if(s.x>14640&&s.x<15040&&s.y>YY(205)) continue; hit=true; break; }
    if(hit){ s.t=9; puff(s.x,s.y,6,'#9dffc4',110,3); } } g.shots=g.shots.filter(s=>s.t<T.life); }

function nyxLight(){ const g=G,p=P,n=g.nl,L=LEVEL.nyxlight; if(n.done) { return; } if(!n.on){ if(p.x>L.x0-60&&p.x<L.x1){ n.on=1; n.x=Math.max(L.x0,p.x+60); n.w=1.4; } return; } if(p.x<L.x0-200||p.dead){ n.on=0; n.sw=0; return; } if(n.w>0) n.w-=DT; else { const lead=n.x-p.x; let v=(g.hard?176:150)*(lead>190?.12:lead>110?.6:lead<-40?1.65:1); n.x+=v*DT; } if(n.x>L.x1+60){ n.done=1; n.sw=0; return; } const out=Math.abs(p.x-n.x)>150; n.sw=clamp(n.sw+(out?DT/(g.hard?.7:1.0):-DT*2),0,1.2); if(n.sw>=1&&!p.carry){ if(hurt(1,Math.sign(n.x-p.x))) n.sw=.35; } }

function echo(){ const g=G,p=P,e=g.echo,L=LEVEL.echo; if(g.boss) return; const inz=p.x>L.x0-20&&p.x<L.x1+160; if(!inz){ if(e.on&&p.x>L.x1) { e.on=0; e.leave=1; } if(p.x<L.x0-200) e.on=0; e.vis=Math.max(0,e.vis-DT); return; } if(!e.on){ e.on=1; e.x=p.x+330; e.h=L.h; e.s='roam'; e.cd=1.5; if(!e.seen){ e.seen=1; sfx('growl',.6,1); } } e.vis=Math.min(1,e.vis+DT*.7); if(e.cd>0) e.cd-=DT; e.t+=DT; const spd=g.hard?1.3:1;
  if(e.s==='roam'){ const tx=p.x+Math.sin(g.t*.55)*250+30, th=L.h+Math.sin(g.t*1.3)*18; e.vx=clamp((tx-e.x)*1.6,-210,210); e.x+=e.vx*DT; e.h+=(th-e.h)*.05; e.tilt=e.vx*.0011; e.mouth=0; }
  else if(e.s==='lock'){ e.mouth=1; e.tilt*=.9; e.h+=(L.h+26-e.h)*.12; if(e.t>.72/spd){ e.s='dive'; e.t=0; e.ox=e.x; e.oh=e.h; sfx('whoosh',.7,.8); let th=e.th; if(!e.src) for(const o of tops()) if(o.k==='l'&&e.tx>o.x-4&&e.tx<o.x+o.w+4&&-o.y>e.th+40) th=Math.max(th,-o.y+12); e.th2=th+58; } }
  else if(e.s==='dive'){ const t=Math.min(1,e.t/(.42/spd)); e.x=lerp(e.ox,e.tx,t); e.h=lerp(e.oh,e.th2,t*t); e.tilt=(e.tx-e.ox)*.0011; if(dist(p.x,p.y-30,e.x,YY(e.h-20))<78&&t>.55) hurt(2,Math.sign(p.x-e.x)||1); if(t>=1){ e.s='stuck'; e.t=0; shake(9); sfx('thud',.7,1); dust(e.x,YY(e.th2-50),12); if(e.src){ e.dz=g.hard?2.2:3; word(e.x,YY(e.h+90),'?!','#e2ccff',30); if(e.src.kind==='bounce') e.dz=.28; } else e.dz=.55; } }
  else if(e.s==='stuck'){ e.tilt*=.8; e.mouth=e.src?.3:.7; if(dist(p.x,p.y-30,e.x,YY(e.h-20))<62&&e.t<.25) hurt(2,Math.sign(p.x-e.x)||1); if(e.t>e.dz){ e.s='rise'; e.t=0; e.ox=e.x; e.oh=e.h; } }
  else { const t=Math.min(1,e.t/.8); e.h=lerp(e.oh,L.h,ease(t)); if(t>=1){ e.s='roam'; e.cd=e.src&&e.src.kind==='bounce'?.05:.7; e.src=null; } } }

function tide(){ const g=G,p=P,L=LEVEL.tide,d=g.tide; if(!d.on){ if(p.x>L.at&&p.x<L.x1&&-p.y<700&&-p.y>=58&&!d.done&&!p.carry){ d.on=1; d.t=0; sfx('growl',.4,.6); sfx('splash',.8,.6); shake(8); g.hint={who:'N',t:'Flex! The sea is coming in! CLIMB!'}; g.hintT=0; } return; } d.t+=DT; const gap=-p.y-d.h; if(d.t>1.1) d.h=Math.min(L.top-70,d.h+(g.hard?80:L.spd)*(gap>420?1.7:gap>260?1.25:1)*DT); if(p.x>L.x1+60&&-p.y>=1200){ d.done=1; d.on=0; p.sx=16000; p.sy=YY(1210); return; } if(p.x<L.x1+10&&p.x>L.x0-30&&-p.y<d.h-22&&!p.carry&&!p.dead){ sfx('splash',.7,.9); fall(); } }

/* ---------- Old Echo's fight ---------- */
function boss(){ const g=G,p=P,L=LEVEL.boss; if(!g.boss){ if(p.x>L.x0+90&&-p.y>=L.h-5&&!g.won){ g.boss={hp:3,x:L.x0+640,h:L.h+520,s:'in',t:0,at:0,rings:[],caps:L.caps.map((x,i)=>{ const c={x,h:L.h,kind:'glow',grp:'B'+i,dur:4,k:1.05,t:0,sq:0,boom:1,boss:1}; g.caps.push(c); return c; }),rocks:L.caps.map(x=>({x,s:0,y:0,vy:0,t:0,g:1})),tilt:0,mouth:0,wall:0,flap:0}; g.echo.on=0; sfx('growl',.8,.8); shake(10); } return; }
  const b=g.boss; b.t+=DT; b.wall=Math.min(1,b.wall+DT*2); if(p.x<L.x0+14) { p.x=L.x0+14; } if(p.x>L.x1-14&&b.s!=='done') p.x=L.x1-14; const rnk=3-b.hp, sp=(g.hard?1.25:1)*(1+rnk*.13), mid=(L.x0+L.x1)/2;
  for(const r of b.rings){ r.t+=DT; r.x+=r.vx*DT; r.h+=(r.vh||0)*DT; if(Math.abs(p.x-r.x)<20&&-p.y<r.h+34&&-p.y+T.bh>r.h-30) hurt(1,Math.sign(r.vx)); } b.rings=b.rings.filter(r=>r.t<3&&r.x>L.x0-40&&r.x<L.x1+40);
  for(const r of b.rocks){ if(r.s===1){ r.vy+=1700*DT; r.y+=r.vy*DT; if(r.y>150){ r.s=2; r.t=0; sfx('shatter',.7,.7); chunks(r.x,YY(L.h+120),16,'#8f86c9'); shake(9); if(b.s==='crash'&&Math.abs(b.x-r.x)<70){ b.s='stun'; b.t=0; b.hitn=0; sfx('ting',.6,.5); } } } else if(r.s===2){ r.t+=DT; if(r.t>2.5&&b.s!=='stun'){ r.s=0; r.y=0; r.vy=0; r.g=0; } } r.g=Math.min(1,r.g+DT); }
  const over=()=>dist(p.x,p.y-30,b.x,YY(b.h-24))<92;
  if(b.s==='in'){ b.h+=(L.h+300-b.h)*.045; b.mouth=b.t>.9&&b.t<1.9?1:0; if(b.t>.9&&!b.r1){ b.r1=1; sfx('screech',.9,.8); shake(12); ring(b.x,YY(b.h),420,'#e2ccff',1,7); g.hint={who:'N',t:'She can\'t see you! Trick her with the noise!'}; g.hintT=0; } if(b.t>2.2){ b.s='hover'; b.t=0; b.n=0; } }
  else if(b.s==='hover'){ const tx=mid+Math.sin(g.t*.7*sp)*270; b.tilt=(tx-b.x)*.0009; b.x+=(tx-b.x)*.03; b.h+=(L.h+292+Math.sin(g.t*2)*14-b.h)*.05; b.mouth=0; if(b.t>(1.75/sp)){ b.t=0; b.n++; if(rnk>=1&&b.n%3===0){ b.s='swtell'; b.dir=p.x>mid?-1:1; sfx('growl',.6,1.2); } else { b.s='tell'; sfx('growl',.35,1.5); } } }
  else if(b.s==='tell'){ b.mouth=1; if(b.t>.42/sp){ const n=rnk>=2?3:rnk>=1?2:1; for(let i=0;i<n;i++) setT(i*.26,()=>{ if(!G.boss||G.boss!==b) return; const dx=p.x-b.x||1, T0=Math.max(.75,Math.abs(dx)/360), low=L.h+30; sfx('screech',.35,1.5); b.rings.push({x:b.x,h:b.h-10,vx:dx/T0*.9+Math.sign(dx)*(120+i*40),vh:(low-b.h+10)/T0,t:0}); setT(T0,()=>{ for(const r of b.rings) if(r.h<=low+14&&r.vh){ r.vh=0; r.h=low; r.vx=Math.sign(r.vx)*(250+rnk*20); } }); }); b.s='hover'; b.t=n*-.12; } }
  else if(b.s==='swtell'){ const sx=b.dir>0?L.x0+70:L.x1-70; b.x+=(sx-b.x)*.09; b.h+=(L.h+175-b.h)*.09; b.mouth=1; if(b.t>.95/sp){ b.s='swoop'; b.t=0; b.ox=b.x; sfx('whoosh',.8,.7); } }
  else if(b.s==='swoop'){ const t=b.t/(1.15/sp), ex=b.dir>0?L.x1-70:L.x0+70; b.x=lerp(b.ox,ex,clamp(t,0,1)); b.h=L.h+175-Math.sin(clamp(t,0,1)*3.14)*92; b.tilt=-b.dir*.18; if(Math.abs(p.x-b.x)<62&&-p.y<b.h+46&&-p.y+T.bh>b.h-62) hurt(1,b.dir); if(t>=1){ b.s='hover'; b.t=0; } }
  else if(b.s==='lock'){ b.mouth=1; b.h+=(L.h+320-b.h)*.1; if(b.t>.5/sp){ b.s='dive'; b.t=0; b.ox=b.x; b.oh=b.h; sfx('whoosh',.9,.7); } }
  else if(b.s==='dive'){ const t=Math.min(1,b.t/.4), c=b.cap; b.x=lerp(b.ox,c.x,t); b.h=lerp(b.oh,L.h+92,t*t); b.tilt=(c.x-b.ox)*.0009; if(over()&&t>.5) hurt(2,Math.sign(p.x-b.x)||1); if(t>=1){ b.s='crash'; b.t=0; shake(14); sfx('thud',.9,.8); sfx('boom',.5,.7); dust(b.x,YY(L.h),20); c.t=0; const r=b.rocks[c.i]; if(r.s===0&&r.g>.8){ r.s=1; r.y=0; r.vy=250; } } }
  else if(b.s==='crash'){ b.tilt*=.85; if(b.t>1){ b.s='hover'; b.t=0; } }
  else if(b.s==='stun'){ b.mouth=.2; b.tilt=Math.sin(g.t*6)*.05; const top=b.h+66; if(Math.abs(p.x-b.x)<84&&p.vy>0&&-p.py>=top-20&&-p.y<=top+6){ p.vy=-560; p.flutter=true; p.ground=false; p.holdT=9; bossHit(); } if(b.t>(g.hard?2.4:3.4)){ b.s='rise'; b.t=0; word(b.x,YY(b.h+100),'Hmph!','#e2ccff',26); } }
  else if(b.s==='rise'){ b.h+=(L.h+300-b.h)*.06; if(b.t>.9){ b.s='hover'; b.t=.4; b.n=0; } }
  else if(b.s==='done'){ b.mouth=0; if(b.t<2){ b.h+=(L.h+240-b.h)*.05; b.tilt=Math.sin(g.t*9)*.06; } else { b.h+=300*DT; b.x+=120*DT; } if(b.t>2.2&&!g.exit){ g.exit={x:L.x1-70,h:L.h+120,t:0}; sfx('boom',.9,.7); shake(16); chunks(L.x1-60,YY(L.h+120),30,'#8f86c9'); g.hint={who:'N',t:'FLEX! Jump on!'}; g.hintT=0; } if(g.exit){ const e=g.exit; e.t+=DT; if(e.t>.6&&dist(p.x,p.y-30,e.x,YY(e.h-40))<74) win(); } } }
const timers=[]; const setT=(s,f)=>timers.push({t:s,f,g:G}); function runT(){ for(const q of timers) q.t-=DT; for(let i=timers.length-1;i>=0;i--) if(timers[i].t<=0){ const q=timers.splice(i,1)[0]; if(q.g===G) q.f(); } }
function bossNoise(c){ const b=G.boss; if(!b||!c.boss) return; c.i=b.caps.indexOf(c); if(['hover','tell','swtell','in'].includes(b.s)&&!(b.s==='in'&&b.t<1.9)){ b.s='lock'; b.t=0; b.cap=c; sfx('screech',.6,1.05); } }
function bossHit(){ const b=G.boss,L=LEVEL.boss; b.hp--; sfx('pop',.9,.6); sfx('zap',.5,.7); shake(12); puff(b.x,YY(b.h+40),30,'#ffdb5c',300,7); word(b.x,YY(b.h+110),['Knocked out!','Two! One more!','One! Two to go!'][b.hp],'#ffdb5c',30); vib(70); G.slowT=.35; if(b.hp<=0){ b.s='done'; b.t=0; b.rings=[]; G.won=1; for(const c of b.caps) c.t=60; sfx('clear',.8,1); for(let i=0;i<10;i++) G.moths.push({x:b.x-90+i*20,h:L.h+150+rnd(60),got:0,a:rnd(6),s:0,extra:1,home:1+i*.08}); } else { b.s='rise'; b.t=0; } }
function bossShot(s){ const b=G.boss; if(!['stun','swoop','crash'].includes(b.s)||dist(s.x,s.y,b.x,YY(b.h))>80) return false; if(b.s==='stun'){ b.hitn=(b.hitn||0)+1; b.fl=.1; sfx('tap',.4,1+b.hitn*.08); if(b.hitn>=6) bossHit(); } return true; }
function goalsOf(){ return [G.carv===7,G.time<(G.hard?PAR*.9:PAR),G.falls+G.deaths===0]; }
let PAR=300;
function win(){ if(G.state!=='play') return; G.state='win'; G.wt=0; const q=goalsOf(), bits=(q[0]?1:0)|(q[1]?2:0)|(q[2]?4:0), kb=G.hard?'bestHard':'best', kg=G.hard?'goalsHard':'goals'; G.old=save[kb]; G.newBits=bits&~save[kg]; G.rec1=!save[kb]||G.time<save[kb]; if(G.rec1){ save[kb]=G.time; if(!G.hard){ best=G.rec; store.set('ghost',best); } } save[kg]|=bits; save.runs++; save.carv|=G.carv; save.roads=(save.roads||0)|G.roads; store.set('save',save); sfx('clear',.8,1); mus('win'); }

/* ---------- camera ---------- */
function camera(){ const c=G.cam,p=P; const zt=W>H?(G.boss&&!G.exit?1.36:G.echo.on&&!G.exit?1.34:1):1; if(Math.abs(zt-Z)>.0005){ const h0=VH, w0=VW; Z+=(zt-Z)*.035; K=K0/Z; VW=W/K; VH=H/K; c.x-=(VW-w0)*.4; c.y-=(VH-h0)*.7; } let fx=.40; if(p.face<0) fx=.54; let tx=p.x-VW*fx+clamp(p.vx*.16,-50,50), ty=p.y-VH*(W>H?.60:.50); if(G.boss&&VW>800) tx=(LEVEL.boss.x0+LEVEL.boss.x1)/2-VW/2; if(G.nl.on&&!G.nl.done) tx=lerp(p.x,G.nl.x,.3)-VW*.42; const e=G.echo; if(e.on&&W>H&&!G.boss) ty=p.y-VH*.71; if(G.boss) ty=W>H?(G.exit?p.y-VH*.6:YY(LEVEL.boss.h)-VH*.75):ty-60; tx=Math.max(-8,Math.min(tx,18500-VW)); c.x+=(tx-c.x)*.09; const dy=ty-c.y; c.y+=dy*(Math.abs(dy)>150?.12:p.ground||p.carry?.10:.055); if(c.sh>0) c.sh=Math.max(0,c.sh-22*DT); }
