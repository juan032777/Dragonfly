# Giant Tree Climb (Earth 3D, spiral up the trunk) props. One FBX per prop plus EnvMaterials.json.
# Blender +Y faces the camera (Unity -Z); Blender Z is up. Usage: python3 props_climb.py <out folder>
import sys, os, math, random, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector
from kit import reset
import props_earth as E

P = {
    'bark': '#6a4020', 'barklt': '#b07a44', 'barkdk': '#2a1406', 'leaf': '#3a9a2a', 'leaflt': '#b0f088', 'leafdk': '#0c3a08',
    'silk': '#ebf0ff', 'spider': '#303030', 'spidereye': '#ff4040',
    'twig': '#8a6030', 'twigdk': '#4a2c10', 'egg': '#f0e8d8', 'nestglow': '#ffd080', 'feather': '#c8a070',
}
E.P.update(P)
M = E.M
blob, cyl, boxm, torus_m, R = E.blob, E.cyl, E.boxm, E.torus_m, E.R

def climb_branch(seed=1, small=False):
    # A branch growing out from the trunk along +X (0 at the bark, 1 at the tip), about 0.1 thick at the base, leafy near the end.
    cyl('limb', (0, 0, 0), 0.1, 0.05, 1.0, M('bark', rough=0.85), segs=8, rot=R(90, 'Y'), seed=seed, rough=0.02)
    blob('tipcut', (1.0, 0, 0), (0.02, 0.05, 0.05), M('barkdk'), seed, rough=0.02, sub=1)
    rnd = random.Random(seed)
    if not small:
        for k in range(6):
            x = 0.5 + k * 0.09
            blob('leaves', (x, rnd.uniform(-0.12, 0.12), (0.12 if k % 2 else -0.06)), (0.11, 0.14, 0.1), M(['leaf', 'leaflt', 'leaf', 'leafdk'][k % 4]), seed + k, rough=0.2, sub=1)
        cyl('twig', (0.6, 0, 0.02), 0.02, 0.01, 0.25, M('bark'), segs=5, rot=R(40, 'Y'))

def web(seed=2):
    # Spider web across a square about 1 x 1 in the X-Z plane (faces the camera), spider near the middle.
    pts = [(-0.5, -0.5), (0.5, -0.5), (0.5, 0.5), (-0.5, 0.5)]
    for k in range(12):
        a = k / 12 * 2 * math.pi
        cyl('spoke', (0, 0, 0), 0.006, 0.006, 0.62, M('silk', emit='#ffffff', emit_str=0.3), segs=4, rot=R(math.degrees(a), 'Y'))
    for ring in range(1, 5):
        r = ring * 0.13
        torus_m('ring', Vector((0, 0, 0)), r, 0.005, M('silk', emit='#ffffff', emit_str=0.3), maj=14, mnr=3, rot=R(90, 'X'))
    blob('spider', (0.04, 0.03, 0.06), (0.06, 0.05, 0.07), M('spider'), seed, rough=0.05, sub=2)
    for sx in (-1, 1):
        blob('eye', (0.04 + 0.02 * sx, 0.08, 0.1), (0.012, 0.008, 0.012), M('spidereye', emit=P['spidereye'], emit_str=1.5), seed, rough=0.0, sub=1)
        for k in range(4):
            cyl('leg', (0.04, 0.03, 0.06), 0.006, 0.004, 0.12, M('spider'), segs=4, rot=R(sx * (30 + k * 30), 'Y'))

def owl_nest(seed=3):
    # The Great Owl's nest on top of the tree: a wide bowl of twigs (about 2 wide), glowing eggs and feathers.
    rnd = random.Random(seed)
    for k in range(70):
        a = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(0.7, 1.0); z = rnd.uniform(0.0, 0.35)
        L = rnd.uniform(0.4, 0.8)
        cyl('twig', (math.cos(a) * r, math.sin(a) * r, z), 0.025, 0.02, L, M('twig' if k % 2 else 'twigdk', rough=0.9), segs=4, rot=R(rnd.uniform(60, 120), 'Y') @ R(math.degrees(a) + 90, 'Z') if False else R(math.degrees(a) + rnd.uniform(60, 120), 'Z') @ R(85, 'Y'))
    blob('bowl', (0, 0, 0.12), (0.9, 0.9, 0.16), M('twigdk', rough=0.9), seed, rough=0.2, sub=2)
    for k in range(3):
        a = k * 2.1
        blob('egg', (math.cos(a) * 0.25, math.sin(a) * 0.25, 0.32), (0.13, 0.13, 0.17), M('egg', emit=P['nestglow'], emit_str=0.6, rough=0.4), seed + k, rough=0.0, sub=2)
    for k in range(6):
        a = rnd.uniform(0, 6.28)
        blob('feather', (math.cos(a) * 0.85, math.sin(a) * 0.85, 0.38), (0.18, 0.05, 0.02), M('feather'), seed + 10 + k, rough=0.05, sub=1)

PROPS = {'ClimbBranch': climb_branch, 'ClimbBranchSmall': lambda: climb_branch(7, True), 'Web': web, 'OwlNest': owl_nest}

if __name__ == '__main__':
    out = sys.argv[-1]
    os.makedirs(out, exist_ok=True)
    table, report = {}, {}
    def srgb(c): return [round((12.92 * v if v <= 0.0031308 else 1.055 * v ** (1 / 2.4) - 0.055), 4) for v in c[:3]]
    for name, build in PROPS.items():
        reset(); E.MATS.clear()
        build()
        report[name] = E.join_export(name, out)
        for m in bpy.data.materials:
            if not m.name.startswith('Env_') or m.name in table: continue
            b = m.node_tree.nodes['Principled BSDF']; g = lambda k: b.inputs[k].default_value
            table[m.name] = {'name': m.name, 'color': srgb(g('Base Color')), 'metallic': round(g('Metallic'), 3),
                             'smoothness': round(min(0.95, (1 - g('Roughness')) * 0.6), 3), 'emission': srgb(g('Emission Color')),
                             'emissionStrength': round(g('Emission Strength'), 3), 'alpha': round(g('Alpha'), 3)}
    with open(os.path.join(out, 'EnvMaterials.json'), 'w') as f:
        json.dump({'materials': list(table.values())}, f, indent=1)
    print('PROPS', json.dumps(report))
