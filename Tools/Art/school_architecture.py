"""Original Willow Academy masonry façade, light painted interiors and entry."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"SchoolBrick":(.56,.29,.23,1),"SchoolStone":(.67,.64,.55,1),"SchoolWallPaint":(.79,.79,.70,1),"SchoolLaminate":(.46,.56,.50,1),"SchoolSteel":(.39,.45,.43,1),"SchoolRubber":(.14,.17,.16,1),"SchoolGlass":(.28,.43,.47,1),"SchoolPlastic":(.30,.48,.38,1)})
def section(x,z,w,h):
 # Negative Blender Y is the exterior plane, positive Y the interior.
 B("Masonry structural core",x,0,z,w,.20,h,"SchoolBrick",.003)
 B("Painted internal plaster facing",x,.108,z,w,.025,h,"SchoolWallPaint",.002)
def exterior(window=False):
 if not window:section(0,1.35,8,2.70)
 else:
  section(0,.43,8,.86);section(0,2.51,8,.38)
  for x,w in [(-3.74,.52),(-1.24,.48),(1.24,.48),(3.74,.52)]:section(x,1.60,w,1.48)
  for x in [-2.5,0,2.5]:
   B("Wide classroom window frame",x,-.02,.868,2.02,.16,.075,"SchoolSteel",.005)
   B("Upper classroom window frame",x,-.02,2.315,2.02,.16,.075,"SchoolSteel",.005)
   for dx in [-.981,0,.981]:B("Classroom window mullion",x+dx,-.02,1.59,.062,.15,1.45,"SchoolSteel",.005)
   for dx in [-.49,.49]:
    B("Muted architectural glazing",x+dx,-.016,1.59,.918,.019,1.38,"SchoolGlass",.004)
   B("Continuous fixed upper ventilation rail",x,-.04,1.96,1.97,.088,.055,"SchoolSteel",.004)
   B("External cast sill",x,-.110,.826,2.08,.19,.076,"SchoolStone",.007)
   B("Internal window board",x,.125,.826,2.08,.12,.055,"SchoolStone",.006)
 B("Exterior concrete plinth",0,-.124,.17,8,.047,.34,"SchoolStone",.006)
 B("External lintel band",0,-.119,2.49,8,.037,.17,"SchoolStone",.006)
 B("Interior washable dado",0,.132,.43,8,.026,.62,"SchoolLaminate",.005)
 B("Interior resilient skirting",0,.151,.081,8,.026,.161,"SchoolRubber",.004)
def interior():
 B("Institutional plaster wall core",0,0,1.35,8,.17,2.7,"SchoolWallPaint",.005)
 for side in [-1,1]:
  B("Resilient classroom dado",0,side*.102,.43,8,.025,.64,"SchoolLaminate",.005)
  B("Green transition cap",0,side*.121,.758,8,.031,.054,"SchoolPlastic",.004)
  B("Rubber coved skirting",0,side*.124,.083,8,.027,.166,"SchoolRubber",.004)
def canopy():
 B("Shallow coated entrance roof",0,0,.332,5.8,1.62,.087,"SchoolSteel",.012)
 B("Front fascia",0,-.754,.278,5.80,.14,.177,"SchoolPlastic",.010)
 B("Rear fascia",0,.754,.278,5.80,.14,.177,"SchoolPlastic",.010)
 for x in [-2.83,2.83]:
  B("Canopy edge folded trim",x,0,.289,.116,1.62,.154,"SchoolSteel",.012)
 for x in [-2.39,0,2.39]:B("Bracing attachment",x,.67,.108,.19,.14,.216,"SchoolStone",.008)
 for y in [-.47,0,.47]:B("Visible soffit beam",0,y,.263,5.60,.085,.063,"SchoolSteel",.006)
def parapet():
 B("Low continuous masonry parapet",0,0,.145,8,.23,.29,"SchoolBrick",.006)
 B("Cast concrete coping",0,0,.319,8,.31,.058,"SchoolStone",.008)
 for x in [-3,-1,1,3]:B("Coping joint",x,0,.351,.015,.31,.006,"SchoolRubber",.001)
def entry():
 B("Lower institutional kick panel",0,0,.36,1.80,.087,.72,"SchoolPlastic",.012)
 B("Top rail",0,0,2.014,1.80,.085,.17,"SchoolSteel",.009)
 for x in [-.84,0,.84]:B("Glazed door upright",x,0,1.285,.12,.085,1.17,"SchoolSteel",.006)
 for x in [-.42,.42]:B("Glazing panel",x,0,1.286,.72,.025,1.17,"SchoolGlass",.004)
 for side in [-1,1]:
  B("Public push rail",0,side*.062,1.03,1.65,.043,.056,"SchoolSteel",.008)
  B("Wear-resistant toe strip",0,side*.048,.14,1.72,.013,.19,"SchoolStone",.005)
def classroom_door():
 B("Painted classroom lower leaf",0,0,.615,1.80,.082,1.23,"SchoolLaminate",.010)
 B("Painted classroom upper leaf",0,0,1.975,1.80,.082,.25,"SchoolLaminate",.009)
 B("Left solid mid panel",-.2575,0,1.54,1.285,.082,.62,"SchoolLaminate",.004)
 B("Right solid mid panel",.7875,0,1.54,.225,.082,.62,"SchoolLaminate",.004)
 for x in [.399,.661]:B("Observation casing upright",x,0,1.54,.033,.10,.62,"SchoolSteel",.005)
 for z in [1.245,1.835]:B("Observation casing crosspiece",.53,0,z,.29,.10,.033,"SchoolSteel",.005)
 B("Actual muted observation glazing",.53,0,1.54,.236,.025,.55,"SchoolGlass",.003)
 for side in [-1,1]:
  B("Ordinary handle",.71,side*.068,1.0,.14,.049,.058,"SchoolSteel",.006)
  B("Toe protection",0,side*.049,.14,1.70,.016,.20,"SchoolStone",.005)
def tread():
 B("Concrete stair tread",0,0,.106,1.435,1,.212,"SchoolStone",.014)
 B("Resilient non-slip nosing",0,-.442,.218,1.413,.11,.024,"SchoolRubber",.006)
export("SchoolExteriorWall",lambda:centered(exterior),[(7.99,8.01),(.30,.35),(2.69,2.71)],["SchoolBrick","SchoolWallPaint","SchoolStone","SchoolLaminate","SchoolRubber"],1800)
export("SchoolExteriorWindow",lambda:centered(lambda:exterior(True)),[(7.99,8.01),(.32,.42),(2.69,2.71)],["SchoolBrick","SchoolWallPaint","SchoolStone","SchoolLaminate","SchoolRubber","SchoolSteel","SchoolGlass"],5000)
export("SchoolInteriorWall",lambda:centered(interior),[(7.99,8.01),(.25,.30),(2.69,2.71)],["SchoolWallPaint","SchoolLaminate","SchoolPlastic","SchoolRubber"],1400)
export("SchoolCanopy",lambda:centered(canopy),[(5.79,5.81),(1.60,1.65),(.37,.40)],["SchoolSteel","SchoolStone","SchoolPlastic"],1700)
export("SchoolParapet",lambda:centered(parapet),[(7.99,8.01),(.30,.32),(.35,.37)],["SchoolBrick","SchoolStone","SchoolRubber"],1300)
export("SchoolPublicDoor",lambda:centered(entry),[(1.79,1.81),(.16,.20),(2.09,2.11)],["SchoolPlastic","SchoolSteel","SchoolStone","SchoolGlass"],1500)
export("SchoolClassroomDoor",lambda:centered(classroom_door),[(1.79,1.81),(.15,.20),(2.09,2.11)],["SchoolLaminate","SchoolSteel","SchoolStone","SchoolGlass"],1600)

export("SchoolStairTread",lambda:centered(tread),[(1.43,1.44),(.99,1.01),(.22,.24)],["SchoolStone","SchoolRubber"],400)
