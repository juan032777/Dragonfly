import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from mathutils import Vector
from kit import *; from sculpt import *; from designBC import group

def eye_mat():
    """Glossy compound eye: blue with a faceted (Voronoi) bump and a soft glow."""
    m = mat('nyx_eye', '#2aa8ff', rough=0.06, coat=1.0, emit='#1a80ff', emit_str=0.7)
    nt = m.node_tree; b = nt.nodes['Principled BSDF']
    v = nt.nodes.new('ShaderNodeTexVoronoi'); v.inputs['Scale'].default_value = 45.0
    bump = nt.nodes.new('ShaderNodeBump'); bump.inputs['Strength'].default_value = 0.35; bump.inputs['Distance'].default_value = 0.02
    nt.links.new(v.outputs['Distance'], bump.inputs['Height']); nt.links.new(bump.outputs['Normal'], b.inputs['Normal'])
    return m

def nyx_C2(P, at=(0, 0, 0), turn=0, scale=1.0):
    before = set(bpy.data.objects)
    glow = mat('nglow', '#ff5a00', rough=0.1, coat=0.2, emit='#ff6000', emit_str=1.3)
    gwing = mat('gwing2', '#fff0d0', rough=0.03, coat=0.5, transmit=0.5, film=620, emit='#ffd590', emit_str=0.35, alpha=0.55)
    vein = mat('gvein', '#c88a1e', metal=1.0, rough=0.25)
    # one smooth body: head, thorax, tail curling up at the end
    parts = [('ell', (0.52, 0, 0.05), (0.2, 0.22, 0.19)), ('ell', (0.18, 0, 0.0), (0.42, 0.27, 0.3))]
    path = []
    for i in range(13):
        t = i / 12
        path.append((Vector((-0.12 - 2.35 * t, 0, 0.62 * t ** 3)), 0.17 - 0.115 * t))
    for (a, ra), (b, rb) in zip(path, path[1:]):
        parts.append(('cap', tuple(a), tuple(b), (ra + rb) / 2 * 1.5))
    body = meta_body('nyx_body', parts, 0.016, m=P['violet'])
    # armored back plates on the thorax and each tail segment, gold or orange-trimmed
    shell(body, 'thoraxplate', lambda c, n: -0.08 < c.x < 0.44 and n.z > 0.15, 0.012, 0.018, P['dviolet'], P['gold'], trim_r=0.009)
    shell(body, 'chest', lambda c, n: -0.02 < c.x < 0.4 and n.z < -0.35, 0.01, 0.014, P['dviolet'], None)
    for k in range(10):
        t0, t1 = k / 10, (k + 0.82) / 10
        x0, x1 = -0.12 - 2.35 * t1, -0.12 - 2.35 * t0
        trim = glow if k in (0, 3, 6, 9) else P['gold']
        shell(body, 'tailplate%d' % k, lambda c, n, x0=x0, x1=x1: x0 < c.x < x1 and n.z > -0.25, 0.008 + 0.004 * (1 - k / 10), 0.014,
              P['violet'] if k % 2 else P['dviolet'], trim, trim_r=0.008 - 0.004 * k / 10)
    end = path[-1][0]
    tube('tailfin', [tuple(end), tuple(end + Vector((-0.06, 0, 0.12))), tuple(end + Vector((-0.02, 0, 0.22)))], [0.035, 0.022, 0.004], m=P['gold'])
    ellipsoid('tailglow', tuple(end + Vector((-0.02, 0, 0.02))), (0.045, 0.045, 0.045), m=glow)
    for s in (-1, 1):
        # big glossy compound eyes with pupils and highlights
        ellipsoid('eye', (0.63, 0.16 * s, 0.13), (0.17, 0.15, 0.17), rot=(0, 0, 16 * s), m=eye_mat())
        ellipsoid('pupil', (0.77, 0.2 * s, 0.13), (0.045, 0.05, 0.085), m=P['pupil'])
        ellipsoid('shine', (0.785, 0.215 * s, 0.2), (0.022, 0.022, 0.022), m=P['shine'], sub=0)
        ellipsoid('shine2', (0.79, 0.19 * s, 0.09), (0.011, 0.011, 0.011), m=P['shine'], sub=0)
        tube('antenna', [(0.64, 0.05 * s, 0.27), (0.76, 0.12 * s, 0.44), (0.9, 0.22 * s, 0.5), (0.98, 0.28 * s, 0.47)], [0.012, 0.009, 0.006, 0.004], m=P['gold'])
        ellipsoid('antip', (0.98, 0.28 * s, 0.47), (0.018, 0.018, 0.018), m=glow)
        ellipsoid('mandible', (0.7, 0.05 * s, -0.08), (0.05, 0.03, 0.03), rot=(0, 0, -25 * s), m=P['dviolet'])
        # segmented legs with gold joints, tucked under the thorax
        for k, x in enumerate((0.36, 0.2, 0.04)):
            hip, knee, foot = (x, 0.13 * s, -0.2), (x + 0.04, 0.27 * s, -0.3), (x + 0.16 - 0.04 * k, 0.22 * s, -0.42)
            tube('leg', [hip, knee], [0.026, 0.022], m=P['leg']); tube('leg2', [knee, foot], [0.02, 0.01], m=P['leg'])
            ellipsoid('joint', knee, (0.026, 0.026, 0.026), m=P['gold'], sub=0)
    ellipsoid('crown', (0.52, 0, 0.22), (0.1, 0.08, 0.04), m=P['gold'])
    ellipsoid('crowngem', (0.6, 0, 0.23), (0.025, 0.02, 0.025), m=glow)
    # wings raised in a V so the membrane shows; veins and spots
    for (wx, ln, wd, raise_, sweep) in ((0.3, 1.8, 0.34, 0.3, 0.05), (0.06, 1.7, 0.42, 0.14, -0.32)):
        for s in (-1, 1):
            loc = (wx, 0.12 * s, 0.24)
            fwd = (sweep, 1.0 * s, raise_); nrm = (0.0, -raise_ * s, 1.0)
            w = blade('wing', wing_outline(ln, wd, sweep=0.0), 0.005, gwing, loc, fwd, nrm)
            for vy, vr in ((0.3, 0.011), (0.12, 0.007), (-0.06, 0.006), (-0.22, 0.005)):
                tube('vein', [(0.03, wd * vy * 0.5, 0), (ln * 0.5, wd * vy, 0), (ln * 0.96, wd * vy * 0.45, 0)], [vr, vr * 0.8, vr * 0.4], m=vein, parent=w)
            for q in range(1, 9):
                xq = ln * q / 9.5
                tube('cross', [(xq, wd * 0.3, 0), (xq + 0.015, -wd * 0.25, 0)], [0.0028, 0.0028], m=vein, parent=w)
            flat_shape('stigma', [(0, 0), (0.15, 0.01), (0.15, 0.05), (0, 0.04)], 0.007, m=glow, parent=w, loc=(ln * 0.8, wd * 0.2, 0), sub=0)
            ellipsoid('wingroot', loc, (0.06, 0.05, 0.04), m=P['gold'], sub=0)
    # saddle with gold straps and stirrups
    ellipsoid('saddle', (0.16, 0, 0.29), (0.2, 0.16, 0.05), m=P['saddle'])
    ellipsoid('saddleback', (0.0, 0, 0.33), (0.05, 0.14, 0.06), m=P['saddle'])
    torus('saddlerim', (0.16, 0, 0.3), 0.17, 0.012, m=P['gold'], scale=(1.15, 0.95, 1))
    torus('girth', (0.14, 0, 0.0), 0.275, 0.009, rot=(90, 0, 90), m=P['gold'], scale=(1, 1.02, 1.08))
    for s in (-1, 1):
        tube('stirrupstrap', [(0.18, 0.15 * s, 0.27), (0.19, 0.27 * s, 0.1), (0.2, 0.3 * s, -0.04)], [0.008, 0.008, 0.008], m=P['gold'])
        torus('stirrup', (0.2, 0.3 * s, -0.07), 0.035, 0.008, rot=(90, 0, 0), m=P['gold'])
    R = group('NyxC2', before, at, turn); R.scale = (scale,) * 3
    return R
