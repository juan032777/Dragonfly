import sys,json,re,ast; p='/tmp/gr/mvout/'
for f,n in zip('f1 f2 f3 gm f6 f8 f9 f10 fa fb'.split(),'01_the_lullaby 02_the_alien_ship 03_run_playable 04_goodbye_bolt 05_the_fall 06_the_spark 07_the_voice_in_the_water 08_half_a_song owl_before owl_after'.split()):
    s=open(f+'.py').read(); m=re.search(r'SUB=(\[.*?\])\s*(?:[;\n]|$)',s,re.S); L=ast.literal_eval(m.group(1)) if m else []
    if not m:
        m=re.search(r"post\([^\n]*?(\[\(.*?\)\])",s); L=ast.literal_eval(m.group(1)) if m else []
    j=json.load(open(p+n+'.json')); j['subtitles']=[dict(start=q[0],end=q[1],text=q[-1]) for q in L]; json.dump(j,open(p+n+'.json','w'),separators=(',',':')); print(n,j['seconds'],L)
