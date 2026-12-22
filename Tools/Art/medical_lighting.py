"""Wall-mounted linear clinical luminaire for visible light in cutaway rooms."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P["MedicalLampDiffuser"]=(.77,.83,.81,1)
def luminaire():
 B("Wall mounting plate",0,.06,.065,.92,.046,.12,"MedicalSteel",.008)
 B("Face housing",0,.01,.066,.92,.10,.126,"MedicalPlastic",.014)
 B("Diffuser with inset edge",0,-.054,.061,.82,.059,.082,"MedicalLampDiffuser",.020)
 for x in [-.43,.43]:
  B(f"End cap {x}",x,-.024,.066,.050,.12,.105,"MedicalControl",.010)
  B(f"Mount fastening {x}",x,.080,.066,.038,.017,.045,"MedicalSteel",.004)
 for x in [-.30,-.15,0,.15,.30]:
  B(f"Diffuser retaining rib {x}",x,-.083,.061,.017,.014,.087,"MedicalPlastic",.004)
export("MedicalFluorescent",lambda:centered(luminaire),[(.91,.93),(.17,.19),(.12,.14)],["MedicalSteel","MedicalPlastic","MedicalControl","MedicalLampDiffuser"],1500)
