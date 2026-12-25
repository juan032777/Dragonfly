# Glowshroom Caves as one continuous level. Units are the game's own (30 = 1 m), h is up. Writes level.json, used by the game and by the art.
import json
L = dict(solids=[], ledges=[], glow=[], crumble=[], caps=[], spiders=[], bats=[], tites=[], conch=[], water=[], spikes=[], moss=[], gravel=[], lamps=[], moths=[], carv=[], notes=[], fakes=[], movers=[], deco=[], chest=[])
S = lambda x0, x1, h0, h1, **k: L['solids'].append(dict(x0=x0, x1=x1, h0=h0, h1=h1, **k))
ledge = lambda x, w, h: L['ledges'].append([x, w, h])
def moths(*p): L['moths'] += [list(q) for q in p]
def row(x0, x1, h, n): moths(*[(round(x0 + (x1 - x0) * i / (n - 1)), h) for i in range(n)])
def arc(x0, h0, x1, h1, up, n=4): 
    top = max(h0, h1) + up; a, b = (top - h0) ** .5, (top - h1) ** .5; moths(*[(round(x0 + (x1 - x0) * t), round(top - ((a + b) * t - a) ** 2)) for t in [.2 + .6 * i / (n - 1) for i in range(n)]])
cap = lambda x, h, grp=None, dur=8, k=1, **o: L['caps'].append(dict(x=x, h=h, kind='glow', grp=grp, dur=dur, k=k, **o))
boing = lambda x, h, v=860, k=1, **o: L['caps'].append(dict(x=x, h=h, kind='bounce', v=v, k=k, **o))
spider = lambda x, h, r=60, **o: L['spiders'].append(dict(x=x, h=h, r=r, **o))
bat = lambda x, h, grp, **o: L['bats'].append(dict(x=x, h=h, grp=grp, **o))
tite = lambda x, top, floor, **o: L['tites'].append(dict(x=x, top=top, floor=floor, **o))
note = lambda x0, x1, who, t: L['notes'].append(dict(x0=x0, x1=x1, who=who, t=t))
ROOF = 900      # how thick rock is drawn above and below
def floor(x0, x1, h, d=420): S(x0, x1, h - d, h)
def roof(x0, x1, h, d=500): S(x0, x1, h, h + d, roof=1)

# ---------------------------------------------------------------- 1. LEARN
S(-500, 0, -420, 900, wall=1); floor(0, 760, 0); roof(150, 1250, 560)
moths((300, 40), (340, 40), (380, 40)); ledge(400, 110, 80); moths((455, 125))
boing(660, 0, 900, 1.15); arc(660, 90, 830, 170, 110, 4); floor(760, 1290, 150)
spider(1010, 150, 80, slow=1); row(900, 1100, 230, 4)
# first light: a pond, and steps that only exist in the light
L['water'].append([1290, 2060, 80]); floor(1290, 2060, -60); S(1420, 1530, -60, 150); cap(1500, 150, 'a', 9); roof(1250, 2350, 600)
L['glow'] += [[1610, 100, 185, 'a'], [1770, 95, 230, 'a'], [1925, 95, 190, 'a']]; arc(1660, 230, 1815, 275, 40, 3); floor(2060, 2700, 150)
# the boom wakes the bats, and the bats are the bridge
cap(2480, 150, 'b', 10, boom=1); S(2700, 3090, -270, -120); L['spikes'].append([2700, 3090, -120]); roof(2350, 3200, 640)
[bat(x, h, 'b') for x, h in ((2790, 205), (2905, 235), (3015, 215))]; arc(2700, 260, 2905, 330, 30, 3); floor(3090, 3330, 150)
# bounce lights
L['water'].append([3330, 4010, 60]); floor(3330, 4010, -80); roof(3200, 4300, 760)
for i, (x, h) in enumerate(((3425, 110), (3615, 150), (3805, 190))): S(x - 45, x + 45, -80, h); boing(x, h, 830, .95)
arc(3435, 230, 3605, 270, 90, 3); arc(3625, 270, 3795, 310, 90, 3); floor(4010, 4460, 300, 620); arc(3815, 310, 4060, 345, 90, 3)
spider(4200, 300, 90); L['lamps'].append([4100, 300])
# two roads
note(4180, 4420, 'N', 'Two ways! High is harder. I bet the good stuff is up there.')
S(4460, 4640, -360, 180); S(4640, 7760, -360, 60); ledge(4330, 90, 385); S(4500, 7640, 330, 460, mid=1); roof(4300, 7900, 1160)

# ---------------------------------------------------------------- 2a. LOW ROAD (floor 60, roof 330)
row(4500, 4600, 225, 3)
S(4900, 5480, -360, -40, cut=1); L['cuts'] = [[4900, 5480, 60, 0]]
for x in (4985, 5150, 5315): S(x - 38, x + 38, -40, 62); spider(x, 62, 0)
arc(4985, 150, 5150, 150, 60, 3); arc(5150, 150, 5315, 150, 60, 3)
for i, x in enumerate((5600, 5735, 5870, 6005)): tite(x, 330, 60, phase=i % 2)
spider(5800, 60, 120); row(5560, 6040, 100, 6); tite(6190, 330, 60, breaks=1)          # break the floor: carving 1
L['hole'] = dict(x0=6130, x1=6250, h=60)
cap(6470, 60, 'c', 7); [spider(x, 60, 70, dark=1) for x in (6640, 6850, 7060)]; cap(6950, 60, 'd', 7); L['deco'].append(['darklow', 6400, 7300]); row(6560, 7180, 110, 6)
S(7300, 7420, 60, 130); boing(7215, 60, 700, .8); L['carv'].append([6330, -120, 0]); 
# ---------------------------------------------------------------- 2b. HIGH ROAD (over the crystals)
S(4500, 4760, 460, 500); L['spikes'].append([4760, 5420, 460])
for x, h in ((4810, 540), (4970, 600), (5120, 560), (5270, 630)): L['crumble'].append([x, 92, h])
arc(4900, 640, 5010, 690, 30, 3); arc(5210, 670, 5310, 730, 20, 3)
S(5420, 5720, 460, 570); L['conch'].append(dict(x=5650, h=625, ang=52, to=[6300, 640], alt=[5235, 905])); ledge(5150, 170, 880); L['carv'].append([5215, 915, 1]); moths((5560, 760), (5490, 830), (5420, 890)); L['spikes'].append([5720, 6210, 460]); arc(5700, 760, 6250, 700, 150, 5)
S(6210, 6420, 460, 600); spider(6345, 600, 45); L['spikes'].append([6420, 7230, 460])
L['conch'] += [dict(x=6500, h=645, ang=45, to=[6740, 740]), dict(x=6740, h=740, ang=0, spin=1, to=[7010, 650]), dict(x=7010, h=650, ang=50, to=[7300, 610])]
arc(6540, 740, 6720, 800, 20, 3); arc(6780, 790, 6990, 730, 50, 3); arc(7050, 730, 7270, 660, 90, 3); S(7230, 7640, 460, 570); L['moths'] += [[7400, 610], [7450, 610], [7500, 610], [7550, 610]]

# ---------------------------------------------------------------- 3. FLEX AND NYX (floor 60)
S(7760, 9560, -360, 60); L['lamps'].append([7850, 60]); roof(7900, 8060, 520); note(7900, 8100, 'N', 'I can see you through the cracks! Stay in my light.')
L['nyxlight'] = dict(x0=8080, x1=9480, h=470); S(8330, 8420, 60, 120); S(8640, 8740, 60, 150); S(8900, 9010, -360, -100, cut=1); L['cuts'].append([8900, 9010, 60, 0]); S(9180, 9270, 60, 130); row(8180, 9400, 185, 10)
L['lamps'].append([9515, 60]); roof(9560, 10240, 640); L['water'].append([9560, 10200, -40]); S(9560, 10200, -360, -160)      # root swings
L['movers'] += [dict(x0=9650, x1=9830, w=150, h=85, spd=90), dict(x0=10010, x1=9915, w=140, h=115, spd=70)] ; bat(9870, 240, None, awake=1); arc(9760, 180, 9960, 200, 50, 4)
S(10200, 11560, -360, 60); roof(10240, 11600, 560)      # bend the light
cap(10300, 60, 'p', 5, k=1.05); L['puzzle'] = dict(cap=[10300, 60], c1=[10560, 215], c2=[10820, 60], door=[11010, 60]); S(10500, 10620, 175, 215, thin=1); boing(10440, 60, 740, .8)
S(11000, 11050, 60, 560, door=1)
L['chest'].append([10940, 60, 'p']) if False else None
L['deco'].append(['sleepy', 11230, 60]); row(11110, 11180, 105, 3); L['lamps'].append([11460, 60]); cap(11150, 60, 'z', 3, k=.7)

# ---------------------------------------------------------------- 4. SHHH (floor 60)
note(11560, 11800, 'N', '...Flex. Don\'t. Make. A sound.')
S(11560, 13060, -360, 60); roof(11600, 15150, 760); L['echo'] = dict(x0=11640, x1=14560, h=430)
L['moss'] += [[11640, 11860, 60], [11990, 12200, 60], [12390, 12560, 60]]; L['gravel'] += [[11860, 11990, 60], [12200, 12390, 60], [12640, 12990, 60]]
ledge(12235, 120, 170); row(11880, 11970, 190, 3); moths((12260, 215), (12295, 215), (12330, 215)); spider(12080, 60, 60)
ledge(12600, 110, 170); cap(12655, 170, 'e', 6, boom=1); row(12700, 12960, 105, 4)
L['water'].append([13060, 13960, -20]); S(13060, 13960, -360, -160)
for x, h in ((13140, 60), (13310, 95), (13480, 60), (13650, 105), (13820, 75)): S(x - 42, x + 42, -160, h); boing(x, h, 800, .92, loud=1)
arc(13150, 200, 13300, 230, 60, 2); arc(13320, 230, 13470, 200, 60, 2); arc(13490, 200, 13640, 240, 60, 2); arc(13660, 240, 13810, 210, 60, 2)
S(13960, 15150, -360, 60); L['gravel'] += [[14120, 14300, 60], [14420, 14540, 60]]; ledge(13985, 110, 165); ledge(14310, 100, 165); L['chest'].append([14480, 60, 12]); L['moss'].append([14300, 14420, 60])
S(14640, 15040, 60, 300, hollow=[14640, 15040, 60, 205]); ledge(14560, 70, 140); ledge(14590, 60, 220)
L['fakes'] += [[14640, 14690, 60, 205], [14990, 15040, 60, 205]]; L['carv'].append([14840, 110, 2]); row(14720, 14800, 105, 3); row(14880, 14960, 105, 3)

# ---------------------------------------------------------------- 5. THE BIG FINISH
L['lamps'].append([15110, 60]); S(15150, 15900, -360, 60); S(15900, 16100, -360, 1210, wall=1); S(15040, 15060, 60, 61) if False else None
S(14950, 15150, 760, 1700, wall=1); roof(15150, 16900, 1640)
L['tide'] = dict(x0=15150, x1=15900, h=60, top=1240, spd=62, at=15260)
T = [(15640, 130, 150), (15400, 120, 270), (15180, 110, 390)]; [ledge(*t) for t in T]; boing(15235, 390, 900, .9); ledge(15385, 130, 590); L['crumble'] += [[15610, 95, 665], [15770, 100, 745]]; ledge(15560, 110, 850); spider(15615, 850, 40)
ledge(15330, 120, 930); boing(15390, 930, 900, .9); ledge(15560, 120, 1120); moths((15640, 1210), (15700, 1260), (15760, 1290)); arc(15235, 520, 15430, 620, 60, 3); row(15640, 15740, 210, 3); row(15200, 15280, 330, 3) if False else None; arc(15400, 1060, 15580, 1150, 40, 3)
S(16100, 16240, 700, 1210); L['spikes'].append([16240, 16950, 900]); S(16240, 16950, 600, 900)      # everything at once
S(16330, 16420, 900, 1230); spider(16375, 1230, 0); L['crumble'].append([16500, 90, 1290]); tite(16545, 1640, 1290, phase=0); L['conch'].append(dict(x=16690, h=1300, ang=48, to=[16990, 1270])); arc(16730, 1400, 16950, 1330, 60, 4); arc(16440, 1320, 16530, 1370, 40, 2)
S(16950, 18560, 600, 1230); roof(16900, 18700, 1700); L['lamps'].append([17060, 1230]); row(17180, 17300, 1275, 4); L['deco'].append(['fish', 17330, 1230])
L['boss'] = dict(x0=17480, x1=18400, h=1230, caps=[17690, 17940, 18190], top=1700); S(18400, 18900, 600, 2100, wall=1)
L['sections'] = [['Learn', 0], ['Two roads', 4180], ['Flex and Nyx', 7760], ['Shhh', 11560], ['The big finish', 15060]]
L['dark'] = [[0, .0], [1150, .10], [1350, .62], [2060, .45], [2500, .60], [3100, .45], [4100, .30], [4600, .42], [7760, .35], [8050, .80], [9480, .72], [9560, .35], [10300, .45], [11100, .45], [11640, .62], [14600, .62], [15060, .40], [16900, .42], [17480, .52]]
# floors with a pit cut out of them
out = []
for s in L['solids']:
    cuts = [c for c in L['cuts'] + [[6130, 6250, 60, 0]] if not s.get('roof') and s['h1'] == c[2] and s['x0'] < c[0] and s['x1'] > c[1]]
    if not cuts: out.append(s); continue
    x = s['x0']
    for c in sorted(cuts): out.append({**s, 'x0': x, 'x1': c[0]}); x = c[1]
    out.append({**s, 'x0': x})
L['solids'] = out
# the chamber under the breakable floor
def carve(x0, x1, h0, h1):
    o = []
    for s in L['solids']:
        if s['x0'] >= x1 or s['x1'] <= x0 or s['h0'] >= h1 or s['h1'] <= h0: o.append(s); continue
        if s['x0'] < x0: o.append({**s, 'x1': x0})
        if s['x1'] > x1: o.append({**s, 'x0': x1})
        a, b = max(s['x0'], x0), min(s['x1'], x1)
        if s['h1'] > h1: o.append({**s, 'x0': a, 'x1': b, 'h0': h1})
        if s['h0'] < h0: o.append({**s, 'x0': a, 'x1': b, 'h1': h0})
    L['solids'] = o
carve(6060, 6410, -160, 10); carve(14640, 15040, 60, 205); boing(6224, -160, 960, .78); row(6260, 6300, -110, 2); row(6360, 6390, -110, 2)
L['spikes'] += [[4900, 5480, -40]] if False else []; L['water'] += [[4900, 5480, 10], [8900, 9010, -20]]
S(6130, 6250, -360, -160); S(6130, 6250, 10, 60, brk=1)
L['lamps'] += [[6255, 600], [6425, 60]]; L['lamps'].sort()
L['nmoths'] = len(L['moths']); json.dump(L, open('level.json', 'w'), separators=(',', ':')); print('moths', L['nmoths'], 'solids', len(L['solids']))
