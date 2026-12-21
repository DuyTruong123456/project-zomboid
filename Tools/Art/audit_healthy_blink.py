import bpy as b,sys
from pathlib import Path
from mathutils import Vector
from mathutils.bvhtree import BVHTree
sys.path.insert(0,str(Path(__file__).parent))
from adult_head_alignment import *
b.ops.wm.read_factory_settings(use_empty=True)
b.ops.import_scene.gltf(filepath=str(Path.cwd()/"base_body_anim.glb"))
rig=b.data.objects["Armature"]
for t in list(rig.animation_data.nla_tracks):rig.animation_data.nla_tracks.remove(t)
rig.animation_data.action=None
for p in rig.pose.bones:p.matrix_basis.identity()
offset=eye_centroid_offset(b,b.data.objects["Eyes"])
profiles={
 "narrow":{"face_jaw_width_decr":.62,"face_chin_decr":.28,"face_nose_width_decr":.45,"face_cheekbones_incr":.42,"face_lips_incr":.24,"face_eye_size_incr":.15},
 "broad":{"face_jaw_width_incr":.58,"face_chin_incr":.38,"face_nose_width_incr":.53,"face_nose_length_decr":.30,"face_cheekbones_decr":.22,"face_mouth_width_incr":.28},
 "weathered":{"age_old":.32,"face_nose_length_incr":.45,"face_cheekbones_incr":.58,"face_eye_size_decr":.20,"face_jaw_width_decr":.20,"face_lips_decr":.24},
 "adult":ADULT_SOURCE,"fitted":{"gender_male":.77,"gender_female":.18,"muscle_max":.28},
 "blink":{"blink_left":1,"blink_right":1}}
def sample(o,fit):
    for k in list(o.data.shape_keys.key_blocks):k.value=fit.get(k.name,0)
    b.context.view_layer.update()
    k=o.shape_key_add(name="sample",from_mix=True);coords=[v.co.copy() for v in k.data];o.shape_key_remove(k);return coords
meshes={}
for name in ("Body","Eyes","Eyebrows"):
    o=b.data.objects[name];u=sample(o,BASE);d={}
    for k,v in profiles.items():
        if k=="fitted" and name!="Body":continue
        target=sample(o,dict(BASE,**v))
        if k=="adult":d[k]=[adult_head_point(p,q,offset)-p for p,q in zip(u,target)]
        elif k=="fitted":
            d[k]=[(q-p)*max(smooth((1.18-p.z)/.10)*smooth((.27-abs(p.x))/.09)*smooth((p.z-.55)/.16),.25*smooth((p.z-1.47)/.065)*smooth((1.597-p.z)/.045)*smooth((.015-p.y)/.075)) for p,q in zip(u,target)]
        elif k=="blink":
            d[k]=[q-p for p,q in zip(u,target)]
            moved=[(p,q) for p,q in zip(u,d[k]) if q.length>1e-5]
            print("BLINKSHAPE",name,len(moved),"max",max((q.length for q in d[k]),default=0),"bounds",[(min((p[i] for p,q in moved),default=0),max((p[i] for p,q in moved),default=0)) for i in range(3)])
        else:d[k]=[(q-p)*smooth((p.z-1.33)/.12) for p,q in zip(u,target)]
    meshes[name]=(u,d,[tuple(p.vertices) for p in o.data.polygons])
def combine(part,weights):
    u,d,polys=meshes[part];return [p+sum((d[k][i]*w for k,w in weights.items() if k in d),Vector((0,0,0))) for i,p in enumerate(u)]
def tree(part,coords):return BVHTree.FromPolygons(coords,meshes[part][2])
def count(tree,points,view):return sum(tree.ray_cast(p+view*.30,-view,.299)[0] is None for p in points)
roles=[("Morgan",{}),("Clinic",{"narrow":.65,"adult":1,"fitted":1}),("Rail",{"broad":.94}),("Forest",{"narrow":.15,"weathered":.65}),("Cinema",{"narrow":.42,"broad":.10,"weathered":.10,"adult":.85,"fitted":.78}),("Fire",{"broad":.25,"weathered":.73})]
for role,weights in roles:
    eye0=combine("Eyes",weights);b0=tree("Body",combine("Body",weights))
    for amt in (.5,.8,1):
        w=dict(weights,blink=amt);eye1=combine("Eyes",w);b1=tree("Body",combine("Body",w))
        for sign in (-1,1):
            indices=[i for i,p in enumerate(eye0) if p.x*sign>0]
            front=min(eye0[i].y for i in indices);indices=[i for i in indices if eye0[i].y<front+.004]
            for angle in (-.30,0,.30):
                view=Vector((angle,-1,0)).normalized();a=count(b0,[eye0[i] for i in indices],view);c=count(b1,[eye1[i] for i in indices],view)
                print("BLINK",role,amt,sign,angle,"open",a,"closed",c,"samples",len(indices))
