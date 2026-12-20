import bpy as b
from mathutils import Matrix,Vector
import os,json,shutil,glob,sys
from pathlib import Path
out=Path.cwd()/'Art'
def prop(name):
 b.ops.wm.read_factory_settings(use_empty=True)
 f=Path.cwd()/'source'/name/(name+'.gltf')
 b.ops.import_scene.gltf(filepath=str(f))
 objs=[o for o in b.context.scene.objects if o.type=='MESH']
 if name in ['service_pistol','old_military_crate']:
  objs=[o for o in objs if o.name.endswith('_a')]
 if name=='vintage_suitcase':
  objs=[o for o in objs if '_01_' in o.name]
 if name in ['grass_medium_01','fern_02','weed_plant_02','pine_sapling_small','throw_pillows_01']:
  objs=[max(objs,key=lambda o:len(o.data.polygons))]
 b.ops.object.select_all(action='DESELECT')
 for ob in objs:
  if ob.data.users>1: ob.data=ob.data.copy()
  mw=ob.matrix_world.copy(); ob.parent=None; ob.matrix_world=mw; ob.select_set(True)
 b.context.view_layer.objects.active=objs[0]
 if len(objs)>1:b.ops.object.join()
 obj=b.context.object
 b.ops.object.transform_apply(location=True,rotation=True,scale=True)
 b.context.view_layer.update()
 dims=list(obj.dimensions)
 print('ASSET',name,[round(s,3) for s in dims],len(obj.data.polygons),flush=True)
 verts=[Vector(c) for c in obj.bound_box]
 c=sum(verts,Vector((0,0,0)))/8
 c.z=min(v.z for v in verts);obj.data.transform(Matrix.Translation(-c))
 cap={'pine_sapling_small':7800,'grass_medium_01':300,'fern_02':850,'weed_plant_02':400,'vintage_day_bed':24000,'covered_car':21000,'wooden_axe':3600,'service_pistol':5000,'medical_box':7500,'wooden_ladder':2500}.get(name,10800)
 if len(obj.data.polygons)>cap:
  mod=obj.modifiers.new('Reduce','DECIMATE')
  mod.ratio=cap/len(obj.data.polygons)
  b.ops.object.modifier_apply(modifier=mod.name)
 obj.name='Model';obj.data.name='Mesh'
 for i,m in enumerate(obj.data.materials):
  key='PH_'+name+'_'+str(i)
  m.name=key
  nodes=[n.image for n in m.node_tree.nodes if n.type=='TEX_IMAGE' and n.image]
  for im in nodes:
   src=Path(b.path.abspath(im.filepath))
   if '_diff_' in src.name or '_nor_gl_' in src.name:
    suffix='_N' if '_nor_gl_' in src.name else ''
    shutil.copyfile(src,out/'Maps'/(key+suffix+src.suffix))
  m.use_nodes=False
 b.ops.export_scene.fbx(filepath=str(out/'Models'/(name+'.fbx')),use_selection=True,object_types={'MESH'},bake_space_transform=True,bake_anim=False,path_mode='STRIP')
for path in sorted(glob.glob('source/*')):
 n=Path(path).name
 if n in ['pine_tree_01','street_lamp_02','old_bed_frame','wooden_military_crate']:continue
 try:prop(n)
 except Exception as e:raise RuntimeError(n) from e
