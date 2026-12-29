# The crystal hall in the shaft of level 2 (fix-list-dec-28.md, number 6). Fits between two ShaftPieces (props_split.py): along x, 24 m a piece, middle of the way at y = z = 0.
# Usage: python3 props_hall.py <folder>     Unity metres, y up. Own colours: Hall_Materials.json
#   HallIn       24 m, opens from the shaft (8.2 m) to the hall (20 m)     HallPiece  24 m, both ends fit together     HallOut  24 m, closes to 8.2 m again
#   HallCrystalA/B/C   crystals in turquoise, pink-violet and amber; origin at the foot, points along +y, about 9 m; the inner ones glow
#   GateShroom   one mushroom of a gate: origin on the wall (20 m from the middle), grows along +y towards the middle. Open its cap ends 7.5 m from the middle; blend shape Shut: three of them just touch round the middle, a small star is left open.
#                Six of them in a ring, 60 degrees apart. Two groups of three take turns, so there are always three gaps. PINK = BOUNCES, as everywhere: a touch throws her aside, it doesn't hurt.
#   RoofChunk    a piece of the falling roof, about 5 m
#   GloomBat     (on bones, made by the same call) the scared little bat, 1.3 m across. Moves: Flap, Glance (looks back over its shoulder, still flapping)
import sys, os, math, json, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh, props_wave as W, rig_echo as E
from props_wave import M
from mathutils import Vector, Matrix, noise
from rig_common import *
T = math.tau; V = Vector; RS, RH, L_ = 8.2, 20.0, 24.0
COL = {'c0': ('#2b2966', .03), 'c1': ('#343179', .03), 'c2': ('#3d3a8a', .03), 'c3': ('#282458', .02), 'c4': ('#4a3f9a', .04), 'v0': ('#2f7fa8', .35), 'v1': ('#7a4fb8', .30),
       'a0': ('#1fb8d0', .35), 'a1': ('#4fe0e6', .34), 'a2': ('#a8fff4', .55), 'a3': ('#1488b4', .22), 'p0': ('#c04fd8', .35), 'p1': ('#f07ae0', .34), 'p2': ('#ffd0f6', .55), 'p3': ('#8a3cc0', .22), 'o0': ('#f0963a', .35), 'o1': ('#ffc05a', .34), 'o2': ('#fff0b8', .55), 'o3': ('#c8682e', .22),
       'g0': ('#c92a80', .20), 'g1': ('#f0529f', .26), 'g2': ('#ff86c2', .30), 'ring': ('#ffe3f3', .55), 'fold': ('#ff9ccc', .26), 's0': ('#d8cdbf', .02), 's1': ('#c4b6ae', .01), 's2': ('#e8ddca', .03), 'bead': ('#fff2fa', 1.0), 'r0': ('#5c5480', .02), 'r1': ('#6b6292', .02), 'r2': ('#4c4570', .02)}
def use(): W.PRE = 'Hall_'; W.COL.clear(); W.COL.update(COL)
per = lambda x, z, s: noise.noise(V((math.cos(x / L_ * T) * 1.6 * s, math.sin(x / L_ * T) * 1.6 * s, z)))
def wall(b, r0, r1):
    k_ = lambda v: v * v * (3 - 2 * v)
    def p(u, v):
        a = u * T; x = v * L_; k = k_(v); r = r0 + (r1 - r0) * k; w = r / RH; q = .16 * per(x, math.cos(a) * 1.6, 1.0) + .14 * per(x, math.sin(a) * 1.6 + 7, 1.0) + .07 * per(x, math.cos(a * 2) * 2 + 3, 2.0); s = 1 + q * (1 if r0 == r1 else .35 + .65 * w) + .22 * (1 - w) * per(x, math.cos(a), 1.0); return (x, math.sin(a) * r * s, math.cos(a) * r * s)
    b.grid(p, 34, 10, lambda u, v, i, j: 'v0' if b.r.random() < .035 else ('v1' if b.r.random() < .03 else b.r.choice(['c0', 'c1', 'c1', 'c2', 'c3', 'c4'])), wrap=True, flip=True)
def crystal(b, m, n=7):
    a, bb, hi, lo = m
    def one(base, d, L, r, k):
        d = V(d).normalized(); s = d.cross(V((0, 0, 1)) if abs(d.z) < .9 else V((1, 0, 0))).normalized(); t = d.cross(s); q = 6; n0 = len(b.v); tw = b.r.random() * 2
        for h, w in ((-.10, .80), (.62 + .1 * b.r.random(), 1.0), (1.0, .03)):
            for i in range(q): e = i / q * T + tw; o = V(base) + d * L * (h - (.10 * math.cos(e) if .3 < h < .9 else 0)) + (s * math.cos(e) + t * math.sin(e)) * r * w; b.v.append(W.uu(*o)); b.uv.append((i / q, h))
        for j in range(2):
            for i in range(q): f = (n0 + j * q + i, n0 + (j + 1) * q + i, n0 + (j + 1) * q + (i + 1) % q, n0 + j * q + (i + 1) % q); b.f.append((f, (hi if (i + k) % 6 == 0 else a if i % 2 else bb) if j == 0 else (hi if i % 3 == 0 else a if i % 2 else bb)))
    one((0, 0, 0), (.05, 1, .03), 9.0, 1.25, 0)
    for i in range(n): e = i / n * T + b.r.uniform(-.25, .25); z = b.r.uniform(.45, .95); one((math.cos(e) * 1.0, 0, math.sin(e) * 1.0), (math.cos(e) * z, 1, math.sin(e) * z), b.r.uniform(3.2, 6.4), b.r.uniform(.45, .85), i)
    for i in range(6): e = b.r.random() * T; b.lump((math.cos(e) * 1.9, .1, math.sin(e) * 1.9), (b.r.uniform(.6, 1.2), .6, b.r.uniform(.6, 1.2)), ['c1', 'c2', lo], 1, .3)
def gate(b, k=0.0):
    top = 12.3 + 6.0 * k; R = 4.4; n = 20; stem = [(1.9, -1.5), (1.5, .3)]
    for i in range(5): y = .8 + (top - 2.8) * i / 5; stem += [(1.32 - .05 * i, y), (1.62 - .05 * i, y + (top - 2.8) * .07), (1.05 - .03 * i, y + (top - 2.8) * .15)]
    def rev(prof, n, col):
        m = len(prof) - 1; b.grid(lambda u, v: (lambda r, y, a: (math.cos(a) * r * .72, y, math.sin(a) * r))(*prof[round(v * m)], u * T), n, m, col, wrap=True)          # flat along the way: thin to fly past
    rev(stem + [(1.0, top - 2.0)], 12, lambda u, v, i, j: 'fold' if j % 3 == 2 else ('s0', 's1', 's2')[(i + j) % 3]); h = top - 2.5
    rev([(1.0, h + .35), (R * .55, h + .42), (R * .97, h + .02)], n, lambda u, v, i, j: 'fold' if i % 2 else 'g2')
    rev([(R * .97, h + .02), (R * 1.03, h + .35), (R * 1.0, h + .9), (R * .88, h + 1.5), (R * .68, h + 1.98), (R * .62, h + 2.08), (R * .46, h + 2.26), (R * .40, h + 2.30), (R * .2, h + 2.46), (.01, h + 2.5)], n, lambda u, v, i, j: 'ring' if j in (0, 5, 7) else ('g0' if j < 2 else ('g1' if b.r.random() < .7 else 'g2')))
    for i in range(10): a = i / 10 * T + .2; b.lump((math.cos(a) * R * .72 * .985, h + .62, math.sin(a) * R * .985), (.26, .30, .30), 'ring', 1, .05)
    for i in range(12): a = i / 12 * T; q = .6 + .35 * (i % 3); x, z = math.cos(a) * R * .66, math.sin(a) * R * .92; b.strip([(x, h + .1, z), (x, h - q, z)], .06, 'fold', [(math.cos(a), 0, math.sin(a))] * 2); b.lump((x, h - q - .1, z), (.13, .2, .13), 'bead', 0, .05)
def chunk(b): b.lump((0, 0, 0), (2.7, 2.2, 2.4), ['r0', 'r1', 'r2', 'c2'], 2, .38); [b.lump((b.r.uniform(-2, 2), b.r.uniform(-1.6, 1.6), b.r.uniform(-2, 2)), (b.r.uniform(.5, 1.0),) * 3, ['r0', 'r1', 'c1'], 1, .35) for _ in range(5)]
SET = {'HallIn': (lambda b, k=0: wall(b, RS, RH), 1, None), 'HallPiece': (lambda b, k=0: wall(b, RH, RH), 2, None), 'HallOut': (lambda b, k=0: wall(b, RH, RS), 3, None), 'HallCrystalA': (lambda b, k=0: crystal(b, ('a0', 'a1', 'a2', 'a3')), 4, None), 'HallCrystalB': (lambda b, k=0: crystal(b, ('p0', 'p1', 'p2', 'p3')), 5, None), 'HallCrystalC': (lambda b, k=0: crystal(b, ('o0', 'o1', 'o2', 'o3')), 6, None), 'GateShroom': (gate, 7, 'Shut'), 'RoofChunk': (lambda b, k=0: chunk(b), 8, None)}
def make(n, k=0.0): use(); b = M(SET[n][1]); SET[n][0](b, k); return b
def whole(n):
    b = make(n); o = b.obj(n)
    if SET[n][2]: c = make(n, 1.0); assert len(c.v) == len(b.v); o.shape_key_add(name='Basis'); s = o.shape_key_add(name=SET[n][2]); s.value = 0; [setattr(s.data[i], 'co', v) for i, v in enumerate(c.v)]
    return o, sum(len(f[0]) - 2 for f in b.f)
# ---------------------------------------------------------------- the little bat (Blender axes, looks to -Y like the others)
BAT = {'fur': '#9a7ee6', 'fur2': '#b79cf2', 'furd': '#7458bc', 'belly': '#cbb8f4', 'pink': '#f0a0d0', 'eye': '#ffffff', 'iris': '#ffb03a', 'pup': '#1a1030', 'wing': '#7a56c4', 'wing2': '#a06ad6', 'claw': '#efe6d8', 'mouth': '#4a1238', 'nose': '#4a2a5a'}
def bat():
    E.PRE = 'Bat_'; E.S = 1.0; E.MM.clear(); E.PARTS.clear(); E.COL.clear(); E.COL.update(BAT); E.GLOW.clear(); E.GLOW.update({'eye': .25, 'iris': .3}); rnd = random.Random(2)
    E.egg((0, 0, 0), (.27, .25, .28), ('fur', 'fur2', 'fur'), 'body', sub=3, j=.05); E.egg((0, -.10, -.07), (.19, .18, .19), 'belly', 'body')
    for r in range(5):
        el = math.radians(62 - 30 * r)
        for c in range(9):
            a = T * (c + .5 * (r % 2)) / 9; nr = V((math.sin(a) * math.cos(el), -math.cos(a) * math.cos(el), math.sin(el)))
            if nr.y < -.35 and -.55 < nr.z < .75: continue
            d = V((nr.x * .3, .55, -.55)); d = (d - nr * d.dot(nr)).normalized() + nr * .35; E.tuft(V((nr.x * .255, nr.y * .235, nr.z * .265)), d, .15 * rnd.uniform(.8, 1.2), .055, ('fur', 'fur2', 'furd')[(r + c) % 3], 'body', up=nr)
    for s, sd in ((1, 'p'), (-1, 'n')):
        X = lambda x, y, z: V((x * s, y, z)); q = Matrix.Rotation(math.radians(14 * s), 3, 'Z')
        E.egg(X(.105, -.205, .065), (.088, .055, .105), 'eye', 'body', rot=q, sub=2); E.egg(X(.098, -.247, .055), (.046, .022, .056), 'iris', 'body', rot=q, sub=2); E.egg(X(.096, -.262, .052), (.024, .012, .032), 'pup', 'body', rot=q, sub=1); E.egg(X(.112, -.268, .082), (.014, .008, .016), 'eye', 'body', sub=1)
        E.loft([(X(.035, -.235, .215), .008, .010), (X(.10, -.235, .185), .020, .018), (X(.185, -.17, .150), .008, .010)], 'furd', 'body', n=5)          # worried brows: up in the middle
        for w, m, o in ((1, 'fur', 0), (.66, 'pink', -.022)): E.loft([(X(.115, -.03 + o, .20), .070 * w, .035), (X(.165, -.03 + o, .33), .105 * w, .030), (X(.215, -.01 + o, .47), .070 * w, .022), (X(.250, .02 + o, .60 - (.06 if w < 1 else 0)), .006, .006)], m, 'ear_' + sd, n=7, up=(0, 1, 0))
        SH, EL, WR = X(.22, .03, .05), X(.42, .04, .17), X(.60, .02, .20); tips = [X(.88, .04, .06), X(.74, .06, -.12), X(.48, .07, -.17), X(.24, .06, -.14)]
        E.loft([(SH, .030, .030), (EL, .024, .024)], 'fur', 'w1_' + sd, n=6, up=(0, 1, 0)); E.loft([(EL, .024, .024), (WR, .018, .018)], 'fur2', 'w2_' + sd, n=6, up=(0, 1, 0)); E.loft([(WR, .014, .014), (WR + X(.03, -.03, .07), .004, .004)], 'claw', 'w2_' + sd, n=5, up=(0, 1, 0))
        for t_ in tips[:2]: E.loft([(WR, .013, .013), (t_, .005, .005)], 'fur2', 'w2_' + sd, n=5, up=(0, 1, 0))
        E.loft([(EL, .012, .012), (tips[2], .005, .005)], 'fur2', 'w1_' + sd, n=5, up=(0, 1, 0))
        for side in (0, 1):
            bm = bmesh.new(); wt = []; vs = [(WR, 2), (tips[0], 2), ((tips[0] + tips[1]) / 2 + X(-.045, 0, .05), 2), (tips[1], 2), ((tips[1] + tips[2]) / 2 + X(0, 0, .055), 2), (tips[2], 1), ((tips[2] + tips[3]) / 2 + X(0, 0, .05), 1), (tips[3], 0), (SH, 0), (EL, 1)]; o = V((0, .006 * (1 if side else -1), 0)); B_ = [bm.verts.new(p + o) for p, _ in vs]
            for a, b_, c in ((0, 1, 2), (0, 2, 3), (0, 3, 4), (0, 4, 9), (9, 4, 5), (9, 5, 6), (9, 6, 8), (8, 6, 7)): f = bm.faces.new((B_[a], B_[b_], B_[c]) if (side == 0) == (s > 0) else (B_[a], B_[c], B_[b_])); f.material_index = (a + b_) % 2
            E.put('wing', bm, ('wing', 'wing2'), [{'body': 1} if k == 0 else {'w1_' + sd: 1} if k == 1 else {'w2_' + sd: 1} for _, k in vs], recalc=False)
        for d in (-.02, .02): E.loft([(X(.08 + d, -.04, -.25), .018, .018), (X(.085 + d * 1.6, -.07, -.33), .006, .006)], 'claw', 'body', n=5, up=(0, 1, 0))
        E.loft([(X(.022, -.268, -.075), .009, .009), (X(.022, -.270, -.105), .002, .002)], 'eye', 'body', n=5, up=(0, 1, 0))
    E.egg((0, -.262, -.020), (.034, .022, .022), 'nose', 'body', sub=1); E.egg((0, -.248, -.088), (.040, .022, .034), 'mouth', 'body', sub=2)          # an "oh no" mouth
    B = [('root', (0, 0, 0), (0, 0, .2), None), ('body', (0, 0, -.1), (0, 0, .25), 'root')]
    for s, sd in ((1, 'p'), (-1, 'n')): B += [('ear_' + sd, (.115 * s, -.03, .20), (.25 * s, .02, .60), 'body'), ('w1_' + sd, (.22 * s, .03, .05), (.42 * s, .04, .17), 'body'), ('w2_' + sd, (.42 * s, .04, .17), (.88 * s, .04, .06), 'w1_' + sd)]
    arm = make_armature('BatRig', B)
    for o, b in E.PARTS:
        if isinstance(b, str): skin(o, arm, rigid=b)
        else:
            g = {}
            for i, w in enumerate(b):
                for bn, x in w.items(): g.setdefault(bn, o.vertex_groups.get(bn) or o.vertex_groups.new(name=bn)).add([i], x, 'REPLACE')
    m = join([o for o, _ in E.PARTS], 'GloomBat'); bind(m, arm)
    for p in m.data.polygons: p.use_smooth = False
    def ps(ph, turn=0):
        f = math.cos(math.radians(ph)); g = math.cos(math.radians(ph - 50)); d = {'root': ('loc', 0, -.05 * f, 0), 'body': ('w', 12, 0, turn)}
        for s, sd in ((1, 'p'), (-1, 'n')): d['w1_' + sd] = ('w', 0, -46 * f * s, 0); d['w2_' + sd] = ('w', 0, -34 * g * s, 0); d['ear_' + sd] = ('w', -14 - 6 * f, 10 * s, 0)
        return d
    action(arm, 'Flap', 12, {f: ps(f * 30) for f in range(13)}); action(arm, 'Glance', 48, {f: ps(f * 30, 120 * min(1, max(0, (f - 6) / 8)) * min(1, max(0, (44 - f) / 8))) for f in range(0, 49, 2)}); return arm, m
if __name__ == '__main__':
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); rep = {}
    for n in SET:
        bpy.ops.wm.read_factory_settings(use_empty=True); o, rep[n] = whole(n); bpy.ops.object.select_all(action='SELECT'); bpy.ops.export_scene.fbx(filepath=os.path.join(out, n + '.fbx'), use_selection=True, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE', use_mesh_modifiers=False)
    bpy.ops.wm.read_factory_settings(use_empty=True); [bpy.data.actions.remove(a) for a in list(bpy.data.actions)]; arm, m = bat(); rep['GloomBat'] = tri_count([m]); export_fbx(os.path.join(out, 'GloomBat.fbx'), arm, m)
    json.dump({'materials': [{'name': 'Hall_' + n, 'color': c, 'glow': e} for n, (c, e) in COL.items()] + [{'name': 'Bat_' + n, 'color': c, 'glow': {'eye': .25, 'iris': .3}.get(n, 0)} for n, c in BAT.items()]}, open(os.path.join(out, 'Hall_Materials.json'), 'w'), indent=1); print(json.dumps(rep))
