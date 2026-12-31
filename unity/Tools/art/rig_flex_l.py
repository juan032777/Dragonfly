# Flex, Design L (P, Dec 31, 2026, 5:52 am: "You can take his original armor and fit the anime face on it and change the color", "Remove the horns from the sides"). Design E's armour as it is in the game, without shoulder horns and without wings, in dark purple, dark blue and black; head of Design I (anime face, half helmet) without anything sticking out at the sides.
# IDEA, waiting for P's yes. Same skeleton and clips as Design E. Usage: python3 rig_flex_l.py <folder>
import sys, os, json, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
import rig_flex_i as I
from rig_flex_i import HH, P, D, E, G, F, V
from rig_common import *
I.SIDES = False
OUT = {'helmet', 'face', 'eye', 'brow', 'cheek', 'cheekrim', 'chin', 'ear', 'earring', 'earglow', 'keel', 'backglow', 'horn', 'hornedge', 'hornbase',          # the old head
       'pspike', 'gauntfin', 'heelspur',                                                                                                                      # horns at the sides
       'elytra', 'elytra_rim', 'elytraplate', 'elytra_glow', 'hindwing', 'wingrim', 'vein', 'clasp', 'clasprim', 'backring', 'backgem', 'scar',
       'pauldron', 'prim', 'pglow', 'mark',                                          # shoulders are new (P: "And fix the shoulders")
       'suitwaist', 'collarbone', 'gill', 'hiptank', 'hiptankglass', 'hiptankring', 'boot', 'bootb', 'bootc', 'sole', 'finger', 'thumb', 'knuckle', 'palm', 'handplate', 'handgem'}               # nothing on his back
MAPL = {'chest': 'dblue', 'breast': 'blue', 'breastrim': 'steel', 'gill': 'orange', 'collarbone': 'steel', 'corering': 'steel', 'socketring': 'steel', 'ab': ('blue', 'dblue'), 'abrim': 'steel', 'beltrim': 'steel', 'buckle': 'steel', 'tasset': ('red', 'dblue'), 'tassetrim': 'steel', 'pouchflap': 'dblue', 'hiptankring': 'steel',
        'thigh': 'blue', 'thighb': 'dblue', 'cop': 'red', 'kneespike': 'steel', 'shin': 'blue', 'calf': 'dblue', 'shinplate': 'red', 'boot': 'dblue', 'bootb': 'red', 'bootc': 'dblue', 'upperarm': 'blue', 'gaunt': 'red', 'gauntb': 'dblue', 'handplate': 'red', 'knuckle': 'steel', 'gbase': 'dblue', 'gring': 'steel', 'gedge': 'steel', 'edge': 'steel', 'handgem': 'orange',
        'pauldron': ('red', 'dblue'), 'prim': 'steel', 'pglow': 'violet', 'gauntglow': 'orange', 'thighglow': 'violet', 'shinglow': 'orange'}
def body():
    n0 = len(G.PARTS); I._body()
    for o, b in list(G.PARTS[n0:]):
        if o.name.split('.')[0] in ('shoulder', 'shoulderrim', 'nyxmark', 'backred', 'backline'): G.PARTS.remove((o, b)); bpy.data.objects.remove(o)
    D.limb('neckskin2', (0, .020, 1.52), (0, .008, 1.70), .082, .074, 'skin2', 'neck', n=22); shoulders(); I.gloves(); I.boots()
def shoulders():
    # three close plates that follow his arm, a sharp point at the bottom, nothing wide and nothing that sticks up
    R, cord, grid = math.radians, D.cord, I.grid
    for sd, s in (('p', 1), ('n', -1)):
        out = V((s, -.18, 0)).normalized(); S0 = V((.27 * s, 0, 1.48))
        for m, r, L, W, dz, li in (('blue', .106, .235, 84, -.062, 'steel'), ('dblue', .116, .205, 90, -.024, 'steel'), ('red', .130, .165, 98, .016, 'violet')):
            def sp(u, v, r=r, L=L, W=W, dz=dz):
                k = abs(2 * u - 1); a = R(W * (2 * u - 1)) * (1 - .45 * v ** 2.2); ln = L * (1 - .55 * k ** 1.4); base = S0 + V((-.036 * s, 0, .048 + dz)); d = out * math.cos(a) + V((0, -1, 0)) * math.sin(a); w = math.sin(min(1, v * 1.9) * math.pi / 2); return base + d * (r * w ** .8 + .010 * v) + V((.058 * s * v, 0, .052 * math.cos(min(1, v * 1.9) * math.pi / 2) - ln * max(0, v - .30) / .70 * .95))
            grid('shoulderplate', sp, 26, 18, m, 'shoulder_' + sd, thick=-.010); cord('shoulderline', [sp(0, j / 10) for j in range(4, 10)] + [sp(i / 26, 1) for i in range(27)] + [sp(1, 1 - j / 10) for j in range(1, 7)], .0056, li, 'shoulder_' + sd)
        if s < 0:
            b0 = lambda x, y: sp(.5 + x * 3.0, .40 - y * 3.0) + out * .004; ln = lambda Q, w: cord('nyxmark', [b0(x, y) for x, y in Q], w, 'mark', 'shoulder_' + sd, n=6)
            ln([(0, .034), (0, .010), (0, -.040)], [.0036, .0032, .0010]); [ln([(.002 * z, y0), (x1 * .6, y1 + .003), (x1, y1), (x1 * .6, y1 - .008), (.002 * z, y0 - .005)], .0016) for z, x1, y0, y1 in ((1, .034, .024, .034), (1, .030, .014, .008), (-1, -.034, .024, .034), (-1, -.030, .014, .008))]
def build():
    P.HS = ((1.620, .032, .126, .000), (1.630, .064, .146, .026), (1.655, .100, .156, .064), (1.695, .128, .159, .104), (1.745, .145, .157, .144)) + P.HS[5:]
    HH.head_, HH.body, HH.straps, HH.shrink, HH.LIFT = I.head_, body, (lambda: None), (lambda n0: I._shrink(n0, (.88, .90, .91))), .018; old = HH.HDROP, HH.HMAP; HH.HDROP, HH.HMAP = OUT, MAPL
    try: return HH.build()
    finally: HH.HDROP, HH.HMAP = old
if __name__ == '__main__':
    from kit import reset; from export_table import material_table
    out = sys.argv[-1]; reset(); [bpy.data.actions.remove(a) for a in list(bpy.data.actions)]; arm, mesh = build(); E.flex_e_actions(arm); export_fbx(os.path.join(out, 'FlexL.fbx'), arm, mesh); json.dump({'materials': material_table(mesh)}, open(os.path.join(out, 'FlexL_Materials.json'), 'w'), indent=1); print('EXPORTED', tri_count([mesh]))
