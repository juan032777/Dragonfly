# Light copies of the four big creatures for the open world (like thunder_lite.py): same rigs, clips and shapes, one small picture of flat colours.
# The three moon marks start dark; the game puts a lit moon over them.
# Usage: python3 giants_lite.py <Art/Characters> <Resources/Realm>   writes WalkerLite.fbx ... and GiantsPalette.bytes (64 x 2: colours, then glows, RGBA)
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import night_lite as N, rig_giants as G
N.CELLS.clear(); BIG = {'Walker': 16000, 'StoneGiant': 17000, 'GiantFrog': 19000, 'ElderPike': 13500}
for k, n in BIG.items(): N.WHO[k + 'Lite'] = (G.ALL[k][0], G.ALL[k][1], n)
if __name__ == '__main__':
    out, res = sys.argv[1:3]
    for k in BIG: N.lite(k + 'Lite', out, True)
    rows = [], []; print(len(N.CELLS))
    for i in range(64):
        name, c, e, s = N.CELLS[i] if i < len(N.CELLS) else ('', [0, 0, 0], [0, 0, 0], 0)
        if name in ('StoneGiant_moon0', 'StoneGiant_moon1', 'StoneGiant_moon2'): c, s = [.30, .36, .44], 0
        rows[0].extend([int(v * 255) for v in c] + [255]); rows[1].extend([min(255, int(v * 255 * min(1, s * .75))) for v in e] + [255])
    open(os.path.join(res, 'GiantsPalette.bytes'), 'wb').write(bytes(rows[0] + rows[1]))
