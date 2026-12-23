"""Original main Mercy walk-in canopy prototype, no ground posts or gameplay collider.
Unapplied prototype; generated only in isolated art directory after current test gates.
Dimensions in metres, front is Blender negative Y, converted to Unity +Z.
"""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"MedicalRoofSurface":(.23,.26,.25,1),"MedicalRoofSeam":(.16,.19,.19,1),
          "MedicalExteriorBase":(.39,.43,.42,1),"MedicalExteriorPanel":(.65,.68,.62,1),
          "MercyEntryDiffuser":(.30,.38,.37,1)})
def canopy():
    # Wall-supported deck with generous visually legible front fascia.
    B("Reinforced canopy deck",0,0,.33,5.52,1.54,.12,"MedicalSteel",.012)
    B("Weathered folded roof membrane",0,0,.405,5.52,1.55,.037,"MedicalRoofSurface",.003)
    for i in range(10):
        B("Standing seam", -2.475+i*.55,0,.434,.026,1.50,.030,"MedicalRoofSeam",.002)
    for side in [-1,1]:
        B("Deep side teal fascia",side*2.73,0,.32,.085,1.52,.34,"MedicalWallRail",.009)
        B("Side lower bright aluminum hem",side*2.744,0,.142,.065,1.50,.045,"MedicalSteel",.003)
        B("Side weathered stripe",side*2.775,-.10,.29,.013,1.16,.055,"MedicalExteriorPanel",.001)
        B("Wall receiver plate",side*2.07,.71,.15,.16,.09,.30,"MedicalSteel",.006)
        a,c=Vector((side*2.07,.68,.03)),Vector((side*2.07,-.20,.30))
        v=c-a; o=roundpart(*((a+c)/2),.042,v.length,"MedicalSteel")
        o.rotation_mode='QUATERNION';o.rotation_quaternion=v.to_track_quat('Z','Y');o.name="Wall-supported canopy brace"
        mat("MedicalSteel")
    for y in [-.739,.739]:
        B("Continuous structural fascia",0,y,.343,5.51,.081,.368,"MedicalWallRail",.009)
        B("Front/back lower hem",0,y,.151,5.50,.087,.046,"MedicalSteel",.004)
        B("Raised drip edge",0,y,.542,5.51,.088,.040,"MedicalExteriorPanel",.003)
    # This original frame field is empty: add true readable sign using runtime
    # text after measuring actual facing, rather than baking fictitious letters.
    B("Recessed forward wayfinding field",0,-.788,.355,4.60,.016,.255,"MedicalExteriorPanel",.005)
    B("Teal inset edge",0,-.800,.238,4.57,.010,.025,"MedicalWallRail",.001)
    for x in [-2.30,2.30]:
        B("Sign field end cap",x,-.801,.355,.030,.013,.25,"MedicalSteel",.002)
    for i in range(8):
        B("Underside folded ceiling panel",-2.415+i*.69,0,.249,.68,1.39,.038,"MedicalPlastic",.003)
    for x in [-1.74,0,1.74]:
        B("Recessed ceiling luminaire blank enclosure",x,0,.212,.60,.19,.063,"MedicalControl",.006)
        B("Unlit luminaire diffuser",x,0,.174,.54,.145,.025,"MercyEntryDiffuser",.003)
    B("Back edge wall flange",0,.727,.294,5.43,.065,.226,"MedicalSteel",.006)
export("MercyEntryCanopy",lambda:centered(canopy),[(5.50,5.60),(1.56,1.66),(.57,.64)],
       ["MedicalSteel","MedicalRoofSurface","MedicalRoofSeam","MedicalWallRail","MedicalExteriorPanel","MedicalPlastic","MedicalControl","MercyEntryDiffuser"],6000)
