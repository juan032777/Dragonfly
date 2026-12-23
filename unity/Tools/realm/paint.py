# Earth realm, step 1: paints the ground (grass, sand, rock, paths, each area's own tint) with the shade of hills, trees and landmarks
# already in it, so the game needs no live shadows. Writes Resources/Realm/Ground.jpg, EarthDepth.bytes, Noise.bytes, work/preview.jpg.
import cv2, sys, math
from land_io import *
S = 2048; g = SPAN / S; c1 = (np.arange(S) + .5) * g - HALF; X, Z = np.meshgrid(c1, c1); sm = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(np.clip((x - a) / (b - a), 0, 1))
H = np.load(WORK + '/height_night.npy').astype(float)      # with the dry waterfall cut in (night.py)
Y = cv2.resize(H.astype(np.float32), (S, S), interpolation=cv2.INTER_CUBIC); pd = cv2.resize(PD, (S, S), interpolation=cv2.INTER_LINEAR)
L = json.load(open(OUT + '/EarthLayout.json')); P = json.load(open(WORK + '/plants.json')); A = {a['name']: a for a in L['areas']}
rng = np.random.default_rng(3)
def nz(size, k=0):
    n = max(2, int(SPAN / size)); f = cv2.resize(np.random.default_rng(k).random((n + 3, n + 3)).astype(np.float32), (S, S), interpolation=cv2.INTER_CUBIC); return np.clip(f, 0, 1)
n_big, n_mid, n_small, n_fine = nz(70, 1), nz(18, 2), nz(5, 3), nz(1.6, 4)
hx = lambda s: np.array([int(s[i:i + 2], 16) for i in (1, 3, 5)], np.float32)
D = lambda n: np.hypot(X - A[n]['x'], Z - A[n]['z'])
def mix(c, col, k): k = np.clip(k, 0, 1)[..., None]; return c * (1 - k) + (hx(col) if isinstance(col, str) else col) * k
gz, gx = np.gradient(Y, g); sl = np.hypot(gx, gz)
c = mix(np.zeros((S, S, 3), np.float32) + hx('#62ab3c'), '#8cc84c', n_mid * 1.1 - .1); c = mix(c, '#4b9336', sm(.55, .8, n_big) * .8); c = mix(c, '#a5d55a', sm(.72, .95, n_small) * .45)
c = mix(c, '#4a8a3e', sm(150, 90, D('Frog Bog')) * .6); c = mix(c, '#3f8f3a', sm(190, 130, D('Jungle Canopy')) * .7); c = mix(c, '#7a6a4c', sm(66, 50, D('Jungle Canopy')) * (.45 + .4 * n_mid))
c = mix(c, '#c79a3a', sm(165, 110, D('Ancient Forest')) * (.35 + .5 * n_small)); c = mix(c, '#7f86c4', sm(190, 130, D('Enchanted Forest')) * (.45 + .35 * n_mid)); c = mix(c, '#b4ae9c', sm(46, 38, np.hypot((X - 460), (Z + 76) * 1.05)) * (.55 + .5 * n_fine))
c = mix(c, '#5fae58', sm(170, 110, D('Glowshroom Caves')) * .7); c = mix(c, '#8a6fd0', sm(150, 90, D('Glowshroom Caves')) * sm(.55, .8, n_mid) * .55)
sand = np.maximum(sm(158, 128, D('Tropical Beach')), sm(118, 96, D('Crab Cove'))) * sm(11, 5, Y); shore = sm(2.0, .7, Y + n_small * .6) * sm(420, 480, np.hypot(X, Z)); c = mix(c, '#f0dca0', np.maximum(sand, shore)); c = mix(c, '#e3c983', np.maximum(sand, shore) * n_mid * .6)
c = mix(c, '#7c6b45', sm(1.1, .3, Y) * (1 - np.maximum(sand, shore)))                          # muddy banks inland
rock = sm(.72, 1.05, sl + (n_small - .5) * .25); rc = mix(np.zeros((S, S, 3), np.float32) + hx('#978b78'), '#b5a88f', n_small); rc = mix(rc, '#7b7264', sm(.45, .75, np.abs(((Y + 3 * n_mid) / 7) % 1 - .5) * 2) * .55); c = c * (1 - rock[..., None]) + rc * rock[..., None]
path = sm(2.9, 2.0, pd + (n_small - .5) * 1.4) * (Y > .3); c = mix(c, '#dcc185', path * .92); c = mix(c, '#c4a567', path * n_fine * .55); c = mix(c, '#7fae4c', sm(3.6, 2.8, pd) * (1 - path) * .4)
c = mix(c, '#c9ae76', sm(11, 7, np.hypot(X + 98, Z + 470) - 12 + n_small * 2) * (Y > 7) * .75)          # village square round the pond
for u, v in ((60, -360), (-160, -240), (-260, 140), (-460, 140), (-80, 260), (160, 280), (320, -180), (340, 20), (-60, 460), (460, 180)): q = np.hypot(X - u, Z - v) + (n_small - .5) * 2; c = mix(c, '#5d5a3a', np.exp(-((q - 7) / 1.1) ** 2) * .38)   # faint burnt rings: Light Drop spots
deep = sm(-.1, -7, Y); wet = sm(.15, -.5, Y); c = mix(c, '#8b9a63', wet * .8); c = mix(c, '#2d6f66', deep * .9); inbog = sm(135, 110, D('Frog Bog')) * sm(-.5, -8, Y); c = mix(c, '#1d4f52', inbog * .8)
NG = json.load(open(OUT + '/EarthLayout.json'))['night']; q = np.hypot(X - NG['cliff']['x'] + 11 * math.sin(math.radians(NG['cliff']['yaw'])), Z - NG['cliff']['z'] + 11 * math.cos(math.radians(NG['cliff']['yaw']))) + (n_small - .5) * 1.5
for i in range(0, len(NG['stream']), 3): q = np.minimum(q, np.hypot(X - NG['stream'][i], Z - NG['stream'][i + 2]) + 8.2 + (n_small - .5) * 1.2)
peb = mix(np.zeros((S, S, 3), np.float32) + hx('#66748a'), '#8494a8', n_fine); c = mix(c, peb, sm(11.8, 10.6, q)); c = mix(c, '#4c5a6e', sm(10.6, 6, q) * n_small * .5)
# ---- light: the sun from the south-east, high (same direction as the game's sun)
sd = np.array([.384, .743, -.548]); nrm = np.dstack([-gx, np.ones_like(Y), -gz]); nrm /= np.linalg.norm(nrm, axis=2, keepdims=True)
F = 512; y5 = cv2.resize(Y, (F, F), interpolation=cv2.INTER_AREA); sh = np.zeros((F, F), np.float32); gf = SPAN / F; hz = math_h = np.hypot(sd[0], sd[2])
import math
for k in range(1, 46):
    s = k * gf * 1.0; ox, oz = sd[0] / hz * s / gf, sd[2] / hz * s / gf; M = np.float32([[1, 0, -ox], [0, 1, -oz]]); q = cv2.warpAffine(y5, M, (F, F), borderValue=-25); sh = np.maximum(sh, np.clip((q - (y5 + s * sd[1] / hz)) / 3, 0, 1))
hill_sh = cv2.resize(cv2.GaussianBlur(sh, (0, 0), 1.0), (S, S))
tree = np.zeros((S, S), np.float32); px = lambda x: (x + HALF) / g
def blob(x, z, r, height, k):
    l = height * hz / sd[1]; dx, dz = -sd[0] / hz, -sd[2] / hz; cx, cz = x + dx * l * .62, z + dz * l * .62
    cv2.ellipse(tree, ((px(cx), px(cz)), (2 * r / g, (2 * r + l * .75) / g), math.degrees(math.atan2(dz, dx)) - 90), k, -1, cv2.LINE_AA)
for n, (r0, h0, cr) in P['trees'].items():
    for x, y, z, yaw, s in P['plants'].get(n, []):
        if y < 60 or math.hypot(x + 292, z - 357) < 170: blob(x, z, cr * s, h0 * s, .85)
for n in ('ShroomViolet', 'ShroomCyan', 'ShroomPink'):
    for x, y, z, yaw, s in P['plants'][n]: blob(x, z, 4.6 * s, 11 * s, .8)
for n, r in (('Boulder', 2.2), ('Bush', 1.0), ('BushViolet', 1.0), ('BushGold', 1.0), ('Rock', .8), ('Crate', .7), ('Pot', .5), ('Puffball', .9), ('RottenLog', 1.0)):
    for x, y, z, yaw, s in P['plants'].get(n, []): blob(x, z, r * s, r * s, .7)
blob(330, 325, 8, 32, .9); [blob(330 + 30 * math.cos(math.radians(60 * i)), 325 + 30 * math.sin(math.radians(60 * i)), 3.6, 14, .85) for i in range(6)]
[cv2.line(tree, (int(px(330 + 30 * math.cos(math.radians(60 * i)) - 2)), int(px(325 + 30 * math.sin(math.radians(60 * i)) + 3))), (int(px(330 + 30 * math.cos(math.radians(60 + 60 * i)) - 2)), int(px(325 + 30 * math.sin(math.radians(60 + 60 * i)) + 3))), .8, 9, cv2.LINE_AA) for i in range(6) if i != 4]
blob(-292, 357, 34, 60, .8); blob(460, -76, 14, 10, .8); blob(-406, -400, 8, 12, .8); cv2.line(tree, (int(px(170)), int(px(296))), (int(px(241)), int(px(69))), .8, 34, cv2.LINE_AA)
for u, v, w, _, _ in ((q['x'], q['z'], 3.2, 0, 0) for q in L['props'] if q['name'].startswith('Hut')): blob(u, v, w, 5, .8)
shade = np.clip(np.maximum(cv2.GaussianBlur(tree, (0, 0), .9), hill_sh), 0, 1) * sm(-1.5, .3, Y)
occ = cv2.GaussianBlur(Y, (0, 0), 9) - Y; ao = 1 - np.clip(occ / 14, 0, .28)
c = c * (1 - .46 * shade[..., None]) + shade[..., None] * hx('#1d3f55') * .07; c *= ao[..., None]
ART = os.path.join(HERE, '../../Assets/FlexNyx/Art/Environments/Realm'); os.makedirs(ART, exist_ok=True)
rgb = np.clip(c, 0, 255).astype(np.uint8); cv2.imwrite(OUT + '/Ground.jpg', rgb[..., ::-1][::-1], [cv2.IMWRITE_JPEG_QUALITY, 92])
# water: how deep it is here (0 = shore, 1 = 6 m or more), for the water's colour and the foam line. Mossback counts as land.
W = 1024; y1 = cv2.resize(H.astype(np.float32), (W, W), interpolation=cv2.INTER_AREA); m = L['moss']; cc = (np.arange(W) + .5) * SPAN / W - HALF; XX, ZZ = np.meshgrid(cc, cc); q = 1 - (XX / m['a']) ** 2 - (ZZ / m['b']) ** 2; y1 = np.where(q > 0, np.maximum(y1, m['top'] * np.maximum(q, 0) ** .85 - m['sink']), y1)
D5 = cv2.resize((np.clip(-y1 / 6, 0, 1) * 255).astype(np.float32), (512, 512), interpolation=cv2.INTER_AREA); D5.round().astype(np.uint8).tofile(OUT + '/EarthDepth.bytes')
# a soft noise picture that repeats, for clouds, ripples and fine grain on the ground
f = np.fft.fftfreq(256) * 256; FX, FY = np.meshgrid(f, f); q = np.hypot(FX, FY); q[0, 0] = 1; s = np.fft.fft2(np.random.default_rng(5).normal(size=(256, 256))) * (q ** -1.55) * (q > 1.5); v = np.real(np.fft.ifft2(s)); v = (v - v.mean()) / v.std(); (np.clip(v * .19 + .5, 0, 1) * 255).astype(np.uint8).tofile(OUT + '/Noise.bytes')
lit = .55 + .6 * np.clip(nrm @ sd, 0, 1); pv = np.clip(c * lit[..., None], 0, 255); w = sm(.1, -4, Y)[..., None]; pv = pv * (1 - w * .75) + hx('#2f9c96') * w * .75; cv2.imwrite(WORK + '/preview.jpg', pv[..., ::-1][::-1].astype(np.uint8)); print('painted')
