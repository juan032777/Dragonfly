import asyncio; from playwright.async_api import async_playwright
async def main():
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--allow-file-access-from-files','--no-sandbox'])
        for n,(w,h) in dict(l=(844,390),p=(390,844)).items():
            c=await b.new_context(viewport=dict(width=w,height=h),device_scale_factor=2,has_touch=True,is_mobile=True); pg=await c.new_page(); er=[]; pg.on('pageerror',lambda e:er.append(str(e))); await pg.add_init_script('window.MANUAL=1;window.NOSOUND=1'); await pg.goto('file:///tmp/gr/cave/index.html'); await pg.wait_for_function('window.READY')
            async def S(k,js): 
                await pg.evaluate(js+';draw()'); await pg.wait_for_timeout(500); await pg.evaluate('draw()'); await pg.screenshot(path=f'pg_{n}_{k}.png')
            await S('title','1'); await S('play',"fresh(false);P.x=12500;P.y=-60;P.sx=P.x;P.sy=P.y;G.cam.x=P.x-300;G.cam.y=P.y-260;for(let i=0;i<150;i++)step()")
            await S('boss',"fresh(false);P.x=17700;P.y=-1230;P.sx=P.x;P.sy=P.y;G.cam.x=P.x-300;G.cam.y=P.y-260;for(let i=0;i<330;i++)step()")
            await S('pause',"G.state='pause'"); await S('win',"G.state='play';G.time=251;G.carv=7;G.mothN=120;win();for(let i=0;i<90;i++)draw()")
            print(n,er[:3])
        await b.close()
asyncio.run(main())
