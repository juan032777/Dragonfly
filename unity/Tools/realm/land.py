# Earth realm, step 1: turns the concept height file into land you can walk on.
#   in : Tools/art/concepts/open-world/earth_realm_height.raw + earth_realm.json
#   out: work/height.npy (1025 x 1025, metres, [z][x], south first) and work/paths.json
# Paths are found on the real land (they avoid water and steep ground, so cliffs get switchbacks), then cut into it.
import json, math, os, heapq, numpy as np, cv2
HERE = os.path.dirname(os.path.abspath(__file__)); SRC = os.path.join(HERE, '../art/concepts/open-world'); WORK = os.environ.get('REALM_WORK', '/tmp/realm'); os.makedirs(WORK, exist_ok=True)
N, SPAN = 1025, 1430.0; G = SPAN / (N - 1); HALF = SPAN / 2
H = np.fromfile(os.path.join(SRC, 'earth_realm_height.raw'), '<u2').reshape(N, N) / 65535.0 * 160 - 25
Z, X = np.mgrid[0:N, 0:N] * G - HALF
sm = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(np.clip((x - a) / (b - a), 0, 1))
ij = lambda x, z: (int(round((z + HALF) / G)), int(round((x + HALF) / G)))
def at(h, x, z):
    u, v = (np.asarray(x) + HALF) / G, (np.asarray(z) + HALF) / G; i = np.clip(np.floor(u).astype(int), 0, N - 2); j = np.clip(np.floor(v).astype(int), 0, N - 2); a, b = u - i, v - j
    return (h[j, i] * (1 - a) + h[j, i + 1] * a) * (1 - b) + (h[j + 1, i] * (1 - a) + h[j + 1, i + 1] * a) * b
def pad(x, z, r, y, soft=10):
    """A flat place of radius r at height y."""
    global H
    k = 1 - sm(r, r + soft, np.hypot(X - x, Z - z)); H = H * (1 - k) + y * k

# ---- flat places the landmarks stand on
MOUTH = (-395, -214)                                    # Glowshroom cave mouth, south side of the hill
pad(*MOUTH, 15, 9.0, 16)
pad(-98, -482, 40, 8.0, 25)                             # the frog village
pond = np.hypot(X + 98, Z + 470); H -= 1.15 * (1 - sm(7, 13, pond))
pad(330, 325, 62, 25.0, 18)                             # castle
pad(460, -76, 46, 3.8, 14)                              # temple
pad(-292, 357, 30, 110.0, 14)                           # foot of the Giant Tree
pad(-406, -400, 22, 3.0, 16)                            # sandcastle
for (x, z) in ((60, -360), (-160, -240), (-260, 140), (140, 280 - 20)): pad(x, z, 14, float(at(H, x, z)), 10)      # Light Drop spots (step 2) stay open and flat
# Hollow Tree Run: the ground under the log follows one straight slope
A, B = np.array((176.0, 292.0)), np.array((247.0, 65.0)); ya, yb = 19.0, 2.2
L = np.hypot(*(B - A)); d = (B - A) / L; t = (X - A[0]) * d[0] + (Z - A[1]) * d[1]; side = np.abs((X - A[0]) * -d[1] + (Z - A[1]) * d[0])
base = ya + (yb - ya) * np.clip(t / L, 0, 1); k = (1 - sm(11, 24, side)) * sm(-26, -8, t) * (1 - sm(L + 8, L + 24, t)); H = H * (1 - k) + (base - 0.6) * k
# the south shore meets Mossback's sleeping head
pad(-6, -236, 12, 2.2, 12)

# ---- paths
STEP = 4; h4 = cv2.GaussianBlur(H.astype(np.float32), (0, 0), 2)[::STEP, ::STEP]; n4 = h4.shape[0]; g4 = G * STEP
MOVES = [(dx, dz) for dx in range(-3, 4) for dz in range(-3, 4) if (dx or dz) and math.gcd(dx, dz) == 1]
AVOID = [(330, 325, 52, 1), (-98, -470, 15, 0), (460, -76, 24, 0), (-292, 357, 16, 0)]
def route(a, b, ok_water=False):
    q = lambda p: (int(round((p[1] + HALF) / g4)), int(round((p[0] + HALF) / g4))); s, e = q(a), q(b)
    best = {s: 0}; prev = {}; heap = [(0, s)]
    while heap:
        f, c = heapq.heappop(heap)
        if c == e: break
        if f > best[c] + math.hypot(c[0] - e[0], c[1] - e[1]) * g4 + 1e-6: continue
        for dx, dz in MOVES:
            n = (c[0] + dz, c[1] + dx)
            if not (0 <= n[0] < n4 and 0 <= n[1] < n4): continue
            L_ = math.hypot(dx, dz) * g4; y0, y1 = h4[c], h4[n]
            grade = abs(y1 - y0) / L_; w = L_ * (1 + (grade / 0.16) ** 2 + (max(0, grade - 0.30) * 40) ** 2)
            mid = h4[(c[0] + n[0]) // 2, (c[1] + n[1]) // 2]
            if min(y1, mid) < 0.8: w += L_ * 14
            x, z = n[1] * g4 - HALF, n[0] * g4 - HALF
            if math.hypot(x, z) > 600: w += L_ * 3
            cost = best[c] + w
            if cost < best.get(n, 1e18): best[n] = cost; prev[n] = c; heapq.heappush(heap, (cost + math.hypot(n[0] - e[0], n[1] - e[1]) * g4, n))
    p = [e]
    while p[-1] != s: p.append(prev[p[-1]])
    pts = np.array([(c[1] * g4 - HALF, c[0] * g4 - HALF) for c in p[::-1]], float); pts[0] = a; pts[-1] = b
    return pts
def smooth(p, step=2.0, it=3):
    for _ in range(it):                                 # Chaikin: round the corners
        q = [p[0]]
        for u, v in zip(p[:-1], p[1:]): q += [u * .75 + v * .25, u * .25 + v * .75]
        p = np.array(q + [p[-1]])
    def even(p):
        s = np.r_[0, np.cumsum(np.hypot(*np.diff(p, axis=0).T))]; m = max(2, int(s[-1] / step)); q = np.linspace(0, s[-1], m)
        return np.c_[np.interp(q, s, p[:, 0]), np.interp(q, s, p[:, 1])], s[-1]
    p, _ = even(p)
    for _ in range(14): p[1:-1] = p[1:-1] * .5 + (p[:-2] + p[2:]) * .25
    return even(p)
VILLAGE = (-98, -452); GATE = (330, 262)
WAYS = [('Mossy Trail', 'Old Mossback', [VILLAGE, (-6, -232)]), ('Mossy Trail', 'Glowshroom Caves', [(-120, -462), (MOUTH[0] + 4, MOUTH[1] - 12)]),
        ('Mossy Trail', 'Frog Bog', [(-70, -474), (150, -372)]), ('Mossy Trail', 'Tropical Beach', [(-124, -480), (-372, -404)]),
        ('Glowshroom Caves', 'Giant Tree Climb', [(MOUTH[0] + 14, MOUTH[1] - 6), (-318, -40), (-292, 338)]), ('Frog Bog', 'Enchanted Forest', [(150, -372), (330, -245), (446, -112)]),
        ('Enchanted Forest', 'Crab Cove', [(462, -116), (470, -262)]), ('Enchanted Forest', 'Jungle Canopy', [(440, -44), GATE]),
        ('Jungle Canopy', 'Ancient Forest', [GATE, (232, 268), (168, 330), (38, 357)]), ('Ancient Forest', 'Giant Tree Climb', [(38, 357), (-272, 350)])]
paths = []; cut = np.zeros((N, N), np.float32); tgt = np.zeros((N, N), np.float32); wsum = np.zeros((N, N), np.float32)
for a, b, via in WAYS:
    raw = [route(via[i], via[i + 1]) for i in range(len(via) - 1)]; p = np.vstack([raw[0]] + [r[1:] for r in raw[1:]])
    p, length = smooth(p); y = at(H, p[:, 0], p[:, 1])
    y = np.maximum(y, 0.9)
    for _ in range(60):                                 # even out the climb
        y[1:-1] = np.maximum(0.9, y[1:-1] * .4 + (y[:-2] + y[2:]) * .3)
    grade = np.abs(np.diff(y)) / (length / (len(p) - 1)); paths.append(dict(a=a, b=b, length=round(length), climb=round(float(np.abs(np.diff(y)).sum())), steepest=round(float(grade.max()), 2), pts=[[round(float(u), 1), round(float(v), 1), round(float(w), 2)] for (u, v), w in zip(p, y)]))
    for (x, z), w in zip(p, y):                         # nearest path point wins, blended at the edges
        j, i = ij(x, z); r = 11; s = (slice(max(0, j - r), j + r + 1), slice(max(0, i - r), i + r + 1)); d_ = np.hypot(X[s] - x, Z[s] - z)
        k = np.clip(1 - sm(2.6, 10.5, d_), 0, 1) ** 3; tgt[s] += k * w; wsum[s] += k; cut[s] = np.maximum(cut[s], 1 - sm(3.0, 11.0, d_))
    print(f'{a:18s} {b:18s} {length:5.0f} m  climbs {paths[-1]["climb"]:4d} m  steepest {grade.max():.2f}')
H = np.where(wsum > 1e-6, H * (1 - cut) + tgt / np.maximum(wsum, 1e-6) * cut, H)
near = np.zeros((N, N), np.uint8)
for p in paths:
    q = np.array([[(x + HALF) / G, (z + HALF) / G] for x, z, _ in p['pts']]); cv2.polylines(near, [np.round(q * 16).astype(np.int32)], False, 255, 1, cv2.LINE_AA, 4)
dist = cv2.distanceTransform((near < 80).astype(np.uint8), cv2.DIST_L2, 5) * G
np.save(WORK + '/height.npy', H.astype(np.float32)); np.save(WORK + '/pathdist.npy', dist.astype(np.float32)); json.dump(paths, open(WORK + '/paths.json', 'w'))
gz, gx = np.gradient(H, G); s = np.hypot(gx, gz); print('steep share of land', float((s[H > 0] > 0.9).mean()), 'on paths', float((s[(dist < 2.5)] > 0.75).mean()))
img = np.clip((H + 25) / 160 * 255, 0, 255).astype(np.uint8); shade = np.clip(170 + (gx - gz) * 90, 60, 255); c = cv2.applyColorMap(img, cv2.COLORMAP_SUMMER).astype(float) * shade[..., None] / 255
c[H < 0] = (170, 140, 60); c[dist < 3] = (120, 220, 255); cv2.imwrite(WORK + '/land.png', c[::-1].astype(np.uint8))
