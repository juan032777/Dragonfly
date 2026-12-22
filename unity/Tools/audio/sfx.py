# Renders the game's sound effects to WAV, using the same little synth recipes as index8.html
# (O = oscillator note with a linear fade, S = sawtooth slide, N = white noise burst).
# Usage: python3 sfx.py <out folder>
import sys, os, wave, math
import numpy as np

SR = 44100

def buf(seconds): return np.zeros(int(SR * seconds) + 1, dtype=np.float32)

def osc(kind, freq, n, f2=None):
    t = np.arange(n) / SR
    f = np.full(n, freq, np.float32) if f2 is None else np.linspace(freq, f2, n, dtype=np.float32)
    ph = 2 * np.pi * np.cumsum(f) / SR
    if kind == 'sine': return np.sin(ph)
    if kind == 'square': return np.sign(np.sin(ph))
    if kind == 'sawtooth': return 2 * ((ph / (2 * np.pi)) % 1.0) - 1
    if kind == 'triangle': return 2 * np.abs(2 * ((ph / (2 * np.pi)) % 1.0) - 1) - 1
    raise ValueError(kind)

def O(b, freq, kind, t, dur, vol, f2=None):
    i, n = int(t * SR), int(dur * SR)
    n = min(n, len(b) - i)
    if n <= 0: return
    b[i:i + n] += osc(kind, freq, n, f2) * np.linspace(vol, 0, n)

def S(b, fa, fb, t, dur, vol): O(b, fa, 'sawtooth', t, dur, vol, fb)

def N(b, t, dur, vol, lowpass=None, seed=1):
    i, n = int(t * SR), int(dur * SR)
    n = min(n, len(b) - i)
    x = np.random.default_rng(seed).uniform(-1, 1, n).astype(np.float32)
    if lowpass:  # one-pole low-pass
        a = math.exp(-2 * math.pi * lowpass / SR); y = np.empty_like(x); acc = 0.0
        for k in range(n): acc = (1 - a) * x[k] + a * acc; y[k] = acc
        x = y * 3
    b[i:i + n] += x * np.linspace(vol, 0, n)

def env_exp(n, start, end=0.001):
    return start * (end / start) ** (np.arange(n) / max(1, n - 1))

def flap():  # sfxTap: four rising sparkle notes over a soft air puff
    b = buf(0.4)
    for off, f in zip([0, 0.04, 0.08, 0.13], [600, 800, 1000, 1300]):
        i, n = int(off * SR), int(0.2 * SR)
        b[i:i + n] += osc('sine', f, n, f * 1.3) * env_exp(n, 0.18)
    n = int(0.22 * SR)
    x = np.random.default_rng(3).uniform(-1, 1, n).astype(np.float32) * np.sin(np.pi * np.arange(n) / n)
    a = math.exp(-2 * math.pi * 900 / SR); acc = 0.0
    for k in range(n): acc = (1 - a) * x[k] + a * acc; x[k] = acc * 3
    b[:n] += x * env_exp(n, 0.12)
    return b * 0.55   # flaps are frequent: keep them under the rest

def moth():
    b = buf(0.2); O(b, 880, 'sine', 0, 0.06, 0.12); O(b, 1100, 'sine', 0.05, 0.08, 0.14); O(b, 1320, 'sine', 0.09, 0.06, 0.1); return b * 2

def moth_gold():
    b = buf(0.6)
    for i, f in enumerate([523, 659, 784, 1047, 1319]): O(b, f, 'sine', i * 0.055, 0.16, 0.4)
    O(b, 1568, 'sine', 0.28, 0.25, 0.5); N(b, 0, 0.04, 0.1); return b * 0.8

def lose_life():
    b = buf(0.7); N(b, 0, 0.08, 0.5); S(b, 300, 80, 0, 0.3, 0.5)
    O(b, 120, 'sawtooth', 0.05, 0.35, 0.4); O(b, 80, 'sawtooth', 0.15, 0.4, 0.35); S(b, 160, 60, 0.2, 0.3, 0.35); return b * 0.6

def level_start():
    b = buf(0.4); O(b, 440, 'sine', 0, 0.08, 0.12); O(b, 554, 'sine', 0.1, 0.08, 0.12); O(b, 659, 'sine', 0.2, 0.12, 0.2); return b * 2

def level_clear():
    b = buf(1.1)
    for i, f in enumerate([294, 330, 392, 494, 392, 494, 587]): O(b, f, 'square', i * 0.1, 0.16, 0.32)
    O(b, 587, 'sine', 0.65, 0.3, 0.5); N(b, 0.6, 0.15, 0.1); return b * 0.45

def star():
    b = buf(0.3); O(b, 880, 'sine', 0, 0.1, 0.08); O(b, 1100, 'sine', 0.06, 0.1, 0.08); O(b, 1320, 'sine', 0.12, 0.12, 0.15); return b * 3

def game_over():
    b = buf(1.3)
    for i, f in enumerate([440, 370, 294, 220, 165]): O(b, f, 'sawtooth', i * 0.2, 0.22, 0.28)
    N(b, 0.6, 0.4, 0.3, lowpass=400); O(b, 82, 'sine', 0.8, 0.3, 0.8); return b * 0.5

def shot():  # Flex's blaster: a quick bright chirp down
    b = buf(0.12); O(b, 1500, 'square', 0, 0.08, 0.12, 700); O(b, 2200, 'sine', 0, 0.05, 0.1, 1200); return b

def pop():  # wasp down
    b = buf(0.25); O(b, 660, 'triangle', 0, 0.1, 0.35, 1400); N(b, 0, 0.06, 0.25, lowpass=2500, seed=5); O(b, 1760, 'sine', 0.05, 0.12, 0.15); return b

def crack():  # beetle shell breaks
    b = buf(0.3); N(b, 0, 0.12, 0.5, lowpass=1800, seed=7); O(b, 220, 'square', 0, 0.12, 0.2, 90); O(b, 990, 'sine', 0.08, 0.14, 0.12); return b

def armor():  # beetle shrugs off the first shot
    b = buf(0.12); O(b, 1200, 'square', 0, 0.05, 0.12, 900); N(b, 0, 0.03, 0.15, lowpass=4000, seed=9); return b

def wind():  # wind power-up whoosh with a rising tone
    b = buf(0.9); N(b, 0, 0.8, 0.35, lowpass=700, seed=11); O(b, 300, 'sine', 0.05, 0.6, 0.15, 900); return b

def hoot():
    # An owlet: a small round "hoo-HOO", the second one higher and longer.
    n = int(0.52 * SR); out = np.zeros(n); t0 = 0
    for start, dur, f0, f1, vol in ((0.0, 0.13, 640, 600, 0.45), (0.18, 0.32, 720, 640, 0.65)):
        m = int(dur * SR); t = np.arange(m) / SR
        f = np.linspace(f0, f1, m) * (1 + 0.05 * np.sin(np.pi * t / dur)) * (1 + 0.012 * np.sin(2 * np.pi * 17 * t))
        ph = 2 * np.pi * np.cumsum(f) / SR
        env = np.sin(np.pi * np.clip(t / dur, 0, 1)) ** 0.6
        breath = np.convolve(np.random.default_rng(4).normal(0, 1, m), np.ones(18) / 18, 'same') * 0.12
        a = int(start * SR); out[a:a + m] += vol * env * (np.sin(ph) + 0.18 * np.sin(2 * ph) + 0.06 * np.sin(3 * ph) + breath)
    return out

def croak():  # frog leaps
    b = buf(0.35)
    n = int(0.25 * SR); t = np.arange(n) / SR
    tone = osc('sawtooth', 140, n, 95) * (0.6 + 0.4 * np.sign(np.sin(2 * np.pi * 28 * t)))
    b[:n] += tone * np.linspace(0.35, 0, n); return b

def boom():  # crash landing: deep thump, dirt and a rumble tail
    b = buf(1.6)
    n = int(0.9 * SR); t = np.arange(n) / SR
    f = 32 + 70 * np.exp(-t * 9); ph = 2 * np.pi * np.cumsum(f) / SR
    b[:n] += np.sin(ph) * np.exp(-t * 3.2) * 0.9
    N(b, 0, 0.5, 0.5, lowpass=900, seed=21); N(b, 0.05, 1.4, 0.25, lowpass=250, seed=22)
    return b

def whoosh():  # something falling fast past the camera
    b = buf(1.0); n = int(0.9 * SR)
    x = np.random.default_rng(23).uniform(-1, 1, n).astype(np.float32)
    env = np.sin(np.pi * np.arange(n) / n) ** 2
    out = np.zeros(n, np.float32); acc = 0.0
    for k in range(n):
        fc = 300 + 2200 * env[k]; a = math.exp(-2 * math.pi * fc / SR)
        acc = (1 - a) * x[k] + a * acc; out[k] = acc
    b[:n] += out * env * 1.6
    return b

def chime():  # wonder / magic moment (Heartglows, wing-to-wing)
    b = buf(1.6)
    for i, f in enumerate([1175, 1480, 1760, 2349]): O(b, f, 'sine', i * 0.07, 1.2, 0.22)
    O(b, 2960, 'sine', 0.3, 0.9, 0.12); return b

def slowmo():  # sfxSlowMoActivate: time warp, pitch bends down then back
    b = buf(0.7); S(b, 800, 200, 0, 0.4, 0.4); O(b, 220, 'sine', 0.15, 0.3, 0.4); O(b, 330, 'sine', 0.25, 0.2, 0.35); return b

def ghost():  # sfxGhostActivate: ethereal whoosh
    b = buf(0.45); S(b, 400, 1600, 0, 0.2, 0.3)
    for i, f in enumerate([880, 1100, 1320]): O(b, f, 'sine', 0.05 + i * 0.05, 0.12 - i * 0.02, 0.25 if i == 0 else 0.2)
    return b

def ghost_pass():  # sfxGhostPassthrough: phasing through a tree
    b = buf(0.3); N(b, 0, 0.1, 0.2, lowpass=2000, seed=21); S(b, 800, 200, 0, 0.15, 0.25); O(b, 660, 'sine', 0.05, 0.1, 0.2); return b

def magnet():  # sfxShieldActivate (the HTML game's sound for the magnet)
    b = buf(0.4); S(b, 200, 800, 0, 0.25, 0.35); O(b, 660, 'sine', 0.1, 0.15, 0.2); O(b, 880, 'sine', 0.18, 0.15, 0.2); return b

def infinite_on():  # sfxInfiniteActivate: rising sweep, crackle, four bright notes and a held top note
    b = buf(1.0); S(b, 150, 1400, 0, 0.35, 0.5); N(b, 0, 0.08, 0.2, lowpass=3000, seed=31)
    for i, f in enumerate([880, 1100, 1320, 1568]): O(b, f, 'sine', 0.1 + i * 0.07, 0.18, 0.25)
    O(b, 1568, 'sine', 0.42, 0.35, 0.4); return b

def shatter():  # Nyx's white shell breaking off: a glassy crack and a shimmer of falling pieces
    b = buf(1.2); N(b, 0, 0.06, 0.6, seed=41); N(b, 0.02, 0.5, 0.18, lowpass=5000, seed=42)
    rnd = np.random.default_rng(43)
    for k in range(14): O(b, float(rnd.uniform(2400, 5200)), 'sine', 0.03 + k * 0.045, 0.25, 0.08)
    return b

def thunder():  # the lightning strike: a sharp crack, then a rolling rumble
    b = buf(2.4); N(b, 0, 0.05, 0.9, seed=51)
    n = int(2.2 * SR); x = np.random.default_rng(52).uniform(-1, 1, n).astype(np.float32)
    a = math.exp(-2 * math.pi * 180 / SR); y = np.empty_like(x); acc = 0.0
    for k in range(n): acc = (1 - a) * x[k] + a * acc; y[k] = acc
    t = np.arange(n) / SR
    roll = (0.6 + 0.4 * np.sin(2 * np.pi * 3.1 * t) * np.sin(2 * np.pi * 1.3 * t))
    b[int(0.03 * SR):int(0.03 * SR) + n] += y * 7 * roll * env_exp(n, 1.0, 0.01)
    O(b, 55, 'sine', 0.0, 0.6, 0.5, 35); return b

SOUNDS = {'Flap': flap, 'Moth': moth, 'MothGold': moth_gold, 'Hurt': lose_life, 'LevelStart': level_start, 'LevelClear': level_clear,
          'Star': star, 'GameOver': game_over, 'Shot': shot, 'Pop': pop, 'Crack': crack, 'Armor': armor, 'Wind': wind, 'Croak': croak, 'Hoot': hoot,
          'Boom': boom, 'Whoosh': whoosh, 'Chime': chime,
          'SlowMo': slowmo, 'Ghost': ghost, 'GhostPass': ghost_pass, 'Magnet': magnet,
          'InfiniteOn': infinite_on, 'Shatter': shatter, 'Thunder': thunder}

if __name__ == '__main__':
    out = sys.argv[1]; os.makedirs(out, exist_ok=True)
    for name, make in SOUNDS.items():
        b = make()
        peak = np.max(np.abs(b))
        if peak > 0.98: b = b / peak * 0.98
        b[-int(0.005 * SR):] *= np.linspace(1, 0, int(0.005 * SR))
        with wave.open(os.path.join(out, name + '.wav'), 'wb') as w:
            w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR)
            w.writeframes((b * 32767).astype(np.int16).tobytes())
        print(name, round(len(b) / SR, 2), 's peak', round(float(peak), 2))
