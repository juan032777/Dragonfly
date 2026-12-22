# Treetop Sky Race (Earth 3D, open sky) props. One FBX per prop plus EnvMaterials.json.
# Blender +Y faces the camera (Unity -Z); Blender Z is up. Usage: python3 props_sky.py <out folder>
import sys, os, math, random, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector
from kit import reset
import props_earth as E

P = {
    'bird': '#3a3a4a', 'birdlt': '#6a6a7a', 'beak': '#ffb020', 'eye': '#ffffff',
    'pod': '#fff8e8', 'podseed': '#8a7a50', 'spoke': '#ffffff',
    'post': '#e8e0d0', 'banner': '#ff5a4a', 'bannerY': '#ffd040', 'check': '#ffffff', 'flag': '#ff4040',
    'canopy': '#3a9a30', 'canopylt': '#a8e880', 'canopydk': '#1e5a18', 'cloud': '#ffffff', 'trunk': '#6a4020',
}
E.P.update(P)
M = E.M
blob, cyl, boxm, torus_m, R = E.blob, E.cyl, E.boxm, E.torus_m, E.R

def bird(seed=1):
    # Flock bird, about 1 long along X (beak toward +X), wings out along Y? No: wings along +/-Y would face the camera; spread them along the depth so the silhouette reads from behind.
    blob('body', (0, 0, 0), (0.34, 0.13, 0.14), M('bird', rough=0.6), seed, rough=0.03, sub=2)
    blob('head', (0.3, 0, 0.06), (0.11, 0.1, 0.1), M('bird'), seed + 1, rough=0.03, sub=2)
    cyl('beak', (0.38, 0, 0.05), 0.04, 0.0, 0.12, M('beak'), segs=6, rot=R(90, 'Y'))
    for sy in (-1, 1):
        blob('wing', (-0.02, 0.32 * sy, 0.08), (0.16, 0.3, 0.03), M('birdlt', rough=0.6), seed + 2, rough=0.05, sub=1)
        blob('eye', (0.36, 0.07 * sy, 0.1), (0.025, 0.015, 0.025), M('eye'), seed, rough=0.0, sub=1)
    blob('tail', (-0.38, 0, 0.02), (0.12, 0.08, 0.02), M('bird'), seed + 3, rough=0.05, sub=1)

def seed_pod(seed=2):
    # Drifting dandelion seed: a small seed with a sphere of fine white spokes, radius about 0.5.
    blob('seed', (0, 0, 0), (0.08, 0.08, 0.08), M('podseed'), seed, rough=0.02, sub=1)
    for k in range(26):
        u = (k + 0.5) / 26; th = math.acos(1 - 2 * u); ph = k * 2.399
        d = Vector((math.sin(th) * math.cos(ph), math.sin(th) * math.sin(ph), math.cos(th)))
        rot = d.to_track_quat('Z', 'Y').to_matrix().to_4x4()
        cyl('spoke', tuple(d * 0.06), 0.008, 0.008, 0.4, M('spoke', emit='#ffffff', emit_str=0.4), segs=4, rot=rot)
        blob('tuft', tuple(d * 0.47), (0.04, 0.04, 0.04), M('pod', emit='#ffffff', emit_str=0.6), seed + k, rough=0.0, sub=1)

def race_gate(seed=3):
    # Race gate (unit box: posts at x = +/-0.5 from z 0 to 1), a checkered banner across the top and two flags.
    for sx in (-1, 1):
        cyl('post', (0.5 * sx, 0, 0), 0.025, 0.025, 1.08, M('post', rough=0.4), segs=8)
        blob('flag', (0.5 * sx + 0.08, 0, 1.12), (0.08, 0.01, 0.05), M('flag'), seed + (1 if sx > 0 else 0), rough=0.02, sub=1)
    boxm('banner', (0, 0, 1.0), (1.0, 0.04, 0.13), M('banner', emit=P['banner'], emit_str=0.3))
    for k in range(8):
        boxm('check', (-0.4375 + k * 0.125, 0.022, 1.0 + (0.033 if k % 2 else -0.033)), (0.125, 0.005, 0.065), M('check' if k % 2 == 0 else 'bannerY', emit='#ffffff', emit_str=0.2))

def canopy(seed=4):
    # A round treetop poking out of the forest roof, about 1 wide, resting on its origin.
    rnd = random.Random(seed)
    for k, (x, y, z, r) in enumerate([(0, 0, 0.35, 0.42), (-0.28, 0.1, 0.22, 0.3), (0.3, -0.05, 0.2, 0.3), (0.05, 0.2, 0.55, 0.25)]):
        blob('puff', (x, y, z), (r, r, r * 0.85), M(['canopy', 'canopylt', 'canopy', 'canopydk'][k], rough=0.8), seed + k, rough=0.18, sub=1)

def spire(seed=6):
    # A tall tree spire rising out of the canopy: thin trunk from z 0 to 1, round crown (radius about 0.26) at the top.
    cyl('trunk', (0, 0, -0.1), 0.045, 0.03, 1.05, M('trunk', rough=0.85), segs=8, seed=seed, rough=0.01)
    for k, (x, z, r, c) in enumerate([(-0.12, 0.95, 0.19, 'canopy'), (0.12, 0.94, 0.18, 'canopy'), (0, 1.03, 0.26, 'canopylt'), (0.02, 0.9, 0.17, 'canopydk')]):
        blob('crown', (x, 0, z), (r, r, r * 0.9), M(c, rough=0.8), seed + k, rough=0.15, sub=1)
    for k in range(3):
        cyl('limb', (0, 0, 0.55 + k * 0.12), 0.012, 0.006, 0.18, M('trunk'), segs=5, rot=R(60 if k % 2 else -60, 'Y'))

def cloud(seed=5):
    for k, (x, z, r) in enumerate([(0, 0.2, 0.5), (-0.55, 0.05, 0.35), (0.55, 0.08, 0.38), (0.2, 0.45, 0.32)]):
        blob('puff', (x, 0, z), (r, r * 0.7, r * 0.75), M('cloud', emit='#ffffff', emit_str=0.25, rough=0.9), seed + k, rough=0.1, sub=2)

PROPS = {'Bird': bird, 'SeedPod': seed_pod, 'RaceGate': race_gate, 'Canopy': canopy, 'Cloud': cloud, 'Spire': spire}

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
