from pathlib import Path
import json,subprocess,concurrent.futures,hashlib,time
def fetch(url,path,md5=None):
 path=Path(path);path.parent.mkdir(parents=True,exist_ok=True)
 if not path.exists():
  subprocess.run(['curl','-fsSL','-A','GreywoodGame/1.0','--retry','2','--max-time','120',url,'-o',str(path)],check=True)
 if md5 and hashlib.md5(path.read_bytes()).hexdigest()!=md5:raise Exception(path)
 return path
def get(n):
 try:
  if n.endswith('.glb'):
   fetch('https://raw.githubusercontent.com/kblood/CharacterCreator/'+sha+'/output/'+n,n)
  else:
   a=json.loads(fetch('https://api.polyhaven.com/files/'+n,'index/'+n).read_text())
   if n in models:
    spec=a['gltf']['1k']['gltf']
    for name,file in {n+'.gltf':spec,**spec.get('include',{})}.items():
     dest=Path('source',n,name).resolve()
     if not dest.is_relative_to(Path('source',n).resolve()): raise ValueError(name)
     fetch(file['url'],dest,file['md5'])
   else:
    for key in ['Diffuse','nor_gl']:
     v=a[key]['1k']['jpg']
     fetch(v['url'],'tiles/'+n+('_N' if key=='nor_gl' else '')+'.jpg',v['md5'])
  print('OK',n,flush=True)
 except Exception as e:raise RuntimeError(n) from e
sha='e41b9b4368fe923ea2d83e4e635b898ce233d815'
models=json.loads(fetch('https://api.polyhaven.com/assets?t=models','models').read_text())
jobs='base_body_anim.glb clothing_jeans.glb clothing_boots.glb clothing_jacket.glb clothing_shirt.glb clothing_hoodie.glb hair_short02.glb clothing_tshirt.glb hair_bob01.glb hair_short04.glb'.split()
jobs+='old_wooden_floor_02 leafy_grass worn_asphalt blue_plaster_weathered rough_plaster_brick painted_brick cracked_concrete_02 old_linoleum_flooring_01 wood_planks_dirt rusty_painted_metal denim_fabric brown_leather plastered_wall_02 concrete_pavement_02 dirty_carpet peeling_painted_wall'.split()
jobs+='vintage_day_bed painted_wooden_nightstand vintage_oil_lamp medical_box old_military_crate covered_car grass_medium_01 pine_sapling_small fern_02 wooden_axe service_pistol metal_trash_can street_lamp_01 wooden_table_02 painted_wooden_cabinet wooden_crate_01 metal_toolbox vintage_radio_transceiver portable_generator wooden_bookshelf_worn wheelchair_01 wooden_ladder Barrel_01 cardboard_box_01 plastic_bottle_gallon metal_tool_chest painted_wooden_shelves dead_tree_trunk trashbag industrial_wall_lamp modern_arm_chair_01 weed_plant_02 vintage_suitcase throw_pillows_01 wood_plank_wall'.split()
with concurrent.futures.ThreadPoolExecutor(5) as pool:list(pool.map(get,jobs))
