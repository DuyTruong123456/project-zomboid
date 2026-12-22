"""Original fictional Blackridge public interiors and ordinary resting furniture.
No new security barriers, real layouts, or operational security details.
"""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"BlackridgeConcrete":(.54,.54,.49,1),"BlackridgePaint":(.66,.68,.60,1),"BlackridgeLower":(.33,.39,.37,1),"BlackridgeTrim":(.38,.39,.35,1),"BlackridgeSteel":(.38,.41,.39,1),"BlackridgeMattress":(.55,.57,.48,1),"BlackridgeLinen":(.62,.59,.49,1),"BlackridgeLaminate":(.54,.47,.37,1),"BlackridgeRubber":(.15,.17,.16,1)})
linen="BlackridgeLinen";mat(linen)
exec("def cloth"+Path(__file__).with_name("medical_furniture.py").read_text().split("def cloth",1)[1].split("def make_bed",1)[0])
def outside():
 B("Plain concrete core",0,0,1.35,8,.20,2.7,"BlackridgeConcrete",.004)
 for side in (-1,1):
  B("Low worn base",0,side*.106,.17,8,.032,.34,"BlackridgeTrim",.005)
  B("Upper projecting masonry course",0,side*.113,2.57,8,.055,.22,"BlackridgeTrim",.005)
  for x in (-3,-1,1,3):B("Visual panel seam",x,side*.104,1.42,.014,.010,2.1,"BlackridgeTrim",.001)
def inside():
 B("Pale institutional paint",0,0,1.35,8,.18,2.7,"BlackridgePaint",.003)
 for side in (-1,1):
  B("Weathered lower painted band",0,side*.095,.56,8,.025,1.12,"BlackridgeLower",.003)
  B("Narrow painted skirting",0,side*.11,.075,8,.034,.15,"BlackridgeTrim",.004)
  B("Paint transition line",0,side*.108,1.12,8,.014,.023,"BlackridgeTrim",.002)
def bed():
 for x in (-.82,.82):
  for y in (-.36,.36):
   B("Plain bed leg",x,y,.212,.068,.068,.424,"BlackridgeSteel",.009)
   B("Floor foot pad",x,y,.023,.094,.094,.046,"BlackridgeRubber",.006)
  B("Bed end crossbar",x,0,.395,.065,.77,.072,"BlackridgeSteel",.009)
 B("Low ordinary bed support",0,0,.445,1.95,.80,.092,"BlackridgeSteel",.016)
 B("Worn mattress",0,0,.535,1.90,.77,.17,"BlackridgeMattress",.034)
 cloth("Flattened pillow",-.72,0,.655,.35,.53,.087,True)
 cloth("Folded worn blanket",.66,0,.643,.53,.72,.061)
 for x in (-.97,.97):B("Ordinary end rail",x,0,.43,.059,.80,.16,"BlackridgeSteel",.009)
 mat(linen)
def desk():
 B("Worn laminate worktop",0,0,.797,.876,.64,.054,"BlackridgeLaminate",.014)
 for x in (-.41,.41):B("Sheet steel side panel",x,0,.417,.055,.628,.78,"BlackridgeSteel",.009)
 B("Rear modesty panel",0,.272,.38,.78,.05,.67,"BlackridgeSteel",.006)
 B("Lower storage shelf",0,0,.25,.78,.55,.045,"BlackridgeLaminate",.007)
 for x in (-.338,.338):B("Sliding-drawer support",x,0,.442,.036,.53,.035,"BlackridgeSteel",.005)
 B("Lower ordinary foot plinth",0,0,.056,.82,.60,.112,"BlackridgeRubber",.007)
def drawer():
 B("Drawer bottom",0,0,.026,.70,.42,.052,"BlackridgeSteel",.005)
 B("Drawer front",0,-.216,.116,.79,.047,.206,"BlackridgeLaminate",.010)
 B("Drawer rear",0,.197,.112,.70,.038,.176,"BlackridgeSteel",.006)
 for x in (-.338,.338):B("Drawer side",x,0,.107,.029,.42,.172,"BlackridgeSteel",.005)
 B("Dark ordinary pull",0,-.246,.117,.25,.034,.045,"BlackridgeRubber",.006)
export("BlackridgeExteriorWall",lambda:centered(outside),[(7.99,8.01),(.27,.29),(2.69,2.71)],["BlackridgeConcrete","BlackridgeTrim"],2200)
export("BlackridgeInteriorWall",lambda:centered(inside),[(7.99,8.01),(.24,.26),(2.69,2.71)],["BlackridgePaint","BlackridgeLower","BlackridgeTrim"],1800)
export("BlackridgeRestBed",lambda:centered(bed),[(1.98,2.01),(.80,.84),(.69,.73)],["BlackridgeSteel","BlackridgeRubber","BlackridgeMattress","BlackridgeLinen"],2600)
export("BlackridgeIntakeDesk",lambda:centered(desk),[(.87,.89),(.63,.65),(.82,.84)],["BlackridgeSteel","BlackridgeLaminate","BlackridgeRubber"],1600)
export("DrawerBlackridgeIntake",lambda:centered(drawer),[(.78,.80),(.47,.51),(.21,.24)],["BlackridgeSteel","BlackridgeLaminate","BlackridgeRubber"],900)
