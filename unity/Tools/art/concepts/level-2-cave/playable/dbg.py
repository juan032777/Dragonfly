import sys,asyncio,json; from playwright.async_api import async_playwright
async def main():
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--allow-file-access-from-files','--no-sandbox']); pg=await b.new_page(viewport=dict(width=932,height=430)); pg.on('pageerror',lambda e:print('ERR',str(e)[:300])); await pg.add_init_script('window.MANUAL=1;window.NOSOUND=1;window.BL=[]'); await pg.goto('file:///tmp/gr/cave/index.html'); await pg.wait_for_function('window.READY'); await pg.add_script_tag(path='bot.js'); print(await pg.evaluate(open(sys.argv[1]).read())); await b.close()
asyncio.run(main())
