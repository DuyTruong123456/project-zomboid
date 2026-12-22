"""A reusable clinical kit: wipeable corridor walls, municipal hospital facade,
glazing, single hinged wide door and metal jamb; original procedural assets."""
import math,sys,hashlib,json
from pathlib import Path
import bpy as b
from mathutils import Vector
sys.path.insert(0,str(Path(__file__).resolve().parent))
from asset_validation import validate_static_asset
exec(Path(__file__).with_name('architecture.py').read_text().split('for win in')[0])
root.mkdir(parents=True,exist_ok=True);report=Path.cwd()/"Validation";report.mkdir(exist_ok=True)
PALETTE={"MedicalWallPaint":(.75,.78,.73,1),"MedicalWallGuard":(.48,.58,.56,1),
         "MedicalWallRail":(.24,.40,.40,1),"MedicalExteriorPanel":(.64,.66,.61,1),
         "MedicalExteriorBase":(.32,.35,.35,1),"MedicalSteel":(.64,.67,.68,1),
         "MedicalPlastic":(.72,.76,.72,1),"MedicalWindowGlass":(.22,.35,.38,1),
         "MedicalRubber":(.12,.15,.15,1)}
def B(name,x,y,z,w,d,h,m,e=.005):
 obj=box(x,y,z,w,d,h,m,e,2.0);obj.name=name;material(m).diffuse_color=PALETTE[m];return obj
def interior():
 B("Wall core",0,0,1.35,8,.17,2.7,"MedicalWallPaint",.006)
 for side in (-1,1):
  for i in range(8):
   B(f"Wipeable wall panel {side} {i}",-3.5+i,side*.095,.46,.987,.024,.86,"MedicalWallGuard")
  B(f"Coved skirting {side}",0,side*.112,.055,8,.045,.11,"MedicalWallRail")
  B(f"Buffer rail {side}",0,side*.115,.99,8,.052,.128,"MedicalWallRail",.013)
  B(f"Rail cap {side}",0,side*.142,1.015,8,.009,.028,"MedicalSteel",.003)
  for x in [-3.95,3.95]:B(f"Corner protector {side} {x}",x,side*.102,1.35,.075,.038,2.55,"MedicalSteel")
def exterior(window=False):
 if not window:B("Facade core",0,0,1.35,8,.19,2.7,"MedicalExteriorPanel")
 else:
  B("Continuous sill wall",0,0,.38,8,.19,.76,"MedicalExteriorPanel")
  B("Continuous lintel",0,0,2.54,8,.19,.32,"MedicalExteriorPanel")
  for x,w in [(-3.5,1),(0,2),(3.5,1)]:B(f"Pier {x}",x,0,1.57,w,.19,1.62,"MedicalExteriorPanel")
 for side in [-1,1]:
  B(f"Concrete base {side}",0,side*.105,.17,8,.035,.34,"MedicalExteriorBase")
  B(f"Service fascia {side}",0,side*.105,2.54,8,.038,.18,"MedicalWallRail")
  for x in [-3,-1,1,3]:
   if window:continue
   B(f"Cladding seam {x} {side}",x,side*.101,1.41,.012,.008,1.82,"MedicalExteriorBase",.001)
 if window:
  for x in [-2,2]:
   for side in [-1,1]:
    for edge in [-1,1]:B(f"Window jamb {x} {side} {edge}",x+edge*.96,side*.09,1.57,.075,.115,1.62,"MedicalSteel")
    for z in [.80,2.34]:B(f"Window head and sill {x} {side} {z}",x,side*.10,z,2.02,.13,.083,"MedicalSteel")
   B(f"Deep window sill {x}",x,0,.76,2.16,.32,.07,"MedicalExteriorBase")
   B(f"Glazing mullion {x}",x,0,1.57,.065,.16,1.48,"MedicalSteel")
   for side in [-1,1]:
    B(f"Fixed glazing {x} {side}",x+side*.48,0,1.57,.89,.025,1.44,"MedicalWindowGlass")
def door():
 # Unbranded wide, single moving slab matches the existing one-hinge gameplay.
 B("Door lower leaf",0,0,.48,1.8,.085,.96,"MedicalPlastic",.008)
 B("Door upper leaf",0,0,1.93,1.8,.085,.36,"MedicalPlastic",.008)
 for x,w in [(-.67,.46),(0,.36),(.67,.46)]:
  B(f"Leaf vertical {x}",x,0,1.355,w,.085,.79,"MedicalPlastic")
 for x in [-.365,.365]:
  B(f"Vision glass {x}",x,0,1.355,.36,.028,.73,"MedicalWindowGlass")
  for side in [-1,1]:
   for edge in [-1,1]:
    B(f"Vision panel vertical trim {x} {side} {edge}",x+edge*.184,side*.048,1.355,.027,.028,.79,"MedicalSteel")
    B(f"Vision panel horizontal trim {x} {side} {edge}",x,side*.048,1.355+edge*.39,.39,.028,.027,"MedicalSteel")
 for side in [-1,1]:
  B(f"Kick plate {side}",0,side*.047,.19,1.71,.018,.32,"MedicalSteel")
  B(f"Push protection {side}",0,side*.048,.77,1.66,.014,.115,"MedicalWallGuard")
  B(f"Handle mount {side}",.70,side*.058,1.03,.115,.035,.22,"MedicalSteel")
  B(f"Handle {side}",.63,side*.088,1.04,.19,.037,.038,"MedicalRubber")
def jamb():
 for side in [-1,1]:
  B(f"Steel jamb {side}",side*.97,0,1.10,.14,.23,2.2,"MedicalSteel",.008)
  B(f"Rubber seal {side}",side*.90,0,1.10,.015,.09,2.16,"MedicalRubber")
 B("Header",0,0,2.18,2.08,.23,.12,"MedicalSteel")
 B("Threshold",0,0,.023,1.80,.23,.046,"MedicalSteel")
def export(name,generate,limits,materials,budget):
 b.context.scene.unit_settings.system='METRIC';b.context.scene.unit_settings.scale_length=1
 generate();b.context.view_layer.update()
 parts=[o for o in b.context.scene.objects if o.type=='MESH']
 result=validate_static_asset(name,parts,limits,materials,budget,report/(name+".json"))
 b.ops.object.select_all(action='SELECT');b.ops.object.join();o=b.context.object;o.name=name
 b.ops.object.transform_apply(location=True,rotation=True,scale=True)
 f=root/(name+".fbx")
 b.ops.export_scene.fbx(filepath=str(f),use_selection=True,object_types={'MESH'},bake_space_transform=True,bake_anim=False,
   path_mode='STRIP',global_scale=1,apply_unit_scale=True,axis_forward='-Z',axis_up='Y')
 result["fbx_sha256"]=hashlib.sha256(f.read_bytes()).hexdigest();result["fbx_bytes"]=f.stat().st_size
 (report/(name+".json")).write_text(json.dumps(result,indent=2)+"\n")
 s=b.context.scene;s.render.engine='BLENDER_WORKBENCH';s.display.shading.light='STUDIO'
 s.display.shading.color_type='MATERIAL';s.display.shading.show_cavity=True;s.display.shading.cavity_type='BOTH';s.display.shading.background_type='WORLD'
 if s.world is None:s.world=b.data.worlds.new('Neutral studio')
 s.world.color=(.23,.23,.23)
 s.render.resolution_x=1000;s.render.resolution_y=720;s.render.resolution_percentage=100
 b.ops.object.camera_add();camera=b.context.object;s.camera=camera;camera.data.type='ORTHO';camera.data.ortho_scale=max(limits[0][1],limits[2][1]*1.52)*1.22
 camera.location=(limits[0][1]*.65,-limits[0][1],limits[2][1]*1.4)
 camera.rotation_euler=(Vector((0,0,limits[2][1]*.50))-camera.location).to_track_quat('-Z','Y').to_euler()
 s.render.filepath=str(report/(name+"-preview.png"));b.ops.render.render(write_still=True)
 b.ops.object.select_all(action='SELECT');b.ops.object.delete(use_global=False)
export("MedicalInteriorWall",interior,[(7.99,8.02),(.25,.31),(2.69,2.71)],["MedicalWallPaint","MedicalWallGuard","MedicalWallRail","MedicalSteel"],6000)
export("MedicalExteriorWall",exterior,[(7.99,8.02),(.19,.27),(2.69,2.71)],["MedicalExteriorPanel","MedicalExteriorBase","MedicalWallRail"],4000)
export("MedicalExteriorWindow",lambda:exterior(True),[(7.99,8.02),(.30,.35),(2.69,2.71)],["MedicalExteriorPanel","MedicalExteriorBase","MedicalWallRail","MedicalSteel","MedicalWindowGlass"],7000)
export("MedicalDoor",door,[(1.79,1.81),(.19,.23),(2.10,2.12)],["MedicalPlastic","MedicalWindowGlass","MedicalSteel","MedicalWallGuard","MedicalRubber"],6000)
export("MedicalJamb",jamb,[(2.07,2.09),(.22,.24),(2.22,2.25)],["MedicalSteel","MedicalRubber"],1500)
