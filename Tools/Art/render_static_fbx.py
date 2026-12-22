"""Inspect actual exported FBX geometry in an empty Blender scene, including top view."""
import bpy as b,sys
from pathlib import Path
from mathutils import Vector
args=sys.argv[sys.argv.index("--")+1:];source=Path(args[0]);out=Path(args[1]);out.mkdir(parents=True,exist_ok=True)
for path in sorted(source.glob("*.fbx")):
 b.ops.wm.read_factory_settings(use_empty=True)
 b.ops.import_scene.fbx(filepath=str(path));b.context.view_layer.update()
 points=[o.matrix_world @ v.co for o in b.context.scene.objects if o.type=="MESH" for v in o.data.vertices]
 lo=Vector(tuple(min(v[i] for v in points) for i in range(3)));hi=Vector(tuple(max(v[i] for v in points) for i in range(3)));size=hi-lo;center=(hi+lo)/2;extent=max(size)
 s=b.context.scene;s.render.engine='BLENDER_WORKBENCH';s.display.shading.color_type='MATERIAL';s.display.shading.show_cavity=True;s.display.shading.cavity_type='BOTH';s.display.shading.background_type='WORLD'
 if s.world is None:s.world=b.data.worlds.new("Neutral studio")
 s.world.color=(.23,.23,.23);s.render.resolution_x=1000;s.render.resolution_y=760;s.render.resolution_percentage=100
 b.ops.object.camera_add();cam=b.context.object;s.camera=cam;cam.data.type="ORTHO";cam.data.ortho_scale=extent*1.7
 views=[("isometric",Vector((1.1,-1.7,1.9))),("top",Vector((0,0,2.5)))]
 if path.stem=="MedicalOperatingLight":views.append(("underside",Vector((.5,-1.4,-1.8))))
 for name,offset in views:
  cam.location=center+offset*extent;cam.rotation_euler=(center-cam.location).to_track_quat("-Z","Y").to_euler()
  cam.data.ortho_scale=extent*(1.7 if name=="isometric" else 1.55)
  s.render.filepath=str(out/(path.stem+"-"+name+".png"));b.ops.render.render(write_still=True)
