# THE SAVE HAVEN (P named it, Dec 31, 2026, 9:10 am), the safe house (step 2 of claude/safe-houses-and-scope.md). PICTURE FOR P FIRST, NOT IN THE GAME.   Unity metres, y up, floor at y 0, door to -z.
#   HouseOut   the house from outside (door 1.5 x 2.3 m)   HouseDoor  the curtain of light   HouseIn   the room without front wall and roof
import sys, os, math, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import props_wave as W, props_tunnel as U
from props_wave import M
from props_tunnel import beam, quad, tri, bulb
from mathutils import Vector as V
T = math.tau; R = 3.0; H = 2.7
COL = {'wall': '#f0dcae', 'wood': '#8a5a34', 'wood2': '#6d4327', 'stone': '#8f9a9c', 'stone2': '#74808a', 'leaf': '#3f9a4d', 'leaf2': '#2f8045', 'leaf3': '#63b556', 'leaf4': '#256b3c', 'win': ('#ffd977', 1.0), 'light': ('#ffe9a0', 1.0), 'orange': '#f08a2c', 'floor': '#b97f4b', 'floor2': '#a66f3f', 'rug': '#5a3fb0', 'rug2': '#3f6fd0', 'sheet': '#f7f1e2', 'cover': '#4a35a0', 'cover2': '#f08a2c', 'cush': '#8a4fd8', 'cush2': '#f3a03a', 'sky': ('#9fd8ff', .9), 'hill': ('#6cbf6a', .6), 'shell': '#f7b7a6', 'bott': '#5cc7c0', 'book': '#c7473f', 'book2': '#3d74c4', 'dark': '#3a2a3c', 'grass': '#57a653'}
def use(): W.PRE = 'House_'; W.COL.clear(); W.COL.update({k: v if isinstance(v, tuple) else (v, 0) for k, v in COL.items()})
P_ = lambda a, r, y: V((math.sin(a) * r, y, -math.cos(a) * r))          # a = 0 is the door
def wallring(b, a0, a1, n, r, y0, y1, c, inside=False):
    for k in range(n): a, e = a0 + (a1 - a0) * k / n, a0 + (a1 - a0) * (k + 1) / n; q = [P_(a, r, y0), P_(a, r, y1), P_(e, r, y1), P_(e, r, y0)]; quad(b, q if not inside else q[::-1], c)
def stones(b, a0, a1, r, n, seed=2):
    d = random.Random(seed)
    for k in range(n): a = a0 + (a1 - a0) * (k + .5) / n; p = P_(a, r + .02, .26); b.lump(tuple(p), (.40, .30 + d.uniform(-.03, .06), .40), 'stone' if k % 3 else 'stone2', 2, .06)
def leaf(b, a, r0, y0, r1, y1, w, c, up=0):
    """One big roof leaf: pointed at its lower end, bent over the edge, a rib in the middle."""
    n = 8; s = V((math.cos(a), 0, math.sin(a))); L_, R_, C_ = [], [], []
    for k in range(n + 1):
        t = k / n; r, y = r0 + (r1 - r0) * t, y0 + (y1 - y0) * t; m = P_(a, r, y) + V((0, up + .20 * math.sin(math.pi * t * .8), 0)); ww = w * (.62 + .38 * math.sin(min(1, t / .55) * math.pi / 2)) * (1 if t < .55 else math.cos((t - .55) / .45 * math.pi / 2) ** .7 + .001); C_.append(m + V((0, .06, 0))); L_.append(m - s * ww - V((0, .05, 0))); R_.append(m + s * ww - V((0, .05, 0)))
    for k in range(n): quad(b, [C_[k], C_[k + 1], L_[k + 1], L_[k]][::-1], c); quad(b, [C_[k], C_[k + 1], R_[k + 1], R_[k]], c)
    beam(b, [C_[4] + V((0, .015, 0)), C_[6] + V((0, .015, 0)), C_[7] + V((0, .012, 0))], [(0, 1, 0)] * 3, .055, .035, 'leaf4')
def tier(b, r0, y0, r1, y1, m, c, under, turn=0.0, bulge=.42):
    """One layer of the roof: m rounded leaves grown together, smooth on top, a thick soft edge."""
    N = m * 8
    def e(u): return .80 + .20 * abs(math.sin(math.pi * (u * m + turn))) ** .55
    def f(u, v, d=0.0): k = e(u) * v; r = r0 + (r1 - r0) * k; y = y0 + (y1 - y0) * k + bulge * math.sin(math.pi * min(1, k * .92)) * (r1 - r0) / 1.8; a = T * u; return (math.sin(a) * (r - d * .4), y - d, -math.cos(a) * (r - d * .4))
    b.grid(lambda u, v: f(u, v), N, 7, lambda *a: c, wrap=True); b.grid(lambda u, v: f(u, 1, .13 * v), N, 1, lambda *a: c, wrap=True); b.grid(lambda u, v: f(u, 1 - .55 * v, .13), N, 2, lambda *a: under, wrap=True)
def roof(b):
    tier(b, 1.7, 3.62, 3.95, 2.42, 12, 'leaf2', 'leaf4'); tier(b, .95, 4.42, 3.02, 3.22, 9, 'leaf', 'leaf4', .25); tier(b, .02, 5.12, 1.95, 4.10, 7, 'leaf3', 'leaf2', .5, .34)
    n = 40; [tri(b, [P_(T * (k + 1) / n, 3.3, 2.68), P_(T * k / n, 3.3, 2.68), (0, 2.8, 0)], 'wood2') for k in range(n)]
    beam(b, [(0, 5.0, 0), (.03, 5.6, 0), (.16, 5.95, 0), (.42, 6.12, 0)], [(0, 0, 1)] * 4, .17, .17, 'wood2')
def frame(b, a, y, r, w=.14, n=20, rr=None):
    c = P_(a, rr or R + .05, y); s = V((math.cos(a), 0, math.sin(a))); P = [c + s * math.cos(T * k / n) * r + V((0, math.sin(T * k / n) * r, 0)) for k in range(n)]; beam(b, P, [p - c for p in P], w, w, 'wood', True); return c, s
def window(b, a, y, r, inside=False):
    rr = R + .05 if not inside else R - .10; c, s = frame(b, a, y, r, .15, rr=rr); o = P_(a, 1, 0) * (1 if not inside else -1); n = 20; f = lambda k, q, d: c + o * d + s * math.cos(T * k / n) * q + V((0, math.sin(T * k / n) * q, 0))
    for k in range(n): t = [c + o * .03, f(k, r, .03), f(k + 1, r, .03)]; tri(b, t if not inside else t[::-1], 'win' if not inside else 'sky')
    if inside:
        for k in range(10, 20): tri(b, [c + o * .035 + V((0, -r * .1, 0)), f(k + 1, r * .97, .035), f(k, r * .97, .035)], 'hill')
    for d in (s * r, V((0, r, 0))): beam(b, [c - d + o * .05, c + d + o * .05], [o] * 2, .07, .07, 'wood')
def doorway(b, r=R):
    P = [V((-.86, 0, -r - .12)), V((-.86, 1.45, -r - .12))] + [V((math.cos(math.pi * (1 - k / 10)) * .86, 1.45 + math.sin(math.pi * k / 10) * .86, -r - .12)) for k in range(1, 10)] + [V((.86, 1.45, -r - .12)), V((.86, 0, -r - .12))]; beam(b, P, [V((p.x, max(0, p.y - 1.45) + .001, 0)) for p in P], .42, .20, 'wood'); return P
def mark(b, c, k, col='orange'):          # Nyx's dragonfly, flat, looks to -z
    c = V(c)
    for s in (-1, 1):
        for x, y, w, h in ((.30, .10, .30, .085), (.25, -.08, .24, .07)): n = 12; m = c + V((s * x, y, 0)) * k; [tri(b, [m, m + V((math.cos(T * (i + 1) / n) * w * k, math.sin(T * (i + 1) / n) * h * k, 0)), m + V((math.cos(T * i / n) * w * k, math.sin(T * i / n) * h * k, 0))], col) for i in range(n)]
    beam(b, [c + V((0, .20, -.01)) * k, c + V((0, -.42, -.01)) * k], [(0, 0, 1)] * 2, .075 * k, .04 * k, col); bulb(b, c + V((0, .24, -.01)) * k, .07 * k, col)
def houseout(b):
    g = .30; wallring(b, g, T - g, 36, R, 0, H, 'wall'); quad(b, [(-.9, 2.25, -R + .06), (-.9, H, -R + .06), (.9, H, -R + .06), (.9, 2.25, -R + .06)], 'wall'); stones(b, g + .04, T - g - .04, R, 22)
    for a in (1.12, 1.95, T - 1.95, T - 1.12): beam(b, [P_(a, R + .03, .2), P_(a, R + .03, H)], [P_(a, 1, 0)] * 2, .24, .16, 'wood')
    doorway(b); [window(b, a, 1.55, .46) for a in (.72, T - .72, 1.52, T - 1.52)]; roof(b)
    beam(b, [(1.55, 3.6, .9), (1.55, 5.35, .9)], [(0, 0, -1)] * 2, .62, .62, 'stone'); beam(b, [(1.55, 5.35, .9), (1.55, 5.52, .9)], [(0, 0, -1)] * 2, .80, .80, 'stone2')
    b.lump((0, 2.92, -3.98), (.62, .50, .09), 'wood', 3, 0); b.lump((0, 2.92, -4.03), (.52, .41, .08), 'dark', 3, 0); mark(b, (0, 2.96, -4.13), .72)
    for k, (x, z, s) in enumerate(((0, -3.75, .62), (.25, -4.75, .55), (-.15, -5.75, .60))): b.lump((x, .02, z), (s, .10, s * .72), 'stone' if k % 2 else 'stone2', 2, .05)
def door(b): n = 12; P = [V((-.78, 0, -R - .02)), V((-.78, 1.45, -R - .02))] + [V((math.cos(math.pi * (1 - k / n)) * .78, 1.45 + math.sin(math.pi * k / n) * .78, -R - .02)) for k in range(1, n)] + [V((.78, 1.45, -R - .02)), V((.78, 0, -R - .02))]; [tri(b, [(0, .9, -R - .02), P[i], P[(i + 1) % len(P)]], 'light') for i in range(len(P))]
def disc(b, c, r, col, r0=0, n=32, y=0):
    for k in range(n): f = lambda a, q: (c[0] + math.cos(a) * q, y, c[1] + math.sin(a) * q); quad(b, [f(T * k / n, r0), f(T * (k + 1) / n, r0), f(T * (k + 1) / n, r), f(T * k / n, r)], col)
def housein(b):
    a0, a1 = 1.45, T - 1.45; wallring(b, a0, a1, 28, R, 0, H, 'wall', True); wallring(b, a0, a1, 28, R + .22, -.2, H, 'wood2'); n = 28
    for k in range(n): a, e = a0 + (a1 - a0) * k / n, a0 + (a1 - a0) * (k + 1) / n; quad(b, [P_(a, R, H), P_(a, R + .22, H), P_(e, R + .22, H), P_(e, R, H)], 'wood')
    for a, q in ((a0, 1), (a1, -1)): beam(b, [P_(a, R + .11, -.2), P_(a, R + .11, H + .04)], [P_(a, 1, 0)] * 2, .2, .3, 'wood')
    N = 60
    for k in range(N):          # boards, cut to the round floor
        z0, z1 = -R + R * 2 * k / N, -R + R * 2 * (k + 1) / N; f = lambda z: math.sqrt(max(0, R * R - z * z)); quad(b, [(-f(z0), 0, z0), (-f(z1), 0, z1), (f(z1), 0, z1), (f(z0), 0, z0)], 'floor' if (k // 5) % 2 else 'floor2')
    n = 48; [quad(b, [P_(T * k / n, R + .22, -.2), P_(T * k / n, R + .22, 0), P_(T * (k + 1) / n, R + .22, 0), P_(T * (k + 1) / n, R + .22, -.2)], 'wood') for k in range(n)]; [quad(b, [P_(T * k / n, R - .02, .004), P_(T * (k + 1) / n, R - .02, .004), P_(T * (k + 1) / n, R + .22, .004), P_(T * k / n, R + .22, .004)], 'wood') for k in range(n)]
    disc(b, (0, -.55), 1.25, 'orange', 0, y=.012); disc(b, (0, -.55), 1.15, 'rug', 0, y=.018); disc(b, (0, -.55), .78, 'orange', .70, y=.024)
    # bed, along the left wall
    B = V((-1.62, 0, .55)); beam(b, [B + V((0, .24, -1.05)), B + V((0, .24, 1.05))], [(0, 1, 0)] * 2, 1.12, .26, 'wood'); b.lump(tuple(B + V((0, .44, 0))), (.56, .20, 1.04), 'sheet', 2, 0); b.lump(tuple(B + V((0, .49, -.30))), (.61, .22, .80), 'cover', 2, 0); beam(b, [B + V((-.60, .52, .36)), B + V((0, .70, .40)), B + V((.60, .52, .36))], [(-.3, 1, 0), (0, 1, 0), (.3, 1, 0)], .16, .06, 'cover2'); b.lump(tuple(B + V((0, .66, .78))), (.40, .13, .23), 'sheet', 2, 0)
    for z, h in ((1.10, 1.05), (-1.10, .62)): beam(b, [B + V((-.62, 0, z)), B + V((-.62, h, z))], [(0, 0, 1)] * 2, .13, .13, 'wood2'); beam(b, [B + V((.62, 0, z)), B + V((.62, h, z))], [(0, 0, 1)] * 2, .13, .13, 'wood2'); beam(b, [B + V((-.62, h - .22, z)), B + V((.62, h - .22, z))], [(0, 1, 0)] * 2, .10, .38, 'wood')
    window(b, math.pi, 1.62, .56, True)
    # shelf for things found, under the window
    for y in (.42, .92): beam(b, [(-.62, y, 2.62), (.62, y, 2.62)], [(0, 1, 0)] * 2, .36, .07, 'wood')
    for x in (-.62, .62): beam(b, [(x, 0, 2.62), (x, .96, 2.62)], [(0, 0, 1)] * 2, .08, .36, 'wood2')
    b.lump((-.36, .56, 2.56), (.15, .11, .12), 'shell', 1, .1); b.lump((0, .58, 2.56), (.10, .13, .10), 'bott', 2, 0); b.lump((0, .74, 2.56), (.04, .06, .04), 'wood', 1, 0); [beam(b, [(.26 + .10 * k, .46, 2.58), (.26 + .10 * k, .80 - .05 * (k == 1), 2.58)], [(0, 0, 1)] * 2, .085, .24, c) for k, c in enumerate(('book', 'book2', 'cover2'))]; b.lump((-.30, 1.03, 2.56), (.12, .09, .11), 'orange', 1, 0); b.lump((.22, 1.05, 2.56), (.10, .11, .10), 'leaf3', 2, 0)
    # gun rack: a board on the wall with pegs (the guns are the game's own models)
    A = 2.28; c = P_(-A, R - .16, 0); t = V((math.cos(-A), 0, math.sin(-A))); o = -P_(-A, 1, 0)
    for y in (.95, 1.45): beam(b, [c + t * -.95 + V((0, y, 0)), c + t * .95 + V((0, y, 0))], [(0, 1, 0)] * 2, .08, .20, 'wood')
    for x in (-.8, .8): beam(b, [c + t * x + V((0, .75, 0)) - o * .02, c + t * x + V((0, 1.70, 0)) - o * .02], [o] * 2, .14, .08, 'wood2')
    for y in (.95, 1.45):
        for x in (-.42, .42): beam(b, [c + t * x + V((0, y, 0)), c + t * x + V((0, y + .02, 0)) + o * .20, c + t * x + V((0, y + .10, 0)) + o * .22], [(0, 1, 0)] * 3, .05, .05, 'orange')
    # Nyx's cushion
    b.lump((1.02, .16, -1.55), (.78, .20, .62), 'cush', 3, 0); b.lump((1.02, .29, -1.55), (.52, .10, .40), 'cush2', 3, 0)
    # hanging lamp on the wall
    for a in (2.62, T - 2.62): p = P_(a, R - .30, 2.12); beam(b, [P_(a, R - .02, 2.40), P_(a, R - .30, 2.40), P_(a, R - .30, 2.26)], [(0, 0, 1)] * 3, .05, .05, 'wood2'); bulb(b, p, .14, 'win')
SET = {'HouseOut': houseout, 'HouseDoor': door, 'HouseIn': housein}
def make(n): use(); b = M(3); SET[n](b); return b
W.SOLID |= {'HouseOut', 'HouseIn'}
ALL = list(SET)
def sheets(o, n):
    """Flat sheets (walls, floor, window glass, rug, door light) can't be told apart by outward(): turn each to the side it is seen from."""
    import bmesh; bm = bmesh.new(); bm.from_mesh(o.data); bm.faces.ensure_lookup_table(); turn = []
    for f in bm.faces:
        c = o.data.materials[f.material_index].name.split('.')[0].replace('House_', ''); m = f.calc_center_median(); r = V((m.x, m.y, 0)); q = r.length; want = None          # Blender: x, y = Unity z, z = up
        if c == 'light': want = V((0, -1, 0))
        elif n == 'HouseOut' and c in ('wall', 'win'): want = r
        elif n == 'HouseIn' and c in ('wall', 'sky', 'hill'): want = -r
        elif n == 'HouseIn' and c in ('floor', 'floor2', 'rug') or n == 'HouseIn' and c == 'orange' and m.z < .05 or n == 'HouseIn' and c == 'wood' and .003 < m.z < .006 and q > 2.9: want = V((0, 0, 1))
        elif n == 'HouseIn' and c in ('wood', 'wood2') and q > R + .15 and abs(f.normal.z) < .5: want = r
        elif n == 'HouseIn' and c == 'wood' and abs(m.z - H) < .002 and q > R: want = V((0, 0, 1))
        if want is not None and f.normal.dot(want) < 0: turn.append(f)
    bmesh.ops.reverse_faces(bm, faces=turn); bm.to_mesh(o.data); bm.free(); return len(turn)
if __name__ == '__main__':
    import bpy, json
    d = sys.argv[1]; os.makedirs(d, exist_ok=True); rep = {}
    for n in ALL:
        bpy.ops.wm.read_factory_settings(use_empty=True); b = make(n); sheets(b.obj(n), n); rep[n] = sum(len(f[0]) - 2 for f in b.f); bpy.ops.object.select_all(action='SELECT'); bpy.ops.export_scene.fbx(filepath=os.path.join(d, n + '.fbx'), use_selection=True, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE')
    json.dump({'materials': [{'name': 'House_' + n, 'color': c, 'glow': e} for n, (c, e) in W.COL.items()]}, open(os.path.join(d, 'House_Materials.json'), 'w'), indent=1); print(json.dumps(rep))
