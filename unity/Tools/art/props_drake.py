# The Inferno Drake (Fire Realm boss f6) and its volcano-throat chase. One FBX per prop plus EnvMaterials.json.
# Usage: python3 props_drake.py <out>.  Blender +Y faces the camera (Unity -Z); Blender +X is screen LEFT in Unity, so the head
# turns toward +X, at Nyx. InfernoDrake: about 2.6 tall, origin at the chest. DrakeWing: from the shoulder (origin) out along
# +X, about 2 long; the level mirrors it and flaps it. ThroatSpike grows along +X (0 at the rock, 1 at the tip).
import sys, os, math, random, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector
from kit import reset
import props_earth as E

P = {'scale': '#7a1a12', 'scalelt': '#a83018', 'scaledk': '#300a0c', 'plate': '#e08a30', 'platedk': '#a04a18', 'horn': '#e8c890',
     'hornlow': '#6a4030', 'membrane': '#c84a14', 'bone': '#4a1410', 'eye': '#ffd030', 'pupil': '#1a0404', 'maw': '#ff6a10',
     'mawhot': '#ffe080', 'fang': '#fff0d0', 'claw': '#1a1012', 'rock': '#4a2220', 'rockdk': '#241012', 'seam': '#ff6a1a'}
E.P.update(P)
M = E.M
blob, cyl, R = E.blob, E.cyl, E.R
def hot(c, s=3.0): return M(c, emit=P[c], emit_str=s, rough=0.3)

def seg(name, a, b, r1, r2, material, segs=10):
    # Tapered cylinder from point a to b.
    a, b = Vector(a), Vector(b); d = b - a
    return cyl(name, a, r1, r2, d.length, material, segs=segs, rot=d.to_track_quat('Z', 'Y').to_matrix())

def inferno_drake(seed=1):
    sc, lt, dk = M('scale', rough=0.45), M('scalelt', rough=0.45), M('scaledk', rough=0.6)
    # Chest and belly with glowing cracks between the plates.
    blob('chest', (0, 0, 0), (0.52, 0.46, 0.56), sc, seed, rough=0.05, sub=3)
    blob('hips', (-0.12, -0.05, -0.55), (0.4, 0.38, 0.42), sc, seed + 1, rough=0.05, sub=3)
    blob('ember', (0.05, 0.12, -0.12), (0.31, 0.38, 0.5), hot('maw', 1.5), seed, rough=0.0, sub=3)
    for k in range(6):
        z = 0.32 - k * 0.19; w = 0.36 - abs(k - 2) * 0.035
        blob('plate', (0.05 - k * 0.02, 0.36 - abs(k - 2) * 0.025, z), (w, 0.17, 0.092), M('plate' if k % 2 == 0 else 'platedk', rough=0.45), seed + 2 + k, rough=0.02, sub=2)
    # S-curved neck up and over toward the left, plated in front, spined behind.
    N = [(0.0, 0.05, 0.4), (-0.14, 0.02, 0.72), (-0.12, 0.05, 1.04), (0.08, 0.12, 1.28), (0.32, 0.18, 1.38)]
    for k in range(4):
        for j in range(3):
            f = j / 3; p = Vector(N[k]).lerp(Vector(N[k + 1]), f); rr = 0.27 - (k + f) * 0.028
            blob('neck', p, (rr, rr, rr * 0.9), sc if (k * 3 + j) % 2 else lt, seed + 20 + k * 3 + j, rough=0.04, sub=2)
        p = Vector(N[k]).lerp(Vector(N[k + 1]), 0.5)
        seg('spine', p + Vector((-0.16, -0.08, 0.06)), p + Vector((-0.38, -0.14, 0.2)), 0.06, 0.0, M('horn', rough=0.5), segs=6)
    # Head: wedge skull and long snout toward +X, open jaws with fire inside.
    h = Vector((0.5, 0.22, 1.42))
    blob('skull', h, (0.27, 0.22, 0.2), sc, seed + 40, rough=0.04, sub=3)
    blob('snout', h + Vector((0.32, 0.03, -0.01)), (0.27, 0.15, 0.1), lt, seed + 41, rough=0.04, sub=2)
    o = blob('jaw', (0, 0, 0), (0.25, 0.12, 0.05), dk, seed + 42, rough=0.03, sub=2)
    o.location = h + Vector((0.25, 0.03, -0.2)); o.rotation_euler = (0, math.radians(20), 0)
    blob('mawglow', h + Vector((0.24, 0.03, -0.1)), (0.22, 0.09, 0.055), hot('maw', 3.5), seed, rough=0, sub=2)
    blob('mawhot', h + Vector((0.36, 0.05, -0.11)), (0.1, 0.06, 0.035), hot('mawhot', 4.0), seed, rough=0, sub=2)
    for k in range(4):
        for sy in (-1, 1):
            q = h + Vector((0.2 + k * 0.1, 0.03 + sy * 0.09, -0.07)); seg('fang', q, q + Vector((0, 0, -0.09)), 0.022, 0.0, M('fang', rough=0.3), segs=5)
    for sy in (-1, 1):
        blob('brow', h + Vector((0.12, sy * 0.15, 0.13)), (0.15, 0.06, 0.045), dk, seed + 43, rough=0.03, sub=1)
        blob('eye', h + Vector((0.15, sy * 0.185, 0.07)), (0.065, 0.03, 0.045), hot('eye', 3.5), seed, rough=0, sub=2)
        blob('pupil', h + Vector((0.165, sy * 0.21, 0.07)), (0.014, 0.012, 0.038), M('pupil'), seed, rough=0, sub=1)
        blob('nostril', h + Vector((0.53, 0.03 + sy * 0.07, 0.05)), (0.03, 0.02, 0.02), hot('seam', 2.5), seed, rough=0, sub=1)
        # Two-part horns sweeping back, and cheek spikes.
        a = h + Vector((-0.08, sy * 0.13, 0.13)); b = a + Vector((-0.3, sy * 0.1, 0.2)); c = b + Vector((-0.2, sy * 0.05, 0.33))
        seg('horn', a, b, 0.075, 0.05, M('hornlow', rough=0.5), segs=8); seg('horn2', b, c, 0.05, 0.0, M('horn', rough=0.4), segs=8)
        for k in range(2): seg('cheek', h + Vector((-0.05, sy * 0.17, -0.02 - k * 0.1)), h + Vector((-0.32, sy * 0.3, 0.02 - k * 0.14)), 0.04, 0.0, M('horn', rough=0.5), segs=5)
    # Arms with claws reaching forward, haunches and feet.
    for sx in (-1, 1):
        seg('arm', (sx * 0.42, 0.18, 0.12), (sx * 0.62, 0.42, -0.2), 0.13, 0.08, sc); seg('fore', (sx * 0.62, 0.42, -0.2), (sx * 0.5, 0.66, -0.08), 0.08, 0.06, dk)
        for k in range(3): seg('claw', (sx * 0.5 + (k - 1) * 0.06, 0.66, -0.08), (sx * 0.46 + (k - 1) * 0.09, 0.8, -0.2), 0.03, 0.0, M('horn', rough=0.4), segs=5)
        blob('haunch', (-0.12 + sx * 0.36, 0.05, -0.72), (0.2, 0.27, 0.28), lt, seed + 50, rough=0.04, sub=2)
        blob('foot', (-0.12 + sx * 0.4, 0.3, -1.0), (0.12, 0.2, 0.07), dk, seed + 51, rough=0.03, sub=2)
        for k in range(3): seg('toe', (-0.12 + sx * 0.4 + (k - 1) * 0.08, 0.44, -1.0), (-0.12 + sx * 0.4 + (k - 1) * 0.1, 0.58, -1.08), 0.03, 0.0, M('horn', rough=0.4), segs=5)
    # Tail curling down and away to the right, with a burning blade at the end.
    T = [(-0.25 - 0.95 * math.sin(k / 23 * 2.0), -0.15, -0.8 - 0.55 * math.sin(k / 23 * 3.1) + 0.4 * (k / 23) ** 2) for k in range(24)]
    for k, p in enumerate(T):
        r = 0.24 * (1 - k / 32); blob('tail', p, (r, r, r), sc if (k // 2) % 2 else dk, seed + 60 + k, rough=0.04, sub=2)
        if k % 4 == 0 and k > 3: seg('tspine', Vector(p) + Vector((0, 0, r * 0.7)), Vector(p) + Vector((-0.06, 0, r + 0.12)), 0.035, 0.0, M('horn', rough=0.5), segs=5)
    e = Vector(T[-1]); d = (e - Vector(T[-2])).normalized()
    for sx in (-1, 0, 1): seg('blade', e, e + d * 0.4 + Vector((sx * 0.16, 0, abs(sx) * -0.05)), 0.07, 0.0, hot('seam', 2.2), segs=5)

def drake_wing(seed=2):
    # Shoulder at the origin; arm up and out along +X, four finger bones fanning down, membrane stretched between them.
    bone, w = M('bone', rough=0.5), Vector((0.85, 0, 0.62))
    seg('upper', (0, 0, 0), w, 0.1, 0.06, bone); seg('thumb', w, w + Vector((0.02, 0.02, 0.26)), 0.045, 0.0, M('horn', rough=0.4), segs=6)
    tips = [Vector((2.05, 0, 0.5)), Vector((1.85, 0, -0.2)), Vector((1.35, 0, -0.62)), Vector((0.72, 0, -0.75)), Vector((0.05, 0, -0.5))]
    for t in tips[:4]:
        mid = w.lerp(t, 0.5) + Vector((0, 0.06, 0.05)); seg('finger', w, mid, 0.05, 0.035, bone, segs=6); seg('finger2', mid, t, 0.035, 0.006, bone, segs=6)
    # Membrane panels with a scalloped trailing edge, doubled so both sides show.
    for side in (0.012, -0.012):
        bm = bmesh.new()
        for a, b in zip(tips[:-1], tips[1:]):
            root = w if b is not tips[-1] else w
            edge = [a.lerp(b, k / 6) + (w - (a + b) / 2) * 0.16 * math.sin(k / 6 * math.pi) for k in range(7)]
            c = bm.verts.new(root + Vector((0, side, 0))); vs = [bm.verts.new(q + Vector((0, side, 0))) for q in edge]
            for q, r in zip(vs[:-1], vs[1:]): bm.faces.new((c, q, r) if side > 0 else (c, r, q))
        c = bm.verts.new(w + Vector((0, side, 0))); q = bm.verts.new(tips[-1] + Vector((0, side, 0))); r = bm.verts.new((0, side, 0)); bm.faces.new((c, q, r) if side > 0 else (c, r, q))
        E.obj_from_bm('membrane', bm, M('membrane', emit=P['membrane'], emit_str=0.35, rough=0.6))

def drake_fireball(seed=3):
    # A spat fireball flying along +X, about 1 long: white-hot core, crusted front, a tail of flame.
    blob('core', (0.2, 0, 0), (0.26, 0.26, 0.26), hot('mawhot', 4.0), seed, rough=0.05, sub=2)
    for k in range(5):
        a = k / 5 * math.tau
        blob('crust', (0.26, math.cos(a) * 0.19, math.sin(a) * 0.19), (0.13, 0.1, 0.1), M('rockdk', rough=0.9), seed + k, rough=0.25, sub=1)
        seg('flame', (0.12, math.cos(a) * 0.14, math.sin(a) * 0.14), (-0.55 + (k % 2) * 0.15, math.cos(a) * 0.05, math.sin(a) * 0.05), 0.12, 0.0, hot('maw', 3.0), segs=6)

def throat_spike(seed=4, small=False):
    # A basalt spike out of the throat's rock pillar along +X, about 0.1 thick at the base like the tree's branch, molten at the tip.
    rnd = random.Random(seed)
    cyl('spike', (0, 0, 0), 0.12, 0.03, 1.0, M('rock', rough=0.9), segs=6, rot=R(90, 'Y'), seed=seed, rough=0.03)
    for k in range(3 if small else 6):
        x = 0.1 + k * 0.13; a = rnd.uniform(0, 6.28)
        seg('shard', (x, 0, 0), (x + 0.14, math.cos(a) * 0.17, math.sin(a) * 0.15), 0.06, 0.0, M('rockdk', rough=0.9), segs=5)
    for k in range(4): blob('seam', (0.2 + k * 0.17, 0.085 - k * 0.014, 0.02 * (-1) ** k), (0.07, 0.015, 0.015), hot('seam', 2.6), seed + k, rough=0.1, sub=1)
    blob('tip', (0.98, 0, 0), (0.05, 0.035, 0.035), hot('mawhot', 3.0), seed, rough=0.05, sub=1)

def flame_veil(seed=5):
    # A sheet of fire across a square about 1 x 1 in the X-Z plane (stands where the tree level has a spider web).
    rnd = random.Random(seed)
    for k in range(9):
        x = -0.4 + k * 0.1; t = 0.5 - rnd.random() * 0.18
        seg('tongue', (x, rnd.uniform(-0.03, 0.03), -0.5), (x + rnd.uniform(-0.06, 0.06), 0, t), 0.085, 0.0, hot('maw', 2.6), segs=6)
        if k % 2: seg('inner', (x, 0.05, -0.5), (x + rnd.uniform(-0.04, 0.04), 0.05, t * 0.4), 0.05, 0.0, hot('mawhot', 3.2), segs=6)
    for k in range(6): blob('base', (-0.42 + k * 0.17, 0, -0.5), (0.11, 0.1, 0.06), M('rockdk', rough=0.95), seed + k, rough=0.3, sub=1)

PROPS = {'InfernoDrake': inferno_drake, 'DrakeWing': drake_wing, 'DrakeFireball': drake_fireball, 'ThroatSpike': throat_spike,
         'ThroatSpikeSmall': lambda: throat_spike(9, True), 'FlameVeil': flame_veil}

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
