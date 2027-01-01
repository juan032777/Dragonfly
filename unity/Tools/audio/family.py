# WORLD 1's ENDING: the voices of Nyx's family for the lullaby (P, Dec 31, 2026, 11:32 pm). One held note each, like NoteSing62/69 of the films: the game plays any tune with them (the player's own too).
# Usage: python3 family.py <folder for the notes> [preview.wav]
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from ceibah import *
def voice(m, d, v=1., size=1., vib=4.9, deep=.0065, air=.018, open_=.15, shake=0., fall=.022):
    """size: how big the one who sings is (1 = a woman); shake: a voice that is crying"""
    t = t_(d + .35); g = np.clip((t - .3) / .5, 0, 1); f = mf(m) * (1 + deep * np.sin(2 * np.pi * vib * t + m) * g + shake * .010 * np.sin(2 * np.pi * 7.3 * t + 2 * np.sin(2 * np.pi * 1.1 * t)) * g) * (1 - fall * np.exp(-t * 14)); ph = 2 * np.pi * np.cumsum(f) / SR; x = 0; G = lambda q, c, w: np.exp(-((q / size - c) / w) ** 2)
    for h in range(1, 14): q = mf(m) * h; x = x + np.sin(h * ph + h * .7) * (G(q, 320, 270) + .22 * G(q, 1000, 260) + .07 * G(q, 2500, 500) + open_ * (.7 * G(q, 760, 240) + .4 * G(q, 1250, 260) + .12 * G(q, 2850, 500)) + .10 / h ** 2)
    x = x + air * bp(rng.standard_normal(len(t)), 900, 5200); return x * np.minimum(1, t / .10) ** 1.3 * np.clip((d + .35 - t) / .38, 0, 1) * (1 - .18 * shake * np.clip(np.sin(2 * np.pi * 3.1 * t), 0, 1)) * v * .20
WHO = {'Nyx': (69, dict(size=1.25, vib=5.6, deep=.006, open_=.22, shake=.8, air=.030)), 'Honey': (69, dict(size=1.12, vib=5.0, open_=.20, shake=.5)), 'Brook': (69, dict(size=1.32, vib=5.9, deep=.005, open_=.10, shake=.6, air=.034)), 'Fern': (62, dict(size=.92, vib=4.4, deep=.005, open_=.16, shake=.5)), 'Flex': (57, dict(size=.80, vib=4.0, deep=.0025, open_=.06, air=.026, fall=.035)), 'Liora': (69, dict(size=1.0, vib=4.7, deep=.008, open_=.30, shake=.35))}
MID = [69, 66, 67, 69, 71, 69, 66, 62, 64, 66, 67, 66, 64, 62]; BT = [2, 1, 1, 1, 1, 3, 2, 1, 1, 1, 1, 2, 1, 3]
def save(path, x):
    w = path if path.endswith('.wav') else tempfile.mktemp('.wav'); x = np.atleast_2d(x); f = wave.open(w, 'wb'); f.setnchannels(x.shape[0]); f.setsampwidth(2); f.setframerate(SR); f.writeframes((np.clip(x, -1, 1).T * 32000).astype('<i2').tobytes()); f.close()
    if w != path: subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-i', w, '-c:a', 'libvorbis', '-q:a', '5', path], check=True)
def preview(path):
    """how it can sound with the original tune: Nyx alone, the three answer, then all of them, then far away one more"""
    B = .74; N = int(75 * SR); dry, wet = np.zeros((2, N)), np.zeros((2, N)); far = np.zeros((2, N)); pan = dict(Nyx=0, Honey=.5, Brook=-.5, Fern=.25, Flex=-.2)
    def line(who, a, b, t, g=1., oc=0):
        for k in range(a, b): s = voice(MID[k] + oc, BT[k] * B * .95, g, **WHO[who][1]); put(dry, s, t, pan[who], .85); put(wet, s, t, pan[who], 1.); t += BT[k] * B
        return t
    t = 1.; t = line('Nyx', 0, 7, t, .9) + 1.6
    for k, (w_, oc) in enumerate((('Honey', 0), ('Brook', 0), ('Fern', -12))): e = line(w_, 7, 14, t, (.75, .45, .7)[k], oc)
    t = e + 2.0
    for w_, a, oc, g in (('Nyx', 0, 0, .8), ('Honey', 2, 0, .55), ('Brook', 4, 12, .16), ('Fern', 6, -12, .75), ('Flex', 9, -12, .85)): e = line(w_, a, 14, t + sum(BT[:a]) * B, g, oc)
    s = voice(69, 3.6, .8, **WHO['Liora'][1]); put(far, lp(s, 1800), e + 3.2, 0, .9); L = int((e + 11) * SR); R2 = np.random.default_rng(5); out = np.zeros((2, N))
    for c in (0, 1): ir = R2.standard_normal(int(3.2 * SR)) * np.exp(-np.arange(int(3.2 * SR)) / SR * 1.9); ir = lp(ir, 4600); ir /= np.sqrt((ir ** 2).sum()); out[c] = dry[c] + sosfilt(butter(2, 180, 'high', fs=SR, output='sos'), .36 * fftconvolve(wet[c], ir)[:N] + .75 * fftconvolve(far[c], ir)[:N])
    out = out[:, :L]; out = out / np.abs(out).max() * .72; out[:, -SR:] *= np.linspace(1, 0, SR); save(path, out); print('preview', round(L / SR, 1), 's')
if __name__ == '__main__':
    for who, (m, k) in WHO.items(): x = voice(m, 3.2, 1., **k); save(os.path.join(sys.argv[1], 'Kin%s%d.ogg' % (who, m)), x / np.abs(x).max() * .8)
    if len(sys.argv) > 2: preview(sys.argv[2])
