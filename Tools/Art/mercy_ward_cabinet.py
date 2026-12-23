"""Original Mercy ward pharmacy cabinet and independently moving access leaf.
Original dedicated ward pharmacy cabinet sized to existing .88 x .65 collision.
No medical supplies baked into mesh. Separate hinged door follows actual lock/open state.
"""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P["MedicalWindowGlass"]=(.25,.38,.4,1)
P["MedicalWardStatus"]=(.12,.15,.15,1)
def body():
    for side in [-1,1]:
        B("Powder-coated side panel",side*.414,0,.77,.042,.64,1.54,"MedicalPlastic",.009)
        # Mounted within the existing cabinet envelope; readable contrast on
        # the side seen from the actual isometric hospital view.
        B("Teal ward identification side plate",side*.439,-.09,1.17,.006,.32,.115,"MedicalWallRail",.001)
        B("Side plate recessed pale inset",side*.442,-.09,1.17,.004,.25,.052,"MedicalPlastic",0)
        B("Side lower dented reinforcing strip",side*.439,.02,.17,.006,.43,.044,"MedicalSteel",.001)
        B("Internal slotted shelf support",side*.371,-.02,.79,.028,.55,1.40,"MedicalSteel",.003)
        for k in range(6):
            B("Dark shelf rail perforation",side*.355,-.245,.25+k*.2,.011,.015,.028,"MedicalRubber",0)
    B("Continuous back sheet",0,.295,.77,.80,.05,1.54,"MedicalPlastic",.006)
    for z in [.075,.42,.78,1.14,1.52]:
        B("Empty removable formed steel shelf",0,-.005,z,.80,.563,.038,"MedicalSteel",.006)
        if z<1.5:B("Shelf retaining edge",0,-.286,z+.025,.80,.025,.045,"MedicalWallRail",.003)
    for x in [-.33,.33]:
        for y in [-.22,.22]:B("Anchored plinth foot",x,y,.025,.125,.10,.05,"MedicalRubber",.005)
    B("Faded teal upper crown",0,-.305,1.505,.78,.030,.068,"MedicalWallRail",.003)
    B("Top joint seam",0,-.313,1.535,.77,.015,.012,"MedicalRubber",0)
    B("Dark recessed lower fascia",0,-.288,.10,.72,.025,.105,"MedicalControl",.003)
    B("Fixed pharmacy room identification strip",0,-.29,1.47,.72,.025,.10,"MedicalWallRail",.005)
    B("Empty label holder",0,-.307,1.47,.39,.008,.044,"MedicalSteel",.002)
def leaf():
    B("Lower opaque powder coated leaf",0,0,.26,.88,.05,.52,"MedicalPlastic",.01)
    B("Upper door header",0,0,1.47,.88,.05,.14,"MedicalPlastic",.01)
    B("Intermediate reinforced door rail",0,0,.96,.88,.055,.065,"MedicalSteel",.004)
    for side in [-1,1]:
        B("Glazed door perimeter stile",side*.385,0,.96,.11,.05,.88,"MedicalPlastic",.006)
        for z in [.55,.93,1.37]:B("Frame rail edge",0,side*.030,z,.65,.018,.026,"MedicalSteel",.002)
    B("Tinted worn upper glazing",0,0,.967,.644,.022,.854,"MedicalWindowGlass",.008)
    for i in range(5):B("Lower panel horizontal ventilation impression",(i-2)*.105,-.033,.24,.075,.009,.018,"MedicalRubber",0)
    B("Recessed status plate",.31,-.041,.72,.105,.031,.26,"MedicalControl",.007)
    # No fake emissive light or pre-set status. Runtime will bind a discrete
    # indicator to the actual unpowered/locked/released state. The alarm is separate.
    B("Inset blank status lens",.31,-.058,.79,.043,.008,.024,"MedicalWardStatus",.002)
    B("Simple vertical pull",.335,-.081,.69,.032,.032,.135,"MedicalSteel",.007)
    B("Label bracket",-.16,-.032,.43,.24,.018,.055,"MedicalWallRail",.002)
    B("Blank faded identification card",-.16,-.045,.43,.19,.006,.037,"MedicalPlastic",0)
export("MercyWardCabinet",lambda:centered(body),[(.87,.89),(.63,.65),(1.53,1.57)],["MedicalPlastic","MedicalSteel","MedicalRubber","MedicalControl","MedicalWallRail"],4500)
export("MercyWardCabinetDoor",lambda:centered(leaf),[(.87,.89),(.11,.15),(1.53,1.57)],["MedicalPlastic","MedicalSteel","MedicalWindowGlass","MedicalControl","MedicalRubber","MedicalWallRail","MedicalWardStatus"],4500)
