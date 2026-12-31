# Little pictures for the gun button and the Nyx button: Resources/Realm/FightIcons.png, 4 x 2 cells of 128 px.
# Top row: arm cannon, Spark Pistol, Comet Rifle, Grey blaster. Bottom row: Grey rifle, ammo cell, Nyx, shield.
# Usage: python3 icons_guns.py <Assets/FlexNyx>
import sys, os, math, tempfile
import bpy, numpy as np, cv2
from mathutils import Vector
A = sys.argv[1]; G = A + '/Art/Environments/Guns/'; tmp = tempfile.mkdtemp()
def shot(path, name, view, up=(0, 0, 1), only=None, tilt=0, zoom=1.0, mats=None):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=path, use_anim=False); S = bpy.context.scene; pts = []
    for o in list(S.objects):
        if o.type != 'MESH': continue
        if only:
            ids = {g.index for g in o.vertex_groups if g.name in only}; import bmesh
            bm = bmesh.new(); bm.from_mesh(o.data); d = bm.verts.layers.deform.active; bmesh.ops.delete(bm, geom=[v for v in bm.verts if sum(w for g, w in v[d].items() if g in ids) < .5], context='VERTS'); bm.to_mesh(o.data)
        pts += [o.matrix_world @ v.co for v in o.data.vertices]
        import json
        tab = {m['name']: m for m in json.load(open(os.path.join(os.path.dirname(path), mats or 'EnvMaterials.json')))['materials']}
        for m in o.data.materials:
            e = tab.get(m.name.split('.')[0]); b = m.node_tree.nodes.get('Principled BSDF') if m.use_nodes else None
            if e and b: lin = lambda c: [v ** 2.2 for v in c] + [1]; b.inputs['Base Color'].default_value = lin(e['color']); b.inputs['Metallic'].default_value = min(.5, e['metallic']); b.inputs['Emission Color'].default_value = lin(e['emission']); b.inputs['Emission Strength'].default_value = min(1, e['emissionStrength']); b.inputs['Alpha'].default_value = max(e['alpha'], .35)
    v = Vector(view).normalized(); q = v.to_track_quat('Z', 'Y'); q = q @ __import__('mathutils').Quaternion((0, 0, 1), math.radians(tilt)); m = q.to_matrix(); r, u = m @ Vector((1, 0, 0)), m @ Vector((0, 1, 0))
    xs = [p.dot(r) for p in pts]; ys = [p.dot(u) for p in pts]; c = r * (max(xs) + min(xs)) / 2 + u * (max(ys) + min(ys)) / 2; cam = bpy.data.cameras.new('c'); cam.type = 'ORTHO'; cam.ortho_scale = max(max(xs) - min(xs), max(ys) - min(ys)) * 1.08 / zoom; o = bpy.data.objects.new('c', cam); S.collection.objects.link(o); S.camera = o; o.location = c + v * 20; o.rotation_euler = q.to_euler()
    for e, d in ((3.0, (.5, .6, 1)), (1.2, (-1, .2, .3))): l = bpy.data.lights.new('s', 'SUN'); l.energy = e; lo = bpy.data.objects.new('s', l); S.collection.objects.link(lo); lo.rotation_euler = (m @ Vector(d)).to_track_quat('Z', 'Y').to_euler()
    w = bpy.data.worlds.new('w'); S.world = w; w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value = (.8, .9, 1, 1); w.node_tree.nodes['Background'].inputs[1].default_value = .7
    S.render.engine = 'CYCLES'; S.cycles.samples = 24; S.render.film_transparent = True; S.render.resolution_x = S.render.resolution_y = 112; S.view_settings.view_transform = 'Standard'; S.render.filepath = tmp + '/' + name + '.png'; bpy.ops.render.render(write_still=True)
    im = cv2.imread(tmp + '/' + name + '.png', cv2.IMREAD_UNCHANGED); out = np.zeros((128, 128, 4), np.uint8); out[8:120, 8:120] = im
    a = out[..., 3]; rim = cv2.dilate(a, cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (7, 7))); k = a[..., None] / 255.; out[..., :3] = (out[..., :3] * k + np.array([30, 16, 10]) * (1 - k)).astype(np.uint8); out[..., 3] = np.maximum(a, (rim * .85).astype(np.uint8)); return out      # a dark outline
side = (-1, -.25, .25)
# Cell 1 is the new Flex's arm (Design J), made with icon_flex_j_arm.py and put in by hand on Dec 31, 2026 (P: change the green gun icon): keep it if you run this again.
cells = [cv2.imread(A + '/Resources/Realm/FightIcons.png', cv2.IMREAD_UNCHANGED)[:128, :128], shot(G + 'SparkPistol.fbx', 'spark', side, tilt=20), shot(G + 'CometRifle.fbx', 'comet', side, tilt=32), shot(G + 'GreyBlaster.fbx', 'gb', side, tilt=20),
         shot(G + 'GreyRifle.fbx', 'gr', side, tilt=32), None, shot(A + '/Art/Characters/Nyx.fbx', 'nyx', (.75, -.75, .55), mats='CharacterMaterials.json', zoom=1.0), shot(G + 'GreyShield.fbx', 'sh', (.4, -1, .1))]
# the ammo cell is drawn: two dark caps and a bright middle
c = np.zeros((128, 128, 4), np.uint8); cv2.rectangle(c, (38, 14), (90, 114), (30, 16, 10, 255), -1, cv2.LINE_AA); cv2.rectangle(c, (44, 20), (84, 36), (120, 100, 90, 255), -1); cv2.rectangle(c, (44, 92), (84, 108), (120, 100, 90, 255), -1); cv2.rectangle(c, (47, 38), (81, 90), (255, 230, 56, 255), -1); cv2.rectangle(c, (52, 42), (59, 86), (255, 250, 190, 255), -1); cells[5] = c
cv2.imwrite(A + '/Resources/Realm/FightIcons.png', np.vstack([np.hstack(cells[:4]), np.hstack(cells[4:])]))
