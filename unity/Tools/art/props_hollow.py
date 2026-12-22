# Hollow Tree Run (Earth 3D tunnel) props. One FBX per prop plus EnvMaterials.json.
# Blender +Y faces the camera (Unity -Z, back up the tunnel); Blender Z is up. Usage: python3 props_hollow.py <out folder>
import sys, os, math, random, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector
from kit import reset
import props_earth as E

P = {
    'bark': '#5e3a1e', 'barkdk': '#2e1a0c', 'barklt': '#8a5a30', 'moss': '#46742e', 'mosslt': '#6aa040',
    'ringgold': '#ffd24a', 'ringleaf': '#7dff5a', 'chestwood': '#a06a2a', 'chestlid': '#c88a3a', 'chestgold': '#ffe080', 'gem': '#60f0ff',
    'thorn': '#3a2a3a', 'thornspike': '#8a6a8a', 'thorneye': '#ff5070', 'wallseam': '#ffe8a0',
    'shroomstem': '#d8d0c0', 'shroomcap': '#b080ff', 'shroomcap2': '#7dff9a', 'glowspot': '#ffffff',
}
E.P.update(P)
M = E.M
blob, cyl, boxm, torus_m, R = E.blob, E.cyl, E.boxm, E.torus_m, E.R

def root(seed=1):
    # A gnarled root crossing the tunnel: along X, 1 long (-0.5..0.5), about 1 thick (scaled thin in Unity).
    rnd = random.Random(seed)
    cyl('core', (-0.5, 0, 0), 0.42, 0.38, 1.0, M('bark', rough=0.9), segs=10, rot=R(90, 'Y'), seed=seed, rough=0.04)
    for k in range(7):
        x = -0.45 + k * 0.15
        blob('knot', (x, rnd.uniform(-0.25, 0.25), rnd.uniform(0.15, 0.35)), (0.07, 0.22, 0.2), M('barkdk'), seed + 20 + k, rough=0.2, sub=1)
        if rnd.random() < 0.6:
            blob('moss', (x + rnd.uniform(-0.03, 0.03), 0.1, 0.38), (0.08, 0.3, 0.1), M('moss', rough=0.95), seed + 40 + k, rough=0.3, sub=1)

def gold_ring(seed=2):
    # The ring to fly through: radius 1 in the X-Z plane (faces the camera), a glowing gold vine with leaves.
    torus_m('ring', Vector((0, 0, 0)), 1.0, 0.07, M('ringgold', emit=P['ringgold'], emit_str=1.4, rough=0.3), maj=40, mnr=8, rot=R(90, 'X'))
    for k in range(10):
        a = k / 10 * 2 * math.pi
        x, z = math.cos(a), math.sin(a)
        blob('leaf', (x * 1.05, 0.05, z * 1.05), (0.12, 0.03, 0.07), M('ringleaf', emit=P['ringleaf'], emit_str=0.8), seed + k, rough=0.05, sub=1)

def chest(seed=3):
    # Secret-path treasure chest, about 1 wide, sitting on its origin.
    boxm('base', (0, 0, 0.3), (1.0, 0.65, 0.6), M('chestwood', rough=0.7))
    cyl('lid', (-0.5, 0, 0.6), 0.33, 0.33, 1.0, M('chestlid', rough=0.6), segs=12, rot=R(90, 'Y'))
    for x in (-0.42, 0, 0.42):
        boxm('band', (x, 0, 0.55), (0.07, 0.69, 0.75), M('chestgold', emit=P['chestgold'], emit_str=0.4, metal=0.8, rough=0.3))
    boxm('lock', (0, 0.34, 0.55), (0.16, 0.06, 0.2), M('chestgold', emit=P['chestgold'], emit_str=0.4, metal=0.8, rough=0.3))
    blob('gem', (0, 0.38, 0.55), (0.05, 0.03, 0.05), M('gem', emit=P['gem'], emit_str=2.0), seed, rough=0.0, sub=1)

def thorn_ball(seed=4):
    # Bad-path hazard: a dark spiky seed pod, radius about 0.5, with a glaring red eye-spot.
    blob('core', (0, 0, 0), (0.3, 0.3, 0.3), M('thorn', rough=0.8), seed, rough=0.08, sub=2)
    for k in range(18):
        u = (k + 0.5) / 18; th = math.acos(1 - 2 * u); ph = k * 2.399
        d = Vector((math.sin(th) * math.cos(ph), math.sin(th) * math.sin(ph), math.cos(th)))
        rot = d.to_track_quat('Z', 'Y').to_matrix().to_4x4()
        cyl('spike', tuple(d * 0.25), 0.06, 0.0, 0.28, M('thornspike'), segs=5, rot=rot)
    blob('eye', (0, 0.28, 0.04), (0.08, 0.04, 0.06), M('thorneye', emit=P['thorneye'], emit_str=2.0), seed + 1, rough=0.0, sub=1)

def fork_wall(seed=5):
    # The divider where the tunnel splits (unit box: x -0.5..0.5, y -0.5..0.5, z 0..1), bark with a glowing seam.
    boxm('slab', (0, 0, 0.5), (1.0, 1.0, 1.0), M('bark', rough=0.9))
    rnd = random.Random(seed)
    for k in range(10):
        boxm('ridge', (rnd.uniform(-0.45, 0.45), rnd.uniform(-0.5, 0.5), 0.5), (0.04, 0.03, 1.0), M('barkdk'))
    boxm('seamF', (0, 0.505, 0.5), (0.04, 0.01, 0.96), M('wallseam', emit=P['wallseam'], emit_str=1.5))
    for k in range(6):
        blob('moss', (rnd.uniform(-0.4, 0.4), 0.5, rnd.uniform(0.1, 0.9)), (0.1, 0.04, 0.08), M('moss'), seed + k, rough=0.3, sub=1)

def wall_shroom(seed=6, cap='shroomcap'):
    # Glowing mushrooms growing out of the tunnel wall (grows along +Z from the wall).
    rnd = random.Random(seed)
    for k in range(4):
        x, y = rnd.uniform(-0.25, 0.25), rnd.uniform(-0.25, 0.25); h = rnd.uniform(0.25, 0.6)
        cyl('stem', (x, y, 0), 0.04, 0.035, h, M('shroomstem'), segs=6)
        blob('cap', (x, y, h), (0.14, 0.14, 0.07), M(cap, emit=P[cap], emit_str=1.3), seed + k, rough=0.05, sub=1)

PROPS = {'Root': root, 'GoldRing': gold_ring, 'Chest': chest, 'ThornBall': thorn_ball, 'ForkWall': fork_wall,
         'WallShroom': wall_shroom, 'WallShroomGreen': lambda: wall_shroom(16, 'shroomcap2')}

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
