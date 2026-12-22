"""Original ordinary weathered prefabricated relief accommodation; no new security or gameplay barriers."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"FortSteel":(.34,.40,.33,1),"FortPanel":(.49,.54,.44,1),"FortPale":(.72,.72,.66,1),"FortRubber":(.16,.18,.16,1),"FortGlass":(.27,.41,.43,1),"FortRoofSheet":(.39,.44,.38,1),"FortLaminate":(.57,.57,.45,1)})
def wall():
 B("Ordinary prefabricated wall core",0,0,1.35,8,.18,2.7,"FortPanel",.004)
 B("Wipeable interior wall facing",0,.102,1.35,8,.025,2.7,"FortPale",.003)
 for x in [i*.5 for i in range(-7,8)]:
  B("Exterior prefabricated raised seam",x,-.106,1.35,.043,.041,2.55,"FortSteel",.005)
 B("External lower angle",0,-.119,.085,8,.066,.17,"FortSteel",.005)
 B("External upper channel",0,-.117,2.61,8,.064,.13,"FortSteel",.005)
 B("Interior lower protection",0,.13,.10,8,.035,.20,"FortRubber",.005)
 for x in [-3,-1,1,3]:B("Interior wall panel joint",x,.12,1.44,.017,.009,2.39,"FortLaminate",.002)
def roof():
 B("Shallow prefabricated sheet roof",0,0,.089,8,8,.178,"FortRoofSheet",.011)
 for x in [i*.50 for i in range(-7,8)]:B("Continuous low sheet seam",x,0,.185,.046,7.96,.037,"FortSteel",.006)
 for x in [-3.97,3.97]:B("Roof side edge",x,0,.101,.06,8,.184,"FortSteel",.007)
 for y in [-3.97,3.97]:B("Roof end edge",0,y,.101,8,.06,.184,"FortSteel",.007)
def door():
 B("Ordinary metal faced door",0,0,1.05,1.8,.09,2.1,"FortPanel",.015)
 for x in [-.87,.87]:B("Door edge channel",x,0,1.05,.064,.114,2.1,"FortSteel",.006)
 for side in [-1,1]:
  B("Weathered lower toe plate",0,side*.055,.17,1.73,.024,.30,"FortSteel",.005)
  B("Plain push handle",.73,side*.076,1.04,.13,.063,.06,"FortRubber",.008)
def window():
 for x in [-.729,.729]:B("Ordinary glazing upright",x,0,.62,.064,.09,1.24,"FortSteel",.005)
 for z in [.029,1.211]:B("Window cross frame",0,0,z,1.52,.09,.058,"FortSteel",.005)
 B("Central glazing mullion",0,0,.62,.055,.09,1.14,"FortSteel",.005)
 for x in [-.365,.365]:B("Muted ordinary glazing",x,0,.62,.68,.025,1.14,"FortGlass",.003)
def trim(height):
 B("Prefab window infill panel",0,0,height/2,1.56,.18,height,"FortPanel",.004)
 B("Inner wipe-clean window infill",0,.102,height/2,1.56,.025,height,"FortPale",.003)
 if height>.7:
  B("Ordinary exterior sill",0,-.102,height-.029,1.56,.08,.058,"FortSteel",.005)
  B("Inside sill lip",0,.132,height-.023,1.56,.042,.046,"FortLaminate",.005)
 else:B("Ordinary window header",0,-.102,.045,1.56,.08,.09,"FortSteel",.005)
export("FortPrefabWall",lambda:centered(wall),[(7.99,8.01),(.26,.31),(2.69,2.71)],["FortPanel","FortPale","FortSteel","FortRubber","FortLaminate"],3000)
export("FortPrefabRoof",lambda:centered(roof),[(7.99,8.01),(7.99,8.01),(.20,.22)],["FortRoofSheet","FortSteel"],2300)
export("FortPublicDoor",lambda:centered(door),[(1.79,1.81),(.20,.23),(2.09,2.11)],["FortPanel","FortSteel","FortRubber"],1000)
export("FortOrdinaryWindow",lambda:centered(window),[(1.51,1.53),(.08,.10),(1.23,1.25)],["FortSteel","FortGlass"],1000)
export("FortWindowSill",lambda:centered(lambda:trim(.91)),[(1.55,1.57),(.28,.31),(.90,.92)],["FortPanel","FortPale","FortSteel","FortLaminate"],650)
export("FortWindowHeader",lambda:centered(lambda:trim(.56)),[(1.55,1.57),(.25,.30),(.55,.57)],["FortPanel","FortPale","FortSteel"],500)
