"""Original medication cabinet and separate hinged leaf sized to the real fixture."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P["MedicalWindowGlass"]=(.25,.38,.4,1)
def cabinet():
 for side in [-1,1]:
  B(f"Powder coated cabinet side {side}",side*.416,0,.54,.048,.64,1.08,"MedicalPlastic",.010)
  B(f"Internal shelf support {side}",side*.380,-.02,.54,.025,.57,.91,"MedicalSteel",.004)
 B("Cabinet back",0,.295,.54,.80,.050,1.08,"MedicalPlastic",.008)
 for z in [.05,.34,.63,.92,1.055]:
  B(f"Fitted shelf {z}",0,-.008,z,.80,.565,.037,"MedicalSteel",.005)
  if z<1:B(f"Raised front shelf lip {z}",0,-.290,z+.022,.80,.017,.037,"MedicalPlastic",.003)
 for x in [-.33,.33]:
  for y in [-.22,.22]:B(f"Plinth support {x} {y}",x,y,.024,.12,.10,.048,"MedicalRubber",.009)
def leaf():
 B("Lower door section",0,0,.22,.88,.05,.44,"MedicalPlastic",.010)
 B("Top header",0,0,.995,.88,.05,.17,"MedicalPlastic",.009)
 for side in [-1,1]:B(f"Door side frame {side}",side*.383,0,.675,.114,.05,.47,"MedicalPlastic",.008)
 B("Glazing",0,0,.675,.645,.022,.444,"MedicalWindowGlass",.008)
 for side in [-1,1]:
  for x in [-.33,.33]:B(f"Glass frame {side} {x}",x,side*.030,.675,.026,.018,.49,"MedicalSteel",.003)
  for z in [.444,.907]:B(f"Glass edge {side} {z}",0,side*.030,z,.68,.018,.026,"MedicalSteel",.003)
  B(f"Handle mount {side}",.345,side*.033,.548,.065,.022,.185,"MedicalSteel",.005)
  B(f"Handle pull {side}",.345,side*.059,.548,.035,.033,.15,"MedicalControl",.007)
export("MedicalCabinet",lambda:centered(cabinet),[(.87,.89),(.63,.65),(1.07,1.09)],["MedicalPlastic","MedicalSteel","MedicalRubber"],3000)
export("MedicalCabinetDoor",lambda:centered(leaf),[(.87,.89),(.14,.16),(1.07,1.09)],["MedicalPlastic","MedicalSteel","MedicalWindowGlass","MedicalControl"],2500)
