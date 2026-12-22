# The Greys' guns (test versions, Dec 22): GreyBlaster (scout), GreyRifle (trooper), GreyLance (sniper), GreyShield.
# Same rules as props_guns.py: origin = grip, barrel along Blender -Y, up +Z. Flex can use the first two. Usage: python3 props_greyguns.py <out>
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
from kit import reset
import props_earth as E, props_guns as G
from props_guns import slab, rod, hoop, both
G.P.update({'xshell': '#c9d0dc', 'xdark': '#262a36', 'xmetal': '#7d8798', 'xglow': '#ff3fa4'}); E.P.update(G.P)
_m = G.mat
def mat(n):
    if n == 'xglow': return E.M(n, rough=0.2, emit=G.P[n], emit_str=1.5)
    if n == 'xmetal': return E.M(n, rough=0.3, metal=0.9)
    if n in ('xshell', 'xdark'): return E.M(n, rough=0.4 if n == 'xshell' else 0.7)
    return _m(n)
G.mat = mat
def grip(): slab('g', [(0.035, 0.06), (-0.045, 0.06), (-0.075, -0.075), (-0.055, -0.095), (0.005, -0.095), (0.020, -0.02)], 0.026, 'xdark', bevel=0.014)
def blaster():
    grip(); rod('bulb', (-0.10, 0, 0.115), (0.10, 0, 0.115), 0.030, 0.056, 'xshell', 20); rod('bulb2', (0.10, 0, 0.115), (0.17, 0, 0.115), 0.056, 0.030, 'xshell', 20)
    hoop('r', 0.10, 0.115, 0.056, 0.009, 'xglow'); rod('nk', (0.16, 0, 0.115), (0.27, 0, 0.115), 0.016, 0.013, 'xmetal')
    for k in range(3): hoop('c', 0.185 + 0.032 * k, 0.115, 0.034 - 0.006 * k, 0.006, 'xmetal')
    rod('tip', (0.268, 0, 0.115), (0.292, 0, 0.115), 0.020, 0.016, 'xglow'); slab('fin', [(-0.02, 0.150), (-0.13, 0.205), (-0.10, 0.130)], 0.008, 'xdark', bevel=0.004)
def rifle():
    grip(); slab('body', [(-0.30, 0.02), (-0.33, 0.09), (-0.20, 0.155), (0.22, 0.165), (0.34, 0.12), (0.22, 0.060), (-0.08, 0.055), (-0.20, 0.0)], 0.042, 'xshell', bevel=0.018)
    both(lambda s: slab('gl', [(-0.16, 0.092), (-0.14, 0.122), (0.16, 0.130), (0.20, 0.104)], 0.006, 'xglow', side=s * 0.042, bevel=0.002))
    rod('b', (0.30, 0, 0.115), (0.62, 0, 0.115), 0.034, 0.024, 'xmetal')
    for k in range(4): hoop('c', 0.37 + 0.055 * k, 0.115, 0.034 - 0.003 * k, 0.009, ('xdark', 'xglow')[k % 2])
    rod('m', (0.60, 0, 0.115), (0.66, 0, 0.115), 0.026, 0.038, 'xdark'); rod('mg', (0.652, 0, 0.115), (0.664, 0, 0.115), 0.029, 0.029, 'xglow')
    slab('fg', [(0.20, 0.075), (0.27, 0.080), (0.250, -0.02), (0.205, -0.02)], 0.022, 'xdark', bevel=0.01); rod('cell', (0.03, 0, 0.190), (0.17, 0, 0.190), 0.026, 0.026, 'xdark'); rod('cellg', (0.055, 0, 0.190), (0.145, 0, 0.190), 0.029, 0.029, 'xglow')
def lance():
    grip(); slab('body', [(-0.34, 0.01), (-0.36, 0.10), (-0.15, 0.135), (0.30, 0.140), (0.36, 0.105), (0.10, 0.060), (-0.18, 0.045)], 0.032, 'xshell', bevel=0.014)
    both(lambda s: slab('rail', [(0.30, 0.088), (0.30, 0.108), (0.98, 0.112), (0.98, 0.102)], 0.008, 'xdark', side=s * 0.024, bevel=0.003)); rod('beam', (0.32, 0, 0.102), (0.95, 0, 0.106), 0.009, 0.006, 'xglow')
    for k in range(4): hoop('c', 0.42 + 0.15 * k, 0.103, 0.020, 0.008, 'xmetal')
    rod('sc', (-0.04, 0, 0.190), (0.16, 0, 0.190), 0.026, 0.034, 'xdark'); rod('scl', (0.155, 0, 0.190), (0.165, 0, 0.190), 0.028, 0.028, 'xglow'); slab('mt', [(0.02, 0.13), (0.03, 0.18), (0.09, 0.18), (0.10, 0.13)], 0.010, 'xmetal', bevel=0.003)
def shield():
    """Held in the other hand (bone hand_p). Origin = the handle, face forward."""
    n = 6; pts = [(math.cos(k / n * math.tau + math.pi / 6) * 0.42, math.sin(k / n * math.tau + math.pi / 6) * 0.52) for k in range(n)]
    m = E.M('xforce', color='#ff7cc4', rough=0.1, emit='#ff3fa4', emit_str=0.5); m.node_tree.nodes['Principled BSDF'].inputs['Alpha'].default_value = 0.34
    import bmesh; bm = bmesh.new(); V = [bm.verts.new((x, -0.16 + 0.10 * (x * x + z * z), z)) for x, z in pts]; c = bm.verts.new((0, -0.17, 0)); [bm.faces.new((V[i], V[(i + 1) % n], c)) for i in range(n)]; E.obj_from_bm('force', bm, m)
    w = lambda i: (0.16 - 0.10 * (pts[i % n][0] ** 2 + pts[i % n][1] ** 2), pts[i % n][0], pts[i % n][1])
    for i in range(n): rod('edge', w(i), w(i + 1), 0.018, 0.018, 'xmetal', 10); rod('spoke', (0.155, 0, 0), w(i), 0.010, 0.007, 'xglow', 8)
    rod('hub', (0.10, 0, 0), (0.185, 0, 0), 0.075, 0.055, 'xshell', 20); rod('hubg', (0.18, 0, 0), (0.192, 0, 0), 0.036, 0.030, 'xglow', 16); rod('arm', (0.0, 0, 0), (0.12, 0, 0), 0.022, 0.03, 'xdark')
PROPS = {'GreyBlaster': blaster, 'GreyRifle': rifle, 'GreyLance': lance, 'GreyShield': shield}
if __name__ == '__main__':
    out = sys.argv[-1]; tab = os.path.join(out, 'EnvMaterials.json'); T = json.load(open(tab)) if os.path.exists(tab) else {'materials': []}; new = {}
    sr = lambda c: [round((12.92 * v if v <= 0.0031308 else 1.055 * v ** (1 / 2.4) - 0.055), 4) for v in c[:3]]
    for name, build in PROPS.items():
        reset(); E.MATS.clear(); build(); print(name, E.join_export(name, out))
        for m in bpy.data.materials:
            if m.name.startswith('Env_'):
                b = m.node_tree.nodes['Principled BSDF']; g = lambda k: b.inputs[k].default_value
                new[m.name] = {'name': m.name, 'color': sr(g('Base Color')), 'metallic': round(g('Metallic'), 3), 'smoothness': round(min(0.95, (1 - g('Roughness')) * 0.6), 3), 'emission': sr(g('Emission Color')), 'emissionStrength': round(g('Emission Strength'), 3), 'alpha': round(g('Alpha'), 3)}
    T['materials'] = [m for m in T['materials'] if m['name'] not in new] + list(new.values()); json.dump(T, open(tab, 'w'), indent=1)
