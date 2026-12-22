"""Original tabletop clock with readable dial and independently driven hand.
No external models or logos; actual game time drives the presentation."""
from pathlib import Path
exec(Path(__file__).with_name('medical_equipment.py').read_text().split('export("MedicalHeadwall"')[0])
P.update({'ResidenceClockCase':(.30,.24,.18,1),'ResidenceClockRim':(.51,.45,.30,1),'ResidenceClockDial':(.75,.72,.61,1),'ResidenceClockInk':(.14,.15,.13,1)})
case,rim,dial,ink='ResidenceClockCase','ResidenceClockRim','ResidenceClockDial','ResidenceClockInk'
def disc(name,y,radius,depth,material):
 b.ops.mesh.primitive_cylinder_add(vertices=48,radius=radius,depth=depth,location=(0,y,.222))
 obj=b.context.object;obj.name=name;obj.rotation_euler.x=math.pi/2;obj.data.materials.append(mat(material))
 for poly in obj.data.polygons:poly.use_smooth=len(poly.vertices)==4
 return obj
def face():
 B('Weighted mantle plinth',0,.004,.025,.356,.105,.05,case,.012)
 disc('Rounded original timber housing',.004,.211,.090,case)
 disc('Aged brass bezel',-.043,.201,.018,rim)
 disc('Cream recessed reading dial',-.053,.189,.009,dial)
 for i in range(60):
  a=i*math.tau/60;major=i%5==0;r=.167 if major else .179
  o=B('Hour index' if major else 'Minute index',r*math.sin(a),-.059,.222+r*math.cos(a),.011 if major else .004,.004,.030 if major else .011,ink,0)
  o.rotation_euler.y=a
 disc('Central brass pivot',-.062,.012,.006,rim)
def hand():
 B('Tapered-readable dark hand',0,0,.074,.011,.004,.148,ink,.001)
 B('Small hand tail',0,0,.011,.015,.006,.022,ink,.001)
export('ResidenceClock',lambda:centered(face),[(.420,.425),(.11,.13),(.430,.435)],[case,rim,dial,ink],3500)
export('ResidenceClockHand',lambda:centered(hand),[(.014,.016),(.005,.007),(.147,.149)],[ink],220)
