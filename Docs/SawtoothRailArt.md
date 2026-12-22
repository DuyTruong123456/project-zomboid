# Sawtooth rail detail

Original Blender metre-scale FBX meshes replace the primitive track, closed freight wagon, and maintenance trolley at the same authored parcel. The existing collision blocks, walkable grade, signal, fuel reserve, quest, and save state are unchanged. Rolling stock is abandoned scenery, not operable transport.

The freight wagon has formed roof, raised side seams, closed sliding doors, identification plates, corner rungs, two bogies, wheel rims and decorative end couplings. Each 34m track uses sloped ballast, sleepers, seated rails with distinct visible heads and webs, and joint details. The trolley includes deck, side strips, wheels and banded wooden crates.

All model source is original `Tools/Art/rail_yard_detail.py`, using our shared validated Blender exporter. Each FBX has exact SHA, metre bounds, materials, and triangle budgets in Docs/ArtValidation. The new periodic 512px ballast colour and normal texture is original procedural work (`Tools/Art/rail_ballast.py`); the existing rusted metal and dirty wood textures use their already recorded asset provenance. No new third-party dependency.

Actual Blender validation and independent FBX reimport passed; actual Unity editor and player runtime, EditMode, and editor assembly source compilation passed. Actual Unity import gate and native in-world closeups remain required before installing the release. Native rail smoke asserts actual detailed mesh presence and no additional Unity colliders, retaining the existing signal/finite reserve/report checks.
