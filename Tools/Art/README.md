# Rebuilding the model library

The Unity project includes the finished FBX and texture files. Playing and building the game requires no downloads from this pipeline.

To regenerate the art, use Python 3.10 or later, curl and Blender 4.5 LTS. Run these commands from the project root with the Blender executable on PATH. The import scripts work inside a new temporary directory and reset the background Blender scene.

```sh
scripts="$PWD/Tools/Art"
work=$(mktemp -d)
cd "$work"
mkdir -p Art/Models Art/Maps Art/Icons
python3 "$scripts/fetch.py" &&
python3 "$scripts/maps.py" &&
for script in props actors infected architecture fixtures household; do
  blender --background --factory-startup --disable-autoexec --python-exit-code 1 -P "$scripts/$script.py" || break
done
```

Review Art/Models, Art/Icons and Art/Maps and copy them over the corresponding folders in Assets/_Project/Resources/Art. Keep Unity's existing meta files. GreywoodImport sets the animation, normal map and mask import options. Poly Haven downloads follow live catalog entries, so regenerated meshes or maps may change with upstream revisions. The character source is pinned.

Run Tools/Inspect.command for mesh dimensions and imported clip names. Tools/Play.command produces the visual checks in Builds/VisualChecks. The captures show the scene camera without the menu or HUD.

The county kit alone needs only the fixtures and household scripts in the Blender loop. Keep architecture.py next to them for its geometry helpers. Run from an empty working folder containing Art/Models and Art/Icons. The household script also renders 26 transparent pickup icons in Cycles. After copying the results back, run `./Tools/Catalog.command` from the project root with Unity closed to refresh the catalog.

## Reference-led medical pilot (new validated pipeline)
For a new static clinical asset, work from its documented room purpose and meter envelope in Docs/BUILDING_DESIGN_SPECIFICATIONS.md. The new medical_furniture.py, medical_architecture.py, medical_equipment.py, medical_storage.py, medical_lighting.py, medical_roof.py, medical_reception.py and medical_theatre.py generator modules share the existing architecture helpers and strict asset_validation.py before FBX export. Generate into a separate empty directory; inspect actual Blender renders and, where useful, run render_static_fbx.py with the models-folder and preview-folder arguments after -- in Blender to reopen exported FBX from isometric/top views. medical_materials.py derives muted linen from the existing credited textile input. Copy only validated FBX and associated new textures, keep stable meta identities, and copy each exact JSON manifest to Docs/ArtValidation. Run Tools/ValidateArt.command with Unity closed for the authored static asset import and runtime-material verification report. Then use actual native gameplay views, room clearances, save/mission and performance regression gates. Passing import checks never means a whole environment has passed artistic review.
