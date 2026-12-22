"""Original display-window components; featureless retail bust forms, not live actors."""
from pathlib import Path
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"MallLaminate":(.32,.45,.45,1),"MallSteel":(.48,.53,.52,1),"MallDark":(.16,.22,.23,1),"MallGlass":(.31,.48,.49,1),"MallScreen":(.21,.37,.38,1),"MallDisplayLight":(.76,.67,.44,1),"MallForm":(.65,.63,.55,1),"MallFabricOchre":(.52,.32,.18,1),"MallFabricMoss":(.31,.43,.32,1)})
def display():
 B("Recessed display dark backdrop",0,.12,1.03,3.47,.080,1.94,"MallDark",.006)
 for x in [-1.70,1.70]:B("Vertical brushed metal frame",x,.088,1.03,.055,.112,1.94,"MallSteel",.007)
 B("Top display fascia",0,.09,1.967,3.47,.16,.084,"MallSteel",.008)
 B("Lower display platform",0,-.025,.254,3.47,.365,.492,"MallLaminate",.012)
 B("Platform kick plate",0,-.194,.068,3.41,.052,.12,"MallSteel",.005)
 B("Fitted display shelf surface",0,-.024,.511,3.47,.369,.043,"MallDark",.006)
 B("Blank strip light housing",0,.00,1.91,3.35,.083,.083,"MallSteel",.006)
 B("Actual display strip diffuser",0,-.039,1.873,3.31,.053,.030,"MallDisplayLight",.005)
def screen():
 B("Stable display stand foot",0,0,.023,.32,.22,.046,"MallDark",.016)
 B("Monitor neck",0,.02,.117,.058,.064,.185,"MallSteel",.008)
 B("Terminal monitor shell",0,.01,.32,.49,.084,.333,"MallDark",.023)
 B("Dark recessed bezel",0,-.035,.32,.463,.018,.304,"MallSteel",.008)
 B("Blank standby panel",0,-.046,.32,.421,.010,.263,"MallScreen",.005)
def ellipsoid(name,x,y,z,w,d,h,material_name):
 b.ops.mesh.primitive_uv_sphere_add(segments=20,ring_count=12,location=(x,y,z))
 o=b.context.object;o.name=name;o.scale=(w/2,d/2,h/2)
 b.ops.object.transform_apply(location=False,rotation=False,scale=True)
 for f in o.data.polygons:f.use_smooth=True
 o.data.materials.append(mat(material_name))
def body(material_name,other=False):
 # Curved bust silhouette, closed topology and smooth controlled normals.
 # Neck and face remain featureless shop fittings.
 profile=[(.36,.10,.07),(.41,.154,.09),(.51,.18,.11),(.65,.16,.104),(.78,.201,.105),(.86,.23,.089),(.93,.19,.086),(.98,.083,.067)]
 verts=[];faces=[];sides=20
 for z,rx,ry in profile:
  for i in range(sides):
   a=2*math.pi*i/sides;verts.append((rx*math.cos(a),ry*math.sin(a),z))
 for j in range(len(profile)-1):
  for i in range(sides):
   a=j*sides+i;c=j*sides+(i+1)%sides
   faces.append((a,c,c+sides,a+sides))
 faces += [tuple(reversed(range(sides))),tuple((len(profile)-1)*sides+i for i in range(sides))]
 mesh=b.data.meshes.new("Original formed fabric torso");mesh.from_pydata(verts,[],faces);mesh.update()
 uv=mesh.uv_layers.new()
 for face in mesh.polygons:
  face.use_smooth=len(face.vertices)==4
  for li in face.loop_indices:
   x,y,z=mesh.vertices[mesh.loops[li].vertex_index].co;uv.data[li].uv=(math.atan2(y,x)/math.tau+.5,z)
 o=b.data.objects.new("Molded clothed torso",mesh);b.context.collection.objects.link(o);o.data.materials.append(mat(material_name))
 for side in [-1,1]:
  # Tapered, sloped sleeve cuffs overlap the same torso shoulder. The
  # ends are flat fabric caps rather than detached spherical shoulder balls.
  sv=[];sf=[];n=16
  for x,z,ry,rz in [(.168,.872,.091,.082),(.213,.849,.089,.080),(.252,.813,.075,.064)]:
   for i in range(n):
    a=math.tau*i/n;sv.append((side*x,ry*math.cos(a),z+rz*math.sin(a)))
  for j in range(2):
   for i in range(n):
    a=j*n+i;c=j*n+(i+1)%n;face=(a,c,c+n,a+n);sf.append(tuple(reversed(face)) if side<0 else face)
  for end in (tuple(reversed(range(n))),tuple(2*n+i for i in range(n))):
   sf.append(tuple(reversed(end)) if side<0 else end)
  sm=b.data.meshes.new("Tapered display sleeve");sm.from_pydata(sv,[],sf);sm.update();su=sm.uv_layers.new()
  for face in sm.polygons:
   face.use_smooth=len(face.vertices)==4
   for li in face.loop_indices:
    x,y,z=sm.vertices[sm.loops[li].vertex_index].co;su.data[li].uv=(y+.5,z)
  so=b.data.objects.new("Attached tapered sleeve",sm);b.context.collection.objects.link(so);so.data.materials.append(mat(material_name))
 neck=C("Featureless neck",0,0,.994,.071,.13,"MallForm");neck.rotation_euler=(0,0,0)
 for face in neck.data.polygons:face.use_smooth=len(face.vertices)==4
 ellipsoid("Featureless oval display head",0,0,1.144,.162,.153,.253,"MallForm")
 B("Display stand base",0,0,.027,.38,.27,.054,"MallDark",.008)
 B("Display stand upright",0,0,.20,.061,.065,.34,"MallSteel",.008)
 if other:
  B("Fitted front seam",0,-.106,.701,.027,.013,.37,"MallForm",.003)
 else:
  B("Fitted lower pocket detail",.065,-.101,.62,.11,.018,.09,"MallFabricMoss",.005)
export("MallDisplayPanel",lambda:centered(display),[(3.46,3.48),(.36,.41),(1.99,2.03)],["MallLaminate","MallSteel","MallDark","MallDisplayLight"],1300)
export("MallDemoMonitor",lambda:centered(screen),[(.48,.50),(.21,.23),(.48,.50)],["MallDark","MallSteel","MallScreen"],950)
export("MallDisplayBustOchre",lambda:centered(lambda:body("MallFabricOchre")),[(.50,.53),(.26,.28),(1.26,1.29)],["MallFabricOchre","MallFabricMoss","MallForm","MallSteel","MallDark"],3000)
export("MallDisplayBustMoss",lambda:centered(lambda:body("MallFabricMoss",True)),[(.50,.53),(.26,.28),(1.26,1.29)],["MallFabricMoss","MallForm","MallSteel","MallDark"],3000)
