"""Fit and evaluate genuine open-fringe healthy hairstyles against original body.
Run Blender in a temporary directory containing the already pinned CC0 body
and hair_ponytail01 GLB. No upstream code is copied.
"""
import bpy as b
from pathlib import Path
from mathutils.bvhtree import BVHTree
from mathutils import Vector
b.ops.wm.read_factory_settings(use_empty=True)
b.ops.import_scene.gltf(filepath=str(Path.cwd()/"base_body_anim.glb"))
rig=b.data.objects["Armature"]
for t in list(rig.animation_data.nla_tracks):rig.animation_data.nla_tracks.remove(t)
rig.animation_data.action=None
for p in rig.pose.bones:p.matrix_basis.identity()
for o in list(b.context.scene.objects):
    if o.type=="MESH" and o.name not in ("Body","Eyes"):b.data.objects.remove(o,do_unlink=True)
for style in ("hair_ponytail01",):
    b.ops.import_scene.gltf(filepath=str(Path.cwd()/(style+".glb")))
    imported=list(b.context.selected_objects)
    for o in imported:
        if o.type=="MESH":
            o.parent=rig
            for m in o.modifiers:
                if m.type=="ARMATURE":m.object=rig
    for o in imported:
        if o.type=="ARMATURE":b.data.objects.remove(o,do_unlink=True)
for o in list(b.context.scene.objects):
    if o.name.startswith("Icosphere"):b.data.objects.remove(o,do_unlink=True);continue
    if o.type!="MESH":continue
    if o.data.shape_keys:
        for k in o.data.shape_keys.key_blocks:k.value={"gender_male":.95,"muscle_max":.28}.get(k.name,0)
        b.ops.object.select_all(action="DESELECT");o.select_set(True);b.context.view_layer.objects.active=o;b.context.view_layer.update()
        mixed=o.shape_key_add(name="fit",from_mix=True);coords=[v.co.copy() for v in mixed.data];o.shape_key_clear()
        for v,co in zip(o.data.vertices,coords):v.co=co
    if o.name=="Hair_ponytail01":
        # Source tail hangs through the thick coat collar at actual healthy
        # bind fit. Sweep only the rear lower tail smoothly outwards 5cm max,
        # measured against matching fitted clinic shirt and actual coat.
        def smooth(t):
            t=max(0,min(1,t));return t*t*(3-2*t)
        for v in o.data.vertices:
            v.co.y+=.05*smooth((1.57-v.co.z)/.16)*smooth((v.co.y+.01)/.045)
    for m in o.data.materials:m.use_nodes=False
# Inspect projected scalp coverage and source-normal fitted heights before export.
body=b.data.objects["Body"];v=[p.co.copy() for p in body.data.vertices]
top=max(p.z for p in v);crown=[p for p in v if p.z>top-.045]
print("SCALP",len(crown),"top_z",top)
eyes=b.data.objects["Eyes"];ev=[v.co.copy() for v in eyes.data.vertices]
eye_points=[]
for sign in (-1,1):
    side=[p for p in ev if sign*p.x>0];front=min(p.y for p in side)
    eye_points.append([p for p in side if p.y<front+.003])
print("EYES",[(len(s),min(p.y for p in s),min(p.z for p in s),max(p.z for p in s)) for s in eye_points])
for o in [x for x in b.context.scene.objects if x.type=="MESH" and x.name.startswith("Hair_")]:
    coords=[p.co.copy() for p in o.data.vertices]
    tree=BVHTree.FromPolygons(coords,[tuple(p.vertices) for p in o.data.polygons])
    gaps=[];hits=0
    for p in crown:
        # Count upward-facing scalp projection intersections within 6 cm.
        q,n,i,d=tree.ray_cast(p+Vector((0,0,-.005)),Vector((0,0,1)),.065)
        if q is not None:hits+=1;gaps.append(d)
    print("HAIR",o.name,"vertices",len(coords),"z_min",min(p.z for p in coords),"z_max",max(p.z for p in coords),"crown_ray_hits",hits,"of",len(crown),"gap_max",max(gaps) if gaps else None,
          "lowest back", min((p.z for p in coords if p.y>.06),default=None))
    for angle in (-.30,0,.30):
        view=Vector((angle,-1,0)).normalized()
        covered=[]
        for side in eye_points:
            n=0
            for p in side:
                q,normal,i,d=tree.ray_cast(p+view*.25,-view,.248)
                if q is not None:n+=1
            covered.append((n,len(side)))
        print("EYE RAYS",o.name,angle,"occluded",covered)
b.data.objects.remove(body,do_unlink=True);b.data.objects.remove(eyes,do_unlink=True)
# Same reference pose as original healthy Resident, but no duplicate animation tracks.
rig.animation_data.action=b.data.actions.get("idle_breathe")
b.context.scene.frame_set(0)
b.ops.object.select_all(action="SELECT");b.context.view_layer.objects.active=rig
b.ops.export_scene.fbx(filepath=str(Path.cwd()/"ResidentOpenFringeHair.fbx"),object_types={"MESH","ARMATURE"},
    apply_scale_options="FBX_SCALE_ALL",add_leaf_bones=False,bake_anim=False,path_mode="STRIP")

# Preserve the exact embedded alpha texture; no artificial hair mask.
import json,struct
data=(Path.cwd()/"hair_ponytail01.glb").read_bytes()
length=struct.unpack_from("<I",data,12)[0]
gltf=json.loads(data[20:20+length])
for image in gltf["images"]:
    if image["name"]!="hair_ponytail01":continue
    view=gltf["bufferViews"][image["bufferView"]]
    start=28+length+view.get("byteOffset",0)
    (Path.cwd()/"hair_ponytail01.png").write_bytes(data[start:start+view["byteLength"]])
