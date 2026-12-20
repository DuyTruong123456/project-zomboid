# Performance report — 2026-12-20

Machine: owner's Apple Silicon Mac; pure core model checks, not measured render FPS or memory budgets.

- 24 infected, burning wreck, 180 model steps: 55.77 ms total.
- Four residents, 13 facilities, no infected, 3,600 model frames: 210.82 ms total.
- Twelve simulated away hours: 0.56 ms.
- 4,320 doorstep visits with open/close: 465.39 ms. 216/216 outer doorsteps, 5,602/5,602 interior approaches.
- Source: 2026-12-20 stair core regression. These times are workload-specific and not a platform FPS claim.

Next: measure local active infected counts, pathfinding costs, chunk swaps, memory and frame time at busiest locations, before adding offscreen population simulation. Baseline on Mac and physical mobile devices when available.

## Stair AI — blocked-route benchmark

Eight queued infected behind a closed school-classroom route, 300 simulation steps:
- Initial implementation: 726.21 ms (repeated failures replanned every frame).
- Final cooldown-backed exact swept checks: 60.30 ms, all eight still legitimately queued. Approximately 12× faster in this isolated model workload; not a rendered FPS measurement.

Logs: Builds/Reports/StairAgents/ModelPerformance.txt. In the new implementation a failed path attempts again after 0.45 seconds rather than every frame; viable routes replan at most every 0.30 seconds or at the next reached waypoint.

## Regional migration — eight-hour model benchmark

Eight existing outdoor infected across neighbouring districts, five gunshots in Greywood, simulated 480 game minutes: **5.70 ms total** on the Mac core model. Six actors reached Greywood, eight actors remained total; pressure decayed to 12.3. Workload-specific measurement, not rendered FPS. Routes are capped at six active, planning at one bounded pass per 20-game-minute pulse and offscreen movement at four-game-minute intervals; path checks share obstacle geometry during large clock skips. Raw result: Builds/Reports/RegionalMigration/ModelPerformance.txt.

Wilderness rescue regression: full core checks continue to pass, including 216/216 doorsteps, 5,602/5,602 interior interactions, and 4,320 doorstep visits in 487.11 ms (isolated core workload; not rendering FPS).

Municipal infrastructure core benchmark: one secured/staffed generator, source+receiver, 360 simulated powered minutes; **5.97 ms**, 18 L municipal raw delivered, generator 0 min remaining, district noise 23.2. Rain added separate collector supply; municipal ledger excludes it. Not a rendered FPS measurement. Source Builds/Reports/WaterGrid/ModelPerformance.txt.

Physical passenger core regression: 216/216 exterior doors, 5,602/5,602 interior interactions, 4,320 open/close visits and 30/60/120 simulated FPS supply routes. Two-passenger model completes separate boarding, real driving and distinct exits; approach route searches are bounded to six candidate nodes. 105 EditMode + 7 PlayMode; 42 standalone scenarios. Logs: Builds/Reports/Passengers.

Resident trauma: four additional EditMode scenarios, all 109 EditMode + 7 PlayMode and 43 standalone scenarios passed. Core 216/216 outer doorsteps, 5,602/5,602 object approaches, and 30/60/120 simulated FPS supply routes remain passing. Medical checks iterate the fixed ten-resident roster and only integrate time for active injuries. Reports: Builds/Reports/ResidentTrauma.

Mercy clinic core and 113 EditMode + 7 PlayMode tests passed, with 44/44 unique standalone scenarios verified. Trail-guide J input failed once in a concurrent test run; isolated retry passed (first failure preserved). The clinic uses the existing finite settlement/actor roster, only evaluates powered progress while a real batch is pending, and stages inventory on completion. Logs: Builds/Reports/MercyClinic.

Weather-reactive pond: 116 EditMode + 7 PlayMode tests and all 45 Mac standalone scenarios passed including the previously intermittent journal-key scenario. Pond level is integrated once per calendar weather interval, not by spawning geometry; shoreline mesh transforms and UI change from the shared scalar. Core doorsteps/interactions and 30/60/120 simulation checks all passed. Reports: Builds/Reports/PondHydrology.

Passage siege: six focused additional EditMode tests, 122 EditMode + 7 PlayMode and 46/46 standalone Mac scenarios passed. Checks are bounded to nearby local actors with active pursuit and actual nearby objects; geometry is refreshed only when a barrier yields. Core county traversal/interactions remain fully passing. Reports: Builds/Reports/PassageSiege.

Combined forest wildlife and logistics: 131 EditMode + 7 PlayMode tests, complete core and 48/48 unique standalone cases verified. Initial wildlife fixture was inside the cabin and could not see the animals; outdoor sightline fixture corrected and standalone passed. The courier first-key smoke missed N once and passed isolated retry; logs are retained. Wildlife simulation processes three finite animals and courier planning is bounded, executed only on dispatch. Reports: Builds/Reports/CourierWildlife.

Wildlife/courier polish: rejoin regression reproduced and fixed; 131 EditMode + 7 PlayMode and 48 unique standalone Mac scenarios verified. The staircase initial-input smoke failed once then passed isolated retry, preserved; all remaining scenarios passed. Bounded rejoin probes execute only when a courier's normal swept step is obstructed. Reports: Builds/Reports/WildlifeCourierPolish.

Guard/physical raid regression: 137 EditMode + 7 PlayMode and all 50 standalone scenarios passed. Guard checks run once per five simulated minutes at active settlements with actual eligible guards; actual wave planning evaluates at most seven nearby candidates and four committed routes. Core 216 doors/5,602 interactions and 30/60/120 supply checks remain passing. Reports: Builds/Reports/GuardPhysicalRaids.

Reserve/recovery: 143 EditMode + 7 PlayMode tests, full core checks and 52/52 unique standalone scenarios passed. Initial wildlife and regional-map input misses passed isolated retries; merchant failed twice on interaction and then passed in both prior and candidate builds. Failure and comparison logs retained in Builds/Reports/ReserveRecovery. Reserve placement is bounded by district density, candidate probes and the finite population cap; recovery reads existing settlement/service state.
