# Frog Bog (Earth, on foot) props: the bullfrog you ride, the little frogs, the frog log and its reed gate, and the
# checkpoint lantern every reworked on-foot level uses. Usage: python3 props_bog.py <out>
# Blender +X is screen left (creatures here face -X, so they look to the right, the way Flex travels); +Y faces the camera.
import sys, os, math, random, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
from mathutils import Vector
from kit import reset
import props_earth as E

P = {'toad': '#1f7f86', 'toadlt': '#bfe6b0', 'toaddk': '#12555e', 'spot': '#f2b83a', 'eyew': '#fff6c8', 'pupil': '#101418', 'pad': '#4fae34', 'padvein': '#2f7a24',
     'let': '#c8e03a', 'letlt': '#fbf7b4', 'cheek': '#ff9a7a', 'log': '#5a3a20', 'logend': '#c49a62', 'moss': '#4f9a2c', 'reed': '#a08a3c', 'reeddk': '#6e5c26', 'rope': '#d8c48a',
     'post': '#4a3220', 'iron': '#33343c', 'glass': '#ffd98a', 'mouth': '#0c2e34'}
E.P.update(P)
M = E.M
blob, cyl, boxm, torus_m, R = E.blob, E.cyl, E.boxm, E.torus_m, E.R

def eye(x, y, z, r, seed, sleepy=0.35):
    blob('eye', (x, y, z), (r, r, r), M('eyew', rough=0.15, emit=P['eyew'], emit_str=0.25), seed, rough=0, sub=2)
    blob('pupil', (x - r * 0.45, y + r * 0.62, z), (r * 0.42, r * 0.5, r * 0.55), M('pupil', rough=0.1), seed, rough=0, sub=2)

def big_frog(seed=1):
    # Origin: the middle of his back (what Flex stands on). About 1.15 wide, 0.8 tall, a lily pad on his back like a saddle.
    skin, belly = M('toad', rough=0.35), M('toadlt', rough=0.45)
    blob('body', (0.08, 0, -0.36), (0.55, 0.44, 0.33), skin, seed, rough=0.025, sub=3)
    blob('belly', (-0.05, 0.2, -0.47), (0.44, 0.28, 0.24), belly, seed + 1, rough=0.02, sub=3)
    blob('head', (-0.42, 0, -0.24), (0.33, 0.38, 0.24), skin, seed + 2, rough=0.02, sub=3)
    blob('chin', (-0.47, 0.1, -0.36), (0.29, 0.31, 0.15), belly, seed + 3, rough=0.02, sub=3)
    for sy in (-1, 1): eye(-0.45, 0.2 * sy, 0.02, 0.12, seed + 4)
    boxm('mouth', (-0.5, 0.385, -0.29), (0.42, 0.02, 0.025), M('mouth'), rot=R(4, 'Y'))
    for sy in (-1, 1):
        blob('thigh', (0.42, 0.34 * sy, -0.5), (0.3, 0.16, 0.2), skin, seed + 5, rough=0.02, sub=2)
        blob('foot', (0.24, 0.42 * sy, -0.7), (0.26, 0.12, 0.06), M('toaddk'), seed + 6, rough=0.02, sub=2)
        blob('hand', (-0.42, 0.36 * sy, -0.68), (0.13, 0.1, 0.06), M('toaddk'), seed + 7, rough=0.02, sub=2)
        cyl('arm', (-0.38, 0.32 * sy, -0.68), 0.06, 0.07, 0.28, skin, segs=8)
    rnd = random.Random(seed)
    for k in range(8):
        a = rnd.uniform(-0.3, 0.55); z = rnd.uniform(-0.42, -0.14)
        y = 0.44 * math.sqrt(max(0.05, 1 - ((a - 0.08) / 0.55) ** 2 - ((z + 0.36) / 0.33) ** 2))
        blob('spot', (a, y, z), (0.05, 0.02, 0.045), M('spot', emit=P['spot'], emit_str=0.35), seed + k, rough=0, sub=1)
    cyl('pad', (0.06, 0, -0.05), 0.5, 0.47, 0.055, M('pad', rough=0.4), segs=26)
    for k in range(6): boxm('vein', (0.06 + 0.22 * math.cos(k * 1.05), 0.22 * math.sin(k * 1.05), 0.008), (0.42, 0.014, 0.008), M('padvein'), rot=R(math.degrees(k * 1.05), 'Z'))

def froglet(seed=2):
    # A little frog, mostly eyes. Feet at the origin, about 0.8 tall (scaled down in the level).
    skin = M('let', rough=0.35)
    blob('body', (0, 0, 0.26), (0.34, 0.3, 0.26), skin, seed, rough=0.02, sub=3)
    blob('belly', (-0.08, 0.14, 0.2), (0.24, 0.18, 0.18), M('letlt'), seed + 1, rough=0.02, sub=2)
    for sy in (-1, 1):
        eye(-0.12, 0.17 * sy, 0.56, 0.17, seed + 2)
        blob('leg', (0.16, 0.26 * sy, 0.09), (0.2, 0.09, 0.09), skin, seed + 3, rough=0.02, sub=2)
        blob('cheek', (-0.27, 0.16 * sy, 0.3), (0.05, 0.05, 0.035), M('cheek'), seed + 4, rough=0, sub=1)
    boxm('smile', (-0.2, 0.265, 0.31), (0.2, 0.02, 0.018), M('mouth'), rot=R(-10, 'Y'))

def bog_log(seed=3):
    # A floating log, 1 long, top at z = 0 (stretched in x by the level).
    cyl('log', (-0.5, 0, -0.17), 0.17, 0.165, 1.0, M('log', rough=0.9), segs=14, rot=R(90, 'Y'), seed=seed, rough=0.03)
    for x in (-0.502, 0.49): cyl('end', (x, 0, -0.17), 0.15, 0.15, 0.012, M('logend'), segs=14, rot=R(90, 'Y'))
    rnd = random.Random(seed)
    for k in range(9): blob('moss', (rnd.uniform(-0.45, 0.45), rnd.uniform(-0.08, 0.1), -0.012), (0.035, 0.06, 0.018), M('moss', rough=1.0), seed + k, rough=0.2, sub=1)

def reed_gate(seed=4):
    # Bundled reeds bound with rope (unit box: x and depth -0.5..0.5, z 0..1).
    rnd = random.Random(seed)
    for k in range(7):
        x = -0.42 + k * 0.14
        cyl('reed', (x, rnd.uniform(-0.1, 0.12), 0), 0.085, 0.07, 1.0, M('reed' if k % 2 else 'reeddk', rough=0.9), segs=7)
    for z in (0.12, 0.34, 0.56, 0.78, 0.95): boxm('rope', (0, 0, z), (1.06, 0.62, 0.016), M('rope', rough=1.0), rot=R(rnd.uniform(-3, 3), 'Y'))

def check_post(seed=5):
    # Checkpoint: a crooked post with a lantern on a hook. 1.5 tall, base at the origin. The level lights it.
    wood, iron = M('post', rough=0.9), M('iron', metal=0.6, rough=0.4)
    cyl('post', (0, 0, 0), 0.06, 0.045, 1.42, wood, segs=8, seed=seed, rough=0.05, rot=R(-3, 'Y'))
    boxm('arm', (-0.12, 0, 1.36), (0.42, 0.05, 0.05), wood, rot=R(8, 'Y'))
    blob('moss', (0.02, 0.02, 0.06), (0.14, 0.12, 0.09), M('moss', rough=1.0), seed, rough=0.2, sub=2)
    cyl('hook', (-0.29, 0, 1.24), 0.012, 0.012, 0.13, iron, segs=5)
    cyl('cap', (-0.29, 0, 1.19), 0.12, 0.04, 0.07, iron, segs=8)
    cyl('glass', (-0.29, 0, 1.0), 0.085, 0.095, 0.2, M('glass', alpha=0.55, rough=0.1, emit=P['glass'], emit_str=0.25), segs=10)
    cyl('base', (-0.29, 0, 0.96), 0.11, 0.11, 0.045, iron, segs=8)

PROPS = {'BigFrog': big_frog, 'Froglet': froglet, 'BogLog': bog_log, 'ReedGate': reed_gate, 'CheckPost': check_post}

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
