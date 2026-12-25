# Jumps, arrows and notes on top of the 3D pictures, and the finished sheets.
import cairocffi as C, math, sys, os, numpy as np, cv2; sys.path.insert(0, '/tmp/gr/map'); import pieces
K = 1.5; hx = lambda c, a=1: (*[int(c.lstrip('#')[i:i+2], 16) / 255 for i in (0, 2, 4)], a)
class S2:
    def __init__(s, c): s.c = c
    def pt(s, x, h): return x * K, (340 - h) * K
    def path(s, P): [s.c.line_to(*s.pt(*p)) for p in P]
    def stroke(s, col, w, a=1, halo=True):
        s.c.set_line_cap(C.LINE_CAP_ROUND); s.c.set_line_join(C.LINE_JOIN_ROUND)
        if halo: s.c.set_source_rgba(*hx('#0a0e2c', .55)); s.c.set_line_width((w + 5) * K); s.c.stroke_preserve()
        s.c.set_source_rgba(*hx(col, a)); s.c.set_line_width(w * K); s.c.stroke()
    def head(s, p, q, col, z=17): g = math.atan2(q[1] - p[1], q[0] - p[0]); z *= K; P = [(q[0] + math.cos(g) * z * .35, q[1] + math.sin(g) * z * .35)] + [(q[0] - math.cos(g + d) * z, q[1] - math.sin(g + d) * z) for d in (.55, -.55)]; [s.c.line_to(*u) for u in P]; s.c.close_path(); s.c.set_source_rgba(*hx('#0a0e2c', .55)); s.c.set_line_width(5 * K); s.c.set_line_join(C.LINE_JOIN_ROUND); s.c.stroke_preserve(); s.c.set_source_rgba(*hx(col)); s.c.fill()
    def dots(s, F, col): 
        L = [F(i / 200) for i in range(201)]; acc = 99
        for a, b in zip(L, L[1:]):
            acc += math.dist(a, b)
            if acc >= 15: acc = 0; q = s.pt(*b); 
            else: continue
            if math.dist(b, L[-1]) < 16: break
            for r, k, al in ((7.2, '#0a0e2c', .55), (4.4, col, 1)): s.c.arc(*q, r * K, 0, 7); s.c.set_source_rgba(*hx(k, al)); s.c.fill()
        s.head(s.pt(*F(.95)), s.pt(*F(1)), col)
    def hop(s, x0, h0, x1, h1):
        d, u = abs(x1 - x0), h1 - h0; assert (d <= 200 and u <= 150) or (d <= 280 and u <= 240), ('too far', x0, h0, x1, h1); s.bounce(x0, h0, x1, h1, 62 if d <= 200 else 85, '#ffffff')
    def bounce(s, x0, h0, x1, h1, up, col='#ff9fce'):
        """A real jump curve: up units above the higher end."""
        A, B = h0 + 14, h1 + 12; top = max(A, B) + up; a, b = math.sqrt(top - A), math.sqrt(top - B); s.dots(lambda t: (x0 + (x1 - x0) * t, top - ((a + b) * t - a) ** 2), col)
    def arrow(s, x0, h0, x1, h1, col='#ffffff', bend=0, w=6): f = lambda t: (x0 + (x1 - x0) * t, h0 + (h1 - h0) * t + bend * 4 * t * (1 - t)); s.path([f(i / 30 * .96) for i in range(31)]); s.stroke(col, w); s.head(s.pt(*f(.9)), s.pt(*f(1)), col, 13 + w)
    def laser(s, x0, h0, x1, h1): x0 -= 11; s.path([(x0, h0), (x1, h1)]); s.stroke('#3dff9a', 9, .35, False); s.path([(x0, h0), (x1, h1)]); s.stroke('#dcffe9', 3.4, 1, False)
    def beam(s, P): s.path(P); s.stroke('#5ff5e4', 20, .28, False); s.path(P); s.stroke('#d8fffa', 6, .95, False)
    def cone(s, x, h, x1, h1, w):
        p, q = s.pt(x, h), s.pt(x1, h1); g = C.LinearGradient(*p, *q); g.add_color_stop_rgba(0, *hx('#efe0ff', .50)); g.add_color_stop_rgba(1, *hx('#d9b8ff', .02))
        for e in (1, .72): [s.c.line_to(*s.pt(*z)) for z in ((x - 14, h), (x + 14, h), (x1 + w * e, h1), (x1 - w * e, h1))]; s.c.close_path(); s.c.set_source(g); s.c.fill()
    def star(s, x, h, r=21):
        q = s.pt(x, h); g = C.RadialGradient(*q, 0, *q, 62 * K); g.add_color_stop_rgba(0, *hx('#ffe27a', .75)); g.add_color_stop_rgba(1, *hx('#ffe27a', 0)); s.c.set_source(g); s.c.arc(*q, 62 * K, 0, 7); s.c.fill()
        for i in range(10): z = r * K * (1 if i % 2 == 0 else .48); s.c.line_to(q[0] + math.sin(i * math.pi / 5) * z, q[1] - math.cos(i * math.pi / 5) * z)
        s.c.close_path(); s.c.set_source_rgba(*hx('#ffdb4a')); s.c.set_line_join(C.LINE_JOIN_ROUND); s.c.fill_preserve(); s.c.set_source_rgba(*hx('#fff6cf')); s.c.set_line_width(3 * K); s.c.stroke()
    def rings(s, x, h, k):
        for i, r in enumerate((74, 98, 122)): q = s.pt(x, h + 46 * k); s.c.new_sub_path(); s.c.arc(*q, r * k * K, -2.35, -.79); s.stroke('#ffe98f', 5, 1 - i * .25, False)
    def cap(s, x, h, k=1, lit=True, bounce=False, boom=False): boom and s.rings(x, h, k)
    def note(s, t, x, h, col='#ffffff', al=.5, size=27):
        c = s.c; fnt(c, 'B', size * K); e = c.text_extents(t); q = s.pt(x, h); X = max(14 * K, min((986) * K - e[4], q[0] - e[4] * al)); p = 11 * K; y = q[1]; rr(c, X - p, y - size * K * .80 - p * .55, e[4] + 2 * p, size * K * 1.08 + p * .95, 13 * K); c.set_source_rgba(*hx('#0d1238', .74)); c.fill(); c.move_to(X, y); c.set_source_rgba(*hx(col)); c.show_text(t); s.boxes.append((X - p, y - size * K - p * .5, e[4] + 2 * p, size * K * 1.2 + p, t))
    boxes = []
    def __getattr__(s, n):
        if n.startswith('__'): raise AttributeError(n)
        return lambda *a, **k: None
def fnt(c, k, z): c.select_font_face('Poppins', C.FONT_SLANT_NORMAL, C.FONT_WEIGHT_BOLD if k == 'B' else C.FONT_WEIGHT_NORMAL); c.set_font_size(z)
def rr(c, x, y, w, h, r): c.new_sub_path(); [c.arc(*q) for q in ((x + w - r, y + r, r, -1.571, 0), (x + w - r, y + h - r, r, 0, 1.571), (x + r, y + h - r, r, 1.571, 3.142), (x + r, y + r, r, 3.142, 4.712))]; c.close_path()
def grade(p):
    im = cv2.imread(p); im = cv2.resize(im, (1500, 600), interpolation=cv2.INTER_AREA if im.shape[1] > 1500 else cv2.INTER_CUBIC).astype(np.float32); sm = cv2.resize(np.clip(im - 150, 0, 120), (375, 150), interpolation=cv2.INTER_AREA); g = cv2.GaussianBlur(sm, (0, 0), 7) * .55 + cv2.GaussianBlur(sm, (0, 0), 22) * .75; im = im + cv2.resize(g, (1500, 600)) * .9; yy, xx = np.mgrid[0:600, 0:1500]; v = 1 - .30 * np.clip(((xx / 750 - 1) ** 2 * .8 + (yy / 300 - 1) ** 2 * .5) - .35, 0, 1); im = 255 * (np.clip(im * v[..., None] / 255, 0, 1) ** .88); return np.clip(im, 0, 255).astype(np.uint8)
def piece(n):
    im = grade(f'/tmp/gr/map/r{n}.png'); b = np.dstack([im, np.full(im.shape[:2], 255, np.uint8)]).copy(); sf = C.ImageSurface.create_for_data(memoryview(b.reshape(-1)), C.FORMAT_ARGB32, 1500, 600); c = C.Context(sf); s = S2(c); S2.boxes = []; pieces.PIECES[n - 1](s); sf.flush()
    for i, a in enumerate(S2.boxes):
        for d in S2.boxes[i + 1:]:
            if a[0] < d[0] + d[2] and d[0] < a[0] + a[2] and a[1] < d[1] + d[3] and d[1] < a[1] + a[3]: print('notes overlap', n, a[4], '|', d[4])
    return b[..., :3].copy()
GOLD = '#ffdb5c'
SHEETS = [('Learn it', 'Shoot a mushroom: it lights up, and it booms.', [('Washed in', 'The wave throws Flex into the cave. Nothing can hurt him here.'), ('First light', 'Pitch dark. Shoot the mushroom to see the way.'), ('The boom', 'Noise has a price: it wakes things up.'), ('Bounce lights', 'Pink ones bounce you, and light up one by one.'), ('Two roads', 'You pick. Go back later to see the other one.')]),
 ('Two roads', '6 and 7 are the low road. 8, 9 and 10 are the high road.', [('Spider hop', 'Low road. Three stomps in a row carry you over.'), ('Falling rocks', 'Low road. Learn the rhythm, find a secret.'), ('Crystal steps', 'High road. No standing around up here.'), ('The horn shell', 'High road. It blows you clear across the cave.'), ('Shell to shell', 'High road. Three in a row over a deep drop.')]),
 ('Flex and Nyx', 'Nyx helps from outside. They get through it together.', [('Breathe', 'The roads meet. A safe spot and a few moths.'), ('Nyx\'s light', 'She flies along outside. Keep up with her.'), ('The root swing', 'Nyx pulls, Flex rides.'), ('Puzzle: bend the light', 'Turn both crystals and the light opens the door.'), ('The sleepy bat', 'The joke. Tiptoe past, or wake him up.')]),
 ('Shhh...', 'Now the noise is the danger.', [('Something above', 'Your first look at Old Echo. She can\'t see, only hear.'), ('Trick her', 'Use the noise against her.'), ('Bounce and run', 'The scariest, fastest part.'), ('Hide', 'Wait for her to pass, or risk it for the chest.'), ('Secret room', 'Shells, moths and a timer. Easy to miss.')]),
 ('The big finish', 'Up, up, up, and then Old Echo.', [('The tide', 'The sea is rising behind you. Climb!'), ('All together', 'Stomp, shell, falling rocks, jump.'), ('Too quiet', 'Last save before the fight.'), ('Old Echo', 'Use her own trick on her, three times.'), ('Way out', 'A short scene, then you fly out in 3D.')])]
RIB = [('Beach 3D', 17, '#f2c76a'), ('Learn', 13, '#4fd8c8'), ('Roads', 14, '#4fd8c8'), ('Nyx', 13, '#4fd8c8'), ('Shhh', 13, '#4fd8c8'), ('Finish', 14, '#4fd8c8'), ('Escape 3D', 16, '#f2946a')]
def sheet(n, out):
    ti, su, ps = SHEETS[n]; Wd, M_ = 1620, 60; ban = 700 if n == 0 else 0; top = ban + 390; step = 850; HH = top + step * 5 + 10; sf = C.ImageSurface(C.FORMAT_ARGB32, Wd, HH); c = C.Context(sf); g = C.LinearGradient(0, 0, 0, HH); g.add_color_stop_rgba(0, *hx('#161a45')); g.add_color_stop_rgba(1, *hx('#0c1030')); c.set_source(g); c.paint(); F = lambda k, z, col, x, y, t: (fnt(c, k, z), c.set_source_rgba(*hx(col)), c.move_to(x, y), c.show_text(t))
    def pic(im, x, y, r=34):
        b = np.dstack([im, np.full(im.shape[:2], 255, np.uint8)]).copy().reshape(-1); q = C.ImageSurface.create_for_data(memoryview(b), C.FORMAT_ARGB32, im.shape[1], im.shape[0]); c.save(); rr(c, x, y, im.shape[1], im.shape[0], r); c.clip(); c.set_source_surface(q, x, y); c.paint(); c.restore(); rr(c, x, y, im.shape[1], im.shape[0], r); c.set_source_rgba(*hx('#8f86d9', .55)); c.set_line_width(3); c.stroke()
    if ban: pic(piece(26), M_, 60); F('B', 88, '#ffffff', M_ + 44, 176, 'Glowshroom Caves'); F('B', 42, '#8ff7ea', M_ + 48, 238, 'Level 2, side view, 25 pieces')
    y = ban + 118; F('B', 82, '#ffffff', M_, y, ti); F('R', 45, '#c3ccff', M_, y + 66, su); x = M_
    for i, (a, w, col) in enumerate(RIB): w *= 15; on = i == n + 1; rr(c, x + 4, y + 104, w - 8, 78, 20); c.set_source_rgba(*hx(col, 1 if on else .20)); c.fill(); fnt(c, 'B', 35); e = c.text_extents(a); c.set_source_rgba(*(hx('#0e1330') if on else hx('#d5dcff', .85))); c.move_to(x + w / 2 - e[4] / 2, y + 156); c.show_text(a); x += w
    for i, (na, tx) in enumerate(ps):
        k = n * 5 + i + 1; oy = top + i * step + 90; c.new_path(); c.arc(M_ + 37, oy - 46, 37, 0, 7); c.set_source_rgba(*hx(GOLD)); c.fill(); fnt(c, 'B', 44); e = c.text_extents(str(k)); c.set_source_rgba(*hx('#0e1330')); c.move_to(M_ + 37 - e[4] / 2, oy - 30); c.show_text(str(k)); F('B', 56, '#ffffff', M_ + 98, oy - 26, na); pic(piece(k), M_, oy); F('R', 43, '#dbe1ff', M_ + 8, oy + 662, tx); assert c.text_extents(tx)[4] < 1500, tx
    sf.flush(); a = np.frombuffer(sf.get_data(), np.uint8).reshape(HH, sf.get_stride() // 4, 4)[:, :Wd, :3]; cv2.imwrite(out, a, [cv2.IMWRITE_JPEG_QUALITY, 93])
if __name__ == '__main__' and sys.argv[1] == 'sheets': [sheet(i, f'{sys.argv[2]}/level_2_cave_{i + 1}.jpg') for i in range(5)]
elif __name__ == '__main__': cv2.imwrite(sys.argv[2], np.vstack([piece(int(q)) for q in sys.argv[1].split(',')]))
