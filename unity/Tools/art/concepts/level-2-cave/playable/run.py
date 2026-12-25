import sys,asyncio,json; from playwright.async_api import async_playwright
road=sys.argv[1]; hard='true' if 'hard' in sys.argv else 'false'; fast='true' if 'fast' in sys.argv else 'false'; at=[a for a in sys.argv if a.startswith('at=')]
AT={2:(7700,60),3:(9500,60),4:(10240,60),5:(11480,60),6:(15130,60),7:(16000,1210),8:(17090,1230)}
A=int(at[0][3:]) if at else 0
st='P.x=P.sx=%d;P.y=P.sy=-%d;G.cp={x:%d,h:%d};'%(AT[A]*2) if A in AT else ''
if A==3: st+='G.nl.done=1;'
async def main():
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--allow-file-access-from-files','--no-sandbox']); pg=await b.new_page(viewport=dict(width=932,height=430)); pg.on('pageerror',lambda e:print('ERR',str(e)[:300])); await pg.add_init_script('window.MANUAL=1;window.NOSOUND=1;window.BL=[]'); await pg.goto('file:///tmp/gr/cave/index.html'); await pg.wait_for_function('window.READY'); await pg.add_script_tag(path='bot.js')
        await pg.evaluate(f"fresh({hard});{st}window.BOT=bot('{road}',{{fast:{fast},at:{A},trace:1}});window.tick=n=>{{let d=false;for(let i=0;i<n&&!d;i++){{ if(BOT.next().done) d=true; step(); runT(); }} return d;}}")
        for k in range(60):
            d=await pg.evaluate('tick(600)')
            if d: break
        r=await pg.evaluate("({BL,t:G.time,f:G.falls,d:G.deaths,h:G.hits,m:G.mothN,c:G.carv,x:P.x,y:-P.y,s:G.state})")
        for q in r['BL']: print(q)
        print({k:v for k,v in r.items() if k!='BL'}); await pg.evaluate('draw()'); await pg.screenshot(path='end.png'); await b.close()
try: asyncio.run(main())
except Exception as e: print('EXC',str(e)[:500])
