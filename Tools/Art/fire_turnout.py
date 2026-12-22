"""Original fictional firehouse turnout storage. Empty rack and separate hinged leaf."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"FireRedPaint":(.51,.19,.15,1),"FirePowderSteel":(.47,.49,.49,1),"FireDarkRubber":(.16,.17,.16,1),"FireFadedLabel":(.72,.69,.58,1)})
def locker():
 for side in [-1,1]:
  B("Vented metal cabinet side",side*.416,0,.96,.043,.625,1.86,"FireRedPaint",.010)
  B("Raised side frame",side*.396,-.025,.96,.024,.57,1.77,"FirePowderSteel",.005)
 B("Rear storage panel",0,.286,.96,.82,.050,1.86,"FireRedPaint",.010)
 for z in [.07,.33,1.64,1.855]:
  B("Removable empty shelf",0,0,z,.82,.57,.038,"FirePowderSteel",.006)
 for x in [-.29,0,.29]:
  B("Empty equipment hanger",x,.245,1.52,.053,.11,.09,"FirePowderSteel",.008)
  B("Hanger tip",x,.191,1.56,.052,.028,.065,"FirePowderSteel",.005)
 for x in [-.32,.32]:B("Raised rubber shoe support",x,.02,.364,.24,.42,.028,"FireDarkRubber",.005)
 B("Top identity strip",0,-.284,1.77,.76,.027,.087,"FireFadedLabel",.004)
 for x in [-.33,.33]:B("Base foot",x,0,.035,.14,.48,.07,"FireDarkRubber",.007)
def door():
 B("Lower leaf enclosure",0,0,.24,.88,.05,.48,"FireRedPaint",.012)
 B("Upper leaf enclosure",0,0,1.76,.88,.05,.22,"FireRedPaint",.009)
 for x in [-.402,.402]:B("Vertical frame",x,0,1.03,.076,.05,1.10,"FirePowderSteel",.008)
 for z in [.48,1.58]:B("Horizontal frame",0,0,z,.88,.050,.052,"FirePowderSteel",.004)
 # Visible open ventilation slots, not just painted black stripes.
 for i in range(14):
  B(f"Ventilated leaf bar {i}",0,0,.54+i*.076,.76,.035,.033,"FireRedPaint",0)
 B("Faded blank service label",0,-.029,1.768,.45,.012,.095,"FireFadedLabel",.003)
 for side in [-1,1]:B("Recessed pull",.327,side*.058,.96,.067,.038,.176,"FireDarkRubber",.007)
export("FireTurnoutLocker",lambda:centered(locker),[(.86,.90),(.62,.65),(1.86,1.90)],["FireRedPaint","FirePowderSteel","FireDarkRubber","FireFadedLabel"],3500)
export("FireTurnoutDoor",lambda:centered(door),[(.87,.89),(.14,.17),(1.86,1.89)],["FireRedPaint","FirePowderSteel","FireDarkRubber","FireFadedLabel"],2200)
