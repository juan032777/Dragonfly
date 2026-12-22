# Fire Realm music, rendered in code: Bolt's lullaby turned to D minor and driven by low strings and war drums.
#   FireRealm.ogg     the Fire levels (dark, driving, about a minute, loops)
#   InfernoDrake.ogg  the Inferno Drake, all three phases (the same tune, faster and heavier, with a choir)
# Usage: python3 music_fire.py <out folder>
import sys, os
from music import *   # the lullaby, the shared instruments and the reverb

MINOR = {66: 65, 71: 70, 73: 72, 59: 58, 54: 53, 61: 60, 78: 77}    # F# B C# become F Bb C: the major tune turns minor
dark = lambda mel: [(MINOR.get(m, m), b) for m, b in mel]
A_DARK = dark(LULL_A) + [(57, 3)]
B_DARK = dark(LULL_B)
Dm, Bb, Gm, AM, Eb, C = (38, 45, 50, 53), (34, 41, 50, 53), (31, 43, 50, 58), (33, 45, 52, 61), (39, 46, 51, 55), (36, 43, 52, 55)
CH_A = [Dm, Dm, Bb, Bb, Gm, Gm, Dm, AM]        # one chord a bar
CH_B = [Gm, Gm, AM, AM, Bb, Bb, AM, AM]
CH_I = [Dm, Dm, Eb, Eb, Dm, Dm, Eb, AM]        # the half step up to E flat is the "danger" sound
assert phrase_len(A_DARK) == 24 and phrase_len(B_DARK) == 24

IR_R = rng.standard_normal(len(IR)) * np.exp(-np.arange(len(IR)) / SR * 2.6)
IR_R = lp(IR_R, 6000); IR_R /= np.abs(IR_R).sum() ** 0.5 * 8

def saws(m, t, cents=(-9, 0, 8)): return sum(2 * ((t * mf(m) * 2 ** (c / 1200) + 0.37 * i) % 1) - 1 for i, c in enumerate(cents)) / len(cents)
def spicc(m, v):            # short, biting low strings
    t = t_(0.24); x = saws(m, t)
    x = lp(x, 1300) * 0.6 + lp(x, 4200) * np.exp(-t * 24) * 1.1
    return att(x * np.exp(-t * 13), 0.004) * v * 0.55
def horn(m, d, v):          # the tune, on something like massed horns: opens up as it is held
    t = t_(d); f = mf(m) * (1 + 0.0035 * np.sin(2 * np.pi * 5 * t) * np.clip((t - 0.25) / 0.3, 0, 1)); ph = np.cumsum(f) / SR
    x = np.zeros(len(t)); bright = 0.35 + 0.65 * np.minimum(1, t / 0.16)
    for k in range(1, 11): x += np.sin(2 * np.pi * k * ph) / k * np.exp(-(k - 1) * 0.27 / bright)
    env = np.minimum(1, t / 0.035) * (0.8 + 0.2 * np.exp(-t * 4)) * np.clip((d - t) / 0.07, 0, 1)
    return np.tanh(x * 1.3) * env * v * 0.3
def choir(ms, d, v):        # "ah": saws through three vowel bands
    t = t_(d); x = sum(saws(m, t * (1 + 0), (-14, -5, 6, 13)) for m in ms) / len(ms)
    x = bp(x, 560, 820) * 1.3 + bp(x, 1000, 1300) * 0.8 + bp(x, 2500, 2900) * 0.25 + lp(x, 400) * 0.25
    return x * np.minimum(1, t / 0.18) * np.clip((d - t) / 0.25, 0, 1) * v * 0.85
def low(m, d, v):           # sub drone under each bar
    t = t_(d); return (np.sin(2 * np.pi * mf(m) * t) + 0.9 * lp(saws(m, t), 500)) * np.minimum(1, t / 0.03) * np.clip((d - t) / 0.08, 0, 1) * v * 0.13
def taiko(v, f0=62):
    t = t_(0.7); ph = 2 * np.pi * np.cumsum(f0 + 75 * np.exp(-t * 32)) / SR
    return (np.sin(ph) * np.exp(-t * 8) * 0.75 + 0.5 * np.sin(2.3 * ph) * np.exp(-t * 14) + bp(rng.standard_normal(len(t)), 250, 2600) * np.exp(-t * 38) * 1.5) * v * 0.62
def rim(v):
    t = t_(0.09); return bp(rng.standard_normal(len(t)), 900, 3800) * np.exp(-t * 55) * v * 0.6
def anvil(v):               # the forge: a struck bar of metal
    t = t_(1.1); x = sum(a * np.sin(2 * np.pi * f * t) * np.exp(-t * k) for f, a, k in ((830, 1, 5), (1377, .7, 7), (2153, .6, 9), (3411, .4, 14), (4730, .25, 20)))
    return att(x, 0.001) * v * 0.16
def hiss(d, v):             # a rush of fire that swells into the next section
    t = t_(d); return bp(rng.standard_normal(len(t)), 500, 5000) * (t / d) ** 2.5 * np.clip((d - t) / 0.05, 0, 1) * v * 0.35

def fire_track(sections, q):
    """sections: (melody or None, chords, parts). q: seconds a beat (3 beats a bar, 8 bars a section)."""
    L = len(sections) * 24 * q; n = int(L * SR); N = n + int(3 * SR)
    dry = np.zeros((N, 2)); send = np.zeros((N, 2))
    def put(x, at, pan=0.0, wet=0.3):
        s = int(round(at * SR)); 
        if s < 0: s += n
        a = (pan + 1) * np.pi / 4; st = np.stack([x * np.cos(a), x * np.sin(a)], 1) * 1.2
        dry[s:s + len(x)] += st[:N - s]; send[s:s + len(x)] += st[:N - s] * wet
    for si, (mel, chords, parts) in enumerate(sections):
        t0 = si * 24 * q
        loud = 'full' in parts
        for b, ch in enumerate(chords):
            tb = t0 + b * 3 * q; last = b == 7
            put(low(ch[0], 3 * q, 1.0 if loud else 0.8), tb, 0, 0.1)
            # the gallop: six eighths a bar, leaning on 1 and 4
            pat = [ch[0] + 12, ch[1], ch[0] + 12, ch[2], ch[1], ch[0] + 12]
            for k, m in enumerate(pat):
                put(spicc(m, (1.0 if k in (0, 3) else 0.62) * (1.0 if loud else 0.85)), tb + k * q / 2, -0.35, 0.25)
                if 'highs' in parts: put(spicc(m + 12, 0.5 if k in (0, 3) else 0.32), tb + k * q / 2, 0.4, 0.35)
            if 'drums' in parts:
                put(taiko(1.0), tb); put(taiko(0.7, 74), tb + 1.5 * q, 0.2)
                if b % 2: put(taiko(0.5, 82), tb + 2 * q, -0.25); put(taiko(0.6, 74), tb + 2.5 * q, 0.25)
                for k in range(6): put(rim(0.5 if k % 3 == 2 else 0.25), tb + k * q / 2, 0.45, 0.2)
            elif 'pulse' in parts: put(taiko(0.75), tb); put(taiko(0.35, 74), tb + 2.5 * q, 0.2)
            if 'blast' in parts:                                   # the Drake: running sixteenths under it all
                for k in range(12): put(rim(0.42 if k % 3 == 0 else 0.2), tb + k * q / 4, -0.4, 0.1)
                put(kick(0.5), tb); put(kick(0.4), tb + 1.5 * q)
            if 'anvil' in parts and b % 2 == 0: put(anvil(0.8), tb + 1.5 * q, 0.5, 0.6)
            if 'choir' in parts and b % 2 == 0:
                same = chords[b + 1] == ch
                put(choir([ch[1] + 12, ch[2] + 12, ch[3] + 12], (6 if same else 3) * q, 0.8), tb, 0, 0.6)
                if not same: put(choir([chords[b + 1][k] + 12 for k in (1, 2, 3)], 3 * q, 0.8), tb + 3 * q, 0, 0.6)
            if 'embers' in parts:                                  # the music box, small and far off, like sparks
                for k, i in enumerate((3, 2, 1, 3, 2, 1)): put(bell(ch[i] + 24, 0.45, 0.3), tb + (k + 0.5) * q / 2, 0.6 if k % 2 else -0.6, 0.7)
            if last:
                for k in range(6): put(taiko(0.35 + 0.1 * k, 66 + 4 * k), tb + (1.5 + k * 0.25) * q, -0.4 + 0.16 * k)
        put(hiss(6 * q, 0.7), t0 + 18 * q, 0, 0.4)
        put(anvil(1.0), t0, -0.3, 0.7); put(taiko(1.2, 50), t0, 0, 0.5)
        if mel:
            tt = t0
            for m, b in mel:
                d = b * q * 0.97
                if 'box' in parts: put(musicbox(m + 12, 1.6, 0.62), tt, 0.15, 0.7)
                if 'horn' in parts: put(horn(m, d, 0.62), tt, -0.25, 0.4); put(horn(m - 12, d, 0.6), tt, 0.1, 0.3)
                if 'high' in parts: put(horn(m + 12, d, 0.38), tt, 0.3, 0.5)
                if 'choirlead' in parts: put(choir([m, m + 12], d + 0.1, 0.75), tt, 0, 0.6)
                tt += b * q
    out = np.zeros((n, 2))
    for c in range(2):
        ir = IR if c == 0 else IR_R    # a different room each side, so it sounds wide
        wet = fftconvolve(send[:, c], ir)[:N]
        x = dry[:, c] * 0.8 + wet * 0.8
        out[:, c] = x[:n]; out[:N - n, c] += x[n:]                 # the tail wraps to the start: no gap in the loop
    # phone speakers can't play deep bass: trim it (run twice round the loop so the filter has no seam) and lift the top
    two = np.vstack([out, out]); hp = butter(2, 55, 'high', fs=SR, output='sos'); air = butter(1, 1100, 'high', fs=SR, output='sos')
    two = sosfilt(hp, two, axis=0); out = (two + 1.3 * sosfilt(air, two, axis=0))[n:]
    out = np.tanh(out / np.percentile(np.abs(out), 99.7) * 0.95)   # a little heat, no hard clipping
    return out

def write_stereo(x, path, lufs=-16.0):
    raw = path + '.raw'; src = ['-f', 'f32le', '-ar', str(SR), '-ac', '2', '-i', raw]
    x.astype(np.float32).tofile(raw)
    log = subprocess.run(['ffmpeg', '-hide_banner', *src, '-af', 'ebur128', '-f', 'null', '-'], capture_output=True, text=True).stderr
    now = float(log.rsplit('I:', 1)[1].split('LUFS')[0])
    g = min(10 ** ((lufs - now) / 20), 0.93 / np.abs(x).max())
    (x * g).astype(np.float32).tofile(raw)
    subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', *src, '-c:a', 'libvorbis', '-q:a', '5', path], check=True)
    os.remove(raw)

FIRE = [
    (None,   CH_I, {'pulse', 'embers'}),
    (A_DARK, CH_A, {'pulse', 'box', 'embers'}),
    (A_DARK, CH_A, {'drums', 'horn', 'anvil'}),
    (B_DARK, CH_B, {'drums', 'horn', 'highs', 'choir'}),
    (A_DARK, CH_A, {'drums', 'horn', 'high', 'highs', 'anvil', 'choir', 'full'}),
    (None,   CH_I, {'drums', 'embers', 'highs'}),
    (B_DARK, CH_B, {'pulse', 'box', 'choir', 'embers'}),
    (A_DARK, CH_A, {'drums', 'horn', 'high', 'highs', 'anvil', 'choir', 'full'}),
]
DRAKE = [
    (None,   CH_I, {'drums', 'blast', 'anvil', 'choir'}),
    (A_DARK, CH_A, {'drums', 'blast', 'horn', 'highs', 'anvil'}),
    (B_DARK, CH_B, {'drums', 'blast', 'horn', 'high', 'highs', 'choir'}),
    (A_DARK, CH_A, {'drums', 'blast', 'choirlead', 'horn', 'anvil', 'full'}),
    (None,   CH_I, {'drums', 'highs', 'choir'}),
    (B_DARK, CH_B, {'drums', 'blast', 'horn', 'choirlead', 'highs', 'anvil', 'full'}),
    (A_DARK, CH_A, {'drums', 'blast', 'horn', 'high', 'highs', 'choir', 'choirlead', 'anvil', 'full'}),
]

if __name__ == '__main__':
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    write_stereo(fire_track(FIRE, 0.36), os.path.join(out, 'FireRealm.ogg'), -16.5)
    write_stereo(fire_track(DRAKE, 0.29), os.path.join(out, 'InfernoDrake.ogg'), -15.0)
    for f in ('FireRealm.ogg', 'InfernoDrake.ogg'): print(f, os.path.getsize(os.path.join(out, f)) // 1024, 'KB')
