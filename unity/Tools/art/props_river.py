# River Rapids (Earth 3D, open air) props. One FBX per prop plus EnvMaterials.json.
# Blender +Y faces the camera (Unity -Z); Blender Z is up. Usage: python3 props_river.py <out folder>
import sys, os, math, random, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector
from kit import reset
import props_earth as E

P = {
    'fish': '#e07a3a', 'fishlt': '#ffd0a0', 'fishdk': '#8a3a10', 'eye': '#ffffff', 'pupil': '#101010',
    'bark': '#6a4020', 'barklt': '#c08a50', 'leaf': '#3a9a2a', 'leaflt': '#8ad860', 'vine': '#2a6e1e',
    'stone': '#7a848e', 'stonelt': '#a8b0b8', 'moss': '#5aa046', 'log': '#7a4a24', 'logend': '#c8945a',
}
E.P.update(P)
M = E.M
blob, cyl, boxm, torus_m, R = E.blob, E.cyl, E.boxm, E.torus_m, E.R

def fish(seed=1):
    # Leaping river fish, about 1 long along X (head toward +X), belly down.
    blob('body', (0, 0, 0), (0.42, 0.13, 0.2), M('fish', rough=0.35), seed, rough=0.02, sub=2)
    blob('belly', (0.02, 0, -0.07), (0.34, 0.11, 0.1), M('fishlt'), seed + 1, rough=0.02, sub=2)
    blob('tail', (-0.5, 0, 0), (0.12, 0.03, 0.2), M('fishdk'), seed + 2, rough=0.05, sub=1)
    blob('fin', (0.0, 0, 0.2), (0.14, 0.02, 0.1), M('fishdk'), seed + 3, rough=0.05, sub=1)
    for sy in (-1, 1):
        blob('eye', (0.28, 0.1 * sy, 0.05), (0.05, 0.03, 0.05), M('eye', rough=0.2), seed, rough=0.0, sub=1)
        blob('pupil', (0.3, 0.12 * sy, 0.05), (0.025, 0.015, 0.03), M('pupil'), seed, rough=0.0, sub=1)

def leafy_branch(seed=2):
    # A branch hanging across the river: along X (-0.5..0.5), leaf clumps under it and dangling vines. About 1 thick.
    rnd = random.Random(seed)
    cyl('limb', (-0.5, 0, 0), 0.32, 0.26, 1.0, M('bark', rough=0.85), segs=8, rot=R(90, 'Y'), seed=seed, rough=0.03)
    for k in range(7):
        x = -0.42 + k * 0.14
        blob('leaves', (x, rnd.uniform(-0.2, 0.2), -0.35), (0.09, 0.6, 0.45), M('leaf' if k % 2 else 'leaflt'), seed + k, rough=0.25, sub=1)
    for k in range(9):
        x = rnd.uniform(-0.45, 0.45)
        cyl('vine', (x, 0.1, -1.6), 0.012, 0.012, 1.4, M('vine'), segs=4)

def lintel(seed=3):
    # Rock ledge the waterfall pours from: along X (-0.5..0.5), about 1 tall, mossy on top.
    rnd = random.Random(seed)
    for k in range(8):
        x = -0.45 + k * 0.13
        blob('stone', (x, 0, 0.5), (0.1, 0.5, 0.5), M('stonelt' if k % 2 else 'stone', rough=0.9), seed + k, rough=0.15, sub=1)
        blob('moss', (x, 0, 0.98), (0.09, 0.45, 0.1), M('moss'), seed + 20 + k, rough=0.3, sub=1)

def river_log(seed=4):
    # Floating log across the river: along X (-0.5..0.5), about 1 thick, bark ends showing rings.
    cyl('log', (-0.5, 0, 0), 0.45, 0.45, 1.0, M('log', rough=0.85), segs=12, rot=R(90, 'Y'), seed=seed, rough=0.02)
    for sx in (-1, 1):
        cyl('end', (0.5 * sx - (0.02 if sx > 0 else 0.0), 0, 0), 0.4, 0.4, 0.02, M('logend'), segs=12, rot=R(90, 'Y'))
    rnd = random.Random(seed)
    for k in range(5):
        blob('moss', (rnd.uniform(-0.4, 0.4), 0, 0.42), (0.08, 0.3, 0.06), M('moss'), seed + k, rough=0.3, sub=1)

PROPS = {'Fish': fish, 'LeafyBranch': leafy_branch, 'Lintel': lintel, 'RiverLog': river_log}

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
