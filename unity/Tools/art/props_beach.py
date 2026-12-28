# Small things for the beach of level 2 (claude/level-2-final-plan.md, part 1) that no design covers: the gull, Tumble's swimming ring and the flat-topped rocks he bounces up to.
# Usage: python3 props_beach.py <folder>      Unity metres, y up. Own colours: Beach_Materials.json. The game's light copies come from beach_lite.py
#   GullBody (looks to +z, about 1.3 m long), GullWing (the right one, hinge at the origin, reaches to +x; mirror it for the left)   SwimRing (1.5 m across, a duck's head in front, +z)
#   ShelfRock (flat top at y 0, about 8 m across, goes 7 m down)   ShelfLong (12 x 6 m)
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, props_wave as W
from props_wave import M
T = math.tau; W.PRE = 'Beach_'
COL = {'gull': ('#ffffff', .05), 'gull2': ('#e3e9ee', 0), 'grey': ('#9fb0bd', 0), 'tip': ('#39434d', 0), 'beak': ('#ffb52e', 0), 'eye': ('#1c1420', 0), 'ring': ('#ffd23f', .05), 'ring2': ('#ff6f5e', .05), 'rock': ('#c99a68', 0), 'rock2': ('#b98a5c', 0), 'rock3': ('#a67a52', 0), 'rtop': ('#a8997a', 0), 'rtop2': ('#9c8b6b', 0), 'edge': ('#b9b09c', 0)}
W.COL.clear(); W.COL.update(COL)
def body(b):
    prof = [(-.72, .02, .10), (-.45, .13, .05), (-.05, .23, .0), (.30, .20, .03), (.48, .13, .10), (.62, .15, .17), (.76, .09, .17), (.80, .02, .16)]
    b.grid(lambda u, v: (lambda k, f: (lambda a, c: (math.cos(u * T) * (a[1] + (c[1] - a[1]) * f), a[2] + (c[2] - a[2]) * f + math.sin(u * T) * (a[1] + (c[1] - a[1]) * f), a[0] + (c[0] - a[0]) * f))(prof[k], prof[k + 1]))(min(6, int(v * 7)), v * 7 - min(6, int(v * 7))), 8, 7, lambda u, v, i, j: 'grey' if .1 < u < .4 and 1 < j < 4 else 'gull', wrap=True)
    b.grid(lambda u, v: ((u * 2 - 1) * (.08 + .14 * v), .12 + .02 * v, -.62 - .30 * v), 3, 1, lambda *a: 'tip'); b.grid(lambda u, v: ((u * 2 - 1) * (.08 + .14 * v), .11 + .02 * v, -.62 - .30 * v), 3, 1, lambda *a: 'gull2', flip=True)
    b.lump((0, .13, .90), (.035, .035, .13), 'beak', 1, 0); [b.lump((s * .115, .21, .68), (.03, .035, .035), 'eye', 1, 0) for s in (-1, 1)]
def wing(b):
    c = lambda i: 'grey' if i < 5 else 'tip'; w = lambda u: .20 * (1 - .75 * u ** 1.6); y = lambda u: .16 * math.sin(u * math.pi * .8); x = lambda u: u * 1.25; z = lambda u: .12 - .30 * u * u
    b.grid(lambda u, v: (x(u), y(u) + .02, z(u) + (v * 2 - 1) * w(u)), 7, 2, lambda u, v, i, j: c(i)); b.grid(lambda u, v: (x(u), y(u) - .01, z(u) + (v * 2 - 1) * w(u)), 7, 2, lambda u, v, i, j: 'gull' if i < 5 else 'tip', flip=True)
def ring(b):
    b.grid(lambda u, v: (math.cos(u * T) * (.55 + .20 * math.cos(v * T)), .20 * math.sin(v * T), math.sin(u * T) * (.55 + .20 * math.cos(v * T))), 20, 8, lambda u, v, i, j: 'ring' if (i // 2) % 2 else 'ring2', wrap=True)
    b.lump((0, .28, .72), (.11, .22, .11), 'ring', 1, 0); b.lump((0, .55, .76), (.19, .18, .19), 'ring', 2, 0); b.lump((0, .50, .97), (.09, .045, .09), 'ring2', 1, 0); [b.lump((s * .13, .60, .87), (.04, .05, .04), 'eye', 1, 0) for s in (-1, 1)]
def shelf(b, a, c, deep=7.0):
    wob = lambda u, y: 1 + .06 * math.sin(u * T * 3 + .7) + .035 * math.sin(u * T * 5 + y * .7)
    sq = lambda u: 1 / max(abs(math.cos(u * T)), abs(math.sin(u * T))) ** .45
    def side(u, v): y = -deep * v; k = sq(u) * wob(u, y) * (1 + .10 * v + .02 * math.sin(y * 2.2 + u * T * 2)); return (math.cos(u * T) * a * k * .93, y, math.sin(u * T) * c * k * .93)
    b.grid(side, 26, 7, lambda u, v, i, j: b.r.choice(['rock', 'rock2', 'rock3'] if (j % 3) else ['rock', 'rock', 'rtop2']), wrap=True, flip=True)
    b.grid(lambda u, v: (math.cos(u * T) * a * sq(u) * wob(u, 0) * .93 * (.02 + .98 * v), 0, math.sin(u * T) * c * sq(u) * wob(u, 0) * .93 * (.02 + .98 * v)), 26, 4, lambda u, v, i, j: 'rtop' if j < 2 else b.r.choice(['rtop', 'rtop', 'rtop2']), wrap=True, flip=True)
    for i in range(26): u = (i + .5) / 26; k = sq(u) * wob(u, 0) * .93; b.lump((math.cos(u * T) * a * k, -.10, math.sin(u * T) * c * k), (.42, .16, .42), ['edge', 'edge', 'rtop'], 1, .15)
SET = {'GullBody': (body, 1), 'GullWing': (wing, 2), 'SwimRing': (ring, 3), 'ShelfRock': (lambda b: shelf(b, 4, 4), 4), 'ShelfLong': (lambda b: shelf(b, 6, 3.2), 5)}
if __name__ == '__main__':
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); rep = {}
    for n in SET:
        bpy.ops.wm.read_factory_settings(use_empty=True); b = M(SET[n][1]); SET[n][0](b); b.obj(n); rep[n] = sum(len(f[0]) - 2 for f in b.f); bpy.ops.object.select_all(action='SELECT'); bpy.ops.export_scene.fbx(filepath=os.path.join(out, n + '.fbx'), use_selection=True, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE')
    json.dump({'materials': [{'name': 'Beach_' + n, 'color': c, 'glow': e} for n, (c, e) in COL.items()]}, open(os.path.join(out, 'Beach_Materials.json'), 'w'), indent=1); print(json.dumps(rep))
