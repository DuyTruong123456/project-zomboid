# Technical debt and risks

- The collision model remains planar per floor. StairAgents.cs now provides physical paired-floor pursuit and companion following with door-aware local pathfinding, spacing, occupancy checks and save/resume. General multi-link building-to-building navigation, stair combat beyond close infected bites, opposing-direction traffic, autonomous long-distance return and offscreen continuation while driving remain future work. Existing assisted context transfer retained for accessibility.
- Some small legacy lots have steep geometry; replace them with authored switchbacks or appropriately proportioned flights when building interiors are redesigned. Validate upstairs cutaways, route occupancy, walls and lighting as a unit.
- Object/fixture keys and inventory IDs are save compatibility constraints; migration and interrupted mid-transition save tests required for future schema changes.
- The offscreen AI simulation is bounded and simplified; migration, settlement economy, ecological interaction and district-wide persistence need explicit population/CPU budgets.
- Shared modular art, low-detail cutaways, animation contact and constrained crowds require play testing. No physical mobile hardware sign-off. See also [known historical issues](KnownIssues.md), [expansion](Expansion.md), [architecture](Architecture.md).

- Regional migration currently reuses already materialized baseline outdoor infected only, with up to six active routes. Unexplored districts retain existing first-visit population seeding; no phantom reserves, arbitrary respawn or authored indoor migration. Future: distant population budgets, reinfestation from finite reserves, larger groups and linked events. Offscreen movement pauses at the active-range boundary until local AI takes over.

- Survivor roster now has ten append-only IDs. Nora is an individually authored rescue with a timed wound but uses the modular civilian skeleton and existing escort/settlement systems. More unique stories, appearance, relationships and independent world schedules remain future milestones.

- Municipal grid is the first tangible regional recovery system, limited to Greywood Pump house and four physically nearby claimed settlements (34 m). No abstract continent-wide pipe access or clean-water duplication. Broader power-grid repairs, supply routes, faction relationships and cross-district utilities remain future milestones.

- Rowan trust is the first persistent personal relationship, not a generalized faction/territory simulator. The relief contract is deliberately finite. Future relationships should reuse actual resource and consequence state, with other survivor contacts/factions and travel routes.

- Passenger rides presently hide models inside opaque vehicle bodies, rather than rendering detailed interiors, doors or seat rigs. The per-seat state and actual external approach/exit are real. Large escort groups are deliberately refused if seats are insufficient; parked exit hazards may delay disembarkation. Future: interior cameras, specialized animations and larger rescue transport.

- Civilian trauma is a fictional scalar severity/bleeding model, not an anatomical or medical simulator. Generalized wound regions, medical diagnosis, persistent local scars and bespoke patient/medic animation rigs remain planned; offscreen triage uses bounded settlement-level simulation.

- Mercy restoration is a local functional recovery objective, not a world-scale hospital network. Clinic staffing is limited to recruited medics and outdoor aid stations; the secured upstairs pharmacy is a prerequisite rather than a fully simulated inpatient ward. Broader institutional recovery and physical supply distribution remain future work.

- Pond hydrology currently changes the shallow fringe only; deep collision is intentionally fixed, and there are no flood-current physics, changing foundations or fully simulated offscreen aquatic migrations. The wider weather and seasonal ecosystem remain future features.

- Structural siege applies to reachable ordinary doors/windows, not reinforced quest gates or the bespoke shelter raid system. Detailed per-material crack geometry, debris physics and generalizing existing scripted raid behavior remain future polish.

- Woodland deer use finite, persistent local herd behavior; full offscreen wildlife migration, breeding, hunting seasons and per-stack raw-meat spoilage are future work. Carcass freshness is real and one-time. Dedicated articulated forest deer rigs are in the next polish candidate.
- Couriers use bounded physical local movement and coarse swept offscreen route movement, rather than full offscreen combat AI. Routes currently capped to 125 m endpoint distance; local route deviation/rejoining, rendered parcels and detailed map routes are being hardened in the subsequent polish candidate.

- Physical dynamic raids currently draw from already materialized outdoor baseline actors, capped at four. Unvisited reserves are the next expansion. Offscreen attack resolution is intentionally bounded (actual actors, health, fence/gate damage, finite losses), not full animation. Non-scare historical scripted defense and legacy active countdowns remain compatible.

- The first finite unvisited reserve and recovery goals are verified, but reserve placement is bounded to adjacent sectors and safe road placements. Recovery remains a service/security progression layer, not yet independent faction simulation or fully branching endings. Some standalone input fixtures intermittently miss the first key press; preserved logs show wildlife, regional map and merchant fixtures passing after isolated/comparative retry.
