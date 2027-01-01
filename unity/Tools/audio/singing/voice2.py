"""Second singer (Jan 1, 2027). P: the voice slips on "wild", and it needs more heart. The old one drew long vowels with the speech model itself, which lets go of the note after about .3 s.
Now the model only speaks each sound at a natural length; WORLD (pyworld) then stretches the vowels, puts every moment exactly on the note and adds the feeling: swells, brighter when strong, late vibrato, breath."""
import numpy as np, pyworld as pw, singer as S
from scipy.ndimage import gaussian_filter1d as G
SR, FR = 24000, S.FR; CAP = 11; K = 5; SPL = 'stkpfθhʃʧʤzdɡb'; GAIN = 2.; ROW = 60; DEF = (SPL, GAIN, ROW, CAP)                                    # CAP: longest spoken vowel, K: 5 ms steps in one 25 ms step
def hold(u, A, B, e, mid, g):
    """stretch only the part of the vowel where the voice really sounds"""
    k = np.flatnonzero(np.diff(np.r_[0, g.astype(int), 0])); runs = [(a, b) for a, b in zip(k[::2], k[1::2])]
    if not runs: return np.where(u < e, u, np.where(u > B - e, A - (B - u), e + mid * (A - 2 * e)))
    a, b = max(runs, key=lambda q: q[1] - q[0]); b = max(a + 1, b - 1); p = min(e, a + 4.); q = b if b < A - e else A - e
    if b >= A - e: return np.where(u < p, u, np.where(u > B - e, A - (B - u), p + np.clip((u - p) / max(1, B - e - p), 0, 1) * max(0, q - p)))
    return np.minimum(p + np.clip((u - p) / max(1, B - p), 0, 1) * max(0, b - p), np.maximum(u, 0) + 0 * u)
def line(notes, beat, voice, oct=-12, heart=.6, vib=.32, seed=0, grow=.35):
    """notes as in singer.py. heart 0..1: how strong this breath is sung, per note if a list. Gives sound, seconds before the first beat"""
    r = np.random.default_rng(seed); L = dict(S.LONG, l=5, h=3, ʤ=4); n = len(notes); ht = heart if isinstance(heart, (list, tuple)) else [heart] * n
    st_, t = [], 0.
    for x in notes: st_.append(t * beat); t += x[4]
    end = t * beat; pre = .5; tok, sh, lo, own = [0], [], [], [None]; F = lambda s: int(round(s / FR)); on = [F(pre + s) for s in st_]
    first = 7 if notes[0][0] == 's' else sum(L.get(c, 3) for c in notes[0][0]); sh.append(6); lo.append(on[0] - first); pos = lo[0]
    for i, (b, v, a, m, d, w) in enumerate(notes):
        for c in b: tok.append(S.VOCAB[c]); q = 7 if b == 's' else L.get(c, 3); sh.append(q); lo.append(q); own.append((i, c)); pos += q
        nx = on[i + 1] - (7 if notes[i + 1][0] == 's' else sum(L.get(c, 3) for c in notes[i + 1][0])) - (1 if notes[i + 1][5] else 0) if i + 1 < n else F(pre + end - .05)
        vs = [c for c in v if c not in 'ˈˌ']; tail = (min(6, max(3, F(d * beat * .22))) if len(vs) > 1 else 0); room = max(3 + tail, nx - sum(6 if c in 'mnŋ' and i == n - 1 else L.get(c, 3) for c in a) - pos)
        for c in vs:
            q = tail if len(vs) > 1 and c == vs[-1] else room - tail; tok.append(S.VOCAB[c]); sh.append(min(CAP, q)); lo.append(q); own.append((i, c)); pos += q
        for c in a: tok.append(S.VOCAB[c]); q = 6 if c in 'mnŋ' and i == n - 1 else L.get(c, 3); sh.append(q); lo.append(q); own.append((i, c)); pos += q
        if i + 1 < n and notes[i + 1][5]: tok.append(S.VOCAB[' ']); sh.append(1); lo.append(1); own.append((i, ' ')); pos += 1
    tok.append(0); sh.append(10); lo.append(10); own.append(None); note = lambda i: notes[i][3] + oct
    # spoken word by word, flat on the note: inside a whole line the model gets weaker and weaker
    ns = sum(sh) * K; fq0 = 1025 if False else pw.get_cheaptrick_fft_size(SR) // 2 + 1; sp = np.full((ns, fq0), 1e-13); ap = np.ones((ns, fq0)); good = np.zeros(ns, bool); raw = np.zeros((ns + 4) * 120); starts = np.r_[0, np.cumsum(sh)]; st = S.style(voice, min(200, len(tok) + ROW)); j = 1
    while j < len(tok) - 1:
        e_ = j
        while e_ < len(tok) - 1 and own[e_][1] != ' ': e_ += 1
        ids, ln, f, voi = [0], [6], [0.] * 12, [False] * 12
        for q in range(j, e_): ids.append(tok[q]); ln.append(sh[q]); v_ = own[q][1] not in S.UNV; f += [S.mf(note(own[q][0]))] * sh[q] * 2; voi += [v_] * sh[q] * 2
        ids.append(0); ln.append(8); f += [0.] * 16; voi += [False] * 16; f, voi = np.array(f), np.array(voi); nw = sum(ln) * K
        x = S.SING.run(None, dict(tokens=np.array([ids], np.int64), style=st, speed=np.ones(1, np.float32), my_len=np.array([ln], np.float32), my_f0=np.where(voi, f, 0).reshape(1, 1, -1).astype(np.float32)))[0].ravel().astype(float); x = np.pad(x, (0, max(0, nw * 120 - len(x) + 240)))
        T = np.arange(nw) * .005; idx = np.minimum((np.arange(nw) / K * 2).astype(int), len(f) - 1); f0 = np.where(voi[idx], f[idx], 0.).astype(float); f1 = pw.stonemask(x, f0, T, SR); f1 = np.where((f0 > 0) & (abs(12 * np.log2(np.maximum(f1, 1) / np.maximum(f0, 1))) < 2), f1, f0)
        sp_ = pw.cheaptrick(x, f1, T, SR); ap_ = pw.d4c(x, f1, T, SR, threshold=.0); fb = np.linspace(0, SR / 2, ap_.shape[1]); g_ = (f0 > 0) & (ap_[:, (fb > 300) & (fb < 2200)].mean(1) < .30)
        A0 = starts[j] * K; n_ = (starts[e_] - starts[j]) * K + (K if e_ < len(tok) - 1 else 2 * K); n_ = min(n_, ns - A0); sp[A0:A0 + n_] = sp_[6 * K:6 * K + n_]; ap[A0:A0 + n_] = ap_[6 * K:6 * K + n_]; good[A0:A0 + n_] = g_[6 * K:6 * K + n_]; raw[A0 * 120:(A0 + n_) * 120] = x[6 * K * 120:(6 * K + n_) * 120]; j = e_ + 1
    # where every moment of the song comes from
    nl = sum(lo) * K; src = np.zeros(nl); ps = pl = 0; vo = np.zeros(nl, bool); vow = np.zeros(nl, bool); con = np.zeros(nl); who = np.full(nl, -1); inv = np.zeros(nl, bool)
    for a_, b_, o in zip(sh, lo, own):
        A, B = a_ * K, b_ * K; u = np.arange(B) + .5
        if B > A and o: e = min(A * .36, 18); mid = np.clip((u - e) / (B - 2 * e), 0, 1); s = hold(u, A, B, e, mid, good[ps:ps + A])
        else: s = u * A / max(1, B)
        src[pl:pl + B] = ps + s
        if o: who[pl:pl + B] = o[0]; vo[pl:pl + B] = o[1] not in S.UNV and o[1] != ' '; inv[pl:pl + B] = o[1] in 'aAeEiIoOuUæɑɔəɛɜɚʊʌWQYɪlmnŋɹwjvð' or b_ > A
        if o: vow[pl:pl + B] = o[1] in 'aAeEiIoOuUæɑɔəɛɜɚʊʌWQYɪ'; con[pl:pl + B] = {'s': 7, 't': 7, 'k': 7, 'p': 7, 'f': 8, 'θ': 9, 'h': 7, 'ʃ': 5, 'ʧ': 6, 'ʤ': 7, 'd': 4, 'b': 4, 'ɡ': 4, 'z': 5, 'ð': 4, 'v': 4}.get(o[1], 0)
        ps += A; pl += B
    for i in range(1, nl - 1):
        if not vo[i] and who[i] >= 0 and vo[i - 1] and vo[min(nl - 1, i + K)]: vo[i] = True if src[i] % 1 < 0 else vo[i]
    i0 = np.clip(src.astype(int), 0, ns - 1); i1 = np.minimum(i0 + 1, ns - 1); w = (src - i0)[:, None]; sp2 = np.exp((1 - w) * np.log(sp[i0] + 1e-16) + w * np.log(sp[i1] + 1e-16)); ap2 = np.clip((1 - w) * ap[i0] + w * ap[i1], 1e-4, 1)
    # the tune: clean on the note, short glides, vibrato only late on long notes
    Tl = np.arange(nl) * .005 - pre; no = np.zeros(nl)
    for i, (b, v, a, m, d, w_) in enumerate(notes): no[Tl >= (st_[i] - sum(L.get(c, 3) for c in b) * FR * .7 if i else -9)] = note(i)
    no = G(no, 4.5); dep = np.zeros(nl); hh = np.zeros(nl)
    for i, (b, v, a, m, d, w_) in enumerate(notes):
        D = d * beat; u = (Tl - st_[i]) / D; k = (who == i); s = Tl - st_[i]
        if D > .5: dep += k * np.clip((s - .32) / .5, 0, 1) * np.clip((D - s) / .12, 0, 1) * vib * (.6 + .6 * ht[i])
        no -= k * (s > -.06) * .22 * np.exp(-np.maximum(s, 0) / .035)
        hh += k * (ht[i] + (grow * (np.sin(np.pi * np.clip(u, 0, 1) ** .8) - .35) if D > .5 else -.08 + .1 * (d >= .9)))
    ph = 2 * np.pi * np.cumsum(5.5 + .25 * G(r.standard_normal(nl), 60) * 8) * .005; no += dep * np.sin(ph) + .05 * G(r.standard_normal(nl), 12) * 6; hh = np.clip(G(hh, 9), 0, 1.25)
    # the same loudness inside a held vowel, then the feeling on top
    en = 10 * np.log10(sp2.mean(1) + 1e-14); ref = np.zeros(n)
    for i in range(n): k = (who == i) & vow; ref[i] = np.percentile(en[k], 70) if k.any() else -40
    fix = np.zeros(nl); aim = np.median(ref); k = (who >= 0) & vow; fix[k] = np.clip(.6 * (aim - ref[who[k]]) + np.maximum(0, ref[who[k]] - 2 - en[k]) * .8, -6, 9); fix = G(fix, 4) + G(con, 1.5)
    fq = np.linspace(0, SR / 2, sp.shape[1]); sh_ = 1 / (1 + (1500 / np.maximum(fq, 1)) ** 2); ring = np.exp(-((fq - 2900) / 700) ** 2)
    db = fix[:, None] + (hh - .6)[:, None] * 9 + sh_[None] * (hh - .55)[:, None] * 9 + ring[None] * hh[:, None] * 4; sp2 = sp2 * 10 ** (db / 10)
    ap2 = np.clip(ap2 * (1 + .9 * np.clip(.6 - hh, 0, 1))[:, None] * np.where(hh > .8, .8, 1)[:, None], 1e-4, 1)
    lim = np.interp(fq, [0, 1500, 4000, 8000, 12000], [.03, .08, .30, .65, .9]); ap2 = np.where((vo & inv)[:, None], np.minimum(ap2, lim[None] * (1 + .9 * np.clip(.7 - hh, 0, 1))[:, None]), ap2)
    fo = np.where(vo, S.mf(no), 0); y = pw.synthesize(fo.astype(np.float64), np.ascontiguousarray(sp2), np.ascontiguousarray(ap2), SR, 5.); e = int(.012 * SR); ps = pl = 0
    for q_, (a_, b_, o) in enumerate(zip(sh, lo, own)):
        if o and o[1] in SPL and a_ == b_:
            A, B = ps * K * 120, pl * K * 120; m_ = a_ * K * 120; h_ = 120; c0, c1 = max(0, A - h_), A + m_ + h_; seg = raw[c0:c1]; B0 = B - (A - c0); seg = seg[:len(y) - B0]; w_ = np.ones(len(seg)); w_[:2 * h_] = np.linspace(0, 1, 2 * h_); w_[-2 * h_:] = np.linspace(1, 0, 2 * h_); g_ = 10 ** ((np.clip(fix[min(nl - 1, pl * K + 2)], 0, 6) * .7 + GAIN) / 20); y[B0:B0 + len(seg)] = y[B0:B0 + len(seg)] * (1 - w_) + seg * w_ * g_
        ps += a_; pl += b_
    z = max(0, int((pre - first * FR - .035) * SR)); y[:z] = 0; y[z:z + e] *= np.linspace(0, 1, e)
    # he breathes in first
    bl = int(.26 * SR); be = z - int(.03 * SR)
    if be - bl > 0: from scipy.signal import butter, sosfilt; q = sosfilt(butter(2, [900, 5200], 'band', fs=SR, output='sos'), r.standard_normal(bl)); y[be - bl:be] += q * np.sin(np.pi * np.linspace(0, 1, bl) ** 1.6) ** 2 * abs(y).max() * .035
    return y, pre, dict(fo=fo, no=no, who=who)
