"""Sings every line in several ways (same voice) and keeps the take a speech listener understands best."""
import json, re, difflib, numpy as np, voice2 as V, words as W
from test_h import hear
VO = {'am_fenrir': .75, 'am_liam': .25}; U = 60 / W.BPM
T = """do you remember when the world was wide|and every little road was ours to find|you took my hand and we began to run|right into the morning sun|and if i ever lose my way|i will hear you call my name|stay wild stay wild with me with me|stay wild stay wild don't let go of me|we can stay here living young wild and free|so won't you just stay wild with me with me|when the night comes down and the stars all hide|i'll be the light on your side|let your wings spread out if you want to be free|so won't you just stay wild with me with me|stay wild stay wild with me with me|stay wild stay wild don't let go of me|we can stay here living young wild and free|so won't you just stay wild with me with me|stay wild with me""".split('|')
L = [(n, t0, b) for n, t, s in W.SONG for t0, b in W.breaths(t, s)[0]]; assert len(L) == len(T); import make as M
nrm = lambda s: re.sub(r"[^a-z ]", "", s.lower()).split(); B = 'stkpfθhʃʧʤzdɡb'
O = [(B, 2, 60, 11), (B + 'mn', 2, 60, 11), (B, 4, 20, 9), (B + 'mn', 4, 20, 9), (B, 3, 110, 13), (B + 'mnð', 3, 110, 13), ('stkpfθh', 2, 60, 8), (B, 5, 40, 15), ('', 0, 60, 11), (B + 'ð', 3, 5, 11)]; done = {}; P = json.load(open('takes.json')); NEW = (32.0, 40.0, 47.5, 55.0, 88.0, 120.0, 168.0)
for (n, t0, b), t in zip(L, T):
    if t0 not in (88.0, 120.0, 168.0): continue
    if t in done: P[str(t0)] = done[t]; continue
    b = [(c, v.replace('I', 'aɪ').replace('W', 'aʊ'), a, m, n_, w) for c, v, a, m, n_, w in b]; best = None
    for o in O:
        V.SPL, V.GAIN, V.ROW, V.CAP = o; x = V.line(b, U, VO, -12, M.BASE[n])[0]; r = np.random.default_rng(1); q = []
        for z in (0, .03): h = hear(np.pad(x, 6000) + z * abs(x).max() * r.standard_normal(len(x) + 12000)); q.append(difflib.SequenceMatcher(None, nrm(t), nrm(h)).ratio())
        if best is None or sum(q) > best[0]: best = (sum(q), o, h)
        if sum(q) > 1.99: break
    P[str(t0)] = done[t] = best[1]; print(t0, round(best[0] / 2, 2), best[1], '|', t, '|', best[2], flush=True)
json.dump(P, open('takes.json', 'w'))
