# The Crab King and his throne for the open world (like giants_lite.py): same rig, clips and shapes, one small picture of flat colours.
# Usage: python3 crab_lite.py <Art/Characters> <Resources/Realm>   writes CrabKingLite.fbx, CrabThroneLite.fbx and CrabPalette.bytes (64 x 2: colours, then glows, RGBA)
# The game makes the cell of 'string' (printed below) glow with each note.
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import night_lite as N, rig_crabking as K
from rig_common import action
N.CELLS.clear(); N.WHO['CrabKingLite'] = (K.build_king, K.king_actions, 24000); N.WHO['CrabThroneLite'] = (K.build_throne, lambda arm: action(arm, 'Still', 2, {0: {}, 2: {}}), 12500)
if __name__ == '__main__':
    out, res = sys.argv[1:3]
    for k in ('CrabKingLite', 'CrabThroneLite'): N.lite(k, out, True)
    rows = [], []
    for i in range(64):
        name, c, e, s = N.CELLS[i] if i < len(N.CELLS) else ('', [0, 0, 0], [0, 0, 0], 0)
        rows[0].extend([int(v * 255) for v in c] + [255]); rows[1].extend([min(255, int(v * 255 * min(1, s * .75))) for v in e] + [255])
    open(os.path.join(res, 'CrabPalette.bytes'), 'wb').write(bytes(rows[0] + rows[1])); print(len(N.CELLS), [(i, c[0]) for i, c in enumerate(N.CELLS)])
