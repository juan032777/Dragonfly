# Every moving thing in the cave as see-through pictures. python3 sprites.py <group>
import sys, os, json, math; sys.path.insert(0, '/tmp/gr/map'); sys.path.insert(0, '/home/claude/dragonfly/unity/Tools/art'); GRP = sys.argv[1]; OUT = '/tmp/gr/cave/spr/'; os.makedirs(OUT, exist_ok=True)
import cave3d as Q; from cave3d import *; import shr
PX = 2.4                       # pixels per game unit
class T3(S3):
    def m(s, x, h): return x / U, h / U
SOFT = [1.]
M0 = Q.M
def M(c, glow=0, *a, **k): return M0(c, glow * SOFT[0], *a, **k)
Q.M = M
def scene(): Q.MA.clear(); start(); s = T3(5); s.dk = 1; return s
def box(x0, x1, y0, y1, z0, z1, m): 
    b = .08; me = bpy.data.meshes.new('b'); f = [(x0 + b, y0 + b, z0), (x1 - b, y0 + b, z0), (x1 - b, y1 - b, z0), (x0 + b, y1 - b, z0), (x0, y0, z0 + b), (x1, y0, z0 + b), (x1, y1, z0 + b), (x0, y1, z0 + b), (x0, y0, z1), (x1, y0, z1), (x1, y1, z1), (x0, y1, z1)]; me.from_pydata([uu(*p) for p in f], [], [(0, 1, 2, 3), (0, 4, 5, 1), (1, 5, 6, 2), (2, 6, 7, 3), (3, 7, 4, 0), (4, 8, 9, 5), (5, 9, 10, 6), (6, 10, 11, 7), (7, 11, 8, 4)]); return obj(me, m)
def shoot_(name, w, h, ax, ay, tilt=9, spp=24, fill=1.0):
    """w x h in units; ax, ay = where the point (0,0) sits from the top left, in units."""
    S = shr.S; world('#8f96e0', .62 * fill)
    def sun(e, c, d, ang=.3): l = bpy.data.lights.new('s', 'SUN'); l.energy = e; l.color = hx(c); l.angle = ang; o = bpy.data.objects.new('s', l); S.collection.objects.link(o); o.rotation_euler = V(uu(*d)).to_track_quat('-Z', 'Y').to_euler()
    sun(3.0 * fill, '#dfe2ff', (.45, -1, 1.05)); sun(1.1 * fill, '#e2ccff', (-1, -.25, .7), .6); sun(1.6, '#a9d4ff', (.3, -.5, -1), .5)
    c = bpy.data.cameras.new('c'); o = bpy.data.objects.new('c', c); S.collection.objects.link(o); S.camera = o; c.type = 'ORTHO'; c.ortho_scale = max(w, h) / U; a = math.radians(tilt); D_ = V(uu(0, -math.sin(a), math.cos(a))); t = V(uu((w / 2 - ax) / U, (ay - h / 2) / U, 0)); o.location = t - D_ * 60; o.rotation_euler = D_.to_track_quat('-Z', 'Y').to_euler(); c.clip_end = 300
    R = S.render; R.engine = 'CYCLES'; S.cycles.samples = spp; S.cycles.use_denoising = True; S.cycles.max_bounces = 3; R.film_transparent = True; R.resolution_x = round(w * PX); R.resolution_y = round(h * PX); S.view_settings.view_transform = 'Standard'; R.image_settings.file_format = 'PNG'; R.image_settings.color_mode = 'RGBA'; R.filepath = OUT + name + '.png'; bpy.ops.render.render(write_still=True); json.dump([ax, ay], open(OUT + name + '.json', 'w')); print('SPR', name, flush=True)
def wipe():
    for o in list(shr.S.collection.objects):
        if o.type in ('CAMERA',) or o.name.startswith('s'): bpy.data.objects.remove(o)
if GRP == 'flex':
    from kit import reset; import rig_flex_e as E; from mathutils import Matrix
    reset(); [bpy.data.objects.remove(o) for o in list(bpy.data.objects)]; arm, mesh = E.build(); E.flex_e_actions(arm); shr.S = bpy.context.scene; S = shr.S; [setattr(t, 'mute', True) for t in arm.animation_data.nla_tracks]
    hold = bpy.data.objects.new('hold', None); S.collection.objects.link(hold); arm.parent = hold; k = 1.18; hold.rotation_euler = (0, 0, math.radians(90 - 20)); hold.scale = (k, k, k)
    if mesh.parent is None: mesh.parent = hold
    dg = lambda: bpy.context.evaluated_depsgraph_get()
    def use(c, f):
        ac = bpy.data.actions[c]; arm.animation_data.action = ac
        try: arm.animation_data.action_slot = ac.slots[0]
        except Exception: pass
        S.frame_set(int(f), subframe=f - int(f))
    ARM = ['upper_p', 'fore_p', 'hand_p']; use('Fire', 3); aim = {n: arm.pose.bones[n].matrix_basis.copy() for n in ARM if n in arm.pose.bones}; first = [1]
    def rest(): bpy.context.view_layer.update(); e = mesh.evaluated_get(dg()); m = e.to_mesh(); z = min((e.matrix_world @ v.co).z for v in m.vertices); e.to_mesh_clear(); return z
    use('Idle', 0); z0 = rest(); hold.location.z -= z0; print('foot', z0, 'height', max((mesh.evaluated_get(dg()).matrix_world @ v.co).z for v in mesh.evaluated_get(dg()).to_mesh().vertices))
    def snap(n, c, f, gun=False):
        use(c, f)
        if gun:
            arm.animation_data.action = None
            for b, m in aim.items(): arm.pose.bones[b].matrix_basis = m
            bpy.context.view_layer.update()
        if first[0]: shoot_(n, 104, 104, 52, 92, spp=20); first[0] = 0
        else: S.render.filepath = OUT + n + '.png'; bpy.ops.render.render(write_still=True); json.dump([52, 92], open(OUT + n + '.json', 'w')); print('SPR', n, flush=True)
    if 'gun' not in sys.argv: [snap(f'flex_run{i}', 'Run', i * 20 / 12) for i in range(12)]
    for i in range(12): snap(f'flex_rf{i}', 'Run', i * 20 / 12, True)
    for i in range(6): snap(f'flex_idle{i}', 'Idle', i * 10)
    snap('flex_fire', 'Fire', 3); snap('flex_jump', 'Jump', 10); snap('flex_jf', 'Jump', 10, True); snap('flex_dj', 'DoubleJump', 4); snap('flex_fall0', 'Fall', 0); snap('flex_fall1', 'Fall', 5)
if GRP == 'nyx':
    from kit import reset; import rig_nyx_d as E
    reset(); [bpy.data.objects.remove(o) for o in list(bpy.data.objects)]; arm, mesh = E.build(); E.nyx_d_actions(arm); shr.S = bpy.context.scene; S = shr.S; [setattr(t, 'mute', True) for t in arm.animation_data.nla_tracks]; hold = bpy.data.objects.new('hold', None); S.collection.objects.link(hold); arm.parent = hold; hold.rotation_euler = (0, 0, math.radians(180 - 90 + 90 + 14)); hold.scale = (.92,) * 3
    if mesh.parent is None: mesh.parent = hold
    ac = bpy.data.actions['Hover']; arm.animation_data.action = ac; print('range', ac.frame_range)
    try: arm.animation_data.action_slot = ac.slots[0]
    except Exception: pass
    n1 = ac.frame_range[1] - ac.frame_range[0]; S.frame_set(0); bpy.context.view_layer.update(); e = mesh.evaluated_get(bpy.context.evaluated_depsgraph_get()); q = [e.matrix_world @ v.co for v in e.to_mesh().vertices]; print('NYX', [(round(min(v[i] for v in q), 2), round(max(v[i] for v in q), 2)) for i in range(3)])
    if 'face' in sys.argv:
        hold.rotation_euler = (0, 0, math.radians(194 - 62)); bpy.context.view_layer.update(); ae = arm.evaluated_get(bpy.context.evaluated_depsgraph_get()); pb = ae.pose.bones['head']; hb = ae.matrix_world @ ((pb.head + pb.tail) / 2); print('HEAD', hb); PX = 9; shoot_('nyx_face', 46, 46, 23 - (hb.x + .75) * U, 23 + (hb.z + .16) * U, tilt=4, spp=40); sys.exit()
    for i in range(8):
        S.frame_set(int(ac.frame_range[0] + n1 * i / 8))
        if i == 0: shoot_('nyx0', 230, 130, 130, 75, spp=20)
        else: S.render.filepath = OUT + f'nyx{i}.png'; bpy.ops.render.render(write_still=True); json.dump([130, 75], open(OUT + f'nyx{i}.json', 'w'))
if GRP == 'echo':
    def e(n, **k): s = scene(); s.lamp_ = lambda *a, **q: None; s.echo(0, 0, 1.0, **k); shoot_(n, 380, 290, 190, 160, tilt=2)
    for i in range(8): e(f'echo{i}', flap=.2 + 1.35 * math.sin(i / 8 * math.tau), mouth=.12)
    e('echo_scream0', flap=.9, mouth=2.3); e('echo_scream1', flap=1.15, mouth=2.7); e('echo_stun', flap=-1.7, mouth=.8, tilt=0)
if GRP == 'things':
    def mk(n, f, w, h, ax, ay, **k): s = scene(); lp = s.lamp_; s.lamp_ = lambda *a, **q: None; f(s, lp); shoot_(n, w, h, ax, ay, **k)
    SOFT[0] = .55
    for n, on in (('on', True), ('off', False)): mk('capg_' + n, lambda s, l: s.cap(0, 0, 1, on), 130, 110, 65, 98); mk('capb_' + n, lambda s, l: s.cap(0, 0, 1, on, True), 130, 100, 65, 88)
    SOFT[0] = 1.
    for i in range(4): mk(f'bat{i}', lambda s, l: s.bat(0, 0, 1.0, flap=.5 * math.sin(i / 4 * math.tau) + .1), 140, 96, 70, 52)
    mk('sleepy0', lambda s, l: s.bat(0, 38, 1.55, '#c98aae', '#9a6088', sleepy=True), 110, 120, 55, 110); mk('sleepy1', lambda s, l: s.bat(0, 48, 1.55, '#c98aae', '#9a6088', flap=.75), 210, 150, 105, 130)
    for i in range(4):
        def f(s, l, i=i): s.spider(0, 0, .95)
        s = scene(); s.lamp_ = lambda *a, **q: None; ob0 = set(bpy.data.objects); s.spider(0, 0, .95)
        legs = [o for o in bpy.data.objects if o not in ob0 and len(o.data.polygons) < 20 and o.data.materials and o.data.materials[0].name in [m.name for k_, m in Q.MA.items() if k_[0] == '#5f2247']]
        for j, o in enumerate(legs): o.rotation_euler = (0, .10 * math.sin(i / 4 * math.tau + j * 1.9), .07 * math.cos(i / 4 * math.tau + j * 1.9))
        for o in set(bpy.data.objects) - ob0 - set(legs): o.location.z += .05 * math.sin(i / 4 * math.tau * 2)
        shoot_(f'spider{i}', 110, 70, 55, 60)
    mk('conch', lambda s, l: s.conch(0, 0, 45, 1.0), 170, 170, 85, 85, tilt=0)
    mk('tite', lambda s, l: s.tite(0, 0, 85, 24), 60, 110, 30, 14); mk('tite_hot', lambda s, l: s.tite(0, 0, 85, 24, True), 60, 110, 30, 14); mk('titeB', lambda s, l: s.tite(0, 0, 175, 48), 120, 210, 60, 18)
    for n, on in (('off', 0), ('on', 1)): mk('lamp_' + n, lambda s, l: (put('Lantern', (-.62, 0, .6), 180, 1.25), put('LanternLight', (-.62, 0, .6), 180, 1.25) if on else None, blob((.02, 2.08, .45), (.34, .40, .32), M('#ffcf6a', 1.3) if on else M('#6a6a80'), sub=2)), 90, 110, 45, 98)
    mk('chest0', lambda s, l: (put('Chest', (0, 0, 0), 180, 1.1), put('ChestLid', (0, .87, .1), 180, 1.1)), 80, 70, 40, 60)
    def open_(s, l): put('Chest', (0, 0, 0), 180, 1.1); o = put('ChestLid', (0, 0, 0), 180, 1.1); o.matrix_world = Matrix.Translation(uu(0, 1.02, 1.05)) @ Matrix.Rotation(math.radians(-70), 4, 'X') @ Matrix.Rotation(math.radians(180), 4, 'Z') @ Matrix.Scale(1.1, 4); blob((0, .95, .2), (.85, .28, .5), M('#ffd257', 1.0), sub=2, rough=.3)
    mk('chest1', open_, 90, 100, 45, 88)
    mk('crys', lambda s, l: s.crystal(0, 0, .95), 80, 90, 40, 78); mk('spike0', lambda s, l: s.crystal(0, 0, .52), 46, 52, 23, 44); mk('spike1', lambda s, l: s.crystal(0, 0, .44, True, .16), 46, 52, 23, 44); mk('spike2', lambda s, l: s.crystal(0, 0, .60, True, -.12), 50, 58, 25, 50)
    def gl(s, l): 
        s.rock(-49, 49, -15, 0, -1.3, 1.6, top=False, taper=.35, seed=4); [o.data.materials.clear() or o.data.materials.append(M('#2fcfc2', .28, .2)) for o in bpy.data.objects if o.type == 'MESH' and len(o.data.polygons) > 30]; s.crystal(-34, -2, .24); s.crystal(36, -2, .2)
    mk('gledge', gl, 124, 60, 62, 28)
    for n, on in (('off', 0), ('on', 1)):
        def cr(s, l): s.rock(-45, 45, -20, 0, -1.3, 1.6, top=False, taper=.35, seed=9); [o.data.materials.clear() or o.data.materials.append(M('#b9a4ff' if on else '#8069cf', 'x' and (.30 if on else .06), .3)) for o in bpy.data.objects if o.type == 'MESH' and len(o.data.polygons) > 30]; s.crystal(-32, -2, .22, bool(on)); s.crystal(34, -2, .26, bool(on))
        mk('crum_' + n, cr, 116, 64, 58, 30)
    mk('root', lambda s, l: ([tube([(-2.17, -.2 - .1 * abs(i), i * .42), (0, -.18 - .08 * abs(i), i * .42), (2.17, -.2 - .1 * abs(i), i * .42)], [.21, .25, .2], M(('#8fbf5a', '#7aa84c')[i % 2]), 8) for i in range(-2, 3)], [blob((x, .05, -.7), (.3, .12, .2), M('#a9d873'), sub=1) for x in (-1.7, -.6, .9, 1.8)]), 150, 50, 75, 22)
    mk('door', lambda s, l: ([box(-.86, .86, .05 + k * 1.36, 1.38 + k * 1.36, -.55, 1.6, M(('#8d66bd', '#7d58ab')[k % 2])) for k in range(6)], [box(-.93, .93, y, y + .16, -.62, 1.6, M('#5a3b83')) for y in (1.30, 5.38)], blob((0, 3.72, -.62), (.66, .56, .18), M('#2fe6d2', 1.0), sub=3, cut=0), tube([(0, 2.95, -.66), (0, 3.75, -.66)], [.15, .12], M('#d8fff6', .5), 8)), 90, 290, 45, 270)
    s = scene(); s.rock(-60, 60, -50, 0, -1.6, 2.2, seed=3); shoot_('brk', 140, 100, 70, 40)
    for i in range(3): mk(f'moss{i}', lambda s, l: blob((0, .05, 0), (.42, .20 + .05 * i, .4), M(('#69bd50', '#7fd060', '#58a848')[i], .08), sub=2, rough=.3, seed=i + 2), 36, 24, 18, 16)
    for i in range(4): mk(f'grav{i}', lambda s, l: blob((0, .10, 0), (.20 + .03 * (i % 3), .16, .2), M(('#e8dfc0', '#d0c4a0', '#f4ecd2', '#bfb290')[i], .05), sub=1, rough=.45, seed=i + 5), 22, 18, 11, 12)
    def carv(s, l):
        P = [(math.sin(i * math.pi / 5) * (.86 if i % 2 == 0 else .42), math.cos(i * math.pi / 5) * (.86 if i % 2 == 0 else .42)) for i in range(10)]; vs = [uu(x * .8, y * .8, z) for z in (-.22, .22) for x, y in P] + [uu(0, 0, -.38), uu(0, 0, .38)]; fs = [(i, (i + 1) % 10, 20) for i in range(10)] + [(10 + (i + 1) % 10, 10 + i, 21) for i in range(10)] + [(i, 10 + i, 10 + (i + 1) % 10, (i + 1) % 10) for i in range(10)]; me = bpy.data.meshes.new('s'); me.from_pydata(vs, [], fs); obj(me, M('#ffc92e', .45, .25)); 
    mk('carv', carv, 64, 64, 32, 32, tilt=4)
    for i in range(4): mk(f'moth{i}', lambda s, l: ([poly([(0, .02, 0), (d * .16, .30, 0), (d * (.46 - .11 * abs(i - 1.5)), .34, 0), (d * (.40 - .10 * abs(i - 1.5)), -.02, 0), (d * .12, -.05, 0)], M('#fff6cf', .75)) for d in (-1, 1)], [poly([(0, -.02, .02), (d * (.30 - .07 * abs(i - 1.5)), -.10, .02), (d * (.22 - .05 * abs(i - 1.5)), -.32, .02), (d * .06, -.22, .02)], M('#ffe3a0', .6)) for d in (-1, 1)], tube([(0, .22, -.05), (0, -.24, -.05)], [.05, .03], M('#b98a50', .2), 6)), 34, 30, 17, 15, tilt=0)
    s = scene(); s.rock(-22, 22, 0, 480, -1.8, 2.4, top=False, seed=8); shoot_('bwall', 80, 520, 40, 500)
    for i, (a, b) in enumerate(((14640, 14690), (14990, 15040))): s = scene(); s.rock(-25, 25, 0, 145, -1.6, 4, top=False, seed=20 + i); shoot_(f'fake{i}', 76, 170, 38, 158)
