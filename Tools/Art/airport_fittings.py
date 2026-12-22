"""Original regional terminal check-in, grounded cabin and departure seats."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"AirportLaminate":(.55,.61,.62,1),"AirportSteel":(.48,.53,.55,1),"AirportDark":(.16,.23,.28,1),"AirportFabric":(.21,.35,.42,1),"AirportScreen":(.17,.31,.33,1),"AirportRubber":(.14,.17,.18,1)})
def counter():
 # Counter, separate recessed closed drawer and empty visual bag-weighing tray.
 for side in [-1,1]:
  B("Molded check-in side",-.29+side*.576,0,.418,.25,.65,.79,"AirportLaminate",.023)
 B("Durable staff modesty panel",-.29,.278,.416,.91,.07,.77,"AirportLaminate",.012)
 B("Lower closed storage panel",-.29,-.27,.225,.91,.06,.36,"AirportLaminate",.012)
 B("Upper drawer cover",-.29,-.02,.705,.90,.55,.08,"AirportLaminate",.009)
 for side in [-1,1]:B("Actual drawer guide",-.29+side*.40,0,.444,.035,.48,.032,"AirportSteel",.003)
 B("Outer worktop",-.29,0,.842,1.45,.70,.066,"AirportSteel",.016)
 B("Dark passenger worktop inset",-.29,-.04,.879,1.39,.52,.020,"AirportDark",.008)
 B("Bag platform foundation",.706,.00,.061,.54,.65,.122,"AirportSteel",.009)
 B("Empty bag platform surface",.706,.00,.143,.53,.63,.041,"AirportRubber",.009)
 B("Bag platform edge",.96,0,.195,.034,.62,.095,"AirportSteel",.009)
 B("Blank display stand",-.52,.12,.956,.12,.14,.154,"AirportSteel",.007)
 B("Neutral check-in display shell",-.52,.12,1.13,.34,.07,.22,"AirportDark",.015)
 B("Inactive check-in screen",-.52,.079,1.13,.29,.012,.172,"AirportScreen",.007)
 B("Generic passenger counter fascia",-.29,-.347,.697,1.37,.025,.094,"AirportDark",.010)
def drawer():
 B("Drawer floor",0,0,.027,.71,.43,.054,"AirportSteel",.005)
 B("Drawer front",0,-.215,.123,.79,.048,.205,"AirportLaminate",.010)
 B("Drawer rear",0,.198,.12,.71,.035,.172,"AirportSteel",.004)
 for x in [-.34,.34]:B("Drawer side",x,0,.115,.035,.43,.18,"AirportSteel",.004)
 B("Recessed finger pull",0,-.247,.125,.28,.044,.034,"AirportDark",.007)
def departure():
 # Genuine open slotted metal back with structural chair base, not printed dots.
 B("Beam base",0,.0,.275,.49,.30,.075,"AirportSteel",.007)
 for x in [-.188,.188]:
  B("Supporting leg",x,0,.143,.055,.38,.285,"AirportSteel",.009)
  B("Anti-slide ground rail",x,0,.025,.082,.46,.05,"AirportRubber",.008)
  B("Arm rail",x,.01,.632,.064,.38,.044,"AirportSteel",.008)
  B("Arm vertical support",x,.17,.446,.044,.06,.35,"AirportSteel",.007)
 B("Molded seat shell",0,-.035,.445,.46,.48,.065,"AirportSteel",.016)
 B("Worn seat pad",0,-.05,.491,.38,.43,.060,"AirportDark",.018)
 for x in [-.218,.218]:B("Back structural frame",x,.218,.722,.04,.071,.48,"AirportSteel",.006)
 for i in range(5):B("Open steel back slat",0,.218,.545+i*.085,.43,.050,.046,"AirportSteel",.004)
 B("Top rolled edge",0,.218,.966,.46,.067,.045,"AirportSteel",.008)
def cabin():
 # Compact original passenger seat with closed tray, fabric back, pocket and
 # fixed armrest. No flight-control systems or real safety instructions.
 for x in [-.178,.178]:
  B("Floor mounted cabin support",x,.02,.233,.050,.40,.466,"AirportSteel",.008)
  B("Armrest support",x,.15,.530,.061,.058,.21,"AirportDark",.006)
  B("Molded armcap",x,-.025,.635,.066,.38,.055,"AirportDark",.012)
 B("Seat shell",0,-.035,.464,.41,.48,.060,"AirportDark",.012)
 B("Seat cushion",0,-.047,.502,.422,.47,.092,"AirportFabric",.030)
 B("Back housing",0,.215,.790,.462,.123,.51,"AirportLaminate",.026)
 B("Fabric back pad",0,.154,.801,.395,.067,.449,"AirportFabric",.024)
 B("Headrest cloth",0,.137,.952,.373,.045,.141,"AirportFabric",.015)
 B("Closed tray table",0,.286,.775,.368,.042,.251,"AirportLaminate",.014)
 B("Tray recess handle",0,.314,.858,.072,.013,.026,"AirportDark",.004)
 B("Empty document pocket",0,.290,.513,.353,.044,.146,"AirportDark",.005)
export("AirportCheckinDesk",lambda:centered(counter),[(1.95,2.02),(.69,.72),(1.23,1.26)],["AirportLaminate","AirportSteel","AirportDark","AirportRubber","AirportScreen"],2300)
export("DrawerAirportCheckin",lambda:centered(drawer),[(.78,.80),(.47,.51),(.22,.24)],["AirportLaminate","AirportSteel","AirportDark"],1200)
export("AirportDepartureSeat",lambda:centered(departure),[(.48,.52),(.51,.59),(.97,1.01)],["AirportSteel","AirportDark","AirportRubber"],2600)
export("AirportCabinSeat",lambda:centered(cabin),[(.45,.49),(.59,.65),(1.04,1.07)],["AirportSteel","AirportDark","AirportFabric","AirportLaminate"],2300)
