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
