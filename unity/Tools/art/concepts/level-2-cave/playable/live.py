import asyncio,subprocess,sys; from playwright.async_api import async_playwright
U=sys.argv[1] if len(sys.argv)>1 else 'http://127.0.0.1:8765/index.html'
async def main():
    async with async_playwright() as p:
        b=await p.chromium.launch(executable_path='/usr/bin/google-chrome',args=['--no-sandbox','--autoplay-policy=no-user-gesture-required']); c=await b.new_context(viewport=dict(width=844,height=390),device_scale_factor=2,has_touch=True,is_mobile=True,ignore_https_errors=True); pg=await c.new_page(); er=[]; pg.on('pageerror',lambda e:er.append(str(e))); pg.on('response',lambda r:er.append(f'{r.status} {r.url}') if r.status>=400 else None)
        await pg.goto(U); await pg.wait_for_function('window.READY',timeout=60000); await pg.wait_for_timeout(600); cd=await c.new_cdp_session(pg)
        async def T(t,pts): await cd.send('Input.dispatchTouchEvent',dict(type=t,touchPoints=[dict(x=x,y=y,id=i) for i,x,y in pts]))
        bt=await pg.evaluate("BTN.map(b=>b.slice(0,5))"); print(bt); q=bt[0]; await T('touchStart',[(9,q[1]+q[3]/2,q[2]+q[4]/2)]); await T('touchEnd',[]); await pg.wait_for_timeout(1500); print(await pg.evaluate("({s:G.state,ac:ac&&ac.state,buf:Object.keys(BUF).length,snd:Object.keys(SOUNDS).length,cur:curM&&curM.n,x:P.x})"))
        J=await pg.evaluate('[UI.jump,UI.fire,UI.pause]'); await T('touchStart',[(1,90,300)]); await T('touchMove',[(1,140,300)]); await pg.wait_for_timeout(700); print('ran',await pg.evaluate('[P.x,I.ax]')); y0=await pg.evaluate('P.y'); await T('touchStart',[(1,140,300),(2,J[0][0],J[0][1])]); await pg.wait_for_timeout(250); print('jumped',await pg.evaluate('P.y')-y0); await T('touchEnd',[(1,140,300)]); await T('touchStart',[(1,140,300),(3,J[1][0],J[1][1])]); await pg.wait_for_timeout(200); print('shots',await pg.evaluate('[G.shots.length,I.fire]')); await T('touchEnd',[]); await pg.wait_for_timeout(300); print('stopped',await pg.evaluate('[I.ax,I.fire]')); 
        await T('touchStart',[(5,J[2][0],J[2][1])]); await T('touchEnd',[]); await pg.wait_for_timeout(300); print(await pg.evaluate("[G.state,BTN.map(b=>b[0])]"))
        print('ms/draw',await pg.evaluate("(()=>{G.state='play';const t=performance.now();for(let i=0;i<40;i++)draw();cx.getImageData(0,0,1,1);return (performance.now()-t)/40})()")); print(er[:6]); await b.close()
asyncio.run(main())
