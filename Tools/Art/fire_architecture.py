"""Original compact firehouse public/training exterior and service shutter."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"FireBrick":(.55,.27,.19,1),"FireConcrete":(.61,.61,.55,1),"FireRedPaint":(.51,.19,.15,1),"FirePowderSteel":(.47,.49,.49,1),"FireDarkRubber":(.16,.17,.16,1),"FireGlass":(.24,.34,.37,1),"FireInteriorPaint":(.71,.69,.62,1)})
def exterior(window=False):
 if not window:B("Fire brick core",0,0,1.35,8,.20,2.7,"FireBrick",.005)
 else:
  B("Brick sill",0,0,.48,8,.20,.96,"FireBrick",.005)
  B("Brick lintel course",0,0,2.48,8,.20,.44,"FireBrick",.005)
  for x,w in [(-3.6,.8),(-1.2,1.4),(1.2,1.4),(3.6,.8)]:B("Vertical structural pier",x,0,1.61,w,.20,1.30,"FireBrick",.005)
 for side in [-1,1]:
  B("Concrete service plinth",0,side*.111,.21,8,.034,.42,"FireConcrete",.005)
  B("Industrial lintel band",0,side*.112,2.52,8,.043,.19,"FireConcrete",.005)
  B("Red cornice cap",0,side*.110,2.655,8,.035,.09,"FireRedPaint",.006)
 if window:
  for x in [-2.42,0,2.42]:
   for side in [-1,1]:
    for a in [-1,1]:B("Tall dark window frame",x+a*.62,side*.092,1.61,.071,.092,1.36,"FirePowderSteel",.006)
    for z in [.97,2.25]:B("Tall window horizontal frame",x,side*.092,z,1.31,.105,.073,"FirePowderSteel",.005)
   B("Deep sill",x,0,.931,1.35,.31,.07,"FireConcrete",.006)
   B("Glazing divider",x,0,1.61,.051,.16,1.29,"FirePowderSteel",.005)
   for a in [-1,1]:B("Ordinary dark window pane",x+a*.305,0,1.61,.56,.028,1.22,"FireGlass",.003)
def interior():
 B("Painted interior wall",0,0,1.35,8,.17,2.7,"FireInteriorPaint",.005)
 for side in [-1,1]:
  B("Concrete wash-down plinth",0,side*.096,.19,8,.028,.38,"FireConcrete",.005)
  B("Durable off-white lower panel",0,side*.094,.61,8,.018,.46,"FireInteriorPaint",.003)
  B("Firehouse accent stripe",0,side*.108,.945,8,.034,.13,"FireRedPaint",.004)
def canopy():
 B("Overhead painted frame",0,0,.32,3.20,.81,.12,"FirePowderSteel",.012)
 B("Red entrance fascia",0,-.37,.275,3.20,.075,.19,"FireRedPaint",.008)
 B("Rear frame",0,.36,.275,3.20,.065,.19,"FireRedPaint",.008)
 for x in [-1.52,1.52]:
  B("Mounted canopy return",x,0,.275,.10,.81,.19,"FireRedPaint",.006)
  B("Wall plate",x,.38,.105,.12,.08,.21,"FirePowderSteel",.006)
  a,c=Vector((x,.35,.05)),Vector((x,-.30,.28));v=c-a
  ob=roundpart(*((a+c)/2),.035,v.length,"FirePowderSteel");ob.rotation_mode='QUATERNION';ob.rotation_quaternion=v.to_track_quat('Z','Y');mat("FirePowderSteel");ob.name="Overhead canopy brace"
def coping():
 B("Firebrick parapet",0,0,.17,8,.23,.34,"FireBrick",.005)
 B("Durable concrete coping",0,0,.36,8,.31,.056,"FireConcrete",.007)
 for x in [-3,-1,1,3]:B("Coping seams",x,0,.388,8/100,.30,.007,"FireRedPaint",.002)
def entry():
 B("Red lower leaf",0,0,.47,1.8,.085,.94,"FireRedPaint",.010)
 B("Red upper leaf",0,0,1.93,1.8,.085,.34,"FireRedPaint",.010)
 for x in [-.775,0,.775]:B("Steel uprights",x,0,1.35,.25,.085,.82,"FireRedPaint",.007)
 for a in [-1,1]:B("Simple vision glazing",a*.39,0,1.35,.50,.025,.78,"FireGlass",.003)
 for s in [-1,1]:
  B("Kick plate",0,s*.049,.15,1.70,.013,.25,"FirePowderSteel",.005)
  B("Simple pull handle",.65,s*.077,1.05,.11,.042,.14,"FireDarkRubber",.007)
def shutter():
 # Visual-only shutter occupying exactly the current narrow fictional opening.
 # The existing game state moves this single mesh vertically; no motor or
 # new real-world gate operating methods are represented.
 B("Workshop shutter shell",0,0,1.09,1.98,.065,2.18,"FireRedPaint",.005)
 for i in range(15):
  B("Pressed horizontal service panel",0,-.04,.073+i*.144,1.92,.034,.126,"FireRedPaint",0)
  B("Shallow panel shadow",0,-.059,.021+i*.144,1.91,.009,.020,"FireDarkRubber",0)
 B("Shutter foot bar",0,-.027,.071,1.98,.091,.116,"FirePowderSteel",.004)
 for x in [-.97,.97]:B("Simple edge trim",x,0,1.09,.040,.096,2.18,"FirePowderSteel",.004)
export("FireExteriorWall",lambda:centered(exterior),[(7.99,8.01),(.25,.28),(2.69,2.71)],["FireBrick","FireConcrete","FireRedPaint"],1800)
export("FireExteriorWindow",lambda:centered(lambda:exterior(True)),[(7.99,8.01),(.30,.32),(2.69,2.71)],["FireBrick","FireConcrete","FireRedPaint","FirePowderSteel","FireGlass"],5600)
export("FireInteriorWall",lambda:centered(interior),[(7.99,8.01),(.24,.26),(2.69,2.71)],["FireInteriorPaint","FireConcrete","FireRedPaint"],1500)
export("FireCanopy",lambda:centered(canopy),[(3.19,3.21),(.80,.84),(.36,.40)],["FirePowderSteel","FireRedPaint"],1800)
export("FireParapet",lambda:centered(coping),[(7.99,8.01),(.30,.32),(.38,.40)],["FireBrick","FireConcrete","FireRedPaint"],1300)
export("FirePublicDoor",lambda:centered(entry),[(1.79,1.81),(.19,.22),(2.09,2.11)],["FireRedPaint","FirePowderSteel","FireGlass","FireDarkRubber"],1800)
export("FireServiceShutter",lambda:centered(shutter),[(1.97,1.99),(.10,.15),(2.17,2.19)],["FireRedPaint","FirePowderSteel","FireDarkRubber"],1900)
