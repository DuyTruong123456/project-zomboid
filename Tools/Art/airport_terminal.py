"""Original compact regional terminal glazed facade, cladding, and public entry."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"AirportAluminum":(.67,.72,.73,1),"AirportHullStripe":(.20,.39,.45,1),"AirportGlass":(.23,.35,.42,1),"AirportLaminate":(.55,.61,.62,1),"AirportSteel":(.48,.53,.55,1),"AirportDark":(.16,.23,.28,1),"AirportWallPaint":(.76,.76,.71,1),"AirportConcrete":(.59,.60,.57,1)})
def facade():
 # Visually glazed curtain wall; opaque tinted panes preserve the original
 # gameplay wall sight/collision. Ordinary public architecture only.
 B("Terminal low base",0,0,.21,8,.20,.42,"AirportConcrete",.008)
 B("Upper panel support",0,0,2.50,8,.20,.40,"AirportAluminum",.010)
 for i in range(5):
  x=-3.20+i*1.60
  B("Recessed dark glass pane",x,0,1.37,1.49,.028,1.88,"AirportGlass",.008)
  for side in [-1,1]:
   for a in [-1,1]:B("Vertical window frame",x+a*.765,side*.088,1.37,.071,.06,1.91,"AirportSteel",.005)
   for z in [.43,2.31]:B("Horizontal window frame",x,side*.091,z,1.56,.07,.075,"AirportSteel",.004)
   B("Mid-height visual mullion",x,side*.093,1.46,1.52,.047,.047,"AirportDark",0)
 for x in [-3.965,3.965]:B("Terminal structural jamb",x,0,1.35,.07,.24,2.7,"AirportAluminum",.006)
def opaque():
 B("Terminal panel core",0,0,1.35,8,.19,2.7,"AirportAluminum",.006)
 for side in [-1,1]:
  B("Durable concrete base",0,side*.109,.22,8,.035,.44,"AirportConcrete",.005)
  B("Weathered transit accent band",0,side*.11,2.50,8,.028,.22,"AirportHullStripe",.005)
  for i in range(7):
   B("Vertical cladding seam",-3+i,side*.102,1.42,.015,.01,1.82,"AirportDark",0)
def interior():
 B("Warm terminal interior wall",0,0,1.35,8,.17,2.7,"AirportWallPaint",.003)
 for side in [-1,1]:
  B("Protective terminal skirting",0,side*.10,.15,8,.03,.30,"AirportConcrete",.005)
  B("Public wall guard",0,side*.105,.83,8,.035,.087,"AirportSteel",.004)
def canopy():
 B("Public terminal overhead slab",0,0,.43,8.5,1.80,.10,"AirportAluminum",.012)
 B("Front terminal fascia",0,-.86,.376,8.5,.09,.18,"AirportHullStripe",.010)
 B("Rear frame",0,.86,.376,8.5,.09,.18,"AirportSteel",.007)
 for x in [-4.17,4.17]:
  B("Canopy return",x,0,.38,.16,1.8,.17,"AirportHullStripe",.008)
 for x in [-3.65,-1.8,1.8,3.65]:
  B("Overhead support mount",x,.84,.105,.12,.11,.21,"AirportSteel",.007)
  a,c=Vector((x,.80,.06)),Vector((x,-.58,.345));v=c-a
  o=roundpart(*((a+c)/2),.035,v.length,"AirportSteel");o.rotation_mode='QUATERNION';o.rotation_quaternion=v.to_track_quat('Z','Y');o.name="Overhead canopy brace";mat("AirportSteel")
 for i in range(6):B("Under-roof linear trim",-3.3+i*1.32,0,.354,.87,.075,.045,"AirportSteel",.004)
def parapet():
 B("Metal terminal parapet",0,0,.17,8,.23,.34,"AirportAluminum",.005)
 B("Metal coping",0,0,.361,8,.31,.05,"AirportSteel",.007)
 for x in [-3,-1,1,3]:B("Subtle seam",x,0,.385,.012,.31,.006,"AirportDark",0)
def entry():
 B("Lower metal door leaf",0,0,.325,1.8,.085,.65,"AirportSteel",.008)
 B("Upper leaf rail",0,0,2.017,1.8,.085,.166,"AirportSteel",.008)
 for x in [-.845,0,.845]:B("Dark door frame",x,0,1.30,.110,.085,1.30,"AirportSteel",.008)
 for x in [-.418,.418]:B("Public entrance glazing",x,0,1.30,.714,.026,1.27,"AirportGlass",.005)
 for side in [-1,1]:
  B("Public push rail",0,side*.063,1.05,1.69,.044,.06,"AirportDark",.007)
  B("Large bottom wear plate",0,side*.047,.14,1.73,.014,.21,"AirportAluminum",.005)
export("AirportTerminalFacade",lambda:centered(facade),[(7.99,8.01),(.24,.27),(2.69,2.71)],["AirportConcrete","AirportAluminum","AirportGlass","AirportSteel","AirportDark"],5900)
export("AirportTerminalWall",lambda:centered(opaque),[(7.99,8.01),(.24,.26),(2.69,2.71)],["AirportAluminum","AirportConcrete","AirportHullStripe","AirportDark"],1500)
export("AirportTerminalInterior",lambda:centered(interior),[(7.99,8.01),(.23,.25),(2.69,2.71)],["AirportWallPaint","AirportConcrete","AirportSteel"],1000)
export("AirportTerminalCanopy",lambda:centered(canopy),[(8.49,8.51),(1.79,1.82),(.47,.49)],["AirportAluminum","AirportHullStripe","AirportSteel"],2400)
export("AirportTerminalParapet",lambda:centered(parapet),[(7.99,8.01),(.30,.32),(.38,.40)],["AirportAluminum","AirportSteel","AirportDark"],900)
export("AirportTerminalDoor",lambda:centered(entry),[(1.79,1.81),(.16,.20),(2.09,2.11)],["AirportSteel","AirportGlass","AirportDark","AirportAluminum"],1400)
def board():
 P["AirportScreen"]=(.17,.31,.33,1)
 B("Wall-mounted display casing",0,0,.34,2.42,.12,.68,"AirportDark",.019)
 B("Inset display bezel",0,-.064,.34,2.32,.033,.585,"AirportSteel",.011)
 B("Blank display face",0,-.084,.34,2.20,.014,.493,"AirportScreen",.008)
 for x in [-.92,.92]:B("Wall support",x,.059,.34,.12,.06,.34,"AirportSteel",.006)
export("AirportFlightBoard",lambda:centered(board),[(2.40,2.43),(.17,.19),(.67,.69)],["AirportDark","AirportSteel","AirportScreen"],750)
