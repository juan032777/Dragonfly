# The glass tunnel under the sea, level 2 (claude/level-2-remake.md; picture P approved: concepts/level-2-tunnel/tunnel.jpg). Game models, clean flat colours for the cartoon look.
# Usage: python3 props_tunnel.py <folder>      Unity metres, y up, floor at y 0, the way goes to +z. Own colours: Tunnel_Materials.json; the game's copies come from beach_lite.py (TunnelPalette.bytes)
#   TunnelBay        5 m of tunnel: arch at z 0, floor, rails. Put one behind the other every 5 m; a bend up to 5 degrees for each bay is hidden by the arch and the dark floor under it
#   TunnelGlass      the panes of one bay (see-through material, seen from inside)
#   TunnelLampsOn / Off / Red    the two lamps of an arch, same place as the bay: change the model to change the light
#   TunnelSideBay, TunnelSideGlass    a bay with a way out on the left (-x); scale x -1 for the right. The side way starts 6 m from the middle: TunnelBay turned 90 degrees at size .75
#   TunnelDome, DomeGlass    round room, 16 m across, origin in the middle, open to -z
#   SwitchPost, SwitchLever    lever: origin at its hinge, put it at (0, 1.63, -.26) of the post; turns round x from -40 (off, down) to 40 (on, up). SwitchBulbOn / SwitchBulbOff sit on top, same place as the post
#   GlassCrack       2.6 m of cracks, flat, looks to -z, thin white lines: let it grow from .1 to 1
#   SeaFloor         48 x 40 m of sea floor with a trench for the tunnel, fits to itself along z; SeaStorm the same for the water high above (put it at y 22)
#   SeaKelp, SeaCoral, SeaCoral2, SeaStone    things outside
import sys, os, math, json, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, props_wave as W
from props_wave import M
from mathutils import Vector as V, noise
T = math.tau; R0, CY = 3.9, 1.6; A0 = -math.asin(CY / R0); A1 = math.pi - A0; L = 5.0
COL = {'brass': '#c8913c', 'brass2': '#8a6230', 'verd': '#2f8f7c', 'floor': '#2f6480', 'floor2': '#275872', 'under': '#0c1a28', 'inlay': ('#f0bd55', .15), 'glass': ('#bfeef7', .1), 'on': ('#ffdc94', 1.0), 'off': '#5a5148', 'red': ('#ff3a26', 1.0), 'dark': '#101c2a', 'knob': ('#e23a2e', .1), 'crack': ('#f2fdff', .8),
       'bed': '#2a7780', 'bed2': '#226770', 'bed3': '#35898c', 'st0': ('#1b7f95', .25), 'st1': ('#3fb4bd', .4), 'st2': ('#a8f0ea', .6), 'kelp': '#2f945f', 'kelp2': '#4db05f', 'coral': ('#ff7e6b', .15), 'coral2': ('#b979f5', .15), 'stone': '#3a7086', 'black': '#03090f', 'eyered': ('#ff1a08', 1.0), 'eyecore': ('#ffb03a', 1.0), 'siren': '#04202c',
       'shback': '#3d6f9e', 'shbelly': '#eef4f6', 'shdark': '#254a70', 'shmouth': '#a8324f', 'tooth': ('#ffffff', .1), 'sheye': ('#fff7d8', .25), 'shpup': '#0c1220'}
def use(): W.PRE = 'Tunnel_'; W.COL.clear(); W.COL.update({k: v if isinstance(v, tuple) else (v, 0) for k, v in COL.items()})
use()
def quad(b, p, c): n = len(b.v); b.v += [W.uu(*q) for q in p]; b.uv += [(0, 0)] * 4; b.f.append(((n, n + 1, n + 2, n + 3), c))
def front(b):
    """Every face turned towards -z: things that are only ever seen from one side."""
    def nz(f): a, c, d = (V(b.v[i]) for i in f[:3]); return (c - a).cross(d - a).y          # Blender y = Unity z
    b.f = [(f if nz(f) < 0 else tuple(f[::-1]), c) for f, c in b.f]
def tri(b, p, c): n = len(b.v); b.v += [W.uu(*q) for q in p]; b.uv += [(0, 0)] * 3; b.f.append(((n, n + 1, n + 2), c))
def beam(b, pts, ups, w, h, c, loop=False):
    """A bar with four sides along points; ups = away from the middle."""
    pts = [V(p) for p in pts]; n0 = len(b.v); N = len(pts)
    for i, p in enumerate(pts):
        d = (pts[(i + 1) % N if loop else min(i + 1, N - 1)] - pts[i - 1 if loop else max(i - 1, 0)]).normalized(); u = V(ups[i]).normalized(); s = d.cross(u).normalized()
        for q in (p + s * w / 2 + u * h / 2, p - s * w / 2 + u * h / 2, p - s * w / 2 - u * h / 2, p + s * w / 2 - u * h / 2): b.v.append(W.uu(*q)); b.uv.append((0, 0))
    for i in range(N if loop else N - 1): j = (i + 1) % N; b.f += [((n0 + i * 4 + k, n0 + i * 4 + (k + 1) % 4, n0 + j * 4 + (k + 1) % 4, n0 + j * 4 + k), c) for k in range(4)]
    if not loop: b.f += [((n0 + 3, n0 + 2, n0 + 1, n0), c), (tuple(n0 + (N - 1) * 4 + k for k in range(4)), c)]
def arc(z, a, R=R0): return V((math.cos(a) * R, CY + math.sin(a) * R, z))
def out(p): return (V((p[0], p[1] - CY, 0))).normalized()
def arch(b, z=0, skip=None):
    P = [arc(z, A0 + (A1 - A0) * k / 20) for k in range(21)]; beam(b, P, [out(p) for p in P], .26, .28, 'brass'); beam(b, [p + out(p) * .18 for p in P], [out(p) for p in P], .42, .09, 'brass2')
    for s in (-1, 1): beam(b, [(s * 3.42, -.1, z), (s * 3.42, .95, z)], [(-s, 0, 0)] * 2, .66, .44, 'brass2'); beam(b, [(s * 3.42, .95, z), (s * 3.42, 1.09, z)], [(-s, 0, 0)] * 2, .80, .58, 'brass')
    t = arc(z, math.pi / 2, R0 - .1)
    for k in range(5): a = math.radians(-60 + 30 * k); beam(b, [t, t + V((math.sin(a), -math.cos(a), 0)) * .55], [(0, 0, 1)] * 2, .17, .13, 'inlay' if k % 2 == 0 else 'brass')
def floor(b, z0, z1, w=3.5):
    n = round((z1 - z0) / 2.5)
    for j in range(n):
        a, e = z0 + (z1 - z0) * j / n, z0 + (z1 - z0) * (j + 1) / n; X = [-w, -w * .6, -w * .2, w * .2, w * .6, w]
        for k in range(5): quad(b, [(X[k] + .03, 0, a + .03), (X[k] + .03, 0, e - .03), (X[k + 1] - .03, 0, e - .03), (X[k + 1] - .03, 0, a + .03)], 'floor' if (j + k) % 2 else 'floor2')
    for s in (-1, 1): x = s * w * .6; quad(b, [(x - .08, .012, z0), (x - .08, .012, z1), (x + .08, .012, z1), (x + .08, .012, z0)], 'inlay')
    quad(b, [(-w - .3, -.03, z0 - .4), (-w - .3, -.03, z1 + .4), (w + .3, -.03, z1 + .4), (w + .3, -.03, z0 - .4)], 'under')
RAILS = [2, 4, 6, 8, 10]
def rails(b, skip=()):
    for k in RAILS:
        if k in skip: continue
        a = A0 + (A1 - A0) * k / 12; P = [arc(z, a) for z in (.1, L - .1)]; beam(b, P, [out(p) for p in P], .10, .10, 'verd' if k in (4, 8) else 'brass')
    for s in (-1, 1):
        if s < 0 and skip: continue
        beam(b, [(s * 3.56, .10, .2), (s * 3.56, .10, L - .2)], [(0, 1, 0)] * 2, .22, .24, 'brass2')
def panes(b, skip=()):
    for k in range(12):
        if k in skip: continue
        a, e = A0 + (A1 - A0) * k / 12, A0 + (A1 - A0) * (k + 1) / 12; quad(b, [arc(0, a), arc(L, a), arc(L, e), arc(0, e)], 'glass')
def bay(b): arch(b); floor(b, 0, L); rails(b)
def bulb(b, p, r, c): b.lump(tuple(p), (r, r, r), c, 2, 0)
def lamps(b, c):
    for a in (math.radians(38), math.pi - math.radians(38)): p = arc(0, a, R0 - .44); bulb(b, p, .22, c); beam(b, [p + out(p) * .16, p + out(p) * .36], [(0, 0, 1)] * 2, .36, .36, 'brass')
def neck(R, y, x, n=14): a0 = -math.asin(y / R); return [V((x, y + math.sin(a) * R, L / 2 + math.cos(a) * R)) for a in [a0 + (math.pi - 2 * a0) * k / n for k in range(n + 1)]]
def sidebay(b):
    arch(b); floor(b, 0, L); rails(b, (8, 10)); up = lambda P: [V((0, p.y - 1.15, p.z - L / 2)) for p in P]
    for x, w in ((-3.55, .34), (-6.0, .30)): P = neck(2.15, 1.15, x); beam(b, P, up(P), w, .26, 'brass')
    for z in (.55, 4.45): beam(b, [(-3.62, 0, z), (-3.62, 3.0 if z < 1 else 3.0, z)], [(0, 0, 1)] * 2, .2, .2, 'brass2')
    for i, (x0, x1) in enumerate(((-3.55, -4.8), (-4.8, -6.05))):
        for k in range(3): z0, z1 = .75 + k * 1.1667, .75 + (k + 1) * 1.1667; quad(b, [(x0 - .03, 0, z0 + .03), (x1 + .03, 0, z0 + .03), (x1 + .03, 0, z1 - .03), (x0 - .03, 0, z1 - .03)], 'floor' if (i + k) % 2 else 'floor2')
    quad(b, [(-3.3, -.03, .3), (-6.4, -.03, .3), (-6.4, -.03, 4.7), (-3.3, -.03, 4.7)], 'under'); bulb(b, (-3.35, 3.55, L / 2), .16, 'on')
def sideglass(b):
    panes(b, (9, 10, 11)); P = neck(2.15, 1.15, -3.55); Q = neck(2.15, 1.15, -6.0); [quad(b, [P[k], P[k + 1], Q[k + 1], Q[k]], 'glass') for k in range(len(P) - 1)]
    hi = arc(0, A0 + (A1 - A0) * 9 / 12)          # flat panes round the doorway up to the roof
    for k in range(len(P) - 1): f = lambda p: V((hi.x, hi.y, max(0, min(L, p.z + (p.z - L / 2) * .35)))); quad(b, [P[k + 1], P[k], f(P[k]), f(P[k + 1])], 'glass')
DR = 8.2; NM = 12
def dp(a, e, r=DR): return V((math.cos(a) * math.cos(e) * r, 1.0 + math.sin(e) * r * .86, math.sin(a) * math.cos(e) * r))
def dome(b):
    c = V((0, 0, 0))
    for i in range(NM):
        a = T * (i + .5) / NM; door = math.sin(a) < -.9; lo = 34 if door else -6; P = [dp(a, math.radians(lo + (90 - lo) * k / 12)) for k in range(13)]; beam(b, P, [p - V((0, 1, 0)) for p in P], .26, .28, 'brass'); beam(b, [p + (p - V((0, 1, 0))).normalized() * .18 for p in P], [p - V((0, 1, 0)) for p in P], .42, .09, 'brass2')
        if door: continue
        f = V((math.cos(a), 0, math.sin(a))) * (DR - .45); beam(b, [f + V((0, -.1, 0)), f + V((0, 1.0, 0))], [-f] * 2, .74, .52, 'brass2'); beam(b, [f + V((0, 1, 0)), f + V((0, 1.14, 0))], [-f] * 2, .88, .66, 'brass')
    for e in (34, 62): P = [dp(T * k / 48, math.radians(e)) for k in range(48)]; beam(b, P, [p - V((0, 1, 0)) for p in P], .14, .14, 'verd' if e == 34 else 'brass', True)
    P = [dp(math.radians(-62 + 304 * k / 48), math.radians(2)) for k in range(49)]; beam(b, P, [p - V((0, 1, 0)) for p in P], .14, .14, 'brass')
    b.lump((0, 1.0 + DR * .86 - .25, 0), (.75, .22, .75), 'inlay', 1, 0); RI = [0, 1.7, 3.4, 5.1, 6.6, 8.0]
    for j in range(5):
        n = [8, 12, 18, 24, 30][j]
        for i in range(n): a, e = T * i / n + .012, T * (i + 1) / n - .002; f = lambda r, a: (math.cos(a) * r, 0, math.sin(a) * r); q = (f(RI[j] + .03, a), f(RI[j + 1] - .03, a), f(RI[j + 1] - .03, e), f(RI[j] + .03, e)); quad(b, q[::-1], 'inlay' if j == 2 and i % 3 == 0 else 'floor' if (i + j) % 2 else 'floor2')
    n = 24; [tri(b, [(0, -.03, 0), (math.cos(T * (i + 1) / n) * 8.4, -.03, math.sin(T * (i + 1) / n) * 8.4), (math.cos(T * i / n) * 8.4, -.03, math.sin(T * i / n) * 8.4)], 'under') for i in range(n)]
    for s in (-1, 1): beam(b, [(s * 3.42, 0, -7.4), (s * 3.42, 4.6, -7.4)], [(-s, 0, 0)] * 2, .34, .34, 'brass')
    P = [arc(-7.4, math.pi * k / 12, 3.42) + V((0, 1.4, 0)) for k in range(13)]; beam(b, P, [V((p.x, p.y - 3, 0)) for p in P], .34, .34, 'brass')
def domeglass(b):
    for i in range(24):
        a, e = T * i / 24, T * (i + 1) / 24; m = (a + e) / 2; lo = 30 if math.sin(m) < -.85 else -5
        for j in range(8): u, w = [math.radians(lo + (90 - lo) * k / 8) for k in (j, j + 1)]; quad(b, [dp(a, u), dp(e, u), dp(e, w), dp(a, w)], 'glass')
def post(b):
    f = [(0, 0, 1)] * 2; beam(b, [(0, 0, 0), (0, .22, 0)], f, .95, .8, 'brass2'); beam(b, [(0, .22, 0), (0, 1.35, 0)], f, .5, .42, 'verd'); beam(b, [(0, 1.3, -.02), (0, 1.95, -.02)], f, .95, .5, 'brass'); beam(b, [(0, 1.40, -.28), (0, 1.86, -.28)], f, .62, .06, 'dark'); beam(b, [(0, 1.95, .05), (0, 2.02, .05)], f, .34, .34, 'brass2')
def lever(b): beam(b, [(0, 0, 0), (0, 0, -.92)], [(0, 1, 0)] * 2, .12, .12, 'inlay'); bulb(b, (0, 0, -.98), .18, 'knob'); beam(b, [(-.16, 0, 0), (.16, 0, 0)], [(0, 1, 0)] * 2, .2, .2, 'brass2')
def crack(b, n=13):
    r = random.Random(4); RY = []
    def ln(p, q, w0, w1): p, q = V((p[0], p[1], 0)), V((q[0], q[1], 0)); s = (q - p).cross(V((0, 0, 1))).normalized(); quad(b, [p - s * w0, p + s * w0, q + s * w1, q - s * w1], 'crack')
    G = lambda t, q: (math.cos(t) * q, math.sin(t) * q)
    for i in range(n):
        t = T * (i + r.uniform(-.3, .3)) / n; E = r.uniform(.6, 1.3); P = [(t + r.uniform(-.09, .09) * (k > 0), E * k / 5) for k in range(6)]; [ln(G(*P[k]), G(*P[k + 1]), .026 * (1 - k / 5) + .006, .026 * (1 - (k + 1) / 5) + .004) for k in range(5)]; RY.append((t, E))
        if r.random() < .6: a, q = P[3]; ln(G(a, q), G(a + r.choice((-1, 1)) * .45, q + .33), .014, .004)
    for q in (.18, .36, .58):
        for i in range(n):
            (t, E), (t2, E2) = RY[i], RY[(i + 1) % n]
            if E > q and E2 > q and r.random() < .85: ln(G(t, q * r.uniform(.9, 1.1)), G(t2 + (T if i == n - 1 else 0), q * r.uniform(.9, 1.1)), .011, .011)
    front(b)
def wrap(z, k=1): return math.sin(T * z / 40 * k)
def seafloor(b):
    H = lambda x, z: -2.6 + 1.0 * math.sin(x * .21 + 1.3 * wrap(z)) + .7 * wrap(z, 2) * math.sin(x * .13 + 1) + max(0, abs(x) - 9) * .13 - (1.0 if abs(x) < 6 else 0)
    b.grid(lambda u, v: ((u * 2 - 1) * 48, min(H((u * 2 - 1) * 48, v * 40), -1.2 if abs(u * 2 - 1) * 48 < 7 else 99), v * 40), 28, 14, lambda u, v, i, j: 'bed2' if 11 < i < 16 else 'bed', flip=True)
def storm(b):
    H = lambda x, z: 2.4 * math.sin(x * .16 + 1.6 * wrap(z)) + 1.1 * math.sin(x * .37 - 1.2 * wrap(z, 2) + 2)
    from props_bucketcrab import slit, shade; use(); b.grid(lambda u, v: ((u * 2 - 1) * 80, H((u * 2 - 1) * 80, v * 40), v * 40), 48, 14, lambda *a: 'st0', flip=True); [slit(b, 0, 0, (0, y, 0), (0, 1, 0)) for y in (.3, 2.0)]; shade(b, lambda x, y, z: 'st2' if y > 2.0 else 'st1' if y > .3 else 'st0', 0)          # clean edges between the tones
def kelp(b):
    r = random.Random(3)
    for q in range(5):
        x0, z0, h, ph, lean = r.uniform(-.7, .7), r.uniform(-.7, .7), r.uniform(3.6, 6.4), r.random() * 6, r.uniform(.5, 1.4); P = [V((x0 + math.sin(t / 7 * 4 + ph) * .5 * t / 7 + lean * (t / 7) ** 2, h * t / 7, z0 + math.cos(t / 7 * 3 + ph) * .3)) for t in range(8)]
        for t in range(7):
            w0, w1 = [.26 * math.sin(math.pi * min(.97, (k / 7) * .9 + .12)) for k in (t, t + 1)]; s = V((1, 0, .3)); c = 'kelp' if q % 2 else 'kelp2'; e = [P[t] - s * w0, P[t] + s * w0, P[t + 1] + s * w1, P[t + 1] - s * w1]; quad(b, e, c); quad(b, [p + V((0, 0, .004)) for p in e[::-1]], c)
def coral(b, c, seed):
    r = random.Random(seed)
    def br(p, d, E, w, k):
        q = p + d * E; beam(b, [p, q], [d.orthogonal().normalized()] * 2, w, w, c)
        if k: [br(q, (d + V((r.uniform(-.8, .8), r.uniform(0, .5), r.uniform(-.8, .8)))).normalized(), E * .75, w * .72, k - 1) for _ in range(2)]
    [br(V((0, -.2, 0)), V((r.uniform(-.5, .5), 1, r.uniform(-.5, .5))).normalized(), .75, .26, 3) for _ in range(3)]
SET = {'TunnelBay': bay, 'TunnelGlass': panes, 'TunnelLampsOn': lambda b: lamps(b, 'on'), 'TunnelLampsOff': lambda b: lamps(b, 'off'), 'TunnelLampsRed': lambda b: lamps(b, 'red'), 'TunnelSideBay': sidebay, 'TunnelSideGlass': sideglass, 'TunnelDome': dome, 'DomeGlass': domeglass, 'SwitchPost': post, 'SwitchLever': lever,
       'SwitchBulbOn': lambda b: bulb(b, (0, 2.18, .05), .21, 'on'), 'SwitchBulbOff': lambda b: bulb(b, (0, 2.18, .05), .21, 'off'), 'GlassCrack': crack, 'SeaFloor': seafloor, 'SeaStorm': storm, 'SeaKelp': kelp, 'SeaCoral': lambda b: coral(b, 'coral', 2), 'SeaCoral2': lambda b: coral(b, 'coral2', 5), 'SeaStone': lambda b: b.lump((0, .5, 0), (1.5, 1.2, 1.3), 'stone', 2, .32)}
# The shark for the flight at the end (P, Dec 31: they look like the dolphins, so players have to pay attention). Looks to -z, 3.3 m long, about as big as the wave dolphins. What tells him apart: pointed nose, tall fin, upright tail, teeth, angry eyes, no glow.
#   SharkBody   origin in the middle   SharkTail   origin at its hinge, put it at (0, .02, .80): swing it round y, 25 degrees to each side   SharkJaw   hinge at (0, -.13, -1.02): turn it round x, 0 shut, 38 wide open
SB = [(-1.62, .03, .03, .06), (-1.50, .13, .10, .06), (-1.30, .24, .19, .05), (-1.05, .33, .28, .04), (-.70, .41, .37, .02), (-.30, .44, .41, 0), (.10, .40, .38, 0), (.50, .29, .29, .01), (.84, .17, .18, .02)]
def loft(b, S, c, n=14, lo=-1.0, caps=True):
    n0 = len(b.v); m0, f0 = n0, len(b.f)
    for z, w, h, y in S:
        for k in range(n): a = k / n * T; b.v.append(W.uu(math.cos(a) * w, y + max(lo, math.sin(a)) * h, z)); b.uv.append((0, 0))
    for i in range(len(S) - 1): b.f += [((n0 + i * n + k, n0 + i * n + (k + 1) % n, n0 + (i + 1) * n + (k + 1) % n, n0 + (i + 1) * n + k), c) for k in range(n)]
    b.f += [(tuple(range(n0 + n - 1, n0 - 1, -1)), c), (tuple(n0 + (len(S) - 1) * n + k for k in range(n)), c)] if caps else []; return f0, m0
def blade(b, P, n, th, c):
    """A fin: rows of (front, back) from the root to the tip."""
    n0 = len(b.v); n = V(n).normalized()
    for i, (a, e) in enumerate(P): a, e = V(a), V(e); h = th * (1 - .85 * i / (len(P) - 1)); q = [a, a.lerp(e, .4) + n * h, e, a.lerp(e, .4) - n * h]; b.v += [W.uu(*x) for x in q]; b.uv += [(0, 0)] * 4
    for i in range(len(P) - 1): b.f += [((n0 + i * 4 + k, n0 + i * 4 + (k + 1) % 4, n0 + i * 4 + 4 + (k + 1) % 4, n0 + i * 4 + 4 + k), c) for k in range(4)]
    b.f += [((n0 + 3, n0 + 2, n0 + 1, n0), c), (tuple(n0 + len(P) * 4 - 4 + k for k in range(4)), c)]
def sharkbody(b):
    from props_bucketcrab import slit, shade; use(); f0, m0 = loft(b, SB, 'shback'); slit(b, f0, m0, (0, -.06, 0), (0, 1, 0)); shade(b, lambda x, y, z: 'shback' if y > -.06 else 'shbelly', f0)
    blade(b, [((0, .33, -.42), (0, .33, .22)), ((0, .62, -.18), (0, .58, .27)), ((0, .86, .06), (0, .80, .30)), ((0, 1.00, .26), (0, .98, .34))], (1, 0, 0), .055, 'shdark'); blade(b, [((0, .24, .48), (0, .22, .70)), ((0, .36, .62), (0, .34, .74))], (1, 0, 0), .025, 'shdark')
    for s in (-1, 1):
        blade(b, [((s * .32, -.16, -.62), (s * .32, -.16, -.16)), ((s * .62, -.26, -.42), (s * .60, -.26, -.05)), ((s * .92, -.38, -.14), (s * .90, -.38, .08)), ((s * 1.10, -.46, .10), (s * 1.09, -.46, .15))], (0, 1, 0), .045, 'shdark')
        for k in range(3): z = -.74 + .11 * k; beam(b, [(s * .405, .10, z), (s * .435, -.10, z + .03)], [(s, 0, 0)] * 2, .035, .02, 'shdark')
        b.lump((s * .265, .115, -1.10), (.055, .075, .085), 'sheye', 2, 0); b.lump((s * .305, .108, -1.125), (.022, .050, .038), 'shpup', 1, 0); beam(b, [(s * .245, .125, -1.27), (s * .335, .245, -1.00)], [(s * .5, 1, 0)] * 2, .07, .045, 'shdark')
    b.lump((0, -.105, -1.20), (.19, .035, .20), 'shmouth', 1, 0)
    for k in range(9): a = math.radians(-78 + 19.5 * k); x, z = math.sin(a) * .185, -1.20 - math.cos(a) * .20; n0 = len(b.v); b.v += [W.uu(*q) for q in ((x - .032, -.10, z), (x + .032, -.10, z), (x, -.10, z + .035), (x * .98, -.185, z + .01))]; b.uv += [(0, 0)] * 4; b.f += [((n0, n0 + 1, n0 + 3), 'tooth'), ((n0 + 1, n0 + 2, n0 + 3), 'tooth'), ((n0 + 2, n0, n0 + 3), 'tooth')]
def sharktail(b):
    loft(b, [(-.10, .185, .195, 0), (.12, .13, .14, .01), (.36, .08, .10, .03), (.55, .05, .09, .05)], 'shback', 10)
    blade(b, [((0, .02, .36), (0, .02, .66)), ((0, .36, .56), (0, .32, .80)), ((0, .70, .82), (0, .66, .95)), ((0, .88, 1.00), (0, .87, 1.04))], (1, 0, 0), .05, 'shdark'); blade(b, [((0, .04, .38), (0, .04, .64)), ((0, -.24, .54), (0, -.21, .72)), ((0, -.46, .72), (0, -.45, .80))], (1, 0, 0), .045, 'shdark')
def sharkjaw(b):
    loft(b, [(.02, .22, .10, -.03), (-.14, .20, .095, -.03), (-.27, .13, .07, -.025), (-.36, .04, .03, -.015)], 'shbelly', 10, .15 - 1); b.lump((0, .02, -.16), (.15, .025, .15), 'shmouth', 1, 0)
    for k in range(8): a = math.radians(-70 + 20 * k); x, z = math.sin(a) * .155, -.16 - math.cos(a) * .165; n0 = len(b.v); b.v += [W.uu(*q) for q in ((x - .026, .02, z), (x + .026, .02, z), (x, .02, z + .03), (x, .09, z + .01))]; b.uv += [(0, 0)] * 4; b.f += [((n0, n0 + 1, n0 + 3), 'tooth'), ((n0 + 1, n0 + 2, n0 + 3), 'tooth'), ((n0 + 2, n0, n0 + 3), 'tooth')]
SET.update({'SharkBody': sharkbody, 'SharkTail': sharktail, 'SharkJaw': sharkjaw})
def make(n): b = M(3); SET[n](b); return b
SHAPES = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'concepts', 'level-2-tunnel', 'shapes.json')          # Leviathan and siren: taken from the approved picture's scene
def shape(n):
    b = M(1); q = json.load(open(SHAPES))[n]; b.v = [V(p) for p in q['v']]; b.uv = [(0, 0)] * len(b.v); b.f = [(tuple(f[0]), f[1]) for f in q['f']]; front(b) if n.startswith('Leviathan') else None; return b
ALL = list(SET) + ['LeviathanShape', 'LeviathanEyes', 'SirenShadow']
def get(n): return make(n) if n in SET else shape(n)
if __name__ == '__main__':
    d = sys.argv[1]; os.makedirs(d, exist_ok=True); rep = {}
    for n in ALL:
        bpy.ops.wm.read_factory_settings(use_empty=True); b = get(n); b.obj(n); rep[n] = sum(len(f[0]) - 2 for f in b.f); bpy.ops.object.select_all(action='SELECT'); bpy.ops.export_scene.fbx(filepath=os.path.join(d, n + '.fbx'), use_selection=True, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE')
    json.dump({'materials': [{'name': 'Tunnel_' + n, 'color': c, 'glow': e} for n, (c, e) in W.COL.items()]}, open(os.path.join(d, 'Tunnel_Materials.json'), 'w'), indent=1); print(json.dumps(rep))
