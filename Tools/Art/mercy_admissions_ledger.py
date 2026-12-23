"""Original wall-mounted admissions clipboard for the real Mercy ledger only.
No real patient data, no glowing item markers, no extra inventory.
Original note 4905 on the west wall, yaw90, height .86m. Unity +Z faces interior.
Prototype only until Blender metric validation and actual in-game review.
"""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"MedicalLedgerPaper":(.76,.72,.61,1),"MedicalLedgerInk":(.19,.24,.26,1),
          "MedicalLedgerTab":(.49,.12,.105,1),"MedicalExteriorBase":(.33,.37,.37,1)})
def ledger():
    # Wall carrier, usable accessible hand-height clipboard and original
    # forms. Readable context from actual existing note interaction, not a
    # new fictitious document or magically highlighted object.
    B("Wall mounting plate",0,.013,.247,.38,.026,.494,"MedicalControl",.008)
    for x in [-.148,.148]:
        B("Wall mounting flange",x,.027,.246,.04,.031,.462,"MedicalSteel",.003)
    B("Clip board",0,-.017,.239,.344,.035,.468,"MedicalWallRail",.007)
    B("Aged rear page stack",0,-.044,.229,.307,.010,.419,"MedicalLedgerPaper",.003)
    B("Offset folded lower page",- .008,-.052,.223,.29,.010,.407,"MedicalLedgerPaper",.002)
    B("Main admissions form",.003,-.060,.230,.288,.010,.411,"MedicalLedgerPaper",.002)
    B("Header ink rule",.004,-.067,.385,.245,.003,.009,"MedicalLedgerInk",0)
    B("Header narrow left crease",-.114,-.067,.403,.014,.003,.017,"MedicalLedgerTab",.001)
    B("Metal top pressure clip",0,-.068,.440,.164,.036,.046,"MedicalSteel",.005)
    B("Pressed clip release",0,-.089,.452,.092,.023,.026,"MedicalControl",.003)
    for row in range(7):
        z=.344-row*.039
        B("Ruled line",.022,-.068,z,.211,.003,.0045,"MedicalLedgerInk",0)
        for dy in [-.006,.006]:B("Box top or bottom",-.103,-.068,z+dy,.013,.003,.002,"MedicalLedgerInk",0)
        for dx in [-.006,.006]:B("Box side",-.103+dx,-.068,z,.002,.003,.014,"MedicalLedgerInk",0)
        if row in (0,1,3):
            # Forms only: a few abstract strokes, no invented readable names.
            B("Faded handwritten tick",-.101,-.070,z,.009,.002,.006,"MedicalLedgerTab",0)
    B("Blank lower signature rule",.037,-.068,.075,.177,.003,.004,"MedicalLedgerInk",0)
    B("Emergency folio red tab",.156,-.057,.295,.044,.007,.069,"MedicalLedgerTab",.002)
    B("Corner lift",.125,-.072,.041,.027,.007,.034,"MedicalLedgerPaper",.002)
export("MercyAdmissionsLedger",lambda:centered(ledger),[(.37,.40),(.11,.15),(.49,.52)],
       ["MedicalControl","MedicalSteel","MedicalWallRail","MedicalLedgerPaper","MedicalLedgerInk","MedicalLedgerTab"],3500)
