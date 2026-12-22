"""Municipal civic facade modules, public canopy and simple public-area wall.
Original visual geometry; no actual police station layout or security features.
"""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"PoliceMasonry":(.47,.45,.39,1),"PoliceStone":(.59,.61,.59,1),"PoliceSteel":(.43,.47,.48,1),"PoliceLaminate":(.28,.35,.40,1),"PoliceGlass":(.24,.35,.42,1),"PoliceWallPaint":(.74,.73,.67,1),"PolicePlinth":(.29,.32,.32,1),"PoliceRubber":(.12,.15,.17,1)})
def wall(window=False):
 if not window:B("Masonry wall core",0,0,1.35,8,.20,2.7,"PoliceMasonry",.003)
 else:
  B("Masonry sill course",0,0,.42,8,.20,.84,"PoliceMasonry",.004)
  B("Masonry lintel course",0,0,2.49,8,.20,.42,"PoliceMasonry",.003)
  for x,w in [(-3.55,.90),(0,2.2),(3.55,.90)]:B("Masonry structural pier",x,0,1.56,w,.20,1.44,"PoliceMasonry",.005)
 for side in (-1,1):
  B("Dark civic stone base",0,side*.110,.21,8,.035,.42,"PolicePlinth",.008)
  B("Stone facade string course",0,side*.113,.83,8,.050,.076,"PoliceStone",.006)
  B("Stone cornice",0,side*.108,2.57,8,.050,.22,"PoliceStone",.008)
  if not window:
   for x in [-2,0,2]:B("Recessed joint",x,side*.105,1.6,.016,.009,1.47,"PolicePlinth",.001)
 if window:
  for x in [-2.1,2.1]:
   for side in [-1,1]:
    for edge in [-1,1]:B("Simple window casing",x+edge*.99,side*.087,1.58,.072,.103,1.50,"PoliceSteel",.006)
    for z in [.86,2.28]:B("Window horizontal casing",x,side*.106,z,2.06,.125,.068,"PoliceSteel",.005)
   B("Projected stone sill",x,0,.817,2.15,.328,.075,"PoliceStone",.008)
   B("Public civic window mullion",x,0,1.58,.057,.13,1.43,"PoliceSteel",.004)
   for a in [-1,1]:B("Muted window glazing",x+a*.504,0,1.58,.934,.024,1.36,"PoliceGlass",.006)
def interior():
 B("Warm painted wall",0,0,1.35,8,.17,2.7,"PoliceWallPaint",.005)
 for side in [-1,1]:
  B("Dark skirting",0,side*.100,.091,8,.030,.18,"PolicePlinth",.005)
  B("Hardwearing lower finish",0,side*.095,.51,8,.019,.69,"PoliceLaminate",.004)
  B("Stone transition trim",0,side*.115,.893,8,.035,.077,"PoliceStone",.005)
def canopy():
 # Broad shallow unbranded public entry awning with visible structural
 # support above head height, no additional floor plan or posts.
 B("Civic canopy roof",0,0,.405,4.20,1.25,.092,"PoliceSteel",.012)
 B("Dark front fascia",0,-.56,.354,4.20,.13,.17,"PoliceLaminate",.012)
 B("Rear fascia",0,.56,.354,4.20,.13,.17,"PoliceLaminate",.009)
 for x in [-2.05,2.05]:
  B("End return",x,0,.365,.10,1.25,.148,"PoliceLaminate",.006)
  B("Masonry canopy attachment",x*.95,.60,.113,.24,.08,.226,"PoliceStone",.009)
  a,c=Vector((x*.95,.55,.05)),Vector((x*.95,-.36,.315));v=c-a
  ob=roundpart(*((a+c)/2),.038,v.length,"PoliceSteel");ob.rotation_mode='QUATERNION';ob.rotation_quaternion=v.to_track_quat('Z','Y');mat("PoliceSteel");ob.name="Overhead support"
 for z in [-.32,0,.32]:B("Underside trim",0,z,.327,3.97,.036,.035,"PoliceSteel",.003)
def parapet():
 B("Civic masonry parapet",0,0,.16,8,.235,.32,"PoliceMasonry",.006)
 B("Stone coping",0,0,.345,8,.31,.054,"PoliceStone",.008)
 for x in [-3,-1,1,3]:B("Coping joint",x,0,.37,.015,.31,.006,"PolicePlinth",.001)
export("PoliceExteriorWall",lambda:centered(wall),[(7.99,8.01),(.24,.30),(2.69,2.71)],["PoliceMasonry","PolicePlinth","PoliceStone"],3000)
export("PoliceExteriorWindow",lambda:centered(lambda:wall(True)),[(7.99,8.01),(.31,.34),(2.69,2.71)],["PoliceMasonry","PolicePlinth","PoliceStone","PoliceSteel","PoliceGlass"],5000)
export("PoliceInteriorWall",lambda:centered(interior),[(7.99,8.01),(.25,.28),(2.69,2.71)],["PoliceWallPaint","PolicePlinth","PoliceLaminate","PoliceStone"],1800)
export("PoliceCanopy",lambda:centered(canopy),[(4.19,4.21),(1.24,1.30),(.44,.47)],["PoliceSteel","PoliceLaminate","PoliceStone"],2500)
export("PoliceParapet",lambda:centered(parapet),[(7.99,8.01),(.30,.32),(.36,.40)],["PoliceMasonry","PoliceStone","PolicePlinth"],1600)
def public_door():
 # Single moving game door mesh with generic civilian glazed upper panels.
 B("Lower kick panel",0,0,.35,1.8,.085,.70,"PoliceLaminate",.012)
 B("Upper rail",0,0,2.015,1.8,.085,.17,"PoliceSteel",.009)
 for x in [-.843,0,.843]:B("Door frame upright",x,0,1.285,.114,.085,1.17,"PoliceSteel",.007)
 for x in [-.42,.42]:B("Ordinary glazing",x,0,1.284,.728,.025,1.17,"PoliceGlass",.003)
 for side in [-1,1]:
  B("Public push rail",0,side*.063,1.022,1.65,.042,.056,"PoliceSteel",.008)
  B("Lower wear protection",0,side*.049,.14,1.71,.013,.20,"PoliceSteel",.005)
  B("Simple handle",.68,side*.077,1.08,.095,.042,.095,"PoliceRubber",.008)
export("PolicePublicDoor",lambda:centered(public_door),[(1.79,1.81),(.17,.22),(2.09,2.11)],["PoliceLaminate","PoliceSteel","PoliceGlass","PoliceRubber"],1800)
