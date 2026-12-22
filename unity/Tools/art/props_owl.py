# The Great Owl (Earth boss) props. One FBX per prop plus EnvMaterials.json.
# Blender +Y faces the camera (Unity -Z); Blender Z is up. Usage: python3 props_owl.py <out folder>
# GreatOwl: body + head, about 2 tall, origin at the body centre, facing the camera. OwlWing: one wing from the
# shoulder (origin) out along +X, about 1.6 long; the level mirrors it for the left wing and flaps it.
import sys, os, math, random, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
from mathutils import Vector
from kit import reset
import props_earth as E

P = {
    'owlbody': '#5a4018', 'owllt': '#8a6a30', 'owldk': '#2a1a08', 'owlhead': '#6a4818', 'owlface': '#aa8840',
    'owlbelly': '#a8885a', 'beak': '#cc8820', 'eye': '#ffaa00', 'pupil': '#1a0c04', 'talon': '#3a2808',
    'feathertip': '#e8d8b0', 'quill': '#f0e0c0',
}
E.P.update(P)
M = E.M
blob, cyl, boxm, torus_m, R = E.blob, E.cyl, E.boxm, E.torus_m, E.R

def great_owl(seed=1, calm=False):
    rnd = random.Random(seed)
    blob('body', (0, 0, 0), (0.62, 0.55, 0.78), M('owlbody', rough=0.9), seed, rough=0.08, sub=3)
    blob('belly', (0, 0.32, -0.08), (0.42, 0.28, 0.58), M('owlbelly', rough=0.95), seed + 1, rough=0.05, sub=2)
    # Belly chevrons (barred feathers).
    for row in range(4):
        for k in range(3 - row % 2):
            x = (k - (2 - row % 2) / 2) * 0.17
            blob('bar', (x, 0.56, 0.2 - row * 0.16), (0.06, 0.02, 0.025), M('owldk'), seed + row * 7 + k, rough=0.0, sub=1)
    # Head with facial disc, ear tufts, big amber eyes and a hooked beak.
    blob('head', (0, 0.05, 0.98), (0.56, 0.5, 0.46), M('owlhead', rough=0.9), seed + 2, rough=0.06, sub=3)
    for sx in (-1, 1):
        blob('disc', (sx * 0.2, 0.38, 0.98), (0.22, 0.1, 0.24), M('owlface', rough=0.9), seed + 3, rough=0.03, sub=2)
        blob('eye', (sx * 0.2, 0.47, 1.0), (0.13, 0.05, 0.13), M('eye', emit=P['eye'], emit_str=2.5, rough=0.2), seed, rough=0.0, sub=2)
        blob('pupil', (sx * 0.2, 0.52, 1.0), (0.06, 0.02, 0.07), M('pupil', rough=0.1), seed, rough=0.0, sub=2)
        o = blob('brow', (0, 0, 0), (0.19, 0.05, 0.045), M('owldk'), seed, rough=0.0, sub=1)
        if calm:
            # Soft: brows raised and sloping down at the outer ends, heavy lids half over the eyes.
            o.location = (sx * 0.21, 0.46, 1.2); o.rotation_euler = (0, sx * math.radians(14), 0)
            lid = blob('lid', (0, 0, 0), (0.15, 0.06, 0.08), M('owlhead', rough=0.9), seed, rough=0.0, sub=2)
            lid.location = (sx * 0.2, 0.5, 1.07)
        else:
            o.location = (sx * 0.2, 0.47, 1.15); o.rotation_euler = (0, -sx * math.radians(22), 0)   # stern, slanting in
        # Ear tufts swept up and out.
        for k in range(3):
            cyl('tuft', (sx * (0.3 + k * 0.05), 0.0, 1.3 + k * 0.02), 0.07 - k * 0.015, 0.0, 0.42 - k * 0.08, M('owldk' if k == 0 else 'owlbody'), segs=5, rot=R(sx * (-28 - k * 8), 'Y'))
        # Talons.
        for k in range(3):
            cyl('talon', (sx * 0.22 + (k - 1) * 0.07, 0.25, -0.78), 0.03, 0.008, 0.18, M('talon', rough=0.4), segs=5, rot=R(150, 'X'))
        # Folded wing edges at the sides of the body.
        blob('side', (sx * 0.55, -0.05, -0.05), (0.18, 0.4, 0.62), M('owllt', rough=0.9), seed + 5, rough=0.06, sub=2)
    cyl('beak', (0, 0.52, 0.9), 0.07, 0.0, 0.18, M('beak', rough=0.4), segs=6, rot=R(160, 'X'))
    # Tail fan.
    for k in range(5):
        a = (k - 2) * 14
        blob('tail', (math.sin(math.radians(a)) * 0.25, -0.35, -0.82 - abs(k - 2) * 0.02), (0.08, 0.05, 0.28), M('owldk' if k % 2 else 'owlbody'), seed + 20 + k, rough=0.02, sub=1)

def owl_wing(seed=2):
    # Shoulder at the origin; the wing spreads along +X, primaries fanning at the tip. Thin in Y.
    blob('arm', (0.35, 0, 0), (0.42, 0.08, 0.2), M('owlbody', rough=0.9), seed, rough=0.05, sub=2)
    blob('coverts', (0.55, 0.02, -0.12), (0.45, 0.06, 0.2), M('owllt', rough=0.9), seed + 1, rough=0.05, sub=2)
    for k in range(7):
        a = 20 - k * 14
        L = 0.75 - abs(k - 2) * 0.05
        x0 = 0.75 + k * 0.05
        mat = M('feathertip' if k % 3 == 2 else ('owldk' if k % 2 else 'owlbody'), rough=0.9)
        o = blob('primary', (0, 0, 0), (L * 0.5, 0.025, 0.08), mat, seed + 10 + k, rough=0.02, sub=1)
        o.location = (x0 + math.cos(math.radians(a)) * L * 0.5, 0.01 * k, math.sin(math.radians(a)) * L * 0.5 - 0.05)
        o.rotation_euler = (0, -math.radians(a), 0)

def owl_feather(seed=3):
    # A thrown feather pointing along +X, about 1 long, with a glowing quill so it reads as a danger.
    blob('vane', (0, 0, 0), (0.5, 0.03, 0.13), M('owllt', rough=0.8), seed, rough=0.02, sub=2)
    blob('tip', (0.35, 0, 0), (0.15, 0.035, 0.1), M('feathertip'), seed, rough=0.0, sub=1)
    cyl('quill', (-0.55, 0, 0), 0.02, 0.012, 1.1, M('quill', emit='#ffb060', emit_str=1.5), segs=5, rot=R(90, 'Y'))

PROPS = {'GreatOwl': great_owl, 'GreatOwlCalm': lambda: great_owl(calm=True), 'OwlWing': owl_wing, 'OwlFeather': owl_feather}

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
