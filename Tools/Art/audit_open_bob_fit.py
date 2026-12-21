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
 "adult":ADULT_SOURCE,
 "fitted":{"gender_male":.77,"gender_female":.18,"muscle_max":.28}
}
def sample(o,fit):
    for k in list(o.data.shape_keys.key_blocks):k.value=fit.get(k.name,0)
    b.context.view_layer.update()
    k=o.shape_key_add(name="sample",from_mix=True)
    coords=[v.co.copy() for v in k.data];o.shape_key_remove(k);return coords
meshes={}
for name in ("Body","Eyes","Eyebrows"):
    o=b.data.objects[name];u=sample(o,BASE);d={}
    for k,v in profiles.items():
        if k=="fitted" and name!="Body":continue
        target=sample(o,dict(BASE,**v))
        if k=="adult":d[k]=[adult_head_point(p,q,offset)-p for p,q in zip(u,target)]
        elif k=="fitted":
            d[k]=[(q-p)*max(smooth((1.18-p.z)/.10)*smooth((.27-abs(p.x))/.09)*smooth((p.z-.55)/.16),.25*smooth((p.z-1.47)/.065)*smooth((1.597-p.z)/.045)*smooth((.015-p.y)/.075)) for p,q in zip(u,target)]
        else:d[k]=[(q-p)*smooth((p.z-1.33)/.12) for p,q in zip(u,target)]
    meshes[name]=(u,d,[tuple(p.vertices) for p in o.data.polygons])
for hair in ("hair_ponytail01","hair_bob01","hair_bob02","hair_braid01"):
    b.ops.import_scene.gltf(filepath=str(Path.cwd()/(hair+".glb")))
    o=next(x for x in b.context.selected_objects if x.type=="MESH")
    coords=sample(o,BASE)
    if hair=="hair_bob02":
        for p in coords:
            t=smooth((1.56-p.z)/.055)*smooth((p.y+.065)/.035);p.y+=.045*t;p.z+=.018*t
    if hair=="hair_ponytail01":
        for p in coords:p.y+=.05*smooth((1.57-p.z)/.16)*smooth((p.y+.01)/.045)
    meshes[hair]=(coords,{},[tuple(p.vertices) for p in o.data.polygons])
for garment in ("clothing_shirt","clothing_jacket"):
    b.ops.import_scene.gltf(filepath=str(Path.cwd()/(garment+".glb")))
    o=next(x for x in b.context.selected_objects if x.type=="MESH")
    base=sample(o,BASE);lean=sample(o,dict(BASE,weight_min=.65));fitted=sample(o,profiles["fitted"])
    d={"lean":[(q-p)*smooth((1.43-p.z)/.15)*smooth((.53-abs(p.x))/.14)*smooth((p.z-.09)/.23) for p,q in zip(base,lean)],
       "fitted":[(q-p)*smooth((1.18-p.z)/.10)*smooth((.27-abs(p.x))/.09)*smooth((p.z-.55)/.16) for p,q in zip(base,fitted)]}
    meshes[garment]=(base,d,[tuple(p.vertices) for p in o.data.polygons])
def combine(part,weights):
    u,d,polys=meshes[part];coordinates=[p+sum((d[k][i]*w for k,w in weights.items() if k in d),Vector((0,0,0))) for i,p in enumerate(u)]
    return coordinates
def tree(part,coords):return BVHTree.FromPolygons(coords,meshes[part][2])
def visible(tree,points,view):
    out=[]
    for p in points:out.append(tree.ray_cast(p+view*.30,-view,.298)[0] is None)
    return out
for role,hair,old,new in (
 ("Clinic","hair_ponytail01",{"narrow":.96,"fitted":1},{"narrow":.65,"adult":1,"fitted":1}),
 ("CinemaBob","hair_bob01",{"narrow":.58,"broad":.17,"weathered":.15,"fitted":.78},{"narrow":.42,"broad":.10,"weathered":.10,"adult":.85,"fitted":.78}),
 ("CinemaBob02","hair_bob02",{"narrow":.58,"broad":.17,"weathered":.15,"fitted":.78},{"narrow":.42,"broad":.10,"weathered":.10,"adult":.85,"fitted":.78}),
 ("CinemaBraid","hair_braid01",{"narrow":.58,"broad":.17,"weathered":.15,"fitted":.78},{"narrow":.42,"broad":.10,"weathered":.10,"adult":.85,"fitted":.78})):
    body0=combine("Body",old);body1=combine("Body",new);b0,b1=tree("Body",body0),tree("Body",body1)
    eye0,eye1=combine("Eyes",old),combine("Eyes",new)
    brow0,brow1=combine("Eyebrows",old),combine("Eyebrows",new)
    hairtree=tree(hair,meshes[hair][0]);coords=meshes[hair][0];print("HAIR",role,len(coords),"bounds",[(min(p[i] for p in coords),max(p[i] for p in coords)) for i in range(3)])
    print("ROLE",role,"max skin",max((a-b).length for a,b in zip(body0,body1)),"eye",max((a-b).length for a,b in zip(eye0,eye1)),"brow",max((a-b).length for a,b in zip(brow0,brow1)))
    for sign in (-1,1):
        indices=[i for i,p in enumerate(eye0) if p.x*sign>0]
        front=min(eye0[i].y for i in indices);indices=[i for i in indices if eye0[i].y<front+.004]
        for angle in (-.30,0,.30):
            view=Vector((angle,-1,0)).normalized()
            v0=visible(b0,[eye0[i] for i in indices],view);v1=visible(b1,[eye1[i] for i in indices],view)
            h0=visible(hairtree,[eye0[i] for i in indices],view);h1=visible(hairtree,[eye1[i] for i in indices],view)
            print("EYE",role,sign,angle,"skin visible",sum(v0),sum(v1),"hair visible",sum(h0),sum(h1),"both visible",sum(a and b for a,b in zip(v1,h1)),"samples",len(indices))
    def signed(tree,p):
        q,n,_,_=tree.find_nearest(p);return (p-q).dot(n)
    d0=[signed(b0,p) for p in brow0];d1=[signed(b1,p) for p in brow1]
    print("BROWFIT",role,"new >2mm penetration",sum(a>=-.002 and b<-.002 for a,b in zip(d0,d1)),"new >5mm separation",sum(a<=.005 and b>.005 for a,b in zip(d0,d1)),"delta max",max(abs(a-b) for a,b in zip(d0,d1)))
    for garment in ("clothing_shirt","clothing_jacket"):
        actual=combine(garment,{"lean":.68 if role=="Clinic" else 1,"fitted":1 if role=="Clinic" else .78})
        collar=[p for p in actual if p.z>1.35]
        before=[signed(b0,p) for p in collar];after=[signed(b1,p) for p in collar]
        print("COLLARFIT",role,garment,"points",len(collar),"new >2mm penetration",sum(a>=-.002 and b<-.002 for a,b in zip(before,after)),"max gap delta",max(abs(a-b) for a,b in zip(before,after)))
    if role.startswith("Cinema"):
        for garment in ("clothing_shirt","clothing_jacket"):
            actual=combine(garment,{"lean":1,"fitted":.78})
            gt=tree(garment,actual)
            for lo,hi in ((1.10,1.30),(1.30,1.45),(1.45,1.57)):
                band=[p for p in coords if lo<p.z<=hi];rear=[p for p in band if p.y>0]
                gaps=[]
                for p in rear:
                    q,_,_,_=gt.ray_cast(p+Vector((0,.5,0)),Vector((0,-1,0)),.8)
                    if q is not None:gaps.append(p.y-q.y)
                print("TAILFIT",role,garment,lo,hi,"total",len(band),"rear",len(rear),"y range",[(min(p.y for p in band),max(p.y for p in band))] if band else [],"hits",len(gaps),"gap range",[min(gaps),max(gaps)] if gaps else [],"inside >2mm",sum(a<-.002 for a in gaps))
    top=max(p.z for p in meshes["Body"][0]);crown=[i for i,p in enumerate(meshes["Body"][0]) if p.z>top-.045]
    for mode,coords in (("old",body0),("new",body1)):
        hits=[];miss=0
        for i in crown:
            p=coords[i];q,n,j,d=hairtree.ray_cast(p+Vector((0,0,-.005)),Vector((0,0,1)),.065)
            if q is None:miss+=1
            else:hits.append(d)
        print("CROWN",role,mode,len(hits),"of",len(crown),"max gap",max(hits))
