# After the Fall · Greywood County
19 December 2026 · Unity 6000.3.31f1 · Apple silicon

**Status — playable milestone, partial acceptance.** The county, a household search loop, an illustrated pack, persistent changes and timed combat run in the existing game. The later [Night Watch record](NightWatch.md) covers the 480 × 480 m county and supersedes the original single-storey design. Interiors share designs and several motions use procedural poses. See sections 9–12 for measured results and outstanding checks. Here, implemented means connected to gameplay, tested identifies an exercise, and verified describes the observed outcome. Placeholder denotes a temporary stand-in.

## 1. Audit findings

The [pre-implementation audit and sequence](ImmersionPlan.md) identified a 50 × 46 m play area, fixed navigation and save bounds, downtown cache cursors, a map that revealed destinations, and a text-based pack. The original close attack could select another target during its swing. Enemy damage preceded the visible lunge. The existing imported skeletons had matching layouts and usable locomotion. The largest gaps were interactive household art, persistent identities and contact timing.

## 2. Existing systems reused

The project retains the Greywood scene, URP, camera, control scheme, original shelter and clinic route, seven other downtown objectives, first-night progression, weather, audio pool, survival clock, locker, crafting, save slots and four infected rigs. The player can continue the original mission. Legacy item indices are preserved.

## 3. Systems changed

- **World and interaction** — County defines parcels. Fitting implements IInteractable and lists actions according to state. Expedition checks range and actions, updates collisions and stores changes. CountyView handles scene objects, nearby selection, highlighting, doors and cutaways. This keeps the rule set testable without a running renderer.
- **Persistence** — Static IDs combine the parcel ID and its ordered fixture index. Shelter IDs start at 8001. Dynamic drops start at 100000 and advance monotonically. SaveSlots restores changes onto deterministic definitions along with equipment, wear, exploration, pins and enemies. Preserve the ordering of established fixture lists or supply a migration before changing layouts.
- **Inventory and combat** — The original Pack and bootstrapper remain the source of inventory and input state. FieldKit draws slots and contextual actions. ItemCatalog links individual art to item IDs. Combat and Threats own timing, damage and shove rules. ResidentView poses the rigs. These responsibilities extend existing classes to avoid competing input loops and duplicate state.

## 4. Implemented gameplay

- Walk up to a fixture and press **E**. Cycle overlapping objects with **Q**. Open, search and take are distinct steps. Ordinary searches take 1.32 seconds, wardrobes 2.25 seconds. Searching plants the survivor and produces noise. Damage or losing range interrupts it. Contents appear on supported opened, searched containers. Take transfers one unit at a time.
- Operate doors, windows, curtains, drawers, switches and lights. Lock, break, repair or board supported entries. Cook a meal, draw water, wash when the pump works, refuel generators, repair gear, craft a spear, rest or secure an outer house for sleep. Move or dismantle selected furniture. Clear the lunch tin before removing its table.
- A search can shake a fixture, trip the breaker and generate a local crash. The event checks combat, the scare setting, a per-object flag and the shared cooldown. Spatial audio uses the existing obstruction and noise systems. Notes and household scenes provide clues.
- The pack displays quantity, weight, condition, stack limit, item notes and meal freshness. Drag or select two slots, split stacks, transfer to the home locker, equip, drop and pick up items. A trail pack changes the worn silhouette and raises 24 kg capacity to 36 kg. A belt adds 4 kg. A helmet and held weapons appear on the rig. The sidearm is fixed.
- **M** opens the discovery map with pan, zoom, centering and editable pins. Visited outer sites reflect barricade security. Discovery is by district and site proximity.

## 5. New assets imported

Created 56 project-owned FBX models in Blender, including 26 pickups and 30 household or building parts. Examples include a two-piece refrigerator, drawer, cabinet fronts, stove, wardrobe, sink, shower, toilet, washer, curtains, breaker panel, roof, books, food, tools and wearable gear. The project now has 112 FBX files in the art model folder. Each of the 26 items has a transparent 192 × 192 Cycles render. The catalog uses pre-rendered images. [Reproduction instructions](../Tools/Art/README.md) cover the scripts and Unity catalog bake. Prior third-party art retains its [credits](VisualSources.md).

## 6. Missing assets and placeholders

The new household kit uses simplified geometry with shared materials. Some represented objects reuse a mesh, including screens and storage furniture. Several containers use a lift or tilt to signal an open state. Most clothes affect statistics only. Dedicated fitted garments, multiple distinct pack meshes, motion-captured interaction sets, individual civic landmarks and voiced broadcasts are missing. The broadcast uses text and synthesized interference.

## 7. Animation and combat

Distance-driven locomotion, arm IK and joint overlays run on the existing compatible skeletons. No new retargeted motion library was imported. A melee swing holds its attack direction and checks the cone, reach and obstruction at contact, about 47.5% through the pose. Damage can interrupt the windup. Waiting until contact allows a target to move out of range.

| Weapon | Reach | Windup | Attack interval |
|---|---:|---:|---:|
| Bat | 2.00 m | 180 ms | 530 ms |
| Knife | 1.15 m | 115 ms | 340 ms |
| Hammer | 1.34 m | 165 ms | 520 ms |
| Axe | 1.87 m | 285 ms | 820 ms |
| Spear | 2.47 m | 207 ms | 620 ms |

Enemies telegraph contact, then check facing, range and occlusion. A missed bite does no damage. **V** pushes and **Space** escapes grabs. Aim height and lateral offset approximate firearm hit zones. Head, arm, torso and leg impacts affect different joints. Leg hits slow movement. Shove displacement checks obstacles in steps. Knockback, recoil, searches, grabs and falls use procedural poses. Full ragdolls, precise weapon mesh sweeps, foot locking, paired grapples and per-object contact targets are not implemented.

## 8. World expansion

The project grew from a 50 × 46 m prototype to a 400 × 400 m county, then to the current 480 × 480 m map. Nine sectors include downtown Greywood, Briar farms, Civic square, Red cordon, Ash terraces, Market row, Sawtooth works, Willow park and Mercy heights. There are now 203 parcels plus the shelter, 26 upper floors and 5,216 fitting IDs outside the starter shelter. See [Night Watch](NightWatch.md) for how the camera, sound and occupancy work.

## 9. Measured performance

A batch run measured 600 simulation steps in 5.23 ms at the last parcel with 56 infected in the simulation. A streamed scene had 456 active renderers and 60 paced Play Mode frames took 998 ms. Neither exercise establishes sustained player frame rate. See [results](../Builds/Reports/PlayMode.xml).

## 10. Tests and evidence

The [simulation suite](../Builds/Reports/Core.txt) covered all 202 exterior doors, 5,216 approaches and 4,040 visits. The [Edit Mode tests](../Builds/Reports/EditMode.xml) cover compatibility, a moved chair, broken window, changed stock, hammer wear and single pickup after save/load. Combat checks include missed bites, one contact, a grab escape and melee direction. Play Mode exercises weapon clearance at corners and poses. An earlier standalone Mac playthrough verified drag-and-drop, adding a map pin and looting one can after a timed search. The bandage stack also moved on the Android emulator in that build. Those earlier manual checks predate the latest map and are distinct from the current [platform checks](NightWatch.md).

## 11. Known issues

Meal freshness uses one clock per expedition. Swept equipment and door leaves can intersect a character in crowded spaces. Placed objects use approximate offsets. Some inhabited spaces reuse furniture and notes. The town and starting shelter retain special interactions for the original mission.

## 12. Remaining tasks

Add fitted clothing and interaction clips, individual food expiry, more prop-specific grip points, more distinctive landmark art, and sustained tests on physical mobile hardware. Continue the room, lighting and occupancy checks in the [current report](NightWatch.md).
