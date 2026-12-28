# How Flex knows Bolt's name (claude/story-ideas-for-later.md, P said yes Dec 27, 6:47 am). Film 03 only: 6 s more after "Okay. I didn't see anything.", a small bolt as a prop,
# two beeps, and later Bolt tosses it to Flex, who tucks it away. Works on the film's own files, so nothing else in it changes.
# Usage: python3 bolt_name.py <StreamingAssets/Movies> <Resources/Movies> <out folder>      (run it on the OLD film only: 41 s)
import gzip, struct, sys, os, math, json, subprocess, wave
import numpy as np
SA, RS, OUT = sys.argv[1:4]; FILM = '03_the_alien_ship'; CUT = 624; ADD = 144; FPS = 24.; J = 32768
class R:
    def __init__(s, d): s.d = d; s.i = 0
    def u(s, f): k = struct.calcsize('<' + f); v = struct.unpack('<' + f, s.d[s.i:s.i + k]); s.i += k; return v if len(v) > 1 else v[0]
    def s_(s): n = s.u('B'); v = s.d[s.i:s.i + n].decode(); s.i += n; return v
    def track(s):
        dim, full, a, b, n = s.u('BBHHH'); f = [s.u('H') for _ in range(n)]; c = n * dim; v = np.frombuffer(s.d, '<f4' if full else '<f2', c, s.i); s.i += c * (4 if full else 2); return T(dim, full, a, b, f, v.reshape(n, dim).astype(float))
    def spans(s): return [s.track() for _ in range(s.u('H'))]
class T:
    def __init__(s, dim, full, a, b, f, v): s.dim, s.full, s.a, s.b, s.f, s.v = dim, full, a, b, [int(x) for x in f], np.asarray(v, float).reshape(len(f), dim)
    def at(s, t):
        f = [x & 32767 for x in s.f]; k = max([i for i in range(len(f)) if f[i] <= t], default=0)
        if k + 1 >= len(f) or s.f[k + 1] & J: return s.v[k]
        u = (t - f[k]) / max(1, f[k + 1] - f[k]); return s.v[k] + (s.v[k + 1] - s.v[k]) * u
    def crop(s, a, b, move=0):
        """the same numbers, only from picture a to b, moved"""
        a, b = max(a, s.a), min(b, s.b)
        if a > b: return None
        f, v = [a], [s.at(a)]
        for x, q in zip(s.f, s.v):
            if a < (x & 32767) <= b: f.append(x); v.append(q)
        if (f[-1] & 32767) < b: f.append(b | (J if False else 0)); v.append(s.at(b))
        return T(s.dim, s.full, a + move, b + move, [x + move for x in f], v)
    def out(s): return struct.pack('<BBHHH', s.dim, 1 if s.full else 0, s.a, s.b, len(s.f)) + struct.pack('<%dH' % len(s.f), *s.f) + s.v.astype('<f4' if s.full else '<f2').tobytes()
def join(*q):
    q = [x for x in q if x is not None]; f, v = [], []
    for k, t in enumerate(q): f += [t.f[0] | J if k else t.f[0]] + t.f[1:]; v += list(t.v)
    return T(q[0].dim, q[0].full, q[0].a, q[-1].b, f, v)
def grow(t):
    """stands still during the new part"""
    if t.b < CUT - 1: return t
    if t.a >= CUT: return t.crop(t.a, t.b, ADD)
    hold = T(t.dim, t.full, CUT, CUT + ADD - 1, [CUT], [t.at(CUT - 1)]); return join(t.crop(t.a, CUT - 1), hold, t.crop(CUT, t.b, ADD))
def loop(sp, a=456, n=48):
    o = [t.crop(0, CUT - 1) for t in sp]; o += [t.crop(a, a + n - 1, CUT - a + k * n) for k in range(ADD // n) for t in sp]; o += [t.crop(CUT, 60000, ADD) for t in sp]; return [x for x in o if x]
P = lambda *q: struct.pack(*q); S = lambda x: P('<B', len(x.encode())) + x.encode(); SP = lambda q: P('<H', len(q)) + b''.join(t.out() for t in q)

# the prop: a hexagon head and a threaded shaft, about 1 long, along y
def prop():
    pt, nr, tri = [], [], []
    def face(q):
        q = [np.array(x, float) for x in q]; n = np.cross(q[1] - q[0], q[2] - q[0]); n /= np.linalg.norm(n); b = len(pt); pt.extend(q); nr.extend([n] * len(q)); [tri.extend((b, b + i, b + i + 1)) for i in range(1, len(q) - 1)]
    def ring(r, y, n, tw=0.): return [(math.cos(i / n * math.tau + tw) * r, y, math.sin(i / n * math.tau + tw) * r) for i in range(n)]
    def tube(rs, n):
        L = [ring(r, y, n) for r, y in rs]
        for A, B in zip(L, L[1:]): [face([A[i], B[i], B[(i + 1) % n], A[(i + 1) % n]]) for i in range(n)]
        face(L[-1][::-1]); face(L[0])
    tube([(.27, .22), (.33, .27), (.33, .44), (.25, .50)], 6); tube([(.40, .17), (.40, .22)], 12); th = [(.10, -.50)]
    for k in range(7): y = -.46 + k * .088; th += [(.15, y), (.19, y + .044)]
    tube(th + [(.16, .18)], 9); return np.array(pt), np.array(nr), tri
def write_prop():
    p, n, t = prop(); c = p.mean(0); lo = p.min(0); sc = float((p - lo).max()); vb = np.zeros(len(p), np.dtype([('p', '<u2', 4), ('n', 'i1', 4), ('c', 'u1', 4), ('u', 'u1', 4)])); vb['p'][:, :3] = np.round((p - lo) / sc * 65535); vb['p'][:, 3] = 65535; vb['n'][:, :3] = np.round(n * 127); vb['c'] = (226, 230, 240, 200); vb['u'] = (150, 6, 255, 255)
    raw = b'FNMS' + P('<4f2I', sc, *lo, len(p), len(t)) + vb.tobytes() + np.array(t, '<u2').tobytes(); gzip.GzipFile(OUT + '/m_BoltPart.gz', 'wb', 9, mtime=0).write(raw)

def quat(ax, deg): ax = np.array(ax, float); ax /= np.linalg.norm(ax); a = math.radians(deg) / 2; return np.array([*(ax * math.sin(a)), math.cos(a)])
def mul(a, b): x, y, z, w = a; X, Y, Z, W = b; return np.array([w * X + x * W + y * Z - z * Y, w * Y - x * Z + y * W + z * X, w * Z + x * Y - y * X + z * W, w * W - x * X - y * Y - z * Z])
def mat(q): x, y, z, w = q; return np.array([[1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w)], [2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w)], [2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y)]])
class Cast:
    """only what's needed to know where a hand is"""
    def __init__(s, name):
        r = R(gzip.open(f'{SA}/c_{name}.gz').read()); r.i = 4; n = r.u('B'); [r.s_() for _ in range(n)]
        for _ in range(r.u('B')): r.s_(); r.i += n * 28
        nb = r.u('B'); s.bones, s.par = [], []
        for _ in range(nb): s.bones.append(r.s_()); q = r.u('B'); s.par.append(-1 if q == 255 else q); r.i += 64
        r.i += 16; nv, ni = r.u('II'); r.i += nv * 24 + ni * 2; s.clips = {}
        for _ in range(r.u('B')):
            c = r.s_(); F = r.u('H'); L = []
            for b in range(nb): h = r.u('B'); k = F if h & 1 else 1; q = np.frombuffer(r.d, '<i2', k * 4, r.i).reshape(k, 4).astype(float); r.i += 8 * k; m = F if h & 2 else 1; o = np.frombuffer(r.d, '<f4', m * 3, r.i).reshape(m, 3); r.i += 12 * m; L.append((q / np.linalg.norm(q, axis=1, keepdims=True), o))
            s.clips[c] = (F, L)
    def bone(s, name, place, a, ta, b=None, tb=0., w=1.):
        def loc(c, t, i): F, L = s.clips[c]; k = int(min(F - 1, max(0, t * 24))); q, o = L[i]; return q[min(k, len(q) - 1)], o[min(k, len(o) - 1)]
        i = s.bones.index(name); ch = []
        while i >= 0: ch.append(i); i = s.par[i]
        M = np.eye(4); M[:3, :3] = mat(place[3:7]) * place[7]; M[:3, 3] = place[:3]
        for i in ch[::-1]:
            q, o = loc(a, ta, i)
            if b: q2, o2 = loc(b, tb, i); q2 = q2 if q @ q2 > 0 else -q2; q = q2 + (q - q2) * w; q = q / np.linalg.norm(q); o = o2 + (np.array(o) - o2) * w
            L = np.eye(4); L[:3, :3] = mat(q); L[:3, 3] = o; M = M @ L
        return M

def main():
    os.makedirs(OUT, exist_ok=True); r = R(gzip.open(f'{SA}/{FILM}.gz').read()); mag = r.d[:4]; r.i = 4; frames, end = r.u('H'), r.u('f'); assert frames == 984, 'already longer'
    cuts = [r.u('H') for _ in range(r.u('H'))]; cam = np.frombuffer(r.d, '<f4', frames * 10, r.i).reshape(-1, 10).copy(); r.i += frames * 40; tr = [r.track() for _ in range(7)]; lamps = [r.spans() for _ in range(r.u('B'))]; things = [(r.s_(), r.spans()) for _ in range(r.u('H'))]; A = []
    for _ in range(r.u('H')): a = dict(who=r.s_(), look=r.s_(), place=r.spans(), clips=[r.s_() for _ in range(r.u('B'))], cf=[r.u('HBB') for _ in range(r.u('H'))]); [a.__setitem__(k, r.spans()) for k in ('times', 'baby', 'sleep', 'sock', 'egg')]; a['mats'] = [(r.s_(), r.spans()) for _ in range(r.u('B'))]; A.append(a)
    assert r.u('B') == 0 and r.u('B') == 0; sockets = r.spans(); F = []
    for _ in range(r.u('H')):
        k = r.u('B'); assert k != 9; F.append((k, r.spans(), [r.spans() for _ in range(r.u('H'))]) if k <= 4 else (k, r.spans(), None))
    lines = []
    for _ in range(r.u('H')): a, b, w = r.u('ffB'); n = r.u('H'); lines.append((a, b, w, r.d[r.i:r.i + n])); r.i += n
    assert r.i == len(r.d); G = lambda q: [grow(t) for t in q]; t0 = CUT / FPS; sm = lambda x, a, b: (lambda u: u * u * (3 - 2 * u))(min(1., max(0., (x - a) / (b - a))))
    # the camera leans down to the little bolt and back up to his face
    rows = []; e0 = cam[CUT - 1, :3]; f0 = cam[CUT - 1, 3:6] / np.linalg.norm(cam[CUT - 1, 3:6])
    for i in range(ADD):
        u = i / FPS; k = sm(u, .1, 1.1) * (1 - .75 * sm(u, 2.5, 3.6)); e = e0 + np.array((-.10, -.12, .45)) * sm(u, 0, 5.5); to = e0 + f0 * 3.6 + np.array((.06, -.42, 0)) * k; f = to - e; f /= np.linalg.norm(f); q = cam[CUT - 1].copy(); q[:3] = e; q[3:6] = f; up = np.array((0, 1., 0)); up -= f * (up @ f); q[6:9] = up / np.linalg.norm(up); rows.append(q)
    cam = np.concatenate([cam[:CUT], np.array(rows, np.float32), cam[CUT:]]); tr = [grow(t) for t in tr]; ln = tr[0]; v0 = ln.at(CUT - 1).copy(); lv = []
    for i in range(ADD): u = i / FPS; q = v0.copy(); k = sm(u, .1, .5) * (1 - sm(u, 2.5, 3.0)); q[0] = v0[0] + (2.2 - v0[0]) * k; q[1] = v0[1] * (1 - .6 * sm(u, .1, .5)); lv.append(q)      # sharp on the little bolt, then on his face
    tr[0] = join(ln.crop(0, CUT - 1), T(ln.dim, 1, CUT, CUT + ADD - 1, range(CUT, CUT + ADD), lv), ln.crop(CUT + ADD, 60000)); lamps = [G(q) for q in lamps]
    old = {a['who']: a for a in A if a['who'] in ('flex2', 'bolt')}; fx_old = old['flex2']['place'][0]
    for a in A:
        a['place'] = G(a['place']); a['cf'] = [(f if f < CUT else f + ADD, x, y) for f, x, y in a['cf']]; ts = a['times'][0]; L = {'Idle': 60}
        w0 = ts.at(CUT - 1); tm = T(3, 1, CUT, CUT + ADD - 1, list(range(CUT, CUT + ADD)), [[(w0[0] + (i + 1) / FPS) % (4. if a['who'] == 'flex2' else 2.5), 1, 0] for i in range(ADD)]); tm.f = [f | (J if i and tm.v[i][0] < tm.v[i - 1][0] else 0) for i, f in enumerate(tm.f)]
        if a['who'] == 'flex2': tm.v[:, 0] = w0[0]
        a['new'] = tm; a['tail'] = ts.crop(CUT, 60000, ADD); a['head'] = ts.crop(0, CUT - 1); [a.__setitem__(k, G(a[k])) for k in ('baby', 'sleep', 'sock', 'egg')]; a['mats'] = [(n, G(q)) for n, q in a['mats']]
    # Bolt: oh! - listens - waves
    bo = old['bolt']; bo['clips'].append('Wave'); ci = {n: i for i, n in enumerate(bo['clips'])}; plan = [(0., 'Idle', 1.), (.42, 'Scared', .8), (2.45, 'Idle', 1.), (4.35, 'Wave', 1.15)]; cf, v = [], []; w0 = bo['head'].at(CUT - 1)[0]; durs = {'Idle': 2., 'Scared': 46 / 24, 'Wave': 80 / 24}
    for i in range(ADD):
        u = i / FPS; k = max(j for j, q in enumerate(plan) if q[0] <= u + 1e-6); s0, n, sp = plan[k]; ta = (u - s0) * sp + (w0 if k == 0 else 0); ta = ta % durs[n] if n == 'Idle' else min(ta, durs[n] - .05); w = min(1, (u - s0) / .3) if k else 1; w = w * w * (3 - 2 * w); s1, m, sp1 = plan[k - 1] if k else plan[0]; tb = min((u - s1) * sp1 + (w0 if k == 1 else 0), 99); tb = tb % durs[m] if m == 'Idle' else min(tb, durs[m] - .05); cur = (CUT + i, ci[n], 255 if w >= 1 else ci[m])
        if not cf or cf[-1][1:] != cur[1:]: cf.append(cur); jump = True
        else: jump = False
        v.append((ta, w, 0 if w >= 1 else tb, jump or (bool(v) and ta < v[-1][0])))
    bo['new'] = T(3, 1, CUT, CUT + ADD - 1, [CUT + i | (J if q[3] and i else 0) for i, q in enumerate(v)], [q[:3] for q in v]); i6 = max(q for q in bo['cf'] if q[0] < CUT)[1:]; after = [q for q in bo['cf'] if q[0] >= CUT + ADD]; bo['cf'] = [q for q in bo['cf'] if q[0] < CUT] + cf + [(CUT + ADD, *i6)] + after
    base = bo['place'][0].at(CUT - 1).copy(); pl = []
    for i in range(ADD): u = i / FPS; q = base.copy(); q[1] += .16 * abs(math.sin((u - 4.35) * 6.3)) * (1 - sm(u, 5.2, 5.6)) if u > 4.35 else 0; q[1] += .10 * math.sin(math.pi * min(1, max(0, (u - 2.42) / .28))); d = -14 * sm(u, .5, .9) * (1 - sm(u, 2.5, 2.9)); q[3:7] = mul(quat((0, 1, 0), d), q[3:7]); pl.append(q)
    pt = bo['place'][0]; bo['place'] = [join(pt.crop(0, CUT - 1), T(8, 1, CUT, CUT + ADD - 1, range(CUT, CUT + ADD), pl), pt.crop(CUT + ADD, 60000))]
    for a in A: a['times'] = [join(a['head'], a['new'], a['tail'])]
    # Flex tucks the bolt away: after "...I like you." his hand goes to his chest
    fx = old['flex2']; N = lambda s: int(round(s * FPS)) + ADD; fx['clips'].append('Touch'); gi, tk = fx['clips'].index('Grab'), len(fx['clips']) - 1; T1, T2 = N(36.9), N(38.2) - 1; ot = fx['times'][0]; tv = []; hold = [f for f, _, _ in fx['cf']]
    for f in range(T1, T2 + 1): u = (f - T1) / FPS; w = sm(u, 0, .6); tv.append((min(9.9, 1.2 + u * 1.2), min(w, .999), ot.at(f)[0]))
    fx['cf'] = sorted([q for q in fx['cf']] + [(T1, tk, gi)]); fx['times'] = [join(ot.crop(0, T1 - 1), T(3, 1, T1, T2, range(T1, T2 + 1), tv), ot.crop(T2 + 1, 60000))]
    # the way of the little bolt
    pos = []; add = lambda f, p, q, s: pos.append((f, [*p, *q, s])); SZ = .36; lie = mul(quat((0, 1, 0), 35), quat((0, 0, 1), 90))
    A0, B0, C0 = np.array((-2.57, .62, -1.30)), np.array((-2.48, .10, -1.72)), np.array((-2.62, .10, -1.98))
    for i in range(3, ADD):
        u = (i - 3) / FPS
        if u < .34: k = u / .34; p = A0 + (B0 - A0) * k; p[1] = A0[1] + (B0[1] - A0[1]) * k * k; sp = u * 500
        elif u < .66: k = (u - .34) / .32; p = B0 + (C0 - B0) * k * .6; p[1] = .10 + .26 * 4 * k * (1 - k); sp = 170 + 500 * (u - .34)
        elif u < .86: k = (u - .66) / .20; p = B0 + (C0 - B0) * (.6 + .25 * k); p[1] = .10 + .08 * 4 * k * (1 - k); sp = 330 + 300 * (u - .66)
        else: k = min(1, (u - .86) / .5); k = 1 - (1 - k) ** 2; p = B0 + (C0 - B0) * (.85 + .15 * k); sp = 390 - 30 * k
        add(CUT + i, p, mul(mul(quat((0, 1, 0), 40 - 62 * min(1, u / 1.1)), quat((1, 0, 0), sp)), quat((0, 0, 1), 90 + (300 * (1 - u / .66) if u < .66 else 0))), SZ)
    s1 = T(8, 1, CUT + 3, CUT + ADD - 1, [f for f, _ in pos], [q for _, q in pos]); pos.clear(); fc = Cast('flex'); fp = fx['place'][0]; tt = fx['times'][0]; bp = bo['place'][0]; F0, F1, F2 = N(35.05), N(35.65), N(38.0)
    def hand(f):
        a = tt.at(f); g = f >= T1; M = fc.bone('hand_n', fp.at(f), 'Touch' if g else 'Grab', a[0], 'Grab' if g else None, a[2], a[1] if g else 1.); q = fc.bone('hand_p', fp.at(f), 'Touch' if g else 'Grab', a[0], 'Grab' if g else None, a[2], a[1] if g else 1.); return M, q
    for f in (N(34.5), N(35.6), N(36.8), T2): print('hands', f, [np.round(m[:3, 3], 2) for m in hand(f)])
    side = 0 if hand(F1)[0][1, 3] > hand(F1)[1][1, 3] else 1; grip = lambda f: (lambda M: M[:3, 3] + M[:3, 1] / np.linalg.norm(M[:3, 1]) * .16)(hand(f)[side]); st = bp.at(F0)[:3] + np.array((0, 1.55, 0))
    for f in range(F0, F2 + 1):
        if f <= F1: k = (f - F0) / (F1 - F0); p = st + (grip(F1) - st) * k; p[1] += .9 * 4 * k * (1 - k) * .6; q = quat((.3, .2, 1), 90 + 540 * k)
        else: p = grip(f); q = quat((.3, .2, 1), 90 + 540)
        add(f, p, q, SZ * .85 * (1 - sm((f - N(37.6)) / FPS, 0, .35)) + .001)
    s2 = T(8, 1, F0, F2, [f for f, _ in pos], [q for _, q in pos]); things = [(n, G(q)) for n, q in things] + [('BoltPart', [s1, s2])]
    fx2 = [(k, G(h), [loop(q) if k == 2 else G(q) for q in it]) if it is not None else (k, G(h), None) for k, h, it in F]
    say = [(a + (ADD / FPS if a > t0 else 0), b + (ADD / FPS if a > t0 else 0), w, x) for a, b, w, x in lines] + [(t0 + .85, t0 + 2.35, 2, b'You dropped a... bolt.'), (t0 + 2.85, t0 + 4.3, 2, b'Bolt? Is that your name?')]; say.sort()
    cuts = sorted([c if c < CUT else c + ADD for c in cuts]); o = mag + P('<HfH', frames + ADD, end + ADD / FPS, len(cuts)) + P('<%dH' % len(cuts), *cuts) + cam.astype('<f4').tobytes() + b''.join(t.out() for t in tr) + P('<B', len(lamps)) + b''.join(map(SP, lamps)) + P('<H', len(things)) + b''.join(S(n) + SP(q) for n, q in things) + P('<H', len(A))
    for a in A: o += S(a['who']) + S(a['look']) + SP(a['place']) + P('<B', len(a['clips'])) + b''.join(map(S, a['clips'])) + P('<H', len(a['cf'])) + b''.join(P('<HBB', *q) for q in a['cf']) + b''.join(SP(a[k]) for k in ('times', 'baby', 'sleep', 'sock', 'egg')) + P('<B', len(a['mats'])) + b''.join(S(n) + SP(q) for n, q in a['mats'])
    o += b'\0\0' + SP(sockets and G(sockets)) + P('<H', len(fx2)) + b''.join(P('<B', k) + SP(h) + (P('<H', len(it)) + b''.join(map(SP, it)) if it is not None else b'') for k, h, it in fx2) + P('<H', len(say)) + b''.join(P('<ffBH', a, b, w, len(x)) + x for a, b, w, x in say)
    gzip.GzipFile(f'{OUT}/{FILM}.gz', 'wb', 9, mtime=0).write(o); write_prop(); sound(t0, F0 / FPS, F1 / FPS)

def sound(t0, toss, catch):
    SR = 44100; x = np.frombuffer(subprocess.check_output(['ffmpeg', '-v', 'error', '-i', f'{RS}/{FILM}.ogg', '-f', 'f32le', '-ac', '2', '-ar', str(SR), '-']), '<f4').reshape(-1, 2).copy(); n = lambda s: int(round(s * SR)); X = n(.08)
    # more of the ship's hum with the slow beep of the machine (every 1.2 s), taken from a quiet place
    bed = x[n(t0) - n(10.8) - X:n(t0) - n(7.2)]; parts = [x[:n(t0)]]; ramp = np.linspace(0, 1, X)[:, None]
    def glue(a, b): a = a.copy(); a[-X:] = a[-X:] * np.sqrt(1 - ramp) + b[:X] * np.sqrt(ramp); return np.concatenate([a, b[X:]])
    y = glue(x[:n(t0)], bed); y = glue(y, bed)[:n(t0) + n(ADD / FPS)]; y = glue(y, x[n(t0) - X:]) ; rng = np.random.default_rng(3)
    def add(w, t): a = n(t); w = w[:max(0, len(y) - a)]; y[a:a + len(w)] += w[:, None] * .5
    def tone(f, d, g, dec): q = np.arange(n(d)) / SR; return np.sin(math.tau * f * q) * np.exp(-q * dec) * np.minimum(1, q / .003) * g
    def clink(t, g, f=3100): [add(tone(f * k, .5, g * h, 11 + 5 * i), t) for i, (k, h) in enumerate(((1, .5), (1.52, .35), (2.31, .25), (3.4, .12)))]
    def beep(ps, t, g=.24, gap=.14, d=.12):
        for k, p in enumerate(ps): q = np.arange(n(d)) / SR; add(np.sin(math.tau * 520 * p * q + 3 * np.sin(math.tau * 30 * q)) * np.exp(-q * 14) * np.minimum(1, np.minimum(q / .004, (d - q) / .02)) * g, t + k * gap)
    b = t0 + 3 / FPS; clink(b + .34, .30); clink(b + .66, .18, 3500); clink(b + .86, .10, 3900); beep((2.0, 2.0), t0 + 2.42); beep((1.5, 2., 2.5, 3., 2.5, 3., 3.6), t0 + 4.38, .26, .13); clink(catch, .24, 3300)
    y = np.clip(y, -1, 1); wv = f'{OUT}/x.wav'; w = wave.open(wv, 'wb'); w.setnchannels(2); w.setsampwidth(2); w.setframerate(SR); w.writeframes((y * 32767).astype('<i2').tobytes()); w.close(); subprocess.check_call(['ffmpeg', '-v', 'error', '-y', '-i', wv, '-c:a', 'libvorbis', '-q:a', '1.8', f'{OUT}/{FILM}.ogg']); os.remove(wv); print('sound', len(y) / SR)
main()
