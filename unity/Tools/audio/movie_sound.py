# The sound of the story movies for the game: the films' own mixes (art/preview/movies/sounds.py, sounds2.py), but WITHOUT the lullaby wherever it plays alone.
# Those places are written to Resources/Movies/tunes.json, so the game plays the player's own tune there. Usage: python3 movie_sound.py <Resources/Movies> <temp folder>
import sys, os, json, subprocess, re, wave
OUT, TMP = sys.argv[1], sys.argv[2]; HERE = os.path.dirname(os.path.abspath(__file__)); MV = os.path.join(HERE, '../art/preview/movies'); os.makedirs(TMP, exist_ok=True); os.makedirs(OUT, exist_ok=True)
sys.path[:0] = [HERE, MV]; sys.argv = ['x']; os.chdir(TMP)
src = lambda n: open(os.path.join(MV, n)).read().replace('/tmp/gr/st/', '@@/').replace('/tmp/gr/gm.wav', '@@/gm.wav').replace('@@', TMP)
exec(compile(src('goodbye_sound.py'), 'goodbye_sound', 'exec'), {})
import numpy as np, snd
A, E = snd.A, snd.E; LOG = []; box0, sing0 = snd.Mix.box, snd.Mix.sing
def part(notes):
    """which notes of the lullaby these are: (first, how many), or None"""
    n = list(notes)
    if n == list(E): return (len(A), len(E))          # the closing line
    for a in (0, 7):
        k = 0
        while k < len(n) and a + k < len(A) and n[k] == A[a + k]: k += 1
        if k >= min(4, len(n)) and k >= len(n) - 6 and k > 2: return (a, k)
    return None
def hook(kind, real):
    def f(s, notes, t, beat=.5, g=.5, *a, **k):
        p = part(notes)
        if p is None: return real(s, notes, t, beat, g, *a, **k)
        far = bool(k.get('far', a[2] if kind == 'box' and len(a) > 2 else False)); LOG.append((id(s), dict(t=round(t, 3), first=p[0], count=p[1], beat=beat, secs=round(sum(b for _, b in list(notes)[:p[1]]) * beat, 3), voice=kind, gain=round(g, 3), far=far)))
    return f
snd.Mix.box, snd.Mix.sing = hook('box', box0), hook('sing', sing0); ids = {}; out0 = snd.Mix.out
def out(s, p, *a, **k): ids[os.path.basename(p)[:-4]] = id(s); keep.append(s); return out0(s, p, *a, **k)
keep = []; snd.Mix.out = out
def run(n, cut=()):
    x = src(n)
    x = re.sub(r"for i,\(n,a\) in enumerate\(HUM\):[^\n]*", 'pass', x)      # the half the player taps: the game plays it
    exec(compile(x, n, 'exec'), {'__name__': n})
run('sounds.py'); run('sounds2.py')
NAME = dict(p1='01_the_ambush', p2='02_the_lullaby', p3='03_the_alien_ship', p4='04_run_playable', p5='05_goodbye_bolt', p6='06_the_fall', p7='07_the_spark', p8='08_the_voice_in_the_water', p9='09_half_a_song', fa2='owl_before', fb2='owl_after')
tunes = {}
for k, n in NAME.items():
    e = [d for i, d in LOG if i == ids.get(k, ids.get({'p4': 'f3', 'fa2': 'fa'}.get(k)))]
    if k == 'fb2': e = [dict(d, secs=min(d['secs'], 13.5 - d['t'])) for i, d in LOG if i == ids['fb'] and d['t'] < 13] + e
    tunes[n] = sorted(e, key=lambda d: d['t'])
    if k == 'p4': continue                              # Run! is played: it uses the game's own music
    subprocess.check_call(['ffmpeg', '-v', 'error', '-y', '-i', f'{TMP}/{k}.wav', '-c:a', 'libvorbis', '-q:a', '1.5', f'{OUT}/{n}.ogg'])
json.dump(tunes, open(f'{OUT}/tunes.json', 'w'), indent=0)
# one note of each instrument; the game changes the pitch
import music as MU, siren_song as SO
def save(x, n):
    x = x / np.abs(x).max() * .8; w = wave.open(f'{TMP}/{n}.wav', 'wb'); w.setnchannels(1); w.setsampwidth(2); w.setframerate(44100); w.writeframes((x * 32767).astype(np.int16).tobytes()); w.close(); subprocess.check_call(['ffmpeg', '-v', 'error', '-y', '-i', f'{TMP}/{n}.wav', '-c:a', 'libvorbis', '-q:a', '3', f'{OUT}/{n}.ogg'])
from scipy.signal import fftconvolve
q = MU.musicbox(74, 2.4); w = fftconvolve(q, MU.IR)[:len(q) + 44100]; y = np.zeros(len(w)); y[:len(q)] = q * .8; save(y + w * .5, 'NoteBox')
for m in (62, 69):
    x = SO.line([(m, 5, .5)], .5, 2.8); x = x / np.abs(x).max(); w = fftconvolve(x, MU.IR)[:len(x) + 44100]; y = np.zeros(len(w)); y[:len(x)] = x * .75; save(y + w / np.abs(w).max() * .45, 'NoteSing%d' % m)
for n, e in tunes.items(): print(n, [(d['t'], d['first'], d['count'], d['voice']) for d in e])
