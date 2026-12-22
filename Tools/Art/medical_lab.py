"""Original fictional diagnostic lab bench; no real device functions or readings."""
from pathlib import Path
exec(Path(__file__).with_name("medical_reception.py").read_text().split('export("MedicalReceptionDesk"')[0])
def lab():
 desk()
 # Compact, independent original enclosure on the existing worktop. Blank
 # display responds only to actual in-game power. No brand or operating UI.
 B("Rear splash rail",0,.285,.945,.85,.045,.22,"MedicalWorktop",.006)
 B("Analyzer base",- .12,.035,.889,.49,.43,.095,"MedicalSteel",.012)
 B("Analyzer molded enclosure",-.12,.055,1.10,.465,.39,.37,"MedicalPlastic",.032)
 B("Screen bezel",-.12,-.151,1.179,.405,.035,.218,"MedicalControl",.018)
 B("Inactive display",-.12,-.173,1.181,.34,.012,.161,"MedicalDisplay",.009)
 B("Closed consumables bay",-.12,-.148,.985,.386,.028,.115,"MedicalControl",.010)
 B("Recessed bay pull",-.13,-.171,.986,.16,.018,.022,"MedicalRubber",.005)
 for i in range(5):
  B("Side vent",.117,.026+i*.029,1.049,.011,.016,.062,"MedicalRubber",.001)
 # Unlabeled empty recessed parts tray over bare bench surface, no medical stock.
 B("Parts tray floor",.286,-.018,.866,.22,.30,.050,"MedicalSteel",.006)
 for sign in [-1,1]:
  B("Parts tray side",.286+sign*.104,-.018,.902,.014,.30,.073,"MedicalSteel",.003)
  B("Parts tray edge",.286,-.018+sign*.143,.902,.22,.014,.073,"MedicalSteel",.003)
export("MedicalLabBench",lambda:centered(lab),[(.87,.90),(.63,.66),(1.27,1.30)],["MedicalWorktop","MedicalPlastic","MedicalSteel","MedicalRubber","MedicalControl","MedicalDisplay"],4800)
