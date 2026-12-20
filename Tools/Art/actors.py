import bpy as b, bmesh,os
from pathlib import Path
b.ops.wm.read_factory_settings(use_empty=True)
def add(n):
 b.ops.import_scene.gltf(filepath=str(Path.cwd()/(n+'.glb')))
 return list(b.context.selected_objects)
base=add('base_body_anim');rig=b.data.objects['Armature']
for t in list(rig.animation_data.nla_tracks):rig.animation_data.nla_tracks.remove(t)
rig.animation_data.action=None
for p in rig.pose.bones:p.matrix_basis.identity()
for act in list(b.data.actions):
 if act.name not in ['walk','run','idle_breathe','idle_look']:b.data.actions.remove(act)
for n in ['Teeth','Tongue','Eyelashes']:
 b.data.objects.remove(b.data.objects[n],do_unlink=True)
for n in ['clothing_jeans','clothing_boots','clothing_jacket','clothing_hoodie','clothing_shirt','hair_short02']:
 objects=add(n)
 for o in objects:
  if o.type=='MESH':
   o.parent=rig
   for m in o.modifiers:
    if m.type=='ARMATURE':m.object=rig
 for o in objects:
  if o.type=='ARMATURE':b.data.objects.remove(o,do_unlink=True)
for o in list(b.context.scene.objects):
 if o.name.startswith("Icosphere"):b.data.objects.remove(o,do_unlink=True);continue
 if o.type!='MESH':continue
 if o.data.shape_keys:
  for k in o.data.shape_keys.key_blocks:
   k.value={'gender_male':.95,'muscle_max':.28}.get(k.name,0)
  b.ops.object.select_all(action="DESELECT");o.select_set(True);b.context.view_layer.objects.active=o;b.context.view_layer.update()
  mixed=o.shape_key_add(name="fit",from_mix=True); coords=[v.co.copy() for v in mixed.data];o.shape_key_clear()
  for v,co in zip(o.data.vertices,coords): v.co=co
 if o.name=='Body':
  mesh=bmesh.new();mesh.from_mesh(o.data)
  # Remove skin beneath the jeans, boots and sleeves to prevent animation bleed.
  drop=[v for v in mesh.verts if v.co.z<.56 or (.56<=v.co.z<1.27 and abs(v.co.x)<.37)]
  bmesh.ops.delete(mesh,geom=drop,context='VERTS')
  mesh.to_mesh(o.data);mesh.free()
 for m in o.data.materials:m.use_nodes=False
rig.animation_data.action=b.data.actions['idle_breathe']
b.context.scene.frame_set(0)
b.ops.object.select_all(action='SELECT')
b.context.view_layer.objects.active=rig
print('FINAL',[(o.name,o.type) for o in b.context.scene.objects])
b.ops.export_scene.fbx(filepath=str(Path.cwd()/'Art/Models/Resident.fbx'),object_types={'MESH','ARMATURE'},apply_scale_options="FBX_SCALE_ALL",add_leaf_bones=False,bake_anim=True,bake_anim_simplify_factor=.25,bake_anim_use_nla_strips=False,bake_anim_use_all_actions=True,path_mode='STRIP')
