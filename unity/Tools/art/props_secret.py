# The secrets with a gun's picture on them (guns-with-a-purpose.md, step 2). Built like props_adventure.py, only old palette colours (the palette is full), so it never writes the palette.
# Usage: python3 props_secret.py <Art/Environments/Realm>
# Origin on the ground (SecretEye: its middle), the front looks along -z.
#   SecretStone: the stone with a round field for the picture: middle (0, 1.42, -0.27), radius 0.50.   CrackBoulder: blocks a treasure, glowing cracks, 1.9 m.   HoneyLump: hard golden honey, 1.9 m.
#   SecretEye / SecretEyeShut: a stone eye, 1.2 m wide, wide awake / asleep.   SnackMachine: a dead snack machine of the Greys; SnackLit goes over it when it is awake; SnackFlap is its lid (origin at the hinge, opens round x).
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import props_adventure as A
from props_adventure import P, Ship, uu, R
def stone(b):
    b.jit = .22; b.loft([(-.17, .80, -.35, 2.15, .62), (-.24 + .30, .86, -.35, 2.22, .62), (.22, .74, -.35, 2.08, .62)], 22, lambda c, n: (['ston', 'ston2'][int((c.z + 9) * 1.7) % 2], .15), 1)
    b.disc((0, 1.42, -.17), (0, 0, -1), .52, .50, .09, 'stond', 22); b.ring((0, 1.42, -.17), (0, 0, -1), .53, .10, .13, 'goldp', 24, bias=.5)
    for a in range(4): t = a * math.pi / 2 + .785; b.egg((math.sin(t) * .60, 1.42 + math.cos(t) * .60, -.25), (.07, .07, .05), 'cage', 1)
    for x, z, s in ((-.95, .05, .34), (.92, -.12, .30), (.45, .5, .32), (-.35, -.42, .20)): b.egg((x, .08, z), (s, s * .7, s), ['ston2', 'stond'], 1)
    for x, y, s in ((-.55, 2.04, .24), (-.25, 2.18, .20), (.62, 1.98, .18)): b.egg((x, y, .02), (s, s * .42, s), ['moss', 'moss2'], 1)
def boulder(b):
    b.jit = .3; b.blob(uu(0, .82, 0), (1.12, .98, 1.12), ['rock', 'rock2'], 2, .16); b.egg((.85, .15, -.3), (.42, .32, .4), ['rock2', 'rock'], 1); b.egg((-.8, .12, .35), (.38, .3, .4), 'rock2', 1); b.jit = 0
    def crack(pts, w=.085):
        for (a0, y0), (a1, y1) in zip(pts, pts[1:]):
            q = []
            for a, y, s in ((a0, y0, -1), (a0, y0, 1), (a1, y1, 1), (a1, y1, -1)):
                h = max(-.95, min(.95, (y - .82) / 1.12)); r = 1.13 * math.sqrt(1 - h * h); d = math.radians(a); q.append(tuple(uu(math.sin(d) * r + s * w * math.cos(d), y + s * w * .35, -math.cos(d) * r)))
            c = [tuple(v * 1.05 for v in p[:2]) + ((p[2] - .82) * 1.05 + .82,) for p in q]; n = len(b.v); b.v += [tuple(v) for v in c]; b.f += [([n, n + 1, n + 2, n + 3], 'metg', 1), ([n + 3, n + 2, n + 1, n], 'metg', 1)]
    crack([(-8, 1.75), (8, 1.45), (-12, 1.15), (6, .85), (-6, .5), (4, .22)]); crack([(8, 1.45), (30, 1.32), (42, 1.05), (60, .95)]); crack([(-12, 1.15), (-36, 1.05), (-48, .75), (-66, .62)]); crack([(6, .85), (26, .62), (34, .35)]); crack([(172, 1.6), (186, 1.2), (170, .8), (182, .4)]); crack([(186, 1.2), (215, 1.0)])
def honey(b):
    b.jit = .15; b.egg((0, .86, 0), (.98, 1.0, .98), ['sap', 'ambl'], 3); b.egg((.1, 1.72, 0), (.5, .4, .5), 'sap', 2)
    for i in range(26):          # comb: little six-sided plates all round
        y = 1.62 - i * .058; a = i * 2.399; h = max(-.97, min(.97, (y - .86) / 1.0)); r = math.sqrt(1 - h * h); n = (math.sin(a) * r, h, -math.cos(a) * r); b.disc((n[0] * .955, .86 + n[1] * .97, n[2] * .955), n, .19, .14, .07, ['thead2', 'goldp', 'gacorn'][i % 3], 6, bias=.3)
    for x, z, s in ((.8, -.35, .34), (-.75, -.2, .3), (.1, .85, .38), (-.35, -.85, .22)): b.egg((x, .05, z), (s, s * .35, s), 'sap', 1)
def eye(b, shut=False):
    b.jit = .2; b.ring((0, 0, 0), (0, 0, -1), .86, .30, .34, 'ston', 20); b.ring((0, 0, -.02), (0, 0, -1), .64, .12, .46, 'goldp' if not shut else 'cage', 20, bias=.3); b.disc((0, 0, .12), (0, 0, 1), .8, .7, .16, 'stond', 14)
    if shut:
        b.egg((0, 0, -.02), (.58, .58, .30), 'ston2', 2); b.rod([(-.5, -.10, -.27), (-.2, -.22, -.34), (.2, -.22, -.34), (.5, -.10, -.27)], .05, 'stond', 5); return
    b.jit = 0; b.egg((0, 0, -.02), (.58, .58, .30), 'white', 3, bias=.6); b.disc((0, 0, -.27), (0, 0, -1), .34, .32, .05, 'capglowp', 18, bias=.8); b.disc((0, 0, -.31), (0, 0, -1), .17, .16, .05, 'dark', 14); b.disc((-.12, .13, -.34), (0, 0, -1), .07, .07, .03, 'white', 8, bias=1)
    b.jit = .2; b.rod([(-.62, .52, -.24), (0, .66, -.32), (.62, .52, -.24)], [.10, .13, .10], 'ston2', 6)
def snack(b):
    b.jit = .12; b.bx((0, -.12, 0), (1.5, 2.45, 1.0), 'can', .12); b.bx((0, -.14, 0), (1.62, .26, 1.12), 'candk', .06); b.bx((0, 2.22, 0), (1.56, .16, 1.06), 'candk', .06)
    b.bx((-.18, .95, -.505), (.98, 1.15, .06), 'dark', .02); b.bx((-.18, .52, -.50), (.98, .05, .10), 'cage', .01); [b.bx((-.18, y, -.545), (.98, .035, .05), 'steel', 0) for y in (1.30, 1.66)]
    for k in range(9): x, y = -.50 + k % 3 * .32, 1.10 + k // 3 * .36; c = ('scrg', 'capp', 'uyel', 'mblue2', 'red', 'mpurple', 'orange', 'capc', 'petal')[k]; (b.bx if k % 2 else lambda p, s, col, v: b.egg((p[0], p[1] + .1, p[2]), (.09, .11, .05), col, 1))((x, y - .07 if k // 3 else y - .08, -.55), (.17, .2, .05), c, .02)
    b.bx((.56, 1.25, -.51), (.24, .62, .06), 'steeldk', .02); [b.disc((.51 + k % 2 * .10, 1.38 + k // 2 * .13, -.55), (0, 0, -1), .035, .035, .03, 'steel', 6) for k in range(6)]; b.bx((.56, 1.0, -.55), (.10, .03, .03), 'dark', 0)
    b.bx((-.18, .22, -.50), (.80, .24, .05), 'sblk', .02); b.rod([(.35, 2.35, .1), (.42, 2.85, .1)], .03, 'steel', 5); b.egg((.43, 2.9, .1), (.07, .07, .07), 'sdk', 1); b.rod([(-.35, 2.35, .1), (-.45, 2.68, .1), (-.62, 2.74, .1)], .03, 'steel', 5)
    b.egg((-.62, .1, .55), (.35, .22, .25), ['moss', 'moss2'], 1); b.egg((.55, 2.36, .2), (.26, .08, .3), ['moss', 'moss2'], 1); b.rod([(-.76, .1, -.2), (-.79, .9, -.32), (-.76, 1.6, -.1), (-.6, 2.3, -.2)], .035, 'vine', 5); b.bx((.77, .7, .1), (.03, .5, .5), 'rust', .01)
def lit(b):
    b.jit = 0; [b.bx((-.18, y, -.58), (1.0, .03, .03), 'capglowp', 0, bias=1) for y in (.955, 2.10)]; [b.bx((x, .97, -.58), (.03, 1.13, .03), 'capglowp', 0, bias=1) for x in (-.68, .32)]
    b.egg((.43, 2.9, .1), (.11, .11, .11), 'pinkw', 2, bias=1); b.disc((.56, 1.72, -.55), (0, 0, -1), .09, .09, .03, 'pinkw', 10, bias=1); [b.disc((.51 + k % 2 * .10, 1.38 + k // 2 * .13, -.575), (0, 0, -1), .037, .037, .02, ('voltg', 'capglow', 'capglowp')[k % 3], 6, bias=1) for k in range(6)]
    for s in (-1, 1): b.bx((s * .80, .5, -.38), (.03, 1.5, .06), 'capglow', 0, bias=1)
def flap(b): b.jit = .1; b.bx((0, -.24, 0), (.78, .24, .04), 'steel', .02); b.bx((0, -.20, -.03), (.3, .05, .02), 'cage', 0)
def ring(b, on):          # goes over the stone's own ring: glowing while he can open the secret, dark while the stone sleeps
    b.jit = 0; b.ring((0, 1.42, -.17), (0, 0, -1), .53, .125, .17, 'uyel' if on else 'sblk', 24, bias=.5); [b.egg((math.sin(a) * .60, 1.42 + math.cos(a) * .60, -.27), (.085, .085, .06), 'white' if on else 'dark', 1) for a in (.785, 2.356, 3.927, 5.498)]
SETS = {'StoneRingOn': lambda b: ring(b, True), 'StoneRingOff': lambda b: ring(b, False), 'SecretStone': stone, 'CrackBoulder': boulder, 'HoneyLump': honey, 'SecretEye': eye, 'SecretEyeShut': lambda b: eye(b, True), 'SnackMachine': snack, 'SnackLit': lit, 'SnackFlap': flap}
if __name__ == '__main__':
    out = sys.argv[1]; P.NAMES[:] = list(P.COL); rep = {}
    for i, (n, fn) in enumerate(SETS.items()): P.reset(); b = Ship(seed=298 + i); fn(b); rep[n] = b.export(n, out)[0]
    print(json.dumps(rep))
