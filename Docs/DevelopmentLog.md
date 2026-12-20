# 18 December 2026

## Starting point

An empty directory was audited. Installed Unity Hub and Unity 6000.3.31f1 with Mac standalone support. Added URP, Input System and the Greywood scene. Validated camera-relative movement, virtual stick, door and the original supply run. That version remains under Builds/M1.

## Survival build

Added sight obstruction, hearing, investigation, search, navigation, combat and injuries. Added stacked inventory, condition changes, looting, positional sounds and three encounter triggers. Added timed weather, shelter interaction, sleep, saves and death handling. The Mac app was launched on an M4 and used for new game, keyboard movement, opening the door, inventory, map and pause checks. A temporary third-slot save used for this check was moved out of the player's save directory.

## Expansion and validation

Added regional scavenging sites, a radio mission, salve, an axe, progression, frame upgrades and a renewable pump. The later pass adds brutes and crawlers. A full populated first-night simulation exposed ordinary walkers destroying the starting boards too quickly. Forced entry now belongs to brutes. The test survived through dawn.

Unity editor serialization tests preserve loot, inventory, time, enemies, condition, boards and progress. Separate tests cover invalid saves, hard death, merging and splitting, silence windows, combat and population. The accessibility flood fill reached all nine interaction areas. The test driver initially tried to shut the door while the character still occupied it. It now walks fully into the room and succeeds at 30, 60 and 120 simulated fps.

## Mobile work

Installed the editor's Android and iOS modules. Built the ARM64 Android player and launched it in an API 36 Pixel 5 emulator. The first Xcode simulator link failed because the Unity simulator libraries targeted Intel. Switched the Unity export to ARM64, rebuilt, launched on the simulated iPhone 17 Pro and verified New game, the stick and Use on the door. A camera cutout covered part of Sprint, prompting a safe-area adjustment to the HUD, touch controls and menu.

Final builds passed after the safe-area change. The iPhone simulator showed Sprint outside the cutout and accepted touch movement and the backpack button. The Android emulator reported a successful cold launch. The Mac app was opened again after verifying its signature. The project was switched back to StandaloneOSX. Disposable QA copies were removed after comparing runtime sources with the project. The downloaded installers were moved to Trash.

## 2026-12-19 · Mac visual pass

Replaced the block scenery and articulated primitives with 52 FBX assets. Separated movement footprints from room dressing, added skinned outfits, blended movement clips and attached weapons. Added soft shadows, color grading, street lighting, animated rain, vegetation and cutaways. Adjusted two starting enemy positions to clear the shop wall and pump equipment in new runs. Existing saves keep their recorded positions.

The first visual test exposed a menu update that skipped joint sampling. It now checks actual knee rotation, equipment switching and the fallen pose and captures all nine locations. Earlier mobile packages predate this pass.

## 2026-12-19 · Infected and close combat

Added Walker, Runner, Brute and Crawler meshes with four baked clips per model. Each character uses its own body proportions, facial shape and clothing fit on the shared joint hierarchy. The source generator and imported meshes live in Tools/Art and Assets/_Project/Resources/Art/Models.

The survivor uses two-bone inverse kinematics for reach, a lateral bat swing, overhead axe cut, pistol recoil and reload. Melee resolves after 0.18 seconds while preserving the 0.53 second attack interval. Living infected block movement. Wall clearance changes the guard pose, and the foreground door cuts away independently of the simulation.

The Play Mode tests capture the four models and their attack and landing poses. They measure the skinned mesh against the street, compare wrist travel, check grip and impact timing, and sample each weapon's bounds at 16 points beside the closed door. Tests use a controlled scene and do not create player saves.
