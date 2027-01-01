import os
os.system('cp /tmp/l5/c/*.fbx /tmp/l4/c/; cp /tmp/l5/w/*.fbx /tmp/bl/a2/; cp /tmp/l5/r/* /tmp/bl/r2/')
exec(open('/tmp/l4/lib.py').read())
src=open('/tmp/l4/real.py').read(); i=src.index('def one('); j=src.index('\nW_=lambda'); S1=src[i:j]; k=S1.index("dm.materials.append(ink())"); exec(S1[:k]+'\n    if line: '+S1[k:])
P0='Ceibah'; A_=lambda n,M_=Matrix(),l=.03,p=None: add(n,p or P0,M_@RZ(180),l)
gr=lambda c:(quad([(-90,60,0),(90,60,0),(90,-90,0),(-90,-90,0)],c))
fx=lambda x,y,a=180,c='Idle',z=0,k=1.0: char('Flex_HD',c,8,T((x,y,z))@RZ(a)@K(k),.012)
w=os.environ['W']
if w in('climb','bloom'):
    P0='Ceibah' if w=='climb' else 'CeibahPaletteBloom'.replace('Palette',''); BG='#39405f' if w=='climb' else '#f2b46c'; os.system('cp /tmp/l5/r/CeibahPaletteBloom.bytes /tmp/bl/r2/CeibahBloomPalette.bytes'); gr('#6a6a80' if w=='climb' else '#7f9a52')
    if w=='bloom': os.system('cp /tmp/l5/r/CeibahPaletteBloom.bytes /tmp/bl/r2/CeibahBloomPalette.bytes')
    A_('CeibahFoot'); A_('CeibahTrunk',T((0,0,7))); A_('CeibahTrunk',T((0,0,17))); A_('CeibahRed',T((0,0,7))); A_('CeibahRed',T((0,0,17)))
    A_('CeibahBranch',T((4.4,1.5,9))); A_('CeibahBranch',T((-4.4,1.5,14))@RZ(180)); A_('CeibahCrown',T((8.5,0,20))@K(1.7)); A_('CeibahCrownB',T((-8.5,0,21))@K(1.7)); A_('AncientTree',T((14.5,1,0))); A_('AncientTreeB',T((-14.5,1,0))); fx(8.5,1.5,180,'Idle',9); fx(11,8); shoot((0,48,11),(0,0,10.8),44,BG,SM)
if w=='hand':
    sky_=quad([(-90,-60,-60),(90,-60,-60),(90,-60,90),(-90,-60,90)],'#22305f')
    for k,(c,f) in enumerate((('Still',0),('Catch',5),('Catch',15),('Hold',10))):
        M_=T(((3.0,-7.5)[k%2],0,(6.9,1.2)[k//2])); one('CeibahHand','Ceibah',c,f,M_@RZ(180),.03)
        if k: char('Flex_HD','Ride' if k>1 else 'Fall',5,M_@T((4.9,.1,(0,1.2,.75,.95)[k]))@RZ(90)@RX((0,0,-18,-14)[k])@K(1.0),.012)
    shoot((2.6,40,5.5),(2.6,0,5.4),32,'#22305f',SM)
if w=='small':
    gr('#55536f'); A_('CeibahWall',T((-5.5,-4,0))); [A_(n,T((x,-3.97,z))) for n,x,z in(('Bark2',-1.2,1.2),('Bark3',-2.6,2.9),('Bark5',-4.2,4.6),('Bark8',-5.9,6.3),('BarkDrawing',-9.0,4.2))]; fx(-9.5,-1.5,0)
    one('CeibahDoor','Ceibah','Shut',0,T((11.6,-2,0))@RZ(180),.03); one('CeibahDoor','Ceibah','Wide',0,T((5.0,-2,0))@RZ(180),.03); A_('LeafBed',T((3.4,3.2,0)),.014); A_('OwlFeatherOld',T((4.5,2.9,.2))@RY(-14),.014); A_('OwlFeather',T((.6,3,.2))@RY(10),.014); A_('ClampPiece',T((-1.2,3,1.0)),.014)
    shoot((1.0,30,6),(1.0,0,4.0),47,'#33365c',SM)
if w=='nest':
    circ(0,-90,30,24,'#3a4f8c'); circ(0,-89,30,17,'#fff1c6'); A_('NestFloor',l=.016); A_('NestRim',l=.03); A_('NestRoot',T((-6,4.5,0))); one('GreatOwlLite','Owl',os.environ.get('C','Gust'),int(os.environ.get('F','12')),T((0,-4,0))@RZ(180),.035); one('HeartglowLite','Owl','Still',0,T((5,0,1.2))@K(1.3),.02); fx(-5.5,7.5,0); shoot((0,30,9),(0,0,5.2),44,'#22305f',SM)
if w=='owl':
    os.system('cp /tmp/l5/r/OwlPaletteFree.bytes /tmp/bl/r2/OwlFreePalette.bytes')
    c,f,p=os.environ['C'].split(','); BG='#22305f' if p=='Owl' else '#f2b46c'; A_('NestFloor',l=.016,p='Ceibah' if p=='Owl' else 'CeibahBloom'); A_('NestRim',l=.03,p='Ceibah' if p=='Owl' else 'CeibahBloom'); Zm=os.environ.get('Z'); one('GreatOwlLite',p,c,int(f),T((0,-4,0))@RZ(180),.035); fx(1.2,2.2,180 if p!='Owl' else 0); shoot((0,30,7),(0,0,5.4 if not Zm else 7.6),40 if not Zm else 13,BG,SM)
if w=='eyes':
    for k,(c,f) in enumerate((('Stare',0),('Blink',3),('Blink',6),('Open',14),('Strike',12),('Strike',20))): one('OwlEyes','Ceibah',c,f,T((4.2-4.2*(k%3),0,1.4 if k<3 else -1.4))@RZ(180),0)
    shoot((0,20,0),(0,0,0),38,'#0c1024',SM)
