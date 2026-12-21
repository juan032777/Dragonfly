# Flex & Nyx music, rendered in code: Bolt's lullaby (the trailer theme, same melody, chords and instruments)
# arranged for the game. Writes seamless loops as .ogg.
# Usage: python3 music.py <out folder>
import sys, os, subprocess
import numpy as np
from scipy.signal import butter, sosfilt, fftconvolve

SR = 44100
rng = np.random.default_rng(7)

def lp(x, f, o=2): return sosfilt(butter(o, f, 'low', fs=SR, output='sos'), x)
def bp(x, lo, hi, o=2): return sosfilt(butter(o, [lo, hi], 'band', fs=SR, output='sos'), x)
def t_(d): return np.arange(int(d * SR)) / SR
def att(x, a):
    n = min(len(x), int(a * SR)); x = x.copy(); x[:n] *= np.linspace(0, 1, n); return x
def mf(m): return 440 * 2 ** ((m - 69) / 12)

IR = rng.standard_normal(int(2.2 * SR)) * np.exp(-np.arange(int(2.2 * SR)) / SR * 2.6)
IR = lp(IR, 6000); IR /= np.abs(IR).sum() ** 0.5 * 8

# ---- instruments (from the trailer score)
def musicbox(m, d=1.6, v=1.0):
    f = mf(m); t = t_(d)
    x = np.sin(2 * np.pi * f * t) * np.exp(-t * 3.2) + 0.45 * np.sin(2 * np.pi * f * 2.0 * t) * np.exp(-t * 6) \
        + 0.25 * np.sin(2 * np.pi * f * 5.4 * t) * np.exp(-t * 14)
    return att(x, 0.003) * v * 0.5
def bell(m, d=0.5, v=1.0):
    f = mf(m); t = t_(d)
    return att(np.sin(2 * np.pi * f * t) * np.exp(-t * 9) + 0.3 * np.sin(2 * np.pi * f * 3 * t) * np.exp(-t * 20), 0.002) * v * 0.35
def pad(ms, d, v=1.0, a=0.6):
    t = t_(d); x = np.zeros(len(t))
    for m in ms:
        for det in (-0.12, 0.0, 0.11):
            f = mf(m) * 2 ** (det / 12); x += 2 * ((t * f) % 1) - 1
    x = lp(x, 1400, 4); env = np.minimum(1, t / a) * np.minimum(1, (d - t) / 0.4).clip(0, 1)
    return x * env * v * 0.05
def bass(m, d, v=1.0):
    t = t_(d); f = mf(m); x = np.sin(2 * np.pi * f * t) + 0.3 * np.sin(4 * np.pi * f * t)
    return att(x * np.exp(-t * 5), 0.005) * v * 0.5
def flute(m, d, v=1.0):  # soft breathy lead for the second verse
    t = t_(d); f = mf(m) * (1 + 0.004 * np.sin(2 * np.pi * 5.2 * t) * np.minimum(1, t / 0.3))
    ph = 2 * np.pi * np.cumsum(f) / SR
    x = np.sin(ph) + 0.18 * np.sin(2 * ph) + 0.05 * rng.standard_normal(len(t))
    env = np.minimum(1, t / 0.08) * np.minimum(1, (d - t) / 0.12).clip(0, 1)
    return lp(x, 3500) * env * v * 0.22
def shaker(v=1.0):
    t = t_(0.08); return bp(rng.standard_normal(len(t)), 5000, 11000) * np.exp(-t * 60) * v * 0.25
def kick(v=1.0):
    t = t_(0.45); f = 45 + 90 * np.exp(-t * 28); ph = 2 * np.pi * np.cumsum(f) / SR
    return np.sin(ph) * np.exp(-t * 7) * v

# ---- the lullaby (3/4, D major)
LULL_A = [(69, 2), (66, 1), (67, 1), (69, 1), (71, 1), (69, 3), (66, 2), (62, 1), (64, 1), (66, 1), (67, 1), (66, 2), (64, 1), (62, 3)]
LULL_END = [(71, 1), (69, 1), (67, 1), (66, 1), (64, 1), (62, 3)]
CHORDS = [(50, 54, 57), (47, 50, 54), (43, 47, 50), (45, 49, 52)]   # D Bm G A, two bars each
BRIDGE = [(43, 47, 50), (45, 49, 52), (47, 50, 54), (45, 49, 52)]   # G A Bm A
# Bridge melody: the lullaby's closing phrase, answered a step higher.
LULL_B = [(71, 2), (69, 1), (67, 2), (66, 1), (69, 2), (67, 1), (66, 2), (64, 1), (73, 2), (71, 1), (69, 3), (67, 2), (66, 1), (64, 3)]

def phrase_len(p): return sum(b for _, b in p)

def render_loop(sections, beat, tail=2.5):
    """sections: list of (melody, chords, lead, extras). Each section is 24 beats (8 bars of 3/4)."""
    L = len(sections) * 24 * beat
    N = int((L + tail) * SR); out = np.zeros(N)
    def put(x, at, v=1.0):
        s = int(at * SR); e = min(N, s + len(x)); out[s:e] += x[:e - s] * v
    for si, (mel, chords, lead, extra) in enumerate(sections):
        t0 = si * 24 * beat
        # chords: a pad per two bars, waltz bass on 1, soft pluck on 2 and 3
        for c in range(4):
            ch = chords[c]; tc = t0 + c * 6 * beat
            put(pad(ch, 6 * beat + 0.3, 0.55 if 'quiet' in extra else 0.75, 0.5), tc)
            if 'waltz' in extra:
                for bar in range(2):
                    tb = tc + bar * 3 * beat
                    put(bass(ch[0] - 12, beat * 1.5, 0.55), tb)
                    for k in (1, 2): put(bell(ch[1] + 12, 0.35, 0.25) + bell(ch[2] + 12, 0.35, 0.2), tb + k * beat)
            if 'kick' in extra:
                for bar in range(2): put(kick(0.35), tc + bar * 3 * beat)
            if 'shaker' in extra:
                for k in range(6): put(shaker(0.6 if k % 3 == 0 else 0.35), tc + k * beat + beat * 0.5)
            if 'arp' in extra:
                arp = [ch[0] + 24, ch[1] + 24, ch[2] + 24, ch[1] + 24, ch[2] + 24, ch[0] + 36]
                for k in range(12): put(bell(arp[k % 6], 0.4, 0.28), tc + k * beat * 0.5)
        # melody
        tt = t0
        for m, b in mel:
            if lead == 'box': put(musicbox(m, 1.8, 0.7), tt)
            elif lead == 'box8': put(musicbox(m + 12, 1.6, 0.55), tt); put(musicbox(m, 1.6, 0.3), tt)
            elif lead == 'flute': put(flute(m + 12, b * beat * 0.95, 0.9), tt); put(musicbox(m, 1.4, 0.2), tt)
            tt += b * beat
    # reverb, then fold the tail back onto the start so the loop is seamless
    wet = fftconvolve(out, IR)[:N]
    mix = out * 0.72 + wet * 0.38
    n = int(L * SR)
    loop = mix[:n].copy(); spill = mix[n:]
    loop[:len(spill)] += spill
    loop = np.tanh(loop / (np.abs(loop).max() + 1e-9) * 1.3) * 0.85
    return loop

def stereo(x):
    return np.stack([x, np.roll(x, int(0.007 * SR)) * 0.97], 1)

def write_ogg(x, path):
    raw = path + '.raw'; stereo(x).astype(np.float32).tofile(raw)
    subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-f', 'f32le', '-ar', str(SR), '-ac', '2', '-i', raw,
                    '-c:a', 'libvorbis', '-q:a', '5', path], check=True)
    os.remove(raw)

def rest(p, beats): return p + [(None, beats)]

# ---- Infinite Dragonfly: the HTML game's 'infinite' track (IL / IBL / IL_P at 168 bpm), with drums
IL = [(587, .25), (659, .25), (587, .25), (523, .25), (587, .5), (494, .5), (523, .25), (587, .25), (523, .25), (466, .25), (523, .5), (440, .5),
      (494, .25), (523, .25), (587, .25), (659, .25), (698, .5), (587, .5), (523, .25), (466, .25), (494, .25), (523, .25), (587, 1.0)]
IBL = [(147, .5), (0, .25), (147, .25), (130, .5), (0, .5), (116, .5), (0, .25), (116, .25), (123, .5), (0, .5),
       (147, .5), (0, .25), (147, .25), (155, .5), (0, .5), (130, .5), (0, .25), (110, .25), (123, 1.0)]
IL_P = [(294, .25), (0, .25)] * 4 + [(261, .25), (0, .25), (261, .25), (0, .25), (261, .5), (0, .5)] + \
       [(294, .25), (0, .25), (294, .25), (0, .25), (311, .25), (0, .25), (294, .25), (0, .25)] + [(261, .25), (0, .25), (247, .25), (0, .25), (246, 1.0)]

def lead(f, d, v):   # OD: a bright detuned saw lead
    t = t_(d); x = sum(2 * ((t * f * 2 ** (c / 1200)) % 1) - 1 for c in (-9, 0, 8)) / 3
    env = np.minimum(1, t / 0.01) * np.minimum(1, (d - t) / 0.04).clip(0, 1)
    return lp(x, 4200) * env * v
def opad(f, d, v):
    t = t_(d); return np.sin(2 * np.pi * f * t) * np.minimum(1, t / 0.03) * np.minimum(1, (d - t) / 0.06).clip(0, 1) * v
def boom(f, d, v):   # BOOM: punchy sine bass with a little drop
    t = t_(d); ph = 2 * np.pi * np.cumsum(f * (1 + 0.5 * np.exp(-t * 40))) / SR
    return np.tanh(np.sin(ph) * 1.6) * np.exp(-t * 2.2) * np.minimum(1, (d - t) / 0.03).clip(0, 1) * v
def opulse(f, d, v):  # OP: short square pluck
    t = t_(d); return np.sign(np.sin(2 * np.pi * f * t)) * np.exp(-t * 9) * v
def snare(v):
    t = t_(0.18); return (bp(rng.standard_normal(len(t)), 1500, 7000) * np.exp(-t * 22) + np.sin(2 * np.pi * 190 * t) * np.exp(-t * 30) * 0.6) * v

def infinite_track(reps=8):
    beat = 60 / 168; L = int(8 * beat * SR); total = L * reps
    out = np.zeros(total + SR)
    def put(x, at):
        i = int(at * SR); out[i:i + len(x)] += x
    for r in range(reps):
        t0 = r * 8 * beat
        intro = r == 0
        for seq, kind in ((IL, 'mel'), (IBL, 'bas'), (IL_P, 'pls')):
            c = 0.0
            for f, d in seq:
                dur = d * beat
                if f > 0:
                    if kind == 'mel' and not intro:
                        oct_ = 2 if r in (4, 5) else 1
                        put(lead(f * oct_, dur * 0.9, 0.16), t0 + c); put(opad(f * 2 * oct_, dur * 0.85, 0.04), t0 + c)
                    elif kind == 'bas': put(boom(f, dur * 0.85, 0.42), t0 + c); put(opad(f * 1.5, dur * 0.7, 0.05), t0 + c)
                    elif kind == 'pls': put(opulse(f, dur * 0.5, 0.06), t0 + c)
                c += dur
        for b in range(8):
            put(kick(0.55), t0 + b * beat)
            if b % 2 == 1: put(snare(0.32), t0 + b * beat)
            put(shaker(0.8), t0 + (b + 0.5) * beat)
    out[:SR] += out[total:total + SR]   # wrap the tail into the start for a seamless loop
    out = out[:total]
    out = out + fftconvolve(out, IR)[:total] * 0.25
    return out / np.max(np.abs(out)) * 0.9

if __name__ == '__main__':
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    pad_end = lambda p: p + [(62, 24 - phrase_len(p))] if phrase_len(p) < 24 else p
    A = LULL_A + [(57, 3)]                       # 21 beats + a low A pickup = 24
    B = LULL_B                                   # 24 beats
    assert phrase_len(A) == 24 and phrase_len(B) == 24, (phrase_len(A), phrase_len(B))

    # Bolt's Lullaby: music box alone with soft strings. For story scenes (and the title screen).
    lull = render_loop([(A, CHORDS, 'box', {'quiet'}), (LULL_END + [(62, 4), (57, 3), (66, 3), (62, 6)], CHORDS, 'box', {'quiet'})], beat=0.5)
    write_ogg(lull, os.path.join(out, 'BoltsLullaby.ogg'))

    # Ancient Forest: the lullaby as a moonlit forest waltz (about 64 s, loops).
    forest = render_loop([
        (A, CHORDS, 'box', {'waltz'}),
        (A, CHORDS, 'flute', {'waltz', 'shaker'}),
        (B, BRIDGE, 'box8', {'waltz', 'shaker', 'kick'}),
        (A, CHORDS, 'box8', {'waltz', 'shaker', 'kick', 'arp'}),
    ], beat=0.42)
    write_ogg(forest, os.path.join(out, 'AncientForest.ogg'))
    # Infinite Dragonfly power: fast, electric, gold (about 23 s, loops).
    write_ogg(infinite_track(), os.path.join(out, 'Infinite.ogg'))
    for f in ('BoltsLullaby.ogg', 'AncientForest.ogg', 'Infinite.ogg'):
        print(f, os.path.getsize(os.path.join(out, f)) // 1024, 'KB')
