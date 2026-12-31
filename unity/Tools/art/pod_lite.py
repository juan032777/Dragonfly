# Light copies of the wave dolphin, her baby and the scared little bat, with one small picture of flat colours for all three (like crab_lite.py).
# Usage: python3 pod_lite.py <Art/Characters> <Resources/Realm>   writes WaveDolphinLite.fbx, WaveDolphinBabyLite.fbx, GloomBatLite.fbx and PodPalette.bytes (64 x 2: colours, then glows, RGBA)
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, night_lite as N, rig_dolphin as D, props_hall as H
N.CELLS.clear(); N.WHO['WaveDolphinLite'] = (lambda: D.build(False), D.actions, 1900); N.WHO['WaveDolphinBabyLite'] = (lambda: D.build(True), D.actions, 1700); N.WHO['GloomBatLite'] = (H.bat, lambda arm: None, 900); N.SMOOTH.update(WaveDolphinLite=52, WaveDolphinBabyLite=52)
if __name__ == '__main__':
    out, res = sys.argv[1:3]
    for k in ('WaveDolphinLite', 'WaveDolphinBabyLite', 'GloomBatLite'): N.lite(k, out, True)
    assert len(N.CELLS) <= 64; rows = [], []
    for i in range(64):
        name, c, e, s = N.CELLS[i] if i < len(N.CELLS) else ('', [0, 0, 0], [0, 0, 0], 0)
        rows[0].extend([int(v * 255) for v in c] + [255]); rows[1].extend([min(255, int(v * 255 * min(1, s * .75))) for v in e] + [255])
    open(os.path.join(res, 'PodPalette.bytes'), 'wb').write(bytes(rows[0] + rows[1])); print(len(N.CELLS), 'colours')
