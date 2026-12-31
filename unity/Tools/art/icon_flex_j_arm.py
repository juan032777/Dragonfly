CUT=.075
SUNV=(.3,-.5,-.8)
# needs concepts/level-3-idea/picture.py (its first part) as /tmp/show6.py and toon_show.py as /tmp/toonshow.py
SH_=(.50,.50,.80)
bpy.ops.import_scene.fbx(filepath=C_('Flex_HD')); me=[o for o in bpy.data.objects if o.type=='MESH'][0]; arm=[o for o in bpy.data.objects if o.type=='ARMATURE'][0]
sd=sys.argv[5]; ids={g.index for g in me.vertex_groups if g.name in('fore_'+sd,'hand_'+sd)}
for q in list(me.modifiers): me.modifiers.remove(q)
W_=me.matrix_world.copy(); me.parent=None; me.matrix_world=W_; b=bmesh.new(); b.from_mesh(me.data); d=b.verts.layers.deform.active; bmesh.ops.delete(b,geom=[v for v in b.verts if sum(w for g,w in v[d].items() if g in ids)<.5],context='VERTS'); L_=[(me.matrix_world@v.co).z for v in b.verts]; hi=max(L_); bmesh.ops.bisect_plane(b,geom=b.verts[:]+b.edges[:]+b.faces[:],plane_co=me.matrix_world.inverted()@V((0,0,hi-CUT)),plane_no=(me.matrix_world.inverted().to_3x3()@V((0,0,1))).normalized(),clear_outer=True); bmesh.ops.holes_fill(b,edges=[e for e in b.edges if e.is_boundary],sides=60); b.to_mesh(me.data); b.free(); bpy.data.objects.remove(arm)
names=[s.material.name.split('.')[0] for s in me.material_slots]; ix=[p.material_index for p in me.data.polygons]; me.data.materials.clear(); print('USED',sorted({names[i] for i in ix}))
for k in names: t=TAB[k]; BR=1.2 if k in('Flex_green','Flex_dgreen') else 2.6 if k=='Flex_gun' else 1.7 if k in('Flex_suit','Flex_ink','Flex_gun') else 1; me.data.materials.append(toon(k,({'Flex_gun':[.30,.29,.47],'Flex_suit':[.27,.25,.45]}).get(k) or [min(1,c*BR) for c in t['color']],t['emission'],t['emissionStrength'],sh=(.62,.60,.85)))
me.data.polygons.foreach_set('material_index',ix); me.data.materials.append(ink()); s=me.modifiers.new('i','SOLIDIFY'); s.thickness=.0032/me.matrix_world.to_scale().x; s.offset=1; s.use_flip_normals=True; s.material_offset=len(names); s.use_rim=False
P=[me.matrix_world@v.co for v in me.data.vertices]; c=sum(P,V((0,0,0)))/len(P); vw=V(eval(sys.argv[6])).normalized(); SUN_=0
q=vw.to_track_quat('Z','Y')@__import__('mathutils').Quaternion((0,0,1),math.radians(float(sys.argv[7]))); m=q.to_matrix(); r,u_=m@V((1,0,0)),m@V((0,1,0)); xs=[p.dot(r) for p in P]; ys=[p.dot(u_) for p in P]; ce=r*(max(xs)+min(xs))/2+u_*(max(ys)+min(ys))/2
s=bpy.context.scene; cam=bpy.data.cameras.new('c'); cam.type='ORTHO'; cam.ortho_scale=max(max(xs)-min(xs),max(ys)-min(ys))*1.06; o=bpy.data.objects.new('c',cam); s.collection.objects.link(o); s.camera=o; o.location=ce+vw*20-vw*(ce.dot(vw)); o.rotation_euler=q.to_euler()
s.render.engine='CYCLES'; s.cycles.samples=40; s.cycles.use_denoising=False; s.cycles.transparent_max_bounces=12; s.render.film_transparent=True; s.view_settings.view_transform='Standard'; s.render.resolution_x=W; s.render.resolution_y=H; s.render.filepath=out; bpy.ops.render.render(write_still=True)
