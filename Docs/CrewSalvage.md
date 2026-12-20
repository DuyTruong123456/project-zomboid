# Camp scavenger supply trips

At a claimed Greywood safehouse, recruit a survivor and assign **N → Residents → Scavenger → Confirm duty**. There are seven named supply caches around town. They appear as tan markers on the county map and minimap, and as existing crates in the world.

The worker walks to a cache, searches it, shoulders a larger pack, and physically returns to the safehouse entrance. This costs travel time; only the return deposits its wood, scrap and seeds into the camp. Manual player salvage and all crew share the same one-time cache stock. Two scavengers select separate available caches. Nearby infected interrupt the trip, and walking routes avoid active fires. If a path is blocked the worker tries a different cache; clear the path and confirm the duty again to retry.

The resident roster shows a carried load. If the locker is full, they keep it and wait until there is room. A worker won't join your field group until the load is dropped off. A dead worker's undelivered cargo is marked on the map; stand beside them, open Camp and use Recover cargo. It can only be collected once. The map, carried goods and consumed cache state survive saving and loading.

This version covers the seven supply jobs near the original Greywood base. Outposts don't generate free scavenged resources. If you leave the local simulation area or skip time, the worker waits with the load rather than teleporting. Other established duties still use their existing simulation.

Evidence: `Builds/Reports/CrewSalvage`. The automated route test walks to and from every cache with the default world fires active, and checks shared stock, multiple reservations, unsafe aborts, full storage and one-time corpse recovery.
