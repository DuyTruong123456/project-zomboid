"""Original metric household front-loading washer, real visual hatch and one worn cloth.
The existing fixture service state and one-time recovered garment control presentation."""
import math,bmesh
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"ResidenceApplianceEnamel":(.71,.69,.62,1),"ResidenceApplianceTrim":(.27,.29,.28,1),
          "ResidenceApplianceSteel":(.54,.57,.56,1),"ResidenceWasherWindow":(.23,.34,.34,.22),
          "ResidenceWasherCloth":(.51,.61,.53,1)})
en="ResidenceApplianceEnamel";trim="ResidenceApplianceTrim";steel="ResidenceApplianceSteel";glass="ResidenceWasherWindow";cloth="ResidenceWasherCloth"
def ring(name,outer,inner,front,back,cz,m,square=False):
 n=36;v=[];faces=[]
 for outer_ring,y in ((True,front),(False,front),(False,back),(True,back)):
  for k in range(n):
   a=k*math.tau/n;cs,sn=math.cos(a),math.sin(a)
   if outer_ring and square:r=min(outer[0]/max(abs(cs),1e-6),outer[1]/max(abs(sn),1e-6))
   else:r=outer if outer_ring else inner
   v.append((r*cs,y,cz+r*sn))
 for i in range(4):
  j=(i+1)%4
  for k in range(n):
   q=(k+1)%n;faces.append((i*n+k,i*n+q,j*n+q,j*n+k))
 mesh=b.data.meshes.new(name);mesh.from_pydata(v,[],faces);mesh.update()
 bm=bmesh.new();bm.from_mesh(mesh);bmesh.ops.recalc_face_normals(bm,faces=bm.faces);bm.to_mesh(mesh);bm.free()
 mesh.materials.append(mat(m));uv=mesh.uv_layers.new(name="UVMap")
 for p in mesh.polygons:
  p.use_smooth=p.index//n==1 or (p.index//n==3 and not square)
  for k,j in enumerate(p.loop_indices):uv.data[j].uv=((k==1 or k==2)*.31,(k>=2)*.31)
 obj=b.data.objects.new(name,mesh);b.context.collection.objects.link(obj)
def washer():
 for x in (-.349,.349):B("Pressed enamel side",x,0,.45,.062,.63,.90,en,.013)
 B("Recessed original back plate",0,.263,.45,.636,.045,.90,en,.011)
 # The fixed rear often faces Greywood's isometric camera. Add original
 # stamped service-panel detail and visible capped sockets without altering
 # the cabinet footprint, actual front hinge or gameplay state.
 B("Rear pressed service plate",0,.290,.413,.476,.016,.566,steel,.012)
 B("Rear inset data plate",-.153,.301,.650,.124,.008,.057,trim,.004)
 for x in (-.204,.204):
  for z in (.158,.668):C("Rear service fastener",x,.301,z,.009,.009,trim)
 for i in range(6):B("Rear stamped vent seam",0,.301,.247+i*.038,.295,.007,.013,trim,.002)
 for x in (-.13,.13):
  C("Capped water service connection",x,.297,.778,.040,.025,steel)
  C("Unconnected dark service cap",x,.309,.778,.026,.009,trim)
 B("Upper rear cabinet join",0,.303,.847,.56,.012,.015,trim,.003)

 B("Base plinth",0,0,.045,.76,.63,.09,trim,.010)
 B("Rounded top",0,0,.869,.76,.63,.062,en,.016)
 B("Front control panel",0,-.298,.778,.66,.035,.147,en,.010)
 B("Bottom fascia",0,-.298,.119,.66,.035,.069,en,.008)
 ring("Square front around real round opening",(.332,.273),.231,-.323,-.292,.425,en,True)
 ring("Sturdy front drum bezel",.259,.222,-.337,-.300,.425,steel)
 ring("Gasket inside drum opening",.229,.209,-.307,-.245,.425,trim)
 ring("Continuous hollow metal drum",.224,.209,-.247,.134,.425,steel)
 C("Inner drum rear wall",0,.13,.425,.209,.027,trim)
 for k in range(12):
  a=k*math.tau/12
  C("Decorative stamped rear drum marks",.165*math.cos(a),.107,.425+.165*math.sin(a),.012,.007,steel)
 for x in (-.27,.27):B("Reinforced front lower foot",x,-.21,.041,.092,.086,.082,trim,.007)
 B("Detergent drawer seam",-.194,-.32,.797,.20,.018,.078,trim,.006)
 B("Drawer face",-.194,-.332,.797,.183,.018,.060,en,.006)
 C("Original control dial",.205,-.344,.794,.062,.036,trim)
 C("Dial inner face",.205,-.365,.794,.042,.013,steel)
 for x in (.038,.099):B("Blank unlit control button",x,-.334,.787,.037,.018,.039,trim,.004)
def hatch():
 # Original single round side hinge. Local origin bottom of centered door;
 # Unity places the real hinge at the actual front .345m, depth unchanged.
 ring("Round structural hatch",.252,.210,-.055,.035,.252,en)
 ring("Dark gasket ring",.217,.199,-.028,.024,.252,trim)
 C("Tinted closed glazing",0,-.005,.252,.201,.026,glass)
 B("Worn raised handle",.216,-.068,.252,.061,.041,.105,steel,.009)
 for z in (.15,.35):B("Hinge attachment",-.223,.028,z,.064,.034,.048,steel,.006)
def garment():
 B("Actual trapped folded fabric",0,0,.058,.22,.145,.112,cloth,.034)
 B("Visible folded sleeve",.045,-.005,.105,.16,.115,.07,cloth,.022)
 B("Second crossed fold",-.047,.024,.114,.11,.08,.06,cloth,.020)
 B("Seam edge",- .02,-.06,.071,.15,.015,.025,trim,.004)
export("ResidenceWasher",lambda:centered(washer),[(.75,.77),(.65,.71),(.89,.91)],[en,trim,steel],7600)
export("ResidenceWasherDoor",lambda:centered(hatch),[(.50,.53),(.11,.15),(.50,.52)],[en,trim,steel,glass],3600)
export("ResidenceWasherCloth",lambda:centered(garment),[(.21,.25),(.14,.16),(.14,.16)],[cloth,trim],1500)
