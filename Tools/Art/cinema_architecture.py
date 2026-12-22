"""Original restrained Art Deco cinema kit; no copied historic building or signage."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"CinemaStone":(.73,.66,.51,1),"CinemaBand":(.42,.16,.24,1),"CinemaGold":(.59,.46,.28,1),"CinemaShell":(.18,.15,.18,1),"CinemaGlass":(.27,.34,.38,1),"CinemaFabric":(.42,.17,.22,1),"CinemaCurtain":(.30,.12,.16,1),"CinemaMarqueeBulb":(.71,.58,.32,1)})
def wall(window=False):
 if not window:B("Deco masonry core",0,0,1.35,8,.19,2.7,"CinemaStone",.003)
 else:
  B("Solid lower facade",0,0,.54,8,.19,1.08,"CinemaStone",.005)
  B("Stylized cornice",0,0,2.49,8,.19,.42,"CinemaStone",.005)
  for x,w in [(-3.65,.70),(0,2.7),(3.65,.70)]:B("Facade pier",x,0,1.63,w,.19,1.10,"CinemaStone",.005)
 for side in [-1,1]:
  B("Burgundy masonry plinth",0,side*.104,.26,8,.036,.52,"CinemaBand",.005)
  for z in [.58,.71,2.45,2.60]:
   B("Fine Deco band",0,side*.111,z,8,.026,.038,"CinemaGold",0)
  for x in [-3.66,3.66]:
   B("Stepped stylized pilaster",x,side*.112,1.55,.23,.06,1.62,"CinemaStone",.010)
   for a in [-1,0,1]:B("Pilaster flute",x+a*.065,side*.149,1.55,.023,.025,1.46,"CinemaGold",.002)
 if window:
  for x in [-2.15,2.15]:
   for side in [-1,1]:
    for a in [-1,1]:B("Window metal edging",x+a*.80,side*.090,1.64,.059,.090,1.16,"CinemaGold",.006)
    for z in [1.08,2.20]:B("Horizontal window edging",x,side*.090,z,1.66,.09,.07,"CinemaGold",.005)
   B("Projecting window sill",x,0,1.052,1.72,.30,.064,"CinemaStone",.006)
   B("Vertical window divider",x,0,1.64,.055,.12,1.06,"CinemaGold",.004)
   for a in [-1,1]:B("Dark recessed glazing",x+a*.396,0,1.64,.75,.023,1.04,"CinemaGlass",.003)
def interior():
 B("Plain cinema wall",0,0,1.35,8,.17,2.7,"CinemaStone",.005)
 for side in [-1,1]:
  B("Dark lower wainscot",0,side*.095,.49,8,.027,.89,"CinemaBand",.005)
  B("Fine brass transition",0,side*.113,.955,8,.03,.061,"CinemaGold",.004)
  B("Dark skirting",0,side*.114,.083,8,.03,.166,"CinemaShell",.003)
def acoustic():
 B("Wall mounting board",0,0,.71,1.15,.035,1.42,"CinemaShell",.005)
 for x in [-.376,0,.376]:
  B("Absorptive textile panel",x,-.048,.71,.352,.075,1.39,"CinemaCurtain",.010)
 for x in [-.56,.56]:B("Acoustic rail",x,-.046,.71,.028,.102,1.43,"CinemaGold",.004)
def marquee():
 B("Stepped roof cover",0,0,.265,6.20,1.25,.10,"CinemaShell",.012)
 for x in [-3.04,3.04]:B("Stepped end panel",x,0,.19,.12,1.25,.20,"CinemaBand",.008)
 B("Outer face",0,-.56,.185,6.12,.124,.184,"CinemaBand",.009)
 B("Rear attachment",0,.55,.185,6.12,.12,.183,"CinemaShell",.008)
 for z in [.102,.265]:B("Gilded horizontal face band",0,-.634,z,6.2,.026,.043,"CinemaGold",.005)
 for i in range(11):
  x=-2.55+i*.51
  ob=roundpart(x,-.44,.078,.041,.036,"CinemaGold");ob.name="Lamp rim";mat("CinemaGold")
  ob=roundpart(x,-.44,.05,.032,.026,"CinemaMarqueeBulb");ob.name="Actual marquee lamp diffuser";mat("CinemaMarqueeBulb")
 for x in [-2.92,2.92]:B("Side lighting strip",x,-.30,.069,.075,.42,.035,"CinemaGold",.005)
def coping():
 B("Stepped masonry parapet",0,0,.175,8,.23,.35,"CinemaStone",.005)
 B("Burgundy coping",0,0,.373,8,.31,.051,"CinemaBand",.007)
 B("Fine coping stripe",0,-.146,.379,8,.027,.026,"CinemaGold",.004)
def public_door():
 B("Lower lacquer panel",0,0,.39,1.8,.085,.78,"CinemaBand",.011)
 B("Upper frame rail",0,0,2.01,1.8,.085,.18,"CinemaBand",.010)
 for x,w in [(-.80,.20),(0,.16),(.80,.20)]:B("Victorian-to-Deco frame upright",x,0,1.35,w,.085,1.14,"CinemaBand",.008)
 for x in [-.43,.43]:B("Neutral door glazing",x,0,1.35,.64,.024,1.10,"CinemaGlass",.005)
 for s in [-1,1]:
  B("Brass kick guard",0,s*.050,.16,1.72,.016,.22,"CinemaGold",.005)
  B("Brass push rail",0,s*.065,1.205,1.63,.044,.049,"CinemaGold",.008)
export("CinemaExteriorWall",lambda:centered(wall),[(7.99,8.01),(.30,.34),(2.69,2.71)],["CinemaStone","CinemaBand","CinemaGold"],3600)
export("CinemaExteriorWindow",lambda:centered(lambda:wall(True)),[(7.99,8.01),(.30,.34),(2.69,2.71)],["CinemaStone","CinemaBand","CinemaGold","CinemaGlass"],5300)
export("CinemaInteriorWall",lambda:centered(interior),[(7.99,8.01),(.25,.27),(2.69,2.71)],["CinemaStone","CinemaBand","CinemaGold","CinemaShell"],1500)
export("CinemaAcousticPanel",lambda:centered(acoustic),[(1.14,1.17),(.11,.15),(1.42,1.44)],["CinemaShell","CinemaCurtain","CinemaGold"],1000)
export("CinemaMarquee",lambda:centered(marquee),[(6.19,6.21),(1.25,1.30),(.27,.33)],["CinemaShell","CinemaBand","CinemaGold","CinemaMarqueeBulb"],2500)
export("CinemaParapet",lambda:centered(coping),[(7.99,8.01),(.30,.33),(.39,.41)],["CinemaStone","CinemaBand","CinemaGold"],1000)
export("CinemaPublicDoor",lambda:centered(public_door),[(1.79,1.81),(.17,.19),(2.09,2.11)],["CinemaBand","CinemaGold","CinemaGlass"],1800)
