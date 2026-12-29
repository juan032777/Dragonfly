# The Hornet (guns-with-a-purpose.md, step 1): a tiny automatic, one in each hand. Same kit, scale and axes as props_guns.py.
# Usage: python3 props_hornet.py <out>    writes Hornet.fbx, HornetWingL.fbx, HornetWingR.fbx and EnvMaterials.json (names Env_*)
# Origin = middle of the grip, the barrel points along Blender -Y, up is +Z. Muzzles: (0, -0.335, 0.150), (-0.030, -0.325, 0.108), (0.030, -0.325, 0.108): they take turns.
# The wings are their own pieces, origin at the hinge: (+-0.034, 0.030, 0.205). While FIRE is held they buzz: +-25 degrees round Blender Y, about 30 times a second (or just blur them).
# The glowing stripes on the tail are the ammo: Env_hstripe1 (at the body) to Env_hstripe5 (at the tip). They go dark one after another, the tip first.
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix
from kit import reset
import props_earth as E, props_guns as G
from props_guns import W, slab, rod, hoop, both
P = {'hamber': '#ffb01e', 'hamber2': '#ffcb4a', 'hblack': '#1b1720', 'hglass': '#ffe9a8', 'hvein': '#e0982a', 'heye': '#ff5a1e', 'hglow': '#ffd23c', **{'hstripe%d' % i: '#ffc21a' for i in range(1, 6)}}
G.P.update(P); E.P.update(P); old = G.mat
def mat(n):
    if n.startswith('hstripe') or n == 'hglow': return E.M(n, rough=.25, emit='#ffb000', emit_str=1.1)
    if n == 'heye': return E.M(n, rough=.12, emit='#ff4a10', emit_str=.75)
    if n in ('hamber', 'hamber2'): return E.M(n, rough=.28, metal=.25)
    if n == 'hblack': return E.M(n, rough=.30, metal=.35)
    if n == 'hvein': return E.M(n, rough=.3, metal=.6)
    if n == 'hglass': m = E.M(n, rough=.1, emit=P[n], emit_str=.35); m.node_tree.nodes['Principled BSDF'].inputs['Alpha'].default_value = .5; return m
    return old(n)
G.mat = mat
def ball(name, f, s, u, r, m, rot=0, seg=20):
    bm = bmesh.new(); bmesh.ops.create_uvsphere(bm, u_segments=seg, v_segments=seg // 2, radius=1); bmesh.ops.transform(bm, matrix=Matrix.Translation(W(f, s, u)) @ Matrix.Rotation(rot, 4, 'X') @ Matrix.Diagonal((r[1], r[0], r[2], 1)), verts=bm.verts); return E.obj_from_bm(name, bm, mat(m), smooth=True)
def rings(name, pts, m, segs=22):
    """A smooth body through (forward, up, half width, half height)."""
    bm = bmesh.new(); R = []; n = len(pts)
    for i, (f, u, w, h) in enumerate(pts):
        a, b = pts[max(0, i - 1)], pts[min(n - 1, i + 1)]; d = Vector((b[0] - a[0], b[1] - a[1])).normalized(); up = Vector((-d.y, d.x)); R.append([bm.verts.new(W(f + up.x * math.sin(q) * h, math.cos(q) * w, u + up.y * math.sin(q) * h)) for q in [k / segs * math.tau for k in range(segs)]])
    for a, b in zip(R, R[1:]): [bm.faces.new((a[k], a[(k + 1) % segs], b[(k + 1) % segs], b[k])) for k in range(segs)]
    bm.faces.new(R[0]); bm.faces.new(R[-1]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); return E.obj_from_bm(name, bm, mat(m), smooth=True)
def hornet():
    G.grip(); slab('frame', [(-.070, .070), (-.085, .100), (.150, .112), (.170, .085), (.140, .066)], .034, 'ggun', bevel=.010)
    rings('thorax', [(-.095, .150, .020, .022), (-.080, .152, .046, .046), (-.030, .158, .060, .058), (.030, .158, .061, .057), (.075, .152, .048, .046), (.092, .150, .030, .030)], 'hamber')
    rings('saddle', [(-.052, .196, .010, .006), (-.040, .200, .034, .020), (.005, .204, .040, .021), (.045, .198, .032, .019), (.058, .194, .010, .006)], 'hblack'); hoop('neck', .092, .150, .034, .009, 'ggold')
    # head: big eyes, three stings for barrels, gold jaws
    rings('head', [(.094, .150, .030, .032), (.112, .152, .056, .054), (.150, .152, .062, .060), (.190, .146, .054, .052), (.218, .140, .038, .040), (.228, .138, .022, .026)], 'hamber2'); rings('brow', [(.128, .205, .008, .005), (.140, .207, .040, .014), (.176, .196, .040, .014), (.202, .180, .012, .006)], 'hblack')
    both(lambda s: ball('eye', .165, s * .044, .164, (.042, .026, .033), 'heye', rot=-.25)); both(lambda s: ball('shine', .182, s * .062, .176, (.010, .007, .009), 'gwhite', seg=10)); both(lambda s: hoop('eyerim', .165, .164, .036, .0045, 'ggold', axis='s', s=s * .053, maj=24, squash=1.18))
    both(lambda s: slab('lid', [(.118, .206), (.132, .212), (.204, .178), (.212, .160), (.196, .166), (.128, .194)], .012, 'hblack', side=s * .056, bevel=.004))          # a fierce look
    for s, u, L in ((0, .150, .335), (-.030, .108, .325), (.030, .108, .325)): rod('sting', (.205, s, u), (L - .030, s, u), .0165, .0140, 'ggun', 16); hoop('collar', .238, u, .0155, .0050, 'ggold', s=s, maj=16); rod('tip', (L - .036, s, u), (L, s, u), .0150, .0185, 'ggunlt', 16); rod('glow', (L - .006, s, u), (L + .0015, s, u), .0125, .0130, 'hglow', 14)
    both(lambda s: slab('jaw', [(.196, .118), (.226, .122), (.262, .100), (.286, .072), (.262, .078), (.226, .092), (.200, .098)], .007, 'ggold', side=s * .052, bevel=.003))
    for s in (-1, 1): c = [W(.158, s * .020, .205), W(.176, s * .034, .246), W(.206, s * .044, .270), W(.240, s * .050, .274)]; [E.obj_from_bm('feeler', (lambda bm, a, b: (bmesh.ops.create_cone(bm, cap_ends=True, segments=8, radius1=.0050, radius2=.0042, depth=(b - a).length, matrix=Matrix.Translation((a + b) / 2) @ (b - a).to_track_quat('Z', 'Y').to_matrix().to_4x4()), bm)[1])(bmesh.new(), a, b), mat('hblack'), smooth=True) for a, b in zip(c, c[1:])]; ball('bead', .244, s * .0505, .2745, (.0095, .0095, .0095), 'hglow', seg=10)
    # tail: the glowing stripes are the ammo
    T = [(-.098, .150, .024, .024), (-.112, .152, .044, .043), (-.140, .158, .056, .056), (-.172, .170, .060, .061), (-.204, .187, .057, .058), (-.232, .208, .048, .049), (-.254, .231, .035, .036), (-.268, .252, .020, .021), (-.276, .268, .008, .008)]; rings('tail', T, 'hblack'); hoop('waist', -.097, .150, .027, .008, 'ggold')
    def on(t): i = min(len(T) - 2, int(t)); k = t - i; return tuple(T[i][q] + (T[i + 1][q] - T[i][q]) * k for q in range(4))
    for i, t in enumerate((1.55, 2.6, 3.65, 4.7, 5.75)): a, b, c = on(t - .24), on(t), on(t + .24); g = 1.055; rings('stripe%d' % (i + 1), [(a[0], a[1], a[2] * .98, a[3] * .98), (a[0], a[1], a[2] * g, a[3] * g), (b[0], b[1], b[2] * g * 1.01, b[3] * g * 1.01), (c[0], c[1], c[2] * g, c[3] * g), (c[0], c[1], c[2] * .98, c[3] * .98)], 'hstripe%d' % (i + 1))
    rod('barb', (-.272, 0, .260), (-.292, 0, .312), .0095, .0008, 'ggold', 12)
    both(lambda s: rod('hinge', (-.030, s * .026, .200), (-.030, s * .043, .212), .011, .008, 'ggold', 12))
    both(lambda s: slab('leg', [(.060, .112), (.080, .112), (.108, .070), (.142, .050), (.136, .040), (.096, .056)], .005, 'hblack', side=s * .042, bevel=.002)); both(lambda s: slab('leg2', [(-.030, .108), (-.012, .108), (-.030, .060), (-.072, .040), (-.068, .030), (-.014, .050)], .005, 'hblack', side=s * .044, bevel=.002))
def wing(s):
    """Two glassy wings, swept back and up. Built at the origin."""
    for L, wd, ang, up in ((.250, .072, .48, .62), (.170, .052, .30, .20)):
        d = Vector((-math.cos(ang), math.sin(ang) * s * .9, up)).normalized(); n = Vector((.25, s * .55, .8)).normalized(); q = d.cross(n).normalized(); pr = [(0, .012), (.12, .22), (.32, .42), (.58, .50), (.80, .42), (.94, .22), (1, .02)]; bm = bmesh.new(); A = []; B = []
        for t, w in pr: c = d * L * t; A.append(bm.verts.new(W(*(c + q * w * wd * .75)))); B.append(bm.verts.new(W(*(c - q * w * wd * 1.15))))
        for i in range(len(pr) - 1): bm.faces.new((A[i], A[i + 1], B[i + 1], B[i]))
        E.obj_from_bm('glass', bm, mat('hglass'))
        for k0, k1, r in ((0, None, .0048),) : pts = [d * L * t + q * w * wd * .75 for t, w in pr]; [rod('vein', tuple(a), tuple(b), r, r * .85, 'hvein', 6) for a, b in zip(pts, pts[1:])]
        for f in (-.5, -.05): rod('vein2', (0, 0, 0), tuple(d * L * .80 + q * f * wd * .8), .0036, .0016, 'hvein', 6)
PROPS = {'Hornet': hornet, 'HornetWingL': lambda: wing(-1), 'HornetWingR': lambda: wing(1)}
if __name__ == '__main__':
    out = sys.argv[-1]; os.makedirs(out, exist_ok=True); table, rep = {}, {}
    srgb = lambda c: [round((12.92 * v if v <= .0031308 else 1.055 * v ** (1 / 2.4) - .055), 4) for v in c[:3]]
    for n, f in PROPS.items():
        reset(); E.MATS.clear(); f(); rep[n] = E.join_export(n, out)
        for m in bpy.data.materials:
            if not m.name.startswith('Env_') or m.name in table: continue
            b = m.node_tree.nodes['Principled BSDF']; g = lambda k: b.inputs[k].default_value; table[m.name] = {'name': m.name, 'color': srgb(g('Base Color')), 'metallic': round(g('Metallic'), 3), 'smoothness': round(min(.95, (1 - g('Roughness')) * .6), 3), 'emission': srgb(g('Emission Color')), 'emissionStrength': round(g('Emission Strength'), 3), 'alpha': round(g('Alpha'), 3)}
    json.dump({'materials': list(table.values())}, open(os.path.join(out, 'EnvMaterials.json'), 'w'), indent=1); print('PROPS', json.dumps(rep))
