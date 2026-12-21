# Rigging toolkit: bake a built character into ONE skinned mesh on an armature, add actions, export FBX.
import bpy, bmesh, math
from mathutils import Vector, Matrix, Euler

def all_objects_under(root):
    out = []
    def walk(o):
        out.append(o)
        for c in o.children: walk(c)
    walk(root)
    return out

def bake_to_meshes(root):
    """Apply every modifier and turn curves into meshes; delete hidden helper objects (boolean cutters)."""
    objs = all_objects_under(root)
    # keep world transforms, drop the group parenting
    for o in objs:
        if o is root: continue
        mw = o.matrix_world.copy(); o.parent = None; o.matrix_world = mw
    dg = bpy.context.evaluated_depsgraph_get()
    meshes = []
    cutters = [o for o in objs if o.hide_render]
    for o in objs:
        if o is root or o.hide_render or o.type not in ('MESH', 'CURVE'): continue
        ev = o.evaluated_get(dg)
        me = bpy.data.meshes.new_from_object(ev, preserve_all_data_layers=False, depsgraph=dg)
        if len(me.polygons) == 0: continue
        # empty slots come from boolean cutters: give those faces the part's own first material
        first = next((m for m in me.materials if m), None)
        for i, m in enumerate(me.materials):
            if m is None and first: me.materials[i] = first
        n = bpy.data.objects.new(o.name, me); bpy.context.collection.objects.link(n)
        n.matrix_world = o.matrix_world.copy()
        if o.type == 'CURVE' and not me.materials and o.data.materials:
            for m in o.data.materials: me.materials.append(m)
        meshes.append(n)
    for o in objs:
        bpy.data.objects.remove(o, do_unlink=True)
    return meshes

def tri_count(objs):
    return sum(sum(len(p.vertices) - 2 for p in o.data.polygons) for o in objs)

def decimate(objs, target):
    """Bring the total triangle count down to about `target` by collapsing the heaviest parts."""
    total = tri_count(objs)
    if total <= target: return total
    ratio = target / total
    dg = bpy.context.evaluated_depsgraph_get()
    for o in objs:
        t = sum(len(p.vertices) - 2 for p in o.data.polygons)
        if t < 300: continue
        mod = o.modifiers.new('dec', 'DECIMATE'); mod.ratio = max(0.08, ratio * (1.0 if t < 5000 else 0.9))
        bpy.context.view_layer.update()
        ev = o.evaluated_get(bpy.context.evaluated_depsgraph_get())
        me = bpy.data.meshes.new_from_object(ev); old = o.data
        o.modifiers.clear(); o.data = me; bpy.data.meshes.remove(old)
    return tri_count(objs)

def make_armature(name, bones):
    """bones: list of (name, head, tail, parent or None)."""
    ad = bpy.data.armatures.new(name); arm = bpy.data.objects.new(name, ad); bpy.context.collection.objects.link(arm)
    bpy.context.view_layer.update()
    for o in bpy.context.view_layer.objects:
        if o: o.select_set(False)
    bpy.context.view_layer.objects.active = arm; arm.select_set(True)
    bpy.ops.object.mode_set(mode='EDIT')
    eb = {}
    for n, h, t, p in bones:
        b = ad.edit_bones.new(n); b.head = h; b.tail = t
        if p: b.parent = eb[p]; b.use_connect = False
        eb[n] = b
    bpy.ops.object.mode_set(mode='OBJECT')
    return arm

def _seg_dist(p, a, b):
    ab = b - a; t = max(0.0, min(1.0, (p - a).dot(ab) / max(1e-9, ab.dot(ab))))
    return (p - (a + ab * t)).length

def skin(obj, arm, rigid=None, candidates=None, falloff=4.0, top=2):
    """Vertex weights. rigid = bone name -> weight 1 on that bone.
    Otherwise weights by inverse distance to the nearest bone segments; candidates(pos) can limit which bones."""
    bones = {b.name: (arm.matrix_world @ b.head_local, arm.matrix_world @ b.tail_local) for b in arm.data.bones}
    groups = {n: obj.vertex_groups.get(n) or obj.vertex_groups.new(name=n) for n in bones}
    mw = obj.matrix_world
    for v in obj.data.vertices:
        if rigid:
            groups[rigid].add([v.index], 1.0, 'REPLACE'); continue
        p = mw @ v.co
        names = candidates(p) if candidates else list(bones)
        ds = sorted(((max(1e-4, _seg_dist(p, *bones[n])), n) for n in names))[:top]
        ws = [(1.0 / d ** falloff, n) for d, n in ds]; s = sum(w for w, _ in ws)
        for w, n in ws:
            if w / s > 0.02: groups[n].add([v.index], w / s, 'REPLACE')

def join(objs, name):
    for o in bpy.context.view_layer.objects: o.select_set(False)
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.object.join()
    o = bpy.context.object; o.name = name; o.data.name = name
    return o

def bind(mesh, arm):
    mesh.parent = arm
    m = mesh.modifiers.new('Armature', 'ARMATURE'); m.object = arm

def action(arm, name, frames, keys, loop=True):
    """keys: {frame: {bone: (rx, ry, rz) degrees in the bone's local space, or ('loc', x, y, z)}}"""
    if not arm.animation_data: arm.animation_data_create()
    act = bpy.data.actions.new(name); act.use_fake_user = True
    arm.animation_data.action = act
    for pb in arm.pose.bones:
        pb.rotation_mode = 'XYZ'
    used = set()
    for f, pose in sorted(keys.items()):
        for pb in arm.pose.bones:
            pb.rotation_euler = (0, 0, 0); pb.location = (0, 0, 0)
        for bn, val in pose.items():
            pb = arm.pose.bones[bn]
            if val[0] == 'loc': pb.location = val[1:]
            elif val[0] == 'w':  # rotation given about armature axes (X, then Y, then Z), in degrees
                R = (Matrix.Rotation(math.radians(val[3]), 3, 'Z') @ Matrix.Rotation(math.radians(val[2]), 3, 'Y')
                     @ Matrix.Rotation(math.radians(val[1]), 3, 'X'))
                rest = pb.bone.matrix_local.to_3x3()
                pb.rotation_euler = (rest.inverted() @ R @ rest).to_euler('XYZ')
            else: pb.rotation_euler = [math.radians(a) for a in val]
        for bn in [b.name for b in arm.pose.bones]:
            pb = arm.pose.bones[bn]
            pb.keyframe_insert('rotation_euler', frame=f); pb.keyframe_insert('location', frame=f)
    act.frame_range = (0, frames)
    # put the action on its own NLA track so the FBX exporter writes every clip
    tr = arm.animation_data.nla_tracks.new(); tr.name = name
    tr.strips.new(name, 0, act)
    arm.animation_data.action = None
    for pb in arm.pose.bones:
        pb.rotation_euler = (0, 0, 0); pb.location = (0, 0, 0)
    return act

def export_fbx(path, arm, mesh):
    for o in bpy.context.view_layer.objects: o.select_set(False)
    arm.select_set(True); mesh.select_set(True); bpy.context.view_layer.objects.active = arm
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, object_types={'ARMATURE', 'MESH'},
                             add_leaf_bones=False, bake_anim=True, bake_anim_use_all_actions=False,
                             bake_anim_use_nla_strips=True, bake_anim_use_all_bones=True, bake_anim_force_startend_keying=True,
                             bake_anim_simplify_factor=0.0, apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y',
                             mesh_smooth_type='FACE', use_mesh_modifiers=True, path_mode='STRIP')
