# Ember Mines (Fire Realm f11, on foot) props. One FBX per prop plus EnvMaterials.json. Usage: python3 props_mines.py <out>
# Box-like props are unit boxes (x -0.5..0.5, depth y -0.5..0.5, z 0..1) stretched over HTML rects by OnFootTestLevel.
import sys, os, math, random, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
from kit import reset
import props_earth as E

P = {'dirt': '#3a2618', 'dirtlt': '#5a3a22', 'gravel': '#6a5a4a', 'timber': '#7a5430', 'timberdk': '#4a3018', 'iron': '#3a3a42',
     'steel': '#707080', 'rust': '#7a3a1a', 'ore': '#ff8a20', 'orehot': '#ffd060', 'rune': '#ffffff', 'stone': '#4a4040', 'stonelt': '#6a5a54',
     'lamp': '#ffcc60'}
E.P.update(P)
M = E.M
blob, cyl, boxm, R = E.blob, E.cyl, E.boxm, E.R
def hot(c='ore', s=3.0): return M(c, emit=P[c], emit_str=s, rough=0.3)

def mine_cap(seed=1):
    # Packed mine floor (unit box): dark dirt with gravel on the lip and the odd glowing ember.
    boxm('slab', (0, 0, 0.55), (1.0, 1.0, 0.5), M('dirt', rough=1.0))
    rnd = random.Random(seed)
    for k in range(14):
        x = -0.5 + (k + 0.5) / 14
        blob('lip', (x, 0.48, 0.42), (0.05, 0.05, 0.13), M('dirtlt' if k % 2 else 'dirt'), seed + k, rough=0.25, sub=1)
        if rnd.random() < 0.5: blob('pebble', (x + rnd.uniform(-0.03, 0.03), rnd.uniform(-0.3, 0.45), 0.81), (0.02, 0.02, 0.012), M('gravel'), seed + 30 + k, rough=0.3, sub=1)
        if rnd.random() < 0.12: blob('ember', (x, 0.3, 0.81), (0.012, 0.012, 0.008), hot('ore', 3.0), seed + 60 + k, rough=0, sub=1)

def rail_track(seed=2):
    # Minecart track on top of the floor (unit box): wooden ties under two steel rails, z 0..1.
    for k in range(8):
        boxm('tie', (-0.44 + k * 0.125, 0, 0.3), (0.07, 0.9, 0.3), M('timberdk', rough=0.9))
    for y in (-0.28, 0.28):
        boxm('rail', (0, y, 0.7), (1.0, 0.07, 0.25), M('steel', rough=0.35))
        boxm('railtop', (0, y, 0.86), (1.0, 0.1, 0.07), M('steel', rough=0.25))

def mine_cart(seed=3):
    # Open minecart about 1 wide, 0.7 tall, wheels at z 0, glowing ore heaped inside; faces the camera along +Y.
    boxm('tub', (0, 0, 0.42), (0.95, 0.6, 0.45), M('rust', rough=0.7))
    boxm('rim', (0, 0, 0.66), (1.02, 0.66, 0.05), M('iron', rough=0.4))
    for x in (-0.45, 0.45): boxm('band', (x, 0, 0.42), (0.05, 0.62, 0.46), M('iron'))
    for x in (-0.3, 0.3):
        for y in (-0.31, 0.31):
            cyl('wheel', (x, y, 0.12), 0.12, 0.12, 0.05, M('iron', rough=0.4), segs=12, rot=R(90, 'X'))
    rnd = random.Random(seed)
    for k in range(6):
        blob('ore', (rnd.uniform(-0.35, 0.35), rnd.uniform(-0.18, 0.18), 0.68), (0.1, 0.1, 0.08), hot('ore' if k % 2 else 'orehot', 2.4), seed + k, rough=0.2, sub=1)

def rune_block(seed=4):
    # Rune block (unit box): carved stone with a glyph on the face; the glyph material is tinted lit/unlit in Unity.
    boxm('stone', (0, 0, 0.5), (1.0, 1.0, 1.0), M('stone', rough=0.9))
    boxm('bevel', (0, 0.505, 0.5), (0.84, 0.01, 0.84), M('stonelt', rough=0.9))
    for (x, z, w, h) in ((0, 0.5, 0.08, 0.55), (-0.12, 0.62, 0.24, 0.06), (0.12, 0.38, 0.24, 0.06), (0, 0.5, 0.36, 0.06)):
        boxm('rune', (x, 0.52, z), (w, 0.02, h), M('rune', emit='#ffffff', emit_str=1.0))

def mine_door(seed=5):
    # The mine door (unit box): heavy timber planks, iron bands, three rune sockets.
    for k in range(5):
        boxm('plank', (-0.4 + k * 0.2, 0, 0.5), (0.19, 0.8, 1.0), M('timber' if k % 2 else 'timberdk', rough=0.85))
    for z in (0.15, 0.5, 0.85):
        boxm('band', (0, 0.42, z), (1.04, 0.04, 0.06), M('iron', rough=0.4))
    for k, z in enumerate((0.3, 0.5, 0.7)):
        blob('socket', (0, 0.44, z), (0.1, 0.03, 0.05), M('rune', emit='#ffffff', emit_str=0.8), seed + k, rough=0, sub=1)

def timber_beam(seed=6):
    # A shaft beam (unit box): a thick plank with bolt heads.
    boxm('plank', (0, 0, 0.5), (1.0, 0.8, 1.0), M('timber', rough=0.85))
    boxm('edge', (0, 0.41, 0.92), (1.0, 0.02, 0.12), M('timberdk'))
    for k in range(5): blob('bolt', (-0.4 + k * 0.2, 0.42, 0.5), (0.03, 0.02, 0.18), M('iron'), seed + k, rough=0, sub=1)

def mine_support(seed=7):
    # Background mine support: two posts, a crossbeam and a hanging lantern. About 1.4 wide, 1.6 tall.
    for x in (-0.6, 0.6): boxm('post', (x, 0, 0.8), (0.12, 0.12, 1.6), M('timberdk', rough=0.9))
    boxm('cross', (0, 0, 1.6), (1.45, 0.14, 0.14), M('timber', rough=0.9))
    for x in (-0.45, 0.45): boxm('brace', (x, 0, 1.45), (0.35, 0.08, 0.08), M('timberdk'), rot=R(35 if x < 0 else -35, 'Y'))
    cyl('chain', (0.2, 0, 1.38), 0.01, 0.01, 0.2, M('iron'), segs=4)
    cyl('lamp', (0.2, 0, 1.24), 0.06, 0.05, 0.14, hot('lamp', 3.0), segs=8)

PROPS = {'MineCap': mine_cap, 'RailTrack': rail_track, 'MineCart': mine_cart, 'RuneBlock': rune_block, 'MineDoor': mine_door,
         'TimberBeam': timber_beam, 'MineSupport': mine_support}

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
