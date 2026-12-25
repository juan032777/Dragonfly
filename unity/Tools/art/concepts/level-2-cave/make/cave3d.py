# The 25 pieces of level 2's cave as real 3D scenes seen from the side. pieces.py holds the plan; this file builds it, over2d.py draws jumps and notes on top.
import sys, os, math, random; sys.path.insert(0, '/tmp/gr'); os.chdir('/tmp/gr')
from shr import *; import shr, bmesh; from mathutils import noise, Euler
V = Vector; U = 30.
def co(x, h, z=0): return V(uu((x - 500) / U, (h - 140) / U, z))
MA = {}
def M(c, glow=0, rough=.85, alpha=1, metal=0):
    k = (c, glow, rough, alpha, metal)
    if k not in MA:
        m = flat('m%d' % len(MA), c, glow); b = m.node_tree.nodes['Principled BSDF']; b.inputs['Roughness'].default_value = rough; b.inputs['Alpha'].default_value = alpha; b.inputs['Metallic'].default_value = metal; MA[k] = m
    return MA[k]
def obj(me, mats, smooth=False):
    for m in (mats if isinstance(mats, (list, tuple)) else [mats]): me.materials.append(m)
    if smooth: me.polygons.foreach_set('use_smooth', [True] * len(me.polygons))
    o = bpy.data.objects.new('o', me); shr.S.collection.objects.link(o); return o
def bm2(bm, mats, smooth=False): me = bpy.data.meshes.new('b'); bm.to_mesh(me); bm.free(); return obj(me, mats, smooth)
def blob(at, size, mat, rot=(0, 0, 0), sub=2, rough=.0, smooth=False, seed=0, cut=None):
    """at and size in metres, z away from the camera."""
    bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=sub, radius=1); sx, sy, sz = size
    if cut is not None: bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, 0, cut), plane_no=(0, 0, -1), clear_outer=True); bmesh.ops.holes_fill(bm, edges=[e for e in bm.edges if e.is_boundary])
    for v in bm.verts:
        if rough: v.co *= 1 + rough * noise.noise(v.co * 1.7 + V((seed * 3.1, at[0], at[1])))
        v.co = V((-v.co.x * sx, -v.co.y * sz, v.co.z * sy))
    R = Euler((rot[0], rot[1], rot[2])).to_matrix(); p = V(uu(*at))
    for v in bm.verts: v.co = R @ v.co + p
    return bm2(bm, mat, smooth)
def tube(pts, rs, mat, seg=8, smooth=True):
    """pts in metres (x, y, z)."""
    P = [V(uu(*p)) for p in pts]; vs, fs = [], []; n = len(P); up = V((.13, .9, .4))
    for i, p in enumerate(P):
        d = (P[min(i + 1, n - 1)] - P[max(i - 1, 0)]).normalized(); s = d.cross(up).normalized(); u = s.cross(d)
        for k in range(seg): a = k / seg * math.tau; vs.append(p + (s * math.cos(a) + u * math.sin(a)) * rs[i])
    for i in range(n - 1): fs += [(i * seg + k, i * seg + (k + 1) % seg, (i + 1) * seg + (k + 1) % seg, (i + 1) * seg + k) for k in range(seg)]
    fs += [tuple(range(seg))[::-1], tuple(range((n - 1) * seg, n * seg))]; me = bpy.data.meshes.new('t'); me.from_pydata(vs, [], fs); return obj(me, mat, smooth)
def poly(pts, mat, two=False): me = bpy.data.meshes.new('p'); me.from_pydata([uu(*p) for p in pts], [], [tuple(range(len(pts)))]); return obj(me, mat)
ROCKS = ('#5d5590', '#675f9c', '#544c84'); TOPC, TOPC2 = '#a79be6', '#7f9fb8'
class S3:
    """Same calls as over2d.S2; draws the things, ignores the notes."""
    def __init__(s, n): s.n = n; s.rn = random.Random(n * 7 + 1); s.dk = 1.; s.mo = []; s.gap = []
    def dark(s, k): s.dk = k
    def m(s, x, h): return (x - 500) / U, (h - 140) / U
    def lamp_(s, x, h, z, e, col, r=.5): pt((*s.m(x, h), z), e, col, r)
    def rock(s, x0, x1, h0, h1, z0=-1.6, z1=6.5, top=True, taper=0, under=False, seed=0, tone=0):
        """A block of cave rock: flat where Flex stands, rough everywhere else."""
        X0, Y0 = s.m(x0, h0); X1, Y1 = s.m(x1, h1); nx, ny, nz = [max(1, round(q)) for q in ((X1 - X0) / 1.15, (Y1 - Y0) / 1.15, (z1 - z0) / 1.5)]; vs, ix = [], {}; bm = bmesh.new()
        for i in range(nx + 1):
            for j in range(ny + 1):
                for k in range(nz + 1):
                    if 0 < i < nx and 0 < j < ny and 0 < k < nz: continue
                    x, y, z = X0 + (X1 - X0) * i / nx, Y0 + (Y1 - Y0) * j / ny, z0 + (z1 - z0) * k / nz; q = V((x * .8 + s.n * 9.7, y * .8, z * .6 + seed)); a = .42; e = (j == ny and not under) or (j == 0 and under)
                    if taper and not e: t = 1 - (j / ny if not under else 1 - j / ny); mx = (X0 + X1) / 2; x = mx + (x - mx) * (1 - taper * t); z = z0 + (z - z0) * (1 - .3 * t)
                    if e: y += .05 * noise.noise(q * 2); x += .06 * noise.noise(q + V((3, 0, 0))) if 0 < i < nx else 0; z += (-.10 + .22 * noise.noise(q * 2)) if k == 0 else 0
                    else: x += a * noise.noise(q + V((7, 0, 0))) * (.45 if i in (0, nx) else 1); y += a * noise.noise(q + V((0, 7, 0))); z += .62 * noise.noise(q + V((0, 0, 7)))
                    ix[i, j, k] = bm.verts.new(uu(x, y, z))
        def quad(a, b, c, d, mi):
            f = bm.faces.new([ix[a], ix[b], ix[c], ix[d]]); f.material_index = mi
        r = s.rn
        for i in range(nx):
            for j in range(ny): quad((i, j, 0), (i + 1, j, 0), (i + 1, j + 1, 0), (i, j + 1, 0), r.randrange(3)); quad((i, j, nz), (i, j + 1, nz), (i + 1, j + 1, nz), (i + 1, j, nz), 0)
            for k in range(nz): quad((i, ny, k), (i + 1, ny, k), (i + 1, ny, k + 1), (i, ny, k + 1), 3 if not under else r.randrange(3)); quad((i, 0, k), (i, 0, k + 1), (i + 1, 0, k + 1), (i + 1, 0, k), r.randrange(3))
        for j in range(ny):
            for k in range(nz): quad((0, j, k), (0, j + 1, k), (0, j + 1, k + 1), (0, j, k + 1), r.randrange(3)); quad((nx, j, k), (nx, j, k + 1), (nx, j + 1, k + 1), (nx, j + 1, k), r.randrange(3))
        bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if f.material_index != 3]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm2(bm, [M(c) for c in ROCKS] + [M(TOPC)])
        if top and not under:      # a soft bright lip along the walking edge, tufts and tiny lights at the back
            P = [(X0 + (X1 - X0) * i / (nx * 2), Y1 + .02 + .03 * noise.noise(V((i * .7, X0, 0))), z0 - .06) for i in range(nx * 2 + 1)]; tube(P, [.085] * len(P), M('#b9afea', .12), 6)
            for i in range(int((X1 - X0) * .9)):
                x = r.uniform(X0 + .3, X1 - .3); z = r.uniform(1.6, 5.5)
                if r.random() < .45: [tube([(x + d * .10, Y1, z), (x + d * .22, Y1 + r.uniform(.25, .6), z)], [.05, .01], M(r.choice(('#4a7f76', '#3f6f80'))), 4) for d in (-1, 0, 1)]
                elif r.random() < .5: k = r.uniform(.18, .36); c = r.choice(('#3fa8b8', '#5a8fd0', '#7a6fd0')); tube([(x, Y1, z), (x, Y1 + k, z)], [.05, .04], M('#8f88b8'), 5); blob((x, Y1 + k, z), (k * .55, k * .38, k * .55), M(c, .4), sub=1, cut=0)
                else: blob((x, Y1, z), (r.uniform(.2, .6), r.uniform(.15, .45), .4), M(r.choice(ROCKS)), sub=1, rough=.5, seed=i)
    def back(s, sky=None):
        bm = bmesh.new(); bmesh.ops.create_grid(bm, x_segments=46, y_segments=22, size=1)
        for v in bm.verts: x, y = v.co.x * 25, v.co.y * 11; q = V((x * .28 + s.n * 5.3, y * .28, 0)); z = 9.5 + 2.6 * noise.noise(q) + 1.1 * noise.noise(q * 2.7); v.co = V(uu(x, y, z))
        bmesh.ops.triangulate(bm, faces=bm.faces); o = bm2(bm, [M('#3b3a68'), M('#353460'), M('#424272')]); [setattr(p, 'material_index', s.rn.randrange(3)) for p in o.data.polygons]
        r = s.rn
        for i in range(9):       # columns and far lights
            x = r.uniform(-19, 19); k = r.uniform(.5, 1.1)
            if i < 4: tube([(x, -7, 7.6), (x + .3, -2, 7.8), (x - .2, 2, 7.8), (x, 7.4, 7.6)], [1.3 * k, .55 * k, .5 * k, 1.3 * k], M('#3f3d6c'), 7, False)
            else: y = r.uniform(-4.0, 1.5); c = r.choice(('#3a86a8', '#3f78b0', '#6a5fb8')); k *= .8; [(tube([(x + d, y, 7.4), (x + d, y + k * e, 7.4)], [.09, .07], M('#77709f'), 5), blob((x + d, y + k * e, 7.4), (.62 * k * e, .40 * k * e, .6 * k * e), M(c, .28), sub=2, cut=0)) for d, e in ((0, 1.0), (.8 * k, .6))]; blob((x + .3, y - .25, 7.8), (1.3 * k + .3, .4, .9), M(ROCKS[2]), sub=1, rough=.4, seed=i)
    def floor(s, x0, x1, h=0): s.rock(x0 - (30 if x0 <= 0 else 0), x1 + (30 if x1 >= 1000 else 0), -110, h, seed=x0)
    def roof(s, x0, x1, h):
        s.rock(x0 - (30 if x0 <= 0 else 0), x1 + (30 if x1 >= 1000 else 0), h, 400, under=True, top=False, seed=x0 + 5)
        for i in range(int((x1 - x0) / 75)): x = s.rn.uniform(x0 + 15, x1 - 15); s.tite(x, h + 8, s.rn.uniform(12, 42), s.rn.uniform(9, 17), z=s.rn.uniform(1.5, 5))
    def wall(s, x0, x1, h0, h1): s.rock(x0, x1, h0, h1, top=False, seed=x0 + 2)
    def ledge(s, x, w, h, t=26, col=None): s.rock(x, x + w, h - t, h, -1.4, 2.6, taper=.30, seed=x)
    def water(s, x0, x1, h):
        X0, Y = s.m(x0, h); X1 = s.m(x1, 0)[0]; bm = bmesh.new(); bmesh.ops.create_grid(bm, x_segments=60, y_segments=20, size=1)
        for v in bm.verts: x = (X0 + X1) / 2 + v.co.x * (X1 - X0) / 2; z = 2.5 + v.co.y * 4.4; v.co = V(uu(x, Y + .07 * math.sin(x * 2.1 + z) + .04 * noise.noise(V((x, z, 0))), z))
        bm2(bm, M('#2f9fd8', .22, .06), True); n = 40; F = [(X0 + (X1 - X0) * i / n, Y + .07 * math.sin((X0 + (X1 - X0) * i / n) * 2.1 - 1.9), -1.9) for i in range(n + 1)]; poly(F + [(X1, -9, -1.9), (X0, -9, -1.9)], M('#1b5fa6', .08, .3, .92)); tube(F, [.05] * len(F), M('#bff0ff', .9), 5); s.lamp_((x0 + x1) / 2, h + 40, 2, 60, '#58c8ff', 1.5)
    def cap(s, x, h, k=1, lit=True, bounce=False, boom=False):
        X, Y = s.m(x, h); col = '#ff5fa8' if bounce else '#2fe6d2'; g = .85 if lit else 0; col = col if lit else ('#5d4a78' if bounce else '#48567f'); st = M('#efe4d4' if lit else '#7d7aa0', .15 if lit else 0); ch = 38 * k / U; rx, ry = 46 * k / U, (25 if bounce else 36) * k / U
        tube([(X, Y - .1, 0), (X - .04, Y + ch * .5, 0), (X, Y + ch + .1, 0)], [.40 * k, .26 * k, .30 * k], st, 10); blob((X, Y + ch, 0), (rx, ry, rx), M(col, g, .4), sub=3, cut=0, smooth=True); blob((X, Y + ch + .01, 0), (rx * .93, .10 * k, rx * .93), M('#ffd9ec' if bounce else '#c9fff6', .5 if lit else 0), sub=2)
        for a, e, r in ((-2.2, .75, .17), (-1.35, .35, .22), (-.75, .85, .15), (-1.7, 1.15, .18), (-2.75, .30, .13), (-.25, .35, .13)): n_ = V((math.cos(a) * math.cos(e), math.sin(e), math.sin(a) * math.cos(e))); blob((X + n_.x * rx * .97, Y + ch + n_.y * ry * .97, n_.z * rx * .97), (r * k * 1.15, r * k * .8, r * k), M('#ffffff', .8 if lit else .0), sub=2, smooth=True)
        if lit: s.lamp_(x, h + 78 * k, -1.6, 230 * k, col, .5); s.lamp_(x, h + 20 * k, 2.2, 120 * k, col, .5)
    def crystal(s, x, h, k=1, lit=True, a=0):
        X, Y = s.m(x, h); m = [M('#a98fff', .62, .15), M('#7f63f0', .50, .15)] if lit else [M('#6d6a9c', 0, .2), M('#59578a', 0, .2)]
        for i, (dx, z, w, t, r) in enumerate(((0, 0, .38, 2.2, 0), (-.5, -.2, .27, 1.4, .38), (.48, -.15, .25, 1.25, -.40), (.18, .4, .24, 1.55, -.18), (-.24, .5, .2, 1.0, .25))):
            r += a; bm = bmesh.new(); vs = [[bm.verts.new((math.cos(q * math.tau / 6) * w * f, math.sin(q * math.tau / 6) * w * f, y)) for q in range(6)] for f, y in ((.8, -.15), (1, t * .68))]; tp = bm.verts.new((0, 0, t))
            for q in range(6): bm.faces.new((vs[0][q], vs[0][(q + 1) % 6], vs[1][(q + 1) % 6], vs[1][q])).material_index = q % 2; bm.faces.new((vs[1][q], vs[1][(q + 1) % 6], tp)).material_index = (q + 1) % 2
            R = Euler((0, r, 0)).to_matrix(); [setattr(v, 'co', R @ v.co * k + V(uu(X + dx * k, Y, z * k))) for v in bm.verts]; bm2(bm, m)
        if lit: s.lamp_(x, h + 45 * k, -1.8, 110 * k, '#a493ff', .4)
    def conch(s, x, h, ang, k=1):
        X, Y = s.m(x, h); A = math.radians(ang); d = V((math.cos(A), math.sin(A), 0)); u = V((-math.sin(A), math.cos(A), 0)); w = V((0, 0, 1)); k *= 1.5; n, m = 34, 22; vs, fs, mi = [], [], []
        def r(t):
            if t < .60: q = t / .60 * 5; f = q - int(q); return .05 + .50 * (t / .60) ** 1.15 * (1.10 - .30 * f)       # five stepped whorls of the spire
            q = (t - .60) / .40; return .50 + .50 * math.sin(min(1, q * 1.7) * math.pi / 2) - .10 * max(0, q - .55) / .45 + .20 * max(0, q - .86) / .14
        for i in range(n + 1):
            t = i / n; c = V((X, Y, 0)) + d * ((t - .56) * 2.9 * k) + u * ((-.30 * (1 - t) ** 2 + .10 * t) * k)
            for q in range(m): a = q / m * math.tau; vs.append(uu(*(c + (u * math.cos(a) * (1.08 if t > .6 else 1) + w * math.sin(a)) * r(t) * k)))
        for i in range(n): fs += [(i * m + q, i * m + (q + 1) % m, (i + 1) * m + (q + 1) % m, (i + 1) * m + q) for q in range(m)]; mi += [2 if i >= n - 2 else (1 if ((i / n) / .60 * 5) % 1 > .62 and i / n < .6 or .70 < i / n < .75 or .82 < i / n < .86 else 0)] * m
        fs.append(tuple(range(m))[::-1]); mi.append(0); me = bpy.data.meshes.new('c'); me.from_pydata(vs, [], fs); me.polygons.foreach_set('material_index', mi); obj(me, [M('#ffdcb8', .16, .4), M('#f0935a', .14, .4), M('#ffb3c4', .3, .3)], True)
        for a in range(7): A2 = a / 7 * math.tau + .5; p = V((X, Y, 0)) + d * (.11 * 2.9 * k) + (u * math.cos(A2) + w * math.sin(A2)) * .95 * k; e = p + (u * math.cos(A2) + w * math.sin(A2)) * .42 * k - d * .12 * k; tube([tuple(p), tuple(e)], [.20 * k, .02], M('#f0935a', .14, .4), 6)
        t = .985; c = V((X, Y, 0)) + d * ((t - .56) * 2.9 * k) + u * (.10 * t * k); R0 = .98 * k; P = [uu(*(c + u * math.cos(q / m * math.tau) * R0 * 1.08 + w * math.sin(q / m * math.tau) * R0)) for q in range(m)]; me = bpy.data.meshes.new('h'); me.from_pydata(P, [], [tuple(range(m))]); obj(me, M('#8f2f55', .25)); s.lamp_(x, h + 55, -2.6, 90, '#ffd0a0', .5)
    def moths(s, pts): s.mo += [(*s.m(x, h), s.rn.uniform(-.5, .1)) for x, h in pts]
    def flex(s, x, h, d=1, pose='fidle', k=1.32, z=-.5): X, Y = s.m(x, h); who(pose, (X, Y, z), 90 * d - 16 * d, k); area((X + 1.5 * d, Y + 3, -6), (X, Y + 1, 0), 330, '#f4fbff', 1.6); area((X - 2.5 * d, Y + 3.5, 2.5), (X, Y + 1.2, 0), 260, '#9fe8ff', 1.2)
    def nyx(s, x, h, d=1, pose='nhov', k=1.0, z=0): X, Y = s.m(x, h); who(pose, (X, Y, z), 90 * d + (-18 * d), k); pt((X, Y + .5, z - 2.5), 90, '#d9b8ff', .6)
    def eyes(s, x, h, k=1): X, Y = s.m(x, h); [blob((X + d * .30 * k, Y, -.6), (.17 * k, .20 * k, .12), M('#ff2a1c', 1.0), sub=2) for d in (-1, 1)]; [blob((X + d * .62 * k, Y + .22 * k, -.5), (.08 * k, .09 * k, .08), M('#ff2a1c', 1.0), sub=1) for d in (-1, 1)]; s.lamp_(x, h, -1.6, 22, '#ff4a3a', .2)
    def spider(s, x, h, k=1):
        X, Y = s.m(x, h); k *= .95; b, l = M('#9c2f58', .06), M('#5f2247'); blob((X - .15 * k, Y + .95 * k, .55), (.85 * k, .72 * k, .85 * k), b, sub=2, rough=.08); blob((X, Y + .72 * k, -.25), (.52 * k, .46 * k, .48 * k), M('#b8406a', .06), sub=2, rough=.05)
        for d in (-1, 1):
            for i in range(4): a = .5 - i * .42; tube([(X + d * .3 * k, Y + .75 * k, -.1 + i * .22), (X + d * (.95 + .12 * i) * k, Y + (1.45 - .12 * i) * k, -.5 + i * .4), (X + d * (1.45 + .06 * i) * k, Y + .02, -.75 + i * .5)], [.12 * k, .10 * k, .035 * k], l, 5, False)
            blob((X + d * .19 * k, Y + .82 * k, -.66 * k), (.13 * k, .15 * k, .08 * k), M('#ffd257', 2.4), sub=2); blob((X + d * .40 * k, Y + .96 * k, -.52 * k), (.07 * k, .08 * k, .06 * k), M('#ffd257', 2.4), sub=1); tube([(X + d * .12 * k, Y + .50 * k, -.66 * k), (X + d * .10 * k, Y + .26 * k, -.72 * k)], [.06 * k, .01], M('#fff2dc'), 5)
        s.lamp_(x, h + 40, -3, 16, '#ff9a8a', .4)
    def bat(s, x, h, k=1, col='#c24a72', wing='#7d2f5c', flap=.35, sleepy=False):
        X, Y = s.m(x, h); f = M(col, .05); w = M(wing, .10); blob((X, Y, 0), (.52 * k, .60 * k, .48 * k), f, sub=2, rough=.08); blob((X, Y - .08 * k, -.30 * k), (.33 * k, .40 * k, .25 * k), M('#f0b0b8'), sub=2)
        for d in (-1, 1):
            tube([(X + d * .26 * k, Y + .42 * k, 0), (X + d * .40 * k, Y + 1.05 * k, .05)], [.20 * k, .02], f, 5, False); tube([(X + d * .27 * k, Y + .48 * k, -.10 * k), (X + d * .38 * k, Y + .90 * k, -.05 * k)], [.11 * k, .01], M('#ff9fc0', .3), 4, False)
            blob((X + d * .19 * k, Y + .16 * k, -.42 * k), (.15 * k, (.04 if sleepy else .18) * k, .08 * k), M('#ffffff' if not sleepy else '#3a1c3a', .5 if not sleepy else 0), sub=2); 
            if not sleepy: blob((X + d * .17 * k, Y + .15 * k, -.49 * k), (.07 * k, .09 * k, .04 * k), M('#1c1030'), sub=2)
            tube([(X + d * .09 * k, Y - .10 * k, -.46 * k), (X + d * .08 * k, Y - .24 * k, -.48 * k)], [.035 * k, .005], M('#ffffff', .3), 4); e = flap
            if sleepy: P = [(X + d * .40 * k, Y + .35 * k, -.1 * k), (X + d * .78 * k, Y + .15 * k, -.25 * k), (X + d * .70 * k, Y - .45 * k, -.40 * k), (X + d * .30 * k, Y - .62 * k, -.45 * k), (X + d * .22 * k, Y - .1 * k, -.50 * k)]
            else: P = [(X + d * .35 * k, Y + .22 * k, .05), (X + d * 1.05 * k, Y + (.42 + e) * k, .0), (X + d * 1.95 * k, Y + (.10 + e * .8) * k, .0), (X + d * 1.55 * k, Y - (.12 - e * .4) * k, .0), (X + d * 1.35 * k, Y - (.45 - e * .2) * k, .0), (X + d * .98 * k, Y - .20 * k, .0), (X + d * .72 * k, Y - .48 * k, .02), (X + d * .40 * k, Y - .22 * k, .05)]
            poly(P, w); [tube([P[1] if not sleepy else P[1], P[j]], [.045 * k, .02 * k], f, 4, False) for j in ((0, 2, 4, 6) if not sleepy else (0, 2, 3))]
        if sleepy: [tube([(X + d * .16 * k, Y - .5 * k, 0), (X + d * .18 * k, Y - .82 * k, -.05)], [.08 * k, .06 * k], f, 5) for d in (-1, 1)]
    def echo(s, x, h, k=1, tilt=0, flap=0, dim=False, mouth=.5):
        """Old Echo: huge, blind and grumpy. White brows, a beard, mushrooms growing on her back."""
        X, Y = s.m(x, h); T = math.radians(tilt); cT, sT = math.cos(T), math.sin(T); q = lambda a, b, z=0: (X + (a * cT - b * sT) * k, Y + (a * sT + b * cT) * k, z * k - .3); g = .05; fur, fur2, sk = (M('#6f55b5', g), M('#8a70cf', g), M('#4b3585', g)) if not dim else (M('#241d4c'), M('#2a2256'), M('#1c163c')); WH = M('#f4f0ff', .2) if not dim else M('#4a4378'); rot = (0, -T, 0); B = lambda a, b, z, sz, m, sub=2, ro=.1, **kw: blob(q(a, b, z), tuple(c * k for c in sz), m, rot, sub, ro, **kw)
        B(0, -.15, .2, (1.35, 1.55, 1.2), fur, 3, .16, seed=1); B(0, -.35, -.65, (.95, 1.05, .6), fur2, 3, .2, seed=2); B(0, .95, -.55, (1.12, .98, .95), fur, 3, .12, seed=3); B(0, .55, -1.25, (.56, .40, .42), M('#a88fe0', g) if not dim else fur2, 2, .05)
        for d in (-1, 1):
            tube([q(d * .55, 1.5, -.4), q(d * 1.0, 2.5, -.3), q(d * 1.18, 3.35, -.05)], [.52 * k, .46 * k, .03 * k], fur, 7, False); tube([q(d * .60, 1.65, -.68), q(d * .98, 2.45, -.62), q(d * 1.13, 3.05, -.22)], [.30 * k, .30 * k, .02 * k], M('#e58fc4', .28) if not dim else sk, 6, False)
            B(d * .42, 1.10, -1.30, (.27, .20, .14), M('#dfe9ff', .9 if not dim else 1.6), 2, 0); tube([q(d * .12, 1.24, -1.46), q(d * .45, 1.42, -1.44), q(d * .88, 1.30, -1.15)], [.10 * k, .17 * k, .05 * k], WH, 6, False)       # milky eyes, white brows
            tube([q(d * .22, .40, -1.58), q(d * .20, .02, -1.60)], [.085 * k, .008], M('#ffffff', .35) if not dim else WH, 5, False); tube([q(d * .10, .56, -1.66), q(d * .45, .42, -1.62), q(d * .74, .12, -1.35)], [.13 * k, .11 * k, .02], WH, 5, False)       # fangs, moustache
            tube([q(d * .45, -1.5, 0), q(d * .52, -2.0, -.2)], [.16 * k, .13 * k], sk, 6); [tube([q(d * .52 + e, -2.0, -.2), q(d * .52 + e * 2.0, -2.35, -.35)], [.07 * k, .01], M('#e8e0f8'), 4) for e in (-.14, 0, .14)]
            f = flap; sh, el, wr = (.95, .55, .2), (2.35, 1.65 + f * .6, .35), (3.35, 2.25 + f, .15); tips = [(5.6, 1.15 + f * 1.1, .1), (5.0, -.55 + f * .7, .15), (3.75, -1.45 + f * .4, .2), (2.35, -1.55 + f * .2, .25)]; ed = [sh, el, wr, tips[0], (4.95, .15 + f * .8, .15), tips[1], (4.05, -.55 + f * .5, .2), tips[2], (2.95, -.95 + f * .3, .25), tips[3], (1.6, -.95, .25), (1.0, -1.1, .2)]
            c = (2.6, .3 + f * .5, .32); vs = [q(d * c[0], c[1], c[2])] + [q(d * a, b, z) for a, b, z in ed]; me = bpy.data.meshes.new('w'); me.from_pydata([uu(*p) for p in vs], [], [(0, i + 1, (i + 1) % len(ed) + 1) for i in range(len(ed))]); me.polygons.foreach_set('material_index', [i % 2 for i in range(len(ed))]); obj(me, [M('#58408f', .14), M('#634a9d', .14)] if not dim else [M('#1d173e'), M('#211a46')])
            for a, b, r0, r1 in ((sh, el, .26, .20), (el, wr, .20, .15), (wr, tips[0], .13, .03), (wr, tips[1], .11, .03), (wr, tips[2], .11, .03), (el, tips[3], .11, .03)): tube([q(d * a[0], a[1], a[2] - .12), q(d * b[0], b[1], b[2] - .12)], [r0 * k, r1 * k], fur, 6, False)
            tube([q(d * wr[0], wr[1], 0), q(d * (wr[0] - .1), wr[1] + .55, -.1)], [.10 * k, .01], M('#e8e0f8'), 5)
        B(0, .78, -1.62, (.20, .15, .14), M('#5a2f6a'), 2, 0); 
        if mouth: B(0, .22, -1.40, (.33, .24 * mouth + .06, .18), M('#4a1238'), 2, 0)
        for i in range(5): a = (i - 2) * .20; tube([q(a, .02 - abs(a) * .2, -1.40), q(a * 1.25, -.62 + abs(a) * .9, -1.45)], [.15 * k, .02], WH, 5, False)       # beard
        for a, b, z, r in ((.95, .62, .35, .34), (.62, .95, .9, .26), (-1.0, .55, .5, .28)): tube([q(a, b, z), q(a * 1.12, b + .5, z)], [.09 * k, .07 * k], M('#e8e0d4'), 6); blob(q(a * 1.12, b + .48, z), (r * k, r * .7 * k, r * k), M('#2fe6d2', 1.0), sub=2, cut=0)
        if not dim: s.lamp_(x, h + 20, -6.5, 420 * k, '#d8ccff', 1.6)
        else: s.lamp_(x, h + 20, 6, 900, '#6f8cff', 2)
    def tite(s, x, h, l, w=20, warn=False, z=0):
        X, Y = s.m(x, h); L, w = l / U, w / U; r = s.rn; n = 5; P = [(X + r.uniform(-.06, .06) * i, Y + .3 - (L + .3) * i / n, z) for i in range(n + 1)]; tube(P, [w * (1 - i / n) ** .8 * r.uniform(.88, 1.12) + .02 for i in range(n + 1)], M('#e07f48', .18) if warn else M(r.choice(('#6b629f', '#5f5792'))), 7, False)
        if warn: [blob((X + r.uniform(-.5, .5), Y - .1 - r.random() * L, z - .5), (.07, .07, .07), M('#ffc08a', .5), sub=1) for _ in range(6)]
    def lamp(s, x, h): X, Y = s.m(x, h); put('Lantern', (X - .62, Y, .6), 180, 1.15); put('LanternLight', (X - .62, Y, .6), 180, 1.15); s.lamp_(x + 4, h + 58, -1.6, 900, '#ffa638', .4); s.lamp_(x, h + 70, 3.5, 700, '#ffa638', .6); X2, Y2 = s.m(x, h + 60); blob((X2 + .12, Y2 + .15, .45), (.32, .36, .3), M('#ffcf6a', 1.3), sub=1)
    def chest(s, x, h, k=1.0): X, Y = s.m(x, h); put('Chest', (X, Y, 0), 180, k); put('ChestLid', (X, Y + .93 * k, .1), 180, k); s.lamp_(x, h + 45, -2, 60, '#ffd257', .3)
    def soft(s, x0, x1, h):
        for i in range(int((x1 - x0) / 11)): x = x0 + i * 11; X, Y = s.m(x, h); blob((X, Y + .05, s.rn.uniform(-1.7, .6)), (.42, s.rn.uniform(.18, .34), .5), M(s.rn.choice(('#5fae4a', '#7cc85a', '#4e9a48')), .08), sub=1, rough=.3, seed=i)
    def gravel(s, x0, x1, h):
        for i in range(int((x1 - x0) / 5)): X, Y = s.m(s.rn.uniform(x0, x1), h); q = s.rn.uniform(.10, .22); blob((X, Y + q * .4, s.rn.uniform(-1.7, .8)), (q, q * .8, q), M(s.rn.choice(('#e0d6b4', '#c9bd98', '#efe6c8')), .05), sub=1, rough=.4, seed=i)
    def roots(s, x0, x1, h0, h1): [tube([(*s.m(x, h1), 0), (*s.m(x + 6, (h0 + h1) / 2), .1), (*s.m(x, h0), 0)], [.13, .10, .12], M('#7fae52'), 7) for x in (x0, x1)]; X0, Y = s.m(x0 - 15, h0); X1 = s.m(x1 + 15, h0)[0]; [tube([(X0, Y - .15 - .1 * abs(i), i * .42), ((X0 + X1) / 2, Y - .13 - .08 * abs(i), i * .42), (X1, Y - .15 - .1 * abs(i), i * .42)], [.20, .24, .18], M(('#8fbf5a', '#7aa84c')[i % 2]), 7) for i in range(-2, 3)]
    def door(s, x, h, w, t):
        for d in (0, 1): X0, Y = s.m(x + d * w / 2 + (3 if d else 0), h); X1, Y1 = s.m(x + w / 2 + d * w / 2 - (0 if d else 3), h + t); poly([(X0, Y, -1.2), (X1, Y, -1.2), (X1, Y1, -1.2), (X0, Y1, -1.2)], M('#8a62b8', .05)); [poly([(X0 + .15, Y + a, -1.26), (X1 - .15, Y + a, -1.26), (X1 - .15, Y + a + .10, -1.26), (X0 + .15, Y + a + .10, -1.26)], M('#5f3f88')) for a in (.6, 1.6, 4.4, 5.4)]
        X, Y = s.m(x + w / 2, h + t * .52); blob((X, Y, -1.25), (1.05, .8, .16), M('#2fe6d2', 1.2), sub=2, cut=0); tube([(X, Y - .8, -1.28), (X, Y, -1.28)], [.16, .13], M('#d8fff6', .6), 6); s.wall(x - 26, x + 2, h, h + t + 60); s.wall(x + w - 2, x + w + 60, h, h + t + 60); s.wall(x - 26, x + w + 60, h + t, h + t + 130)
    def sky(s, pts, z=7.0, c='#ffb06a', e=1500, rim=True, g=.75):
        P = [(*s.m(x, h), z) for x, h in pts]; poly(P, M(c, g)); cx, cy = sum(p[0] for p in P) / len(P), sum(p[1] for p in P) / len(P); r = s.rn
        for i in range(len(P) if rim else 0):
            a, b = P[i], P[(i + 1) % len(P)]
            for t in (0, .33, .66): x, y = a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t; blob((x + (x - cx) * .10, y + (y - cy) * .10, z - .8), (r.uniform(.9, 1.5), r.uniform(.8, 1.3), 1.2), M(r.choice(ROCKS)), sub=1, rough=.5, seed=i * 3 + t)
        pt((cx, cy, z - 1.2), e, c, 1.5)
    def fish(s, x, h, k=1): X, Y = s.m(x, h); b = M('#efe8d6', .08); tube([(X - 2.6 * k, Y + .5 * k, 0), (X, Y + .75 * k, 0), (X + 2.2 * k, Y + .35 * k, 0)], [.09 * k, .13 * k, .10 * k], b, 6); [tube([(X + a * k, Y + (.75 - abs(a) * .1) * k, 0), (X + (a - .35) * k, Y + (1.55 - abs(a + .4) * .28) * k, d * .5), (X + (a - .9) * k, Y + (1.5 - abs(a + .4) * .35) * k, d * .8)], [.07 * k, .06 * k, .01], b, 5) for a in (-1.8, -1.2, -.6, 0, .6, 1.2) for d in (-1, 1)]; blob((X + 2.9 * k, Y + .55 * k, 0), (.85 * k, .62 * k, .5 * k), b, sub=2, rough=.1); blob((X + 3.1 * k, Y + .68 * k, -.42 * k), (.18 * k, .2 * k, .1 * k), M('#2a2448'), sub=2); [poly([(X - 2.5 * k, Y + .5 * k, 0), (X - 3.6 * k, Y + (.5 + d * .9) * k, 0), (X - 3.2 * k, Y + .5 * k, 0)], b) for d in (-1, 1)]
    def crack(s, x0, x1, h):
        X0, Y = s.m(x0, h); X1 = s.m(x1, h)[0]; r = s.rn; c = M('#ffd257', .9); mx = (X0 + X1) / 2
        for d, l, e in ((0, .95, 0), (-1, .62, -1.35), (1, .62, 1.35), (-1, .40, -.6), (1, .42, .7)): P = [(mx + e, Y + .05, -1.75), (mx + e + .16, Y - l * .35, -1.86), (mx + e - .10, Y - l * .65, -1.88), (mx + e + .08, Y - l, -1.86)]; tube(P, [.075, .06, .045, .015], c, 5, False)
        tube([(X0 + .3, Y + .06, -1.72)] + [(X0 + .3 + (X1 - X0 - .6) * i / 9, Y + .06 + .05 * (-1) ** i, -1.74) for i in range(1, 9)] + [(X1 - .3, Y + .06, -1.72)], [.055] * 10, c, 5, False)
    def __getattr__(s, n):
        if n in ('hop', 'bounce', 'arrow', 'note', 'laser', 'beam', 'star', 'cone', 'mark'): return lambda *a, **k: None
        raise AttributeError(n)
def build(n, out, W=1500, spp=40):
    import pieces; MA.clear(); start(); s = S3(n); s.back(); pieces.PIECES[n - 1](s)
    if s.mo: mo = s.mo; moths(len(mo), lambda r, i: (mo[i], r.uniform(.36, .44)), n)
    T = {0: ('#7f86d8', '#b9c2ff'), 1: ('#9a7fd8', '#d6b9ff'), 2: ('#8a80dc', '#c4b9ff'), 3: ('#6a90d4', '#a8ccff'), 4: ('#7390de', '#b4ccff'), 5: ('#6a9cd0', '#a8dcff')}[5 if n in (6, 7) else 3 if n == 26 else (n - 1) // 5]
    world(T[0], .62 * s.dk); area((-9, 13, -16), (0, 0, 0), 3600 * s.dk, T[1], 9); area((10, 3, -20), (0, -1, 0), 1300 * s.dk, '#d0b8ff', 9); area((0, 9, 4.5), (0, -2, 8.5), 900 * s.dk, '#5f7fff', 14)
    c = bpy.data.cameras.new('c'); o = bpy.data.objects.new('c', c); S_ = shr.S; S_.collection.objects.link(o); S_.camera = o; D = 46.; o.location = uu(0, 0, -D); o.rotation_euler = (V(uu(0, 0, 0)) - V(uu(0, 0, -D))).to_track_quat('-Z', 'Y').to_euler(); c.lens = 36 * D / (1000 / U); c.clip_end = 500
    S_.render.engine = 'CYCLES'; S_.cycles.samples = spp; S_.cycles.use_denoising = True; S_.cycles.max_bounces = 3; S_.cycles.use_light_tree = True; S_.render.resolution_x = W; S_.render.resolution_y = W * 2 // 5; S_.view_settings.view_transform = 'Standard'; S_.render.filepath = out; t = time.time(); bpy.ops.render.render(write_still=True); print('RENDER', n, time.time() - t)
if __name__ == '__main__':
    W, spp = int(sys.argv[2]), int(sys.argv[3])
    for n in map(int, sys.argv[1].split(',')): build(n, f'/tmp/gr/map/r{n}.png', W, spp)
