"""Generate matching adult body and wardrobe blendshapes from Greywood pinned GLBs.
Usage: cd to temporary directory containing base_body_anim.glb, then
blender --background --factory-startup --disable-autoexec --python-exit-code 1 -P /path/resident_physique.py
Output: ResidentPhysiqueVariants.fbx. No new textures, animation or skeleton needed.
Original pipeline's body fit, topology removal and skeleton preserved; only
the actual source facial morph targets are used. Own conversion, no copied upstream code.
"""
import bpy as b
import bmesh
from pathlib import Path

b.ops.wm.read_factory_settings(use_empty=True)
b.ops.import_scene.gltf(filepath=str(Path.cwd()/"base_body_anim.glb"))
rig=b.data.objects["Armature"]
for t in list(rig.animation_data.nla_tracks):rig.animation_data.nla_tracks.remove(t)
rig.animation_data.action=None
for p in rig.pose.bones:p.matrix_basis.identity()
for o in list(b.context.scene.objects):
    if o.type=="MESH" and o.name!="Body":
        b.data.objects.remove(o,do_unlink=True)
for name in ("clothing_jeans","clothing_boots","clothing_jacket","clothing_hoodie","clothing_shirt"):
    b.ops.import_scene.gltf(filepath=str(Path.cwd()/(name+".glb")))
    imported=list(b.context.selected_objects)
    for o in imported:
        if o.type=="MESH":
            o.parent=rig
            for m in o.modifiers:
                if m.type=="ARMATURE":m.object=rig
    for o in imported:
        if o.type=="ARMATURE":b.data.objects.remove(o,do_unlink=True)
base_fit={"gender_male":.95,"muscle_max":.28}
# Restrained grown adult differences; head-only profiles never alter skin under
# garments, proportions, bones, animations, or player's physical game footprint.
profiles={
    "Face_Narrow":{"face_jaw_width_decr":.62,"face_chin_decr":.28,"face_nose_width_decr":.45,"face_cheekbones_incr":.42,"face_lips_incr":.24,"face_eye_size_incr":.15},
    "Face_Broad":{"face_jaw_width_incr":.58,"face_chin_incr":.38,"face_nose_width_incr":.53,"face_nose_length_decr":.30,"face_cheekbones_decr":.22,"face_mouth_width_incr":.28},
    "Face_Weathered":{"age_old":.32,"face_nose_length_incr":.45,"face_cheekbones_incr":.58,"face_eye_size_decr":.20,"face_jaw_width_decr":.20,"face_lips_decr":.24},
}
physiques={"Physique_Lean":{"weight_min":.65},"Physique_Stocky":{"weight_max":.65}}
fit_records={}
for o in list(b.context.scene.objects):
    if o.name.startswith("Icosphere"):
        b.data.objects.remove(o,do_unlink=True);continue
    if o.type!="MESH":continue
    own_profiles=dict(physiques)
    if o.name=="Body":own_profiles.update(profiles)
    if not o.data.shape_keys:raise RuntimeError("missing source morphs "+o.name)
    keys=o.data.shape_keys.key_blocks
    for profile in own_profiles.values():
        for name in profile:
            if name not in keys:raise RuntimeError("missing source key "+name)
    b.ops.object.select_all(action="DESELECT");o.select_set(True);b.context.view_layer.objects.active=o
    def sample(fit):
        for k in list(o.data.shape_keys.key_blocks):k.value=fit.get(k.name,0)
        b.context.view_layer.update()
        k=o.shape_key_add(name="sample",from_mix=True)
        points=[v.co.copy() for v in k.data]
        o.shape_key_remove(k)
        return points
    baseline=sample(base_fit)
    targets={}
    for name,params in own_profiles.items():
        src=sample(dict(base_fit,**params))
        # Limit any source age/face spill to head/neck, preserve original body.
        target=[]
        for dry,v in zip(baseline,src):
            if name.startswith("Face_"):
                t=max(0,min(1,(dry.z-1.33)/.12));t=t*t*(3-2*t)
            else:
                # Same anatomy envelope for actual skin and every fitted garment:
                # preserve head/neck, actual hands/tool grips, and foot soles.
                def smooth(t):
                    t=max(0,min(1,t));return t*t*(3-2*t)
                t=smooth((1.43-dry.z)/.15)*smooth((.53-abs(dry.x))/.14)*smooth((dry.z-.09)/.23)
            target.append(dry.lerp(v,t))
        targets[name]=target
    # Record full pre-cut skin/clothing mesh, same topology for nearest
    # surface fit audits. Body geometry below garments is still removed for export.
    fit_records[o.name]=(baseline,targets,[tuple(p.vertices) for p in o.data.polygons])
    o.shape_key_clear()
    for vertex,co in zip(o.data.vertices,baseline):vertex.co=co
    if o.name=="Body":
        bm=bmesh.new();bm.from_mesh(o.data)
        ix=bm.verts.layers.int.new("source_index")
        for v in bm.verts:v[ix]=v.index
        drop=[v for v in bm.verts if v.co.z<.56 or (.56<=v.co.z<1.27 and abs(v.co.x)<.37)]
        bmesh.ops.delete(bm,geom=drop,context="VERTS")
        bm.to_mesh(o.data);bm.free()
        indices=[v.value for v in o.data.attributes["source_index"].data]
        o.data.attributes.remove(o.data.attributes["source_index"])
    else:indices=list(range(len(o.data.vertices)))
    o.shape_key_add(name="Basis",from_mix=False)
    for name,points in targets.items():
        shape=o.shape_key_add(name=name,from_mix=False);shape.slider_min=0;shape.slider_max=1;shape.value=0
        for vertex,idx in zip(shape.data,indices):vertex.co=points[idx]
        differences=[(points[idx]-baseline[idx]).length for idx in indices]
        print("FACE",o.name,name,"verts",len(indices),"changed",sum(x>1e-5 for x in differences),"max_delta",max(differences))
    for m in o.data.materials:m.use_nodes=False
# Quantify fit changes relative to the existing baseline before deleting
# hidden skin. Signed nearest-surface distance is a diagnostic, not a claim
# of zero intersection; animated garment clipping still needs native review.
from mathutils.bvhtree import BVHTree
body_base,body_targets,body_faces=fit_records["Body"]
trees={"Basis":BVHTree.FromPolygons(body_base,body_faces),
       **{name:BVHTree.FromPolygons(body_targets[name],body_faces) for name in physiques}}
for part,(base,targets,faces) in fit_records.items():
    if part=="Body":continue
    def signed(tree,coords):
        result=[]
        for p in coords:
            q,n,idx,d=tree.find_nearest(p)
            result.append((p-q).dot(n))
        return result
    original=signed(trees["Basis"],base)
    for name in physiques:
        moved=signed(trees[name],targets[name])
        delta=sorted(abs(a-b) for a,b in zip(original,moved))
        newly_penetrating=sum(a>=-.002 and b<-.002 for a,b in zip(original,moved))
        print("FIT",part,name,"points",len(delta),"P95 delta",delta[int((len(delta)-1)*.95)],"max delta",max(delta),"new >2mm penetration",newly_penetrating)
        if part in ("Cloth_jacket","Cloth_hoodie","Cloth_shirt"):
            for tag,lo,hi in (("waist",.87,1.08),("chest",1.08,1.37)):
                front=sorted(-(b.y-a.y) for a,b in zip(base,targets[name]) if lo<a.z<hi and abs(a.x)<.20 and a.y<-.05)
                if front:print("ATTACH",part,name,tag,"median_front_delta",front[len(front)//2],"range",front[0],front[-1])
rig.animation_data.action=None
b.context.scene.frame_set(0)
b.ops.object.select_all(action="SELECT");b.context.view_layer.objects.active=rig
b.ops.export_scene.fbx(filepath=str(Path.cwd()/"ResidentPhysiqueVariants.fbx"),object_types={"MESH","ARMATURE"},
    apply_scale_options="FBX_SCALE_ALL",add_leaf_bones=False,bake_anim=False,path_mode="STRIP")
