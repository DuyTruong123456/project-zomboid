"""Original static fictional aircraft cutaway shell and decorative wings.
No simulated flight, aerodynamic or mechanical systems.
"""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"AirportAluminum":(.67,.72,.73,1),"AirportHullStripe":(.20,.39,.45,1),"AirportGlass":(.23,.35,.42,1),"AirportLaminate":(.55,.61,.62,1),"AirportSteel":(.48,.53,.55,1),"AirportDark":(.16,.23,.28,1),"AirportRubber":(.14,.17,.18,1)})
def side():
 # Five passenger window centers aligned with actual model row positions,
 # plus an understated cockpit-side pane. The source span is eight metres
 # and fits the actual 16.5 m authored visual wall scale.
 centers=sorted([5.35/2.0625,3.73/2.0625,2.11/2.0625,.49/2.0625,-1.13/2.0625,-3.36])
 B("Lower curved shell",0,0,.535,8,.16,1.07,"AirportAluminum",.018)
 B("Upper shoulder shell",0,0,2.225,8,.16,.95,"AirportAluminum",.027)
 left=-4
 for x in centers:
  gap=.28
  w=x-gap/2-left
  if w>0:B("Hull window separator",left+w/2,0,1.42,w,.16,.70,"AirportAluminum",.005)
  left=x+gap/2
 B("Last separator",left+(4-left)/2,0,1.42,4-left,.16,.70,"AirportAluminum",.005)
 for face in [-1,1]:
  B("Painted hull stripe",0,face*.088,.83,8,.022,.17,"AirportHullStripe",.008)
  B("Lower panel reveal",0,face*.084,.25,8,.015,.035,"AirportDark",.002)
  for x in centers:
   # Rounded window edging, opaque tinted pane supports the original sight wall.
   for a in [-1,1]:B("Vertical window edge",x+a*.148,face*.081,1.42,.034,.05,.68,"AirportSteel",0)
   for z in [1.10,1.74]:B("Rounded horizontal edge",x,face*.081,z,.31,.05,.038,"AirportSteel",0)
   B("Cabin window pane",x,face*.074,1.42,.27,.023,.61,"AirportGlass",.015)
def wall():
 B("Molded cabin bulkhead",0,0,1.35,8,.16,2.7,"AirportLaminate",.020)
 for face in [-1,1]:
  B("Lower cabin wear band",0,face*.088,.30,8,.025,.60,"AirportDark",.009)
  B("Mid cabin trim",0,face*.095,1.16,8,.028,.036,"AirportSteel",.004)
 for x in [-2,0,2]:B("Panel seam",x,0,1.42,.015,.17,2.3,"AirportLaminate",0)
def custom(name,verts,faces,material_name):
 import bmesh
 mesh=b.data.meshes.new(name);mesh.from_pydata(verts,[],faces);mesh.update()
 bm=bmesh.new();bm.from_mesh(mesh);bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces));bm.to_mesh(mesh);bm.free();mesh.update()
 ob=b.data.objects.new(name,mesh);b.context.collection.objects.link(ob);ob.data.materials.append(mat(material_name));b.context.view_layer.objects.active=ob;ob.select_set(True)
 uv=mesh.uv_layers.new(name="SurfaceUV")
 for poly in mesh.polygons:
  # Tri-planar planar UVs; source metric scale remains explicit.
  axis=max(range(3),key=lambda i:abs(poly.normal[i]));u,v=[i for i in range(3) if i!=axis]
  for i in poly.loop_indices:
   co=mesh.vertices[mesh.loops[i].vertex_index].co;uv.data[i].uv=(co[u]*.5,co[v]*.5)
 return ob
def roof():
 # Curved closed shell cap, no flight or structural engineering behavior.
 # Slightly arched top over the existing rectangular game ceiling.
 n=16
 verts=[]
 for y in [-4,4]:
  for i in range(n+1):
   x=-4+8*i/n;z=.10+.65*math.sqrt(max(0,1-(x/4)**2));verts.append((x,y,z))
 for y in [-4,4]:
  for i in range(n+1):
   x=-4+8*i/n;z=.02+.62*math.sqrt(max(0,1-(x/4)**2));verts.append((x,y,z))
 a=n+1;faces=[]
 for i in range(n):faces.extend([(i,i+1,a+i+1,a+i),(2*a+i,3*a+i,3*a+i+1,2*a+i+1),(i,2*a+i,2*a+i+1,i+1),(a+i,a+i+1,3*a+i+1,3*a+i)])
 faces.extend([(0,a,3*a,2*a),(n,2*a+n,3*a+n,a+n)])
 custom("Closed curved visual roof",verts,faces,"AirportAluminum")
def overhead():
 B("Closed molded luggage fascia",0,0,.17,1.32,.39,.34,"AirportLaminate",.055)
 B("Recessed edge seam",0,-.197,.087,1.24,.028,.027,"AirportDark",.005)
 B("Recessed handle",0,-.217,.155,.18,.019,.043,"AirportSteel",.007)
 B("Ceiling mounting rail",0,.13,.31,1.32,.14,.05,"AirportSteel",.007)
def wing(sign):
 # Entire mesh is visual-only outside the actual cabin walls. Its root is
 # wider than the tip, with ordinary abstract painted panel lines.
 pts=[(-2.5,-1.36),(2.5,-.38),(2.5,.66),(-2.5,1.36)]
 verts=[(sign*x,y,z) for z in [.63,.83] for x,y in pts]
 faces=[(0,3,2,1),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)]
 if sign<0:faces=[tuple(reversed(f)) for f in faces]
 custom("Static grounded wing",verts,faces,"AirportAluminum")
 # The nacelle is a closed visual shell; no operational parts.
 x=sign*-.94
 ob=roundpart(x,0,.38,.35,1.46,"AirportAluminum");ob.rotation_euler.x=math.pi/2;ob.name="Static exterior nacelle";mat("AirportAluminum")
 C("Recessed dark nacelle cap",x,-.743,.38,.27,.029,"AirportDark")
 C("Decorative outer nacelle rim",x,-.722,.38,.33,.035,"AirportSteel")
 B("Static support casing",x,0,.61,.29,.72,.24,"AirportAluminum",.025)
export("AirportCabinSide",lambda:centered(side),[(7.99,8.01),(.19,.23),(2.69,2.71)],["AirportAluminum","AirportHullStripe","AirportDark","AirportSteel","AirportGlass"],4500)
export("AirportCabinWall",lambda:centered(wall),[(7.99,8.01),(.20,.23),(2.69,2.71)],["AirportLaminate","AirportDark","AirportSteel"],1600)
export("AirportCabinRoof",lambda:centered(roof),[(7.99,8.01),(7.99,8.01),(.72,.75)],["AirportAluminum"],250)
export("AirportOverheadBin",lambda:centered(overhead),[(1.31,1.33),(.40,.43),(.33,.35)],["AirportLaminate","AirportDark","AirportSteel"],850)
for name,sign in [("AirportWingRight",1),("AirportWingLeft",-1)]:
 export(name,lambda sign=sign:centered(lambda:wing(sign)),[(4.99,5.01),(2.70,2.74),(.79,.84)],["AirportAluminum","AirportDark","AirportSteel"],1200)

def cabin_door():
 # Cosmetic ordinary cabin bulkhead leaf on the existing game hinge, no
 # aviation locking or operation mechanism simulated.
 B("Molded lower door panel",0,0,.475,1.8,.078,.95,"AirportLaminate",.019)
 B("Upper door panel",0,0,1.91,1.8,.078,.38,"AirportLaminate",.018)
 for x,w in [(-.60,.60),(0,.35),(.60,.60)]:
  B("Closed cabin leaf side",x,0,1.34,w,.078,.78,"AirportLaminate",.012)
 for x in [-.30,.30]:
  B("Neutral door window",x,0,1.34,.23,.026,.69,"AirportGlass",.017)
 for face in [-1,1]:
  B("Protective lower rail",0,face*.043,.18,1.74,.015,.20,"AirportSteel",.006)
  B("Visual door pull",.65,face*.074,1.04,.104,.043,.148,"AirportRubber",.012)
export("AirportCabinDoor",lambda:centered(cabin_door),[(1.79,1.81),(.18,.21),(2.09,2.11)],["AirportLaminate","AirportGlass","AirportSteel","AirportRubber"],1900)
