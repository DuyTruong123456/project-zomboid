"""Original ordinary sleeping and humanitarian aid furniture for the fictional Fort Ashfall."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"FortSteel":(.34,.40,.33,1),"FortCanvas":(.40,.44,.33,1),"FortBedding":(.60,.59,.48,1),"FortRubber":(.16,.18,.16,1),"FortLaminate":(.57,.57,.45,1),"FortAidVinyl":(.40,.60,.56,1),"FortPale":(.72,.72,.66,1)})
linen="FortBedding";mat(linen)
exec("def cloth"+Path(__file__).with_name("medical_furniture.py").read_text().split("def cloth",1)[1].split("def make_bed",1)[0])
def bunk():
 for x in [-.83,.83]:
  for y in [-.37,.37]:
   B("Simple bed support",x,y,.224,.06,.06,.448,"FortSteel",.008)
   B("Rubber foot cap",x,y,.024,.086,.086,.048,"FortRubber",.007)
  B("Cross support",x,0,.395,.073,.78,.06,"FortSteel",.008)
 for y in [-.385,.385]:B("Long painted steel bed rail",0,y,.431,1.95,.062,.077,"FortSteel",.010)
 B("Dormitory support panel",0,0,.463,1.94,.80,.075,"FortSteel",.010)
 B("Flat central canvas mattress",0,0,.504,1.92,.79,.092,"FortCanvas",.027)
 cloth("Flattened old pillow",-.73,0,.612,.36,.54,.11,True)
 cloth("Folded blanket at foot",.70,0,.589,.46,.73,.062)
 for x,z in [(-1.0,.75),(.97,.65)]:
  for y in [-.365,.365]:B("Low bed end upright",x,y,.583,.04,.045,z-.416+.08,"FortSteel",.006)
  B("Simple head or foot end rail",x,0,z,.046,.80,.048,"FortSteel",.009)
 mat(linen)
def aid_cot():
 # Ordinary emergency relief resting cot, no medical or tactical instructions.
 for x in [-.72,.72]:
  for y in [-.32,.32]:
   B("Cot folding support",x,y,.285,.059,.059,.568,"FortSteel",.007)
   B("Stable ground foot",x,y,.021,.087,.087,.042,"FortRubber",.008)
  B("Cot support cross member",x,0,.484,.073,.744,.06,"FortSteel",.008)
 for y in [-.375,.375]:B("Cot aluminum side rail",0,y,.556,1.96,.09,.064,"FortSteel",.011)
 B("Continuous supportive canvas deck",0,0,.590,1.94,.78,.062,"FortPale",.015)
 B("Sealed cleanable aid mattress",0,0,.628,1.88,.75,.064,"FortAidVinyl",.022)
 cloth("Folded aid pillow",-.73,0,.701,.36,.53,.087,True)
 for x in [-.99,.99]:B("Cot end cap",x,0,.567,.06,.82,.065,"FortRubber",.010)
 mat(linen)
def desk():
 B("Heavy administrative worktop",0,0,.791,.876,.64,.062,"FortLaminate",.012)
 for x in [-.408,.408]:B("Sheet-steel side cabinet",x,0,.417,.056,.631,.799,"FortSteel",.008)
 B("Recessed underdesk modesty",0,.269,.390,.785,.047,.677,"FortSteel",.008)
 B("Lower protection plinth",0,0,.057,.82,.61,.114,"FortRubber",.009)
 B("Lower organizer shelf",0,0,.254,.78,.57,.047,"FortSteel",.006)
 for x in [-.35,.35]:B("Original sliding drawer rail",x,0,.442,.036,.53,.034,"FortSteel",.005)
 B("Under work surface divider",0,0,.697,.784,.54,.05,"FortLaminate",.008)
def drawer():
 B("Drawer bottom sheet",0,0,.026,.70,.42,.052,"FortSteel",.005)
 B("Drawer facing",0,-.216,.116,.79,.047,.206,"FortLaminate",.010)
 B("Drawer rear",0,.197,.112,.70,.038,.176,"FortSteel",.006)
 for x in [-.338,.338]:B("Drawer side",x,0,.107,.029,.42,.172,"FortSteel",.005)
 B("Recessed pull",0,-.246,.117,.25,.034,.045,"FortRubber",.006)
export("FortBarracksBunk",lambda:centered(bunk),[(2.00,2.10),(.80,.90),(.76,.80)],["FortSteel","FortCanvas","FortBedding","FortRubber"],3200)
export("FortAidCot",lambda:centered(aid_cot),[(2.02,2.10),(.81,.88),(.73,.77)],["FortSteel","FortPale","FortAidVinyl","FortBedding","FortRubber"],2500)
export("FortWorkDesk",lambda:centered(desk),[(.87,.89),(.63,.65),(.81,.84)],["FortSteel","FortLaminate","FortRubber"],1700)
export("DrawerFortDesk",lambda:centered(drawer),[(.78,.80),(.47,.51),(.21,.24)],["FortSteel","FortLaminate","FortRubber"],900)
