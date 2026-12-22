"""Original Mercy treatment/ICU bed variants; keep the real 2.10 x 0.93 m game fixture."""
import sys, math, hashlib
from pathlib import Path
import bpy as b
from mathutils import Vector
sys.path.insert(0,str(Path(__file__).resolve().parent))
from asset_validation import validate_static_asset
exec(Path(__file__).with_name('architecture.py').read_text().split('for win in')[0])
root.mkdir(parents=True,exist_ok=True)
report=Path.cwd()/"Validation";report.mkdir(exist_ok=True)
M={"MedicalSteel":((.45,.49,.52,1),.52,.72),"MedicalPlastic":((.76,.78,.73,1),.46,0),
   "MedicalVinyl":((.18,.33,.37,1),.55,0),"MedicalLinen":((.72,.75,.69,1),.87,0),
   "MedicalRubber":((.10,.12,.13,1),.85,0),"MedicalControl":((.15,.21,.22,1),.43,0)}
steel,plastic,vinyl,linen,rubber,control=M
def finish_materials():
 for name,(color,rough,metal) in M.items():
  m=material(name);m.diffuse_color=color;m.use_nodes=True
  bs=m.node_tree.nodes.get("Principled BSDF")
  bs.inputs["Base Color"].default_value=color;bs.inputs["Roughness"].default_value=rough;bs.inputs["Metallic"].default_value=metal
def label(obj,name):
 obj.name=name;return obj
def block(name,x,y,z,w,d,h,m,edge=.012,roll=0):
 return label(box(x,y,z,w,d,h,m,edge,.9,roll),name)
def rod(name,a,c,r,m):
 a,c=Vector(a),Vector(c);v=c-a
 obj=roundpart(*((a+c)/2),r,v.length,m)
 obj.rotation_mode='QUATERNION';obj.rotation_quaternion=v.to_track_quat('Z','Y')
 return label(obj,name)
def wheel(name,x,y):
 # 0.14 m rubber caster and hub, four swivelling metal housings.
 o=roundpart(x,y,.071,.071,.054,rubber);o.rotation_euler.x=math.pi/2;label(o,name+" tread")
 o=roundpart(x,y,.071,.038,.059,steel);o.rotation_euler.x=math.pi/2;label(o,name+" hub")
 rod(name+" swivel",(x,y,.11),(x,y,.20),.026,steel)
 block(name+" fork",x,y,.145,.10,.074,.094,plastic,.018)
 block(name+" lock pedal",x+.055,y,.115,.055,.057,.02,control,.005)
def cloth(name,x,y,z,w,d,thickness,pillow=False,roll=0):
 # Closed, softly lofted woven surface. A seam edge and slight rumple are
 # geometry, not a flat solid rectangle pretending to be textile.
 nx,ny=12,8;vertices=[];faces=[];uvs=[]
 for top in (False,True):
  for j in range(ny+1):
   for i in range(nx+1):
    u,v=2*i/nx-1,2*j/ny-1
    pinch=.08*abs(u*v)**3 if pillow else .025*abs(u*v)**3
    px=u*w*.5*(1-pinch);py=v*d*.5*(1-pinch)
    dome=max(0,1-u*u)*max(0,1-v*v)
    ripple=(.004 if pillow else .008)*math.sin(u*9+v*4)*max(0,1-v*v)
    edge_drop=0 if pillow else -.024*abs(v)**6
    shaping=thickness*(.10+.40*dome) if pillow else thickness*(.25+.15*dome)
    pz=edge_drop+ripple+(shaping if top else -shaping)
    vertices.append((px*math.cos(roll)+pz*math.sin(roll),py,-px*math.sin(roll)+pz*math.cos(roll)))
    uvs.append((i/nx,j/ny))
 n=(nx+1)*(ny+1)
 for j in range(ny):
  for i in range(nx):
   a=j*(nx+1)+i;c=a+nx+1
   faces.append((a,c,c+1,a+1));faces.append((a+n,a+n+1,c+n+1,c+n))
 perimeter=([i for i in range(nx+1)]+[j*(nx+1)+nx for j in range(1,ny+1)]+
            [ny*(nx+1)+i for i in range(nx-1,-1,-1)]+[j*(nx+1) for j in range(ny-1,0,-1)])
 for a,c in zip(perimeter,perimeter[1:]+perimeter[:1]):faces.append((a,c,c+n,a+n))
 mesh=b.data.meshes.new(name+" fabric");mesh.from_pydata(vertices,[],faces);mesh.update()
 uv=mesh.uv_layers.new()
 for face in mesh.polygons:
  face.use_smooth=True
  for li in face.loop_indices:uv.data[li].uv=uvs[mesh.loops[li].vertex_index]
 mesh.materials.append(material(linen))
 obj=b.data.objects.new(name,mesh);b.context.collection.objects.link(obj);obj.location=(x,y,z)
 return obj
def make_bed(icu):
 name="MedicalBedICU" if icu else "MedicalBed"
 b.context.scene.unit_settings.system='METRIC';b.context.scene.unit_settings.scale_length=1
 finish_materials()
 for sign in [-1,1]:
  for side in [-1,1]:
   wheel(f"Caster {sign} {side}",sign*.75,side*.303)
 for side in [-1,1]:
  block(f"Base longitudinal rail {side}",0,side*.30,.215,1.55,.067,.087,steel)
  block(f"Deck longitudinal rail {side}",0,side*.372,.51,1.84,.048,.058,steel)
 for x in [-.68,.68]:
  block(f"Base crossmember {x}",x,0,.22,.105,.64,.084,steel)
 for x in [-.43,.43]:
  block(f"Lift tower {x}",x,0,.351,.19,.31,.277,plastic,.046)
  rod(f"Lift hydraulic {x}",(x-.16,0,.24),(x+.14,0,.49),.025,steel)
 block("Central undercarriage",0,0,.295,.58,.38,.16,plastic,.045)
 # Sleeping surface: three separate support sections and visibly raised head in ICU.
 for labelname,x,length,angle in [("Head",-.62,.62,.17 if icu else .075),("Seat",-.02,.53,0),("Leg",.59,.65,0)]:
  z=.58+(.045 if labelname=="Head" and icu else .012 if labelname=="Head" else 0)
  block(labelname+" support deck",x,0,z-.075,length,.77,.045,steel,.013,angle)
  block(labelname+" wipe-clean mattress",x,0,z,length,.72,.125,vinyl,.043,angle)
  block(labelname+" stitched top seam",x,0,z+.054,length-.025,.685,.018,vinyl,.006,angle)
 # Folded cover and pillow are separate cleanable components, not a giant texture.
 cloth("Worn folded linen",.42,0,.67,.91,.70,.065)
 cloth("Linen fold edge",.02,0,.70,.105,.64,.026)
 cloth("Pillow",-.72,0,.71+(.055 if icu else 0),.34,.49,.11,True,.10 if icu else .055)
 for end in [-1,1]:
  h=.34 if end==-1 else .28
  block(f"End board {end}",end*.99,0,.66,.065,.79,h,plastic,.028)
  block(f"End board inset {end}",end*1.025,0,.66,.012,.49,h*.60,vinyl,.003)
  for side in [-1,1]:
   rod(f"End post {end} {side}",(end*.96,side*.34,.49),(end*.96,side*.34,.82),.018,steel)
  rod(f"End handle {end}",(end*.99,-.28,.85),(end*.99,.28,.85),.019,plastic)
 for side in [-1,1]:
  for x in [-.72,-.25,.40,.78]:
   rod(f"Guard pivot {side} {x}",(x,side*.397,.54),(x,side*.397,.76),.016,steel)
  if icu:
   for x in [-.48,.52]:
    block(f"Split molded ICU side panel {side} {x}",x,side*.40,.83,.51,.058,.21,plastic,.026)
    block(f"Recessed side panel grip {side} {x}",x,side*.432,.87,.32,.012,.057,rubber,.004)
  else:
   rod(f"Guard bottom {side}",(-.72,side*.40,.69),(.78,side*.40,.69),.017,steel)
   rod(f"Guard top {side}",(-.72,side*.40,.83),(.78,side*.40,.83),.021,plastic)
   for x in [-.72,-.25,.25,.78]:rod(f"Guard vertical {side} {x}",(x,side*.40,.69),(x,side*.40,.83),.012,steel)
  block(f"Control casing {side}",-.45 if icu else .68,side*.444,.80 if icu else .72,.22,.019,.095,control,.007)
  # Distinct blank screen and small recessed switches; no brand or clinical instructions.
  block(f"Control display {side}",-.49 if icu else .64,side*.455,.82 if icu else .74,.072,.007,.034,vinyl,.001)
  for i in range(3):block(f"Control key {side} {i}",(-.40 if icu else .73)+i*.033,side*.456,.80 if icu else .72,.016,.009,.017,plastic,.002)
 b.context.view_layer.update()
 parts=[o for o in b.context.scene.objects if o.type=='MESH']
 validation=validate_static_asset(name,parts,[(1.95,2.10),(.83,.93),(.78,1.00)],M,22000,report/(name+".json"))
 b.ops.object.select_all(action='SELECT');b.ops.object.join()
 o=b.context.object;o.name=name
 b.ops.object.transform_apply(location=True,rotation=True,scale=True)
 path=root/(name+".fbx")
 b.ops.export_scene.fbx(filepath=str(path),use_selection=True,object_types={'MESH'},bake_space_transform=True,bake_anim=False,
     path_mode='STRIP',global_scale=1,apply_unit_scale=True,axis_forward='-Z',axis_up='Y')
 validation["fbx_sha256"]=hashlib.sha256(path.read_bytes()).hexdigest()
 validation["fbx_bytes"]=path.stat().st_size
 import json
 (report/(name+".json")).write_text(json.dumps(validation,indent=2)+"\n")
 # Actual generated mesh preview at isometric and low-side views; render only.
 s=b.context.scene;s.render.engine='BLENDER_WORKBENCH'
 s.display.shading.light='STUDIO';s.display.shading.color_type='MATERIAL';s.display.shading.show_shadows=True
 s.display.shading.show_cavity=True;s.display.shading.cavity_type='BOTH';s.display.shading.background_type='WORLD'
 s.render.resolution_x=1000;s.render.resolution_y=720;s.render.resolution_percentage=100
 if s.world is None:s.world=b.data.worlds.new('Neutral studio')
 s.world.color=(.23,.23,.23)
 b.ops.object.camera_add();camera=b.context.object;s.camera=camera;camera.data.type='ORTHO';camera.data.ortho_scale=2.85
 for labelname,location in [("isometric",(3,-4,3.3)),("side",(-3,-4,1.8))]:
  camera.location=location;camera.rotation_euler=(Vector((0,0,.44))-camera.location).to_track_quat('-Z','Y').to_euler()
  s.render.filepath=str(report/(name+"-"+labelname+".png"));b.ops.render.render(write_still=True)
 b.ops.object.select_all(action='SELECT');b.ops.object.delete(use_global=False)
for icu in (False,True):make_bed(icu)
