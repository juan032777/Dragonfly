# LightDrop.ogg: the Greys' ambush in the Earth realm. The lullaby in minor again, quick and nervous, over running drums; loops.
# Usage: python3 music_drop.py <out folder>
import sys, os
from music_fire import *
DROP = [(None, CH_I, {'drums', 'blast', 'embers'}), (A_DARK, CH_A, {'drums', 'blast', 'box', 'highs'}), (None, CH_I, {'drums', 'blast', 'highs', 'choir'}), (B_DARK, CH_B, {'drums', 'blast', 'horn', 'highs', 'embers'})]
if __name__ == '__main__': write_stereo(fire_track(DROP, 0.27), os.path.join(sys.argv[1], 'LightDrop.ogg'), -16.0)
