"""Clinical workstation, independent drawer, vinyl chair and true recessed wash basin."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"MedicalCeramic":(.83,.85,.80,1),"MedicalWorktop":(.51,.61,.60,1),"MedicalVinyl":(.23,.40,.43,1)})
def tube(n,a,c,r,m):
 a,c=Vector(a),Vector(c);v=c-a
 o=roundpart(*((a+c)/2),r,v.length,m);o.rotation_mode='QUATERNION';o.rotation_quaternion=v.to_track_quat('Z','Y');o.name=n;mat(m);return o
def desk():
 B("Rounded laminate worktop",0,0,.813,.88,.64,.055,"MedicalWorktop",.024)
 B("Front modesty panel",0,.275,.43,.83,.055,.73,"MedicalPlastic",.012)
 for side in [-1,1]:
  B(f"Side panel {side}",side*.408,0,.407,.042,.61,.76,"MedicalPlastic",.010)
  B(f"Foot trim {side}",side*.405,0,.022,.071,.59,.044,"MedicalSteel")
 B("Drawer runner left",-.365,-.02,.445,.035,.47,.032,"MedicalSteel",.003)
 B("Drawer runner right",.365,-.02,.445,.035,.47,.032,"MedicalSteel",.003)
 B("Storage upper cover",0,-.045,.692,.81,.53,.040,"MedicalPlastic",.006)
 B("Cable trim",0,.289,.779,.45,.035,.044,"MedicalRubber",.006)
def drawer():
 B("Storage drawer base",0,0,.025,.71,.43,.05,"MedicalSteel")
 B("Drawer front",0,-.215,.123,.79,.048,.205,"MedicalPlastic",.012)
 B("Drawer rear",0,.196,.12,.71,.035,.17,"MedicalSteel",.004)
 for side in [-1,1]:B(f"Drawer side {side}",side*.34,0,.115,.035,.43,.18,"MedicalSteel",.004)
 B("Inset handle",0,-.246,.124,.28,.045,.034,"MedicalControl",.008)
def chair():
 for side in [-1,1]:
  for y in [-.205,.205]:
   tube(f"Chair leg {side} {y}",(side*.196,y,.039),(side*.20,y,.432),.020,"MedicalSteel")
   o=roundpart(side*.196,y,.022,.029,.044,"MedicalRubber");o.name=f"Rubber foot {side} {y}";mat("MedicalRubber")
  tube(f"Back upright {side}",(side*.20,.205,.43),(side*.20,.236,.81),.018,"MedicalSteel")
  tube(f"Underseat tie {side}",(side*.20,-.205,.35),(side*.20,.205,.35),.014,"MedicalSteel")
 B("Contoured vinyl seat",0,0,.466,.50,.49,.105,"MedicalVinyl",.035)
 B("Contoured vinyl back",0,.237,.72,.47,.084,.30,"MedicalVinyl",.034)
 B("Seat beneath pan",0,0,.411,.45,.445,.035,"MedicalSteel",.007)
def basin():
 B("Ceramic support pedestal",0,.115,.385,.31,.31,.77,"MedicalCeramic",.065)
 # Closed curved solid shell with a genuinely recessed bowl, not a flat
 # dark rectangle. The inner and outer rings join around the real rim.
 n=32;verts=[];faces=[]
 for rx,ry,z in [(.17,.115,.735),(.39,.277,.905),(.36,.247,.926),(.32,.205,.922),(.225,.134,.830),(.055,.036,.805)]:
  for i in range(n):
   a=i*math.tau/n;verts.append((rx*math.cos(a),ry*math.sin(a)-.018,z))
 for ring in range(5):
  for i in range(n):a=ring*n+i;b0=ring*n+(i+1)%n;faces.append((a,b0,b0+n,a+n))
 faces.append(tuple(reversed(range(n))));faces.append(tuple(range(5*n,6*n)))
 mesh=b.data.meshes.new("Recessed ceramic bowl");mesh.from_pydata(verts,[],faces);mesh.update()
 uv=mesh.uv_layers.new()
 for face in mesh.polygons:
  face.use_smooth=True;axis=max(range(3),key=lambda i:abs(face.normal[i]));u,v=[i for i in range(3) if i!=axis]
  for li in face.loop_indices:
   p=mesh.vertices[mesh.loops[li].vertex_index].co;uv.data[li].uv=(p[u],p[v])
 mesh.materials.append(mat("MedicalCeramic"));obj=b.data.objects.new("Ceramic basin shell",mesh);b.context.collection.objects.link(obj)
 o=roundpart(0,-.018,.817,.04,.018,"MedicalSteel");o.name="Drain plate";mat("MedicalSteel")
 for i in range(5):B(f"Drain slot {i}",-.023+i*.011,-.018,.827,.005,.055,.004,"MedicalRubber",.001)
 B("Back fitting deck",0,.24,.90,.67,.115,.065,"MedicalCeramic",.019)
 tube("Faucet pedestal",(0,.237,.93),(0,.237,1.113),.028,"MedicalSteel")
 tube("Faucet spout",(0,.237,1.113),(0,.017,1.113),.023,"MedicalSteel")
 tube("Faucet curved end",(0,.017,1.113),(0,-.018,1.075),.021,"MedicalSteel")
 tube("Blank lever",(0,.237,1.11),(.105,.237,1.11),.014,"MedicalSteel")
export("MedicalReceptionDesk",lambda:centered(desk),[(.87,.89),(.63,.65),(.83,.85)],["MedicalWorktop","MedicalPlastic","MedicalSteel","MedicalRubber"],2200)
export("DrawerMedicalReception",lambda:centered(drawer),[(.78,.80),(.45,.53),(.22,.24)],["MedicalSteel","MedicalPlastic","MedicalControl"],1200)
export("MedicalWaitingChair",lambda:centered(chair),[(.49,.52),(.50,.59),(.86,.90)],["MedicalSteel","MedicalRubber","MedicalVinyl"],2500)
export("MedicalWashBasin",lambda:centered(basin),[(.77,.80),(.55,.63),(1.11,1.15)],["MedicalCeramic","MedicalSteel","MedicalRubber"],2500)
