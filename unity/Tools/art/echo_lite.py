# Old Echo for the game (like crab_lite.py): same rig and clips as rig_echo.py, fewer triangles, one small picture of flat colours.
# Usage: python3 echo_lite.py <Art/Characters> <Resources/Realm>   writes OldEchoLite.fbx and EchoPalette.bytes (64 x 2: colours, then glows, RGBA)
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import night_lite as N, rig_echo as E
N.CELLS.clear(); N.WHO['OldEchoLite'] = (E.build_echo, E.echo_actions, 13000)
if __name__ == '__main__':
    out, res = sys.argv[1:3]; N.lite('OldEchoLite', out, True); rows = [], []
    for i in range(64):
        name, c, e, s = N.CELLS[i] if i < len(N.CELLS) else ('', [0, 0, 0], [0, 0, 0], 0)
        rows[0].extend([int(v * 255) for v in c] + [255]); rows[1].extend([min(255, int(v * 255 * min(1, s * .75))) for v in e] + [255])
    open(os.path.join(res, 'EchoPalette.bytes'), 'wb').write(bytes(rows[0] + rows[1])); print(len(N.CELLS), [(i, c[0]) for i, c in enumerate(N.CELLS)])
