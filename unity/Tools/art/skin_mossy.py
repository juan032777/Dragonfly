# The Mossy look, level 1 (level looks: claude/level-2-final-plan.md). Nyx in leaves and flowers, Flex in bark and moss.
# Same way as skin_glowshroom.py: new colours on their own materials + a few extra parts on the same bones.
# Usage: python3 skin_mossy.py <folder>    writes NyxMossy.fbx, FlexMossy.fbx and Mossy_Look.json
import sys, os, math, json, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, rig_echo as E, skin_glowshroom as G
from mathutils import Vector, Matrix
from rig_common import *
from rig_nyx_d import CT, TT, RT
T = math.tau; V = Vector; tb = G.tb
G.NYX = NYX = {'violet': ('#7a4fd0', .03, 1, .15), 'dviolet': ('#5b3a26', 0, 1, 0), 'lilac': ('#f0dfae', .04, 1, 0), 'gold': ('#d9a53a', 0, 1, .5), 'glow': ('#ffb02e', 1.4, 1, 0, 1), 'dark': ('#2a1a12', 0, 1, 0), 'saddle': ('#5c8a34', 0, 1, 0), 'saddle2': ('#6b4629', 0, 1, 0), 'beetle': ('#ffe27a', .7, 1, 0, 1), 'vein': ('#ffd768', .45, 1, 0), 'tongue': ('#e0567a', 0, 1, 0),
       'wing0': ('#fff0a0', .32, .62, 0), 'wing1': ('#cfe86a', .28, .60, 0), 'wing2': ('#8fd850', .26, .60, 0), 'wing3': ('#5cc048', .26, .60, 0), 'wing4': ('#a8d040', .28, .60, 0), 'wing5': ('#ff9f3a', .38, .65, 0)}
G.FLEX = FLEX = {'green': ('#6f9c34', 0, 1, .05), 'dgreen': ('#5e3f26', 0, 1, 0), 'gold': ('#d09a42', 0, 1, .45), 'glow': ('#ffb02e', 1.4, 1, 0, 1), 'suit': ('#2b1c12', 0, 1, 0), 'gun': ('#7a5838', 0, 1, .05), 'wing': ('#a8e060', .3, 1, 0), 'eye': ('#ffd257', 1.6, 1, 0, 1), 'mark': ('#fff2b8', .6, 1, 0, 1)}
COL = {'l0': '#3f8a34', 'l1': '#5cae3c', 'l2': '#8fd04a', 'l3': '#c8e85e', 'm0': '#5b8a2e', 'm1': '#79ab38', 'm2': '#9cc84a', 'vine': '#4d7330', 'bark': '#7c5636', 'bark2': '#5a3b24', 'bark3': '#9a7048', 'fl': '#fffaf0', 'fl2': '#ffd9ea', 'yolk': '#ffc93a', 'ac': '#c98a3e', 'ac2': '#7a4f2a', 'amber': '#ffb02e'}
GL = {'fl': .22, 'fl2': .15, 'yolk': .5, 'amber': 1.3, 'l3': .08}
def use(): E.PRE = 'Mossy_'; E.S = 1.0; E.MM.clear(); E.PARTS.clear(); E.COL.clear(); E.COL.update(COL); E.GLOW.clear(); E.GLOW.update(GL)
G.use = use; R = random.Random(8)
def leaf(p, d, L, w, bone, up=(0, 0, 1), curl=.12, col=None):
    """A leaf from p along d, a little curled, two greens."""
    p, d, u = V(p), V(d).normalized(), V(up); s = d.cross(u).normalized(); u = s.cross(d); c = col or R.choice((('l1', 'l2'), ('l0', 'l1'), ('l2', 'l3'))); q = [p + d * L * t + u * L * curl * math.sin(t * 2.6) for t in (0, .18, .45, .72, 1)]
    E.loft([(q[0], w * .10, w * .06), (q[1], w * .36, w * .10), (q[2], w * .5, w * .11), (q[3], w * .34, w * .08), (q[4], w * .02, w * .02)], (c[0], c[1], c[0], c[1]), bone, n=6, up=u)
def moss(p, r, n, bone, sq=.6):
    for _ in range(n): a = R.random() * T; k = R.random() ** .5; E.egg(V(p) + V((math.cos(a) * r * k, math.sin(a) * r * k, R.uniform(-.1, .25) * r)), (r * R.uniform(.28, .48),) * 2 + (r * .42 * sq,), ('m0', 'm1', 'm2'), bone, sub=1, j=.3)
def flower(p, n_, r, bone, c='fl'):
    n_ = V(n_).normalized(); q = n_.to_track_quat('Z', 'Y').to_matrix()
    for i in range(5): a = i / 5 * T; E.egg(V(p) + q @ V((math.cos(a) * r * .62, math.sin(a) * r * .62, 0)), (r * .46, r * .34, r * .13), c, bone, rot=q @ Matrix.Rotation(a, 3, 'Z'), sub=1)
    E.egg(V(p) + n_ * r * .12, (r * .28,) * 3, 'yolk', bone, sub=1)
def acorn(p, r, bone, L=0.0):
    p = V(p); L and E.loft([(p, r * .13, r * .13), (p - V((0, 0, L)), r * .11, r * .11)], 'vine', bone, n=4, up=(0, 1, 0)); c = p - V((0, 0, L + r * .5)); up = (0, 1, 0)
    E.loft([(c + V((0, 0, r * .3)), r * .82, r * .82), (c - V((0, 0, r * .5)), r * .78, r * .78), (c - V((0, 0, r * 1.2)), r * .42, r * .42), (c - V((0, 0, r * 1.6)), r * .04, r * .04)], 'ac', bone, n=8, up=up); E.loft([(c + V((0, 0, r * .85)), r * .2, r * .2), (c + V((0, 0, r * .62)), r * .78, r * .78), (c + V((0, 0, r * .15)), r, r), (c + V((0, 0, r * .05)), r * .8, r * .8)], ('ac2', 'bark'), bone, n=8, up=up)
def nyx_parts():
    c = V((.575, 0, .368))                                                                              # a crown of leaves and flowers, sitting back on her head
    at = lambda a, r=1.0, z=0.0: c + V((math.cos(a) * .215 * r - z * .25, math.sin(a) * .235 * r, z + math.cos(a) * -.035)); E.loft([(at(i / 18 * T), .024, .024) for i in range(19)], ('vine', 'bark'), 'head', n=6)
    for i in range(20): a = i / 20 * T; o = V((math.cos(a), math.sin(a), 0)); leaf(at(a), o * .75 + V((-.35, 0, .55 + .30 * (i % 2))), .17 + .05 * (i % 3), .10, 'head', up=V((0, 0, 1)) - o * .3)
    for a, r, k in ((.0, .062, 'fl'), (.62, .05, 'fl2'), (-.62, .05, 'fl2'), (1.35, .056, 'fl'), (-1.35, .056, 'fl'), (2.3, .05, 'fl2'), (-2.3, .05, 'fl2')): o = V((math.cos(a), math.sin(a), .55)); flower(at(a, 1.16, .045), o, r, 'head', k)
    for s in (-1, 1):                                                                                   # two ferns sweeping back
        b0 = V((.47, .11 * s, .43)); P = [b0 + V((-.44 * t, .10 * s * t, .30 * t - .20 * t * t)) for t in (0, .2, .4, .6, .8, 1)]; E.loft([(p, .010 * (1 - .15 * i), .010 * (1 - .15 * i)) for i, p in enumerate(P)], 'vine', 'head', n=5)
        for i in range(1, 6):
            for k in (-1, 1): leaf(P[i], V((-.55, .15 * s + k * .8, .15)), .125 - .013 * i, .055, 'head', col=('l1', 'l2'))
    for x, r0, n, L in ((.405, .150, 13, .20), (.350, .185, 13, .24)):                                  # a leaf collar
        for i in range(n): a = (i + .5 * (x < .4)) / n * T; o = V((0, math.sin(a), math.cos(a))); leaf(V((x, 0, .06)) + o * r0, o * .75 + V((-.85, 0, 0)), L, .115, 'thorax', up=o)
    N = 60; pt = lambda k: (lambda t, a: CT(t) + V((0, math.sin(a), math.cos(a))) * RT(t) * 1.16)(.04 + .90 * k / N, k / N * T * 4.25)          # a vine round her tail
    for j in range(0, N, 5): ks = range(j, min(N, j + 5) + 1); E.loft([(pt(k), .017 - .008 * k / N, .017 - .008 * k / N) for k in ks], 'vine', tb(pt(j + 2).x), n=5)
    for k in range(3, N, 4): p = pt(k); o = (p - CT(.04 + .90 * k / N)).normalized(); leaf(p, o * .8 + V((-.6, .35 * (-1) ** k, 0)), .125 - .06 * k / N, .075 - .03 * k / N, tb(p.x), up=o)
    for k, r in ((8, .046), (21, .042), (34, .036), (47, .030)): p = pt(k); o = (p - CT(.04 + .90 * k / N)).normalized(); flower(p + o * .03, o, r, tb(p.x), 'fl' if k % 2 else 'fl2')
    for i, t in enumerate((.16, .30, .46, .62, .78)): p = CT(t); acorn(p - V((0, 0, RT(t) * .9)), .034 - .003 * i, tb(p.x), .055 + .05 * (i % 2))
    e = CT(1.0); tv = TT(1.0)
    for i in range(6): a = i / 6 * T; o = V((0, math.sin(a), math.cos(a))); leaf(e + o * .03, tv * .9 + o * .55, .19, .075, 'tail5', up=o, col=('l2', 'l3'))
    for x, y, r in ((-.06, .12, .06), (-.06, -.12, .06), (.10, .17, .05), (.10, -.17, .05)): moss((x, y, .275), r, 5, 'thorax')
def flex_parts():
    for s, sd in ((1, 'p'), (-1, 'n')):
        u = 'upper_' + sd; moss((s * .355, .0, 1.625), .125, 15, u, .9)                                  # shoulders: moss with leaves hanging over the edge
        for i, a in enumerate((-1.25, -.65, 0, .65, 1.25)): o = V((s * math.cos(a), math.sin(a), 0)); leaf(V((s * .345, 0, 1.585)) + o * .10, o * .85 + V((0, 0, -.62)), .20, .115, u, up=o * .5 + V((0, 0, 1)))
        flower((s * .40, -.085, 1.665), (s * .4, -.8, .6), .038, u, 'fl' if s > 0 else 'fl2')
        for k in range(3): leaf((s * (.118 + .012 * k), .015 + .035 * k, 1.80 + .045 * k), (s * .50, .55, .85 - .28 * k), .19 - .02 * k, .085, 'head', up=(s, -.3, .2), col=('l1', 'l2') if k % 2 else ('l2', 'l3'))          # laurel leaves on the helmet
        for z, r in ((1.17, .074), (1.10, .070), (1.03, .066)): E.loft([(V((s * .365, -.005 - (1.17 - z) * .3, z)) + V((math.cos(a) * r, math.sin(a) * r, .035 * math.sin(a * .5))), .011, .011) for a in [i / 9 * T for i in range(10)]], 'vine', 'fore_' + sd, n=5)          # vine round the forearms
        leaf((s * .43, -.03, 1.12), (s * .7, -.5, .6), .10, .055, 'fore_' + sd); leaf((s * .42, -.06, 1.04), (s * .7, -.6, .2), .09, .05, 'fore_' + sd)
        for i, (dx, z0, z1) in enumerate(((-.045, .46, .20), (.0, .50, .16), (.045, .45, .22))): E.loft([(V((s * .165 + dx, -.098, z0)), .020, .010), (V((s * .17 + dx, -.112, (z0 + z1) / 2)), .026, .016), (V((s * .18 + dx, -.100, z1)), .018, .010)], ('bark3', 'bark') if i % 2 else ('bark', 'bark2'), 'shin_' + sd, n=5, up=(0, 1, 0))          # strips of bark on the shins
        moss((s * .15, -.085, .57), .058, 7, 'shin_' + sd); moss((s * .19, -.10, .115), .05, 5, 'foot_' + sd)
    for i in range(13): a = i / 13 * T; o = V((math.sin(a), -math.cos(a), 0)); leaf(V((o.x * .165, o.y * .135, 1.035)), o * .42 + V((0, 0, -1)), .24 + .04 * (i % 2), .115, 'hips', up=o)          # a skirt of leaves on the belt
    moss((0, -.02, 1.57), .12, 12, 'chest'); acorn((0, -.262, 1.375), .030, 'chest', .02)
G.nyx_parts, G.flex_parts = nyx_parts, flex_parts
if __name__ == '__main__':
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); J = {}
    for who, L in (('Nyx', NYX), ('Flex', FLEX)):
        bpy.ops.wm.read_factory_settings(use_empty=True); arm, mesh, acts = G.load(who); arm.animation_data_clear(); [bpy.data.actions.remove(a) for a in acts]; bpy.data.objects.remove(mesh)
        for pb in arm.pose.bones: pb.matrix_basis = Matrix()
        bpy.context.view_layer.update(); m = G.dress(who, arm); m.name = m.data.name = who + 'Mossy'; print(who, tri_count([m]), len(m.data.materials)); export_fbx(os.path.join(out, who + 'Mossy.fbx'), arm, m)
        J[who] = [{'material': who + '_' + n, 'color': q[0], 'glow': q[1], 'alpha': q[2], 'metal': q[3], 'pulse': len(q) > 4} for n, q in L.items()]
    J['parts'] = [{'material': 'Mossy_' + n, 'color': c, 'glow': GL.get(n, 0), 'pulse': n == 'amber'} for n, c in COL.items()]; json.dump(J, open(os.path.join(out, 'Mossy_Look.json'), 'w'), indent=1)
