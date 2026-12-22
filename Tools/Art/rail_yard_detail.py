"""Original Greywood closed freight rolling stock and rail section; metre-scale inert visual geometry."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
import bmesh
P.update({"RailPaint":(.50,.21,.13,1),"RailDoor":(.32,.20,.15,1),"RailRust":(.38,.20,.11,1),
 "RailDark":(.12,.14,.14,1),"RailSteel":(.42,.44,.42,1),"RailStencil":(.76,.70,.54,1),
 "RailBallast":(.35,.33,.30,1),"RailTie":(.30,.23,.16,1),"RailSafety":(.64,.49,.14,1),"RailCargo":(.50,.36,.21,1)})
def profile(n,points,length,x,y,m,tile=1.3):
 # Closed extruded x/elevation section, independent actual material and UV.
 k=len(points);v=[(x+px,y+side*length*.5,z) for side in (-1,1) for px,z in points]
 faces=[tuple(reversed(range(k))),tuple(range(k,2*k))]+[(i,(i+1)%k,(i+1)%k+k,i+k) for i in range(k)]
 mesh=b.data.meshes.new(n);mesh.from_pydata(v,[],faces);mesh.update()
 bm=bmesh.new();bm.from_mesh(mesh);bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces));bm.to_mesh(mesh);bm.free();mesh.update()
 uv=mesh.uv_layers.new(name="UVMap").data
 for face in mesh.polygons:
  axis=max(range(3),key=lambda i:abs(face.normal[i]));u,w=[i for i in range(3) if i!=axis]
  for loop in face.loop_indices:
   pt=mesh.vertices[mesh.loops[loop].vertex_index].co
   uv[loop].uv=(pt[u]/tile,pt[w]/tile)
 ob=b.data.objects.new(n,mesh);b.context.collection.objects.link(ob);mesh.materials.append(mat(m));ob.select_set(True);b.context.view_layer.objects.active=ob
 return ob
def wheel(n,x,y,z,r,thick,m):
 ob=roundpart(x,y,z,r,thick,m);ob.rotation_euler.y=math.pi/2;ob.name=n;mat(m);return ob
def freight():
 B("Worn steel underframe",0,0,.56,2.44,7.44,.16,"RailDark",.012)
 B("Lower longitudinal sill",0,0,.71,2.53,7.40,.12,"RailRust",.008)
 for side in (-1,1):
  # True side skin and raised seam/rib geometry rather than a solid block.
  B("Ribbed weathered sheet side",side*1.205,0,1.52,.095,7.28,1.57,"RailPaint",.008)
  for y in (-3.53,-2.93,-2.33,-1.73,-1.21,1.21,1.73,2.33,2.93,3.53):
   B("Pressed vertical side rib",side*1.278,y,1.50,.055,.075,1.51,"RailRust",.004)
  B("Upper steel side rail",side*1.245,0,2.29,.12,7.39,.08,"RailDark",.005)
  B("Lower sliding door guide",side*1.29,0,.79,.12,2.54,.067,"RailSteel",.006)
  B("Upper sliding door guide",side*1.29,0,2.22,.12,2.54,.063,"RailSteel",.006)
  B("Closed freight sliding door",side*1.281,-.05,1.49,.09,2.10,1.37,"RailDoor",.012)
  for y in (-.98,-.63,-.28,.07,.42,.77,.98):B("Raised door corrugation",side*1.335,y,1.48,.027,.048,1.29,"RailRust",.003)
  B("Door old handle",side*1.330,.78,1.34,.05,.23,.065,"RailSteel",.006)
  B("Door stop",side*1.336,1.19,.91,.039,.12,.10,"RailDark",.005)
  for y in (-3.39,3.39):
   B("End corner upright",side*1.28,y,1.49,.075,.10,1.66,"RailSteel",.005)
   for h in (.86,1.14,1.42,1.70,1.98):
    B("Inert external grab rung",side*1.335,y,h,.042,.29,.039,"RailSteel",.003)
  B("Old freight identification plate",side*1.29,-2.62,1.94,.024,.67,.21,"RailStencil",.003)
  for j,(y,h,l) in enumerate([(-2.8,1.99,.24),(-2.8,1.93,.31),(-2.8,1.87,.18)]):B("Weathered number-plate stripe",side*1.306,y,h,.009,l,.017,"RailDark",.001)
 for end in (-1,1):
  B("Closed freight end sheet",0,end*3.64,1.50,2.45,.095,1.60,"RailPaint",.008)
  for z in (.89,1.20,1.51,1.82,2.10):B("Pressed end rib",0,end*3.709,z,2.36,.045,.085,"RailRust",.004)
  B("End sill",0,end*3.72,.59,2.49,.10,.16,"RailDark",.006)
  B("Decorative coupling housing",0,end*3.84,.52,.32,.22,.20,"RailSteel",.012)
  for x in (-.95,.95):B("Battered end step",x,end*3.70,.39,.29,.20,.05,"RailSteel",.006)
 # Curved roof is a closed extruded section with visible roof seams.
 roof=[(-1.31,2.28),(1.31,2.28),(1.31,2.36),(.98,2.48),(.56,2.57),(0,2.60),(-.56,2.57),(-.98,2.48),(-1.31,2.36)]
 profile("Curved riveted roof",roof,7.48,0,0,"RailDark")
 for y in (-2.78,-1.85,-.92,0,.92,1.85,2.78):
  for x,z in [(-1.06,2.46),(-.62,2.56),(-.19,2.594),(.19,2.594),(.62,2.56),(1.06,2.46)]:
   ob=B("Roof formed seam",x,y,z,.45,.033,.027,"RailSteel",.003)
   if abs(x)>1:ob.rotation_euler.y=-.20 if x<0 else .20
 for y in (-2.56,2.56):
  B("Two-axle truck bolster",0,y,.413,1.65,1.23,.22,"RailDark",.008)
  for side in (-1,1):
   B("Truck side frame",side*.70,y,.40,.16,1.42,.23,"RailRust",.009)
   for z in (-.46,.46):
    wheel("Flanged freight wheel",side*.70,y+z,.36,.27,.115,"RailDark")
    wheel("Exposed steel wheel rim",side*.769,y+z,.36,.235,.026,"RailSteel")
    wheel("Wheel hub",side*.79,y+z,.36,.095,.055,"RailRust")
  for z in (-.46,.46):wheel("Inert axle bar",0,y+z,.36,.044,1.31,"RailSteel")
def track():
 # Sloped packed ballast bed, not a flat rectangular slab.
 profile("Stone ballast shoulder",[(-1.40,0),(1.40,0),(1.15,.13),(-1.15,.13)],34,0,0,"RailBallast")
 for i in range(43):
  y=-16.8+i*.8
  ob=B("Weathered timber sleeper",0,y,.165,2.46,.23,.105,"RailTie",.006)
  ob.rotation_euler.z=(i%5-2)*.004
  for x in (-.69,.69):
   B("Rusted rail seat",x,y,.228,.23,.22,.024,"RailRust",0)
   for side in (-1,1):
    B("Visible ordinary rail fastener",x+side*.086,y,.25,.042,.072,.035,"RailDark",0)
 for x in (-.69,.69):
  # True rail head/web/foot profile, worn top above rusty fastening.
  profile("Rail foot and web",[(-.073,.229),(.073,.229),(.073,.255),(.025,.266),(.021,.333),(-.021,.333),(-.025,.266),(-.073,.255)],34,x,0,"RailRust")
  profile("Polished rounded rail head",[(-.048,.331),(.048,.331),(.053,.354),(.039,.370),(-.039,.370),(-.053,.354)],34,x,0,"RailSteel")
  for y in (-11.3,0,11.3):
   for side in (-1,1):B("Joint fishplate",x+side*.035,y,.288,.018,.45,.065,"RailDark",0)
def trolley():
 B("Battered maintenance deck",0,0,.435,2.12,3.31,.23,"RailSafety",.015)
 B("Trolley center underframe",0,0,.30,1.68,3.13,.16,"RailDark",.008)
 for side in (-1,1):
  B("Trolley edge strip",side*1.065,0,.54,.045,3.28,.075,"RailRust",.004)
  for y in (-.95,.95):
   wheel("Trolley wheel",side*.70,y,.27,.205,.093,"RailDark")
   wheel("Trolley wheel rim",side*.758,y,.27,.17,.025,"RailSteel")
 for y in (-.95,.95):wheel("Decorative trolley axle",0,y,.27,.035,1.36,"RailSteel")
 for x,y,w,d,h in [(-.45,-.57,.72,.88,.53),(.42,.56,.81,.84,.43)]:
  B("Closed wooden maintenance crate",x,y,.55+h/2,w,d,h,"RailCargo",.011)
  for a in (-1,1):
   B("Crate lid band",x+a*w*.32,y,.56+h,.075,d+.014,.027,"RailDark",.002)
   B("Wooden crate corner strip",x+a*w*.47,y,.55+h/2,.042,d+.008,h-.02,"RailTie",.004)
export("SawtoothFreightBoxcar",lambda:centered(freight),[(2.65,2.72),(7.7,7.94),(2.43,2.65)],["RailPaint","RailDoor","RailRust","RailDark","RailSteel","RailStencil"],18000)
export("SawtoothTrackSection",lambda:centered(track),[(2.77,2.83),(33.95,34.05),(.35,.38)],["RailBallast","RailTie","RailRust","RailDark","RailSteel"],24000)
export("SawtoothMaintenanceTrolley",lambda:centered(trolley),[(2.13,2.25),(3.27,3.38),(.95,1.20)],["RailSafety","RailDark","RailRust","RailSteel","RailCargo","RailTie"],7000)
