# Fire Realm props (World 2). One FBX per prop plus EnvMaterials.json. Usage: python3 props_fire.py <out folder>
# Blender +Y faces the camera; Blender +X becomes screen-left in Unity (things that fly at Nyx face +X).
import sys, os, math, random, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
from kit import reset
import props_earth as E

P = {
    'basalt': '#2a1a18', 'basaltdk': '#140a0a', 'basaltlt': '#4a2e26', 'lava': '#ff5a10', 'lavahot': '#ffc040',
    'ash': '#3a3030', 'batwing': '#3a1410', 'batbody': '#5a2016', 'ember': '#ffb030', 'wisp': '#ff8a20',
    'wispcore': '#fff0a0', 'crust': '#3a1a10', 'dragon': '#b8281a', 'dragondk': '#6a1008', 'dragonbelly': '#f0a040',
    'horn': '#f0e0c0', 'eye': '#ffe040', 'pupil': '#1a0804',
    'cavebasalt': '#1e0a1a', 'cavebasaltlt': '#341428', 'charred': '#24140e',
}
E.P.update(P)
M = E.M
blob, cyl, boxm, R = E.blob, E.cyl, E.boxm, E.R

def lava_m(hot=False, s=3.0):
    return M('lavahot' if hot else 'lava', emit=P['lavahot' if hot else 'lava'], emit_str=s, rough=0.4)

def lava_spire(seed=1):
    # Obstacle column, z 0..1, about 1 wide: stacked basalt boulders, glowing seams and a molten crown.
    rnd = random.Random(seed)
    n = 9
    for k in range(n):
        t = (k + 0.5) / n
        w = 0.52 - 0.12 * t + (rnd.random() - 0.5) * 0.06
        blob('rock', ((rnd.random() - 0.5) * 0.12, (rnd.random() - 0.5) * 0.06, t), (w, 0.42, 0.11), M('basalt' if k % 2 else 'basaltdk', rough=0.95), seed + k, rough=0.35, sub=2)
    # A solid core so no gaps show between the boulders.
    cyl('core', (0, 0, 0), 0.42, 0.32, 1.0, M('basaltdk', rough=0.95), segs=10, seed=seed, rough=0.05)
    for k in range(5):
        x = (rnd.random() - 0.5) * 0.7
        o = blob('seam', (0, 0, 0), (0.03, 0.02, 0.12 + rnd.random() * 0.1), lava_m(), seed + 20 + k, rough=0.1, sub=1)
        o.location = (x, 0.43, 0.15 + rnd.random() * 0.7); o.rotation_euler = (0, rnd.random() - 0.5, 0)
    blob('crown', (0, 0, 0.97), (0.42, 0.36, 0.08), lava_m(True, 4.0), seed + 40, rough=0.2, sub=2)
    blob('crust', (0.15, 0.1, 1.0), (0.18, 0.16, 0.05), M('basaltdk'), seed + 41, rough=0.3, sub=1)

def volcano(seed=2):
    # Backdrop volcano: 1 tall, base radius 1, glowing crater and lava streaks down the face.
    cyl('cone', (0, 0, 0), 1.0, 0.22, 0.92, M('basaltdk', rough=0.95), segs=14, seed=seed, rough=0.04)
    cyl('lip', (0, 0, 0.9), 0.24, 0.2, 0.06, M('basalt'), segs=14)
    blob('crater', (0, 0, 0.95), (0.18, 0.18, 0.04), lava_m(True, 5.0), seed, rough=0.1, sub=2)
    rnd = random.Random(seed)
    for k in range(4):
        a = -0.6 + k * 0.4
        for j in range(8):
            f = j / 8
            o = blob('flow', (0, 0, 0), (0.035 * (1 - f * 0.5), 0.02, 0.075), lava_m(f < 0.3, 3.0 - f * 2), seed + k * 9 + j, rough=0.1, sub=1)
            z = 0.92 - f * 0.85
            rs = 1.0 - z / 0.92 * 0.78 + 0.01   # on the cone's surface, on the side facing the camera
            o.location = (math.sin(a) * rs, math.cos(a) * rs, z)

def ember_bat(seed=3):
    # Fire bat facing the camera, wings out along X, about 1 wide.
    blob('body', (0, 0, 0), (0.16, 0.14, 0.15), M('batbody', rough=0.8), seed, rough=0.05, sub=2)
    blob('head', (0, 0.04, 0.14), (0.11, 0.1, 0.09), M('batbody'), seed + 1, rough=0.05, sub=2)
    for sx in (-1, 1):
        blob('eye', (sx * 0.045, 0.12, 0.16), (0.025, 0.015, 0.022), M('ember', emit=P['ember'], emit_str=4.0), seed, rough=0, sub=1)
        cyl('ear', (sx * 0.06, 0.03, 0.2), 0.03, 0.0, 0.1, M('batwing'), segs=4, rot=R(sx * -20, 'Y'))
        for k in range(3):
            o = blob('wing', (0, 0, 0), (0.16, 0.012, 0.09 - k * 0.015), M('batwing', rough=0.7), seed + 5 + k, rough=0.05, sub=1)
            o.location = (sx * (0.2 + k * 0.1), 0, 0.03 - k * 0.04); o.rotation_euler = (0, sx * math.radians(18 + k * 14), 0)
        blob('rim', (sx * 0.42, 0.01, -0.02), (0.08, 0.01, 0.02), M('ember', emit=P['lava'], emit_str=2.5), seed, rough=0, sub=1)

def fire_wisp(seed=4):
    # A living flame: hot core, flickering tongues rising off the top, two dark eyes. About 0.8 tall.
    blob('core', (0, 0, 0), (0.2, 0.2, 0.2), M('wispcore', emit=P['wispcore'], emit_str=5.0), seed, rough=0.05, sub=2)
    blob('flame', (0, 0, 0.06), (0.27, 0.24, 0.3), M('wisp', emit=P['wisp'], emit_str=3.0, alpha=0.85), seed + 1, rough=0.15, sub=2)
    for k in range(5):
        a = k / 5 * 2 * math.pi
        cyl('tongue', (math.cos(a) * 0.1, math.sin(a) * 0.08, 0.18), 0.07, 0.0, 0.22 + (k % 2) * 0.1, M('lava', emit=P['lava'], emit_str=3.0), segs=5, rot=R(math.degrees(math.cos(a)) * 0.3, 'Y'))
    for sx in (-1, 1):
        blob('eye', (sx * 0.08, 0.26, 0.04), (0.045, 0.02, 0.065), M('pupil'), seed, rough=0, sub=1)

def magmite(seed=5):
    # Lava blob that leaps out of the magma: molten body with a cracked crust and glowing eyes. About 1 wide.
    blob('body', (0, 0, 0), (0.42, 0.38, 0.36), lava_m(False, 2.2), seed, rough=0.12, sub=2)
    rnd = random.Random(seed)
    for k in range(7):
        a = k / 7 * 2 * math.pi + rnd.random() * 0.4
        o = blob('plate', (0, 0, 0), (0.16, 0.12, 0.05), M('crust', rough=0.95), seed + k, rough=0.2, sub=1)
        o.location = (math.cos(a) * 0.3, math.sin(a) * 0.26, 0.18 + (k % 3) * 0.05); o.rotation_euler = (math.radians(30), 0, a)
    for sx in (-1, 1):
        blob('eye', (sx * 0.12, 0.33, 0.08), (0.07, 0.03, 0.06), M('wispcore', emit=P['wispcore'], emit_str=5.0), seed, rough=0, sub=1)
        blob('pupil', (sx * 0.12, 0.36, 0.08), (0.03, 0.015, 0.035), M('pupil'), seed, rough=0, sub=1)

def baby_dragon(seed=6):
    # Side-on little dragon flying toward screen-left (+X): body, neck, head with horns, wings, tail. About 1.2 long.
    blob('body', (0, 0, 0), (0.28, 0.17, 0.16), M('dragon', rough=0.5), seed, rough=0.05, sub=2)
    blob('belly', (0.02, 0, -0.07), (0.22, 0.13, 0.08), M('dragonbelly', rough=0.6), seed + 1, rough=0.03, sub=2)
    blob('neck', (0.27, 0, 0.1), (0.12, 0.09, 0.1), M('dragon'), seed + 2, rough=0.04, sub=2)
    blob('head', (0.4, 0, 0.17), (0.14, 0.1, 0.09), M('dragon'), seed + 3, rough=0.04, sub=2)
    blob('snout', (0.52, 0, 0.14), (0.07, 0.07, 0.055), M('dragon'), seed + 4, rough=0.03, sub=2)
    for sy in (-1, 1):
        cyl('horn', (0.36, sy * 0.05, 0.24), 0.025, 0.0, 0.12, M('horn'), segs=5, rot=R(-55, 'Y'))
        blob('eye', (0.46, sy * 0.075, 0.2), (0.025, 0.02, 0.025), M('eye', emit=P['eye'], emit_str=2.5), seed, rough=0, sub=1)
    for k in range(6):
        f = k / 6
        blob('tail', (-0.3 - f * 0.45, 0, 0.02 + math.sin(f * 3) * 0.06), (0.1 * (1 - f * 0.7), 0.07 * (1 - f * 0.6), 0.07 * (1 - f * 0.6)), M('dragon' if k % 2 else 'dragondk'), seed + 10 + k, rough=0.03, sub=1)
    cyl('tailtip', (-0.78, 0, 0.04), 0.05, 0.0, 0.1, M('dragondk'), segs=4, rot=R(-90, 'Y'))
    for sy in (-1, 1):
        o = blob('wing', (0, 0, 0), (0.24, 0.015, 0.16), M('dragondk', rough=0.6), seed + 20, rough=0.05, sub=1)
        o.location = (-0.02, sy * 0.16, 0.22); o.rotation_euler = (math.radians(sy * 25), math.radians(-15), 0)
    for k in range(4):
        cyl('spine', (0.2 - k * 0.14, 0, 0.14), 0.03, 0.0, 0.08, M('horn'), segs=4)

def flame_vent(seed=7):
    # The nozzle a flame jet bursts from: a cracked basalt cone with a glowing throat. About 1 wide, 0.5 tall.
    cyl('cone', (0, 0, 0), 0.5, 0.22, 0.45, M('basalt', rough=0.95), segs=10, seed=seed, rough=0.05)
    blob('throat', (0, 0, 0.44), (0.18, 0.18, 0.04), lava_m(True, 4.0), seed, rough=0.1, sub=2)

def cave_spike(seed=8):
    # Lava Cavern stalagmite (z 0..1, about 1 wide at the base): angular purple-black rock narrowing to a point,
    # glowing cracks and a hot tip (HTML 'dragonlair' obstacles).
    rnd = random.Random(seed)
    n = 8
    for k in range(n):
        t = (k + 0.5) / n
        w = 0.5 * (1 - t) ** 0.8 + 0.05
        o = blob('rock', (0, 0, 0), (w, w * 0.8, 0.09), M('cavebasalt' if k % 2 else 'cavebasaltlt', rough=0.95), seed + k, rough=0.25, sub=1)
        o.location = ((rnd.random() - 0.5) * 0.06, 0, t); o.rotation_euler = (0, 0, rnd.random() * 3)
    cyl('core', (0, 0, 0), 0.45, 0.04, 1.0, M('cavebasalt', rough=0.95), segs=7, seed=seed, rough=0.04)
    for k in range(4):
        z = 0.15 + k * 0.18
        o = blob('crack', (0, 0, 0), (0.02, 0.02, 0.09), lava_m(), seed + 20 + k, rough=0.1, sub=1)
        o.location = ((rnd.random() - 0.5) * 0.2, 0.45 * (1 - z) + 0.02, z); o.rotation_euler = (0, rnd.random() - 0.5, 0)
    blob('tip', (0, 0, 0.98), (0.05, 0.05, 0.06), lava_m(True, 4.0), seed + 40, rough=0.05, sub=1)

def burnt_tower(seed=9):
    # Firestorm obstacle (z 0..1, about 1 wide): a charred, broken stone tower with glowing windows and a burning top
    # (HTML 'burningcity' obstacles).
    boxm('body', (0, 0, 0.47), (0.8, 0.7, 0.94), M('charred', rough=0.95))
    for z in (0.18, 0.4, 0.62, 0.84):
        boxm('band', (0, 0.355, z), (0.82, 0.02, 0.02), M('ash'))
        for x in (-0.2, 0.2):
            boxm('win', (x, 0.36, z + 0.09), (0.12, 0.02, 0.1), lava_m(True, 3.0))
    rnd = random.Random(seed)
    for k in range(5):
        boxm('crenel', (-0.32 + k * 0.16, 0, 0.94 + rnd.random() * 0.05), (0.1, 0.7, 0.08 + rnd.random() * 0.06), M('charred'))
    for k in range(3):
        cyl('flame', (-0.2 + k * 0.2, 0.05, 0.94), 0.12, 0.0, 0.2 + (k % 2) * 0.08, M('lava', emit=P['lava'], emit_str=3.5), segs=6)

PROPS = {'CaveSpike': cave_spike, 'BurntTower': burnt_tower, 'LavaSpire': lava_spire, 'Volcano': volcano, 'EmberBat': ember_bat, 'FireWisp': fire_wisp,
         'Magmite': magmite, 'BabyDragon': baby_dragon, 'FlameVent': flame_vent}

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
