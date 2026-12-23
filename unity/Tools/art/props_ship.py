# The Greys' ships, designed (Dec 23): the moth hauler outside and inside, the round scout, the tanks, doors and floor panels.
# Same names, sizes, origins and room plan as the first versions in props_realm.py, so they drop straight in. Rooms: Tools/realm/places.py.
# Usage: python3 props_ship.py <out dir> <palette dir>   (writes the models here plus the whole palette, old colours in their old places)
# Look: pale worn hull, dark frames, one green light for the way, warm amber for the ship's lamps (P, Dec 23: not so pink), violet only where moths are.
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix
import props_realm as P
from props_realm import Build, PLC, uu, R, rooms, surf
P.COL.update({'sw': ('#dbe6de', .13), 'sw2': ('#c3d0c8', .11), 'sw3': ('#a5b5af', .07), 'sdk': '#3a474c', 'sdk2': '#2c363c', 'sblk': '#15131f', 'sblk2': '#231f33', 'mothglow': ('#8f6bff', .85), 'mothdim': ('#5a45a8', .45), 'mothlit': ('#efe4ff', 1.0), 'wayg': ('#3dffa0', 1.0), 'wpan': '#a9b8b6', 'wpan2': '#97a8a7', 'wlow': '#55656a', 'fplate': '#66787c', 'fplate2': '#5a6b70', 'fgrate': '#404d53', 'rust': '#8a6a55', 'screen': ('#7fe8c4', .75), 'cloth': '#7d6b90', 'lampw': ('#f1f6ff', 1.0), 'scrg': ('#35c763', .75), 'scry': ('#ffe34a', 1.0), 'scrp': ('#a06bff', .85), 'scro': ('#ff8f35', .9), 'ambl': ('#ffb547', 1.0)})
P.NAMES[:] = list(P.COL)

class Ship(Build):
    """Build with helpers in Unity metres (x east, y up, z north)."""
    def bx(s, c, size, col, bev=.06, rot=None, bias=0):
        """c = middle of the bottom; size = (x, y, z)."""
        bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0); w = (size[0], size[2], size[1]); bmesh.ops.scale(bm, vec=w, verts=bm.verts); bv = min(bev, min(w) * .45) if min(w) > .3 or bev > .1 else 0
        if bv > .01: bmesh.ops.bevel(bm, geom=list(bm.edges), offset=bv, segments=1, affect='EDGES', profile=.5)
        s.add(s.place(bm, uu(c[0], c[1] + (0 if rot is None else 0) + size[1] / 2, c[2]), rot), col, bias, False)
    def rod(s, pts, r, col, seg=6, bias=0): s.limb([uu(*p) for p in pts], r if hasattr(r, '__len__') else [r] * len(pts), col, seg, bias)
    def disc(s, c, nrm, r1, r2, h, col, seg=16, bias=0, roll=0):
        """A round (or hex) piece: starts at c, goes h along nrm (Unity)."""
        n = Vector(uu(*nrm)); q = n.to_track_quat('Z', 'Y').to_matrix() @ Matrix.Rotation(math.radians(roll), 3, 'Z'); s.cone(uu(*c), r1, r2, h, col, seg, bias, q, turn=False, grad=False)
    def ring(s, c, nrm, r, t, d, col, seg=16, bias=0, roll=0):
        """A flat frame around a hole: outer r + t, inner r, sticking out d along nrm."""
        n = Vector(uu(*nrm)); q = n.to_track_quat('Z', 'Y').to_matrix() @ Matrix.Rotation(math.radians(roll), 3, 'Z'); o = Vector(uu(*c)); prof = [(r + t, 0), (r + t * .8, d), (r + t * .15, d), (r, d * .3)]
        for (a, h), (b_, g) in zip(prof[:-1], prof[1:]): s.grid(lambda u, v: o + q @ Vector(((a + (b_ - a) * v) * math.cos(u * 6.28318), (a + (b_ - a) * v) * math.sin(u * 6.28318), h + (g - h) * v)), seg, 1, lambda c_, n_: (col, bias), wrap=True)
    def egg(s, c, size, col, sub=2, rot=None, bias=0): s.blob(uu(*c), (size[0], size[2], size[1]), col, sub=sub, rough=0, bias=bias, rot=rot)
    def loft(s, secs, nu, colfn, sub=3, cap='sdk'):
        """secs: (z, half width, bottom, top, squareness). Squareness .4 = boxy, 1 = round."""
        n = (len(secs) - 1) * sub
        def f(u, v):
            q = v * (len(secs) - 1); i = min(int(q), len(secs) - 2); k = q - i; k = k * k * (3 - 2 * k) * .5 + k * .5; z = secs[i][0] + (secs[i + 1][0] - secs[i][0]) * (q - i); w, lo, hi, e = [a + (c - a) * k for a, c in zip(secs[i][1:], secs[i + 1][1:])]; a = (u + .5 / nu) * 6.28318; c, t = math.cos(a), math.sin(a)
            return uu(math.copysign(abs(c) ** e, c) * w, (lo + hi) / 2 + math.copysign(abs(t) ** e, t) * (hi - lo) / 2, z)
        s.grid(f, nu, n, colfn, wrap=True, flip=True)
        for sec, fl in ((secs[0], 1), (secs[-1], 0)):      # caps
            z, w, lo, hi, e = sec; n0 = len(s.v); pts = [Vector(f(i / nu, 0 if fl else 1)) for i in range(nu)]; s.v += [tuple(p) for p in pts]; idx = list(range(n0, n0 + nu)); s.f.append((idx if fl else idx[::-1], cap, 1))
    def almond(s, c, size, m, col, side, bias=0):
        """A slanted eye: round at the inner end, pointed at the outer end. side = which way is out (Unity x)."""
        def f(u, v): t = v * 2 - 1; r = max(0, 1 - t * t) ** .72 * (1 - .34 * t); a = u * 6.28318; p = m @ Vector((-side * t * size[0], math.cos(a) * r * size[1], math.sin(a) * r * size[2])); return Vector(uu(*c)) + p
        j = s.jit; s.jit = .05; s.grid(f, 26, 18, lambda c_, n_: (col, bias), wrap=True, flip=side < 0); s.jit = j
    def merge(s, fn, at, yaw=0, k=1.0, tip=0):
        """A model from props_realm.py, put down somewhere in this one."""
        q = Build(seed=7); fn(q); m = Matrix.Translation(uu(*at)) @ Matrix.Rotation(math.radians(-yaw), 4, 'Z') @ Matrix.Rotation(math.radians(tip), 4, 'X') @ Matrix.Scale(k, 4); n0 = len(s.v); s.v += [tuple(m @ Vector(v)) for v in q.v]; s.f += [([i + n0 for i in f], c, h) for f, c, h in q.f]
    def hexa(s, c, nrm, r, col):
        n = Vector(uu(*nrm)); q = n.to_track_quat('Z', 'Y').to_matrix(); o = Vector(uu(*c)); n0 = len(s.v); s.v += [tuple(o + q @ Vector((math.cos(k * 1.0472) * r, math.sin(k * 1.0472) * r, 0))) for k in range(6)]; s.f.append((list(range(n0, n0 + 6)), col, 2))
    def tinymoth(s, c, nrm, size, turn=0.0, col='mothlit'):
        """A glowing moth shape: two wings, flat against something."""
        n = Vector(uu(*nrm)).normalized(); q = n.to_track_quat('Z', 'Y').to_matrix() @ Matrix.Rotation(turn, 3, 'Z'); o = Vector(uu(*c))
        for k in (-1, 1):
            for pts in (((0, .12), (.30, .78), (.98, .86), (.84, .16), (.08, -.06)), ((.06, -.06), (.72, .02), (.70, -.46), (.34, -.80), (0, -.34))):
                n0 = len(s.v); s.v += [tuple(o + q @ Vector((k * x * size, y * size, .28 * x * size))) for x, y in pts]; i = list(range(n0, n0 + 5)); s.f.append((i, col, 2)); s.f.append((i[::-1], col, 2))

# ---------------------------------------------------------------- outside: the moth hauler
def cargoship(b_):
    b = b_; b.jit = .12; rnd = b.rnd; hull = lambda c, n: ('sdk' if c.z < .75 else 'sw3' if c.z < 1.7 else 'sw2' if rnd.random() < .05 else 'sw', .15)
    # the body: three round cargo bellies with dark ribs between them, like a caterpillar
    b.loft([(-8.6, 5.6, .9, 7.8, .62), (-7.6, 6.9, .2, 8.5, .55), (-5.0, 7.2, 0, 8.7, .52), (-2.6, 6.9, .2, 8.5, .55), (-1.9, 6.3, .7, 8.0, .6)], 32, hull)
    b.loft([(-1.7, 6.3, .7, 8.0, .6), (-1.0, 6.9, .2, 8.5, .55), (1.6, 7.2, 0, 8.7, .52), (4.0, 6.9, .2, 8.5, .55), (4.7, 6.3, .7, 8.0, .6)], 32, hull)
    b.loft([(4.9, 6.2, .7, 7.9, .6), (5.6, 6.7, .3, 8.3, .55), (8.0, 6.7, .3, 8.2, .55), (10.6, 5.6, .9, 7.4, .6), (12.4, 4.2, 1.6, 6.4, .7)], 32, hull)
    for z, w, hi in ((-1.8, 6.75, 8.35), (4.8, 6.65, 8.3), (-8.7, 5.9, 8.0)): b.loft([(z - .32, w - .25, .3, hi - .2, .58), (z - .22, w, .15, hi, .56), (z + .22, w, .15, hi, .56), (z + .32, w - .25, .3, hi - .2, .58)], 32, lambda c, n: ('sdk2', .3), 1)
    # the head: a Grey's own face. Big black slanted eyes, the door is the mouth
    b.loft([(-15.2, 3.9, .5, 6.2, .75), (-14.6, 5.0, .3, 8.0, .75), (-13.0, 6.1, .2, 9.5, .78), (-11.0, 6.4, .3, 9.9, .8), (-9.4, 5.7, .8, 9.0, .75), (-8.7, 4.8, 1.3, 7.9, .75)], 36, lambda c, n: ('sw3' if c.z < 1.4 else 'sw', .25), cap='sw2')
    for s in (-1, 1):
        m = Matrix.Rotation(math.radians(s * 27), 3, 'Z') @ Matrix.Rotation(math.radians(s * 33), 3, 'Y'); at = lambda x, y, z: Vector(uu(s * 3.15, 6.75, -13.95)) + m @ Vector((-s * x, z, y))
        b.almond((s * 3.15, 6.75, -13.75), (3.25, 1.15, 1.72), m, 'sdk', s); b.almond((s * 3.15, 6.75, -13.98), (2.95, 1.2, 1.46), m, 'sblk', s)
        for x, y, q in ((.55, .62, .40), (1.15, .42, .16)): p = at(x, y, 1.12 if q > .3 else .92); b.blob(p, (q * 1.35, .10, q * .5), 'mothlit', sub=2, rough=0, rot=m)
        b.rod([(s * 2.6, 9.3, -11.8), (s * 3.3, 11.2, -12.3), (s * 4.5, 12.6, -13.2)], [.17, .12, .08], 'sdk'); b.egg((s * 4.55, 12.75, -13.3), (.42, .42, .42), 'ambl', bias=1); b.disc((s * 2.55, 9.2, -11.75), (s * .3, 1, -.1), .5, .34, .35, 'sdk')
        # nose slits, cheek lamps, folded grabber arms
        b.bx((s * .3, 5.45, -15.15), (.14, .46, .2), 'sdk2', .03); b.disc((s * 5.35, 2.6, -13.7), (s * .75, 0, -.65), .62, .5, .4, 'sdk'); b.disc((s * 5.62, 2.6, -13.95), (s * .75, 0, -.65), .4, .36, .12, 'ambl', bias=1)
        b.rod([(s * 6.2, 2.0, -9.6), (s * 7.6, 1.2, -10.6), (s * 7.5, 1.0, -13.2), (s * 6.4, .9, -15.4)], [.42, .4, .32, .26], 'sdk', 7); b.egg((s * 7.6, 1.2, -10.6), (.58, .58, .58), 'sw3'); b.egg((s * 7.5, 1.0, -13.2), (.46, .46, .46), 'sw3')
        for a in (-1, 0, 1): b.rod([(s * 6.4, .9, -15.4), (s * 6.3 + a * .55, .95 + .35 * (a == 0), -16.2), (s * 6.1 + a * .3, .75, -17.0)], [.17, .15, .04], 'sw2', 5)
    # the mouth: a rounded dark door with a green edge, and the ramp
    b.bx((0, .15, -14.95), (6.0, 4.75, 1.0), 'sdk', .7); b.bx((0, .2, -15.12), (5.2, 4.35, .8), 'wayg', .6, bias=1); b.bx((0, .2, -15.2), (4.8, 4.12, .76), 'sdk2', .55); [b.bx((0, .2 + k * .34, -15.24 - k * .02), (4.0 - k * .95, 3.55 - k * .78, .72), c, .3) or b.bx((0, .2 + k * .34, -15.26 - k * .02), (3.8 - k * .95, 3.42 - k * .78, .72), d_, .25) for k, (c, d_) in enumerate((('wlow', 'sdk2'), ('wayg', 'sdk'), ('wlow', 'sdk2')))]; b.bx((0, 1.3, -15.33), (.9, .95, .72), 'mothglow', .1, bias=.6); [b.rod([(s * 1.75, .3, -15.62), (s * .5, 1.28, -15.68)], .035, 'wayg', 4, 1) for s in (-1, 1)]; b.bx((0, .0, -14.9), (5.4, .3, 1.8), 'sdk2')
    # big round windows full of moths
    for s in (-1, 1):
        for z, r, y in ((-5.0, 2.25, 4.6), (1.5, 2.25, 4.6), (7.8, 1.75, 4.5)):
            x = s * (7.0 if r > 2 else 6.5); b.ring((x, y, z), (s, 0, 0), r, .5, .55, 'sdk', 24); b.disc((x, y, z), (s, 0, 0), r + .1, r, .2, 'mothdim', 24, bias=.5); b.disc((x + s * .2, y, z), (s, 0, 0), r * .62, r * .5, .04, 'mothglow', 18, bias=1)
            for k in range(11): a = k * 2.4 + z; q = r * .86 * math.sqrt((k + .6) / 11); b.tinymoth((x + s * .32, y + math.sin(a) * q, z + math.cos(a) * q), (s, 0, 0), rnd.uniform(.22, .36), rnd.uniform(0, 6))
            for k in range(8): a = k * .7854 + .39; b.disc((x + s * .5, y + math.sin(a) * (r + .28), z + math.cos(a) * (r + .28)), (s, 0, 0), .1, .07, .1, 'sw2', 6)
        # hull plates, lamps in a row, a worn patch
        for z in (-7.6, -2.9, -.9, 3.9, 5.7): b.bx((s * 6.62, 1.7, z), (.5, .3, .5), 'ambl', .1, bias=1)
        # engines
        b.rod([(s * 5.2, 3.2, 7.8), (s * 7.2, 3.0, 8.2)], [.8, .7], 'sdk', 8); b.disc((s * 7.7, 3.0, 5.6), (0, 0, 1), .75, 1.45, 1.3, 'sw2', 18); b.disc((s * 7.7, 3.0, 6.9), (0, 0, 1), 1.45, 1.5, 3.6, 'sw', 18); b.disc((s * 7.7, 3.0, 8.0), (0, 0, 1), 1.62, 1.62, .5, 'sdk', 18); b.disc((s * 7.7, 3.0, 10.5), (0, 0, 1), 1.5, 1.15, 1.5, 'sdk', 18); b.disc((s * 7.7, 3.0, 12.0), (0, 0, 1), 1.0, .8, .12, 'shipglow', 18, bias=1); b.ring((s * 7.7, 3.0, 12.0), (0, 0, 1), 1.0, .22, .4, 'sdk2', 18)
        b.disc((s * 7.7, 3.0, 5.62), (0, 0, -1), .5, .3, .3, 'ambl', 12, bias=1)
        # legs
        for z in (-6.5, 7.0): b.rod([(s * 4.2, .9, z), (s * 6.4, .75, z), (s * 6.9, -.25, z)], [.55, .42, .3], 'sdk', 7); b.egg((s * 6.4, .75, z), (.55, .55, .55), 'sw3'); b.disc((s * 6.9, -.6, z), (0, 1, 0), 1.05, .75, .4, 'sdk2', 10)
    # the tail: the back door the heroes fly out of
    b.ring((0, 4.0, 12.3), (0, 0, 1), 1.75, .5, .5, 'sdk', 8, roll=22.5); b.disc((0, 4.0, 12.35), (0, 0, 1), 1.75, 1.7, .15, 'sdk2', 8, roll=22.5)
    for k in range(4): a = k * 1.5708 + .785; b.bx((math.cos(a) * .7, 4.0 + math.sin(a) * .7 - .5, 12.5), (.12, 1.0, .1), 'sw3', .02, R(-math.degrees(a) + 90, 'Y'))
    # the back: glass skylights over the moths, a spine of pipes, vents
    for z, r in ((-5, 1.9), (1.5, 1.9), (7.4, 1.5)):
        y = 8.62 if z < 7 else 8.2; b.disc((0, y - .15, z), (0, 1, 0), r + .55, r + .4, .4, 'sdk', 20); b.egg((0, y + .2, z), (r, r * .62, r), ['mothdim', 'mothglow'], 2, bias=.4)
        for k in range(7): a = k * 2.4; q = .25 + .1 * k; b.tinymoth((math.cos(a) * r * q, y + .28 + r * .62 * math.sqrt(max(0, 1 - q * q)), z + math.sin(a) * r * q), (math.cos(a) * q, 1, math.sin(a) * q), .3, a)
        for k in range(4): a = k * .7854; b.rod([(math.cos(a) * (r + .12) * math.cos(t), y + .2 + (r * .62 + .1) * math.sin(t), math.sin(a) * (r + .12) * math.cos(t)) if 0 else (math.cos(a) * (r + .1) * math.cos(t), y + .2 + (r * .62 + .1) * math.sin(t), z + math.sin(a) * (r + .1) * math.cos(t)) for t in [j * .3927 for j in range(9)]], .075, 'sdk', 4)
    for s in (-1, 1): b.rod([(s * 3.1, 8.5, -8.2), (s * 3.15, 8.62, -5), (s * 3.1, 8.5, -1.8), (s * 3.15, 8.62, 1.5), (s * 3.1, 8.4, 4.8), (s * 2.7, 8.1, 8), (s * 2.2, 7.2, 10.8)], .2, 'sw3', 7); [b.bx((s * 5.0, 7.75, z), (.9, .4, 1.6), 'sdk', .1, R(s * 32, 'Y')) for z in (-5, 1.5)]
    b.disc((0, .12, 0), (0, -1, 0), 3.0, 2.5, .45, 'sdk', 20); b.disc((0, -.3, 0), (0, -1, 0), 2.2, 1.9, .12, 'shipglow', 20, bias=1)

def cargoramp(b):
    """The tongue: only show it when the ship has landed. Same origin as the ship."""
    tilt = R(5.5, 'X'); b.bx((0, -.28, -17.7), (4.7, .22, 6.0), 'sdk', .05, tilt); [b.bx((0, -.06 + (-17.7 - z) * -.096, z), (3.9, .07, .22), 'fplate', .02, tilt) for z in (-15.6, -16.4, -17.2, -18.0, -18.8, -19.6)]; [b.bx((s * 2.15, -.1, -17.7), (.16, .14, 5.9), 'wayg', .03, tilt, 1) for s in (-1, 1)]
def cargomouth(b):
    """The closed mouth: only show it while the ship flies. Same origin as the ship."""
    b.bx((0, .24, -15.36), (4.7, 4.0, .72), 'sw3', .5); b.bx((0, 2.05, -15.4), (4.4, .16, .74), 'sdk2', .03); [b.bx((x, 1.75, -15.42), (.16, .76, .74), 'sdk', .03) for x in (-1.6, -.8, 0, .8, 1.6)]

# ---------------------------------------------------------------- outside: the round scout (Light Drops and supplies)
def greyship(b):
    b.jit = .1; prof = [(2.7, -2.3), (3.6, -2.35), (4.2, -1.9), (7.0, -1.65), (7.4, -1.35), (11.0, -.75), (12.7, -.25), (13.0, .15), (12.6, .55), (9.6, 1.15), (9.2, 1.5), (6.2, 2.2), (5.6, 2.7), (4.6, 2.9)]
    for i, ((r0, z0), (r1, z1)) in enumerate(zip(prof[:-1], prof[1:])): b.grid(lambda u, v: ((r0 + (r1 - r0) * v) * math.cos(u * 6.28318), (r0 + (r1 - r0) * v) * math.sin(u * 6.28318), z0 + (z1 - z0) * v), 40, 1, lambda c, n: ('sdk' if i in (0, 1, 3, 6, 9, 11) else 'sw2' if int((math.atan2(c.y, c.x) + 3.15) / .6283) % 2 else 'sw', .25), wrap=True)
    b.disc((0, -2.2, 0), (0, -1, 0), 2.75, 2.45, .35, 'shipglow', 24, bias=1); b.ring((0, -2.3, 0), (0, -1, 0), 2.75, .55, .35, 'sdk', 24)
    b.egg((0, 2.55, 0), (4.4, 2.7, 4.4), ['sblk', 'sblk', 'sblk2'], 3); b.ring((0, 2.6, 0), (0, 1, 0), 4.3, .55, .45, 'sdk', 28)
    for k in range(6): a = k * 1.0472; b.rod([(math.cos(a) * 4.5 * math.cos(t), 2.6 + 2.78 * math.sin(t), math.sin(a) * 4.5 * math.cos(t)) for t in (0, .35, .7, 1.05, 1.3)], [.16, .15, .13, .11, .1], 'sw3', 5)
    b.disc((0, 5.0, 0), (0, 1, 0), 1.3, .8, .4, 'sdk', 14); b.rod([(0, 5.3, 0), (0, 6.6, 0)], [.1, .06], 'sdk', 5); b.egg((0, 6.75, 0), (.3, .3, .3), 'ambl', bias=1)
    for k in range(16):
        a = k * .3927; c, s = math.cos(a), math.sin(a); b.egg((c * 11.9, -.62, s * 11.9), (.42, .28, .42), 'ambl' if k % 2 else 'wayg', 1, bias=1); b.disc((c * 10.4, 1.0, s * 10.4), (c * .25, 1, s * .25), .42, .34, .16, 'sdk', 8)
    for k in range(3):
        a = k * 2.0944 + .5; c, s = math.cos(a), math.sin(a); f = lambda r, y, t=0: (c * r - s * t, y, s * r + c * t)
        b.rod([f(7.6, 1.5), f(10.4, 1.45), f(13.0, .95), f(15.4, .3)], [.75, .7, .5, .08], 'sdk', 7); b.egg(f(15.2, .35), (.24, .24, .24), 'ambl', 1, bias=1); b.disc(f(8.4, -1.15), (0, -1, 0), 1.15, .9, .4, 'sdk', 12); b.disc(f(8.4, -1.5), (0, -1, 0), .75, .65, .14, 'shipglow', 12, bias=1)

# ---------------------------------------------------------------- inside
def wallkit(b, r, side, f, a, c, tall):
    """Ribs, panels and lights along one stretch of wall. Nothing sticks out more than half a metre."""
    s = 1 if side in 'WS' else -1; h = r['h']; L = c - a; n = max(1, round(L / 4.2)); d = L / n
    P_ = lambda t, y, o: (f + s * o, y, t) if side in 'WE' else (t, y, f + s * o)
    Z = lambda l, y, o: (o, y, l) if side in 'WE' else (l, y, o)
    def at(t, y, o, l, hh, dep, col, bev=.06, bias=0): b.bx(P_(t, y, o + dep / 2 - .02), Z(l, hh, dep), col, bev, None, bias)
    top = min(h, 6.0) if not tall else h
    for k in range(n + 1):
        t = a + k * d; t = min(max(t, a + .22), c - .22); at(t, 0, 0, .44, h - .5, .34, 'sdk', .1); at(t, 0, 0, .7, .55, .5, 'sdk2', .1); at(t, 2.55, .3, .16, .7, .08, 'ambl' if k % 2 else 'sw3', .02, 1 if k % 2 else 0)
        b.rod([P_(t, h - 1.5, .1), P_(t, h - .55, .55), P_(t, h - .12, 1.5)], [.2, .22, .16], 'sdk', 5)
    for k in range(n):
        t = a + (k + .5) * d; l = d - .62; at(t, .05, 0, l, .75, .24, 'wlow', .07); at(t, .95, 0, l, 1.75, .13, b.rnd.choice(['wpan', 'wpan', 'wpan2']), .09); at(t, 2.82, 0, l, .12, .16, 'wayg', .02, 1); at(t, 3.08, 0, l, max(.6, min(h, 6) - 4.0), .11, 'wpan2', .09)
        q = b.rnd.random()
        if q < .3: at(t - l * .2, 1.4, .1, .9, .7, .1, 'sdk', .04); at(t - l * .2, 1.48, .17, .74, .52, .06, 'screen', .02, .8); at(t + l * .2, 1.45, .1, .3, .3, .1, 'ambl', .05, .8)
        elif q < .55: [at(t - l * .22 + j * .3, 1.25, .1, .13, 1.1, .07, 'sdk', .02) for j in range(5)]
        elif q < .7: at(t, 1.15, .1, l * .5, 1.3, .08, 'wpan2', .07); at(t + l * .16, 1.6, .15, .1, .4, .1, 'sdk', .02)
def doorframe(b, c, w, h, wide, lit='wayg'):
    q = (lambda x, y, z: (c[0] + x, y, c[1] + z)) if wide else (lambda x, y, z: (c[0] + z, y, c[1] + x)); sz = (lambda x, y, z: (x, y, z)) if wide else (lambda x, y, z: (z, y, x))
    for s in (-1, 1):
        b.bx(q(s * (w / 2 + .02), 0, 0), sz(.5, h, 1.6), 'sdk', .12); b.bx(q(s * (w / 2 - .22), .3, 0), sz(.07, h - 1.5, .3), lit, .02, bias=1)
        b.rod([q(s * (w / 2 - .02), h - 1.15, 0), q(s * (w / 2 - 1.1), h - .1, 0)], [.4, .4], 'sdk', 5)
    b.bx(q(0, h - .3, 0), sz(w + .6, .5, 1.62), 'sdk', .12); b.bx(q(0, h - .36, 0), sz(w * .4, .1, .5), lit, .03, bias=1)
def crate(b, x, z, s, y=0, a=0.0, col='wlow'):
    m = R(a, 'Z'); b.bx((x, y, z), (s, s, s), col, .08, m); b.bx((x, y + s * .42, z), (s * 1.04, s * .16, s * 1.04), 'sdk', .03, m); b.bx((x, y + s * .3, z), (s * .34, s * .4, s * 1.09), 'sdk', .04, m); b.bx((x, y + s * .44, z), (s * .14, s * .12, s * 1.13), 'ambl', .02, m, .8)
def jar(b, x, y, z, r=.3, h=.75, lit=True):
    b.disc((x, y, z), (0, 1, 0), r, r * .9, .12, 'sdk', 8); b.disc((x, y + .12, z), (0, 1, 0), r * .82, r * .82, h, 'mothglow' if lit else 'mothdim', 8, bias=.3); b.disc((x, y + .12 + h, z), (0, 1, 0), r * .9, r * .6, .16, 'sdk', 8)
def shipinside(b):
    b.jit = .3; rnd = b.rnd; rooms(b, PLC.SHIP_ROOMS, ['wpan2', 'sw3'], ['fplate', 'fplate', 'fplate2'], ['wlow', 'sdk'], 0, cell=2.0, deep=('sblk',)); RM = {r['n']: r for r in PLC.SHIP_ROOMS}
    for r, side, f, a, c, low in PLC.walls(PLC.SHIP_ROOMS):
        if low or c - a < 1.2 or r['n'].startswith('d') or r['n'] == 'tail' or (r['n'] == 'hold' and side in 'WE'): continue
        wallkit(b, r, side, f, a, c, r['n'] == 'hold')
    for r in PLC.SHIP_ROOMS:
        (x0, x1), (z0, z1), h = r['x'], r['z'], r['h']; xm, zm = (x0 + x1) / 2, (z0 + z1) / 2
        if r['n'].startswith('d'): wide = z1 - z0 < 2; doorframe(b, (xm, zm), x1 - x0 if wide else z1 - z0, h, wide, 'ambl' if r['n'] == 'd4' else 'wayg'); b.bx((xm, -.03, zm), (x1 - x0 if wide else 2.6, .06, z1 - z0 + (.5 if wide else 0)), 'fgrate', 0); continue
        if r.get('pit'): continue
        n = max(1, round((z1 - z0) / 4.6))
        for k in range(n):      # ceiling: beams and soft lamps
            z = z0 + (k + .5) * (z1 - z0) / n; w = min(5.2, (x1 - x0) * .55); b.bx((xm, h - .34, z), (w + .5, .4, 1.1), 'sdk', .12); b.bx((xm, h - .42, z), (w, .14, .6), 'lampw', .05, bias=1)
            if k: zz = z0 + k * (z1 - z0) / n; b.bx((xm, h - .5, zz), (x1 - x0, .5, .45), 'sdk', .12)
    # the green line on the floor: follow it to the hold
    for z in range(1, 72, 2):
        if 61 < z < 62.5: continue
        b.bx((0, 0, z), (1.9, .05, 1.8), 'fgrate', .02); [b.bx((s * 1.12, 0, z), (.12, .06, 1.7), 'wayg', .01, bias=.8) for s in (-1, 1)]
    # --- the bay: the cage. Bars, a cot, scratch marks: this is what stops Flex
    for x, z, s, a in ((4.7, 10.6, 1.3, 8), (4.75, 12.1, 1.05, -6), (4.7, 9.1, .9, 14)): crate(b, x, z, s, 0, a)
    crate(b, 4.7, 10.7, .8, 1.3, 24, 'wpan2')
    b.bx((-4.7, 0, 5.2), (2.4, .16, 4.4), 'sdk2', .05); b.bx((-4.7, 3.5, 5.2), (2.5, .3, 4.5), 'sdk', .08)
    for k in range(9): b.rod([(-3.55, .1, 3.1 + k * .52), (-3.55, 3.55, 3.1 + k * .52)] if k not in (5, 6) else [(-3.55, .1, 3.1 + k * .52), (-3.55 + .1, 1.6, 3.1 + k * .52 + (.24 if k == 6 else -.24)), (-3.55, 3.55, 3.1 + k * .52)], .065, 'sw2', 6)      # two bars bent apart
    for k in range(4): [b.rod([(-5.8 + k * .56, .1, z), (-5.8 + k * .56, 3.55, z)], .065, 'sw2', 6) for z in (3.1, 7.3)]
    b.bx((-5.35, .5, 5.2), (.9, .14, 2.2), 'sdk', .04); b.bx((-5.35, .62, 5.2), (.8, .14, 2.0), 'cloth', .06); b.bx((-5.35, .74, 4.4), (.6, .14, .4), 'sw', .06)
    for s in (-1, 1): b.rod([(s * 2.6, 5.9, 4), (s * 2.6, 4.7, 4), (s * 2.6 + .2, 4.45, 4), (s * 2.6 + .1, 4.25, 4)], [.05, .05, .06, .03], 'sw3', 5)
    for k in range(17): b.bx((-5.78, 1.9 - k // 5 * .34, 6.7 - (k % 5) * .13 - .1), (.05, .24, .035), 'sblk', 0, R(0 if k % 5 < 4 else 0, 'X'))      # somebody counted the days
    # --- the hall: pipes overhead, moth jars waiting on a rack
    for x, y, r_ in ((-3.45, 5.35, .16), (-3.2, 5.0, .1), (-2.95, 5.45, .12)): b.rod([(x, y, 15.2), (x, y, 41.8)], r_, 'sw3', 6)
    for z0_ in (18.2, 34.8): b.bx((3.62, .82, z0_), (.6, .1, 2.6), 'sdk', .03); [jar(b, 3.58, .92, z0_ - 1 + k * .66, .24, .55, k != 2) for k in range(4)]
    # --- the storeroom: things the Greys picked up on Earth and don't understand
    for z in (22.6, 28, 33.4):
        for y in (0, 1.15, 2.3, 3.45): b.bx((16.25, y, z), (1.25, .12, 3.6), 'sdk', .03)
        for s in (-1, 1): b.bx((16.25, 0, z + s * 1.8), (1.25, 3.7, .12), 'sdk', .03)
    X = 16.05
    b.disc((X, 1.27, 22.0), (0, 1, 0), .3, .22, .5, 'red', 8); b.egg((X, 1.95, 22.0), (.24, .22, .24), 'puff', 1); b.disc((X, 2.05, 22.0), (0, 1, 0), .24, .02, .5, 'red', 8)      # a garden gnome
    b.disc((X, 1.27, 23.3), (0, 1, 0), .3, .42, .5, 'ublue', 10); b.rod([(X, 1.75, 22.95), (X, 2.15, 23.3), (X, 1.75, 23.65)], .03, 'sw', 4); b.disc((X, 1.7, 23.3), (0, 1, 0), .38, .1, .3, 'sand', 8)      # a beach bucket
    b.rod([(X, 2.42, 21.4), (X, 2.55, 23.0)], [.05, .05], 'wood', 5); b.disc((X, 2.62, 22.6), (0, .2, 1), .5, .04, .9, 'ured', 8); [b.bx((X, .12, z), (.8, .8, .9), c, .06) for z, c in ((21.8, 'wlow'), (23.2, 'wpan2'))]
    b.bx((X, 1.27, 27.2), (.4, .3, .9), 'wooddk', .08); b.bx((X, 1.5, 26.95), (.36, .6, .4), 'wooddk', .08); b.egg((X, 1.62, 28.6), (.36, .36, .36), 'olive', 2); b.disc((X, 1.95, 28.6), (0, 1, 0), .05, .04, .2, 'wood', 5)      # an old boot, a melon
    b.disc((X, 2.42, 27.4), (0, 1, 0), .13, .1, .5, 'stem', 7); b.egg((X, 3.0, 27.4), (.42, .26, .42), 'red', 2); b.egg((X - .2, 3.18, 27.25), (.07, .07, .07), 'white', 1); jar(b, X, 2.42, 28.7, .3, .55); [b.bx((X, .12, z), (.8, .7, .8), c, .06) for z, c in ((27.2, 'wpan2'), (28.7, 'wlow'))]
    for k in range(4): b.disc((X, 1.27 + k * .22, 33.0), (0, 1, 0), .4 - k * .03, .4 - k * .03, .18, ['wood', 'puff', 'light', 'wood'][k], 10)      # a very old sandwich
    jar(b, X, 1.27, 34.2, .3, .55, False); b.disc((X, 2.42, 33.2), (0, 1, 0), .34, .3, .1, 'sdk', 8); b.rod([(X, 2.5, 33.2), (X + .05, 3.0, 33.1), (X, 3.25, 33.3)], [.05, .04, .03], 'fern', 5); b.egg((X, 3.3, 33.3), (.2, .2, .2), 'petal', 1); [b.bx((X, .12, z), (.8, .8, .9), c, .06) for z, c in ((32.6, 'wlow'), (34.0, 'wpan2'))]
    b.bx((10.2, 0, 34.3), (6.4, .64, 1.0), 'wlow', .08); b.bx((10.2, .62, 34.3), (6.6, .12, 1.15), 'sdk', .04); jar(b, 7.6, .74, 34.4, .24, .5); b.bx((12.6, .74, 34.45), (.9, .06, .5), 'sw', .02); b.bx((12.6, .8, 34.6), (.9, .6, .08), 'sdk', .03); b.bx((12.6, .85, 34.54), (.78, .48, .06), 'screen', .02, bias=.8)
    crate(b, 6.1, 22.0, 1.1, 0, 12); crate(b, 8.4, 21.7, .8, 0, -8, 'wpan2')
    b.merge(P.boat, (11.6, 3.75, 30.4), 25, .16); [b.rod([(11.6 + x, 3.95, 30.4 + x * .4), (11.6 + x * .8, 5.9, 30.4 + x * .3)], .035, 'sw3', 4) for x in (-1.0, 1.0)]      # a whole rowing boat
    b.merge(P.lantern, (15.9, 0, 30.7), 90, .8); b.merge(P.lanternlight, (15.9, 0, 30.7), 90, .8); b.merge(P.umbrella('ured'), (15.4, 0, 25.3), 20, .72); b.merge(P.sandcastle, (6.3, 0, 33.7), 0, .075)
    # --- the guard room: desks, a hologram of the forest, their card game
    for s in (-1, 1):
        b.bx((s * 7, 0, 50), (2.4, .9, 1.2), 'wlow', .1); b.bx((s * 7, .9, 50), (2.6, .12, 1.35), 'sdk', .05); b.bx((s * 7, 1.02, 50.35), (2.2, .75, .12), 'sdk', .04); b.bx((s * 7, 1.1, 50.27), (2.0, .58, .08), 'screen', .02, bias=.8); [b.bx((s * 7 - .8 + k * .32, 1.02, 49.8), (.2, .06, .2), 'ambl' if k % 3 == 0 else 'sw', .02, bias=.4) for k in range(6)]; b.disc((s * 7, 0, 48.6), (0, 1, 0), .4, .34, .5, 'sdk', 10); b.disc((s * 7, .5, 48.6), (0, 1, 0), .45, .4, .12, 'cloth', 10)
    b.disc((8.3, 0, 57.6), (0, 1, 0), .5, .9, .8, 'sdk', 12); b.disc((8.3, .8, 57.6), (0, 1, 0), 1.0, .95, .1, 'wlow', 14); [b.bx((8.3 + math.cos(k * 1.3) * .5, .9, 57.6 + math.sin(k * 1.3) * .5), (.22, .02, .32), 'sw' if k % 2 else 'ambl', 0, R(k * 40, 'Z')) for k in range(6)]; b.disc((8.7, .9, 57.2), (0, 1, 0), .1, .12, .22, 'goo', 7)
    b.disc((-8.3, 0, 57.4), (0, 1, 0), 1.0, .8, .7, 'sdk', 12); b.disc((-8.3, .7, 57.4), (0, 1, 0), .8, .85, .1, 'wayg', 14, bias=.6); [b.disc((-8.3 + math.cos(k * 2.4) * .16 * k ** .7, .85, 57.4 + math.sin(k * 2.4) * .16 * k ** .7), (0, 1, 0), .11, .01, .22 + .06 * (k % 3), 'screen', 5, bias=.6) for k in range(1, 10)]
    # on the wall by the door: WANTED, and a map of the forest
    b.bx((6.5, 1.35, 60.45), (3.7, 2.9, .3), 'sdk', .12); b.bx((6.5, 1.5, 60.28), (3.4, 2.6, .1), 'ambl', 0, bias=.6); b.bx((6.5, 1.6, 60.22), (3.2, 2.4, .1), 'sblk2', 0)
    b.disc((6.95, 2.75, 60.16), (0, 0, -1), .62, .58, .06, 'scrg', 16); b.bx((6.95, 2.45, 60.07), (1.06, .52, .06), 'sblk', 0); [b.bx((6.95 + s_ * .27, 2.62, 60.02), (.40, .15, .05), 'scry', 0, R(s_ * -14, 'Y'), 1) for s_ in (-1, 1)]; b.rod([(6.95, 3.25, 60.12), (6.93, 3.6, 60.12), (6.8, 3.86, 60.12)], [.12, .09, .02], 'scrg', 5); b.bx((6.95, 1.75, 60.16), (1.3, .42, .06), 'scrg', 0); [b.disc((6.95 + s_ * .62, 2.72, 60.12), (0, 0, -1), .14, .12, .07, 'scro', 8) for s_ in (-1, 1)]
    b.disc((5.65, 2.45, 60.16), (0, 0, -1), .46, .43, .06, 'scrp', 14); [b.disc((5.65 + s_ * .30, 2.58, 60.1), (0, 0, -1), .24, .22, .05, 'cellc', 12, bias=.6) or b.disc((5.65 + s_ * .30, 2.56, 60.05), (0, 0, -1), .11, .1, .04, 'sblk', 8) for s_ in (-1, 1)]; [b.rod([(5.65 + s_ * .12, 2.85, 60.12), (5.65 + s_ * .3, 3.25, 60.12)], [.04, .02], 'scry', 4) for s_ in (-1, 1)]; [b.bx((5.2 + k * .22, 1.72, 60.16), (.13, .13, .05), 'ambl', 0, None, 1) for k in range(5)]
    b.bx((-6.5, 1.35, 60.45), (3.7, 2.9, .3), 'sdk', .12); b.bx((-6.5, 1.6, 60.26), (3.2, 2.4, .1), 'sdk2', 0); [b.disc((-6.5 + x, 2.8 + y, 60.2), (0, 0, -1), q, q * .95, .05, 'screen' if k % 3 else 'wayg', 7, bias=-.6 if k % 2 else .2) for k, (x, y, q) in enumerate(((-.9, .5, .4), (-.2, .3, .55), (.6, .6, .35), (.9, -.2, .45), (.1, -.5, .5), (-.8, -.4, .42)))]; [b.disc((-6.5 + x, 2.8 + y, 60.12), (0, 0, -1), .1, .08, .05, 'ambl', 8, bias=1) for x, y in ((-.9, .5), (.6, .6), (.1, -.5), (.9, -.1))]
    for z in (47.2, 53.6): b.bx((9.6, .2, z), (.5, 2.3, 2.6), 'sdk', .08); [b.bx((9.3, .75, z - .9 + k * .6), (.14, 1.1, .16), 'sw', 0) or b.bx((9.28, 1.85, z - .9 + k * .6), (.1, .3, .1), 'ambl', 0, None, .8) or b.bx((9.22, 1.1, z - .9 + k * .6), (.16, .3, .24), 'cloth', 0) for k in range(4)]      # their guns
    b.bx((-9.45, 0, 49), (.9, 2.3, 3.4), 'wpan2', .08); [b.bx((-8.98, .15, 47.9 + k * 1.1), (.06, 2.0, .95), 'wlow', 0) or b.bx((-8.93, 1.2, 48.2 + k * 1.1), (.06, .25, .08), 'ambl', 0, None, .8) for k in range(3)]
    # --- the hold: honeycomb walls full of little lights, the tall collector in the middle, tubes to every tank
    H = RM['hold']; rr = 1.18; dz = rr * 1.5; dy = rr * 1.732
    for side in (-1, 1):
        x = side * 17; nrm = (-side, 0, 0)
        for i in range(int(35 / dz) + 1):
            z = 62.6 + rr + i * dz
            if z > 97.4: continue
            for j in range(6):
                y = 1.7 + j * dy + (dy / 2 if i % 2 else 0)
                if y > 13.0: continue
                q = rnd.random(); on = q < .72; b.ring((x, y, z), nrm, rr * .80, rr * .17, .42, 'sdk', 6, roll=90 if 0 else 0); b.hexa((x - side * .05, y, z), nrm, rr * .86, 'mothglow' if q < .3 else 'mothdim' if on else 'sblk2')
                if on: b.tinymoth((x - side * .16, y + rnd.uniform(-.1, .1), z + rnd.uniform(-.1, .1)), nrm, rnd.uniform(.4, .56), rnd.uniform(-.6, .6))
        b.bx((side * 16.6, 0, 80), (.8, .6, 35.6), 'sdk', .12); b.bx((side * 16.15, .22, 80), (.1, .1, 35.4), 'wayg', .02, bias=1)
        for z in (68, 77.7, 87.2, 96): b.rod([(side * 16.7, 0, z), (side * 16.7, 10.5, z), (side * 14.6, 13.0, z), (side * 9, 13.7, z)], [.42, .42, .42, .3], 'sdk', 6)
        for z in (69, 71.2): crate(b, side * 14.3, z, 1.7, 0, side * 6)
        crate(b, side * 14.3, 69.4, 1.1, 1.7, 20, 'wpan2'); b.bx((side * 14.6, 0, 88), (2.0, 1.3, 3.2), 'wlow', .12); b.bx((side * 14.6, 1.3, 88), (2.1, .14, 3.4), 'sdk', .05); [jar(b, side * 14.4, 1.44, 86.9 + k * .75, .27, .6) for k in range(4)]
        for z in (73, 82.5, 92): b.rod([(side * 7, 12.0, z), (side * 6.2, 12.9, z + (80 - z) * .2), (side * 3.4, 12.6, z + (80 - z) * .6), (side * 1.0, 11.2, 80)], [.34, .34, .3, .3], 'sw3', 7); b.disc((side * 7, 11.4, z), (0, 1, 0), .6, .75, 2.6, 'sdk', 10)
    b.disc((0, 0, 80), (0, 1, 0), 1.75, 1.5, .5, 'sdk', 16); b.disc((0, .5, 80), (0, 1, 0), 1.35, 1.2, .5, 'wlow', 16); b.disc((0, 1.0, 80), (0, 1, 0), .85, .85, 9.0, 'mothglow', 14, bias=.2)
    for y in (1.0, 3.2, 5.4, 7.6, 9.8): b.ring((0, y, 80), (0, 1, 0), .86, .42, .3, 'sdk', 16)
    for k in range(4): a = k * 1.5708 + .785; b.rod([(math.cos(a) * 1.25, .5, 80 + math.sin(a) * 1.25), (math.cos(a) * 1.18, 10, 80 + math.sin(a) * 1.18)], .11, 'sw3', 5)
    b.disc((0, 10.0, 80), (0, 1, 0), 1.4, 2.0, 1.2, 'sdk', 16); b.disc((0, 11.2, 80), (0, 1, 0), 2.0, 1.2, 2.8, 'sdk2', 16)
    # --- the tail: a rib cage over a long drop, daylight at the end
    for k in range(9): z = 100.5 + k * 4.9; b.rod([(-4.3, -6, z), (-4.25, 6.4, z), (-3.0, 8.5, z), (0, 8.85, z), (3.0, 8.5, z), (4.25, 6.4, z), (4.3, -6, z)], [.3, .34, .34, .3, .34, .34, .3], 'sdk', 6); [b.bx((s * 4.05, 3.0, z), (.16, .8, .2), 'ambl', .03, bias=1) for s in (-1, 1)]
    for s in (-1, 1): b.rod([(s * 3.9, 5.2, 99.2), (s * 3.9, 5.2, 112), (s * 3.7, 4.2, 113.5), (s * 3.2, 3.4, 113.9)], .14, 'sw3', 6); b.rod([(s * 3.9, 5.2, 118), (s * 3.9, 5.2, 140)], .14, 'sw3', 6); [b.bx((s * 4.35, 1.0, 102.9 + k * 4.9), (.14, 3.4, 3.6), 'wpan2', .08) for k in range(8) if (k + (s > 0)) % 5 != 3]
def mothtank(b):
    b.disc((0, 0, 0), (0, 1, 0), 2.05, 1.95, .35, 'sdk2', 20); b.disc((0, .35, 0), (0, 1, 0), 1.9, 1.75, .45, 'sw2', 20); b.disc((0, .8, 0), (0, 1, 0), 1.72, 1.72, .1, 'mothglow', 20, bias=1)
    b.disc((0, 6.5, 0), (0, 1, 0), 1.78, 1.95, .35, 'sw2', 20); b.disc((0, 6.85, 0), (0, 1, 0), 1.95, 1.2, .8, 'sdk', 20); b.disc((0, 7.65, 0), (0, 1, 0), .6, .55, 4.4, 'sdk', 10); [b.ring((0, y, 0), (0, 1, 0), .58, .18, .25, 'sw3', 12) for y in (8.6, 10.2)]
    for k in range(4): a = k * 1.5708 + .785; b.rod([(math.cos(a) * 1.86, .5, math.sin(a) * 1.86), (math.cos(a) * 1.86, 6.9, math.sin(a) * 1.86)], .13, 'sdk', 6)
    b.bx((0, .1, -1.95), (1.2, .75, .4), 'sdk', .08); b.bx((0, .35, -2.13), (.8, .3, .1), 'screen', .03, bias=.8); b.disc((.42, .25, -2.12), (0, 0, -1), .1, .08, .08, 'ambl', 8, bias=1)
    for k in range(3): b.ring((0, 2.3 + k * 1.6, 0), (0, 1, 0), 1.74, .1, .14, 'sdk', 20)
def tankmoths(b):
    """The moths in one tank, their own model: hide it when the glass breaks (the real swarm takes over)."""
    for k in range(46): a = k * 2.4; q = 1.4 * math.sqrt(b.rnd.random()); b.tinymoth((math.cos(a) * q, 1.3 + k * .108, math.sin(a) * q), (b.rnd.uniform(-1, 1), b.rnd.uniform(-.2, .8), b.rnd.uniform(-1, 1)), b.rnd.uniform(.16, .3), b.rnd.uniform(0, 6))
def tankglass(b): b.disc((0, .9, 0), (0, 1, 0), 1.7, 1.7, 5.65, 'jelly', 20)
def lockdoor(b):
    b.bx((0, 0, 0), (6.4, 5.2, .4), 'sdk', .05)
    for s in (-1, 1): b.bx((s * 1.62, .15, 0), (3.0, 4.9, .52), 'sw3', .14); b.bx((s * 1.9, .5, 0), (2.0, 1.5, .62), 'wlow', .1); b.bx((s * 1.9, 3.2, 0), (2.0, 1.5, .62), 'wlow', .1); [b.bx((s * 1.9, .75 + k * .3, 0), (1.5, .1, .7), 'sdk', .02) for k in range(4)]
    for s in (-1, 1): b.disc((0, 2.6, s * .2), (0, 0, s), 1.05, .9, .25, 'sdk', 16); b.disc((0, 2.6, s * .44), (0, 0, s), .62, .55, .08, 'ambl', 16, bias=1); [b.bx((math.cos(a) * .98, 2.6 + math.sin(a) * .98 - .1, s * .36), (.2, .2, .2), 'sw2', .04) for a in (.785, 2.356, 3.927, 5.498)]
def tailpanel(b):
    b.bx((0, -.34, 0), (4.4, .3, 3.3), 'fplate', .08); b.bx((0, -.36, 0), (3.5, .345, 2.5), 'fgrate', .04); [b.bx((0, -.05, -1.0 + k * .4), (3.2, .05, .1), 'fplate2', .01) for k in range(6)]; [b.bx((s * 2.0, -.06, 0), (.12, .06, 2.9), 'wayg', .01, bias=.8) for s in (-1, 1)]; b.rod([(-1.9, -.5, 1.4), (1.9, -.5, 1.4)], .12, 'sdk', 5); b.rod([(-1.9, -.5, -1.4), (1.9, -.5, -1.4)], .12, 'sdk', 5)

SHIPS = {'CargoShip': cargoship, 'CargoRamp': cargoramp, 'CargoMouth': cargomouth, 'GreyShip': greyship, 'ShipInside': shipinside, 'MothTank': mothtank, 'TankMoths': tankmoths, 'TankGlass': tankglass, 'LockDoor': lockdoor, 'TailPanel': tailpanel}
if __name__ == '__main__':
    out, pal = sys.argv[1:3]; os.makedirs(out, exist_ok=True); os.makedirs(pal, exist_ok=True); P.write_palette(pal); rep = {}
    for i, (name, fn) in enumerate(SHIPS.items()): P.reset(); b = Ship(seed=40 + i); fn(b); rep[name] = b.export(name, out)[0]
    print(json.dumps(rep))
