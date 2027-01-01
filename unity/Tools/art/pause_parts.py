# The pause menu's pictures (claude/pause-menu.md, P's yes of Jan 1): ribbons, icons, moon, hills. Drawn from the same SVG and CSS as concepts/pause-menu/scripts/build.py.
# python3 pause_parts.py   -> Assets/FlexNyx/Resources/Realm/Pause*.png
import asyncio, math, os, re
from playwright.async_api import async_playwright
HERE=os.path.dirname(os.path.abspath(__file__)); OUT=HERE+'/../../Assets/FlexNyx/Resources/Realm/'
src=open(HERE+'/concepts/pause-menu/scripts/build.py').read(); ns={'math':math}
exec(src[src.index("MAP='<svg"):src.index("im=lambda")],ns)
def cell(svg,i): return f'<div style="position:absolute;left:{i%4*128+4}px;top:{i//4*128+10}px;width:120px;height:108px">{svg.replace("<svg ","<svg width=120 height=108 ",1)}</div>'
BACK='<svg viewBox="-9 -2.25 36 32.4"><path d="M14 4L4 14l10 10" fill="none" stroke="#fff2cc" stroke-width="4" stroke-linecap="round" stroke-linejoin="round"/></svg>'
PLAY='<svg viewBox="0 0 64 57.6"><path d="M21 11v36l28-18z" fill="#2a141a" stroke="#2a141a" stroke-width="5" stroke-linejoin="round"/></svg>'
GO='<svg viewBox="-9 -2.25 36 32.4"><path d="M5 5l8 9-8 9" fill="none" stroke="#ffd27a" stroke-width="3.6" stroke-linecap="round" stroke-linejoin="round"/></svg>'
icons=''.join(cell(s,i) for i,s in enumerate([ns['MAP'],ns['OUT'],ns['GOAL'],ns['GEAR'],BACK,PLAY,GO]))
def rib(y,w,on):
    h=52; p=lambda i,t: f'0,{y+t} {w-26-(0 if not i else 1.4)},{y+t} {w-(0 if not i else 4.2)},{y+26} {w-26-(0 if not i else 1.4)},{y+h-t} 0,{y+h-t}'
    return f'<polygon points="{p(0,0)}" fill="#140b26" opacity=".6" transform="translate(0 3)"/><polygon points="{p(0,0)}" fill="#edad52"/><polygon points="{p(1,2.6)}" fill="url(#{"g" if on else "d"})"/>'
ribs='<svg width="226" height="116" viewBox="0 0 226 116"><defs><linearGradient id="d" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#45307a"/><stop offset="1" stop-color="#2a1b4c"/></linearGradient><linearGradient id="g" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#fff2bd"/><stop offset=".46" stop-color="#ffce6b"/><stop offset=".5" stop-color="#ffbd52"/><stop offset="1" stop-color="#dd8d35"/></linearGradient></defs>'+rib(1,226,True)+rib(59,200,False)+'</svg>'
moon='<svg width="512" height="512" viewBox="0 0 512 512"><circle cx="256" cy="256" r="254" fill="#fff1c6" opacity=".18"/><circle cx="256" cy="256" r="208" fill="#fff1c6"/></svg>'
w,h=1024,320
def hills(y,a,c,k): return '<polygon points="'+' '.join([f'0,{h}']+[f'{x},{y+a*math.sin(x/w*6.3*k+k)+a*.4*math.sin(x/w*17+k):.1f}' for x in range(0,w+9,8)]+[f'{w},{h}'])+f'" fill="{c}"/>'
def tree(x,y,z,c): return f'<path d="M{x-5*z} {y}l{2*z} {-46*z}h{6*z}l{2*z} {46*z}z" fill="#3b2348"/><ellipse cx="{x}" cy="{y-56*z}" rx="{26*z}" ry="{19*z}" fill="{c}"/><ellipse cx="{x-15*z}" cy="{y-46*z}" rx="{17*z}" ry="{13*z}" fill="{c}"/><ellipse cx="{x+16*z}" cy="{y-46*z}" rx="{18*z}" ry="{13*z}" fill="{c}"/>'
hill=f'<svg width="{w}" height="{h}" viewBox="0 0 {w} {h}">{hills(140,20,"#a5627f",1)}{tree(70,196,2.0,"#6b3f78")}{tree(955,206,2.4,"#6b3f78")}{hills(206,16,"#5d3a70",1.6)}{hills(268,11,"#3c2858",.8)}</svg>'
async def main():
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path='/usr/bin/google-chrome')
        for n,html,W,H,k in(('PauseIcons',icons,512,256,1),('PauseRibbons',ribs,226,116,3),('PauseMoon',moon,512,512,1),('PauseHills',hill,w,h,1)):
            pg=await b.new_page(viewport={'width':W,'height':H},device_scale_factor=k); await pg.set_content(f'<body style="margin:0;background:transparent">{html}'); await pg.screenshot(path=OUT+n+'.png',omit_background=True); await pg.close()
        await b.close()
asyncio.run(main())
