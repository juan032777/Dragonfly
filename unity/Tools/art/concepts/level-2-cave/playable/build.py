import json,sys,os
t=open('tpl.html').read(); d=open('data.js').read() if os.path.exists('data.js') and '--plain' not in sys.argv else ''
open('index.html','w').write(t.replace('/*LEVEL*/',open('level.json').read()).replace('/*DATA*/',d))
