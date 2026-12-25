# The cave's rock as one long 3D place, filmed straight from the side in tiles. python3 terrain.py [test|all] 
import sys, json, os, time; sys.path.insert(0, '/tmp/gr/map'); sys.argv = [sys.argv[0]] + sys.argv[1:]; ARG = sys.argv[1:]
import cave3d as Q; from cave3d import *; import shr
L = json.load(open('/tmp/gr/cave/level.json')); PX = 1.4; TW = 1024; OUT = '/tmp/gr/cave/tiles_raw/'; os.makedirs(OUT, exist_ok=True); TILT = 9.
BANDS = [(-260, 4300, -330, 720), (4300, 7900, -330, 1200), (7900, 15130, -330, 800), (15130, 16240, -330, 1700), (16240, 18560, 640, 1760)]
class T3(S3):
    def m(s, x, h): return x / U, h / U
start(); s = T3(3); r = s.rn
for i, q in enumerate(L['solids']):
    if q.get('brk') or q.get('door'): continue
    s.n = i % 17; x0, x1, h0, h1 = q['x0'], q['x1'], q['h0'], q['h1']; thin = q.get('thin') or h1 - h0 < 60
    if q.get('roof'):
        s.rock(x0, x1, h0, min(h1, h0 + 260), under=True, top=False, seed=i)
        for k in range(int((x1 - x0) / 85)): s.tite(r.uniform(x0 + 15, x1 - 15), h0 + 10, r.uniform(12, 52), r.uniform(9, 19), z=r.uniform(-1.2, .8))
    else: s.rock(x0, x1, max(h0, h1 - 560), h1, z0=-1.6, z1=3.0 if x1 - x0 < 130 else 6.5, seed=i, taper=.22 if thin else 0, top=not q.get('wall'))
for i, (x, w, h) in enumerate(L['ledges']): s.n = i; s.ledge(x, w, h, 27)
# hanging roots, crystals along the high road, sea things near the start
def vine(x, h, l):
    X, Y = s.m(x, h); z = r.uniform(-.6, 3); P = [(X + .18 * math.sin(k * 1.1 + x), Y - l / U * k / 6, z) for k in range(7)]; tube(P, [.07, .06, .06, .05, .04, .03, .01], M('#4f8a5c'), 5); [blob((P[k][0] + d * .16, P[k][1], z), (.17, .06, .10), M(r.choice(('#5fa866', '#4f9470'))), sub=1) for k in range(1, 6) for d in (-1, 1)]
for q in L['solids']:
    if q.get('roof'): [vine(r.uniform(q['x0'] + 20, q['x1'] - 20), q['h0'] + 6, r.uniform(40, 150)) for _ in range(int((q['x1'] - q['x0']) / 330))]
for x in range(4560, 7600, 210): s.crystal(x + r.uniform(-60, 60), 462, r.uniform(.45, .8), False); 
[s.crystal(x, 460 + 0, r.uniform(.4, .75), True, r.uniform(-.2, .2)) for x in (4800, 5330, 5800, 6120, 6460, 6880, 7180)]
def coral(x, h, k, c):
    X, Y = s.m(x, h)
    for i in range(6): a = math.radians(90 + (i - 2.5) * 22); l = k * r.uniform(.8, 1.3); tube([(X, Y, 2.0), (X + math.cos(a) * l * .5, Y + math.sin(a) * l * .6, 2.0), (X + math.cos(a) * l * .8, Y + math.sin(a) * l, 2.0)], [.12, .11, .09], M(c), 6); blob((X + math.cos(a) * l * .8, Y + math.sin(a) * l, 2.0), (.13, .13, .13), M(c), sub=1)
for x, h, k, c in ((90, 0, 1.1, '#e0607a'), (245, 0, .8, '#e89a50'), (560, 0, .9, '#e0607a'), (15300, 60, 1.0, '#e0607a'), (15760, 60, 1.2, '#e89a50'), (15480, 60, .8, '#d86a9a')): coral(x, h, k, c)
s.fish(17330, 1230, .85); [blob((*[(16460 + i * 90) / U, 908 / U], 2.5), (r.uniform(.6, 1.4), r.uniform(.4, .9), 1), M(r.choice(ROCKS)), sub=1, rough=.5, seed=i) for i in range(5)]
print('objects', len(bpy.data.objects))
S_ = shr.S; world('#7f86d8', .55)
def sun(e, c, d, ang=.25): l = bpy.data.lights.new('s', 'SUN'); l.energy = e; l.color = hx(c); l.angle = ang; o = bpy.data.objects.new('s', l); S_.collection.objects.link(o); o.rotation_euler = V(uu(*d)).to_track_quat('-Z', 'Y').to_euler()
sun(2.5, '#c3caff', (.45, -1, 1.05)); sun(1.0, '#d8b8ff', (-1, -.25, .7), .6); sun(.7, '#6f8cff', (.2, .5, -1), .8)
for l in L['lamps']: s.lamp_(l[0] + 8, l[1] + 62, -1.4, 520, '#ffa638', .5); s.lamp_(l[0], l[1] + 80, 3.5, 420, '#ffa638', .7)
for c in L['caps']: s.lamp_(c['x'], c['h'] + 60, -1.8, 120, '#ff5fa8' if c['kind'] == 'bounce' else '#2fe6d2', .6)
c = bpy.data.cameras.new('c'); o = bpy.data.objects.new('c', c); S_.collection.objects.link(o); S_.camera = o; c.type = 'ORTHO'; c.ortho_scale = TW / PX / U; c.clip_end = 400; a = math.radians(TILT); D = 90.
R = S_.render; R.engine = 'CYCLES'; S_.cycles.use_denoising = True; S_.cycles.max_bounces = 2; S_.cycles.use_light_tree = True; R.film_transparent = True; R.resolution_x = R.resolution_y = TW; S_.view_settings.view_transform = 'Standard'; R.use_persistent_data = True; R.image_settings.file_format = 'PNG'; R.image_settings.color_mode = 'RGBA'; S_.cycles.samples = 14
su = TW / PX; tiles = []
for x0, x1, h0, h1 in BANDS:
    x = x0
    while x < x1:
        w = min(su, x1 - x); h = h1
        while h > h0: tiles.append((x, w, h, min(su, h - h0))); h -= su
        x += w
json.dump(dict(px=PX, su=su, tiles=tiles), open('/tmp/gr/cave/tiles.json', 'w')); print('tiles', len(tiles), sum(int(t[1] * PX) * int(t[3] * PX) for t in tiles) / 1e6, 'Mpx'); D_ = V(uu(0, -math.sin(a), math.cos(a)))
todo = range(len(tiles)) if ARG[0] == 'all' else [int(k) for k in ARG[0].split(',')]
if len(ARG) > 1: n, k = map(int, ARG[1].split('/')); todo = [i for i in todo if i % k == n]
for i in todo:
    f = f'{OUT}{i}.png'
    if os.path.exists(f) and ARG[0] == 'all': continue
    x, w, h, d = tiles[i]; cx_, cy = (x + su / 2) / U, (h - su / 2) / U; t = V(uu(cx_, cy * 1.0, 0)); o.location = t - D_ * D; o.rotation_euler = D_.to_track_quat('-Z', 'Y').to_euler(); R.use_border = True; R.use_crop_to_border = False; R.border_min_x = 0; R.border_max_x = min(1, w / su + .004); R.border_max_y = 1; R.border_min_y = max(0, 1 - d / su - .004); R.filepath = f + '.tmp.png'; t0 = time.time(); bpy.ops.render.render(write_still=True); os.rename(f + '.tmp.png', f); print('TILE', i, round(time.time() - t0, 1), flush=True)
