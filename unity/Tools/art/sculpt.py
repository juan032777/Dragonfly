# Sculpt-style helpers: metaball bodies, armor shells cut from a body's surface, gold edge trim.
import bpy, bmesh, math
from mathutils import Vector, Matrix, Quaternion
from kit import *

def meta_body(name, parts, resolution=0.018, m=None, parent=None):
    """parts: list of ('ball', center, radius) or ('cap', p0, p1, radius) or ('ell', center, (sx,sy,sz)).
    Returns a smooth fused mesh object."""
    mb = bpy.data.metaballs.new(name); mb.resolution = resolution; mb.render_resolution = resolution
    ob = bpy.data.objects.new(name, mb); bpy.context.collection.objects.link(ob)
    for p in parts:
        if p[0] == 'ball':
            e = mb.elements.new(type='BALL'); e.co = p[1]; e.radius = p[2]
        elif p[0] == 'ell':
            e = mb.elements.new(type='ELLIPSOID'); e.co = p[1]; e.radius = 1.0
            e.size_x, e.size_y, e.size_z = p[2]
        else:
            a, b, r = Vector(p[1]), Vector(p[2]), p[3]
            e = mb.elements.new(type='CAPSULE'); e.co = (a + b) / 2; e.radius = r
            d = b - a; e.size_x = d.length / 2
            e.rotation = Vector((1, 0, 0)).rotation_difference(d.normalized())
        if len(p) > 4 and p[0] == 'cap': e.stiffness = p[4]
    bpy.context.view_layer.update()
    for o in bpy.context.view_layer.objects: o.select_set(False)
    ob.select_set(True); bpy.context.view_layer.objects.active = ob
    bpy.ops.object.convert(target='MESH')
    o = bpy.context.object; o.name = name
    for poly in o.data.polygons: poly.use_smooth = True
    if m: o.data.materials.append(m)
    if parent: o.parent = parent
    return o

def shell(body, name, select, offset, thickness, m, trim_m=None, trim_r=0.006, parent=None, smooth_iters=2):
    """Armor plate: the faces of `body` chosen by select(center, normal) pushed out along their
    normals, given thickness, with an optional gold trim tube along the plate's edge."""
    bm = bmesh.new(); bm.from_mesh(body.data)
    bm.transform(body.matrix_world)
    bm.normal_update()
    keep = [f for f in bm.faces if select(f.calc_center_median(), f.normal)]
    drop = [f for f in bm.faces if f not in set(keep)]
    bmesh.ops.delete(bm, geom=drop, context='FACES')
    loose = [v for v in bm.verts if not v.link_faces]
    bmesh.ops.delete(bm, geom=loose, context='VERTS')
    if not bm.faces:
        bm.free(); return None
    # smooth the jagged selection border a little
    for _ in range(smooth_iters):
        border = [v for v in bm.verts if v.is_boundary]
        bmesh.ops.smooth_vert(bm, verts=border, factor=0.5, use_axis_x=True, use_axis_y=True, use_axis_z=True)
    bm.normal_update()
    for v in bm.verts: v.co += v.normal * offset
    me = bpy.data.meshes.new(name); bm.to_mesh(me)
    # trim: walk boundary loops
    loops = []
    edges = [e for e in bm.edges if e.is_boundary]
    used = set()
    for e0 in edges:
        if e0.index in used: continue
        loop = [e0.verts[0], e0.verts[1]]; used.add(e0.index)
        while True:
            v = loop[-1]; nxt = None
            for e in v.link_edges:
                if e.is_boundary and e.index not in used:
                    nxt = e; break
            if not nxt: break
            used.add(nxt.index); w = nxt.other_vert(v)
            if w == loop[0]: break
            loop.append(w)
        if len(loop) > 6: loops.append([v.co + v.normal * (thickness * 0.7) for v in loop])
    bm.free()
    o = bpy.data.objects.new(name, me); bpy.context.collection.objects.link(o)
    for p in o.data.polygons: p.use_smooth = True
    so = o.modifiers.new('sol', 'SOLIDIFY'); so.thickness = thickness; so.offset = 1.0; so.use_even_offset = False
    sub = o.modifiers.new('sub', 'SUBSURF'); sub.levels = 1; sub.render_levels = 2
    o.data.materials.append(m)
    if trim_m:
        for i, pts in enumerate(loops):
            cu = bpy.data.curves.new(name + '_trim', 'CURVE'); cu.dimensions = '3D'; cu.bevel_depth = trim_r; cu.bevel_resolution = 2
            sp = cu.splines.new('POLY'); sp.points.add(len(pts) - 1)
            for p, c in zip(sp.points, pts): p.co = (c.x, c.y, c.z, 1)
            sp.use_cyclic_u = True
            t = bpy.data.objects.new(name + '_trim', cu); bpy.context.collection.objects.link(t)
            t.data.materials.append(trim_m)
            # trims sit at the plate's outer surface
            t.data.offset = 0
    return o

def orient(o, forward, normal):
    """Rotate o so its local X points along `forward` and local Z along `normal`."""
    f = Vector(forward).normalized(); n = Vector(normal)
    n = (n - f * n.dot(f)).normalized(); y = n.cross(f)
    M = Matrix((f, y, n)).transposed()
    o.rotation_euler = M.to_euler()
    return o

def blade(name, outline, thick, m, loc, forward, normal, parent=None):
    o = flat_shape(name, outline, thick, m=m, loc=loc, sub=1)
    orient(o, forward, normal)
    if parent: o.parent = parent
    return o
