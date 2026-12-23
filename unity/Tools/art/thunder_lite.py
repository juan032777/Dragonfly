# The light copy of the thunderbird for the open world (like night_lite.py): same rig and clips, fewer triangles, one small picture of flat colours.
# Usage: python3 thunder_lite.py <Art/Characters> <Resources/Realm>   writes ThunderbirdLite.fbx and ThunderPalette.bytes (64 x 2: colours, then glows, RGBA)
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import night_lite as N, rig_thunder as T
N.WHO['ThunderbirdLite'] = (T.build_thunder, T.thunder_actions, 21000); N.CELLS.clear()
if __name__ == '__main__':
    out, res = sys.argv[1:3]; N.lite('ThunderbirdLite', out, True); rows = [], []
    for i in range(64):
        c, e, s = (N.CELLS[i][1:] if i < len(N.CELLS) else ([0, 0, 0], [0, 0, 0], 0)); rows[0].extend([int(v * 255) for v in c] + [255]); rows[1].extend([min(255, int(v * 255 * min(1, s * .75))) for v in e] + [255])
    open(os.path.join(res, 'ThunderPalette.bytes'), 'wb').write(bytes(rows[0] + rows[1])); print([c[0] for c in N.CELLS])
