"""Original Galleria commercial architecture, with render-only glazed facade and stopped stair treads."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"MallLaminate":(.32,.45,.45,1),"MallSteel":(.48,.53,.52,1),"MallDark":(.16,.22,.23,1),"MallGlass":(.31,.48,.49,1),"MallCladding":(.70,.70,.64,1),"MallStone":(.56,.58,.57,1),"MallPlaster":(.76,.76,.69,1),"MallRubber":(.10,.15,.16,1)})
def panel(x,z,w,h):
 B("Architectural composite cladding",x,-.012,z,w,.19,h,"MallCladding",.004)
 B("Interior plaster finish",x,.103,z,w,.034,h,"MallPlaster",.003)
def exterior(windows=False):
 if not windows:panel(0,1.35,8,2.7)
 else:
  panel(0,.34,8,.68);panel(0,2.54,8,.32)
  for x,w in [(-3.84,.32),(0,.36),(3.84,.32)]:panel(x,1.53,w,1.7)
  for x in [-2,2]:
   for z in [.72,2.34]:B("Continuous horizontal glazing rail",x,-.028,z,3.64,.15,.066,"MallSteel",.006)
   for dx in [-1.77,-.59,.59,1.77]:B("Vertical curtain mullion",x+dx,-.026,1.53,.073,.14,1.61,"MallSteel",.006)
   for dx in [-1.18,0,1.18]:B("Muted glazed curtain panel",x+dx,-.024,1.53,1.102,.025,1.542,"MallGlass",.004)
 B("Stone commercial plinth",0,-.132,.184,8,.043,.368,"MallStone",.008)
 B("Dark horizontal commercial accent",0,-.124,2.51,8,.039,.19,"MallLaminate",.008)
 B("Interior wall base",0,.134,.105,8,.035,.21,"MallStone",.006)
 if not windows:
  for x in [-2,0,2]:B("Cladding expansion joint",x,-.112,1.46,.016,.006,2.03,"MallDark",.001)
def interior():
 B("Smooth public-area wall core",0,0,1.35,8,.17,2.7,"MallPlaster",.006)
 for side in [-1,1]:
  B("Resilient stone base",0,side*.101,.14,8,.035,.28,"MallStone",.006)
  B("Continuous retail wall trim",0,side*.104,2.36,8,.038,.108,"MallLaminate",.005)
def canopy():
 B("Broad metallic canopy slab",0,0,.29,6.0,1.75,.105,"MallSteel",.013)
 B("Curved-facing commercial fascia",0,-.80,.28,6,.152,.20,"MallLaminate",.025)
 B("Rear structure return",0,.80,.28,6,.152,.20,"MallSteel",.010)
 for x in [-2.93,2.93]:
  B("Canopy capped end",x,0,.29,.124,1.75,.18,"MallSteel",.010)
 for x in [-2.57,0,2.57]:B("Mounting bracket",x,.74,.075,.16,.175,.15,"MallStone",.008)
 for y in [-.5,0,.5]:B("Soffit rib",0,y,.225,5.84,.045,.06,"MallDark",.004)
def parapet():
 B("Commercial coping core",0,0,.15,8,.24,.30,"MallCladding",.008)
 B("Metal coping",0,0,.332,8,.31,.064,"MallSteel",.008)
 for x in [-3,-1,1,3]:B("Coping seam",x,0,.366,.016,.31,.006,"MallDark",.001)
def entry():
 B("Glazed entrance bottom rail",0,0,.17,1.80,.09,.34,"MallSteel",.010)
 B("Glazed entrance upper rail",0,0,2.047,1.80,.092,.106,"MallSteel",.008)
 for x in [-.84,0,.84]:B("Entrance upright glazed frame",x,0,1.166,.12,.09,1.65,"MallSteel",.007)
 for x in [-.42,.42]:B("Muted public entrance glazing",x,0,1.165,.72,.025,1.65,"MallGlass",.003)
 for s in [-1,1]:B("Long ordinary door pull",.69,s*.069,1.03,.045,.04,.35,"MallDark",.006)
def step():
 B("Stopped escalator step metal casting",0,0,.103,1.435,1,.206,"MallSteel",.010)
 for x in range(-5,6):B("Fitted non-slip longitudinal groove",x*.117,0,.213,.047,.94,.014,"MallDark",.002)
 B("Contrast tread nosing",0,-.46,.220,1.42,.07,.019,"MallLaminate",.005)
export("MallExteriorWall",lambda:centered(exterior),[(7.99,8.01),(.26,.33),(2.69,2.71)],["MallCladding","MallPlaster","MallStone","MallLaminate","MallDark"],1500)
export("MallExteriorWindow",lambda:centered(lambda:exterior(True)),[(7.99,8.01),(.26,.33),(2.69,2.71)],["MallCladding","MallPlaster","MallStone","MallLaminate","MallSteel","MallGlass"],3500)
export("MallInteriorWall",lambda:centered(interior),[(7.99,8.01),(.23,.26),(2.69,2.71)],["MallPlaster","MallStone","MallLaminate"],900)
export("MallCanopy",lambda:centered(canopy),[(5.99,6.01),(1.74,1.79),(.37,.40)],["MallSteel","MallLaminate","MallStone","MallDark"],1700)
export("MallParapet",lambda:centered(parapet),[(7.99,8.01),(.30,.32),(.36,.38)],["MallCladding","MallSteel","MallDark"],1000)
export("MallPublicDoor",lambda:centered(entry),[(1.79,1.81),(.16,.20),(2.09,2.11)],["MallSteel","MallGlass","MallDark"],1300)
export("MallEscalatorTread",lambda:centered(step),[(1.43,1.44),(.99,1.01),(.22,.24)],["MallSteel","MallDark","MallLaminate"],1700)
