"""Original fitted domestic shower tray, period hardware and folded privacy cloth.
Dry visual detail only: the actual Wash action and finite water policy are unchanged."""
import math,bmesh
from pathlib import Path
from mathutils import Vector
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"ResidencePorcelain":(.83,.82,.75,1),"ResidencePorcelainInner":(.66,.69,.64,1),
          "ResidenceApplianceSteel":(.54,.57,.56,1),"ResidenceApplianceTrim":(.27,.29,.28,1),
          "ResidenceShowerTile":(.67,.68,.61,1),"ResidenceShowerCloth":(.48,.55,.52,1)})
por="ResidencePorcelain";inside="ResidencePorcelainInner";steel="ResidenceApplianceSteel";trim="ResidenceApplianceTrim";tile="ResidenceShowerTile";cloth="ResidenceShowerCloth"
def ring(rx,ry,a):
 c=math.cos(a);s=math.sin(a)
 return rx*math.copysign(abs(c)**.44,c),ry*math.copysign(abs(s)**.44,s)
def tray():
 n=32;v=[];faces=[];idx=[]
 rings=[(.43,.42,.015),(.445,.44,.045),(.445,.44,.114),(.372,.367,.114),(.365,.36,.084),(.338,.333,.064)]
 for rx,ry,z in rings:
  for k in range(n):
   x,y=ring(rx,ry,k*math.tau/n);v.append((x,y,z))
 for i in range(len(rings)-1):
  for k in range(n):
   q=(k+1)%n;faces.append((i*n+k,i*n+q,(i+1)*n+q,(i+1)*n+k));idx.append(0 if i<3 else 1)
 for i in (0,len(rings)-1):
  c=len(v);v.append((0,0,rings[i][2]))
  for k in range(n):faces.append((c,i*n+k,i*n+(k+1)%n));idx.append(0 if i==0 else 1)
 mesh=b.data.meshes.new("Closed shower tray shell");mesh.from_pydata(v,[],faces);mesh.update()
 bm=bmesh.new();bm.from_mesh(mesh);bmesh.ops.recalc_face_normals(bm,faces=bm.faces);bm.to_mesh(mesh);bm.free()
 for m in (por,inside):mesh.materials.append(mat(m))
 uv=mesh.uv_layers.new(name="UVMap")
 for p in mesh.polygons:
  p.material_index=idx[p.index]
  for k,j in enumerate(p.loop_indices):uv.data[j].uv=((k==1 or k==2)*.29,(k>=2)*.29) if len(p.loop_indices)==4 else ((0,.29,0)[k],(0,0,.29)[k])
 obj=b.data.objects.new("Actual recessed nonslip shower tray",mesh);b.context.collection.objects.link(obj)
def vertical(name,x,y,z,r,length,m):
 o=roundpart(x,y,z,r,length,m);o.name=name;mat(m);return o
def rod(name,a,c,r,m):
 a=Vector(a);c=Vector(c);o=vertical(name,*((a+c)/2),r,(c-a).length,m);o.rotation_euler=(c-a).to_track_quat('Z','Y').to_euler()
def fixture():
 tray()
 B("Rear damp grout support",0,.403,1.046,.86,.055,1.88,trim,.008)
 for row in range(6):
  for col in range(3):
   B("Individual aged wall tile",-.28+col*.28,.367,.267+row*.307,.275,.031,.301,tile,.002)
 vertical("Dry drain cover",.04,.05,.072,.055,.011,steel)
 for x,y in ((.025,0),(-.025,0),(0,.025),(0,-.025)):
  vertical("Drain slots",.04+x,.05+y,.080,.007,.004,trim)
 rod("Riser upright",(.12,.30,.92),(.12,.30,1.89),.017,steel)
 rod("Overhead arm",(.12,.30,1.89),(.12,.025,1.89),.018,steel)
 vertical("Shower rose",.12,.025,1.865,.105,.035,steel)
 vertical("Dark nozzle face",.12,.025,1.843,.092,.012,trim)
 for k in range(8):
  a=k*math.tau/8;vertical("Capped decorative nozzle",.12+.056*math.cos(a),.025+.056*math.sin(a),1.835,.005,.006,steel)
 B("Dry mixer escutcheon",0,.318,1.01,.235,.047,.13,steel,.013)
 for x in (-.075,.075):
  C("Capped control knob",x,.277,1.01,.038,.05,trim)
 B("Soap recess",-.275,.306,1.27,.18,.12,.036,steel,.007)
 B("Old soap dish insert",-.275,.286,1.295,.15,.09,.017,por,.005)
 # The partial folded curtain runs along one side, leaving the original
 # front approach and the head/tray visible; not a new obstacle.
 rod("Privacy rail",(-.385,.37,2.008),(-.385,-.36,2.008),.014,steel)
 for k in range(5):
  y=.25-k*.045;x=-.365+(.022 if k%2 else -.023)
  B("Folded dry curtain",x,y,1.02,.038,.063,1.78,cloth,.012)
  rod("Fixed curtain hanger",(x,y,1.90),(-.385,y,2.008),.009,steel)
export("ResidenceShower",lambda:centered(fixture),[(.88,.90),(.87,.89),(2.00,2.03)],[por,inside,steel,trim,tile,cloth],6500)
