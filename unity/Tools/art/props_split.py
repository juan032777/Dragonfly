# What the wave part of level 2 needs besides props_wave.py (claude/level-2-final-plan.md, part 4 and "The split"). Not from a design: made by the building chat to fit wave.jpg and mushrooms.jpg.
# Usage: python3 props_split.py <folder>      Unity metres, y up. Own colours: Split_Materials.json. The game's copies come from beach_lite.py
#   WaveFish     lies on the bare sand and flaps, looks to +x, 0.9 m   SeaCliff   the cliff with the hole, seen from -x; middle of the hole at the origin, 2.9 m wide each way; a tunnel goes 46 m in
#   SplitCave    where they are torn apart, seen from -z: floor at y 0, x -30 to 30, 13 m high   SplitRock   one boulder of the jam, about 4 m
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, props_wave as W
from props_wave import M
from mathutils import Vector, noise
T = math.tau; W.PRE = 'Split_'
COL = {'fish': ('#ff7a45', .06), 'fish2': ('#ffa45c', .06), 'fishb': ('#ffe3c4', .05), 'eye': ('#1c1420', 0), 'k0': ('#6d5648', 0), 'k1': ('#7f6655', 0), 'k2': ('#8f7763', 0), 'k3': ('#5a463c', 0), 'moss': ('#6f8f4a', 0), 'hole': ('#0d0b1c', 0), 'hole2': ('#171432', 0),
       'c0': ('#2b2966', .03), 'c1': ('#343179', .03), 'c2': ('#3d3a8a', .03), 'c3': ('#282458', .02), 'f0': ('#4b4aa3', .03), 'f1': ('#5a56b3', .03), 'f2': ('#4447a0', .03), 'r0': ('#5c5480', .02), 'r1': ('#6b6292', .02), 'r2': ('#4c4570', .02)}
W.COL.clear(); W.COL.update(COL)
n3 = lambda x, y, z: noise.noise(Vector((x, y, z)))
def fish(b):
    pr = [(-.30, .03), (-.18, .11), (.05, .19), (.26, .15), (.40, .06), (.45, .01)]
    b.grid(lambda u, v: (lambda i, f: (pr[i][0] + (pr[min(5, i + 1)][0] - pr[i][0]) * f, math.cos(u * T) * (pr[i][1] + (pr[min(5, i + 1)][1] - pr[i][1]) * f) * 1.15, math.sin(u * T) * (pr[i][1] + (pr[min(5, i + 1)][1] - pr[i][1]) * f) * .6))(min(4, int(v * 5)), v * 5 - min(4, int(v * 5))), 8, 5, lambda u, v, i, j: 'fishb' if .35 < u < .65 else ('fish' if j % 2 else 'fish2'), wrap=True)
    for s in (0, 1): b.grid(lambda u, v: (-.28 - .22 * u, (v * 2 - 1) * (.03 + .19 * u), 0), 2, 2, lambda *a: 'fish2', flip=bool(s)); b.grid(lambda u, v: (.12 - .28 * u, .18 + .14 * v * (1 - u), 0), 2, 1, lambda *a: 'fish', flip=bool(s))
    for s in (-1, 1): b.lump((.31, .05, s * .085), (.03, .035, .02), 'eye', 1, 0)
def cliff(b):
    R0 = 2.9; rs = [0, .035, .08, .15, .25, .38, .55, .76, 1]
    def p(u, v):
        a = u * T; r = R0 + 74 * rs[round(v * 8)]; y, z = math.sin(a) * r * .82, math.cos(a) * r * 1.25; k = min(1, (r - R0) / 9); x = 3.2 * k * n3(y * .11, z * .11, 2) * 2 - 2.5 * k + 9 * max(0, y - 8) / 40 + 6 * n3(y * .035, z * .035, 9) * k; return (x, max(y, -5.5), z)
    b.grid(p, 40, 8, lambda u, v, i, j: 'k3' if j == 0 else ('moss' if j > 5 and .08 < u < .42 and b.r.random() < .6 else b.r.choice(['k0', 'k1', 'k1', 'k2'])), wrap=True)
    for i in range(16): a = i / 16 * T; s = b.r.uniform(.5, .95); b.lump((-.5, math.sin(a) * R0 * 1.06, math.cos(a) * R0 * 1.25), (s, s, s * 1.1), ['k0', 'k2', 'k3'], 1, .25)
    b.grid(lambda u, v: (v * 46, math.sin(u * T) * R0 * (1.02 + .5 * v + .12 * math.sin(u * T * 3 + v * 14)), math.cos(u * T) * R0 * (1.2 + .4 * v)), 14, 12, lambda u, v, i, j: 'k3' if j < 1 else ('hole2' if (i + j) % 3 else 'hole'), wrap=True, flip=True); b.lump((47, 0, 0), (1, 8, 8), 'hole', 1, 0)
def cave(b):
    pr = [(-.4, -13), (0, -8), (.1, -4), (0, 0), (.05, 3.4), (.6, 5.2), (3, 6.4), (6, 7.0), (9, 6.6), (11.6, 5.0), (13, 1.5), (13.2, -3), (13.6, -8)]; m = len(pr) - 1
    def p(u, v):
        i = round(v * m); y, z = pr[i]; x = -30 + 60 * u; k = 0 if i < 4 else 1; q = n3(x * .16, i * .8, 4); return (x + (.9 * n3(x * .5, i, 1) if 0 < u < 1 else 0), y + (.10 * q if i < 5 else .9 * q), z + 1.5 * k * n3(x * .2, i * .9, 7))
    b.grid(p, 34, m, lambda u, v, i, j: b.r.choice(['f0', 'f1', 'f2']) if j < 4 else b.r.choice(['c0', 'c1', 'c2', 'c3'] if j < 8 else ['c0', 'c3']))
    for s in (0, 1): X = 30 if s else -30; b.grid(lambda u, v, X=X: (X, -1 + 16 * v, -13 + 21 * u), 3, 3, lambda *a: 'c3', flip=bool(s))
    for i in range(30):          # stones hanging from the roof
        x, z = b.r.uniform(-28, 28), b.r.uniform(-3, 4.5); L = b.r.uniform(1.0, 3.6); r = L * .17; b.grid(lambda u, v, x=x, z=z, L=L, r=r: (x + math.cos(u * T) * r * (1 - v), 13.2 - L * v, z + math.sin(u * T) * r * (1 - v)), 6, 3, lambda *a: b.r.choice(['c1', 'c2', 'c0']), wrap=True)
    for i in range(22): x = b.r.uniform(-28, 28); s = b.r.uniform(.3, .9); b.lump((x, .1, b.r.uniform(3.4, 5.0)), (s, s * .8, s), ['r0', 'r1', 'c2'], 1, .3)
def rock(b): b.lump((0, 0, 0), (2.1, 1.9, 2.0), ['r0', 'r1', 'r1', 'r2'], 2, .3)
SET = {'WaveFish': (fish, 1), 'SeaCliff': (cliff, 2), 'SplitCave': (cave, 3), 'SplitRock': (rock, 4)}
if __name__ == '__main__':
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); rep = {}
    for n in SET:
        bpy.ops.wm.read_factory_settings(use_empty=True); W.PRE = 'Split_'; b = M(SET[n][1]); SET[n][0](b); b.obj(n); rep[n] = sum(len(f[0]) - 2 for f in b.f); bpy.ops.object.select_all(action='SELECT'); bpy.ops.export_scene.fbx(filepath=os.path.join(out, n + '.fbx'), use_selection=True, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE')
    json.dump({'materials': [{'name': 'Split_' + n, 'color': c, 'glow': e} for n, (c, e) in COL.items()]}, open(os.path.join(out, 'Split_Materials.json'), 'w'), indent=1); print(json.dumps(rep))
