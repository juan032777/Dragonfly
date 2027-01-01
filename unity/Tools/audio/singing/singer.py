"""A voice that really sings: Kokoro-82M (Apache 2.0, github.com/thewh1teagle/kokoro-onnx). Its graph is opened so that the lengths of the sounds and the pitch come from our notes, not from its own reading.
A song = list of (sounds before the vowel, vowel, sounds after it, note, beats); note None = rest."""
import os, json, numpy as np, onnx, onnxruntime as ort
from onnx import helper, TensorProto
D = os.path.dirname(os.path.abspath(__file__)); SR = 24000; FR = 600 / SR          # one step = 25 ms
CL, F0, EN = '/encoder/Clip_output_0', '/encoder/F0_proj/Conv_output_0', '/encoder/N_proj/Conv_output_0'
def build():
    m = onnx.load(D + '/kokoro-v1.0.onnx'); g = m.graph
    for o in (CL, F0, EN): g.output.append(helper.make_tensor_value_info(o, TensorProto.FLOAT, None))
    onnx.save(m, D + '/ask.onnx'); m = onnx.load(D + '/kokoro-v1.0.onnx'); g = m.graph
    for n in g.node:
        for i, x in enumerate(n.input):
            if x == CL: n.input[i] = 'my_len'
            if x == F0: n.input[i] = 'my_f0'
    g.input.append(helper.make_tensor_value_info('my_len', TensorProto.FLOAT, None)); g.input.append(helper.make_tensor_value_info('my_f0', TensorProto.FLOAT, None)); g.output.append(helper.make_tensor_value_info(EN, TensorProto.FLOAT, None)); onnx.save(m, D + '/sing.onnx')
if not os.path.exists(D + '/sing.onnx'): build()
ASK, SING = (ort.InferenceSession(D + '/' + n, providers=['CPUExecutionProvider']) for n in ('ask.onnx', 'sing.onnx')); VO = np.load(D + '/voices-v1.0.bin')
from kokoro_onnx.config import DEFAULT_VOCAB as VOCAB
def style(v, n): return sum(VO[k][min(n, 509)].reshape(1, 256) * w for k, w in v.items()).astype(np.float32)
mf = lambda m: 440 * 2 ** ((m - 69) / 12)
if __name__ == '__main__':
    ph = 'flI flI Ovəɹ ðə mun'; tk = [0] + [VOCAB[c] for c in ph] + [0]; st = style({'af_heart': 1}, len(ph)); o = ASK.run(None, dict(tokens=np.array([tk], np.int64), style=st, speed=np.ones(1, np.float32)))
    print([x.shape for x in o]); print(list(zip('_' + ph + '_', o[1].ravel().astype(int)))); print(o[2].ravel()[::4].round())
UNV = set('fstkphθʃʧ'); LONG = dict(l=3, ɹ=3, w=3, m=3, n=3, ŋ=3, j=3, s=4, f=4, h=2, t=3, k=3, p=3, d=3, b=2, ɡ=2, ð=2, v=2, z=3, θ=4, ʃ=4, ʧ=4)
def line(notes, beat, voice, oct=0, scoop=.5, vib=.24, seed=0, passes=3):
    """one breath of singing. notes: (before, vowel, after, midi, beats, True when a new word begins). Gives the sound and how long before the first beat it starts"""
    r = np.random.default_rng(seed); S = []; t = 0.
    for b, v, a, m, n, w in notes: S.append([t * beat, b, v, a, m, n * beat, w]); t += n
    end = t * beat; pre = .45 if S[0][1][:1] == 's' else .28; tk, ln, own = [0], [], []; cur = 0
    F = lambda s: int(round(s / FR)); on = [F(pre + x[0]) for x in S]
    L0 = lambda q, c: LONG.get(c, 3) + (3 if q == 0 and c == 's' else 0)
    first = sum(L0(q, c) for q, c in enumerate(S[0][1])); ln.append(max(1, on[0] - first)); own.append(-1); pos = ln[0]; sylstart = []
    for i, (s, b, v, a, m, d, w) in enumerate(S):
        for q_, c in enumerate(b): tk.append(VOCAB[c]); ln.append(L0(q_, c) if i == 0 else LONG.get(c, 3)); own.append((i, c)); pos += ln[-1]
        nxt = on[i + 1] - sum(LONG.get(c, 3) for c in S[i + 1][1]) - (1 if S[i + 1][6] else 0) if i + 1 < len(S) else F(pre + end - .06) + 0
        coda = sum(LONG.get(c, 3) for c in a); k = max(3, nxt - coda - pos); vs = [c for c in v if c not in 'ˈˌ']
        for c in v:
            if c in 'ˈˌ': tk.insert(len(tk), VOCAB[c]); ln.append(1); own.append((i, c)); k -= 1; pos += 1; continue
            q = k if c == vs[-1] else k // len(vs); q = max(1, k - sum(1 for _ in vs[1:]) * 3) if len(vs) > 1 and c == vs[0] else (3 if len(vs) > 1 else k); tk.append(VOCAB[c]); ln.append(q); own.append((i, c)); pos += q
        for c in a: tk.append(VOCAB[c]); ln.append(LONG.get(c, 3)); own.append((i, c)); pos += ln[-1]
        if i + 1 < len(S) and S[i + 1][6]: tk.append(VOCAB[' ']); ln.append(1); own.append((i, ' ')); pos += 1
    tk.append(0); ln.append(12); own.append(-1); n2 = sum(ln) * 2; f = np.zeros(n2); voi = np.zeros(n2, bool); p = 0
    for L, o in zip(ln, own): voi[p * 2:(p + L) * 2] = o != -1 and o[1] not in UNV; p += L
    T = np.arange(n2) * FR / 2 - pre; note = np.zeros(n2)
    for i, (s, b, v, a, m, d, w) in enumerate(S):
        st0 = s - sum(LONG.get(c, 3) for c in b) * FR * .6 if i else -9; note[T >= st0] = m + oct
    k = np.hanning(9); k /= k.sum(); note = np.convolve(np.pad(note, 4, 'edge'), k, 'valid'); c_ = np.zeros(n2)
    for i, (s, b, v, a, m, d, w) in enumerate(S):
        u = T - s; on_ = (u >= 0) & (u < d)
        if d > .55: c_ += on_ * vib * np.clip((u - .30) / .45, 0, 1) * np.sin(2 * np.pi * 5.25 * u + r.uniform(0, .6))
        c_ -= ((u > -.05) & (u < .30)) * scoop * np.exp(-np.maximum(0, u) * 16) * (1. if d > .45 else .5)
    dr = np.convolve(r.standard_normal(n2 + 40), np.hanning(41) / 20.5, 'valid')[:n2]; note = note + c_ + .07 * dr; f = np.where(voi, mf(note), 0)
    st = style(voice, len(tk) - 2); import parselmouth as pm
    go = lambda f: SING.run(None, dict(tokens=np.array([tk], np.int64), style=st, speed=np.ones(1, np.float32), my_len=np.array([ln], np.float32), my_f0=f.reshape(1, 1, -1).astype(np.float32)))[0].ravel()
    def miss(x):
        p = pm.Sound(x.astype(float), SR).to_pitch_ac(time_step=FR / 2, pitch_floor=65, pitch_ceiling=600); g = np.array([p.get_value_at_time(q) for q in (np.arange(n2) + .5) * FR / 2]); e = np.where(np.isfinite(g) & voi, 12 * np.log2(np.maximum(mf(note), 1) / np.where(np.isfinite(g), g, 1)), np.nan); e[abs(e) > 7] = np.nan; return e
    best = None; add = np.zeros(n2)
    for it in range(passes):
        x = go(np.where(voi, mf(note + add), 0)); e = miss(x); k = np.isfinite(e); q = np.median(abs(e[k])) + np.mean(abs(e[k])) if k.any() else 99
        if best is None or q < best[0]: best = (q, x)
        if it == passes - 1 or not k.any(): break
        w = np.hanning(13); z = np.where(k, e, 0); add = np.clip(add + .8 * np.convolve(z, w, 'same') / np.maximum(np.convolve(k.astype(float), w, 'same'), .5), -4, 4)
    x = best[1].copy(); z = max(0, int((pre - first * FR - .03) * SR)); x[:z] = 0; fa = min(480, len(x) - z); x[z:z + fa] *= np.linspace(0, 1, fa)
    return x, pre, dict(f=f, note=note, ln=ln, q=best[0])
