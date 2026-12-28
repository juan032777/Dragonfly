# The three mushrooms of level 2's cave (claude/level-2-final-plan.md, parts 5 to 10). Own colours: Mush_Materials.json
# Usage: python3 props_mushrooms.py <folder>     Unity metres, y up, the player's camera looks from -z
#   MushSinger   the big blue one, 4.6 m high: shoot it or land on it and it lights up and sings. Blend shape Sing: the cap swells and lifts, show it on every note
#   MushStep     the gold one, grows out of the wall (wall at z = 0): a flat step 3.2 m wide, top at y = 0. Blend shape Closed: folded up against the wall, nothing to stand on
#   MushBounce   the pink one, 1.7 m high, 3.4 m wide: springy folds for a stem. Blend shape Squash: pressed down when he lands
#   MushTiny     a small blue one for the floor and the walls, only to look at
# Dark state: every colour that glows has a second one with _off behind its name in the json; swap the materials, the mesh stays the same.
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, props_wave as W
from props_wave import M
T = math.tau
GLOWS = {'t0': ('#0f93b8', .22, '#1f4f7c'), 't1': ('#1cc4c4', .30, '#2b6a94'), 't2': ('#5fe6d6', .36, '#3a7ea6'), 'dot': ('#d9fff6', .34, '#6f9fc0'), 'gill': ('#8ffbe6', .75, '#31557f'), 'bead': ('#f4fffc', 1.0, '#54789c'),
         'g0': ('#e08a1e', .22, '#6b4f6e'), 'g1': ('#ffb52e', .28, '#7a5c78'), 'g2': ('#ffd46a', .32, '#8a6c84'), 'rim': ('#ffe9a0', .70, '#c79a5a'), 'gu': ('#e0641e', .28, '#5d4268'),
         'p0': ('#c92a80', .20, '#6a3a78'), 'p1': ('#f0529f', .24, '#7a4488'), 'p2': ('#ff86c2', .28, '#8c5498'), 'ring': ('#ffe3f3', .50, '#a678ae'), 'fold': ('#ff9ccc', .22, '#80588f')}
COL = {**{k: (a, g) for k, (a, g, _) in GLOWS.items()}, 's0': ('#d8cdbf', .02), 's1': ('#c4b6ae', .01), 's2': ('#e8ddca', .03), 'skirt': ('#a9d8d2', .06), 'root': ('#6b5c94', 0), 'root2': ('#57497f', 0)}
def use(): W.PRE = 'Mush_'; W.COL.clear(); W.COL.update(COL)
use()
def rev(b, prof, n, col, c=(0, 0, 0), wob=0.0, bend=(0, 0)):
    """Turn a profile [(radius, height)] round the y axis; bend moves it sideways with the height."""
    col = (lambda u, v, i, j, c_=col: c_) if isinstance(col, str) else col; m = len(prof) - 1; top = max(p[1] for p in prof) or 1
    def p(u, v): i = min(m, round(v * m)); r, y = prof[i]; a = u * T; q = r * (1 + wob * math.sin(a * 3 + i * .9) + wob * .7 * math.sin(a * 5 - i)); k = max(0, y / top) ** 1.5; return (c[0] + math.cos(a) * q + bend[0] * k, c[1] + y, c[2] + math.sin(a) * q + bend[1] * k)
    b.grid(p, n, m, col, wrap=True)
def pick(b, *n): return lambda u, v, i, j: b.r.choice(n)
def drop(b, p, r, col, n=0): b.lump(p, (r, r, r) if not hasattr(r, '__len__') else r, col, n, .04)
def singer(b, k=0.0, H=4.6, R=2.35, n=18, small=False):
    s = H / 4.6; R *= 1 + .13 * k; hc = 2.95 * s * (1 + .10 * k); hh = 1.62 * s * (1 + .10 * k)
    rev(b, [(.72 * s, -.25 * s), (.60 * s, .12 * s), (.44 * s, .75 * s), (.37 * s, 1.5 * s), (.40 * s, 2.2 * s * (1 + .1 * k)), (.55 * s, hc)], 10, lambda u, v, i, j: ('s0', 's1', 's2')[(i + j) % 3], wob=.05)
    if small: rev(b, [(R, hc - .02), (R * .4, hc + .15 * s), (.1, hc + .2 * s)], n, pick(b, 'gill', 't2')); rev(b, [(R, hc), (R * .93, hc + hh * .38), (R * .66, hc + hh * .78), (R * .30, hc + hh * .97), (.01, hc + hh)], n, pick(b, 't1', 't1', 't0', 't2')); [drop(b, (math.cos(a) * R * q, hc + hh * y, math.sin(a) * R * q), R * .13, 'dot') for a, q, y in ((.4, .88, .5), (2.3, .7, .74), (3.6, .9, .46), (4.6, .6, .82), (5.6, .85, .52))]; return
    rev(b, [(.42 * s, 2.36 * s), (.95 * s * (1 + .1 * k), 2.02 * s), (1.08 * s * (1 + .1 * k), 1.80 * s), (.90 * s, 2.0 * s), (.41 * s, 2.30 * s)], 14, 'skirt', wob=.09)          # the collar
    def gill(u, v): a = u * T; i = round(u * 48); r = .5 * s + (R * .985 - .5 * s) * v; return (math.cos(a) * r, hc + .30 * s * math.sin(v * math.pi) ** .8 - (.20 * s * math.sin(min(1, v * 1.1) * math.pi) if i % 2 else 0) - .02, math.sin(a) * r)          # glowing gills, like organ pipes from below
    b.grid(gill, 48, 5, lambda u, v, i, j: 'gill' if i % 2 else 't2', wrap=True)
    pr = [(R * .985, hc - .03), (R * 1.03, hc + .10 * s), (R * 1.0, hc + hh * .24), (R * .90, hc + hh * .47), (R * .72, hc + hh * .70), (R * .48, hc + hh * .88), (R * .22, hc + hh * .97), (.01, hc + hh)]
    rev(b, pr, 22, lambda u, v, i, j: 't2' if j == 0 else ('t0' if j < 3 and b.r.random() < .55 else 't1' if b.r.random() < .75 else 't2'), wob=.012)
    for a, e, q in [(i / 7 * T + .3, .42, .30) for i in range(7)] + [(i / 5 * T, .86, .36) for i in range(5)] + [(.9, 1.32, .26), (3.6, 1.28, .30)]:          # flat pale spots
        r = R * .925 * math.cos(e) ** .8; drop(b, (math.cos(a) * r, hc + .06 + hh * math.sin(e) * .90, math.sin(a) * r), (q * s, q * .75 * s, q * s), 'dot', 1)
    for i in range(13): a = i / 13 * T; L = (.34 + .24 * (i % 3)) * s; x, z = math.cos(a) * R * .97, math.sin(a) * R * .97; b.strip([(x, hc, z), (x, hc - L, z)], .035 * s, 'gill', [(math.cos(a), 0, math.sin(a))] * 2); b.strip([(x, hc, z), (x, hc - L, z)], .035 * s, 'gill', [(-math.sin(a), 0, math.cos(a))] * 2); drop(b, (x, hc - L - .06 * s, z), (.085 * s, .12 * s, .085 * s), 'bead')          # little lamps on threads
def step(b, k=0.0):
    R = 1.62; D = 2.3; n = 14
    def P(a, v, h):          # open: a fan lying flat; closed: the same fan narrow and folded up against the wall
        wv = 1 + (.05 * math.cos(a * 7) if v > .8 else 0); x, z = math.sin(a) * R * v * wv, -(max(0, math.cos(a)) ** .72) * D * v * wv; o = (x, h - .05 * (1 - v) * 0, z); f = math.cos(a); q = (math.sin(a) * R * .30 * v, -.75 + 1.75 * v * (.55 + .45 * f) + h * .1, -.10 - .34 * math.sin(v * math.pi * .8) * (.4 + .6 * f) - (h + .3) * .45); return tuple(o[i] + (q[i] - o[i]) * k for i in range(3))
    A = lambda u: (u - .5) * math.pi
    pr = [(0, 0), (.30, 0), (.31, .035), (.60, .035), (.61, 0), (.86, 0), (.90, .05), (1.0, .02)]; b.grid(lambda u, v: P(A(u), *pr[round(v * 7)]), n, 7, lambda u, v, i, j: ('g1', 'g2', 'g1', 'g1', 'g0', 'g1', 'rim', 'rim')[j] if b.r.random() < .85 else 'g2')          # growth rings on top
    b.grid(lambda u, v: P(A(u), 1 - v * .02, .02 - .22 * v), n, 1, lambda u, v, i, j: 'rim')
    b.grid(lambda u, v: P(A(u), .98 - .98 * v, -.20 - .75 * v ** 1.5 - (.10 * math.sin(v * math.pi) if round(u * 28) % 2 else 0)), 28, 4, lambda u, v, i, j: 'gu' if i % 2 else 'g0')
    for x, y, z, r in ((-.55, -.35, .0, .42), (.5, -.42, 0, .46), (0, -.75, 0, .5), (-.95, -.05, .08, .32), (.98, -.08, .08, .30)): b.lump((x, y, z + .12), (r, r * .8, r * .6), ['root', 'root2'], 1, .2)
    for x, y, r in ((-.92, -.62, .40), (1.0, -.72, .34)): b.grid(lambda u, v, x=x, y=y, r=r: (x + math.sin(A(u)) * r * v, y + .02, -math.cos(A(u)) * r * 1.2 * v), 8, 1, lambda u, v, i, j: 'g1'); b.grid(lambda u, v, x=x, y=y, r=r: (x + math.sin(A(u)) * r * (1 - v), y + .02 - .25 * v, -math.cos(A(u)) * r * 1.2 * (1 - v)), 8, 1, lambda u, v, i, j: 'gu')
def bounce(b, k=0.0):
    f = 1 - .52 * k; w = 1 + .16 * k; pr = [(.95, -.2)]
    for i in range(4): y = .02 + i * .27; pr += [(1.02 * w - .06 * i, y * f), (1.16 * (1 + .30 * k) - .06 * i, (y + .10) * f), (.80 * w - .04 * i, (y + .22) * f)]
    rev(b, pr, 16, lambda u, v, i, j: 'fold' if j % 3 == 1 else ('s0' if j % 3 == 2 else 'p2'))          # springy folds
    h = 1.02 * f; R = 1.70 * w; d = .30 * k
    rev(b, [(.60, h), (R * .80, h - .06), (R * .97, h + .10), (R * 1.0, h + .30 * (1 - .2 * k)), (R * .90, h + .52 * (1 - .15 * k)), (R * .74, h + .64 - d * .25), (R * .70, h + .665 - d * .35), (R * .58, h + .69 - d * .65), (R * .54, h + .665 - d * .75), (R * .36, h + .67 - d), (R * .32, h + .70 - d), (R * .16, h + .70 - d * 1.05), (.01, h + .68 - d * 1.05)], 22,
        lambda u, v, i, j: 'fold' if j < 1 else 'p0' if j in (1, 2) else ('ring' if j in (6, 9 + 1) else ('p1' if b.r.random() < .7 else 'p2')), wob=.008)
    for i in range(9): a = i / 9 * T + .2; drop(b, (math.cos(a) * R * .985, h + .27, math.sin(a) * R * .985), (.15, .15, .15), 'ring', 1)
SET = {'MushSinger': (singer, 1, 'Sing'), 'MushStep': (step, 2, 'Closed'), 'MushBounce': (bounce, 3, 'Squash'), 'MushTiny': (lambda b, k=0: singer(b, k, .9, .42, 10, True), 4, None)}
def make(n, k=0.0): use(); b = M(SET[n][1]); SET[n][0](b, k); return b
def whole(n):
    """The mesh with its blend shape."""
    b = make(n); o = b.obj(n)
    if SET[n][2]:
        c = make(n, 1.0); assert len(c.v) == len(b.v); o.shape_key_add(name='Basis'); s = o.shape_key_add(name=SET[n][2]); s.value = 0; [setattr(s.data[i], 'co', v) for i, v in enumerate(c.v)]
    return o, sum(len(f[0]) - 2 for f in b.f)
if __name__ == '__main__':
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); rep = {}
    for n in SET:
        bpy.ops.wm.read_factory_settings(use_empty=True); o, rep[n] = whole(n); bpy.ops.object.select_all(action='SELECT'); bpy.ops.export_scene.fbx(filepath=os.path.join(out, n + '.fbx'), use_selection=True, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', use_mesh_modifiers=False)
    json.dump({'materials': [{'name': 'Mush_' + n, 'color': c, 'glow': e} for n, (c, e) in COL.items()] + [{'name': f'Mush_{n}_off', 'color': d, 'glow': .03} for n, (_, _, d) in GLOWS.items()]}, open(os.path.join(out, 'Mush_Materials.json'), 'w'), indent=1); print(json.dumps(rep))
