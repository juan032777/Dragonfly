# Owlets, the Great Owl's babies: the enemy of every Earth level (P's rule: each world has its boss's babies in it).
# BabyOwl: a round puff of cream down with enormous eyes, about 1 across, origin at the centre. It flies.
# HopOwl: older, brown like its mother, about 1.3 tall, origin at its feet. It hops. Usage: python3 props_owlets.py <out>
# Blender +Y faces the camera; the level turns them. Wings are separate (shoulder at the origin, out along +X) so they can flap.
import sys, os, math, random, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
from kit import reset
import props_earth as E

P = {'down': '#e6d8bd', 'downlt': '#fff8e8', 'downdk': '#a8957a', 'brown': '#8a6038', 'browndk': '#4a2a10', 'belly': '#efdcb8', 'bar': '#a88458',
     'face': '#fff2d6', 'iris': '#ffb81c', 'pupil': '#120800', 'glint': '#ffffff', 'beak': '#e8902a', 'foot': '#e8a030', 'blush': '#f0a884'}
E.P.update(P)
M = E.M
blob, cyl, R = E.blob, E.cyl, E.R

def eye(x, y, z, r, face):
    blob('disc', (x, y - r * 0.35, z), (r * 1.4, r * 0.55, r * 1.4), M('face' if face else 'downlt', rough=0.9), 3, rough=0.02, sub=2)
    blob('iris', (x, y, z), (r, r * 0.42, r), M('iris', rough=0.15, emit=P['iris'], emit_str=1.1), 1, rough=0, sub=3)
    blob('pupil', (x * 0.93, y + r * 0.33, z), (r * 0.6, r * 0.18, r * 0.64), M('pupil', rough=0.08), 1, rough=0, sub=2)
    blob('glint', (x * 0.93 + r * 0.22, y + r * 0.5, z + r * 0.28), (r * 0.17, r * 0.05, r * 0.17), M('glint', rough=0.1, emit=P['glint'], emit_str=1.0), 1, rough=0, sub=1)

def baby_owl(seed=1):
    rnd = random.Random(seed)
    blob('body', (0, 0, 0), (0.5, 0.46, 0.49), M('down', rough=1.0), seed, rough=0.05, sub=3)
    blob('chest', (0, 0.2, -0.16), (0.36, 0.29, 0.3), M('downlt', rough=1.0), seed + 1, rough=0.04, sub=2)
    # Loose down sticking out all round, so the outline is fluffy.
    for k in range(26):
        a, h = k / 26 * math.tau, rnd.uniform(-0.32, 0.36)
        rr = math.sqrt(max(0.0, 0.25 - h * h)) * 0.98
        if math.sin(a) > 0.55 and h > -0.2: continue            # not over the face
        blob('fluff', (math.cos(a) * rr, math.sin(a) * rr * 0.92, h), (0.09, 0.09, 0.085), M(('down', 'downlt', 'downdk')[k % 3 if k % 6 == 5 else k % 2], rough=1.0), seed + k, rough=0.22, sub=1)
    for sx in (-1, 1):
        eye(sx * 0.19, 0.4, 0.1, 0.165, False)
        blob('blush', (sx * 0.33, 0.37, -0.07), (0.055, 0.03, 0.035), M('blush', rough=1.0), 1, rough=0, sub=1)
        for k in (-1, 0, 1): blob('toe', (sx * 0.14 + k * 0.045, 0.17, -0.5), (0.024, 0.05, 0.028), M('foot', rough=0.5), 1, rough=0, sub=1)
    cyl('beak', (0, 0.45, 0.03), 0.06, 0.0, 0.14, M('beak', rough=0.4), segs=6, rot=R(155, 'X'))
    for k, (dx, L) in enumerate([(0, 0.26), (-0.07, 0.18), (0.07, 0.2)]):      # the tuft that will not lie flat
        cyl('tuft', (dx * 0.6, 0.02, 0.44), 0.04, 0.0, L, M('downlt' if k == 0 else 'down', rough=1.0), segs=5, rot=R(dx * 260, 'Y'))

def baby_wing(seed=2):
    blob('wing', (0.2, 0, -0.02), (0.22, 0.05, 0.12), M('down', rough=1.0), seed, rough=0.05, sub=2)
    for k in range(4): blob('tip', (0.34 + k * 0.022, 0.01, 0.055 - k * 0.055), (0.1, 0.03, 0.04), M('downdk' if k % 2 else 'downlt', rough=1.0), seed + k, rough=0.04, sub=1)

def hop_owl(seed=5):
    blob('body', (0, 0, 0.5), (0.42, 0.38, 0.46), M('brown', rough=0.95), seed, rough=0.04, sub=3)
    blob('belly', (0, 0.19, 0.42), (0.29, 0.23, 0.33), M('belly', rough=1.0), seed + 1, rough=0.03, sub=2)
    for row in range(3):
        for k in range(3 - row % 2):
            x = (k - (2 - row % 2) / 2) * 0.13
            blob('bar', (x, 0.425 - abs(x) * 0.22 - abs(row - 1) * 0.02, 0.53 - row * 0.11), (0.045, 0.02, 0.018), M('bar'), 1, rough=0, sub=1)
    blob('head', (0, 0.03, 0.96), (0.42, 0.37, 0.32), M('brown', rough=0.95), seed + 2, rough=0.04, sub=3)
    for sx in (-1, 1):
        eye(sx * 0.165, 0.33, 0.98, 0.135, True)
        o = blob('brow', (0, 0, 0), (0.15, 0.05, 0.032), M('browndk'), 1, rough=0, sub=1)
        o.location = (sx * 0.17, 0.4, 1.12); o.rotation_euler = (0, -sx * math.radians(20), 0)       # trying hard to look stern
        cyl('ear', (sx * 0.24, 0.02, 1.14), 0.1, 0.0, 0.27, M('browndk', rough=1.0), segs=5, rot=R(sx * 24, 'Y'))
        cyl('leg', (sx * 0.16, 0.06, 0.03), 0.045, 0.05, 0.12, M('foot', rough=0.5), segs=6)
        for k in (-1, 0, 1): blob('toe', (sx * 0.16 + k * 0.06, 0.16, 0.03), (0.032, 0.08, 0.03), M('foot', rough=0.5), 1, rough=0, sub=1)
    cyl('beak', (0, 0.39, 0.92), 0.06, 0.0, 0.15, M('beak', rough=0.4), segs=6, rot=R(155, 'X'))
    for k in (-1, 0, 1): blob('tail', (k * 0.1, -0.33, 0.2), (0.07, 0.05, 0.17), M('browndk' if k else 'brown', rough=1.0), seed + k + 3, rough=0.03, sub=1)

def hop_wing(seed=7):
    blob('wing', (0.2, 0, -0.1), (0.24, 0.06, 0.19), M('brown', rough=0.95), seed, rough=0.04, sub=2)
    for k in range(4): blob('tip', (0.35 - k * 0.02, 0.01, -0.02 - k * 0.075), (0.12, 0.035, 0.045), M('browndk' if k % 2 else 'bar', rough=1.0), seed + k, rough=0.03, sub=1)

PROPS = {'BabyOwl': baby_owl, 'BabyOwlWing': baby_wing, 'HopOwl': hop_owl, 'HopOwlWing': hop_wing}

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
