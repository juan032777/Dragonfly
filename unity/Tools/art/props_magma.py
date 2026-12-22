# Magma Falls (Fire Realm f13, on foot) props. One FBX per prop plus EnvMaterials.json. Usage: python3 props_magma.py <out>
# Box-like props are unit boxes (x -0.5..0.5, depth y -0.5..0.5, z 0..1) stretched over HTML rects by OnFootTestLevel.
# The falling lava itself is drawn in Unity (OnFootMagma.cs): these are the rocks it pours out of and past.
import sys, os, math, random, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
from kit import reset
import props_earth as E

P = {'gorge': '#5a2e2a', 'gorgelt': '#7e443a', 'gorgedk': '#341818', 'horn': '#c9a27a', 'maw': '#ff7a18', 'mawhot': '#ffd870',
     'eye': '#ffe060', 'seam': '#ff6a1a', 'slabtop': '#8a5648'}
E.P.update(P)
M = E.M
blob, cyl, boxm, R = E.blob, E.cyl, E.boxm, E.R
def hot(c='seam', s=3.0): return M(c, emit=P[c], emit_str=s, rough=0.3)

def dragon_spout(seed=1):
    # Carved dragon head on the gorge wall, facing the camera (+Y). Lava pours from the open jaw at z 0; about 1.2 wide.
    rock, lt, dk = M('gorge', rough=0.9), M('gorgelt', rough=0.9), M('gorgedk', rough=0.95)
    blob('skull', (0, -0.05, 0.55), (0.42, 0.34, 0.32), rock, seed, rough=0.08)
    blob('snout', (0, 0.28, 0.36), (0.3, 0.3, 0.17), lt, seed + 1, rough=0.06)
    blob('jaw', (0, 0.22, -0.02), (0.27, 0.26, 0.08), rock, seed + 2, rough=0.06)
    blob('maw', (0, 0.3, 0.14), (0.23, 0.2, 0.1), hot('maw', 3.0), seed + 3, rough=0.03)
    blob('mawhot', (0, 0.42, 0.12), (0.13, 0.1, 0.06), hot('mawhot', 3.5), seed + 4, rough=0.03, sub=1)
    for s in (-1, 1):
        blob('brow', (s * 0.2, 0.22, 0.62), (0.15, 0.13, 0.07), dk, seed + 5, rough=0.08, sub=1)
        blob('eye', (s * 0.2, 0.3, 0.54), (0.06, 0.04, 0.035), hot('eye', 4.0), seed + 6, rough=0, sub=2)
        blob('nostril', (s * 0.1, 0.55, 0.42), (0.03, 0.03, 0.025), hot('seam', 2.0), seed + 7, rough=0, sub=1)
        cyl('horn', (s * 0.3, -0.05, 0.74), 0.11, 0.015, 0.55, M('horn', rough=0.6), segs=8, rot=R(s * 38, 'Y'))
        cyl('horn2', (s * 0.4, 0.0, 0.5), 0.07, 0.01, 0.34, M('horn', rough=0.6), segs=7, rot=R(s * 72, 'Y'))
        for k in range(2):
            cyl('fang', (s * (0.1 + k * 0.1), 0.44 - k * 0.1, 0.27), 0.035, 0.004, 0.15, M('horn', rough=0.5), segs=6, rot=R(180, 'X'))
    for k in range(4):   # crest down the forehead
        cyl('crest', (0, 0.2 - k * 0.1, 0.62 + k * 0.07), 0.05, 0.005, 0.18, dk, segs=5)

def magma_slab(seed=2):
    # Climbing slab (unit box): a flat, light top so it reads against the lava, a broken underside with hot seams.
    boxm('slab', (0, 0, 0.62), (1.0, 0.9, 0.76), M('gorge', rough=0.9))
    boxm('top', (0, 0.01, 0.93), (1.02, 0.94, 0.14), M('slabtop', rough=0.85))
    rnd = random.Random(seed)
    for k in range(9):
        x = -0.44 + k * 0.11
        blob('under', (x, 0.05, 0.2), (0.07, 0.36, 0.22 + rnd.random() * 0.12), M('gorgedk' if k % 2 else 'gorge', rough=0.95), seed + k, rough=0.25, sub=1)
        if k % 2: boxm('seam', (x, 0.455, 0.5), (0.045, 0.015, 0.3), hot('seam', 2.6), rot=R(rnd.uniform(-20, 20), 'Y'))

def gorge_cliff(seed=3):
    # Backdrop cliff: a tall stepped buttress about 1.2 wide and 3 tall, for the rows behind the lava falls.
    rnd = random.Random(seed)
    for k, (w, z0, h) in enumerate(((1.15, 0, 1.1), (0.92, 1.0, 1.0), (0.66, 1.9, 1.1))):
        for j in range(4):
            x = (-0.375 + j * 0.25) * w
            cyl('rock', (x, rnd.uniform(-0.12, 0.12), z0), 0.2 * w, 0.17 * w, h + rnd.uniform(-0.15, 0.2), M(('gorgedk', 'gorge')[(j + k) % 2], rough=0.95), segs=6, seed=seed + k * 5 + j, rough=0.06)
    for k in range(5):
        boxm('seam', (rnd.uniform(-0.35, 0.35), 0.24, rnd.uniform(0.3, 2.2)), (0.03, 0.03, rnd.uniform(0.2, 0.5)), hot('seam', 2.0), rot=R(rnd.uniform(-15, 15), 'Y'))

def heat_vent(seed=4):
    # Updraft mouth: a ring of cracked rock teeth round a white-hot throat, about 1 wide, sitting on the lava.
    for k in range(9):
        a = k / 9 * math.tau
        blob('tooth', (math.cos(a) * 0.42, math.sin(a) * 0.3, 0.06), (0.12, 0.1, 0.13), M('gorge' if k % 2 else 'gorgedk', rough=0.95), seed + k, rough=0.25, sub=1)
    cyl('throat', (0, 0, 0.0), 0.36, 0.34, 0.06, hot('mawhot', 3.0), segs=16)

PROPS = {'DragonSpout': dragon_spout, 'MagmaSlab': magma_slab, 'GorgeCliff': gorge_cliff, 'HeatVent': heat_vent}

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
