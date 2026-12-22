# Flex's first two space guns (test versions, Dec 22). Usage: python3 props_guns.py <out>
# SparkPistol: quick sidearm, cyan. CometRifle: rapid-fire rifle, orange. Same scale as Flex_HD (he is 1.77 tall).
# Origin = the middle of the grip (put it in his free hand, bone hand_n). The barrel points along Blender -Y, the way Flex faces; up is +Z.
# Muzzle, in the same axes as the model: SparkPistol (0, -0.375, 0.140), CometRifle (0, -0.93, 0.150).
import sys, os, math, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy, bmesh
from mathutils import Vector
from kit import reset
import props_earth as E

P = {'gshell': '#e9edf0', 'ggreen': '#1f7a3c', 'ggreendk': '#0f4a26', 'ggold': '#e0a72e', 'ggun': '#2c3038', 'ggunlt': '#596270', 'ggrip': '#15171d',
     'gcyan': '#38e6ff', 'gorange': '#ff7a18', 'gwhite': '#ffffff', 'glens': '#7fd8ff'}
E.P.update(P)
def mat(n):
    if n == 'gcyan': return E.M(n, rough=0.2, emit=P[n], emit_str=1.5)
    if n == 'gorange': return E.M(n, rough=0.2, emit='#ff6a10', emit_str=1.0)
    if n == 'gwhite': return E.M(n, rough=0.2, emit=P[n], emit_str=2.0)
    if n == 'glens': return E.M(n, rough=0.05, emit=P[n], emit_str=0.6)
    if n == 'ggold': return E.M(n, rough=0.25, metal=1.0)
    if n in ('ggun', 'ggunlt'): return E.M(n, rough=0.38, metal=0.8)
    if n in ('ggreen', 'ggreendk'): return E.M(n, rough=0.28, metal=0.55)
    return E.M(n, rough=0.35 if n == 'gshell' else 0.8)

def W(f, s, u): return Vector((s, -f, u))           # forward, side, up -> Blender

def slab(name, prof, half, m, side=0.0, bevel=0.012, taper=1.0):
    """A side-view outline [(forward, up)] given thickness, with softened edges."""
    bm = bmesh.new(); n = len(prof); cf = sum(p[0] for p in prof) / n; cu = sum(p[1] for p in prof) / n
    A = [bm.verts.new(W(f, side - half, u)) for f, u in prof]; B = [bm.verts.new(W(f, side + half, u)) for f, u in prof]
    bm.faces.new(A); bm.faces.new(B[::-1])
    for i in range(n): bm.faces.new((A[i], B[i], B[(i + 1) % n], A[(i + 1) % n]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    if bevel: bmesh.ops.bevel(bm, geom=list(bm.edges), offset=bevel, segments=2, affect='EDGES', profile=0.6, clamp_overlap=True)
    return E.obj_from_bm(name, bm, mat(m))

def rod(name, a, b, r1, r2, m, segs=18):
    bm = bmesh.new(); a, b = W(*a), W(*b); d = b - a
    bmesh.ops.create_cone(bm, cap_ends=True, segments=segs, radius1=r1, radius2=r2, depth=d.length)
    q = d.to_track_quat('Z', 'Y').to_matrix().to_4x4(); q.translation = (a + b) / 2
    bmesh.ops.transform(bm, matrix=q, verts=bm.verts); return E.obj_from_bm(name, bm, mat(m), smooth=True)

def hoop(name, f, u, R, r, m, axis='f', s=0.0, maj=24, squash=1.0):
    bm = bmesh.new(); rings = []
    for i in range(maj):
        a = i / maj * math.tau; row = []
        for j in range(8):
            b = j / 8 * math.tau; q = R + r * math.cos(b); h = r * math.sin(b)
            row.append(bm.verts.new(W(f + h, s + math.cos(a) * q, u + math.sin(a) * q) if axis == 'f' else W(f + math.cos(a) * q * squash, s + h, u + math.sin(a) * q)))
        rings.append(row)
    for i in range(maj):
        for j in range(8): bm.faces.new((rings[i][j], rings[i][(j + 1) % 8], rings[(i + 1) % maj][(j + 1) % 8], rings[(i + 1) % maj][j]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); return E.obj_from_bm(name, bm, mat(m), smooth=True)

def both(fn):
    for s in (-1, 1): fn(s)

def grip(lean=0.0):
    slab('grip', [(0.045, 0.075), (-0.055, 0.075), (-0.085, -0.085), (-0.07, -0.105), (0.005, -0.105), (0.018, -0.085), (0.030, -0.03)], 0.033, 'ggrip', bevel=0.014)
    for k in range(4): both(lambda s, k=k: slab('ridge', [(0.012 - k * 0.006, 0.030 - k * 0.030), (-0.052 - k * 0.006, 0.030 - k * 0.030), (-0.055 - k * 0.006, 0.018 - k * 0.030), (0.009 - k * 0.006, 0.018 - k * 0.030)], 0.004, 'ggunlt', side=s * 0.034, bevel=0.002))
    slab('butt', [(0.014, -0.098), (-0.082, -0.098), (-0.080, -0.122), (0.006, -0.122)], 0.038, 'ggold', bevel=0.007)
    hoop('guard', 0.078, 0.035, 0.040, 0.0075, 'ggold', axis='s', maj=20, squash=1.12)
    slab('trigger', [(0.075, 0.066), (0.060, 0.066), (0.066, 0.030), (0.078, 0.018), (0.080, 0.024), (0.074, 0.040)], 0.008, 'gorange', bevel=0.002)

def spark_pistol():
    grip()
    slab('frame', [(-0.085, 0.070), (-0.105, 0.110), (-0.085, 0.140), (0.235, 0.140), (0.250, 0.095), (0.225, 0.070)], 0.040, 'ggun', bevel=0.010)
    # White shell over the top, open in the middle so the glowing spark chamber shows.
    slab('shellback', [(-0.100, 0.125), (-0.125, 0.165), (-0.085, 0.202), (0.020, 0.202), (0.040, 0.125)], 0.047, 'gshell', bevel=0.014)
    slab('shellfront', [(0.150, 0.110), (0.135, 0.202), (0.205, 0.202), (0.268, 0.168), (0.268, 0.110)], 0.047, 'gshell', bevel=0.014)
    rod('core', (0.015, 0, 0.158), (0.165, 0, 0.158), 0.030, 0.030, 'gcyan')
    for f in (0.052, 0.090, 0.128): hoop('coil', f, 0.158, 0.037, 0.0065, 'ggold')
    both(lambda s: slab('rail', [(0.020, 0.118), (0.020, 0.130), (0.160, 0.130), (0.160, 0.118)], 0.006, 'ggold', side=s * 0.042, bevel=0.002))
    # Flex's green on the sides
    both(lambda s: slab('plate', [(-0.092, 0.142), (-0.098, 0.162), (-0.072, 0.186), (0.010, 0.186), (0.022, 0.142)], 0.005, 'ggreen', side=s * 0.048, bevel=0.003))
    both(lambda s: slab('platef', [(0.162, 0.126), (0.155, 0.186), (0.200, 0.186), (0.250, 0.160), (0.250, 0.126)], 0.005, 'ggreen', side=s * 0.048, bevel=0.003))
    for k in range(3): both(lambda s, k=k: rod('charge', (-0.068 + k * 0.030, s * 0.050, 0.164), (-0.068 + k * 0.030, s * 0.0565, 0.164), 0.0085, 0.0075, 'gcyan', 12))
    # barrel
    rod('barrel', (0.255, 0, 0.140), (0.335, 0, 0.140), 0.030, 0.027, 'ggunlt'); hoop('neck', 0.274, 0.140, 0.032, 0.007, 'ggold')
    rod('muzzle', (0.325, 0, 0.140), (0.372, 0, 0.140), 0.031, 0.041, 'ggun'); hoop('lip', 0.372, 0.140, 0.036, 0.0075, 'ggold'); rod('spark', (0.360, 0, 0.140), (0.3745, 0, 0.140), 0.027, 0.029, 'gcyan')
    slab('under', [(0.110, 0.072), (0.100, 0.040), (0.215, 0.050), (0.240, 0.072)], 0.024, 'ggunlt', bevel=0.008)
    # swept dragonfly fins and the sight
    both(lambda s: slab('fin', [(-0.060, 0.196), (-0.165, 0.258), (-0.150, 0.222), (-0.100, 0.184)], 0.006, 'ggold', side=s * 0.030, bevel=0.003))
    slab('sight', [(0.178, 0.198), (0.168, 0.232), (0.192, 0.226), (0.215, 0.198)], 0.007, 'gorange', bevel=0.003)

def comet_rifle():
    grip()
    slab('receiver', [(-0.150, 0.075), (-0.165, 0.120), (-0.140, 0.165), (0.330, 0.165), (0.350, 0.120), (0.330, 0.070), (0.130, 0.060)], 0.046, 'ggun', bevel=0.012)
    slab('shell', [(-0.150, 0.150), (-0.172, 0.190), (-0.120, 0.228), (0.285, 0.228), (0.372, 0.190), (0.372, 0.132), (0.320, 0.150)], 0.054, 'gshell', bevel=0.016)
    both(lambda s: slab('plate', [(-0.130, 0.168), (-0.142, 0.190), (-0.108, 0.212), (0.150, 0.212), (0.115, 0.168)], 0.005, 'ggreen', side=s * 0.055, bevel=0.003))
    both(lambda s: slab('stripe', [(0.140, 0.168), (0.176, 0.212), (0.200, 0.212), (0.164, 0.168)], 0.006, 'gorange', side=s * 0.0545, bevel=0.002))
    both(lambda s: slab('stripe2', [(0.186, 0.168), (0.222, 0.212), (0.236, 0.212), (0.200, 0.168)], 0.006, 'ggold', side=s * 0.0545, bevel=0.002))
    # stock: two struts and a padded end, with a comet-tail glow between them
    slab('strutup', [(-0.140, 0.205), (-0.140, 0.165), (-0.390, 0.150), (-0.390, 0.186)], 0.022, 'ggunlt', bevel=0.008)
    slab('strutdn', [(-0.140, 0.120), (-0.140, 0.085), (-0.390, 0.015), (-0.390, 0.050)], 0.022, 'ggunlt', bevel=0.008)
    slab('pad', [(-0.375, 0.215), (-0.375, -0.010), (-0.405, -0.030), (-0.440, -0.020), (-0.452, 0.100), (-0.440, 0.210), (-0.405, 0.226)], 0.034, 'ggreen', bevel=0.014)
    slab('padend', [(-0.436, 0.200), (-0.430, -0.012), (-0.456, -0.004), (-0.474, 0.100), (-0.462, 0.192)], 0.030, 'ggrip', bevel=0.010)
    rod('tail', (-0.150, 0, 0.138), (-0.372, 0, 0.102), 0.017, 0.009, 'gorange')
    # comet core: a glass drum under the front, instead of a magazine
    rod('drum', (0.205, -0.062, 0.030), (0.205, 0.062, 0.030), 0.072, 0.072, 'ggun', 28); both(lambda s: hoop('drumrim', 0.205, 0.030, 0.064, 0.010, 'ggold', axis='s', s=s * 0.062))
    both(lambda s: rod('drumglow', (0.205, s * 0.058, 0.030), (0.205, s * 0.070, 0.030), 0.052, 0.044, 'gorange', 24)); both(lambda s: rod('drumhub', (0.205, s * 0.066, 0.030), (0.205, s * 0.078, 0.030), 0.018, 0.013, 'ggold', 14))
    for k in range(3): both(lambda s, k=k: rod('spoke', (0.205 + math.cos(k * 2.094 + .5) * 0.018, s * 0.0715, 0.030 + math.sin(k * 2.094 + .5) * 0.018), (0.205 + math.cos(k * 2.094 + .5) * 0.058, s * 0.0715, 0.030 + math.sin(k * 2.094 + .5) * 0.058), 0.006, 0.006, 'ggun', 8))
    # front grip
    slab('fore', [(0.395, 0.105), (0.470, 0.105), (0.448, 0.010), (0.430, -0.028), (0.385, -0.028), (0.380, 0.010)], 0.028, 'ggrip', bevel=0.013)
    slab('forecap', [(0.378, -0.022), (0.436, -0.022), (0.430, -0.042), (0.384, -0.042)], 0.031, 'ggold', bevel=0.006)
    # barrel: green jacket with open vents, glowing inside
    rod('inner', (0.350, 0, 0.150), (0.800, 0, 0.150), 0.024, 0.024, 'gorange')
    slab('jackdn', [(0.340, 0.128), (0.340, 0.092), (0.660, 0.104), (0.690, 0.128)], 0.038, 'ggreen', bevel=0.010)
    slab('jackup', [(0.340, 0.212), (0.340, 0.174), (0.690, 0.174), (0.650, 0.200)], 0.038, 'ggreen', bevel=0.010)
    for k in range(6): hoop('vent', 0.385 + k * 0.058, 0.150, 0.034, 0.010, 'ggunlt', maj=20)
    rod('barrel', (0.700, 0, 0.150), (0.840, 0, 0.150), 0.036, 0.031, 'ggun'); hoop('bcollar', 0.705, 0.150, 0.037, 0.009, 'ggold')
    rod('muzzle', (0.825, 0, 0.150), (0.915, 0, 0.150), 0.036, 0.050, 'ggunlt'); hoop('lip', 0.915, 0.150, 0.045, 0.009, 'ggold'); rod('mglow', (0.905, 0, 0.150), (0.921, 0, 0.150), 0.035, 0.037, 'gorange')
    for k in range(4):
        a = k * math.pi / 2 + math.pi / 4; c, z = math.cos(a), math.sin(a); rod('brake', (0.840, c * 0.045, 0.150 + z * 0.045), (0.925, c * 0.062, 0.150 + z * 0.062), 0.007, 0.012, 'ggold', 8)
    # scope
    slab('mount', [(0.010, 0.222), (0.020, 0.262), (0.130, 0.262), (0.150, 0.222)], 0.014, 'ggunlt', bevel=0.005)
    rod('scope', (-0.050, 0, 0.286), (0.180, 0, 0.286), 0.030, 0.030, 'ggun', 22); rod('scopef', (0.170, 0, 0.286), (0.235, 0, 0.286), 0.030, 0.042, 'ggun', 22); hoop('scoper', 0.235, 0.286, 0.037, 0.007, 'ggold'); rod('lens', (0.225, 0, 0.286), (0.239, 0, 0.286), 0.031, 0.033, 'glens', 22)
    rod('scopeb', (-0.075, 0, 0.286), (-0.045, 0, 0.286), 0.036, 0.031, 'ggun', 22); rod('lensb', (-0.078, 0, 0.286), (-0.070, 0, 0.286), 0.026, 0.026, 'glens', 22); hoop('scopering', 0.070, 0.286, 0.032, 0.006, 'ggold')
    both(lambda s: slab('fin', [(-0.100, 0.222), (-0.245, 0.292), (-0.225, 0.250), (-0.150, 0.205)], 0.006, 'ggold', side=s * 0.040, bevel=0.003))
    slab('front', [(0.590, 0.198), (0.580, 0.240), (0.602, 0.234), (0.628, 0.196)], 0.008, 'gorange', bevel=0.003)

PROPS = {'SparkPistol': spark_pistol, 'CometRifle': comet_rifle}

if __name__ == '__main__':
    out = sys.argv[-1]
    os.makedirs(out, exist_ok=True)
    table, report = {}, {}
    def srgb(c): return [round((12.92 * v if v <= 0.0031308 else 1.055 * v ** (1 / 2.4) - 0.055), 4) for v in c[:3]]
    for name, build in PROPS.items():
        reset(); E.MATS.clear()
        build()
        report[name] = E.join_export(name, out)
        for m in bpy.data.materials:
            if not m.name.startswith('Env_') or m.name in table: continue
            b = m.node_tree.nodes['Principled BSDF']; g = lambda k: b.inputs[k].default_value
            table[m.name] = {'name': m.name, 'color': srgb(g('Base Color')), 'metallic': round(g('Metallic'), 3),
                             'smoothness': round(min(0.95, (1 - g('Roughness')) * 0.6), 3), 'emission': srgb(g('Emission Color')),
                             'emissionStrength': round(g('Emission Strength'), 3), 'alpha': round(g('Alpha'), 3)}
    with open(os.path.join(out, 'EnvMaterials.json'), 'w') as f:
        json.dump({'materials': list(table.values())}, f, indent=1)
    print('PROPS', json.dumps(report))
