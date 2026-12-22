"""Original game-only ordinary car underside: visual assembly, no functional mechanism.
Fits the existing procedural wreck silhouette; permanently disabled cars have no new collision or loot.
"""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"WreckDark":(.22,.23,.21,1),"WreckRust":(.43,.30,.23,1),"WreckSteel":(.42,.43,.40,1),"WreckDust":(.36,.34,.29,1)})
def underside():
 # A visibly bent, asymmetric dark underfloor with battered removable
 # visual panels; decorative, no new usable fuel or component.
 B("Dark underfloor plate",0,0,.142,1.44,3.55,.115,"WreckDark",.008)
 for x,y,tilt in [(-.54,-.12,4),(.51,.17,-7)]:
  ob=B("Buckled longitudinal edge",x,y,.123,.17,3.49,.23,"WreckRust",.011);ob.rotation_euler.z=math.radians(tilt)
 for y,x in [(-1.25,-.04),(-.38,.08),(.48,-.06),(1.24,.03)]:
  ob=B("Scraped underbody cross piece",x,y,.106,1.31,.16,.19,"WreckSteel",.012);ob.rotation_euler.z=math.radians((y+1)*5)
 # Visible torn decorative casing and scraped panels. Different angled forms,
 # not an operating mechanical diagram.
 for x,y,angle,w in [(-.42,.89,-7,.46),(.23,-.99,13,.64),(.38,.50,-17,.35)]:
  ob=B("Damaged cover fragment",x,y,.047,w,.55,.094,"WreckDust",.012);ob.rotation_euler.z=math.radians(angle)
 B("Crushed irregular central housing",.04,-.55,.105,.42,.64,.21,"WreckSteel",.038)
 B("Collapsed front trim",-.15,-1.74,.106,1.28,.19,.21,"WreckRust",.015)
 B("Warped rear trim",.08,1.70,.095,1.41,.16,.19,"WreckRust",.016)
export("OverturnedWreckUnderside",lambda:centered(underside),[(1.4,1.7),(3.55,3.8),(.22,.26)],["WreckDark","WreckRust","WreckSteel","WreckDust"],2200)
