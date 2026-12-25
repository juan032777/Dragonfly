import sys,asyncio; from playwright.async_api import async_playwright
async def main():
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--allow-file-access-from-files','--no-sandbox']); pg=await b.new_page(viewport=dict(width=430,height=932) if 'p' in sys.argv else dict(width=932,height=430)); errs=[]; pg.on('pageerror',lambda e:errs.append(str(e))); pg.on('console',lambda m:errs.append(m.text) if m.type=='error' else None)
        await pg.add_init_script('window.MANUAL=1;window.NOSOUND=1'); await pg.goto('file:///tmp/gr/cave/index.html'); await pg.wait_for_function('window.READY'); 
        for i,x in enumerate(sys.argv[1].split(';')):
            x,h=x.split(','); await pg.evaluate(f'fresh(false);P.x={x};P.y=-({h});P.sx=P.x;P.sy=P.y;G.cam.x=P.x-370;G.cam.y=P.y-260;for(let i=0;i<20;i++)step();draw()'); await pg.wait_for_timeout(500); await pg.evaluate('draw()'); await pg.screenshot(path=f's{i}.png')
        print(errs[:5]); await b.close()
asyncio.run(main())
