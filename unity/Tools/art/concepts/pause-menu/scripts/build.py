import asyncio
from playwright.async_api import async_playwright
CSS='''
@font-face{font-family:Cz;src:url(Cinzel.ttf)}
*{box-sizing:border-box;margin:0;padding:0;font-family:Poppins,sans-serif}
.ph{position:relative;overflow:hidden;width:390px;height:844px;border-radius:44px;border:7px solid #0c0a14;background:#123}
.ls{width:844px;height:390px}
.bg{position:absolute;inset:-20px;background:url(bg.png) center/cover;filter:blur(5px) saturate(.85)}
.dk{position:absolute;inset:0;background:linear-gradient(#1a1030e0,#1a1030b8 45%,#140b26f2)}
.in{position:absolute;inset:0;padding:48px 18px 20px;display:flex;flex-direction:column;color:#fff2cc}
.cz{font-family:Cz;font-weight:800;letter-spacing:.5px}
.ttl{font-size:33px;text-align:center;color:#ffd983;text-shadow:0 2px 0 #3a1a10}
.sub{text-align:center;color:#d9cff0;font-size:14px;margin-top:-2px}
.stats{display:flex;justify-content:center;gap:9px;margin:14px 0 12px}
.pill{background:#1b1130e6;border:1.5px solid #6a4f86;border-radius:99px;padding:6px 13px;font-weight:600;font-size:15px;display:flex;gap:6px;align-items:center;color:#fff}
.card{background:#2b1c47f2;border:2px solid #edad52;border-radius:20px;padding:12px 14px;display:flex;gap:12px;align-items:center}
.card.q{border:1.5px solid #64508a;background:#24183df2}
.card small{display:block;font-size:12px;color:#ffd27a;font-weight:600}
.card b{display:block;font-size:17px;color:#fff;line-height:1.25;font-weight:600}.card p{font-size:13px;color:#d9cff0;line-height:1.35}
.mark{width:42px;height:42px;border-radius:50%;background:#e02a22;color:#fff;font-weight:800;font-size:25px;display:grid;place-items:center;flex:none;box-shadow:0 0 0 2.5px #fff}
.ic{width:46px;height:46px;border-radius:50%;background:#3d2b62;display:grid;place-items:center;flex:none}.ic img{max-width:33px;max-height:33px}
.grid{display:grid;grid-template-columns:1fr 1fr;gap:12px;margin:14px 0;flex:1}
.tile{background:linear-gradient(#3b2763,#281a47);border:2px solid #edad52;border-radius:22px;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:9px;position:relative;box-shadow:0 4px 0 #120a20}
.tile img,.tile svg{height:54px;max-width:84px;object-fit:contain}.tile span{font-size:18px;color:#fff2cc}
.new{position:absolute;top:9px;right:10px;background:#e02a22;color:#fff;border-radius:99px;font-size:11px;font-weight:700;padding:2px 9px}
.gold{background:linear-gradient(#fff2bd,#ffce6b 46%,#ffbd52 50%,#cc7829);color:#2a141a;border-radius:99px;height:64px;display:grid;place-items:center;font-size:27px;box-shadow:0 4px 0 #1a0a1a}
.two{display:flex;gap:12px;margin-top:13px}.pl{flex:1;height:44px;border-radius:99px;border:2px solid #edad52;background:#2b1c47;display:grid;place-items:center;font-size:15px}
.test{position:absolute;top:50px;right:18px;background:#0008;border:1.5px dashed #b9a9d8;color:#d9cff0;border-radius:99px;font-size:12px;padding:5px 12px;font-weight:600}
.bar{display:flex;align-items:center;justify-content:center;position:relative;height:46px;margin-bottom:12px}.bk{position:absolute;left:0;width:46px;height:46px;border-radius:50%;background:#2b1c47;border:2px solid #edad52;display:grid;place-items:center;font-size:24px;font-weight:700}
.play{position:absolute;right:0;width:46px;height:46px;border-radius:50%;background:linear-gradient(#ffe79a,#e59a3c);color:#2a141a;display:grid;place-items:center;font-size:19px}
.seg{display:flex;background:#1b1130e6;border-radius:99px;padding:4px;margin-bottom:13px}.seg div{flex:1;text-align:center;padding:8px;border-radius:99px;font-weight:600;font-size:15px;color:#d9cff0}.seg .on{background:#ffcd6c;color:#2a141a}
.items{display:grid;grid-template-columns:repeat(3,1fr);gap:10px}.it{background:#24183df2;border:1.5px solid #64508a;border-radius:18px;height:112px;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:7px;font-size:12.5px;text-align:center;color:#fff;font-weight:500;line-height:1.15}.it img{height:44px;max-width:60px;object-fit:contain}.it.sel{border:2.5px solid #ffcd6c;background:#3b2763}.it.no{opacity:.45;font-size:28px}
.nav{margin-top:auto;display:flex;justify-content:space-between;background:#1b1130f2;border:1.5px solid #6a4f86;border-radius:24px;padding:8px 10px}.nav div{width:50px;height:50px;border-radius:16px;display:grid;place-items:center}.nav .on{background:#4a3179;box-shadow:0 0 0 2px #edad52}.nav img,.nav svg{height:31px;max-width:40px;object-fit:contain}
.row{display:flex;align-items:center;justify-content:space-between;padding:0 4px 0 16px;height:46px;border-bottom:1px solid #4a3a6b;font-size:16px;color:#fff;font-weight:500}.row:last-child{border:0}.grp{background:#24183df2;border:1.5px solid #64508a;border-radius:20px;padding:0 12px 0 0;margin-bottom:12px}.h{font-size:13px;color:#ffd27a;font-weight:600;margin:0 0 5px 6px}
.sw{width:54px;height:30px;border-radius:99px;background:#ffcd6c;position:relative}.sw:after{content:"";position:absolute;right:3px;top:3px;width:24px;height:24px;border-radius:50%;background:#fff}.sw.off{background:#5b4c7c}.sw.off:after{right:auto;left:3px}
.dots{display:flex;gap:6px}.dots i{width:22px;height:12px;border-radius:9px;background:#5b4c7c}.dots .f{background:#ffcd6c}.val{color:#ffd27a;font-weight:600}

.sky{position:absolute;inset:0;background:linear-gradient(#1a1440 0,#3a2a78 24%,#7d4f9e 46%,#e58f74 66%,#ffcf83 78%,#ffe3a6 84%)}
.sky svg{position:absolute;inset:0;width:100%;height:100%}
.dim{position:absolute;inset:0;background:#170f2ee0}
.rib{position:absolute;left:-14px;height:52px;padding-left:28px;display:flex;align-items:center;gap:12px;color:#fff2cc;font-size:17px;filter:drop-shadow(0 3px 0 #140b26aa)}
.rib:before{content:"";position:absolute;inset:0;background:#edad52;clip-path:polygon(0 0,calc(100% - 26px) 0,100% 50%,calc(100% - 26px) 100%,0 100%)}
.rib:after{content:"";position:absolute;inset:2.5px 4.5px 2.5px 0;background:linear-gradient(#45307a,#2a1b4c);clip-path:polygon(0 0,calc(100% - 24px) 0,100% 50%,calc(100% - 24px) 100%,0 100%)}
.rib.on:after{background:linear-gradient(#fff2bd,#ffce6b 46%,#ffbd52 50%,#dd8d35)}.rib.on{color:#2a141a}
.rib span{font-family:Cz}.rib>*{position:relative;z-index:2}.rib svg,.rib img{width:36px;height:32px;object-fit:contain}
.dot{width:12px;height:12px;border-radius:50%;background:#e02a22;border:2px solid #fff}
.plate{background:#1f1538ee;border:2px solid #edad52;border-radius:18px;padding:8px 13px;color:#fff;font-size:13px}
.plate .n{font-size:16px;color:#ffd983}.gb{height:11px;border-radius:9px;background:#0d0820;overflow:hidden;margin-top:7px}.gb i{display:block;height:100%;width:70%;background:linear-gradient(90deg,#ff9d2e,#ffe27a)}
.info{display:flex;justify-content:space-between;background:#1f1538ee;border-radius:14px;padding:7px 15px;font-size:13.5px;font-weight:600;color:#fff;align-items:center}.info span{display:flex;gap:5px;align-items:center}
/* now */
.now .dk{background:#030d17db}.now .in{padding:44px 12px 18px;color:#fff}.now .t{font-size:25px;font-weight:700;text-align:center;color:#fff2cc;margin-bottom:8px}.now .rep{color:#fff;position:absolute;left:12px;top:47px;background:#29405c;border-radius:15px;font-size:12px;font-weight:600;padding:6px 12px}
.tabs{display:flex;gap:6px}.tabs div{flex:1;height:42px;border-radius:12px;background:#29405c;display:grid;place-items:center;font-size:13.5px;font-weight:600}.tabs .on{background:#f2c24d;color:#1f1a0d}
.ob{background:#1f334d;border-radius:12px;height:77px;margin-top:7px;padding:7px 10px;display:flex;gap:10px}.ob .ic{width:44px;height:44px}.ob b{font-size:14.5px;font-weight:600;display:flex;justify-content:space-between}.ob b i{font-style:normal;color:#ffdb80}.ob p{font-size:11.5px;color:#d6edff;line-height:1.3}
.tr{display:flex;gap:4px;margin-top:10px}.tr div{flex:1;height:44px;border-radius:20px;background:#3a3f95;font-size:6.6px;font-weight:600;display:grid;place-items:center;text-align:center;overflow:hidden}
.f1{height:44px;border-radius:22px;background:#e69e1f;display:grid;place-items:center;font-weight:600;font-size:16px;margin-top:10px}
.sheet{display:inline-flex;gap:44px;padding:30px 40px 40px;background:#1c1630;align-items:flex-start}.cap{color:#ffd983;font-size:24px;text-align:center;margin-bottom:14px;font-weight:600}.v{display:inline-block}
'''
MAP='<svg viewBox="0 0 64 54"><path d="M3 9l18-6 22 6 18-6v42l-18 6-22-6-18 6z" fill="#f2dca8" stroke="#1b1226" stroke-width="3.4" stroke-linejoin="round"/><path d="M21 3v42M43 9v42" stroke="#b58a55" stroke-width="2.5"/><path d="M10 38q8-14 17-9t15-8" fill="none" stroke="#d9402f" stroke-width="3.2" stroke-dasharray="5 4"/><path d="M46 12l9 9m0-9l-9 9" stroke="#d9402f" stroke-width="4" stroke-linecap="round"/></svg>'
OUT='<svg viewBox="0 0 64 54"><path d="M20 4l-15 9 6 13 7-3v27h28V23l7 3 6-13-15-9q-12 9-24 0z" fill="#7b4be0" stroke="#1b1226" stroke-width="3.4" stroke-linejoin="round"/><path d="M32 18l8 8-8 9-8-9z" fill="#ffb347" stroke="#1b1226" stroke-width="2.6"/></svg>'
GOAL='<svg viewBox="0 0 64 54"><path d="M14 3v48" stroke="#1b1226" stroke-width="9" stroke-linecap="round"/><path d="M14 3v48" stroke="#c98f4e" stroke-width="4" stroke-linecap="round"/><path d="M17 6h37l-9 11 9 11H17z" fill="#e8402f" stroke="#1b1226" stroke-width="3.4" stroke-linejoin="round"/></svg>'
import math
def gear():
    p=[]
    for i in range(32):
        a=math.pi*2*(i-.5)/32; r=24 if i%4<2 else 18; p.append(f'{32+r*math.cos(a):.1f},{27+r*math.sin(a):.1f}')
    return '<svg viewBox="0 0 64 54"><polygon points="'+' '.join(p)+'" fill="#b9c4dc" stroke="#1b1226" stroke-width="3.4" stroke-linejoin="round"/><circle cx="32" cy="27" r="8" fill="#3b2763" stroke="#1b1226" stroke-width="3.2"/></svg>'
GEAR=gear(); im=lambda n:f'<img src="{n}.png">'
H='<svg width="17" height="16" viewBox="0 0 24 22"><path d="M12 21C-6 9 4-3 12 5c8-8 18 4 0 16z" fill="%s"/></svg>'
MOTH='<svg width="22" height="17" viewBox="0 0 30 22"><path d="M15 9C9-2 0 0 2 9c1 6 7 7 12 4M15 9c6-11 15-9 13 0-1 6-7 7-12 4" fill="#5b8cff" stroke="#1b1226" stroke-width="1.6"/><ellipse cx="15" cy="12" rx="2.6" ry="7" fill="#fff"/></svg>'
T=[('MAP',MAP,''),('BAG',im('pot'),''),('GUNS',im('hornet'),''),('OUTFITS',OUT,'<div class="new">New</div>'),('GOALS',GOAL,''),('SETTINGS',GEAR,'')]
stats='<div class="stats"><div class="pill">'+(H%'#ff4d5e')*5+'</div><div class="pill">'+H%'#ffc829'+'4</div><div class="pill">'+MOTH+'312</div></div>'
tiles=lambda:''.join(f'<div class="tile">{i}{n}<span class="cz">{t}</span></div>' for t,i,n in T)
nxt='<div class="card"><div class="mark">!</div><div><small>Next in the story</small><b>Beat the alien camps &nbsp;2/4</b><p>Tap to see it on the map</p></div></div>'
wrap=lambda c,k='':f'<div class="ph {k}">'+('<div class="bg"></div><div class="dk"></div>' if k=='now' else sky(390,844,664)+'<div class="dim"></div>')+c+'</div>'

import random
def sky(w,h,g):
    r=random.Random(4); st=''.join(f'<circle cx="{r.uniform(0,w):.0f}" cy="{r.uniform(0,h*.36):.0f}" r="{r.uniform(.6,1.7):.1f}" fill="#fff6d8" opacity="{r.uniform(.4,1):.2f}"/>' for _ in range(46))
    def hills(y,a,c,k): 
        p=[f'0,{h}']+[f'{x},{y+a*math.sin(x/w*6.3*k+k)+a*.4*math.sin(x/w*17+k):.0f}' for x in range(0,w+9,8)]+[f'{w},{h}']; return f'<polygon points="{" ".join(p)}" fill="{c}"/>'
    def tree(x,y,z,c): return f'<path d="M{x-5*z} {y}l{2*z} {-46*z}h{6*z}l{2*z} {46*z}z" fill="#3b2348"/><ellipse cx="{x}" cy="{y-56*z}" rx="{26*z}" ry="{19*z}" fill="{c}"/><ellipse cx="{x-15*z}" cy="{y-46*z}" rx="{17*z}" ry="{13*z}" fill="{c}"/><ellipse cx="{x+16*z}" cy="{y-46*z}" rx="{18*z}" ry="{13*z}" fill="{c}"/>'
    return f'<div class="sky"><svg viewBox="0 0 {w} {h}" preserveAspectRatio="none">{st}<circle cx="{w*.72}" cy="{g-h*.27}" r="{min(w,h)*.33}" fill="#fff1c6" opacity=".18"/><circle cx="{w*.72}" cy="{g-h*.27}" r="{min(w,h)*.27}" fill="#fff1c6"/>{hills(g-34,9,"#a5627f",1)}{tree(w*.06,g-16,.9,"#6b3f78")}{tree(w*.94,g-12,1.1,"#6b3f78")}{hills(g-6,7,"#5d3a70",1.6)}{hills(g+22,5,"#3c2858",.8)}</svg></div>'
def rib(k,y,w,on): t,i,n=T[k]; return f'<div class="rib cz {"on" if on else ""}" style="top:{y}px;width:{w}px">{i}<span>{t}</span>{"<div class=dot></div>" if n else ""}</div>'
def ribs(y,st,w0): return ''.join(rib(k,y+k*st,w0+(26 if k==0 else 0),k==0) for k in range(6))
HS=(H%'#ff4d5e')
plates='<div class="plate" style="flex:1"><div class="n cz">FLEX</div>'+HS*5+'</div><div class="plate" style="flex:1"><div class="n cz">NYX</div><div class="gb"><i></i></div></div>'
info='<div class="info"><span>'+MOTH+'312</span><span>'+H%'#ffc829'+'4</span><span>World 1: 30%</span><span>2 h 14 min</span></div>'
nx2='<div class="card" style="padding:8px 12px;border-radius:16px"><div class="mark" style="width:30px;height:30px;font-size:18px">!</div><div><b style="font-size:14.5px;white-space:nowrap">Beat the alien camps 2/4</b></div></div>'
home='<div class="ph">'+sky(390,844,590)+f'<div style="position:absolute;left:20px;top:46px"><div class="ttl cz" style="text-align:left;font-size:34px">PAUSED</div><div class="sub" style="text-align:left;color:#fff">Frog Village</div></div><img src="nyxc.png" style="position:absolute;right:-30px;top:64px;width:246px"><img src="flex.png" style="position:absolute;right:0;top:196px;height:384px"><div style="position:absolute;right:10px;top:568px;width:190px;height:18px;border-radius:50%;background:#1a0f2e66;z-index:0"></div>{ribs(186,64,198)}<div style="position:absolute;left:14px;right:14px;bottom:18px;display:flex;flex-direction:column;gap:8px">{nx2}<div style="display:flex;gap:8px">{plates}</div>{info}<div class="gold cz" style="height:54px;font-size:24px">KEEP PLAYING</div></div><div class="test">Test</div></div>'
side='<div class="ph ls">'+sky(844,390,318)+f'<div style="position:absolute;left:26px;top:12px;display:flex;gap:14px;align-items:baseline"><div class="ttl cz" style="font-size:27px">PAUSED</div><div class="sub" style="color:#fff">Frog Village</div></div><div style="position:absolute;left:0;top:0;zoom:.86">{ribs(70,58,232)}</div><img src="nyxc.png" style="position:absolute;left:212px;top:34px;width:212px"><img src="flex.png" style="position:absolute;left:398px;top:26px;height:330px"><div style="position:absolute;right:18px;top:62px;width:250px;display:flex;flex-direction:column;gap:9px">{nx2}<div style="display:flex;gap:8px">{plates}</div><div style="zoom:.86">{info}</div><div class="gold cz" style="height:54px;font-size:22px">KEEP PLAYING</div></div><div class="test" style="top:14px;right:24px">Test</div></div>'
def nav(k): return '<div class="nav">'+''.join(f'<div class="{"on" if i==k else ""}">{x[1]}</div>' for i,x in enumerate(T))+'</div>'
top=lambda t:f'<div class="bar"><div class="bk"><svg width="18" height="22" viewBox="0 0 18 22"><path d="M14 2L4 11l10 9" fill="none" stroke="#fff2cc" stroke-width="4" stroke-linecap="round" stroke-linejoin="round"/></svg></div><div class="ttl cz" style="font-size:28px">{t}</div><div class="play">▶</div></div>'
its=[('beam','Tractor Beam'),('frog','Frog whistle'),('race','Sky feather'),('nyx','The Spin'),('notei','Treasure drawings'),('shell','Shell'),('pearl','Moon Pearl'),(None,''),(None,'')]
bag=wrap(f'<div class="in">{top("BAG")}<div class="seg"><div class="on">Items</div><div>Treasures</div></div><div class="items">'+''.join(f'<div class="it {"sel" if i==0 else ""} {"" if a else "no"}">{im(a)+b if a else "?"}</div>' for i,(a,b) in enumerate(its))+f'</div><div class="card" style="margin-top:14px"><div class="ic">{im("beam")}</div><div><b>Tractor Beam</b><p>Hold BEAM to grab heavy things. Press it again to throw them.</p></div></div>{nav(1)}</div>')
def g(i,n,p,c='q'): return f'<div class="card {c}" style="margin-bottom:9px;padding:9px 12px"><div class="ic">{im(i)}</div><div style="flex:1"><b style="font-size:15.5px">{n}</b></div><div class="val">{p}</div></div>'
goals=wrap(f'<div class="in">{top("GOALS")}<div class="seg"><div class="on">Goals</div><div>Clues</div></div>'+f'<div class="card" style="margin-bottom:12px;flex-wrap:wrap"><div class="mark">!</div><div style="flex:1"><small>Next in the story</small><b>Beat the alien camps</b></div><div class="val">2/4</div><p style="width:100%">Their green lights feed the ship\'s shield.</p><div class="gold cz" style="width:100%;height:44px;font-size:17px">SHOW ON MAP</div></div>'+g('atom','Find the particle accelerator','Done')+g('frog','Bring home 3 lost frogs','1/3')+g('race','Win the sky race','0/1')+g('ship','Pull down the moth ship','Last')+nav(4)+'</div>')
dots=lambda n:'<div class="dots">'+''.join(f'<i class="{"f" if i<n else ""}"></i>' for i in range(4))+'</div>'
sett=wrap(f'<div class="in">{top("SETTINGS")}<div class="h">Game</div><div class="grp"><div class="row">Difficulty<span class="val">Normal ›</span></div><div class="row">Nyx\'s speed{dots(2)}</div><div class="row">Flex\'s speed{dots(2)}</div></div><div class="h">Picture</div><div class="grp"><div class="row">Glow<div class="sw"></div></div><div class="row">Soft lightning<div class="sw off"></div></div><div class="row">Transformation scene<div class="sw"></div></div><div class="row">Level looks<div class="sw"></div></div></div><div class="grp"><div class="row">How to play<span class="val">›</span></div><div class="row">Back to the village<span class="val">›</span></div><div class="row">Title screen<span class="val">›</span></div><div class="row" style="color:#ff9a90">Start over<span>›</span></div></div>{nav(5)}</div>')
def ob(i,c,n,p,t): return f'<div class="ob"><div class="ic" style="background:{c}">{im(i)}</div><div style="flex:1"><b>{n}<i>{p}</i></b><p>{t}</p></div></div>'
r=lambda L:'<div class="tr">'+''.join(f'<div>{x}</div>' for x in L)+'</div>'
now=wrap('<div class="in"><div class="t">Paused</div><div class="tabs"><div class="on">Objectives</div><div>Map</div><div>Clues</div><div>Bag</div></div>'+ob('camp','#38a86b','Beat the alien camps','2/4','Green lights shine over their camps. You can see them from the air.')+ob('atom','#855cdb','Find the accelerator','0/1','It blew off the Greys\' ship when Flex broke out, and fell somewhere.')+ob('frog','#5ca833','Bring home 3 lost frogs','1/3','Three singers are missing from the frog village\'s choir.')+ob('race','#e09924','Win the sky race','0/1','Rings of light float between the islands in the sky.')+ob('ship','#3d80a8','Pull down the moth ship','0/1','The Greys\' ship, with all the moths inside.')+'<div style="margin-top:auto"></div>'+r(['5: wind','5: bark','5: branch','5: climb','5: bed','5: storm','5: nest','5: R2','5: R3','5: sky','5: end'])+r(['4: ride','4: roots','4: foot','4: room','4: tale','4: chase','4: top','4: camp'])+r(['Level 1','Level 2','2: tube','2: wave','2: cave','2: hall','2: song','2: Echo','2: shaft','3: bog','3: river','3: reeds','3: fall','3: heron'])+'<div class="f1">Test: fill Nyx\'s bar</div><div style="display:flex;gap:10px;margin-top:10px"><div class="f1" style="flex:.62;background:#45b366;margin:0;height:50px;border-radius:25px">Keep playing</div><div class="f1" style="flex:.38;background:#4d6180;margin:0;height:50px;border-radius:25px">Settings</div></div></div><div class="rep">Play report</div>','now')
v=lambda c,x:f'<div class="v"><div class="cap">{c}</div>{x}</div>'
S={'pause-1':v('Now',now)+v('New',home),'pause-2':v('Bag',bag)+v('Goals',goals)+v('Settings',sett),'pause-3':v('Phone held sideways',side)}
async def main():
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path='/usr/bin/google-chrome'); pg=await b.new_page(viewport={'width':1500,'height':1000},device_scale_factor=2)
        for n,h in S.items():
            open(n+'.html','w').write(f'<style>{CSS}</style><body style="background:#1c1630"><div class="sheet" id="s">{h}</div>'); await pg.goto(f'file:///tmp/pm/{n}.html'); await pg.wait_for_timeout(400); await pg.locator('#s').screenshot(path=n+'.jpg',type='jpeg',quality=92)
        await b.close()
asyncio.run(main())
