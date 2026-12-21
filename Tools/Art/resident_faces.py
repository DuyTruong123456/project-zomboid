"""Generate healthy optional face blendshapes from Greywood's pinned body GLB.
Usage: cd to temporary directory containing base_body_anim.glb, then
blender --background --factory-startup --disable-autoexec --python-exit-code 1 -P /path/resident_faces.py
Output: ResidentFaceVariants.fbx. No new textures, animation or skeleton needed.
Original pipeline's body fit, topology removal and skeleton preserved; only
the actual source facial morph targets are used. Own conversion, no copied upstream code.
"""
import bpy as b
import bmesh
from pathlib import Path
import sys
sys.path.insert(0,str(Path(__file__).parent))
from adult_head_alignment import ADULT_SHAPE,ADULT_SOURCE,eye_centroid_offset,adult_head_point

b.ops.wm.read_factory_settings(use_empty=True)
b.ops.import_scene.gltf(filepath=str(Path.cwd()/"base_body_anim.glb"))
rig=b.data.objects["Armature"]
for t in list(rig.animation_data.nla_tracks):rig.animation_data.nla_tracks.remove(t)
rig.animation_data.action=None
for p in rig.pose.bones:p.matrix_basis.identity()
adult_offset=eye_centroid_offset(b,b.data.objects["Eyes"])
for o in list(b.context.scene.objects):
    if o.type=="MESH" and o.name not in ("Body","Eyes","Eyebrows"):
        b.data.objects.remove(o,do_unlink=True)
base_fit={"gender_male":.95,"muscle_max":.28}
# Restrained grown adult differences; head-only profiles never alter skin under
# garments, proportions, bones, animations, or player's physical game footprint.
profiles={
    "Face_Narrow":{"face_jaw_width_decr":.62,"face_chin_decr":.28,"face_nose_width_decr":.45,"face_cheekbones_incr":.42,"face_lips_incr":.24,"face_eye_size_incr":.15},
    "Face_Broad":{"face_jaw_width_incr":.58,"face_chin_incr":.38,"face_nose_width_incr":.53,"face_nose_length_decr":.30,"face_cheekbones_decr":.22,"face_mouth_width_incr":.28},
    "Face_Weathered":{"age_old":.32,"face_nose_length_incr":.45,"face_cheekbones_incr":.58,"face_eye_size_decr":.20,"face_jaw_width_decr":.20,"face_lips_decr":.24},
}
profiles[ADULT_SHAPE]=ADULT_SOURCE
profiles["Face_Blink"]={"blink_left":1.,"blink_right":1.}
for o in list(b.context.scene.objects):
    if o.type!="MESH":continue
    if not o.data.shape_keys:raise RuntimeError("missing source morphs "+o.name)
    keys=o.data.shape_keys.key_blocks
    for profile in profiles.values():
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
    for name,params in profiles.items():
        src=sample(dict(base_fit,**params))
        # Limit any source age/face spill to head/neck, preserve original body.
        target=[]
        for dry,v in zip(baseline,src):
            t=max(0,min(1,(dry.z-1.33)/.12))
            t=t*t*(3-2*t)
            target.append(adult_head_point(dry,v,adult_offset) if name==ADULT_SHAPE else dry.lerp(v,t))
        targets[name]=target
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
rig.animation_data.action=None
b.context.scene.frame_set(0)
b.ops.object.select_all(action="SELECT");b.context.view_layer.objects.active=rig
b.ops.export_scene.fbx(filepath=str(Path.cwd()/"ResidentFaceVariants.fbx"),object_types={"MESH","ARMATURE"},
    apply_scale_options="FBX_SCALE_ALL",add_leaf_bones=False,bake_anim=False,path_mode="STRIP")
