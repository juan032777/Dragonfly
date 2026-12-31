# Flex, Design M (P, Dec 31, 2026, 5:56 am: "Why did we change from what you had with the redesign? You're just supposed to add wings and add a face."). Design H as P saw it (flex-armored.jpg), plus: anime face and half helmet (Design I), shoulders fixed (Design L), glide wings (WINGS=1), which he finds at the top of the Giant Tree (P, 5:44 am).
# IDEA, waiting for P's yes. Same skeleton and clips as Design E. Usage: python3 rig_flex_m.py <folder>
import sys, os, json, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
import rig_flex_i as I, rig_flex_l as LL
from rig_flex_i import HH, P, D, E, G, F, V, grid
from rig_common import *
I.SIDES = False; HB, HS = I._body, I._straps
ADDED = {'hiptank', 'hiptankglass', 'hiptankring', 'boot', 'bootb', 'bootc', 'sole', 'finger', 'thumb', 'knuckle', 'palm', 'handplate', 'handgem'}          # Design I took these off; Design H has them
P.NEW.update(w0='#d9702a', w01='#b3504a', w1='#8c3c84', w12='#6d34a4', w2='#4f2db8', w23='#3a3cc0', w3='#2450c0')
def wings():
    cord = D.cord
    for s in (-1, 1):
        for L, W, el, bk, z0, x0 in ((1.02, .215, 24, .34, 1.470, .050), (.74, .175, -13, .42, 1.395, .046)):
            e = math.radians(el); d = V((s * math.cos(e), bk, math.sin(e))).normalized(); dn = V((-s * math.sin(e) * .4, .10, -1)); dn = (dn - d * dn.dot(d)).normalized(); O = V((s * x0, .205, z0))
            wd = lambda t: W * (.16 + .84 * math.sin(math.pi * min(1, (t * .94 + .03)) ** .80) ** .75) * (1 if t < .97 else .6)
            p = lambda t, v: O + d * (L * t) + V((0, 0, .050 * L * math.sin(t * math.pi))) + dn * (wd(t) * (v - .10)) + V((0, .020 * math.sin(v * math.pi), 0))
            for i, m in enumerate(('w0', 'w01', 'w1', 'w12', 'w2', 'w2', 'w23', 'w3', 'w3')): a, b = i / 9, (i + 1) / 9; grid('glidewing', lambda u, v, a=a, b=b: p(a + (b - a) * u, v), 4, 8, m, 'chest')
            n = 28; cord('wingframe', [p(i / n, 0) for i in range(n + 1)] + [p(1, .5)] + [p(1 - i / n, 1) for i in range(n + 1)], [.0125 - .006 * i / n for i in range(n + 1)] + [.005] + [.0055] * (n + 1), 'steel', 'chest', True)
            for v in (.36, .68): cord('wingvein', [p(i / 16, v * (1 - .12 * i / 16) + .06 * i / 16) for i in range(17)], [.0052 - .0036 * i / 16 for i in range(17)], 'orange', 'chest', n=5)
            for t in (.14, .28, .42, .56, .70, .84): cord('wingvein', [p(t + .05 * (k / 4) , k / 4) for k in range(5)], .0026, 'steel', 'chest', n=5)
        D.loft('wingmount', [[V((s * x, y, z)) for x, z in ((.012, 1.510), (.060, 1.500), (.074, 1.440), (.060, 1.365), (.012, 1.345))] for y in (.176, .222)], 'dblue', 'chest', .005); cord('mountline', [V((s * x, .223, z)) for x, z in ((.012, 1.510), (.060, 1.500), (.074, 1.440), (.060, 1.365), (.012, 1.345))], .0050, 'violet', 'chest', True)
        for z in (1.470, 1.395): D.limb('hinge2', V((s * .050, .190, z)), V((s * .050, .232, z)), .020, .018, 'steel', 'chest', n=14, mid=1.0)
def body():
    n0 = len(G.PARTS); HB()
    for o, b in list(G.PARTS[n0:]):
        if o.name.split('.')[0] in ('shoulder', 'shoulderrim', 'nyxmark'): G.PARTS.remove((o, b)); bpy.data.objects.remove(o)
    D.limb('neckskin2', (0, .020, 1.52), (0, .008, 1.70), .080, .072, 'skin2', 'neck', n=22); LL.shoulders()
    if os.environ.get('WINGS'): wings()
def build():
    P.HS = ((1.620, .032, .126, .000), (1.630, .064, .146, .026), (1.655, .100, .156, .064), (1.695, .128, .159, .104), (1.745, .145, .157, .144)) + P.HS[5:]
    HH.head_, HH.body, HH.straps, HH.shrink, HH.LIFT = I.head_, body, HS, (lambda n0: I._shrink(n0, (.86, .88, .89))), .016; old = HH.HDROP; HH.HDROP = old - ADDED
    try: return HH.build()
    finally: HH.HDROP = old
if __name__ == '__main__':
    from kit import reset; from export_table import material_table
    out = sys.argv[-1]; reset(); [bpy.data.actions.remove(a) for a in list(bpy.data.actions)]; arm, mesh = build(); E.flex_e_actions(arm); export_fbx(os.path.join(out, 'FlexM.fbx'), arm, mesh); json.dump({'materials': material_table(mesh)}, open(os.path.join(out, 'FlexM_Materials.json'), 'w'), indent=1); print('EXPORTED', tri_count([mesh]))
