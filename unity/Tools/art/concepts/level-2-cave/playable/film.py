import asyncio; from playwright.async_api import async_playwright
async def main():
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--allow-file-access-from-files','--no-sandbox']); pg=await b.new_page(viewport=dict(width=932,height=430),device_scale_factor=1.5); await pg.add_init_script('window.MANUAL=1;window.NOSOUND=1;window.BL=[]'); await pg.goto('file:///tmp/gr/cave/index.html'); await pg.wait_for_function('window.READY'); await pg.add_script_tag(path='bot.js'); await pg.evaluate("fresh(false);window.BOT=bot('high',{fast:false,at:0,trace:1});window.tick=n=>{let d=false;for(let i=0;i<n&&!d;i++){ if(BOT.next().done) d=true; step(); runT(); } return d;}")
        k=0
        while k<400:
            d=await pg.evaluate('tick(90)'); await pg.evaluate('draw()'); await pg.wait_for_timeout(60); await pg.evaluate('draw()'); await pg.screenshot(path=f'film/{k:03d}.jpg',type='jpeg',quality=90); k+=1
            if d: break
        print(k, await pg.evaluate('[G.state,G.time,G.falls]')); await b.close()
asyncio.run(main())
