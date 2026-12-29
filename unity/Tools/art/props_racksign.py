# The sign over the weapon rack in the frog village (guns-with-a-purpose.md, step 2b). Built like props_secret.py, only old palette colours.
# Usage: python3 props_racksign.py <Art/Environments/Realm>
# Origin on the ground, front along +z like GunRack. The gun's picture goes on the board: middle (0, 4.0, 0.20), radius 0.66. Lanterns at (+-2.75, 3.15, 0.1).
import sys, os, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import props_adventure as A
from props_adventure import P, Ship
def sign(b):
    b.jit = .12
    for s in (-1, 1):
        b.rod([(s * 3.35, -.5, -.05), (s * 3.3, 2.2, -.05), (s * 3.15, 4.3, -.05)], [.17, .15, .13], 'wood2', 8); b.egg((s * 3.15, 4.38, -.05), (.2, .16, .2), 'gbrass', 2); b.rod([(s * 3.25, 3.2, -.05), (s * 2.6, 3.95, -.05)], .08, 'wood', 6)
        b.rod([(s * 2.75, 3.8, .05), (s * 2.75, 3.5, .1)], .03, 'iron', 5); b.disc((s * 2.75, 3.38, .1), (0, 1, 0), .22, .10, .14, 'iron', 8); b.egg((s * 2.75, 3.15, .1), (.20, .25, .20), 'lamp', 2, bias=1); b.disc((s * 2.75, 2.84, .1), (0, 1, 0), .15, .17, .08, 'iron', 8)
        for k in range(4): b.disc((s * 2.75 + (.2 if k in (0, 1) else -.2) * .75, 2.92, .1 + (.2 if k in (0, 2) else -.2) * .75), (0, 1, 0), .025, .025, .46, 'iron', 4)
    b.rod([(-3.4, 3.95, -.05), (0, 4.08, -.05), (3.4, 3.95, -.05)], .13, 'wood', 7)
    b.disc((0, 4.0, 0), (0, 0, 1), .98, .94, .13, 'wood2', 14); b.disc((0, 4.0, .12), (0, 0, 1), .70, .70, .04, 'stond', 22); b.ring((0, 4.0, .10), (0, 0, 1), .72, .13, .15, 'goldp', 24, bias=.6)
    for s in (-1, 1): b.egg((s * .55, 4.88, .02), (.20, .11, .18), ['moss', 'moss2'], 1); b.rod([(s * 1.0, 4.05, .03), (s * 1.4, 3.75, .06), (s * 1.75, 4.02, .03)], .035, 'vine', 5)
if __name__ == '__main__':
    P.NAMES[:] = list(P.COL); P.reset(); b = Ship(seed=411); sign(b); print(json.dumps({'RackSign': b.export('RackSign', sys.argv[1])[0]}))
