"""Original clinical bedside/staff storage cabinet with an independent sliding drawer."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"MedicalWorktop":(.51,.61,.60,1)})
def bedside():
 # Rounded wipe-clean top, back and two real side supports.
 B("Rounded laminate top",0,0,.791,.88,.64,.062,"MedicalWorktop",.022)
 B("Powder coated rear",0,.277,.438,.814,.050,.65,"MedicalPlastic",.008)
 for side in [-1,1]:
  B("Rounded cabinet side",side*.407,0,.448,.046,.59,.657,"MedicalPlastic",.012)
  B("Drawer guide",side*.364,-.016,.443,.033,.515,.034,"MedicalSteel",.004)
 B("Underbody plate",0,0,.101,.828,.565,.060,"MedicalSteel",.008)
 B("Recessed lower panel",0,-.285,.249,.806,.036,.263,"MedicalPlastic",.012)
 B("Lower panel handle",0,-.310,.299,.236,.024,.031,"MedicalControl",.007)
 B("Upper drawer support",0,.004,.401,.786,.53,.027,"MedicalSteel",.005)
 B("Top drawer divider",0,-.015,.702,.792,.52,.036,"MedicalPlastic",.004)
 # Four low swivel caster wheels are genuine cylinders on compact yokes.
 for i,x in enumerate([-.337,.337]):
  for j,y in enumerate([-.211,.211]):
   B("Caster yoke",x,y,.076,.073,.070,.071,"MedicalSteel",.005)
   wheel=roundpart(x,y,.047,.046,.036,"MedicalRubber");wheel.name=f"Caster wheel {i} {j}";wheel.rotation_euler.y=1.5707963;mat("MedicalRubber")
   hub=roundpart(x,y,.047,.022,.042,"MedicalSteel");hub.name=f"Wheel hub {i} {j}";hub.rotation_euler.y=1.5707963;mat("MedicalSteel")
export("MedicalBedsideCabinet",lambda:centered(bedside),[(.87,.90),(.63,.66),(.80,.84)],["MedicalWorktop","MedicalPlastic","MedicalSteel","MedicalControl","MedicalRubber"],3400)
