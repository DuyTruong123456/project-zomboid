"""An original thin folded cloth layer on the existing relief cot; no added physical collision."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"FortBedding":(.60,.59,.48,1),"FortCanvas":(.40,.44,.33,1)})
def pad():
 B("Folded padding layer",0,0,.017,.77,.82,.034,"FortBedding",.013)
 for side in [-1,1]:
  B("Visible folded fabric edge",0,side*.4,.017,.74,.018,.031,"FortCanvas",.005)
export("FortCotPadding",lambda:centered(pad),[(.76,.78),(.81,.83),(.03,.04)],["FortBedding","FortCanvas"],400)
