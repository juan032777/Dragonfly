# Earth realm: hand-picked places used by both layout.py (moth trails) and life.py (chests, cages, the race, Gerald).
import math
# The ring race: a loop through the floating islands. Bends between these points; a ring about every 50 m.
LOOP = [(96, 116, 322), (157, 120, 342), (214, 132, 408), (196, 153, 484), (140, 160, 540), (40, 158, 556), (-46, 157, 545), (-104, 156, 520), (-140, 148, 462), (-104, 140, 410), (-30, 137, 402), (50, 136, 424), (112, 134, 392)]
def bend(pts, step):
    """Points about step metres apart along a smooth curve through pts."""
    P = [pts[0]] + list(pts) + [pts[-1]]; fine = []
    for i in range(1, len(P) - 2):
        a, b, c, d = P[i - 1:i + 3]
        for k in range(24): t = k / 24; fine.append(tuple(.5 * (2 * b[j] + (c[j] - a[j]) * t + (2 * a[j] - 5 * b[j] + 4 * c[j] - d[j]) * t * t + (3 * b[j] - a[j] - 3 * c[j] + d[j]) * t ** 3) for j in range(3)))
    fine.append(tuple(pts[-1])); length = sum(math.dist(a, b) for a, b in zip(fine, fine[1:])); n = max(1, round(length / step)); out = [fine[0]]; run = 0; want = length / n
    for a, b in zip(fine, fine[1:]):
        run += math.dist(a, b)
        if run >= want * len(out) - 1e-6 and len(out) < n: out.append(b)
    return out + [fine[-1]]
RINGS = bend(LOOP, 52)
# Moth trails in the air: each one leads a flying player somewhere.
TRAILS = {'the race': [(48, 24, 292), (72, 52, 268), (108, 86, 268), (112, 106, 296), RINGS[0]], 'the beach camp': [(-150, 28, -452), (-250, 38, -418), (-350, 36, -372), (-424, 24, -352)], 'the island with a chest': [(-60, 36, 214), (-120, 84, 262), (-150, 126, 350), (-128, 152, 440), (-92, 154, 512)],
          'the castle': [(436, 30, 6), (408, 46, 100), (366, 56, 190), (336, 50, 268)], 'the pink mushroom': [(-352, 34, -232), (-412, 70, -232), (-462, 76, -206), (-488, 64, -186)]}

# ---------------------------------------------------------------- the final plan (Dec 23): the cave, the cargo ship, talking plants, lost frogs
SHIP_SPOT = (60, -360)      # the meadow the cargo ship hangs over, and where it comes down
# Two inside places, high above the map where nobody can see them: each is a row of rooms. x0, x1, z0, z1, height; pit = no floor.
CAVE, SHIP = (0, 600, 0), (320, 600, 0)
CAVE_ROOMS = [dict(n='hall', x=(-9, 9), z=(0, 26), h=10), dict(n='gap1', x=(-3.5, 3.5), z=(26, 27), h=6), dict(n='dark', x=(-7, 7), z=(27, 34), h=9), dict(n='pit', x=(-7, 7), z=(34, 60), h=9, pit=1), dict(n='ledge', x=(-7, 7), z=(60, 66), h=9),
              dict(n='gap2', x=(-3.5, 3.5), z=(66, 67), h=6), dict(n='lights', x=(-13, 13), z=(67, 91), h=11), dict(n='door', x=(-3, 3), z=(91, 92), h=6), dict(n='part', x=(-10, 10), z=(92, 114), h=11), dict(n='crack', x=(10, 11), z=(101, 106), h=5), dict(n='out', x=(11, 27), z=(100, 107), h=7)]
CAVE_STONES = [(-2.0, 36.6, 1.7), (1.6, 40.4, 1.6), (4.0, 44.6, 1.7), (.6, 48.0, 1.6), (-3.4, 50.8, 1.7), (-1.2, 55.2, 1.7), (1.4, 58.6, 1.5)]
SHIP_ROOMS = [dict(n='bay', x=(-6, 6), z=(0, 14), h=6), dict(n='d1', x=(-2.5, 2.5), z=(14, 15), h=4.5), dict(n='hall', x=(-4, 4), z=(15, 42), h=6), dict(n='d2', x=(4, 5), z=(26, 30), h=4.5), dict(n='store', x=(5, 17), z=(21, 35), h=6), dict(n='dp', x=(-5, -4), z=(26, 30), h=4.5), dict(n='power', x=(-17, -5), z=(21, 35), h=6), dict(n='d3', x=(-2.5, 2.5), z=(42, 43), h=4.5), dict(n='guard', x=(-10, 10), z=(43, 61), h=7),
              dict(n='d4', x=(-3, 3), z=(61, 62), h=5), dict(n='hold', x=(-17, 17), z=(62, 98), h=14), dict(n='d5', x=(-3.5, 3.5), z=(98, 99), h=6), dict(n='tail', x=(-4.5, 4.5), z=(99, 141), h=9, pit=1)]
# the Secret Grove behind the night waterfall
GROVE = (-320, 600, 0); GROVE_ROOMS = [dict(n='in', x=(-2.5, 2.5), z=(0, 9), h=5), dict(n='grove', x=(-13, 13), z=(9, 34), h=13)]
PIT = 15
def walls(rooms):
    """Every stretch of wall: (room, side, fixed, from, to, low). low > 0 = only the part above an opening (nothing to bump into)."""
    out = []
    for r in rooms:
        for side in 'WESN':
            ax, other = ('x', 'z') if side in 'WE' else ('z', 'x'); fixed = r[ax][0 if side in 'WS' else 1]; a, b = r[other]; cuts = []
            for q in rooms:
                if q is r or abs(q[ax][1 if side in 'WS' else 0] - fixed) > .01: continue
                lo, hi = max(a, q[other][0]), min(b, q[other][1])
                if hi - lo > .1: cuts.append((lo, hi, q['h']))
            at = a
            for lo, hi, qh in sorted(cuts):
                if lo > at: out.append((r, side, fixed, at, lo, 0))
                if qh < r['h']: out.append((r, side, fixed, lo, hi, qh))
                at = hi
            if b > at: out.append((r, side, fixed, at, b, 0))
    return out
def boxes(rooms, org, stones=()):
    """The same rooms as things to stand on and bump into."""
    ox, oy, oz = org; D = []; box = lambda x0, x1, z0, z1, top, thick: D.append(dict(kind='box', x=round(ox + (x0 + x1) / 2, 2), z=round(oz + (z0 + z1) / 2, 2), y=round(oy + top, 2), a=round((x1 - x0) / 2, 2), b=round((z1 - z0) / 2, 2), yaw=0, y2=round(oy + top, 2), bounce=0, thick=thick, life=1))
    for r in rooms:
        (x0, x1), (z0, z1), h = r['x'], r['z'], r['h']; box(x0, x1, z0, z1, h + 1, 1); box(x0 - 1, x1 + 1, z0, z1, -PIT if r.get('pit') else 0, 1.5)
    for r, side, f, a, b, low in walls(rooms):
        if low: continue
        t = 1.0; base = PIT if r.get('pit') else 0; top = r['h']; q = (f - t, f, a, b) if side == 'W' else (f, f + t, a, b) if side == 'E' else (a, b, f - t, f) if side == 'S' else (a, b, f, f + t); box(*q, top, top + base)
    for x, z, r in stones: D.append(dict(kind='disc', x=ox + x, z=oz + z, y=oy, a=r, b=r, yaw=0, y2=oy, bounce=0, thick=PIT, life=1))
    return D
# Talking plants: about where each one stands (x, z), in the order of the clues in RealmTalk.cs. high = look for the ground from up there.
TALK = [('Stump', -112, -499, 0), ('Bush', 154, -371, 0), ('Shroom', -384, -222, 0), ('Flower', 463, -125, 0), ('Bush', 314, 250, 0), ('Tree', -288, 325, 0), ('Tree', 58, 348, 0), ('Bush', -375, -391, 0), ('Flower', 471, -264, 0), ('Tree', -7, -21, 60), ('Flower', 60, 396, 130)]
HEAPS = [(-401, -358), (-389, -354), (-377, -359), (-383, -370), (-396, -371)]      # sand heaps by the red umbrella; the frog is in one of them
COVE_CAGE, LAMPS = (488, -300), [(448, -345), (476, -283), (522, -283)]
