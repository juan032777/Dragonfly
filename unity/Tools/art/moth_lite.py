# The game's copies of the new moth (props_moth.py): full ones for the few right in front of him, light ones for the rest, one in one piece for the title picture.
# Usage: python3 moth_lite.py <Art/Environments/Realm> <Resources/Realm>
#   MothFullBody, MothFullWing (the approved model)   MothLiteBody, MothLiteWing (under 300 triangles for a whole moth)   MothTiny (the light one in one piece, nose up, wings still)
#   Wing = the +x side, origin at the shoulder (.05, .03, .02 in the body); mirror with scale x -1, flap by turning it round z.   MothPalette.bytes: 32 x 4 RGBA: colours, glows, golden colours, golden glows
import sys, os, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, props_moth as P; W = P.W; M = W.M
from mathutils import Matrix
T = math.tau
def tri(b, pts, col): n = len(b.v); b.v += [W.uu(*p) for p in pts]; b.uv += [(0, 0)] * len(pts); b.f.append((tuple(range(n, n + len(pts))), col))
def leaf(b, f, c, n, eye, er, small=False):
    low = -.03 if f is P.hind else 0
    def Q(x, z, k=0): x, z = x * 1.16 + .05, z * 1.16 - .09; return (x, .10 * x * x + k + low, z)
    O = [f(i / n * T) for i in range(n)]; inn = [(c[0] + (x - c[0]) * .80, c[1] + (z - c[1]) * .80) for x, z in O]
    for i in range(n):
        j = (i + 1) % n
        if small: tri(b, [Q(*c), Q(*O[i]), Q(*O[j])], 'w3' if i % 2 else 'w2'); continue
        tri(b, [Q(*O[i]), Q(*O[j]), Q(*inn[j])], 'edge'); tri(b, [Q(*O[i]), Q(*inn[j]), Q(*inn[i])], 'edge'); tri(b, [Q(*c, .004), Q(*inn[i]), Q(*inn[j])], 'w3' if i % 3 else 'w2')
    for r, col, h in ((er * 1.15, 'ring', .014), (er * .78, 'spot', .022)) if not small else ((er * 1.2, 'spot', .02),):
        k = 6 if not small else 3
        for s in (1, -1): tri(b, [Q(eye[0] + math.cos(q / k * T) * r, eye[1] + math.sin(q / k * T) * r, h * s) for q in range(k)], col)
def wing(b, small=False): leaf(b, P.hind, (.25, -.20), 8 if not small else 5, (.31, -.24), .095, small); leaf(b, P.fore, (.34, .22), 10 if not small else 6, (.44, .27), .135, small)
def ring(z, r, n, y=0, sq=1): return [(math.cos(i / n * T) * r, y + math.sin(i / n * T) * r * sq, z) for i in range(n)]
def hull(b, rows, cols, n):
    R = [ring(z, r, n, y) for z, r, y in rows]
    for a, d, c in zip(R, R[1:], cols):
        for i in range(n): j = (i + 1) % n; tri(b, [a[i], a[j], d[j], d[i]], c)
def body(b):
    hull(b, [(-.52, .012, -.04), (-.42, .085, -.03), (-.28, .125, 0), (-.16, .135, .02), (-.05, .19, .03), (.13, .16, .04), (.18, .10, .045)], ['fur3', 'fur2', 'fur3', 'fur', 'fur', 'fur'], 6)
    hull(b, [(.13, .06, .05), (.21, .155, .055), (.36, .165, .058), (.45, .06, .058)], ['fur', 'fur', 'fur'], 6); tri(b, ring(.45, .06, 6, .058), 'fur')
    for s in (-1, 1):
        c = (s * .100, .087, .425)
        for q in range(5): a, d = q / 5 * T, (q + 1) / 5 * T; tri(b, [(c[0], c[1], c[2] + .045), (c[0] + math.cos(a) * .072, c[1] + math.sin(a) * .082, c[2] - .03), (c[0] + math.cos(d) * .072, c[1] + math.sin(d) * .082, c[2] - .03)], 'eye')
        tri(b, [(c[0] - .02 + s * .005, c[1] + .055, c[2] + .040), (c[0] + .02 + s * .005, c[1] + .055, c[2] + .040), (c[0] + s * .005, c[1] + .015, c[2] + .052)], 'shine')
        p = [(s * .05, .165, .32), (s * .12, .30, .385), (s * .235, .378, .425), (s * .34, .37, .44)]
        for a, d, w0, w1 in ((p[0], p[1], .014, .045), (p[1], p[2], .045, .060), (p[2], p[3], .060, .006)): tri(b, [(a[0], a[1] - w0, a[2]), (a[0], a[1] + w0, a[2]), (d[0], d[1] + w1, d[2]), (d[0], d[1] - w1, d[2])], 'feel')
    tri(b, [(-.045, .012, .478), (.045, .012, .478), (0, -.012, .482)], 'eye')
def join(b, o, flap, sh):
    a = math.radians(flap)
    for s in (1, -1): m = Matrix.Translation(W.uu(s * sh[0], sh[1], sh[2])) @ Matrix.Rotation(-a * s, 4, 'Y'); n0 = len(b.v); b.v += [m @ P.Vector((-v[0] if s < 0 else v[0], v[1], v[2])) for v in o.v]; b.uv += list(o.uv); b.f += [(tuple(n0 + i for i in f[0]), f[1]) for f in o.f]
def tiny(b): body(b); w = M(2); wing(w); join(b, w, 25, (.05, .03, .02)); m = Matrix.Rotation(math.radians(32), 4, 'X'); b.v = [m @ v for v in b.v]
SET = {'MothFullBody': P.body, 'MothFullWing': P.wing, 'MothLiteBody': body, 'MothLiteWing': wing, 'MothTiny': tiny}
if __name__ == '__main__':
    out, res = sys.argv[1:3]; names = list(P.COL); assert len(names) <= 32
    for n, make in SET.items():
        bpy.ops.wm.read_factory_settings(use_empty=True); P.colours(); b = M(3); make(b); o = b.obj(n) or bpy.data.objects[0]; bpy.context.view_layer.objects.active = o; o.select_set(True); o.data.transform(Matrix.Rotation(math.pi, 4, 'Z'))
        mats = [s.material.name.split('.')[0].replace('Moth_', '') for s in o.material_slots]; uv = o.data.uv_layers[0] if o.data.uv_layers else o.data.uv_layers.new(name='UVMap')
        for p in o.data.polygons:
            u = (names.index(mats[p.material_index]) + .5) / 32; p.use_smooth = False
            for l in p.loop_indices: uv.data[l].uv = (u, .5)
        for p in o.data.polygons: p.material_index = 0
        o.data.materials.clear(); o.data.materials.append(bpy.data.materials.new('Realm'))
        bpy.ops.export_scene.fbx(filepath=os.path.join(out, n + '.fbx'), use_selection=True, object_types={'MESH'}, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', bake_space_transform=True, mesh_smooth_type='FACE', path_mode='STRIP', bake_anim=False)
        print(n, sum(len(p.vertices) - 2 for p in o.data.polygons), [round(v, 2) for v in o.dimensions])
    rgb = lambda h: [int(h[i:i + 2], 16) for i in (1, 3, 5)]; rows = []
    soft = {'fur': .40, 'fur2': .24, 'fur3': .16, 'w3': .24}          # its front is in its own shadow in the game: the fur shines a little by itself
    for C in (P.COL, {**P.COL, **P.GOLD}):
        c = [(v[0], max(v[1], soft.get(n, 0))) if isinstance(v, tuple) else (v, 0) for n in names for v in (C[n],)]; pad = [0, 0, 0, 255] * (32 - len(names)); rows += [v for h, _ in c for v in rgb(h) + [255]] + pad + [v for h, g in c for v in [int(x * min(1, g)) for x in rgb(h)] + [255]] + pad
    open(os.path.join(res, 'MothPalette.bytes'), 'wb').write(bytes(rows)); print(len(rows), 'bytes')
