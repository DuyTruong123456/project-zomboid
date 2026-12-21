# Generate four fitted adult infected and bake asymmetric skeletal cycles.
import bpy as b,bmesh,math,sys
from mathutils import Matrix,Vector
from pathlib import Path
from math import sin,cos,pi,exp,radians
from mathutils.noise import noise_vector
profiles=[
 ('Walker','shirt','short04',dict(age_old=.84,gender_male=.72,weight_min=.60,face_cheekbones_incr=.85,face_jaw_width_decr=.5)),
 ('Runner','hoodie','bob01',dict(gender_female=.83,weight_min=.27,muscle_max=.34,face_nose_length_decr=.7,face_eye_tilt_incr=.58)),
 ('Brute','tshirt','',dict(gender_male=1,muscle_max=.87,weight_max=.61,face_jaw_width_incr=.96,face_nose_width_incr=.9)),
 ('Crawler','tshirt','short04',dict(age_old=.73,gender_female=.8,weight_min=.71,face_chin_incr=.55,face_eye_size_incr=.46))]
def add(n):
 b.ops.import_scene.gltf(filepath=str(Path.cwd()/(n+'.glb')))
 return list(b.context.selected_objects)
def make(k):
 name,coat,hair,fit=profiles[k]
 b.ops.wm.read_factory_settings(use_empty=True)
 add('base_body_anim');rig=b.data.objects['Armature']
 for t in list(rig.animation_data.nla_tracks):rig.animation_data.nla_tracks.remove(t)
 rig.animation_data.action=None
 for p in rig.pose.bones:p.matrix_basis.identity()
 for n in ['Tongue','Eyelashes']:b.data.objects.remove(b.data.objects[n],do_unlink=True)
 for n in ['clothing_jeans','clothing_boots','clothing_'+coat]+(['hair_'+hair] if hair else []):
  objs=add(n)
  for o in objs:
   if o.type=='MESH':
    o.parent=rig
    for m in o.modifiers:
     if m.type=='ARMATURE':m.object=rig
  for o in objs:
   if o.type=='ARMATURE':b.data.objects.remove(o,do_unlink=True)
 for o in list(b.context.scene.objects):
  if o.name.startswith("Icosphere"):b.data.objects.remove(o,do_unlink=True);continue
  if o.type!='MESH':continue
  if o.data.shape_keys:
   for shape in o.data.shape_keys.key_blocks:shape.value=fit.get(shape.name,0)
   b.ops.object.select_all(action='DESELECT');o.select_set(True);b.context.view_layer.objects.active=o;b.context.view_layer.update()
   mixed=o.shape_key_add(name="fit",from_mix=True);coords=[v.co.copy() for v in mixed.data];o.shape_key_clear()
   for v,co in zip(o.data.vertices,coords):v.co=co
  if o.name=='Body':
   bm=bmesh.new();bm.from_mesh(o.data)
   drop=[v for v in bm.verts if v.co.z<.55 or (v.co.z<1.29 and abs(v.co.x)<(.204 if coat=='tshirt' else .422))]
   bmesh.ops.delete(bm,geom=drop,context='VERTS')
   bm.to_mesh(o.data);bm.free()
  attr=o.data.color_attributes.new(name='Decay',type='BYTE_COLOR',domain='POINT')
  for v in o.data.vertices:
   x,y,z=v.co
   noise=noise_vector(v.co*29+Vector((k,4,1))).x
   # Mottled skin, recessed orbits, torn lips and stains around collar and cuffs.
   def spot(a,c,w,h):return exp(-((x-a)/w)**2-((z-c)/h)**2)
   face=1 if y<-.079 else 0
   orbit=spot(abs(x),1.556,.021,.017)*face
   mouth=spot(0,1.49,.041,.04)*face
   if o.name in ['Body','Teeth']:
    jaw=1/(1+exp(min(60,(z-1.49)*330)))
    v.co.z-=jaw*spot(0,1.472,.05,.047)*face*(.014+.005*k)
    if o.name=='Body':v.co.y+=.012*orbit
   if o.name=='Cloth_jeans' and z<.22:
    v.co.x=(x-math.copysign(.18,x))*.84+math.copysign(.18,x)
    v.co.y*=.82
   if o.name=='Cloth_'+coat and z<.94:
    v.co.z+=noise*.032
   skin=o.name=='Body'
   blood=(mouth*1.4+spot(-.04,1.445,.045,.1)*face+max(0,abs(x)-.37)*6 if skin else
          spot(-.087,1.35,.12,.16)*face+spot(.07,1.28,.043,.22)*face+spot(.17,.42,.08,.18))
   stain=min(1,max(0,blood*(.92+noise*1.47)))
   shade=max(.07,min(1,.77+noise*.43-orbit*.9))
   attr.data[v.index].color=(shade*(1-stain)+stain*.31,shade*(1-stain)+stain*.026,shade*(1-stain)+stain*.018,1)
  for m in o.data.materials:m.use_nodes=False
 bake(rig,k)
 b.ops.object.select_all(action='SELECT');b.context.view_layer.objects.active=rig
 b.ops.export_scene.fbx(filepath=str(Path.cwd()/('Art/Models/'+name+'.fbx')),object_types={'MESH','ARMATURE'},apply_scale_options='FBX_SCALE_ALL',add_leaf_bones=False,bake_anim=True,bake_anim_simplify_factor=.15,bake_anim_use_nla_strips=False,bake_anim_use_all_actions=True,path_mode='STRIP',colors_type='LINEAR')
def bake(rig,k):
 bones=rig.pose.bones;scene=b.context.scene
 original=list(b.data.actions)
 actions=[]
 for mode in ['lurk',['shamble','pursuit','trudge','drag'][k],'maul','recoil']:
  gait=mode not in ['lurk','maul','recoil']
  src=b.data.actions[('run' if k==1 else 'walk') if gait and k!=3 else 'idle_breathe']
  length=24 if gait else 48 if mode=='lurk' else 14
  dst=b.data.actions.new(mode);actions.append(dst)
  for i in range(length+1):
   t=i/length;p=t*2*pi
   rig.animation_data.action=src
   frame=(t if k!=0 else t+.056*sin(p))*src.frame_range.y if gait and k!=3 else 0
   scene.frame_set(int(frame),subframe=frame-int(frame))
   rig.animation_data.action=None
   hit=sin(pi*t) if mode=='recoil' else 0
   attack=sin(pi*t)**2 if mode=='maul' else 0
   sway=sin(p)*(1 if gait else .4)
   def rot(n,angle,axis='X'):
    bone=bones[n]
    m=bone.matrix.copy();v=m.translation.copy()
    m=Matrix.Rotation(radians(angle),4,axis)@m; m.translation=v;bone.matrix=m
    b.context.view_layer.update()
   rot('spine_01',[19,22,14,-28][k]+sway*4+attack*20-hit*28)
   rot('spine_02',sway*7+(-6 if k==0 else 0)+hit*16,'Y')
   rot('spine_03',sway*8-attack*14,'Z')
   rot('head',[-12,-14,-9,-38][k]+cos(p*2)*5-hit*17)
   rot('head',sway*9+[13,-5,4,7][k],'Y')
   for j,side in enumerate(['_l','_r']):
    sign=1-2*j
    rot('upperarm'+side,-[44,14,29,76][k]-sign*(12+sway*17)-attack*39+hit*33)
    rot('upperarm'+side,sign*(11+hit*24),'Y')
    rot('lowerarm'+side,-[21,37,23,20][k]+sway*sign*12+attack*11)
    rot('hand'+side,15+sign*13)
    if k==3:
     rot('thigh'+side,-14+sign*sway*22)
     rot('calf'+side,28+sign*sway*19)
    for finger in ['index','middle','ring','pinky']:
     rot(finger+'_01'+side,sign*(16+8*cos(p)+attack*14),'Z')
     rot(finger+'_02'+side,sign*(19+attack*23),'Z')
   vals={v.name:v.matrix_basis.copy() for v in bones}
   rig.animation_data.action=dst
   for n,m in vals.items():
    bone=bones[n];bone.matrix_basis=m
    bone.keyframe_insert('rotation_quaternion',frame=i)
    if n in ['Root','pelvis']:bone.keyframe_insert('location',frame=i)
 for a in original:b.data.actions.remove(a)
 rig.animation_data.action=actions[0];scene.frame_set(0)
if __name__=="__main__":
 for k in range(4):make(k)
