# Jungle Canopy (side-scroll): monkeys, coconuts, swinging vines, fruit, parrots, a snake that looks like a vine, the waterfall's
# rocks and the rope bridge. Blender +Y faces the camera, sizes in "about 1 across". Usage: python3 props_jungle.py <out>
import sys, os, math, random, json
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
from kit import reset
import props_earth as E
P = {'fur': '#7a4a26', 'furlt': '#a86d3c', 'furdk': '#4a2a14', 'face': '#f0c896', 'eyew': '#ffffff', 'pupil': '#1a0d06', 'mouth': '#7a2a26', 'coco': '#6a4526', 'cocolt': '#8d6238', 'cocodk': '#3c2412',
     'ban': '#ffd83a', 'bandk': '#8a6a1a', 'vine': '#3f8f2e', 'vinelt': '#7ccb3e', 'vinedk': '#245c1c', 'flower': '#ff5f8f', 'flowerc': '#ffe06a', 'mango': '#ff8a2a', 'mangolt': '#ffc04a', 'mangord': '#f0483a',
     'parr': '#e8332e', 'parb': '#2a78e8', 'pary': '#ffd23a', 'parg': '#35b04a', 'beak': '#2c2a2e', 'sn': '#5fae32', 'snb': '#d8e86a', 'snd': '#2f6a1e', 'tong': '#e83a5a', 'rock': '#6b7a6e', 'rocklt': '#93a591', 'moss': '#5f9e3a',
     'plank': '#a8743c', 'plank2': '#8a5a2c', 'rope': '#d8b878', 'post': '#6a4322', 'trunk': '#7d6a4a', 'trunklt': '#a08c62', 'leaf': '#4fae3a', 'leaflt': '#8ed84a', 'leafdk': '#2c7a2c'}
E.P.update(P); M, blob, cyl, box, R, tor = E.M, E.blob, E.cyl, E.boxm, E.R, E.torus_m
def eye(x, y, z, r, pr=.5): blob('ew', (x, y, z), (r, r * .5, r), M('eyew', rough=.3), 1, 0, 2); blob('pp', (x * .9, y + r * .42, z), (r * pr, r * .2, r * pr), M('pupil', rough=.1), 1, 0, 2); blob('gl', (x * .9 + r * .2, y + r * .6, z + r * .22), (r * .16, r * .05, r * .16), M('eyew', rough=.1, emit=P['eyew'], emit_str=.6), 1, 0, 1)
def monkey(face='grin'):
    F, L, D = M('fur', rough=.95), M('furlt', rough=.95), M('furdk', rough=.95)
    blob('body', (0, 0, 0), (.30, .26, .36), F, 2, .06, 3); blob('belly', (0, .13, -.03), (.20, .17, .25), L, 3, .04, 2); blob('head', (0, .06, .50), (.30, .27, .27), F, 4, .05, 3); blob('mask', (0, .22, .46), (.22, .13, .19), M('face', rough=.9), 5, .02, 3); blob('tuft', (0, .02, .78), (.08, .07, .11), D, 6, .3, 1)
    for s in (-1, 1):
        blob('ear', (s * .31, .03, .52), (.11, .06, .12), L, 7, .02, 2); blob('eari', (s * .32, .07, .52), (.07, .03, .08), M('face', rough=.9), 7, 0, 2); eye(s * .10, .315, .54, .085 if face == 'grin' else .115, .5 if face == 'grin' else .28)
        blob('foot', (s * .17, .16, -.36), (.10, .15, .07), D, 8, .03, 2); blob('leg', (s * .19, .05, -.24), (.13, .15, .15), F, 9, .04, 2)
        if face == 'grin': cyl('arm', (s * .25, .06, .20), .065, .055, .36, F, 7, rot=R(s * 148, 'Y')); blob('hand', (s * .46, .08, -.12), (.075, .07, .08), D, 9, .03, 2)
        else: cyl('arm', (s * .26, .11, .18), .065, .055, .34, F, 7, rot=R(s * 12, 'Y')); blob('hand', (s * .27, .16, .50), (.085, .06, .11), D, 9, .03, 2)      # hands on his cheeks
    if face == 'grin': blob('mouth', (0, .345, .40), (.10, .02, .035), M('mouth'), 1, 0, 2)
    else: blob('mouth', (0, .345, .38), (.055, .03, .085), M('mouth'), 1, 0, 2)
    for k in range(7): a = k / 6 * 3.6; blob('tail', (-.28 - math.sin(a) * .16 - k * .03, -.12, -.28 + k * .10 - (1 - math.cos(a)) * .03), (.05, .05, .07), D, 3, .02, 1)
def coconut(): blob('nut', (0, 0, 0), (.5, .5, .5), M('coco', rough=1), 1, .06, 3); [blob('hair', (math.cos(k * 1.9) * .4, math.sin(k * 1.9) * .4, .3 * math.sin(k * 2.7)), (.16, .16, .06), M('cocolt' if k % 2 else 'cocodk', rough=1), k, .3, 1) for k in range(9)]; [blob('e', (x, .46, z), (.075, .05, .075), M('cocodk'), 1, 0, 1) for x, z in ((-.13, .10), (.13, .10), (0, -.10))]
def banana(): [blob('b', (math.sin(a) * .42 - .3, 0, math.cos(a) * .42), (.13 - abs(k - 3) * .012, .13 - abs(k - 3) * .012, .12), M('ban', rough=.5), 1, .02, 2) for k in range(7) for a in [.35 + k * .4]]; blob('t', (-.15, 0, .47), (.05, .05, .08), M('bandk'), 1, 0, 1); blob('t2', (-.12, 0, -.43), (.05, .05, .05), M('bandk'), 1, 0, 1)
def vineclump():
    rnd = random.Random(4); blob('core', (0, 0, 0), (.42, .36, .40), M('vinedk', rough=.9), 1, .1, 2)
    for k in range(20): a, h = k * 2.4, rnd.uniform(-.36, .36); r = math.sqrt(max(0, .2 - h * h)); blob('lf', (math.cos(a) * r, math.sin(a) * r * .8, h), (.20, .07, .13), M(('vine', 'vinelt')[k % 3 == 0], rough=.8), k, .12, 1)
    for k, (x, z) in enumerate(((.2, .2), (-.25, -.05), (.1, -.27))): [blob('pt', (x + math.cos(a) * .08, .34, z + math.sin(a) * .08), (.055, .025, .055), M('flower', rough=.6), k, 0, 1) for a in (0, 1.26, 2.5, 3.77, 5.03)]; blob('pc', (x, .37, z), (.04, .025, .04), M('flowerc', emit=P['flowerc'], emit_str=.6), 1, 0, 1)
def vinerope(): [cyl('r', (.018 * (-1) ** k, 0, k / 10), .05, .05, .115, M('vine' if k % 2 else 'vinedk', rough=.9), 6) for k in range(10)]; [blob('l', (.10 * (-1) ** k, .03, .12 + k * .2), (.10, .03, .05), M('vinelt', rough=.8), k, .1, 1) for k in range(5)]
def fruit(): blob('f', (0, 0, 0), (.44, .40, .48), M('mango', rough=.35), 1, .03, 3); blob('f2', (.13, .06, .12), (.31, .33, .32), M('mangolt', rough=.35), 2, .03, 3); blob('f3', (-.14, .05, -.14), (.30, .33, .31), M('mangord', rough=.35), 3, .03, 3); cyl('s', (0, 0, .44), .04, .03, .22, M('post'), 6); [blob('l', (s * .20, 0, .56), (.20, .06, .08), M('leaflt', rough=.7), 1, .05, 1) for s in (-1, 1)]
def parrot():
    blob('b', (0, 0, 0), (.44, .24, .25), M('parr', rough=.7), 1, .03, 3); blob('h', (-.36, 0, .16), (.21, .19, .20), M('parr', rough=.7), 2, .02, 3); blob('w', (-.40, .14, .17), (.11, .06, .10), M('eyew', rough=.7), 2, 0, 2); eye(-.42, .19, .19, .05); blob('bk', (-.56, 0, .12), (.12, .09, .10), M('beak', rough=.3), 1, 0, 2); cyl('bk2', (-.64, 0, .04), .055, .0, .12, M('beak', rough=.3), 6, rot=R(180, 'X'))
    for k, c in enumerate(('parr', 'parb', 'pary')): box('t', (.56 + k * .05, (k - 1) * .06, -.05 - k * .02), (.5, .07, .04), M(c, rough=.7), rot=R(10 + 4 * k, 'Y'))
def parrotwing(): blob('w', (.0, .0, .22), (.20, .05, .26), M('parr', rough=.7), 1, .03, 2); [box('f', (.06 + k * .055, 0, .42 + (2 - abs(k - 1)) * .05), (.075, .04, .34), M(('pary', 'pary', 'parb', 'parb')[k], rough=.7), rot=R(6 + k * 9, 'Y')) for k in range(4)]
def snakehead(): blob('h', (0, .04, -.05), (.30, .30, .25), M('sn', rough=.4), 1, .02, 3); blob('j', (0, .16, -.14), (.24, .22, .10), M('snb', rough=.5), 2, .02, 2); [eye(s * .15, .22, .08, .10, .45) for s in (-1, 1)]; [blob('br', (s * .15, .20, .17), (.12, .08, .035), M('snd'), 1, 0, 1) for s in (-1, 1)]; box('t', (0, .42, -.12), (.05, .26, .02), M('tong')); [box('t2', (s * .04, .58, -.12), (.03, .12, .02), M('tong'), rot=R(s * -24, 'Z')) for s in (-1, 1)]
def snakebody(): [blob('s', (.03 * (-1) ** k, 0, (k + .5) / 10), (.10, .10, .075), M('sn' if k % 3 else 'snd', rough=.4), k, .02, 2) for k in range(10)]; [blob('sb', (.03 * (-1) ** k, .05, (k + .5) / 10), (.06, .06, .05), M('snb', rough=.5), k, 0, 1) for k in range(10)]
def bigrock(): blob('r', (0, 0, .5), (.55, .5, .55), M('rock', rough=.95), 11, .22, 2, False); blob('r2', (.18, .2, .72), (.30, .28, .28), M('rocklt', rough=.95), 5, .22, 1, False); blob('m', (-.05, .1, .98), (.42, .36, .10), M('moss', rough=1), 4, .2, 2); [blob('m2', (x, .42, z), (.12, .06, .14), M('moss', rough=1), 3, .2, 1) for x, z in ((-.3, .55), (.28, .35))]
def plank(): box('p', (0, 0, 0), (.92, 1.5, .16), M('plank', rough=.9)); box('p2', (0, .02, .085), (.80, 1.4, .02), M('plank2', rough=.9)); [cyl('k', (0, y, .12), .07, .07, .09, M('rope', rough=1), 7) for y in (-.6, .6)]
def bridgepost(): cyl('p', (0, 0, 0), .13, .11, 1.0, M('post', rough=.95), 8, seed=3, rough=.02); [tor('r', (0, 0, z), .13, .035, M('rope', rough=1), 14, 6) for z in (.78, .84, .90)]; blob('c', (0, 0, 1.02), (.15, .15, .06), M('plank2'), 2, .05, 2)
def jtrunk(): cyl('t', (0, 0, 0), .5, .5, 1.0, M('trunk', rough=.95), 9, seed=4, rough=.06); [tor('b', (0, 0, z), .49, .035, M('trunklt', rough=1), 12, 5, rot=R(8 * (-1) ** i, 'X')) for i, z in enumerate((.12, .34, .55, .78, .93))]
def jcrown():
    rnd = random.Random(8); blob('c', (0, 0, 0), (.42, .42, .40), M('leafdk', rough=.9), 1, .15, 2)
    for k in range(22):
        a, h = k * 2.4, 1 - 2 * (k + .5) / 22; r = math.sqrt(1 - h * h); blob('l', (math.cos(a) * r * .34, math.sin(a) * r * .34, h * .33), (.21, .19, .10), M(('leaf', 'leaflt', 'leaf', 'leafdk')[k % 4], rough=.85), k, .18, 1)
def bigleaf(): [blob('l', (math.sin(a) * .34, 0, .42 + math.cos(a) * .30), (.34 - abs(k - 2) * .05, .05, .12), M('leaflt' if k % 2 else 'leaf', rough=.7), k, .06, 2) for k in range(5) for a in [(k - 2) * .55]]; cyl('s', (0, 0, 0), .03, .02, .5, M('vinedk'), 6)
PROPS = {'Monkey': monkey, 'MonkeyShock': lambda: monkey('shock'), 'Coconut': coconut, 'Banana': banana, 'VineClump': vineclump, 'VineRope': vinerope, 'Fruit': fruit, 'Parrot': parrot, 'ParrotWing': parrotwing, 'SnakeHead': snakehead, 'SnakeBody': snakebody,
         'FallRock': bigrock, 'Plank': plank, 'BridgePost': bridgepost, 'JungleTrunk': jtrunk, 'JungleCrown': jcrown, 'BigLeaf': bigleaf}
def export_all(props, out):
    os.makedirs(out, exist_ok=True); table, report = {}, {}
    srgb = lambda c: [round((12.92 * v if v <= 0.0031308 else 1.055 * v ** (1 / 2.4) - 0.055), 4) for v in c[:3]]
    for name, build in props.items():
        reset(); E.MATS.clear(); build(); report[name] = E.join_export(name, out)
        for m in bpy.data.materials:
            if not m.name.startswith('Env_') or m.name in table: continue
            b = m.node_tree.nodes['Principled BSDF']; g = lambda k: b.inputs[k].default_value
            table[m.name] = {'name': m.name, 'color': srgb(g('Base Color')), 'metallic': round(g('Metallic'), 3), 'smoothness': round(min(0.95, (1 - g('Roughness')) * 0.6), 3), 'emission': srgb(g('Emission Color')), 'emissionStrength': round(g('Emission Strength'), 3), 'alpha': round(g('Alpha'), 3)}
    json.dump({'materials': list(table.values())}, open(os.path.join(out, 'EnvMaterials.json'), 'w'), indent=1); print('PROPS', json.dumps(report))
if __name__ == '__main__': export_all(PROPS, sys.argv[-1])
