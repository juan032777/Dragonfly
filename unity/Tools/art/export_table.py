# The colour table for CharacterMaterials.json (same as in export_chars.py, importable).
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
