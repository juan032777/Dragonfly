# The giant wave of level 2 (claude/level-2-final-plan.md, part 4). Own colours: Wave_Materials.json, the realm palette is not touched.
# Usage: python3 props_wave.py <folder>      Unity metres, x = along the wave (Nyx flies towards +x), y up, z = out to sea; the open side looks to -z (the beach)
#   WaveTube        one piece of the tunnel, 24 m long, the same at both ends: put pieces behind each other and let them stream past. Room inside: about 13 m high
#   WaveMouth       the last piece: the tunnel closes down towards the hole in the cliff
#   WaveFront       the whole wave as you see it from the beach, 220 m wide, 26 m high
#   WaveFoam        one soft lump of foam; WaveSpray one splash of thrown-up water; WaveWeed the seaweed curtain (half the way); WaveWood driftwood
# Every colour is its own material name. Movement in Unity: the vertices of the wall slide up along the curve (uv.y = 0 at the floor, 1 at the lip), the pale lines are part of the mesh.
import sys, os, math, json, random
import bpy
from mathutils import Vector, noise
COL = {'w0': ('#0b3f74', .02), 'w1': ('#0f63a0', .04), 'w2': ('#1489bd', .07), 'w3': ('#1fb2cc', .12), 'w4': ('#4fdccb', .20), 'w5': ('#a4f6d8', .32), 'line': ('#d6fbf4', .25), 'foam': ('#ffffff', .22), 'foam2': ('#dcf3fb', .12), 'back': ('#0d4f86', .03),
       'weed': ('#2f8f4e', .0), 'weed2': ('#5bbf4a', .05), 'weed3': ('#1f6b48', 0), 'wood': ('#a9774a', 0), 'wood2': ('#7f5534', 0), 'cut': ('#e2ba84', 0)}
L_ = 24.0; R_ = 6.8
def hx(h): return [((int(h[i:i + 2], 16) / 255) ** 2.2) for i in (1, 3, 5)]
def uu(x, y, z): return Vector((x, z, y))          # Unity to Blender (y and z change places)
# Surfaces must look outward: the game hides the back of a surface (shader RealmSuit), Blender shows both sides. These models came out inside out in the game (P, Dec 31, 2026: "completely hollow"); rooms and tunnels look inward on purpose and are not in this list. A new solid model: add its name here, or call outward(object).
<<<<<<< Updated upstream
SOLID = {'MothBody', 'MothWing', 'MothWhole', 'CapShip', 'CapMast', 'CapCannon', 'CapBody', 'CapBeard', 'CapEye', 'CapPatch', 'CapBrow', 'CapArm', 'CapClaw', 'CapThumb', 'CapLeg', 'CapHat', 'TinyBody', 'TinyLeg', 'RollShell', 'ShellHermit', 'ShellPeg', 'ShellPegBroken', 'CastleGate', 'CastleGateSmashed', 'CastleRun', 'CastleDeck', 'CastleStick', 'CastleKeep', 'CastleNear', 'GullBody', 'CrabLegs', 'CrabArm', 'CrabSpade', 'CrabLeg', 'CrabClaw', 'CrabThumb', 'CrabFace', 'WaveWood', 'WaveFish', 'CaveSpike', 'CaveSpikeUp', 'CaveJelly'}
=======
SOLID = {'MothBody', 'MothWing', 'MothWhole', 'CapShip', 'CapMast', 'CapCannon', 'CapBody', 'CapBeard', 'CapEye', 'CapPatch', 'CapBrow', 'CapArm', 'CapClaw', 'CapThumb', 'CapLeg', 'CapHat', 'TinyBody', 'TinyLeg', 'RollShell', 'ShellHermit', 'ShellPeg', 'ShellPegBroken', 'CastleGate', 'CastleGateSmashed', 'CastleRun', 'CastleDeck', 'CastleStick', 'CastleKeep', 'CastleNear', 'GullBody', 'CrabLegs', 'CrabArm', 'CrabSpade', 'CrabLeg', 'WaveWood', 'WaveFish', 'CaveSpike', 'CaveSpikeUp', 'CaveJelly', 'CrabBody', 'CrabFace', 'CrabClaw', 'CrabThumb', 'CrabBucketGreen', 'CrabBucketBlue', 'CrabBucketYellow', 'CrabSandball', 'ShelfRock', 'ShelfLong', 'SwimRing', 'SplitRock', 'CaveChunk', 'MushSinger', 'MushTiny', 'MushBounce',
         'TunnelBay', 'TunnelLampsOn', 'TunnelLampsOff', 'TunnelLampsRed', 'TunnelSideBay', 'TunnelDome', 'SwitchPost', 'SwitchLever', 'SwitchBulbOn', 'SwitchBulbOff', 'SeaCoral', 'SeaCoral2', 'SeaStone', 'SirenShadow'}
>>>>>>> Stashed changes
def outward(o):
    """Turns everything that can be seen better from behind. Returns how many faces."""
    import bmesh; from mathutils import bvhtree
    bm = bmesh.new(); bm.from_mesh(o.data); bm.faces.ensure_lookup_table(); tree = bvhtree.BVHTree.FromBMesh(bm); r = random.Random(4); size = max(o.dimensions) or 1; e = size * 2e-4; D = [Vector((r.gauss(0, 1), r.gauss(0, 1), r.gauss(0, 1))).normalized() for _ in range(40)]; turned = 0; done = set(); before = [f.normal.copy() for f in bm.faces]
    for f0 in bm.faces:          # piece by piece: first all faces of a piece the same way round, then the whole piece votes
        if f0.index in done: continue
        piece = [f0]; done.add(f0.index)
        for f in piece:
            for q in f.edges:
                for g in q.link_faces:
                    if g.index not in done: done.add(g.index); piece.append(g)
        bmesh.ops.recalc_face_normals(bm, faces=piece); bm.normal_update(); vote = 0
        for f in piece if len(piece) < 160 else r.sample(piece, 160):
            n = f.normal; c = f.calc_center_median()
            if n.length < .5: continue
            see = [sum(1 for d in D if (d.dot(n) * s) > .15 and tree.ray_cast(c + n * e * s, d)[0] is None) for s in (1, -1)]; vote += (see[0] - see[1]) * f.calc_area()
        if vote < 0: bmesh.ops.reverse_faces(bm, faces=piece)
    bm.normal_update(); turned = sum(1 for f in bm.faces if f.normal.dot(before[f.index]) < 0); bm.to_mesh(o.data); bm.free(); return turned
# The flat look (P, Dec 31, 2026: "Right now the games colors look like crayola chaos", then the new Flex's art style for the whole game): a surface has ONE tone. Lists of light and dark tones of the same thing used to be dealt out triangle by triangle;
# now the tone that is in the list most often is taken. Lists of really different things (shells in five colours, planks) stay mixed. Shapes stay exactly the same: the dice are still thrown.
CLEAN = True
KIN = [{'s0', 's1', 's2', 's3', 'top', 'wet'}, {'rock', 'rock2', 'rock3', 'rtop', 'rtop2'}, {'r0', 'r1', 'r2', 'c2'}, {'c0', 'c1', 'c2', 'c3', 'r2'}, {'f0', 'f1', 'f2'}, {'k0', 'k1', 'k2', 'k3'}, {'g0', 'g1', 'g2'}, {'in', 'in2'}, {'sand', 'sand2'}, {'t0', 't1', 't2', 'gill'}, {'p0', 'p1', 'p2'}, {'a0', 'a1'}, {'b0', 'b1'}, {'root', 'root2'}]
class Dice(random.Random):
    def choice(s, q):
        x = super().choice(q)
        if CLEAN and isinstance(x, str) and any(set(q) <= k for k in KIN): return max(q, key=lambda c: (list(q).count(c), -abs(list(q).index(c) - (len(q) - 1) / 2)))
        return x
class M:
    def __init__(s, seed=1): s.v = []; s.f = []; s.uv = []; s.r = Dice(seed)
    def grid(s, fn, nu, nv, col, wrap=False, flip=False):
        n0 = len(s.v); w = nu if wrap else nu + 1
        for j in range(nv + 1):
            for i in range(w): s.v.append(uu(*fn(i / nu, j / nv))); s.uv.append((i / nu, j / nv))
        for j in range(nv):
            for i in range(nu):
                a, b = n0 + j * w + i, n0 + j * w + (i + 1) % w; c, d = a + w, b + w; T = [(a, b, d), (a, d, c)] if (i + j) % 2 else [(a, b, c), (b, d, c)]
                for t in T: s.f.append((t if not flip else t[::-1], col(i / nu + .5 / nu, j / nv + .5 / nv, i, j)))
    def lump(s, c, size, col, sub=1, rough=.25):
        import bmesh; bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=sub, radius=1); n0 = len(s.v); o = Vector([s.r.random() * 40 for _ in range(3)])
        for v in bm.verts: k = 1 + rough * noise.noise(v.co * 1.7 + o) * 2; p = v.co * k; s.v.append(uu(c[0] + p.x * size[0], c[1] + p.z * size[1], c[2] + p.y * size[2])); s.uv.append((0, 1))
        for f in bm.faces: s.f.append((tuple(n0 + v.index for v in f.verts), col if isinstance(col, str) else s.r.choice(col)))
        bm.free()
    def strip(s, pts, w, col, nrm):
        """A flat band along points."""
        n0 = len(s.v)
        for i, p in enumerate(pts):
            q = Vector(pts[min(i + 1, len(pts) - 1)]) - Vector(pts[max(i - 1, 0)]); side = q.cross(Vector(nrm[i])).normalized() * (w[i] if hasattr(w, '__len__') else w) * .5
            for k in (-1, 1): s.v.append(uu(*(Vector(p) + side * k))); s.uv.append((k * .5 + .5, i / (len(pts) - 1)))
        for i in range(len(pts) - 1): a = n0 + i * 2; s.f += [((a, a + 1, a + 3), col), ((a, a + 3, a + 2), col)]
    def obj(s, name):
        me = bpy.data.meshes.new(name); me.from_pydata(s.v, [], [f[0] for f in s.f]); names = sorted({f[1] for f in s.f})
        for n in names: me.materials.append(mat(n))
        for p, f in zip(me.polygons, s.f): p.material_index = names.index(f[1]); p.use_smooth = False
        u = me.uv_layers.new(name='UVMap')
        for l in me.loops: u.data[l.index].uv = s.uv[l.vertex_index]
        o = bpy.data.objects.new(name, me); bpy.context.collection.objects.link(o); s.turned = name in SOLID and outward(o); os.environ.get('TURNED') and s.turned and print('TURNED', name, s.turned, 'of', len(me.polygons)); return o
PRE = 'Wave_'          # other sets (props_castle.py) use this kit with their own colours and name
def mat(n):
    if PRE + n in bpy.data.materials: return bpy.data.materials[PRE + n]
    m = bpy.data.materials.new(PRE + n); m.use_nodes = True; b = m.node_tree.nodes['Principled BSDF']; c, e = COL[n]; b.inputs['Base Color'].default_value = hx(c) + [1]; b.inputs['Emission Color'].default_value = hx(c) + [1]; b.inputs['Emission Strength'].default_value = e * 1.6; b.inputs['Roughness'].default_value = .22 if PRE == 'Wave_' and n in ('w0', 'w1', 'w2', 'w3', 'w4', 'w5', 'back') else .8; return m
def curve(t, R=R_):
    """The wave cut through: t 0 = flat water in front (beach side), .16 = foot of the wall, up the back, over the roof, 1 = tip of the lip. Returns (y, z)."""
    if t < .16: k = t / .16; return .25 * (1 - k), -R * 1.55 * (1 - k)
    k = (t - .16) / .84; a = -math.pi / 2 + k * math.radians(262); r = R * (1 + .10 * math.sin(k * math.pi)) * (1 - .10 * k * k); return R + r * math.sin(a) * (1.0 if a < 0 else .93), r * math.cos(a) * 1.12
def band(t, j, r):
    k = (t - .16) / .84
    return ['w0', 'w1', 'w2', 'w3', 'w4', 'w5'][max(0, min(5, int(.6 + 5.6 * max(0, k) ** 1.05 + r.uniform(-.40, .40))))]
def per(x, z, s): a = x / L_ * math.tau; return noise.noise(Vector((math.cos(a) * 1.6 * s, math.sin(a) * 1.6 * s, z)))          # noise that fits together at both ends of a piece
def tube(b, close=False, n=1):
    K = lambda u: 1 - (.62 * max(0, u) ** 1.7 if close else 0)
    def p(u, t, off=0.0):
        x = u * L_; R = R_ * K(u); y, z = curve(t, R); q = per(x, t * 5, 1.3); w = min(1, max(0, (t - .12) * 6)); g = 1 + w * (.045 * q + .035 * math.sin(u * math.tau * 3 + t * 5)); c = (R, 0); return (x, max(.0 if t < .16 else -.1, c[0] + (y - c[0]) * (g - off)) + (.22 * q if t < .2 else 0), z * (g - off))
    b.grid(p, 20, 30, lambda u, v, i, j: band(v, j, b.r))
    for k in range(26):          # pale lines, pulled up the wall and over the roof, leaning back
        u0 = b.r.random(); a = b.r.uniform(.16, .62); e = min(.97, a + b.r.uniform(.16, .38)); lean = .05; pts = [p((u0 + lean * i / 8) % 1 if not close else min(1, u0 * .9 + lean * i / 8), a + (e - a) * i / 8, .012) for i in range(9)]
        if any(abs(pts[i + 1][0] - pts[i][0]) > 4 for i in range(8)): continue
        nr = [(0, R_ - q[1], -q[2]) for q in pts]; b.strip(pts, [b.r.uniform(.10, .22) * math.sin((i + .4) / 8.8 * math.pi) + .02 for i in range(9)], 'line', nr)
    for k in range(34 if not close else 30): u = (k + b.r.uniform(-.3, .3)) / 34 % 1; q = p(u, 1); s = b.r.uniform(.55, 1.15) * K(u); b.lump((u * L_, q[1] - .15, q[2] - .1), (s * 1.1, s * .8, s * .75), ['foam', 'foam', 'foam2'], 1)
    for k in range(40): u = b.r.random(); q = p(u, .985); d = b.r.random(); s = b.r.uniform(.08, .30) * K(u); b.lump((u * L_, max(.2, q[1] * (1 - d) ** .7), q[2] - d * 1.8 + b.r.uniform(-.4, .4)), (s, s * 1.5, s), 'foam', 0, .1)
    for k in range(46): u = b.r.random(); s = b.r.uniform(.2, .62) * K(u); b.lump((u * L_, .05, -R_ * K(u) * b.r.uniform(1.0, 1.5)), (s * 1.6, s * .45, s), ['foam', 'foam2'], 1)
def front(b, W_=220.0, H=26.0):
    """From the beach: the hollow face, brightest under the lip, white crest; lower and older at both ends."""
    k = H / (2 * R_)
    def hgt(u): return (.55 + .45 * math.sin(max(0, min(1, (u + .06) / 1.12)) * math.pi) ** .55) * (1 + .10 * math.exp(-((u - .47) / .05) ** 2) + .04 * math.sin(u * 23) + .06 * noise.noise(Vector((u * 9, 3, 1))))
    def p(u, t, off=0.0):
        s = hgt(u); y, z = curve(.05 + t * .86, R_ * k * s); q = noise.noise(Vector((u * 26, t * 3.2, 7))); g = 1 + .05 * q * min(1, t * 5); c = R_ * k * s; bow = 26 * (2 * u - 1) ** 2; return ((u - .5) * W_, max(0, c + (y - c) * (g - off)), z * (g - off) - bow)
    b.grid(p, 120, 30, lambda u, v, i, j: band(.14 + v * .86, j, b.r))
    def bk(u, t): s = hgt(u); a = p(u, 1); m = p(u, .74); return (a[0], m[1] * 1.02 * (1 - t ** 1.8), m[2] + 40 * t) if t > 0 else (m[0], m[1] * 1.02, m[2])
    b.grid(bk, 74, 5, lambda u, v, i, j: 'back' if v > .3 else 'w2', flip=True)
    for i in range(120):
        u0 = b.r.random(); a = b.r.uniform(.12, .5); e = a + b.r.uniform(.2, .45); pts = [p(min(1, u0 + .008 * q / 8), min(.97, a + (e - a) * q / 8), .01) for q in range(9)]; c = R_ * k * hgt(u0); b.strip(pts, [b.r.uniform(.25, .6) * math.sin((q + .4) / 8.8 * math.pi) + .03 for q in range(9)], 'line', [(0, c - q[1], -q[2]) for q in pts])
    for i in range(420):          # the crest: a thick edge of small lumps, with fingers of foam that reach down in front
        u = (i + b.r.random()) / 420; q = p(u, 1); m = p(u, .90); w = b.r.random(); s = b.r.uniform(.5, 1.5) * hgt(u) * (1.1 - .5 * w); b.lump((q[0], q[1] + (m[1] - q[1]) * w + b.r.uniform(-.3, .5), q[2] + (m[2] - q[2]) * w), (s * 1.35, s * .9, s), ['foam', 'foam', 'foam2'], 1 if i % 4 == 0 else 0, .15)
    for i in range(70):
        u = b.r.random(); q = p(u, 1); n = b.r.randint(2, 3); s = b.r.uniform(.6, 1.0)
        for e in range(n): k_ = 1 - e / n; b.lump((q[0] + b.r.uniform(-.25, .25), q[1] - .2 - e * .75 * s, q[2] - .2 * e), (s * k_ * 1.15, s * .8 * k_ ** .5, s * k_), 'foam' if e < n - 1 else 'foam2', 1 if e < 2 else 0, .12)
    for i in range(260): u = b.r.random(); q = p(u, 1); m = p(u, .8); s = b.r.uniform(.10, .42); d = b.r.random() ** 2; b.lump((q[0] + b.r.uniform(-2, 2), (m[1] + d * 7) if i % 3 else q[1] * (1 - d), (m[2] + b.r.uniform(-3, 3)) if i % 3 else q[2] - d * 3), (s, s * 1.3, s), 'foam', 0, .1)
    for i in range(300): u = i / 300; q = p(u, 0); s = b.r.uniform(.5, 1.5); b.lump((q[0], .1, q[2] + b.r.uniform(-2, 2)), (s * 2, s * .6, s * 1.2), ['foam', 'foam2'], 1 if i % 4 == 0 else 0, .15)
def foam(b): [b.lump((b.r.uniform(-.7, .7), b.r.uniform(0, .5), b.r.uniform(-.5, .5)), (b.r.uniform(.5, .8),) * 3, ['foam', 'foam2'], 1) for _ in range(5)]
def spray(b):
    for i in range(22): a = b.r.uniform(-.5, .5); h = b.r.random(); s = .34 * (1.1 - h); b.lump((a * 3.4 * h, h * 4.6 - (a * 2) ** 2, b.r.uniform(-.5, .5) * h), (s, s * 1.7, s), 'foam' if i % 3 else 'w5', 0, .1)
def weed(b):
    """A curtain hanging from the roof: covers half of the way (z from -.4 to 6), torn by the Spin."""
    for i in range(13):
        z = -.4 + i * .52; ln = b.r.uniform(8.4, 11.2); n = 9; ph = b.r.random() * 6; pts = [(b.r.uniform(-.1, .1) + .5 * math.sin(ph + q * .8) * q / n, 13.0 - ln * q / n, z + .25 * math.sin(ph * 2 + q * .9)) for q in range(n + 1)]; w = [.62 * (1 - .75 * (q / n) ** 2) for q in range(n + 1)]; c = ['weed', 'weed2', 'weed3'][i % 3]; b.strip(pts, w, c, [(1, 0, .2)] * (n + 1)); b.strip([(x + .05, y, z2) for x, y, z2 in pts], [q * .25 for q in w], 'weed2' if c != 'weed2' else 'weed', [(1, 0, .2)] * (n + 1))
        for q in range(2, n, 2): x, y, z2 = pts[q]; b.lump((x, y, z2 + .3 * (1 if q % 4 else -1)), (.16, .2, .16), 'weed2', 0, .05)
def wood(b):
    import bmesh
    for a, r, ln, y in ((0, .32, 3.6, 0), (1, .2, 1.5, .25)):
        def f(u, v): rr = r * (1 + .12 * math.sin(u * 19) + .1 * math.sin(v * 7)); x = (v - .5) * ln; q = (x, math.cos(u * math.tau) * rr + y, math.sin(u * math.tau) * rr); return q if a == 0 else (q[0] * .5 + .3, q[1] + abs(q[0]) * .5 + .3, q[2] + q[0] * .5)
        b.grid(f, 7, 5, lambda u, v, i, j: b.r.choice(['wood', 'wood', 'wood2']), wrap=True); [b.lump(f(.0, e), (.05, r * .8, r * .8), 'cut', 1, .05) for e in (0, 1)] if a == 0 else None
SET = {'WaveTube': (tube, 1), 'WaveMouth': (lambda b: tube(b, True), 2), 'WaveFront': (front, 3), 'WaveFoam': (foam, 4), 'WaveSpray': (spray, 5), 'WaveWeed': (weed, 6), 'WaveWood': (wood, 7)}
def make(n): b = M(SET[n][1]); SET[n][0](b); return b
if __name__ == '__main__':
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); rep = {}
    for n in SET:
        bpy.ops.wm.read_factory_settings(use_empty=True); b = make(n); o = b.obj(n); rep[n] = sum(len(f[0]) - 2 for f in b.f); bpy.ops.object.select_all(action='SELECT'); bpy.ops.export_scene.fbx(filepath=os.path.join(out, n + '.fbx'), use_selection=True, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE')
    json.dump({'materials': [{'name': 'Wave_' + n, 'color': c, 'glow': e} for n, (c, e) in COL.items()]}, open(os.path.join(out, 'Wave_Materials.json'), 'w'), indent=1); print(json.dumps(rep))
