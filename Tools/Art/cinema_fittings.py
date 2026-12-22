"""Original textile cinema seat, compact booth projector, and screen surround geometry."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"CinemaFabric":(.42,.17,.22,1),"CinemaShell":(.18,.15,.18,1),"CinemaSteel":(.39,.41,.42,1),"CinemaRubber":(.16,.15,.16,1),"CinemaLens":(.23,.37,.42,1),"CinemaCurtain":(.30,.12,.16,1)})
def seat():
 # Actual molded seat support, not painted chairs. Armrests, back, upholstery and
 # mounting bolts stay inside the authored chair's .52 x .65 metre footprint.
 B("Anchored floor plate",0,0,.025,.46,.44,.05,"CinemaSteel",.008)
 for x in [-.206,.206]:
  B("Seat pedestal",x,0,.275,.05,.38,.49,"CinemaShell",.009)
  B("Armrest",x,-.02,.593,.074,.48,.075,"CinemaShell",.016)
  B("Cushioned armrest top",x,-.02,.632,.074,.40,.035,"CinemaFabric",.012)
 B("Seat underside shell",0,-.03,.443,.382,.45,.072,"CinemaShell",.018)
 B("Rounded seat upholstery",0,-.065,.502,.398,.441,.112,"CinemaFabric",.045)
 back=B("Sculpted upholstered back",0,.227,.795,.429,.135,.456,"CinemaFabric",.045);back.rotation_euler.x=-.11
 B("Protective rear shell",0,.278,.790,.435,.035,.451,"CinemaShell",.014)
 for x in [-.16,.16]:B("Back side stitch",x,.156,.813,.014,.016,.33,"CinemaFabric",.002)
def projector():
 # Original nonbranded closed casing with lens, cooling grille and simple
 # equipment feet. No real operating or calibration instructions.
 B("Projector casing",0,0,.19,.59,.46,.34,"CinemaShell",.025)
 for x in [-.23,.23]:
  for y in [-.17,.17]:B("Equipment foot",x,y,.025,.075,.075,.05,"CinemaRubber",.008)
 B("Frontal lens surround",-.13,-.228,.205,.28,.034,.25,"CinemaSteel",.015)
 C("Lens bezel",-.13,-.254,.205,.113,.045,"CinemaShell")
 C("Recessed projection glass",-.13,-.281,.205,.086,.013,"CinemaLens")
 B("Blank control face",.153,-.236,.224,.22,.027,.19,"CinemaSteel",.009)
 for i in range(4):B("Small closed button",.103+i*.033,-.256,.203,.021,.012,.023,"CinemaRubber",.003)
 for z in [.11,.19,.27]:
  for i in range(6):B("Cooling grille",.297,-.16+i*.062,z,.008,.037,.025,"CinemaRubber",0)
 B("Carry recess",.10,0,.362,.235,.067,.023,"CinemaRubber",.005)
def surround():
 # The live original screen surface remains independent from this visual frame.
 for x in [-3.54,3.54]:
  B("Fabric covered vertical surround",x,0,1.025,.22,.15,2.05,"CinemaShell",.010)
 for z in [.082,1.968]:
  B("Screen surround horizontal",0,0,z,7.3,.15,.164,"CinemaShell",.009)
 for i in range(20):
  x=-3.45+i*.363
  B("Valance fold",x,-.066,1.981,.29,.095,.138,"CinemaCurtain",.007)
 for side in [-1,1]:
  for i in range(4):
   B("Side fabric fold",side*(3.46+i*.04),-.071-(i%2)*.025,1.025,.052,.11,1.78,"CinemaCurtain",.006)
export("CinemaAuditoriumSeat",lambda:centered(seat),[(.48,.52),(.59,.65),(1.01,1.04)],["CinemaFabric","CinemaShell","CinemaSteel"],2200)
export("CinemaProjector",lambda:centered(projector),[(.59,.61),(.50,.54),(.36,.39)],["CinemaShell","CinemaRubber","CinemaSteel","CinemaLens"],2600)
export("CinemaScreenSurround",lambda:centered(surround),[(7.29,7.31),(.20,.25),(2.04,2.06)],["CinemaShell","CinemaCurtain"],3900)
