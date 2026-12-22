# Grey soldiers in space suits (P, Dec 22): Scout, Trooper, Shield, Sniper, Captain. One rig, one set of clips, different kit.
# Usage: python3 rig_grey.py <Art/Characters folder>   writes Grey<Kind>.fbx and adds their materials to CharacterMaterials.json.
# They face Blender -Y like Flex. About 1.5 tall with the helmet (Captain 1.8). Guns are separate props (props_greyguns.py): grip on bone hand_n.
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector, Matrix
from kit import reset, mat
from rig_common import *

COL = {'suit': '#e6e8ee', 'suit2': '#aeb6c6', 'dark': '#262a36', 'metal': '#7d8798', 'skin': '#9aa79f', 'skindk': '#6d7a76', 'eye': '#050608',
       'glow': '#ff3fa4', 'glass': '#bfeaff', 'gold': '#d9a53a', 'white': '#ffffff', 'red': '#c4325c'}
KIND = {  # trim colour, size, extras
    'Scout':   dict(trim='#5b6b8c', h=1.00, w=0.94, kit=('ears',)),
    'Trooper': dict(trim='#8a3f9e', h=1.04, w=1.08, kit=('pads', 'pouches')),
    'Shield':  dict(trim='#c46a2a', h=1.06, w=1.18, kit=('pads', 'bigpack')),
    'Sniper':  dict(trim='#2f8f86', h=1.08, w=0.90, kit=('scope', 'hood')),
    'Captain': dict(trim='#a81e4a', h=1.22, w=1.10, kit=('pads', 'crest', 'cape', 'medal')),
}
MM, PARTS = {}, []
def M(n):
    if n not in MM:
        c = COL[n]
        if n == 'glass': m = mat(n, c, rough=0.03, coat=0.0); m.node_tree.nodes['Principled BSDF'].inputs['Alpha'].default_value = 0.09
        elif n == 'glow': m = mat(n, c, rough=0.2, emit=c, emit_str=1.5, coat=0.0)
        elif n in ('metal', 'gold'): m = mat(n, c, metal=0.9, rough=0.3, coat=0.0)
        elif n == 'eye': m = mat(n, c, rough=0.04, coat=0.0)
        elif n == 'white': m = mat(n, c, rough=0.3, emit=c, emit_str=1.0, coat=0.0)
        else: m = mat(n, c, rough={'suit': 0.42, 'suit2': 0.45, 'trim': 0.4, 'skin': 0.5}.get(n, 0.6), coat=0.0)
        MM[n] = m
    return MM[n]

def put(name, bm, m, bone, smooth=True):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); me.materials.append(M(m))
    for p in me.polygons: p.use_smooth = smooth
    o = bpy.data.objects.new(name, me); bpy.context.collection.objects.link(o); PARTS.append((o, bone)); return o

def egg(name, c, r, m, bone, rot=None, u=20, v=12):
    bm = bmesh.new(); bmesh.ops.create_uvsphere(bm, u_segments=u, v_segments=v, radius=1)
    X = Matrix.Translation(c) @ (rot.to_4x4() if rot else Matrix()) @ Matrix.Diagonal((*r, 1)); bmesh.ops.transform(bm, matrix=X, verts=bm.verts); return put(name, bm, m, bone)

def rings(name, secs, m, bone, n=18, power=2.0):
    """Lathe with oval, squarish sections: secs = [(centre, rx, ry)] stacked up z."""
    bm = bmesh.new(); R = []
    for (c, rx, ry) in secs:
        row = []
        for i in range(n):
            a = i / n * math.tau; ca, sa = math.cos(a), math.sin(a); f = lambda t: math.copysign(abs(t) ** (2 / power), t)
            row.append(bm.verts.new((c[0] + rx * f(ca), c[1] + ry * f(sa), c[2])))
        R.append(row)
    for j in range(len(R) - 1):
        for i in range(n): bm.faces.new((R[j][i], R[j][(i + 1) % n], R[j + 1][(i + 1) % n], R[j + 1][i]))
    bm.faces.new(R[0][::-1]); bm.faces.new(R[-1]); return put(name, bm, m, bone)

def limb(name, a, b, r1, r2, m, bone, n=14, mid=1.06):
    a, b = Vector(a), Vector(b); d = b - a; bm = bmesh.new(); R = []; q = d.to_track_quat('Z', 'Y')
    prof = [(0, .55), (.04, .86), (.12, 1), (.5, mid), (.88, 1), (.96, .86), (1, .55)]
    for t, k in prof:
        r = (r1 + (r2 - r1) * t) * k; R.append([bm.verts.new(a + d * t + q @ Vector((math.cos(i / n * math.tau) * r, math.sin(i / n * math.tau) * r, 0))) for i in range(n)])
    for j in range(len(R) - 1):
        for i in range(n): bm.faces.new((R[j][i], R[j][(i + 1) % n], R[j + 1][(i + 1) % n], R[j + 1][i]))
    bm.faces.new(R[0][::-1]); bm.faces.new(R[-1]); return put(name, bm, m, bone)

def hoop(name, c, axis, R, r, m, bone, n=22, sq=1.0):
    bm = bmesh.new(); q = Vector(axis).to_track_quat('Z', 'Y'); c = Vector(c); T = []
    for i in range(n):
        a = i / n * math.tau; T.append([bm.verts.new(c + q @ Vector((math.cos(a) * (R + r * math.cos(b)), math.sin(a) * (R + r * math.cos(b)) * sq, r * math.sin(b)))) for b in [j / 8 * math.tau for j in range(8)]])
    for i in range(n):
        for j in range(8): bm.faces.new((T[i][j], T[i][(j + 1) % 8], T[(i + 1) % n][(j + 1) % 8], T[(i + 1) % n][j]))
    return put(name, bm, m, bone)

def box(name, c, s, m, bone, rot=None, bev=0.012):
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); bmesh.ops.scale(bm, vec=s, verts=bm.verts)
    bmesh.ops.bevel(bm, geom=list(bm.edges), offset=min(bev, min(s) * 0.4), segments=2, affect='EDGES', profile=0.6)
    X = Matrix.Translation(c) @ (rot.to_4x4() if rot else Matrix()); bmesh.ops.transform(bm, matrix=X, verts=bm.verts); return put(name, bm, m, bone, False)

def rx(d, a='X'): return Matrix.Rotation(math.radians(d), 3, a)

def build_grey(kind):
    MM.clear(); PARTS.clear(); K = KIND[kind]; COL['trim'] = K['trim']; kit = K['kit']
    # torso: a soft padded suit with a hard chest plate
    rings('hipsuit', [((0, 0, .54), .085, .075), ((0, 0, .57), .125, .105), ((0, 0, .63), .135, .112), ((0, 0, .685), .118, .098)], 'suit', 'hips')
    for k in range(3): hoop('waist', (0, 0, .70 + .026 * k), (0, 0, 1), .102, .017, 'dark', 'spine', sq=.86)
    rings('chestsuit', [((0, 0, .765), .112, .095), ((0, .002, .80), .142, .118), ((0, .004, .88), .160, .130), ((0, .004, .95), .150, .122), ((0, .002, 1.0), .105, .095)], 'suit', 'chest')
    rings('plate', [((0, -.040, .800), .085, .088), ((0, -.044, .835), .118, .100), ((0, -.044, .915), .124, .102), ((0, -.036, .955), .098, .092)], 'trim', 'chest', power=3.2)
    box('panel', (0, -.146, .868), (.120, .020, .066), 'dark', 'chest')
    for k in range(3): egg('light', (-.034 + .034 * k, -.158, .878), (.0115, .008, .0115), ('glow', 'white', 'glow')[k], 'chest', u=10, v=6)
    box('slot', (0, -.157, .850), (.080, .006, .008), 'glow', 'chest', bev=.002)
    hoop('belt', (0, 0, .640), (0, 0, 1), .126, .016, 'dark', 'hips', sq=.86); box('buckle', (0, -.118, .640), (.052, .020, .036), 'metal', 'hips')
    # backpack: two air tanks and a glowing vent
    big = 1.22 if 'bigpack' in kit else 1.0
    box('pack', (0, .158 * big, .885), (.190 * big, .090 * big, .200 * big), 'suit2', 'chest', bev=.022)
    for s in (-1, 1):
        limb('tank', (s * .062 * big, .215 * big, .80), (s * .062 * big, .215 * big, .985), .040 * big, .040 * big, 'metal', 'chest'); hoop('tankring', (s * .062 * big, .215 * big, .895), (0, 0, 1), .041 * big, .007, 'trim', 'chest')
    box('vent', (0, .258 * big, .845), (.030, .012, .070), 'glow', 'chest', bev=.004)
    # neck ring, head, helmet
    hoop('collar', (0, 0, 1.010), (0, 0, 1), .152, .026, 'metal', 'chest', n=28); hoop('collar2', (0, 0, 1.036), (0, 0, 1), .146, .013, 'trim', 'chest', n=28)
    limb('neck', (0, .005, .99), (0, 0, 1.075), .036, .036, 'skindk', 'neck')
    H = Vector((0, 0, 1.225))
    rings('skull', [((0, -.052, 1.070), .014, .016), ((0, -.050, 1.082), .036, .036), ((0, -.036, 1.115), .066, .072), ((0, -.018, 1.160), .101, .104), ((0, -.002, 1.215), .132, .130), ((0, .008, 1.270), .142, .141), ((0, .010, 1.318), .129, .130), ((0, .010, 1.352), .096, .098), ((0, .010, 1.374), .050, .052), ((0, .010, 1.380), .012, .012)], 'skin', 'head', n=26)
    for s in (-1, 1):
        q = rx(s * 33, 'Y') @ rx(-6) @ rx(s * 30, 'Z')
        egg('eye', (s * .060, -.107, 1.205), (.045, .028, .068), 'eye', 'head', rot=q, u=22, v=14)
        egg('glint', (s * .060 + .010, -.136, 1.232), (.0085, .004, .012), 'white', 'head', rot=q, u=10, v=6); egg('glint2', (s * .060 - .012, -.133, 1.186), (.004, .003, .006), 'glow', 'head', u=8, v=6)
        egg('brow', (s * .064, -.108, 1.263), (.060, .026, .015), 'skindk', 'head', rot=rx(s * -23, 'Y') @ rx(s * 28, 'Z'), u=14, v=8)   # cross, but a bit funny
        egg('nostril', (s * .010, -.099, 1.140), (.004, .004, .006), 'skindk', 'head', u=8, v=6)
        egg('vein', (s * .070, .010, 1.352), (.018, .050, .008), 'skindk', 'head', rot=rx(s * 30, 'Y'), u=10, v=6)
    limb('mouth', (-.024, -.090, 1.106), (.002, -.094, 1.111), .0045, .0045, 'eye', 'head', n=8); limb('mouth', (.002, -.094, 1.111), (.024, -.090, 1.103), .0045, .0045, 'eye', 'head', n=8)
    egg('dome', H, (.212, .212, .208), 'glass', 'head', u=32, v=18)
    for s in (-1, 1):
        egg('ear', (s * .206, .01, 1.205), (.020, .044, .044), 'metal', 'head', rot=None); egg('earglow', (s * .224, .01, 1.205), (.008, .022, .022), 'glow', 'head')
        if 'ears' in kit: limb('ant', (s * .212, .02, 1.235), (s * .262, .06, 1.455), .008, .005, 'metal', 'head', n=8); egg('anttip', (s * .263, .061, 1.462), (.017, .017, .017), 'glow', 'head', u=10, v=8)
    if 'hood' in kit: rings('hood', [((0, .040, 1.05), .200, .185), ((0, .060, 1.20), .222, .190), ((0, .072, 1.32), .196, .165), ((0, .080, 1.41), .110, .105), ((0, .085, 1.44), .020, .020)], 'trim', 'head', n=24)
    if 'scope' in kit: limb('mono', (-.075, -.245, 1.215), (-.075, -.165, 1.210), .036, .030, 'dark', 'head'); egg('monolens', (-.075, -.250, 1.215), (.029, .009, .029), 'glow', 'head'); limb('monoarm', (-.206, .0, 1.215), (-.090, -.185, 1.215), .009, .009, 'metal', 'head', n=8)
    if 'crest' in kit:
        for k in range(6): a = math.radians(48 + 20 * k); n = Vector((0, -math.cos(a), math.sin(a))); L = (.060, .085, .105, .100, .080, .055)[k]; limb('spike', H + n * .200, H + n * (.205 + L) + Vector((0, .030, 0)), .024, .003, 'gold', 'head', n=10)
        for k in range(12): a0, a1 = [math.radians(30 + 10 * (k + t)) for t in (0, 1.1)]; limb('ridge', H + Vector((0, -math.cos(a0), math.sin(a0) * .985)) * .212, H + Vector((0, -math.cos(a1), math.sin(a1) * .985)) * .212, .013, .013, 'gold', 'head', n=8)
    if 'medal' in kit: [egg('medal', (-.078 + .024 * k, -.146, .928), (.0095, .006, .0095), 'gold', 'chest', u=10, v=6) for k in range(3)]; hoop('goldcollar', (0, 0, 1.050), (0, 0, 1), .150, .012, 'gold', 'chest', n=28)
    # arms, hanging a little away from the body
    for sd, s in (('p', 1), ('n', -1)):
        S, El, Ha = Vector((s * .172, 0, .945)), Vector((s * .232, .012, .775)), Vector((s * .258, -.022, .610)); d = (Ha - El).normalized()
        egg('shoulder', S, (.066, .066, .066), 'suit', 'upper_' + sd); limb('uparm', S, El, .050, .044, 'suit', 'upper_' + sd)
        for k in range(3): hoop('elbow', El + (S - El).normalized() * (.020 - .020 * k), (El - S).normalized(), .034, .013, 'dark', 'upper_' + sd, n=16)
        limb('forearm', El + d * .012, Ha, .045, .055, 'suit', 'fore_' + sd); hoop('cuff', Ha - d * .018, d, .053, .012, 'trim', 'fore_' + sd, n=18); hoop('cuffglow', Ha - d * .062, d, .050, .006, 'glow', 'fore_' + sd, n=18)
        P = Ha + d * .045; egg('palm', P, (.034, .040, .046), 'dark', 'hand_' + sd)
        for k in range(3): f = P + Vector((s * .002, -.028 + .028 * k, -.020)); limb('finger', f, f + Vector((-s * .012, -.006, -.058)), .0145, .012, 'dark', 'hand_' + sd, n=8)
        limb('thumb', P + Vector((-s * .012, -.034, .010)), P + Vector((-s * .034, -.064, -.018)), .014, .011, 'dark', 'hand_' + sd, n=8)
        if 'pads' in kit:
            for k in range(2): egg('pad', S + Vector((s * (.024 + .018 * k), 0, .030 - .040 * k)), (.082 - .006 * k, .086 - .006 * k, .046), ('trim', 'suit2')[k], 'upper_' + sd, rot=rx(s * 28, 'Y'))
            hoop('padrim', S + Vector((s * .024, 0, .024)), (s * .5, 0, 1), .080, .007, 'metal', 'upper_' + sd, n=20)
        # legs
        Hp, Kn, Fo = Vector((s * .070, 0, .565)), Vector((s * .088, -.012, .335)), Vector((s * .098, .008, .120)); dl = (Fo - Kn).normalized()
        limb('thigh', Hp, Kn, .068, .056, 'suit', 'thigh_' + sd)
        for k in range(3): hoop('kneeb', Kn + Vector((0, 0, .022 - .022 * k)), (0, 0, 1), .043, .015, 'dark', 'shin_' + sd, n=16)
        egg('kneepad', Kn + Vector((0, -.045, .0)), (.036, .020, .042), 'trim', 'shin_' + sd); limb('shin', Kn + dl * .015, Fo, .053, .062, 'suit', 'shin_' + sd)
        hoop('bootcuff', Fo + Vector((0, 0, .020)), (0, 0, 1), .063, .015, 'trim', 'shin_' + sd, n=18)
        rings('boot', [((s * .098, -.030, .012), .060, .098), ((s * .098, -.030, .040), .064, .102), ((s * .098, -.018, .080), .058, .080), ((s * .098, .004, .125), .052, .054)], 'suit2', 'foot_' + sd, power=2.6)
        rings('sole', [((s * .098, -.032, 0), .062, .102), ((s * .098, -.032, .020), .068, .108)], 'dark', 'foot_' + sd, power=2.8); hoop('soleglow', (s * .098, -.032, .026), (0, 0, 1), .0665, .0045, 'glow', 'foot_' + sd, sq=1.58)
        if 'pouches' in kit: box('pouch', (s * .118, -.060, .612), (.050, .040, .060), 'trim', 'hips')
    if 'cape' in kit:
        bm = bmesh.new(); G = [[bm.verts.new(((-.5 + i / 8) * (.24 + .20 * j / 7), .262 + .10 * (j / 7) ** 1.3 + .012 * math.sin(i * 2.4) * j / 7, .99 - .82 * j / 7 - (.03 if i % 2 and j == 7 else 0))) for i in range(9)] for j in range(8)]
        for j in range(7):
            for i in range(8): bm.faces.new((G[j][i], G[j][i + 1], G[j + 1][i + 1], G[j + 1][i]))
        r = bmesh.ops.solidify(bm, geom=list(bm.faces), thickness=.008); put('cape', bm, 'red', 'chest')
    B = [('root', (0, 0, 0), (0, 0, .2), None), ('hips', (0, 0, .57), (0, 0, .69), 'root'), ('spine', (0, 0, .69), (0, 0, .77), 'hips'), ('chest', (0, 0, .77), (0, 0, .99), 'spine'), ('neck', (0, 0, .99), (0, 0, 1.06), 'chest'), ('head', (0, 0, 1.06), (0, 0, 1.38), 'neck')]
    for sd, s in (('p', 1), ('n', -1)):
        B += [('upper_' + sd, (s * .172, 0, .945), (s * .232, .012, .775), 'chest'), ('fore_' + sd, (s * .232, .012, .775), (s * .258, -.022, .610), 'upper_' + sd), ('hand_' + sd, (s * .258, -.022, .610), (s * .266, -.034, .530), 'fore_' + sd),
              ('thigh_' + sd, (s * .070, 0, .565), (s * .088, -.012, .335), 'hips'), ('shin_' + sd, (s * .088, -.012, .335), (s * .098, .008, .120), 'thigh_' + sd), ('foot_' + sd, (s * .098, .008, .120), (s * .098, -.10, .03), 'shin_' + sd)]
    X = Matrix.Diagonal((K['h'] * K['w'], K['h'] * K['w'], K['h'], 1)); hx = Matrix.Diagonal((K['h'],) * 3 + (1,))   # stockier or thinner bodies, but round heads
    sc = lambda p: tuple(X @ Vector(p))
    for o, b in PARTS: o.data.transform(hx if b in ('head', 'neck') or o.name.startswith(('collar',)) else X)
    arm = make_armature('GreyRig', [(n, sc(a), sc(b), p) for n, a, b, p in B])
    for o, b in PARTS: skin(o, arm, rigid=b)
    mesh = join([o for o, _ in PARTS], 'Grey' + kind); bind(mesh, arm)
    for m in mesh.data.materials: m.name = 'Grey_' + (kind if m.name.split('.')[0] == 'trim' else '') + m.name.split('.')[0]
    return arm, mesh

def aim_pose(rec=0.0, breathe=0.0):
    """Gun up in both hands, straight ahead (rotations about the armature's axes)."""
    return {'spine': ('w', 3 - rec, 0, 0), 'chest': ('w', 0, 0, 14), 'head': ('w', -2 + rec, 0, -12), 'upper_n': ('w', -52 + breathe, 0, -8), 'fore_n': ('w', -42 - rec * 2, 0, 6), 'hand_n': ('w', 0, 0, 0),
            'upper_p': ('w', -58 + breathe, 0, -44), 'fore_p': ('w', -30 - rec, 0, -34), 'thigh_p': ('w', -14, 0, 0), 'shin_p': ('w', 16, 0, 0), 'thigh_n': ('w', 12, 0, 0), 'shin_n': ('w', 8, 0, 0), 'foot_n': ('w', -18, 0, 0)}

def grey_actions(arm):
    idle = lambda k: {'spine': ('w', 2 * k, 0, 0), 'head': ('w', -2 * k, 0, 10 * k), 'upper_n': ('w', -16, 4, 0), 'fore_n': ('w', -34, 0, 10), 'upper_p': ('w', -10, -4, 0), 'fore_p': ('w', -18, 0, 0)}
    action(arm, 'Idle', 60, {0: idle(0), 15: idle(1), 30: idle(0), 45: idle(-1), 60: idle(0)})
    run = {}
    for f, ph in ((0, 1), (4, 0), (8, -1), (12, 0), (16, 1)):
        run[f] = {'root': ('loc', 0, .035 * (1 - abs(ph)), 0), 'spine': ('w', 12, 0, 0), 'chest': ('w', 0, 0, 10 * ph), 'head': ('w', -10, 0, -8 * ph), 'thigh_p': ('w', -42 * ph, 0, 0), 'thigh_n': ('w', 42 * ph, 0, 0),
                  'shin_p': ('w', 18 + 46 * max(0, -ph), 0, 0), 'shin_n': ('w', 18 + 46 * max(0, ph), 0, 0), 'upper_n': ('w', -34 - 14 * ph, 0, 0), 'fore_n': ('w', -52, 0, 16), 'upper_p': ('w', -26 + 30 * ph, 0, 0), 'fore_p': ('w', -52, 0, 0)}
    action(arm, 'Run', 16, run)
    action(arm, 'Aim', 40, {0: aim_pose(), 20: aim_pose(0, 1.5), 40: aim_pose()})
    action(arm, 'Fire', 8, {0: aim_pose(), 2: aim_pose(5), 8: aim_pose()}, loop=False)
    action(arm, 'Hit', 12, {0: aim_pose(), 3: {'spine': ('w', -20, 0, 10), 'head': ('w', -16, 0, 0), 'upper_n': ('w', -40, 40, 0), 'upper_p': ('w', -30, -50, 0), 'thigh_p': ('w', -16, 0, 0)}, 12: aim_pose()}, loop=False)
    fl = lambda k: {'root': ('loc', 0, .02 * k, 0), 'spine': ('w', -4, 0, 0), 'upper_p': ('w', -10, -52 - 5 * k, 0), 'upper_n': ('w', -10, 52 + 5 * k, 0), 'fore_p': ('w', -26, -10, 0), 'fore_n': ('w', -26, 10, 0), 'thigh_p': ('w', -22 - 4 * k, 0, 0), 'shin_p': ('w', 40, 0, 0), 'thigh_n': ('w', 4 + 4 * k, 0, 0), 'shin_n': ('w', 26, 0, 0), 'foot_p': ('w', 24, 0, 0), 'foot_n': ('w', 24, 0, 0)}
    action(arm, 'Hover', 40, {0: fl(0), 10: fl(1), 20: fl(0), 30: fl(-1), 40: fl(0)})          # coming down in the light beam
    zap = lambda k: {'root': ('loc', 0, .10 * k, 0), 'spine': ('w', -14 * k, 0, 0), 'head': ('w', -14 * k, 0, 0), 'upper_p': ('w', -20, -95 * k, 0), 'upper_n': ('w', -20, 95 * k, 0), 'thigh_p': ('w', 0, -16 * k, 0), 'thigh_n': ('w', 0, 16 * k, 0)}
    action(arm, 'Beamed', 20, {0: zap(0), 6: zap(1), 20: zap(1.1)}, loop=False)                # beaten: arms out, whisked up into the light
    action(arm, 'Fall', 10, {0: fl(0), 10: fl(1)})

if __name__ == '__main__':
    from export_table import material_table
    out = sys.argv[-1]; tab = os.path.join(out, 'CharacterMaterials.json'); T = json.load(open(tab)); have = {m['name'] for m in T['materials'] if not m['name'].startswith('Grey_')}
    T['materials'] = [m for m in T['materials'] if m['name'] in have]; seen = set()
    for kind in KIND:
        reset()
        for a in list(bpy.data.actions): bpy.data.actions.remove(a)
        arm, mesh = build_grey(kind); grey_actions(arm); export_fbx(os.path.join(out, 'Grey' + kind + '.fbx'), arm, mesh)
        for e in material_table(mesh):
            if e['name'] not in seen: seen.add(e['name']); T['materials'].append(e)
        print('EXPORTED', kind, tri_count([mesh]), len(mesh.data.materials))
    json.dump(T, open(tab, 'w'), indent=1)
