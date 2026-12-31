# Flex, Design J (P, Dec 31, 2026, 6:00 am): slim anime super hero with an open half helmet, a real face, loose trousers and armour boots.
# Dark purple, dark blue, Nyx's orange for every edge and light. Drawn flat with ink lines (cel shading), so the game can show exactly this look.
# P's yes: Dec 31, 6:15 am ("That's perfect!"). Pictures: python3 rig_flex_j.py <picture.png> <view> [w h samples] (views: see VIEWS)
# For the game: python3 rig_flex_j.py fbx <folder>   writes Flex.fbx, Flex_HD.fbx and FlexJ_Materials.json: Design E's bones and clips on his own proportions, no wings, no horn.
# Names in the game: green = main armour (purple), dgreen = second armour (blue), gold = orange edges, so every skin and level look that names these keeps working.
import sys, os, math, bpy, bmesh
from mathutils import Vector as V, Matrix, Euler
from mathutils.geometry import delaunay_2d_cdt
from shapely.geometry import Polygon, Point
T = math.tau
COL = {  # base, shade, light
 'purple': ('#40217f', '#251253', '#7550d4'), 'blue': ('#183472', '#0c1b45', '#3f6fce'), 'suit': ('#1c1e33', '#11121f', '#3a4066'), 'pants': ('#242f55', '#151b37', '#3b4d88'), 'dark': ('#12131f', '#090a12', '#2a2d44'),
 'orange': ('#ff8a1f', '#cf4f12', '#ffc873'), 'glow': ('#ffb347', '#ff8a1f', '#fff0c4'), 'skin': ('#e0a074', '#b06a4a', '#f3c096'), 'skinsh': ('#b06a4a', '#94543c', '#b06a4a'), 'hair': ('#2a2150', '#171131', '#5a45a8'), 'steel': ('#7d86a8', '#474e6c', '#c3cbe6'),
 'white': ('#fbf7f2', '#d9d3e6', '#ffffff'), 'ink': ('#0d0a16', '#0d0a16', '#0d0a16'), 'iris': ('#ff8a1f', '#d9560f', '#ff8a1f'), 'iris2': ('#a5350a', '#a5350a', '#a5350a'), 'iris3': ('#ffd27a', '#ffd27a', '#ffd27a'), 'lip': ('#7c3a30', '#7c3a30', '#7c3a30'), 'socket': ('#10162e', '#0a0d1c', '#3a466e')}
FLAT = {'white', 'ink', 'iris', 'iris2', 'iris3', 'lip', 'skinsh', 'glow'}
lin = lambda h: tuple((c / 12.92 if c <= .04045 else ((c + .055) / 1.055) ** 2.4) for c in (int(h[i:i + 2], 16) / 255 for i in (1, 3, 5))) + (1,)
LIGHT = V((-.55, -.62, .60)).normalized(); MATS = {}; INK = .0032
GAME = None; BONE = 'chest'; PARTS = []; ARM = -1         # GAME: None = picture, else how fine the model is (1 = as drawn); ARM = the side the blaster is on
GN = {'purple': 'green', 'blue': 'dgreen', 'orange': 'gold', 'dark': 'gun', 'steel': 'scar'}
LIT_ = {'purple': '#6a37cc', 'blue': '#2a60c8', 'pants': '#304078', 'suit': '#23263f'}      # a little lighter in the game: the sun there is softer than in the picture
def bone_(b): globals()['BONE'] = b
Q = lambda n, lo=6: n if GAME is None or GAME >= 1 else max(lo, int(round(n * GAME)))
def mat(n):
    if n in MATS: return MATS[n]
    if GAME is not None:
        from kit import mat as km
        g = GN.get(n, n); lit = {'glow': 1.0, 'water': 1.2, 'white': .35, 'iris': .45, 'iris3': .5, 'orange': .55}.get(n, 0); MATS[n] = km(g, LIT_.get(n) or COL['glow' if n == 'water' else 'socket' if n.startswith('gem') else n][0], metal=0, rough=.62, emit=COL['glow' if n == 'water' else n][0] if lit else None, emit_str=lit, coat=0); return MATS[n]
    m = bpy.data.materials.new(n); m.use_nodes = True; N, L = m.node_tree.nodes, m.node_tree.links; N.clear(); out = N.new('ShaderNodeOutputMaterial'); em = N.new('ShaderNodeEmission'); L.new(em.outputs[0], out.inputs[0]); b, s, h = (lin(c) for c in COL[n]); MATS[n] = m
    if n in FLAT: em.inputs[0].default_value = b; return m
    g = N.new('ShaderNodeNewGeometry'); d = N.new('ShaderNodeVectorMath'); d.operation = 'DOT_PRODUCT'; L.new(g.outputs['Normal'], d.inputs[0]); d.inputs[1].default_value = LIGHT
    val = d.outputs['Value']
    if n != 'skin':
        ao = N.new('ShaderNodeAmbientOcclusion'); ao.samples = 8; ao.inputs['Distance'].default_value = .055; mu = N.new('ShaderNodeMath'); mu.operation = 'MULTIPLY_ADD'; L.new(ao.outputs['AO'], mu.inputs[0]); mu.inputs[1].default_value = .6; mu.inputs[2].default_value = -.52; ad = N.new('ShaderNodeMath'); L.new(mu.outputs[0], ad.inputs[0]); L.new(val, ad.inputs[1]); val = ad.outputs[0]
    mp = N.new('ShaderNodeMapRange'); L.new(val, mp.inputs[0]); mp.inputs[1].default_value = -1; mp.inputs[2].default_value = 1; r = N.new('ShaderNodeValToRGB'); L.new(mp.outputs[0], r.inputs[0]); r.color_ramp.interpolation = 'LINEAR'; E = r.color_ramp.elements
    cut = {'skin': (.44, 2), 'pants': (.52, .965)}.get(n, (.52, .945)); w = .012; E[0].position = 0; E[0].color = s; E[1].position = 1; E[1].color = h if cut[1] < 1 else b
    for p, c in ((cut[0] - w, s), (cut[0] + w, b)) + (((cut[1] - w, b), (cut[1], h)) if cut[1] < 1 else ()): e = E.new(p); e.color = c
    L.new(r.outputs[0], em.inputs[0])
    # rim light from behind in cool violet
    lw = N.new('ShaderNodeLayerWeight'); lw.inputs[0].default_value = .22; d2 = N.new('ShaderNodeVectorMath'); d2.operation = 'DOT_PRODUCT'; L.new(g.outputs['Normal'], d2.inputs[0]); d2.inputs[1].default_value = V((.85, .35, .35)).normalized(); m1 = N.new('ShaderNodeMath'); m1.operation = 'MULTIPLY'; L.new(lw.outputs['Facing'], m1.inputs[0]); L.new(d2.outputs['Value'], m1.inputs[1]); gt = N.new('ShaderNodeMath'); gt.operation = 'GREATER_THAN'; L.new(m1.outputs[0], gt.inputs[0]); gt.inputs[1].default_value = .42 if n != 'skin' else .60
    mx = N.new('ShaderNodeMix'); mx.data_type = 'RGBA'; L.new(gt.outputs[0], mx.inputs[0]); L.new(r.outputs[0], mx.inputs[6]); mx.inputs[7].default_value = h; L.new(mx.outputs[2], em.inputs[0]); return m
def inkmat():
    if '_ink' in MATS: return MATS['_ink']
    m = bpy.data.materials.new('_ink'); m.use_nodes = True; N, L = m.node_tree.nodes, m.node_tree.links; N.clear(); o = N.new('ShaderNodeOutputMaterial'); e = N.new('ShaderNodeEmission'); e.inputs[0].default_value = lin('#0b0814'); t = N.new('ShaderNodeBsdfTransparent'); g = N.new('ShaderNodeNewGeometry'); x = N.new('ShaderNodeMixShader'); L.new(g.outputs['Backfacing'], x.inputs[0]); L.new(t.outputs[0], x.inputs[2]); L.new(e.outputs[0], x.inputs[1]); L.new(x.outputs[0], o.inputs[0]); MATS['_ink'] = m; return m
def obj(bm, m, M=None, ink=None, smooth=True, sub=0):
    ink = (INK if ink is None else ink) if GAME is None else 0; bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-6) if smooth == 'weld' else None; me = bpy.data.meshes.new('p'); bm.to_mesh(me); bm.free(); o = bpy.data.objects.new('p', me); bpy.context.collection.objects.link(o); me.materials.append(mat(m))
    for p in me.polygons: p.use_smooth = bool(smooth)
    if M is not None: o.matrix_world = M
    PARTS.append((o, BONE))
    if sub: s = o.modifiers.new('s', 'SUBSURF'); s.levels = s.render_levels = sub
    if ink: me.materials.append(inkmat()); s = o.modifiers.new('i', 'SOLIDIFY'); s.thickness = ink; s.offset = 1; s.use_flip_normals = True; s.material_offset = 1; s.use_rim = False; s.use_even_offset = False
    return o
def cr(P, t):          # smooth curve through values
    n = len(P) - 1; t = max(0, min(n - 1e-9, t)); i = int(t); k = t - i; a, b, c, d = P[max(0, i - 1)], P[i], P[i + 1], P[min(n, i + 2)]; return [.5 * (2 * q + (r - p) * k + (2 * p - 5 * q + 4 * r - s) * k * k + (3 * q - p - 3 * r + s) * k ** 3) for p, q, r, s in zip(a, b, c, d)]
class Surf:            # rings along z: (z, cx, cy, rx, ry front, ry back); s = way round in metres (0 = front, + = his left, our right)
    def __init__(o, R, r0, M=None, pw=2.2, bump=None): o.R = R; o.r0 = r0; o.M = M or Matrix(); o.pw = pw; o.bump = bump; o.z0, o.z1 = R[0][0], R[-1][0]
    def at(o, z):
        z = max(o.z0, min(o.z1, z))
        for i, (a, b) in enumerate(zip(o.R, o.R[1:])):
            if z <= b[0] + 1e-9: return cr([r[1:] for r in o.R], i + (z - a[0]) / (b[0] - a[0]))
    def loc(o, s, z, e=0):
        cx, cy, rx, rf, rb = o.at(z); a = s / o.r0; q = 2 / o.pw; f = lambda t: math.copysign(abs(t) ** q, t); x, y = f(math.sin(a)), -f(math.cos(a)); ry = rf if y < 0 else rb; p = V((cx + x * max(rx, .001), cy + y * max(ry, .001), z)); n = V((x / max(rx, .02), y / max(ry, .02), 0)).normalized()
        z2 = min(o.z1, z + .004); z1 = max(o.z0, z - .004); r2, r1 = o.at(z2), o.at(z1); n.z = -((r2[2] - r1[2]) * abs(n.x) + ((r2[3] - r1[3]) if y < 0 else (r2[4] - r1[4])) * abs(n.y)) / (z2 - z1) - (r2[1] - r1[1]) / (z2 - z1) * n.y; n.normalize(); p += n * e
        if o.bump and y < 0: p.y -= o.bump(p.x, z)
        return p
    def front(o, x, z, e=0):
        cx, cy, rx, rf, rb = o.at(z); k = min(.995, abs((x - cx) / rx)); y = cy - rf * (1 - k ** o.pw) ** (1 / o.pw); return V((x + .5 * e * (x - cx) / rx, y - e - (o.bump(x, z) if o.bump else 0), z))
    def mesh(o, m, nu=28, nv=20, z0=None, z1=None, ink=None, e=0, sub=0):
        nu, nv = Q(nu, 12), Q(nv, 6)
        z0 = o.z0 if z0 is None else z0; z1 = o.z1 if z1 is None else z1; bm = bmesh.new(); P = [[bm.verts.new(o.loc(i / nu * T * o.r0, z0 + (z1 - z0) * j / nv, e)) for i in range(nu)] for j in range(nv + 1)]
        for j in range(nv):
            for i in range(nu): bm.faces.new((P[j][i], P[j][(i + 1) % nu], P[j + 1][(i + 1) % nu], P[j + 1][i]))
        bm.faces.new(P[0][::-1]); bm.faces.new(P[-1]); return obj(bm, m, o.M, ink, True, sub)
def smooth(P, n=8, closed=True):
    N = len(P); O = []
    for i in range(N if closed else N - 1):
        a, b, c, d = (P[(i + k) % N] if closed else P[max(0, min(N - 1, i + k))] for k in (-1, 0, 1, 2))
        for j in range(n): k = j / n; O.append(tuple(.5 * (2 * q + (r - p) * k + (2 * p - 5 * q + 4 * r - s) * k * k + (3 * q - p - 3 * r + s) * k ** 3) for p, q, r, s in zip(a, b, c, d)))
    return O if closed else O + [P[-1]]
def dens(P, d):
    O = []
    for a, b in zip(P, P[1:] + P[:1]): n = max(1, int(math.dist(a, b) / d)); O += [(a[0] + (b[0] - a[0]) * i / n, a[1] + (b[1] - a[1]) * i / n) for i in range(n)]
    return O
def patch(fn, P, m, e=.006, th=.008, bev=.010, step=.0085, M=None, ink=None, skirt=.014):     # a plate with outline P
    step = step if GAME is None else step / GAME * (1.35 if step >= .008 else 1.15)     # a plate with outline P (2D) lying on fn(s, z, e)
    pg = Polygon(P).buffer(0); pg = max(pg.geoms, key=lambda g: g.area) if pg.geom_type != 'Polygon' else pg; B = dens(list(pg.exterior.coords)[:-1], step); n = len(B); x0, y0, x1, y1 = pg.bounds; I = []; inn = pg.buffer(-step * .45); rings = []
    if bev: 
        for k in (.35, 1): q = pg.buffer(-bev * k); rings += [p for g in (q.geoms if q.geom_type != 'Polygon' else [q]) if not g.is_empty for p in dens(list(g.exterior.coords)[:-1], step)]
    for i in range(int((x1 - x0) / step) + 1):
        for j in range(int((y1 - y0) / step) + 1):
            p = (x0 + (i + .5 * (j % 2)) * step, y0 + j * step)
            if pg.buffer(-(bev or 0) - step * .5).contains(Point(p)): I.append(p)
    vs, _, fs, *_ = delaunay_2d_cdt([V(p) for p in B + rings + I], [], [list(range(n))], 1, 1e-5); bm = bmesh.new(); ex = pg.exterior
    def h(p): d = ex.distance(Point(p)); return th * (min(1, d / bev) * (2 - min(1, d / bev))) ** .6 if bev and d > 1e-6 else (0 if bev else th)
    W = [bm.verts.new(fn(v[0], v[1], e + h((v[0], v[1])))) for v in vs]
    for f in fs:
        try: bm.faces.new([W[i] for i in f])
        except ValueError: pass
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); c = bm.faces[:] and sum((f.normal * f.calc_area() for f in bm.faces), V()); g = fn(*pg.representative_point().coords[0], e) ; g2 = fn(*pg.representative_point().coords[0], e + .01)
    if c.dot(g2 - g) < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    if skirt:
        A = [bm.verts.new(fn(p[0], p[1], e)) for p in B]; C = [bm.verts.new(fn(p[0], p[1], e - skirt)) for p in B]; ccw = pg.exterior.is_ccw; flip = None; F = [bm.faces.new((A[i], C[i], C[(i + 1) % n], A[(i + 1) % n])) for i in range(n)]
        mid = sum((v.co for v in A), V()) / n; bm.normal_update(); s = sum(f.normal.dot(f.calc_center_median() - mid) for f in F)
        if s < 0: bmesh.ops.reverse_faces(bm, faces=F)
    return obj(bm, m, M, ink)
def tube(P, r, m, M=None, closed=False, n=8, ink=None):
    n = n if GAME is None or GAME >= 1 else max(3 if n <= 6 else 5, int(n * GAME))
    P = [V(p) for p in P]; bm = bmesh.new(); R = []; N = len(P); up = None
    for i, p in enumerate(P):
        t = (P[(i + 1) % N] - P[i - 1] if closed else P[min(N - 1, i + 1)] - P[max(0, i - 1)]).normalized(); up = t.orthogonal().normalized() if up is None else (up - t * up.dot(t)).normalized(); b = t.cross(up); q = r[i] if isinstance(r, (list, tuple)) else r; R.append([bm.verts.new(p + (up * math.cos(k / n * T) + b * math.sin(k / n * T)) * q) for k in range(n)])
    for i in range(N if closed else N - 1):
        for k in range(n): bm.faces.new((R[i][k], R[i][(k + 1) % n], R[(i + 1) % N][(k + 1) % n], R[(i + 1) % N][k]))
    if not closed: bm.faces.new(R[0][::-1]); bm.faces.new(R[-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); return obj(bm, m, M, ink)
def trim(fn, P, m='orange', r=.0042, e=.008, M=None, closed=True, ink=.0016, d=.010):
    d, r = (d, r) if GAME is None else (d / GAME * 1.5, r * (1.2 if GAME > .5 else 2.3))      # thicker in the game: he is small on a phone
    Q = dens(P, d) if closed else dens(P, d)[: -max(1, int(math.dist(P[-1], P[0]) / d))] + [P[-1]]; return tube([fn(p[0], p[1], e) for p in Q], r, m, M, closed, 6, ink)
def ball(c, r, m, M=None, ink=None, u=24, v=14):
    u, v = Q(u, 8), Q(v, 6)
    bm = bmesh.new(); bmesh.ops.create_uvsphere(bm, u_segments=u, v_segments=v, radius=1)
    for q in bm.verts: q.co = V((q.co.x * r[0], q.co.y * r[1], q.co.z * r[2])) + V(c)
    return obj(bm, m, M, ink)
def disc(c, ax, r, h, m, M=None, ink=None, n=28, bev=.25):          # a round button
    n = Q(n, 10)
    ax = V(ax).normalized(); u = ax.orthogonal().normalized(); w = ax.cross(u); bm = bmesh.new(); R = [[bm.verts.new(V(c) + ax * h * z + (u * math.cos(k / n * T) + w * math.sin(k / n * T)) * r * q) for k in range(n)] for z, q in ((-1, 1), (.55, 1), (1, 1 - bev), (1, .02))]
    for a, b in zip(R, R[1:]): [bm.faces.new((a[k], a[(k + 1) % n], b[(k + 1) % n], b[k])) for k in range(n)]
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); return obj(bm, m, M, ink, False if bev < .2 else True)
def mir(P): return [(-x, y) for x, y in P][::-1]
def dragonfly(fn, c, k, m='orange', M=None):       # Nyx's mark
    q = lambda P: [(c[0] + x * k, c[1] + y * k) for x, y in P]
    patch(fn, q(smooth([(0, .62), (.13, .42), (.09, .1), (.05, -.6), (0, -1), (-.05, -.6), (-.09, .1), (-.13, .42)], 4)), m, .002, 0, 0, .004, M, 0, 0)
    for s in (1, -1):
        for P in ([(.10, .30), (.55, .62), (.98, .60), (.92, .36), (.5, .20)], [(.09, .12), (.5, .06), (.86, -.12), (.78, -.32), (.42, -.18)]): patch(fn, q(smooth([(x * s, y) for x, y in P], 4)), m, .002, 0, 0, .004, M, 0, 0)

# ================================================================ the head
def nose(x, z):
    g = 0
    if .070 < z < .150: g = max(0, (z - .080) / .012) if z < .092 else (1 - (z - .092) / .058) ** 1.25; g = min(1, g)
    return .0205 * g * math.exp(-(x / (.0085 + .004 * max(0, 1 - abs(z - .090) / .012))) ** 2) - .0035 * math.exp(-((abs(x) - .042) / .022) ** 2 - ((z - .125) / .022) ** 2) + .002 * math.exp(-(x / .018) ** 2 - ((z - .020) / .012) ** 2)
HEAD = [(-.004, 0, -.066, .018, .017, .020), (.004, 0, -.058, .035, .033, .040), (.020, 0, -.042, .054, .053, .050), (.045, 0, -.022, .073, .074, .060), (.075, 0, -.006, .086, .091, .080), (.105, 0, 0, .093, .098, .098), (.140, 0, 0, .099, .100, .112), (.180, 0, 0, .103, .102, .118), (.220, 0, 0, .101, .100, .115), (.260, 0, 0, .084, .084, .096), (.288, 0, 0, .050, .050, .058), (.300, 0, 0, .012, .012, .014)]
def head(M, look=0.0):
    bone_('head')
    f = Surf(HEAD, .1, M, 2.25, nose); f.mesh('skin', 128 if GAME is None else 72 if GAME >= 1 else 48, 90 if GAME is None else 56 if GAME >= 1 else 36); F = f.front; pat = lambda P, m, e: patch(F, P, m, e, 0, 0, .0035, M, 0, 0)
    for s in (1, -1):
        X = lambda P: [(x * s, z) for x, z in P]; dx = look * s
        up = [(.0165, .1150), (.0230, .1235), (.036, .1310), (.052, .1345), (.0640, .1325), (.0700, .1275)]; dn = [(.0620, .1165), (.0480, .1095), (.0310, .1090), (.0205, .1115)]; eye = Polygon(smooth(up + dn, 6)); pat(X(list(eye.exterior.coords)[:-1]), 'white', .0012)
        ell = lambda cx, cz, a, b, n=30: Polygon([(cx + math.cos(k / n * T) * a, cz + math.sin(k / n * T) * b) for k in range(n)]); c = (.0425 + dx, .1225)
        def on(p, m, e, clip=eye):
            q = p.intersection(clip)
            for g in (q.geoms if hasattr(q, 'geoms') else [q]):
                if g.geom_type == 'Polygon' and g.area > 1e-7: pat(X(list(g.exterior.coords)[:-1]), m, e)
        on(Polygon(smooth([(.016, .150), (.07, .150), (.068, .128), (.05, .1345), (.030, .1335), (.018, .1200)], 5)), 'skinsh', .0014) if 0 else None
        on(ell(*c, .0130, .0160), 'ink', .0018); on(ell(*c, .0112, .0142), 'iris', .0022); on(ell(c[0], c[1] + .0085, .0125, .0080), 'iris2', .0025, eye.intersection(ell(*c, .0112, .0142))); on(ell(c[0], c[1] - .0095, .0078, .0042), 'iris3', .0025, eye.intersection(ell(*c, .0112, .0142))); on(ell(c[0], c[1] + .0005, .0050, .0068), 'ink', .0029)
        on(ell(c[0] - .0045 * s, c[1] + .0050, .0030, .0034), 'white', .0034); on(ell(c[0] + .0048 * s, c[1] - .0066, .0014, .0015), 'white', .0034)
        lash = smooth(up, 6, False); top = [(x + .0008, z + .0014 + .0056 * min(1, .35 + i / len(lash))) for i, (x, z) in enumerate(lash)]; pat(X(lash + [(.0755, .1345)] + top[::-1][1:]), 'ink', .0036); pat(X([(.0650, .1190), (.0600, .1140), (.0500, .1100), (.0500, .1086), (.0610, .1124), (.0690, .1200)]), 'ink', .0030)
        cr_ = smooth([(.026, .1355), (.038, .1405), (.053, .1430), (.066, .1405)], 6, False); pat(X(cr_ + [(x, z + .0013) for x, z in cr_[::-1]]), 'lip', .0014)
        pat(X(smooth([(.0125, .1370), (.0150, .1465), (.0400, .1590), (.0620, .1655), (.0800, .1600), (.0610, .1560), (.0400, .1490), (.0190, .1365)], 5)), 'ink', .0040)
        ear = V((.101 * s, .006, .115)); ball(ear, (.012, .022, .032), 'skin', M)
    ml = smooth([(-.0260, .0490), (-.0130, .0474), (.0040, .0474), (.0190, .0502), (.0310, .0570)], 6, False); w = lambda i, n: .0006 + .0014 * math.sin(math.pi * i / n) ** .5; pat(ml + [(x, z + 2 * w(len(ml) - 1 - i, len(ml) - 1)) for i, (x, z) in enumerate(ml[::-1])], 'ink', .0014); pat(smooth([(-.009, .0365), (0, .0350), (.010, .0368), (0, .0378)], 5), 'skinsh', .0010); pat([(.030, .0545), (.0350, .0615), (.0330, .0545)], 'ink', .0014)
    pat(smooth([(-.0012, .0800), (.0040, .0792), (.0098, .0825), (.0072, .0850), (.0020, .0812)], 5), 'skinsh', .0010)
    pat([(-.0905, .20), (.0905, .20), (.092, .165), (.083, .150), (.080, .172), (.060, .182), (.052, .1745), (.036, .184), (.020, .176), (.008, .186), (-.012, .174), (-.030, .184), (-.052, .173), (-.066, .183), (-.080, .170), (-.084, .145), (-.092, .165)], 'skinsh', .0008)
    # hair under the helmet
    def lock(P, r, fl=.42, m='hair'):
        Q = smooth([tuple(p) for p in P], 6 if GAME is None else 3 if GAME > .5 else 2, False); n = len(Q); c_ = 8 if GAME is None else 6 if GAME > .5 else 5; bm = bmesh.new(); R = []
        for i, p in enumerate(Q):
            p = V(p); t = (V(Q[min(n - 1, i + 1)]) - V(Q[max(0, i - 1)])).normalized(); o = V((p.x, p.y * .9, 0)).normalized(); a = t.cross(o).normalized(); o = a.cross(t); k = i / (n - 1); q = r * (min(1, .55 + k * 2.2) if k < .3 else (1 - (k - .3) / .7) ** .8) + .0003; R.append([bm.verts.new(p + a * math.cos(h / c_ * T) * q + o * math.sin(h / c_ * T) * q * fl) for h in range(c_)])
        for A, B in zip(R, R[1:]): [bm.faces.new((A[h], A[(h + 1) % c_], B[(h + 1) % c_], B[h])) for h in range(c_)]
        bm.faces.new(R[0]); bm.faces.new(R[-1]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); obj(bm, m, M, .0022)
    for x0, x1, z1, r in ((-.074, -.092, .128, .021), (-.050, -.030, .150, .027), (-.022, .012, .137, .030), (.016, .046, .152, .027), (.050, .078, .140, .025), (.076, .093, .120, .018)):
        a, b = F(x0, .215, .004), F(x1, z1, .012); lock([a, (a + b) / 2 + V((.010, -.016, .008)), b], r)
    for s in (1, -1):
        for y0, z1, dx, r in ((-.034, .084, .003, .013),): lock([(.100 * s, y0, .17), (.108 * s, y0 - .006, .125), ((.098 + dx) * s, y0 - .018, z1)], r)
    for a in range(-4, 5): an = a * .27; o = V((math.sin(an), math.cos(an), 0)); k = .018 * (1 if a % 2 else 0); lock([o * .108 + V((0, 0, .11)), o * .122 + V((0, 0, .070)), o * (.134 + k * .5) + V((0, .010, .036 - k * .6))], .026)
    helmet(M)
HELM = [(.02, 0, .012, .098, .10, .108), (.06, 0, .010, .112, .11, .122), (.12, 0, .006, .121, .118, .130), (.18, 0, .003, .124, .121, .134), (.225, 0, .002, .120, .119, .130), (.262, 0, .002, .106, .107, .116), (.290, 0, .003, .081, .083, .089), (.309, 0, .004, .048, .050, .053), (.318, 0, .004, .010, .010, .011)]
def helmet(M):
    h = Surf(HELM, .12, M, 2.1); S = h.loc; Z = T * .12 / 2; bot = lambda s: (.196 - .010 * (1 - min(1, abs(s) / .10)) ** 1 if abs(s) < .118 else (.196 + (.060 - .196) * min(1, (abs(s) - .118) / .030) if abs(s) < .148 else .060 + (.050 - .060) * (abs(s) - .148) / (Z - .148) if abs(s) < .26 else .050))
    # shell in two halves with a gap down the middle
    def dome(s0, s1, m, e, zt=.318, zb=None, ink=None):
        nu, nv = Q(60, 30), Q(26, 8); bm = bmesh.new(); P = [[bm.verts.new(S(s0 + (s1 - s0) * i / nu, (zb or bot)(s0 + (s1 - s0) * i / nu) + (zt - (zb or bot)(s0 + (s1 - s0) * i / nu)) * j / nv, e)) for i in range(nu + 1)] for j in range(nv + 1)]
        for j in range(nv): [bm.faces.new((P[j][i], P[j][i + 1], P[j + 1][i + 1], P[j + 1][i])) for i in range(nu)]
        lo = [bm.verts.new(S(s0 + (s1 - s0) * i / nu, bot(s0 + (s1 - s0) * i / nu) if zb is None else zb(s0 + (s1 - s0) * i / nu), e - .014)) for i in range(nu + 1)]; [bm.faces.new((lo[i], lo[i + 1], P[0][i + 1], P[0][i])) for i in range(nu)]; bmesh.ops.recalc_face_normals(bm, faces=bm.faces); return obj(bm, m, M, ink)
    dome(-Z, Z, 'purple', 0)
    edge = [(s, bot(s)) for s in [(-Z + 2 * Z * i / 140) for i in range(141)]]; tube([S(s, z, .001) for s, z in edge], .0050, 'orange', M, False, 8, .0016)
    # brow piece: a low V, dark blue, with orange under it
    B = [(0, .186), (.045, .192), (.092, .199), (.120, .212), (.108, .232), (.060, .226), (.022, .232), (0, .252)]; B = B + mir(B)[1:-1] if 0 else B + [(-x, z) for x, z in B[1:-1]][::-1]; patch(S, B, 'blue', .006, .009, .008, .008, M); trim(S, [(x, z) for x, z in B], 'orange', .0030, .008, M)
    for sd in (0, 1):
        w = lambda z: .020 * min(1, (.322 - z) / .05 + .35); zz = [(.238 if sd == 0 else .075) + (.314 - (.238 if sd == 0 else .075)) * i / 22 for i in range(23)]; qs = lambda x, z, e, sd=sd: (lambda p: V((x, p.y, p.z)) + (V((0, p.y, max(0, p.z - .16))).normalized() * e))(S(0 if sd == 0 else Z, z, 0)); bm = bmesh.new(); G = [[bm.verts.new(qs(k * w(z), z, h)) for k, h in ((-1, -.012), (-1, .003), (-.6, .0055), (.6, .0055), (1, .003), (1, -.012))] for z in zz]
        for A, C in zip(G, G[1:]): [bm.faces.new((A[k], A[k + 1], C[k + 1], C[k])) for k in range(5)]
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces); obj(bm, 'blue', M, None, False); [tube([qs(k * w(z) * 1.05, z, .004) for z in zz], .0028, 'orange', M, False, 6, .0012) for k in (-1, 1)]
    ball((0, .004, .3175), (.017, .017, .005), 'blue', M)
    dragonfly(lambda a, b, e: S(a, b, e + .015), (0, .2165), .0145, 'orange', M)
    # raised spine and side ribs, like wing cases
    for s in (1, -1):
        R = [(.026, .262), (.040, .246), (.095, .246), (.150, .225), (.205, .170), (.230, .120), (.262, .120), (.300, .180), (.330, .240), (.335, .285), (.030, .296)]; patch(S, [(x * s, z) for x, z in R], 'purple', .001, .006, .010, .008, M); trim(S, [(x * s, z) for x, z in [(.046, .2475), (.095, .2475), (.150, .2265), (.205, .1715), (.2295, .1235)]], 'orange', .0028, .004, M, False)
        c = V((.130 * s, .010, .118)); disc(c, (s, 0, 0), .040, .013, 'blue', M); disc(c + V((.013 * s, 0, 0)), (s, 0, 0), .027, .006, 'dark', M, .0015); tube([c + V((.017 * s, math.cos(a) * .028, math.sin(a) * .028)) for a in [k / 30 * T for k in range(30)]], .0034, 'orange', M, True, 6, .0014); disc(c + V((.018 * s, 0, 0)), (s, 0, 0), .012, .004, 'glow', M, .0014)
        # cheek guard
        f = Surf(HEAD, .1, M, 2.25); G = [(.078, .100), (.120, .118), (.125, .070), (.100, .044), (.068, .030), (.058, .040), (.074, .062)]; patch(lambda a, b, e: f.loc(a, b, e), [(x * s, z) for x, z in G], 'purple', .008, .006, .007, .007, M); trim(f.loc, [(x * s, z) for x, z in [(.079, .098), (.075, .062), (.060, .0405), (.069, .031)]], 'orange', .0028, .012, M, False)

# ================================================================ the body
TOR = [(.86, 0, 0, .118, .092, .100), (.92, 0, 0, .142, .100, .115), (.98, 0, 0, .140, .098, .112), (1.05, 0, -.002, .124, .090, .098), (1.12, 0, -.004, .120, .088, .092), (1.20, 0, -.006, .134, .098, .098), (1.29, 0, -.008, .162, .114, .108), (1.37, 0, -.006, .182, .116, .112), (1.425, 0, 0, .174, .100, .106), (1.465, 0, .006, .120, .078, .086), (1.49, 0, .010, .072, .062, .066), (1.52, 0, .012, .056, .054, .056), (1.58, 0, .010, .052, .052, .052)]
def torso(M):
    t = Surf(TOR, .15, M, 2.3); S = t.loc; bone_('body'); t.mesh('suit', 48, 60); Z = T * .15 / 2; t.mesh('pants', 48, 12, .862, .975, e=.006); folds(t, [[(0, .955), (.004, .90), (0, .87)], [(.03, .90), (.07, .915), (.10, .935)], [(-.03, .895), (-.07, .912), (-.10, .930)]], M)
    
    for z in (1.075, 1.105, 1.135): trim(S, [(-Z + 2 * Z * i / 40, z - .012 * math.cos(math.pi * 2 * i / 40) * 0 + .010 * abs(math.cos(math.pi * i / 40 * 1.0 - math.pi / 2))) for i in range(41)], 'dark', .0035, .001, M, False, .0)
    bone_('chest')
    # short armour vest: two chest plates, collar, sides, back
    for s in (1, -1):
        X = lambda P: [(x * s, z) for x, z in P]
        C = X([(.020, 1.392), (.060, 1.432), (.118, 1.440), (.166, 1.405), (.178, 1.340), (.164, 1.272), (.100, 1.246), (.026, 1.214), (.022, 1.262), (.052, 1.300), (.054, 1.350)]); patch(S, C, 'purple', .010, .014, .016, .013, M); trim(S, X([(.055, 1.350), (.053, 1.300), (.024, 1.263), (.0275, 1.216), (.100, 1.2475), (.164, 1.273), (.178, 1.340)]), 'orange', .0036, .013, M, False)
        patch(S, X([(.020, 1.202), (.098, 1.234), (.158, 1.258), (.156, 1.206), (.110, 1.176), (.020, 1.146)]), 'blue', .007, .009, .010, .011, M)
        patch(S, X([(.188, 1.360), (.176, 1.268), (.172, 1.200), (.235, 1.208), (.262, 1.290), (.250, 1.365)]), 'blue', .006, .008, .010, .012, M)
        bone_('body'); patch(S, X([(.016, 1.134), (.080, 1.156), (.078, 1.112), (.016, 1.092)]), 'suit', .003, .007, .010, .010, M); bone_('body'); patch(S, X([(.016, 1.080), (.076, 1.100), (.070, 1.056), (.016, 1.036)]), 'suit', .003, .007, .010, .010, M)
        bone_('chest'); B = X([(.462, 1.440), (.375, 1.440), (.310, 1.395), (.290, 1.310), (.330, 1.235), (.462, 1.200)]); patch(S, B, 'purple', .008, .013, .014, .013, M); trim(S, X([(.400, 1.4385), (.375, 1.4385), (.312, 1.394), (.292, 1.310), (.331, 1.236), (.458, 1.202)]), 'orange', .0036, .011, M, False); patch(S, X([(.455, 1.188), (.335, 1.220), (.300, 1.200), (.455, 1.120)]), 'blue', .006, .008, .010, .012, M)
        tube([S(x * s, z, .015) for x, z in ((.075, 1.435), (.105, 1.462))] + [V((.105 * s, .015, 1.470))] + [S(x * s, z, .012) for x, z in ((.350, 1.462), (.385, 1.436))], .014, 'blue', M, False, 10)
    # chest light with the five places for the Heartglows
    c = S(0, 1.325, .012); disc(c, (0, -1, .1), .034, .014, 'blue', M); disc(c + V((0, -.013, 0)), (0, -1, .1), .024, .006, 'glow', M, .0016); tube([c + V((math.cos(a) * .0285, -.0155, math.sin(a) * .0285)) for a in [k / 32 * T for k in range(32)]], .0036, 'orange', M, True, 6, .0012)
    for k in range(5): a = math.pi / 2 + k / 5 * T; q = c + V((math.cos(a) * .050, 0, math.sin(a) * .050)); disc(q, (0, -1, .1), .0108, .010, 'steel', M, .002); disc(q + V((0, -.009, 0)), (0, -1, .1), .0070, .0035, 'socket' if GAME is None else 'gem%d' % k, M, .001)
    b = S(math.pi * .15, 1.335, .024)
    for k in range(5): a = math.pi / 2 + k / 5 * T; q = V((math.cos(a) * .042, b.y - .004, 1.335 + math.sin(a) * .042)); disc(q, (0, 1, .05), .0165, .008, 'steel', M, .002); disc(q + V((0, .007, 0)), (0, 1, .05), .0110, .004, 'socket' if GAME is None else 'gem%d' % k, M, .001)
    # collar
    n = 40; CO = lambda k, h: V((math.sin(k) * (.074 + h * .010), .010 - math.cos(k) * (.070 + h * .012), 1.476 + h * (.046 + .010 * math.cos(k * 1) * -1))); bm = bmesh.new(); A = [k / n * (T - 1.0) + .5 for k in range(n + 1)]; R = [[bm.verts.new(CO(a, h) * 1.0 + V((math.sin(a), -math.cos(a), 0)) * o) for a in A] for h, o in ((0, .006), (1, .006), (1, -.004), (0, -.004))]
    for i in range(4): [bm.faces.new((R[i][k], R[i][k + 1], R[(i + 1) % 4][k + 1], R[(i + 1) % 4][k])) for k in range(n)]
    bm.faces.new([r[0] for r in R]); bm.faces.new([r[-1] for r in R][::-1]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); obj(bm, 'blue', M); tube([CO(a, 1) + V((0, 0, .001)) for a in A], .0045, 'orange', M, False, 6, .0014)
    # belt
    bone_('hips')
    for z, r in ((.985, .0),): patch(S, [(.02, .952), (.02, 1.018), (-.02, 1.018), (-.02, .952)], 'dark', .006, .004, .004, .01, M); trim(S, [(-Z + 2 * Z * i / 60, .985) for i in range(61)], 'dark', .0165, .006, M, False, None); trim(S, [(-Z + 2 * Z * i / 60, 1.002) for i in range(61)], 'orange', .0026, .020, M, False, .001)
    patch(S, [(-.028, .962), (.028, .962), (.036, .985), (.028, 1.010), (-.028, 1.010), (-.036, .985)], 'orange', .020, .008, .006, .008, M); patch(S, [(-.016, .973), (.016, .973), (.016, .999), (-.016, .999)], 'blue', .028, .004, .004, .006, M, .001)
    for x, w in ((.105, .026), (.168, .026), (-.105, .026), (-.330, .034), (.330, .034)): patch(S, [(x - w, .940), (x + w, .940), (x + w, .998), (x - w, .998)], 'blue', .016, .022, .008, .010, M); patch(S, [(x - w - .002, .978), (x, .966), (x + w + .002, .978), (x + w + .002, 1.002), (x - w - .002, 1.002)], 'purple', .036, .006, .005, .009, M, .0018); ball(S(x, .976, .046), (.0055, .0055, .0055), 'orange', M, .001)
UP = [(-.30, 0, 0, .036, .036, .036), (-.24, 0, 0, .044, .044, .044), (-.15, 0, 0, .052, .054, .050), (-.06, 0, 0, .056, .058, .056), (.0, 0, 0, .058, .060, .060), (.035, 0, 0, .046, .048, .048), (.056, 0, 0, .012, .012, .012)]
FO = [(-.255, 0, 0, .030, .025, .025), (-.20, 0, 0, .034, .030, .030), (-.12, 0, 0, .043, .040, .040), (-.05, 0, 0, .046, .045, .045), (.0, 0, 0, .042, .042, .044), (.03, 0, 0, .030, .030, .032)]
def arm(Mu, Mf, Mh, s, curl):
    sd = 'p' if s > 0 else 'n'; bone_('upper_' + sd)
    u = Surf(UP, .055, Mu); u.mesh('suit', 24, 24); S = u.loc; o = s * .055 * math.pi / 2
    # small round shoulder cap, close to the arm
    K = Surf([(-.085, .006 * s, 0, .060, .062, .062), (-.05, .008 * s, 0, .070, .072, .072), (.0, .006 * s, 0, .073, .076, .076), (.040, 0, 0, .062, .066, .066), (.066, -.004 * s, 0, .036, .040, .040), (.076, -.006 * s, 0, .006, .008, .008)], .07, Mu, 2.2); q = s * .07 * math.pi / 2
    P = smooth([(q - .098, .010), (q - .060, -.052), (q, -.082), (q + .060, -.052), (q + .098, .010), (q + .08, .055), (q, .0735), (q - .08, .055)], 5); patch(K.loc, P, 'purple', .002, .006, .012, .011, Mu); trim(K.loc, P, 'orange', .0036, .003, Mu); patch(K.loc, smooth([(q - .070, -.058), (q, -.090), (q + .070, -.058), (q + .058, -.088), (q, -.118), (q - .058, -.088)], 5), 'blue', -.006, .006, .008, .010, Mu)
    if s != ARM: dragonfly(lambda a, b, e: K.loc(a, b, e + .010), (q - .004 * s, -.012), .034, 'orange', Mu)
    for z in (-.150,): trim(S, [(-.055 * math.pi + .055 * T * i / 24, z) for i in range(25)], 'orange', .0040, .002, Mu, False, .0014)
    bone_('fore_' + sd); f = Surf(FO, .042, Mf); f.mesh('suit', 24, 24); G = Surf([(-.235, 0, 0, .040, .037, .037), (-.20, 0, 0, .042, .040, .040), (-.13, 0, 0, .052, .050, .050), (-.07, 0, 0, .056, .055, .055), (-.045, 0, 0, .054, .053, .053)], .048, Mf, 2.6); G.mesh('blue', 28, 16); W = .048 * math.pi
    for z, e in ((-.045, .001), (-.235, .001)): trim(G.loc, [(-W + 2 * W * i / 30, z) for i in range(31)], 'orange', .0042, e, Mf, False, .0014)
    g = s * W / 2; patch(G.loc, [(g - .040, -.060), (g + .040, -.060), (g + .046, -.110), (g + .022, -.215), (g - .022, -.215), (g - .046, -.110)], 'purple', .003, .008, .009, .010, Mf); trim(G.loc, [(g - .018, -.085), (g, -.105), (g, -.190)], 'orange', .0030, .012, Mf, False)
    ball((0, .040, .004), (.026, .014, .032), 'purple', Mf)
    if s == ARM:            # the glove blaster on his right arm (the picture's left)
        for y, r, m in ((0, .017, 'dark'),): tube([V((.066 * s, -.004, z)) for z in (-.075, -.10, -.18, -.245)], [.018, .020, .018, .015], 'dark', Mf, False, 14); tube([V((.066 * s, -.004, z)) for z in (-.245, -.262)], .018, 'orange', Mf, False, 14); disc((.066 * s, -.004, -.2635), (0, 0, -1), .011, .002, 'glow', Mf, 0); patch(lambda a, b, e: V((s * .066 + s * (.017 + e) * math.cos(a / .017), -.004 + (.017 + e) * math.sin(a / .017), b)), [(-.018, -.115), (.018, -.115), (.018, -.175), (-.018, -.175)], 'glow' if GAME is None else 'water', .003, .002, .003, .006, Mf, .0016)
    hand(Mh, s, curl)
def hand(M, s, curl):
    bone_('hand_' + ('p' if s > 0 else 'n'))
    P = Surf([(-.088, 0, 0, .012, .034, .034), (-.070, 0, 0, .016, .040, .038), (-.040, 0, 0, .018, .040, .036), (-.010, 0, 0, .019, .030, .028), (.018, 0, 0, .024, .024, .024)], .03, M, 2.4); P.mesh('dark', 24, 14); patch(P.loc, [(s * .047 - .026, -.012), (s * .047 + .026, -.012), (s * .047 + .034, -.072), (s * .047 - .034, -.072)], 'purple', .002, .007, .007, .008, M); trim(P.loc, [(s * .047 - .031, -.070), (s * .047 + .031, -.070)], 'orange', .0026, .008, M, False)
    for i, (y, l) in enumerate(((-.031, .074), (-.0105, .082), (.0105, .078), (.0305, .064))):
        p = V((0, y, -.080)); a = .15; pts = [p + V((0, 0, .012))]; pts.append(p.copy())
        for k, q in ((0, .42), (1, .33), (2, .25)): a += curl * (1 + .06 * i) * (.55, 1.0, .8)[k]; p = p + V((-s * math.sin(a), 0, -math.cos(a))) * l * q; pts.append(p.copy())
        Q = smooth([tuple(v) for v in pts], 4, False); tube(Q, [.0132 - .0030 * j / len(Q) for j in range(len(Q))], 'dark', M, False, 10, .0022); ball(Q[-1], (.0103,) * 3, 'dark', M, .0022, 12, 8)
    p = V((-s * .006, -.030, -.020)); Q = smooth([tuple(p), tuple(p + V((-s * .014, -.022, -.024))), tuple(p + V((-s * (.022 + .012 * curl), -.018 + .012 * curl, -.054))), tuple(p + V((-s * (.024 + .016 * curl), -.006 + .020 * curl, -.074)))], 5, False); tube(Q, [.0160 - .004 * j / len(Q) for j in range(len(Q))], 'dark', M, False, 10, .0022); ball(Q[-1], (.0122,) * 3, 'dark', M, .0022, 12, 8)
TH = [(-.46, 0, 0, .062, .064, .064), (-.42, 0, 0, .082, .084, .088), (-.34, .002, 0, .092, .094, .098), (-.24, .004, 0, .100, .104, .108), (-.12, .002, 0, .104, .108, .112), (-.03, 0, 0, .100, .102, .112), (.03, -.004, 0, .086, .090, .100), (.07, -.01, 0, .05, .06, .06)]
SH = [(-.27, 0, .006, .052, .054, .056), (-.235, 0, .006, .080, .082, .086), (-.205, 0, .008, .100, .098, .108), (-.15, 0, .008, .104, .100, .112), (-.08, 0, .006, .094, .092, .104), (-.02, 0, .002, .080, .082, .090), (.03, 0, 0, .070, .072, .078), (.055, 0, 0, .04, .04, .045)]
def folds(sf, L, M, r=.0030):
    for P in L: Q = smooth(P, 6, False); n = len(Q); tube([sf.loc(a, b, .0005) for a, b in Q], [r * math.sin(math.pi * (i + .4) / (n + .2)) + .0003 for i in range(n)], 'ink', M, False, 6, 0)
def leg(Mt, Ms, Mb, s):
    sd = 'p' if s > 0 else 'n'; bone_('thigh_' + sd)
    t = Surf(TH, .1, Mt); t.mesh('pants', 36, 34); W = .1 * math.pi; o = s * W / 2
    folds(t, [[(-.03 + .02 * s, -.02), (.02 * s, -.055), (.07 * s, -.07)], [(s * .10, -.35), (s * .04, -.375), (-s * .02, -.365)], [(-s * .06, -.33), (-s * .10, -.345), (-s * .16, -.33)], [(-s * .05, -.06), (-s * .10, -.10), (-s * .13, -.16)], [(s * .24, -.36), (s * .30, -.34), (s * .20, -.33)]], Mt)
    c = (o + s * .012, -.205); w, h = .052, .062; patch(t.loc, [(c[0] - w, c[1] - h), (c[0] + w, c[1] - h), (c[0] + w, c[1] + h), (c[0] - w, c[1] + h)], 'pants', .002, .014, .010, .012, Mt); patch(t.loc, [(c[0] - w - .004, c[1] + .020), (c[0], c[1] + .006), (c[0] + w + .004, c[1] + .020), (c[0] + w + .004, c[1] + h + .006), (c[0] - w - .004, c[1] + h + .006)], 'blue', .012, .008, .006, .010, Mt); trim(t.loc, [(c[0] - w - .003, c[1] + .021), (c[0], c[1] + .007), (c[0] + w + .003, c[1] + .021)], 'orange', .0030, .016, Mt, False)
    trim(t.loc, [(o, .02), (o + .004 * s, -.12)], 'orange', .0032, .002, Mt, False)
    if s < 0:
        for z in (-.10, -.128): trim(t.loc, [(-W + 2 * W * i / 40, z - .012 * math.sin(i / 40 * T)) for i in range(41)], 'dark', .0095, .003, Mt, False)
    bone_('shin_' + sd); k = Surf(SH, .09, Ms); k.mesh('pants', 36, 30); W2 = .09 * math.pi
    folds(k, [[(s * .10, -.145), (s * .05, -.170), (-s * .01, -.172)], [(-s * .05, -.150), (-s * .10, -.170), (-s * .15, -.150)], [(s * .16, -.17), (s * .22, -.15), (s * .26, -.17)], [(-s * .04, -.200), (0, -.190), (s * .06, -.205)], [(s * .13, -.07), (s * .18, -.09), (s * .24, -.07)]], Ms)
    KN = [(0, .064), (.036, .046), (.046, .004), (.030, -.050), (0, -.078)]; KN = KN + [(-x, z) for x, z in KN[1:-1]][::-1]; fk = lambda a, b, e: k.loc(a, min(.04, b), e) + V((0, -.004, max(0, b - .04))); patch(fk, KN, 'purple', .008, .012, .012, .009, Ms); trim(fk, KN, 'orange', .0034, .010, Ms); trim(k.loc, [(-W2 + 2 * W2 * i / 40, -.012) for i in range(41)], 'dark', .0085, .002, Ms, False)
    # armour boot: shaft, shin plate, cuffs
    b = Surf([(-.41, 0, .004, .056, .056, .062), (-.37, 0, .004, .059, .060, .066), (-.31, 0, .005, .067, .067, .076), (-.255, 0, .006, .078, .078, .086), (-.215, 0, .006, .086, .086, .094)], .06, Ms, 2.5); b.mesh('purple', 30, 16); W3 = .06 * math.pi; trim(b.loc, [(-W3 + 2 * W3 * i / 36, -.215) for i in range(37)], 'orange', .0062, .002, Ms, False, .0016)
    SP = [(0, -.160), (.044, -.200), (.050, -.290), (.030, -.372), (0, -.392)]; SP = SP + [(-x, z) for x, z in SP[1:-1]][::-1]; fb = lambda a, z, e: b.loc(a, min(-.216, z), e) + V((0, -.12 * max(0, z + .216), max(0, z + .216))); patch(fb, SP, 'blue', .006, .016, .010, .009, Ms); trim(fb, SP, 'orange', .0032, .008, Ms); trim(b.loc, [(0, -.235), (0, -.345)], 'orange', .0036, .020, Ms, False)
    for z in (-.290, -.345): patch(b.loc, [(s * W3 / 2 - .055, z - .010), (s * W3 / 2 + .070, z - .010), (s * W3 / 2 + .070, z + .010), (s * W3 / 2 - .055, z + .010)], 'dark', .003, .005, .004, .009, Ms); patch(b.loc, [(s * W3 / 2 - .012, z - .013), (s * W3 / 2 + .014, z - .013), (s * W3 / 2 + .014, z + .013), (s * W3 / 2 - .012, z + .013)], 'orange', .008, .005, .004, .006, Ms, .0016)
    foot(Mb, s)
def foot(M, s):        # origin at the ankle, -y = toes; the ground is at z = -.095
    bone_('foot_' + ('p' if s > 0 else 'n'))
    q = lambda t, p: math.copysign(abs(t) ** p, t); L = [(.088, .036, .056), (.076, .052, .088), (.035, .057, .114), (-.01, .057, .118), (-.05, .057, .104), (-.095, .062, .088), (-.140, .061, .074), (-.178, .050, .058), (-.198, .024, .034)]
    def fn(u, v, L=L, base=-.080, e=0):
        k = v * (len(L) - 1); y, w, h = cr(L, k); a = u * T; return V((q(math.cos(a), .8) * (w + e) + s * .010 * max(0, -y / .18), y - e * (1 if v > .9 else 0), base + max(0, (h + e) * (.5 + .5 * q(math.sin(a), .8)))))
    def shell(f, m, nu=28, nv=24, ink=None):
        nu, nv = Q(nu, 14), Q(nv, 9)
        bm = bmesh.new(); P = [[bm.verts.new(f(i / nu, j / nv)) for i in range(nu)] for j in range(nv + 1)]
        for j in range(nv): [bm.faces.new((P[j][i], P[j][(i + 1) % nu], P[j + 1][(i + 1) % nu], P[j + 1][i])) for i in range(nu)]
        bm.faces.new(P[0]); bm.faces.new(P[-1]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); obj(bm, m, M, ink)
    shell(fn, 'purple')
    for TC, m, e in ((L[2:5], 'blue', .004), (L[4:6], 'purple', .009), (L[5:], 'blue', .012)): shell(lambda u, v: fn(u, v, TC, -.080, e), m); tube([fn(k / 24 / 2, 0, TC, -.080, e + .002) for k in range(1, 24)], .0036, 'orange', M, False, 6, .0014) if m == 'blue' else None
    sole = [(y, w + .014, 0) for y, w, h in L]; bm = bmesh.new(); O = [V((w * 1 + s * .010 * max(0, -y / .18), y, 0)) for y, w, _ in sole] + [V((-w + s * .010 * max(0, -y / .18), y, 0)) for y, w, _ in sole[::-1]]; A = [bm.verts.new(p + V((0, 0, -.074))) for p in O]; B = [bm.verts.new(p + V((0, 0, -.095))) for p in O]; n = len(O); bm.faces.new(A); bm.faces.new(B[::-1]); [bm.faces.new((A[i], B[i], B[(i + 1) % n], A[(i + 1) % n])) for i in range(n)]; bmesh.ops.recalc_face_normals(bm, faces=bm.faces); obj(bm, 'dark', M, None, False)
    tube([p * 1.0 + V((0, 0, -.076)) for p in O], .0034, 'orange', M, True, 6, .0012); disc((s * .060, .006, -.004), (s, 0, 0), .023, .009, 'blue', M); disc((s * .069, .006, -.004), (s, 0, 0), .010, .003, 'orange', M, .0012)
def R(x=0, y=0, z=0): return Euler((math.radians(x), math.radians(y), math.radians(z)), 'XYZ').to_matrix().to_4x4()
TR = Matrix.Translation
POSE = {'stand': dict(root=TR((0, 0, 0)), torso=R(0, 0, 0), head=R(0, 0, 0), al=(R(0, -17), R(-14, 4), R(0, 4), .35), ar=(R(0, 17), R(-14, -4), R(0, -4), .35), ll=(R(0, -5), R(3, 1), R(-3, 4, 8)), lr=(R(0, 5), R(3, -1), R(-3, -4, -8))),
       'hero': dict(root=TR((0, 0, -.052)) @ R(0, 0, 0), torso=R(4, 0, -14), head=R(4, 0, 22), al=(R(22, -34), R(-78, 0, -48), R(0, 0), 1.0), ar=(R(-52, 14), R(-34, -6), R(4, 0), .85), ll=(R(-16, -17), R(20, 2), R(-4, 15, 22)), lr=(R(8, 15), R(9, -2), R(-17, -13, -16))),
        'ride': dict(root=TR((.08, 0, -.38)) @ R(0, 0, 90) @ Matrix.Scale(.9, 4), torso=R(16, 0, 0), head=R(-8, 0, -16), al=(R(-18.6, 31.3, -0.0), R(-67.7, 0.0, 24.0), R(0.0, -0.0, -0.0), 1.12), ar=(R(-18.6, -31.3, 0.0), R(-67.7, -0.0, -24.0), R(0.0, 0.0, 0.0), 1.12), ll=(R(-62, -24), R(76, 0), R(-14, 0)), lr=(R(-62, 24), R(76, 0), R(-14, 0)))}
def nyx():          # Nyx as she is in the game, drawn in the same flat way
    from rig_nyx_d import COL as NC
    A = os.environ.get('NYX') or os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Assets', 'FlexNyx', 'Art', 'Characters', 'Nyx_HD.fbx'); old = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=A); new = [o for o in bpy.data.objects if o not in old]; arm = [o for o in new if o.type == 'ARMATURE'][0]; me = [o for o in new if o.type == 'MESH'][0]
    act = [a for a in bpy.data.actions if a.name.split('|')[-1].split('.')[0] == 'Fly'][0]; arm.animation_data_create(); arm.animation_data.action = act; arm.animation_data.action_slot = act.slots[0]; bpy.context.scene.frame_set(5)
    f = lambda h, k: '#%02x%02x%02x' % tuple(max(0, min(255, int(int(h[i:i + 2], 16) * k + (90 * (k - 1) if k > 1 else 0)))) for i in (1, 3, 5)); DK = {'violet': '#5a2cc4', 'gold': '#ff9a2a', 'vein': '#ff9a2a'}
    for sl in me.material_slots:
        n = sl.material.name.split('.')[0].replace('_HD', '').replace('Nyx_', ''); c = DK.get(n, NC.get(n, '#808080')); k = 'n_' + n; COL[k] = (c, f(c, .55), f(c, 1.35))
        if n in ('white', 'iris', 'irisl', 'pupil', 'glow', 'eyeo') or n.startswith('wing'): FLAT.add(k)
        sl.material = m = mat(k)
        if n.startswith('wing') and n[-1].isdigit(): N, L = m.node_tree.nodes, m.node_tree.links; e = [q for q in N if q.type == 'EMISSION'][0]; o = [q for q in N if q.type == 'OUTPUT_MATERIAL'][0]; t = N.new('ShaderNodeBsdfTransparent'); x = N.new('ShaderNodeMixShader'); x.inputs[0].default_value = .46; L.new(t.outputs[0], x.inputs[1]); L.new(e.outputs[0], x.inputs[2]); L.new(x.outputs[0], o.inputs[0])
    # the see-through parts become their own object: the ink hull lay exactly on top of them, and that made the grainy dots
    w_ = me.copy(); w_.data = me.data.copy(); bpy.context.scene.collection.objects.link(w_); see = {i for i, q in enumerate(me.material_slots) if q.material.name.startswith('n_wing') and q.material.name.split('.')[0][-1].isdigit()}
    for ob, keep in ((me, False), (w_, True)): bm = bmesh.new(); bm.from_mesh(ob.data); bmesh.ops.delete(bm, geom=[f_ for f_ in bm.faces if (f_.material_index in see) != keep], context='FACES'); bm.to_mesh(ob.data); bm.free()
    n0 = len(me.material_slots); wing = {i for i, q in enumerate(me.material_slots) if q.material.name.startswith('n_wing')}; vg = me.vertex_groups.new(name='ink'); body = {v for p in me.data.polygons if p.material_index not in wing for v in p.vertices}; vg.add(list(body), 1, 'REPLACE'); me.data.materials.append(inkmat()); q = me.modifiers.new('i', 'SOLIDIFY'); q.thickness = INK * 1.1 / max(1e-6, me.matrix_world.to_scale().x); q.offset = 1; q.use_flip_normals = True; q.material_offset = n0; q.use_rim = False; q.vertex_group = 'ink'
def build(pose):
    p = POSE[pose]; r = p['root']; pv = lambda c, m: TR(c) @ m @ TR(-V(c)); t = r @ pv((0, 0, .95), p['torso']); torso(t); head(t @ TR((0, -.004, 1.512)) @ p['head'], .0)
    for s, a in ((1, 'al'), (-1, 'ar')): S, E, H, c = p[a]; Mu = t @ TR((.214 * s, .004, 1.405)) @ S; Mf = Mu @ TR((0, 0, -.262)) @ E; arm(Mu, Mf, Mf @ TR((0, 0, -.252)) @ H, s, c)
    for s, a in ((1, 'll'), (-1, 'lr')): S, E, H = p[a]; Mt = r @ TR((.086 * s, .004, .905)) @ S; Ms = Mt @ TR((0, 0, -.405)) @ E; leg(Mt, Ms, Ms @ TR((0, .004, -.405)) @ H, s)
VIEWS = {'front': ('stand', (0, -6, 1.02), (0, 0, .92), 1.98), 'back': ('stand', (0, 6, 1.02), (0, 0, .92), 1.98), 'side': ('stand', (-6, -.2, 1.02), (0, 0, .92), 1.98), 'hero': ('hero', (-2.2, -5.4, .72), (0, 0, .93), 2.02), 'ride': ('ride', (3.3, -3.5, 1.35), (-.22, 0, .40), 2.15), 'face': ('hero', (-1.1, -3.4, 1.72), (0, -.02, 1.60), .62), 'facef': ('stand', (0, -4, 1.68), (0, 0, 1.655), .46)}
def shoot(out, view, w=700, h=1100, sm=12, bg='#b9c2e0'):
    global LIGHT
    bpy.ops.wm.read_factory_settings(use_empty=True); MATS.clear(); pose, eye, at, sc = VIEWS[view]
    if view == 'back': LIGHT = V((-.45, .70, .60)).normalized()
    if view == 'ride': LIGHT = V((.35, -.70, .62)).normalized()
    if view == 'side': LIGHT = V((-.75, -.45, .55)).normalized()
    build(pose); nyx() if pose == 'ride' else None; s = bpy.context.scene; c = bpy.data.cameras.new('c'); o = bpy.data.objects.new('c', c); s.collection.objects.link(o); s.camera = o; o.location = eye; d = V(at) - V(eye); o.rotation_euler = d.to_track_quat('-Z', 'Y').to_euler(); c.sensor_fit = 'VERTICAL'; c.angle = 2 * math.atan(sc / 2 / d.length)
    W = bpy.data.worlds.new('w'); s.world = W; W.use_nodes = True; W.node_tree.nodes['Background'].inputs[0].default_value = lin(bg); s.render.film_transparent = True; s.render.engine = 'CYCLES'; s.cycles.samples = sm; s.cycles.use_denoising = False; s.cycles.max_bounces = 2; s.cycles.transparent_max_bounces = 24; s.view_settings.view_transform = 'Standard'; s.render.resolution_x, s.render.resolution_y = w, h; s.render.filepath = out; bpy.ops.render.render(write_still=True)
# ================================================================ for the game
K = 1.126            # his size: the top of the helmet is where the old helmet's top was
def rig(fine):
    global GAME, ARM
    from kit import reset; import rig_common as C, rig_flex_e as E
    reset(); [bpy.data.actions.remove(a) for a in list(bpy.data.actions)]; MATS.clear(); PARTS.clear(); GAME = fine; ARM = 1        # in the game he shoots with hand_p
    J = {'hips': V((0, 0, .905)), 'spine': V((0, 0, 1.03)), 'chest': V((0, 0, 1.20)), 'neck': V((0, .006, 1.45)), 'head': V((0, -.004, 1.512))}; torso(Matrix()); head(TR(J['head']))
    def along(p, d): z = -V(d).normalized(); y = (V((0, 1, 0)) - z * z.y).normalized(); return TR(p) @ Matrix((y.cross(z), y, z)).transposed().to_4x4()
    for s, n in ((1, '_p'), (-1, '_n')):
        U = V((.214 * s, .004, 1.405)); du, df, dh, dt, ds = (V((x * s, y, z)).normalized() for x, y, z in ((.07, .02, -.26), (.03, -.08, -.25), (.005, -.04, -.09), (.05, -.01, -.43), (.04, .02, -.43)))
        F = U + du * .262; H = F + df * .252; arm(along(U, du), along(F, df), along(H, dh), s, .85); Th = V((.086 * s, .004, .905)); Kn = Th + dt * .405; An = Kn + ds * .405; leg(along(Th, dt), along(Kn, ds), TR(An + V((0, .004, 0))) @ R(0, 0, 7 * s), s)
        J.update({'upper' + n: U, 'fore' + n: F, 'hand' + n: H, 'handend' + n: H + dh * .10, 'thigh' + n: Th, 'shin' + n: Kn, 'foot' + n: An})
    k = lambda v: tuple(V(v) * K); B = [('root', (0, 0, 0), (0, 0, .25), None), ('hips', k(J['hips']), k(J['spine']), 'root'), ('spine', k(J['spine']), k(J['chest']), 'hips'), ('chest', k(J['chest']), k(J['neck']), 'spine'), ('neck', k(J['neck']), k(J['head']), 'chest'), ('head', k(J['head']), k(J['head'] + V((0, 0, .30))), 'neck')]
    for s, n in ((1, '_p'), (-1, '_n')): B += [('shoulder' + n, k((.07 * s, 0, 1.405)), k(J['upper' + n]), 'chest'), ('upper' + n, k(J['upper' + n]), k(J['fore' + n]), 'shoulder' + n), ('fore' + n, k(J['fore' + n]), k(J['hand' + n]), 'upper' + n), ('hand' + n, k(J['hand' + n]), k(J['handend' + n]), 'fore' + n), ('thigh' + n, k(J['thigh' + n]), k(J['shin' + n]), 'hips'), ('shin' + n, k(J['shin' + n]), k(J['foot' + n]), 'thigh' + n), ('foot' + n, k(J['foot' + n]), k(J['foot' + n] + V((0, -.16, -.05))), 'shin' + n), ('case' + n, (.075 * s, .19, 1.57), (.12 * s, .21, .80), 'chest'), ('wing' + n, (.075 * s, .19, 1.57), (.12 * s, .21, .80), 'chest')]
    a = C.make_armature('FlexRig', B); objs = []; ramp = lambda z, c, w: max(0, min(1, (z - c) / w + .5))
    for o, b in PARTS:
        o.data.transform(Matrix.Scale(K, 4) @ o.matrix_world); o.matrix_world = Matrix()
        if b != 'body': C.skin(o, a, rigid=b)
        else:
            G = {n: o.vertex_groups.new(name=n) for n in ('hips', 'spine', 'chest')}
            for v in o.data.vertices:
                z = v.co.z / K; hi, lo = ramp(z, 1.17, .11), ramp(z, 1.02, .10)
                for n, w in (('chest', hi), ('spine', lo * (1 - hi)), ('hips', (1 - lo) * (1 - hi))):
                    if w > .01: G[n].add([v.index], w, 'REPLACE')
        objs.append(o)
    me = C.join(objs, 'Flex'); C.bind(me, a)
    for m in me.data.materials: m.name = 'Flex_' + m.name.split('.')[0]
    E.flex_e_actions(a); ride_clip(a, C); return a, me
def ride_clip(a, C):          # P, Dec 31: both fists close round Nyx's feelers. The picture's pose, worked out for the game's bones; nothing sways, so the hands stay where they hold.
    ad = a.animation_data; [ad.nla_tracks.remove(t) for t in [t for t in ad.nla_tracks if t.name == 'Ride']]; bpy.data.actions.remove(bpy.data.actions['Ride'])
    r3 = lambda m: m.to_3x3().normalized(); P = POSE['ride']; T0 = r3(P['torso']); D = {'hips': T0, 'chest': T0}
    def along(d): z = -V(d).normalized(); y = (V((0, 1, 0)) - z * z.y).normalized(); return Matrix((y.cross(z), y, z)).transposed()
    out = {'hips': T0, 'head': r3(P['head']), 'neck': Matrix.Identity(3)}
    for n, x, ka, kl in (('_p', 1, 'al', 'll'), ('_n', -1, 'ar', 'lr')):
        S_, E_, H_ = (r3(m) for m in P[ka][:3]); up = T0 @ S_; fo = up @ E_; ha = fo @ H_; du = up @ along((.07 * x, .02, -.26)).inverted(); df = fo @ along((.03 * x, -.08, -.25)).inverted(); dh = ha @ along((.005 * x, -.04, -.09)).inverted()
        out['upper' + n], out['fore' + n], out['hand' + n] = T0.inverted() @ du, du.inverted() @ df, df.inverted() @ dh
        S_, E_, H_ = (r3(m) for m in P[kl]); th = S_ @ along((.05 * x, -.01, -.43)).inverted(); sh = S_ @ E_ @ along((.04 * x, .02, -.43)).inverted(); ft = S_ @ E_ @ H_ @ r3(R(0, 0, 7 * x)).inverted()
        out['thigh' + n], out['shin' + n], out['foot' + n] = T0.inverted() @ th, th.inverted() @ sh, sh.inverted() @ ft
    w = lambda m: ('w', *(math.degrees(q) for q in m.to_euler('XYZ'))); base = {k: w(m) for k, m in out.items()}; look = lambda d: {**base, 'head': w(r3(P['head']) @ r3(R(d)))}; base['root'] = ('loc', 0, 0, 0)
    C.action(a, 'Ride', 30, {0: look(0), 15: look(2), 30: look(0)})
if __name__ == '__main__' and sys.argv[1] == 'fbx':
    sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); import json, rig_common as C; from export_table import material_table
    for n, q in (('Flex_HD', .70), ('Flex', .38)): a, me = rig(q); C.export_fbx(os.path.join(sys.argv[2], n + '.fbx'), a, me); print('EXPORTED', n, C.tri_count([me]), [round(v, 3) for v in me.dimensions], len(me.data.materials))
    json.dump({'materials': material_table(me)}, open(os.path.join(sys.argv[2], 'FlexJ_Materials.json'), 'w'), indent=1)
elif __name__ == '__main__': a = sys.argv[1:]; shoot(a[0], a[1], *[int(x) for x in a[2:]])
