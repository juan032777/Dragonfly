# The Flex that is in the game now (Design E), only without the horns and in dark purple, dark blue and orange accents (P, Dec 31, 2026, 6:06 am). Nothing else changed.
# IDEA, waiting for P's yes. Usage: python3 rig_flex_n.py <folder>
import sys, os, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
import rig_grey as G
_put0 = G.put
import rig_flex_e as E, rig_flex_d as D
from rig_common import *
from kit import mat
action = E.action
COLN = {'red': '#2b115e', 'blue': '#0c2763', 'dblue': '#10131d'}
_m0 = D.M
def M(n):
    if n in D.MM: return D.MM[n]
    if n in COLN: D.MM[n] = mat(n, COLN[n], metal=.6, rough=.34, coat=.2); return D.MM[n]
    return _m0(n)
HORNS = ('horn', 'hornedge', 'hornbase', 'pspike', 'kneespike', 'gauntfin', 'heelspur')
BLUE = ('helmet_', 'chest', 'thigh', 'shin', 'upperarm', 'bootb', 'cop', 'bootc', 'elytra', 'tasset_')          # parts that turn blue; the other green and gold plates turn purple
def put(name, bm, m, bone, *a, **k):
    b = name.split('.')[0]
    if b in HORNS: bm.free(); return None
    if b == 'keel':          # lies flat on the helmet, no point at the front
        for v in bm.verts:
            if v.co.y < .10: v.co.z -= .034 * min(1, (.12 - v.co.y) / .1); v.co.x *= .7
            v.co.z = min(v.co.z, 1.982)
    if b == 'brow':          # its ends no longer stand out like little horns
        for v in bm.verts:
            if abs(v.co.x) > .11: q = (abs(v.co.x) - .11) / .05; v.co.x *= 1 - .075 * q; v.co.z -= .030 * q; v.co.y += .006 * q
    if m in ('green', 'lime'): m = 'blue' if b in BLUE else 'red'
    elif m == 'dgreen': m = 'red' if b in ('breast', 'shinplate', 'boot') else 'blue'
    elif m == 'gold' and b in ('cop', 'bootc', 'pouchflap', 'heelspur'): m = 'red'
    return _put0(name, bm, m, bone, *a, **k)
def build():
    keep = G.put, G.M, D.M; G.put, G.M, D.M, D.TWO = put, M, M, True
    D.COL['wing'] = '#7a4dff'; D.COL['mark'] = '#e8dcff'; D.COL['scar'] = '#8c93a6'
    try: return D.build()
    finally: G.put, G.M, D.M = keep
if __name__ == '__main__':
    from kit import reset; from export_table import material_table
    out = sys.argv[-1]; reset(); [bpy.data.actions.remove(a) for a in list(bpy.data.actions)]; arm, mesh = build(); E.flex_e_actions(arm); export_fbx(os.path.join(out, 'FlexN.fbx'), arm, mesh); json.dump({'materials': material_table(mesh)}, open(os.path.join(out, 'FlexN_Materials.json'), 'w'), indent=1); print('EXPORTED', tri_count([mesh]))
