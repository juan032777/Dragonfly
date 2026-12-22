# Earth realm: who and what is along the paths. Adds three lists to EarthLayout.json (run after layout.py; build.sh does it):
#   patrols = 12 stretches of path that 1-3 Greys walk up and down   crates = 8 gun and ammo crates beside the paths   drops = places for Light Drops
import json, math, os
from land_io import *
f = OUT + '/EarthLayout.json'; L = json.load(open(f)); h = lambda x, z: float(at(H, x, z)); VILLAGE = (-98, -470); CAMPS = [(-2, -388), (330, 303), (-430, -350), (-22, 398)]
hyp = lambda a, b: math.hypot(a[0] - b[0], a[1] - b[1]); M = L['moss']
def onmoss(x, z): return (x / M['a']) ** 2 + (z / M['b']) ** 2 < 1.1
def free(x, z, r):
    return all(math.hypot(s['x'] - x, s['z'] - z) > s['r'] + r or s['y0'] > h(x, z) + 3 for s in L['solids']) and all(math.hypot(d['x'] - x, d['z'] - z) > max(d['a'], d['b']) + r or d['y'] > h(x, z) + 6 or d['y'] < h(x, z) - 3 for d in L['decks'])
def flat(x, z, r, most):
    y = h(x, z); return y > .8 and all(abs(h(x + r * math.cos(a), z + r * math.sin(a)) - y) < most and h(x + r * math.cos(a), z + r * math.sin(a)) > .6 for a in [i * .785 for i in range(8)])
P = {(p['a'], p['b']): p['pts'] for p in PATHS}
# path, how far along it (0-1), who
WANT = [(('Mossy Trail', 'Frog Bog'), .55, 'S'), (('Mossy Trail', 'Glowshroom Caves'), .55, 'S'), (('Mossy Trail', 'Tropical Beach'), .60, 'S'), (('Mossy Trail', 'Old Mossback'), .72, 'SS'), (('Glowshroom Caves', 'Giant Tree Climb'), .30, 'SS'), (('Glowshroom Caves', 'Giant Tree Climb'), .62, 'ST'),
        (('Frog Bog', 'Enchanted Forest'), .32, 'SS'), (('Frog Bog', 'Enchanted Forest'), .72, 'ST'), (('Enchanted Forest', 'Crab Cove'), .55, 'S'), (('Enchanted Forest', 'Jungle Canopy'), .50, 'ST'), (('Jungle Canopy', 'Ancient Forest'), .50, 'SS'), (('Ancient Forest', 'Giant Tree Climb'), .55, 'SS')]
L['patrols'] = []
for key, t, who in WANT:
    q = P[key]; n = len(q); half = 26; best = None                    # half = points each way, about 2 m apart
    for shift in range(0, n // 3, 3):
        for s in (1, -1):
            m = int(n * t) + s * shift; a, b = m - half, m + half
            if a < 2 or b > n - 3: continue
            w = [(q[i][0], q[i][1]) for i in range(a, b + 1, 4)]
            if any(hyp(p, VILLAGE) < 62 or any(hyp(p, c) < 48 for c in CAMPS) or h(*p) < .5 or not free(*p, .6) for p in w) or any(abs(h(*u) - h(*v)) > 3.2 for u, v in zip(w, w[1:])): continue
            best = w; break
        if best: break
    assert best, key; L['patrols'].append(dict(who=who, p=[round(float(v), 1) for p in best for v in p])); print(f'patrol {who:3s} {key[0]} - {key[1]}  {best[0][0]:.0f},{best[0][1]:.0f} to {best[-1][0]:.0f},{best[-1][1]:.0f}')
# crates: what = 0 Spark Pistol, 1 Comet Rifle, 2 ammo and a heart
CR = [(('Mossy Trail', 'Glowshroom Caves'), .33, 0), (('Mossy Trail', 'Tropical Beach'), .80, 2), (('Mossy Trail', 'Frog Bog'), .85, 1), (('Glowshroom Caves', 'Giant Tree Climb'), .45, 1), (('Frog Bog', 'Enchanted Forest'), .52, 2), (('Enchanted Forest', 'Jungle Canopy'), .72, 0), (('Jungle Canopy', 'Ancient Forest'), .75, 2), (('Ancient Forest', 'Giant Tree Climb'), .32, 0)]
L['crates'] = []
for key, t, what in CR:
    q = P[key]; n = len(q); hit = None
    for k in range(0, n // 4):
        for s in (1, -1):
            i = int(n * t) + s * k
            if not 3 < i < n - 4: continue
            dx, dz = q[i + 2][0] - q[i - 2][0], q[i + 2][1] - q[i - 2][1]; l = math.hypot(dx, dz)
            for side in (1, -1):
                x, z = q[i][0] - dz / l * 5.5 * side, q[i][1] + dx / l * 5.5 * side
                if free(x, z, 1.8) and flat(x, z, 1.5, .6) and hyp((x, z), VILLAGE) > 45: hit = (x, z); break
            if hit: break
        if hit: break
    assert hit, key; L['crates'].append(dict(x=round(hit[0], 1), z=round(hit[1], 1), what=what)); print('crate', what, *[round(v) for v in hit])
# Light Drops: the ten places from the build sheet, moved a little if something is in the way
L['drops'] = []
for x0, z0 in [(60, -360), (-160, -240), (-260, 140), (-460, 140), (-80, 260), (160, 280), (320, -180), (340, 20), (-60, 460), (460, 180)]:
    c = sorted(((x0 + dx, z0 + dz) for dx in range(-44, 45, 4) for dz in range(-44, 45, 4)), key=lambda p: hyp(p, (x0, z0)))
    ok = next((p for p in c if flat(*p, 9, 2.0) and flat(*p, 4.5, 1.6) and free(*p, 5.5) and not onmoss(*p) and all(hyp(p, k) > 62 for k in CAMPS)), None)
    print('drop', x0, z0, '->', ok); 
    if ok: L['drops'].append(dict(x=ok[0], z=ok[1], yaw=0))
json.dump(L, open(f, 'w'), separators=(',', ':')); print(len(L['drops']), 'drops')
