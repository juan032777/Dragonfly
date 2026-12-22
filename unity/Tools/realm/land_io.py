import json, os, numpy as np
HERE = os.path.dirname(os.path.abspath(__file__)); SRC = os.path.join(HERE, '../art/concepts/open-world'); WORK = os.environ.get('REALM_WORK', '/tmp/realm'); OUT = os.path.join(HERE, '../../Assets/FlexNyx/Resources/Realm')
N, SPAN = 1025, 1430.0; G = SPAN / (N - 1); HALF = SPAN / 2
H = np.load(WORK + '/height.npy').astype(float); PD = np.load(WORK + '/pathdist.npy'); PATHS = json.load(open(WORK + '/paths.json'))
ij = lambda x, z: (int(round((z + HALF) / G)), int(round((x + HALF) / G)))
def at(h, x, z):
    u, v = (np.asarray(x) + HALF) / G, (np.asarray(z) + HALF) / G; i = np.clip(np.floor(u).astype(int), 0, N - 2); j = np.clip(np.floor(v).astype(int), 0, N - 2); a, b = u - i, v - j
    return (h[j, i] * (1 - a) + h[j, i + 1] * a) * (1 - b) + (h[j + 1, i] * (1 - a) + h[j + 1, i + 1] * a) * b
