# The Glowshroom look (level 2's prize for Nyx; P said yes Dec 27, 9:52 pm). Flex's half is only an idea until P says so.
# A look = new colours on the materials she already has (LOOK) + a few extra parts on the same bones. Her model, moves and saddle stay the same.
# Usage: python3 skin_glowshroom.py <folder>    writes NyxGlowshroom.fbx and FlexGlowshroom.fbx (only the extra parts, skinned to the same rigs) and Glowshroom_Look.json
# To pulse with the lullaby: move the glow of every material marked "pulse" with the music, 0.6 to 1.6 times.
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, rig_echo as E
from mathutils import Vector, Matrix
from rig_common import *
from rig_nyx_d import CT, TT, RT
CH = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../Assets/FlexNyx/Art/Characters/'); T = math.tau; V = Vector
# name: (colour, glow, alpha, metal, pulse)
NYX = {'violet': ('#6a3fe0', .06, 1, .2), 'dviolet': ('#33208f', .03, 1, .2), 'lilac': ('#2fc9c4', .35, 1, 0, 1), 'gold': ('#bfeee6', .05, 1, .35), 'glow': ('#ff7cc8', 1.5, 1, 0, 1), 'dark': ('#0d0a2c', 0, 1, 0), 'saddle': ('#4a2f7c', 0, 1, 0), 'saddle2': ('#7a58b4', 0, 1, 0), 'beetle': ('#c8fff4', .8, 1, 0, 1), 'vein': ('#9dfff0', .9, 1, 0, 1), 'tongue': ('#e0567a', 0, 1, 0),
       'wing0': ('#c9fff4', .5, .55, 0, 1), 'wing1': ('#86f3e6', .45, .5, 0, 1), 'wing2': ('#4fdce0', .42, .5, 0, 1), 'wing3': ('#6fa8ff', .42, .5, 0, 1), 'wing4': ('#b48cff', .45, .5, 0, 1), 'wing5': ('#ff8ad4', .55, .55, 0, 1)}
FLEX = {'green': ('#1fae92', .03, 1, .2), 'dgreen': ('#25318a', .02, 1, .2), 'gold': ('#bfeee6', .05, 1, .35), 'glow': ('#5ff5e6', 1.5, 1, 0, 1), 'suit': ('#120f34', 0, 1, 0), 'gun': ('#3a3672', 0, 1, .2), 'wing': ('#7df5e4', .6, 1, 0, 1), 'eye': ('#a8fff2', 1.6, 1, 0, 1), 'mark': ('#c8fff4', .8, 1, 0, 1)}
COL = {'cap0': '#1596b8', 'cap1': '#1cc4c4', 'cap2_': '#5fe6d6', 'dot': '#d9fff6', 'gill': '#8ffbe6', 'bead': '#f4fffc', 'frill': '#a9d8d2', 'stem': '#d8cdbf', 'thread': '#8ffbe6'}
GL = {'cap0': .22, 'cap1': .30, 'cap2_': .36, 'dot': .45, 'gill': .8, 'bead': 1.3, 'thread': .5, 'frill': .08}
def use(): E.PRE = 'Glowshroom_'; E.S = 1.0; E.MM.clear(); E.PARTS.clear(); E.COL.clear(); E.COL.update(COL); E.GLOW.clear(); E.GLOW.update(GL)
def cap(at, R, bone, up=(0, 0, 1), dots=True, stem=0.0, h=.74, seed=0, gills=True, n=20):
    """A mushroom cap on a bone; at = the middle of its underside."""
    q = V(up).normalized().to_track_quat('Z', 'Y').to_matrix().to_4x4(); k0 = len(E.PARTS); Z = lambda r, z: (V((0, 0, z * R)), r * R, r * R); y = (0, 1, 0)
    E.loft([Z(.985, -.02), Z(1.03, .05), Z(1.0, .20), Z(.90, .20 + .30 * h), Z(.72, .16 + .60 * h), Z(.48, .12 + .82 * h), Z(.22, .10 + .95 * h), Z(.02, .10 + h)], ('cap2_', 'cap1', 'cap0', 'cap1', 'cap1', 'cap2_', 'cap1'), bone, n=n, up=y)
    if gills:
        for i in range(n): a = i / n * T; d = V((math.cos(a), math.sin(a), 0)); E.loft([(d * R * .16 + V((0, 0, -.045 * R)), .012 * R, .05 * R), (d * R * .62 + V((0, 0, -.055 * R)), .026 * R, .065 * R), (d * R * .97 + V((0, 0, -.025 * R)), .018 * R, .03 * R)], 'gill', bone, n=4)
    if dots:
        for a, e, r in [(i / 6 * T + seed, .40, .15) for i in range(6)] + [(i / 4 * T + seed + .5, .90, .17) for i in range(4)] + [(seed, 1.45, .13)]: c = math.cos(e) ** .8 * .97; E.egg(V((math.cos(a) * R * c, math.sin(a) * R * c, R * (.12 + h * math.sin(e) * .94))), (r * R, r * R, r * R * .62), 'dot', bone, sub=1)
    if stem: E.loft([(V((0, 0, -stem)), R * .30, R * .30), (V((0, 0, -stem * .5)), R * .22, R * .22), (V((0, 0, .02 * R)), R * .30, R * .30)], 'stem', bone, n=7, up=y)
    for o, _ in E.PARTS[k0:]: o.data.transform(Matrix.Translation(V(at)) @ q)
    return Matrix.Translation(V(at)) @ q
def lamp(p, L, r, bone): p = V(p); E.loft([(p, .0035, .0035), (p - V((0, 0, L)), .003, .003)], 'thread', bone, n=4, up=(0, 1, 0)); E.egg(p - V((0, 0, L + r)), (r, r, r * 1.4), 'bead', bone, sub=1)
def tb(x): return 'tail%d' % (1 + sum(x < q for q in (-.55, -1.05, -1.55, -2.05)))
def nyx_parts():
    m = cap((.600, -.035, .372), .315, 'head', (-.16, -.24, 1), seed=.35)          # the hat, tilted; her feelers come out through the brim
    for a, L in ((-1.2, .075), (-1.75, .12), (-2.3, .07), (1.9, .06), (2.5, .10)): lamp(m @ V((math.cos(a) * .305, math.sin(a) * .305, 0)), L, .017, 'head')
    for k, (x, r, up_) in enumerate(((.415, .215, .10), (.375, .262, .03))):                                              # a frilly collar, like the skirt of the big mushroom
        n = 22
        for i in range(n):
            a = i / n * T; d = V((-.42, math.sin(a), math.cos(a))); c = V((x, 0, .075)); p = c + V((0, math.sin(a), math.cos(a))) * (r * .62); E.loft([(p, .028, .010), (p + d * .055, .036, .009), (p + d * .105, .022, .006), (p + d * .128, .004, .003)], ('frill', 'cap2_', 'gill') if i % 2 else ('cap1', 'cap2_', 'gill'), 'thorax', n=5, up=V((1, 0, 0)))
    for k in range(9):                                                                                                    # glowing spots down both sides of her tail
        t = .06 + .10 * k; c = CT(t); r = RT(t)
        for s in (-1, 1): E.egg(c + V((0, s * r * .98, r * .12)), (r * .30, r * .17, r * .30), 'dot', tb(c.x), sub=2); k % 2 and E.egg(c + V((.05, s * r * .86, r * .55)), (r * .15, r * .12, r * .15), 'gill', tb(c.x), sub=1)
    for t, r, y in ((.13, .072, .045), (.19, .048, -.055), (.36, .055, -.03), (.57, .048, .028), (.63, .034, -.03), (.80, .036, .012)): c = CT(t); cap(c + V((0, y, RT(t) * 1.10 + .075)), r, tb(c.x), (-.15, y * 4, 1), seed=t * 9, stem=.085, gills=False, n=12)          # and small ones growing on it
    for i, t in enumerate((.30, .42, .54, .66, .78, .90)): c = CT(t); lamp(c - V((0, 0, RT(t) * .85)), .09 + .06 * (i % 2), .020, tb(c.x))          # little lamps under it
def flex_parts():
    for s, sd in ((1, 'p'), (-1, 'n')):
        cap((s * .345, .0, 1.565), .165, 'upper_' + sd, (s * .55, .05, 1), seed=.4 * s, n=16, h=.62); cap((s * .20, .13, 1.66), .062, 'chest', (s * .3, .35, 1), seed=1, stem=.06, gills=False, n=12)
        for a, L in ((-1.0, .045), (-.3, .07), (.5, .05)): lamp((s * (.345 + math.cos(a) * .145), math.sin(a) * .15, 1.51), L, .012, 'upper_' + sd)
        for z, x in ((.42, .155), (.33, .165), (.24, .175)): E.egg((s * x, -.095, z), (.018, .010, .018), 'dot', 'shin_' + sd, sub=1)
    cap((0, .02, 1.955), .085, 'head', (0, .1, 1), seed=.2, gills=False, n=14, h=.8) if 0 else None
def load(who):
    b0 = set(bpy.data.objects); a0 = set(bpy.data.actions); bpy.ops.import_scene.fbx(filepath=CH + who + '.fbx'); new = set(bpy.data.objects) - b0; return [o for o in new if o.type == 'ARMATURE'][0], [o for o in new if o.type == 'MESH'][0], [a for a in bpy.data.actions if a not in a0]
def dress(who, arm):
    """The extra parts, on the bones of a loaded rig in its rest pose."""
    use(); (nyx_parts if who == 'Nyx' else flex_parts)(); inv = arm.matrix_world.inverted()
    for o, b in E.PARTS: skin(o, arm, rigid=b)
    m = join([o for o, _ in E.PARTS], who + 'Glowshroom')
    for p in m.data.polygons: p.use_smooth = False
    mw = m.matrix_world.copy(); bind(m, arm); m.matrix_parent_inverse = inv; return m
def colour(mesh, who):
    """For pictures: put the look on the materials."""
    L = NYX if who == 'Nyx' else FLEX; hx = lambda h: [((int(h[i:i + 2], 16) / 255) ** 2.2) for i in (1, 3, 5)] + [1]
    for m in mesh.data.materials:
        q = L.get(m.name.split('.')[0].replace(who + '_', '').replace('HD', '').strip('_')); b = m.node_tree.nodes.get('Principled BSDF')
        if q and b: b.inputs['Base Color'].default_value = hx(q[0]); b.inputs['Emission Color'].default_value = hx(q[0]); b.inputs['Emission Strength'].default_value = q[1]; b.inputs['Alpha'].default_value = q[2]; b.inputs['Metallic'].default_value = q[3]
if __name__ == '__main__':
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); J = {}
    for who, L in (('Nyx', NYX), ('Flex', FLEX)):
        bpy.ops.wm.read_factory_settings(use_empty=True); arm, mesh, acts = load(who); arm.animation_data_clear(); [bpy.data.actions.remove(a) for a in acts]; bpy.data.objects.remove(mesh)
        for pb in arm.pose.bones: pb.matrix_basis = Matrix()
        bpy.context.view_layer.update(); m = dress(who, arm); print(who, tri_count([m]), len(m.data.materials)); export_fbx(os.path.join(out, who + 'Glowshroom.fbx'), arm, m)
        J[who] = [{'material': who + '_' + n, 'color': q[0], 'glow': q[1], 'alpha': q[2], 'metal': q[3], 'pulse': len(q) > 4} for n, q in L.items()]
    J['parts'] = [{'material': 'Glowshroom_' + n, 'color': c, 'glow': GL.get(n, 0), 'pulse': n in GL} for n, c in COL.items()]; json.dump(J, open(os.path.join(out, 'Glowshroom_Look.json'), 'w'), indent=1)
