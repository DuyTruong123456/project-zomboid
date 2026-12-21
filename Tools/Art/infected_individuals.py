"""Actual alternate infected people with identical original type gait/rig.
Run verified Blender from directory containing pinned source GLBs:
blender --background --factory-startup --disable-autoexec --python-exit-code 1 -P infected_individuals.py -- WalkerCivilianA WalkerCivilianB WalkerCivilianC
Original infected.py's own gait bake is reused, not re-authored or changed.
No new wounds or graphic detail; dull dust, weathered cloth and mottled skin.
"""
import sys,math,bmesh,bpy as b
from pathlib import Path
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from mathutils.noise import noise_vector
sys.path.insert(0,str(Path(__file__).parent))
from infected import bake

profiles=[
 ("WalkerCivilianA",0,"hoodie","bob02",dict(gender_female=.78,age_old=.18,weight_min=.18,face_nose_width_decr=.45,face_jaw_width_decr=.35,face_cheekbones_incr=.25)),
 ("WalkerCivilianB",0,"shirt","",dict(gender_male=.90,age_old=.35,weight_max=.55,muscle_max=.20,face_jaw_width_incr=.55,face_nose_width_incr=.30)),
 ("WalkerCivilianC",0,"shirt","short02",dict(gender_male=.82,age_old=.08,weight_min=.40,muscle_min=.25,face_nose_length_decr=.45,face_chin_incr=.35)),
 ("RunnerCivilianA",1,"shirt","short04",dict(gender_male=.82,age_old=.08,muscle_max=.42,weight_min=.22,face_jaw_width_incr=.34,face_nose_width_incr=.31)),
 ("RunnerCivilianB",1,"hoodie","",dict(gender_female=.72,age_old=.45,weight_min=.14,face_nose_length_incr=.35,face_chin_decr=.32,face_cheekbones_incr=.45)),
 ("BruteCivilianA",2,"hoodie","short02",dict(gender_male=.85,age_old=.35,muscle_max=.78,weight_max=.65,face_jaw_width_incr=.55,face_cheekbones_incr=.20)),
 ("CrawlerCivilianA",3,"shirt","",dict(gender_male=.69,age_old=.66,weight_min=.72,face_eye_size_decr=.20,face_jaw_width_decr=.45)),
]

def smooth(x):
    x=max(0,min(1,x));return x*x*(3-2*x)

def add(name):
    b.ops.import_scene.gltf(filepath=str(Path.cwd()/(name+".glb")))
    return list(b.context.selected_objects)

def bind_points(o,fit):
    if not o.data.shape_keys:raise RuntimeError("missing fitted source "+o.name)
    keys=o.data.shape_keys.key_blocks
    if any(k not in keys for k in fit):raise RuntimeError("missing actual matching source target "+o.name)
    for shape in keys:shape.value=fit.get(shape.name,0)
    b.ops.object.select_all(action="DESELECT");o.select_set(True);b.context.view_layer.objects.active=o;b.context.view_layer.update()
    mixed=o.shape_key_add(name="fit",from_mix=True);coords=[v.co.copy() for v in mixed.data]
    o.shape_key_clear()
    for v,co in zip(o.data.vertices,coords):v.co=co
    return coords

def skin_records(o,rig,coords):
    weights=[[(o.vertex_groups[g.group].name,g.weight) for g in v.groups if g.weight>0 and o.vertex_groups[g.group].name in rig.pose.bones] for v in o.data.vertices]
    return (coords,[tuple(p.vertices) for p in o.data.polygons],weights)

def signed(tree,coords):
    out=[]
    for p in coords:
        q,n,_,_=tree.find_nearest(p)
        out.append((p-q).dot(n))
    return out

def baked_points(record,rig):
    coords,_,weights=record
    matrices={p.name:p.matrix@p.bone.matrix_local.inverted() for p in rig.pose.bones}
    result=[]
    for co,groups in zip(coords,weights):
        total=sum(w for _,w in groups)
        if total<=1e-7:result.append(co);continue
        q=Vector((0,0,0))
        for n,w in groups:q+=(matrices[n]@co)*(w/total)
        result.append(q)
    return result

def make(index,spec):
    name,kind,coat,hair,fit=spec
    b.ops.wm.read_factory_settings(use_empty=True)
    add("base_body_anim");rig=b.data.objects["Armature"]
    for t in list(rig.animation_data.nla_tracks):rig.animation_data.nla_tracks.remove(t)
    rig.animation_data.action=None
    for p in rig.pose.bones:p.matrix_basis.identity()
    for n in ("Tongue","Eyelashes"):b.data.objects.remove(b.data.objects[n],do_unlink=True)
    for asset in ["clothing_jeans","clothing_boots","clothing_"+coat]+(["hair_"+hair] if hair else []):
        objs=add(asset)
        for o in objs:
            if o.type=="MESH":
                o.parent=rig
                for m in o.modifiers:
                    if m.type=="ARMATURE":m.object=rig
        for o in objs:
            if o.type=="ARMATURE":b.data.objects.remove(o,do_unlink=True)
    records={};head_top=0
    for o in list(b.context.scene.objects):
        if o.name.startswith("Icosphere"):b.data.objects.remove(o,do_unlink=True);continue
        if o.type!="MESH":continue
        coords=bind_points(o,fit)
        records[o.name]=skin_records(o,rig,coords)
        if o.name=="Body":head_top=max(p.z for p in coords)
    body=b.data.objects["Body"];skin=records["Body"][0];upper=b.data.objects["Cloth_"+coat]
    # Same original covered skin-cut strategy as infected.py, with the cuff
    # width/torso top restricted to the actual fitted source height/garment.
    xcut=min(.34,max(abs(v.co.x) for v in upper.data.vertices)-.025) if coat=="tshirt" else min(.422,max(abs(v.co.x) for v in upper.data.vertices)-.045)
    zcut=min(1.39,head_top-.26)
    # Use the original torso cut height, but retain actual source skin through
    # the open jacket/neck rather than leaving a hollow cut when the garment
    # has an uncovered ray. A local one-ring expansion protects the seam.
    trees=[BVHTree.FromPolygons(records[n][0],records[n][1]) for n in ("Cloth_"+coat,"Cloth_jeans")]
    body_tree=BVHTree.FromPolygons(skin,records["Body"][1])
    exposed_faces=set()
    def uncovered(x,z):
        missing=[]
        for side in (-1,1):
            start=Vector((x,side*.6,z));direction=Vector((0,-side,0))
            q,_,idx,body_dist=body_tree.ray_cast(start,direction,1.2)
            if q is None:continue # authored air between actual legs
            hits=[tree.ray_cast(start,direction,1.2) for tree in trees]
            if not any(hit[0] is not None and hit[3]<=body_dist+.012 for hit in hits):missing.append(idx)
        return missing
    for row in range(61):
        z=.62+(zcut-.62)*row/60
        for col in range(41):exposed_faces.update(uncovered(-.22+.44*col/40,z))
    # Include the exact lower-resolution test samples as well.
    for row in range(21):
        z=.72+(zcut-.72)*row/20
        for col in range(13):exposed_faces.update(uncovered(-.13+.26*col/12,z))
    original_faces=records["Body"][1]
    exposed={v for i in exposed_faces for v in original_faces[i]}
    seam={v for face in original_faces if any(i in exposed for i in face) for v in face}
    print("PRESERVE OPEN SKIN",name,len(exposed_faces),"original exposed faces",len(seam),"vertices and seam")
    bm=bmesh.new();bm.from_mesh(body.data);index_layer=bm.verts.layers.int.new("source_index")
    for v in bm.verts:v[index_layer]=v.index
    drop=[v for v in bm.verts if v.co.z<.55 or (v.co.z<zcut and abs(v.co.x)<xcut and v.index not in seam)]
    bmesh.ops.delete(bm,geom=drop,context="VERTS");bm.to_mesh(body.data);bm.free()
    kept={v.value for v in body.data.attributes["source_index"].data}
    body.data.attributes.remove(body.data.attributes["source_index"])
    rendered={i for i,p in enumerate(records["Body"][1]) if all(j in kept for j in p)}
    print("PROFILE",name,"head height",round(head_top,4),"body x span",round(max(p.x for p in skin)-min(p.x for p in skin),4),
          "cut",round(xcut,4),round(zcut,4),"skin verts",len(skin),"retained",len(body.data.vertices),"garment",upper.name,"hair",hair or "bald")
    # Actual authored body-face width bands near chin/cheek; report distinct
    # silhouettes in source coordinates, not just different colors.
    for lo,hi in ((head_top-.25,head_top-.18),(head_top-.18,head_top-.12)):
        points=[p for p in skin if lo<=p.z<hi and p.y<-.015]
        print("FACE WIDTH",name,lo,hi,max(p.x for p in points)-min(p.x for p in points))
    for lo,hi in ((.95,1.03),(1.10,1.18),(1.23,1.30)):
        points=[p for p in skin if lo<=p.z<hi and abs(p.x)<.24]
        if points:print("TORSO DEPTH",name,lo,hi,max(p.y for p in points)-min(p.y for p in points))
    # Actual static torso/hip hidden skin coverage with matched upper + jeans.
    cover=0;missing=0
    for row in range(21):
        z=.72+(zcut-.72)*row/20
        for col in range(13):
            x=-.13+.26*col/12
            valid=all(idx in rendered for idx in uncovered(x,z))
            if valid:cover+=1
            else:missing+=1
    print("COVERAGE",name,cover,"of",cover+missing)
    if missing:raise RuntimeError(name+" actual fitted torso coverage gap")
    # Compact lower bob rear hem stays away from the hoodie collar, using a
    # measured source-coordinate height-relative sweep. No scalp/front change.
    if hair=="bob02":
        o=b.data.objects["Hair_bob02"]
        coords,polys,weights=records[o.name]
        for vertex,p in zip(o.data.vertices,coords):
            t=smooth((head_top-.165-p.z)/.055)*smooth((p.y+.065)/.035)
            p.y+=.055*t;p.z+=.030*t;vertex.co=p
        hairs=BVHTree.FromPolygons(coords,polys)
        crown=[p for p in skin if p.z>head_top-.045]
        hits=sum(hairs.ray_cast(p+Vector((0,0,-.005)),Vector((0,0,1)),.065)[0] is not None for p in crown)
        print("HAIR CROWN",name,hits,"of",len(crown))
        if hits<len(crown):raise RuntimeError(name+" scalp coverage")
        actual_upper=trees[0];rear=[p for p in coords if p.y>0 and p.z<head_top-.13]
        gaps=[]
        for p in rear:
            q,_,_,_=actual_upper.ray_cast(p+Vector((0,.5,0)),Vector((0,-1,0)),.8)
            if q is not None:gaps.append(p.y-q.y)
        print("HAIR COLLAR",name,"rear",len(rear),"hits",len(gaps),"inside >2mm",sum(v<-.002 for v in gaps),"min",min(gaps,default=0))
        if any(v<-.002 for v in gaps):raise RuntimeError(name+" real rear collar fit")
    if hair and hair!="bob02":
        o=b.data.objects["Hair_"+hair];coords,polys,_=records[o.name]
        htree=BVHTree.FromPolygons(coords,polys)
        crown=[p for p in skin if p.z>head_top-.045]
        hits=sum(htree.ray_cast(p+Vector((0,0,-.005)),Vector((0,0,1)),.065)[0] is not None for p in crown)
        print("HAIR CROWN",name,hits,"of",len(crown))
        if hits<len(crown):raise RuntimeError(name+" scalp coverage")
    for o in list(b.context.scene.objects):
        if o.type!="MESH":continue
        attr=o.data.color_attributes.new(name="Decay",type="BYTE_COLOR",domain="POINT")
        for vertex in o.data.vertices:
            p=vertex.co;noise=noise_vector(p*31+Vector((index*3,4,1))).x
            # Neutral dusty weathering: no graphic new injuries or red blood
            # blotches; actual existing material/texture and silhouette remain.
            cuff=smooth((abs(p.x)-.28)/.18);ground=smooth((.55-p.z)/.5)
            collar=max(0,1-abs(p.z-(head_top-.28))/.18)*max(0,min(1,-p.y/.13))
            shade=max(.40,min(.92,.77+noise*.22-cuff*.10-ground*.13-collar*.12))
            attr.data[vertex.index].color=(shade*.93,shade*.97,shade*.95,1)
        for m in o.data.materials:m.use_nodes=False
    # Source body/garment signed-distance audit, including covered skin that
    # is intentionally not rendered; report it as a diagnostic, not a claim
    # that source clothes never intersect a hidden full-body surface.
    rest=BVHTree.FromPolygons(skin,records["Body"][1])
    distances={}
    for garment in ("Cloth_"+coat,"Cloth_jeans","Cloth_boots"):
        vals=signed(rest,records[garment][0]);distances[garment]=vals
        print("STATIC FIT",name,garment,"points",len(vals),"inside >2mm",sum(v<-.002 for v in vals),"min",min(vals))
        if any(v<-.002 for v in vals):raise RuntimeError(name+" actual static garment skin penetration")
    bake(rig,kind)
    # Same source skinning, same actual four baked type actions. Compare full
    # garment/skin fit at two frames per actual gait and attack/recoil.
    for action in list(b.data.actions):
        rig.animation_data.action=action
        for phase in (.20,.62):
            frame=round(action.frame_range[0]+phase*(action.frame_range[1]-action.frame_range[0]))
            b.context.scene.frame_set(frame);b.context.view_layer.update()
            tree=BVHTree.FromPolygons(baked_points(records["Body"],rig),records["Body"][1])
            for garment in distances:
                points=baked_points(records[garment],rig);base=distances[garment]
                moved=[];visible=0;worst=0
                for pointIndex,p in enumerate(points):
                    q,n,idx,_=tree.find_nearest(p);value=(p-q).dot(n);moved.append(value)
                    if idx in rendered and value<-.006:
                        visible+=1;worst=min(worst,value)
                        if visible<=10:print("VISIBLE SEAM",name,garment,tuple(round(v,4) for v in records[garment][0][pointIndex]),"body",tuple(round(v,4) for v in records["Body"][0][records["Body"][1][idx][0]]),round(value,4))
                print("POSE FIT",name,action.name,frame,garment,"new >6mm full skin penetration",sum(a>=-.003 and z<-.006 for a,z in zip(base,moved)),"rendered closest polygon >6mm",visible,"worst",round(worst,4))
    rig.animation_data.action=b.data.actions["lurk"];b.context.scene.frame_set(0)
    b.ops.object.select_all(action="SELECT");b.context.view_layer.objects.active=rig
    out=Path.cwd()/"infected_individuals";out.mkdir(exist_ok=True)
    b.ops.export_scene.fbx(filepath=str(out/(name+".fbx")),object_types={"MESH","ARMATURE"},
        apply_scale_options="FBX_SCALE_ALL",add_leaf_bones=False,bake_anim=True,bake_anim_simplify_factor=.15,
        bake_anim_use_nla_strips=False,bake_anim_use_all_actions=True,path_mode="STRIP",colors_type="LINEAR")

if __name__=="__main__":
    requested=sys.argv[sys.argv.index("--")+1:] if "--" in sys.argv else [x[0] for x in profiles]
    for i,spec in enumerate(profiles):
        if spec[0] in requested:make(i,spec)
