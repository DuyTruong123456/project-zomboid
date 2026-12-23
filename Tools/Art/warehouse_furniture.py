"""Original market-depot fittings in meters, bounded by existing fixture collision/loot.
No playable supplies baked into models. Blender 4.5 LTS, same validated FBX pipeline."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
# Reuse existing in-game material families (steel, laminate, dark trim, paper).
P.update({"MallSteel":(.48,.53,.52,1),"MallLaminate":(.32,.45,.45,1),
          "MallDark":(.16,.22,.23,1),"MallPaper":(.78,.77,.67,1),
          "MallBoard":(.62,.49,.34,1)})
def table():
    for x in [-.49,.49]:
        for y in [-.247,.247]:
            B("Square packing bench leg",x,y,.372,.053,.053,.744,"MallSteel",.004)
            B("Rubber foot",x,y,.019,.074,.074,.038,"MallDark",.005)
        B("Long side welded stretcher",x,0,.16,.049,.52,.053,"MallSteel",.004)
    B("Rear support beam",0,.247,.30,1.046,.052,.057,"MallSteel",.005)
    B("Scuffed packing worktop",0,0,.773,1.12,.625,.054,"MallLaminate",.007)
    B("Tough dark worktop edging",0,-.303,.773,1.10,.025,.053,"MallDark",.004)
    B("Lower empty packing shelf",0,.015,.235,1.01,.52,.042,"MallSteel",.004)
    # Printed station label attached to edge, not a loot item.
    B("Faded station number card",-.275,-.319,.773,.19,.005,.026,"MallPaper",.001)
def rack():
    for x in [-.40,.40]:
        for y in [-.282,.282]:
            B("Rolled steel perforated rack upright",x,y,.88,.052,.052,1.76,"MallSteel",.006)
            B("Anchored toe plate",x,y,.019,.08,.08,.038,"MallDark",.003)
        for z in [.25,.75,1.25,1.72]:
            B("Cross bracket",x,0,z,.041,.58,.046,"MallSteel",.003)
    for z in [.16,.66,1.16,1.66]:
        B("Empty stock shelf",0,0,z,.79,.58,.048,"MallLaminate",.005)
        B("Battered shelf label rail",0,-.300,z,.79,.025,.043,"MallDark",0)
        for x in [-.22,.22]:
            B("Paper shelf location marker",x,-.315,z,.17,.006,.028,"MallPaper",0)
    B("Rear rack anti-sway rail",0,.284,.87,.78,.043,.044,"MallSteel",.003)
def bench():
    for x in [-.92,0,.92]:
        for y in [-.34,.31]:
            B("Industrial seat leg",x,y,.207,.061,.066,.414,"MallSteel",.006)
            B("Rubber floor cap",x,y,.015,.088,.083,.03,"MallDark",0)
        B("Seat brace",x,0,.21,.053,.70,.05,"MallSteel",.004)
        B("Backrest post",x,.34,.65,.064,.062,.53,"MallSteel",.005)
    B("Worn staff seat",0,-.015,.443,2.034,.76,.077,"MallLaminate",.013)
    B("Sturdy backrest panel",0,.331,.752,2.034,.075,.29,"MallLaminate",.012)
    B("Rounded seat front edge",0,-.383,.438,2.02,.035,.07,"MallDark",.006)
    B("Rear long metal seat rail",0,.285,.376,1.96,.052,.065,"MallSteel",.004)
export("WarehousePackingTable",lambda:centered(table),[(1.11,1.13),(.62,.65),(.79,.81)],["MallSteel","MallDark","MallLaminate","MallPaper"],1900)
export("WarehouseReceivingRack",lambda:centered(rack),[(.87,.89),(.64,.65),(1.75,1.77)],["MallSteel","MallDark","MallLaminate","MallPaper"],3200)
export("WarehouseStaffBench",lambda:centered(bench),[(2.02,2.05),(.77,.82),(.91,.93)],["MallSteel","MallDark","MallLaminate"],2200)
