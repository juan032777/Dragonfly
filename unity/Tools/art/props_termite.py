# The termites of the Hollow Tree, new look (Dec 27). P couldn't tell termites from ants, so: chubby cream body WITHOUT a waist, big round orange head,
# oversized jaws, wood in the mouth. Same way of building as props_adventure.py (Unity metres: x forward, y up, z to the side; feet at y 0).
# Usage: python3 props_termite.py <Art/Environments/Realm> <Resources/Realm> [Name1,Name2]   writes the whole palette, old colours in their old places
#   Termite, TermiteSoldier      whole, same size, place and direction as the old Termite (looks along +x)
#   TermiteFar                   light one for the crowds (dark run, swarm, dark door)
#   QueenBody, QueenHead, QueenJaw, QueenLeg   the Queen in the new colours, same shapes and origins; they replace the old files
#   Termite<W|S>Body, Head, Jaw, Leg    the same two in parts, so the near ones can chew and walk; where each part goes: PARTS below
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import props_realm as P
from props_realm import uu, R
import props_adventure as A
from props_ship import Ship
# colours: at the end of props_adventure.py, so whichever of the two runs last writes the same whole palette (256 names at most, nearly full)
# where the parts sit in the whole one (x, y, z); jaws and legs are made for the +z side, the other side is the same part mirrored (scale z -1)
PARTS = {'W': dict(head=(.30, .43, 0), jaw=(.27, -.17, .17), legs=[(-.22, .22, .22), (-.02, .22, .24), (.16, .22, .20)]), 'S': dict(head=(.30, .50, 0), jaw=(.36, -.20, .23), legs=[(-.24, .24, .26), (-.02, .24, .28), (.17, .24, .24)])}
def mv(b, fn, at, flip=False):
    """Builds a part and puts it in its place (mirrored for the other side)."""
    n0, f0 = len(b.v), len(b.f); fn(b); q = uu(*at); m = -1 if flip else 1; ax = [i for i in range(3) if abs(uu(0, 0, 1)[i]) > .5][0]
    for i in range(n0, len(b.v)): v = list(b.v[i]); v[ax] *= m; b.v[i] = tuple(v[k] + q[k] for k in range(3))
    if flip: b.f[f0:] = [(tuple(reversed(f[0])),) + tuple(f[1:]) for f in b.f[f0:]]
def belly(b, c, A0, B0, seg, n):
    """A fat grub's belly along x: soft rolls with a darker crease between them, a bit heavier below."""
    ring_, col = [], []
    for i in range(seg):
        for u, dent, k in ((0.0, .87, 'tband'), (.30, 1.0, 'tcream'), (.72, 1.0, 'tcream')): t = (i + u) / seg; ring_.append((t, dent)); col.append(k)
    ring_.append((1.0, 1.0)); rows = []
    for t, dent in ring_:
        x = -1 + 2 * t; r = math.sqrt(max(.045, 1 - abs(x) ** 2.3)) * (dent if 0 < t < 1 else .9); rows.append([len(b.v) + q for q in range(n)])
        for q in range(n): a = (q + .5) / n * math.tau; y = math.sin(a); b.v.append(tuple(uu(c[0] + x * A0, c[1] + y * r * B0 * (1.0 if y > 0 else 1.05), c[2] + math.cos(a) * r * B0)))
    sh = lambda q: max(0, min(3, int(1.7 + 1.5 * math.sin((q + 1) / n * math.tau) + b.rnd.uniform(-.35, .35))))
    for i in range(len(rows) - 1):
        for q in range(n): p = (q + 1) % n; f = (rows[i][q], rows[i][p], rows[i + 1][p], rows[i + 1][q]); b.f.append((f, col[i], sh(q)))
    b.f.append((tuple(reversed(rows[0])), 'tband', 1)); b.f.append((tuple(rows[-1]), 'tband', 1))
def body(b, k=1.0, far=False):
    b.jit = .05; cx, cy = -.42 * k, .40 * k; belly(b, (cx, cy, 0), .52 * k, .38 * k, 3 if far else 5, 7 if far else 14)
    b.egg((.05 * k, .37 * k, 0), (.25 * k, .29 * k, .30 * k), 'tcream', 1); b.egg((.10 * k, .47 * k, 0), (.19 * k, .22 * k, .27 * k), 'tband', 1)          # no waist: the chest is nearly as thick as the belly
def leg(b, k=1.0): b.jit = .05; b.rod([(0, 0, 0), (0, .05 * k, .17 * k), (.02 * k, -.20 * k, .21 * k)], [.062 * k, .058 * k, .05 * k], 'tband', 5); b.egg((.05 * k, -.205 * k, .21 * k), (.085 * k, .035 * k, .06 * k), 'thead2', 1)
def head(b, sold=False):
    """Origin at the neck. The worker is round, orange and a bit cross-eyed; the soldier is a big dark block with angry brows."""
    b.jit = .05; h, h2 = ('shead', 'clay') if sold else ('thead', 'thead2'); k = 1.28 if sold else 1.0
    b.egg((.10 * k, .06 * k, 0), (.34 * k, .33 * k, .36 * k), h, 2); b.egg((.29 * k, -.07 * k, 0), (.17 * k, .15 * k, .25 * k), h2, 1); b.egg((.41 * k, -.13 * k, 0), (.075 * k, .06 * k, .12 * k), 'mouthd', 1)
    for s in (-1, 1):
        if sold:
            b.egg((.39, .19, s * .20), (.11, .12, .12), 'white', 2, bias=1); b.egg((.485, .175, s * .185), (.04, .06, .05), 'dark', 1); b.rod([(.50, .22, s * .06), (.46, .33, s * .22), (.34, .38, s * .36)], [.05, .065, .035], 'tjaw', 6)
        else:
            y, r = (.20, .135) if s > 0 else (.18, .115); b.egg((.30, y, s * .16), (.10, r, r * .92), 'white', 2, bias=1); b.egg((.385, y + .01, s * .135), (.035, .06, .05), 'dark', 1); b.egg((.405, y + .035, s * .135 + .02), (.015, .018, .016), 'white', 1, bias=1)
        q = lambda u: ((.12 + .24 * u) * k, (.33 + .30 * u - .10 * u * u) * k, s * (.12 + .13 * u) * k); b.rod([q(0), q(.5), q(1)], .016 * k, 'tjaw', 4)
        for i in range(4 if not sold else 3): b.egg(q((i + 1) / 4 if not sold else (i + 1) / 3), (.034 * k, .032 * k, .032 * k), h2 if i % 2 else 'tcream', 1)          # straight strings of beads, not an ant's bent feelers
def jaw(b, sold=False):
    b.jit = .05; k = 1.75 if sold else 1.0
    b.rod([(0, 0, 0), (.16 * k, -.01, .09 * k), (.33 * k, 0, .06 * k), (.44 * k, .01, -.09 * k)], [.085 * k ** .7, .085 * k ** .7, .066 * k ** .7, .012], 'tjaw', 7)
    for x, z in ((.19, .02), (.29, .0)): b.cone(uu(x * k, 0, z * k), .038 * k, .004, .085 * k, 'egg', 4, 0, R(90 if uu(0, 0, 1)[1] > 0 else -90, 'X'))
def chip(b): b.jit = .2; b.bx((.80, .16, 0), (.12, .15, .42), 'ringl', .02, R(16, 'Z')); b.bx((.81, .30, .03), (.10, .035, .40), 'ringd', .01, R(16, 'Z')); [b.egg((x, y, z), (.028, .022, .028), 'ringl', 1) for x, y, z in ((.74, .02, .13), (.86, .02, -.10), (.66, .02, -.16))]
def whole(b, sold=False, wood=True):
    w = PARTS['S' if sold else 'W']; k = 1.12 if sold else 1.0; body(b, k); mv(b, lambda q: head(q, sold), w['head']); H = w['head']; J = w['jaw']
    for f in (False, True):
        mv(b, lambda q: jaw(q, sold), (H[0] + J[0], H[1] + J[1], J[2] * (-1 if f else 1)), f)
        for i, L in enumerate(w['legs']): mv(b, lambda q: leg(q, k), (L[0] + (.05 if (i + f) % 2 else -.03), L[1], L[2] * (-1 if f else 1)), f)
    if wood and not sold: chip(b)
def far(b):
    body(b, 1.0, True); b.jit = .05; b.egg((.40, .49, 0), (.33, .32, .35), 'thead', 1); b.egg((.60, .36, 0), (.14, .12, .2), 'thead2', 1)
    for s in (-1, 1): b.egg((.62, .63, s * .16), (.09, .12, .11), 'white', 1, bias=1); b.egg((.695, .63, s * .14), (.035, .06, .05), 'dark', 0); b.rod([(.57, .26, s * .17), (.80, .26, s * .25), (1.0, .27, s * .06)], [.08, .075, .012], 'tjaw', 4); [b.rod([(x, .22, s * .22), (x + .02, .02, s * .43)], .055, 'tband', 3) for x in (-.24, -.02, .18)]
def queen(fn, sold):
    """The Queen's old parts in the new colours: cream belly, dark red head."""
    def f(b): n = len(b.f); fn(b); m = {'termi': 'tcream', 'termi2': 'shead' if sold else 'tband', 'ringl': 'tband' if not sold else 'egg'}; b.f[n:] = [(q[0], m.get(q[1], q[1])) + tuple(q[2:]) for q in b.f[n:]]
    return f
SET = {'Termite': lambda b: whole(b), 'TermiteSoldier': lambda b: whole(b, True), 'TermiteFar': far, 'TermiteWBody': lambda b: body(b), 'TermiteWHead': lambda b: head(b), 'TermiteWJaw': lambda b: jaw(b), 'TermiteWLeg': lambda b: leg(b), 'TermiteChip': lambda b: chip(b), 'TermiteSBody': lambda b: body(b, 1.12), 'TermiteSHead': lambda b: head(b, True), 'TermiteSJaw': lambda b: jaw(b, True), 'TermiteSLeg': lambda b: leg(b, 1.12),
       'QueenBody': queen(A.queenbody, False), 'QueenHead': queen(A.queenhead, True), 'QueenJaw': queen(A.queenjaw, True), 'QueenLeg': queen(A.queenleg, False)}
if __name__ == '__main__':
    out, pal = sys.argv[1:3]; only = sys.argv[3].split(',') if len(sys.argv) > 3 else None; os.makedirs(out, exist_ok=True); os.makedirs(pal, exist_ok=True); P.NAMES[:] = list(P.COL); P.write_palette(pal); rep = {}
    for i, (name, fn) in enumerate(SET.items()):
        if only and name not in only: continue
        P.reset(); b = Ship(seed=300 + i); fn(b); rep[name] = b.export(name, out)[0]
    print(json.dumps(rep)); print(json.dumps(PARTS))
