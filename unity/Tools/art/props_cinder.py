# Cinder Path (Fire Realm f7, on foot) props. One FBX per prop plus EnvMaterials.json. Usage: python3 props_cinder.py <out>
# Box-like props are unit boxes (x -0.5..0.5, depth y -0.5..0.5, z 0..1) stretched over HTML rects by OnFootTestLevel.
# Creatures stand on z = 0, side-on, facing +X (screen left in Unity; flipped in code when they turn).
import sys, os, math, random, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
from kit import reset
import props_earth as E
import props_fire as F

P = dict(F.P)
P.update({
    'cinder': '#2e1e1a', 'cinderlt': '#4a3028', 'ashgrey': '#5a4c48', 'obsid': '#120a10', 'obsidlt': '#2a1a2a',
    'sala': '#e0502a', 'saladk': '#8a2410', 'salaspot': '#ffd040', 'bigsala': '#a02a10', 'frill': '#ff8030',
    'slug': '#3a1a10', 'slugdk': '#1a0804', 'slugglow': '#ff6a20', 'gdrag': '#e06a2a', 'gdragdk': '#9a3a14',
    'odrag': '#8a1a10', 'odragdk': '#4a0a06', 'claw': '#f0e0c0', 'spark': '#ffd060',
})
E.P.update(P)
M = E.M
blob, cyl, boxm, R = E.blob, E.cyl, E.boxm, E.R
lava_m = F.lava_m

def cinder_cap(seed=1):
    # Basalt ground top (unit box): dark cinder slab, a ragged lip and glowing ember cracks.
    boxm('slab', (0, 0, 0.55), (1.0, 1.0, 0.5), M('cinder', rough=0.95))
    rnd = random.Random(seed)
    for k in range(12):
        x = -0.5 + (k + 0.5) / 12
        blob('lip', (x, 0.48, 0.4), (0.05, 0.05, 0.16), M('cinderlt' if k % 2 else 'cinder', rough=0.95), seed + k, rough=0.25, sub=1)
        if rnd.random() < 0.5:
            o = blob('crack', (0, 0, 0), (0.05, 0.012, 0.012), lava_m(False, 2.5), seed + 30 + k, rough=0.1, sub=1)
            o.location = (x + rnd.uniform(-0.03, 0.03), rnd.uniform(-0.3, 0.45), 0.805); o.rotation_euler = (0, 0, rnd.uniform(-0.8, 0.8))

def basalt_face(seed=2):
    # A tile of basalt columns for ledge and cliff fronts: hexagonal posts of slightly different heights.
    rnd = random.Random(seed)
    for k in range(4):
        x = -0.375 + k * 0.25
        h = rnd.uniform(0.85, 1.0)
        cyl('col', (x, 0, 0), 0.135, 0.13, h, M('basalt' if k % 2 else 'basaltlt', rough=0.9), segs=6, seed=seed + k, rough=0.02)
        if rnd.random() < 0.35:
            o = blob('seam', (0, 0, 0), (0.012, 0.012, 0.12), lava_m(False, 2.0), seed + 10 + k, rough=0.1, sub=1)
            o.location = (x + 0.12, 0.08, rnd.uniform(0.2, 0.7))

def basalt_column_bg(seed=3):
    # Backdrop: a cluster of tall basalt columns, about 1 wide and 3 tall, with glowing tops.
    rnd = random.Random(seed)
    for k in range(5):
        x = -0.4 + k * 0.2 + rnd.uniform(-0.03, 0.03)
        h = 1.2 + rnd.random() * 1.8
        cyl('col', (x, rnd.uniform(-0.1, 0.1), 0), 0.12, 0.11, h, M('basaltdk', rough=0.95), segs=6, seed=seed + k, rough=0.02)
        if k % 2 == 0: blob('glow', (x, 0, h), (0.08, 0.08, 0.02), lava_m(True, 3.0), seed + 20 + k, rough=0.1, sub=1)

def cinder_rock(seed=4):
    # Ground dressing: an ash-dusted rock with an ember in a crack.
    blob('rock', (0, 0, 0.18), (0.3, 0.24, 0.2), M('cinderlt', rough=0.95), seed, rough=0.3, sub=2)
    blob('ash', (0.05, 0, 0.34), (0.18, 0.16, 0.05), M('ashgrey', rough=1.0), seed + 1, rough=0.3, sub=1)
    blob('ember', (-0.12, 0.2, 0.15), (0.04, 0.02, 0.05), lava_m(True, 3.0), seed + 2, rough=0.1, sub=1)

def obsidian_shard(seed=5):
    rnd = random.Random(seed)
    for k in range(4):
        cyl('shard', (rnd.uniform(-0.15, 0.15), rnd.uniform(-0.1, 0.1), 0), 0.07, 0.0, rnd.uniform(0.3, 0.6), M('obsidlt', rough=0.1), segs=5, rot=R(rnd.uniform(-25, 25), 'Y'))

def _lizard(seed, body, dark, spot, L=1.0, frill=False):
    # Side-on salamander, about L long, standing on z = 0, head toward +X.
    s = L
    blob('body', (0, 0, 0.12 * s), (0.28 * s, 0.13 * s, 0.09 * s), M(body, rough=0.5), seed, rough=0.04, sub=2)
    blob('head', (0.3 * s, 0, 0.14 * s), (0.13 * s, 0.1 * s, 0.075 * s), M(body), seed + 1, rough=0.03, sub=2)
    for k in range(6):
        f = k / 6
        blob('tail', (-0.3 * s - f * 0.4 * s, 0, (0.1 - f * 0.06) * s), (0.09 * s * (1 - f * 0.75), 0.07 * s * (1 - f * 0.7), 0.06 * s * (1 - f * 0.7)), M(body if k % 2 else dark), seed + 10 + k, rough=0.03, sub=1)
    for sy in (-1, 1):
        blob('eye', (0.36 * s, sy * 0.07 * s, 0.19 * s), (0.03 * s, 0.025 * s, 0.03 * s), M('eye', emit=P['eye'], emit_str=2.5), seed, rough=0, sub=1)
        for lx in (0.16, -0.16):
            o = blob('leg', (0, 0, 0), (0.035 * s, 0.03 * s, 0.07 * s), M(dark), seed + 20, rough=0.02, sub=1)
            o.location = (lx * s, sy * 0.12 * s, 0.05 * s); o.rotation_euler = (sy * 0.5, 0, 0)
    rnd = random.Random(seed)
    for k in range(6):
        blob('spot', (rnd.uniform(-0.22, 0.22) * s, 0.12 * s, rnd.uniform(0.14, 0.2) * s), (0.035 * s, 0.012 * s, 0.03 * s), M(spot, emit=P[spot], emit_str=2.0), seed + 30 + k, rough=0, sub=1)
    if frill:
        for k in range(5):
            o = blob('frill', (0, 0, 0), (0.025 * s, 0.1 * s, 0.07 * s), M('frill', emit=P['frill'], emit_str=1.0), seed + 40 + k, rough=0.05, sub=1)
            o.location = (0.2 * s, 0, (0.16 + k * 0.03) * s); o.rotation_euler = (0, math.radians(-30 + k * 15), 0)
        blob('mouth', (0.42 * s, 0, 0.11 * s), (0.04 * s, 0.05 * s, 0.015 * s), lava_m(True, 3.5), seed + 50, rough=0, sub=1)

def salamander(seed=6): _lizard(seed, 'sala', 'saladk', 'salaspot', 1.0)
def big_salamander(seed=7): _lizard(seed, 'bigsala', 'odragdk', 'lavahot', 1.0, frill=True)

def lava_slug(seed=8):
    # A crusty lava slug, about 1 long: dark shell humps, glowing underside and eye stalks toward +X.
    blob('foot', (0, 0, 0.06), (0.48, 0.2, 0.06), lava_m(False, 1.8), seed, rough=0.05, sub=2)
    for k in range(4):
        blob('hump', (0.22 - k * 0.15, 0, 0.17 - abs(k - 1.2) * 0.02), (0.15, 0.17, 0.13), M('slug' if k % 2 else 'slugdk', rough=0.9), seed + k, rough=0.2, sub=2)
    for sy in (-1, 1):
        cyl('stalk', (0.38, sy * 0.06, 0.14), 0.02, 0.015, 0.2, M('slug'), segs=5, rot=R(25, 'Y'))
        blob('eye', (0.46, sy * 0.06, 0.33), (0.035, 0.035, 0.035), M('eye', emit=P['eye'], emit_str=2.5), seed, rough=0, sub=1)
    rnd = random.Random(seed)
    for k in range(5):
        blob('vent', (rnd.uniform(-0.3, 0.25), 0.15, rnd.uniform(0.15, 0.25)), (0.03, 0.01, 0.02), lava_m(True, 3.0), seed + 20 + k, rough=0, sub=1)

def _dragon(seed, body, dark, L, old=False):
    # Standing side-on dragon toward +X: body on legs, neck up, head with horns, wings folded on the back, tail.
    s = L
    blob('body', (0, 0, 0.32 * s), (0.28 * s, 0.18 * s, 0.18 * s), M(body, rough=0.5), seed, rough=0.05, sub=2)
    blob('belly', (0.03 * s, 0, 0.25 * s), (0.22 * s, 0.14 * s, 0.1 * s), M('dragonbelly', rough=0.6), seed + 1, rough=0.03, sub=2)
    blob('neck', (0.24 * s, 0, 0.5 * s), (0.1 * s, 0.09 * s, 0.14 * s), M(body), seed + 2, rough=0.04, sub=2)
    blob('head', (0.34 * s, 0, 0.66 * s), (0.15 * s, 0.11 * s, 0.1 * s), M(body), seed + 3, rough=0.04, sub=2)
    blob('snout', (0.47 * s, 0, 0.63 * s), (0.08 * s, 0.075 * s, 0.06 * s), M(body), seed + 4, rough=0.03, sub=2)
    blob('jaw', (0.44 * s, 0, 0.58 * s), (0.08 * s, 0.06 * s, 0.025 * s), M(dark), seed + 5, rough=0.03, sub=1)
    for sy in (-1, 1):
        cyl('horn', (0.3 * s, sy * 0.06 * s, 0.73 * s), 0.03 * s, 0.0, (0.2 if old else 0.12) * s, M('horn'), segs=5, rot=R(-60, 'Y'))
        blob('eye', (0.41 * s, sy * 0.08 * s, 0.7 * s), (0.028 * s, 0.02 * s, 0.025 * s), M('eye', emit=P['eye'], emit_str=2.5), seed, rough=0, sub=1)
        for lx in (0.15, -0.15):
            cyl('leg', (lx * s, sy * 0.12 * s, 0), 0.06 * s, 0.07 * s, 0.24 * s, M(dark), segs=6)
            blob('claw', ((lx + 0.04) * s, sy * 0.12 * s, 0.02 * s), (0.06 * s, 0.05 * s, 0.025 * s), M('claw'), seed + 6, rough=0, sub=1)
        o = blob('wing', (0, 0, 0), (0.24 * s, 0.02 * s, 0.13 * s), M(dark, rough=0.6), seed + 20, rough=0.05, sub=1)
        o.location = (-0.06 * s, sy * 0.15 * s, 0.5 * s); o.rotation_euler = (math.radians(sy * 15), math.radians(-25), 0)
    for k in range(7):
        f = k / 7
        blob('tail', (-0.3 * s - f * 0.5 * s, 0, (0.28 - f * 0.22) * s), (0.11 * s * (1 - f * 0.7), 0.08 * s * (1 - f * 0.6), 0.08 * s * (1 - f * 0.6)), M(body if k % 2 else dark), seed + 10 + k, rough=0.03, sub=1)
    for k in range(5 if old else 3):
        cyl('spine', ((0.16 - k * 0.12) * s, 0, 0.48 * s), 0.03 * s, 0.0, 0.09 * s, M('horn'), segs=4)
    if old:
        for sy in (-1, 1):
            cyl('whisker', (0.5 * s, sy * 0.05 * s, 0.6 * s), 0.01 * s, 0.0, 0.25 * s, M('horn'), segs=4, rot=R(110, 'Y'))
        blob('mouthglow', (0.5 * s, 0, 0.6 * s), (0.04 * s, 0.05 * s, 0.015 * s), lava_m(True, 3.0), seed + 60, rough=0, sub=1)

def ground_dragon(seed=9): _dragon(seed, 'gdrag', 'gdragdk', 0.75)
def old_dragon(seed=10): _dragon(seed, 'odrag', 'odragdk', 1.0, old=True)

def spark(seed=11):
    blob('core', (0, 0, 0), (0.12, 0.12, 0.12), M('wispcore', emit=P['wispcore'], emit_str=6.0), seed, rough=0, sub=2)
    for k in range(6):
        a = k / 6 * 2 * math.pi
        o = blob('ray', (0, 0, 0), (0.18, 0.025, 0.025), M('spark', emit=P['spark'], emit_str=4.0), seed + 1 + k, rough=0, sub=1)
        o.rotation_euler = (0, a, 0)

def lava_pool(seed=12):
    # Lava surface (unit box) for the lake and gaps: bright molten top with dark crust rafts.
    boxm('lava', (0, 0, 0.5), (1.0, 1.0, 1.0), lava_m(False, 2.2))
    rnd = random.Random(seed)
    for k in range(10):
        blob('crust', (-0.45 + k * 0.1 + rnd.uniform(-0.02, 0.02), rnd.uniform(-0.35, 0.4), 1.0), (0.04, 0.06, 0.012), M('crust', rough=0.95), seed + k, rough=0.3, sub=1)
        blob('hot', (-0.45 + k * 0.1 + 0.05, rnd.uniform(-0.3, 0.4), 1.0), (0.03, 0.04, 0.01), lava_m(True, 4.0), seed + 20 + k, rough=0.1, sub=1)

def obsidian_slab(seed=13):
    # Crumbling bridge stone (unit box): glassy black obsidian with a cracked, glowing underside.
    boxm('slab', (0, 0, 0.55), (1.0, 0.9, 0.9), M('obsid', rough=0.15))
    boxm('top', (0, 0, 0.98), (1.02, 0.92, 0.06), M('obsidlt', rough=0.1))
    rnd = random.Random(seed)
    for k in range(4):
        o = blob('crack', (0, 0, 0), (0.12, 0.012, 0.02), lava_m(False, 2.5), seed + k, rough=0.1, sub=1)
        o.location = (-0.35 + k * 0.23, 0.46, rnd.uniform(0.15, 0.5)); o.rotation_euler = (0, rnd.uniform(-0.8, 0.8), 0)
    for k in range(3):
        blob('drip', (-0.3 + k * 0.3, 0, 0.08), (0.06, 0.06, 0.08), M('obsid'), seed + 10 + k, rough=0.2, sub=1)

def break_rock(seed=14):
    # A rock wall only Lava Dash can smash (unit box): cracked basalt with glowing veins.
    rnd = random.Random(seed)
    for k in range(7):
        blob('rock', (rnd.uniform(-0.28, 0.28), 0, 0.1 + k * 0.13), (0.3, 0.42, 0.14), M('cinderlt' if k % 2 else 'basalt', rough=0.95), seed + k, rough=0.3, sub=2)
    for k in range(5):
        o = blob('vein', (0, 0, 0), (0.015, 0.015, 0.16), lava_m(True, 3.0), seed + 20 + k, rough=0.1, sub=1)
        o.location = (rnd.uniform(-0.25, 0.25), 0.43, rnd.uniform(0.15, 0.85)); o.rotation_euler = (0, rnd.uniform(-0.6, 0.6), 0)

def fire_beetle(seed=15):
    # The Fire Beetle power-up, about 1 long, facing +X: molten shell halves, horn, little legs.
    blob('body', (0, 0, 0.22), (0.36, 0.26, 0.18), lava_m(False, 1.2), seed, rough=0.04, sub=2)
    for sy in (-1, 1):
        blob('shell', (-0.04, sy * 0.12, 0.3), (0.34, 0.15, 0.14), M('saladk', rough=0.3), seed + 1, rough=0.03, sub=2)
        for lx in (-0.18, 0.0, 0.18):
            cyl('leg', (lx, sy * 0.22, 0), 0.025, 0.02, 0.16, M('basaltdk'), segs=5)
    blob('head', (0.36, 0, 0.22), (0.12, 0.12, 0.1), M('basaltdk'), seed + 2, rough=0.03, sub=2)
    cyl('horn', (0.44, 0, 0.28), 0.04, 0.0, 0.22, M('lavahot', emit=P['lavahot'], emit_str=2.5), segs=6, rot=R(55, 'Y'))
    for sy in (-1, 1):
        blob('eye', (0.46, sy * 0.07, 0.26), (0.025, 0.025, 0.025), M('eye', emit=P['eye'], emit_str=3.0), seed, rough=0, sub=1)
    for k in range(5):
        blob('spot', (-0.25 + k * 0.1, 0.24, 0.32), (0.03, 0.01, 0.03), lava_m(True, 3.5), seed + 30 + k, rough=0, sub=1)

PROPS = {'ObsidianSlab': obsidian_slab, 'BreakRock': break_rock, 'FireBeetle': fire_beetle, 'CinderCap': cinder_cap, 'BasaltFace': basalt_face, 'BasaltColumnBg': basalt_column_bg, 'CinderRock': cinder_rock,
         'ObsidianShard': obsidian_shard, 'Salamander': salamander, 'BigSalamander': big_salamander, 'LavaSlug': lava_slug,
         'GroundDragon': ground_dragon, 'OldDragon': old_dragon, 'Spark': spark, 'LavaPool': lava_pool}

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
