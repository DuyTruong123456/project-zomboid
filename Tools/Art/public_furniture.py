"""Original public waiting-room furniture and nonpatient clinical staff rest cot."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"PoliceLaminate":(.28,.35,.40,1),"PoliceStone":(.59,.61,.59,1),"PoliceSteel":(.43,.47,.48,1),"PoliceRubber":(.12,.15,.17,1),
          "MedicalVinyl":(.25,.43,.46,1),"MedicalLinen":(.72,.75,.69,1)})
def table():
 B("Formica writing top",0,0,.765,1.14,.645,.075,"PoliceLaminate",.022)
 B("Durable wiped-down writing surface",0,0,.804,1.115,.620,.012,"PoliceStone",.004)
 for x in [-.48,.48]:
  for y in [-.25,.25]:
   B("Square tubular table leg",x,y,.355,.046,.046,.710,"PoliceSteel",.006)
   B("Floor protective shroud",x,y,.023,.060,.060,.046,"PoliceRubber",.006)
  B("End frame cross rail",x,0,.635,.046,.55,.055,"PoliceSteel",.006)
 B("Public modesty screen",0,.254,.606,.925,.033,.215,"PoliceLaminate",.009)
 B("Undertop stiffener",0,-.248,.706,1.026,.042,.057,"PoliceSteel",.006)
def chair():
 for x in [-.21,.21]:
  for y in [-.207,.21]:
   B("Tubular chair leg",x,y,.208,.034,.034,.416,"PoliceSteel",.006)
   B("Rubber foot",x,y,.018,.049,.049,.036,"PoliceRubber",.005)
  B("Seat frame",x,0,.414,.043,.49,.046,"PoliceSteel",.007)
  B("Exposed back support",x,.228,.625,.031,.044,.42,"PoliceSteel",.006)
 B("Molded seat shell",0,-.019,.451,.482,.49,.06,"PoliceLaminate",.024)
 B("Charcoal vinyl seat panel",0,-.035,.488,.445,.445,.058,"PoliceRubber",.021)
 B("Molded back shell",0,.235,.744,.478,.077,.252,"PoliceLaminate",.031)
 B("Textured back inset",0,.194,.735,.418,.036,.192,"PoliceRubber",.012)
linen="MedicalLinen"
mat(linen)
exec("def cloth"+Path(__file__).with_name("medical_furniture.py").read_text().split("def cloth",1)[1].split("def make_bed",1)[0])
def cot():
 # Low, unpowered staff rest bed; no treatment controls, rails or clinical devices.
 for x in [-.79,.79]:
  for y in [-.34,.34]:
   B("Painted tubular cot leg",x,y,.238,.057,.057,.476,"MedicalSteel",.007)
   B("Rubber cot foot",x,y,.021,.082,.082,.042,"MedicalRubber",.008)
  B("Cot frame stretcher",x,0,.407,.061,.79,.045,"MedicalSteel",.008)
 for y in [-.375,.375]:B("Long cot support",0,y,.460,1.95,.058,.065,"MedicalSteel",.009)
 for x in [-.92,.92]:B("End support",x,0,.460,.06,.76,.065,"MedicalSteel",.009)
 B("Wipe-clean mattress support",0,0,.488,1.93,.806,.054,"MedicalPlastic",.016)
 B("Simple sealed vinyl rest mattress",0,0,.555,1.92,.800,.145,"MedicalVinyl",.044)
 cloth("Loose pillow",-.71,0,.664,.39,.54,.125,True)
 cloth("Folded staff blanket",.58,0,.657,.59,.75,.083)
 mat(linen)
 for y in [-.375,.375]:B("Low head support",-.975,y,.58,.043,.043,.30,"MedicalSteel",.008)
 B("Head end rail",-.975,0,.724,.048,.79,.05,"MedicalSteel",.010)
def public_rest():
 # Generic robust rest furniture, deliberately not a security specification.
 for x in [-.77,.77]:
  for y in [-.33,.33]:
   B("Cot support",x,y,.213,.059,.059,.426,"PoliceSteel",.007)
   B("Foot cap",x,y,.021,.076,.076,.042,"PoliceRubber",.007)
  B("End strut",x,0,.38,.072,.70,.06,"PoliceSteel",.010)
 for y in [-.36,.36]:B("Long support rail",0,y,.425,1.90,.065,.08,"PoliceSteel",.013)
 B("Rest deck",0,0,.46,1.95,.767,.082,"PoliceLaminate",.014)
 B("Dark wipe-clean mattress",0,0,.543,1.83,.73,.123,"PoliceRubber",.037)
 B("Raised pillow pad",-.68,0,.622,.34,.5,.086,"PoliceLaminate",.030)
 for x in [-.94,.94]:B("Low end metal return",x,0,.46,.055,.8,.12,"PoliceSteel",.012)
export("PoliceWritingTable",lambda:centered(table),[(1.12,1.16),(.63,.65),(.80,.82)],[ "PoliceLaminate","PoliceStone","PoliceSteel","PoliceRubber"],1900)
export("PolicePublicChair",lambda:centered(chair),[(.47,.52),(.49,.58),(.86,.89)],["PoliceLaminate","PoliceSteel","PoliceRubber"],2100)
export("MedicalStaffCot",lambda:centered(cot),[(1.97,2.10),(.79,.93),(.73,.78)],["MedicalSteel","MedicalPlastic","MedicalVinyl","MedicalLinen","MedicalRubber"],3100)

export("PoliceRestCot",lambda:centered(public_rest),[(1.94,2.10),(.77,.93),(.64,.70)],["PoliceSteel","PoliceLaminate","PoliceRubber"],2100)
