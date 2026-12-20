# Greywood settlement

## Original implementation plan

Expedition is the saved simulation. Pack holds twelve stacks and the shelter locker. GameBootstrapper owns input, paused field pages and presentation. Objects.Refresh assembles near-field footprints and invalidates the half-metre path grid. Threats.Route shares that scratch grid. Infected currently target only the player. Rooms handles separate stair landings. Survival.Advance advances minutes during movement, work and sleep. SaveSlots restores JSON onto a fresh Expedition. ResidentView samples a human rig but currently reads the player's equipment. CountyMap, FieldUI and FieldKit provide safe-area controls. The existing shelter already has a door, bed, workbench, storage and first-night quest. There are no persistent human NPCs, crops, untreated water or placement rules.

1. Claim the existing Greywood shelter after inspecting it. Use surveyed rear-yard bays, with access aisles and a protected path around the house. Charge the locker or carried materials. Rebuild collision on placement and removal.
2. Connect containers, untreated water, timed processing, plots and food to Advance. Keep the existing locker authoritative. Avoid reordering inventory IDs in old saves.
3. Add persistent residents, local routing, care, jobs, group commands, actual strikes and injuries. Test the small community before expanding. Use coarse intervals during sleep and outside the loaded area. Avoid using the player's local collision grid for distant AI.
4. Connect attacks, repairs and consequences. Reuse the character rig, model library, sound cues, map and field interface. Verify simulator state, JSON round trips, mobile input, and the Mac player.

Risks include blocked door approaches, actor state leaking from the player rig, offscreen work advancing twice, free resources from repeated interactions and stale saved references. Existing single-player runs should remain playable without joining the settlement loop.

## Playable scope

Use **Camp** or **N**. The [starting route](../README.md#start-a-settlement) describes the shortest path to a garden, boiled water and a farmer. Management pauses real-time movement. Work, upgrades, well use and sleep advance the in-game clock. Automatic jobs resume on returning to play. Waiting on a panel by itself does not complete a batch.

Greywood supports four additional outposts, four named people across the network, two initial beds per property and up to two companions. Roles cover Rest, Farmer, Builder, Guard, Water, Cook, Medic, Mechanic and Scavenger. Storage, beds, garden, rain collection, stove, palisade, filter, workshop, medical care, well, generator, pump and radio are the thirteen facility types. Each can reach level three. Generic upgrades increase durability, with additional bonuses on selected structures. Only the radio reveals exact undiscovered rescue positions. Each recruit can carry a bat or a pistol. Issuing a round unlocks their sidearm.

### Settlements and free placement

Open **N → Settlements** to inspect supplies, risk and capacity, select a property or center the map on it. Greywood must be claimed first. Outposts require an intact closed entrance and a clear ground floor. The clinic is reserved for the story. Bring companions to the new property and choose **Settle at** to transfer them. They start at rest. Recruitment reserves a bed at the selected property.

Each property can host 18 installations. Place their centers within 12 metres of the property center on each axis. Drag or click in the preview to move, release to recenter and use **R** to rotate. Construction checks road clearance, walls, entrances, stock, local obstacles, nearby characters, walking gaps and a route from the entrance. The original numbered locations still load in older saves. Finished buildings stay in place. Cancel unfinished work to recover some materials.

The pack, seed counter and jug travel with the player. Each locker, clean and untreated tank, generator, raid timer and production queue belongs to its property. Workers draw from local supplies. Meal freshness still uses the shared clock. Work at a distance advances in five-minute intervals. A blocked entrance can delay a local worker. Worker poses use the existing rig with hand targets for planting, stirring, handling water, medical work and sorting scrap.

[Settlement list](../Builds/Reports/Settlement/Settlements.png) · [Building preview](../Builds/Reports/Settlement/FreeBuild.png) · [Construction](../Builds/Reports/Settlement/Builder.png)

### Original milestones and changes

Paths below refer to [runtime scripts](../Assets/_Project/Scripts). Source, checks and captures are in the workspace. The screenshots are from test runs. The desktop walkthrough sets up supplies, time and workers for reproducible images.

| Stage | New and changed files | Gameplay and verification | Limits |
|---|---|---|---|
| 0 | Added this document | Inspected input, save records, storage, routing, AI, floor transitions, combat, art and UI | No general settlement or human job layer existed |
| 1 | Added Settlement.cs. Updated Objects.cs, FieldKit.cs | Inspection, claim, 18 surveyed bays, rotated footprints, costs, upgrades, cancellation salvage, locker access and the existing bed. Tested duplicate placements, material debit and construction. [House](../Builds/Reports/Settlement/House.png) and [preview](../Builds/Reports/Settlement/Blueprint.png) | Rear yard only. No free placement, moving the base or general demolition |
| 2 | Settlement.cs, Survival.cs and CampClock.cs | South standpipe, 4 L jug, unsafe drinking, storage, rain, well, fuel-driven pump, filters and boiling. Verified delayed boiling, raw storage, filtering, wear, rain and drinking | One reusable jug outside ordinary bag slots. No rivers, lakes or split container inventory |
| 3 | Settlement.cs and CampView.cs | Eight crops with moisture, soil, compost, rain, yield, neglect, irrigation and harvested supplies. Tested dry and wet growth, watering and auto harvest. [Crop detail](../Builds/Reports/Settlement/Crops.png) | Common seed packets, shared food inventory, herb output and a shared meal expiry. Plant art reuses existing vegetation |
| 4 | Added Residents.cs. Updated Expedition.cs | Four encounters request water, food, a bandage or clearing nearby threats. Tested aid, escort and arrival, with no automatic recruitment on discovery | Fixed outdoor encounters and short dialogue branches. No relationship history or procedural rescue missions |
| 5 | Added CampClock.cs. Updated ResidentView.cs and ArtLibrary.cs | Workers navigate to jobs, use the rig, consume supplies and act at the destination. Verified builder arrival, watering, harvesting, guard attack and collector movement. [Roster](../Builds/Reports/Settlement/Residents.png) and [yard](../Builds/Reports/Settlement/Yard.png) | Scavenging uses a finite local salvage point. Models share one rig, clothing variations and work gestures. No unique profession-specific motion capture |
| 6 | Residents.cs, Threats.cs and Rooms.cs | Commands, formation, nearby stair transfer, bat, ammunition, reload, injuries and return. Tested closed and open door, hold, follow, strike, reload and return. [Orders](../Builds/Reports/Settlement/Group.png) | Move targets four metres ahead. Followers must be near the stairs. A closed door or separated floor can strand a returning ally |
| 7 | CampClock.cs, Survival.cs, Settlement.cs and Objects.cs | Five-minute production and needs, morale, capacity, storage, unloaded work. Tested resource use and save/load including partially grown crops, damage, duty and expedition state | Time advances in game, with no real-world catch-up after quitting. Distant work is resolved without simulating every step |
| 8 | CampClock.cs and Threats.cs | Noise pressure, warning, attracted walkers, door damage, guard combat, offscreen loss and repairs. Tested guard interception, fence damage and away resolution | Palisades absorb raid pressure before spawning remaining enemies. No free-form fortification network, tower or traps |
| 9 | Added CampPanel.cs and CampView.cs. Updated GameBootstrapper.cs, FieldControls.cs, FieldUI.cs, CountyMap.cs, WorldView.cs, FieldSmoke.cs and README.md | Integrated tabs, preview, party strip, markers, portraits and sounds. Mac walkthrough cycled all 13 previews and recorded a worker watering soil from 10 to 74.7. [Player log](../Builds/CampPlayer.log) | Settlement-specific copy is primarily English. Physical-device checks and sustained frame pacing remain unverified |

### Tests and performance

The [core run](../Builds/Reports/Settlement/Core.txt) covers the settlement simulation, supply runs at 30, 60 and 120 simulated Hz and 5,216 interaction approaches. [OutpostCoverage](../Tests/OutpostCoverage.cs) claimed each of 202 eligible properties in isolation and found a location for a garden with a walking route from the entrance at each. It also verified the outpost cap and rejection of duplicate property IDs.

[Unity EditMode](../Builds/EditMode.xml) passed 20 tests, including a round trip through the save system for a rotated garden, a transferred farmer, separate supplies and a breached outpost. [Unity PlayMode](../Builds/PlayMode.xml) passed six tests. The [four-person benchmark](../Tests/CommunityBenchmark.cs) ran 3,600 simulation frames with thirteen facilities in 84 ms and twelve unloaded hours in 0.46 ms. Rendering is excluded from those timings.

### Device and standalone checks

The Mac app passed strict deep code signature verification. The standalone keyboard walkthrough and visual checks ran on Apple silicon. The [daylight yard](../Builds/Reports/Settlement/Yard.png) shows the farmer at work. The runtime log recorded moisture increasing from 10 to 74.67 and all 13 blueprint previews. No exception appeared in the final walkthrough. The Unity player logged thread-finalization warnings on shutdown.

During the earlier single-settlement release, on a disposable Pixel 5 emulator, started with an empty slot and used touch to [inspect](../Builds/Reports/Settlement/Inspect.png), [claim](../Builds/Reports/Settlement/Claim.png), [rotate a preview](../Builds/Reports/Settlement/AndroidPlan.png), [check insufficient materials](../Builds/Reports/Settlement/Denied.png) and [reload ownership](../Builds/Reports/Settlement/Reloaded.png). Walked to the crossing and offered Marcus food. He [declined during combat](../Builds/Reports/Settlement/Escorting.png) and [accepted after combat](../Builds/Reports/Settlement/Escort2.png). He [joined at the house](../Builds/Reports/Settlement/Arrived.png). Assigned [Guard](../Builds/Reports/Settlement/Guard.png), invited him to [follow](../Builds/Reports/Settlement/Team.png), saved, continued and checked his [restored HUD](../Builds/Reports/Settlement/ReloadedTeam.png). The test save retained ownership, membership, guard duty and the active Follow command.

An escort can join from the road while the player is still outside the management area. If the UI reports “Worker unavailable” or “Rest, feed or equip before departure” near the entrance, take a step inside and try again. Those messages do not distinguish range from other eligibility failures. The iPhone 17 Pro [simulator check](../Builds/Reports/Settlement/iOS.png) covers installation and startup only. No physical phone or signed iOS device build was tested.
