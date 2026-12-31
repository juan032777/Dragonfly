# Flex, Design F (P, Dec 31, 2026: red and blue are the main colours, purple and orange accents like Nyx, no horn on his head). Design E's body, skeleton and clips.
# IDEA, waiting for P's yes. Nothing in the game uses it. Usage: python3 rig_flex_f.py <folder>   writes FlexF.fbx and FlexF_Materials.json.
import sys, os, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
import rig_flex_e as E, rig_flex_d as D
from rig_common import *
from kit import mat
import rig_grey as G
NEW = {'red': '#c4162a', 'dred': '#6e0d22', 'blue': '#1c4fd6', 'dblue': '#0f2468', 'violet': '#8a3df0', 'dviolet': '#3a1488', 'orange': '#ff8a24', 'g0': '#ff9a2e', 'g1': '#ff6a4a', 'g2': '#e2479a', 'g3': '#9a45ee', 'g4': '#4a2fd0', 'w0': '#ff9d3c', 'w1': '#f0508c', 'w2': '#8a4df5'}
D.COL.update(NEW); D.COL.update(suit='#14152a', gun='#3a4060', wing='#b48cff', mark='#fff2dc', scar='#c9c4dc'); _M = D.M
def M(n):
    if n in D.MM or n not in NEW:
        fresh = n not in D.MM; m = _M(n)
        if fresh and n in ('mark', 'wing'):
            b = m.node_tree.nodes['Principled BSDF']; b.inputs['Emission Color'].default_value = (1, .72, .4, 1) if n == 'mark' else (.5, .2, 1, 1)
        return m
    if n[0] == 'w': D.MM[n] = mat(n, NEW[n], rough=.15, emit=NEW[n], emit_str=.5, coat=0); D.MM[n].node_tree.nodes['Principled BSDF'].inputs['Alpha'].default_value = .55
    elif n == 'orange': D.MM[n] = mat(n, NEW[n], metal=.8, rough=.26, coat=.2)
    else: D.MM[n] = mat(n, NEW[n], metal=.42, rough=.34, coat=.2)
    return D.MM[n]
D.M = G.M = M
GONE = ('horn', 'hornedge', 'hornbase')
# part -> colour. A pair = (what was green, what was dark green).
MAP = {'chest': 'blue', 'breast': 'red', 'breastrim': 'violet', 'gill': 'glow', 'collarbone': 'orange', 'corering': 'orange', 'socketring': 'violet', 'ab': ('blue', 'dblue'), 'abrim': 'violet', 'beltrim': 'violet', 'buckle': 'orange',
       'tasset': ('red', 'dred'), 'tassetrim': 'violet', 'pouchflap': 'violet', 'hiptankring': 'orange', 'thigh': 'blue', 'thighb': 'dblue', 'cop': 'red', 'kneespike': 'orange', 'shin': 'blue', 'calf': 'dblue', 'shinplate': 'red', 'boot': 'dred', 'bootb': 'red', 'bootc': 'violet', 'heelspur': 'orange',
       'pauldron': ('red', 'blue'), 'prim': 'violet', 'pspike': 'orange', 'upperarm': 'blue', 'gaunt': 'red', 'gauntb': 'dred', 'gauntfin': 'orange', 'handplate': 'red', 'knuckle': 'violet', 'gbase': 'dblue', 'gring': 'violet', 'gedge': 'orange', 'edge': 'violet',
       'elytra': 'red', 'elytra_rim': 'violet', 'elytraplate': 'dviolet', 'backring': 'orange', 'hindwing': 'w2', 'wingrim': 'orange', 'clasp': 'dblue', 'clasprim': 'orange',
       'helmet': 'red', 'brow': 'orange', 'cheek': 'blue', 'cheekrim': 'violet', 'chin': 'violet', 'earring': 'violet', 'keel': 'violet'}
_put = G.put
def put(name, bm, m, bone, *a, **k):
    base = name.split('.')[0]
    if base in GONE: bm.free(); return None
    if base == 'keel':                                   # only the low ridge over the back of his head, nothing standing up
        for v in bm.verts:
            if v.co.y < .10: v.co.z -= .034 * min(1, (.12 - v.co.y) / .1); v.co.x *= .7
    if base in ('elytraplate', 'hindwing'):              # Nyx's wing colours, from orange at the shoulders to blue violet at the tip
        import bmesh; z1, z0 = max(v.co.z for v in bm.verts), min(v.co.z for v in bm.verts); cut = [z1 + (z0 - z1) * t for t in (.17, .36, .57, .79)]
        for z in cut: bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, 0, z), plane_no=(0, 0, 1))
        o = _put(name, bm, 'w0' if base == 'hindwing' else 'g0', bone, *a, **k); ms = ['w0', 'w1', 'w1', 'w2', 'w2'] if base == 'hindwing' else ['g0', 'g1', 'g2', 'g3', 'g4']; own = list(dict.fromkeys(ms))
        for q in own[1:]: o.data.materials.append(M(q))
        for p in o.data.polygons: p.material_index = own.index(ms[sum(1 for z in cut if p.center.z < z)])
        return o
    c = MAP.get(base)
    if c and not (base == 'finger'): m = c if isinstance(c, str) else c[1 if m == 'dgreen' else 0]
    return _put(name, bm, m, bone, *a, **k)
G.put = put
def build():
    D.TWO = True; return D.build()
if __name__ == '__main__':
    from kit import reset; from export_table import material_table
    out = sys.argv[-1]; reset(); [bpy.data.actions.remove(a) for a in list(bpy.data.actions)]; arm, mesh = build(); E.flex_e_actions(arm); export_fbx(os.path.join(out, 'FlexF.fbx'), arm, mesh); json.dump({'materials': material_table(mesh)}, open(os.path.join(out, 'FlexF_Materials.json'), 'w'), indent=1); print('EXPORTED', tri_count([mesh]))
