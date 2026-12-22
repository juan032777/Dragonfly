# Ancient Forest (Earth level 1) props for the side-scroll flying level. Moonlit, glossy, in the HTML palette
# (TREE_PAL.root and the Ancient Forest biome). One FBX per prop plus EnvMaterials.json.
# Blender +X becomes screen left in the level (creatures face +X); Blender +Y faces the camera.
# Sizes are in "level units": the level scales each prop (see FlyingTestLevel.MakeTree and friends).
import sys, os, math, random, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix
from kit import reset, mat
import props_earth as E

P = {
    'bark': '#5e3416', 'bark2': '#9c6634', 'barkdk': '#2a1508', 'leaf': '#2f8c24', 'leafhi': '#7ed05a', 'leafdk': '#0f4a0c',
    'moss': '#4f9a2c', 'wasp': '#f2b81c', 'waspdk': '#1c140a', 'wing': '#d8f0ff', 'beetle': '#2c4f8c', 'beetlehi': '#6aa0ff',
    'frog': '#3a8a20', 'froglt': '#9ad860', 'eye': '#ffff44', 'pupil': '#111111', 'tongue': '#ff3366',
    'moth': '#c9b2ff', 'mothglow': '#a070ff', 'gold': '#ffd23a', 'wind': '#bfefff', 'moon': '#c8ffb0',
    'jar': '#a0dcff', 'jarlid': '#78c8ff', 'bolt': '#ffe63c', 'slowmo': '#64c8ff', 'ghost': '#dcb4ff', 'ghostlt': '#f4ecff', 'magnet': '#ff9a40', 'magred': '#e8303a', 'steel': '#dfe6ee',
    'bgtree': '#14361a', 'fern': '#2f7a2a', 'cap': '#7dff5a', 'stem': '#e8e0c8', 'stone': '#5a6650',
}
E.P.update(P)
M = E.M
blob, cyl, boxm, torus_m, R = E.blob, E.cyl, E.boxm, E.torus_m, E.R

def tree_trunk(seed=1):
    # 1 unit tall from the base, about 1 wide; ridged bark that still reads when stretched tall.
    bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, segments=10, radius1=0.5, radius2=0.4, depth=1.0)
    bmesh.ops.translate(bm, vec=(0, 0, 0.5), verts=bm.verts)
    for v in bm.verts:
        a = math.atan2(v.co.y, v.co.x)
        ridge = 1.0 + 0.10 * math.sin(a * 5 + v.co.z * 3.0)
        v.co.x *= ridge; v.co.y *= ridge
    o = E.obj_from_bm('trunk', bm, M('bark'), True)
    # moss streak on the camera side
    blob('moss', (0, 0.42, 0.25), (0.22, 0.08, 0.2), M('moss'), seed, rough=0.1, sub=1)

def tree_crown(seed=2):
    # Fits a 1 x 1 x 1 box centred on the origin: a clump of glossy leaf balls, lit top, dark underside.
    rnd = random.Random(seed)
    blob('core', (0, 0, -0.02), (0.46, 0.42, 0.4), M('leaf'), seed, rough=0.12, sub=2)
    for i in range(7):
        a = i / 7 * 2 * math.pi
        x, z = 0.3 * math.cos(a), 0.22 * math.sin(a)
        s = 0.2 + rnd.random() * 0.06
        blob('clump', (x, 0.06 * math.sin(a * 2), z + 0.04), (s, s * 0.9, s * 0.85), M('leafhi' if z > 0.05 else 'leaf'), seed + i, rough=0.12, sub=2)
    blob('under', (0, 0, -0.16), (0.42, 0.36, 0.2), M('leafdk'), seed + 20, rough=0.1, sub=2)

def tree_roots(seed=3):
    # Root flare at the foot of a trunk, about 1 wide, sitting on the ground.
    for i in range(5):
        a = (i / 5) * 2 * math.pi + 0.3
        rot = R(math.degrees(a), 'Z') @ R(70, 'Y')
        cyl('root', (0.12 * math.cos(a), 0.12 * math.sin(a), 0.18), 0.09, 0.03, 0.5, M('bark'), segs=6, rot=rot)
    cyl('foot', (0, 0, 0), 0.26, 0.2, 0.35, M('bark'), segs=8)

def wasp(seed=4):
    # About 1 long, head at +X. Striped abdomen, stinger, two pairs of clear wings.
    for i, (x, s, c) in enumerate([(-0.18, 0.2, 'wasp'), (-0.3, 0.19, 'waspdk'), (-0.4, 0.15, 'wasp'), (-0.48, 0.1, 'waspdk')]):
        blob('abd', (x, 0, 0), (s * 0.7, s, s), M(c), seed + i, rough=0.02, sub=2)
    cyl('sting', (-0.52, 0, 0), 0.03, 0.0, 0.14, M('waspdk'), segs=6, rot=R(-90, 'Y'))
    blob('thorax', (0.05, 0, 0.02), (0.14, 0.13, 0.13), M('waspdk'), seed + 5, rough=0.02, sub=2)
    blob('head', (0.24, 0, 0.03), (0.12, 0.12, 0.11), M('wasp'), seed + 6, rough=0.02, sub=2)
    for sy in (-1, 1):
        blob('eye', (0.3, 0.08 * sy, 0.06), (0.05, 0.04, 0.06), M('pupil', rough=0.2), seed, rough=0.0, sub=1)
    for k, (dx, ang) in enumerate([(0.02, 28), (-0.06, 12)]):
        blob('wing', (dx - 0.12, 0.0, 0.26), (0.22, 0.02, 0.09), M('wing', alpha=0.55, rough=0.1), seed + 10 + k, rough=0.0, sub=2)

def beetle(seed=5):
    # Armored beetle, about 1 long, head at +X: glossy blue shell with a centre seam, horn.
    blob('shell', (-0.05, 0, 0.05), (0.42, 0.36, 0.3), M('beetle', rough=0.15, metal=0.3), seed, rough=0.02, sub=3)
    boxm('seam', (-0.05, 0.0, 0.33), (0.7, 0.02, 0.04), M('waspdk'))
    blob('shine', (-0.12, 0.18, 0.22), (0.16, 0.06, 0.08), M('beetlehi', rough=0.1), seed, rough=0.0, sub=2)
    blob('head', (0.36, 0, 0.0), (0.14, 0.15, 0.12), M('waspdk'), seed + 1, rough=0.02, sub=2)
    cyl('horn', (0.44, 0, 0.06), 0.05, 0.0, 0.22, M('waspdk'), segs=6, rot=R(60, 'Y'))
    for i in range(3):
        for sy in (-1, 1):
            cyl('leg', (0.15 - i * 0.18, 0.28 * sy, -0.12), 0.025, 0.02, 0.2, M('waspdk'), segs=4, rot=R(35 * sy, 'X'))

def frog(seed=6):
    # Sits on the origin, about 1 tall, facing +X (towards where Nyx comes from), eyes up top.
    blob('body', (0, 0, 0.32), (0.42, 0.36, 0.32), M('frog', rough=0.35), seed, rough=0.03, sub=3)
    blob('belly', (0.1, 0.18, 0.24), (0.3, 0.2, 0.22), M('froglt'), seed + 1, rough=0.02, sub=2)
    blob('head', (0.22, 0, 0.62), (0.3, 0.3, 0.22), M('frog', rough=0.35), seed + 2, rough=0.03, sub=3)
    for sy in (-1, 1):
        blob('eye', (0.3, 0.16 * sy, 0.86), (0.1, 0.1, 0.1), M('eye', rough=0.2), seed, rough=0.0, sub=2)
        blob('pupil', (0.37, 0.18 * sy, 0.88), (0.045, 0.05, 0.06), M('pupil'), seed, rough=0.0, sub=1)
        blob('leg', (-0.18, 0.3 * sy, 0.12), (0.26, 0.1, 0.12), M('frog', rough=0.35), seed + 3, rough=0.02, sub=2)
    boxm('mouth', (0.45, 0, 0.55), (0.04, 0.3, 0.02), M('pupil'))

def moth(seed=7, golden=False):
    # Wings spread facing the camera (+Y), about 1 wide. Glows.
    body = 'gold' if golden else 'moth'
    glow = dict(emit=P['gold' if golden else 'mothglow'], emit_str=1.6 if golden else 1.1)
    blob('body', (0, 0, 0), (0.06, 0.06, 0.2), M(body + 'b', color=P[body], **glow), seed, rough=0.0, sub=2)
    for sx in (-1, 1):
        blob('wingU', (0.24 * sx, 0, 0.1), (0.24, 0.02, 0.2), M(body + 'w', color=P[body], alpha=0.9, **glow), seed + 1, rough=0.02, sub=2)
        blob('wingL', (0.17 * sx, 0, -0.14), (0.15, 0.02, 0.13), M(body + 'w', color=P[body], alpha=0.9, **glow), seed + 2, rough=0.02, sub=2)
        cyl('ant', (0.03 * sx, 0, 0.18), 0.008, 0.004, 0.18, M('waspdk'), segs=4, rot=R(25 * sx, 'Y'))

def wind_orb(seed=8):
    # Swirl of three rings round a bright core, about 1 across.
    blob('core', (0, 0, 0), (0.2, 0.2, 0.2), M('wind', emit=P['wind'], emit_str=2.0), seed, rough=0.0, sub=2)
    for k in range(3):
        torus_m('swirl', Vector((0, 0, 0)), 0.36 + k * 0.06, 0.025, M('windr', color=P['wind'], emit=P['wind'], emit_str=1.4, alpha=0.75),
                maj=20, mnr=5, rot=R(90, 'X') @ R(k * 55, 'Y') @ R(20, 'X'))

def moon(seed=9):
    blob('moon', (0, 0, 0), (0.5, 0.5, 0.5), M('moon', emit=P['moon'], emit_str=1.4), seed, rough=0.0, sub=3)
    rnd = random.Random(seed)
    for i in range(5):
        a, b = rnd.uniform(-0.3, 0.3), rnd.uniform(-0.3, 0.3)
        blob('crater', (a, -0.47, b), (0.07, 0.03, 0.07), M('moonc', color='#9ad884', emit='#7ac060', emit_str=1.0), seed + i, rough=0.0, sub=1)

def bg_tree(seed=10, tall=False):
    # Background silhouette tree, 1 tall from the base (the level recolours it per layer).
    h = 1.0
    cyl('trunk', (0, 0, 0), 0.05, 0.035, h * 0.75, M('bgtree'), segs=6)
    rnd = random.Random(seed)
    clumps = [(0, 0.75, 0.24), (-0.14, 0.62, 0.18), (0.15, 0.6, 0.17), (0, 0.92, 0.16)] if not tall else \
             [(0, 0.55, 0.16), (0, 0.72, 0.15), (0, 0.88, 0.12), (0.08, 0.64, 0.12), (-0.08, 0.8, 0.11)]
    for i, (x, z, s) in enumerate(clumps):
        blob('crown', (x, 0, z * h), (s, s * 0.9, s), M('bgtree'), seed + i, rough=0.18, sub=1)

def fern(seed=11):
    for i in range(7):
        a = i / 7 * 2 * math.pi
        o = blob('frond', (0, 0, 0.38), (0.06, 0.12, 0.42), M('fern'), seed + i, rough=0.01, sub=1)
        o.data.transform((R(math.degrees(a), 'Z') @ R(50, 'Y')).to_4x4())

def mushrooms(seed=12):
    # Glowing caps, like the HTML forest's glow accents.
    for i, (x, y, s) in enumerate([(0, 0, 1.0), (0.22, 0.1, 0.7), (-0.18, 0.12, 0.55)]):
        cyl('stem', (x, y, 0), 0.05 * s, 0.04 * s, 0.28 * s, M('stem'), segs=6)
        blob('cap', (x, y, 0.3 * s), (0.17 * s, 0.17 * s, 0.09 * s), M('cap', emit=P['cap'], emit_str=1.2), seed + i, rough=0.02, sub=2)

def rock(seed=13):
    blob('rock', (0, 0, 0.12), (0.36, 0.3, 0.22), M('stone'), seed, rough=0.12, sub=1, smooth=False)
    blob('moss', (0.02, 0, 0.28), (0.24, 0.2, 0.05), M('moss'), seed + 1, rough=0.05, sub=1)

def crater(seed=14):
    # Crash site, about 4 across: torn dirt rim, scorched centre, snapped branches and glowing embers.
    rnd = random.Random(seed)
    P.update({'dirt': '#3a2614', 'dirt2': '#5a3a1e', 'scorch': '#140c06', 'ember': '#ff9a3a'})
    E.P.update(P)
    bm = bmesh.new()
    bmesh.ops.create_circle(bm, cap_ends=True, segments=28, radius=2.1)
    bmesh.ops.subdivide_edges(bm, edges=bm.edges[:], cuts=2, use_grid_fill=True)
    for v in bm.verts:
        r = math.hypot(v.co.x, v.co.y)
        v.co.z = -0.35 * max(0, 1 - (r / 1.6) ** 2) + 0.28 * math.exp(-((r - 1.75) / 0.3) ** 2) * (0.7 + 0.6 * rnd.random())
    E.obj_from_bm('bowl', bm, M('dirt'), True)
    blob('scorch', (0, 0, -0.3), (1.1, 1.0, 0.06), M('scorch', rough=0.9), seed, rough=0.1, sub=2)
    for i in range(9):
        a = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(1.7, 2.3)
        blob('clod', (r * math.cos(a), r * math.sin(a), 0.12), (0.22, 0.18, 0.12), M('dirt2'), seed + i, rough=0.12, sub=1, smooth=False)
    for i in range(5):
        a = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(0.9, 2.0)
        cyl('branch', (r * math.cos(a), r * math.sin(a), 0.05), 0.05, 0.03, rnd.uniform(0.8, 1.4), M('bark'), segs=5,
            rot=R(math.degrees(a) + rnd.uniform(-40, 40), 'Z') @ R(rnd.uniform(70, 88), 'Y'))
    for i in range(10):
        a = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(0.1, 1.2)
        blob('ember', (r * math.cos(a), r * math.sin(a), -0.25), (0.05, 0.05, 0.03), M('ember', emit=P['ember'], emit_str=3.0), seed + 30 + i, rough=0.0, sub=1)

def vine(name, pts, r, material, segs=6):
    """A drooping vine tube through the given points (Bezier curve turned into a mesh)."""
    cu = bpy.data.curves.new(name, 'CURVE'); cu.dimensions = '3D'; cu.bevel_depth = r; cu.bevel_resolution = 1
    sp = cu.splines.new('BEZIER'); sp.bezier_points.add(len(pts) - 1)
    for bp_, p in zip(sp.bezier_points, pts):
        bp_.co = p; bp_.handle_left_type = bp_.handle_right_type = 'AUTO'
    for k, bp_ in enumerate(sp.bezier_points): bp_.radius = 1.0 - 0.7 * k / max(1, len(pts) - 1)
    cu.resolution_u = segs
    o = bpy.data.objects.new(name, cu); bpy.context.collection.objects.link(o)
    o.data.materials.append(material)
    bpy.context.view_layer.objects.active = o
    for x in bpy.context.view_layer.objects: x.select_set(False)
    o.select_set(True); bpy.ops.object.convert(target='MESH')
    o = bpy.context.object
    for p_ in o.data.polygons: p_.use_smooth = True
    return o

def big_tree(seed=15):
    # Large ancient tree for cutscene sets, 1 unit = 1 m, about 10 m tall: twisted ridged trunk, buttress roots
    # that grip the ground, a hollow, moss, hanging vines with leaves, and layered leaf clumps (lit tops, dark undersides).
    rnd = random.Random(seed)
    P.update({'vine': '#2f6a22', 'vineleaf': '#4aa83a', 'mossbright': '#6ccf3a', 'hollow': '#120904'}); E.P.update(P)
    bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, segments=16, radius1=0.8, radius2=0.42, depth=7.0)
    bmesh.ops.translate(bm, vec=(0, 0, 3.5), verts=bm.verts)
    bmesh.ops.subdivide_edges(bm, edges=[e for e in bm.edges if abs(e.verts[0].co.z - e.verts[1].co.z) > 1], cuts=10)
    for v in bm.verts:
        a = math.atan2(v.co.y, v.co.x); z = v.co.z
        twist = z * 0.35
        r = math.hypot(v.co.x, v.co.y)
        r *= 1.0 + 0.16 * math.sin(a * 7 + twist * 3) + 0.55 * math.exp(-z * 1.6) + 0.05 * math.sin(z * 5 + a * 2)
        v.co.x = r * math.cos(a + twist * 0.25) + 0.3 * math.sin(z * 0.45)
        v.co.y = r * math.sin(a + twist * 0.25)
    E.obj_from_bm('trunk', bm, M('bark'), True)
    blob('hollow', (0.25, 0.78, 1.3), (0.28, 0.1, 0.42), M('hollow', rough=0.95), seed, rough=0.05, sub=2)
    # buttress roots: flattened curving fins
    for k in range(7):
        a = k / 7 * 2 * math.pi + rnd.uniform(-0.2, 0.2); L = rnd.uniform(1.6, 2.4)
        pts = [(0.45 * math.cos(a), 0.45 * math.sin(a), 1.1), (1.0 * math.cos(a), 1.0 * math.sin(a), 0.45),
               (L * math.cos(a + 0.15), L * math.sin(a + 0.15), 0.05), ((L + 0.6) * math.cos(a + 0.25), (L + 0.6) * math.sin(a + 0.25), -0.05)]
        o = vine('root', [Vector(p) for p in pts], 0.32, M('bark'), segs=8)
        o.scale = (1, 1, 1)
    # moss on the camera side and on roots
    # (moss patches removed: as separate blobs they read as green crystals stuck to the bark)
    # limbs
    for k, (dx, z, ang, yaw) in enumerate([(0.3, 4.6, 55, 0), (-0.2, 5.3, -60, 20), (0.1, 5.9, 25, 140), (0.0, 5.0, 50, 250)]):
        cyl('limb', (dx, 0, z), 0.22, 0.07, 2.6, M('bark'), segs=7, rot=R(yaw, 'Z') @ R(ang, 'Y'))
    # layered leaf canopy: flattened clumps in tiers, lit tops and dark undersides
    tiers = [(7.4, 4.4, 8), (8.5, 3.2, 6), (9.4, 1.8, 4)]
    for ti, (z, rad, n) in enumerate(tiers):
        for k in range(n):
            a = k / n * 2 * math.pi + ti * 0.5; s = rnd.uniform(1.5, 2.1) * (1.0 - ti * 0.15)
            x, y = rad * 0.55 * math.cos(a), rad * 0.55 * math.sin(a)
            blob('crown', (x, y, z), (s, s * 0.95, s * 0.55), M('leafhi' if ti == len(tiers) - 1 or k % 3 == 0 else 'leaf'), seed * 10 + ti * 10 + k, rough=0.2, sub=2)
            blob('under', (x, y, z - s * 0.3), (s * 0.9, s * 0.85, s * 0.28), M('leafdk'), seed * 10 + 100 + ti * 10 + k, rough=0.12, sub=1)
    # hanging vines from the limbs and canopy edge, with small leaves
    for k in range(9):
        a = rnd.uniform(0, 2 * math.pi); r0 = rnd.uniform(1.6, 3.6); z0 = rnd.uniform(6.5, 7.2); L = rnd.uniform(2.0, 4.5)
        x0, y0 = r0 * math.cos(a), r0 * math.sin(a)
        pts = [Vector((x0, y0, z0)), Vector((x0 + 0.15, y0, z0 - L * 0.4)), Vector((x0 + 0.05, y0 + 0.1, z0 - L * 0.75)), Vector((x0 + 0.2, y0 + 0.05, z0 - L))]
        vine('vine', pts, 0.03, M('vine'), segs=6)
        for q in range(4):
            t = (q + 1) / 5; pz = z0 - L * t
            blob('vleaf', (x0 + 0.1, y0 + 0.03, pz), (0.12, 0.03, 0.07), M('vineleaf'), seed + 200 + k * 5 + q, rough=0.02, sub=1)

def fallen_log(seed=16):
    cyl('log', (0, 0, 0.35), 0.38, 0.32, 3.2, M('bark'), segs=12, rot=R(90, 'Y'), seed=seed, rough=0.03)
    blob('moss', (0, 0.1, 0.68), (1.3, 0.3, 0.12), M('moss'), seed, rough=0.1, sub=1)
    for k in range(4): blob('shroom', (-1.2 + k * 0.6, 0.36, 0.45), (0.12, 0.08, 0.05), M('cap', emit=P['cap'], emit_str=1.2), seed + k, rough=0.02, sub=1)
    cyl('end', (1.6, 0, 0.35), 0.34, 0.34, 0.02, M('bark2'), segs=12, rot=R(90, 'Y'))

def grass_tuft(seed=17):
    rnd = random.Random(seed)
    for k in range(14):
        a = rnd.uniform(0, 2 * math.pi); h = rnd.uniform(0.25, 0.55)
        o = blob('blade', (0, 0, h / 2), (0.025, 0.01, h / 2), M('fern'), seed + k, rough=0.0, sub=1)
        o.data.transform(Matrix.Translation((rnd.uniform(-0.15, 0.15), rnd.uniform(-0.15, 0.15), 0)) @ (R(math.degrees(a), 'Z') @ R(rnd.uniform(-25, 25), 'Y')).to_4x4())

# ---- power-up orbs (HTML: blue Slow-Mo, violet Ghost, orange Magnet), each about 1 across, facing the camera (+Y)

def face_camera():
    # These were built facing -Y; the level camera looks at Blender +Y.
    for o in bpy.data.objects:
        if o.type == 'MESH': o.data.transform(R(180, 'Z').to_4x4())

def orb_shell(key, seed):
    blob('shell', (0, 0, 0), (0.46, 0.46, 0.46), M(key + 'sh', color=P[key], emit=P[key], emit_str=0.9, alpha=0.32), seed, rough=0.0, sub=3)
    torus_m('rim', Vector((0, 0, 0)), 0.47, 0.018, M(key + 'rim', color=P[key], emit=P[key], emit_str=2.2), maj=40, mnr=6, rot=R(90, 'X'))

def slowmo_orb(seed=21):
    orb_shell('slowmo', seed)
    face = M('clockface', color='#eaf8ff', emit='#bfe9ff', emit_str=0.8)
    cyl('face', (0, 0.06, 0), 0.26, 0.26, 0.05, face, segs=28, rot=R(-90, 'X'))
    torus_m('bezel', Vector((0, 0.08, 0)), 0.27, 0.03, M('bezel', color='#2b6fd0', metal=0.6, rough=0.25, emit='#3a8cff', emit_str=0.6), maj=32, mnr=6, rot=R(90, 'X'))
    ink = M('clockink', color='#173a66')
    for k in range(12):
        a = k * math.pi / 6
        blob('tick', (0.21 * math.cos(a), -0.115, 0.21 * math.sin(a)), (0.018, 0.01, 0.018), ink, seed + k, rough=0.0, sub=1)
    boxm('hourhand', (0.0, -0.12, 0.06), (0.03, 0.012, 0.13), ink)
    boxm('minhand', (0.07, -0.125, 0.0), (0.15, 0.012, 0.022), ink, rot=R(-35, 'Y'))
    blob('hub', (0, -0.13, 0), (0.03, 0.015, 0.03), M('bezel'), seed, rough=0.0, sub=1)
    cyl('crown', (0, 0.06, 0.27), 0.04, 0.04, 0.07, M('bezel'), segs=10)
    face_camera()

def ghost_orb(seed=22):
    orb_shell('ghost', seed)
    body = M('ghostb', color=P['ghostlt'], emit=P['ghost'], emit_str=1.0)
    blob('head', (0, -0.02, 0.06), (0.2, 0.16, 0.2), body, seed, rough=0.02, sub=3)
    blob('skirt', (0, -0.02, -0.08), (0.2, 0.15, 0.14), body, seed + 1, rough=0.02, sub=2)
    for k, x in enumerate((-0.14, -0.05, 0.05, 0.14)):
        blob('tail', (x, -0.02, -0.21 - 0.02 * (k % 2)), (0.055, 0.05, 0.06), body, seed + 2 + k, rough=0.0, sub=2)
    eye = M('ghosteye', color='#2a1640')
    for sx in (-1, 1):
        blob('eye', (0.07 * sx, -0.165, 0.09), (0.035, 0.02, 0.05), eye, seed + 9, rough=0.0, sub=2)
    blob('mouth', (0, -0.17, -0.01), (0.03, 0.015, 0.025), eye, seed + 10, rough=0.0, sub=1)
    face_camera()

def magnet_orb(seed=23):
    orb_shell('magnet', seed)
    red = M('magred', metal=0.3, rough=0.3, emit=P['magred'], emit_str=0.5)
    steel = M('steel', metal=0.9, rough=0.2, emit='#ffffff', emit_str=0.25)
    bpy.ops.mesh.primitive_torus_add(major_radius=0.15, minor_radius=0.055, major_segments=28, minor_segments=10)
    o = bpy.context.object; o.name = 'horseshoe'
    bm = bmesh.new(); bm.from_mesh(o.data)
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.co.y < -0.001], context='VERTS')
    bm.to_mesh(o.data); bm.free()
    o.data.transform((Matrix.Translation((0, 0, 0.04)) @ R(90, 'X').to_4x4()))   # arch on top, opening down
    o.data.materials.append(red)
    for p in o.data.polygons: p.use_smooth = True
    for sx in (-1, 1):
        cyl('leg', (0.15 * sx, 0, -0.1), 0.055, 0.055, 0.14, red, segs=12)
        cyl('tip', (0.15 * sx, 0, -0.2), 0.057, 0.057, 0.1, steel, segs=12)
    for k in range(3):   # little field sparks under the poles
        blob('spark', (-0.1 + k * 0.1, -0.02, -0.3), (0.025, 0.025, 0.025), M('magnet' + 'rim'), seed + k, rough=0.0, sub=1)

def lightning_jar(seed=24):
    # The HTML game's Infinite Lightning Jar: a glass jar, blue lid, a gold bolt inside. About 1 tall.
    glass = M('jarglass', color=P['jar'], emit=P['jar'], emit_str=0.15, alpha=0.18, rough=0.05)
    cyl('body', (0, 0, -0.42), 0.3, 0.3, 0.55, glass, segs=28)
    blob('bottom', (0, 0, -0.42), (0.3, 0.3, 0.06), glass, seed, rough=0.0, sub=3)
    blob('shoulder', (0, 0, 0.13), (0.3, 0.3, 0.1), glass, seed + 1, rough=0.0, sub=3)
    cyl('neck', (0, 0, 0.16), 0.2, 0.2, 0.12, glass, segs=24)
    lid = M('jarlid', metal=0.5, rough=0.25, emit=P['jarlid'], emit_str=0.8)
    cyl('lid', (0, 0, 0.27), 0.23, 0.23, 0.1, lid, segs=24)
    torus_m('lidrim', Vector((0, 0, 0.32)), 0.21, 0.025, lid, maj=24, mnr=6)
    bolt = M('jarbolt', color=P['bolt'], emit=P['bolt'], emit_str=3.0)
    pts = [(x * 1.45, z * 1.3) for x, z in [(0.05, 0.22), (-0.1, 0.0), (0.02, 0.0), (-0.07, -0.3), (0.12, 0.04), (0.0, 0.04), (0.1, 0.22)]]
    bm = bmesh.new()
    vs = [bm.verts.new((x, -0.04, z - 0.08)) for x, z in pts] + [bm.verts.new((x, 0.04, z - 0.08)) for x, z in pts]
    n = len(pts)
    bm.faces.new(vs[:n]); bm.faces.new(list(reversed(vs[n:])))
    for i in range(n):
        j = (i + 1) % n
        bm.faces.new((vs[i], vs[j], vs[n + j], vs[n + i]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    E.obj_from_bm('bolt', bm, bolt, False)
    blob('glow', (0, -0.12, -0.1), (0.2, 0.02, 0.26), M('jarcore', color=P['bolt'], emit=P['bolt'], emit_str=0.6, alpha=0.18), seed + 2, rough=0.0, sub=2)
    boxm('shine', (-0.2, -0.27, -0.15), (0.03, 0.01, 0.32), M('jarshine', color='#ffffff', emit='#ffffff', emit_str=1.0, alpha=0.5))

def cocoon(seed=31):
    # A silk cocoon hanging on a thread: pale bands wound round, a soft glow inside. About 1 tall, centred.
    silk = M('silk', color='#e9e2cf', rough=0.55, emit='#fff0c0', emit_str=0.12)
    band = M('silkband', color='#b9ad90', rough=0.7)
    blob('body', (0, 0, 0), (0.34, 0.32, 0.46), silk, seed, rough=0.035, sub=3)
    for k in range(6):
        z = -0.32 + k * 0.13; r = 0.345 * math.sqrt(max(0.05, 1 - (z / 0.47) ** 2))
        torus_m('band', Vector((0, 0, z)), r, 0.024, band, maj=22, mnr=5, rot=R(12 * (-1) ** k, 'X') @ R(9 * (-1) ** (k // 2), 'Y'))
    cyl('thread', (0, 0, 0.42), 0.02, 0.012, 1.1, silk, segs=5)

def sketch_page(seed=32):
    # A page from Flex's sketchbook: curled paper, a pencil dragonfly on it. About 1 tall, facing the camera (+Y).
    paper = M('paper', color='#fff4d6', rough=0.8, emit='#ffe9a8', emit_str=0.55)
    ink = M('pencil', color='#5a4632')
    bm = bmesh.new(); nx, nz = 8, 10; rows = []
    for j in range(nz + 1):
        rows.append([])
        for i in range(nx + 1):
            u, v = i / nx - 0.5, j / nz - 0.5
            y = 0.05 * math.sin(u * 5) + 0.12 * max(0, u + v - 0.55) * 3 + 0.03 * math.sin(v * 7)
            rows[-1].append(bm.verts.new((u * 0.72, y, v * 0.95)))
    for j in range(nz):
        for i in range(nx): bm.faces.new((rows[j][i], rows[j][i + 1], rows[j + 1][i + 1], rows[j + 1][i]))
    geo = bmesh.ops.extrude_face_region(bm, geom=bm.faces[:])
    bmesh.ops.translate(bm, verts=[v for v in geo['geom'] if isinstance(v, bmesh.types.BMVert)], vec=(0, 0.02, 0))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    E.obj_from_bm('page', bm, paper, False)
    boxm('tail', (0, 0.09, -0.08), (0.03, 0.02, 0.42), ink)
    blob('head', (0, 0.09, 0.19), (0.05, 0.02, 0.05), ink, seed, rough=0.0, sub=1)
    for sx in (-1, 1):
        boxm('w1', (0.13 * sx, 0.09, 0.12), (0.24, 0.02, 0.022), ink, rot=R(-18 * sx, 'Y'))
        boxm('w2', (0.12 * sx, 0.09, 0.02), (0.2, 0.02, 0.022), ink, rot=R(16 * sx, 'Y'))

PROPS = {'TreeTrunk': tree_trunk, 'TreeCrown': tree_crown, 'TreeRoots': tree_roots, 'Wasp': wasp, 'Beetle': beetle,
         'Frog': frog, 'Moth': moth, 'MothGold': lambda: moth(17, True), 'WindOrb': wind_orb, 'Moon': moon,
         'BgTree': bg_tree, 'BgTreeTall': lambda: bg_tree(20, True), 'Fern': fern, 'Mushrooms': mushrooms, 'Rock': rock,
         'Crater': crater, 'BigTree': big_tree, 'FallenLog': fallen_log, 'GrassTuft': grass_tuft,
         'SlowMoOrb': slowmo_orb, 'GhostOrb': ghost_orb, 'MagnetOrb': magnet_orb,
         'LightningJar': lightning_jar, 'Cocoon': cocoon, 'SketchPage': sketch_page}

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
