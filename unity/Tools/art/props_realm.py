# The Earth realm: every tree, landmark and crate, at real size in metres, standing on its origin.
# Usage: python3 props_realm.py <out dir>  (Art/Environments/Realm). Layout: Tools/realm/layout.py.
# All of them share ONE texture (Resources/Realm/Palette.bytes + PaletteGlow.bytes): each face points at one flat colour, a little darker or
# lighter by chance and by height. So a whole forest is one material and draws fast on a phone.
# Blender (x, y, z) becomes Unity (-x, z, -y): things that face the player at yaw 0 face Blender +Y. "_Far" = the simple copy for far away.
import sys, os, math, random, json, struct, zlib
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix, noise, kdtree
from kit import reset

COL = {  # name: (colour, glow 0..1)
 'bark': '#7a5232', 'bark2': '#6a4328', 'barkpale': '#c9b28e', 'oak': '#2f8a3a', 'oak2': '#3f9a3e', 'light': '#86c440', 'light2': '#a2d64c', 'pine': '#23704a', 'pine2': '#1f7d44',
 'orange': '#f08a22', 'gold': '#f2b634', 'olive': '#a9b838', 'jungle': '#1f8f3c', 'jungle2': '#36a838', 'vine': '#57b23a', 'mpurple': '#a067ee', 'mpurple2': '#c084ff', 'mblue': '#4f7cf0', 'mblue2': '#45b4e6',
 'palm': '#3fb848', 'coco': '#5b3a22', 'dead': '#8f8574', 'stem': '#f3ead2', 'capv': ('#7b56ff', .30), 'capc': ('#25d8d4', .30), 'capp': ('#ff63b4', .28), 'spot': ('#fff3d8', .25), 'gill': '#d9c6f2',
 'rock': '#9a9382', 'rock2': '#857e70', 'moss': '#5fa53a', 'grass': '#63b53f', 'grass2': '#8ecf4d', 'pinkfl': ('#ff8cc6', .12), 'yelfl': '#ffd447', 'whitefl': '#fff6ea', 'fern': '#3c9c3f', 'reed': '#7f9a3a', 'reedtop': '#80552e',
 'pad': '#3f9e3c', 'pad2': '#55b444', 'wood': '#a8713e', 'wood2': '#8a5a30', 'wooddk': '#5f3d22', 'iron': '#3c4048', 'clay': '#c9703c', 'claydk': '#8f4a28', 'puff': '#f4e6d0', 'puffspot': '#d86f8f',
 'red': '#e8432f', 'red2': '#c93226', 'hutgreen': '#7cc23a', 'hutgreen2': '#5ea032', 'plaster': '#f0dfb8', 'lamp': ('#ffd76a', .95), 'window': ('#ffc85a', .75), 'stone': '#8d8078', 'stone2': '#7b6f69', 'stonelt': '#a69a8e',
 'thorn': '#5a3560', 'thorn2': '#46284f', 'temple': '#d2c8ae', 'temple2': '#b9ad92', 'temple3': '#e6dec8', 'blue': ('#3a86dc', .45), 'moon': ('#cfeaff', .85), 'moonbark': '#eadfc8', 'moonleaf': ('#eceff8', .05), 'moonleaf2': ('#d5def0', .05),
 'shell': '#57a03a', 'shell2': '#6db744', 'line': '#5d4227', 'skin': '#8b9560', 'skin2': '#77814f', 'lid': '#555c36', 'isle': '#5fae3e', 'isle2': '#4c9836', 'dirt': '#97704a', 'dirt2': '#7a583a', 'dark': '#0d0a14', 'sand': '#efcf8c', 'sand2': '#dcb468',
 'ured': '#ff5148', 'ublue': '#35b0ff', 'uyel': '#ffc531', 'white': '#fbf6ea', 'plank': '#9c6a3c', 'logout': '#94633a', 'logout2': '#7f5230', 'login': '#c99a5e', 'jelly': ('#7ffcff', .9), 'shellpink': '#ffc2b4', 'mothw': ('#c9b4ff', .8),
 'cellc': ('#38e6ff', .95), 'cello': ('#ff8a2a', .9), 'steel': '#8b96a8', 'steeldk': '#4b5464', 'heart': ('#ff3f5e', .55), 'heartlt': ('#ff8a9c', .6), 'shipg': '#a9d6b4', 'shipdk': '#5f8f74', 'shipglow': ('#a8ffc4', 1.0), 'crateb': '#3d78c8', 'crateb2': '#2f62ab', 'stripe': '#ffc531'}
COL.update({'cave': '#5b5480', 'cave2': '#4c466e', 'cavefl': '#6c6490', 'cavefl2': '#5d567f', 'capglow': ('#5ffff0', .85), 'capglowp': ('#ff8ae0', .8), 'inwall': '#93aeab', 'inwall2': '#7f9b98', 'infloor': '#5f7378', 'infloor2': '#536569', 'strip': ('#8dffc0', 1.0), 'pinkl': ('#ff4a3d', .95), 'hull': '#7a9c91', 'hull2': '#668579', 'hulldk': '#3f5650',
 'hazard': '#f0c437', 'facedk': '#2a1c14', 'petal': '#ff9fd0', 'petal2': '#ffc0e2', 'accel': ('#a06bff', .95), 'accel2': ('#d9c0ff', .9), 'goo': ('#b6e03a', .3), 'paper': '#f7ecd2', 'batfur': '#6b5a7d', 'batfur2': '#7d6b90', 'talkglow': ('#b8ff9a', .7), 'moss2': '#79b84a'})      # the final plan: added at the end, so the older colours keep their places
COL.update({'batglow': ('#58e6ff', .9), 'batwing': ('#4a4fb0', .25), 'batnight': '#3a3a78', 'batnight2': '#4b4b92', 'flywing': ('#4fd0ff', .75), 'flywing2': ('#c88cff', .75), 'flyedge': '#25306e', 'budg': '#3f8f6a', 'bloom': ('#b5dcff', .5), 'bloom2': ('#86aefc', .45), 'wet': '#66748a', 'wet2': '#56647a', 'wetlt': '#8494a8', 'crystal': ('#8fe9ff', .6), 'crystal2': ('#b7a2ff', .6), 'pearl': ('#fbeadb', .16), 'pearlpink': ('#ffb7d0', .16), 'grove': '#3e5a78', 'grove2': '#345070', 'grovefl': '#4d7a6c', 'grovefl2': '#437062'})      # the night (steps 9 and 10)
NAMES = list(COL); CELLS = 32; PX = 256; SHADES = 4        # 32 x 32 cells of 8 px; each colour takes 4 cells side by side (dark .. light)
def cell(name, shade): i = NAMES.index(name) * SHADES + shade; return i % CELLS, i // CELLS
def rgb(s): return [int(s[i:i + 2], 16) for i in (1, 3, 5)]
def write_palette(out):
    base = [[(0, 0, 0)] * CELLS for _ in range(CELLS)]; glow = [[(0, 0, 0)] * CELLS for _ in range(CELLS)]
    assert len(NAMES) * SHADES <= CELLS * CELLS, len(NAMES)
    for n in NAMES:
        c, g = COL[n] if isinstance(COL[n], tuple) else (COL[n], 0); c = rgb(c)
        for s, k in enumerate((.80, .92, 1.03, 1.15)): x, y = cell(n, s); q = [min(255, int(v * k + (6 * (1.03 - k) if i == 2 else 0))) for i, v in enumerate(c)]; base[y][x] = tuple(q); glow[y][x] = tuple(min(255, int(v * g)) for v in q)
    def png(path, tab):
        px = PX // CELLS; rows = b''
        for y in range(PX): line = b''.join(bytes(tab[(PX - 1 - y) // px][x]) * px for x in range(CELLS)); rows += b'\0' + line
        ch = lambda t, d: struct.pack('>I', len(d)) + t + d + struct.pack('>I', zlib.crc32(t + d))
        open(path, 'wb').write(b'\x89PNG\r\n\x1a\n' + ch(b'IHDR', struct.pack('>IIBBBBB', PX, PX, 8, 2, 0, 0, 0)) + ch(b'IDAT', zlib.compress(rows, 9)) + ch(b'IEND', b''))
    for f, tab in (('Palette.bytes', base), ('PaletteGlow.bytes', glow)): open(os.path.join(out, f), 'wb').write(bytes(v for row in tab for c in row for v in (*c, 255)))      # first row = bottom, as Unity wants it
    if os.environ.get('REALM_PNG'): png(os.path.join(out, 'Palette.png'), base); png(os.path.join(out, 'PaletteGlow.png'), glow)

# The flat look (P, Dec 31, 2026): these have one tone for each thing instead of tones by chance, and rounded light; the game's cartoon light makes the shade. First the things on level 2's beach; more names when P likes it.
FLAT = None          # None = everything (P, Dec 31, 9:16 am: "polish up the graphics so it looks real nice ... instead of everything's built in shapes"); a set of names = only these
ROUND = {'Bush', 'BushViolet', 'BushGold', 'Rock', 'Boulder', 'TalkBush', 'TalkShy', 'TalkNosy', 'TalkStump', 'TalkTree', 'TalkShroom', 'Stump', 'Mossback', 'GiantTree', 'SkyIsle', 'MoonTree', 'HutRed', 'HutGreen', 'Pot', 'RottenLog', 'Nest'}          # rounder outlines too: one more step of triangles (only things that are few or have a _Far copy)
class Dice(random.Random):
    calm = False
    def choice(s, q):
        x = super().choice(q)
        if not s.calm or not isinstance(q[0], str): return x
        b = [c.rstrip('0123456789') for c in q]; m = max(b, key=b.count)          # tones of the same thing become one; really different colours stay mixed
        return max(q, key=lambda c: (c.rstrip('0123456789') == m, list(q).count(c))) if b.count(m) * 2 >= len(b) else x
    def uniform(s, a, b): return super().uniform(a, b)
class Build:
    """Collects faces with a colour each. bias: -1 darker .. +1 lighter for the whole piece."""
    def __init__(s, seed=1): s.v = []; s.f = []; s.rnd = Dice(seed); s.jit = .5; s.calm = False; s.round = False; s.nf = 0
    def add(s, bm, col, bias=0.0, grad=True, flat_top=None):
        n0 = len(s.v); bm.verts.ensure_lookup_table(); zs = [v.co.z for v in bm.verts]; lo, hi = min(zs), max(zs); s.v += [tuple(v.co) for v in bm.verts]
        if s.calm:          # one tone for the whole piece; the dice are thrown as often as before, so everything stays in its place
            for _ in range(s.nf or len(bm.faces)): s.rnd.uniform(0, 1); pick = col if isinstance(col, str) else s.rnd.choice(col)
            s.nf = 0; q = max(0, min(3, int(round(1.7 + bias))))
            for f in bm.faces: s.f.append(([v.index + n0 for v in f.verts], flat_top if flat_top and f.normal.z > .6 else pick, q))
            bm.free(); return
        for f in bm.faces:
            c = f.calc_center_median(); up = f.normal.z; t = (c.z - lo) / max(1e-6, hi - lo)
            q = 1.5 + bias + (1.1 * up + .9 * (t - .5) if grad else .5 * up) + s.rnd.uniform(-.55, .55); q = 1.7 + bias if s.calm else q; name = col if isinstance(col, str) else s.rnd.choice(col)
            if flat_top and up > .6: name = flat_top
            s.f.append(([v.index + n0 for v in f.verts], name, max(0, min(3, int(round(q))))))
        bm.free()
    def place(s, bm, loc=(0, 0, 0), rot=None, scale=None):
        if scale: bmesh.ops.scale(bm, vec=scale if hasattr(scale, '__len__') else (scale,) * 3, verts=bm.verts)
        if rot: bmesh.ops.rotate(bm, cent=(0, 0, 0), matrix=rot, verts=bm.verts)
        bmesh.ops.translate(bm, vec=loc, verts=bm.verts); bm.verts.index_update(); bm.normal_update(); return bm
    def blob(s, loc, size, col, sub=1, rough=.22, bias=0, seed=None, rot=None, flat_top=None, cut=None):
        s.nf = 20 * 4 ** (sub - 1); sub += int(s.round and sub < 3); bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=sub, radius=1.0); off = Vector((s.rnd.random() * 50, s.rnd.random() * 50, s.rnd.random() * 50))
        for v in bm.verts: v.co *= 1 + rough * noise.noise(v.co * 1.4 + off) * 1.6
        if cut is not None:
            for v in bm.verts: v.co.z = max(v.co.z, cut)
        s.add(s.place(bm, loc, rot, size), col, bias, flat_top=flat_top)
    def cone(s, loc, r1, r2, h, col, seg=7, bias=0, rot=None, rough=0, grad=True, flat_top=None, turn=True):
        s.nf = seg + 2 if s.round and not rough and seg > 6 else 0; seg *= 2 if s.nf else 1; bm = bmesh.new(); bmesh.ops.create_cone(bm, cap_ends=True, segments=seg, radius1=r1, radius2=r2, depth=h); bmesh.ops.translate(bm, vec=(0, 0, h / 2), verts=bm.verts)
        if turn: bmesh.ops.rotate(bm, cent=(0, 0, 0), matrix=Matrix.Rotation(s.rnd.random() * 6, 3, 'Z'), verts=bm.verts)
        if rough:
            for v in bm.verts: v.co += Vector((s.rnd.uniform(-1, 1), s.rnd.uniform(-1, 1), s.rnd.uniform(-.4, .4))) * rough
        s.add(s.place(bm, loc, rot), col, bias, grad, flat_top)
    def box(s, loc, size, col, rot=None, bias=0, flat_top=None):
        """loc = middle of the bottom."""
        bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0); bmesh.ops.translate(bm, vec=(0, 0, .5), verts=bm.verts); s.add(s.place(bm, loc, rot, size), col, bias, False, flat_top)
    def limb(s, pts, rs, col, seg=6, bias=0, caps=True):
        """A bent tube through pts with radius rs."""
        bm = bmesh.new(); rings = []; pts = [Vector(p) for p in pts]
        for i, (p, r) in enumerate(zip(pts, rs)):
            d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized(); a = d.cross(Vector((0, 1, 0)) if abs(d.y) < .9 else Vector((1, 0, 0))).normalized(); b = d.cross(a)
            rings.append([bm.verts.new(p + (a * math.cos(k / seg * 6.2832) + b * math.sin(k / seg * 6.2832)) * r) for k in range(seg)])
        for A, B in zip(rings[:-1], rings[1:]):
            for k in range(seg): bm.faces.new((A[k], A[(k + 1) % seg], B[(k + 1) % seg], B[k]))
        if caps: bm.faces.new(rings[0][::-1]); bm.faces.new(rings[-1])
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces); s.add(s.place(bm), col, bias)
    def grid(s, fn, nu, nv, colfn, wrap=False, flip=False):
        """A surface: fn(u, v) -> point, colfn(centre, normal) -> (colour, shade bias)."""
        if s.round and nu * nv <= 260:          # twice as fine; the colours are asked for the rough cells, so the dice fall as before
            k0, m0 = len(s.v), len(s.f); s.round = False; s.grid(fn, nu, nv, colfn, wrap, flip); s.round = True; rough_ = s.f[m0:]; mid = [sum((Vector(s.v[i]) for i in f[0]), Vector()) / 4 for f in rough_]; del s.v[k0:], s.f[m0:]
            if not rough_: return
            NU, NV = nu * 2, nv * 2; w = NU if wrap else NU + 1; s.v += [tuple(fn(i / NU, j / NV)) for j in range(NV + 1) for i in range(NU + (0 if wrap else 1))]; tree = kdtree.KDTree(len(mid)); [tree.insert(c, i) for i, c in enumerate(mid)]; tree.balance()
            for j in range(NV):
                for i in range(NU):
                    a, b = k0 + j * w + i, k0 + j * w + (i + 1) % w; q = [a, b, b + w, a + w] if not flip else [a, a + w, b + w, b]; p = [Vector(s.v[k]) for k in q]
                    if (p[2] - p[0]).cross(p[3] - p[1]).length < 1e-9: continue
                    g = rough_[tree.find(sum(p, Vector()) / 4)[1]]; s.f.append((q, g[1], g[2]))
            return
        n0 = len(s.v); s.v += [tuple(fn(i / nu, j / nv)) for j in range(nv + 1) for i in range(nu + (0 if wrap else 1))]; w = nu if wrap else nu + 1
        for j in range(nv):
            for i in range(nu):
                a, b = n0 + j * w + i, n0 + j * w + (i + 1) % w; q = [a, b, b + w, a + w] if not flip else [a, a + w, b + w, b]; p = [Vector(s.v[k]) for k in q]; c = sum(p, Vector()) / 4; nr = (p[2] - p[0]).cross(p[3] - p[1])
                if nr.length < 1e-9: continue
                nr.normalize(); name, bias = colfn(c, nr); s.f.append((q, name, max(0, min(3, int(round(1.5 + bias + .8 * nr.z + s.rnd.uniform(-s.jit, s.jit) if not s.calm else 1.7 + bias))))))
    def export(s, name, out):
        me = bpy.data.meshes.new(name); me.from_pydata(s.v, [], [f[0] for f in s.f]); uv = me.uv_layers.new(name='UVMap')
        for p, (_, n, sh) in zip(me.polygons, s.f):
            x, y = cell(n, sh); p.use_smooth = s.calm
            for l in p.loop_indices: uv.data[l].uv = ((x + .5) / CELLS, (y + .5) / CELLS)
        me.validate(); s.calm and me.set_sharp_from_angle(angle=math.radians(50 if not s.round else 62)); mt = bpy.data.materials.get('Realm') or bpy.data.materials.new('Realm'); me.materials.append(mt)
        o = bpy.data.objects.new(name, me); bpy.context.collection.objects.link(o)
        bpy.context.view_layer.update()
        for q in bpy.context.view_layer.objects: q.select_set(q == o)
        bpy.context.view_layer.objects.active = o; tris = sum(len(p.vertices) - 2 for p in me.polygons)
        bpy.ops.export_scene.fbx(filepath=os.path.join(out, name + '.fbx'), use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
        return tris, o
R = lambda deg, axis='Z': Matrix.Rotation(math.radians(deg), 3, axis)
rad = math.radians

# ---------------------------------------------------------------- trees
def round_tree(b, h, cr, cols, tr, trunk='bark', n=5, sub=1, lean=0):
    b.cone((0, 0, 0), tr, tr * .62, h * .56, trunk, seg=6, rough=tr * .12)
    if sub > 0:
        for k in range(3): a = k * 2.1 + .4; b.limb([(0, 0, h * .42), (math.cos(a) * cr * .4, math.sin(a) * cr * .4, h * .6)], [tr * .4, tr * .2], trunk, seg=4)
    z0 = h - cr * 1.0
    for k in range(n):
        a = k * 2.399; q = cr * (.0 if k == 0 else .52); s = cr * (.74 if k == 0 else b.rnd.uniform(.5, .62)); z = z0 + (cr * .28 if k == 0 else b.rnd.uniform(-.34, .22) * cr)
        b.blob((math.cos(a) * q, math.sin(a) * q, z), (s, s, s * .88), cols, sub=sub if k else max(1, sub), rough=.2)
def far_tree(b, h, cr, cols, tr, trunk='bark'):
    b.cone((0, 0, 0), tr * 1.1, tr * .7, h * .5, trunk, seg=3); bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=1, radius=1); b.add(b.place(bm, (0, 0, h - cr * .95), None, (cr, cr, cr * .92)), cols, 0)
def pine(b, h, r, cols, tr, layers=4, seg=8, trunk='bark2'):
    b.cone((0, 0, 0), tr, tr * .6, h * .35, trunk, seg=5)
    for k in range(layers): t = k / layers; b.cone((0, 0, h * (.14 + .66 * t)), r * (1 - .66 * t), r * .06, h * (.36 - .07 * t), cols, seg=seg, bias=-.35 + .3 * k, rough=.05 * r)
def oak(b): round_tree(b, 10, 3.6, ['oak', 'oak2'], .5, n=5, sub=2)
def oak_far(b): far_tree(b, 10, 3.5, ['oak', 'oak2'], .5)
def oaklight(b): round_tree(b, 9, 3.4, ['light', 'light2', 'light'], .45, n=5, sub=2)
def oaklight_far(b): far_tree(b, 9, 3.3, ['light', 'light2'], .45)
def pine_(b): pine(b, 12.5, 2.9, ['pine', 'pine2'], .45)
def pine_far(b): b.cone((0, 0, 0), .5, .4, 2.2, 'bark2', seg=3); b.cone((0, 0, 1.8), 2.8, .1, 10.7, ['pine', 'pine2'], seg=6)
def elder(cols):
    def f(b):
        b.cone((0, 0, 0), 1.9, 1.15, 2.6, 'bark', seg=8, rough=.15); b.cone((0, 0, 2.2), 1.2, .7, 15, 'bark', seg=8, rough=.08)
        for k in range(5): a = k * 1.257 + .3; b.limb([(0, 0, 13 + k * .5), (math.cos(a) * 2.6, math.sin(a) * 2.6, 16.5 + k * .6), (math.cos(a) * 4.4, math.sin(a) * 4.4, 19 + k * .5)], [.5, .32, .14], 'bark', seg=5)
        for k in range(8): a = k * 2.399; q = 0 if k == 0 else 4.4 + .5 * math.sin(k * 3); s = 4.6 if k == 0 else b.rnd.uniform(3.0, 3.9); b.blob((math.cos(a) * q, math.sin(a) * q, 23 if k == 0 else b.rnd.uniform(17.5, 23)), (s, s, s * .78), cols, sub=2, rough=.2)
    return f
def elder_far(cols):
    def f(b): b.cone((0, 0, 0), 1.5, .8, 17, 'bark', seg=4); [b.blob((math.cos(k * 2.1) * 3 * (k > 0), math.sin(k * 2.1) * 3 * (k > 0), 21 - k), (5.2, 5.2, 4.4), cols, sub=1, rough=.12) for k in range(3)]
    return f
def jungle(b):
    b.limb([(0, 0, 0), (.3, .1, 4), (-.2, .3, 8), (.1, 0, 11.5)], [.75, .5, .42, .3], 'bark2', seg=7)
    for k in range(4): a = k * 1.57; b.limb([(math.cos(a) * 1.1, math.sin(a) * 1.1, 0), (math.cos(a) * .4, math.sin(a) * .4, 1.8)], [.16, .28], 'bark2', seg=4)
    for k in range(7): a = k * 2.399; q = 0 if k == 0 else 3.1; s = 3.3 if k == 0 else b.rnd.uniform(1.9, 2.6); b.blob((math.cos(a) * q, math.sin(a) * q, 12.2 + b.rnd.uniform(-.7, .6)), (s, s, s * .42), ['jungle', 'jungle2'], sub=2, rough=.2)
    for k in range(6): a = k * 1.05 + .3; l = b.rnd.uniform(3, 6.5); x, y = math.cos(a) * 3.4, math.sin(a) * 3.4; b.limb([(x, y, 11.6), (x * 1.04, y * 1.04, 11.6 - l * .5), (x, y, 11.6 - l)], [.07, .06, .03], 'vine', seg=3)
def jungle_far(b): b.cone((0, 0, 0), .7, .4, 11.5, 'bark2', seg=3); b.blob((0, 0, 12), (5.0, 5.0, 1.9), ['jungle', 'jungle2'], sub=1, rough=.12)
def leaf(b, a, l, w, up, droop, col, z=0.0, n=3):
    """A long bent leaf from the origin, both sides."""
    pts = [(l * t, w * math.sin(math.pi * min(1, .12 + .88 * t) ) * (1 - .15 * t), z + up * t - droop * t * t) for t in [i / n for i in range(n + 1)]]; c, s = math.cos(a), math.sin(a); n0 = len(b.v)
    for x, y, zz in pts: b.v += [(x * c - y * s, x * s + y * c, zz - .12 * abs(y)), (x * c + y * s, x * s - y * c, zz - .12 * abs(y))]
    for i in range(n): q = [n0 + 2 * i, n0 + 2 * i + 1, n0 + 2 * i + 3, n0 + 2 * i + 2]; sh = max(0, min(3, int(round(1.6 + i * .4 + b.rnd.uniform(-.4, .4) * (not b.calm))))); b.f.append((q, col, sh))     # one face: the material draws both sides
def jungleleaf(b): [leaf(b, k * .785 + b.rnd.uniform(-.2, .2), b.rnd.uniform(1.6, 2.3), .42, 2.4, 1.9, 'jungle2' if k % 2 else 'vine') for k in range(8)]
def moonpurple(b): round_tree(b, 12, 4.0, ['mpurple', 'mpurple2', 'mpurple'], .5, trunk='barkpale', n=6, sub=2)
def moonpurple_far(b): far_tree(b, 12, 3.9, ['mpurple', 'mpurple2'], .5, 'barkpale')
def moonblue(b): pine(b, 13.5, 2.9, ['mblue', 'mblue', 'mblue2'], .45, trunk='barkpale')
def moonblue_far(b): b.cone((0, 0, 0), .5, .4, 2.4, 'barkpale', seg=3); b.cone((0, 0, 2), 2.8, .1, 11.5, ['mblue', 'mblue2'], seg=6)
def palm(b):
    b.limb([(0, 0, -.3), (.35, 0, 2.6), (1.0, 0, 5.4), (2.0, 0, 8.2)], [.42, .32, .27, .22], 'barkpale', seg=6)
    for k in range(10): n0 = len(b.v); leaf(b, k * .6283, 3.9, 1.05, 1.5, 3.4, 'palm'); b.v[n0:] = [(x + 2.0, y, z + 8.2) for x, y, z in b.v[n0:]]
    for k in range(3): b.blob((2.0 + .3 * math.cos(k * 2.1), .3 * math.sin(k * 2.1), 7.95), (.22, .22, .24), 'coco', sub=1, rough=0)
def palm_far(b):
    b.limb([(0, 0, 0), (.9, 0, 5), (2.0, 0, 8.2)], [.4, .28, .2], 'barkpale', seg=3)
    for k in range(6): n0 = len(b.v); leaf(b, k * 1.047, 3.9, 1.3, 1.4, 3.2, 'palm', n=2); b.v[n0:] = [(x + 2.0, y, z + 8.2) for x, y, z in b.v[n0:]]
def dead(b):
    b.limb([(0, 0, -3), (0, 0, 1), (.25, .1, 5), (-.1, .2, 8.6)], [.8, .5, .3, .07], 'dead', seg=6)
    for z, a, l in ((3.4, .4, 2.4), (4.8, 2.7, 2.0), (5.9, 4.5, 1.7), (6.8, 1.2, 1.1)): c, s = math.cos(a), math.sin(a); b.limb([(.15, .1, z), (c * l * .6, s * l * .6, z + .5), (c * l, s * l, z + 1.5)], [.17, .11, .03], 'dead', seg=4)
def dead_far(b): b.limb([(0, 0, -2), (.1, .1, 8.6)], [.6, .08], 'dead', seg=3); b.limb([(.1, .1, 4), (2, .8, 6)], [.16, .04], 'dead', seg=3)
def shroom(cap):
    def f(b):
        b.limb([(0, 0, -.6), (.1, 0, 2.5), (-.1, .1, 6), (0, 0, 9)], [1.25, .95, .72, .85], 'stem', seg=9)
        def dome(u, v): a = u * 6.2832; t = v * math.pi * .5; q = 4.9 * max(0, math.cos(t)) ** .75 * (1 + .03 * math.sin(a * 3 + 1)); return (math.cos(a) * q, math.sin(a) * q, 7.7 + 3.1 * max(0, math.sin(t)) ** 1.1)
        b.grid(dome, 18, 6, lambda c, n: (cap, -.2 + (c.z - 9) * .25), wrap=True)
        b.grid(lambda u, v: (math.cos(u * 6.2832) * (4.9 - 4.1 * v), math.sin(u * 6.2832) * (4.9 - 4.1 * v), 7.7 + .9 * v), 18, 2, lambda c, n: ('gill', -.4), wrap=True, flip=True)
        for k in range(9): a = k * 2.399; t = .25 + .62 * ((k * 5) % 9) / 9; q = 4.9 * max(0, math.cos(t * 1.5)) ** .75; z = 7.7 + 3.1 * math.sin(t * 1.5) ** 1.1; b.blob((math.cos(a) * q, math.sin(a) * q, z), (.62, .62, .3), 'spot', sub=1, rough=.05, rot=None)
    return f
def shroom_far(cap):
    def f(b): b.cone((0, 0, 0), 1.0, .75, 8.4, 'stem', seg=5); b.blob((0, 0, 7.9), (4.9, 4.9, 2.9), cap, sub=2, rough=0, cut=-.08)
    return f
# ---------------------------------------------------------------- small plants and rocks
def bush(cols):
    def f(b): [b.blob(p, (s, s, s * .85), cols, sub=1, rough=.2) for p, s in (((0, 0, .65), .95), ((.8, .25, .5), .7), ((-.7, -.35, .45), .68))]
    return f
def fern(b): [leaf(b, k * .9, 1.1, .16, 1.0, .75, 'fern', n=2) for k in range(7)]
def rock(b): b.blob((0, 0, .3), (1.0, .8, .62), ['rock', 'rock2'], sub=1, rough=.3)
def boulder(b): b.blob((0, 0, 1.0), (2.2, 1.9, 1.65), ['rock', 'rock2'], sub=2, rough=.26, flat_top='moss')
def flowers(b):
    for k in range(6):
        a, q = k * 2.4, .15 + .11 * k; x, y, h = math.cos(a) * q, math.sin(a) * q, b.rnd.uniform(.35, .65); b.cone((x, y, 0), .03, .02, h, 'grass', seg=3); b.cone((x, y, h - .03), .05, .17, .1, ['pinkfl', 'yelfl', 'whitefl'][k % 3], seg=5, bias=.6)
def grass(b):
    for k in range(6): a = k * 1.05 + b.rnd.uniform(-.3, .3); h = b.rnd.uniform(.3, .55); x, y = math.cos(a) * .16, math.sin(a) * .16; n0 = len(b.v); w = .07; b.v += [(x - math.sin(a) * w, y + math.cos(a) * w, 0), (x + math.sin(a) * w, y - math.cos(a) * w, 0), (x * 2.4, y * 2.4, h)]; c = 'grass2' if k % 2 else 'grass'; b.f += [([n0, n0 + 1, n0 + 2], c, 2), ([n0 + 2, n0 + 1, n0], c, 1)]
def reeds(b):
    for k in range(6): a = k * 1.1; x, y, h = math.cos(a) * .35, math.sin(a) * .35, b.rnd.uniform(1.5, 2.4); b.cone((x, y, -.4), .045, .03, h + .4, 'reed', seg=3); (b.cone((x, y, h - .5), .1, .09, .5, 'reedtop', seg=5) if k % 2 else None)
def glowcluster(b):
    for k, (x, y, h, r) in enumerate(((0, 0, .85, .42), (.5, .2, .5, .28), (-.35, .4, .4, .24), (-.2, -.45, .6, .3))): b.cone((x, y, 0), r * .3, r * .24, h, 'stem', seg=5); b.blob((x, y, h), (r, r, r * .62), ['capv', 'capc', 'capp', 'capc'][k], sub=1, rough=.05, cut=-.15, bias=.5)
def lily(flower):
    def f(b):
        n = 11; n0 = len(b.v); b.v += [(0, 0, .02)] + [(1.75 * math.cos(.25 + k / n * 5.8), 1.75 * math.sin(.25 + k / n * 5.8), .05) for k in range(n + 1)]
        for k in range(n): b.f.append(([n0, n0 + 1 + k, n0 + 2 + k], 'pad' if k % 2 else 'pad2', 2))
        if flower: [leaf(b, k * 1.047, .55, .2, .55, .1, 'pinkfl', z=.08, n=2) for k in range(6)]; b.blob((0, 0, .22), (.15, .15, .14), 'yelfl', sub=1, rough=0)
    return f
def shells(b): b.cone((0, 0, 0), .22, .02, .16, 'shellpink', seg=7, rot=R(20, 'X')); b.blob((.5, .3, .05), (.16, .12, .09), 'white', sub=1); b.blob((-.4, .35, .04), (.1, .12, .07), 'sand2', sub=1)
# ---------------------------------------------------------------- things to shoot
def crate(b):
    b.box((0, 0, .04), (1.0, 1.0, 1.0), 'wood')
    for z in (.02, .9): [b.box(p, s, 'wooddk') for p, s in (((0, .5, z), (1.1, .1, .16)), ((0, -.5, z), (1.1, .1, .16)), ((.5, 0, z), (.1, 1.1, .16)), ((-.5, 0, z), (.1, 1.1, .16)))]
    for x in (-.5, .5): [b.box((x, y, 0), (.13, .13, 1.08), 'wood2') for y in (-.5, .5)]
def pot(b):
    prof = [(.26, 0), (.46, .28), (.5, .55), (.34, .84), (.26, .95), (.36, 1.06)]; b.grid(lambda u, v: (lambda p, q, t: ((p[0] + (q[0] - p[0]) * t) * math.cos(u * 6.2832), (p[0] + (q[0] - p[0]) * t) * math.sin(u * 6.2832), p[1] + (q[1] - p[1]) * t))(prof[min(4, int(v * 5 + 1e-6))], prof[min(5, int(v * 5 + 1e-6) + 1)], v * 5 - min(4, int(v * 5 + 1e-6))), 9, 5, lambda c, n: ('claydk' if .45 < c.z < .6 else 'clay', 0), wrap=True, flip=False); b.cone((0, 0, .9), .3, .3, .06, 'dark', seg=9)
def rottenlog(b): b.cone((-1.2, 0, .42), .44, .4, 2.4, 'bark', seg=9, rot=R(90, 'Y'), rough=.03); b.v and None; [b.blob((x, .1, .8), (.35, .28, .12), 'moss', sub=1) for x in (-.7, .1, .8)]; b.cone((1.18, 0, .42), .3, .3, .05, 'login', seg=9, rot=R(90, 'Y')); b.cone((-1.24, 0, .42), .32, .32, .05, 'login', seg=9, rot=R(90, 'Y'))
def puffball(b): b.blob((0, 0, .72), (.95, .95, .8), 'puff', sub=2, rough=.06); [b.blob((math.cos(k * 2.4) * .72, math.sin(k * 2.4) * .72, .75 + .4 * math.sin(k * 1.7)), (.2, .2, .16), 'puffspot', sub=1, rough=0) for k in range(8)]
def lantern(b):
    b.limb([(0, 0, -.3), (.03, 0, 1.4), (0, 0, 2.5)], [.12, .09, .08], 'wooddk', seg=6); b.box((.3, 0, 2.42), (.8, .09, .09), 'wooddk'); b.cone((.62, 0, 1.72), .2, .24, .46, 'iron', seg=6); b.cone((.62, 0, 2.16), .3, .05, .2, 'iron', seg=6); b.blob((0, 0, .02), (.42, .4, .2), 'moss', sub=1)
def lanternlight(b): b.cone((.62, 0, 1.76), .21, .25, .38, 'lamp', seg=6, bias=1)
# ---------------------------------------------------------------- landmarks
def hut(roof, roof2):
    def f(b):
        for k in range(6): a = k * 1.047; b.cone((math.cos(a) * 1.9, math.sin(a) * 1.9, -.6), .16, .14, 2.0, 'wooddk', seg=5)
        b.cone((0, 0, 1.3), 2.7, 2.7, .22, 'wood2', seg=12); b.cone((0, 0, 1.5), 2.05, 1.95, 2.3, 'plaster', seg=12, grad=False)
        def dome(u, v): a = u * 6.2832; t = v * 1.5708; q = 3.15 * max(0, math.cos(t)) ** .8 * (1 + .035 * math.sin(a * 4)); return (math.cos(a) * q, math.sin(a) * q, 3.45 + 2.0 * math.sin(t))
        b.grid(dome, 14, 5, lambda c, n: (roof if b.rnd.random() < .7 or b.calm else roof2, 0), wrap=True); b.grid(lambda u, v: (math.cos(u * 6.2832) * (3.15 - 1.4 * v), math.sin(u * 6.2832) * (3.15 - 1.4 * v), 3.45 + .2 * v), 14, 1, lambda c, n: (roof2, -1), wrap=True, flip=True)
        b.box((0, 1.95, 1.5), (1.05, .2, 1.75), 'wooddk'); b.blob((0, 1.98, 3.2), (.53, .1, .3), 'wooddk', sub=1, rough=0); [b.blob((s * 1.32, 1.5, 2.75), (.34, .16, .34), 'window', sub=1, rough=0, bias=1) for s in (-1, 1)]
        b.box((0, 3.5, .55), (1.3, 2.6, .1), 'wood', rot=None); b.limb([(0, 2.6, 1.42), (0, 4.6, .05)], [.5, .5], 'wood2', seg=4)
        b.limb([(-2.4, .9, 3.1), (-2.75, 1.2, 3.0)], [.05, .04], 'wooddk', seg=4); b.blob((-2.8, 1.25, 2.72), (.22, .22, .28), 'lamp', sub=1, rough=0, bias=1)
        for k in range(5): a = k * 1.3; b.blob((math.cos(a) * 1.9, math.sin(a) * 1.9, 4.55), (.34, .34, .14), 'white', sub=1, rough=.05)
    return f
def pond(b): b.grid(lambda u, v: (math.cos(u * 6.2832) * 10.6 * (.03 + .97 * v), math.sin(u * 6.2832) * 10.6 * (.03 + .97 * v), 0), 24, 1, lambda c, n: ('blue', 0), wrap=True)
def shopstall(b):
    for x in (-1.8, 1.8): [b.cone((x, y, 0), .1, .09, 2.7, 'wood2', seg=5) for y in (-1.1, 1.1)]
    b.box((0, .9, .0), (3.6, .5, 1.0), 'wood', flat_top='wood2'); [b.box((-1.75 + .5 * k, 0, 2.7 + .0), (.5, 3.0, .12), 'red' if k % 2 else 'white', rot=R(-12, 'X')) for k in range(8)]; [b.blob((x, .9, 1.15), (.22, .22, .2), c, sub=1, rough=0) for x, c in ((-1.1, 'capc'), (-.3, 'yelfl'), (.5, 'capp'), (1.2, 'lamp'))]
def cavemouth(b):
    # a rock arch on the hill's south side; Blender +Y is Unity -Z (south), so it faces the path
    b.blob((0, -3.2, 4.6), (7.6, 4.6, 7.0), 'dark', sub=2, rough=.03, cut=-.75)
    for k in range(15): a = rad(-8 + k * 14.0); q = 8.9 + .5 * math.sin(k * 2.3); s = b.rnd.uniform(1.6, 2.4); b.blob((math.cos(a) * q, .4 + .6 * math.sin(k * 1.7), .3 + math.sin(a) * q * .98), (s, s * 1.15, s * .95), ['rock', 'rock2'], sub=1, rough=.28, flat_top='moss')
    for k in range(11): a = rad(10 + k * 16); b.blob((math.cos(a) * 11.5, -3.2, .2 + math.sin(a) * 10.8), (2.6, 3.4, 2.2), ['rock2', 'moss'], sub=1, rough=.25, flat_top='moss')
    for x, y, h, r, c in ((-8.0, 4.2, 2.6, 1.5, 'capc'), (8.4, 3.6, 3.6, 2.0, 'capv'), (6.2, 5.4, 1.5, .9, 'capp'), (-10.2, 2.8, 1.7, 1.0, 'capp'), (-3.4, -.4, .9, .6, 'capc'), (3.0, -.6, .7, .5, 'capv')): b.cone((x, y, -.2), r * .32, r * .25, h + .2, 'stem', seg=7); b.blob((x, y, h), (r, r, r * .65), c, sub=2, rough=.03, cut=-.12, bias=.5)
    for k in range(5): b.cone((-4 + 2 * k, -.4, 9.3 - abs(k - 2) * .9), .05, .5, 1.3 + .4 * (k % 2), 'rock2', seg=5, rot=None)
def gianttree(b):
    H_ = 90
    for k in range(9): a = k * .698; c, s = math.cos(a), math.sin(a); b.limb([(c * 16.5, s * 16.5, -4), (c * 12, s * 12, 1.2), (c * 7.5, s * 7.5, 6), (c * 6, s * 6, 14)], [1.0, 2.0, 2.7, 1.6], 'bark', seg=7)
    b.limb([(0, 0, -3), (0, 0, 8), (1, .5, 24), (-.6, -.5, 42), (.5, 0, 60), (0, 0, 74)], [10.2, 8.3, 7.0, 6.3, 4.6, 2.2], ['bark', 'bark', 'bark2'], seg=16)
    b.blob((0, 7.7, 5.0), (3.2, 2.0, 5.2), 'dark', sub=2, rough=.03); [b.blob((math.cos(rad(a)) * 3.8, 8.6, 4.6 + math.sin(rad(a)) * 6.0), (1.0, 1.0, 1.1), 'bark2', sub=1) for a in range(-20, 201, 22)]
    # branches carry the nests (angles and heights match layout.py; Unity yaw a -> Blender (-sin a, -cos a))
    for a, z, d in ((20, 18.6, 15), (140, 31.6, 16), (255, 43.6, 15), (330, 55.6, 14)): c, s = -math.sin(rad(a)), -math.cos(rad(a)); b.limb([(c * 4, s * 4, z - 7), (c * 9, s * 9, z - 3.2), (c * (d + 2), s * (d + 2), z - 1.2), (c * (d + 9), s * (d + 9), z + 2.5)], [2.0, 1.5, 1.1, .4], 'bark', seg=7)
    for k in range(7): a = k * .9; c, s = math.cos(a), math.sin(a); b.limb([(0, 0, 58 + k), (c * 12, s * 12, 66 + k), (c * 21, s * 21, 71 + k)], [2.4, 1.4, .4], 'bark', seg=6)
    puffs = [(0, 0, 80, 17)] + [(math.cos(k * .785) * 19, math.sin(k * .785) * 19, 72 + 3.5 * math.sin(k * 2.2), 13.5 + 1.8 * math.sin(k * 1.3)) for k in range(8)] + [(math.cos(k * 1.257 + .5) * 11, math.sin(k * 1.257 + .5) * 11, 86, 10.5) for k in range(5)] + [(math.cos(k * 1.1) * 27, math.sin(k * 1.1) * 27, 64 + 2 * math.cos(k * 3), 9.0) for k in range(6)]
    for x, y, z, r in puffs: b.blob((x, y, z), (r, r, r * .74), ['oak', 'oak2', 'oak'], sub=3 if r > 12 else 2, rough=.17)
def nest(b):
    for k in range(3): bm = bmesh.new(); [None]; b.grid(lambda u, v, k=k: (math.cos(u * 6.2832) * (3.6 + .25 * k + .5 * math.cos(v * 6.2832)), math.sin(u * 6.2832) * (3.6 + .25 * k + .5 * math.cos(v * 6.2832)), .1 + .42 * k + .34 * math.sin(v * 6.2832)), 14, 5, lambda c, n: (b.rnd.choice(['wood', 'wood2', 'wooddk', 'barkpale']), 0), wrap=True); bm.free()
    b.cone((0, 0, -.45), 2.4, 3.7, 1.0, 'wood2', seg=12, flat_top='barkpale'); [b.limb([(math.cos(k * 1.9) * 3.4, math.sin(k * 1.9) * 3.4, .9), (math.cos(k * 1.9 + .5) * 5.0, math.sin(k * 1.9 + .5) * 5.0, 1.3)], [.09, .04], 'wooddk', seg=3) for k in range(9)]
def tower(b, x, y, r, h, roof, wins=3):
    b.cone((x, y, -1), r * 1.12, r, h + 1, ['stone', 'stone2', 'stone'], seg=12, grad=False, turn=False); b.cone((x, y, h - .1), r * 1.0, r * 1.22, .9, 'stone2', seg=12, turn=False); b.cone((x, y, h + .8), r * 1.22, r * 1.22, .5, 'stonelt', seg=12, turn=False)
    b.cone((x, y, h + 1.3), r * 1.42, .05, r * 2.1, ['red', 'red2'], seg=12, turn=False); b.cone((x, y, h + 1.2 + r * 2.0), .06, .05, 1.3, 'iron', seg=4)
    for k in range(wins): a = k * 6.2832 / wins + .4; b.box((x + math.cos(a) * r * 1.0, y + math.sin(a) * r * 1.0, h * .62), (.5, .5, 1.5), 'dark', rot=R(math.degrees(a)))
def castle(b):
    U = lambda deg, r: (-r * math.cos(rad(deg)), -r * math.sin(rad(deg)))        # Unity (x, z) -> Blender (-x, -y)
    for i in range(6): x, y = U(60 * i, 30); tower(b, x, y, 3.5, 13, True)
    for i in range(6):
        A, B = Vector(U(60 * i, 30)), Vector(U(60 + 60 * i, 30)); d = B - A; ang = R(math.degrees(math.atan2(d.y, d.x)))
        def piece(t, w, z=0, h=9, th=2.4): p = A + d * t; b.box((p.x, p.y, z - (1 if z == 0 else 0)), (w, th, h + (1 if z == 0 else 0)), ['stone', 'stone2'], rot=ang)
        gate = i == 4
        if gate: piece(.2, 12); piece(.8, 12); piece(.5, 6.6, 6.8, 2.2, 2.6); [piece(.5 + s * .11, .5, 0, 7, 2.7) for s in (-1, 1)]
        else: piece(.5, 30)
        n = 13
        for k in range(n):
            t = (k + .5) / n; p = A + d * t; o = Vector((d.y, -d.x)).normalized(); o = o if o.dot(A + d * .5) > 0 else -o; q = p + o * 1.0
            if k % 2 == 0: b.box((q.x, q.y, 9), (1.3, .5, .95), 'stonelt', rot=ang)
        if i in (3, 5): p = A + d * .5; o = (A + d * .5).normalized() * 1.35; b.box((p.x + o.x, p.y + o.y, 3.2), (2.6, .12, 4.6), 'red2', rot=ang)
    tower(b, 0, 0, 7.3, 24, True, 5); b.cone((0, 0, 0), 8.6, 8.0, 3.0, 'stone2', seg=12)
    b.box((0, 7.6, 0), (3.6, 1.4, 5.2), 'wooddk'); b.blob((0, 7.7, 5.2), (1.8, .75, 1.5), 'wooddk', sub=1, rough=0)
    # stairs up to the wall walk on the north side (Unity: x -6 .. +6, z +23.4, rising 9 m); same numbers in layout.py
    for k in range(12): b.box((6 - (k + .5), -23.4, -.5), (1.04, 2.6, .5 + 9 * (k + 1) / 12), 'stonelt' if k % 2 else 'stone')
    for k in range(9): a = rad(20 + k * 37); q = 13 + 7 * ((k * 5) % 9) / 9; b.blob((math.cos(a) * q, math.sin(a) * q, 0), (1.3, 1.0, .5), ['stone', 'rock'], sub=1, rough=.3)
    for k in range(10): a = rad(30 + 36 * k); b.limb([(math.cos(a) * 30.6, math.sin(a) * 30.6, 9.4 - 3 * (k % 2)), (math.cos(a) * 32, math.sin(a) * 32, 5), (math.cos(a + .05) * 31.4, math.sin(a + .05) * 31.4, 0)], [.18, .22, .3], 'vine', seg=4)
def thornring(b):
    for k in range(44):
        a = k / 44 * 6.2832; deg = math.degrees(a)
        if abs((deg - 90 + 180) % 360 - 180) < 11: continue        # the gate: Unity south = Blender +Y
        q = 47 + 1.8 * math.sin(k * 2.1); pts = [((q + 1.7 * math.sin(j * 2 + k)) * math.cos(a + j * .055), (q + 1.7 * math.sin(j * 2 + k)) * math.sin(a + j * .055), -.6 + 5.6 * math.sin(math.pi * j / 5) * (1 + .3 * math.sin(k * 1.7))) for j in range(6)]; b.limb(pts, [1.7, 1.55, 1.35, 1.15, .9, .5], ['thorn', 'thorn2'], seg=7)
        for j in (1, 2, 3, 4): d = Vector((b.rnd.uniform(-1, 1), b.rnd.uniform(-1, 1), b.rnd.uniform(.1, 1))).normalized(); p = Vector(pts[j]); b.limb([p, p + d * 3.0], [.5, .02], 'thorn2', seg=4)
def temple(b):
    for w, l, z, c in ((30, 26, 1.2, 'temple2'), (24, 20, 2.4, 'temple'), (18, 14, 3.6, 'temple2')): b.box((0, 0, z - 1.6), (w, l, 1.6), [c, 'temple', c], flat_top='temple3')
    for k in range(8): b.box((0, 22 - (k + .5) * 1.375, -.6), (7, 1.42, .6 + 3.6 * (k + 1) / 8), 'temple3' if k % 2 else 'temple')
    for s in (-1, 1): b.box((s * 4.3, 15.5, -.6), (1.4, 10, 3.0), 'temple2'); b.blob((s * 4.3, 20.2, 2.9), (.7, .7, .7), 'temple3', sub=2, rough=0)
    for s in (-1, 1): b.box((s * 5.2, -1, 3.6), (2.2, 2.6, 8.2), 'temple'); b.box((s * 5.2, -1, 11.6), (2.8, 3.2, .8), 'temple3'); [b.box((s * 5.2, .36, z), (1.5, .12, .5), 'temple2') for z in (5, 7, 9)]
    b.box((0, -1, 11.9), (15, 3.4, 2.0), 'temple'); b.box((0, -1, 13.8), (16.4, 4.0, .7), 'temple3'); b.box((0, -1.6, 3.6), (8.4, 1.6, 8.4), 'temple2'); b.box((0, -.6, 3.6), (5.4, .5, 7.4), 'blue'); [b.box((x, -.3, 3.6), (.16, .2, 7.4), 'moon') for x in (-2.6, 0, 2.6)]
    b.cone((0, -1, 14.4), 1.2, .8, .9, 'temple2', seg=8); b.blob((0, -1, 17.4), (2.4, .7, 2.4), 'moon', sub=3, rough=0, bias=1); [b.limb([(s * 1.0, -1, 14.8), (s * 2.9, -1, 16.4), (s * 2.7, -1, 18.4)], [.28, .24, .08], 'temple3', seg=5) for s in (-1, 1)]
    for s in (-1, 1): [b.cone((s * 7.8, y, 3.6), .8, .7, 5.0 if y > 0 else 7.0, 'temple3', seg=9) for y in (5.4, -5.6)]
def column(b):
    b.box((0, 0, -.4), (2.4, 2.4, .9), 'temple2'); b.cone((0, 0, .5), .95, .82, 6.6, 'temple', seg=10, grad=False, turn=False); b.box((0, 0, 7.05), (2.2, 2.2, .55), 'temple3'); b.box((.1, 0, 7.6), (1.8, 1.8, .4), 'temple2', rot=R(8)); b.blob((.4, .5, .5), (.8, .5, .4), 'moss', sub=1); b.limb([(.9, .1, 0), (1.0, -.3, 2.4), (.7, -.7, 4.4)], [.13, .1, .04], 'vine', seg=4)
def socket(b): b.cone((0, 0, -.6), 1.15, .85, 1.9, 'temple2', seg=9); b.cone((0, 0, 1.2), .95, 1.15, .5, 'temple3', seg=9); b.cone((0, 0, 1.62), .75, .75, .1, 'dark', seg=9)
def boat(b):
    L_, W_ = 9.5, 3.0
    def hull(u, v): t = u * 2 - 1; a = (v - .5) * math.pi; w = W_ * max(0, 1 - abs(t) ** 2.6) ** .6; return (t * L_, w * math.sin(a), -3.0 * math.cos(a) * (1 - .35 * t * t) + 1.0 + 1.6 * t * t)
    tilt = R(-17, 'Y') @ R(14, 'X'); hw = lambda p: tuple(tilt @ Vector(p)); b.grid(lambda u, v: hw(hull(u, v)), 14, 8, lambda c, n: (b.rnd.choice(['wood', 'wood2', 'plank']), 0), flip=True); b.grid(lambda u, v: hw(tuple(Vector(hull(u, v)) * .96 + Vector((0, 0, .1)))), 14, 8, lambda c, n: ('wooddk', 0))
    b.limb([hw((-1, 0, -1.5)), hw((-1, 0, 11))], [.32, .16], 'wooddk', seg=6); b.limb([hw((-1, -3.4, 7.6)), hw((-1, 3.4, 7.6))], [.12, .1], 'wooddk', seg=5); n0 = len(b.v); b.v += [hw(p) for p in ((-1.1, -3.1, 7.4), (-1.1, 2.0, 7.4), (-.4, 1.0, 4.4), (-.6, -2.4, 3.4))]; b.f += [([n0, n0 + 1, n0 + 2, n0 + 3], 'plaster', 2), ([n0 + 3, n0 + 2, n0 + 1, n0], 'plaster', 1)]
def sandcastle(b):
    b.cone((0, 0, -.6), 12.5, 11.4, 1.0, 'sand', seg=16); b.cone((0, 0, 0), 4.7, 4.0, 8.2, ['sand', 'sand2'], seg=14, grad=False); b.cone((0, 0, 8.2), 4.6, 4.6, .8, 'sand2', seg=14); b.cone((0, 0, 9), 3.9, .2, 3.6, 'sand', seg=14); b.cone((0, 0, 12.4), .07, .05, 1.9, 'wooddk', seg=4); n0 = len(b.v); b.v += [(0, 0, 14.2), (0, 0, 13.2), (1.5, 0, 13.7)]; b.f += [([n0, n0 + 1, n0 + 2], 'ured', 2), ([n0 + 2, n0 + 1, n0], 'ured', 2)]
    for k in range(4): a = k * 1.571 + .785; x, y = math.cos(a) * 9, math.sin(a) * 9; b.cone((x, y, 0), 2.4, 2.0, 6, ['sand', 'sand2'], seg=11, grad=False); b.cone((x, y, 6), 2.45, 2.45, .6, 'sand2', seg=11); b.cone((x, y, 6.6), 2.0, .1, 2.6, 'sand', seg=11); a2 = a + 1.571; m = ((x + math.cos(a2) * 9) / 2, (y + math.sin(a2) * 9) / 2); b.box((m[0], m[1], 0), (9.6, 1.4, 3.2), 'sand', rot=R(math.degrees(a2 + .785 + 0) ), flat_top='sand2') if k != 0 else None
    b.blob((0, 4.2, 1.6), (1.1, .5, 1.9), 'wooddk', sub=2, rough=0); [b.blob((math.cos(k * 1.9) * 4.3, math.sin(k * 1.9) * 4.3, 5.5), (.35, .35, .45), 'dark', sub=1, rough=0) for k in range(5)]
def umbrella(col):
    def f(b):
        b.cone((0, 0, -.3), .09, .07, 3.7, 'white', seg=6)
        for k in range(10): a, a2 = k * .62832, (k + 1) * .62832; n0 = len(b.v); b.v += [(0, 0, 3.75), (math.cos(a) * 1.8, math.sin(a) * 1.8, 3.45), (math.cos(a2) * 1.8, math.sin(a2) * 1.8, 3.45), (math.cos(a) * 3.1, math.sin(a) * 3.1, 2.75), (math.cos(a2) * 3.1, math.sin(a2) * 3.1, 2.75)]; c = col if k % 2 else 'white'; b.f += [([n0, n0 + 1, n0 + 2], c, 3), ([n0 + 1, n0 + 3, n0 + 4, n0 + 2], c, 2), ([n0 + 2, n0 + 1, n0], c, 0), ([n0 + 2, n0 + 4, n0 + 3, n0 + 1], c, 0)]
        b.blob((0, 0, 3.8), (.15, .15, .15), 'yelfl', sub=1, rough=0)
    return f
def hollowlog(b):
    # lies along -Y (Unity +Z), its axis through the origin; the game tilts and turns it. 237.8 m long, 14 m wide inside.
    L_ = 237.8
    def ring(r, wob): return lambda u, v: ((r + wob * math.sin(u * 6.2832 * 5 + 2 * math.sin(v * 9)) + .3 * math.sin(v * 40 + u * 12)) * math.cos(u * 6.2832), 0 - v * L_, (r + wob * math.sin(u * 6.2832 * 5 + 2 * math.sin(v * 9)) + .3 * math.sin(v * 40 + u * 12)) * math.sin(u * 6.2832))
    b.grid(ring(8.6, .28), 20, 40, lambda c, n: ('moss' if n.z > .72 and (b.rnd.random() < .8 or b.calm) else b.rnd.choice(['logout', 'logout2', 'logout']), 0), wrap=True); b.grid(ring(7.05, .1), 20, 40, lambda c, n: (b.rnd.choice(['login', 'login', 'wood']), -.6), wrap=True, flip=True)
    for v, fl in ((0, False), (1, True)): b.grid(lambda u, w, v=v: ((7.05 + 1.65 * w) * math.cos(u * 6.2832), -v * L_, (7.05 + 1.65 * w) * math.sin(u * 6.2832)), 20, 1, lambda c, n: ('login', .8), wrap=True, flip=fl)
    for k in range(34): y = -4 - k * 6.9; b.blob((b.rnd.uniform(-3.5, 3.5), y, 8.5), (b.rnd.uniform(1.4, 2.8), b.rnd.uniform(1.4, 2.6), .9), ['oak2', 'light', 'moss'], sub=1, rough=.2)
    for y, a in ((-30, 50), (-92, 128), (-150, 60), (-205, 120)): c, s = math.cos(rad(a)), math.sin(rad(a)); b.limb([(c * 7.8, y, s * 7.8), (c * 13, y - 2, s * 13), (c * 15, y - 5, s * 17)], [1.7, 1.2, .5], 'logout', seg=7)
    for k in range(22): y = -6 - k * 10.6; a = rad(200 + 140 * ((k * 7) % 11) / 11); b.blob((math.cos(a) * 6.8, y, math.sin(a) * 6.8), (.5, .5, .35), ['capc', 'capv', 'capp'][k % 3], sub=1, rough=.05, bias=1)
def mossback(b):
    b.jit = .12
    A_, B_, T_, S_ = 146.0, 162.5, 44.0, 1.2; pts = [(0, 0)]        # shell plates: cells round these points
    for n, q, o in ((6, .42, .3), (11, .80, .1)): pts += [(q * math.cos(o + k / n * 6.2832), q * math.sin(o + k / n * 6.2832)) for k in range(n)]
    def colr(c, n):
        u, v = c.x / A_, c.y / B_; d = sorted(math.hypot(u - p, v - q) for p, q in pts); e = d[1] - d[0]; return ('line', .3) if e < .045 else ('shell2' if e > .2 else 'shell', 0)
    def dome(u, v): a = u * 6.2832; q = v; return (A_ * q * math.cos(a), B_ * q * math.sin(a), T_ * max(0, 1 - q * q) ** .85 - S_)
    b.grid(dome, 96, 34, colr, wrap=True, flip=True)
    b.grid(lambda u, v: ((A_ + 9 * v) * math.cos(u * 6.2832), (B_ + 9 * v) * math.sin(u * 6.2832), -1.2 + 2.6 * math.sin(math.pi * v) - 3.0 * v), 64, 3, lambda c, n: ('skin2', .1), wrap=True, flip=True)     # rim of the shell
    hz = 196.0        # sleeping head to the south (Unity -Z = Blender +Y); its shape matches layout.py so Flex can walk over it
    b.grid(lambda u, v: (26 * v * math.cos(u * 6.2832), hz + 38 * v * math.sin(u * 6.2832), 11.0 * max(0, 1 - v * v) ** .6 - 1.5 - (3 if v > .999 else 0)), 30, 12, lambda c, n: ('moss' if (c.z > 6.5 and noise.noise(c * .12) > -.2) else b.rnd.choice(['skin', 'skin2', 'skin']), 0), wrap=True, flip=True)
    b.limb([(0, 150, -3), (0, 166, -1.5), (0, 182, -2)], [20, 17, 17], 'skin2', seg=12)
    for s in (-1, 1): b.limb([(s * 23.4, 196, 3.2), (s * 23.0, 205, 2.0), (s * 19.8, 214, 2.6)], [.4, .9, .4], 'lid', seg=5); b.blob((s * 17, 200, 7.0), (6.5, 7.5, 2.4), ['skin', 'moss'], sub=2, rough=.15); b.blob((s * 5, 231.5, 2.9), (.8, .5, .5), 'lid', sub=1, rough=0)
    for s in (-1, 1):
        for y, l, a in ((92, 46, 32), (-104, 36, -34)): c, d = math.cos(rad(a)), math.sin(rad(a)); x0 = s * (A_ - 26); b.limb([(x0, y, -2), (x0 + s * c * l * .5, y + d * l * .5, -.9), (x0 + s * c * l, y + d * l, -1.6), (x0 + s * c * l * 1.35, y + d * l * 1.35, -3.2)], [13, 11, 8, 2], ['skin', 'skin2'], seg=9)
    b.limb([(0, -160, -2.5), (0, -178, -2.2), (4, -192, -3)], [8, 5, 1], 'skin2', seg=7)
def moontree(b):
    for k in range(8): a = k * .785; c, s = math.cos(a), math.sin(a); b.limb([(c * 13, s * 13, -3.2), (c * 9, s * 9, .2), (c * 5, s * 5, 3.0), (c * 4, s * 4, 8)], [.7, 1.4, 1.9, 1.2], 'moonbark', seg=7)
    b.limb([(0, 0, -2), (0, 0, 5), (.8, .3, 16), (-.4, 0, 27), (0, 0, 37)], [6.6, 5.0, 3.9, 3.4, 1.8], 'moonbark', seg=12)
    top = [(math.cos(k * .898) * 17.5, math.sin(k * .898) * 17.5, 35.5 + 2.6 * math.sin(k * 2.4), 11.2 + 1.2 * math.cos(k * 1.7)) for k in range(7)] + [(0, 0, 45, 14)] + [(math.cos(k * 1.571 + .6) * 9, math.sin(k * 1.571 + .6) * 9, 48, 8.8) for k in range(4)]
    for x, y, z, r in top[:7]: b.limb([(0, 0, 17), (x * .4, y * .4, 27), (x * .85, y * .85, z - 4)], [2.0, 1.4, .7], 'moonbark', seg=6)
    for x, y, z, r in top: b.blob((x, y, z), (r, r, r * .78), ['moonleaf', 'moonleaf2', 'moonleaf'], sub=3 if r > 13 else 2, rough=.15)
def skyisle(b):
    b.jit = .3
    r = 50.0; edge = lambda a: r * (1 + .06 * math.sin(a * 3 + 1) + .05 * math.sin(a * 5))
    b.grid(lambda u, v: (edge(u * 6.2832) * v * math.cos(u * 6.2832), edge(u * 6.2832) * v * math.sin(u * 6.2832), .0 if v < .9 else -.9), 28, 5, lambda c, n: ('isle' if noise.noise(c * .07) > 0 else 'isle2', .2), wrap=True, flip=True)
    prof = [(1.0, -.9), (.99, -5), (.82, -13), (.55, -25), (.26, -36), (.03, -44)]
    for (q0, z0), (q1, z1) in zip(prof[:-1], prof[1:]): b.grid(lambda u, v: ((edge(u * 6.2832) * (q0 + (q1 - q0) * v) * (1 + (.09 * math.sin(u * 44 + z1) if v > .5 and z1 < -6 else (.09 * math.sin(u * 44 + z0) if v < .5 and z0 < -6 else 0)))) * math.cos(u * 6.2832), edge(u * 6.2832) * (q0 + (q1 - q0) * v) * (1 + (.09 * math.sin(u * 44 + z1) if v > .5 and z1 < -6 else (.09 * math.sin(u * 44 + z0) if v < .5 and z0 < -6 else 0))) * math.sin(u * 6.2832), z0 + (z1 - z0) * v), 28, 1, lambda c, n: ('isle2' if c.z > -4 else b.rnd.choice(['dirt', 'dirt2', 'rock2']), 0), wrap=True, flip=True)
def moth(b):
    for s in (-1, 1): n0 = len(b.v); b.v += [(0, 0, .02), (s * .42, 0, .34), (s * .5, 0, .02), (s * .3, 0, -.24)]; b.f += [([n0, n0 + 1, n0 + 2], 'mothw', 3), ([n0, n0 + 2, n0 + 3], 'mothw', 2), ([n0 + 2, n0 + 1, n0], 'mothw', 3), ([n0 + 3, n0 + 2, n0], 'mothw', 2)]
    b.blob((0, 0, 0), (.09, .09, .2), 'lamp', sub=1, rough=0, bias=1)
def jelly(b): b.blob((0, 0, 0), (.55, .55, .42), 'jelly', sub=1, rough=0, cut=-.2, bias=1); [b.cone((math.cos(k * 1.57) * .25, math.sin(k * 1.57) * .25, -1.1), .02, .05, 1.0, 'jelly', seg=3) for k in range(4)]

# ---------------------------------------------------------------- step 2: things for the fights
def ammocell(b):
    b.cone((0, 0, -.30), .15, .15, .10, 'steeldk', seg=8, turn=False); b.cone((0, 0, -.20), .125, .125, .36, 'cellc', seg=8, turn=False, bias=1); b.cone((0, 0, .16), .15, .15, .10, 'steeldk', seg=8, turn=False); b.cone((0, 0, .26), .07, .05, .06, 'cello', seg=6)
    for k in range(4): a = k * 1.571; b.box((math.cos(a) * .135, math.sin(a) * .135, -.22), (.04, .04, .40), 'steel', rot=R(math.degrees(a)))
def heartgem(b):
    def h(u, v):
        a = u * 6.2832; s = math.sin(v * math.pi); x = .0165 * 16 * math.sin(a) ** 3; z = .0165 * (13 * math.cos(a) - 5 * math.cos(2 * a) - 2 * math.cos(3 * a) - math.cos(4 * a)); return (x * s ** .8, -.13 * math.cos(v * math.pi), z * s ** .8)
    b.grid(h, 18, 6, lambda c, n: ('heartlt' if c.z > .08 and c.x < -.02 else 'heart', .2), wrap=True)
def supplycrate(b):
    b.box((0, 0, 0), (1.7, 1.3, 1.15), ['crateb', 'crateb2']); [b.box((x, 0, -.02), (.16, 1.38, 1.22), 'steel') for x in (-.62, .62)]; b.box((0, 0, .46), (1.78, 1.42, .16), 'stripe'); b.box((0, .70, .40), (.42, .08, .34), 'steeldk'); b.box((0, .75, .48), (.24, .04, .18), 'cellc', bias=1)
    for x in (-.8, .8):
        for y in (-.6, .6): b.box((x, y, -.04), (.2, .2, 1.27), 'steeldk')
def greyship(b):
    """The Greys' ship, seen from below: 26 m across."""
    prof = [(2.6, -2.2), (5.0, -1.9), (9.0, -1.1), (12.6, -.2), (13.0, .25), (12.2, .8), (8.0, 1.7), (4.4, 2.3)]
    for (r0, z0), (r1, z1) in zip(prof[:-1], prof[1:]): b.grid(lambda u, v: ((r0 + (r1 - r0) * v) * math.cos(u * 6.2832), (r0 + (r1 - r0) * v) * math.sin(u * 6.2832), z0 + (z1 - z0) * v), 24, 1, lambda c, n: ('shipglow' if r0 == 9.0 and int((math.atan2(c.y, c.x) + 3.1416) / .2618) % 3 == 0 else b.rnd.choice(['shipg', 'shipg', 'shipdk']), .2), wrap=True)
    b.cone((0, 0, -2.5), 2.3, 2.7, .5, 'shipglow', seg=16, bias=1); b.blob((0, 0, 2.0), (4.6, 4.6, 3.0), 'shipglow', sub=2, rough=0, cut=0)
    for k in range(3): a = k * 2.094; b.limb([(math.cos(a) * 6, math.sin(a) * 6, 1.6), (math.cos(a) * 11, math.sin(a) * 11, 3.2), (math.cos(a) * 15, math.sin(a) * 15, 2.4)], [1.1, .7, .1], 'shipdk', seg=5)

# ---- things to find: a treasure chest (the lid is its own model, turning on its back edge), a cage for a frog, a race ring, and Gerald's things
def arch(b, r, w, x0, x1, col, col2, flip=False):
    """Half a barrel along x."""
    b.grid(lambda u, v: (x0 + (x1 - x0) * v, w + math.cos(u * math.pi) * r, math.sin(u * math.pi) * r * .85), 6, 1, lambda c, n: (b.rnd.choice([col, col2]), 0), flip=flip)
def chest(b):
    b.box((0, 0, 0), (1.5, 1.0, .72), ['wood2', 'wood'], bias=.2); b.box((0, 0, .03), (1.56, 1.06, .1), 'wooddk'); b.box((0, 0, .60), (1.56, 1.06, .13), 'gold', bias=.4)
    for x in (-.62, 0, .62): b.box((x, 0, -.01), (.15, 1.08, .66), 'gold', bias=.2)
    b.box((0, .54, .40), (.34, .07, .32), 'yelfl', bias=1); b.box((0, .58, .48), (.09, .04, .15), 'dark')
    for k in range(9): b.blob((b.rnd.uniform(-.55, .55), b.rnd.uniform(-.3, .3), .66), (.17, .17, .1), ['yelfl', 'gold', 'yelfl', 'heart'], sub=1, rough=.1, bias=1)      # treasure, seen when it opens
def chestlid(b):
    arch(b, .5, .5, -.75, .75, 'wood2', 'wood'); arch(b, .45, .5, -.74, .74, 'wooddk', 'wooddk', flip=True)
    for x in (-.62, 0, .62): b.grid(lambda u, v, x=x: (x - .08 + .16 * v, .5 + math.cos(u * math.pi) * .545, math.sin(u * math.pi) * .47), 6, 1, lambda c, n: ('gold', .3))
    for s in (-1, 1):
        bm = bmesh.new(); pts = [bm.verts.new((s * .75, .5 + math.cos(k / 6 * math.pi) * .5, math.sin(k / 6 * math.pi) * .425)) for k in range(7)]; bm.faces.new(pts if s < 0 else pts[::-1]); bm.normal_update(); b.add(bm, 'wood2')
    b.box((0, 1.03, -.12), (.26, .08, .26), 'yelfl', bias=1)
def cage(b):
    b.cone((0, 0, 0), 1.15, 1.05, .22, 'steeldk', seg=12, turn=False); b.cone((0, 0, .2), 1.0, 1.0, .05, 'shipdk', seg=12, turn=False); b.cone((0, 0, 1.75), 1.1, 1.0, .16, 'steeldk', seg=12, turn=False); b.cone((0, 0, 1.9), .95, .25, .42, 'shipg', seg=12, turn=False); b.cone((0, 0, 2.3), .14, .14, .16, 'shipglow', seg=6, bias=1)
    for k in range(12):
        a = k * math.pi / 6; b.limb([(math.cos(a) * .97, math.sin(a) * .97, .15), (math.cos(a) * .97, math.sin(a) * .97, 1.8)], [.05, .05], ['steel', 'steeldk'], seg=5, caps=False)
    b.box((0, .98, .78), (.4, .16, .42), 'steeldk'); b.box((0, 1.07, .88), (.2, .05, .22), 'shipglow', bias=1)
def racering(b):
    R0 = 5.4
    for k in range(20):
        a0, a1 = k / 20 * 6.2832, (k + .82) / 20 * 6.2832; b.limb([(math.cos(a0) * R0, 0, math.sin(a0) * R0), (math.cos((a0 + a1) / 2) * R0 * 1.004, 0, math.sin((a0 + a1) / 2) * R0 * 1.004), (math.cos(a1) * R0, 0, math.sin(a1) * R0)], [.26, .34, .26], 'yelfl' if k % 2 else 'white', seg=6, bias=.6)
def stump(b):
    b.cone((0, 0, -.4), .95, .62, 1.35, ['bark', 'bark2'], seg=9, rough=.03, flat_top='barkpale'); b.cone((0, 0, .94), .44, .44, .03, 'wood', seg=9, grad=False); b.cone((0, 0, .965), .22, .22, .02, 'barkpale', seg=8, grad=False)
    for k in range(5): a = k * 1.257 + .3; b.limb([(math.cos(a) * .6, math.sin(a) * .6, .32), (math.cos(a) * 1.25, math.sin(a) * 1.25, -.06)], [.2, .07], 'bark2', seg=5)
    for k in range(4): a = k * 1.7; b.blob((math.cos(a) * .72, math.sin(a) * .72, .12 + .1 * (k % 2)), (.26, .26, .13), 'moss', sub=1, rough=.2)
    b.cone((.72, .2, .3), .05, .05, .2, 'stem', seg=5); b.blob((.72, .2, .52), (.17, .17, .11), 'red', sub=1, rough=.05, bias=.5)
def geraldgear(b):
    """A red scarf and a much too big blue backpack, for the hopping owlet model (same origin)."""
    b.grid(lambda u, v: (math.cos(u * 6.2832) * (.40 + .075 * math.cos(v * 6.2832)), .02 + math.sin(u * 6.2832) * (.36 + .075 * math.cos(v * 6.2832)), .735 + .075 * math.sin(v * 6.2832)), 14, 6, lambda c, n: (b.rnd.choice(['red', 'red', 'red2']), .3), wrap=True)
    b.limb([(.24, .36, .70), (.32, .46, .55), (.29, .47, .38)], [.07, .085, .10], 'red', seg=5, bias=.4)
    b.blob((0, -.50, .50), (.30, .19, .33), ['ublue', 'blue'], sub=2, rough=.03); b.blob((0, -.62, .40), (.19, .11, .14), 'uyel', sub=1, rough=.03); b.limb([(-.27, -.5, .84), (.27, -.5, .84)], [.085, .085], 'light2', seg=7)

# ---------------------------------------------------------------- the final plan (Dec 23). uu = Unity metres (x east, y up, z north) to Blender
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '../realm'))
import places as PLC
uu = lambda x, y, z: (-x, -z, y)
def surf(b, o, du, dv, face, cols, nu, nv, rough=0.0, bias=0, bump=1.0):
    """A flat piece of room: corner o, edges du and dv (Unity), seen from the side face points to. rough pushes it back, never into the room."""
    o, du, dv, face = Vector(o), Vector(du), Vector(dv), Vector(face); flip = Vector(uu(*du)).cross(Vector(uu(*dv))).dot(Vector(uu(*face))) < 0
    def f(u, v):
        p = o + du * u + dv * v
        if rough: k = noise.noise(p * .23) * .9 + noise.noise(p * .61) * .5; p -= face * max(0, k + .35) * rough * min(1, 5 * min(u, 1 - u)) * min(1, 5 * min(v, 1 - v))
        return uu(*p)
    b.grid(f, max(1, nu), max(1, nv), lambda c, n: (b.rnd.choice(cols), bias), flip=flip)
def rooms(b, R_, wall, floor, ceil, rough, cell=2.2, deep=('cave2',)):
    n = lambda l: max(1, int(round(abs(l) / cell)))
    for r in R_:
        (x0, x1), (z0, z1), h = r['x'], r['z'], r['h']; w, l = x1 - x0, z1 - z0
        if r.get('pit'): surf(b, (x0, -PLC.PIT, z0), (w, 0, 0), (0, 0, l), (0, 1, 0), deep, n(w), n(l), bias=-1); surf(b, (x0, -PLC.PIT, z0), (w, 0, 0), (0, PLC.PIT, 0), (0, 0, 1), deep, n(w), 4, 0); surf(b, (x0, -PLC.PIT, z1), (w, 0, 0), (0, PLC.PIT, 0), (0, 0, -1), deep, n(w), 4, 0)
        else: surf(b, (x0 - .6, 0, z0), (w + 1.2, 0, 0), (0, 0, l), (0, 1, 0), floor, n(w), n(l))
        surf(b, (x0 - .6, h, z0), (w + 1.2, 0, 0), (0, 0, l), (0, -1, 0), ceil, n(w), n(l), rough * 1.3)
    for r, side, f, a, c, low in PLC.walls(R_):
        y0 = low if low else (-PLC.PIT if r.get('pit') else 0); hh = r['h'] - y0
        o, du, face = ((f, y0, a), (0, 0, c - a), (1 if side == 'W' else -1, 0, 0)) if side in 'WE' else ((a, y0, f), (c - a, 0, 0), (0, 0, 1 if side == 'S' else -1))
        surf(b, o, du, (0, hh, 0), face, wall, n(c - a), n(hh), 0 if low else rough)
def ushroom(b, x, z, h, r, cap, y=0): b.cone(uu(x, y - .2, z), r * .3, r * .22, h + .2, 'stem', seg=7); b.blob(uu(x, y + h, z), (r, r, r * .62), cap, sub=2, rough=.03, cut=-.12, bias=.5)
def spike(b, x, y, z, r, h, col, down=False): b.cone(uu(x, y, z), r, .04, h, col, seg=6, rough=.05, rot=R(180, 'X') if down else None)
def caveinside(b):
    b.jit = .7; rooms(b, PLC.CAVE_ROOMS, ['cave', 'cave2'], ['cavefl', 'cavefl2'], ['cave2'], 1.5)
    rn = random.Random(5)
    for x, z, r in PLC.CAVE_STONES: b.cone(uu(x, -PLC.PIT, z), r * .75, r * 1.02, PLC.PIT, ['cavefl', 'cave'], seg=9, rough=.12, flat_top='moss2')
    for r in PLC.CAVE_ROOMS:
        if r['x'][1] - r['x'][0] < 8: continue
        (x0, x1), (z0, z1), h = r['x'], r['z'], r['h']
        for k in range(int((z1 - z0) / 2.6)): s = rn.choice((-1, 1)); x = (x0 if s < 0 else x1) - s * rn.uniform(-.4, 2.0); z = rn.uniform(z0 + 1, z1 - 1); q = rn.uniform(.35, .8); spike(b, x, h + .4, z, q, rn.uniform(1.2, 3.4), 'cave', True)
        if r.get('pit'): [spike(b, rn.uniform(x0, x1), -PLC.PIT, rn.uniform(z0, z1), .7, rn.uniform(2, 4), 'cave2') for _ in range(14)]; continue
        for k in range(int((z1 - z0) / 4)): s = rn.choice((-1, 1)); x = (x0 + .7 if s < 0 else x1 - .7); z = rn.uniform(z0 + 1.5, z1 - 1.5); (spike(b, x, -.1, z, .6, rn.uniform(.8, 2.0), 'cave') if k % 2 else ushroom(b, x, z, rn.uniform(.3, .9), rn.uniform(.25, .5), rn.choice(['capc', 'capv', 'capp'])))
    # daylight side of the hall, a few big ones, and moss by the way in
    for x, z, h, r, c in ((-7, 9, 3.6, 1.9, 'capc'), (7.2, 15, 4.6, 2.3, 'capv'), (-7.4, 20, 2.2, 1.3, 'capp'), (7.6, 6, 1.6, 1.0, 'capc')): ushroom(b, x, z, h, r, c)
    for k in range(14): b.blob(uu(rn.uniform(-8, 8), 0, rn.uniform(0, 7)), (rn.uniform(.6, 1.3), rn.uniform(.6, 1.3), .1), ['moss', 'moss2'], sub=1, rough=.2)
    b.f = [(q, n, s) for f, n, s in b.f for q in ([f] if len(f) != 4 else [[f[0], f[1], f[2]], [f[0], f[2], f[3]]])]      # bumpy walls: triangles, or Unity drops the twisted ones
def lightshroom(cap):
    def f(b): b.cone((0, 0, -.2), .42, .28, 1.75, 'stem', seg=8, bias=.4); b.blob((0, 0, 1.55), (1.15, 1.15, .78), cap, sub=2, rough=.03, cut=-.12, bias=.6); [b.blob((math.cos(k * 2.4) * .7, math.sin(k * 2.4) * .7, 1.95 - .1 * (k % 2)), (.17, .17, .1), 'white', sub=1, rough=.05, bias=1) for k in range(5)]; b.cone((0, 0, 1.36), 1.0, .3, .12, 'gill', seg=12, turn=False)
    return f
def cavedoor(b):
    b.box((0, 0, 0), (6.4, .7, 6.2), ['cave', 'cave2'], bias=.4)
    for x, c in ((-1.75, 'capc'), (0, 'capv'), (1.75, 'capp')): z = 3.0 + (.9 if x == 0 else 0); b.cone((x, .34, z - .7), .16, .12, .7, 'stem', seg=6); b.blob((x, .36, z), (.62, .3, .42), c, sub=2, rough=.02, cut=-.1, bias=.6)
    for k in range(9): a = k * .7; b.blob((math.cos(a) * 2.7, .3, 3.1 + math.sin(a) * 2.6), (.4, .2, .4), 'moss2', sub=1, rough=.25)
def crackwall(b):
    for k in range(4):
        for j in range(4): b.blob((-1.9 + k * 1.27 + .3 * (j % 2), 0, .55 + j * 1.25), (.82, .6, .76), ['cavefl', 'cavefl2'], sub=1, rough=.25, bias=.6)
    b.limb([(-.9, .62, .6), (-.2, .72, 1.7), (-.7, .72, 2.6), (.3, .70, 3.6)], [.07, .09, .08, .03], 'capglow', seg=4)
    b.limb([(-.2, .72, 1.7), (.8, .7, 2.1), (1.4, .64, 1.6)], [.08, .06, .03], 'capglow', seg=4)
def caveboulder(b): b.blob((0, 0, 0), (.82, .82, .78), ['cavefl', 'rock', 'cavefl2'], sub=2, rough=.2, bias=.7); [b.blob((math.cos(k * 2.1) * .6, math.sin(k * 2.1) * .6, .3), (.2, .2, .2), 'capglow', sub=1, rough=.1) for k in range(3)]
def batasleep(b):
    """He sleeps standing up. He knows how it looks."""
    b.blob((0, 0, .62), (.36, .3, .5), ['batfur', 'batfur2'], sub=2, rough=.04); b.blob((0, .05, 1.2), (.33, .3, .3), 'batfur2', sub=2, rough=.03, bias=.5)
    for s in (-1, 1): b.cone((s * .2, 0, 1.36), .13, .02, .36, 'batfur', seg=5, rot=R(-s * 16, 'Y')); b.blob((s * .34, .06, .66), (.1, .26, .48), 'mpurple', sub=1, rough=.05); b.box((s * .13, .32, 1.22), (.14, .03, .03), 'facedk', rot=R(s * 12, 'Y')); b.cone((s * .13, .02, 0), .07, .06, .2, 'cello', seg=5); b.cone((s * .06, .31, 1.03), .02, .001, -.07, 'white', seg=4)
def greypod(b):
    b.blob((0, 0, .9), (2.3, 1.9, 1.7), ['hull', 'hull2'], sub=2, rough=.05, cut=-.4, rot=R(16, 'Y')); b.blob((.5, 1.0, 1.5), (1.0, .8, .8), 'hulldk', sub=2, rough=.05); [b.box((-1.6 + k * .8, 1.2 + .2 * (k % 2), .2), (.3, .1, 1.0), 'hazard', rot=R(20 * (k - 1), 'Y')) for k in range(4)]
    for k in range(9): a = k * .75; b.blob((math.cos(a) * 3.1, math.sin(a) * 2.8, .1), (.7, .6, .4), ['cavefl', 'cave'], sub=1, rough=.3)
    b.limb([(-1.5, -.4, 1.9), (-2.4, -.8, 3.0), (-2.2, -1.0, 3.9)], [.16, .1, .03], 'steeldk', seg=5); b.cone((1.4, -.2, 2.0), .3, .4, .5, 'pinkl', seg=8)
def accelerator(b):
    b.grid(lambda u, v: ((.5 + .11 * math.cos(v * 6.2832)) * math.cos(u * 6.2832), .11 * math.sin(v * 6.2832), (.5 + .11 * math.cos(v * 6.2832)) * math.sin(u * 6.2832)), 20, 6, lambda c, n: ('steel' if int((math.atan2(c.z, c.x) + 3.1416) / .5236) % 2 else 'accel', .5), wrap=True, flip=True)
    b.blob((0, 0, 0), (.25, .25, .25), 'accel2', sub=2, rough=0, bias=1); [b.cone((0, 0, 0), .045, .045, .46, 'steeldk', seg=5, rot=R(k * 120 + 30, 'Y')) for k in range(3)]
# ---- things that talk (only Nyx can hear them). They look to Unity south (-z) = Blender +y
def face(b, y, z, s, mood=0, brow='bark2'):
    # mood: 0 friendly, 1 grumpy (brows slant down to the nose), 2 shy (worried brows, small mouth), 3 nosy (brows up, big eyes), 4 sleepy (lids half shut)
    tilt = {0: 6, 1: -16, 2: 26, 3: 4, 4: 10}[mood]; up = {0: .26, 1: .21, 2: .27, 3: .33, 4: .20}[mood]; eye = {2: 1.08, 3: 1.22}.get(mood, 1.0)
    for q in (-1, 1): b.blob((q * .3 * s, y, z), (.105 * s * eye, .07 * s, (.15 if mood != 4 else .07) * s * eye), 'facedk', sub=2, rough=0, bias=-1); b.blob((q * .3 * s + .035 * s, y + .06 * s, z + (.06 if mood != 4 else .02) * s), (.035 * s, .025 * s, (.04 if mood != 4 else .02) * s), 'white', sub=1, rough=0, bias=1); b.box((q * .3 * s, y + .02 * s, z + up * s), (.26 * s, .07 * s, (.055 if brow == 'bark2' else .075) * s), brow, rot=R(q * tilt, 'Y'))
    w = {2: .10, 4: .12}.get(mood, .24) * s; c = -.05 if mood in (1, 2) else .06; m = .05 if mood in (1, 2) else 0
    if mood == 2: c, m = -.015, .015
    b.limb([(-w, y + .02 * s, z - .30 * s + c * s), (0, y + .06 * s, z - .34 * s + m * s), (w, y + .02 * s, z - .30 * s + c * s)], [.03 * s, .05 * s * (.8 if mood == 2 else 1), .03 * s], 'facedk', seg=5)
def talkstump(b):
    b.cone((0, 0, -.3), 1.0, .72, 1.75, ['bark', 'bark2'], seg=10, rough=.03, flat_top='barkpale', turn=False); [b.limb([(math.cos(a) * .7, math.sin(a) * .7, .3), (math.cos(a) * 1.45, math.sin(a) * 1.45, -.08)], [.24, .08], 'bark2', seg=5) for a in (.3, 1.2, 2.4, 3.5, 4.6, 5.6)]
    face(b, .78, .95, 1.05, 1, 'facedk'); b.limb([(0, .78, .84), (0, 1.05, .78)], [.13, .09], 'bark', seg=6); b.blob((-.1, -.1, 1.55), (.55, .5, .2), ['moss', 'moss2'], sub=1, rough=.25); b.cone((.35, 0, 1.45), .06, .05, .3, 'stem', seg=5); b.blob((.35, 0, 1.76), (.22, .22, .14), 'red', sub=1, rough=.05, bias=.4)
def talkbush_(mood):
    def f(b): return talkbush(b, mood)
    return f
def talkbush(b, mood=0):
    for x, y, z, r in ((0, 0, .8, 1.05), (-.8, -.1, .6, .75), (.8, -.1, .62, .78), (0, -.4, 1.35, .75), (.35, .1, 1.5, .5)): b.blob((x, y, z), (r, r * .9, r * .85), ['light', 'light2', 'oak2'], sub=2, rough=.16, bias=.3)
    face(b, .93, .95, 1.1, mood); [b.blob((math.cos(k * 1.9) * .95, .3 + .3 * math.sin(k * 2.3), 1.2 + .35 * math.sin(k * 1.3)), (.13, .13, .13), 'petal' if k % 2 else 'yelfl', sub=1, rough=.05, bias=.6) for k in range(9)]
def talkshroom(b):
    for x, y, h, r, c, s in ((0, 0, 1.55, 1.0, 'capv', 1.0), (-1.25, .25, 1.0, .72, 'capp', .74), (1.2, .3, 1.15, .78, 'capc', .8)):
        b.cone((x, y, -.2), .46 * s, .40 * s, h + .25, 'stem', seg=9, bias=.4, turn=False); b.blob((x, y, h), (r, r, r * .68), c, sub=2, rough=.03, cut=-.12, bias=.5); n0 = len(b.v); face(b, .43 * s, h * .58, .62 * s); b.v[n0:] = [(p[0] + x, p[1] + y, p[2]) for p in b.v[n0:]]
def talksleepy(b): talkflower(b, 4)
def talkflower(b, mood=0):
    b.limb([(0, 0, -.2), (.1, -.1, .9), (0, 0, 1.9)], [.13, .11, .10], 'vine', seg=6)
    for k in range(9): a = k * .698; b.blob((math.cos(a) * .62, -.02, 2.1 + math.sin(a) * .62), (.36, .10, .36), ['petal', 'petal2'], sub=2, rough=.04, bias=.4, rot=None)
    b.blob((0, .06, 2.1), (.46, .2, .46), 'yelfl', sub=2, rough=.03, bias=.5); face(b, .25, 2.12, .72, mood); [leaf(b, a, 1.0, .26, .5, .35, 'fern', z=.3, n=2) for a in (.3, 2.6)]
def talktree(b):
    b.limb([(0, 0, -.6), (.1, 0, 1.6), (-.1, -.1, 3.6), (.2, -.1, 5.4)], [1.35, 1.0, .85, .6], ['bark', 'bark2'], seg=9); [b.limb([(math.cos(a) * .9, math.sin(a) * .9, .5), (math.cos(a) * 2.0, math.sin(a) * 2.0, -.1)], [.4, .12], 'bark2', seg=5) for a in (.4, 1.3, 2.3, 3.6, 4.7, 5.7)]
    face(b, .98, 2.3, 1.7, 0, 'facedk'); b.limb([(0, .95, 2.05), (0, 1.5, 1.95), (.05, 1.75, 1.8)], [.26, .2, .1], 'bark', seg=6); [b.limb([(q * .22, 1.0, 1.55), (q * .3, 1.1, 1.1), (q * .12, 1.05, .7)], [.16, .14, .03], ['moss', 'moss2'], seg=5) for q in (-1, 0, 1)]
    for s in (-1, 1): b.limb([(s * .5, 0, 4.0), (s * 1.9, 0, 4.9), (s * 2.6, .1, 6.1)], [.36, .22, .1], 'bark', seg=6)
    for x, y, z, r in ((0, -.2, 6.6, 2.1), (-2.2, 0, 6.2, 1.5), (2.3, .1, 6.3, 1.6), (.4, -1.2, 7.4, 1.5), (-.8, .8, 7.3, 1.2)): b.blob((x, y, z), (r, r, r * .78), ['light', 'olive', 'light2'], sub=2, rough=.16, bias=.2)
# ---- the frog puzzles
def sandheap(b): b.cone((0, 0, -.15), 1.5, .35, 1.25, ['sand', 'sand2'], seg=11, rough=.05); b.blob((0, 0, 1.0), (.5, .5, .3), 'sand', sub=1, rough=.08); [b.blob((math.cos(k * 2.2) * 1.3, math.sin(k * 2.2) * 1.3, .05), (.3, .25, .14), 'sand2', sub=1, rough=.2) for k in range(6)]; b.cone((.1, 0, 1.2), .02, .02, .5, 'wood', seg=4); b.box((.27, 0, 1.45), (.32, .02, .2), 'red')
def climbcastle(b):
    # level 2's big sandcastle, made to climb: heap, low tower, big tower with the flag. RealmSand.cs has the same numbers (Unity x, height, z).
    def tower(x, z, r, top, seg=12):
        c = uu(x, -2.0, z); b.cone(c, r * 1.16, r, top + 2.0 - .38, ['sand', 'sand2'], seg=seg, grad=False, rough=.012); b.cone(uu(x, top - .40, z), r * 1.07, r * 1.07, .40, 'sand2', seg=seg)
    def teeth(x, z, r, top, n, skip=()):
        for k in range(n):
            if k in skip: continue
            a = k * 6.2832 / n; p = uu(x + math.sin(a) * (r - .12), top - .05, z + math.cos(a) * (r - .12)); b.box(p, (.62, .40, .50), 'sand', rot=R(-math.degrees(a)), flat_top='sand2')
    b.cone(uu(-5.4, -.7, -1.6), 2.6, 1.95, 1.25, ['sand', 'sand2'], seg=12, rough=.03); b.cone(uu(-5.4, .5, -1.6), 1.75, 1.2, .72, ['sand', 'sand2'], seg=11, rough=.03, flat_top='sand2')
    tower(-2.3, -3.5, 1.9, 2.55); teeth(-2.3, -3.5, 1.9, 2.55, 10, (1, 2, 7, 8)); tower(1.7, 0, 2.75, 3.95, 14); teeth(1.7, 0, 2.75, 3.95, 14, (8, 9, 10))
    for x, z, r, h, c in ((5.2, 4.4, 1.7, 6.2, 3.1), (-2.6, 4.0, 1.45, 3.6, 2.2), (4.9, -4.3, 1.35, 3.0, 2.0)): tower(x, z, r, h, 11); b.cone(uu(x, h, z), r * 1.0, .08, c, 'sand', seg=11); b.blob(uu(x, h * .62, z - r * .98), (.24, .2, .36), 'dark', sub=1, rough=0)
    for x0, z0, x1, z1, h in ((-2.4, -2.2, -2.6, 3.2, 1.9), (-2.0, 4.2, 4.4, 4.6, 1.9), (4.9, -3.4, 5.2, 3.4, 1.9), (-1.0, -3.9, 4.2, -4.3, 1.5)):
        a = math.degrees(math.atan2(x1 - x0, z1 - z0)); l = math.hypot(x1 - x0, z1 - z0); b.box(uu((x0 + x1) / 2, -1.5, (z0 + z1) / 2), (1.1, l, h + 1.5), 'sand', rot=R(-a), flat_top='sand2')
    b.blob(uu(1.7, 1.0, -2.72), (.85, .35, 1.35), 'wooddk', sub=2, rough=0); [b.blob(uu(1.7 + math.sin(a) * 2.78, 2.7, math.cos(a) * 2.78), (.28, .28, .38), 'dark', sub=1, rough=0) for a in (2.3, 4.0, 5.2, 1.2)]
    [b.blob(uu(-2.3 + math.sin(a) * 1.95, 1.5, -3.5 + math.cos(a) * 1.95), (.2, .2, .2), c, sub=1, rough=.05, bias=.6) for a, c in ((3.1, 'shellpink'), (2.5, 'white'), (3.7, 'shellpink'))]
    p = uu(3.0, 3.9, 1.6); b.cone(p, .07, .05, 3.0, 'wooddk', seg=5); n0 = len(b.v); q = [uu(3.0, 6.8, 1.6), uu(3.0, 5.7, 1.6), uu(1.35, 6.25, 1.6)]; b.v += [tuple(v) for v in q]; b.f += [([n0, n0 + 1, n0 + 2], 'ured', 2), ([n0 + 2, n0 + 1, n0], 'ured', 2)]
def pinklamp(b): b.cone((0, 0, -.4), .5, .34, .7, 'hulldk', seg=8); b.cone((0, 0, .2), .13, .11, 3.2, 'steeldk', seg=7); b.cone((0, 0, 3.3), .26, .5, .3, 'hull', seg=8, turn=False); [b.limb([(math.cos(a) * .5, math.sin(a) * .5, 3.6), (math.cos(a) * .62, math.sin(a) * .62, 4.1), (math.cos(a) * .3, math.sin(a) * .3, 4.7)], [.05, .05, .04], 'steeldk', seg=4) for a in (0, 1.57, 3.14, 4.71)]
def lampball(b): b.blob((0, 0, 4.1), (.46, .46, .5), 'pinkl', sub=2, rough=0, bias=1)
# ---- the cargo ship: long and boxy, nothing like the round scouts
def cargoship(b):
    # cross sections along Unity z: (z, half width, bottom, top); door at z = -15
    secs = [(-15, 5.2, .9, 6.6), (-12, 6.6, .3, 7.8), (-4, 7.2, 0, 8.6), (6, 7.2, 0, 8.6), (11, 6.0, .6, 7.8), (15.5, 3.6, 1.8, 6.4)]
    def f(u, v):
        q = v * (len(secs) - 1); i = min(int(q), len(secs) - 2); k = q - i; z, w, lo, hi = [a + (c - a) * k for a, c in zip(secs[i], secs[i + 1])]; a = u * 6.2832; c, s = math.cos(a), math.sin(a); e = .45; return uu(math.copysign(abs(c) ** e, c) * w, (lo + hi) / 2 + math.copysign(abs(s) ** e, s) * (hi - lo) / 2, z)
    b.jit = .35; b.grid(f, 28, 15, lambda c, n: ('hazard' if abs(-c.y + 9.7) < .9 and c.z > 2 else 'hulldk' if c.z < 1.0 else b.rnd.choice(['hull', 'hull', 'hull2']), .2), wrap=True, flip=True)
    b.box(uu(0, 1.0, -15.0), (9.6, .5, 5.6), 'hulldk'); b.box(uu(0, 1.05, -15.25), (5.4, .4, 4.9), 'strip', bias=1); b.box(uu(0, 1.0, -15.35), (4.6, .45, 4.5), 'dark'); b.box(uu(0, 1.1, 15.3), (6, .5, 4), 'hulldk')
    b.box(uu(0, -.1, -17.6), (4.6, 6.0, .25), 'infloor', rot=None); n0 = len(b.v)
    for s in (-1, 1):
        for z in (-6, 1, 8):      # round windows, moths glowing behind them
            c = Vector(uu(s * 7.1, 4.6, z)); w = 1.55 if z != 8 else 1.2; b.cone(c - Vector((-s * .25, 0, 0)) * 0 + Vector((s * .35, 0, 0)), w + .35, w + .2, .5, 'steeldk', seg=16, rot=R(-s * 90, 'Y'), turn=False); b.cone(c + Vector((-s * .02, 0, 0)), w, w * .8, .34, 'accel', seg=16, rot=R(-s * 90, 'Y'), turn=False, bias=1)
        b.limb([uu(s * 7.4, 2.2, -9), uu(s * 9.2, 2.0, -5), uu(s * 9.2, 2.0, 8), uu(s * 8.0, 2.4, 13)], [.7, 1.35, 1.35, .8], ['hull2', 'hulldk'], seg=8); b.cone(uu(s * 8.1, 2.4, 13.2), .75, 1.0, .5, 'shipglow', seg=10, rot=R(90, 'X'), bias=1)
        b.limb([uu(s * 4, .6, -8), uu(s * 5, -.5, -8)], [.5, .7], 'steeldk', seg=6); b.limb([uu(s * 4, .6, 8), uu(s * 5, -.5, 8)], [.5, .7], 'steeldk', seg=6)
    for z in (-2, 3): b.blob(uu(0, 8.6, z), (2.0, 2.0, 1.1), 'accel', sub=2, rough=0, cut=0, bias=.6); b.cone(uu(0, 8.3, z), 2.4, 2.3, .5, 'steeldk', seg=16, turn=False)
    b.limb([uu(2.5, 8, -9), uu(2.5, 11.5, -9)], [.16, .05], 'steeldk', seg=5); b.blob(uu(2.5, 11.6, -9), (.3, .3, .3), 'pinkl', sub=1, rough=0, bias=1); b.cone(uu(0, -.35, 0), 3.0, 2.4, .5, 'shipglow', seg=16, bias=1)
def shipinside(b):
    b.jit = .3; rooms(b, PLC.SHIP_ROOMS, ['inwall', 'inwall', 'inwall2'], ['infloor', 'infloor2'], ['inwall2', 'hulldk'], 0, cell=2.0, deep=('dark',))
    for r in PLC.SHIP_ROOMS:
        (x0, x1), (z0, z1), h = r['x'], r['z'], r['h']
        if z1 - z0 < 2 or x1 - x0 < 2:      # door frames
            wide = z1 - z0 < 2; c = ((x0 + x1) / 2, (z0 + z1) / 2); w = (x1 - x0) if wide else (z1 - z0)
            for s in (-1, 1): b.box(uu(c[0] + (s * (w / 2 + .05) if wide else 0), 0, c[1] + (0 if wide else s * (w / 2 + .05))), (.3, 1.3, h) if wide else (1.3, .3, h), 'hazard')
            continue
        if r.get('pit'): continue
        n = max(1, int((z1 - z0) / 5))
        for k in range(n):
            z = z0 + (k + .5) * (z1 - z0) / n
            b.box(uu((x0 + x1) / 2, h - .12, z), (min(6, (x1 - x0) * .6), .35, .1), 'strip', bias=1)
    for r, side, f, a, c, low in PLC.walls(PLC.SHIP_ROOMS):
        if low or c - a < 3 or r.get('pit'): continue
        s = 1 if side in 'WS' else -1; m = (a + c) / 2; l = c - a - .6; at = (f + s * .06, 1.15, m) if side in 'WE' else (m, 1.15, f + s * .06); size = (.12, l, .14) if side in 'WE' else (l, .12, .14); b.box(uu(*at), size, 'strip', bias=1); at = (at[0], 0, at[2]); b.box(uu(*at), (size[0] * 2, size[1], .35) if side in 'WE' else (size[0], size[1] * 2, .35), 'hulldk')
    # the bay: crates and a prisoner's cell nobody cleaned; pipes along the hall; shelves in the storeroom
    for x, z, s in ((-4.6, 3, 1.2), (-4.8, 4.6, 1.0), (4.7, 10.5, 1.3)): b.box(uu(x, 0, z), (s, s, s), 'hulldk'); b.box(uu(x, s * .4, z), (s * 1.03, s * 1.03, s * .16), 'hazard')
    for y in (4.7, 5.2): b.limb([uu(-3.75, y, 15.2), uu(-3.75, y, 41.8)], [.13, .13], 'steel', seg=6); b.limb([uu(3.75, y, 15.2), uu(3.75, y, 25)], [.13, .13], 'steel', seg=6)
    for z in (23, 28, 33): b.box(uu(16.3, 0, z), (1.0, 3.6, 2.8), 'inwall2'); [b.box(uu(15.9, y, z + q), (.5, .7, .6), rnd, bias=.3) for y, q, rnd in ((1.0, -.9, 'hazard'), (1.0, .7, 'crateb'), (2.0, 0, 'steel'))]
    for k in range(4): b.box(uu(8 + k * 2.2, 0, 34.4), (1.4, .7, 1.8), ['crateb', 'hulldk'][k % 2])
    for s in (-1, 1): b.box(uu(s * 7, 0, 50), (2.2, 1.0, 1.25), 'hulldk'); b.box(uu(s * 7, 1.25, 50), (2.3, 1.1, .1), 'strip', bias=1); b.box(uu(s * 14, 0, 70), (2.6, 2.6, 2.0), 'hulldk'); b.box(uu(s * 14, 2.0, 70), (2.7, 2.7, .2), 'hazard'); b.box(uu(s * 14.5, 0, 88), (2.2, 3.4, 1.5), 'hulldk')
    b.cone(uu(0, 0, 80), 2.4, 2.0, .5, 'hulldk', seg=12); b.cone(uu(0, .5, 80), 1.2, 1.0, .25, 'strip', seg=12, bias=1)
def mothtank(b):
    b.cone((0, 0, 0), 2.0, 1.8, .8, 'hulldk', seg=14, turn=False); b.cone((0, 0, .8), 1.75, 1.75, .12, 'accel', seg=14, turn=False, bias=1); b.cone((0, 0, 6.6), 1.8, 2.0, .7, 'hulldk', seg=14, turn=False); b.cone((0, 0, 7.3), .5, .5, 5, 'steeldk', seg=8, turn=False); b.box((0, 1.9, .2), (.9, .3, .5), 'pinkl', bias=1)
def tankglass(b): b.cone((0, 0, .9), 1.7, 1.7, 5.7, 'jelly', seg=14, turn=False, grad=False)
def lockdoor(b): b.box((0, 0, 0), (6.4, .5, 5.2), ['hulldk', 'hull2']); [b.box((0, .02, .5 + k * 1.2), (6.0, .56, .22), 'hazard') for k in range(4)]; b.cone((0, .2, 2.7), .7, .7, .3, 'pinkl', seg=12, rot=R(-90, 'X'), bias=1)
def tailpanel(b): b.box((0, 0, -.35), (4.4, 3.3, .35), ['infloor', 'infloor2']); b.box((0, 1.5, -.3), (4.5, .3, .34), 'hazard'); b.box((0, -1.5, -.3), (4.5, .3, .34), 'hazard')
def alienlunch(b): b.box((0, 0, 0), (1.0, .7, .12), 'steel'); b.blob((-.15, 0, .25), (.34, .28, .22), 'goo', sub=2, rough=.2, bias=.6); [b.limb([(-.15 + .2 * math.cos(k * 1.3), .2 * math.sin(k * 1.3), .3), (-.15 + .4 * math.cos(k * 1.3), .3 * math.sin(k * 1.3), .5), (-.15 + .42 * math.cos(k * 1.3), .36 * math.sin(k * 1.3), .3)], [.05, .04, .02], 'capp', seg=5) for k in range(5)]; b.blob((-.1, .15, .47), (.09, .09, .09), 'white', sub=1, rough=0, bias=1); b.blob((-.1, .23, .48), (.04, .04, .04), 'facedk', sub=1, rough=0); b.cone((.33, 0, .1), .12, .14, .3, 'pinkl', seg=8)
def pagepaper(b): b.box((0, 0, -.45), (.7, .03, .9), 'paper'); b.limb([(-.2, .03, -.1), (0, .03, .25), (.2, .03, -.1)], [.02, .02, .02], 'facedk', seg=4); b.blob((0, .02, .05), (.12, .02, .16), 'ublue', sub=1, rough=.05)
def feather(b): b.limb([(0, 0, -.7), (.05, 0, 0), (0, 0, .8)], [.03, .025, .01], 'white', seg=4); b.grid(lambda u, v: ((v - .5) * .5 * math.sin(math.pi * (.08 + .92 * u)) ** .7, .05 * abs(v - .5), -.45 + 1.3 * u), 9, 4, lambda c, n: (['ublue', 'jelly', 'white'][int(abs(c.z * 3)) % 3], .5))

# ---------------------------------------------------------------- the night (steps 9 and 10)
def tri3(b, pts, col, sh=2): n = len(b.v); b.v += [uu(*p) for p in pts]; [b.f.append(([n, n + k, n + k + 1], col, sh)) for k in range(1, len(pts) - 1)]
def batbody(b):
    """Flies toward +z. Round, fluffy, more surprised than scary."""
    b.blob(uu(0, 0, 0), (.30, .36, .28), ['batnight', 'batnight2'], sub=2, rough=.05); b.blob(uu(0, .16, .30), (.25, .23, .23), 'batnight2', sub=2, rough=.03, bias=.5); b.blob(uu(0, -.04, .17), (.2, .2, .2), 'batwing', sub=1, rough=.05)
    for s in (-1, 1): b.cone(uu(s * .15, .30, .26), .13, .02, .40, 'batnight', seg=5, rot=R(s * 16, 'Y')); b.cone(uu(s * .15, .32, .29), .08, .01, .28, 'batglow', seg=4, rot=R(s * 16, 'Y'), bias=1); b.blob(uu(s * .10, .20, .49), (.075, .05, .085), 'white', sub=1, rough=0, bias=1); b.blob(uu(s * .095, .20, .535), (.035, .025, .045), 'dark', sub=1, rough=0); b.cone(uu(s * .045, .09, .52), .02, .001, -.06, 'white', seg=4); b.cone(uu(s * .1, -.3, -.02), .035, .02, .12, 'batnight', seg=5)
def batwing(b):
    """The right one, root at the origin. The other side is its mirror."""
    tip, el = (1.25, .10, -.02), (.52, .24, .24); pts = [(0, .05, .16), el, tip]
    for q, r, sh in (((0, .05, .16), (.52, .24, .24), 2), ((.52, .24, .24), (1.25, .10, -.02), 1)): b.limb([uu(*q), uu(*r)], [.04, .022], 'batnight2', seg=4)
    edge = [(0, 0, -.30), (.24, .03, -.16), (.42, .02, -.42), (.66, .04, -.22), (.88, .03, -.40), (1.02, .06, -.16), tip]
    for k, (p, q) in enumerate(zip(edge, edge[1:])): tri3(b, [pts[0] if k < 2 else el, p, q], 'batwing', 1 + k % 3)
    tri3(b, [(0, .05, .16), (0, 0, -.30), edge[1]], 'batwing', 2); tri3(b, [pts[0], edge[2], el], 'batwing', 3)
    for k in (2, 4): b.limb([uu(*el), uu(*edge[k])], [.02, .008], 'batglow', seg=3, bias=1)
    b.limb([uu(*el), uu(*tip)], [.012, .012], 'batglow', seg=3, bias=1)
def flywing(b):
    """Butterfly, right half: a big wing in front, a small one behind, half the body."""
    up = [(0, 0, .02), (.10, .02, .34), (.42, .06, .62), (.74, .08, .58), (.80, .08, .34), (.56, .04, .06)]; lo = [(0, 0, 0), (.50, .03, .02), (.60, .03, -.24), (.44, .02, -.50), (.30, .01, -.46), (.14, 0, -.28)]; mid = lambda P, k: [tuple(sum(p[i] for p in P) / len(P) * (1 - k) + q[i] * k + (.012 if i == 1 else 0) for i in range(3)) for q in P]
    tri3(b, up, 'flyedge', 2); tri3(b, lo, 'flyedge', 2)
    for s in (.012, -.012): tri3(b, [(x, y - .012 + s, z) for x, y, z in mid(up, .74)], 'flywing', 3); tri3(b, [(x, y - .012 + s, z) for x, y, z in mid(lo, .68)], 'flywing2', 3)
    b.limb([uu(0, 0, -.26), uu(0, .02, .05), uu(0, .02, .22)], [.02, .045, .03], 'flyedge', seg=5); b.limb([uu(0, .03, .2), uu(.09, .10, .42)], [.01, .008], 'flyedge', seg=3)
def sleepbud(b):
    b.limb([(0, 0, -.2), (.06, 0, .5), (0, .05, 1.0), (.0, .28, 1.22)], [.10, .08, .07, .06], 'budg', seg=6); b.cone((0, .30, 1.20), .14, .22, .16, 'budg', seg=8, rot=R(-118, 'X')); [b.blob((math.cos(k * 1.257) * .10, .50, 1.08 + math.sin(k * 1.257) * .10), (.13, .30, .13), ['bloom2', 'mblue', 'budg'], sub=1, rough=.05, rot=R(-14, 'X')) for k in range(5)]; [leaf(b, a, .95, .24, .35, .3, 'fern', z=.15, n=2) for a in (.4, 1.9, 3.4, 5.1)]
def sleepbloom(b):
    b.limb([(0, 0, -.2), (.04, 0, .6), (0, 0, 1.25)], [.10, .08, .07], 'budg', seg=6); [leaf(b, a, 1.0, .26, .35, .3, 'fern', z=.15, n=2) for a in (.4, 1.9, 3.4, 5.1)]
    for r, n, z, c in ((.78, 8, 1.30, 'bloom2'), (.52, 7, 1.40, 'bloom')): [leaf(b, k * 6.2832 / n + z, r, .24, .42, .12, c, z=z, n=2) for k in range(n)]
    b.blob((0, 0, 1.46), (.17, .17, .16), 'lamp', sub=2, rough=.03, bias=1)
def folkcamp(b):
    """Where the forest folk sit at night: a ring of mushroom stools round a stump with a jar of fireflies, and little lights on a string."""
    b.cone((0, 0, -.2), .62, .54, .62, ['bark', 'bark2'], seg=10); b.cone((0, 0, .42), .5, .5, .03, 'login', seg=10); b.cone((0, 0, .46), .22, .22, .40, 'jelly', seg=9, turn=False, grad=False); b.cone((0, 0, .86), .24, .24, .07, 'wood2', seg=9); [b.blob((.1 * math.cos(k * 2.1), .1 * math.sin(k * 2.1), .56 + .1 * k), (.045, .045, .05), 'lamp', sub=1, rough=0, bias=1) for k in range(3)]
    for k, c in enumerate(('capp', 'capv', 'capc', 'red', 'capp', 'capv')): a = k * 1.047 + .5; q = 2.1; b.cone((math.cos(a) * q, math.sin(a) * q, -.1), .16, .13, .38, 'stem', seg=7); b.blob((math.cos(a) * q, math.sin(a) * q, .26), (.36, .36, .19), c, sub=2, rough=.03, cut=-.2, bias=.4)
    P = [(math.cos(k * 1.571 + .8) * 3.6, math.sin(k * 1.571 + .8) * 3.6) for k in range(4)]
    for x, y in P: b.limb([(x, y, -.3), (x * 1.02, y * .99, 1.3), (x, y, 2.5)], [.09, .07, .05], 'bark2', seg=5); b.blob((x, y, 2.55), (.13, .13, .1), 'capc', sub=1, rough=.05, bias=1)
    for (x, y), (u, v) in zip(P, P[1:] + P[:1]):
        at = lambda t: (x + (u - x) * t, y + (v - y) * t, 2.45 - 1.1 * math.sin(math.pi * t) * .8); b.limb([at(t / 8) for t in range(9)], [.018] * 9, 'facedk', seg=3); [b.blob((at(t)[0], at(t)[1], at(t)[2] - .1), (.075, .075, .10), ['lamp', 'capglow', 'capglowp', 'lamp'][i % 4], sub=1, rough=0, bias=1) for i, t in enumerate((.14, .32, .5, .68, .86))]
def notepost(b):
    b.limb([(0, 0, -.4), (.03, 0, .8), (-.02, 0, 1.75)], [.13, .11, .10], ['bark', 'bark2'], seg=6); b.box((0, .08, .95), (.95, .10, .66), ['wood2', 'wood'], rot=R(4, 'Y')); b.box((.03, .15, 1.02), (.50, .02, .50), 'paper', rot=R(-5, 'Y'), bias=1); b.blob((.0, .17, 1.48), (.04, .03, .04), 'red', sub=1, rough=0); b.limb([(-.12, .17, 1.12), (-.12, .17, 1.38)], [.022, .022], 'ublue', seg=3); b.limb([(-.04, .17, 1.10), (-.04, .17, 1.38)], [.022, .022], 'ublue', seg=3); b.limb([(.08, .17, 1.18), (.17, .17, 1.22), (.24, .17, 1.18)], [.015] * 3, 'facedk', seg=3)
def smooth(b, x, y, z, r, k=.5, cols=('wet', 'wet2', 'wetlt')): b.blob(uu(x, y, z), (r, r * b.rnd.uniform(.7, 1.0), r * k), list(cols), sub=2, rough=.07, bias=.4)
def nightcliff(b):
    """A rock wall 33 m high whose face looks toward -z, worn smooth where water should run. x across, z into the hill. Below the lip a round doorway, a dry pool with smooth stones, and a bridge over the empty stream."""
    rn = random.Random(8); TOP = 33.0
    def wall(u, v):
        x = -21 + 42 * u; y = -2.5 + (TOP + 2.5) * v; mid = math.exp(-(x / 5.2) ** 2); z = -.8 * (1 - mid) - 2.6 * abs(x / 21) ** 2.2 + 1.0 * mid + (1 - .75 * mid) * (noise.noise(Vector((x * .16, y * .13, 3))) * 2.4 + noise.noise(Vector((x * .5, y * .4, 7))) * .8) + (y / TOP) * 1.4
        hole = max(0, 1 - math.hypot(x / 2.9, (y - 2.0) / 3.6)); return uu(x, y, z + 3.4 * min(1, hole * 3.2))
    def col(c, n):
        x, y = -c.x, c.z; r = math.hypot(x / 2.9, (y - 2.0) / 3.6)
        if r < .82: return 'dark', 0
        if abs(x) < 4.6 + .9 * math.sin(y * .5): return rn.choice(('wet', 'wet2', 'wetlt', 'wet')), .3
        return ('moss', .2) if n.z > .45 and rn.random() < .7 else (rn.choice(('rock', 'rock2', 'rock2')), -.2)
    b.grid(wall, 40, 34, col)
    for s in (-1, 1):
        for k in range(24):
            x, y = s * (5.8 + 13.5 * rn.random() ** 1.2), 33 * rn.random(); r = rn.uniform(1.0, 2.2) + .05 * (33 - y); b.blob(uu(x, y, .3 - 2.6 * abs(x / 21) ** 2.2 + y / 33 * 1.4), (r * 1.25, r, r * .8), ['rock', 'rock2'], sub=2, rough=.3, flat_top='moss' if k % 3 else None)
        for k in range(9): b.blob(uu(s * (9 + 1.35 * k), .6 + 2.4 * rn.random(), -2.6 - .7 * k * rn.random()), (rn.uniform(1.8, 3.4), 2.4, rn.uniform(1.6, 3.2)), ['rock', 'rock2'], sub=2, rough=.32, flat_top='moss')
    for k in range(13): a = math.radians(-6 + k * 16); smooth(b, math.cos(a) * 3.3, 1.7 + math.sin(a) * 4.0, -.35, rn.uniform(.75, 1.05), .95)      # worn stones round the doorway
    for k in range(5): smooth(b, -3.4 + 1.7 * k, TOP + .1, 1.0 + .3 * (k % 2), 1.3, .55)                                                             # the lip
    # the pool: smooth wet stones, bigger ones to step on, and a ring of rocks
    for k in range(70): a, q = rn.uniform(0, 6.283), 9.0 * math.sqrt(rn.random()); smooth(b, math.cos(a) * q, -1.05, -11 + math.sin(a) * q, rn.uniform(.35, .85), .42)
    for x, z, r in ((-.4, -3.6, 1.35), (.7, -6.4, 1.25), (-.6, -9.2, 1.3), (.5, -12.0, 1.25), (-.3, -14.8, 1.3), (.2, -17.6, 1.35)): b.cone(uu(x, -1.4, z), r * 1.05, r, 1.42, ['wetlt', 'wet'], seg=10, rough=.05)
    for k in range(26): a = k * .2417; smooth(b, math.cos(a) * 11.2, -.35, -11 + math.sin(a) * 10.6, rn.uniform(.8, 1.35), .75, ('rock', 'wet', 'rock2')) if not (abs(math.cos(a)) < .22) else None
def nightbridge(b):
    """A little stone bridge, 9 m long along x, over nothing at all."""
    f = lambda t: .15 + 1.35 * math.sin(math.pi * t)
    for k in range(12): t = (k + .5) / 12; b.box(uu(-4.5 + 9 * t, f(t) - .38, 0), (.80, 2.5, .40), ['stone', 'stonelt', 'stone2'], rot=R(math.degrees(math.atan(1.35 * math.pi / 9 * math.cos(math.pi * t))), 'Y'), bias=.3)
    for s in (-1, 1):
        for k in range(8): t = k / 7; b.box(uu(-4.4 + 8.8 * t, f(t), s * 1.12), (.30, .26, .72), ['stone2', 'stone']); 
        b.limb([uu(-4.4 + 8.8 * k / 12, f(k / 12) + .76, s * 1.12) for k in range(13)], [.13] * 13, 'stonelt', seg=5)
    for s in (-1, 1): b.blob(uu(s * 4.5, -.4, 0), (1.0, 1.7, .9), ['rock', 'rock2'], sub=1, rough=.2, flat_top='moss')
def stonedoor(b):
    """The round stone in the doorway; a small moon is scratched on it. Its middle is the origin."""
    b.cone((0, -.35, 0), 2.75, 2.75, .7, ['wet', 'wet2'], seg=20, rot=R(-90, 'X'), turn=False); b.cone((0, .30, 0), 2.35, 2.25, .14, ['wetlt', 'wet'], seg=20, rot=R(-90, 'X'), turn=False)
def stonemoon(b):
    N = 14; o = [(math.cos(a) * .52, math.sin(a) * .52) for a in [math.radians(50 + 260 * k / N) for k in range(N + 1)]]; i = [(math.cos(a) * .44 + .22, math.sin(a) * .44) for a in [math.radians(62 + 236 * k / N) for k in range(N + 1)]]
    n = len(b.v); b.v += [(-x, .47, y) for x, y in o] + [(-x, .47, y) for x, y in i]; [b.f.append(([n + k, n + k + 1, n + N + 2 + k, n + N + 1 + k], 'moon', 3)) for k in range(N)]
def sirenshell(b):
    N = 26
    b.limb([(math.cos(k * .62) * .20 * .9 ** (N - k) * 5.2 * .3, .015 * (N - k), .05 + math.sin(k * .62) * .20 * .9 ** (N - k) * 5.2 * .3 + .12) for k in range(N)], [.012 + .13 * .9 ** (N - k) for k in range(N)], ['pearl', 'pearlpink'], seg=8); b.blob((.24, .02, .14), (.16, .15, .2), 'pearlpink', sub=2, rough=.03, bias=1); b.cone((0, .36, .17), .06, .005, .26, 'pearl', seg=7, rot=R(-90, 'X'))
def moonpearl(b): b.blob((0, 0, 0), (.24, .24, .24), 'pearl', sub=3, rough=0, bias=1)
def crystal(b, x, y, z, s, col, n=5):
    for k in range(n): a = k * 2.4; b.cone(uu(x + math.cos(a) * .3 * s, y - .1, z + math.sin(a) * .3 * s), .17 * s, .02 * s, (1.7 - .22 * k) * s, col, seg=5, rot=R(math.degrees(.35 if k else 0), 'X') @ R(k * 70) if k else None, bias=.3); 
def groveinside(b):
    """The Secret Grove: a short dark way in, then a round green cave with a pool, a small moon tree, crystals and a hole in the roof that lets the moon in."""
    b.jit = .3; rn = random.Random(4); rooms(b, PLC.GROVE_ROOMS, ['grove'], ['grovefl'], ['grove2'], 1.9, cell=1.5)
    b.f = [(q, n, s) for f, n, s in b.f for q in ([f] if len(f) != 4 else [[f[0], f[1], f[2]], [f[0], f[2], f[3]]])]
    for k in range(46):      # rocks, moss and small lights where the walls meet the floor and higher up
        a = k * .1366; x, z = max(-12.8, min(12.8, math.cos(a) * 17)), 21.5 + max(-12.3, min(12.3, math.sin(a) * 17))
        if abs(x) < 4 and z < 12: continue
        r = rn.uniform(.7, 1.7); b.blob(uu(x, rn.uniform(-.1, .4), z), (r, r, r * .9), ['grove', 'wet2', 'grove2'], sub=1, rough=.3, flat_top='budg'); b.blob(uu(x * .985, rn.uniform(2.5, 9), z), (rn.uniform(.5, 1.5), rn.uniform(.5, 1.5), rn.uniform(.3, .9)), ['budg', 'grovefl', 'moss'], sub=1, rough=.3)
        if k % 3 == 0: [b.blob(uu(x * .94 + rn.uniform(-.5, .5), rn.uniform(1.5, 6.5), 21.5 + (z - 21.5) * .94 + rn.uniform(-.5, .5)), (.09, .09, .09), 'capglow', sub=1, rough=0, bias=1) for _ in range(3)]
    for k in range(18): x, z = rn.uniform(-10, 10), rn.uniform(10.5, 31); b.blob(uu(x, 0, z), (rn.uniform(.7, 1.8), rn.uniform(.7, 1.8), .07), ['moss', 'grovefl2', 'budg'], sub=1, rough=.2)
    # pool with a rim, right of the middle
    b.cone(uu(6.2, .03, 23), 4.4, 4.4, .03, 'crystal', seg=22, turn=False, grad=False); [smooth(b, 6.2 + math.cos(k * .42) * 4.6, .02, 23 + math.sin(k * .42) * 4.6, rn.uniform(.4, .75), .6) for k in range(15)]; [b.blob(uu(6.2 + rn.uniform(-3, 3), .08, 23 + rn.uniform(-3, 3)), (.55, .55, .04), 'pad2', sub=1, rough=.1) for _ in range(6)]
    # a mound of moss, the moon tree on it, a flat stone in front for the treasure
    b.blob(uu(-3.5, -.3, 27), (6.0, 5.2, 1.5), ['grovefl', 'moss', 'budg'], sub=2, rough=.12); b.limb([uu(-4, .8, 28), uu(-4.4, 3.2, 28.2), uu(-3.6, 5.6, 27.8)], [.75, .48, .34], 'moonbark', seg=8)
    for x, y, z in ((-7.2, 7.4, 28.6), (-.6, 7.2, 27), (-4.4, 8.6, 26.4), (-3.2, 8.2, 30)): b.limb([uu(-3.8, 5.0, 28), uu(x, y, z)], [.26, .10], 'moonbark', seg=5); b.blob(uu(x, y + .4, z), (2.3, 2.1, 1.3), ['bloom', 'moon', 'bloom2'], sub=2, rough=.25, bias=.3)
    [b.limb([uu(-4 + math.cos(k * .9) * 2.6, 6.8, 28 + math.sin(k * .9) * 2.2), uu(-4 + math.cos(k * .9) * 2.7, 6.8 - 1.2 - .5 * (k % 3), 28 + math.sin(k * .9) * 2.3)], [.03, .02], 'bloom', seg=3, bias=1) for k in range(14)]
    b.cone(uu(0, 0, 19), 1.15, 1.0, .65, ['wetlt', 'wet'], seg=11, rough=.04); b.cone(uu(0, .62, 19), .35, .25, .16, 'pearl', seg=10)
    for x, z, s, c in ((-11.5, 14, 1.6, 'crystal'), (-12, 21, 2.1, 'crystal2'), (11.6, 13, 1.9, 'crystal2'), (12, 30, 2.0, 'crystal'), (5, 32.6, 1.5, 'crystal2'), (-9.5, 32.4, 1.7, 'crystal'), (2.4, 10, .8, 'crystal'), (-2.6, 9.6, .7, 'crystal2')): crystal(b, x, 0, z, s, c)
    for k in range(26): x, z = rn.uniform(-11.5, 11.5), rn.uniform(10, 32); (b.limb([uu(x, 12.6, z), uu(x + rn.uniform(-.3, .3), 12.6 - rn.uniform(1.5, 4.5), z)], [.05, .02], ['vine', 'budg'], seg=3), b.blob(uu(x, 8.4 + rn.uniform(0, 2), z), (.09, .09, .12), 'capglow', sub=1, rough=0, bias=1)) if k % 2 else spike(b, x, 13.3, z, rn.uniform(.4, .8), rn.uniform(1.5, 3.2), 'grove', True)
    for k in range(30):
        x, z = rn.uniform(-11, 11), rn.uniform(10.5, 32)
        if math.hypot(x - 6.2, z - 23) < 5.4 or math.hypot(x, z - 19) < 2.4 or abs(x) < 1.4 and z < 19: continue
        if k % 3 == 0: ushroom(b, x, z, rn.uniform(.3, .8), rn.uniform(.22, .45), rn.choice(['capc', 'capv', 'capp']))
        else: x_, y_, z_ = uu(x, 0, z); b.cone((x_, y_, 0), .03, .02, .5, 'budg', seg=3); b.blob((x_, y_, .55), (.15, .15, .1), rn.choice(['bloom', 'petal', 'flywing2']), sub=1, rough=.05, bias=1)
    b.blob(uu(0, 13.2, 21), (3.6, 3.0, .35), 'moon', sub=2, rough=.12, bias=1)
NIGHT = {'BatBody': batbody, 'BatWing': batwing, 'FlyWing': flywing, 'SleepBud': sleepbud, 'SleepBloom': sleepbloom, 'FolkCamp': folkcamp, 'NotePost': notepost, 'NightCliff': nightcliff, 'NightBridge': nightbridge, 'StoneDoor': stonedoor, 'StoneMoon': stonemoon, 'SirenShell': sirenshell, 'MoonPearl': moonpearl, 'GroveInside': groveinside}

PLAN = {'CaveInside': caveinside, 'LightShroomC': lightshroom('capglow'), 'LightShroomP': lightshroom('capglowp'), 'CaveDoor': cavedoor, 'CrackWall': crackwall, 'CaveBoulder': caveboulder, 'BatAsleep': batasleep, 'GreyPod': greypod, 'Accelerator': accelerator, 'TalkStump': talkstump, 'TalkBush': talkbush, 'TalkShroom': talkshroom, 'TalkFlower': talkflower, 'TalkTree': talktree,
 'SandHeap': sandheap, 'PinkLamp': pinklamp, 'LampBall': lampball, 'CargoShip': cargoship, 'ShipInside': shipinside, 'MothTank': mothtank, 'TankGlass': tankglass, 'LockDoor': lockdoor, 'TailPanel': tailpanel, 'AlienLunch': alienlunch, 'PagePaper': pagepaper, 'SkyFeather': feather}

PROPS = {'Oak': oak, 'Oak_Far': oak_far, 'OakLight': oaklight, 'OakLight_Far': oaklight_far, 'Pine': pine_, 'Pine_Far': pine_far, 'Jungle': jungle, 'Jungle_Far': jungle_far, 'JungleLeaf': jungleleaf, 'MoonPurple': moonpurple, 'MoonPurple_Far': moonpurple_far, 'MoonBlue': moonblue, 'MoonBlue_Far': moonblue_far,
 'Palm': palm, 'Palm_Far': palm_far, 'Dead': dead, 'Dead_Far': dead_far, 'Bush': bush(['oak2', 'light', 'oak']), 'BushViolet': bush(['mpurple', 'mblue', 'mpurple2']), 'BushGold': bush(['orange', 'gold', 'olive']), 'Fern': fern, 'Rock': rock, 'Boulder': boulder, 'Flowers': flowers, 'Grass': grass, 'Reeds': reeds, 'GlowCluster': glowcluster,
 'LilyPad': lily(False), 'LilyFlower': lily(True), 'Shells': shells, 'Crate': crate, 'Pot': pot, 'RottenLog': rottenlog, 'Puffball': puffball, 'Lantern': lantern, 'LanternLight': lanternlight, 'HutRed': hut('red', 'red2'), 'HutGreen': hut('hutgreen', 'hutgreen2'), 'ShopStall': shopstall, 'CaveMouth': cavemouth, 'GiantTree': gianttree, 'Nest': nest,
 'Castle': castle, 'ThornRing': thornring, 'Temple': temple, 'Column': column, 'Socket': socket, 'Boat': boat, 'SandCastle': sandcastle, 'UmbrellaRed': umbrella('ured'), 'UmbrellaBlue': umbrella('ublue'), 'UmbrellaYellow': umbrella('uyel'), 'HollowLog': hollowlog, 'Mossback': mossback, 'MoonTree': moontree, 'SkyIsle': skyisle, 'Jelly': jelly, 'Moth': moth}
for n, c in (('Orange', ['orange', 'gold', 'orange']), ('Gold', ['gold', 'yelfl', 'gold']), ('Olive', ['olive', 'light2', 'gold'])): PROPS['Elder' + n] = elder(c); PROPS['Elder%s_Far' % n] = elder_far(c)
for n, c in (('Violet', 'capv'), ('Cyan', 'capc'), ('Pink', 'capp')): PROPS['Shroom' + n] = shroom(c); PROPS['Shroom%s_Far' % n] = shroom_far(c)
PROPS.update({'AmmoCell': ammocell, 'HeartGem': heartgem, 'SupplyCrate': supplycrate, 'GreyShip': greyship, 'Chest': chest, 'ChestLid': chestlid, 'Cage': cage, 'RaceRing': racering, 'Stump': stump, 'GeraldGear': geraldgear})      # last, so the others keep their look
PROPS.update(PLAN); PROPS.update(NIGHT); PROPS.update({'TalkShy': talkbush_(2), 'TalkNosy': talkbush_(3), 'TalkSleepy': talksleepy, 'ClimbCastle': climbcastle})

if __name__ == '__main__':
    out = sys.argv[1]; pal = sys.argv[2]; only = sys.argv[3].split(',') if len(sys.argv) > 3 else None; os.makedirs(out, exist_ok=True); os.makedirs(pal, exist_ok=True); write_palette(pal); rep = {}
    for i, (name, fn) in enumerate(PROPS.items()):
        if only and name not in only: continue
        reset(); b = Build(seed=11 + i); b.calm = b.rnd.calm = FLAT is None or name in FLAT; b.round = name in ROUND; fn(b); rep[name] = b.export(name, out)[0]
    json.dump(dict(materials=[dict(name='Realm', color=[1, 1, 1], metallic=0, smoothness=.1, emission=[0, 0, 0], emissionStrength=0, alpha=1)]), open(os.path.join(out, 'EnvMaterials.json'), 'w'))
    print(json.dumps(rep))
