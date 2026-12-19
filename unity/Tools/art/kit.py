# Small toolkit for building stylized characters in Blender from code.
import bpy, bmesh, math
from mathutils import Vector, Euler, Matrix

def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    for c in list(bpy.data.collections): bpy.data.collections.remove(c)

def hexcol(h, a=1.0):
    h = h.lstrip('#'); r, g, b = (int(h[i:i+2], 16) / 255 for i in (0, 2, 4))
    f = lambda c: c / 12.92 if c <= 0.04045 else ((c + 0.055) / 1.055) ** 2.4  # sRGB -> linear
    return (f(r), f(g), f(b), a)

def _set(bsdf, name, val):
    if name in bsdf.inputs: bsdf.inputs[name].default_value = val

def mat(name, color, metal=0.0, rough=0.35, coat=0.6, emit=None, emit_str=0.0, transmit=0.0, alpha=1.0, film=0.0, ior=1.45):
    m = bpy.data.materials.new(name); m.use_nodes = True
    b = m.node_tree.nodes['Principled BSDF']
    _set(b, 'Base Color', hexcol(color)); _set(b, 'Metallic', metal); _set(b, 'Roughness', rough)
    _set(b, 'Coat Weight', coat); _set(b, 'Coat Roughness', 0.05); _set(b, 'IOR', ior)
    if emit: _set(b, 'Emission Color', hexcol(emit)); _set(b, 'Emission Strength', emit_str)
    if transmit: _set(b, 'Transmission Weight', transmit)
    if film: _set(b, 'Thin Film Thickness', film); _set(b, 'Thin Film IOR', 1.6)
    if alpha < 1: _set(b, 'Alpha', alpha)
    return m

def _finish(o, m, sub=2, smooth=True, parent=None):
    if m: o.data.materials.append(m)
    if smooth:
        for p in o.data.polygons: p.use_smooth = True
    if sub:
        mod = o.modifiers.new('sub', 'SUBSURF'); mod.levels = sub; mod.render_levels = sub
    if parent: o.parent = parent
    return o

def ellipsoid(name, loc, size, rot=(0, 0, 0), m=None, sub=1, parent=None, segs=24):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=segs, ring_count=segs // 2, radius=1, location=loc, rotation=[math.radians(a) for a in rot])
    o = bpy.context.object; o.name = name; o.scale = size
    return _finish(o, m, sub, parent=parent)

def box(name, loc, size, rot=(0, 0, 0), m=None, bevel=0.3, sub=2, parent=None):
    """Rounded box: size = half extents. bevel = fraction of the smallest half extent."""
    bpy.ops.mesh.primitive_cube_add(size=2, location=loc, rotation=[math.radians(a) for a in rot])
    o = bpy.context.object; o.name = name; o.scale = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    bv = o.modifiers.new('bev', 'BEVEL'); bv.width = min(size) * bevel; bv.segments = 3
    return _finish(o, m, sub, parent=parent)

def tube(name, pts, radii, m=None, parent=None, res=10):
    """Smooth tube through points with per-point radius (limbs, legs, antennae)."""
    cu = bpy.data.curves.new(name, 'CURVE'); cu.dimensions = '3D'; cu.bevel_depth = 1.0; cu.bevel_resolution = 4
    cu.resolution_u = res; cu.use_fill_caps = True
    sp = cu.splines.new('NURBS'); sp.points.add(len(pts) - 1)
    for p, (x, y, z), r in zip(sp.points, pts, radii): p.co = (x, y, z, 1); p.radius = r
    sp.use_endpoint_u = True; sp.order_u = min(4, len(pts))
    o = bpy.data.objects.new(name, cu); bpy.context.collection.objects.link(o)
    if m: o.data.materials.append(m)
    if parent: o.parent = parent
    return o

def torus(name, loc, R, r, rot=(0, 0, 0), m=None, parent=None, scale=(1, 1, 1)):
    bpy.ops.mesh.primitive_torus_add(major_radius=R, minor_radius=r, location=loc, rotation=[math.radians(a) for a in rot], major_segments=48, minor_segments=12)
    o = bpy.context.object; o.name = name; o.scale = scale
    return _finish(o, m, 1, parent=parent)

def flat_shape(name, outline, thickness, m=None, parent=None, loc=(0, 0, 0), rot=(0, 0, 0), sub=2):
    """Extruded 2D outline in the XY plane (wings, blades, fins)."""
    me = bpy.data.meshes.new(name); bm = bmesh.new()
    vs = [bm.verts.new((x, y, 0)) for x, y in outline]
    f = bm.faces.new(vs)
    bmesh.ops.triangulate(bm, faces=[f])
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); bpy.context.collection.objects.link(o)
    o.location = loc; o.rotation_euler = [math.radians(a) for a in rot]
    so = o.modifiers.new('sol', 'SOLIDIFY'); so.thickness = thickness; so.offset = 0
    return _finish(o, m, sub, parent=parent)

def wing_outline(length, width, tip_round=0.55, n=40, sweep=0.12):
    """Dragonfly wing: narrow at the root, widest past the middle, rounded tip."""
    pts = []
    for i in range(n + 1):
        t = i / n
        x = t * length
        w = width * (math.sin(math.pi * min(1, t / 0.92)) ** 0.6) * (0.35 + 0.65 * t ** 0.5)
        pts.append((x, w * 0.55 + sweep * t * length))
    for i in range(n, -1, -1):
        t = i / n
        x = t * length
        w = width * (math.sin(math.pi * min(1, t / 0.92)) ** 0.6) * (0.35 + 0.65 * t ** 0.5)
        pts.append((x, -w * 0.45 + sweep * t * length))
    # drop duplicated root/tip points
    out = []
    for p in pts:
        if not out or (abs(out[-1][0] - p[0]) > 1e-5 or abs(out[-1][1] - p[1]) > 1e-5): out.append(p)
    if abs(out[0][0] - out[-1][0]) < 1e-5 and abs(out[0][1] - out[-1][1]) < 1e-5: out.pop()
    return out

def empty(name, loc=(0, 0, 0), rot=(0, 0, 0), parent=None):
    o = bpy.data.objects.new(name, None); bpy.context.collection.objects.link(o)
    o.location = loc; o.rotation_euler = [math.radians(a) for a in rot]
    if parent: o.parent = parent
    return o

def stage(bg_top='#24402c', bg_bottom='#0a120c', floor='#1a2a1c'):
    w = bpy.data.worlds.new('W'); bpy.context.scene.world = w; w.use_nodes = True
    nt = w.node_tree; bg = nt.nodes['Background']
    tex = nt.nodes.new('ShaderNodeTexGradient'); tc = nt.nodes.new('ShaderNodeTexCoord'); mp = nt.nodes.new('ShaderNodeMapping')
    ramp = nt.nodes.new('ShaderNodeValToRGB')
    ramp.color_ramp.elements[0].color = hexcol(bg_bottom); ramp.color_ramp.elements[1].color = hexcol(bg_top)
    mp.inputs['Rotation'].default_value = (0, math.radians(-90), 0)
    nt.links.new(tc.outputs['Generated'], mp.inputs['Vector']); nt.links.new(mp.outputs['Vector'], tex.inputs['Vector'])
    nt.links.new(tex.outputs['Fac'], ramp.inputs['Fac']); nt.links.new(ramp.outputs['Color'], bg.inputs['Color'])
    bg.inputs['Strength'].default_value = 0.6
    bpy.ops.mesh.primitive_circle_add(vertices=64, radius=9, fill_type='NGON', location=(0, 0, 0))
    fl = bpy.context.object; fl.name = 'floor'
    fm = mat('floor', floor, rough=0.6, coat=0.0); fl.data.materials.append(fm)

def light(name, loc, energy, color='#ffffff', size=2.0, kind='AREA', target=(0, 0, 1)):
    ld = bpy.data.lights.new(name, kind); ld.energy = energy; ld.color = hexcol(color)[:3]
    if kind == 'AREA': ld.size = size
    o = bpy.data.objects.new(name, ld); bpy.context.collection.objects.link(o); o.location = loc
    d = Vector(target) - Vector(loc); o.rotation_euler = d.to_track_quat('-Z', 'Y').to_euler()
    return o

def camera(loc, target, lens=50):
    cd = bpy.data.cameras.new('cam'); cd.lens = lens
    o = bpy.data.objects.new('cam', cd); bpy.context.collection.objects.link(o); o.location = loc
    d = Vector(target) - Vector(loc); o.rotation_euler = d.to_track_quat('-Z', 'Y').to_euler()
    bpy.context.scene.camera = o
    return o

def render(path, w=900, h=760, samples=40, view='Standard'):
    s = bpy.context.scene; s.render.engine = 'CYCLES'; s.cycles.device = 'CPU'
    s.cycles.samples = samples; s.cycles.use_denoising = True
    s.render.resolution_x = w; s.render.resolution_y = h; s.render.resolution_percentage = 100
    s.render.filepath = path; s.render.image_settings.file_format = 'PNG'
    s.view_settings.view_transform = view
    if view == 'AgX': s.view_settings.look = 'AgX - Medium High Contrast'
    s.render.threads_mode = 'AUTO'
    bpy.ops.render.render(write_still=True)

def cut_back(o, plane_y, keep_front=True, size=3.0):
    """Keep only the part of o in front of plane_y (local -Y side), via a boolean."""
    bpy.ops.mesh.primitive_cube_add(size=size, location=(0, plane_y + (size / 2 if keep_front else -size / 2), 0))
    c = bpy.context.object; c.name = o.name + '_cutter'; c.hide_render = True; c.display_type = 'WIRE'
    c.parent = o.parent; c.location = (o.location.x, plane_y + (size / 2 if keep_front else -size / 2), o.location.z)
    b = o.modifiers.new('cut', 'BOOLEAN'); b.operation = 'DIFFERENCE'; b.object = c
    # keep boolean before the subdivision
    while o.modifiers[0].name != 'cut': bpy.ops.object.modifier_move_up({'object': o}, modifier='cut') if False else o.modifiers.move(o.modifiers.find('cut'), 0)
    return o

def studio(top='#4a6a54', bottom='#0e1712', floor='#24352a'):
    stage(top, bottom, floor)
