"""Original fictional wild berry art. Not a real edible-plant identification guide."""
from pathlib import Path
import random
exec(Path(__file__).with_name("medical_equipment.py").read_text().split('export("MedicalHeadwall"')[0])
P.update({"WildBerryLeaf":(.24,.45,.23,1),"WildBerryStem":(.29,.37,.17,1),"WildBerryFruit":(.39,.09,.18,1),"WildBerryHighlight":(.48,.15,.22,1)})
def leaf(n,x,y,z,angle,size):
 # Tiny flattened leaf with a center ridge; actual UVs and gentle bevelled silhouette.
 # Fine curved silhouette and center vein, thin closed geometry.
 count=12;verts=[]
 for i in range(count):
  a=i*math.tau/count;edge=1-(.075 if i%2 else 0)
  verts.append((.5*size*math.cos(a),.275*size*math.sin(a)*edge,.016*size*math.cos(a)))
 verts.extend([(0,0,.042*size),(0,0,-.018*size)])
 faces=[(count,i,(i+1)%count) for i in range(count)]+[(count+1,(i+1)%count,i) for i in range(count)]
 mesh=b.data.meshes.new(n);mesh.from_pydata(verts,[],faces);mesh.update()
 ob=b.data.objects.new(n,mesh);b.context.collection.objects.link(ob);ob.location=(x,y,z);ob.rotation_euler=(.30*math.sin(angle*2.4),.16*math.cos(angle*3),angle)
 ob.data.materials.append(mat("WildBerryLeaf"));
 for face in mesh.polygons:face.use_smooth=True
 uv=mesh.uv_layers.new(name="LeafUV")
 for p in mesh.polygons:
  for j in p.loop_indices:
   v=mesh.vertices[mesh.loops[j].vertex_index].co;uv.data[j].uv=(v.x/size+.5,v.y/size+.5)
 b.context.view_layer.objects.active=ob;ob.select_set(True)
def stem(n,a,c,r):
 a,c=Vector(a),Vector(c);v=c-a;ob=roundpart(*((a+c)/2),r,v.length,"WildBerryStem");ob.rotation_mode='QUATERNION';ob.rotation_quaternion=v.to_track_quat('Z','Y');ob.name=n;mat("WildBerryStem")
def berry(n,x,y,z,r,kind="WildBerryFruit"):
 b.ops.mesh.primitive_uv_sphere_add(segments=12,ring_count=8,radius=r,location=(x,y,z));o=b.context.object;o.name=n;o.data.materials.append(mat(kind))
 for p in o.data.polygons:p.use_smooth=True
def bush():
 rng=random.Random(1008)
 for i in range(7):
  a=i*math.tau/7;ex=.34*math.cos(a);ey=.34*math.sin(a);h=.43+.12*rng.random()
  stem("Branch",(0,0,.03),(ex*.65,ey*.65,h),.010)
  for j in range(4):
   f=.48+j*.15;x=ex*.65*f;y=ey*.65*f;z=h*f
   stem("Twig",(x,y,z),(x+.14*math.cos(a),y+.14*math.sin(a),z+.07),.005)
   for k in [-1,1]:
    aa=a+k*.9;leaf("Fictional generic leaf",x+.11*math.cos(aa),y+.11*math.sin(aa),z+.07,aa,.14+rng.random()*.055)
 leaf("Crown leaf",0,0,.585,0,.19)
def fruit():
 rng=random.Random(723)
 for j in range(7):
  a=j*math.tau/7;x=.19*math.cos(a);y=.19*math.sin(a)
  for k in range(2):
   berry("Visible berry",x+.028*math.cos(k*2.3+a),y+.028*math.sin(k*2.3+a),.038+.044*(j%3)+k*.019,.026+rng.random()*.004,"WildBerryHighlight" if (j+k)%5==0 else "WildBerryFruit")
def handful():
 for i in range(8):
  a=i*math.tau/7;r=.065 if i<7 else 0
  berry("Fictional harvested berry",r*math.cos(a),r*math.sin(a),.043+(i%3)*.013,.035,"WildBerryHighlight" if i%4==0 else "WildBerryFruit")
 for i in range(2):leaf("Small decorative leaf",0,.032,i*.015+.032,i*2.1,.20)
export("WildBerryBush",lambda:centered(bush),[(.62,.82),(.62,.82),(.56,.65)],["WildBerryLeaf","WildBerryStem"],4600)
export("WildBerryFruit",lambda:centered(fruit),[(.40,.51),(.38,.51),(.10,.18)],["WildBerryFruit","WildBerryHighlight"],3000)
export("WildBerries",lambda:centered(handful),[(.19,.24),(.18,.23),(.09,.12)],["WildBerryLeaf","WildBerryFruit","WildBerryHighlight"],2000)
