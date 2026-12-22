# Lava Tube Run (Fire Realm f8, 3D tunnel) props. One FBX per prop plus EnvMaterials.json. Usage: python3 props_lavatube.py <out>
import sys, os, math, random, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
from kit import reset
import props_earth as E
import props_fire as F

P = dict(F.P)
P.update({'iron': '#3a2a22', 'ironlt': '#6a4a30', 'glass': '#4a3a2a', 'glasslit': '#ffcc60', 'crystal': '#ff7a20', 'crystalhot': '#ffd070'})
E.P.update(P)
M = E.M
blob, cyl, boxm, R = E.blob, E.cyl, E.boxm, E.R
lava_m = F.lava_m

def basalt_beam(seed=1):
    # A rock bar crossing the tunnel (like the hollow tree's roots): along X, 1 long, about 1 thick, glowing seams.
    rnd = random.Random(seed)
    cyl('core', (-0.5, 0, 0), 0.42, 0.4, 1.0, M('basalt', rough=0.95), segs=6, rot=R(90, 'Y'), seed=seed, rough=0.05)
    for k in range(8):
        x = -0.45 + k * 0.13
        blob('lump', (x, rnd.uniform(-0.25, 0.25), rnd.uniform(-0.3, 0.35)), (0.09, 0.25, 0.22), M('basaltdk' if k % 2 else 'basaltlt', rough=0.95), seed + 20 + k, rough=0.25, sub=1)
        if rnd.random() < 0.55:
            o = blob('seam', (0, 0, 0), (0.1, 0.02, 0.025), lava_m(False, 3.0), seed + 40 + k, rough=0.1, sub=1)
            o.location = (x, 0.41, rnd.uniform(-0.2, 0.2)); o.rotation_euler = (0, rnd.uniform(-0.6, 0.6), 0)

def ember_crystal(seed=2):
    # Glowing crystals growing out of the tunnel wall (along +Z from the wall), on a basalt base.
    rnd = random.Random(seed)
    blob('base', (0, 0, 0.02), (0.3, 0.3, 0.08), M('basaltdk'), seed, rough=0.3, sub=1)
    for k in range(5):
        h = rnd.uniform(0.25, 0.6)
        o = cyl('xtal', (rnd.uniform(-0.15, 0.15), rnd.uniform(-0.15, 0.15), 0), 0.06, 0.0, h, M('crystal' if k % 2 else 'crystalhot', emit=P['crystal' if k % 2 else 'crystalhot'], emit_str=2.2, rough=0.1), segs=6, smooth=False, rot=R(rnd.uniform(-30, 30), 'Y'))

def lantern(seed=3):
    # The old lava-tube lantern: iron cage around a glass body, a hook on top. About 0.5 wide, 0.8 tall, centre at 0.
    cyl('hook', (0, 0, 0.3), 0.02, 0.02, 0.22, M('iron'), segs=6)
    cyl('cap', (0, 0, 0.22), 0.2, 0.08, 0.1, M('iron', rough=0.6), segs=8)
    cyl('glass', (0, 0, -0.22), 0.16, 0.16, 0.44, M('glass', rough=0.2), segs=8)
    cyl('base', (0, 0, -0.3), 0.12, 0.2, 0.08, M('iron', rough=0.6), segs=8)
    for k in range(4):
        a = k / 4 * 2 * math.pi + math.pi / 4
        cyl('bar', (math.cos(a) * 0.17, math.sin(a) * 0.17, -0.24), 0.018, 0.018, 0.48, M('ironlt'), segs=5)

PROPS = {'BasaltBeam': basalt_beam, 'EmberCrystal': ember_crystal, 'Lantern': lantern}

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
