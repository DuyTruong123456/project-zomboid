"""Original wall service panel and bedside monitor; nonfunctional game visuals."""
import sys,math,json,hashlib
from pathlib import Path
import bpy as b
from mathutils import Vector
sys.path.insert(0,str(Path(__file__).resolve().parent))
from asset_validation import validate_static_asset
exec(Path(__file__).with_name('architecture.py').read_text().split('for win in')[0])
root.mkdir(parents=True,exist_ok=True);report=Path.cwd()/"Validation";report.mkdir(exist_ok=True)
P={"MedicalPlastic":(.75,.78,.72,1),"MedicalSteel":(.58,.63,.65,1),"MedicalRubber":(.1,.12,.13,1),
   "MedicalControl":(.18,.25,.27,1),"MedicalDisplay":(.16,.34,.30,1),"MedicalWallRail":(.26,.43,.42,1)}
def mat(name):m=material(name);m.diffuse_color=P[name];return m
def B(n,x,y,z,w,d,h,m,e=.006):
 o=box(x,y,z,w,d,h,m,e,.85);o.name=n;mat(m);return o
def C(n,x,y,z,r,length,m):
 o=roundpart(x,y,z,r,length,m);o.rotation_euler.x=math.pi/2;o.name=n;mat(m);return o
def headwall():
 B("Mounting rail",0,0,.15,1.14,.064,.28,"MedicalSteel")
 B("Wipeable service fascia",0,-.039,.15,1.13,.075,.27,"MedicalPlastic",.017)
 B("Accessory mounting channel",0,-.082,.257,1.13,.024,.033,"MedicalWallRail",.005)
 B("Lower service channel",0,-.082,.052,1.13,.024,.035,"MedicalWallRail",.005)
 for x in [-.49,.49]:
  B(f"End plate {x}",x,0,.15,.034,.13,.27,"MedicalSteel")
 for i,x in enumerate([-.39,-.27,-.15]):
  B(f"Recessed utility face {i}",x,-.081,.15,.085,.019,.082,"MedicalControl",.009)
  for j in [-1,1]:B(f"Blank socket detail {i} {j}",x+j*.018,-.093,.15,.011,.008,.025,"MedicalRubber",.001)
 for i,x in enumerate([.08,.22,.36]):
  C(f"Service outlet bezel {i}",x,-.085,.15,.044,.022,"MedicalSteel")
  C(f"Protected outlet face {i}",x,-.100,.15,.033,.012,"MedicalWallRail")
  C(f"Capped port {i}",x,-.108,.15,.015,.010,"MedicalRubber")
 B("Unlabeled call panel",-.025,-.089,.205,.071,.02,.032,"MedicalControl",.004)
def monitor():
 # Enclosure, real mount and separate standby screen; no fictional patient data.
 B("Wall backplate",0,.088,.15,.16,.026,.22,"MedicalSteel",.009)
 B("Articulated mount arm",0,.044,.155,.095,.09,.062,"MedicalSteel",.010)
 B("Curved patient monitor housing",0,-.024,.19,.49,.115,.34,"MedicalPlastic",.035)
 B("Screen bezel",0,-.085,.203,.444,.025,.275,"MedicalControl",.018)
 B("Blank recessed screen",-.018,-.100,.209,.354,.012,.214,"MedicalDisplay",.009)
 for index in range(4):B(f"Blank key {index}",.188,-.103,.12+index*.044,.028,.012,.025,"MedicalRubber",.004)
 C("Standby indicator",.18,-.112,.272,.008,.009,"MedicalDisplay")
 B("Lower equipment module",0,-.026,.043,.35,.108,.078,"MedicalControl",.012)
 for x in [-.10,0,.10]:C(f"Capped interface {x}",x,-.086,.037,.013,.012,"MedicalSteel")
 for i in range(7):B(f"Vent {i}",-.14+i*.046,.033,.043,.026,.012,.018,"MedicalRubber",.002)
def export(name,gen,limits,materials,budget):
 gen();b.context.view_layer.update();parts=[o for o in b.context.scene.objects if o.type=="MESH"]
 result=validate_static_asset(name,parts,limits,materials,budget,report/(name+".json"))
 b.ops.object.select_all(action='SELECT');b.ops.object.join();b.context.object.name=name
 b.ops.object.transform_apply(location=True,rotation=True,scale=True)
 f=root/(name+".fbx")
 b.ops.export_scene.fbx(filepath=str(f),use_selection=True,object_types={'MESH'},bake_space_transform=True,bake_anim=False,
 path_mode='STRIP',global_scale=1,apply_unit_scale=True,axis_forward='-Z',axis_up='Y')
 result["fbx_sha256"]=hashlib.sha256(f.read_bytes()).hexdigest();result["fbx_bytes"]=f.stat().st_size
 (report/(name+".json")).write_text(json.dumps(result,indent=2)+"\n")
 s=b.context.scene;s.render.engine='BLENDER_WORKBENCH';s.display.shading.color_type='MATERIAL';s.display.shading.show_cavity=True;s.display.shading.cavity_type='BOTH';s.display.shading.background_type='WORLD'
 if s.world is None:s.world=b.data.worlds.new("Neutral studio")
 s.world.color=(.23,.23,.23);s.render.resolution_x=1000;s.render.resolution_y=720;s.render.resolution_percentage=100
 b.ops.object.camera_add();cam=b.context.object;s.camera=cam;cam.data.type="ORTHO";cam.data.ortho_scale=max(limits[0][1],limits[2][1]*1.5)*1.35
 cam.location=(limits[0][1]*.45,-limits[0][1]*1.7,limits[2][1]*1.9)
 cam.rotation_euler=(Vector((0,0,limits[2][1]*.5))-cam.location).to_track_quat("-Z","Y").to_euler()
 s.render.filepath=str(report/(name+"-preview.png"));b.ops.render.render(write_still=True)
 b.ops.object.select_all(action='SELECT');b.ops.object.delete(use_global=False)
# Local asset origin at its mounting plane centroid; shift depth to symmetric
# limits before validation and export. The actual wall mounting transform is scene-specific.
def centered(gen):
 gen();b.context.view_layer.update()
 objs=[o for o in b.context.scene.objects if o.type=="MESH"]
 pts=[o.matrix_world@v.co for o in objs for v in o.data.vertices]
 center=(min(v.y for v in pts)+max(v.y for v in pts))*.5
 floor=min(v.z for v in pts)
 for o in objs:o.location.y-=center;o.location.z-=floor
export("MedicalHeadwall",lambda:centered(headwall),[(1.12,1.16),(.12,.20),(.27,.32)],["MedicalPlastic","MedicalSteel","MedicalWallRail","MedicalControl","MedicalRubber"],4000)
export("MedicalPatientMonitor",lambda:centered(monitor),[(.47,.51),(.19,.24),(.34,.38)],["MedicalPlastic","MedicalSteel","MedicalControl","MedicalDisplay","MedicalRubber"],4000)
