# The bucket crabs of level 2 (claude/level-2-final-plan.md, part 3): beach crabs who guard the sandcastle with toy buckets for helmets.
# Usage: python3 props_bucketcrab.py <folder>      Unity metres, y up, feet at y 0, they look to -z. About 1.9 m wide with claws, 1.5 m high with the bucket. Own colours: Crab_Materials.json
# In parts, so everything can move; PARTS says where each part goes (made for the +x side, mirror with scale x -1 for the other):
#   CrabBody (shell, mouth, cheeks)   CrabEye (stalk and eye, origin at its foot) + CrabBrow (turn it: angry, shocked, sad)   CrabArm (shoulder to wrist)   CrabClaw + CrabThumb (thumb turns round its origin: snap!)   CrabLeg
#   CrabBucketGreen / Blue / Yellow (sits on the shell, flies off on the first hit)   CrabSpade (toy spade the guards hold)   CrabSandball (what he throws)
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, props_wave as W
from props_wave import M
from mathutils import Vector, Euler
W.PRE = 'Crab_'
COL = {'r0': '#c93a2a', 'r1': '#e24c34', 'r2': '#f4694a', 'r3': '#ff8a66', 'cream': '#ffe2bd', 'cream2': '#f6c99a', 'white': ('#ffffff', .3), 'pup': '#1c1420', 'mouth': '#6d1f22', 'cheek': '#ffab8a', 'bgrn': '#3cc46a', 'bgrn2': '#279a50', 'bred': '#ef4136', 'bred2': '#c92f2b', 'bblue': '#2fa4ec', 'bblue2': '#1f7cc4', 'byel': '#ffc830', 'byel2': '#e39f16', 'grip': '#fff4dc', 'gold': ('#ffd23f', .2), 'wood': '#c08a52', 'sand': '#f0c57c', 'sand2': '#dba75a'}
W.COL.clear(); W.COL.update({k: v if isinstance(v, tuple) else (v, 0) for k, v in COL.items()}); T = math.tau
PARTS = dict(body=(0, .52, 0), eye=(.21, .30, -.44), arm=(.60, .02, -.22), legs=[(.52, -.10, .02), (.50, -.10, .24), (.40, -.10, .44)], bucket=(0, .26, .06))
def tube(b, pts, r, col, n=7):
    r = r if hasattr(r, '__len__') else [r] * len(pts); P = [Vector(p) for p in pts]; n0 = len(b.v)
    for i, p in enumerate(P):
        d = (P[min(i + 1, len(P) - 1)] - P[max(i - 1, 0)]).normalized(); a = d.cross(Vector((0, 1, 0)) if abs(d.y) < .9 else Vector((1, 0, 0))).normalized(); c = d.cross(a)
        for q in range(n): e = q / n * T; b.v.append(W.uu(*(p + (a * math.cos(e) + c * math.sin(e)) * r[i]))); b.uv.append((0, 0))
    k = lambda i: col if isinstance(col, str) else col[i % len(col)]
    for i in range(len(P) - 1): b.f += [((n0 + i * n + q, n0 + i * n + (q + 1) % n, n0 + (i + 1) * n + (q + 1) % n, n0 + (i + 1) * n + q), k(i)) for q in range(n)]
    b.f += [(tuple(range(n0 + n - 1, n0 - 1, -1)), k(0)), (tuple(range(n0 + (len(P) - 1) * n, n0 + len(P) * n)), k(len(P) - 2))]
def shade(b, fn, n0):
    """Colour by place: fn(x, y, z) on the middle of each new face."""
    for i in range(n0, len(b.f)): f = b.f[i][0]; c = sum((Vector(b.v[q]) for q in f), Vector()) / len(f); b.f[i] = (f, fn(c.x, c.z, c.y))
def slit(b, n0, m0, at, nrm):
    """Cuts the faces from n0 on along a flat plane (x, y, z in Unity metres), so two colours meet in a clean line and not in a zigzag."""
    import bmesh; bm = bmesh.new(); vs = [bm.verts.new(v) for v in b.v[m0:]]; [bm.faces.new([vs[i - m0] for i in f[0]]) for f in b.f[n0:]]; bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=W.uu(*at), plane_no=W.uu(*nrm), dist=1e-5); bmesh.ops.triangulate(bm, faces=bm.faces[:]); bm.verts.index_update()
    del b.v[m0:], b.f[n0:], b.uv[m0:]; b.v += [v.co.copy() for v in bm.verts]; b.uv += [(0, 0)] * len(bm.verts); b.f += [(tuple(v.index + m0 for v in f.verts), 'r1') for f in bm.faces]; bm.free()
def body(b):
    n0 = len(b.f); m0 = len(b.v); b.lump((0, 0, 0), (.80, .44, .58), 'r1', 3, .03)
    for i in range(m0, len(b.v)): v = b.v[i]; k = 1 + .10 * max(0, v[2]) / .44; b.v[i] = (v[0] * (1.0 if v[2] < 0 else k), v[1], v[2] * (.80 if v[2] < 0 else 1))
    slit(b, n0, m0, (0, -.10, 0), (0, 1, 0)); slit(b, n0, m0, (0, .12, 0), (0, 1, 0)); shade(b, lambda x, y, z: 'cream' if y < -.10 else 'r2' if y > .12 else 'r1', n0)
    for x, z, s in ((.42, .16, .11), (-.45, .12, .13), (.24, .38, .09), (-.18, .42, .10), (.58, -.02, .07), (-.62, -.05, .08)): b.lump((x, .40 * math.sqrt(max(.02, 1 - (x / .86) ** 2 - (z / .62) ** 2)) + .01, z), (s, .05, s), 'r3', 1, .1)
    for s in (-1, 1):
        for i in range(3): b.lump((s * (.66 + .07 * i), .14 - .10 * i, -.10 + .16 * i), (.12, .07, .08), 'r3', 1, .05)
        b.lump((s * .36, -.03, -.53), (.10, .065, .05), 'cheek', 1, 0)
    # a grumpy mouth with one tooth
    p = [(-.17, -.135, -.545), (-.09, -.085, -.575), (0, -.07, -.585), (.09, -.085, -.575), (.17, -.135, -.545)]; tube(b, p, [.022, .034, .038, .034, .022], 'mouth', 5); b.lump((.07, -.13, -.585), (.03, .045, .02), 'white', 0, 0)
def eye(b): tube(b, [(0, -.06, .02), (.02, .10, -.02), (.02, .17, -.03)], [.055, .05, .05], 'r1', 6); b.lump((.02, .28, -.05), (.155, .17, .15), 'white', 2, 0); b.lump((.0, .275, -.19), (.055, .078, .03), 'pup', 1, 0); b.lump((.02, .31, -.215), (.018, .022, .012), 'white', 0, 0)
def brow(b): tube(b, [(-.15, -.035, 0), (0, .02, -.03), (.15, .03, .05)], [.028, .044, .026], 'r0', 5)
BROW = (.02, .435, -.14)
def arm(b): tube(b, [(-.10, 0, .02), (.16, -.04, -.10), (.30, .06, -.26)], [.10, .125, .09], ['r1', 'r2'], 7); b.lump((.31, .08, -.28), (.12, .12, .12), 'r3', 1, .05)
WRIST = (.31, .12, -.30)
def claw(b):
    """Origin at the wrist, pointing up."""
    n0 = len(b.f); m0 = len(b.v); b.lump((0, .23, 0), (.24, .27, .17), 'r2', 2, .05); slit(b, n0, m0, (0, .16, 0), (0, 1, 0)); shade(b, lambda x, y, z: 'cream' if y < .16 else 'r2', n0); tube(b, [(.09, .36, 0), (.17, .56, 0), (.11, .75, 0), (-.03, .84, 0)], [.13, .115, .075, .012], ['r2', 'r2', 'r3'], 7)
    for y, x in ((.55, .06), (.66, .045)): b.lump((x, y, 0), (.045, .04, .04), 'cream', 0, 0)
def thumb(b): tube(b, [(0, -.03, 0), (-.05, .13, 0), (-.02, .27, 0), (.07, .36, 0)], [.095, .085, .055, .01], ['r2', 'r3', 'r3'], 7); b.lump((.035, .17, 0), (.04, .04, .035), 'cream', 0, 0)
THUMB = (-.13, .37, 0)
def leg(b): tube(b, [(-.06, .02, 0), (.24, .14, .03), (.40, -.08, .05), (.46, -.42, .06)], [.07, .072, .055, .012], ['r1', 'r2', 'r0'], 6)
def bucket(b, c):
    """Upside down: narrow on top, a rim over the eyes, castle marks round it, the handle hangs down as a chin strap."""
    n = 14; prof = [(.53, .02), (.53, .10), (.485, .10), (.40, .62), (.36, .655), (.0, .655)]; n0 = len(b.v)
    for r, y in prof[:-1]:
        for q in range(n): e = q / n * T; b.v.append(W.uu(math.cos(e) * r, y, math.sin(e) * r)); b.uv.append((0, 0))
    for i in range(len(prof) - 2):
        for q in range(n): b.f.append(((n0 + i * n + q, n0 + i * n + (q + 1) % n, n0 + (i + 1) * n + (q + 1) % n, n0 + (i + 1) * n + q), c + '2' if i in (0, 1) else c))
    b.f.append((tuple(n0 + 4 * n + q for q in range(n)), c + '2')); b.lump((0, .66, 0), (.13, .035, .13), c, 1, 0)
    n1 = len(b.v); P5 = [(0, .37, -.50)] + [(math.sin(q * T / 10) * .15 * (1 if q % 2 == 0 else .45), .37 + math.cos(q * T / 10) * .15 * (1 if q % 2 == 0 else .45), -.445 + .16 * math.cos(q * T / 10) * .15) for q in range(10)]
    for x, y, z in P5: b.v.append(W.uu(x, y, z)); b.uv.append((0, 0))
    b.f += [((n1, n1 + 1 + q, n1 + 1 + (q + 1) % 10), 'gold') for q in range(10)]          # a gold star: the badge
    for s in (-1, 1): b.lump((s * .52, .09, -.02), (.055, .065, .065), 'grip', 1, 0)
    tube(b, [(math.cos(e) * .56, .08 - math.sin(e) * .60, -.16 - .40 * math.sin(e)) for e in [math.pi * q / 10 for q in range(11)]], .022, 'grip', 5)
def spade(b): tube(b, [(0, 0, 0), (0, 1.25, 0)], [.045, .045], 'wood', 6); tube(b, [(-.15, 1.30, 0), (.15, 1.30, 0)], .055, 'bred', 6); n0 = len(b.f); b.lump((0, -.22, 0), (.21, .29, .055), 'bred', 2, 0); b.lump((0, -.02, 0), (.08, .09, .07), 'bred2', 1, 0)
def ball(b): b.lump((0, 0, 0), (.24, .23, .24), ['sand', 'sand', 'sand2'], 2, .12)
SET = {'CrabBody': (body, 1), 'CrabEye': (eye, 2), 'CrabBrow': (brow, 2), 'CrabArm': (arm, 3), 'CrabClaw': (claw, 4), 'CrabThumb': (thumb, 5), 'CrabLeg': (leg, 6), 'CrabBucketGreen': (lambda b: bucket(b, 'bgrn'), 7), 'CrabBucketBlue': (lambda b: bucket(b, 'bblue'), 7), 'CrabBucketYellow': (lambda b: bucket(b, 'byel'), 7), 'CrabSpade': (spade, 8), 'CrabSandball': (ball, 9)}
def make(n): b = M(SET[n][1]); SET[n][0](b); return b
def crab(at, yaw=0, k=1.0, buck='Blue', arms=(20, 20), snap=(0, 0), look=0, blink=0, tilt=0, spade_=False, ball_=False, brows=0, wide=1.0, raise_=(0, 0), lean=0, step=0, bucket_at=None):
    """Puts a whole crab together from its parts (this is also how to do it in the game). Degrees. arms: how far each claw is lifted (left, right); snap: how far each thumb is open."""
    E = lambda n, p, par, rot=(0, 0, 0), s=(1, 1, 1): (lambda o: (setattr(o, 'parent', par), setattr(o, 'location', W.uu(*p)), setattr(o, 'rotation_euler', Euler([math.radians(q) for q in rot])), setattr(o, 'scale', s), o)[-1])(make(n).obj(n) if n else mt())
    def mt(): o = bpy.data.objects.new('e', None); bpy.context.collection.objects.link(o); return o
    root = mt(); root.location = W.uu(*at); root.rotation_euler = (0, 0, math.radians(yaw)); root.scale = (k,) * 3; B = E('CrabBody', PARTS['body'], root, (lean, 0, 0))
    for i, s in enumerate((-1, 1)):
        x = lambda p: (p[0] * s, p[1], p[2]); m = (s, 1, 1); e = E('CrabEye', x(PARTS['eye']), B, (blink, look * s, s * 8), (s * wide, wide, wide)); E('CrabBrow', (BROW[0], BROW[1] + (.07 if brows else 0), BROW[2]), e, (0, brows, 0)); A = E('CrabArm', x(PARTS['arm']), B, (0, -raise_[i], 0), m); h = E(None, WRIST, A, (0, -arms[i] * .0, 0)); C = E('CrabClaw', WRIST, A, (arms[i] - 40, 18 - arms[i] * .25, 10)); E('CrabThumb', THUMB, C, (0, -snap[i], 0))
        if spade_ and s > 0: E('CrabSpade', (.0, .05, -.05), C, (40 - arms[i], 0, 0))
        if ball_ and s < 0: E('CrabSandball', (.0, 1.0, 0), C)
        for j, p in enumerate(PARTS['legs']): E('CrabLeg', x(p), B, (0, 8 * math.sin(step + j * 2 + i * 3), s * (10 + j * 24)), m)
    if buck and not bucket_at: E('CrabBucket' + buck, PARTS['bucket'], B, (tilt, tilt * .6, 0))
    elif buck: E('CrabBucket' + buck, bucket_at[0], root, bucket_at[1])
    return root
if __name__ == '__main__':
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); rep = {}
    for n in SET:
        bpy.ops.wm.read_factory_settings(use_empty=True); b = make(n); b.obj(n); rep[n] = sum(len(f[0]) - 2 for f in b.f); bpy.ops.object.select_all(action='SELECT'); bpy.ops.export_scene.fbx(filepath=os.path.join(out, n + '.fbx'), use_selection=True, axis_forward='-Z', axis_up='Y', apply_scale_options='FBX_SCALE_ALL', bake_space_transform=True, mesh_smooth_type='FACE')
    json.dump({'materials': [{'name': 'Crab_' + n, 'color': c, 'glow': e} for n, (c, e) in W.COL.items()], 'parts': dict(PARTS, wrist=WRIST, thumb=THUMB, brow=BROW)}, open(os.path.join(out, 'Crab_Materials.json'), 'w'), indent=1); print(json.dumps(rep))
