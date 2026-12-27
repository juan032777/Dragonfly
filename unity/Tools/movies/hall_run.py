#!/usr/bin/env python3
"""The hall for "Run!": the film's own hall (m_Hall) up to z 98, and a finished end: floor, green lines, walls, lamps, the big hangar door standing open and a bright room behind it.
The film's hall ends in a deep shaft without a floor, with walls lying in each other (they flickered). Writes m_HallRun.gz.   hall_run.py <StreamingAssets/Movies>"""
import gzip, struct, sys, numpy as np
D = sys.argv[1] if len(sys.argv) > 1 else 'Assets/StreamingAssets/Movies'; d = gzip.open(D + '/m_Hall.gz').read()
head = d[:4]; s, bx, by, bz = struct.unpack_from('<4f', d, 4); nv, ni = struct.unpack_from('<2i', d, 20); VT = np.dtype([('p', '<u2', 4), ('n', 'i1', 4), ('c', 'u1', 4), ('u', 'u1', 4)])
v = np.frombuffer(d[28:28 + nv * 20], VT); I = np.frombuffer(d, '<u4' if nv > 65535 else '<u2', ni, 28 + nv * 20).reshape(-1, 3).astype(np.int64); P = v['p'][:, :3] / 65535 * s + [bx, by, bz]; T = P[I]; zmin, zmax = T[:, :, 2].min(1), T[:, :, 2].max(1); long_ = np.ptp(T, axis=1).max(1)
shaft = zmin > 98.85; ribs = shaft & (long_ < 11) & (zmax < 120.5) & (T[:, :, 1].min(1) > -14.9); keep = ~shaft | ribs
pos, nor, col, uv = [T[keep].reshape(-1, 3)], [v['n'][I[keep]].reshape(-1, 4)[:, :3]], [v['c'][I[keep]].reshape(-1, 4)[:, :3]], [v['u'][I[keep]].reshape(-1, 4)]
def tris(t, n, c, e=0, rough=38): k = len(t); pos.append(np.asarray(t, float).reshape(-1, 3)); nor.append(np.tile(np.round(np.asarray(n) * 127).astype(np.int8), (k * 3, 1))); col.append(np.tile(np.array(c, np.uint8), (k * 3, 1))); uv.append(np.tile(np.array([rough, e, 255, 255], np.uint8), (k * 3, 1)))
def quad(a, b, c_, d_, see, c, e=0, c2=None):
    a, b, c_, d_ = [np.array(q, float) for q in (a, b, c_, d_)]; n = np.cross(b - a, c_ - a); n /= np.linalg.norm(n); flip = n @ np.array(see, float) < 0
    if WIND > 0: flip = not flip
    t1, t2 = ((a, b, c_), (a, c_, d_)) if not flip else ((a, c_, b), (a, d_, c_)); s_ = np.array(see, float) / np.linalg.norm(see); tris([t1], s_, c, e); tris([t2], s_, c2 or c, e)
def box(lo, hi, c, e=0, c2=None):
    (x0, y0, z0), (x1, y1, z1) = lo, hi
    quad((x0, y0, z0), (x1, y0, z0), (x1, y1, z0), (x0, y1, z0), (0, 0, -1), c, e, c2); quad((x0, y1, z0), (x1, y1, z0), (x1, y1, z1), (x0, y1, z1), (0, 1, 0), c, e, c2); quad((x0, y0, z0), (x1, y0, z0), (x1, y0, z1), (x0, y0, z1), (0, -1, 0), c, e, c2)
    quad((x0, y0, z0), (x0, y1, z0), (x0, y1, z1), (x0, y0, z1), (-1, 0, 0), c, e, c2); quad((x1, y0, z0), (x1, y1, z0), (x1, y1, z1), (x1, y0, z1), (1, 0, 0), c, e, c2); quad((x0, y0, z1), (x1, y0, z1), (x1, y1, z1), (x0, y1, z1), (0, 0, 1), c, e, c2)
# which way round the film's own triangles are drawn
g = T[~shaft][:4000]; gn = np.cross(g[:, 1] - g[:, 0], g[:, 2] - g[:, 0]); WIND = -1 if (gn * v['n'][I[~shaft][:4000]][:, 0, :3]).sum() > 0 else 1
FL, FL2, WA, WA2, DK, DK2, GR, GR2, YE = (92, 110, 114), (105, 122, 126), (137, 153, 153), (154, 172, 171), (56, 67, 72), (44, 53, 58), (64, 255, 162), (72, 255, 181), (255, 185, 75)
A, B, E = 98.0, 121.0, 141.0; H = 8.6
for k in range(6):      # floor and walls in panels, so they don't look like one sheet
    z0, z1 = A + (B - A) * k / 6, A + (B - A) * (k + 1) / 6; quad((-4.6, -.02, z0), (4.6, -.02, z0), (4.6, -.02, z1), (-4.6, -.02, z1), (0, 1, 0), FL if k % 2 else FL2, 0, FL); quad((-4.6, H, z0), (4.6, H, z0), (4.6, H, z1), (-4.6, H, z1), (0, -1, 0), DK, 0, DK2)
    for sd in (-1, 1):
        x = 4.6 * sd; quad((x, -.02, z0), (x, H, z0), (x, H, z1), (x, -.02, z1), (-sd, 0, 0), WA if k % 2 else WA2, 0, WA); box((min(x, x - .12 * sd), 0, z0 + .05), (max(x, x - .12 * sd), .75, z1 - .05), DK); box((min(x, x - .10 * sd), 2.05, z0), (max(x, x - .10 * sd), 2.17, z1), GR, 35)
    zc = (z0 + z1) / 2; box((-1.6, H - .5, zc - .5), (1.6, H - .3, zc + .5), (246, 233, 255), 35); box((-1.75, H - .32, zc - .65), (1.75, H, zc + .65), DK2)
# the lit path: ten metres of the hall's own, again and again
low = (T[:, :, 1].max(1) < .09) & (np.abs(T[:, :, 0]).max(1) < 1.25) & (zmin > 30.05) & (zmin < 40.0) & (zmax < 40.6) & (T[:, :, 1].min(1) > -.02)
quad((-4.6, -.02, B), (4.6, -.02, B), (4.6, -.02, B + .85), (-4.6, -.02, B + .85), (0, 1, 0), FL)
for sh in (54.0, 64.0, 74.0, 84.0): m = low & (zmax + sh < B + .3); q = T[m].copy(); q[:, :, 2] += sh; pos.append(q.reshape(-1, 3)); nor.append(v['n'][I[m]].reshape(-1, 4)[:, :3]); col.append(v['c'][I[m]].reshape(-1, 4)[:, :3]); uv.append(v['u'][I[m]].reshape(-1, 4))
# the big door, wide open
W, TOP = 3.45, 6.0; box((-4.6, 0, B), (-W, H, B + .8), DK, 0, DK2); box((W, 0, B), (4.6, H, B + .8), DK, 0, DK2); box((-W, TOP, B), (W, H, B + .8), DK, 0, DK2)
for sd in (-1, 1): box((min(W * sd, (W + .16) * sd), 0, B - .07), (max(W * sd, (W + .16) * sd), TOP, B), YE, 35); [box((min(sd * 3.75, sd * 4.45), .5 + j * 1.1, B - .05), (max(sd * 3.75, sd * 4.45), .95 + j * 1.1, B), YE if j % 2 else DK2) for j in range(5)]
box((-W - .16, TOP, B - .07), (W + .16, TOP + .16, B), YE, 35); box((-1.4, TOP + .7, B - .1), (1.4, TOP + 1.2, B), GR, 35)
# the bright room behind it
R = 9.0; Z = B + .8; quad((-R, -.02, Z), (R, -.02, Z), (R, -.02, E), (-R, -.02, E), (0, 1, 0), (190, 206, 204), 0, (178, 196, 194)); quad((-R, H, Z), (R, H, Z), (R, H, E), (-R, H, E), (0, -1, 0), (154, 172, 171))
for sd in (-1, 1): quad((R * sd, 0, Z), (R * sd, H, Z), (R * sd, H, E), (R * sd, 0, E), (-sd, 0, 0), (190, 206, 204), 0, (178, 196, 194))
quad((-R, 0, E), (R, 0, E), (R, H, E), (-R, H, E), (0, 0, -1), (214, 238, 236), 35); [box((x - .1, 0, E - .15), (x + .1, H, E - .02), (120, 140, 142)) for x in (-6, -3, 0, 3, 6)]; box((-3.2, 0, 127.4), (3.2, .06, 134.6), (105, 122, 126)); [box((sd * 3.3 - .08, 0, 127.4), (sd * 3.3 + .08, .08, 134.6), YE, 35) for sd in (-1, 1)]
P2 = np.concatenate(pos); N2 = np.concatenate(nor); C2 = np.concatenate(col); U2 = np.concatenate(uv); lo = P2.min(0); s2 = float((P2.max(0) - lo).max()); o = np.zeros(len(P2), VT); o['p'][:, :3] = np.round((P2 - lo) / s2 * 65535); o['p'][:, 3] = v['p'][0, 3]; o['n'][:, :3] = N2; o['n'][:, 3] = v['n'][0, 3]; o['c'][:, :3] = C2; o['c'][:, 3] = v['c'][0, 3]; o['u'] = U2
u_, inv = np.unique(o, return_inverse=True); big = len(u_) > 65535; raw = head + struct.pack('<4f', s2, *lo) + struct.pack('<2i', len(u_), len(inv)) + u_.tobytes() + inv.astype('<u4' if big else '<u2').tobytes(); open(D + '/m_HallRun.gz', 'wb').write(gzip.compress(raw, 9, mtime=0)); print('m_HallRun', len(u_), len(inv) // 3, len(gzip.compress(raw, 9)))
