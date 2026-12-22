"""Original dormant baggage transfer fixture with accessible service compartment."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"AirportLaminate":(.55,.61,.62,1),"AirportSteel":(.48,.53,.55,1),"AirportDark":(.16,.23,.28,1),"AirportRubber":(.14,.17,.18,1)})
def belt():
 # Unbranded stationary equipment, not a simulation of industrial machinery.
 B("Baggage transfer base",-.36,0,.41,1.43,.77,.69,"AirportLaminate",.017)
 B("Raised conveyor tray",-.36,0,.785,1.45,.80,.12,"AirportSteel",.012)
 B("Empty rubber transfer surface",-.36,0,.856,1.37,.66,.025,"AirportRubber",.006)
 for side in [-1,1]:
  B("Rounded edge rail",-.36,side*.382,.862,1.45,.07,.087,"AirportSteel",.013)
  for i in range(5):B("Frame seam",-.95+i*.30,side*.382,.842,.016,.012,.071,"AirportDark",0)
 # A real standalone accessible storage cabinet under the same footprint.
 for side in [-1,1]: B("Service box side",.72+side*.32,0,.427,.055,.75,.79,"AirportLaminate",.009)
 B("Service cabinet back",.72,.334,.43,.60,.055,.79,"AirportLaminate",.007)
 B("Service cabinet top",.72,0,.837,.70,.77,.065,"AirportSteel",.009)
 B("Service cabinet floor",.72,0,.092,.60,.70,.05,"AirportSteel",.005)
 B("Service shelf",.72,0,.492,.60,.67,.036,"AirportSteel",.005)
 for x in [-.88,.20,.98]:
  B("Equipment base foot",x,0,.038,.13,.61,.076,"AirportRubber",.008)
def leaf():
 B("Service cabinet hinged door",0,0,.417,.69,.063,.834,"AirportLaminate",.012)
 for i in range(6):B("Small dark ventilation seam",0,-.035,.14+i*.040,.40,.011,.012,"AirportDark",0)
 for s in [-1,1]:B("Recessed service pull",.238,s*.050,.584,.087,.032,.13,"AirportDark",.007)
export("AirportBaggageTransfer",lambda:centered(belt),[(2.15,2.18),(.82,.87),(.90,.92)],["AirportLaminate","AirportSteel","AirportDark","AirportRubber"],2600)
export("AirportBaggageServiceDoor",lambda:centered(leaf),[(.68,.70),(.13,.15),(.83,.84)],["AirportLaminate","AirportDark"],1000)
