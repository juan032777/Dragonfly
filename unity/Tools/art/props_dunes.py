# Scorched Dunes (Fire Realm f2, on foot) props. One FBX per prop plus EnvMaterials.json. Usage: python3 props_dunes.py <out>
# Box-like props are unit boxes (x -0.5..0.5, depth y -0.5..0.5, z 0..1) stretched over HTML rects by OnFootTestLevel.
import sys, os, math, random, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
from kit import reset
import props_earth as E

P = {'sand': '#e0b070', 'sandlt': '#f0cc8a', 'sanddk': '#a87a44', 'sandstone': '#d8a868', 'stonedk': '#8a6034',
     'qsand': '#c89048', 'qsanddk': '#8a5a26', 'cactus': '#4a7a3a', 'cactusdk': '#2e5a26', 'flower': '#ff6a8a',
     'sphinx': '#c8985a', 'sphinxdk': '#a07038', 'eye': '#6a4a2a', 'bone': '#f0e8d0'}
E.P.update(P)
M = E.M
blob, cyl, boxm, R = E.blob, E.cyl, E.boxm, E.R

def dune_cap(seed=1):
    # Sun-baked sand top (unit box), soft rounded lip, ripples.
    boxm('slab', (0, 0, 0.55), (1.0, 1.0, 0.5), M('sand', rough=0.95))
    rnd = random.Random(seed)
    for k in range(12):
        x = -0.5 + (k + 0.5) / 12
        blob('lip', (x, 0.48, 0.45), (0.06, 0.05, 0.14), M('sandlt' if k % 2 else 'sand'), seed + k, rough=0.15, sub=1)
    for k in range(5):
        boxm('ripple', (rnd.uniform(-0.4, 0.4), rnd.uniform(-0.3, 0.4), 0.805), (0.18, 0.02, 0.01), M('sanddk'))

def sand_pillar(seed=2):
    # A ruined sandstone column (unit box): fluted shaft, capital slab on top, chipped edges, banded courses.
    boxm('shaft', (0, 0, 0.5), (0.86, 0.8, 1.0), M('sandstone', rough=0.9))
    for k in range(4):
        boxm('flute', (-0.32 + k * 0.213, 0.405, 0.48), (0.035, 0.012, 0.9), M('sanddk', rough=0.9))
    for z in (0.25, 0.55, 0.8):
        boxm('course', (0, 0.405, z), (0.88, 0.014, 0.01), M('sanddk'))
    boxm('capital', (0, 0, 0.985), (1.0, 0.9, 0.05), M('sandlt', rough=0.85))
    rnd = random.Random(seed)

def quicksand(seed=3):
    # Quicksand pool (unit box): darker, wetter sand sunk a little, with swirl rings.
    boxm('pool', (0, 0, 0.5), (1.0, 1.0, 1.0), M('qsand', rough=0.6))
    rnd = random.Random(seed)
    for k in range(6):
        E.torus_m('swirl', E.Vector((-0.4 + k * 0.16, rnd.uniform(-0.2, 0.3), 1.0)), 0.05 + 0.03 * (k % 2), 0.008, M('qsanddk'), maj=16, mnr=4)

def sphinx(seed=4):
    # The weathered sphinx at the start (about 2.2 long, 1.5 tall), facing +X (screen left).
    boxm('base', (0, 0, 0.2), (2.2, 0.8, 0.4), M('sphinxdk', rough=0.9))
    blob('body', (-0.2, 0, 0.55), (0.9, 0.35, 0.3), M('sphinx', rough=0.9), seed, rough=0.08, sub=2)
    for sy in (-1, 1):
        boxm('paw', (0.75, sy * 0.22, 0.48), (0.7, 0.16, 0.14), M('sphinx', rough=0.9))
    boxm('chest', (0.45, 0, 0.8), (0.35, 0.45, 0.6), M('sphinx', rough=0.9))
    blob('head', (0.5, 0, 1.25), (0.22, 0.2, 0.25), M('sphinx', rough=0.9), seed + 1, rough=0.05, sub=2)
    for sy in (-1, 1):
        boxm('headdress', (0.42, sy * 0.24, 1.1), (0.25, 0.08, 0.45), M('sphinxdk'))
        boxm('eye', (0.71, sy * 0.08, 1.3), (0.02, 0.06, 0.025), M('eye'))
    blob('nosechip', (0.72, 0, 1.2), (0.03, 0.04, 0.04), M('sanddk'), seed + 2, rough=0.3, sub=1)

def dune_bg(seed=5):
    # Backdrop dune: a soft sand hill about 2 wide, 0.7 tall.
    blob('dune', (0, 0, 0), (1.0, 0.5, 0.7), M('sand', rough=1.0), seed, rough=0.02, sub=3)

def pyramid_bg(seed=6):
    # Backdrop pyramid, base 1.4, 1 tall, one face in shade.
    cyl('pyr', (0, 0, 0), 0.99, 0.0, 1.0, M('sandstone', rough=0.95), segs=4, smooth=False, rot=R(45, 'Z'))

def cactus(seed=7):
    # A saguaro about 0.7 tall with two arms and a pink flower.
    cyl('trunk', (0, 0, 0), 0.08, 0.07, 0.65, M('cactus', rough=0.7), segs=8)
    blob('top', (0, 0, 0.65), (0.07, 0.07, 0.05), M('cactus'), seed, rough=0, sub=1)
    for sx, z, h in ((-1, 0.25, 0.22), (1, 0.38, 0.18)):
        blob('armh', (sx * 0.08, 0, z), (0.08, 0.05, 0.05), M('cactus'), seed, rough=0, sub=2)
        cyl('armv', (sx * 0.14, 0, z), 0.05, 0.045, h, M('cactus'), segs=8)
    for k in range(4):
        boxm('rib', (0.0, 0.075, 0.1 + k * 0.14), (0.015, 0.01, 0.1), M('cactusdk'))
    blob('flower', (0.0, 0.03, 0.7), (0.04, 0.04, 0.025), M('flower', emit=P['flower'], emit_str=0.3), seed + 3, rough=0, sub=1)

def bone(seed=8):
    cyl('shaft', (-0.2, 0, 0.05), 0.03, 0.03, 0.4, M('bone'), segs=6, rot=R(90, 'Y'))
    for x in (-0.22, 0.22):
        for sy in (-1, 1):
            blob('knob', (x, sy * 0.03, 0.05), (0.045, 0.045, 0.045), M('bone'), seed, rough=0, sub=1)

PROPS = {'DuneCap': dune_cap, 'SandPillar': sand_pillar, 'Quicksand': quicksand, 'Sphinx': sphinx,
         'DuneBg': dune_bg, 'PyramidBg': pyramid_bg, 'Cactus': cactus, 'Bone': bone}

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
