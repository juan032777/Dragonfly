# Models for the storm and the big adventures (Dec 23). Same way of building as props_ship.py (Unity metres: x east, y up, z north).
# Usage: python3 props_adventure.py <Art/Environments/Realm> <Resources/Realm> [Name1,Name2]   run it last: it writes the whole palette, old colours in their old places
import sys, os, math, json, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix
import props_realm as P, props_ship as SH
from props_realm import uu, R
from props_ship import Ship, crate
P.COL.update({'ston': '#7f8794', 'ston2': '#6b7280', 'stond': '#4a505c', 'voltc': ('#8fefff', 1.0), 'voltg': ('#ffd866', 1.0)})

def zig(b, pts, w, d, col, bias=1):
    """A flat zigzag band standing out from the front (-z)."""
    for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
        dx, dy = x1 - x0, y1 - y0; L = math.hypot(dx, dy); nx, ny = -dy / L * w / 2, dx / L * w / 2; n0 = len(b.v); q = [(x0 - nx, y0 - ny), (x0 + nx, y0 + ny), (x1 + nx, y1 + ny), (x1 - nx, y1 - ny)]
        b.v += [tuple(uu(x, y, z)) for z in (d, d + .16) for x, y in q]; b.f += [([n0 + i for i in f], col, 0) for f in ((0, 1, 2, 3), (4, 7, 6, 5), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0))]
def stormstone(b):
    b.jit = .25; b.loft([(-.62, .55, -.4, 4.5, .55), (-.40, .95, -.4, 4.9, .55), (.40, .95, -.4, 4.9, .55), (.62, .55, -.4, 4.5, .55)], 20, lambda c, n: (['ston', 'ston2'][int(c.z * 1.3) % 2], .2), 1)
    for x, z, s in ((-1.15, .3, .55), (1.2, -.2, .5), (.5, .95, .45), (-.6, -.95, .38)): b.egg((x, .1, z), (s, s * .7, s), ['ston2', 'stond'], 1)
    b.disc((0, -.1, 0), (0, 1, 0), 1.9, 1.6, .28, 'stond', 10)
MARK = [(-.28, 4.1), (.30, 3.35), (-.26, 2.95), (.34, 2.1), (-.20, 1.75), (.12, .8)]
def stormmark(b, col='voltc'):
    b.jit = 0
    for d in (-.66, .50): zig(b, MARK, .17, d, col); zig(b, [(.62, 3.9), (.42, 3.2)], .09, d, col); zig(b, [(-.62, 1.9), (-.42, 1.2)], .09, d, col)
# ---------------------------------------------------------------- group 1: the camps, the castle, the cave slide, the ship
P.COL.update({'can': '#5d7f8c', 'can2': '#48656f', 'candk': '#2e4048', 'pinkw': ('#a4ff5e', 1.0), 'dome': ('#ffc46a', .45), 'cage': '#c9a24a', 'slime': ('#2fae9a', .22), 'slimep': ('#8a55c8', .25), 'slimed': ('#238f8a', .18), 'slimer': ('#c04a96', .22), 'goldp': ('#ffcc3c', .35), 'coral': '#ff8f7a', 'pike': '#5f8a5c', 'pike2': '#86a868', 'pikeb': '#e8e2b4', 'eyey': ('#ffe25a', 1.0), 'frogg': '#5fae3a', 'frogg2': '#7cc850', 'frogb': '#eae29a', 'mouthp': '#c04a68', 'mouthd': '#5a1f3a', 'tong': '#ff7f9c', 'egg': '#f4ecd8', 'eggs': '#7a93c8', 'meteor': '#4a3f52', 'metg': ('#ffa24a', 1.0), 'wave': '#2fa9c9', 'wave2': '#58cbe0', 'foam': '#f4fcff', 'paper': '#f2e6c4', 'ink': '#4a3a2c'})
def tower(b, h=9.0):
    """The sniper's tower: legs are separate (TowerLeg); this is the platform, its roof and the braces. Origin on the ground."""
    b.bx((0, h - .3, 0), (4.4, .3, 4.4), 'plank', .06); [b.bx((x, h, 0), (.16, .16, 4.4), 'wooddk', .03) for x in (-2.1, 2.1)]
    for x in (-2, 2):
        for z in (-2, 2): b.rod([(x, h, z), (x, h + 3.0, z)], .11, 'wood2', 6)
    for a in range(4):
        q = R(a * 90, 'Z'); n0 = len(b.v); [b.rod([(-2, h + y, 2), (2, h + y, 2)], .07, 'wood', 5) for y in (.55, 1.0)] if a == 0 else None
        if a: [b.rod([((-2, h + y, -2) if a == 2 else (2 if a == 1 else -2, h + y, -2)), ((2, h + y, -2) if a == 2 else (2 if a == 1 else -2, h + y, 2))], .07, 'wood', 5) for y in (.55, 1.0)]
    b.cone(uu(0, h + 2.9, 0), 3.5, .1, 1.7, 'can', 4, 0, R(0, 'Z'), turn=False); b.disc((0, h + 4.5, 0), (0, 1, 0), .12, .12, .5, 'pinkw', 6, bias=.8)
    for y in (2.6, 5.6):
        for s in (-1, 1): b.rod([(s * 2.0, y, -2.0), (s * 1.8, y + 1.8, 2.0)], .07, 'wood2', 5); b.rod([(-2.0, y, s * 2.0), (1.8, y + 1.8, s * 2.0)], .07, 'wood2', 5)
def towerleg(b): b.rod([(0, -1, 0), (0, 8.8, 0)], [.3, .22], 'wood', 8); [b.disc((0, y, 0), (0, 1, 0), .34, .33, .34, 'wooddk', 8) for y in (1.2, 4.4)]; b.disc((0, 2.4, 0), (0, 1, 0), .33, .33, .22, 'pinkw', 8, bias=.5)
def cannonbase(b):
    b.disc((0, 0, 0), (0, 1, 0), 2.6, 2.3, .5, 'candk', 14); b.disc((0, .5, 0), (0, 1, 0), 1.7, 1.4, .7, 'can2', 14); b.ring((0, .52, 0), (0, 1, 0), 1.9, .18, .1, 'pinkw', 20, bias=.6)
    for s in (-1, 1): b.bx((s * 1.15, 1.1, 0), (.42, 1.9, 1.5), 'can', .12); b.disc((s * 1.0, 2.35, 0), (s, 0, 0), .5, .5, .62, 'candk', 10)
    b.bx((0, .5, -2.0), (1.6, .5, 1.1), 'can2', .1)
def cannongun(b):
    """Points along +z; origin where it tips."""
    b.loft([(-1.7, .55, -.6, .6, .7), (-1.0, .85, -.8, .85, .7), (.6, .8, -.7, .7, .7), (1.6, .5, -.45, .45, .9), (3.8, .42, -.40, .40, 1), (4.3, .62, -.6, .6, 1)], 14, lambda c, n: (['can', 'can2'][int((c.y + 9) * 1.1) % 2], .1), 2)
    for z in (1.9, 2.6, 3.3): b.ring((0, 0, z), (0, 0, 1), .44, .16, .16, 'pinkw', 14, bias=.7)
    b.disc((0, 0, 4.3), (0, 0, 1), .44, .40, .06, 'pinkw', 12, bias=1); [b.rod([(s * .5, .2, -1.6), (s * .75, .45, -2.1), (s * .75, .75, -2.1)], .07, 'candk', 5) for s in (-1, 1)]; b.disc((0, .85, -.4), (0, 1, 0), .3, .2, .35, 'cage', 8)
def walkerbody(b):
    """The Captain's walking machine without its glass, legs and arms. Origin = middle of the body, looks along +z."""
    b.loft([(-1.7, .7, -.5, .8, .8), (-1.2, 1.5, -1.0, 1.0, .75), (.2, 1.9, -1.2, .75, .8), (1.3, 1.5, -1.0, .4, .8), (1.9, .8, -.6, .1, .8)], 20, lambda c, n: (['can', 'can', 'can2'][int((c.x + 9) * 1.3) % 3], .08), 2)
    b.ring((0, .55, -.05), (0, 1, 0), 1.25, .3, .28, 'cage', 20); b.bx((0, .1, -.6), (1.0, 1.1, .5), 'candk', .12); b.bx((0, .1, .75), (1.2, .55, .3), 'candk', .06); [b.disc((k * .3, .66, .72), (0, 1, 0), .08, .08, .06, 'pinkw', 6, bias=1) for k in (-1, 0, 1)]
    for s in (-1, 1):
        b.disc((s * 1.55, -.55, 0), (s, 0, 0), .62, .55, .6, 'candk', 12); b.disc((s * 1.7, .25, .5), (s, 0, 0), .42, .36, .5, 'cage', 10); b.disc((s * .62, -.42, 1.72), (0, -.15, 1), .30, .26, .22, 'pinkw', 10, bias=1); b.rod([(s * .9, .5, -1.4), (s * 1.0, 1.5, -1.7)], [.2, .26], 'candk', 7)
    b.bx((0, -.95, 1.55), (1.2, .22, .3), 'candk', .05); [b.bx((-.45 + k * .3, -.92, 1.7), (.16, .24, .1), 'cage', 0) for k in range(4)]
def walkerleg(b):
    """Hip at the origin, foot 3.6 m below, knee forward."""
    b.rod([(0, 0, 0), (0, -1.6, .55)], [.36, .28], 'can', 8); b.egg((0, -1.65, .6), (.42, .42, .42), 'cage', 2); b.rod([(0, -1.7, .55), (0, -3.25, -.25)], [.26, .34], 'can2', 8); b.rod([(0, -.4, -.25), (0, -1.7, .1)], .09, 'sw3', 5)
    b.bx((0, -3.6, .1), (1.2, .4, 1.9), 'candk', .12); [b.bx((x, -3.6, 1.15), (.34, .32, .6), 'cage', .1) for x in (-.4, 0, .4)]
def walkerarm(b):
    """Shoulder at the origin, claw forward along +z."""
    b.rod([(0, 0, 0), (0, -.55, 1.0), (0, -.35, 2.0)], [.24, .22, .2], 'can', 8); b.disc((0, -.35, 1.9), (0, 0, 1), .34, .42, .4, 'candk', 10); [b.rod([(math.cos(a) * .3, -.35 + math.sin(a) * .3, 2.3), (math.cos(a) * .62, -.35 + math.sin(a) * .62, 2.75), (math.cos(a) * .3, -.35 + math.sin(a) * .3, 3.25)], [.13, .12, .05], 'cage', 6) for a in (1.57, 3.66, 5.76)]
def vault(b):
    """The Captain's treasure room: a heavy little house against the wall, door hole towards +z... 7 m wide, 6 deep, origin at the middle of the floor."""
    b.bx((0, -.15, 0), (7, .2, 6), 'fplate', .03); b.bx((0, 4.2, 0), (7.4, .6, 6.4), 'can2', .15); b.bx((-3.3, 0, 0), (.5, 4.3, 6), 'can', .06); b.bx((3.3, 0, 0), (.5, 4.3, 6), 'can', .06); b.bx((0, 0, -2.8), (7, 4.3, .5), 'can', .06); [b.bx((s * 2.45, 0, 2.8), (2.1, 4.3, .5), 'can', .06) for s in (-1, 1)]; b.bx((0, 3.4, 2.8), (3.0, .9, .5), 'can', .04)
    b.ring((0, 1.7, 3.0), (0, 0, 1), 1.55, .35, .25, 'cage', 20); [b.bx((s * 3.3, .4 + k * 1.2, 3.12), (.4, .4, .12), 'cage', .05) for s in (-1, 1) for k in range(3)]
    for x, z, r_ in ((-1.9, -1.4, 1.3), (1.8, -1.6, 1.5), (0, -1.9, 1.1)): b.blob(uu(x, 0, z), (r_, r_, r_ * .62), 'goldp', 2, .1, 0, cut=0)
    rn = random.Random(4); [b.disc((rn.uniform(-2.6, 2.6), .02 + rn.random() * .05, rn.uniform(-1.4, 2.2)), (rn.uniform(-.2, .2), 1, rn.uniform(-.2, .2)), .16, .16, .05, 'goldp', 8) for k in range(34)]; b.bx((0, 3.9, 0), (2.2, .1, 2.2), 'lampw', .02, bias=1)
def vaultdoor(b): b.disc((0, 1.7, -.12), (0, 0, 1), 1.6, 1.6, .3, 'can2', 20); b.ring((0, 1.7, .16), (0, 0, 1), .8, .16, .12, 'cage', 14); [b.rod([(0, 1.7, .28), (math.cos(a) * 1.0, 1.7 + math.sin(a) * 1.0, .28)], .08, 'cage', 6) for a in (0, 2.09, 4.19)]; b.disc((0, 1.7, .22), (0, 0, 1), .24, .2, .16, 'pinkw', 8, bias=1)
def drain(b): b.ring((0, 1.0, 0), (0, 0, 1), 1.0, .4, .5, 'stone', 14); b.disc((0, 1.0, .02), (0, 0, 1), 1.02, 1.02, .04, 'dark', 14); [b.rod([(x, .1, .4), (x + .25, 1.3 if x < 0 else 1.9, .5)], .05, 'iron', 5) for x in (-.7, .55)]; b.blob(uu(0, 0, .8), (1.4, 1.0, .18), 'moss', 1, .1)
def powercell(b): b.disc((0, 0, 0), (0, 1, 0), .5, .5, .18, 'candk', 12); b.disc((0, .18, 0), (0, 1, 0), .38, .38, .85, 'cellc', 12, bias=.6); b.disc((0, 1.03, 0), (0, 1, 0), .5, .42, .2, 'candk', 12); [b.rod([(math.cos(a) * .46, .1, math.sin(a) * .46), (math.cos(a) * .46, 1.1, math.sin(a) * .46)], .05, 'cage', 5) for a in (.5, 2.6, 4.7)]
def powersocket(b): b.disc((0, 0, 0), (0, 1, 0), 1.0, .85, .5, 'candk', 14); b.ring((0, .5, 0), (0, 1, 0), .55, .22, .14, 'pinkw', 16, bias=.6); b.bx((0, 0, -1.3), (1.7, 3.4, .7), 'wpan2', .1); b.bx((0, 1.9, -.95), (1.2, 1.0, .1), 'sdk', .03); [b.rod([(s * .6, 3.3, -1.3), (s * .9, 4.6, -1.8), (s * .9, 5.9, -1.9)], .13, 'sw3', 6) for s in (-1, 1)]
def slidepiece(b):
    """Six metres of the giant mushroom's stem-slide: a glowing gutter along +z, 3.6 m to each side."""
    b.jit = .25
    def f(u, v): a = (u - .5) * 2.5; return uu(math.sin(a) * 3.8, (1 - math.cos(a)) * 3.8 - .02, v * 6.3 - .15)
    b.grid(f, 14, 3, lambda c, n: ('slimer' if abs(c.x) > 2.9 else 'slimep' if abs(c.x) > 1.9 else 'slime' if int((c.y + 30) / 1.05) % 2 else 'slimed', 0), flip=True)
    def g(u, v): a = (u - .5) * 2.6; return uu(math.sin(a) * 4.2, (1 - math.cos(a)) * 4.2 - .5, v * 6.3 - .15)
    b.grid(g, 10, 1, lambda c, n: ('gill', -.3))
    for s in (-1, 1): b.rod([(s * 3.65, 2.68, -.15), (s * 3.65, 2.68, 6.15)], .22, 'capv', 6)
def stalactite(b): b.jit = .5; b.cone(uu(0, 0, 0), 1.25, .05, 6.5, 'cave', 7, 0, R(180, 'X'), .12); b.cone(uu(.8, 0, .4), .7, .05, 3.6, 'cave2', 6, 0, R(180, 'X'), .1); b.blob(uu(0, -.2, 0), (1.7, 1.7, .7), 'cave2', 1)
def shroomwall(b):
    for x, y, r_, c in ((-2.2, 0, 1.3, 'capp'), (0, .2, 1.6, 'capv'), (2.2, 0, 1.35, 'capc'), (-1.1, 1.9, 1.2, 'capc'), (1.2, 2.0, 1.25, 'capp'), (0, 3.4, 1.1, 'capv')): b.rod([(x, y - 1, .3), (x, y + .5, 0)], [.4, .35], 'stem', 6); b.egg((x, y + .7, -.1), (r_, r_ * .72, .8), c, 2); [b.egg((x + dx * r_, y + .8 + dy * r_, -.8), (.2, .2, .1), 'spot', 1) for dx, dy in ((-.35, .1), (.3, .25), (0, -.2))]
def wreckbeam(b): b.jit = .4; b.bx((0, -.5, 0), (13, 1.0, 1.0), 'sdk', .1); [b.bx((x, -.55, 0), (.5, 1.15, 1.15), 'wpan2', .06) for x in (-4.5, 0, 4.5)]; [b.rod([(x, -.4, .4), (x + .3, -1.6, .5), (x + .1, -2.2, .3)], [.07, .06, .03], 'sw3', 5) for x in (-3, 2.2)]; b.bx((2, -.2, -.55), (2.0, .3, .06), 'pinkl' if 'pinkl' in P.COL else 'pinkw', 0, bias=1)
def wreckrib(b):
    """Ten metres of the breaking ship's inside along +z, 9 m to each side, with holes in the walls."""
    b.jit = .4; rn = random.Random(9)
    for z in (0, 5):
        b.rod([(math.cos(a * .7854 + .39) * 9, math.sin(a * .7854 + .39) * 7.5, z) for a in range(9)], .45, 'sdk', 6); b.rod([(math.cos(a * .7854 + .39) * 8.6, math.sin(a * .7854 + .39) * 7.1, z) for a in range(9)], .1, 'pinkw', 5, bias=.6)
    for k in range(16):
        if rn.random() < .30: continue
        a = (k % 8) * .7854 + .785; z = 2.5 + (k // 8) * 5; m = Matrix.Rotation(a - math.pi / 2, 3, 'Y'); b.bx((math.cos(a) * 8.6, math.sin(a) * 7.2, z), (6.2 if abs(math.sin(a)) > .5 else 5.4, .3, 4.4), ['wpan2', 'wlow', 'sw3'][k % 3], .05, m)
def seapiece(b):
    """Twelve metres of the bog's bottom along +z: a mossy canyon, open above."""
    b.jit = .5; rn = random.Random(3); H = [(-11, 9), (-8.5, 4), (-7, -1), (-5, -4.2), (0, -4.8), (5, -4.2), (7, -1), (8.5, 4), (11, 9)]
    def f(u, v): q = u * 8; i = min(int(q), 7); k = q - i; w = math.sin(v * 6.28318) * .5 * (i % 3 - 1); return uu(H[i][0] * (1 - k) + H[i + 1][0] * k + w, H[i][1] * (1 - k) + H[i + 1][1] * k, v * 12.2 - .1)
    b.grid(f, 16, 6, lambda c, n: (['cave2', 'stond', 'moss'][int(abs(c.x * 1.7 + c.y * .9)) % 3] if abs(c.x) > 5 else 'sand2' if int(c.y * .8 + 20) % 3 else 'moss', -.1), flip=True)
    for x, z in ((-6, 2), (6.2, 6), (-5.6, 9)): b.merge(lambda q: P.COL and kelp_(q), (x, -4.6, z), rn.random() * 90, .8)
def kelp_(q): [q.limb([uu(x, 0, z), uu(x + .4, 2, z), uu(x - .2, 4.2, z + .3), uu(x + .3, 6.5 + x, z)], [.2, .26, .22, .04], c, 4) for x, z, c in ((-.6, 0, 'fern'), (.5, .4, 'hutgreen2'), (0, -.6, 'vine'))]
def flagpole(b):
    """A lookout: a little deck with a rail, a spyglass and a green flag."""
    b.disc((0, -.3, 0), (0, 1, 0), 1.7, 1.6, .42, 'plank', 12); b.rod([(-.9, 0, -.7), (-.9, 4.4, -.7)], [.1, .07], 'wood2', 6); b.bx((-.05, 3.3, -.7), (1.6, .95, .05), 'hutgreen', 0); b.bx((.1, 3.6, -.74), (.5, .34, .1), 'yelfl', 0); b.egg((-.9, 4.45, -.7), (.14, .14, .14), 'yelfl', 1)
    b.rod([(.6, 0, .6), (.6, 1.1, .6)], .07, 'wooddk', 6); b.rod([(.6, 1.15, .2), (.6, 1.35, 1.2)], [.10, .16], 'cage', 8)
# ---------------------------------------------------------------- group 2: the stone giant, the tree, the frog
def gianthead(b):
    """The stone giant's head: origin at the neck, looks along +z, about 6 m tall."""
    b.jit = .5; b.blob(uu(0, 2.9, 0), (2.7, 2.5, 3.0), 'temple', 3, .10); b.bx((0, 3.5, 1.7), (4.6, .9, 1.4), 'temple2', .3); b.bx((0, 1.9, 2.3), (1.1, 1.9, 1.1), 'temple3', .3); b.bx((0, .7, 1.9), (3.0, .5, 1.0), 'temple2', .2); b.blob(uu(0, 5.6, -.2), (2.6, 2.4, .9), 'moss', 2, .2); b.blob(uu(1.6, 5.2, .8), (.9, .9, .5), 'moss2', 1, .2)
    for s in (-1, 1): b.disc((s * 1.15, 2.75, 2.1), (0, 0, 1), .62, .55, .25, 'dark', 12); b.bx((s * 2.75, 2.2, 0), (.6, 1.8, 1.4), 'temple2', .2); b.rod([(s * 1.4, .5, 1.6), (s * 1.0, -.7, 1.8)], [.5, .2], 'moss', 6)
def gianteye(b): b.disc((0, 0, 0), (0, 0, 1), .46, .42, .1, 'moon', 12, bias=1)
def gianttorso(b):
    """Hips at the origin, shoulders 9 m up, looks along +z. The back (-z) has moss steps."""
    b.jit = .5; b.loft([(-2.6, 2.6, -.4, 8.4, .6), (-1.4, 4.2, -1.0, 9.6, .6), (1.2, 4.4, -1.0, 9.8, .6), (2.6, 2.8, -.2, 8.6, .6)], 22, lambda c, n: (['temple', 'temple2', 'temple', 'temple3'][int((c.z + 9) * .8) % 4], .08), 2, 'temple2')
    for y in (1.2, 4.0, 6.8): b.ring((0, y, 2.45), (0, 0, 1), .62, .16, .14, 'temple3', 12)
    b.blob(uu(-2.2, 9.4, 0), (1.9, 1.7, .5), 'moss', 1, .2); b.blob(uu(2.4, 9.5, .3), (1.6, 1.5, .5), 'moss2', 1, .2); [b.rod([(x, 9.0, 2.3), (x + .1, 6.5, 2.9), (x, 4.6 - x * .3, 2.8)], [.13, .11, .05], 'vine', 5) for x in (-3, 1.6, 3.2)]
def giantarm(b):
    """Shoulder at the origin, hanging down 9 m; the hand is flat, palm up is made in the game by turning it."""
    b.jit = .5; b.blob(uu(0, 0, 0), (1.9, 1.9, 1.8), 'temple2', 2, .1); b.limb([uu(0, -.5, 0), uu(0, -3.8, .2), uu(0, -7.2, .5)], [1.35, 1.2, 1.3], 'temple', 9); b.ring((0, -3.9, .2), (0, 1, 0), 1.15, .3, .5, 'temple3', 10); b.blob(uu(0, -3.0, 0), (1.5, 1.4, .5), 'moss', 1, .2)
def gianthand(b):
    """A flat open stone hand, palm up, fingers along +z. Origin in the middle of the palm's top."""
    b.jit = .45; b.bx((0, -1.3, 0), (5.2, 1.3, 5.0), 'temple', .4); [b.bx((-1.95 + k * 1.3, -1.2, 4.2 + (.3 if k in (1, 2) else 0)), (1.12, 1.1, 3.8 if k in (1, 2) else 3.2), 'temple2' if k % 2 else 'temple3', .3) for k in range(4)]; b.bx((3.1, -1.2, .9), (1.3, 1.1, 3.2), 'temple2', .3, R(-28, 'Z')); b.blob(uu(-1.4, 0, -1.4), (1.1, 1.0, .16), 'moss', 1, .1)
def giantleg(b): b.jit = .5; b.limb([uu(0, .6, 0), uu(0, -3.6, .3), uu(0, -7.2, 0)], [1.8, 1.6, 1.7], 'temple', 9); b.blob(uu(0, -3.4, .6), (1.8, 1.5, 1.3), 'temple3', 2, .1); b.bx((0, -8.4, .8), (3.4, 1.4, 4.8), 'temple2', .4); b.blob(uu(.6, -7.2, 2.2), (1.2, 1.0, .4), 'moss', 1, .2)
def moonmark(b): b.ring((0, 0, 0), (0, 0, 1), .85, .24, .2, 'temple3', 16); b.disc((0, 0, .02), (0, 0, 1), .84, .84, .06, 'temple2', 16)
def moonlit(b): b.disc((0, 0, .08), (0, 0, 1), .84, .84, .08, 'moon', 16, bias=1)
def stoneface(b):
    """A face on a post that turns when shot: raises or lowers the temple water."""
    b.disc((0, 0, 0), (0, 1, 0), .9, .7, .8, 'temple2', 10); b.disc((0, .8, 0), (0, 1, 0), .85, .75, 1.9, 'temple', 10); b.bx((0, 2.05, .75), (1.3, .25, .3), 'temple3', .06); b.bx((0, 1.5, .8), (.3, .6, .34), 'temple3', .06); b.disc((0, 1.2, .72), (0, 0, 1), .3, .26, .16, 'dark', 10); [b.disc((s * .36, 1.9, .72), (0, 0, 1), .17, .15, .14, 'blue', 8, bias=.6) for s in (-1, 1)]; b.blob(uu(0, 2.75, 0), (.8, .8, .3), 'moss', 1, .1)
def moonbridge(b): b.bx((0, -.35, 0), (3.4, .35, 8), 'moon', .12, bias=.2); [b.bx((s * 1.75, -.1, 0), (.18, .3, 8), 'moon', .05, bias=1) for s in (-1, 1)]
def bigfrog(b):
    """The giant frog without his upper jaw: 11 m wide, sits looking along +z. Mouth floor at y = 1.2."""
    b.jit = .4; b.blob(uu(0, 1.6, -2.5), (5.4, 5.6, 3.4), 'frogg', 3, .05); b.blob(uu(0, .2, 1.8), (4.6, 3.4, 1.3), 'frogb', 2, .04); b.disc((0, 1.15, 1.6), (0, 1, 0), 3.7, 3.7, .12, 'tong', 20)
    for s in (-1, 1): b.blob(uu(s * 5.2, 1.4, -2.6), (1.9, 3.0, 2.2), 'frogg2', 2, .05); b.blob(uu(s * 4.8, .3, 1.8), (1.3, 1.9, .5), 'frogg', 1, .05); [b.egg((s * (4.2 + k * .6), .25, 3.6 - k * .2), (.4, .25, .7), 'frogb', 1) for k in range(3)]
    for x, y, z in ((-2, 4.6, -3.5), (1.5, 4.8, -4), (3.2, 3.9, -2.8), (-3.6, 3.6, -4.2)): b.egg((x, y, z), (.7, .35, .7), 'moss', 1)
def bigfrogjaw(b):
    """Upper jaw with the eyes, hinge at the origin (goes at 0, 2.2, -1.6), front along +z."""
    b.jit = .4; b.blob(uu(0, .7, 1.9), (4.8, 3.7, 1.9), 'frogg', 3, .04, cut=-.35); b.disc((0, .05, 1.8), (0, -1, 0), 4.0, 3.9, .1, 'mouthp', 20)
    for s in (-1, 1): b.egg((s * 2.5, 2.7, 1.6), (1.15, 1.2, 1.15), 'frogg2', 2); b.disc((s * 2.6, 2.85, 2.5), (s * .25, .1, 1), .82, .7, .28, 'eyey', 14, bias=.5); b.bx((s * 2.72, 2.68, 2.78), (.95, .28, .14), 'dark', .03); b.egg((s * .5, 1.9, 5.3), (.12, .12, .1), 'dark', 1)
def frogparty(b):
    """Inside the giant frog: a pink round room, 26 m long, with lights and a stage. Door at z = 0, the way out at z = 26."""
    b.jit = .4
    def f(u, v): a = u * 6.28318; r = 7.6 + .5 * math.sin(v * 22); k = math.sin(min(1, max(0, v)) * 3.14159) ** .35 * .72 + .28; return uu(math.cos(a) * r * k, max(-.05, math.sin(a) * r * k * .85 + 1.6), v * 28 - 1)
    b.grid(f, 22, 18, lambda c, n: ('mouthp' if int((c.y + 40) / 1.55) % 2 else 'tong' if c.z > .3 else 'mouthd', -.1), wrap=True)
    b.disc((0, -.05, 14), (0, 1, 0), 4.6, 4.6, .16, 'puff', 24); [b.disc((math.cos(k * .785) * 3.4, .12, 14 + math.sin(k * .785) * 3.4), (0, 1, 0), .5, .5, .05, ('capc', 'capp', 'lamp', 'capv')[k % 4], 12, bias=.6) for k in range(8)]
    for k in range(5): z = 5 + k * 4.4; b.rod([(-5.8, 5.4, z), (-2.8, 4.5, z), (0, 4.9, z), (2.8, 4.5, z), (5.8, 5.4, z)], .04, 'ink', 4); [b.egg((x, y, z), (.2, .26, .2), ('lamp', 'capp', 'capc', 'capv')[(k + i) % 4], 1, bias=.8) for i, (x, y) in enumerate(((-4.2, 4.65), (-1.4, 4.45), (1.4, 4.45), (4.2, 4.65)))]
    b.bx((-4.6, 0, 15), (2.0, .7, 5), 'plank', .08); [b.disc((-4.6, .7, z), (0, 1, 0), .32, .4, .5, 'red', 9) for z in (13.4, 15, 16.6)]; b.bx((4.7, 0, 13), (1.4, .95, 4.4), 'wood2', .06); [b.disc((4.7, .95, 11.6 + k * .9), (0, 1, 0), .16, .2, .34, ('capc', 'capp', 'lamp', 'capv')[k], 7, bias=.5) for k in range(4)]
def pike(b):
    """The Elder pike: 9 m, along +z, origin in his middle. Jaw is separate."""
    b.jit = .3; b.loft([(-4.6, .25, -.3, .3, 1), (-3.0, .8, -.8, .8, 1), (-.5, 1.35, -1.35, 1.35, 1), (1.8, 1.3, -1.0, 1.3, 1), (3.4, .95, -.25, .75, .9), (5.0, .5, -.05, .3, .9)], 18, lambda c, n: ('pikeb' if c.z < -.6 else 'pike2' if int((c.y + 20) * 1.4 + c.z) % 3 == 0 else 'pike', 0), 2, 'pike2')
    b.bx((0, -1.3, -5.0), (.16, 2.6, 1.6), 'pike2', .05); b.bx((0, 1.2, -1.6), (.14, 1.3, 2.0), 'pike2', .05); [b.bx((s * 1.35, -.6, .8), (.9, .1, .9), 'pike2', .03, R(s * 24, 'Y')) for s in (-1, 1)]; [b.egg((s * .82, .82, 3.0), (.3, .34, .36), 'eyey', 1, bias=.5) for s in (-1, 1)]; [b.egg((s * 1.02, .85, 3.15), (.12, .2, .2), 'dark', 1) for s in (-1, 1)]; [b.cone(uu(s * (.75 - k * .055), .02, 3.3 + k * .3), .09, .01, .34, 'white', 4, 0, R(180, 'X')) for s in (-1, 1) for k in range(6)]
def pikejaw(b): b.jit = .3; b.loft([(0, .9, -.55, 0, .9), (1.6, .75, -.45, 0, .9), (3.3, .4, -.25, .05, .9)], 14, lambda c, n: ('pikeb', 0), 2, 'mouthd'); [b.cone(uu(s * (.72 - k * .06), -.02, .5 + k * .45), .1, .01, .42, 'white', 4) for s in (-1, 1) for k in range(6)]
def bubbleflower(b): b.rod([(0, 0, 0), (.15, .8, 0), (0, 1.6, 0)], [.14, .11, .1], 'fern', 6); [b.egg((math.cos(k * 1.2566) * .55, 1.7, math.sin(k * 1.2566) * .55), (.42, .14, .42), 'coral', 1) for k in range(5)]; b.egg((0, 1.85, 0), (.36, .36, .36), 'jelly', 2, bias=.5)
def kelp(b): [b.rod([(x, 0, z), (x + .4, 2, z), (x - .2, 4.2, z + .3), (x + .3, 6.5 + x, z)], [.2, .26, .22, .04], c, 4) for x, z, c in ((-.6, 0, 'fern'), (.5, .4, 'hutgreen2'), (0, -.6, 'vine'))]
def owlegg(b): b.jit = .1; b.egg((0, .42, 0), (.34, .44, .34), 'egg', 3); [b.egg((math.cos(a) * .27, .42 + y, math.sin(a) * .27), (.08, .07, .08), 'eggs', 1) for a, y in ((0, .1), (1.2, -.1), (2.3, .14), (3.5, -.04), (4.6, .12), (5.4, -.16))]
def knot(b): b.ring((0, 1.6, 0), (0, 0, 1), 1.5, .5, .5, 'wood2', 12); b.disc((0, 1.6, .02), (0, 0, 1), 1.52, 1.52, .04, 'dark', 12)
def perch(b): b.jit = .4; b.disc((0, -.45, 0), (0, 1, 0), 1.2, 1.7, .45, 'bark', 9); b.blob(uu(0, -.02, 0), (1.5, 1.4, .14), 'moss', 1, .1); b.rod([(0, -.3, 0), (0, -1.4, -1.4)], [.4, .6], 'bark2', 6)
# ---------------------------------------------------------------- group 3 and 4
def scooter(b): b.disc((0, .25, 0), (0, 1, 0), 1.0, .7, .3, 'can', 14); b.ring((0, .22, 0), (0, 1, 0), .6, .2, .1, 'pinkw', 14, bias=.8); b.bx((0, .5, -.3), (.5, .3, .9), 'candk', .1); b.rod([(0, .5, .6), (0, 1.35, .5)], .06, 'sw3', 5); b.rod([(-.4, 1.35, .45), (.4, 1.35, .45)], .06, 'candk', 5)
def meteor(b): b.jit = .6; b.blob(uu(0, .6, 0), (1.1, 1.0, .9), 'meteor', 2, .3); [b.blob(uu(x, y, z), (.32, .32, .3), 'metg', 1, .2, .8) for x, y, z in ((.7, .8, .4), (-.6, .5, .6), (0, 1.3, -.2), (-.3, .9, -.8))]; [b.blob(uu(math.cos(a) * 2.3, 0, math.sin(a) * 2.3), (.7, .6, .4), 'dirt2', 1, .3) for a in (0, .9, 1.8, 2.7, 3.6, 4.5, 5.4)]
def bell(b): b.cone(uu(0, 0, 0), .75, .34, 1.0, 'cage', 14, turn=False); b.egg((0, 1.0, 0), (.36, .26, .36), 'cage', 2); b.egg((0, .02, 0), (.18, .2, .18), 'iron', 1); b.ring((0, 1.2, 0), (0, 0, 1), .14, .08, .1, 'iron', 8)
def bellpost(b): [b.rod([(s * 1.3, 0, 0), (s * 1.3, 3.2, 0)], [.16, .13], 'wood2', 6) for s in (-1, 1)]; b.rod([(-1.6, 3.2, 0), (1.6, 3.2, 0)], .13, 'wood', 6)
def wavewall(b):
    """Ten metres of giant wave along +z: the curl hangs over from the left, open to the right."""
    b.jit = .2; prof = [(9, 0), (4, .2), (0, .5), (-3.5, 2), (-6, 5), (-6.6, 8.5), (-5, 11.5), (-2, 13), (1.2, 12.6), (3, 11.0), (3.6, 9.4)]
    def f(u, v): q = u * (len(prof) - 1); i = min(int(q), len(prof) - 2); k = q - i; return uu(prof[i][0] * (1 - k) + prof[i + 1][0] * k, prof[i][1] * (1 - k) + prof[i + 1][1] * k, v * 10.2 - .1)
    b.grid(f, 20, 4, lambda c, n: ('foam' if c.z > 12.2 or (c.x > 1.6 and c.z > 8) else 'wave2' if int((c.z * 1.3 + c.y * .25)) % 2 else 'wave', 0), flip=True); [b.blob(uu(3.4 + (k % 2) * .5, 9.4 - (k % 3) * .5, k * 1.05 + .4), (.8, .7, .6), 'foam', 1, .2) for k in range(10)]
def drawing(b): b.bx((0, 0, 0), (.9, 1.2, .04), 'paper', 0); [b.bx((-.2 + k * .1, .3 + k * .12, .03), (.5 - k * .06, .03, .02), 'ink', 0) for k in range(5)]
def digmark(b): b.blob(uu(0, 0, 0), (1.3, 1.2, .3), 'dirt', 1, .15); b.blob(uu(.2, .2, .1), (.8, .7, .25), 'dirt2', 1, .2)
def heartpiece(b):
    for a0, c in ((0, 'heart'),): b.egg((-.2, .16, 0), (.26, .26, .16), c, 2); b.cone(uu(-.17, .06, 0), .27, .02, .48, c, 8, 0, R(180, 'X') @ R(14, 'Y')); b.ring((0, .05, 0), (0, 0, 1), .62, .07, .08, 'goldp', 18, bias=.5)
def beacon(b): b.disc((0, 0, 0), (0, 1, 0), 1.9, 1.6, .5, 'stone', 12); b.cone(uu(0, .5, 0), .9, .45, 3.2, 'can', 6, turn=False); b.ring((0, 1.4, 0), (0, 1, 0), .85, .2, .2, 'pinkw', 12, bias=.8); [b.rod([(math.cos(a) * .4, 3.5, math.sin(a) * .4), (math.cos(a) * 1.0, 4.4, math.sin(a) * 1.0), (math.cos(a) * .5, 5.3, math.sin(a) * .5)], [.12, .12, .04], 'cage', 5) for a in (0, 2.09, 4.19)]; b.egg((0, 4.5, 0), (.5, .5, .5), 'pinkw', 2, bias=1)
# ---------------------------------------------------------------- three weapons and the rack: grip at the origin, barrel along +z, about 0.7 long
P.COL.update({'gwood': '#a8713e', 'gwood2': '#7c4f2a', 'gbrass': '#d9a53a', 'gbub': ('#9ff0ff', .7), 'gfrog': '#58b043', 'gstorm': '#4a5f9c', 'gvolt': ('#8fefff', 1.0), 'gacorn': '#c98a45'})
def bubblegun(b): b.jit = .1; b.bx((0, -.16, -.02), (.05, .17, .09), 'gfrog', .015); b.loft([(-.12, .05, -.01, .11, .9), (.08, .07, -.03, .13, .9), (.24, .05, 0, .10, 1)], 10, lambda c, n: ('gfrog', 0), 2, 'gfrog'); b.egg((0, .19, .02), (.10, .09, .10), 'gbub', 2, bias=.4); b.ring((0, .05, .24), (0, 0, 1), .05, .05, .12, 'gbrass', 12); b.ring((0, .05, .40), (0, 0, 1), .10, .03, .05, 'gbub', 14, bias=.5); [b.egg((s * .055, .13, -.09), (.035, .035, .035), 'eyey', 1) for s in (-1, 1)]
def acorngun(b): b.jit = .2; b.bx((0, -.17, -.02), (.055, .18, .09), 'gwood2', .015); b.rod([(0, .04, -.30), (0, .05, .10), (0, .06, .52)], [.045, .065, .075], 'gwood', 9); [b.ring((0, .06, z), (0, 0, 1), .07, .022, .04, 'gbrass', 12) for z in (.12, .34, .50)]; b.egg((0, .19, .0), (.08, .095, .08), 'gacorn', 2); b.disc((0, .225, 0), (0, 1, 0), .09, .05, .06, 'gwood2', 10); b.rod([(0, .28, 0), (.01, .33, 0)], .012, 'gwood2', 5); b.disc((0, .06, .525), (0, 0, 1), .055, .055, .01, 'dark', 10); b.bx((0, -.04, -.32), (.05, .15, .10), 'gwood2', .02)
def stormgun(b): b.jit = .1; b.bx((0, -.18, -.02), (.055, .19, .09), 'gstorm', .015); b.loft([(-.34, .05, -.04, .10, .8), (-.10, .085, -.05, .15, .8), (.24, .07, -.02, .13, .8)], 12, lambda c, n: ('gstorm', 0), 2, 'gstorm'); b.disc((0, .055, .22), (0, 0, 1), .04, .04, .34, 'gvolt', 8, bias=.5); [b.ring((0, .055, .28 + k * .10), (0, 0, 1), .045 + .012 * k, .03, .035, 'gbrass', 12) for k in range(3)]; [b.rod([(math.cos(a) * .05, .055 + math.sin(a) * .05, .50), (math.cos(a) * .13, .055 + math.sin(a) * .13, .60), (math.cos(a) * .05, .055 + math.sin(a) * .05, .72)], [.02, .02, .006], 'gbrass', 5) for a in (1.57, 3.66, 5.76)]; b.egg((0, .055, .62), (.045, .045, .045), 'gvolt', 2, bias=.8); [b.bx((s * .085, .02, 0), (.01, .06, .20), 'goldp', 0) for s in (-1, 1)]
def gunrack(b): [b.bx((x, 0, 0), (.22, 1.5, .5), 'wood2', .04) for x in (-3.2, 0, 3.2)]; b.bx((0, .55, 0), (6.8, .14, .62), 'plank', .03); b.bx((0, 1.42, 0), (6.8, .14, .5), 'plank', .03); b.bx((0, 1.7, -.02), (3.2, .5, .08), 'wood', .03); [b.disc((x, 1.95, .03), (0, 0, 1), .13, .13, .04, c, 8, bias=.4) for x, c in ((-1, 'cellc'), (0, 'lamp'), (1, 'pinkw'))]
P.COL.update({'glassy': ('#bfeaf5', .35)})
def mirror(b): b.jit = .1; b.disc((0, 0, 0), (0, 1, 0), .95, .8, .18, 'wood2', 14); [b.rod([(s * .72, .15, 0), (s * .84, 1.5, 0), (s * .62, 2.6, 0)], [.09, .1, .07], 'gwood', 7) for s in (-1, 1)]; b.disc((0, 1.62, -.05), (0, 0, 1), .8, .8, .08, 'gwood2', 20); b.disc((0, 1.62, .035), (0, 0, 1), .68, .68, .02, 'glassy', 22, bias=.4); b.ring((0, 1.62, .03), (0, 0, 1), .69, .13, .1, 'gbrass', 22); b.egg((0, 2.5, .04), (.2, .15, .1), 'gfrog', 2); [b.egg((s * .12, 2.63, .08), (.065, .065, .065), 'eyey', 1) for s in (-1, 1)]
# ---------------------------------------------------------------- the secret crab cave (rooms, stones and pools must match RealmCrab.cs)
import props_realm as _P; from mathutils import noise
P.COL.update({'crk': '#3c4c80', 'crk2': '#2f3c6b', 'crk3': '#485a94', 'crfl': '#6c6a84', 'crfl2': '#5e5b76', 'aqp': ('#2bb9d6', .75), 'aqp2': ('#46d2e6', .85), 'aqr': '#a9e6ea', 'shelp': '#f2a7a0', 'shelc': '#efe3c6', 'shelg': '#74b9b2', 'starf': '#f08a4a', 'aqcap': ('#4fe3f2', .8)})
CRAB_ROOMS = [dict(n='in', x=(-4.5, 4.5), z=(0, 14), h=7), dict(n='pools', x=(-11, 11), z=(14, 40), h=10), dict(n='tide', x=(-10, 10), z=(40, 84), h=11, pit=1), dict(n='gap', x=(-4.5, 4.5), z=(84, 89), h=7.5)]
CRAB_STONES = [(0, 44.5, 2.0, .45), (2.2, 48.9, 1.7, -.75), (-.6, 53.0, 1.7, -.75), (-3.2, 57.2, 2.2, .45), (-.6, 61.4, 1.7, -.75), (2.6, 65.2, 1.7, -.75), (1.0, 69.6, 1.7, -.75), (-1.8, 73.6, 2.2, .45), (.8, 77.8, 1.7, -.75), (0, 81.6, 1.5, .1)]
HALL_Z, HALL_R = 108, 20
def starfish(b, x, y, z, r, nrm=(0, 1, 0), col='starf', roll=0):
    n = Vector(nrm).normalized(); a = n.cross(Vector((0, 1, 0)) if abs(n.y) < .9 else Vector((1, 0, 0))).normalized(); c = n.cross(a); o = Vector((x, y, z))
    for k in range(5): t = k * 1.25664 + roll; d = a * math.cos(t) + c * math.sin(t); b.rod([tuple(o + n * .1 * r), tuple(o + d * r * .55 + n * .1 * r), tuple(o + d * r)], [r * .26, r * .2, r * .05], col, 5)
def scallop(b, x, y, z, r, yaw=0, tip=20, col='shelp'):
    m = Matrix.Rotation(math.radians(yaw), 3, 'Y') @ Matrix.Rotation(math.radians(-tip), 3, 'X'); o = Vector((x, y, z)); n = 7
    for k in range(n): a = (k - 3) * .4; d = Vector((math.sin(a), math.cos(a), 0)) * r * (1 - .02 * abs(k - 3) ** 2); b.rod([tuple(o), tuple(o + m @ (d * .55 + Vector((0, 0, .10 * r)))), tuple(o + m @ d)], [r * .06, r * .16, r * .19], (col, 'shelc')[k % 2], 5)
def conch(b, x, y, z, r, yaw=0, col='shelc'):
    m = Matrix.Rotation(math.radians(yaw), 3, 'Y'); [b.egg(tuple(Vector((x, y + r * (.8 - .1 * k), z)) + m @ Vector((0, 0, k * r * .55))), (r * (1 - .2 * k), r * (.85 - .17 * k), r * .5), (col, 'shelp')[k % 2], 2) for k in range(4)]
def pool(b, x, z, rx, rz, seed=1, y=0):
    r = random.Random(seed); P0 = [(x + math.cos(a) * rx * q, z + math.sin(a) * rz * q) for a, q in ((k / 14 * 6.28318, r.uniform(.86, 1.08)) for k in range(14))]
    n0 = len(b.v); b.v += [tuple(uu(x, y + .05, z))] + [tuple(uu(px, y + .05, pz)) for px, pz in P0]; b.f += [([n0, n0 + 1 + (k + 1) % 14, n0 + 1 + k], ('aqp', 'aqp2')[k % 2], 1.5) for k in range(14)]
    b.f = [([f[0], f[2], f[1]], n, 2) if i >= len(b.f) - 14 and False else (f, n, int(sh)) for i, (f, n, sh) in enumerate(b.f)]
    for k, (px, pz) in enumerate(P0): q = r.uniform(.28, .6); b.blob(uu(px + (px - x) * .06, y, pz + (pz - z) * .06), (q * 1.2, q * 1.2, q * .5), ('crfl', 'crk3', 'aqr')[0 if k % 4 else 1], 1, .3)
def barrel(b, x, y, z, yaw=0, lie=True):
    m = Matrix.Rotation(math.radians(yaw), 3, 'Y'); d = m @ Vector((0, 0, 1)) if lie else Vector((0, 1, 0)); o = Vector((x, y + (.45 if lie else 0), z)); b.rod([tuple(o), tuple(o + d * .6), tuple(o + d * 1.2)], [.36, .47, .36], 'wood', 9); [b.ring(tuple(o + d * t), tuple(d), .42, .05, .08, 'iron', 10) for t in (.25, .95)]
def coins(b, x, y, z, r, n, seed=2):
    rr = random.Random(seed); b.blob(uu(x, y, z), (r, r * .8, r * .4), 'goldp', 1, .15); [b.disc((x + rr.uniform(-1, 1) * r * 1.5, y + .02, z + rr.uniform(-1, 1) * r * 1.4), (rr.uniform(-.3, .3), 1, rr.uniform(-.3, .3)), .13, .13, .04, 'goldp', 8) for _ in range(n)]
def anchor(b, x, y, z, yaw=0):
    m = Matrix.Rotation(math.radians(yaw), 3, 'Y') @ Matrix.Rotation(math.radians(24), 3, 'X'); q = lambda *p: tuple(Vector((x, y, z)) + m @ Vector(p)); b.rod([q(0, 0, 0), q(0, 3.0, 0)], .15, 'iron', 7); b.rod([q(-.8, 2.4, 0), q(.8, 2.4, 0)], .12, 'iron', 6); b.rod([q(-1.2, 1.0, 0), q(-.8, .2, 0), q(0, -.1, 0), q(.8, .2, 0), q(1.2, 1.0, 0)], [.05, .17, .2, .17, .05], 'iron', 7); b.ring(q(0, 3.25, 0), tuple(m @ Vector((0, 0, 1))), .28, .08, .1, 'iron', 10)
def crabcave(b):
    """Everything that doesn't move: the way in, the pools, the tide room, the king's hall. z = 0 is the door."""
    b.jit = .45; rn = random.Random(11); wall, floor = ['crk', 'crk2', 'crk', 'crk3'], ['crfl', 'crfl2']
    was = P.PLC.walls; fake = dict(n='hall', x=(-20, 20), z=(89, 128), h=7.5)
    try:
        P.PLC.walls = lambda R_: [w for w in was(list(R_) + [fake]) if w[0] is not fake]
        P.rooms(b, CRAB_ROOMS, wall, floor, ['crk2', 'crk'], 1.7, 2.4, ['crk2'])
    finally: P.PLC.walls = was
    def rock(a, y, amp): p = Vector((math.sin(a) * 3.1, y * .30, math.cos(a) * 3.1)); return (noise.noise(p) * 1.3 + noise.noise(p * 2.3) * .6) * amp
    dl = math.asin(4.7 / HALL_R); H0 = 7.5
    def low(u, v): a = -math.pi + dl + u * (2 * math.pi - 2 * dl); e = min(1, 7 * min(u, 1 - u)); r = HALL_R + 1.0 * max(-.4, rock(a, v * H0, 1.2)) * e; return uu(math.sin(a) * r, v * H0, HALL_Z + math.cos(a) * r)
    def high(u, v):
        a = -math.pi + u * 2 * math.pi; e = min(1, 7 * min(abs(u), abs(1 - u)) + v * 3); q = math.cos(v * 1.5708); r = (HALL_R + 1.0 * max(-.4, rock(a, H0 + v * 6, 1.2)) * e) * max(0, q) ** .75; return uu(math.sin(a) * r, H0 + 5.6 * math.sin(v * 1.5708) + rock(a, 9 + v * 5, .8) * v * (v < .99), HALL_Z + math.cos(a) * r)
    col = lambda c, n: (rn.choice(wall), .15 + (.5 if c.z > 9 else 0)); b.grid(low, 44, 4, col, flip=False); b.grid(high, 48, 6, col, flip=False)
    b.grid(lambda u, v: uu(math.sin(u * 6.28318) * HALL_R * 1.06 * v, (.10 * noise.noise(Vector((math.sin(u * 6.28318) * v * 5, math.cos(u * 6.28318) * v * 5, 2))) if v > .5 else 0) - .06, HALL_Z + math.cos(u * 6.28318) * HALL_R * 1.06 * v), 30, 9, lambda c, n: (rn.choice(floor), 0), wrap=True, flip=True)
    for x, z, r, y in CRAB_STONES: b.cone(uu(x, -4, z), r * 1.15, r * 1.03, 4 + y, ['crfl', 'crk3'] if y < 0 else ['crfl', 'crfl2'], seg=10, rough=.05, flat_top='aqr' if y < 0 else 'moss2')
    for i, (x, z, a, c) in enumerate(((-7.4, 20, 2.4, 3.0), (7.6, 25, 2.2, 3.6), (-7.2, 33, 2.8, 2.8), (6.8, 35.6, 2.2, 1.9))): pool(b, x, z, a, c, 20 + i)
    for i, (x, z, a, c) in enumerate(((-9.5, 99, 3.6, 4.6), (10.5, 101, 2.8, 3.6), (-14, 111, 2.6, 3.4), (14.5, 111, 2.4, 3.8), (-5.5, 93, 1.8, 1.4))): pool(b, x, z, a, c, 40 + i)
    # shells and starfish on the walls, mushrooms with glowing caps, stalactites
    for x, y, z, r, s in ((-10.6, 3.2, 18, .9, 1), (-10.7, 5.0, 23.5, .6, 1), (10.7, 3.0, 20, .8, -1), (10.6, 5.4, 27, 1.0, -1), (-10.7, 3.6, 30, 1.0, 1), (10.7, 2.8, 32, .6, -1), (-4.2, 2.6, 6, .6, 1), (4.2, 3.6, 9, .7, -1), (-9.7, 3.5, 48, .9, 1), (9.7, 4.0, 60, 1.0, -1), (-9.7, 3.0, 70, .8, 1)): starfish(b, x, y, z, r, (s, 0, 0), ('starf', 'shelp', 'coral')[int(z) % 3], z)
    for x, z, h, r in ((-9.4, 26.5, 3.2, 1.7), (9.6, 16.4, 2.4, 1.3), (9.4, 30.5, 4.2, 2.1), (-9.6, 37.6, 2.2, 1.2), (-16.5, 105, 5.0, 2.8), (16.8, 104.5, 5.8, 3.1), (-11.5, 121, 6.4, 3.0), (12, 121.5, 5.4, 2.7), (-13.5, 95.6, 2.2, 1.2), (13.8, 96, 2.6, 1.4)): P.ushroom(b, x, z, h, r, 'aqcap')
    for k in range(9): a = k * 2.4; P.ushroom(b, math.sin(a) * 17.6, HALL_Z + math.cos(a) * 17.6 if abs(math.sin(a)) > .35 else HALL_Z + abs(math.cos(a)) * 17.6, rn.uniform(.6, 1.3), rn.uniform(.35, .6), rn.choice(['capv', 'capp', 'aqcap']))
    for r in CRAB_ROOMS[1:3]:
        for k in range(int((r['z'][1] - r['z'][0]) / 2.4)): P.spike(b, rn.uniform(*r['x']) * .92, r['h'] + .5, rn.uniform(r['z'][0] + 1, r['z'][1] - 1), rn.uniform(.4, .9), rn.uniform(1.2, 3.0), 'crk', True)
    for k in range(16): a, q = rn.uniform(0, 6.28), rn.uniform(4, 17); P.spike(b, math.sin(a) * q, 13.6 - q * q * .012, HALL_Z + math.cos(a) * q, rn.uniform(.5, 1.0), rn.uniform(1.6, 3.2), 'crk', True)
    for x, z, r, y, t, c in ((-3.4, 3.4, .7, 30, 40, 'shelp'), (9.2, 21.4, 1.1, -60, 30, 'shelg'), (-9.4, 16.2, .9, 60, 30, 'shelp'), (3.6, 87, .7, -40, 40, 'shelg'), (-7.6, 90.6, 1.2, 20, 35, 'shelp'), (8.2, 91.4, 1.3, -20, 35, 'shelg'), (17, 116, 1.2, -90, 30, 'shelp')): scallop(b, x, 0, z, r, y, t, c)
    for x, z, r, y in ((9.4, 38.3, .55, 120), (-3.6, 11.4, .45, 40), (-17.4, 100, .7, 80), (6.6, 90.6, .45, 200)): conch(b, x, 0, z, r, y)
    # what the sea washed in
    barrel(b, 8.6, 0, 18.6, 70); barrel(b, 9.4, 0, 19.8, 0, False); anchor(b, -9.6, 0, 28.6, 60); barrel(b, 15.6, 0, 107, 30); coins(b, 14.6, 0, 106, .5, 16, 3); barrel(b, -16.4, 0, 116.5, 100); [b.bx((x, y, z), (.22, .16, 4.2), 'wood2', .02, R(q, 'Z')) for x, y, z, q in ((9.6, .3, 24.2, 20), (9.2, .5, 23.6, -30))]
    b.f = [(q, n, s) for f, n, s in b.f for q in ([f] if len(f) != 4 else [[f[0], f[1], f[2]], [f[0], f[2], f[3]]])]
def crabtide(b):
    """The sea in the tide room, 20.4 x 44, origin in its middle; the game moves it up and down."""
    b.jit = .12; b.grid(lambda u, v: uu((u - .5) * 23, .09 * math.sin(u * 19 + v * 23), (v - .5) * 44), 12, 24, lambda c, n: ('aqp', .3 * math.sin(c.x * 1.7 + c.y * .9)), flip=False)
def crabwall(b):
    """The rocks at Crab Cove around the hidden door. You come from the front (-z); the opening is 7 wide and 6.2 high. Origin on the ground in the doorway."""
    b.jit = .5; c = ['stone', 'stone2', 'stone']; rn = random.Random(3)
    for s in (-1, 1):
        for y, z, r in ((-.6, 1.4, 2.9), (2.6, 1.8, 2.7), (5.4, 2.2, 2.6), (.4, 4.6, 3.6), (4.4, 5.2, 3.6)): b.blob(uu(s * (3.75 + r), y + .4, z), (r, r * 1.05, r * .95), c, 2, .16, flat_top='moss')
        b.blob(uu(s * 10.4, -.4, 3.4), (3.0, 3.2, 2.6), c, 2, .2, flat_top='moss')
    for x, y, r in ((-3.2, 8.6, 2.5), (0, 8.9, 2.75), (3.2, 8.5, 2.5)): b.blob(uu(x, y, 2.6), (r, 2.6, r * .95), c, 2, .14, flat_top='moss2')
    b.blob(uu(0, 6.6, 6.4), (6.6, 3.4, 4.0), c, 2, .16, flat_top='moss'); b.bx((0, -1.2, 3.2), (8.6, 8.6, .3), 'dark', 0)
    [b.disc((x, y, z), (nx, .3, -1), r * 1.2, r, .16, 'shelc', 8) for x, y, z, r, nx in ((-4.4, 1.1, -1.0, .22, .3), (-4.9, 1.7, -1.1, .16, .3), (4.6, .9, -1.1, .2, -.3), (5.1, 2.6, -1.0, .18, -.3), (4.4, 1.6, -1.0, .14, -.3))]; starfish(b, 5.2, 3.6, -.95, .55, (-.2, .1, -1)); starfish(b, -5.4, 2.7, -1.2, .42, (.2, .1, -1), 'shelp')
def crabslab(b):
    """The door: one smooth slab. Its shells only look like a pattern once you know. Origin on the ground."""
    b.jit = .3; b.bx((0, -.4, 0), (7.7, 7.0, .8), ['stone2'][0], .22)
    for k in range(9): a = math.pi * (k + .5) / 9; b.disc((math.cos(a) * 2.5, 1.7 + math.sin(a) * 2.9, -.42), (0, 0, -1), .27, .22, .12, ('shelp', 'shelc')[k % 2], 9)
    b.egg((0, 2.3, -.42), (.95, .62, .16), 'shelp', 2); [b.rod([(s * .8, 2.5, -.45), (s * 1.35, 2.95, -.45), (s * 1.2, 3.5, -.45)], [.13, .16, .05], 'shelp', 5) for s in (-1, 1)]; [b.rod([(s * .55, 2.0, -.45), (s * (1.0 + .25 * k), 1.75 - .3 * k, -.45), (s * (1.1 + .3 * k), 1.35 - .3 * k, -.45)], .06, 'shelp', 4) for s in (-1, 1) for k in range(3)]; [b.egg((s * .3, 3.0, -.45), (.13, .17, .1), 'shelc', 1) for s in (-1, 1)]
def seatreasure(b):
    """A small chest the sea brought, half open, with coins, a pearl and seaweed."""
    b.jit = .2; b.bx((0, 0, 0), (1.2, .6, .8), 'gwood2', .05); b.bx((0, .72, .42), (1.2, .22, .8), 'gwood', .06, R(0, 'Z') @ R(52, 'X')); [b.bx((x, -.01, 0), (.1, .64, .84), 'gbrass', .01) for x in (-.42, .42)]; b.blob(uu(0, .58, 0), (.5, .32, .22), 'goldp', 2, .1); b.egg((.2, .78, -.05), (.13, .13, .13), 'white', 2, bias=1); coins(b, .1, -.08, -.75, .26, 9, 5); b.rod([(-.7, 0, -.4), (-.5, .5, -.3), (-.1, .72, -.36), (.3, .5, -.44)], [.05, .08, .07, .02], 'vine', 5)
def dome(b): b.jit = 0; b.egg((0, 0, 0), (1.3, 1.25, 1.3), 'dome', 3)

# ---------------------------------------------------------------- level 1: Mossy Trail to Hollow Tree Run (sizes and places must match TrailRoute.cs)
P.COL.update({'sap': ('#ffb62e', .95), 'termi': '#d9a66a', 'termi2': '#a86a3a', 'bkin': '#6f4d30', 'bkin2': '#5a3d26', 'bkin3': '#83603c', 'ringl': '#cfa468', 'ringd': '#ab7d49', 'waspn': '#dcbd80', 'waspn2': '#b98f50', 'silk': ('#f4fbff', .4), 'sunny': ('#fff0b8', 1.0)})
LOG_R, LOG_L, END_L = 33, 570, 40
def _bark(b, z0, z1, a0, a1, nu, nv, cols, seed=0, r=LOG_R, inward=False):
    rn = random.Random(seed)
    def f(u, v): a = a0 + (a1 - a0) * u; z = z0 + (z1 - z0) * v; k = r + (1.5 * math.sin(a * 13 + z * .03) + 1.6 * noise.noise(Vector((math.sin(a) * 4, math.cos(a) * 4, z * .02 + seed))) if not inward else 0); return uu(math.sin(a) * k, math.cos(a) * k, z)
    b.grid(f, nu, nv, lambda c, n: ('moss' if n.z > .55 and rn.random() < .75 else 'moss2' if n.z > .35 and rn.random() < .5 else rn.choice(cols), 0), flip=inward)
def _cap(b, z, face, hole, hy, rmax=LOG_R, a0=0, a1=6.28318, nu=36):
    """A cut end with year rings and a dark round opening."""
    def f(u, v): a = a0 + (a1 - a0) * u; q = v ** .9; h = Vector((math.sin(a) * hole, hy + math.cos(a) * hole)); o = Vector((math.sin(a), math.cos(a))) * (rmax + .8 * math.sin(a * 13)); p = h.lerp(o, q); return uu(p.x, p.y, z + face * (.5 * noise.noise(Vector((p.x * .2, p.y * .2, 3))) - 1.2 * (1 - q)))
    b.grid(f, nu, 9, lambda c, n: (('ringl', 'ringd', 'ringl', 'ringl', 'ringd')[int(math.hypot(c.x, c.z - hy * .5) * .62) % 5], .2), wrap=abs(a1 - a0 - 6.28318) < .01, flip=face > 0)
def traillog(b):
    b.jit = .5; _bark(b, 0, LOG_L, 0, 6.28318, 40, 34, ['bark', 'bark2', 'bark'], 1); _cap(b, 0, -1, 11.4, 4)
    for z, a, L, r in ((60, .5, 26, 5), (150, -.7, 34, 6), (240, .9, 22, 4.5), (330, -.3, 30, 5.5), (420, .6, 26, 5)): d = Vector((math.sin(a), math.cos(a), .35)).normalized(); o = Vector((math.sin(a) * LOG_R * .8, math.cos(a) * LOG_R * .8, z)); b.rod([tuple(o), tuple(o + d * L * .5 + Vector((0, 2, 0))), tuple(o + d * L)], [r, r * .8, r * .55], 'bark', 9); b.blob(uu(*(o + d * L * .3 + Vector((0, r * .8, 0)))), (r * 1.3, r * 1.3, r * .6), 'moss2', 1, .2)
    rn = random.Random(4)
    for k in range(26): a, z = rn.uniform(-1.0, 1.0), rn.uniform(4, 200); q = rn.uniform(1.6, 4.4); b.blob(uu(math.sin(a) * LOG_R, math.cos(a) * LOG_R, z), (q * 1.6, q * 1.4, q), ['moss', 'moss2', 'light'], 1, .25)
    for x, y, r, h, c in ((-22, 16, 5, 9, 'capp'), (-27, 6, 3.4, 6, 'capc'), (24, 12, 4.4, 8, 'capv'), (19, -6, 3, 5, 'capp')): b.cone(uu(x, y - 1, -h * .4), r * .3, r * .24, h * .6, 'stem', 7); b.blob(uu(x, y + h * .42, -h * .4), (r, r, r * .55), c, 2, .04, .4, cut=-.1)
    for k in range(14): a = -1.2 + k * .185; y = math.cos(a) * LOG_R; b.rod([(math.sin(a) * LOG_R, y, -.6), (math.sin(a) * (LOG_R - 2), y - 7 - 5 * rn.random(), -1.4), (math.sin(a) * (LOG_R - 3), y - 13 - 9 * rn.random(), -1.2)], [.45, .35, .12], 'vine', 5)
def logend(s):
    def f(b):
        """One half of the far end. Splits off sideways: hinge along the bottom, at the origin's height -33."""
        b.jit = .5; a0, a1 = (0, math.pi) if s > 0 else (math.pi, 2 * math.pi); _bark(b, 0, END_L, a0, a1, 20, 5, ['bark', 'bark2', 'bark'], 7); _bark(b, 0, END_L, a0, a1, 12, 5, ['bkin', 'bkin2', 'bkin3'], 9, 12.5, True); _cap(b, END_L, 1, 12.0, 1, LOG_R, a0, a1, 18)
        for e in ((0, 12.5, 33), (0, -33, -12.5)): b.f += []; n0 = len(b.v); k = 7; b.v += [tuple(uu(s * (.3 + .8 * (i % 2)), e[1] + (e[2] - e[1]) * j / 3, END_L * i / k)) for j in range(4) for i in range(k + 1)]; b.f += [([n0 + j * (k + 1) + i + q for q in ((0, 1, k + 2, k + 1) if s < 0 else (0, k + 1, k + 2, 1))], ('ringl', 'ringd')[(i + j) % 2], 1) for j in range(3) for i in range(k)]
    return f
def millhouse(b):
    b.jit = .25; b.bx((0, -4, 0), (8, 5, 7), 'stone', .2); b.bx((0, 1, 0), (7.4, 4.6, 6.4), 'plaster', .1); [b.bx((x, 1, z), (.5, 4.7, .5), 'wooddk', .05) for x in (-3.6, 3.6) for z in (-3.1, 3.1)]; b.bx((0, 3.2, -3.25), (7.4, .4, .2), 'wooddk', .03)
    for s in (-1, 1): b.bx((s * 2.4, 5.2, 0), (5.6, .5, 8), ('red2', 'red')[s > 0], .1, R(s * -38, 'Y')); 
    b.blob(uu(-2.6, 6.6, 1), (2, 2.2, .5), 'moss2', 1, .2); b.bx((0, 1, -3.3), (1.8, 3, .2), 'wood2', .05); b.bx((2.3, 2.4, -3.3), (1.2, 1.2, .16), 'window', .04); b.bx((-2.3, 2.4, -3.3), (1.2, 1.2, .16), 'window', .04); b.rod([(3.6, 1.2, 0), (6.4, 1.2, 0)], .28, 'wooddk', 7)
def millwheel(b):
    """Turns round the x axis; 9.6 m across."""
    b.jit = .3; [b.ring((s * .9, 0, 0), (1, 0, 0), 4.6, .5, .25, 'wood2', 22) for s in (-1, 1)]; b.disc((-1.2, 0, 0), (1, 0, 0), .7, .7, 2.4, 'wooddk', 10)
    for k in range(12): a = k * .5236; c, s = math.cos(a), math.sin(a); b.rod([(0, 0, 0), (0, c * 4.4, s * 4.4)], .16, 'wood', 5) if k % 2 == 0 else None; b.bx((0, c * 4.4, s * 4.4), (1.9, .16, 1.3), 'plank', .03, R(-math.degrees(a), 'X'))
def stumpstep(b): b.jit = .4; b.cone(uu(0, -9, 0), 2.1, 1.75, 9, ['bark', 'bark2'], 10, rough=.12); b.disc((0, -.05, 0), (0, 1, 0), 1.8, 1.72, .12, 'ringl', 14); b.ring((0, .05, 0), (0, 1, 0), 1.1, .16, .05, 'ringd', 14); b.blob(uu(1.2, -.1, .8), (.8, .7, .3), 'moss2', 1, .2)
def floatlog(b): b.jit = .4; b.rod([(-5, -.8, 0), (0, -.8, .1), (5, -.8, 0)], [1.05, 1.15, 1.0], 'bark', 10); [b.disc((s * 5, -.8, 0), (s, 0, 0), .95, .95, .1, 'ringl', 10) for s in (-1, 1)]; b.blob(uu(0, .12, 0), (3.6, .85, .2), 'moss', 1, .15); b.rod([(2.4, -.2, .3), (3.0, 1.0, .9)], [.25, .12], 'bark2', 6)
def climbvine(b):
    b.jit = .5; rn = random.Random(3)
    for x, z in ((-.45, 0), (0, -.2), (.45, .05)): b.rod([(x, 0, z), (x + .3, 4, z), (x - .2, 8, z + .1), (x, 13, z)], [.22, .18, .17, .14], 'vine', 6)
    for k in range(34): y = .4 + k * .37; b.blob(uu(rn.uniform(-.9, .9), y, rn.uniform(-.7, .1)), (.42, .3, .24), ['light', 'light2', 'moss2'], 1, .25); 
    [b.egg((rn.uniform(-.7, .7), 1.5 + k * 2.2, -.55), (.24, .24, .24), 'yelfl', 1) for k in range(5)]
def bigbranch(b): b.jit = .4; b.rod([(0, -1.5, -7), (.6, -1.4, 0), (0, -1.5, 7)], [1.7, 1.9, 1.6], 'bark', 9); b.bx((0, -.42, 0), (4.4, .42, 13.4), 'moss', .2); [b.blob(uu(x, -.1, z), (1.5, 1.7, .16), 'moss2', 1, .2) for x, z in ((-1, -4), (1, 1), (-.6, 5))]; [b.blob(uu(s * 3.6, -.6, z), (1.7, 1.9, 1.3), ['light', 'oak2', 'light2'], 1, .25) for s, z in ((-1, -5), (1, -2), (-1, 3), (1, 6))]
def mossgate(b):
    """A wall across the path, 7 m opening, 6 high."""
    b.jit = .3; c = ['stone', 'stone2', 'stonelt']
    for s in (-1, 1):
        for i in range(5):
            for j in range(4 - (i > 2)): b.blob(uu(s * (4.9 + i * 2.7), 1.0 + j * 2.1, .2 * ((i + j) % 2)), (1.6, 1.25, 1.18), c, 2, .12, flat_top='moss2' if j == 3 - (i > 2) else None)
        b.bx((s * 4.3, -.5, 0), (1.7, 8.6, 2.6), 'stone', .2); b.blob(uu(s * 4.3, 8.3, 0), (1.3, 1.6, .6), 'moss', 1, .2); b.disc((s * 4.3, 6.4, -1.35), (0, 0, -1), .62, .5, .2, 'moss2', 12)
    b.bx((0, 6.6, 0), (9.2, 1.5, 2.0), 'stone2', .25); b.egg((0, 7.4, -1.05), (.6, .6, .2), 'capglow', 2, bias=.6); b.blob(uu(1.6, 8.2, 0), (2.2, 1.0, .5), 'moss2', 1, .2)
def gatedoor(b): b.jit = .2; [b.bx((-3 + k * 1.0, 0, 0), (.62, 6.6, .4), 'wood', .06) for k in range(7)]; [b.bx((0, y, -.05), (7.0, .55, .55), 'wooddk', .05) for y in (.9, 3.2, 5.5)]; [b.egg((-3 + k * 1.0, y, -.38), (.12, .12, .1), 'iron', 1) for k in range(7) for y in (1.17, 3.47, 5.77)]
def stoneplate(b): b.jit = .15; b.disc((0, -.1, 0), (0, 1, 0), 2.5, 2.3, .28, 'stone2', 16); b.disc((0, .18, 0), (0, 1, 0), 1.75, 1.6, .16, 'stonelt', 16); b.ring((0, .33, 0), (0, 1, 0), 1.2, .2, .05, 'capglow', 18, bias=.6)
def hollowpillar(b): b.jit = .5; b.cone(uu(0, -28, 0), 6.6, 4.3, 28, ['rock', 'rock2', 'stone2'], 11, rough=.5, flat_top='moss'); b.blob(uu(0, -.18, 0), (4.4, 4.4, .3), ['moss', 'moss2'], 2, .08); [b.blob(uu(math.cos(a) * 3.9, -.5, math.sin(a) * 3.9), (1.2, 1.2, .8), 'moss2', 1, .3) for a in (.4, 1.7, 3.0, 4.2, 5.4)]
def bough(b):
    """The great bough over the wasp hollow: the swings hang from it. Along +z, 84 m."""
    b.jit = .5; b.rod([(math.sin(k * .9) * 1.6, math.sin(k * .7) * 1.2, k * 7.0) for k in range(13)], [3.4 - .13 * k for k in range(13)], 'bark', 10); rn = random.Random(8); [b.blob(uu(rn.uniform(-1, 1), 2.6, k * 6 + 2), (2.4, 3.2, .9), ['moss', 'moss2'], 1, .2) for k in range(13)]
    for k in range(6): s = (-1) ** k; z = 8 + k * 13; b.rod([(0, 0, z), (s * 7, 3.5, z + 3), (s * 13, 6, z + 5)], [1.3, .9, .4], 'bark', 6); [b.blob(uu(s * (10 + 3 * j), 6 + j, z + 4 + 2 * j), (4.2, 4.2, 3.2), ['light', 'oak2', 'light2'], 1, .22) for j in range(2)]
def silkrope(b): b.jit = .1; b.rod([(0, 0, 0), (0, 1, 0)], .06, 'silk', 5, bias=.5)
def silkseat(b): b.jit = .1; b.rod([(0, 1.7, 0), (-.7, .3, 0), (-.62, 0, 0), (.62, 0, 0), (.7, .3, 0), (0, 1.7, 0)], .075, 'silk', 6, bias=.6); b.egg((0, 1.72, 0), (.18, .18, .18), 'silk', 1, bias=.8); b.rod([(-.62, 0, 0), (.62, 0, 0)], .12, 'silk', 6, bias=.5)
def waspnest(b): b.jit = .2; [b.egg((0, -k * .62, 0), (.75 + .42 * math.sin((k + 1) * .62), .46, .75 + .42 * math.sin((k + 1) * .62)), ('waspn', 'waspn2')[k % 2], 2) for k in range(5)]; b.disc((0, -2.55, .75), (0, -.5, 1), .34, .3, .12, 'dark', 10); b.rod([(0, .3, 0), (0, 4, 0)], .12, 'vine', 5)
def termite(b):
    """Walks along +x like the beetle (Unity turns it)."""
    b.jit = .15; b.egg((-.42, .26, 0), (.42, .26, .26), 'termi', 2); b.egg((-.72, .27, 0), (.2, .2, .2), 'termi2', 1); b.egg((.02, .24, 0), (.2, .17, .17), 'termi2', 2); b.egg((.32, .28, 0), (.25, .22, .23), 'termi2', 2); [b.rod([(.5, .22, s * .12), (.72, .2, s * .16), (.84, .2, s * .03)], [.05, .05, .015], 'dark', 5) for s in (-1, 1)]; [b.egg((.42, .38, s * .14), (.06, .07, .05), 'white', 1) for s in (-1, 1)]; [b.egg((.465, .385, s * .15), (.03, .04, .03), 'facedk', 1) for s in (-1, 1)]
    for s in (-1, 1): [b.rod([(x, .2, s * .12), (x + dx * .5, .3, s * .38), (x + dx, 0, s * .52)], .03, 'termi2', 4) for x, dx in ((-.15, -.2), (.02, 0), (.18, .2))]; b.rod([(.42, .45, s * .08), (.62, .62, s * .2)], .02, 'termi2', 4)
def sapdrip(b): b.jit = .15; b.blob(uu(0, 0, 0), (.55, .5, .3), 'sap', 2, .1, .6); [b.rod([(x, 0, z), (x, -h, z)], [.14, .1], 'sap', 6, bias=.6) or b.egg((x, -h, z), (.15, .2, .15), 'sap', 1, bias=.9) for x, z, h in ((-.25, 0, 1.1), (.1, .1, 1.8), (.32, -.1, .7))]
def thornbar(b):
    """A twisted thorn branch across a tunnel, 11 m, along x."""
    b.jit = .3; p = [(-5.5, -.4, 0), (-2.6, .5, .3), (0, -.2, -.2), (2.7, .5, .2), (5.5, -.3, 0)]; b.rod(p, [.5, .42, .4, .42, .5], 'thorn', 7); rn = random.Random(2)
    for k in range(22): x = -5 + k * .46; a = rn.uniform(0, 6.28); b.cone(uu(x, .1 + .3 * math.sin(a), .3 * math.cos(a)), .13, .01, .75, 'thorn2', 4, 1, R(math.degrees(a) - 90, 'X'))
def woodplug(b): b.jit = .4; b.blob(uu(0, 0, 0), (1.5, 1.5, 1.45), ['ringl', 'ringd', 'bkin3'], 2, .16); b.rod([(-.5, .2, -1.2), (0, .5, -1.5), (.5, .2, -1.2)], .12, 'bark2', 5)
def mound(b): b.jit = .4; [b.cone(uu(x, 0, z), r, r * .35, h, ['bkin3', 'ringd'], 8, rough=.12) for x, z, r, h in ((0, 0, 1.4, 3.6), (1.3, .6, .9, 2.2), (-1.2, .5, .8, 1.7))]; [b.disc((x, y, z), (0, .1, -1), .24, .24, .1, 'dark', 8) for x, y, z in ((0, 1.6, -.95), (.4, .7, -1.2), (1.35, 1.0, -.1))]
def woodpecker(b):
    """Head and neck, looks along +z out of its hole."""
    b.jit = .15; b.rod([(0, -.3, -2.6), (0, 0, -1.0), (0, .25, 0)], [.62, .5, .46], 'white', 10); b.egg((0, .42, .1), (.62, .6, .66), 'white', 3); b.egg((0, .62, -.05), (.6, .5, .62), 'red', 3); [b.cone(uu(0, 1.0 + .1 * k, -.1 - k * .24), .2, .02, .55, 'red', 5, 0, R(-30 - 12 * k, 'X')) for k in range(3)]; b.rod([(0, .36, .55), (0, .28, 1.9)], [.2, .03], 'iron', 7); [b.egg((s * .42, .56, .42), (.17, .2, .14), 'yelfl', 2) for s in (-1, 1)]; [b.egg((s * .49, .55, .50), (.08, .11, .07), 'facedk', 1) for s in (-1, 1)]; [b.bx((s * .42, .70, .44), (.34, .13, .3), 'red2', .04, R(s * 12, 'Y')) for s in (-1, 1)]
def knothole(b): b.jit = .2; b.ring((0, 0, 0), (0, 0, 1), 1.75, .55, .7, 'bkin3', 14); b.disc((0, 0, -.1), (0, 0, 1), 1.75, 1.75, .06, 'sunny', 14, bias=1)
def splinter(b): b.jit = .4; b.rod([(-6, .3, 0), (0, 0, 0), (6, -.4, .2)], [.35, .9, .5], 'bkin3', 6); [b.rod([(x, 0, 0), (x + d, h, .3)], [.3, .02], 'ringl', 5) for x, d, h in ((-3, -1.4, 1.6), (1, 1.2, 1.9), (3.4, .9, -1.4), (-1, -.8, -1.6))]
def carving(b): b.jit = .1; b.bx((0, 0, 0), (1.3, 1.5, .28), 'ringl', .1); b.ring((0, .78, -.17), (0, 0, -1), .5, .1, .06, 'goldp', 16, bias=.6); [b.rod([(0, .8, -.18), (s * .42, .8 + h, -.18)], [.06, .03], 'goldp', 5, bias=.6) for s in (-1, 1) for h in (.22, .02)]; b.rod([(0, 1.12, -.18), (0, .42, -.18)], [.07, .04], 'goldp', 6, bias=.6)
TRAIL = {'TrailLog': traillog, 'TrailLogEndL': logend(-1), 'TrailLogEndR': logend(1), 'MillHouse': millhouse, 'MillWheel': millwheel, 'StumpStep': stumpstep, 'FloatLog': floatlog, 'ClimbVine': climbvine, 'BigBranch': bigbranch, 'MossGate': mossgate, 'GateDoor': gatedoor, 'StonePlate': stoneplate, 'HollowPillar': hollowpillar, 'Bough': bough, 'SilkRope': silkrope, 'SilkSeat': silkseat, 'WaspNest': waspnest, 'Termite': termite, 'SapDrip': sapdrip, 'ThornBar': thornbar, 'WoodPlug': woodplug, 'TermiteMound': mound, 'Woodpecker': woodpecker, 'KnotHole': knothole, 'Splinter': splinter, 'Carving': carving}

# ---------------------------------------------------------------- level 1, the side view inside the Hollow Tree (Dec 24)
def queenbody(b):
    """The Termite Queen's body without head and legs: looks along +z, feet at y 0, neck at (0, 1.75, 1.35)."""
    b.jit = .3; b.egg((0, 1.75, -1.9), (1.55, 1.5, 2.15), ['termi', 'termi', 'termi2'], 3); [b.ring((0, 1.75, -1.0 - k * .62), (0, 0, 1), 1.42 - .03 * k * k, .22, .20, 'ringl', 18) for k in range(4)]; b.egg((0, 1.75, .25), (1.1, 1.05, 1.0), 'termi2', 2)
    for k in range(4): b.egg((0, 2.55 - .1 * k, .55 - k * .75), (.95 - .06 * k, .55, .55), ['bkin3', 'ringd'], 2)      # her shell, scales of bark
    for s in (-1, 1): [b.cone(uu(s * (.75 + .1 * k), 2.6 - .12 * k, .2 - k * .8), .16, .02, .55, 'ringl', 5, 0, R(s * 28, 'Y')) for k in range(3)]
    b.jit = .1; [b.egg((s * .98, 1.35, .75), (.2, .2, .2), 'goldp', 1, bias=.4) for s in (-1, 1)]
def queenhead(b):
    """Origin at the neck, looks along +z. Heavy brows, big eyes, a crown of golden splinters."""
    b.jit = .15; b.egg((0, .1, .75), (.98, .92, .95), 'termi2', 3); b.egg((0, -.35, 1.25), (.62, .38, .5), 'termi', 2)
    for s in (-1, 1):
        b.egg((s * .46, .32, 1.42), (.33, .36, .24), 'white', 2, bias=1); b.egg((s * .40, .28, 1.62), (.14, .18, .08), 'dark', 2); b.rod([(s * .10, .52, 1.70), (s * .50, .74, 1.62), (s * .86, .86, 1.36)], [.10, .15, .08], 'dark', 6); b.rod([(s * .3, .9, .9), (s * .75, 1.5, 1.35), (s * 1.0, 1.55, 1.9)], [.07, .05, .03], 'termi', 5)
        b.egg((s * .72, -.15, 1.35), (.16, .13, .1), 'red', 1)
    b.ring((0, .92, .45), (0, 1, -.15), .62, .12, .22, 'goldp', 16, bias=.5); [b.cone(uu(.62 * math.sin(a), 1.0, .45 + .62 * math.cos(a)), .15, .02, .62 if i % 2 == 0 else .4, 'goldp', 5, .5) for i, a in enumerate([k * .785 for k in range(8)])]; b.egg((0, 1.05, 1.08), (.13, .16, .08), 'red', 1, bias=.6)
def queenjaw(b): b.jit = .1; b.rod([(0, 0, 0), (.45, -.02, .55), (.42, 0, 1.15), (.02, .02, 1.55)], [.24, .21, .15, .03], 'dark', 7); [b.cone(uu(.36 - .05 * k, 0, .55 + .3 * k), .08, .01, .24, 'ringl', 4, 0, R(-90, 'Y')) for k in range(3)]
def queenleg(b): b.jit = .15; b.rod([(0, 0, 0), (.95, .55, 0), (1.45, -1.25, .05)], [.20, .17, .06], 'termi2', 7); b.egg((.95, .55, 0), (.22, .22, .22), 'termi', 1); b.egg((1.47, -1.32, .1), (.16, .1, .22), 'dark', 1)
def bigacorn(b): b.jit = .2; b.egg((0, -.15, 0), (1.0, 1.12, 1.0), ['ringl', 'ringd'], 3); b.cone(uu(0, -1.3, 0), .02, .16, .22, 'dark', 6); b.egg((0, .52, 0), (1.1, .62, 1.1), 'bark', 3); [b.ring((0, .32 + .2 * k, 0), (0, 1, 0), 1.08 - .16 * k * k, .1, .1, 'bark2', 16) for k in range(3)]; b.rod([(0, 1.05, 0), (.08, 1.45, 0)], [.13, .1], 'bark2', 6)
def saplump(b): b.jit = .3; b.blob(uu(0, 0, 0), (.95, .55, 1.15), 'sap', 2, .18, .9); b.blob(uu(.1, -.95, 0), (.5, .4, .4), 'ringd', 1, .2); b.egg((-.3, .35, -.45), (.2, .26, .1), 'sunny', 1, bias=1)
def tumbleface(b):
    """Over the hopping owlet's angry brows: big round friendly eyes and a tiny green helmet with a horn like Flex's. Same origin as the owlet; Blender axes as in geraldgear, its face looks along +y."""
    E = lambda x, y, z: (x, z, -y) if False else (x, z, y)
    b.jit = .1
    for s in (-1, 1): b.egg((s * .215, 1.02, -.40), (.215, .235, .10), 'white', 3, bias=1); b.egg((s * .185, 1.0, -.485), (.115, .14, .05), 'dark', 2); b.egg((s * .225, 1.07, -.525), (.04, .045, .02), 'white', 1, bias=1); b.egg((s * .235, 1.255, -.35), (.21, .05, .12), 'uyel', 1)
    b.egg((0, 1.30, -.02), (.40, .24, .38), 'light', 3); b.ring((0, 1.24, -.02), (0, 1, 0), .385, .06, .07, 'goldp', 16, bias=.4); b.rod([(0, 1.44, -.16), (0, 1.66, -.26), (0, 1.86, -.20)], [.10, .065, .015], 'oak2', 7)
SIDE = {'QueenBody': queenbody, 'QueenHead': queenhead, 'QueenJaw': queenjaw, 'QueenLeg': queenleg, 'BigAcorn': bigacorn, 'SapLump': saplump, 'TumbleFace': tumbleface}

ADV = {'StormStone': stormstone, 'StormMark': stormmark, 'SnipeTower': tower, 'TowerLeg': towerleg, 'CannonBase': cannonbase, 'CannonGun': cannongun, 'WalkerBody': walkerbody, 'WalkerLeg': walkerleg, 'WalkerArm': walkerarm, 'WalkerDome': dome, 'Mirror': mirror, 'Vault': vault, 'VaultDoor': vaultdoor, 'Drain': drain, 'PowerCell': powercell, 'PowerSocket': powersocket, 'SlidePiece': slidepiece, 'Stalactite': stalactite, 'ShroomWall': shroomwall, 'WreckBeam': wreckbeam, 'Lookout': flagpole, 'WreckRib': wreckrib, 'SeaPiece': seapiece,
       'GiantHead': gianthead, 'GiantEye': gianteye, 'GiantTorso': gianttorso, 'GiantArm': giantarm, 'GiantHand': gianthand, 'GiantLeg': giantleg, 'MoonMark': moonmark, 'MoonLit': moonlit, 'StoneFace': stoneface, 'MoonBridge': moonbridge, 'BigFrog': bigfrog, 'BigFrogJaw': bigfrogjaw, 'FrogParty': frogparty, 'Pike': pike, 'PikeJaw': pikejaw, 'BubbleFlower': bubbleflower, 'Kelp': kelp, 'OwlEgg': owlegg, 'Knot': knot, 'Perch': perch,
       'Scooter': scooter, 'Meteor': meteor, 'Bell': bell, 'BellPost': bellpost, 'WaveWall': wavewall, 'Drawing': drawing, 'DigMark': digmark, 'HeartPiece': heartpiece, 'Beacon': beacon, 'BubbleGun': bubblegun, 'AcornGun': acorngun, 'StormGun': stormgun, 'GunRack': gunrack, 'CrabCave': crabcave, 'CrabTide': crabtide, 'CrabWall': crabwall, 'CrabSlab': crabslab, 'SeaTreasure': seatreasure}
ADV.update(TRAIL); ADV.update(SIDE)
# the new termites (props_termite.py, Dec 27)
P.COL.update({'tcream': '#f6e6bf', 'tband': '#d9b26c', 'thead': '#f08a2c', 'thead2': '#ffa948', 'tjaw': '#5a3020', 'shead': '#a83f1c'})      # the palette holds 256 names and is nearly full: everything else uses old colours
if __name__ == '__main__':
    out, pal = sys.argv[1:3]; only = sys.argv[3].split(',') if len(sys.argv) > 3 else None; P.NAMES[:] = list(P.COL); P.write_palette(pal); rep = {}
    for i, (name, fn) in enumerate(ADV.items()):
        if only and name not in only: continue
        P.reset(); b = Ship(seed=70 + i); fn(b); rep[name] = b.export(name, out)[0]
    print(json.dumps(rep))
