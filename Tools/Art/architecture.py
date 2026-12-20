"""Greywood environment kit. Blender 4.5, meters. Coordinates in horizontal x/depth, then elevation."""
import bpy as b
import math,random
from mathutils import Vector,Matrix
from pathlib import Path
root=Path.cwd()/'Art/Models'
b.ops.wm.read_factory_settings(use_empty=True)
rng=random.Random(184)
oak='wood_planks_dirt'; iron='rusty_painted_metal'; paint='painted_brick'; concrete='cracked_concrete_02'
def material(n):
 return b.data.materials.get(n) or b.data.materials.new(n)
def box(x,y,z,w,d,h,m,edge=.009,tile=2.3,roll=0):
 b.ops.mesh.primitive_cube_add(size=1,location=(x,y,z))
 o=b.context.object
 o.data.transform(Matrix.Diagonal((w,d,h,1)))
 o.data.update()
 uv=o.data.uv_layers.active.data
 for p in o.data.polygons:
  axis=max(range(3),key=lambda i:abs(p.normal[i]))
  u,v=[i for i in range(3) if i!=axis]
  for j in p.loop_indices:
   pt=o.data.vertices[o.data.loops[j].vertex_index].co+o.location
   uv[j].uv=(pt[u]/tile,pt[v]/tile)
 if edge:
  mod=o.modifiers.new('Eased edges','BEVEL');mod.width=min(edge,w*.2,d*.2,h*.2);mod.segments=2
  b.ops.object.modifier_apply(modifier=mod.name)
 o.rotation_euler.y=roll
 o.data.materials.append(material(m));return o
def roundpart(x,y,z,r,h,m):
 b.ops.mesh.primitive_cylinder_add(vertices=16,radius=r,depth=h,location=(x,y,z))
 o=b.context.object;o.data.materials.append(material(m));return o
def finish(n):
 b.ops.object.select_all(action='SELECT')
 b.ops.object.join()
 o=b.context.object;o.name='Model'
 b.ops.object.transform_apply(location=True,rotation=True,scale=True)
 b.ops.export_scene.fbx(filepath=str(root/(n+'.fbx')),use_selection=True,object_types={'MESH'},bake_space_transform=True,bake_anim=False,path_mode='STRIP')
 b.ops.object.delete()
for win in (0,1):
 # deep reveals, sash windows, baseboard, wainscot and exposed timber caps
 if not win: box(0,0,1.35,8,.21,2.7,'Plaster')
 else:
  box(0,0,.43,8,.21,.86,'Plaster')
  box(0,0,2.52,8,.21,.36,'Plaster')
  for x,w in [(-3.5,1),(0,2),(3.5,1)]:box(x,0,1.6,w,.21,1.48,'Plaster')
  for x in [-2,2]:
   for side in [-1,1]:
    box(x,side*.14,.86,2.3,.25,.08,'Enamel')
    box(x,side*.124,2.36,2.28,.085,.12,'Enamel')
    for a in [-1,1]: box(x+a*1.04,side*.12,1.61,.125,.075,1.5,'Enamel')
   for a in [-1,0,1]:box(x+a*.96,0,1.6,.07,.16,1.46,'Enamel')
   for z in [.92,1.54,2.29]:box(x,0,z,2,.18,.065,'Enamel')
   for a in [-.5,.5]:
    for z in [1.22,1.92]:box(x+a,0,z,.91,.018,.66,'Glass')
   for k in range(6):
    q=box(x,.125,2.28-k*.066,1.96,.056,.042,'Shade',.002)
    q.rotation_euler.x=.58
   for a in [-.81,.81]:roundpart(x+a,.15,2.08,.006,.48,'Shade')
 for side in [-1,1]:
  for z,h in [(.116,.16),(.72,.075),(2.59,.07)]:box(0,.136*side,z,8,.068,h,'Trim')
  box(0,.115*side,.437,8,.034,.49,'Panel')
  for i in range(-7,8):box(i*.53,.135*side,.436,.036,.038,.48,'Trim',.003)
  for i in [-1,1]:box(i*3.935,side*.14,1.4,.13,.095,2.65,'Trim')
 box(0,0,2.72,8.12,.32,.14,'Trim')
 finish('Sash' if win else 'Wall')
# cutaway sections
for length,name in [(8,'Sill'),(3,'HalfSill')]:
 box(0,0,.18,length,.215,.36,'Plaster')
 box(0,0,.375,length+.008,.238,.058,'Trim')
 box(0,0,.067,length,.24,.1,'Panel')
 finish(name)
for x in [-.97,.97]:
 box(x,0,1.12,.145,.25,2.24,'Trim');box(x,0,.16,.174,.285,.32,'Enamel')
box(0,0,.044,1.8,.25,.08,'Trim')
finish('Jamb')
box(0,0,1.112,1.8,.09,2.11,'Door')
for side in [-1,1]:
 for x in [-.416,.416]:
  for z,h in [(.63,.83),(1.61,.8)]:
   box(x,.052*side,z,.696,.035,h,'Trim')
   box(x,.068*side,z,.639,.05,h-.055,'Door')
 for x in [-.846,.846]:box(x,side*.061,1.1,.105,.052,2.1,'Door')
 box(.723,side*.095,1.09,.117,.045,.247,'Brass')
 box(.648,side*.15,1.115,.224,.069,.052,'Brass')
finish('Entry')
for a in [-1,1]:
 box(0,0,.3*a,2.45,.093,.24,oak,.015,1.7,.12*a)
 for x in [-1,1]:
  box(x,.01,.3*a-.12*a*x,.142,.12,.205,iron)
finish('Boards')
box(0,0,-.05,8.05,8.05,.2,'Floor',.015,3.1)
for s in [-1,1]:
 box(4*s,0,-.071,.14,8.2,.224,concrete)
 box(0,4*s,-.071,8.1,.14,.224,concrete)
finish('Foundation')
box(0,0,.013,3.4,2.65,.025,'Rug',.005,2.65)
for s in [-1,1]:
 for x in [1.49,1.6]:
  box(s*x,0,.027,.04,2.45,.005,'Braid',0)
  box(0,s*(x-.39),.027,3.2,.033,.005,'Braid',0)
 for i in range(48):box(1.73*s,i*.053-1.24,.009,.12,.021,.008,'Braid',0)
finish('Carpet')
# road module and drain grates
box(0,0,-.062,5,9,.11,'worn_asphalt',.002,4.8)
for i in [-3,0,3]:box(0,i,.001,.095,1.56,.007,'Stripe',0)
for s in [-1,1]:
 box(s*3.225,0,-.06,1.35,9,.18,'concrete_pavement_02',.008,2.6)
 for j in range(9):box(s*2.52,j-4,-.029,.21,.987,.172,concrete,.017)
 box(2.3*s,0,-.004,.055,9,.005,'Chalk',0)
box(2.108,2,.001,.41,.98,.02,'Trim')
for k in range(11):box(2.1,1.56+k*.087,.012,.37,.025,.024,iron,.002)
finish('Street')
for i in [-2,-1,0,1,2,3]:box((i-.5)*.74,0,.012,.36,1.52,.004,'Chalk',0)
finish('Zebra')
box(0,0,-.19,84,84,.17,'leafy_grass',0,4.8)
finish('Land')
# post-and-rail fence
for x in [-1.5,0]:
 box(x,0,.38,.125,.125,1.02,oak)
 box(x,0,.902,.15,.15,.055,iron)
for z in [.24,.61]:box(0,0,z,3,.07,.17,oak,.011,1.2)
finish('Fence')
# grip, tapered bat with taped handle
for z0,z1,r0,r1,m in [(0,.029,.038,.032,'Trim'),(.026,.315,.019,.018,'Grip'),(.315,.68,.018,.047,oak),(.68,.883,.047,.049,oak),(.883,.916,.049,.036,oak)]:
 b.ops.mesh.primitive_cone_add(vertices=24,radius1=r0,radius2=r1,depth=z1-z0,location=(0,0,(z1+z0)/2))
 b.context.object.data.materials.append(material(m))
for i in range(9):roundpart(0,0,.059+i*.027,.021,.006,'Brass')
finish('Bat')
# padded day pack with bound canvas, zip strips and leather straps
box(0,0,0,.38,.205,.52,'Pack',.08)
box(0,-.098,-.06,.32,.113,.274,'Grip',.055)
box(0,-.144,.035,.29,.036,.025,'Brass',.005)
for s in [-1,1]:
 box(.117*s,-.118,.012,.042,.081,.47,'Grip',.013)
 box(.117*s,-.164,-.021,.052,.017,.065,'Brass')
box(0,0,.256,.15,.06,.06,'Grip')
finish('Pack')
# field supplies, clinic signage and pump pipes
for w,h in [(.48,.12),(.12,.48)]:box(0,0,.035,w,.06,h,'Rescue')
finish('Cross')
for s in [-1,1]:
 roundpart(.26*s,0,.65,.125,1.3,'Pipe')
 for z in [.16,1.14,1.28]:roundpart(.26*s,0,z,.151,.06,iron)
 b.ops.mesh.primitive_torus_add(major_radius=.15,minor_radius=.018,major_segments=20,minor_segments=8,location=(.26*s,0,1.36))
 b.context.object.data.materials.append(material('Rescue'))
finish('Pump')
