"""Fictional open hose-fittings storage with worn empty storage reel and parts tray."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"FireRedPaint":(.51,.19,.15,1),"FirePowderSteel":(.47,.49,.49,1),"FireDarkRubber":(.16,.17,.16,1),"FireFadedLabel":(.72,.69,.58,1)})
def rack():
 for x in [-.403,.403]:
  for y in [-.274,.274]:
   B("Equipment frame upright",x,y,.61,.045,.045,1.22,"FirePowderSteel",.004)
   B("Non marking foot",x,y,.030,.062,.062,.060,"FireDarkRubber",.005)
  B("Side support",x,0,.69,.035,.55,.038,"FirePowderSteel",.004)
 for z in [.075,.68,1.17]:
  B("Painted shelf",0,0,z,.82,.626,.035,"FireRedPaint",.005)
  B("Fitting label rail",0,-.305,z+.012,.84,.024,.040,"FirePowderSteel",0)
 # Empty wide fitting trays are actual geometric hollows.
 for x in [-.20,.20]:
  B("Tray base",x,0,.118,.35,.43,.04,"FirePowderSteel",.006)
  for a in [-1,1]:B("Tray side",x+a*.164,0,.192,.022,.43,.116,"FirePowderSteel",0)
  B("Tray rear",x,.204,.192,.35,.022,.116,"FirePowderSteel",.003)
  B("Tray lip",x,-.205,.148,.35,.020,.058,"FireRedPaint",.003)
  B("Faded label",x,-.318,.089,.18,.004,.022,"FireFadedLabel",0)
 # Original worn storage reel permanently attached to frame; empty, no hose
 # supplies or new interacting object.
 for x in [-.28,.28]:
  ob=roundpart(x,.02,.922,.216,.047,"FirePowderSteel");ob.rotation_euler.y=1.5707963;ob.name="Empty reel end plate";mat("FirePowderSteel")
 ob=roundpart(0,.02,.922,.115,.56,"FireDarkRubber");ob.rotation_euler.y=1.5707963;ob.name="Empty reel drum";mat("FireDarkRubber")
 for x in [-.31,.31]:B("Fixed reel mounting bracket",x,.24,.949,.07,.075,.36,"FireRedPaint",.007)
export("FireHoseRack",lambda:centered(rack),[(.86,.90),(.63,.66),(1.22,1.23)],["FireRedPaint","FirePowderSteel","FireDarkRubber","FireFadedLabel"],3100)
