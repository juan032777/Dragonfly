# Sounds for the realm's fights: Flex's found guns, the Greys and the Light Drop. Usage: python3 sfx_greys.py <Resources/Sfx>
import sys, os, wave
from sfx import *
def spark(): b = buf(.22); O(b, 1500, 'square', 0, .07, .16, 520); O(b, 2300, 'sine', 0, .10, .3, 900); N(b, 0, .03, .18, lowpass=6000, seed=61); return b
def comet(): b = buf(.16); O(b, 520, 'sawtooth', 0, .08, .22, 150); O(b, 150, 'sine', 0, .10, .5, 60); N(b, 0, .05, .35, lowpass=2600, seed=62); return b
def zap(): b = buf(.35); O(b, 900, 'sawtooth', 0, .20, .16, 240); O(b, 940, 'sine', 0, .24, .25, 200); return b                       # a Grey's shot
def charge(): b = buf(.75); O(b, 300, 'sine', 0, .65, .28, 1250); O(b, 306, 'square', .1, .55, .05, 1262); return b                      # the warning before it
def beam():                                                                                                                       # the light slams down
    b = buf(2.6); O(b, 70, 'sine', 0, 1.6, .8, 34); N(b, 0, .5, .5, lowpass=1200, seed=63)
    for k, f in enumerate((220, 277, 330, 415)): O(b, f, 'sine', .05 + k * .04, 2.2, .13, f * 1.01)
    return b
def beamed(): b = buf(.7); [O(b, 440 * 1.26 ** k, 'sine', k * .055, .16, .22) for k in range(8)]; S(b, 300, 2400, 0, .5, .07); return b   # beaten: whisked away
def flip(): b = buf(.2); N(b, 0, .03, .3, lowpass=4000, seed=64); O(b, 700, 'square', .02, .04, .10, 1100); O(b, 1250, 'square', .10, .05, .12, 1300); return b
def ting(): b = buf(.5); [O(b, f, 'sine', 0, .4, v) for f, v in ((1870, .22), (2790, .16), (4120, .08))]; N(b, 0, .02, .3, seed=65); return b      # off the shield
def reload_(): b = buf(.35); O(b, 420, 'square', 0, .05, .12, 500); O(b, 640, 'square', .08, .05, .12, 760); O(b, 1280, 'sine', .16, .16, .3, 1300); return b
def alarm(): b = buf(3.6); [O(b, f, 'sine', t, 1.0, .20, f * 1.35) for t, f in ((0, 160), (.9, 180), (1.8, 205), (2.7, 240))]; O(b, 52, 'sine', 0, 3.4, .5, 66); return b
S_ = {'Spark': spark, 'Comet': comet, 'Zap': zap, 'Charge': charge, 'Beam': beam, 'Beamed': beamed, 'GunFlip': flip, 'Ting': ting, 'Reload': reload_, 'Alarm': alarm}
if __name__ == '__main__':
    out = sys.argv[1]
    for name, make in S_.items():
        b = make(); p = np.max(np.abs(b)); b = b / p * .9 if p > .9 else b; b[-int(.005 * SR):] *= np.linspace(1, 0, int(.005 * SR))
        with wave.open(os.path.join(out, name + '.wav'), 'wb') as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes((b * 32767).astype(np.int16).tobytes())
        print(name, round(len(b) / SR, 2), round(float(p), 2))
