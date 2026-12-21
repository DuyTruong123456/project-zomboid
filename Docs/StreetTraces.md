# Street-edge apocalypse traces

Roadside detail is sparse and intentionally non-interactive, especially around
Ash Terraces: flattened old litter, weathered rubber scuffs, and torn faded
evacuation paper/tape. It adds no inventory, obstacle, mission arrow, lighting
or save state. Every generated cluster is shallow and contains one compact
batched mesh with three reused matte finishes. Its authored identity is based
on road orientation, lane index, actual nine-metre tile and side.

The pure planner uses the correct county road arrays, a 3.17m pavement shoulder
center and a maximum .35m cross/.91m along envelope. It rejects intersections,
all building footprints and approaches, parking, institutional courtyards,
landmark aprons and the Reedwater scenic rectangle. The live streamer refreshes
only at the existing road movement threshold (>4m) or when quality changes;
it reuses a plan, retire list, wanted set and active dictionary. All obsolete
roots are made inactive before replacements are created. High cap 16,
economy cap 8; switching quality rebuilds only that bounded cohort. New
game/load and renderer destruction clean all roots and their owned mesh assets.

## Pure domain verification

In the isolated draft, the bundled Mono C# compiler compiled and executed the
actual domain model and the pure planner, without starting Unity:
- 9/9 representative centers had traces; all three narrative kinds occurred.
- 2,090 candidate IDs across real road tiles were unique.
- Real intersection, 36 building and five forest candidate exclusions confirmed.
- 5,476 county grid sample centers (x/z -220 through 218, step six) stayed under
  the 16/8 cap. The maximum full cohort was 11 at (-100,218), where economy
  trims to eight nearest IDs.
- Two pending Unity EditMode tests cover stable repeat/revisit identity,
  active count, shoulder, crossing, building, forest and cap constraints.
- Actual Unity rendering and separate standalone scenario are still pending.

## Native standalone screenshot / smoke recipe

At high quality, move the player and camera to (-60,0), level 0, at 11:00,
and call the normal Present/RenderWorld entry point. The streamed dictionary
should include IDs:
- 104057 rubber scuffs (-56.83,7.74), east sidewalk.
- 104056 evacuation remnants (-63.17,8.07), west sidewalk.
- 104051 flattened litter (-56.83,-17.51), east sidewalk.
- 104050 flattened litter (-63.17,-19.34), west sidewalk.

For visual inspection, capture a frame near (-60,7.5) for both opposite
shoulders and near (-60,-18) for litter; alternate bright day and dusk. Assert
each selected root has a MeshFilter/MeshRenderer and no Collider. Its local
mesh bounds must lie within +/-0.35 x and +/-0.91 z. Verify the actual player
can walk down the road and shoulders as before and no new interaction choices
are created by the purely visual roots.

Center at (-100,218) at high quality and Present: 11 roots. Toggle economy
without moving and Present: eight nearest stable IDs; toggle back: 11.
Teleport to a separate road center >40m away, Present, assert the old roots
are disabled and eventually destroyed. Return/Presents restore the original
ID set without duplicates or stale mesh references. Verify new game/load cleanup
and all pre-existing road/driving/forest/stair scenarios. No real-world save or
fixture data changes should occur.
