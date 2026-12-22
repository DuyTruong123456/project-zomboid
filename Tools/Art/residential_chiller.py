"""Original domestic fridge housing and actual hinged door; game visuals only."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"ResidenceApplianceEnamel":(.71,.69,.62,1),"ResidenceApplianceTrim":(.27,.29,.28,1),
          "ResidenceApplianceSteel":(.54,.57,.56,1),"ResidenceApplianceGlass":(.14,.20,.20,1),
          "ResidenceChillerLiner":(.81,.82,.77,1),"ResidenceChillerBin":(.55,.65,.64,1)})
en="ResidenceApplianceEnamel";trim="ResidenceApplianceTrim";steel="ResidenceApplianceSteel";liner="ResidenceChillerLiner";bin="ResidenceChillerBin"
def cabinet():
    # Existing fixture envelope .90 x .65 x 1.85m. Actual closed shell
    # components frame an open cavity; stock remains the original container.
    for side in [-1,1]:
        B("Rounded enamel side",side*.407,0,.925,.086,.65,1.85,en,.018)
        B("Wipeable interior side liner",side*.349,-.005,.93,.030,.603,1.73,liner,.012)
    B("Enamel insulated back",0,.285,.925,.728,.080,1.85,en,.014)
    B("Inner rear lining",0,.229,.93,.690,.033,1.73,liner,.008)
    B("Lower kick plinth",0,0,.052,.90,.65,.104,trim,.010)
    B("Rounded cabinet top",0,0,1.818,.90,.65,.064,en,.018)
    B("Interior base shelf",0,-.005,.139,.69,.60,.048,liner,.008)
    B("Interior ceiling",0,-.005,1.779,.69,.60,.044,liner,.008)
    # Fixed shelves and their front lip, separated from the real door model.
    for z in (.50,.84,1.16,1.42):
        B("Interior shelf",0,-.004,z,.68,.57,.023,bin,.004)
        B("Pressed shelf front lip",0,-.285,z+.015,.68,.027,.049,liner,.004)
    B("Freezer compartment divider",0,0,1.47,.69,.60,.058,liner,.006)
    for x in (-.174,.174):
        B("Produce bin base",x,-.009,.185,.326,.52,.042,bin,.009)
        B("Produce bin front",x,-.273,.274,.326,.038,.171,bin,.013)
        B("Produce bin recessed grip",x,-.296,.324,.19,.008,.035,trim,.005)
    B("Blank thermostat housing",.273,.167,1.65,.12,.09,.092,liner,.008)
    C("Thermostat knob",.273,.110,1.65,.025,.013,trim)
    # Small capped feet sit within the cabinet footprint.
    for x in (-.32,.32):
        for y in (-.23,.23): B("Low foot",x,y,.026,.075,.072,.052,trim,.006)
def door():
    # One actual mapped door rotates on the existing original side hinge.
    B("Enamel moving outer skin",0,0,.925,.89,.069,1.85,en,.022)
    B("Inner door lining",0,.045,.925,.80,.032,1.73,liner,.018)
    # Physical dark seam separates freezer and refrigerator visually only.
    B("Refrigerator section seam",0,-.041,1.27,.86,.012,.019,trim,.003)
    # Handle anchors and grip are raised from the outer surface.
    for height,span in ((.85,.31),(1.55,.19)):
        for z in (height-span*.5,height+span*.5):
            B("Handle attachment",.327,-.066,z,.069,.043,.043,steel,.008)
        B("Worn raised handle",.327,-.094,height,.046,.036,span+.06,steel,.010)
    # Bounded decorative inside door pockets visible when opened.
    for z in (.27,.64,1.04,1.53):
        B("Door shelf base",0,.082,z,.67,.086,.028,liner,.005)
        B("Door pocket front",0,.126,z+.069,.67,.023,.132,bin,.009)
        for x in (-.324,.324):B("Door pocket end",x,.086,z+.069,.026,.085,.132,liner,.005)
    B("Gasket strip left",-.39,.057,.925,.026,.014,1.72,trim,.003)
    B("Gasket strip right",.39,.057,.925,.026,.014,1.72,trim,.003)
export("ResidenceChiller",lambda:centered(cabinet),[(.89,.91),(.64,.66),(1.84,1.86)],[en,trim,liner,bin],6000)
export("ResidenceChillerDoor",lambda:centered(door),[(.88,.90),(.22,.27),(1.84,1.86)],[en,trim,steel,liner,bin],5500)
