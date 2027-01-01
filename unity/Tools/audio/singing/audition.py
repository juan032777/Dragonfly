"""Sings every line of the lead several times and keeps the take that is understood best (a speech listener writes down what it hears) and is most in tune."""
import pickle, re, difflib, numpy as np; from test_h import hear; import singer as S, words as W
U=60/W.BPM; TXT="""do you remember when the world was wide|and every little road was ours to find|you took my hand and we began to run|right into the morning sun|and if i ever lose my way|i will hear you call my name|stay wild stay wild with me|we don't have to be anything but free|when the night comes down and the stars all hide|i'll be the light on your side|stay wild stay wild don't let go|when we're older and we're miles apart|there's a wild wild place in my heart|stay wild stay wild don't let go|when we're older and we're miles apart|there's a wild wild place in my heart|stay wild""".split('|')
L=[b for n,t,s in W.SONG for b in W.breaths(t,s)[0]]; assert len(L)==len(TXT),(len(L),len(TXT)); P={}
nrm=lambda s:re.sub(r"[^a-z ]","",s.lower().replace("'cause","")).split()
KNOWN={16:6,24.:3,32.:1,40.:6,47.5:0,55.:6,63:0,71.:0,79.5:0,87.5:0,95:3,103.5:3,111.5:3,143:0}   # takes chosen on Jan 1
for (t0,b),t in zip(L,TXT):
    b=[(c,v.replace('I','aI'),a,m,n,w) for c,v,a,m,n,w in b]; best=None
    for k in ([KNOWN[t0]] if t0 in KNOWN else range(8)):
        x,pre,q=S.line(b,U,{'am_fenrir':1} if k<6 else {'am_fenrir':.7,'am_michael':.3},-12,(.5,.25)[k%2],.24,int(t0)+1+50*k,(3,1,2)[k%3]); h=hear(np.pad(x,(6000,6000))); r=difflib.SequenceMatcher(None,nrm(t),nrm(h)).ratio(); sc=r-.25*q['q']
        if best is None or sc>best[0]: best=(sc,r,q['q'],h,k,x,pre)
        if r>.99 and q['q']<.35: break
    P[(t0,0)]=(best[5],best[6]); print(t0,[round(best[i],2) for i in (1,2)],best[4],'|',t,'|',best[3],flush=True)
pickle.dump(P,open('pick.pkl','wb'))
