# Greywood immersion plan

## Audit

The single URP scene builds a 50 by 46 metre district at runtime. DistrictView instantiates all nine destinations, Neighborhood defines static footprints, and Threats indexes a fixed half-metre path grid. Expanding the bounds alone would break route indexing. The current map exposes every cache. SaveSlots validates those bounds, a maximum population of 40 and twelve slots. JsonUtility overwrites an initialized Expedition, so additions need explicit legacy defaults and stable IDs.

The shelter door, bed, clinic and seven loot cursors work. They have no reusable household object model. FieldUI draws text buttons and tap moves, with no dropped instances, icons or equipment state. Preserve the first-night route, workbench, locker, chest progression and original item indices.

The resident and four infected import as legacy skeletal clips. Each uses the same compatible joint layout and distance-driven sampling with no root translation. Existing arm IK, weapon clearance, flinch and collapse are usable. The infected apply damage before playing the strike, the player chooses the nearest target again on impact, and no hit zone or persistent weapon wear is recorded. These timing and targeting faults matter more than retargeting. Missing assets include fitted kitchen and bathroom fittings, individual household props, equipment art, dedicated searches, grapples, recovery and regional wound clips.

## Delivery order and gates

1. Define district parcels, stable object keys, local collision and bounded streaming before dressing buildings. Retain the downtown simulation and save format where possible.
2. Build interactive household layouts first. Check open, timed search, interruption, movement, utilities, shelter security and reload on an actual expedition.
3. Render a catalog from physical models. Extend the existing pack for equipment, wear, drag, touch and persistent drops. Check transfers and old saves.
4. Gate combat on attack phases, direction, range and blocked lines, add impact responses and escape. Recheck first night and the existing pose suite.
5. Populate the connected outer districts, discovery map and exploration notes. Exercise unload and return, dense and sparse districts, and pathfinding at county edges.
6. Connect horror cues to objects, visual states and the existing cooldown. Measure active scene cost, run simulation and Unity tests, launch the Mac player and check mobile builds. Report limitations separately from pass results.
