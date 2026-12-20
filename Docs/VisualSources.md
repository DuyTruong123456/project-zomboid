# Visual asset provenance

## Human figures

The original body, idle, look, walk and run clips, jeans, boots, jacket, hoodie, shirt, short02 hair, short04 hair, bob01 hair, teeth and T-shirt are generated CC0 outputs from [Kasper Olesen’s CharacterCreator](https://github.com/kblood/CharacterCreator/tree/e41b9b4368fe923ea2d83e4e635b898ce233d815/output), based on MakeHuman. See [the release’s license notes](https://github.com/kblood/CharacterCreator/blob/e41b9b4368fe923ea2d83e4e635b898ce233d815/LICENSE-NOTES.md). Only the generated asset data is used. The project applies its own wardrobe fitting, material choices and joint animation.

### Infected

The four infected use separately fitted, skinned FBX files derived from the same adult MakeHuman base. Tools/Art/infected.py bakes the body and face shapes, jaw and eye deformations, clothing wear and vertex colors. The Decay shader combines those colors with the surface maps. Each model includes its own lurk, maul, recoil and movement clips derived from the source idle and locomotion takes. Walker uses shamble, Runner uses pursuit, Brute uses trudge and Crawler uses drag. ResidentView handles ground contact, procedural arm targeting and falls.

## Environment

The following models and surface maps are from [Poly Haven](https://polyhaven.com/license), released under CC0. Model transforms, reduction, layout and lighting are project-specific. Doors, windows, walls, street modules, cutaway foundations, the bat, bag, pump and fencing were modeled for this project.

### Models

- [Barrel_01](https://polyhaven.com/a/Barrel_01) by Jorge Camacho
- [cardboard_box_01](https://polyhaven.com/a/cardboard_box_01) by Rahul Chaudhary
- [covered_car](https://polyhaven.com/a/covered_car) by MP
- [dead_tree_trunk](https://polyhaven.com/a/dead_tree_trunk) by Rob Tuytel
- [fern_02](https://polyhaven.com/a/fern_02) by Rob Tuytel, Rico Cilliers
- [grass_medium_01](https://polyhaven.com/a/grass_medium_01) by Rob Tuytel, Rico Cilliers
- [industrial_wall_lamp](https://polyhaven.com/a/industrial_wall_lamp) by Kuutti Siitonen
- [medical_box](https://polyhaven.com/a/medical_box) by Ulan Cabanilla
- [metal_tool_chest](https://polyhaven.com/a/metal_tool_chest) by Yann Kervran, John Hutcheson
- [metal_toolbox](https://polyhaven.com/a/metal_toolbox) by Mateusz Sadek
- [metal_trash_can](https://polyhaven.com/a/metal_trash_can) by GurJas Studios
- [modern_arm_chair_01](https://polyhaven.com/a/modern_arm_chair_01) by Vibrant Nordic
- [old_military_crate](https://polyhaven.com/a/old_military_crate) by Jack Mava
- [painted_wooden_cabinet](https://polyhaven.com/a/painted_wooden_cabinet) by Kirill Sannikov
- [painted_wooden_nightstand](https://polyhaven.com/a/painted_wooden_nightstand) by Kirill Sannikov
- [painted_wooden_shelves](https://polyhaven.com/a/painted_wooden_shelves) by Kirill Sannikov
- [pine_sapling_small](https://polyhaven.com/a/pine_sapling_small) by Rob Tuytel, Rico Cilliers
- [plastic_bottle_gallon](https://polyhaven.com/a/plastic_bottle_gallon) by Rahul Chaudhary
- [portable_generator](https://polyhaven.com/a/portable_generator) by James Ray Cock
- [service_pistol](https://polyhaven.com/a/service_pistol) by Mateusz Sadek
- [street_lamp_01](https://polyhaven.com/a/street_lamp_01) by Josh Dean
- [throw_pillows_01](https://polyhaven.com/a/throw_pillows_01) by Serhii Khromov
- [trashbag](https://polyhaven.com/a/trashbag) by Benny Weimer
- [vintage_day_bed](https://polyhaven.com/a/vintage_day_bed) by Aron Łyczek
- [vintage_oil_lamp](https://polyhaven.com/a/vintage_oil_lamp) by Monsta3D
- [vintage_radio_transceiver](https://polyhaven.com/a/vintage_radio_transceiver) by Mateusz Sadek
- [vintage_suitcase](https://polyhaven.com/a/vintage_suitcase) by Maximilian Schuster
- [weed_plant_02](https://polyhaven.com/a/weed_plant_02) by Rob Tuytel, Rico Cilliers
- [wheelchair_01](https://polyhaven.com/a/wheelchair_01) by Garreth Dean
- [wooden_axe](https://polyhaven.com/a/wooden_axe) by Ulan Cabanilla
- [wooden_bookshelf_worn](https://polyhaven.com/a/wooden_bookshelf_worn) by Ulan Cabanilla
- [wooden_crate_01](https://polyhaven.com/a/wooden_crate_01) by James Ray Cock
- [wooden_ladder](https://polyhaven.com/a/wooden_ladder) by Miroslav Turura
- [wooden_table_02](https://polyhaven.com/a/wooden_table_02) by Serhii Khromov

### Textures

- [blue_plaster_weathered](https://polyhaven.com/a/blue_plaster_weathered) by Amal Kumar
- [brown_leather](https://polyhaven.com/a/brown_leather) by Rob Tuytel
- [concrete_pavement_02](https://polyhaven.com/a/concrete_pavement_02) by Charlotte Baglioni
- [cracked_concrete_02](https://polyhaven.com/a/cracked_concrete_02) by Charlotte Baglioni
- [denim_fabric](https://polyhaven.com/a/denim_fabric) by Rob Tuytel
- [dirty_carpet](https://polyhaven.com/a/dirty_carpet) by Rohit Seervi
- [leafy_grass](https://polyhaven.com/a/leafy_grass) by Charlotte Baglioni
- [old_linoleum_flooring_01](https://polyhaven.com/a/old_linoleum_flooring_01) by Charlotte Baglioni
- [old_wooden_floor_02](https://polyhaven.com/a/old_wooden_floor_02) by Charlotte Baglioni, Jenelle van Heerden
- [painted_brick](https://polyhaven.com/a/painted_brick) by Amal Kumar
- [peeling_painted_wall](https://polyhaven.com/a/peeling_painted_wall) by Dimitrios Savva
- [plastered_wall_02](https://polyhaven.com/a/plastered_wall_02) by Charlotte Baglioni
- [rough_plaster_brick](https://polyhaven.com/a/rough_plaster_brick) by Rob Tuytel
- [rusty_painted_metal](https://polyhaven.com/a/rusty_painted_metal) by Amal Kumar
- [wood_plank_wall](https://polyhaven.com/a/wood_plank_wall) by Dimitrios Savva
- [wood_planks_dirt](https://polyhaven.com/a/wood_planks_dirt) by Rob Tuytel
- [worn_asphalt](https://polyhaven.com/a/worn_asphalt) by Amal Kumar

