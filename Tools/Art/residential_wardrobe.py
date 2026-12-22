"""Original fitted domestic wardrobe and its real single hinged panel.
Fixed interior clothing silhouettes are worn visual dressing, not added inventory."""
from pathlib import Path
import math,bmesh
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"ResidenceWardrobeWood":(.47,.34,.24,1),"ResidenceWardrobePanel":(.61,.47,.32,1),
          "ResidenceApplianceSteel":(.54,.57,.56,1),"ResidenceApplianceTrim":(.27,.29,.28,1),
          "ResidenceWardrobeFabricA":(.36,.42,.36,1),"ResidenceWardrobeFabricB":(.42,.40,.31,1),
          "ResidenceWardrobeFabricC":(.40,.41,.46,1)})
wood="ResidenceWardrobeWood";panel="ResidenceWardrobePanel";steel="ResidenceApplianceSteel";trim="ResidenceApplianceTrim"
fabric=("ResidenceWardrobeFabricA","ResidenceWardrobeFabricB","ResidenceWardrobeFabricC")
def bar(name,x,y,z,r,length,m):
 o=roundpart(x,y,z,r,length,m);o.name=name;mat(m);return o
def rod(name,a,c,r,m):
 a=Vector(a);c=Vector(c);o=bar(name,*((a+c)/2),r,(c-a).length,m);o.rotation_euler=(c-a).to_track_quat('Z','Y').to_euler()
def garment(x,y,z,width,depth,m,style):
 # Distinct closed cloth lofts, including short jackets and longer coats.
 # Vary silhouette and length while keeping actual inventory unchanged.
 low=(.65,.82,.55,.70,.60)[style];high=1.39
 rings=[(low,.68,.84),(low+.045,.86,.97),(1.12,.89,.87),
        (1.30,.90,1.0),(high,.61,.70)]
 n=16;verts=[];faces=[]
 for i,(h,w,d) in enumerate(rings):
  for k in range(n):
   a=k*math.tau/n
   fold=1+.08*math.cos(3*a+style*.85+i*.5)
   verts.append((x+math.cos(a)*width*.5*w*fold,y+math.sin(a)*depth*.5*d,h))
 for i in range(len(rings)-1):
  for k in range(n):
   q=(k+1)%n;faces.append((i*n+k,i*n+q,(i+1)*n+q,(i+1)*n+k))
 for i in (0,len(rings)-1):
  c=len(verts);verts.append((x,y,rings[i][0]))
  for k in range(n):faces.append((c,i*n+k,i*n+(k+1)%n))
 mesh=b.data.meshes.new("Closed draped garment");mesh.from_pydata(verts,[],faces);mesh.update()
 bm=bmesh.new();bm.from_mesh(mesh);bmesh.ops.recalc_face_normals(bm,faces=bm.faces);bm.to_mesh(mesh);bm.free()
 mesh.materials.append(mat(m));uv=mesh.uv_layers.new(name="UVMap")
 for p in mesh.polygons:
  p.use_smooth=len(p.vertices)==4
  for k,j in enumerate(p.loop_indices):uv.data[j].uv=((k==1 or k==2)*.21,(k>=2)*.21) if len(p.loop_indices)==4 else ((0,.21,0)[k],(0,0,.21)[k])
 ob=b.data.objects.new("Weathered garment",mesh);b.context.collection.objects.link(ob)
 for side in (-1,1):
  h=(.35,.24,.48,.32,.44)[style]
  sleeve=B("Folded sleeve",x,y+side*depth*.37,1.24-h*.5,width*.72,.070,h,m,.025)
  sleeve.rotation_euler.x=side*.16
 B("Collapsed collar",x,y,1.414,width*.71,.11,.045,m,.009)
 rod("Visible hanger shoulder",(x,y-depth*.38,1.36),(x,y,1.49),.009,wood)
 rod("Visible hanger shoulder",(x,y+depth*.38,1.36),(x,y,1.49),.009,wood)
 rod("Hanger stem",(x,y,1.49),(x,y,1.64),.007,steel)
def cabinet():
 for side in (-1,1):
  B("Solid upright",side*.542,0,.94,.066,.65,1.88,wood,.014)
  B("Framed facing",side*.535,-.303,.94,.083,.044,1.79,panel,.008)
 B("Paneled back",0,.292,.94,1.01,.052,1.78,wood,.009)
 B("Base",0,0,.074,1.15,.65,.148,wood,.015)
 B("Crown top",0,0,1.84,1.15,.65,.080,panel,.018)
 B("Interior bottom",0,-.005,.174,1.01,.58,.036,panel,.006)
 B("Storage shelf",0,-.005,.381,1.01,.58,.037,panel,.006)
 B("Upper storage shelf",0,-.005,1.734,1.01,.58,.038,panel,.006)
 rod("Hanging rail",(-.50,0,1.64),(.50,0,1.64),.016,steel)
 for i,x in enumerate((-.37,-.185,0,.185,.37)):
  garment(x,0,1.04,.118,.37,fabric[i%3],i)
 # Binding/fitted hinges separate from door visual. No additional interactables.
 for z in (.33,1.55):B("Fixed hinge plate",-.512,-.296,z,.072,.047,.10,steel,.005)
def door():
 B("Single real swinging wooden door",0,0,.94,1.15,.062,1.88,wood,.023)
 for z in (.29,1.19):
  height=.37 if z<.5 else 1.33
  B("Recessed raised panel",0,-.036,z,.97,.026,height,panel,.014)
  for x in (-.48,.48):B("Vertical panel border",x,-.047,z,.038,.034,height,wood,.005)
  for dy in (-1,1):B("Horizontal border",0,-.047,z+dy*(height*.5-.016),.98,.034,.037,wood,.006)
 for z in (.85,1.06):B("Handle bracket",.438,-.060,z,.066,.050,.045,steel,.006)
 B("Worn handle",.438,-.087,.955,.038,.046,.25,steel,.009)
 B("Blank key escutcheon",.435,-.054,.77,.057,.025,.073,trim,.008)
export("ResidenceWardrobe",lambda:centered(cabinet),[(1.14,1.16),(.64,.66),(1.87,1.89)],[wood,panel,steel,*fabric],8500)
export("ResidenceWardrobeDoor",lambda:centered(door),[(1.14,1.16),(.13,.16),(1.87,1.89)],[wood,panel,steel,trim],3500)
