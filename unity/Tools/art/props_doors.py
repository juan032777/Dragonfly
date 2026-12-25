# The carved double doors that lead from the Earth open world into each level (Dec 23, see doors-between-worlds.md). First one: Mossy Trail / Hollow Tree Run.
# Usage: python3 props_doors.py <folder>   writes DoorMossyL, DoorMossyR (hinges at the outer edge, on the ground), DoorMossyFrame, DoorMossyVines and Doors_Materials.json.
# `python3 props_doors.py <folder> owl` writes the giant doors: DoorOwlL, DoorOwlR, DoorOwlFrame (scale 2.2 in the game).
# `python3 props_doors.py <folder> beach` writes level 2's doors: DoorBeachL, DoorBeachR, DoorBeachFrame, DoorBeachWeed.
# Metres. Seen from the front: x right, y up, d towards you = Unity (x, y, -d). The opening is 6.6 wide and 8.5 high.
# Closed: Doors_line dark, Doors_gem dark, vines on. Ready: vines off, Doors_line and Doors_gem glow. Same mesh for both.
import sys, os, math, json, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix, noise
from kit import reset, mat
V = Vector; W, SPR, TOP = 3.3, 5.2, 8.5
COL = {'slab': '#7f8a76', 'rim': '#98a188', 'carve': '#a9b196', 'deep': '#4c5648', 'line': '#39423a', 'gem': '#2f5a3e', 'gemrim': '#b99a4e', 'st1': '#8b877a', 'st2': '#7a776c', 'st3': '#9a9585', 'moss': '#5b8a36', 'moss2': '#6f9c40', 'vine': '#4a6b30', 'leaf': '#5c9438', 'leaf2': '#79ab42', 'dark': '#11160f'}
LIT = {'line': ('#8dffa0', '#4dff74', 2.6), 'gem': ('#b6ffc4', '#5dff86', 3.2)}
MM, OBJ, LITON = {}, {}, [False]
def M(n):
    if n not in MM:
        if LITON[0] and n in LIT: c, e, k = LIT[n]; MM[n] = mat('Doors_' + n, c, rough=.3, coat=0, emit=e, emit_str=k)
        else: MM[n] = mat('Doors_' + n, COL[n], rough=.3 if n == 'gem' else .45 if n == 'gemrim' else .85, metal=.6 if n == 'gemrim' else 0, coat=0)
    return MM[n]
F = Matrix(((-1, 0, 0, 0), (0, 0, 1, 0), (0, 1, 0, 0), (0, 0, 0, 1)))      # (x, y, d) to Blender
def add(part, o, m):
    o.data.materials.clear(); o.data.materials.append(M(m)); OBJ.setdefault(part, []).append(o); return o
def link(me, name='p'): o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o); return o
def bake(cu):
    o = link(cu); dg = bpy.context.evaluated_depsgraph_get(); me = bpy.data.meshes.new_from_object(o.evaluated_get(dg)); bpy.data.objects.remove(o); return me
def slab(part, loops, d0, d1, m, bev=.05, seg=2):
    """A flat shape (first loop) with holes (other loops), from depth d0 to d1, with rounded edges."""
    cu = bpy.data.curves.new('s', 'CURVE'); cu.dimensions = '2D'; cu.fill_mode = 'BOTH'; cu.extrude = max(.001, (d1 - d0) / 2 - bev); cu.bevel_depth = bev; cu.bevel_resolution = seg - 1; cu.offset = -bev
    for L in loops:
        sp = cu.splines.new('POLY'); sp.points.add(len(L) - 1); sp.use_cyclic_u = True
        for p, (x, y) in zip(sp.points, L): p.co = (x, y, 0, 1)
    me = bake(cu); me.transform(F @ Matrix.Translation((0, 0, (d0 + d1) / 2))); return add(part, link(me), m)
def line(part, pts, d, r=.045, m='line', closed=False, smooth=True, taper=False, res=5):
    cu = bpy.data.curves.new('l', 'CURVE'); cu.dimensions = '3D'; cu.bevel_depth = 1; cu.bevel_resolution = 1; cu.resolution_u = res; cu.use_fill_caps = True; n = len(pts)
    sp = cu.splines.new('NURBS' if smooth else 'POLY'); sp.points.add(n - 1); sp.use_cyclic_u = closed
    if smooth: sp.order_u = min(4, n); sp.use_endpoint_u = not closed
    for i, (p, q) in enumerate(zip(sp.points, pts)): p.co = (q[0], q[1], q[2] if len(q) > 2 else d, 1); p.radius = r * (1 - .75 * i / (n - 1) if taper else 1)
    me = bake(cu); [setattr(p, 'use_smooth', True) for p in me.polygons]; me.transform(F); return add(part, link(me), m)
def dome(part, x, y, rx, ry, h, d, m='carve', rot=0, sub=3, rough=0):
    bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=sub, radius=1)
    for v in bm.verts:
        if rough: v.co *= 1 + rough * noise.noise(v.co * 1.6 + V((x, y, d)))
    bmesh.ops.transform(bm, matrix=F @ Matrix.Translation((x, y, d)) @ Matrix.Rotation(math.radians(rot), 4, 'Z') @ Matrix.Diagonal((rx, ry, h, 1)), verts=bm.verts); me = bpy.data.meshes.new('e'); bm.to_mesh(me); [setattr(p, 'use_smooth', True) for p in me.polygons]; return add(part, link(me), m)
def ell(x, y, rx, ry, rot=0, n=28, a0=0, a1=360):
    c, s = math.cos(math.radians(rot)), math.sin(math.radians(rot)); full = a1 - a0 >= 360; k = n if full else n + 1; P = []
    for i in range(k): a = math.radians(a0 + (a1 - a0) * i / n); u, v = math.cos(a) * rx, math.sin(a) * ry; P.append((x + u * c - v * s, y + u * s + v * c))
    return P
def stone(part, c, size, m, rot=0, bev=.16, rough=.10):
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); bmesh.ops.scale(bm, vec=size, verts=bm.verts); bmesh.ops.bevel(bm, geom=list(bm.edges), offset=min(bev, min(size) * .4), segments=2, affect='EDGES', profile=.6)
    bmesh.ops.subdivide_edges(bm, edges=[e for e in bm.edges if e.calc_length() > .5], cuts=2, use_grid_fill=True)
    for v in bm.verts: v.co += V((noise.noise(v.co * 1.7 + V(c)), noise.noise(v.co * 1.7 + V(c) * 2 + V((9, 0, 0))), noise.noise(v.co * 1.7 + V(c) * 3 + V((0, 9, 0))))) * rough
    bmesh.ops.transform(bm, matrix=F @ Matrix.Translation(c) @ Matrix.Rotation(math.radians(rot), 4, 'Z'), verts=bm.verts); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); me = bpy.data.meshes.new('s'); bm.to_mesh(me); return add(part, link(me), m)
def leaf(part, at, ang, l, w, m, tilt=.25, rn=random):
    """One pointed leaf lying on the surface; at = (x, y, d), ang in degrees."""
    a = math.radians(ang); u, s = V((math.cos(a), math.sin(a), 0)), V((-math.sin(a), math.cos(a), 0)); o = V(at); up = V((0, 0, 1)); q = [(0, 0, 0), (.3, .5, .10), (.62, .42, .13), (1, 0, -.02), (.62, -.42, .13), (.3, -.5, .10), (.35, 0, .02), (.66, 0, .04)]
    P = [o + u * (t * l) + s * (k * w) + up * (h * l + tilt * t * l * .5) for t, k, h in q]; me = bpy.data.meshes.new('f'); me.from_pydata(P, [], [(0, 6, 1), (1, 6, 7, 2), (2, 7, 3), (0, 5, 6), (5, 4, 7, 6), (4, 3, 7)]); me.transform(F); return add(part, link(me), m)
def carved_leaf(part, x, y, ang, l, d, w=.42):
    """A leaf in the carving: raised shape, lit outline, one vein."""
    a = math.radians(ang); c, s = math.cos(a), math.sin(a); f = lambda t, k: (x + (t * c - k * s) * l, y + (t * s + k * c) * l); U = [(t, w * math.sin(math.pi * t ** .8) * .5) for t in [i / 7 for i in range(8)]]
    loop = [f(t, k) for t, k in U] + [f(t, -k) for t, k in U[-2:0:-1]]; slab(part, [loop], d - .02, d + .11, 'carve', .035); line(part, loop, d + .04, .026, closed=True, smooth=False); line(part, [f(0, 0), f(.8, 0)], d + .115, .02, smooth=False)

def arch(r, s, n=14, a0=0, a1=90): return [(s * math.cos(math.radians(a0 + (a1 - a0) * i / n)) * r, SPR + math.sin(math.radians(a0 + (a1 - a0) * i / n)) * r) for i in range(n + 1)]
def leafdoor(part, s, bottom=0.0):
    """One plain door: slab, raised border, a lit line inside the border. s = -1 left, 1 right."""
    g = .035; outer = [(s * g, 0), (s * W, 0)] + arch(W, s, 16)[:-1] + [(s * g, TOP)]; slab(part, [outer], -.55, 0, 'slab', .05)
    r = W - .34; e = .22; inner = [(s * e, .36), (s * r, .36)] + arch(r, s, 16)[:-1]; yt = SPR + math.sqrt(r * r - e * e); inner = [p for p in inner if abs(p[0]) >= e or p[1] < 1] + [(s * e, yt)]
    slab(part, [outer, inner], -.02, .16, 'rim', .05); r2 = r - .10; e2 = e + .10; q = [(s * e2, .46), (s * r2, .46)] + [p for p in arch(r2, s, 18) if abs(p[0]) > e2] + [(s * e2, SPR + math.sqrt(r2 * r2 - e2 * e2))]; line(part, q, .015, .02, closed=True, smooth=False)
def seal(part, s, y=4.25, R=.70):
    """Half of the round seal in the middle: Nyx's dragonfly around a gem. Splits when the doors open."""
    a0, a1 = (-90, 90) if s > 0 else (90, 270); h = ell(0, y, R, R, 0, 20, a0, a1); h = [(x + s * .035, v) for x, v in h]; slab(part, [h], .0, .27, 'rim', .05); line(part, ell(0, y, R - .08, R - .08, 0, 18, a0 + 5 * 1, a1 - 5), .275, .03, smooth=False)
    b = [(s * .035, y - .52), (s * .10, y - .28), (s * .13, y), (s * .15, y + .22), (s * .11, y + .36), (s * .035, y + .42)]; slab(part, [b], .25, .36, 'carve', .03)
    for ang, l in ((24, .50), (-16, .44)):
        A = math.radians(ang); P = [(s * (.10 + math.cos(A) * l * t - math.sin(A) * k), y + .10 + math.sin(A) * l * t + math.cos(A) * k) for t, k in [(0, 0), (.4, .085), (.8, .10), (1, .02), (.8, -.06), (.4, -.05)]]; slab(part, [P], .25, .32, 'carve', .02); line(part, P, .31, .018, closed=True, smooth=False)
    G = ell(0, y + .02, .15, .19, 0, 12, a0, a1); G = [(x + s * .03, v) for x, v in G]; slab(part, [G], .3, .43, 'gem', .05)

def mossy(rn=random.Random(4)):
    D = .0
    # ------------------------------------------------ left: a beetle climbing through the vines
    L = 'DoorMossyL'; leafdoor(L, -1); X, Y = -1.83, 3.75
    vine = [(-.55, .55), (-1.2, .95), (-2.35, 1.15), (-2.78, 2.1), (-2.62, 3.2), (-2.78, 4.4), (-2.60, 5.6), (-1.9, 6.35), (-1.05, 6.55), (-.72, 7.1), (-1.0, 7.5), (-1.32, 7.22), (-1.14, 6.98)]
    line(L, vine, .05, .085, 'carve'); line(L, [(x, y, .135) for x, y in vine], 0, .026)
    v2 = [(-.55, 1.35), (-.72, 2.2), (-.62, 2.9), (-.95, 3.1), (-.98, 2.75), (-.80, 2.72)]; line(L, v2, .05, .065, 'carve'); line(L, [(x, y, .115) for x, y in v2], 0, .022)
    for x, y, a, l in ((-2.5, 1.35, 62, .62), (-2.72, 2.45, 38, .5), (-1.55, 1.05, 70, .62), (-2.66, 5.3, 18, .62), (-2.2, 6.15, 118, .62), (-2.35, 5.95, -28, .6), (-1.5, 6.5, 95, .66), (-1.35, 6.5, -62, .55), (-.7, 2.05, 128, .5), (-1.75, 6.42, -75, .5)): carved_leaf(L, x, y, a, l, .03)
    # beetle, seen from above
    for s in (-1, 1):
        for y0, k in ((.62, [(.55, .28), (.80, .50), (.86, .82)]), (.05, [(.66, .02), (.92, -.02), (1.0, -.26)]), (-.42, [(.62, -.22), (.84, -.52), (.80, -.88)])):
            P = [(X + s * .30, Y + y0, .10)] + [(X + s * a, Y + y0 + b, .10 if i < 2 else .05) for i, (a, b) in enumerate(k)]; line(L, P, 0, .075, 'carve', smooth=False); line(L, [(x, y, d + .075) for x, y, d in P], 0, .022, smooth=False)
    dome(L, X, Y - .28, .66, .98, .34, .02); dome(L, X, Y + .70, .56, .42, .33, .02); dome(L, X, Y + 1.13, .30, .27, .26, .03)
    line(L, ell(X, Y - .28, .68, 1.0), .03, .034, closed=True, smooth=False); line(L, ell(X, Y + .70, .58, .44, 0, 28, -22, 202), .04, .034, smooth=False); line(L, [(X, Y + .30, .30), (X, Y + .1, .35), (X, Y - .4, .36), (X, Y - .9, .28), (X, Y - 1.2, .14)], 0, .026)
    line(L, [(X - .52, Y + .33, .20), (X - .2, Y + .28, .33), (X + .2, Y + .28, .33), (X + .52, Y + .33, .20)], 0, .026)
    for s in (-1, 1): line(L, [(X + s * .26, Y + .10, .335), (X + s * .40, Y - .3, .29), (X + s * .26, Y - .85, .25)], 0, .022); line(L, [(X + s * .14, Y + 1.32, .12), (X + s * .34, Y + 1.52, .10), (X + s * .56, Y + 1.50, .08)], 0, .035, 'carve'); dome(L, X + s * .20, Y + 1.22, .075, .075, .08, .25, 'line', sub=2)
    line(L, [(X, Y + 1.18, .26), (X, Y + 1.48, .28), (X, Y + 1.72, .22)], 0, .09, 'carve', taper=False); [line(L, [(X, Y + 1.66, .23), (X + s * .13, Y + 1.84, .19), (X + s * .15, Y + 1.98, .15)], 0, .07, 'carve', taper=True) for s in (-1, 1)]
    # ------------------------------------------------ right: the giant hollow log, and the sun behind it
    R = 'DoorMossyR'; leafdoor(R, 1); sx, sy = 1.72, 4.15
    dome(R, sx, sy, .92, .92, .16, .02); line(R, ell(sx, sy, .95, .95, 0, 30, -8, 188), .05, .036, smooth=False); line(R, ell(sx, sy, .66, .66, 0, 24, 2, 178), .13, .022, smooth=False)
    def clip(x, y, s): return abs(x) > .40 and abs(x) < W - .52 and (y < SPR or math.hypot(x, y - SPR) < W - .52)
    for i, a in enumerate(range(8, 180, 14)):
        A = math.radians(a); lng = i % 2 == 0; c, q = math.cos(A), math.sin(A); r0, r1 = 1.14, 1.14
        while clip(sx + c * (r1 + .1), sy + q * (r1 + .1), 1) and r1 < (3.6 if lng else 2.1) and not math.hypot(sx + c * r1, sy + q * r1 - 4.25) < .85: r1 += .06
        if r1 - r0 < .3: continue
        w = .105 if lng else .07; P = [(sx + c * r0 - q * w, sy + q * r0 + c * w), (sx + c * r0 + q * w, sy + q * r0 - c * w), (sx + c * r1, sy + q * r1)]; slab(R, [P], -.01, .10, 'carve', .02); line(R, P, .05, .024, closed=True, smooth=False)
    top = [(1.05, 3.62), (1.6, 3.58), (2.3, 3.44), (2.86, 3.36)]; bot = [(2.86, 1.92), (2.3, 1.86), (1.6, 1.84), (1.05, 1.80)]; slab(R, [top + bot], 0, .26, 'carve', .10, 3); line(R, top, .10, .036, smooth=False); line(R, bot, .10, .036, smooth=False)
    fx, fy = 1.02, 2.71; slab(R, [ell(fx, fy, .52, .92)], .02, .34, 'carve', .06); slab(R, [ell(fx + .02, fy, .36, .70)], .30, .345, 'deep', .01, 1); line(R, ell(fx, fy, .52, .92), .28, .036, closed=True, smooth=False); line(R, ell(fx + .02, fy, .37, .71), .35, .026, closed=True, smooth=False)
    for y0, y1, a, b in ((3.28, 3.12, 1.62, 2.8), (2.98, 2.9, 1.72, 2.35), (2.70, 2.66, 1.66, 2.8), (2.4, 2.42, 1.75, 2.5), (2.12, 2.18, 1.62, 2.8)): line(R, [(a, y0), ((a + b) / 2, (y0 + y1) / 2 + .05), (b, y1)], .265, .022)
    line(R, ell(2.42, 2.76, .15, .11, 0, 14), .27, .02, closed=True, smooth=False)
    line(R, [(2.2, 3.45, .16), (2.32, 3.8, .2), (2.55, 4.0, .18)], 0, .12, 'carve'); carved_leaf(R, 2.5, 4.0, 35, .42, .12)
    def shroom(part, x, y, k):
        line(part, [(x, y, .05), (x + .02 * k, y + .30 * k, .07), (x, y + .5 * k, .07)], 0, .075 * k, 'carve'); cap = [(x + math.cos(math.radians(a)) * .36 * k, y + .46 * k + math.sin(math.radians(a)) * .30 * k) for a in range(0, 181, 20)]; slab(part, [cap], .02, .20, 'carve', .045); line(part, cap, .14, .024, closed=True, smooth=False); [dome(part, x + u * k, y + v * k, .045 * k, .045 * k, .04, .2, 'line', sub=1) for u, v in ((-.12, .56), (.08, .64), (.16, .53))]
    shroom(R, 2.12, 1.12, .95); shroom(R, 2.62, 1.16, .62); shroom(L, -2.55, .50, .8); shroom(L, -2.0, .50, .55)
    # the path out of the log, across both doors
    pa, pb = [(.62, 2.02), (.56, 1.65), (.95, 1.25), (1.55, .98), (1.2, .72), (.42, .62)], [(1.25, 1.82), (1.05, 1.62), (1.5, 1.32), (2.15, 1.0), (1.9, .66), (1.3, .54)]
    for P in (pa, pb): line(R, P, .03, .05, 'carve'); line(R, [(x, y, .08) for x, y in P], 0, .026)
    for x, h in ((2.45, .5), (2.62, .7), (2.3, .34)): line(R, [(x, .5, .04), (x + .03, .5 + h * .6, .06), (x + .14, .5 + h, .05)], 0, .05, 'carve', taper=True); line(R, [(x, .5, .09), (x + .03, .5 + h * .6, .11), (x + .14, .5 + h, .08)], 0, .02)
    seal(L, -1); seal(R, 1)
    # ------------------------------------------------ frame: big old blocks, moss, a gem in the keystone
    Q = 'DoorMossyFrame'; c = ['st1', 'st2', 'st3', 'st1']
    for s in (-1, 1):
        y = 0
        for k, h in enumerate((1.25, .95, 1.15, .9, .95)): w = 1.75 - .07 * k + rn.uniform(-.08, .08); stone(Q, (s * (W + .06 + w / 2), y + h / 2, .05 + rn.uniform(-.06, .08)), (w, h - .05, 1.75 - .05 * k), c[(k + (s > 0)) % 4], rn.uniform(-1.2, 1.2)); y += h
        stone(Q, (s * (W + 1.0), 5.32, .10), (2.15, .34, 2.0), 'st3', rn.uniform(-1, 1), .1)
        for k, (dx, h, r) in enumerate(((1.4, 1.5, 1.5), (2.7, .8, 1.25))): dome(Q, s * (W + 1.1 + dx), h * .25, r, h, r * .9, -.2 + .3 * k, c[k], sub=3, rough=.35)
    n = 11
    for i in range(n):
        a = 180 * (i + .5) / n; 
        if i == n // 2: continue
        A = math.radians(a); r = W + .06 + .72; t = math.pi * (W + .5) / n; stone(Q, (math.cos(A) * r, SPR + .12 + math.sin(A) * r, .02 + rn.uniform(-.05, .08)), (1.42 + rn.uniform(-.06, .14), t * 1.10, 1.5), c[i % 4], a, .15)
    slab(Q, [[(-.46, SPR + W + .10), (.46, SPR + W + .10), (.80, SPR + W + 1.75), (-.80, SPR + W + 1.75)]], -.75, 1.0, 'st3', .12, 3); gy = SPR + W + .98
    slab(Q, [ell(0, gy, .42, .48)], .95, 1.10, 'gemrim', .05); dome(Q, 0, gy, .29, .35, .17, 1.09, 'gem'); [line(Q, [(math.cos(math.radians(a)) * .50, gy + math.sin(math.radians(a)) * .56), (math.cos(math.radians(a)) * .62, gy + math.sin(math.radians(a)) * .68)], 1.01, .03, smooth=False) for a in range(0, 360, 45)]
    stone(Q, (0, -.06, 1.0), (9.6, .34, 3.0), 'st2', 0, .1, .08); stone(Q, (0, -.22, 2.2), (11.2, .34, 3.2), 'st1', 0, .1, .08); slab(Q, [[(-W, 0), (W, 0)] + arch(W, 1, 16) + arch(W, -1, 16)[::-1]], -1.2, -1.1, 'dark', .01, 1)
    def mossy_blob(x, y, d, r, h, rot=0): dome(Q, x, y, r, h, r * .8, d, rn.choice(['moss', 'moss2', 'moss']), rot + rn.uniform(-8, 8), 2, .5)
    for i in range(30):
        A = math.radians(rn.uniform(28, 152)); 
        if abs(math.degrees(A) - 90) < 11: continue
        r = W + 1.44; mossy_blob(math.cos(A) * r, SPR + .12 + math.sin(A) * r, rn.uniform(-.4, .6), rn.uniform(.28, .55), rn.uniform(.10, .2), math.degrees(A) - 90)
    for s in (-1, 1):
        for i in range(9): mossy_blob(s * (W + rn.uniform(.1, 2.0)), 5.52, rn.uniform(-.3, .95), rn.uniform(.24, .5), rn.uniform(.08, .16))
        for i in range(9): mossy_blob(s * (W + rn.uniform(.0, 3.4)), rn.uniform(.05, .25), rn.uniform(.9, 1.8), rn.uniform(.25, .55), rn.uniform(.12, .26))
        for i in range(5): mossy_blob(s * (W + rn.uniform(1.9, 3.6)), rn.uniform(.9, 1.6), rn.uniform(.2, .6), rn.uniform(.4, .7), rn.uniform(.2, .3))
    mossy_blob(-.35, SPR + W + 1.76, .3, .5, .13); mossy_blob(.4, SPR + W + 1.76, 0, .45, .12)
    def trail(part, pts, r=.05, every=.26, l=(.24, .42)):
        line(part, pts, 0, r, 'vine'); cu = [V(p) for p in pts]; seg = [(b - a).length for a, b in zip(cu, cu[1:])]; tot = sum(seg); t = .1
        while t < tot:
            q = t
            for a, b, g in zip(cu, cu[1:], seg):
                if q <= g: p = a.lerp(b, q / g); break
                q -= g
            an = math.degrees(math.atan2(b.y - a.y, b.x - a.x)); leaf(part, (p.x, p.y, p.z + r * .5), an + rn.choice((-1, 1)) * rn.uniform(35, 80), rn.uniform(*l), rn.uniform(.24, .34), rn.choice(['leaf', 'leaf2', 'leaf']), rn.uniform(.1, .5)); t += every * rn.uniform(.6, 1.3)
    for x, y0, y1, d in ((-4.6, 5.4, 1.9, 1.15), (-4.05, 5.4, 3.5, 1.2), (-5.0, 5.4, 3.0, 1.0), (4.3, 5.4, 2.5, 1.2), (4.9, 5.4, 1.5, 1.05), (3.8, 5.4, 4.0, 1.2)): trail(Q, [(x, y0 + .15, d - .3), (x + .05, y0, d), (x + rn.uniform(-.15, .15), (y0 + y1) / 2, d), (x + rn.uniform(-.2, .2), y1, d - .1)], .04)
    for a, l in ((132, 1.3), (118, .8), (52, 1.0), (66, .7), (146, .9)): A = math.radians(a); x, y = math.cos(A) * (W + .9), SPR + .1 + math.sin(A) * (W + .9); trail(Q, [(x, y + .5, .6), (x, y, .92), (x + .05, y - l * .5, .92), (x - .05, y - l, .85)], .035)
    U = 'DoorMossyVines'       # over the closed doors only
    for P in ([(-3.4, 7.2, .5), (-2.0, 6.5, .42), (-.4, 5.2, .5), (1.2, 5.0, .46), (3.5, 5.0, .5)], [(3.3, 7.4, .5), (2.0, 5.9, .45), (.9, 4.2, .48), (-.2, 2.6, .5), (-1.6, 1.7, .5), (-3.5, 1.7, .5)], [(-3.5, 4.6, .5), (-2.2, 5.2, .5), (-.9, 6.6, .4), (.3, 8.3, .5)], [(3.5, 1.4, .5), (2.2, 1.7, .48), (.7, 1.0, .45), (-.8, .7, .4), (-2.4, 1.0, .45), (-3.5, .6, .5)], [(-1.4, 8.3, .5), (-1.35, 7.0, .4), (-1.5, 6.2, .45), (-1.4, 5.7, .4)], [(1.9, 8.0, .5), (1.95, 6.6, .4), (1.8, 5.6, .45)]): trail(U, P, rn.uniform(.06, .10), .2, (.30, .52))

def smooth(P, k=6, closed=False):
    """A soft curve through the points."""
    n = len(P); out = []
    for i in range(n if closed else n - 1):
        a, b, c, d = (P[(i + j) % n] if closed else P[min(max(i + j, 0), n - 1)] for j in (-1, 0, 1, 2))
        for q in range(k): t = q / k; out.append(tuple(.5 * (2 * b[m] + (c[m] - a[m]) * t + (2 * a[m] - 5 * b[m] + 4 * c[m] - d[m]) * t * t + (3 * b[m] - a[m] - 3 * c[m] + d[m]) * t ** 3) for m in range(len(b))))
    return out if closed else out + [tuple(P[-1])]
def star5(part, x, y, r, d, m, h=.10, rot=90, inner=.45, on=True):
    P = [(x + math.cos(math.radians(rot + a * 36)) * r * (1 if a % 2 == 0 else inner), y + math.sin(math.radians(rot + a * 36)) * r * (1 if a % 2 == 0 else inner)) for a in range(10)]; slab(part, [P], d, d + h, m, min(.035, h * .4))
    return P
def scallop(part, x, y, r, d, m, m2, rot=0, h=.35):
    """A fan shell: nine fat ribs from the hinge at the bottom."""
    for i in range(9):
        a = math.radians(rot + 90 + (i - 4) * 17); l = r * (1 - .035 * abs(i - 4)); c, q = math.cos(a), math.sin(a); line(part, [(x + c * r * .10, y + q * r * .10, d + h * .25), (x + c * l * .55, y + q * l * .55, d + h), (x + c * l * .92, y + q * l * .92, d + h * .62), (x + c * l, y + q * l, d + h * .15)], 0, r * .135, m if i % 2 == 0 else m2)
    a = math.radians(rot); line(part, [(x - math.cos(a) * r * .34, y - math.sin(a) * r * .34, d + h * .2), (x + math.cos(a) * r * .34, y + math.sin(a) * r * .34, d + h * .2)], 0, r * .13, m, smooth=False)

def beach(rn=random.Random(12)):
    """Level 2: Tropical Beach on the left, Glowshroom Caves on the right. Frame of driftwood and rope, a fan shell for a keystone. DoorBeachWeed = the kelp and sand over the closed doors."""
    COL.update({'slab': '#a99a7e', 'rim': '#c9b78f', 'carve': '#d8c8a0', 'deep': '#5f5645', 'line': '#5a4f3c', 'st1': '#c3ab80', 'st2': '#ad9569', 'st3': '#d6c196', 'wood': '#a08c74', 'wood2': '#b7a48b', 'wood3': '#87745f', 'rope': '#d9bd84', 'shell': '#f6dcc6', 'shell2': '#f0a99a', 'starf': '#f0743c', 'coral': '#f2647c', 'coral2': '#ffae55', 'kelp': '#4d7a3a', 'kelp2': '#6b9440', 'sand': '#ecd6a2', 'barn': '#ece7da'})
    # ------------------------------------------------ left: the giant wave, a gull above it
    L = 'DoorBeachL'; leafdoor(L, -1)
    back = [(-2.74, .56), (-2.74, 2.4), (-2.72, 3.9), (-2.52, 5.0), (-2.06, 5.74), (-1.42, 5.98), (-.84, 5.72), (-.54, 5.28), (-.60, 4.98)]; face = [(-.60, 4.98), (-.84, 5.24), (-1.20, 5.24), (-1.52, 4.86), (-1.64, 4.15), (-1.56, 3.2), (-1.22, 2.35), (-.42, 1.70)]
    A, B = smooth(back[1:]), smooth(face); wave = [back[0]] + A + B[1:] + [(-.42, .56)]; slab(L, [wave], -.02, .24, 'carve', .08, 3); line(L, A + B[1:], .16, .040, smooth=False)
    for k, (t0, t1) in enumerate(((.25, .02), (.50, .08), (.75, .20))):      # the water running up inside the wave
        P = [(-2.74 + 1.35 * t0, .72 + k * .05), (-2.74 + 1.24 * t0, 2.3), (-2.72 + 1.06 * t0, 3.8), (-2.48 + .92 * t0, 4.86), (-2.02 + .62 * t0, 5.52 - t0 * .18), (-1.42 + .22 * t0, 5.76 - t0 * .34), (-.92 + .02 * t0, 5.50 - t0 * .2)]; line(L, [(x, y, .25) for x, y in smooth(P)], 0, .024, smooth=False)
    for P in ([(-1.62, .74), (-1.45, 1.35), (-1.1, 1.62), (-.5, 1.22)], [(-1.2, .74), (-.98, 1.05), (-.5, .92)]): line(L, [(x, y, .25) for x, y in smooth(P)], 0, .022, smooth=False)
    for x, y, r in ((-2.56, 5.10, .13), (-2.36, 5.50, .16), (-2.03, 5.84, .18), (-1.62, 6.08, .19), (-1.18, 6.02, .19), (-.80, 5.80, .17), (-.54, 5.48, .15), (-.46, 5.14, .11), (-.66, 4.90, .11)): dome(L, x, y, r, r, .19, .10, 'rim', sub=2)      # foam
    for x, y, r in ((-.38, 5.82, .06), (-.62, 6.10, .05), (-.94, 4.80, .06), (-1.10, 4.55, .045), (-.92, 4.30, .05), (-1.16, 3.92, .045), (-2.02, 6.26, .05)): line(L, ell(x, y, r, r, 0, 10), .04, .022, closed=True, smooth=False)
    gx, gy = -1.22, 6.92        # the gull
    for s in (-1, 1):
        T = smooth([(gx + s * .10, gy + .10), (gx + s * .34, gy + .36), (gx + s * .60, gy + .36), (gx + s * .82, gy + .16)]); U = smooth([(gx + s * .82, gy + .16), (gx + s * .58, gy + .18), (gx + s * .34, gy + .12), (gx + s * .10, gy - .14)]); W_ = T + U[1:]; slab(L, [W_], .0, .13, 'carve', .035); line(L, W_, .09, .026, closed=True, smooth=False); [line(L, [(gx + s * (.34 + .15 * i), gy + .26 - .03 * i, .135), (gx + s * (.39 + .13 * i), gy + .19 - .02 * i, .135)], 0, .016, smooth=False) for i in range(3)]
    dome(L, gx, gy, .13, .25, .17, .03); line(L, ell(gx, gy, .14, .26), .07, .022, closed=True, smooth=False); dome(L, gx, gy + .27, .10, .11, .15, .06); slab(L, [[(gx - .06, gy + .33), (gx + .06, gy + .33), (gx, gy + .53)]], .06, .15, 'gemrim', .02); slab(L, [[(gx - .07, gy - .20), (gx + .07, gy - .20), (gx + .15, gy - .42), (gx - .15, gy - .42)]], .01, .10, 'carve', .02)
    # ------------------------------------------------ right: the glowing mushrooms, stalactites and a bat
    R = 'DoorBeachR'; leafdoor(R, 1)
    def big(x, y0, y1, rx, ry, st, d=.0, spots=()):
        q = [(x - st * 1.35, y0), (x - st * .8, y0 + (y1 - y0) * .4), (x - st * .75, y1), (x + st * .75, y1), (x + st * .8, y0 + (y1 - y0) * .4), (x + st * 1.35, y0)]; slab(R, [q], d, d + .17, 'carve', .05); line(R, smooth(q[:3]), d + .13, .026, smooth=False); line(R, smooth(q[3:]), d + .13, .026, smooth=False); [line(R, [(x + k * st * .4, y0 + .12, d + .175), (x + k * st * .3, y1 - .22, d + .175)], 0, .016, smooth=False) for k in (-1, 1)]
        cap = ell(x, y1, rx, ry, 0, 22, 0, 180); und = [(x - rx * math.cos(math.pi * i / 10), y1 - ry * .22 * math.sin(math.pi * i / 10)) for i in range(1, 10)]; slab(R, [cap + und], d + .06, d + .34, 'carve', .10, 3); line(R, cap + und, d + .25, .036, closed=True, smooth=False)
        line(R, [(x + rx * .93 * math.cos(math.radians(a)), y1 + ry * .10 + ry * .16 * math.sin(math.radians(a)), d + .345) for a in range(180, -1, -15)], 0, .018, smooth=False)
        for u, v, r in spots: line(R, ell(x + u * rx, y1 + v * ry, r * rx, r * rx * .86, 0, 14), d + .345, .022, closed=True, smooth=False); dome(R, x + u * rx, y1 + v * ry, r * rx * .8, r * rx * .68, .07, d + .32, 'rim', sub=2)
    big(1.66, .56, 2.62, 1.06, .96, .24, .04, ((-.46, .42, .13), (.08, .66, .17), (.52, .38, .12), (-.10, .28, .08), (.30, .86 * .28, .07))); big(2.42, .56, 1.20, .40, .36, .09, .02, ((0, .5, .2),)); big(.82, .56, 1.42, .42, .40, .10, .02, ((.1, .5, .2),))
    for a in range(24, 160, 19):     # the light it gives off
        A_ = math.radians(a); c, q = math.cos(A_), math.sin(A_); r0, r1 = 1.12, 1.48 + .16 * ((a // 19) % 2)
        if math.hypot(1.66 + c * r1 * 1.05, 2.62 + q * r1 - 4.25) > 1.02 and a > 40 and 1.66 + c * r1 * 1.05 < 2.76 and a < 140: line(R, [(1.66 + c * r0 * 1.08, 2.66 + q * r0, .05), (1.66 + c * r1 * 1.05, 2.66 + q * r1, .05)], 0, .030, smooth=False)
    for x, l, w in ((.62, 1.05, .17), (1.02, .62, .13), (1.44, .95, .18), (1.92, .60, .15), (2.32, .78, .15)):
        y = SPR + math.sqrt((W - .52) ** 2 - x * x) + .02; P = [(x - w, y - .02), (x - w * .5, y - l * .55), (x, y - l), (x + w * .45, y - l * .5), (x + w, y - (.02 if x < 1.5 else .16 + .10 * (x - 1.5)))]; slab(R, [P], -.02, .15, 'carve', .04); line(R, P, .10, .026, smooth=False); line(R, [(x + w * .05, y - .14, .155), (x - w * .05, y - l * .62, .155)], 0, .015, smooth=False); line(R, ell(x, y - l - .16, .035, .055, 0, 8), .03, .018, closed=True, smooth=False)
    bx, by = 1.62, 5.55        # the bat, wings wide
    for s in (-1, 1):
        T = smooth([(bx + s * .12, by + .16), (bx + s * .40, by + .30), (bx + s * .66, by + .56), (bx + s * 1.0, by + .30)], 5); U = [(bx + s * 1.0, by + .30)] + smooth([(bx + s * 1.0, by + .30), (bx + s * .86, by + .04), (bx + s * .80, by - .20)], 3)[1:] + smooth([(bx + s * .80, by - .20), (bx + s * .62, by - .04), (bx + s * .48, by - .30)], 3)[1:] + smooth([(bx + s * .48, by - .30), (bx + s * .32, by - .12), (bx + s * .12, by - .22)], 3)[1:]
        W_ = T + U[1:]; slab(R, [W_], .0, .13, 'carve', .03); line(R, W_, .09, .028, closed=True, smooth=False); [line(R, [(bx + s * .62, by + .48, .135), (bx + s * x, by + y, .135)], 0, .016, smooth=False) for x, y in ((.79, -.14), (.49, -.22))]
        slab(R, [[(bx + s * .03, by + .34), (bx + s * .17, by + .28), (bx + s * .17, by + .58)]], .06, .18, 'carve', .02); dome(R, bx + s * .065, by + .26, .032, .04, .04, .235, 'line', sub=2)
    dome(R, bx, by - .02, .15, .26, .19, .04); dome(R, bx, by + .24, .15, .14, .18, .07); line(R, ell(bx, by - .02, .16, .27, 0, 18, 150, 390), .10, .022, smooth=False)
    for y in (.72, .92): line(R, [(x, y - .12 + .05 * math.sin(x * 7 + y * 9), .05) for x in [.42 + i * .1 for i in range(24)] if not (1.28 < x < 2.04)], 0, .02, smooth=False) if False else None
    seal(L, -1); seal(R, 1)
    # ------------------------------------------------ frame: washed-up logs tied together with rope
    Q = 'DoorBeachFrame'; C = ['wood', 'wood2', 'wood3', 'wood2']
    def log(P, r, m):
        P = [(x + rn.uniform(-.05, .05), y, d + rn.uniform(-.05, .05)) for x, y, d in P]; line(Q, P, 0, r, m, res=3)
    for s in (-1, 1):
        for k, (dx, d, r, y1) in enumerate(((.34, .30, .40, 6.0), (.98, .05, .46, 6.5), (1.52, .34, .33, 5.5), (.62, -.42, .42, 6.3), (1.30, -.45, .38, 5.9))): x = s * (W + .08 + dx); log([(x + s * .10, -.4, d), (x, 1.6, d), (x + s * .04, 3.6, d), (x - s * .05, y1, d)], r, C[(k + (s > 0)) % 4]); dome(Q, x - s * .05, y1, r * .86, .07, r * .86, d, 'wood2' if C[(k + (s > 0)) % 4] != 'wood2' else 'wood', sub=2)
        for y in (1.15, 4.75):       # rope round the posts
            for j in range(4): line(Q, [(s * (W + .10), y + j * .15, .55), (s * (W + .42), y + .03 + j * .15, .80), (s * (W + 1.05), y + .02 + j * .15, .62), (s * (W + 1.62), y + .03 + j * .15, .76), (s * (W + 2.02), y + j * .15, .25), (s * (W + 1.9), y + j * .15, -.5)], 0, .085, 'rope', res=3)
            line(Q, [(s * (W + 1.0), y + .5, .72), (s * (W + 1.12), y + .1, .86), (s * (W + .95), y - .45, .80), (s * (W + 1.05), y - .8, .72)], 0, .065, 'rope')
        x0 = s * (W + 1.45); [line(Q, [(x0, 5.2 + k * .15, -.1), (x0 + s * .55, 5.8 + k * .5, 0), (x0 + s * (1.15 - k * .5), 6.2 + k * .75, .1)], 0, .15 - .03 * k, 'wood3', taper=True) for k in range(2)]      # broken branches
    for k, (dr, d, r) in enumerate(((.30, .32, .36), (.88, .12, .44), (.55, -.45, .40), (1.32, .30, .28))):       # the arch, bent logs
        for s in (-1, 1): a0, a1 = (6, 100) if s > 0 else (174, 86); log([(math.cos(math.radians(a0 + (a1 - a0) * i / 8)) * (W + dr), SPR + .02 + math.sin(math.radians(a0 + (a1 - a0) * i / 8)) * (W + dr), d + .10 * (s > 0)) for i in range(9)], r, C[(k + (s > 0) * 2) % 4])
    for a in (38, 66, 114, 142):
        A_ = math.radians(a); c, q = math.cos(A_), math.sin(A_)
        for j in range(4): u = (j - 1.5) * .15; ox, oy = -q * u, c * u; line(Q, [(c * (W + e) + ox, SPR + .12 + q * (W + e) + oy, d) for e, d in ((-.08, .2), (.0, .60), (.35, .78), (.88, .66), (1.32, .68), (1.68, .2), (1.6, -.4))], 0, .08, 'rope', res=3)
    gy = SPR + W + .94; scallop(Q, 0, gy - .72, 1.62, .55, 'shell', 'shell2', 0, .42); slab(Q, [ell(0, gy, .43, .48)], .95, 1.24, 'gemrim', .05); dome(Q, 0, gy, .30, .35, .17, 1.23, 'gem')
    [line(Q, [(math.cos(math.radians(a)) * .52, gy + math.sin(math.radians(a)) * .56), (math.cos(math.radians(a)) * .66, gy + math.sin(math.radians(a)) * .72)], 1.10, .035, smooth=False) for a in range(-30, 211, 40)]
    stone(Q, (0, -.06, 1.0), (9.8, .34, 3.0), 'st2', 0, .1, .08); stone(Q, (0, -.22, 2.2), (11.4, .34, 3.2), 'st1', 0, .1, .08); slab(Q, [[(-W - .45, 0), (W + .45, 0)] + arch(W + .45, 1, 16) + arch(W + .45, -1, 16)[::-1]], -1.2, -1.1, 'dark', .01, 1)
    for s in (-1, 1):        # rocks, sand, coral, shells and stars at the foot
        for k, (dx, h, r) in enumerate(((2.5, 1.5, 1.45), (4.0, .85, 1.35), (3.1, .6, 1.0))): dome(Q, s * (W + dx), h * .2, r, h, r * .9, (-.3, .1, 1.3)[k], ('st1', 'st2', 'st3')[k], sub=3, rough=.35)
        for i in range(7): dome(Q, s * (W + rn.uniform(-.2, 3.6)), .0, rn.uniform(.7, 1.3), rn.uniform(.12, .3), rn.uniform(.6, 1.0), rn.uniform(.9, 2.3), 'sand', sub=2, rough=.12)
        for i in range(9): y = rn.uniform(.5, 4.4); x = s * (W + rn.uniform(.2, 1.7)); dome(Q, x, y, rn.uniform(.06, .12), rn.uniform(.06, .12), .10, .72 if abs(x) < W + 1.3 else .66, 'barn', sub=1)
        cx = s * (W + 2.25)
        for i in range(7): a = math.radians(90 + (i - 3) * 19); h = rn.uniform(.8, 1.4); line(Q, [(cx, .1, 1.55), (cx + math.cos(a) * h * .5, .1 + math.sin(a) * h * .6, 1.6 + rn.uniform(-.1, .2)), (cx + math.cos(a) * h * .8, .1 + math.sin(a) * h, 1.6)], 0, .10, 'coral' if s < 0 else 'coral2'); dome(Q, cx + math.cos(a) * h * .8, .1 + math.sin(a) * h, .12, .12, .12, 1.6, 'coral' if s < 0 else 'coral2', sub=2)
    star5(Q, -(W + .95), 3.15, .52, .50, 'starf', .16, 100); star5(Q, W + 1.0, 2.75, .40, .50, 'starf', .16, 75); star5(Q, W + .55, 6.75, .36, .66, 'coral2', .14, 60); scallop(Q, W + 1.2, 3.9, .42, .52, 'shell', 'shell2', 14, .2); scallop(Q, -(W + 3.1), .42, .5, 1.75, 'shell2', 'shell', 20, .25); scallop(Q, -(W + .6), 6.65, .36, .62, 'shell', 'shell2', 30, .2)
    U = 'DoorBeachWeed'       # over the closed doors only
    def kelp(P, w=.17):
        P = smooth(P, 4); vs, fs = [], []; n = len(P)
        for i, (x, y, d) in enumerate(P):
            a, b = P[max(0, i - 1)], P[min(n - 1, i + 1)]; tx, ty = b[0] - a[0], b[1] - a[1]; g = math.hypot(tx, ty) or 1; k = w * (1 - .7 * i / n) * (1 + .22 * (i % 2)); vs += [(x - ty / g * k, y + tx / g * k, d + .03 * math.sin(i * 1.3)), (x, y, d + .05), (x + ty / g * k, y - tx / g * k, d - .03 * math.sin(i * 1.3))]
        for i in range(n - 1): a = i * 3; fs += [(a, a + 1, a + 4, a + 3), (a + 1, a + 2, a + 5, a + 4)]
        me = bpy.data.meshes.new('k'); me.from_pydata(vs, [], fs); me.transform(F); add(U, link(me), rn.choice(['kelp', 'kelp2', 'kelp']))
    for i in range(17): x = -3.05 + i * .38 + rn.uniform(-.1, .1); y = SPR + math.sqrt(max(.2, 3.45 ** 2 - x * x)); l = rn.uniform(1.2, 4.2) * (1 if abs(x) > .5 else .8); d = rn.uniform(.52, .64); kelp([(x, y, d), (x + rn.uniform(-.2, .2), y - l * .3, d + .06), (x + rn.uniform(-.28, .28), y - l * .65, d), (x + rn.uniform(-.35, .35), y - l, d)], rn.uniform(.12, .19))
    for P in ([(-3.5, 5.3, .6), (-1.9, 4.2, .56), (0, 3.7, .62), (1.9, 4.3, .56), (3.5, 5.1, .6)], [(3.5, 3.3, .6), (1.8, 2.2, .56), (.1, 2.1, .6), (-1.7, 1.5, .56), (-3.5, 2.2, .6)]): line(U, smooth(P), 0, .075, 'rope', smooth=False); [kelp([(x, y, .66), (x + rn.uniform(-.1, .1), y - .4, .68), (x + rn.uniform(-.2, .2), y - rn.uniform(.7, 1.2), .64)], .11) for x, y, d in smooth(P)[2::3]]
    for x, rx, h in ((-2.3, 1.5, .95), (-.6, 1.6, .60), (1.2, 1.5, .75), (2.6, 1.2, 1.15)): dome(U, x, -.05, rx, h, .75, .45, 'sand', sub=3, rough=.10)
    star5(U, -1.5, .85, .30, .98, 'starf', .12, 80); scallop(U, 1.45, .55, .34, 1.02, 'shell', 'shell2', -12, .18)

def owl(rn=random.Random(8)):
    """The giant doors behind the Great Owl's nest: her face and wings across both, held shut by Earth's Heartglow. Build at this size and scale by 2.2 in the game."""
    COL.update({'bark': '#6b4a33', 'bark2': '#7d5a3f', 'bark3': '#5a3d2b', 'shroom': '#5ff0e0', 'stem': '#e6dcc4', 'eye': '#6b5a2a'}); LIT['eye'] = ('#ffe9a0', '#ffc545', 2.6)
    for s in (-1, 1):
        L = 'DoorOwl' + ('L' if s < 0 else 'R'); leafdoor(L, s); X = lambda P: [(s * x, y) for x, y in P]; half = lambda cx, cy, rx, ry, a0=-90, a1=90, n=16, g=.05: [(max(g, x), y) for x, y in ell(cx, cy, rx, ry, 0, n, a0, a1)]
        def feather(x, y, a, l, w, d, h=.10, veins=2):
            A = math.radians(a); c, q = math.cos(A), math.sin(A); f = lambda t, k: (s * (x + (t * c - k * q) * l), y + (t * q + k * c) * l); U = [(0, .30), (.25, .46), (.6, .5), (.85, .36), (1, 0)]
            lp = [f(t, k * w) for t, k in U] + [f(t, -k * w) for t, k in U[-2::-1]]; slab(L, [lp], d - .03, d + h, 'carve', .035); line(L, lp, d + h * .45, .022, closed=True, smooth=False); line(L, [f(.06, 0), f(.86, 0)], d + h + .005, .017, smooth=False)
        arm = [(.95, 4.55), (1.55, 5.05), (2.15, 5.55), (2.55, 6.05)]
        def at(t): i = min(2, int(t * 3)); f = t * 3 - i; return tuple(arm[i][k] + (arm[i + 1][k] - arm[i][k]) * f for k in (0, 1))
        for i in range(7): t = 1 - i / 6.6; x, y = at(max(0, t)); feather(x - .02, y + .1, -88 - i * 1.6, 3.75 - i * .30, .135 + .012 * i, .02 + .012 * i, .08)           # long flight feathers
        for i in range(6): t = 1 - i / 5.6; x, y = at(max(0, t)); feather(x, y + .12, -84 - i * 3, 1.75 - i * .10, .24, .13 + .01 * i, .09)
        for i in range(6): t = 1 - i / 5.4; x, y = at(max(0, t)); feather(x, y + .16, -80 - i * 4, .88, .46, .24 + .008 * i, .09)
        line(L, [(s * x, y + .16, .36) for x, y in arm], 0, .13, 'carve'); line(L, [(s * x, y + .19, .49) for x, y in arm], 0, .026)
        B = [(.05, 1.92)] + half(0, 3.42, 1.0, 1.55) + [(.05, 4.97)]; slab(L, [X(B)], .02, .40, 'carve', .12, 3); line(L, X(half(0, 3.42, 1.0, 1.55, -84, 60, 18)), .22, .034, smooth=False)
        for r in range(6):       # belly feathers
            y = 4.10 - r * .37; n = 3 if r < 4 else 2
            for k in range(n):
                x = .16 + k * .30 + (.15 if r % 2 else 0)
                if x > .92 * math.sqrt(max(0, 1 - ((y - 3.42) / 1.55) ** 2)) - .08: continue
                line(L, X([(max(.05, x - .15), y + .10), (x - .09 if x > .2 else .07, y - .04), (x, y - .11), (x + .09, y - .04), (x + .15, y + .10)]), .425, .021)
        hd = [(.05, 4.72), (.55, 4.80), (1.02, 5.10), (1.22, 5.62), (1.14, 6.15), (1.38, 7.10), (.86, 6.66), (.45, 6.50), (.05, 6.42)]; slab(L, [X(hd)], .30, .62, 'rim', .10, 3); line(L, X(hd[1:]), .50, .036, smooth=False)
        slab(L, [X(ell(.60, 5.66, .50, .56, 0, 22))], .55, .72, 'carve', .06); line(L, X(ell(.60, 5.66, .50, .56, 0, 22)), .66, .028, closed=True, smooth=False)
        for a in range(-160, 170, 30): A = math.radians(a); line(L, X([(.60 + math.cos(A) * .34, 5.66 + math.sin(A) * .38), (.60 + math.cos(A) * .44, 5.66 + math.sin(A) * .49)]), .725, .014, smooth=False)
        dome(L, s * .58, 5.68, .27, .29, .14, .70, 'eye'); dome(L, s * .56, 5.68, .11, .15, .06, .82, 'dark', sub=2); slab(L, [X([(.10, 5.98), (.55, 6.16), (1.10, 6.34), (1.04, 6.16), (.60, 5.99), (.16, 5.82)])], .66, .86, 'rim', .04); line(L, X([(.10, 5.96), (.55, 6.12), (1.10, 6.30)]), .87, .022, smooth=False)
        slab(L, [X([(.04, 5.62), (.17, 5.48), (.15, 5.25), (.04, 4.98)])], .60, .90, 'gemrim', .05)
        # talons round Earth's Heartglow
        gy = 1.30; slab(L, [X([(.04, gy - .62)] + half(0, gy, .50, .60, -88, 88, 16, .04) + [(.04, gy + .60)])], .10, .52, 'gem', .10, 3); slab(L, [X(half(0, gy, .62, .72, -87, 87, 18, .04)) + X(half(0, gy, .50, .60, -87, 87, 18, .04))[::-1]], .06, .34, 'gemrim', .04)
        for a, l in ((62, .5), (28, .5), (-8, .46)): A = math.radians(a); x0, y0 = math.cos(A) * .74, gy + math.sin(A) * .86; line(L, [(s * (x0 + .12), y0 + .24, .30), (s * x0, y0, .55), (s * (x0 - .20), y0 - .16, .62), (s * (x0 - .32), y0 - .30, .52)], 0, .085, 'carve', taper=True)
        for a in range(-80, 90, 20): A = math.radians(a); r1 = 1.15 if a % 40 else 1.45; line(L, X([(math.cos(A) * .78, gy + math.sin(A) * .84), (math.cos(A) * r1, gy + math.sin(A) * min(r1, 1.0))]), .03, .024, smooth=False) if a < 40 else None
        for x, y, r in ((.62, 7.45, .13), (1.42, 7.38, .08), (1.72, 6.75, .11), (2.05, 7.0, .06), (2.45, 6.55, .07), (.95, 7.9, .07), (.30, 7.85, .05)):       # stars
            st = [(x + math.cos(math.radians(90 + a * 45)) * (r * 1.5 if a % 2 == 0 else r * .5), y + math.sin(math.radians(90 + a * 45)) * (r * 1.5 if a % 2 == 0 else r * .5)) for a in range(8)]; slab(L, [X(st)], -.01, .10, 'carve', .015); line(L, X(st), .06, .016, closed=True, smooth=False)
        for x, y, a, l in ((2.55, .75, 118, .62), (2.25, .68, 96, .5), (2.65, 1.25, 140, .5), (1.9, .62, 80, .4)): ang = math.radians(a); carved_leaf(L, s * x, y, a if s > 0 else 180 - a, l, .03)
    # frame: the tree itself, roots wound round each other
    Q = 'DoorOwlFrame'; C = ['bark', 'bark2', 'bark3']
    for k in range(13):
        ph, r0, R0 = k * .966, W + .98, .30 - .03 * (k % 3); P = []; n = 44
        for i in range(n + 1):
            u = -1 + 2 * i / n; b = abs(u); tw = u * 8.5 + ph * 2; amp = .62 if k < 9 else .40; r = r0 + math.cos(tw) * amp; d = math.sin(tw) * amp + .05
            if b > .60: t = (b - .60) / .40; e = max(0, t - .66) / .34; x, y = r + e * e * (1.4 + 1.6 * (k % 4) / 3), SPR * (1 - t) - 1.0 * e * e; P.append((math.copysign(x, u), y, d + e * e * (1.9 * math.sin(k * 2.4))))
            else: a = math.pi / 2 * (1 - u / .60); P.append((math.cos(a) * r, SPR + math.sin(a) * r, d))
        line(Q, P, 0, R0, C[k % 3], res=2)
    for s in (-1, 1):
        for k in range(4): a = math.radians(90 - s * (8 + k * 17)); r = W + 1.25; x, y = math.cos(a) * r, SPR + math.sin(a) * r; l = 2.2 - k * .3; ux, uy = math.cos(a - s * .25), math.sin(a - s * .25); line(Q, [(x - ux * .5, y - uy * .5, 0), (x + ux * l * .45, y + uy * l * .45, .15), (x + ux * l * .75 + s * .25, y + uy * l + .1, .1), (x + ux * l + s * .1, y + uy * l * 1.35, .2)], 0, .20, C[k % 3], taper=True, res=4)
        for k in range(5): x, y, d = s * (W + rn.uniform(.7, 1.35)), (.5, 1.1, 1.9, 2.9, 4.0)[k] + rn.uniform(-.2, .2), .80; h = rn.uniform(.25, .5); line(Q, [(x, y - .1, d), (x + .03, y + h, d + .12)], 0, .055, 'stem', smooth=False); dome(Q, x + .03, y + h, .24, .13, .24, d + .12, 'shroom', sub=2)
    for i in range(46):
        a = math.radians(rn.uniform(8, 172)); r = W + rn.uniform(1.0, 1.75); dome(Q, math.cos(a) * r, SPR + math.sin(a) * r, rn.uniform(.25, .55), rn.uniform(.10, .18), rn.uniform(.25, .4), rn.uniform(-.2, .8), rn.choice(['moss', 'moss2']), math.degrees(a) - 90, 2, .5)
    for i in range(120): a = math.radians(rn.uniform(10, 170)); r = W + rn.uniform(1.3, 2.3); leaf(Q, (math.cos(a) * r, SPR + math.sin(a) * r, rn.uniform(-.3, .9)), rn.uniform(0, 360), rn.uniform(.3, .55), .34, rn.choice(['leaf', 'leaf2', 'moss2']), rn.uniform(.1, .6))
    slab(Q, [[(-W - .8, -.3), (W + .8, -.3)] + arch(W + .8, 1, 16) + arch(W + .8, -1, 16)[::-1]], -.95, -.85, 'dark', .01, 1)

def finish():
    """Joins each part, with the door hinges as origins."""
    out = {}
    for n, L in OBJ.items():
        bpy.ops.object.select_all(action='DESELECT'); [o.select_set(True) for o in L]; bpy.context.view_layer.objects.active = L[0]; bpy.ops.object.join(); o = L[0]; o.name = n
        h = F @ V((-W, 0, 0)) if n.endswith('L') else F @ V((W, 0, 0)) if n.endswith('R') else V((0, 0, 0)); o.data.transform(Matrix.Translation(-h)); o.location = h; o.data.calc_loop_triangles(); print(n, len(o.data.loop_triangles)); out[n] = o
    return out
if __name__ == '__main__':
    out = sys.argv[1]; reset(); {'owl': owl, 'beach': beach}.get(sys.argv[2] if len(sys.argv) > 2 else '', mossy)(); P = finish(); json.dump({'colours': {'Doors_' + k: v for k, v in COL.items()}, 'lit': {'Doors_' + k: {'colour': v[0], 'glow': v[1], 'strength': v[2]} for k, v in LIT.items()}}, open(out + '/Doors_Materials.json', 'w'), indent=1)
    for n, o in P.items(): bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); o.location = (0, 0, 0); bpy.ops.export_scene.fbx(filepath=f'{out}/{n}.fbx', use_selection=True, object_types={'MESH'}, axis_forward='-Z', axis_up='Y', apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True)
