"""Render the exact actual inventory berry FBX as the game catalog's 192px PNG."""
import bpy as b,sys
from pathlib import Path
from mathutils import Vector
p,out=map(Path,sys.argv[sys.argv.index("--")+1:])
b.ops.wm.read_factory_settings(use_empty=True);b.ops.import_scene.fbx(filepath=str(p));b.context.view_layer.update()
pts=[o.matrix_world@v.co for o in b.context.scene.objects if o.type=="MESH" for v in o.data.vertices]
lo=Vector(tuple(min(v[i] for v in pts) for i in range(3)));hi=Vector(tuple(max(v[i] for v in pts) for i in range(3)));center=(lo+hi)/2
s=b.context.scene;s.render.engine="BLENDER_WORKBENCH";s.display.shading.color_type="MATERIAL";s.display.shading.show_cavity=True;s.display.shading.cavity_type="BOTH";s.render.film_transparent=True
s.render.resolution_x=s.render.resolution_y=192;s.render.resolution_percentage=100;s.render.image_settings.file_format="PNG";s.render.image_settings.color_mode="RGBA"
b.ops.object.camera_add();cam=b.context.object;s.camera=cam;cam.data.type="ORTHO";cam.data.ortho_scale=max(hi-lo)*1.45
cam.location=center+Vector((.31,-.41,.50));cam.rotation_euler=(center-cam.location).to_track_quat("-Z","Y").to_euler()
s.render.filepath=str(out);b.ops.render.render(write_still=True)
