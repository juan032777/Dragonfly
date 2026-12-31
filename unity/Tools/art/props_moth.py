# The new moths (P, Dec 31, 2026: the old ones "look like bow ties"). Replaces 'Moth' of props_realm.py and the moths of the levels.
# Usage: python3 props_moth.py <folder>      Unity metres, y up, flies toward +z. About 1.0 wide: scale it in the game. Own colours: Moth_Materials.json
#   MothBody (fluffy, feelers, eyes)   MothWing (the +x side: big front wing and small back wing in one piece, origin at the shoulder; mirror with scale x -1; flap by turning it round z)   MothWhole (one mesh with the wings up a little, for far away and for the swarm)
#   Golden ones: the same parts with the colours of 'gold' in the json. MothTrail: three soft sparks behind it.
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, props_bucketcrab as K; W = K.W; M = W.M; tube = K.tube
from mathutils import Vector, Euler
T = math.tau
COL = {'w1': ('#c3d6ff', .10), 'w2': ('#8fb0ff', .14), 'w3': ('#6f7ff0', .16), 'edge': ('#fff1cf', .12), 'ring': ('#5b4fd6', .15), 'spot': ('#ffc93f', .75), 'spot2': ('#fff3b8', 1.1), 'fur': ('#fffaf0', .14), 'fur2': ('#ffdcae', .05), 'fur3': ('#f7b978', .04), 'cheek': '#ff9fa6', 'eye': '#1b1630', 'shine': ('#ffffff', .8), 'feel': ('#ffd98a', .5)}
GOLD = {'w1': ('#ffeaa0', .32), 'w2': ('#ffcf45', .34), 'w3': ('#ffab22', .32), 'edge': ('#fff6d0', .2), 'ring': ('#e0702a', .2), 'spot': ('#fff0a8', .9), 'spot2': ('#ffffff', 1.3), 'fur': ('#fff3cf', .1), 'fur2': ('#ffd98a', .1), 'fur3': ('#f2ae3c', .08), 'feel': ('#fff0b0', .8)}
def colours(gold=False):
    c = dict(COL); c.update(GOLD if gold else {}); W.COL.clear(); W.COL.update({k: v if isinstance(v, tuple) else (v, 0) for k, v in c.items()}); W.PRE = 'MothG_' if gold else 'Moth_'
# outlines in the wing's own plane: x out, z forward. Rounded, a little heart shaped, soft waves along the edge
def fore(a): r = .50 + .055 * math.cos(2 * (a - .75)) + .020 * math.cos(9 * a); return (.30 + r * .82 * math.cos(a), .20 + r * .66 * math.sin(a))
def hind(a): r = .33 + .030 * math.cos(2 * (a + .8)) + .016 * math.cos(8 * a); return (.23 + r * .84 * math.cos(a), -.20 + r * .80 * math.sin(a))
def leafwing(b, f, c, y0, n, eye, er, root):
    """Rings from the edge inward: pale hem, three bands of colour, then the glowing eye spot."""
    def P(x, z, k=0): return (x, y0 + .10 * x * x + .035 * math.sin(3.2 * x + 2 * z) + k, z)
    R = [1.0, .90, .72, .50, .27]; rows = [[(c[0] + (f(q / n * T)[0] - c[0]) * r, c[1] + (f(q / n * T)[1] - c[1]) * r) for q in range(n)] for r in R]
    for side in (1, -1):
        n0 = len(b.v)
        for row in rows: [(b.v.append(W.uu(*P(x, z, .008 * side))), b.uv.append((0, 0))) for x, z in row]
        m = len(b.v); b.v.append(W.uu(*P(c[0], c[1], .008 * side))); b.uv.append((0, 0)); band = ['edge', 'w3', 'w2', 'w1', 'w1']
        for i in range(len(rows) - 1):
            for q in range(n):
                a, d = n0 + i * n + q, n0 + i * n + (q + 1) % n; e, g = a + n, d + n; col = band[i] if i else 'edge'
                for t in ((a, d, g), (a, g, e)): b.f.append((t[::-1] if side > 0 else t, col))
        for q in range(n): t = (n0 + (len(rows) - 1) * n + q, n0 + (len(rows) - 1) * n + (q + 1) % n, m); b.f.append((t[::-1] if side > 0 else t, 'w1'))
        for r, col, h in ((er, 'ring', .014), (er * .74, 'spot', .020), (er * .36, 'spot2', .026)):
            n1 = len(b.v); [(b.v.append(W.uu(*P(eye[0] + math.cos(q / 12 * T) * r, eye[1] + math.sin(q / 12 * T) * r, h * side))), b.uv.append((0, 0))) for q in range(12)]; F = tuple(range(n1, n1 + 12)); b.f.append((F[::-1] if side > 0 else F, col))
    for q in (0, 1, 2): a = [.35, .95, -.35][q] if f is fore else [-.2, -.9, .4][q]; x, z = f(a); tube(b, [P(root[0], root[1], .012), P((root[0] + x) / 2, (root[1] + z) / 2 + .02, .016), P(c[0] + (x - c[0]) * .86, c[1] + (z - c[1]) * .86, .012)], [.010, .007, .003], 'w3', 4)
def wing(b):
    wing0(b)
    for i in range(len(b.v)): v = b.v[i]; b.v[i] = Vector((v[0] * 1.16 + .05, v[1] * 1.16 - .09, v[2]))
def wing0(b): leafwing(b, hind, (.25, -.20), -.02, 18, (.31, -.24), .095, (.02, -.04)); leafwing(b, fore, (.34, .22), .02, 22, (.44, .27), .135, (.02, .05))
def body(b):
    n9 = len(b.v); body0(b); BK = 1.42
    for i in range(n9, len(b.v)): v = b.v[i]; b.v[i] = Vector((v[0] * BK, v[1] * BK + .03, v[2] * BK))
def body0(b):
    # a fluffy collar, a round head, a short striped tail
    for i, (z, r, c) in enumerate(((-.36, .040, 'fur3'), (-.29, .066, 'fur2'), (-.21, .084, 'fur3'), (-.13, .098, 'fur2'), (-.04, .108, 'fur'))): b.lump((0, -.01 - .02 * (z < -.2), z), (r, r * .95, .062), c, 2, .04)
    for ring, (z, rr, L, n) in enumerate(((.02, .085, .085, 13), (.095, .080, .080, 12))):
        for q in range(n): e = (q + ring * .5) / n * T; c = Vector((math.cos(e) * rr, .012 + math.sin(e) * rr * .95, z)); d = Vector((math.cos(e) * .62, math.sin(e) * .62, -.9)).normalized(); tube(b, [tuple(c), tuple(c + d * L * .5), tuple(c + d * L)], [.040, .034, .004], ['fur', 'fur', 'fur2'][q % 3], 5)
    b.lump((0, .02, .215), (.120, .112, .106), 'fur', 2, .02)
    tube(b, [(-.036, -.008, .318), (-.022, -.026, .325), (0, -.033, .328), (.022, -.026, .325), (.036, -.008, .318)], [.005, .008, .009, .008, .005], 'eye', 5)
    for s in (-1, 1):
        b.lump((s * .070, .040, .292), (.050, .058, .034), 'eye', 2, 0); b.lump((s * .060, .062, .322), (.018, .020, .009), 'shine', 1, 0); b.lump((s * .086, -.018, .292), (.024, .015, .012), 'cheek', 1, 0)
        p = [(s * .035, .095, .225), (s * .085, .190, .270), (s * .165, .245, .300), (s * .240, .240, .310)]; tube(b, p, [.011, .010, .008, .004], 'feel', 5)
        for k in range(7):
            t = .30 + k * .10; i = min(2, int(t * 3)); u = t * 3 - i; c = Vector(p[i]).lerp(Vector(p[i + 1]), u); L = .055 * math.sin(math.pi * (.22 + .70 * k / 7)) + .012
            for d in (-1, 1): tube(b, [tuple(c), tuple(c + Vector((s * .018, .012 * d + .004, L * d)))], [.0065, .002], 'feel', 4)
        for z in (.10, .0): tube(b, [(s * .045, -.075, z), (s * .062, -.130, z + .015)], [.012, .006], 'fur3', 4)
def join(b, o, m, mirror=False):
    n0 = len(b.v); b.v += [m @ Vector((-v[0] if mirror else v[0], v[1], v[2])) for v in o.v]; b.uv += list(o.uv); b.f += [(tuple(n0 + i for i in (f[0][::-1] if mirror else f[0])), f[1]) for f in o.f]
def whole(b, flap=28):
    from mathutils import Matrix
    body(b); w = M(2); wing(w); a = math.radians(flap)
    for s in (1, -1): join(b, w, Matrix.Translation(W.uu(s * .05, .03, .02)) @ Matrix.Rotation(-a * s, 4, 'Y'), s < 0)
def trail(b): [b.lump((0, .02 * math.sin(i * 2), -.18 * i), (.045 - .011 * i,) * 3, 'spot2' if i == 0 else 'spot', 1, 0) for i in range(3)]
SET = {'MothBody': (body, 1), 'MothWing': (wing, 2), 'MothWhole': (whole, 3), 'MothTrail': (trail, 4)}
def make(n, gold=False): colours(gold); b = M(SET[n][1]); SET[n][0](b); return b
def moth(at, yaw=0, k=1.0, flap=28, pitch=0, roll=0, gold=False, par=None):
    """flap: degrees each wing is up (-25 to 70)."""
    r = bpy.data.objects.new('e', None); bpy.context.collection.objects.link(r); r.location = W.uu(*at); r.rotation_mode = 'YXZ'; r.rotation_euler = Euler((math.radians(pitch), math.radians(roll), math.radians(yaw)), 'YXZ'); r.scale = (k,) * 3; r.parent = par; make('MothBody', gold).obj('MothBody').parent = r
    for s in (1, -1): o = make('MothWing', gold).obj('MothWing'); o.parent = r; o.location = W.uu(s * .05, .03, .02); o.scale = (s, 1, 1); o.rotation_euler = (0, math.radians(-flap * s), 0)
    return r
if __name__ == '__main__':
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); rep = {}
    for n in SET:
        bpy.ops.wm.read_factory_settings(use_empty=True); b = make(n); b.obj(n); rep[n] = sum(len(f[0]) - 2 for f in b.f); bpy.ops.object.select_all(action='SELECT'); bpy.ops.export_scene.fbx(filepath=os.path.join(out, n + '.fbx'), use_selection=True, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE')
    f = lambda d: [{'name': n, 'color': v[0] if isinstance(v, tuple) else v, 'glow': v[1] if isinstance(v, tuple) else 0} for n, v in d.items()]; json.dump({'materials': [dict(m, name='Moth_' + m['name']) for m in f(COL)], 'gold': [dict(m, name='Moth_' + m['name']) for m in f(GOLD)], 'wing': [.05, .03, .02], 'flap': [-25, 70]}, open(os.path.join(out, 'Moth_Materials.json'), 'w'), indent=1); print(json.dumps(rep))
