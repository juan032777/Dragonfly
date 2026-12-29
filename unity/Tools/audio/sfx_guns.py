# A sound of its own for every found gun, and the thud of a heavy hit (guns-with-a-purpose.md, step 1). Usage: python3 sfx_guns.py <Resources/Sfx>
import sys, os, wave
from sfx import *
def hornet(): b = buf(.11); O(b, 410, 'sawtooth', 0, .07, .30, 230); O(b, 1650, 'square', 0, .028, .16, 700); O(b, 205, 'sine', 0, .07, .45, 95); N(b, 0, .02, .30, lowpass=5200, seed=71); return b      # a sting: tiny, sharp, buzzing
def comet(): b = buf(.20); O(b, 640, 'sawtooth', 0, .07, .26, 140); O(b, 170, 'sine', 0, .13, .70, 48); N(b, 0, .055, .55, lowpass=3000, seed=72); return b
def spark(): b = buf(.28); O(b, 1800, 'square', 0, .06, .18, 480); O(b, 2600, 'sine', 0, .12, .28, 700); O(b, 210, 'sine', 0, .11, .55, 70); N(b, 0, .04, .35, lowpass=6500, seed=73); return b
def grey(): b = buf(.34); O(b, 760, 'sine', 0, .22, .40, 120); O(b, 770, 'sawtooth', 0, .10, .12, 200); O(b, 130, 'sine', 0, .20, .55, 45); return b                                                          # a fat alien blob
def auto(): b = buf(.15); O(b, 1150, 'square', 0, .05, .13, 420); O(b, 900, 'sine', 0, .08, .30, 260); O(b, 180, 'sine', 0, .09, .50, 70); N(b, 0, .025, .25, lowpass=4200, seed=74); return b
def lance(): b = buf(.95); O(b, 2400, 'sawtooth', 0, .16, .20, 180); O(b, 95, 'sine', 0, .55, .85, 32); N(b, 0, .14, .75, lowpass=3600, seed=75); O(b, 620, 'sine', .05, .75, .16, 210); O(b, 632, 'sine', .05, .75, .12, 214); return b      # one big one
def acorn(): b = buf(.42); O(b, 260, 'sine', 0, .16, .85, 62); N(b, 0, .06, .5, lowpass=1500, seed=76); O(b, 520, 'triangle', .02, .20, .22, 980); return b                                                        # a hollow wooden thump
def storm(): b = buf(.60); O(b, 1500, 'sawtooth', 0, .12, .20, 260); [N(b, t, .035, v, lowpass=7000, seed=77 + i) for i, (t, v) in enumerate(((0, .6), (.05, .45), (.11, .35), (.19, .25)))]; O(b, 88, 'sine', 0, .42, .75, 38); return b
def hit(): b = buf(.22); O(b, 150, 'sine', 0, .13, .8, 52); N(b, 0, .05, .45, lowpass=2200, seed=82); O(b, 900, 'square', 0, .03, .08, 500); return b
S_ = {'HornetShot': hornet, 'CometShot': comet, 'SparkShot': spark, 'GreyShot': grey, 'GreyAuto': auto, 'LanceShot': lance, 'AcornShot': acorn, 'StormShot': storm, 'GunHit': hit}
if __name__ == '__main__':
    out = sys.argv[1]
    for name, make in S_.items():
        b = make(); p = np.max(np.abs(b)); b = b / p * .9 if p > .9 else b; b[-int(.005 * SR):] *= np.linspace(1, 0, int(.005 * SR))
        with wave.open(os.path.join(out, name + '.wav'), 'wb') as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes((b * 32767).astype(np.int16).tobytes())
        print(name, round(len(b) / SR, 2), round(float(p), 2))
