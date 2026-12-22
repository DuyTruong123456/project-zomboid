"""Original worn domestic cooker and bottom-hinged door for Greywood.
Visual game assets only; no appliance functionality or new collision."""
import math
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"ResidenceApplianceEnamel":(.71,.69,.62,1),"ResidenceApplianceTrim":(.27,.29,.28,1),
          "ResidenceApplianceSteel":(.54,.57,.56,1),"ResidenceApplianceGlass":(.14,.20,.20,1)})
en="ResidenceApplianceEnamel";trim="ResidenceApplianceTrim";steel="ResidenceApplianceSteel";glass="ResidenceApplianceGlass"
def range_body():
    # Original .84 x .65 metre enclosing cabinet; cavity open at front.
    for sign in [-1,1]:
        B("Rounded enamel side",sign*.381,0,.46,.078,.65,.92,en,.013)
    B("Worn back panel",0,.292,.46,.69,.065,.92,en,.009)
    B("Lower enamel plinth",0,0,.055,.69,.65,.11,en,.008)
    B("Upper hob deck",0,0,.887,.84,.65,.066,en,.011)
    B("Dark oven cavity back",0,.248,.418,.67,.023,.61,trim,.005)
    B("Oven cavity floor",0,-.005,.130,.67,.61,.026,steel,.004)
    B("Oven cavity ceiling",0,-.005,.734,.67,.61,.026,trim,.004)
    # Finite fixed racks and rails are decorative, distinct from actual loot.
    for z in (.29,.52):
        for x in (-.28,.28):
            B("Pressed rack runner",x,-.002,z,.032,.58,.026,steel,.003)
        for i in range(6):
            B("Oven tray rail",0,-.25+i*.092,z,.55,.018,.019,steel,.002)
    # Top control panel is fixed; the actual hinged door below does not
    # carry the knobs away from their panel.
    B("Front control fascia",0,-.302,.799,.70,.052,.12,trim,.008)
    for x in (-.27,-.135,0,.135,.27):
        C("Worn dial",x,-.337,.803,.027,.026,steel)
        B("Dial pointer",x,-.355,.815,.006,.008,.018,trim,.001)
    for x in (-.20,.20):
        for y in (-.14,.14):
            # Low circular visual rings and central contrasting discs.
            o=roundpart(x,y,.928,.118,.027,trim);o.name="Dark hob ring";mat(trim)
            o=roundpart(x,y,.943,.086,.008,steel);o.name="Scraped hob cap";mat(steel)
    for x in (-.30,.30):
        B("Lower toe kick",x,-.274,.05,.12,.08,.072,trim,.004)
def range_door():
    # Grounded local origin at lower hinge for real in-game downward rotation.
    B("Enamel door",0,0,.335,.81,.065,.670,en,.018)
    B("Oven viewing surround",0,-.039,.321,.64,.019,.43,trim,.010)
    B("Dark recessed glass",0,-.051,.321,.56,.012,.35,glass,.009)
    for x in (-.26,.26):
        B("Handle ends",x,-.074,.565,.038,.050,.047,steel,.006)
    B("Full-width worn handle",0,-.103,.565,.55,.034,.041,steel,.008)
    B("Internal door skin",0,.048,.318,.60,.025,.40,trim,.008)
    for x in (-.29,.29):B("Hinge shoe",x,.021,.029,.09,.058,.05,steel,.005)
export("ResidenceRange",lambda:centered(range_body),[(.83,.85),(.65,.72),(.94,.96)],[en,trim,steel],6500)
export("ResidenceRangeDoor",lambda:centered(range_door),[(.80,.83),(.16,.20),(.66,.68)],[en,trim,steel,glass],3500)
