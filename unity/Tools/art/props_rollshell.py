# The giant rolling shell of level 2 (claude/level-2-final-plan.md, part 3), its groove and the pegs that hold it up.
# Usage: python3 props_rollshell.py <folder>      Unity metres, y up, it rolls towards +z. Own colours: Shell_Materials.json
#   RollShell      5.5 m high, 2.6 m wide, origin in the middle: turn it round x while it rolls (one turn = 17 m); the opening is at its rim, small and dark
#   ShellHermit    the tiny crab who lives in it and pops out at the end, dizzy (origin at his feet, 0.9 m high)
#   ShellGroove    12 m of track in the sand, both ends fit together; ShellPeg  two crossed driftwood stakes, their painted target stands at -x beside Flex's lane; ShellPegBroken  after the shot (flat)
#   ShellDust      a puff of sand
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, props_wave as W
from props_wave import M
from mathutils import Vector
COL = {k: v if isinstance(v, tuple) else (v, 0) for k, v in {'a0': '#fff1d6', 'a1': '#ffe0b8', 'b0': '#ff8b6b', 'b1': '#f26d58', 'c0': '#b67be0', 'c1': '#9a5fcb', 'rim': ('#ffd86b', .12), 'rim2': '#f0b23c', 'in': '#4a2440', 'in2': '#6b3558', 's0': '#dd9f52', 's1': '#eab263', 's2': '#f4c579', 's3': '#fad592', 'top': '#ffe3aa', 'wet': '#c08a48', 'wood': '#b07d4c', 'wood2': '#8a5f38', 'cut': '#ecc78e', 'rope': '#f3e6c0', 'red': '#f0412f', 'white': ('#ffffff', .25), 'pup': '#1c1420', 'r1': '#f07a3c', 'r2': '#ff9b55', 'cream': '#ffe2bd', 'mouth': '#6d1f22'}.items()}
def use(): W.PRE = 'Shell_'; W.COL.clear(); W.COL.update(COL)
use(); T = math.tau
def whorl(k):
    """k = turns back from the opening. Returns (distance of the tube from the middle, tube radius)."""
    c = 1.80 * math.exp(-(.05 * k + .62 * max(0, k - .85) ** 1.25)); return c, c * .53
def shell(b):
    K = 3.0; nu, nv = 216, 14
    def p(u, v):
        k = u * K; c, r = whorl(k); a = -k * T; e = v * T; rib = 1 + (.085 if int(round(u * nu)) % 3 == 0 else -.02) * (.35 + .65 * max(0, math.cos(e))); g = 1 + .20 * math.exp(-(k / .03) ** 2); R = c + r * rib * g * math.cos(e); x = r * 1.24 * rib * g * math.sin(e) * (1 - .12 * math.cos(e)); return (x, math.sin(a) * R, math.cos(a) * R)
    def col(u, v, i, j):          # flames like on a real nautilus: broad on the outer edge, pointed towards the sides
        k = u * K; e = abs(((v + .5) % 1) - .5) * 2          # 0 = outer edge, 1 = inside
        if k < .045: return 'rim' if i % 2 else 'rim2'
        q = (k * 9 + .55 * e) % 1; w = .60 * (1 - e * 1.05); n = int(k * 9 + .55 * e)
        if q < w: return ('c' if n % 3 == 2 else 'b') + ('0' if i % 3 else '1')
        return 'a0' if b.r.random() < .65 else 'a1'
    b.grid(p, nu, nv, col, wrap=False); c, r = whorl(0)
    # the opening: dark, going in, with a pale lip
    for i, (k, s) in enumerate(((0, 1.12), (.02, .80), (.10, .62))):
        if i == 2: break
        k2, s2 = ((.02, .80), (.10, .62))[i]
        def q(u, v, k=k, s=s, k2=k2, s2=s2): kk = k + (k2 - k) * v; ss = s + (s2 - s) * v; c, r = whorl(kk); a = -kk * T; e = u * T; R = c + r * ss * math.cos(e); return (r * 1.24 * ss * math.sin(e), math.sin(a) * R, math.cos(a) * R)
        b.grid(q, 12, 1, lambda u, v, i_, j, n=i: 'a0' if n == 0 else b.r.choice(['in', 'in2']))
    kk = .10; c, r = whorl(kk); a = -kk * T; n0 = len(b.v)
    for q in range(12): e = q / 12 * T; R = c + r * .62 * math.cos(e); b.v.append(W.uu(r * 1.24 * .62 * math.sin(e), math.sin(a) * R, math.cos(a) * R)); b.uv.append((0, 0))
    b.f.append((tuple(range(n0, n0 + 12)), 'in'))
    for s in (-1, 1): b.lump((s * .16, 0, 0), (.30, .30, .30), 'rim', 1, .05); [b.lump((s * .30, .56 * math.sin(e), .56 * math.cos(e)), (.13, .11, .11), 'a0', 0, .05) for e in [T * q / 7 for q in range(7)]] if 0 else None
def tube(b, pts, r, col, n=6):
    r = r if hasattr(r, '__len__') else [r] * len(pts); P = [Vector(p) for p in pts]; n0 = len(b.v)
    for i, p in enumerate(P):
        d = (P[min(i + 1, len(P) - 1)] - P[max(i - 1, 0)]).normalized(); a = d.cross(Vector((0, 1, 0)) if abs(d.y) < .9 else Vector((1, 0, 0))).normalized(); c = d.cross(a)
        for q in range(n): e = q / n * T; b.v.append(W.uu(*(p + (a * math.cos(e) + c * math.sin(e)) * r[i]))); b.uv.append((0, 0))
    k = lambda i: col if isinstance(col, str) else col[i % len(col)]
    for i in range(len(P) - 1): b.f += [((n0 + i * n + q, n0 + i * n + (q + 1) % n, n0 + (i + 1) * n + (q + 1) % n, n0 + (i + 1) * n + q), k(i)) for q in range(n)]
    b.f += [(tuple(range(n0 + n - 1, n0 - 1, -1)), k(0)), (tuple(range(n0 + (len(P) - 1) * n, n0 + len(P) * n)), k(len(P) - 2))]
def hermit(b):
    """Looks to -z. Eyes in different directions: he rolled a long way."""
    b.lump((0, .24, .06), (.27, .19, .24), ['r1', 'r2'], 2, .05); b.lump((0, .21, -.08), (.20, .14, .14), 'cream', 1, .02)
    for s, dx, dy in ((-1, .03, .05), (1, .02, -.05)):
        tube(b, [(s * .09, .36, -.06), (s * .15, .56, -.10)], .03, 'r1', 5); b.lump((s * .17, .68, -.11), (.13, .14, .12), 'white', 2, 0); b.lump((s * .17 + dx, .68 + dy, -.215), (.05, .055, .03), 'pup', 1, 0)
        tube(b, [(s * .22, .22, -.04), (s * .36, .28, -.14)], [.055, .07], 'r1', 6); b.lump((s * .40, .38, -.18), (.09, .14, .075), 'r2', 1, .05); tube(b, [(s * .44, .45, -.18), (s * .46, .56, -.18), (s * .39, .63, -.18)], [.05, .04, .008], 'r2', 5); tube(b, [(s * .36, .46, -.18), (s * .33, .54, -.18), (s * .37, .60, -.18)], [.04, .03, .006], 'r1', 5)
        for j in range(3): tube(b, [(s * .20, .16, -.02 + j * .12), (s * .34, .20, -.02 + j * .15), (s * .40, .0, -.02 + j * .17)], [.03, .03, .008], 'r1', 5)
    tube(b, [(-.07, .20, -.225), (-.03, .225, -.235), (.02, .195, -.235), (.07, .215, -.225)], .014, 'mouth', 4)
def groove(b, L=12.0):
    pr = [(-4.4, 0), (-3.0, .20), (-2.2, .40), (-1.75, .32), (-1.35, -.24), (0, -.40), (1.35, -.24), (1.75, .32), (2.2, .40), (3.0, .20), (4.4, 0)]
    b.grid(lambda u, v: (lambda i, f: (pr[i][0] + (pr[min(i + 1, 10)][0] - pr[i][0]) * f, pr[i][1] + (pr[min(i + 1, 10)][1] - pr[i][1]) * f + .05 * math.sin(v * T * 3 + i * 1.7), v * L))(min(10, int(u * 10 + 1e-6)), u * 10 - int(u * 10 + 1e-6)), 10, 12, lambda u, v, i, j: b.r.choice(['wet', 's0'] if 3 < i < 6 else ['s2', 's3', 'top'] if i in (1, 2, 7, 8) else ['s1', 's2', 's3']))
    for z in range(12): b.grid(lambda u, v, z=z: ((u - .5) * 2.2, -.40 + .06 * (1 - abs(v * 2 - 1)) + .10 * abs(u * 2 - 1) ** 2, z + .3 + v * .4), 4, 2, lambda u, v, i, j: 's1')          # marks of the ribs
def peg(b):
    for s in (-1, 1): tube(b, [(s * 1.9, -.5, .15 * s), (s * .15, 1.55, .1 * s), (-s * 1.0, 2.95, .05 * s)], [.24, .21, .13], ['wood', 'wood2'], 7); b.lump((-s * 1.0, 2.96, .05 * s), (.14, .08, .14), 'cut', 0, 0)
    for i in range(4): tube(b, [(math.cos(e) * (.40 + .02 * i), 1.52 + math.sin(e) * .36 + (i - 1.5) * .09, math.sin(e * 2) * .1 - .22 + .44 * (math.cos(e) > 9)) for e in [T * q / 10 for q in range(11)]], .05, 'rope', 5)
    # the target stands on the bank beside Flex's lane and looks back at him, so the shell never hides it; a rope ties it to the cross
    ox, oy, oz = -2.75, 1.95, -.35; ya = math.radians(38); d = (-math.sin(ya), 0, -math.cos(ya)); q = (math.cos(ya), 0, -math.sin(ya))
    tube(b, [(ox - d[0] * .16, -.3, oz - d[2] * .16), (ox - d[0] * .16, 2.75, oz - d[2] * .16)], [.17, .12], ['wood', 'wood2'], 7); tube(b, [(ox + .1, 2.3, oz + .1), (-1.5, 1.95, 0), (-.2, 1.7, 0)], .06, 'rope', 5)
    for r, c, z in ((.86, 'wood2', -.07), (.80, 'white', 0), (.60, 'red', .03), (.38, 'white', .06), (.18, 'red', .09)):
        n0 = len(b.v); [(b.v.append(W.uu(ox + q[0] * math.cos(e) * r + d[0] * z, oy + math.sin(e) * r, oz + q[2] * math.cos(e) * r + d[2] * z)), b.uv.append((0, 0))) for e in [T * k / 16 for k in range(16)]]; b.f.append((tuple(range(n0, n0 + 16)), c))
def pegbroken(b):
    for s in (-1, 1): tube(b, [(s * 1.9, -.5, .15 * s), (s * 1.5, .22, .12 * s)], [.24, .22], 'wood', 7); b.lump((s * 1.47, .27, .12 * s), (.2, .1, .18), 'cut', 0, .2)
    for i in range(5): x = b.r.uniform(-3, 3); z = b.r.uniform(-1, 1.4); a = b.r.random() * 3; tube(b, [(x, .1, z), (x + math.cos(a) * 1.1, .12, z + math.sin(a) * 1.1)], [.13, .08], ['wood', 'cut'], 6)
def dust(b): [b.lump((b.r.uniform(-.8, .8), b.r.uniform(.1, 1.1), b.r.uniform(-.8, .8)), (b.r.uniform(.2, .6),) * 3, ['s3', 'top', 's2'], 1, .15) for _ in range(11)]
SET = {'RollShell': (shell, 1), 'ShellHermit': (hermit, 2), 'ShellGroove': (groove, 3), 'ShellPeg': (peg, 4), 'ShellPegBroken': (pegbroken, 5), 'ShellDust': (dust, 6)}
def make(n): use(); b = M(SET[n][1]); SET[n][0](b); return b
if __name__ == '__main__':
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); rep = {}
    for n in SET:
        bpy.ops.wm.read_factory_settings(use_empty=True); b = make(n); b.obj(n); rep[n] = sum(len(f[0]) - 2 for f in b.f); bpy.ops.object.select_all(action='SELECT'); bpy.ops.export_scene.fbx(filepath=os.path.join(out, n + '.fbx'), use_selection=True, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE')
    json.dump({'materials': [{'name': 'Shell_' + n, 'color': c, 'glow': e} for n, (c, e) in W.COL.items()]}, open(os.path.join(out, 'Shell_Materials.json'), 'w'), indent=1); print(json.dumps(rep))
