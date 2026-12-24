# Infinite Dragonfly (P, Dec 24): Nyx's golden form and her transformation. Uses the Nyx in rig_nyx_d.py, adds a lightning crown and tail, a gold set of colours, and one 15-second clip.
# Usage: python3 rig_nyx_infinite.py <folder>   writes NyxInfinite.fbx (same rig and bone names as NyxD, clips "Infinite" and "GoldFly") and NyxInfinite_Materials.json. Plan: claude/infinite-dragonfly.md.
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix
from kit import reset, mat
from rig_common import *
import rig_grey as G, rig_nyx_d as N
from rig_nyx import wings, tail, TAIL
V = Vector
# material -> (colour, glow colour, glow). The dark violet bands stay, so she's still Nyx.
GOLD = {'violet': ('#ffcb2a', '#ffa400', .30), 'dviolet': ('#3a1a78', '#5a2ac8', .25), 'lilac': ('#fff0a8', '#ffd860', .45), 'gold': ('#fff3c0', '#ffcf40', .55), 'dark': ('#2a1450', None, 0), 'glow': ('#bff4ff', '#4fd0ff', 1.9), 'eyeo': ('#0f5ad0', '#1c7cff', .5), 'iris': ('#4fd8ff', '#4fd8ff', 1.3), 'irisl': ('#d8fbff', '#b8f6ff', 1.5),
        'saddle': ('#6a3a1c', None, 0), 'saddle2': ('#a8662e', None, 0), 'beetle': ('#fff0a8', '#ffd860', .8), 'vein': ('#fff6d0', '#ffd040', .9), 'wing0': ('#ffb020', '#ff9c10', .55), 'wing1': ('#ffc83a', '#ffb020', .55), 'wing2': ('#ffdf6a', '#ffcc40', .55), 'wing3': ('#fff0a0', '#ffe070', .6), 'wing4': ('#e8fbff', '#a8ecff', .7), 'wing5': ('#9fe8ff', '#58c8ff', .9), 'spark': ('#fff8d8', '#ffdc58', 2.0)}
def spark(base, d, up, L, w, bone, kinks=4, bend=(0, 0, 0), amp=.20):
    """A blade shaped like a lightning bolt: zigzags away from base, diamond cut, ends in a point."""
    b, d, up, bend = V(base), V(d).normalized(), V(up), V(bend); s = d.cross(up).normalized(); up = s.cross(d).normalized(); bm = bmesh.new(); R = []; pts = []
    for i in range(kinks + 1): t = i / kinks; z = 0 if i in (0, kinks) else (amp if i % 2 else -amp) * (1 - .35 * t); pts.append((b + d * L * (t ** .92) + up * z * w * 5 + bend * t * t * L, w * (1 - t) ** .8 + .002))
    for i, (p, r) in enumerate(pts):
        t = ((pts[min(i + 1, kinks)][0]) - pts[max(i - 1, 0)][0]).normalized(); u = s.cross(t).normalized(); R.append([bm.verts.new(p + u * r), bm.verts.new(p + s * r * .30), bm.verts.new(p - u * r), bm.verts.new(p - s * r * .30)])
    for A, B in zip(R, R[1:]): [bm.faces.new((A[k], A[(k + 1) % 4], B[(k + 1) % 4], B[k])) for k in range(4)]
    bm.faces.new(R[0][::-1]); bm.faces.new(R[-1]); return G.put('spark', bm, 'spark', bone, False)
def build(gold=True):
    arm, mesh = N.build(); G.PARTS.clear(); old = N.M; G.M = lambda n: mat(n, GOLD[n][0], rough=.3, emit=GOLD[n][1], emit_str=GOLD[n][2], coat=0)
    for s in (-1, 1):
        spark((.50, .09 * s, .36), (-.42, .42 * s, .95), (0, s, .2), .86, .088, 'head', bend=(-.30, .05 * s, -.05), amp=.17); spark((.42, .17 * s, .32), (-.55, .95 * s, .62), (0, s, -.5), .66, .070, 'head', bend=(-.26, 0, 0), amp=.17); spark((.56, .28 * s, .06), (-.60, .85 * s, -.10), (0, 0, 1), .42, .046, 'head', kinks=3)
    spark((.46, 0, .37), (-.36, 0, 1), (0, 1, 0), 1.06, .100, 'head', kinks=5, bend=(-.34, 0, -.05), amp=.17)
    e = V((TAIL[5][0], 0, TAIL[5][1])); q = (e - V((TAIL[4][0], 0, TAIL[4][1]))).normalized()
    for a, L in ((-.55, .62), (0, .95), (.55, .62)): spark(e, q + V((0, a, .1)), (0, .4 * (1 if a >= 0 else -1), 1), L * 1.15, .080, 'tail5', kinks=5)
    for o, b in G.PARTS: skin(o, arm, rigid=b)
    crown = join([o for o, _ in G.PARTS], 'NyxCrown'); bind(crown, arm); G.M = old
    for m in crown.data.materials: m.name = 'Nyx_spark'
    if gold: paint(mesh)
    return arm, mesh, crown
def paint(mesh):
    from kit import hexcol
    for m in mesh.data.materials:
        k = m.name.split('.')[0].replace('Nyx_', '')
        if k in GOLD:
            c, e, g = GOLD[k]; b = m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value = hexcol(c); b.inputs['Metallic'].default_value = min(b.inputs['Metallic'].default_value, .35)
            if e: b.inputs['Emission Color'].default_value = hexcol(e); b.inputs['Emission Strength'].default_value = g
# ---------------------------------------------------------------- the scene, in seconds
CATCH, SHELL, SOLID, EYE, BURST, DASH, BACK, END = 2.0, 5.2, 6.4, 9.62, 10.0, 13.5, 14.0, 16.4
sm = lambda t, a=0., b=1.: (lambda u: u * u * (3 - 2 * u))(max(0., min(1., (t - a) / (b - a))))
def pose(t):
    mix = lambda a, b, k: a + (b - a) * k; sh = lambda f, p=0: math.sin(t * f + p) * .6 + math.sin(t * f * 1.73 + 2 * p + 1) * .4
    a = math.tau * 3 * t; p = dict(uf=12 + 36 * math.cos(a), ub=12 + 36 * math.cos(a + 2.2), sw=0., tw=24 + 8 * math.sin(a), tc=-2 * math.sin(a), ts=2 * math.sin(a / 3), th=0., hd=0., hz=0., lid=0., low=0., jaw=0., br=0., ti=0., y=.015 * math.sin(a), rl=0.)
    def to(k, **q):
        for n, v in q.items(): p[n] = mix(p[n], v, k)
    to(sm(t, 1.2, 1.95) * (1 - sm(t, 2.0, 2.3)), hd=-14, th=-6, jaw=12, br=-12, lid=-6)      # reaches for it
    k = sm(t, 2.05, 2.5); w = min(1, max(0, (t - 2.3) / 2.6)); q = 3 + 8 * w
    to(k, uf=40 + q * sh(47), ub=24 + q * sh(53, 1), sw=-10 + 3 * sh(39), tw=16 + 4 * sh(41), tc=-9 + 5 * sh(23, 2), ts=8 * sh(19), th=-12 + 2 * w * sh(51), hd=-15 + 5 * w * sh(43), hz=5 * w * sh(37), lid=-8, jaw=16 + 14 * w + 3 * sh(45), br=-22, ti=12, y=.03 * w * sh(49), rl=2.5 * w * sh(44, 3))
    k = sm(t, SHELL + .15, SOLID); to(k, uf=17, ub=7, sw=44, tw=6, tc=9, ts=0, th=4, hd=20, hz=0, jaw=0, br=-8, ti=6, y=0, rl=0); to(sm(t, SOLID - .45, SOLID - .05), lid=74, low=0)
    to(sm(t, EYE, EYE + .10), lid=10, ti=-10, br=8)
    if t > BURST:
        u = t - BURST; k = min(1, u / .12); o = math.exp(-u * 4.5) * math.cos(u * 15); f = math.tau * 1.7 * (t - 11.2); fl = sm(t, 10.9, 11.5); to(1, uf=mix(17, 40 - 16 * o + fl * 20 * math.cos(f), k), ub=mix(7, 22 - 14 * o + fl * 18 * math.cos(f + .9), k), sw=mix(44, -12 + 8 * o, k), tw=22, tc=mix(9, -13 + 4 * o + 2 * math.sin(f), k), ts=3 * math.sin(f * .5), th=mix(4, -14, k), hd=mix(20, -24 + 6 * o, k), hz=0, lid=2, low=0, jaw=36, br=12, ti=-14, y=.04 * math.sin(f) * fl, rl=0)
        to(sm(t, 11.9, 12.5), hd=3, th=-4, jaw=0, lid=24, low=22, br=10, ti=-12); to(sm(t, 13.0, 13.4), uf=58, ub=46, sw=-6, th=-16, hd=12, tc=-10); to(sm(t, DASH, DASH + .16), uf=6, ub=2, sw=42, tw=0, th=14, hd=-6, tc=1, ts=0, jaw=22)
    if t > BACK: b = math.tau * 2.6 * (t - BACK); to(1, uf=20 + 30 * math.cos(b), ub=17 + 28 * math.cos(b + 1.5), sw=10, tw=24 + 8 * math.sin(b), tc=-3 * math.sin(b), ts=4 * math.sin(b * .5), th=6, hd=2, jaw=0, y=.03 * math.sin(b))      # flying on: the player has control again
    return {**wings(p['uf'], p['ub'], p['sw'], p['tw']), **tail(p['tc'], p['ts']), 'thorax': ('w', p['rl'], p['th'], 0), 'head': ('w', 0, p['hd'], p['hz']), 'root': ('loc', 0, p['y'], 0), **N.face(lid=p['lid'], low=p['low'], jaw=p['jaw'], brow=p['br'], tilt=p['ti'])}
def infinite_actions(arm):
    action(arm, 'Infinite', round(END * 24), {f: pose(f / 24) for f in range(round(END * 24) + 1)}, loop=False)
    c = lambda f: math.tau * f / 16; action(arm, 'GoldFly', 16, {f: {**wings(16 + 34 * math.cos(c(f)), 14 + 32 * math.cos(c(f) + 1.6), sweep=8, twist=26 + 8 * math.sin(c(f))), **tail(-3 * math.sin(c(f)), 2 * math.sin(c(f))), 'thorax': ('w', 0, 6, 0), 'root': ('loc', 0, .02 * math.sin(c(f)), 0), **N.face(lid=22, low=18, brow=9, tilt=-11)} for f in range(0, 17, 2)})

if __name__ == '__main__':
    from export_table import material_table
    out = sys.argv[-1]; reset(); [bpy.data.actions.remove(a) for a in list(bpy.data.actions)]; arm, mesh, crown = build(); mesh = join([mesh, crown], 'NyxInfinite'); infinite_actions(arm); export_fbx(os.path.join(out, 'NyxInfinite.fbx'), arm, mesh)
    json.dump({'materials': material_table(mesh)}, open(os.path.join(out, 'NyxInfinite_Materials.json'), 'w'), indent=1); print('EXPORTED', tri_count([mesh]), [round(v, 2) for v in mesh.dimensions])
