import sys; sys.path.insert(0,'/home/claude/dragonfly/unity/Tools/art')
OUT,who,clip,fr=sys.argv[1],sys.argv[2],sys.argv[3],int(sys.argv[4]); import bpy; from kit import reset
reset(); [bpy.data.objects.remove(o) for o in list(bpy.data.objects)]; S=bpy.context.scene
if who=='Flex': import rig_flex_e as E, rig_flex_d as R; R.LIT=0; arm,mesh=R.build(); E.flex_e_actions(arm)
else: import rig_nyx_d as R; arm,mesh=R.build(); R.nyx_d_actions(arm)
ac=[a for a in bpy.data.actions if a.name==clip][0]
for t in arm.animation_data.nla_tracks: t.mute=True
arm.animation_data.action=ac
try: arm.animation_data.action_slot=ac.slots[0]
except Exception: pass
S.frame_set(fr); bpy.context.view_layer.update(); dg=bpy.context.evaluated_depsgraph_get(); me=bpy.data.meshes.new_from_object(mesh.evaluated_get(dg),depsgraph=dg); o=bpy.data.objects.new(who,me); S.collection.objects.link(o)
print(who,[(round(min(v.co[i] for v in me.vertices),2),round(max(v.co[i] for v in me.vertices),2)) for i in range(3)]); bpy.data.libraries.write('/tmp/gr/title/'+OUT+'.blend',{o})
