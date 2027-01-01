_s=open('/tmp/show6.py').read(); _i=_s.index('def char('); _j=_s.index('\nimport os',_i) if '\nimport os' in _s[_i:] else len(_s); _c=_s[_i:_j]
_c=_c.split('return o')[0]+'return o\n'
_c=_c.replace('def char(','def charp(',1).replace("bpy.context.view_layer.update(); e=","bpy.context.view_layer.update(); POSE(a); bpy.context.view_layer.update(); e=",1)
exec(_c)
def aim(a,name,d,roll=0):
    """turn a bone so that it points along d (armature space, he looks to -y)"""
    bpy.context.view_layer.update(); pb=a.pose.bones[name]; m=pb.matrix.copy(); cur=(pb.tail-pb.head).normalized(); ch=pb.children[0] if pb.children else None
    if ch: cur=(ch.head-pb.head).normalized()
    M3=a.matrix_world.to_3x3(); tgt=(M3.inverted()@V(d)).normalized(); q=cur.rotation_difference(tgt); R3=Matrix.Rotation(math.radians(roll),4,tgt)@q.to_matrix().to_4x4(); h=m.translation.copy(); n=R3@m; n.translation=h; pb.matrix=n; bpy.context.view_layer.update()
def POSE(a):
    act=a.animation_data.action; B={b.name:b.matrix_basis.copy() for b in a.pose.bones}; a.animation_data_clear(); [setattr(b,'matrix_basis',B[b.name]) for b in a.pose.bones]
    aim(a,'shoulder_n',(-1,-.05,.30)); aim(a,'upper_n',(-.80,-.25,.62)); aim(a,'fore_n',(-.10,-.22,1)); aim(a,'hand_n',(.02,-.10,1))
    aim(a,'shoulder_p',(1,-.05,.0)); aim(a,'upper_p',(.66,-.30,-.72)); aim(a,'fore_p',(-.30,-.95,-.22)); aim(a,'hand_p',(-.15,-1,-.1))
def riderp(M_,clip='Fly',fr=4,seat=(.02,0,.02),k=.60,L=.014): char('Nyx_HD',clip,fr,M_,L); charp('Flex_HD','Ride',1,M_@T(seat)@RZ(90)@K(k),L*.9)
