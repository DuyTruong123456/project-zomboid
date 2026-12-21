"""Re-fit original healthy character's three genuine hair styles to identical body.
Run Blender in a temporary directory containing the already pinned CC0 body
and hair_short02/hair_short04/hair_bob01 GLBs. No upstream code is copied.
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
    if o.type=="MESH" and o.name!="Body":b.data.objects.remove(o,do_unlink=True)
for style in ("hair_short02","hair_short04","hair_bob01"):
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
    for m in o.data.materials:m.use_nodes=False
# Inspect projected scalp coverage and source-normal fitted heights before export.
body=b.data.objects["Body"];v=[p.co.copy() for p in body.data.vertices]
top=max(p.z for p in v);crown=[p for p in v if p.z>top-.045]
print("SCALP",len(crown),"top_z",top)
for o in [x for x in b.context.scene.objects if x.type=="MESH" and x.name.startswith("Hair_")]:
    coords=[p.co.copy() for p in o.data.vertices]
    tree=BVHTree.FromPolygons(coords,[tuple(p.vertices) for p in o.data.polygons])
    gaps=[];hits=0
    for p in crown:
        # Count upward-facing scalp projection intersections within 6 cm.
        q,n,i,d=tree.ray_cast(p+Vector((0,0,-.005)),Vector((0,0,1)),.065)
        if q is not None:hits+=1;gaps.append(d)
    print("HAIR",o.name,"vertices",len(coords),"z_min",min(p.z for p in coords),"z_max",max(p.z for p in coords),"crown_ray_hits",hits,"of",len(crown),"gap_max",max(gaps) if gaps else None)
b.data.objects.remove(body,do_unlink=True)
# Same reference pose as original healthy Resident, but no duplicate animation tracks.
rig.animation_data.action=b.data.actions.get("idle_breathe")
b.context.scene.frame_set(0)
b.ops.object.select_all(action="SELECT");b.context.view_layer.objects.active=rig
b.ops.export_scene.fbx(filepath=str(Path.cwd()/"ResidentHealthyHair.fbx"),object_types={"MESH","ARMATURE"},
    apply_scale_options="FBX_SCALE_ALL",add_leaf_bones=False,bake_anim=False,path_mode="STRIP")
