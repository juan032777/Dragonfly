"""Slowed + reverb (P, 10:54 am: half speed "sounds great slowed and reverb"). Writes the music to record over, and a practice version in which a piano plays the tune."""
import sys; sys.path[:0] = ['/tmp/sing/v3', '/tmp/sing']
from band import *; import subprocess
def mix(parts):
    AIM = dict(guitar=.046, piano=.040, bass=.056, drums=.058, strings=.036); G = {k: AIM[k] / np.sqrt((p.d ** 2).mean()) for k, p in parts.items()}; wet = sum(G[k] * p.w for k, p in parts.items()); m = sum(G[k] * p.d for k, p in parts.items()); return m + .40 * room(wet, 2.0, 3.2, 6000, 9)
def slow(x, p):
    x.T.astype('<f4').tofile('/tmp/sing/v3/a.raw'); subprocess.run(['ffmpeg', '-y', '-v', 'error', '-f', 'f32le', '-ac', '2', '-ar', str(SR), '-i', '/tmp/sing/v3/a.raw', '-af', 'rubberband=tempo=0.5:transients=smooth:window=long:pitchq=quality', '-f', 'f32le', '/tmp/sing/v3/b.raw'], check=True); return np.fromfile('/tmp/sing/v3/b.raw', '<f4').reshape(-1, 2).T.astype(float)
def finish(m, p, db):
    m = m + .85 * room(hp(m, 180), 5.5, 1.15, 5200, 5); m = press(m, .16, 1.7, rel=.25); f = int(5 * SR); m[:, -f:] *= np.linspace(1, 0, f) ** 1.5; m = np.tanh(m / np.percentile(abs(m), 99.98) * .9); m = m / abs(m).max() * .84; m.T.astype('<f4').tofile('/tmp/sing/v3/c.raw'); subprocess.run(['ffmpeg', '-y', '-v', 'error', '-f', 'f32le', '-ac', '2', '-ar', str(SR), '-i', '/tmp/sing/v3/c.raw', '-b:a', '224k', p], check=True)
m = mix(band())[:, :int((LEN + 1.5) * SR)]; s = slow(m, None); s = np.pad(s, ((0, 0), (0, int(3.5 * SR)))); k = .1 / np.sqrt((s ** 2).mean()); s *= k
finish(s.copy(), '/tmp/sing/v3/Stay-Wild-slow-music.mp3', 0)
# the tune on a piano, at the slow speed, so nothing is stretched
U2 = 120 / W.BPM; t = np.zeros_like(s); q = R
for name, text, st0 in W.SONG:
    for t0, b in W.breaths(text, st0)[0]:
        z = t0
        for c, v, a, n_, d, w in b:
            x = piano(n_, 1.) ; e = int(min(len(x) / SR, d * U2 + .5) * SR); x = x[:e] * np.clip((e - np.arange(e)) / (.3 * SR), 0, 1); i = int(z * U2 * SR); x = x[:max(0, t.shape[1] - i)]; t[:, i:i + len(x)] += x; z += d
t *= .17 / np.sqrt((t[:, abs(t).max(0) > .01] ** 2).mean()); finish(s * .72 + t, '/tmp/sing/v3/Stay-Wild-slow-practice.mp3', 0)
for n_, tx, st0 in W.SONG:
    for t0, b in W.breaths(tx, st0)[0]: z = t0 * U2; print(n_, f'{int(z // 60)}:{z % 60:04.1f}', len(b))
