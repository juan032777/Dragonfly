if mode=='hud':
    def imp(f,L_,at,rot,clip):
        before=set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=__import__('os').path.abspath(__import__('os').path.join(__import__('os').path.dirname(__import__('os').path.abspath(__file__)),'../../../..'))+'/Assets/FlexNyx/Art/Characters/'+f); new=[o for o in bpy.data.objects if o not in before]; arm=[o for o in new if o.type=='ARMATURE'][0]
        acts=[a for a in bpy.data.actions if clip.lower() in a.name.lower()]; print(f,[a.name for a in bpy.data.actions][:20])
        if acts:
            arm.animation_data_create(); arm.animation_data.action=acts[-1]
            try: arm.animation_data.action_slot=acts[-1].slots[0]
            except Exception as ex: print(ex)
        S.frame_set(6); bpy.context.view_layer.update(); dg=bpy.context.evaluated_depsgraph_get(); mn=Vector((9e9,)*3); mx=-mn
        for o in new:
            if o.type=='MESH':
                e=o.evaluated_get(dg); 
                for c in e.bound_box: q=e.matrix_world@Vector(c); mn=Vector(map(min,mn,q)); mx=Vector(map(max,mx,q))
        print(f,'bounds',mn,mx); k=L_/max(mx-mn); e=bpy.data.objects.new('piv',None); col.objects.link(e)
        for o in new:
            if o.parent is None: o.parent=e; 
        cx=(mn+mx)/2; e.scale=(k,)*3; e.rotation_euler=rot; e.location=Vector(at)-(e.rotation_euler.to_matrix()@(cx*k)); return e
    f=(Vector((.1,0,.75))-Vector((-.55,-5.6,1.75))).normalized(); c0=Vector((-.55,-5.6,1.75))+f*1.15+Vector((0,0,-.20)); yaw=math.atan2(f.y,f.x)
    imp('Nyx_HD.fbx',.62,c0,(0,0,yaw),'Glide'); imp('Flex_HD.fbx',.24,c0+f*.13+Vector((0,0,.125)),(0,0,yaw+math.pi/2),'Ride')

if mode=='wake':
    for (x,y,z,e_,c) in((0,-.2,2.6,60,'#ffd98a'),(.9,-3.6,1.3,26,'#ffcf8a'),(-1.6,-2.6,1.0,14,'#7dffc0')):
        l=bpy.data.lights.new('p','POINT'); l.energy=e_; l.color=hx(c)[:3]; l.shadow_soft_size=.3; obj('p',l,None,(x,y,z))

if mode=='wake':
    l=bpy.data.lights.new('fk','AREA'); l.energy=38; l.size=1.5; l.color=hx('#ffe2b0')[:3]; o=obj('fk',l,None,(1.2,-4.6,1.9)); o.rotation_euler=(Vector((0,-2.4,1.1))-o.location).to_track_quat('-Z','Y').to_euler()
