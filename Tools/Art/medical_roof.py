"""Original flat institutional roof, coping, entrance canopy, and rooftop plant."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"MedicalRoofSurface":(.23,.26,.25,1),"MedicalRoofSeam":(.16,.19,.19,1),
          "MedicalExteriorBase":(.39,.43,.42,1),"MedicalExteriorPanel":(.65,.68,.62,1)})
def roof():
 B("Structural deck",0,0,.07,8,8,.14,"MedicalExteriorBase",.015)
 for i in range(8):
  B(f"Roof membrane strip {i}",-3.5+i,0,.151,.992,7.98,.023,"MedicalRoofSurface",.003)
  if i<7:B(f"Sealed membrane seam {i}",-3+i,0,.166,.026,7.88,.008,"MedicalRoofSeam",.001)
 for side in [-1,1]:
  for x in [-2.8,2.8]:
   B(f"Flashing drain {x} {side}",x,side*3.59,.168,.32,.32,.029,"MedicalSteel")
   for j in range(5):B(f"Drain grille {x} {side} {j}",x-.115+j*.057,side*3.59,.185,.024,.26,.012,"MedicalRoofSeam",.001)
def parapet():
 B("Parapet masonry",0,0,.182,8,.235,.364,"MedicalExteriorPanel",.009)
 B("Standing seam metal coping",0,0,.384,8,.31,.048,"MedicalSteel",.009)
 for i in range(7):B(f"Coping seam {i}",-3+i,0,.412,.018,.31,.010,"MedicalRoofSeam",.001)
def canopy():
 B("Structural entrance canopy",0,0,.31,4.4,1.55,.12,"MedicalSteel",.013)
 B("Metal roof sheet",0,0,.382,4.4,1.55,.033,"MedicalRoofSurface",.006)
 for i in range(7):B(f"Raised roof seam {i}",-1.90+i*.633,0,.407,.022,1.50,.024,"MedicalRoofSeam",.003)
 for side in [-1,1]:
  B(f"Long edge fascia {side}",0,side*.762,.28,4.4,.069,.185,"MedicalExteriorPanel",.008)
  B(f"End fascia {side}",side*2.18,0,.28,.066,1.55,.185,"MedicalExteriorPanel",.008)
  # End struts within the overhead assembly; no ground posts obstruct the door.
  for y in [-.67,.67]:B(f"End mounting plate {side} {y}",side*2.0,y,.085,.12,.12,.17,"MedicalSteel")
  rodname=f"End brace {side}"
  a,c=Vector((side*2.0,-.65,.085)),Vector((side*2.0,.65,.28));v=c-a
  obj=roundpart(*((a+c)/2),.035,v.length,"MedicalSteel");obj.rotation_mode='QUATERNION';obj.rotation_quaternion=v.to_track_quat('Z','Y');obj.name=rodname
  B(f"Under edge stiffener {side}",side*2.0,0,.215,.075,1.33,.08,"MedicalSteel",.006)
def hvac():
 for side in [-1,1]:B(f"Equipment skid {side}",0,side*.30,.07,1.48,.12,.14,"MedicalExteriorBase",.010)
 B("Service equipment casing",0,0,.45,1.34,.86,.67,"MedicalExteriorPanel",.025)
 B("Removable maintenance cover",0,-.442,.48,1.21,.036,.53,"MedicalSteel",.012)
 B("Recessed intake grille",-.22,-.467,.44,.62,.018,.38,"MedicalControl",.012)
 for i in range(8):B(f"Intake louver {i}",-.22,-.482,.276+i*.046,.59,.026,.019,"MedicalSteel",.004)
 B("Access door",.43,-.467,.44,.32,.021,.43,"MedicalExteriorPanel",.008)
 B("Access latch",.47,-.484,.44,.025,.022,.065,"MedicalControl",.003)
 B("Rear exhaust service panel",0,.460,.46,1.22,.063,.48,"MedicalControl",.008)
 for i in range(3):B(f"Rear raised vent rib {i}",-.38+i*.38,.494,.46,.022,.014,.42,"MedicalSteel",.003)

 for x in [-.36,.36]:
  Cname=f"Fan rim {x}";obj=roundpart(x,0,.797,.25,.033,"MedicalSteel");obj.name=Cname
  obj=roundpart(x,0,.817,.215,.035,"MedicalControl");obj.name=f"Recessed fan {x}"
  for i in range(4):
   ang=i*math.tau/4
   blade=B(f"Protective grille {x} {i}",x+.1*math.cos(ang),.1*math.sin(ang),.842,.21,.021,.016,"MedicalSteel",.002);blade.rotation_euler.z=ang
  obj=roundpart(x,0,.846,.047,.028,"MedicalSteel");obj.name=f"Fan grille center {x}"
export("MedicalRoof",lambda:centered(roof),[(7.99,8.01),(7.99,8.01),(.18,.22)],["MedicalExteriorBase","MedicalRoofSurface","MedicalRoofSeam","MedicalSteel"],6500)
export("MedicalParapet",lambda:centered(parapet),[(7.99,8.01),(.30,.32),(.41,.43)],["MedicalExteriorPanel","MedicalSteel","MedicalRoofSeam"],1800)
export("MedicalCanopy",lambda:centered(canopy),[(4.39,4.44),(1.55,1.61),(.41,.44)],["MedicalSteel","MedicalRoofSurface","MedicalRoofSeam","MedicalExteriorPanel"],3500)
export("MedicalRoofPlant",lambda:centered(hvac),[(1.47,1.49),(.96,1.00),(.85,.87)],["MedicalExteriorBase","MedicalExteriorPanel","MedicalSteel","MedicalControl"],3500)
