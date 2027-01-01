import sys, singer as S, voice2 as V2, words as W
from band import *
import os, pickle
PICK = pickle.load(open('pick.pkl', 'rb')) if os.path.exists('pick.pkl') else {}      # the best take of every line, chosen by audition.py
def up(x): return resample_poly(x, 147, 80)
def tidy(x):
    x = hp(x, 95); ess = bp(x, 5200, 9500); e = np.sqrt(uniform_filter1d(ess ** 2, 300) + 1e-12); x = x - ess * np.clip(1 - .035 / np.maximum(e, 1e-6), 0, .25)
    x = press(x, .05, 3.2); x = x + .34 * bp(x, 2300, 5200) + .30 * hp(x, 7000) - .18 * bp(x, 230, 420); return x
import json; TAKES = json.load(open('takes.json')) if os.path.exists('takes.json') else {}
BASE = dict(V=.42, P=.60, C=.84, F=.95, E=.72); STRONG = {'wI': .12, 'fɹi': .14, 'wɪŋz': .12, 'jʌ': .08}
def sing(part_filter, voice, oct, shift=lambda m: 0, seed=0, late=0., vib=.32):
    out = np.zeros(N + SR * 4)
    for name, text, st in W.SONG:
        if not part_filter(name): continue
        bs = W.breaths(text, st)[0]
        for bi, (t0, b) in enumerate(bs):
            h = [BASE[name] + .10 * bi / max(1, len(bs) - 1) * (name in 'VP') + (.11 if c + v in ('wI', 'fɹi', 'wɪ') and n >= 1 else 0) + (.05 if m >= 74 else 0) for c, v, a, m, n, w in b]
            b = [(c, v.replace('I', 'aɪ').replace('W', 'aʊ'), a, m + shift(m), n, w) for c, v, a, m, n, w in b]; V2.SPL, V2.GAIN, V2.ROW, V2.CAP = TAKES.get(str(t0), V2.DEF); x, pre, q = V2.line(b, U, voice, oct, h, vib, seed + int(t0 * 2)); x = up(x); i = int((t0 * U - pre + late) * SR); out[i:i + len(x)] += x[:len(out) - i]
    if seed == 1: np.save('lead.npy', out)
    k = np.sqrt((out[abs(out) > 1e-4] ** 2).mean()); return tidy(out / k * .09)
SCALE = [59, 61, 62, 64, 66, 67, 69, 71, 73, 74, 76, 78]
third = lambda m: SCALE[SCALE.index(m) - 2] - m if m in SCALE and SCALE.index(m) >= 2 else 0
def vocals(voice, oct, alt):
    lead = sing(lambda n: 1, voice, oct, seed=1); dbl = [sing(lambda n: n in 'CF', alt if s_ > 0 else voice, oct, seed=40 * s_ + 90, late=.014 + .008 * s_) for s_ in (-1, 1)]; har = [sing(lambda n: n in 'CF', alt, oct, third, seed=7, late=.010), sing(lambda n: n == 'F', voice, oct, lambda m: third(m) + 0, seed=17, late=.02)]
    d = np.zeros((2, len(lead))); w = np.zeros_like(d)
    for x, p, g, r in ((lead, 0, 1., .30), (dbl[0], -.75, .17, .2), (dbl[1], .75, .17, .2), (har[0], -.55, .21, .35), (har[1], .55, .18, .35)):
        a = (p + 1) * np.pi / 4; d += np.stack([np.cos(a) * x, np.sin(a) * x]) * g * 1.414; w += np.stack([np.cos(a) * x, np.sin(a) * x]) * r * g * 1.414
    ec = np.zeros_like(w); n = int(.75 * U * SR); ec[0, n:] += .30 * w[0, :-n]; ec[1, 2 * n:] += .20 * w[1, :-2 * n]; return d + .42 * room(w, 2.2, 3.0, 6500, 3) + lp(ec, 3500)
def mix(parts, voc, gv=1.):
    AIM = dict(guitar=.046, piano=.040, bass=.056, drums=.066, strings=.034); G = {k: AIM[k] / np.sqrt((p.d ** 2).mean()) for k, p in parts.items()}; wet = sum(G[k] * p.w for k, p in parts.items()); m = sum(G[k] * p.d for k, p in parts.items()); m = m + .40 * room(wet, 2.0, 3.2, 6000, 9)
    if voc is not None:
        a_ = np.sqrt((voc ** 2).mean(0)); voc = voc / np.sqrt((voc[:, a_ > .012] ** 2).mean()) * .125
        env = np.sqrt(uniform_filter1d((voc ** 2).mean(0), int(.15 * SR)) + 1e-9); duck = 1 - .36 * np.clip(env / .07, 0, 1); mid = bp(m, 600, 6500); m = m - mid * (1 - duck) * 1.2; m = m + voc * gv
    m = press(m, .16, 1.8, rel=.2); m = m[:, :int((LEN + 2.4) * SR)]; f = int(2.2 * SR); m[:, -f:] *= np.linspace(1, 0, f) ** 1.5; m = np.tanh(m / np.percentile(abs(m), 99.985) * .92); return m / abs(m).max() * .86
def save(p, m):
    f = wave.open('/tmp/sing/x.wav', 'wb'); f.setnchannels(2); f.setsampwidth(2); f.setframerate(SR); f.writeframes((m.T * 32000).astype('<i2').tobytes()); f.close(); subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-i', '/tmp/sing/x.wav', '-b:a', '224k', p], check=True)
if __name__ == '__main__':
    parts = band(); v = vocals({'am_fenrir': .75, 'am_liam': .25}, -12, {'am_eric': 1}); r = lambda x: float(np.sqrt((x ** 2).mean())); print({k: round(r(p.d), 4) for k, p in parts.items()}, 'voice', round(r(v), 4)); np.save('v.npy', v)
    save('/tmp/sing/Stay-Wild-with-guide-voice.mp3', mix(parts, v, float(sys.argv[1]) if len(sys.argv) > 1 else 1.)); save('/tmp/sing/Stay-Wild-music-only.mp3', mix(parts, None))
