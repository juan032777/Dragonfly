# The scratched note (a full picture) and four small icons for the Bag: note, shell, Moon Pearl, night flower.
# Usage: python3 icons_night.py <Resources/Realm>
import sys, math, random
from PIL import Image, ImageDraw, ImageFilter
out = sys.argv[1]; rn = random.Random(5)
# ---- the note: old paper, charcoal and one smear of blue
W, H, K = 512, 640, 2; w, h = W * K, H * K; paper = Image.new('RGB', (w, h), '#e9d9b4'); d = ImageDraw.Draw(paper)
for _ in range(260): x, y, r = rn.uniform(0, w), rn.uniform(0, h), rn.uniform(20, 120); c = rn.choice(['#e2cfa4', '#efe2c2', '#dcc798']); d.ellipse((x - r, y - r * .7, x + r, y + r * .7), fill=c)
paper = paper.filter(ImageFilter.GaussianBlur(26)); ink = Image.new('RGBA', (w, h), (0, 0, 0, 0)); d = ImageDraw.Draw(ink); BK = (52, 40, 34)
def scratch(pts, wd=5, col=BK, times=3, shake=3.2):
    for t in range(times):
        q = []; ox, oy = rn.uniform(-3, 3), rn.uniform(-3, 3)
        for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
            n = max(2, int(math.hypot(x1 - x0, y1 - y0) / 14)); q += [(x0 + (x1 - x0) * i / n + ox + rn.gauss(0, shake), y0 + (y1 - y0) * i / n + oy + rn.gauss(0, shake)) for i in range(n)]
        d.line(q + [pts[-1]], fill=col + (rn.randint(120, 200),), width=wd, joint='curve')
P = lambda x, y: (x * K, y * K)
scratch([P(60, 330), P(84, 250), P(110, 200), P(150, 150), P(196, 128), P(210, 132)]); scratch([P(330, 130), P(352, 124), P(392, 160), P(420, 230), P(446, 300), P(462, 352)])                      # the cliff
for x, y in ((100, 260), (130, 215), (150, 300), (395, 215), (420, 290), (380, 300), (120, 330)): scratch([P(x, y), P(x + rn.uniform(12, 30), y - rn.uniform(8, 18)), P(x + rn.uniform(32, 46), y + 4)], 4, times=2)
for i in range(13): x = 216 + i * 9; scratch([P(x, 130 + rn.uniform(-4, 6)), P(x + rn.uniform(-4, 4), 240), P(x + rn.uniform(-5, 5), 376 + rn.uniform(-10, 8))], 3 + i % 3, (60, 96, 140) if i % 2 else BK, 2, 2)
scratch([P(150, 392), P(200, 372), P(270, 366), P(350, 374), P(396, 396), P(368, 424), P(290, 438), P(200, 430), P(150, 392)], 5)                                                              # the pool
for _ in range(11): x, y = rn.uniform(176, 366), rn.uniform(388, 422); scratch([P(x - 9, y), P(x, y - 7), P(x + 10, y), P(x, y + 5), P(x - 9, y)], 3, times=2, shake=1)
scratch([P(262, 440), P(250, 480), P(214, 520), P(196, 580)], 4); scratch([P(312, 438), P(304, 484), P(276, 530), P(262, 590)], 4)
scratch([P(140, 540), P(180, 500), P(236, 484), P(292, 498), P(336, 536)], 7); scratch([P(146, 562), P(186, 524), P(236, 508), P(288, 522), P(330, 560)], 5)
for x, y, y2 in ((160, 520, 546), (190, 500, 524), (222, 488, 510), (254, 488, 510), (286, 498, 522), (314, 518, 544)): scratch([P(x, y), P(x, y2)], 4, times=2)
moon = [P(450 + 15 * math.cos(a), 58 + 15 * math.sin(a)) for a in [math.radians(v) for v in range(40, 321, 14)]] + [P(454.5 + 10 * math.cos(a), 58 + 11.5 * math.sin(a)) for a in [math.radians(v) for v in range(310, 49, -14)]]; scratch(moon + [moon[0]], 2, times=3, shake=.5)     # tiny, in the corner
ink = ink.filter(ImageFilter.GaussianBlur(1.1)); paper = paper.convert('RGBA'); paper.alpha_composite(ink); mask = Image.new('L', (w, h), 0); m = ImageDraw.Draw(mask); edge = []
for i in range(60): edge.append((16 + i / 60 * (w - 32), 18 + rn.uniform(-9, 9)))
for i in range(74): edge.append((w - 18 + rn.uniform(-9, 9), 18 + i / 74 * (h - 36)))
for i in range(60): edge.append((w - 16 - i / 60 * (w - 32), h - 20 + rn.uniform(-10, 10)))
for i in range(74): edge.append((18 + rn.uniform(-9, 9), h - 18 - i / 74 * (h - 36)))
m.polygon(edge, fill=255); shade = Image.new('RGBA', (w, h), (92, 60, 24, 0)); s = mask.filter(ImageFilter.GaussianBlur(46)).point(lambda v: int(max(0, 150 - v * .62))); shade.putalpha(s); paper.alpha_composite(shade); f = ImageDraw.Draw(paper)
f.line([P(4, 322), P(508, 316)], fill=(212, 193, 150, 255), width=4); f.line([P(256, 4), P(252, 636)], fill=(214, 196, 154, 255), width=4); paper.putalpha(mask); paper.resize((W, H), Image.LANCZOS).save(out + '/NotePicture.png')
# ---- the icons, 128 px each
S = 512; sheet = Image.new('RGBA', (S * 4, S), (0, 0, 0, 0)); d = ImageDraw.Draw(sheet)
n = paper.resize((330, 412), Image.LANCZOS).rotate(8, expand=True, resample=Image.BICUBIC); sheet.alpha_composite(n, ((S - n.width) // 2, (S - n.height) // 2))
ox = S
for k in range(64): t = k / 63; a = -1.1 + t * 11.2; q = 26 + 150 * t ** 1.6; r = 12 + 74 * t ** 1.5; x, y = ox + 236 + math.cos(a) * q * .86, 250 + math.sin(a) * q * .8; d.ellipse((x - r, y - r, x + r, y + r), fill=(255, int(214 + 24 * math.sin(k * .9)), int(222 + 14 * math.sin(k * .9)), 255), outline=(196, 120, 150, 255), width=7)
ox = 2 * S
for i in range(60): g = i / 60; r = 220 - 40 * g; d.ellipse((ox + 256 - r, 256 - r, ox + 256 + r, 256 + r), fill=(170, 200, 255, int(5 + 7 * g)))
for i in range(80): g = i / 80; r = 150 * (1 - g); cx, cy = ox + 256 - 52 * g, 256 - 58 * g; d.ellipse((cx - r, cy - r, cx + r, cy + r), fill=(int(206 + 49 * g), int(212 + 43 * g), int(240 + 15 * g), 255))
ox = 3 * S
def petal(a, L, wd, c): cx, cy = ox + 256, 262; ux, uy = math.cos(a), math.sin(a); d.polygon([(cx, cy), (cx + ux * L * .5 - uy * wd, cy + uy * L * .5 + ux * wd), (cx + ux * L, cy + uy * L), (cx + ux * L * .5 + uy * wd, cy + uy * L * .5 - ux * wd)], fill=c, outline=(70, 96, 190, 255))
for k in range(8): petal(k * math.pi / 4 + .39, 222, 58, (143, 184, 255, 255))
for k in range(7): petal(k * math.tau / 7, 150, 46, (206, 232, 255, 255))
d.ellipse((ox + 212, 218, ox + 300, 306), fill=(255, 220, 120, 255)); sheet.resize((512, 128), Image.LANCZOS).save(out + '/NightIcons.png')
