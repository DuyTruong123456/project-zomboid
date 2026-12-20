# Greywood location expansion

The expansion extends the existing Unity world one playable location at a time. The stage gate is an accessible interior, a location-specific interaction and encounter, meaningful loot or a rescue, save compatibility, and a verified Mac build. Keep existing fixture IDs and natural exploration routes intact.

## Stage 1: Police station

**E −14, N −78, Civic square.** Use the existing front entrance, read the dispatch incident log, and take the stairs from reception. Restore the upstairs detention breaker, then inspect detention control. Holding and evidence release separately. Bring a bandage for Leah in holding; keep the stairs and front door open on the way out. The evidence cage holds protective equipment, ammunition and a portable radio. The armored officer is slower than a normal infected, shrugs off some torso and arm damage, and shoves at close range.

The dispatch station marks the last call from the fire crew at **E 16, N −14**. The marker persists and does not duplicate every time you use the radio. Radio transmissions and gate releases make noise; you can return for evidence or broadcast after a rescue. Four- and seven-resident saves gain Leah without resetting existing residents or replacing saved fixture state.

The playable stage covers reception, detention, dispatch, evidence and armory. It does not yet include underground parking, rooftop antenna access, driveable police vehicles or a separate entrapment sequence.

### Verification

* [Core run](../Builds/Reports/Police/Core.txt): continuous escort from the station to the safehouse, with and without active authored infected; armor and shove behavior; county fixture reachability. Scripted combat is not a manual difficulty playtest.
* [Edit Mode](../Builds/Reports/Police/EditMode.xml): independent gate state, power and authorization, non-duplicating broadcast, and legacy save migration. [Play Mode](../Builds/Reports/Police/PlayMode.xml): existing presentation regressions.
* [Standalone Mac smoke](../Builds/Reports/Police/MacSmoke.log): [exterior](../Builds/Reports/Police/PoliceExterior.png), [dispatch](../Builds/Reports/Police/PoliceDispatch.png) and [armored officer](../Builds/Reports/Police/PoliceOfficer.png).

## Stage 2: Fire station

**E 16, N −14, Southbank.** Read the fire crew dispatch log to discover the active garage fire. Restore the station breaker and charge the water main to suppress the fire and enable the tower release. Use the training stairs, open the dormitory, and offer Mateo water before escorting him out. The apparatus bay shutter is a separate exit. The tower equipment lockers contain first aid, tools and protective clothing.

The burned firefighter uses a distinctive helmet, a concealed encounter and reduced vision. The fire engine is just outside the bay. Once the main is charged, service its engine nearby with a hammer and two scrap, then you can board and drive it. Existing station scrap, base workshop rules and old vehicles are preserved. Older saves receive the new tower survivor, garage fire record and engine once.

* [Simulation results](../Builds/Reports/FireStation/Core.txt) cover the full rescue under active infected, path access, and baseline counties.
* [Edit Mode](../Builds/Reports/FireStation/EditMode.xml) covers legacy migration, suppression, repair, actual driving and reload. [Play Mode](../Builds/Reports/FireStation/PlayMode.xml) covers existing presentation regressions.
* [Standalone Mac smoke](../Builds/Reports/FireStation/MacSmoke.log) covers exterior, suppression, tower, firefighter and engine boarding.

The stage includes the workshop, garage hazard and training tower. It does not include a separate underground maintenance network.

## Stage 3: Regent Cinema

**E −30, N 40.** Read the showtime register at concessions. Take the stairs, restore booth power, and start the projector. Return downstairs to release the auditorium shutter. The screen lights up, the speakers draw infected, and the seated viewer can wake when approached. Find supplies by the screen and in the projection room.

## Stage 4: Willow Cemetery

**E −34, N −23.** Read the maintenance register. Descend from the mausoleum into the actual below-ground crypt, open the memorial vault, and read the restoration report. The grave crawler, mourner, crypt keeper and swarmed corpse have separate authored positions. Collect the memorial cache and return up the stairs.

## Stage 5: Greywood Airfield

**Terminal E 184, N 43; grounded aircraft E 184, N 68.** Power the terminal and transmit an evacuation call from dispatch. Follow the marked apron location to the aircraft’s boarding door. Read the manifest, release the cockpit, recover the recorder notes and emergency kit, and use the forward emergency exit from inside. The hidden pilot occupies the cockpit.

## Stage 6: Greywood Wildlife Park

**Keeper office E −74, N 130; predator and woodland annex E −95, N 127.** Read the appropriate keeper ledger, power the control console, and choose which gate to open. The feeder intercom distracts wolves that aren’t already hunting. The main park holds wolves and a crocodile; the annex adds a lion, chimpanzee, bear, infected deer and snake, plus a nonhostile deer that flees. The pens have independent releases and secondary exits. Look for veterinary and maintenance supplies.

## Stage 7: Red Cordon research zone

**Checkpoint E 138, N −140; observation post E 137, N −155; bunker E 161, N −154.** Cinder is a fictional game hazard. Watch the exposure meter and leave marked areas to recover. Protective clothing slows exposure while wearing down. Read the checkpoint ledger, restore power in the research annex, and run ventilation before opening the archive. The same ledger grants access to the bunker seal. Recover both records and leave by the same underground stairs. The five research variants are distributed across the checkpoint, archive and bunker.

## Build and verification

* [Full core report](../Builds/Reports/Expansion/Core.txt) covers objective chains, pursuit, placement, loot paths, escort, all fixture approaches, zoo species and fictional exposure.
* [Edit Mode](../Builds/Reports/Expansion/EditMode.xml) verifies cross-location save and reload along with legacy migrations. [Play Mode](../Builds/Reports/Expansion/PlayMode.xml) covers existing movement and world rendering.
* Standalone reports: [remaining locations](../Builds/Reports/Expansion/expansionSmoke.log), [police](../Builds/Reports/Expansion/policeSmoke.log), [fire station](../Builds/Reports/Expansion/fireStationSmoke.log), [original campuses and physics](../Builds/Reports/Expansion/campusSmoke.log). Smoke checks use disposable games and scripted actions, not manual or mobile playthroughs.

These are playable implementations of all seven sites, not full-scale replicas of every room on the original wishlist. The airport has one grounded aircraft rather than a full fleet or operating runway; the zoo uses procedural animal rigs; several requested satellite facilities and additional bespoke animations are not included. Existing progression, fixture IDs, and saves are preserved wherever possible. No ordinary save slot was used in the smoke checks.
