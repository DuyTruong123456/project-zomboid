"""Original Willow Academy classroom and library fittings; all existing fixture bounds."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"SchoolLaminate":(.46,.56,.50,1),"SchoolBirch":(.63,.52,.35,1),"SchoolSteel":(.39,.45,.43,1),"SchoolRubber":(.14,.17,.16,1),"SchoolPlastic":(.30,.48,.38,1)})
def desk():
 B("Rounded laminate writing top",0,0,.786,.875,.638,.062,"SchoolBirch",.021)
 B("Writing surface edge band",0,0,.762,.877,.640,.021,"SchoolLaminate",.006)
 for x in [-.375,.375]:
  for y in [-.228,.228]:
   B("Powder-coated classroom leg",x,y,.358,.042,.042,.716,"SchoolSteel",.006)
   B("Quiet rubber foot",x,y,.018,.056,.056,.036,"SchoolRubber",.006)
  B("Side cross bracing",x,0,.655,.044,.49,.048,"SchoolSteel",.006)
 B("Rear under-desk modesty",0,.261,.598,.735,.04,.249,"SchoolLaminate",.009)
 B("Under-desk tray upper panel",0,0,.685,.73,.57,.035,"SchoolSteel",.006)
 for x in [-.35,.35]:B("Independent tray slide guide",x,0,.507,.035,.51,.035,"SchoolSteel",.004)
def tray():
 B("Tray bottom",0,0,.02,.66,.418,.04,"SchoolSteel",.006)
 B("Student drawer front",0,-.203,.085,.735,.046,.14,"SchoolLaminate",.010)
 B("Drawer book stop",0,.197,.072,.66,.032,.113,"SchoolSteel",.005)
 for x in [-.314,.314]:B("Drawer sides",x,0,.073,.034,.42,.106,"SchoolSteel",.005)
 B("Recessed pull",0,-.229,.09,.24,.027,.044,"SchoolRubber",.007)
def chair():
 for x in [-.193,.193]:
  for y in [-.204,.194]:
   B("Tubular classroom chair leg",x,y,.196,.035,.035,.392,"SchoolSteel",.006)
   B("Quiet foot cap",x,y,.015,.048,.048,.030,"SchoolRubber",.004)
  B("Seat support tube",x,0,.397,.04,.46,.04,"SchoolSteel",.006)
  B("Back support rod",x,.222,.622,.036,.054,.43,"SchoolSteel",.005)
 B("Rounded molded seat",0,-.025,.438,.475,.478,.068,"SchoolPlastic",.026)
 B("Molded classroom back",0,.230,.735,.47,.091,.255,"SchoolPlastic",.029)
 B("Hand grip molding",0,.207,.825,.18,.032,.03,"SchoolLaminate",.006)
def library():
 for x in [-.414,.414]:B("Durable library plywood end",x,0,.881,.048,.635,1.762,"SchoolBirch",.009)
 B("Shelf backing",0,.291,.87,.81,.046,1.68,"SchoolLaminate",.007)
 for z in [.10,.46,.82,1.18,1.54,1.74]:
  B("Shelf board",0,0,z,.802,.631,.049,"SchoolBirch",.009)
  B("Edge label strip",0,-.306,z,.79,.025,.04,"SchoolLaminate",.004)
 for x in [-.3,.3]:
  for z in [.47,1.19]:B("Fixed low bookend",x,.018,z+.071,.035,.32,.102,"SchoolSteel",.006)
 B("Upper library index label",0,-.312,1.71,.35,.014,.045,"SchoolPlastic",.004)
export("SchoolStudentDesk",lambda:centered(desk),[(.87,.88),(.63,.65),(.81,.84)],["SchoolBirch","SchoolLaminate","SchoolSteel","SchoolRubber"],2000)
export("DrawerSchoolDesk",lambda:centered(tray),[(.73,.75),(.44,.48),(.15,.17)],["SchoolSteel","SchoolLaminate","SchoolRubber"],1000)
export("SchoolClassroomChair",lambda:centered(chair),[(.47,.52),(.49,.58),(.85,.88)],["SchoolSteel","SchoolRubber","SchoolPlastic","SchoolLaminate"],2000)
export("SchoolLibraryShelf",lambda:centered(library),[(.87,.89),(.63,.66),(1.75,1.80)],["SchoolBirch","SchoolLaminate","SchoolSteel","SchoolPlastic"],2700)
