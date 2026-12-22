"""Original fictional public service desk and separate working drawer.
Only generic public lobby furniture; no real security layouts or equipment.
"""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"PoliceLaminate":(.28,.35,.40,1),"PoliceStone":(.59,.61,.59,1),"PoliceSteel":(.43,.47,.48,1),"PoliceRubber":(.12,.15,.17,1)})
def counter():
 B("Durable broad public worktop",0,0,.810,1.58,.70,.074,"PoliceStone",.025)
 B("Staff-side modesty panel",0,.283,.438,1.46,.055,.68,"PoliceLaminate",.015)
 for x in [-.74,.74]:
  B("Durable side return",x,0,.427,.08,.635,.765,"PoliceLaminate",.015)
  B("Base protection",x,0,.052,.10,.64,.10,"PoliceSteel",.009)
 # Lower return and real guide rails for original separate sliding drawer.
 B("Partial lower cabinet divider",0,.025,.151,.78,.54,.05,"PoliceLaminate",.008)
 for x in [-.375,.375]:B("Drawer guide",x,-.015,.443,.034,.52,.030,"PoliceSteel",.004)
 B("Under-worktop drawer upper panel",0,-.012,.690,.80,.52,.037,"PoliceLaminate",.008)
 B("Worktop cable grommet",- .41,.215,.846,.12,.075,.006,"PoliceRubber",.002)
 # Raised public counter edge with lower open accessible writing surface
 # at one end; no real security barriers or protection specifications.
 B("Raised public counter fascia",.28,-.254,.922,.98,.116,.16,"PoliceLaminate",.012)
 B("Public ledge",.28,-.258,1.008,1.04,.18,.054,"PoliceStone",.018)
 B("Public signage insert",.28,-.315,.931,.63,.018,.078,"PoliceSteel",.005)
def drawer():
 B("Drawer floor",0,0,.027,.71,.43,.054,"PoliceSteel",.005)
 B("Drawer facade",0,-.215,.123,.79,.048,.205,"PoliceLaminate",.012)
 B("Drawer back",0,.198,.12,.71,.035,.172,"PoliceSteel",.004)
 for x in [-.34,.34]:B("Drawer sides",x,0,.115,.035,.43,.18,"PoliceSteel",.004)
 B("Recessed pull",0,-.247,.125,.28,.044,.034,"PoliceRubber",.006)
export("PoliceReceptionDesk",lambda:centered(counter),[(1.57,1.60),(.69,.72),(1.02,1.05)],["PoliceLaminate","PoliceStone","PoliceSteel","PoliceRubber"],2600)
export("DrawerPoliceReception",lambda:centered(drawer),[(.78,.80),(.47,.51),(.22,.24)],["PoliceLaminate","PoliceSteel","PoliceRubber"],1100)
