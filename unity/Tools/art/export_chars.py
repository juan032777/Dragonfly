# Build both rigged characters, write FBX files and a material table into the Unity project.
import sys, os, json; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from rig_common import *; from kit import reset
import rig_flex, rig_flex_d, rig_flex_e, rig_nyx_d

def nyx_d(tri_target=0): arm, mesh = rig_nyx_d.build(); return arm, mesh, 0           # Nyx is Design D too

def flex_e(tri_target=0): arm, mesh = rig_flex_e.build(); return arm, mesh, 0        # Flex is Design E now: two real hands (rig_flex_e.py; rig_flex.py keeps the skeleton's clips)

def srgb(c):
    return [round((12.92 * v if v <= 0.0031308 else 1.055 * v ** (1 / 2.4) - 0.055), 4) for v in c[:3]]

def material_table(mesh):
    out = []
    for m in mesh.data.materials:
        b = m and m.use_nodes and m.node_tree.nodes.get('Principled BSDF')
        if not b: continue
        g = lambda k: b.inputs[k].default_value
        out.append({'name': m.name, 'color': srgb(g('Base Color')), 'metallic': round(g('Metallic'), 3),
                    'smoothness': round(min(0.95, (1 - g('Roughness')) * 0.85 + g('Coat Weight') * 0.15), 3),
                    'emission': srgb(g('Emission Color')), 'emissionStrength': round(g('Emission Strength'), 3),
                    'alpha': round(min(g('Alpha'), 1 - 0.5 * g('Transmission Weight')), 3)})
    return out

out = sys.argv[-1]
only = set(os.environ.get('ONLY', '').split(',')) - {''}   # e.g. ONLY=Flex_HD,Nyx_HD
table = []
# Gameplay models plus close-up (HD) models for cutscenes: same rig, clips and materials, more triangles.
seen = set()
for name, who, build, anim, tris in (('Flex', 'Flex', flex_e, rig_flex_e.flex_e_actions, 38000),
                                     ('Flex_HD', 'Flex', flex_e, rig_flex_e.flex_e_actions, 120000),
                                     ('Nyx', 'Nyx', nyx_d, rig_nyx_d.nyx_d_actions, 40000),
                                     ('Nyx_HD', 'Nyx', nyx_d, rig_nyx_d.nyx_d_actions, 90000)):
    if only and name not in only: continue
    reset()
    for a in list(bpy.data.actions): bpy.data.actions.remove(a)
    arm, mesh, _ = build(tri_target=tris); anim(arm)
    for m in [m for m in mesh.data.materials if m]:
        m.name = who + '_' + m.name.split('.')[0].replace(who + '_', '')  # unique per character, stable across runs
    export_fbx(os.path.join(out, name + '.fbx'), arm, mesh)
    for e in material_table(mesh):
        if e['name'] not in seen: seen.add(e['name']); table.append(e)
    print('EXPORTED', name, tri_count([mesh]), [m.name for m in mesh.data.materials])
# Colours of the characters just made replace their old ones; everybody else's (the Greys', say) stay.
path = os.path.join(out, 'CharacterMaterials.json'); old = json.load(open(path))['materials'] if os.path.exists(path) else []; who = {e['name'].split('_')[0] for e in table}
with open(path, 'w') as f:
    json.dump({'materials': table + [e for e in old if e['name'].split('_')[0] not in who]}, f, indent=1)
