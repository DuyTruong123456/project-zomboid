"""Original articulated operating table and overhead exam-light appearance."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"MedicalVinyl":(.22,.32,.34,1),"MedicalLampDiffuser":(.77,.83,.81,1)})
def rod(n,a,c,r,m):
 a,c=Vector(a),Vector(c);v=c-a
 o=roundpart(*((a+c)/2),r,v.length,m);o.rotation_mode='QUATERNION';o.rotation_quaternion=v.to_track_quat('Z','Y');o.name=n;mat(m)
def table():
 # Mobile base and central lift column; the upper surface is an actual
 # set of separate support sections. Cosmetic mechanism only.
 B("Central base",0,0,.10,1.08,.52,.18,"MedicalPlastic",.055)
 for x in [-.43,.43]:
  for y in [-.19,.19]:
   o=roundpart(x,y,.05,.05,.041,"MedicalRubber");o.rotation_euler.x=math.pi/2;o.name=f"Wheel {x} {y}";mat("MedicalRubber")
 for side in [-1,1]:
  B(f"Stabilizer plate {side}",side*.48,0,.17,.16,.54,.047,"MedicalSteel",.008)
 B("Central lift column",0,0,.365,.32,.32,.38,"MedicalSteel",.025)
 for i in range(6):B(f"Lift bellows {i}",0,0,.24+i*.048,.36,.35,.027,"MedicalRubber",.005)
 B("Articulation carriage",0,0,.60,.67,.35,.13,"MedicalSteel",.025)
 for x,length in [(-.77,.42),(-.27,.53),(.25,.47),(.72,.50)]:
  B(f"Support section {x}",x,0,.690,length,.57,.07,"MedicalSteel",.012)
  B(f"Sanitizable pad {x}",x,0,.759,length-.025,.53,.11,"MedicalVinyl",.026)
 for side in [-1,1]:
  rod(f"Accessory rail {side}",(-.88,side*.302,.68),(.90,side*.302,.68),.021,"MedicalSteel")
  for x in [-.75,.72]:rod(f"Rail mount {side} {x}",(x,side*.28,.655),(x,side*.302,.683),.017,"MedicalSteel")
 B("Foot control housing",.27,0,.18,.17,.19,.048,"MedicalControl",.008)
def disc(name,x,y,z,radius,depth,material_name,segments=32):
 b.ops.mesh.primitive_cylinder_add(vertices=segments,radius=radius,depth=depth,location=(x,y,z))
 obj=b.context.object;obj.name=name;obj.data.materials.append(mat(material_name))
 for face in obj.data.polygons:
  face.use_smooth=abs(face.normal.z)<.5
 return obj
def operating_light():
 # A broad round diffuse light, closed ceiling mount and articulated arm,
 # not a clinical device or functional blueprint.
 disc("Rounded light housing",0,0,.08,.34,.13,"MedicalPlastic")
 disc("Inset lens surround",0,0,.020,.315,.024,"MedicalControl")
 disc("Diffuse lens",0,0,.014,.297,.022,"MedicalLampDiffuser")
 for i in range(6):
  angle=i*math.tau/6;x=.20*math.cos(angle);y=.20*math.sin(angle)
  disc(f"Recessed diffuser {i}",x,y,.004,.054,.008,"MedicalLampDiffuser",24)
 for side in [-1,1]:
  rod(f"Retaining handle {side}",(-.12,side*.30,.08),(.12,side*.30,.08),.018,"MedicalSteel")
 rod("Light head spindle",(0,0,.146),(0,0,.265),.045,"MedicalSteel")
 rod("Pendant arm",(0,0,.265),(.54,0,.43),.038,"MedicalSteel")
 rod("Secondary arm",(.54,0,.43),(.68,0,.51),.04,"MedicalPlastic")
 disc("Ceiling plate",.68,0,.54,.10,.060,"MedicalSteel")
export("MedicalOperatingTable",lambda:centered(table),[(1.94,2.00),(.62,.67),(.79,.83)],["MedicalPlastic","MedicalRubber","MedicalSteel","MedicalVinyl","MedicalControl"],4000)
# The offset articulated ceiling arm is intentionally asymmetric; compensate
# center using the actual geometry before verifying its floor-centred origin.
def centered_light():
 operating_light();b.context.view_layer.update()
 objs=[o for o in b.context.scene.objects if o.type=="MESH"]
 pts=[o.matrix_world@v.co for o in objs for v in o.data.vertices]
 mid=Vector(((min(v.x for v in pts)+max(v.x for v in pts))/2,(min(v.y for v in pts)+max(v.y for v in pts))/2,min(v.z for v in pts)))
 for o in objs:o.location-=mid
export("MedicalOperatingLight",centered_light,[(1.10,1.14),(.67,.70),(.56,.60)],["MedicalPlastic","MedicalLampDiffuser","MedicalSteel","MedicalControl"],2500)
