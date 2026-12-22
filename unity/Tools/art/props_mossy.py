# Mossy Trail (Earth level 10, on foot) props. Moonlit and mossy, in the HTML Earth palette. One FBX per prop plus
# EnvMaterials.json. Blender +X becomes screen left in the level; Blender +Y faces the camera.
# Box-like props are built as a unit box (x -0.5..0.5, depth y -0.5..0.5, height z 0..1) so the level can stretch
# them over the HTML rectangles (OnFootTestLevel.Dress). Usage: python3 props_mossy.py <out folder>
import sys, os, math, random, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix
from kit import reset
import props_earth as E

P = {
    'bark': '#5e3416', 'bark2': '#8a5a30', 'barkdk': '#2a1508', 'wood': '#a8743c', 'woodlt': '#d6a35a', 'rings': '#c89458',
    'moss': '#4f9a2c', 'mosslt': '#7ed05a', 'leaf': '#2f8c24', 'grass': '#2c6420', 'grasslt': '#4e9a38', 'soil': '#3a2414',
    'stone': '#5f675a', 'stonedk': '#3c423a', 'iron': '#3c434c', 'rune': '#7dffb0', 'silk': '#f4f6ff', 'spider': '#e8e8f0',
    'spidereye': '#202030', 'perch': '#a04ce8', 'petal': '#d8a8ff', 'acorn': '#8a5a24', 'acorncap': '#5a3a18',
    'thorn': '#c03040', 'sand': '#c8a868', 'sandlt': '#e0c890', 'palm': '#8a6a3a', 'palmdk': '#5a4020', 'frond': '#3a8a30', 'coco': '#6a4020', 'crab': '#e05a3a', 'crabdk': '#a03020', 'sea': '#2a6a9a', 'foam': '#e8f4ff', 'shell': '#f0d8c8', 'star': '#ff8a50', 'weed': '#2a6a4a', 'lily': '#3c8a2c', 'lilylt': '#6cc04a', 'lotus': '#ff9ad0', 'reed': '#4a6a28', 'cattail': '#5a3418', 'skim': '#d07020', 'skimwing': '#d8f0ff', 'bramble': '#3a5a20', 'banner': '#a04ce8', 'pole': '#d8d0c0', 'glow': '#ffe08a',
    'cave': '#3e3850', 'cavedk': '#241f30', 'cavelt': '#5a5270', 'crystal': '#60e0ff', 'glowmoss': '#7dff9a', 'stem': '#d8d0c0', 'shroomcap': '#ffffff', 'shroomdot': '#ffffff', 'leaflift': '#3a9a30', 'leafvein': '#7ed05a',
    'enchgrass': '#3a4a8a', 'enchgrasslt': '#6a7ad0', 'moonslab': '#e8e4ff', 'moonedge': '#8a90d8', 'wisp': '#e8fff8', 'wispglow': '#80ffe0', 'wispeye': '#204050',
    'ringcap': '#ffffff', 'archstone': '#4a4470', 'archrune': '#78ffdc', 'spirit': '#b090ff', 'enchbark': '#2a2050', 'enchleaf': '#60e0c0', 'enchleaf2': '#c080f0', 'pinkglow': '#ffb0e8',
}
E.P.update(P)
M = E.M
blob, cyl, boxm, torus_m, R = E.blob, E.cyl, E.boxm, E.torus_m, E.R

def moss_cap(y0, w, seed, n=7, z=1.0, depth=0.5):
    rnd = random.Random(seed)
    for k in range(n):
        x = -w / 2 + (k + 0.5) * w / n + rnd.uniform(-0.03, 0.03)
        blob('moss', (x, rnd.uniform(-depth * 0.6, depth * 0.6), z), (w / n * 0.75, depth * 0.35, 0.06), M('moss'), seed + k, rough=0.25, sub=1)

def stump(seed=1):
    cyl('trunk', (0, 0, 0), 0.5, 0.44, 1.0, M('bark', rough=0.8), segs=14, seed=seed, rough=0.04)
    for k in range(10):   # bark ridges
        a = k / 10 * 2 * math.pi
        boxm('ridge', (math.cos(a) * 0.46, math.sin(a) * 0.46, 0.48), (0.05, 0.05, 0.92), M('barkdk'), rot=R(math.degrees(a), 'Z'))
    cyl('top', (0, 0, 0.99), 0.43, 0.43, 0.03, M('rings', rough=0.6), segs=20)
    for r in (0.3, 0.18, 0.08):
        torus_m('ring', Vector((0, 0, 1.025)), r, 0.008, M('bark2'), maj=20, mnr=4)
    for k in range(5):   # roots
        a = k / 5 * 2 * math.pi + 0.4
        blob('root', (math.cos(a) * 0.5, math.sin(a) * 0.5, 0.05), (0.14, 0.1, 0.08), M('bark'), seed + k, rough=0.2, sub=1)
    moss_cap(0, 0.9, seed + 10, n=5, z=0.97, depth=0.45)
    blob('cap', (0.32, 0.38, 0.35), (0.09, 0.05, 0.04), M('mushcap', color='#7dff5a', emit='#7dff5a', emit_str=0.6), seed, rough=0.0, sub=1)

def trunk(seed=2):
    # A slab of giant tree trunk; the level stretches it very tall.
    boxm('core', (0, 0, 0.5), (1.0, 0.8, 1.0), M('bark', rough=0.85))
    rnd = random.Random(seed)
    for k in range(9):
        x = -0.45 + k * 0.1125
        boxm('ridge', (x, 0.41, 0.5), (0.05, 0.06, 1.0), M('barkdk' if k % 2 else 'bark2'))
    for k in range(6):
        blob('moss', (rnd.uniform(-0.4, 0.4), 0.42, rnd.uniform(0.1, 0.95)), (0.12, 0.03, 0.03), M('moss'), seed + k, rough=0.3, sub=1)

def branch(seed=3):
    cyl('log', (-0.5, 0, 0.5), 0.5, 0.45, 1.0, M('bark', rough=0.8), segs=10, rot=R(90, 'Y'), seed=seed, rough=0.03)
    moss_cap(0, 1.0, seed, n=8, z=0.95, depth=0.4)
    rnd = random.Random(seed)
    for k in range(4):
        x = rnd.uniform(-0.4, 0.4)
        blob('leaves', (x, rnd.uniform(-0.2, 0.2), 1.05), (0.08, 0.12, 0.05), M('leaf'), seed + k, rough=0.3, sub=1)

def grass_cap(seed=4):
    # Grassy lip for the top of ground and ledges: 1 wide, about 1 tall; the level keeps it thin.
    boxm('turf', (0, 0, 0.55), (1.0, 1.0, 0.5), M('grass', rough=0.9))
    rnd = random.Random(seed)
    for k in range(18):
        x = -0.5 + (k + 0.5) / 18
        blob('lip', (x, 0.48, 0.32), (0.04, 0.05, 0.22), M('grass'), seed + k, rough=0.2, sub=1)
        if k % 3 == 0:
            blob('tuft', (x, rnd.uniform(-0.3, 0.45), 0.85), (0.02, 0.02, 0.18), M('grasslt'), seed + 30 + k, rough=0.0, sub=1)

def crate(seed=5):
    boxm('box', (0, 0, 0.5), (0.96, 0.96, 0.96), M('wood', rough=0.6))
    for z in (0.06, 0.94):
        for y in (-0.49, 0.49):
            boxm('rim', (0, y, z), (1.0, 0.04, 0.1), M('bark2'))
    for x in (-0.47, 0.47):
        boxm('post', (x, 0.49, 0.5), (0.08, 0.04, 0.98), M('bark2'))
    boxm('brace', (0, 0.5, 0.5), (1.15, 0.03, 0.1), M('bark2'), rot=R(45, 'Y'))
    boxm('brace2', (0, 0.5, 0.5), (1.15, 0.03, 0.1), M('bark2'), rot=R(-45, 'Y'))

def stone_block(seed=6):
    blob('stone', (0, 0, 0.5), (0.5, 0.5, 0.5), M('stone', rough=0.85), seed, rough=0.04, sub=1)
    boxm('core', (0, 0, 0.5), (0.94, 0.94, 0.94), M('stone', rough=0.85))
    blob('moss', (0.1, 0.1, 0.98), (0.35, 0.35, 0.05), M('moss'), seed, rough=0.3, sub=1)

def boulder(seed=7):
    blob('rock', (0, 0, 0.5), (0.5, 0.5, 0.5), M('stone', rough=0.9), seed, rough=0.12, sub=2)
    blob('moss', (0, 0.05, 0.85), (0.38, 0.38, 0.16), M('moss'), seed + 1, rough=0.3, sub=1)
    blob('lichen', (0.25, 0.35, 0.45), (0.12, 0.05, 0.1), M('mosslt'), seed + 2, rough=0.2, sub=1)

def gate(seed=8):
    boxm('slab', (0, 0, 0.5), (1.0, 0.7, 1.0), M('stonedk', rough=0.9))
    for z in (0.12, 0.37, 0.62, 0.87):
        boxm('band', (0, 0.36, z), (1.06, 0.05, 0.035), M('iron', metal=0.8, rough=0.35))
    for z in (0.25, 0.5, 0.75):
        blob('rune', (0, 0.37, z), (0.18, 0.01, 0.02), M('rune', emit=P['rune'], emit_str=1.4), seed, rough=0.0, sub=1)

def plate(seed=9):
    cyl('slab', (0, 0, 0), 0.5, 0.48, 1.0, M('stone', rough=0.7), segs=24)
    torus_m('runes', Vector((0, 0, 1.0)), 0.36, 0.03, M('rune'), maj=28, mnr=4)

def spider(seed=10):
    fur = M('spider', rough=0.9)
    blob('body', (0, 0, 0.05), (0.28, 0.25, 0.24), fur, seed, rough=0.15, sub=2)
    blob('head', (0, 0.18, 0.12), (0.15, 0.13, 0.13), fur, seed + 1, rough=0.1, sub=2)
    for sx in (-1, 1):
        blob('eye', (0.06 * sx, 0.3, 0.17), (0.035, 0.02, 0.035), M('spidereye'), seed, rough=0.0, sub=1)
        for k in range(4):
            a = math.radians(-50 + k * 33)
            cyl('leg', (0.18 * sx, 0.05 + 0.08 * math.sin(a), 0.05), 0.025, 0.015, 0.38, M('spider'), segs=5,
                rot=R(90 * sx, 'Y') @ R(math.degrees(a) * sx, 'X') @ R(-25, 'Y'))
    cyl('thread', (0, 0, 0.25), 0.006, 0.006, 2.0, M('silk', emit=P['silk'], emit_str=0.6), segs=4)

def perch(seed=11):
    # Where Nyx waits: a curled twig with a glowing violet blossom.
    cyl('twig', (0, 0, -0.5), 0.05, 0.03, 0.6, M('bark2'), segs=6)
    for k in range(5):
        a = k / 5 * 2 * math.pi
        blob('petal', (math.cos(a) * 0.14, math.sin(a) * 0.14, 0.12), (0.12, 0.12, 0.03), M('petal', emit=P['perch'], emit_str=1.1), seed + k, rough=0.0, sub=2)
    blob('core', (0, 0, 0.14), (0.07, 0.07, 0.06), M('glow', emit=P['glow'], emit_str=1.8), seed, rough=0.0, sub=2)

def anchor(seed=12):
    # A bough knot the silk catches on.
    cyl('bough', (-0.6, 0, 0.0), 0.09, 0.07, 1.2, M('bark2'), segs=8, rot=R(90, 'Y'))
    blob('knot', (0, 0, -0.02), (0.14, 0.12, 0.12), M('bark'), seed, rough=0.2, sub=1)
    for k in range(5):
        blob('leaf', (-0.5 + k * 0.25, 0, 0.1), (0.12, 0.06, 0.05), M('leaf'), seed + k, rough=0.3, sub=1)
    torus_m('web', Vector((0, 0.02, -0.12)), 0.09, 0.01, M('silk'), maj=12, mnr=3, rot=R(90, 'X'))

def oak_bough(seed=13):
    rnd = random.Random(seed)
    for k in range(7):
        blob('leaves', (rnd.uniform(-0.6, 0.6), rnd.uniform(-0.2, 0.2), rnd.uniform(-0.15, 0.15)), (0.3, 0.2, 0.18), M('leaf'), seed + k, rough=0.3, sub=1)
    for k in range(3):
        x = -0.3 + k * 0.3
        blob('acorn', (x, 0.15, -0.25), (0.05, 0.05, 0.07), M('acorn'), seed + k, rough=0.0, sub=1)
        blob('acap', (x, 0.15, -0.19), (0.055, 0.055, 0.03), M('acorncap'), seed + k, rough=0.1, sub=1)

def acorn(seed=14):
    blob('nut', (0, 0, 0.0), (0.4, 0.4, 0.5), M('acorn', rough=0.4), seed, rough=0.0, sub=2)
    blob('cap', (0, 0, 0.35), (0.45, 0.45, 0.22), M('acorncap', rough=0.9), seed, rough=0.08, sub=2)
    cyl('stem', (0, 0, 0.5), 0.05, 0.04, 0.18, M('acorncap'), segs=5)

def thorns(seed=15):
    rnd = random.Random(seed)
    for k in range(6):
        blob('bramble', (-0.4 + k * 0.16, rnd.uniform(-0.2, 0.2), 0.25), (0.14, 0.18, 0.22), M('bramble'), seed + k, rough=0.3, sub=1)
    for k in range(14):
        x = rnd.uniform(-0.45, 0.45)
        cyl('thorn', (x, rnd.uniform(-0.1, 0.35), rnd.uniform(0.2, 0.45)), 0.035, 0.0, 0.2, M('thorn'), segs=4,
            rot=R(rnd.uniform(-40, 40), 'Y') @ R(rnd.uniform(-30, 10), 'X'))

def goal_flag(seed=16):
    cyl('pole', (0, 0, 0), 0.03, 0.025, 1.0, M('pole', metal=0.4, rough=0.3), segs=8)
    blob('tip', (0, 0, 1.02), (0.05, 0.05, 0.05), M('glow', emit=P['glow'], emit_str=1.6), seed, rough=0.0, sub=2)
    bm = bmesh.new()
    pts = [(0, 0.95), (-0.32, 0.9), (-0.28, 0.83), (-0.33, 0.76), (0, 0.78)]
    vs = [bm.verts.new((x, 0, z)) for x, z in pts]
    bm.faces.new(vs)
    E.obj_from_bm('banner', bm, M('banner', emit=P['banner'], emit_str=0.5), False)

def rock_face(seed=17):
    # A tile of mossy stones for cliff and ledge fronts (about 1 x 1, flat at the back).
    rnd = random.Random(seed)
    for k in range(7):
        x, z = rnd.uniform(-0.38, 0.38), rnd.uniform(0.15, 0.85)
        s = rnd.uniform(0.18, 0.3)
        blob('stone', (x, 0.0, z), (s, 0.18, s * 0.8), M('stonedk' if k % 2 else 'stone', rough=0.9), seed + k, rough=0.15, sub=1)
        if rnd.random() < 0.5:
            blob('moss', (x, 0.06, z + s * 0.6), (s * 0.8, 0.12, 0.05), M('moss'), seed + 20 + k, rough=0.3, sub=1)

def soil_face(seed=18):
    # Dark soil under the grass with pebbles and hanging roots.
    rnd = random.Random(seed)
    for k in range(4):
        blob('pebble', (rnd.uniform(-0.4, 0.4), 0.0, rnd.uniform(0.25, 0.75)), (0.09, 0.06, 0.07), M('stone'), seed + k, rough=0.2, sub=1)
    for k in range(3):
        x = rnd.uniform(-0.4, 0.4)
        cyl('root', (x, 0.02, 0.3), 0.03, 0.01, 0.7, M('bark2'), segs=5, rot=R(rnd.uniform(-20, 20), 'Y'))

def vine_segment(seed=19):
    # One stretch of climbing vine (1 tall); the level stacks them up a wall.
    cyl('stem', (0, 0, 0), 0.05, 0.05, 1.0, M('leaf', rough=0.6), segs=6, rot=R(8, 'Y'))
    for k in range(3):
        z = 0.15 + k * 0.33; sx = -1 if k % 2 else 1
        blob('leaf', (0.13 * sx, 0.05, z), (0.13, 0.04, 0.08), M('leaf'), seed + k, rough=0.2, sub=1)
        blob('leaf2', (0.07 * sx, 0.07, z + 0.1), (0.08, 0.03, 0.06), M('mosslt'), seed + 9 + k, rough=0.2, sub=1)

def lily_pad(seed=20):
    # Floating lily pad: a disc with a notch, veins and a pink flower. Top at z ~0.1, 1 across.
    cyl('pad', (0, 0, 0.03), 0.5, 0.48, 0.05, M('lily', rough=0.35), segs=28)
    boxm('notch', (0.3, 0, 0.06), (0.42, 0.05, 0.02), M('lilyvein', color='#2c6a20'), rot=R(-8, 'Z'))
    for k in range(5):
        a = math.radians(40 + k * 60)
        boxm('vein', (0.22 * math.cos(a), 0.22 * math.sin(a), 0.075), (0.42, 0.015, 0.01), M('lilyvein', color='#2c6a20'), rot=R(math.degrees(a), 'Z'))
    for k in range(6):
        a = k / 6 * 2 * math.pi
        blob('petal', (-0.18 + 0.07 * math.cos(a), 0.12 + 0.07 * math.sin(a), 0.13), (0.06, 0.03, 0.03), M('lotus', emit=P['lotus'], emit_str=0.3), seed + k, rough=0.0, sub=1)

def sink_step(seed=21):
    # A sinking stepping stump in the bog (unit box, top at z = 1).
    cyl('post', (0, 0, -0.6), 0.5, 0.46, 1.6, M('bark', rough=0.85), segs=12, seed=seed, rough=0.05)
    cyl('top', (0, 0, 0.99), 0.45, 0.45, 0.03, M('rings'), segs=16)
    moss_cap(0, 0.85, seed, n=4, z=0.98, depth=0.4)
    for k in range(3):
        a = k / 3 * 2 * math.pi
        blob('slime', (0.45 * math.cos(a), 0.45 * math.sin(a), 0.2), (0.1, 0.06, 0.2), M('moss'), seed + k, rough=0.2, sub=1)

def skimmer(seed=22):
    # Low-skimming bog bug (faces +X, which is screen left).
    blob('body', (0, 0, 0), (0.42, 0.14, 0.13), M('skim', rough=0.4), seed, rough=0.05, sub=2)
    blob('head', (0.38, 0, 0.04), (0.13, 0.12, 0.11), M('barkdk'), seed + 1, rough=0.0, sub=2)
    for sy in (-1, 1):
        blob('eye', (0.46, 0.07 * sy, 0.08), (0.04, 0.04, 0.04), M('glow', emit=P['glow'], emit_str=1.2), seed, rough=0.0, sub=1)
        blob('wing', (0.02, 0.28 * sy, 0.14), (0.28, 0.16, 0.012), M('skimwing', emit=P['skimwing'], emit_str=0.4, alpha=0.55), seed + 3, rough=0.0, sub=2)
        for k in range(3):
            cyl('leg', (-0.15 + k * 0.15, 0.1 * sy, -0.05), 0.012, 0.008, 0.22, M('barkdk'), segs=4, rot=R(60 * sy, 'X'))

def reeds(seed=23):
    rnd = random.Random(seed)
    for k in range(7):
        x, y = rnd.uniform(-0.35, 0.35), rnd.uniform(-0.2, 0.2)
        h = rnd.uniform(0.6, 1.0)
        cyl('reed', (x, y, 0), 0.02, 0.008, h, M('reed'), segs=4, rot=R(rnd.uniform(-10, 10), 'Y'))
        if k % 2 == 0:
            cyl('cattail', (x, y, h * 0.65), 0.05, 0.05, h * 0.22, M('cattail', rough=0.9), segs=6)
    for k in range(4):
        blob('blade', (rnd.uniform(-0.3, 0.3), rnd.uniform(-0.2, 0.2), 0.3), (0.03, 0.01, 0.3), M('reed'), seed + k, rough=0.0, sub=1)

def sand_cap(seed=24):
    boxm('sand', (0, 0, 0.55), (1.0, 1.0, 0.5), M('sand', rough=0.95))
    rnd = random.Random(seed)
    for k in range(14):
        x = -0.5 + (k + 0.5) / 14
        blob('lip', (x, 0.48, 0.35), (0.05, 0.05, 0.18), M('sandlt' if k % 3 else 'sand'), seed + k, rough=0.2, sub=1)

def palm_tree(seed=25):
    # Curved trunk leaning toward screen right (-X), fronds and a coconut cluster; about 1 wide, 1.6 tall.
    for k in range(9):
        t = k / 8
        cyl('seg', (-0.25 * t * t, 0, t * 1.4), 0.09 - 0.03 * t, 0.085 - 0.03 * t, 0.18, M('palm' if k % 2 else 'palmdk', rough=0.8), segs=8, rot=R(10 * t, 'Y'))
    top = (-0.25, 0, 1.55)
    for k in range(7):
        a = k / 7 * 2 * math.pi
        blob('frond', (top[0] + 0.35 * math.cos(a), 0.35 * math.sin(a) * 0.6, top[2] - 0.08), (0.36, 0.08, 0.03), M('frond'), seed + k, rough=0.2, sub=1)
    for k in range(3):
        blob('coco', (top[0] + 0.06 * (k - 1), 0.05, top[2] - 0.12), (0.06, 0.06, 0.06), M('coco'), seed + 10 + k, rough=0.05, sub=1)

def palm_tree_bg(seed=29):
    # Backdrop palm for night silhouettes: a slim curved trunk and long arching fronds built from tapering leaflet
    # segments, so the outline reads as a palm instead of a few lumps. About 1 wide, 1.7 tall. Same materials.
    for k in range(10):
        t = k / 9
        cyl('seg', (-0.3 * t * t, 0, t * 1.5), 0.07 - 0.025 * t, 0.065 - 0.025 * t, 0.18, M('palmdk', rough=0.8), segs=8, rot=R(12 * t, 'Y'))
    tx, tz = -0.3, 1.62
    rnd = random.Random(seed)
    for k in range(9):
        a = k / 9 * 2 * math.pi + rnd.random() * 0.3
        reach, droop = 0.7 + rnd.random() * 0.2, 0.4 + rnd.random() * 0.2
        for j in range(8):
            f = (j + 0.5) / 8
            x = tx + math.cos(a) * reach * f
            y = math.sin(a) * reach * f * 0.7
            z = tz + 0.12 * math.sin(f * math.pi) - droop * f * f
            w = 0.12 * (1 - f * 0.75)
            o = blob('leaf', (0, 0, 0), (reach / 8 * 0.8, w, 0.012), M('frond'), seed + k * 7 + j, rough=0.05, sub=2)
            o.location = (x, y, z)
            o.rotation_euler = (0, math.atan2(-(0.12 * math.pi * math.cos(f * math.pi) - 2 * droop * f), reach), a)

def coconut(seed=26):
    blob('coco', (0, 0, 0), (0.5, 0.5, 0.48), M('coco', rough=0.9), seed, rough=0.1, sub=2)
    for k in range(3):
        a = k / 3 * 2 * math.pi
        blob('eye', (0.18 * math.cos(a), 0.4, 0.18 * math.sin(a)), (0.06, 0.04, 0.06), M('palmdk'), seed + k, rough=0.0, sub=1)

def crab(seed=27):
    # Faces the camera, scuttles sideways. About 1 wide.
    blob('shell', (0, 0, 0.25), (0.38, 0.28, 0.2), M('crab', rough=0.5), seed, rough=0.08, sub=2)
    for sx in (-1, 1):
        cyl('stalk', (0.1 * sx, 0.12, 0.38), 0.02, 0.02, 0.14, M('crab'), segs=5)
        blob('eye', (0.1 * sx, 0.12, 0.54), (0.045, 0.045, 0.045), M('spidereye'), seed, rough=0.0, sub=1)
        blob('claw', (0.46 * sx, 0.12, 0.34), (0.14, 0.1, 0.1), M('crabdk'), seed + 3, rough=0.1, sub=2)
        blob('pincer', (0.56 * sx, 0.14, 0.42), (0.07, 0.05, 0.08), M('crabdk'), seed + 4, rough=0.1, sub=1)
        for k in range(3):
            cyl('leg', (0.28 * sx, -0.05 + k * 0.08, 0.2), 0.025, 0.015, 0.25, M('crabdk'), segs=4, rot=R(-60 * sx, 'Y'))

def wave_crest(seed=28):
    # A rolling wave travelling left (screen) = toward +X here: body plus a curling foam lip. Unit box.
    blob('body', (0, 0, 0.32), (0.5, 0.45, 0.34), M('sea', emit=P['sea'], emit_str=0.25, rough=0.1), seed + 9, rough=0.05, sub=2)
    boxm('base', (0, 0, 0.08), (1.0, 0.9, 0.16), M('sea', emit=P['sea'], emit_str=0.25, rough=0.1))
    blob('curl', (0.25, 0, 0.75), (0.35, 0.45, 0.22), M('sea', emit=P['sea'], emit_str=0.25), seed, rough=0.05, sub=2)
    for k in range(6):
        blob('foam', (0.35 - k * 0.12, 0.05 * (k % 2), 0.9 - k * 0.05), (0.12, 0.42, 0.06), M('foam', emit=P['foam'], emit_str=0.5), seed + k, rough=0.2, sub=1)

def shell(seed=29):
    for k in range(6):
        a = math.radians(-60 + k * 24)
        blob('rib', (0.35 * math.sin(a), 0, 0.15 + 0.3 * math.cos(a)), (0.12, 0.2, 0.2), M('shell'), seed + k, rough=0.05, sub=1)

def starfish(seed=30):
    for k in range(5):
        a = k / 5 * 2 * math.pi
        blob('arm', (0.25 * math.cos(a), 0.25 * math.sin(a), 0.03), (0.22, 0.08, 0.04), M('star'), seed + k, rough=0.1, sub=1)

def seaweed(seed=31):
    rnd = random.Random(seed)
    for k in range(5):
        x = rnd.uniform(-0.3, 0.3)
        for j in range(4):
            blob('weed', (x + 0.05 * math.sin(j), rnd.uniform(-0.1, 0.1), 0.12 + j * 0.2), (0.05, 0.02, 0.12), M('weed'), seed + k * 5 + j, rough=0.1, sub=1)

# ---------- Glowshroom Caves ----------
def stalactite(seed=32):
    # Tip at the origin, hanging rock climbing up to z = 1.6 (about 0.5 wide at the top).
    rnd = random.Random(seed)
    for k in range(6):
        t = k / 5
        r = 0.04 + 0.22 * t
        blob('rock', (rnd.uniform(-0.02, 0.02), 0, 0.08 + t * 1.45), (r, r * 0.9, 0.2), M('cavelt' if k % 2 else 'cave', rough=0.85), seed + k, rough=0.12, sub=1)
    blob('drip', (0, 0.02, 0.02), (0.035, 0.035, 0.06), M('crystal', emit=P['crystal'], emit_str=0.6), seed + 9, rough=0.0, sub=1)

def glow_shroom(seed=33):
    # Bounce mushroom about 1 wide, 0.9 tall: pale stem, glowing white cap (tinted per use in Unity), bright dots.
    cyl('stem', (0, 0, 0), 0.14, 0.11, 0.42, M('stem', rough=0.7), segs=10)
    blob('cap', (0, 0, 0.5), (0.5, 0.45, 0.24), M('shroomcap', emit=P['shroomcap'], emit_str=0.9, rough=0.4), seed, rough=0.05, sub=2)
    blob('gill', (0, 0, 0.42), (0.44, 0.4, 0.06), M('stem'), seed + 1, rough=0.02, sub=1)
    for k, (x, y) in enumerate([(-0.25, 0.2), (0.05, 0.32), (0.27, 0.15), (-0.05, 0.05)]):
        blob('dot', (x, y, 0.62 + 0.06 * (k % 2)), (0.06, 0.06, 0.04), M('shroomdot', emit='#ffffff', emit_str=1.5), seed + 2 + k, rough=0.0, sub=1)

def cave_cap(seed=34):
    # Ground top for caves (unit box): dark stone with glowing moss specks along the lip.
    boxm('stone', (0, 0, 0.55), (1.0, 1.0, 0.5), M('cave', rough=0.9))
    rnd = random.Random(seed)
    for k in range(10):
        x = -0.5 + (k + 0.5) / 10
        blob('lip', (x, 0.48, 0.42), (0.07, 0.05, 0.14), M('cavelt' if k % 2 else 'cave'), seed + k, rough=0.2, sub=1)
        if rnd.random() < 0.45:
            blob('moss', (x + rnd.uniform(-0.03, 0.03), 0.5, 0.82), (0.04, 0.03, 0.02), M('glowmoss', emit=P['glowmoss'], emit_str=1.2), seed + 20 + k, rough=0.1, sub=1)

def cave_face(seed=35):
    # A tile of cave stone for cliff, ledge and ground fronts, with the odd crystal.
    rnd = random.Random(seed)
    for k in range(7):
        x, z = rnd.uniform(-0.38, 0.38), rnd.uniform(0.15, 0.85)
        s = rnd.uniform(0.18, 0.3)
        blob('stone', (x, 0.0, z), (s, 0.18, s * 0.8), M('cavedk' if k % 2 else 'cave', rough=0.9), seed + k, rough=0.15, sub=1)
    if rnd.random() < 0.9:
        x, z = rnd.uniform(-0.3, 0.3), rnd.uniform(0.3, 0.7)
        for j in range(3):
            blob('crystal', (x + 0.05 * (j - 1), 0.12, z + 0.04 * j), (0.03, 0.03, 0.1), M('crystal', emit=P['crystal'], emit_str=0.8), seed + 30 + j, rough=0.0, sub=1)

def leaf_lift(seed=36):
    # The floating leaf lift (HTML mover k:'leaf'), unit box: a curled leaf with a vein and stem.
    blob('leaf', (0, 0, 0.6), (0.52, 0.5, 0.16), M('leaflift', rough=0.6), seed, rough=0.04, sub=2)
    boxm('vein', (0, 0, 0.74), (0.9, 0.04, 0.02), M('leafvein', emit=P['leafvein'], emit_str=0.3))
    for k in range(4):
        boxm('rib', (-0.3 + k * 0.2, 0.12, 0.74), (0.03, 0.3, 0.02), M('leafvein', emit=P['leafvein'], emit_str=0.3), rot=R(30, 'Z'))
    cyl('stalk', (0.5, 0, 0.6), 0.03, 0.02, 0.2, M('leafvein'), segs=5, rot=R(70, 'Y'))

def shroom_door(seed=37):
    # Stone door (unit box) with four empty sockets; the coloured lights are added in Unity.
    boxm('slab', (0, 0, 0.5), (1.0, 0.8, 1.0), M('cavelt', rough=0.85))
    for k in range(9):
        boxm('seam', (0, 0.41, 0.06 + k * 0.11), (1.0, 0.02, 0.012), M('cavedk'))
    boxm('lintel', (0, 0, 0.99), (1.3, 0.9, 0.04), M('cavedk'))
    blob('cap', (0, 0, 1.05), (0.7, 0.5, 0.06), M('shroomcap', emit='#c080ff', emit_str=0.6), seed, rough=0.05, sub=2)

def crystal_cluster(seed=38):
    rnd = random.Random(seed)
    for k in range(6):
        a = rnd.uniform(-35, 35)
        h = rnd.uniform(0.35, 0.9)
        cyl('crystal', (rnd.uniform(-0.25, 0.25), rnd.uniform(-0.15, 0.15), 0), 0.08, 0.01, h, M('crystal', emit=P['crystal'], emit_str=1.1, rough=0.1), segs=6, smooth=False, rot=R(a, 'Y'))
    blob('base', (0, 0, 0.02), (0.35, 0.25, 0.08), M('cavedk'), seed, rough=0.2, sub=1)

def stalagmite(seed=39):
    rnd = random.Random(seed)
    for k in range(5):
        t = k / 4
        r = 0.3 - 0.24 * t
        blob('rock', (rnd.uniform(-0.02, 0.02), 0, 0.1 + t * 0.9), (r, r * 0.9, 0.2), M('cavelt' if k % 2 else 'cave', rough=0.85), seed + k, rough=0.12, sub=1)

def cave_pillar(seed=40):
    # Background column: a stalactite meeting a stalagmite, about 1 wide and 4 tall, with glowing moss.
    rnd = random.Random(seed)
    for k in range(14):
        t = k / 13
        r = 0.12 + 0.4 * (1 - math.sin(t * math.pi)) ** 1.5
        blob('rock', (rnd.uniform(-0.04, 0.04), 0, t * 4.0), (r, r * 0.9, 0.25), M('cavedk' if k % 3 else 'cave', rough=0.9), seed + k, rough=0.12, sub=1)
        if rnd.random() < 0.3:
            blob('moss', (r * 0.7, 0.2, t * 4.0), (0.05, 0.04, 0.05), M('glowmoss', emit=P['glowmoss'], emit_str=1.2), seed + 40 + k, rough=0.1, sub=1)

# ---------- Enchanted Forest ----------
def ench_cap(seed=41):
    # Moonlit blue-violet turf (unit box), the Enchanted Forest's grass lip.
    boxm('turf', (0, 0, 0.55), (1.0, 1.0, 0.5), M('enchgrass', rough=0.9))
    rnd = random.Random(seed)
    for k in range(18):
        x = -0.5 + (k + 0.5) / 18
        blob('lip', (x, 0.48, 0.32), (0.04, 0.05, 0.22), M('enchgrass'), seed + k, rough=0.2, sub=1)
        if k % 3 == 0:
            blob('tuft', (x, rnd.uniform(-0.3, 0.45), 0.85), (0.02, 0.02, 0.18), M('enchgrasslt', emit=P['enchgrasslt'], emit_str=0.25), seed + 30 + k, rough=0.0, sub=1)

def moon_platform(seed=42):
    # A slab of solid moonlight (unit box) with a soft glowing rim.
    boxm('slab', (0, 0, 0.6), (1.0, 0.8, 0.5), M('moonslab', emit='#d8d4ff', emit_str=0.7, rough=0.3))
    boxm('under', (0, 0, 0.3), (0.94, 0.7, 0.14), M('moonedge', emit=P['moonedge'], emit_str=0.5))
    for k in range(5):
        blob('star', (-0.4 + k * 0.2, 0.42, 0.62), (0.03, 0.02, 0.03), M('wispglow', emit='#ffffff', emit_str=2.0), seed + k, rough=0.0, sub=1)

def wisp(seed=43):
    # A forest wisp about 1 across: glowing orb, two eyes, a trailing tail toward +X (screen left; flipped in Unity).
    blob('body', (0, 0, 0), (0.42, 0.42, 0.42), M('wisp', emit=P['wisp'], emit_str=1.2), seed, rough=0.03, sub=2)
    for k in range(4):
        r = 0.3 - k * 0.06
        blob('tail', (0.35 + k * 0.22, -0.05, 0.05 * math.sin(k)), (r, r, r), M('wispglow', emit=P['wispglow'], emit_str=1.0, alpha=0.7), seed + 1 + k, rough=0.1, sub=1)
    for sx in (-1, 1):
        blob('eye', (-0.08 + sx * 0.12, 0.38, 0.06), (0.06, 0.04, 0.08), M('wispeye'), seed + 9, rough=0.0, sub=1)

def fairy_ring(seed=44):
    # Eight little mushrooms in a ring (about 1 wide, 0.25 deep); caps tinted per state in Unity.
    for k in range(8):
        a = k / 8 * 2 * math.pi
        x, y = 0.46 * math.cos(a), 0.12 * math.sin(a)
        cyl('stem', (x, y, 0), 0.025, 0.02, 0.07, M('stem'), segs=6)
        blob('cap', (x, y, 0.08), (0.07, 0.07, 0.045), M('ringcap', emit='#ffffff', emit_str=0.8), seed + k, rough=0.05, sub=1)
    torus_m('ring', Vector((0, 0, 0.01)), 0.46, 0.008, M('ringcap', emit='#ffffff', emit_str=0.8), maj=32, mnr=4)

def stone_arch(seed=45):
    # Old moonlit arch at the grove entrance: about 1.6 wide, 1.5 tall, three glowing runes on the lintel.
    for sx in (-1, 1):
        for k in range(5):
            blob('stone', (0.62 * sx, 0, 0.15 + k * 0.27), (0.13, 0.14, 0.15), M('archstone', rough=0.85), seed + k + (10 if sx > 0 else 0), rough=0.1, sub=1)
    boxm('lintel', (0, 0, 1.45), (1.6, 0.3, 0.22), M('archstone', rough=0.85))
    for k in range(3):
        blob('rune', (-0.45 + k * 0.45, 0.16, 1.45), (0.07, 0.03, 0.07), M('archrune', emit=P['archrune'], emit_str=1.6), seed + 20 + k, rough=0.0, sub=1)
    blob('moss', (-0.3, 0.05, 1.58), (0.3, 0.15, 0.05), M('enchleaf'), seed + 30, rough=0.3, sub=1)

def spirit_gate(seed=46):
    # The spirit gate (unit box): a pane of violet light between two thin silver posts.
    boxm('pane', (0, 0, 0.5), (0.7, 0.3, 1.0), M('spirit', emit=P['spirit'], emit_str=0.9, alpha=0.6))
    for sx in (-1, 1):
        boxm('post', (0.42 * sx, 0, 0.5), (0.14, 0.4, 1.0), M('moonedge', rough=0.3))
    for k in range(6):
        blob('rune', (0, 0.18, 0.1 + k * 0.16), (0.12, 0.03, 0.05), M('wispglow', emit='#ffffff', emit_str=1.5), seed + k, rough=0.0, sub=1)

def ench_tree(seed=47):
    # Backdrop tree, about 1.6 tall: dark violet trunk, glowing teal and purple leaf puffs.
    cyl('trunk', (0, 0, 0), 0.1, 0.06, 1.2, M('enchbark', rough=0.9), segs=8)
    rnd = random.Random(seed)
    for k, (x, z, r) in enumerate([(0, 1.35, 0.35), (-0.3, 1.15, 0.26), (0.3, 1.18, 0.27), (-0.12, 1.55, 0.22), (0.18, 1.5, 0.2)]):
        m = M('enchleaf', emit=P['enchleaf'], emit_str=0.5) if (k + seed) % 2 else M('enchleaf2', emit=P['enchleaf2'], emit_str=0.5)
        blob('puff', (x, rnd.uniform(-0.1, 0.1), z), (r, r * 0.8, r * 0.8), m, seed + k, rough=0.2, sub=1)

def glow_flower(seed=48):
    # Small pink glowing mushroom for the ground's edge.
    cyl('stem', (0, 0, 0), 0.06, 0.05, 0.25, M('stem'), segs=6)
    blob('cap', (0, 0, 0.28), (0.2, 0.2, 0.1), M('pinkglow', emit=P['pinkglow'], emit_str=1.0), seed, rough=0.05, sub=1)

PROPS = {'Stump': stump, 'TrunkWall': trunk, 'Branch': branch, 'GrassCap': grass_cap, 'Crate': crate, 'StoneBlock': stone_block,
         'Boulder': boulder, 'Gate': gate, 'Plate': plate, 'Spider': spider, 'Perch': perch, 'Anchor': anchor,
         'OakBough': oak_bough, 'Acorn': acorn, 'Thorns': thorns, 'GoalFlag': goal_flag,
         'RockFace': rock_face, 'SoilFace': soil_face, 'VineSegment': vine_segment,
         'LilyPad': lily_pad, 'SinkStep': sink_step, 'Skimmer': skimmer, 'Reeds': reeds,
         'SandCap': sand_cap, 'PalmTree': palm_tree, 'PalmTreeBg': palm_tree_bg, 'Coconut': coconut, 'Crab': crab, 'WaveCrest': wave_crest,
         'Shell': shell, 'Starfish': starfish, 'Seaweed': seaweed,
         'Stalactite': stalactite, 'GlowShroom': glow_shroom, 'CaveCap': cave_cap, 'CaveFace': cave_face, 'LeafLift': leaf_lift,
         'ShroomDoor': shroom_door, 'Crystal': crystal_cluster, 'Stalagmite': stalagmite, 'CavePillar': cave_pillar,
         'EnchCap': ench_cap, 'MoonPlatform': moon_platform, 'Wisp': wisp, 'FairyRing': fairy_ring, 'StoneArch': stone_arch,
         'SpiritGate': spirit_gate, 'EnchTree': ench_tree, 'GlowFlower': glow_flower}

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
