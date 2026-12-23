# The siren's song: one far-off voice, no words, in the same key as the night music. Usage: python3 siren_song.py <Resources/Music>
import sys
from music import *
FORM = {'oo': ((330, 1.0, 60), (760, .28, 90), (2500, .05, 160)), 'ah': ((720, 1.0, 90), (1150, .6, 110), (2700, .12, 180))}
def line(notes, beat, L):
    """Notes slide into each other; a voice made of harmonics shaped by a mouth that opens and closes."""
    N = int(L * SR); t = np.arange(N) / SR; f = np.zeros(N); a = np.zeros(N); o = np.zeros(N); at = 0.0
    for m, b, op in notes:
        s, e = int(at * SR), min(N, int((at + b * beat) * SR)); at += b * beat
        if m: f[s:e] = mf(m); a[s:e] = 1; o[s:e] = op
        else: f[s:e] = f[s - 1] if s else 440
    k = int(.11 * SR); ker = np.hanning(k); ker /= ker.sum(); f = np.exp(np.convolve(np.log(np.maximum(f, 50)), ker, 'same')); k = int(.30 * SR); ker = np.hanning(k); ker /= ker.sum(); a = np.convolve(a, ker, 'same'); o = np.convolve(o, ker, 'same')
    r = np.random.default_rng(3); drift = np.interp(t, np.linspace(0, L, 60), r.normal(0, .0025, 60)); f = f * (1 + drift + .011 * np.sin(2 * np.pi * 5.1 * t + 1.2 * np.sin(2 * np.pi * .23 * t)) * np.clip(a, 0, 1)); ph = 2 * np.pi * np.cumsum(f) / SR; x = np.zeros(N)
    for h in range(1, 15):
        fh = f * h; g = sum((1 - o) * w * np.exp(-((fh - c) / (3.0 * bw)) ** 2) for c, w, bw in FORM['oo']) + sum(o * w * np.exp(-((fh - c) / (3.0 * bw)) ** 2) for c, w, bw in FORM['ah']); x += np.sin(ph * h + h) * (g + .10 / h ** 1.6) * (fh < 9000)
    return (x + .02 * bp(r.standard_normal(N), 900, 5200)) * a
B = .82
S1 = [(0, 1, 0), (66, 2, 0), (71, 3, .5), (73, 1, .5), (74, 4, .9), (73, 1, .6), (71, 2, .4), (69, 1, .3), (71, 5, .2), (0, 2, 0), (71, 1, .3), (74, 2, .7), (78, 4, 1), (76, 1, .8), (74, 1, .6), (73, 1, .5), (74, 2, .6), (69, 1, .3), (66, 5, .1), (0, 2, 0)]
S2 = [(0, 1, 0), (0, 16, 0), (62, 6, .1), (0, 4, 0), (66, 3, .2), (69, 5, .5), (67, 2, .3), (66, 6, .1), (0, 3, 0)]
if __name__ == '__main__':
    L = sum(b for _, b, _ in S1) * B; pad_ = L + 5; v = line(S1, B, pad_) + .42 * line(S2, B, pad_); N = len(v); wet = fftconvolve(v, IR)[:N]; wet2 = fftconvolve(wet, IR)[:N]; mix = v * .34 + wet * .62 + wet2 * .9; n = int(L * SR); loop = mix[:n].copy(); loop[:N - n] += mix[n:]; loop = np.tanh(loop / np.abs(loop).max() * 1.1) * .82; write_ogg(loop, sys.argv[1] + '/SirenSong.ogg'); print(round(L, 1), 's')
