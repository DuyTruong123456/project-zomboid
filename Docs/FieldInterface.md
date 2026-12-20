# Field interface · overhaul log

## 0 · Audit and sequence

The live scene uses a single GameBootstrapper, Unity Input System, IMGUI at an 800-unit design height and a safe horizontal inset. FieldUI draws a combined main/new/load screen, replace prompt, pause/settings, death and HUD. FieldKit draws a twelve-slot backpack, locker, workbench, nine equipment rows, search progress and object menu. CountyMap draws the minimap, full chart and pinned notes. There is no character page, journal, localization layer or independent input capture for aiming. Mouse clicks can attack beneath buttons. Joystick and buttons share the primary pointer. Scroll currently zooms and keys 1–4 consume supplies.

The bat is implicit, four melee types use gear slot 5 and a pistol appears only during firing or reload. ResidentView already supplies animated hands, IK, clearance, holsters and the corresponding models. Reload currently moves ammo immediately. Expedition owns stats, the first-night goal chain, discovered locations, objects, equipment and inventory. SaveSlots writes three versioned JsonUtility files. ItemCatalog supplies 26 rendered thumbnails. Missing gameplay systems include named wounds, infection, temperature, dialogue and a music mixer. Do not display these as measured values.

1. Keep Expedition authoritative. Add persistent active equipment, delayed swaps, reload guards and separate touch ownership. Check model exclusivity, firing and saves before styling.
2. Share the screen coordinate transform, styling and translations. Redesign the HUD, pack, loot, record and mobile commands. Preserve existing missions, crafting, hold-to-search and save paths.
3. Bind navigation and journal entries to existing world events. Split the title screen into save management, configuration, controls, credits and settings.
4. Exercise the interactive screens in Unity, package for Mac, then run emulator and simulator checks. Preserve existing user saves. Distinguish exercised paths from outstanding validation.

## Implementation and evidence

The audit above describes the project before the changes. The following sections cover the shipped controls. File names refer to [runtime scripts](../Assets/_Project/Scripts/) unless a path is shown. Measurements are shared across screens. The builds do not include a per-screen profiler.

### 1 · Design system

Reworked FieldUI.cs and added FieldLanguage.cs. The interface uses common color, type, surface, touch target and transition functions. Text and panels share a safe-area transform with touch hit testing. The field pages share a single tab bar. The background, canvas and circular textures are generated once. The English and Vietnamese text tables use the same layout.

Inspected the [title](../Builds/Reports/Interface/Title.png), [settings](../Builds/Reports/Interface/Settings.png) and [field pack](../Builds/Reports/Interface/Pack.png) in the standalone Mac player. Long translations may wrap or reduce in size. The field interface still uses IMGUI and allocates some strings during rendering.

### 2 · Entry, saves and settings

Added FieldMenu.cs. Updated GameBootstrapper.cs, Soundscape.cs, Combat.cs, SaveSlots.cs, Survival.cs, District.cs and WorldView.cs. Continue picks the newest readable living slot. New game has a name, checkpoints or one life, scares and four difficulty choices. Damage, hunger and thirst multipliers are 1, 1.25, 1.5 or a custom 0.6–1.8. The three slots have metadata and separate replace and delete prompts. Legacy slots begin counting playtime when opened in this version. Settings persist locally.

Checked [setup](../Builds/Reports/Interface/Setup.png), [saving](../Builds/Reports/Interface/AndroidSave.png), [slot selection](../Builds/Reports/Interface/AndroidSlots.png) and [reload](../Builds/Reports/Interface/AndroidReloaded.png) on disposable data. The tests cover old slot compatibility and a temporary file round trip. Destructive confirmation actions were not tested against personal saves. Graphics controls include a quality preset, anti-aliasing, brightness, desktop fullscreen and VSync. Resolution, texture quality, draw distance and gamma have no independent sliders. No music or dialogue mixer exists.

### 3 · HUD

Updated FieldUI.cs, FieldControls.cs and GameBootstrapper.cs. The HUD reads stamina, health, needs, weapon, ammo, flashlight, route and clock from the active run. High needs bring the compact meters back. The HUD shows search, reload and draw progress, plus critical notices. Disabling motion removes camera shake and menu fades.

Verified [desktop](../Builds/Reports/Interface/Hud.png), [touch](../Builds/Reports/Interface/AndroidHud.png), [pistol](../Builds/Reports/Interface/AndroidSwap.png) and [reload](../Builds/Reports/Interface/Reload.png). Low health and all warning combinations were not exhaustively tested.

### 4 · Pack, loot and survivor

Updated FieldKit.cs, ResidentView.cs and WorldView.cs. Added FieldRecord.cs. The pack uses the existing 26 rendered icons. Drag to move, select a stack and an empty slot, or use Split. Right click or hold to select an item and expose its actions. Enter invokes the selected action, Delete arms drop confirmation. The survivor page renders a portrait of the actual model and reads equipment, armor, bleeding and treatment supplies. The transfer screen uses the existing single-stack container model. It supports one, half, all, and taking a weapon for immediate use.

On Android, split a stack, confirmed a drop, recovered the bandage and verified the saved counts. Searched a refrigerator with three cans. Take half transferred one can, Take all transferred the remaining two. Weight changed from 4 to 5 to 7 kg. See [search](../Builds/Reports/Interface/FinalSearch.png), [partial transfer](../Builds/Reports/Interface/FinalHalf.png), [pack](../Builds/Reports/Interface/FinalTransfer.png) and [portrait](../Builds/Reports/Interface/AndroidRecord.png). The simulation has global injury and bleeding, without limb-specific wounds, temperature or infection. Actions appear in the details area, with no separate floating context menu.

### 5 · Map and journal

Added Journal.cs. Updated CountyMap.cs, Objects.cs, FieldRecord.cs, Expedition.cs, Suspense.cs and District.cs. Roads and building footprints appear in explored sectors. Visited sites, home, personal notes, facing and the tracked destination have separate markings. The map can center on the survivor or find the target. Tracks five story milestones, a nine-sector survey and a five-walker objective. The latest 80 entries capture objectives, radio messages, discoveries and clues. Pins override mission guidance while tracked.

Verified [map](../Builds/Reports/Interface/Survey.png), [journal](../Builds/Reports/Interface/Journal.png), [pin](../Builds/Reports/Interface/AndroidPin.png) and the same northwest bearing after reload. Tests check stage advancement, pin data and journal persistence. Directions give straight-line bearings. There is no obstacle-aware route planner, quest abandonment system or branching quest editor. Location names and some narrative text remain in English.

### 6 · Weapon controls

Added Loadout.cs and FieldControls.cs. Updated Combat.cs, Threats.cs, Objects.cs, GameBootstrapper.cs, WorldView.cs, ResidentView.cs, Soundscape.cs and SurvivorInput.cs. Tap X to swap or hold, point and release. Other shortcut choices are T, G and Z. Scroll cycles, 1 draws equipped melee, 2 draws the pistol and 3 returns to the bat if the pack can accept the current weapon. The switch commits at 0.17 seconds of a 0.34 second transition. Reload spends ammo at the end of 0.82 seconds. Switching cancels it. The pistol, bat and individual carried tools retain separate wear.

Added [FieldTests.cs](../Assets/Tests/EditMode/FieldTests.cs) and changed [Runner.cs](../Tests/Runner.cs) and [Run.command](../Tests/Run.command). Tested interruption, ammo conservation, completion, weapon wear, temporary saves and the active slot. The Mac keyboard check drew the sidearm and reloaded from 2 to 6 rounds. Android fire changed 6 to 5 and pistol condition to 99%. [Desktop selection](../Builds/Reports/Interface/Wheel.png) and [touch selection](../Builds/Reports/Interface/AndroidWheel.png) use the existing weapon inventory. The wheel groups duplicate weapon types. Select a specific copy in the pack. The pistol remains the only firearm.

### 7 · Touch

Updated SurvivorInput.cs, FieldControls.cs, FieldUI.cs and FieldMenu.cs. Movement, aim and wheel use independent touch IDs. Touch layout includes handedness, stick size and position, dead zone, sensitivity, button size, group offset, opacity and reset. The stick is fixed and individual buttons cannot be rearranged separately.

Exercised a landscape Pixel 5 ARM64 emulator with host graphics. Tested movement, direct actions, tap switch, hold and slide, fire, pickup, split, map, settings and saves. The initial left-handed layout overlapped Use with the minimap. The [corrected layout](../Builds/Reports/Interface/FinalFridge.png) keeps Use on the left and navigation on the right. The [iPhone simulator](../Builds/Reports/Interface/iOS.png) check covers install, launch and the title safe area. Simultaneous three-finger combat and physical device performance remain unverified.

### 8 · Regression and release

Added FieldSmoke.cs and updated README.md. The Mac command-line check uses a temporary run with saving disabled. The script sends keyboard events, takes screenshots and exits. Normal startup bypasses it. The check records state for review and does not compare pixels automatically.

See the [simulation log](../Builds/Reports/Interface/Core.txt), [Edit Mode results](../Builds/EditMode.xml), [Play Mode results](../Builds/PlayMode.xml), [Mac player log](../Builds/InterfacePlayer.log) and [Android memory sample](../Builds/Reports/Interface/AndroidMemory.txt). The core test reached 202 of 202 doorsteps and 5,216 of 5,216 interaction approaches. It completed supply runs at simulated 30, 60 and 120 Hz. Android reported 254,593 KB total PSS in one paused emulator sample. These are whole-game checks. No sustained phone frame-rate or leak soak test was run.

The final Unity run passed 16 Edit Mode and 6 Play Mode tests. The county test simulated 600 frames with 56 infected in 5.419 ms. The streamed scene reported 456 active renderers, with 60 batch Play Mode frames in 997.88 ms. Batch timing includes pacing. Neither figure estimates phone FPS. The Mac signature passed deep, strict verification. The Mac log recorded all eleven checkpoints in sequence.

### Reproduce

From the repository root, run `./Tests/Run.command`, then `./Tests/Unity.command`. Close Unity before invoking a batch build. Build with `./BuildMac.command`, `./BuildAndroid.command` or `./BuildIOS.command simulator`. The Xcode build product is under Builds/Derived/Build/Products/Debug-iphonesimulator. A copy is provided under Builds/iOSSimulatorPlayer. The APK is an ARM64 development test package. iOS requires a separate signed device build for hardware.

To repeat the Mac keyboard walkthrough, run the following command. The player logs its capture directory.

```sh
open -n "Builds/After the Fall.app" --args -fieldSmoke -logFile "$PWD/Builds/InterfacePlayer.log"
```

### Final language check

Reinstalled the APK over the test run. Both the language setting and mirrored touch layout survived. Confirmed the [item description](../Builds/Reports/Interface/LocalizedPack.png), [first objective and entry](../Builds/Reports/Interface/LocalizedJournal.png), [touch instructions](../Builds/Reports/Interface/LocalizedControls.png), [map](../Builds/Reports/Interface/LocalizedMap.png), [pan and zoom](../Builds/Reports/Interface/LocalizedPan.png) and [left-handed pistol draw](../Builds/Reports/Interface/LocalizedSwap.png). Earlier captures in this report predate the expanded translation table. English remains the fallback for unmapped strings.
