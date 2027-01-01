# LEVEL 5, the boss for the game: La Misteriosa (P's yes: Dec 31, 2026, 10:03 pm). Same rig and shapes as rig_owl.py, fewer triangles, one small picture of flat colours, and six more clips.
# Two pictures for two moods, same mesh: OwlPalette.bytes (red eyes, red cracks) and OwlPaletteFree.bytes (gold eyes, healed in gold). Fade from one to the other.
# Usage: python3 owl_lite.py <Art/Characters> <Resources/Realm>   writes GreatOwlLite.fbx, HeartglowLite.fbx and the two pictures (64 x 2: colours, then glows, RGBA)
import sys, os, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import night_lite as N, rig_owl as O
from rig_common import *
w3 = lambda x=0, y=0, z=0: ('w', x, y, z); up = lambda z, y=0: ('loc', 0, z, y); S = lambda f, n, k=1, o=0: math.sin(math.tau * k * f / n + o)
def face(lid=0, brow=0, jaw=0, soft=-.05, old=O.face):          # in rig_owl.py the eyelids turn the wrong way (a blink opens them wider); here 78 is shut. And the big pupils wait a bit deeper inside
    if soft > 0: lid, soft = (lid, .05) if lid > 60 else (lid * .3 - 7, soft)          # soft eyes are wide open; nothing pokes through a shut lid
    F = old(lid, brow, jaw, soft); F['lid_p'] = F['lid_n'] = ('w', lid * 1.15, 0, 0); return F
O.face = face
def more(arm):
    O.owl_actions(arm); W, F = O.wings, O.face
    # the gust: wings far back, then forward with everything she has; the wind leaves at 12, 28 and so on (every 16)
    back = {**W(0, -32, -20, 0, -12, -10, 0, 0, -8), **F(0, -6, 12), 'body': w3(-10), 'root': up(.15), 'head': w3(8), 'tail': w3(8)}; fwd = {**W(0, -4, 50, 0, 2, 38, 0, 2, 30), **F(0, -6, 30), 'body': w3(14), 'root': up(-.05), 'head': w3(-6), 'tail': w3(-6)}
    action(arm, 'Gust', 32, {0: back, 12: fwd, 16: back, 28: fwd, 32: back})
    cloak = lambda f, n: {**W(0, 4, 62, 0, 4, 58, 0, 48, 26), 'body': w3(10 + S(f, n)), 'root': up(.04 + .04 * S(f, n)), 'tail': w3(0)}
    # in the dark: the blink tells the real eyes from the fake ones
    action(arm, 'CloakBlink', 30, {f: {**cloak(0, 80), **F(l, 8, 0), 'head': w3(8)} for f, l in ((0, 0), (5, 78), (9, 78), (15, 0), (30, 0))}, loop=False)
    # a feather hit the heart: wings down, head swings, eyes half shut
    st = lambda f, n: {**W(0, 20 + 2 * S(f, n), 20, 0, 24 + 2 * S(f, n, 1, 1), 16, 0, 16, 10), **F(20 + 6 * S(f, n, 2), 6, 8), 'body': w3(14 + 2 * S(f, n), 3 * S(f, n)), 'root': up(.02), 'head': w3(16 + 4 * S(f, n, 1, .7), 14 * S(f, n), 6 * S(f, n, 1, 1.5)), 'tail': w3(3 * S(f, n))}
    action(arm, 'Stunned', 64, {f: st(f, 64) for f in range(0, 65, 8)})
    # free, and she knows him: wings folded, big soft eyes, looking down. Almost: one wing comes out to go round him, stops, goes back
    soft = F(8, -24, 0, .125); wt = lambda f, n: {**cloak(f, n), **soft, 'head': w3(9 + 1.5 * S(f, n), 4 * S(f, n, 1, .8), 0)}
    r = {f: wt(f, 120) for f in range(0, 121, 10)}; r[63] = {**wt(63, 120), **F(78, -24, 0, .125)}; r[60] = wt(60, 120); r[67] = wt(67, 120); action(arm, 'Watch', 120, r)
    out_ = {**wt(0, 120), **W(0, 2, 44, 0, 6, 40, 0, 36, 40), 'body': w3(12), 'head': w3(13, 8, 0)}; out_ = {**out_, **{k: v for k, v in wt(0, 120).items() if k.endswith('_n') and k.split('_')[0] in ('arm', 'fore', 'hand')}}
    action(arm, 'Almost', 100, {0: wt(0, 120), 34: out_, 58: {**out_, 'head': w3(15, 10, 0)}, 84: {**wt(0, 120), **F(70, -24, 0, .125)}, 92: {**wt(0, 120), **F(70, -24, 0, .125)}, 100: wt(0, 120)}, loop=False)
N.CELLS.clear(); N.WHO['GreatOwlLite'] = (O.build, more, 24000); N.WHO['HeartglowLite'] = (O.build_clamp, lambda arm: action(arm, 'Still', 2, {0: {}, 2: {}}), 1600)
if __name__ == '__main__':
    out, res = sys.argv[1:3]; N.lite('GreatOwlLite', out, True); N.lite('HeartglowLite', out, True); hx = lambda h: [int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)]; assert len(N.CELLS) <= 64
    for mood, file in (('wrong', 'OwlPalette'), ('free', 'OwlPaletteFree')):
        rows = [], []
        for i in range(64):
            name, c, e, s = N.CELLS[i] if i < len(N.CELLS) else ('', [0, 0, 0], [0, 0, 0], 0); q = O.MOOD[mood].get(name.split('_')[-1]) if name.startswith('GreatOwl') else None
            if q: c, e, s = hx(q[0]), hx(q[1]), q[2]
            rows[0].extend([int(v * 255) for v in c[:3]] + [255]); rows[1].extend([min(255, int(v * 255 * min(1, s * .6))) for v in e[:3]] + [255])
        open(os.path.join(res, file + '.bytes'), 'wb').write(bytes(rows[0] + rows[1]))
    print(len(N.CELLS), [(i, c[0]) for i, c in enumerate(N.CELLS)])
