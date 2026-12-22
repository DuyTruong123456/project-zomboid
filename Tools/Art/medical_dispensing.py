"""Original dispensing stock rack. Empty divided trays and worn records are non-loot dressing."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"MedicalTray":(.29,.44,.43,1),"MedicalPaper":(.75,.73,.63,1)})
def shelf():
 # Powder-coated upright frames, adjustable shelves and front labels. The
 # actual game's existing stock count and search interaction remain separate.
 for side in [-1,1]:
  for depth in [-.275,.275]:
   B("Upright",side*.408,depth,.835,.040,.045,1.67,"MedicalSteel",.004)
   B("Rubber foot",side*.408,depth,.024,.062,.074,.048,"MedicalRubber",.006)
  for z in [.12,.75,1.56]:
   B("Side tie",side*.408,0,z,.031,.59,.038,"MedicalSteel",.004)
 B("Wipe-clean rear panel",0,.295,.85,.78,.035,1.60,"MedicalPlastic",.005)
 for j,z in enumerate([.12,.47,.82,1.17,1.55]):
  B(f"Adjustable shelf {j}",0,0,z,.84,.60,.032,"MedicalPlastic",.005)
  B(f"Integrated label channel {j}",0,-.312,z+.006,.84,.026,.04,"MedicalSteel",0)
  for i in range(3):
   x=-.266+i*.266
   B(f"Faded label {j} {i}",x,-.328,z+.007,.147,.004,.022,"MedicalPaper",0)
  if j==0 or j==4:continue
  for i in range(3):
   if (j,i) in [(1,1),(3,0)]:continue
   x=-.266+i*.266;dz=z+.016
   # Truly open trays: base and four wall components, not a solid box.
   B(f"Tray floor {j} {i}",x,.015,dz+.014,.226,.45,.028,"MedicalTray",0)
   for a in [-1,1]:
    B(f"Tray side {j} {i} {a}",x+a*.105,.015,dz+.082,.016,.45,.135,"MedicalTray",.002)
   B(f"Tray rear {j} {i}",x,.234,dz+.082,.224,.016,.135,"MedicalTray",.002)
   B(f"Tray low front {j} {i}",x,-.208,dz+.040,.224,.018,.052,"MedicalTray",0)
   if j==2 and i==0:
    for k in range(3):
     B(f"Abandoned index card {k}",x+.008*k,-.06+.018*k,dz+.033+k*.006,.16,.23,.006,"MedicalPaper",0)
 # A shallow empty document holder on the upper shelf, behind its edge.
 B("Top document cradle floor",0,.032,1.58,.52,.32,.025,"MedicalTray",.002)
 for a in [-1,1]:B("Cradle upright",a*.248,.032,1.629,.024,.32,.117,"MedicalTray",.002)
 B("Cradle backing",0,.18,1.629,.52,.024,.117,"MedicalTray",.002)
export("MedicalDispensingRack",lambda:centered(shelf),[(.85,.90),(.64,.67),(1.67,1.70)],["MedicalSteel","MedicalRubber","MedicalPlastic","MedicalTray","MedicalPaper"],7500)
