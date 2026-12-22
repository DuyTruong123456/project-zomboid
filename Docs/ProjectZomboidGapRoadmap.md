# After the Fall vs. Project Zomboid — gameplay gap roadmap
Research: 22 December 2026 (Vietnam local time). Internal development plan, not an equivalence claim or promise to copy another game's content.

## Benchmark and evidence

- [Project Zomboid — official Steam product page](https://store.steampowered.com/app/108600/Project_Zomboid/). Its released systems cover customizable survival, large-scale infected behavior, physical vehicles, construction/crafting, farming, fishing, trapping, player mood and illness, resource infrastructure decline, seasonal change, challenge starts, multiplayer and mod support. The page **separately labels human NPC encounters and emergent survivor stories as planned**, not current features.
- [The Indie Stone — released Build 42.20 overview](https://projectzomboid.com/blog/news/2026/07/project-zomboid-build-42-20-released/) and [detailed 42.20 features](https://projectzomboid.com/blog/features-overview-build-42-20/). The stable update deepened crafting and workstations, food preservation, animal husbandry and season-dependent crops, terrain/verticality, varied interior states, seeded generation, sandbox settings, inventory, and atmospheric presentation.
- [The Indie Stone — Build 42.23 release](https://projectzomboid.com/blog/news/2026/12/build-42-23-released/) is the current official stable build at the time of this review. It adds two challenge starts, more power/inventory quality-of-life, balance and bug fixes. Do not benchmark against older Build 41 alone.
- AF evidence: exact combined source snapshot after phase20/21, with Fort Ashfall and individual infected characters staged. Read-only cross-check of live checkout; live work has independent ongoing edits, not all promoted. Source files under Assets/_Project/Scripts; prior tested release notes Docs/IMPLEMENTATION_STATUS.md, Docs/FEATURE_ROADMAP.md, Docs/PlayerGuide-Dec21.md. Latest model validates 220 parcels, 36 upper/lower levels, 219/219 exterior approaches and claimable ground properties, 5,643/5,643 reachable fixture approaches. Native candidate verification is separate, not assumed.

## What we already do well, and should retain

The game is not empty or just a prototype of PZ. It already has physical stairs and paired-floor NPC travel, real visual and sound perception with cover and acoustics, eight infected variants with multiple physical appearances, injuries and persistent environmental damage, actual vehicles and passenger seats, finite inventory and storage, outdoor resource harvesting/hunting/fishing, actual crafting/maintenance, outposts and regional utilities, ten persistent recruited survivors with needs/roles/trust/guards/actual supply couriers, multiple original story arcs and event missions, a recovery goal and branching historical reports. Six starting characters and seven bounded skill-point talents complement three practice skills. Vietnamese/English UI and the original Greywood setting are distinct strengths. PZ's declared human-NPC roadmap is not evidence of a current released advantage in this category.

Our primary gap is **systemic long-term replayability and interlocking consequences**, not another one-time story quest or landmark. Build coherent survival systems in staged changes, preserve existing stories, and avoid screen-for-screen reproduction or borrowed names/assets/content.

## Ranked priorities and real code gaps

### 1. Player behavioral state and health realism (high value, low initial scope)
- Existing: hunger/thirst/fatigue, stamina, wetness/chill, bleeding, generic wound load and dressing condition. Resident morale and social/aid behavior are real; player-specific mood/stress is not. Rooms.cs tension is an encounter director, not the player's psychological state. WoundCare.cs tracks a recoverable global severity/fever model, not localized injury consequences.
- Stage A: actual visible/pursuing infected and real injuries raise bounded player fear or stress; no through-wall awareness. Safe calm and meaningful rest reduce it. Display EN/VI meter/label. Begin with modest high-stress stamina recovery effect and no arbitrary death, no weapon behavior changes. Integrate in actual clock/Step, save old profiles as neutral.
- Stage B: context-specific rest, loneliness/boredom or social activity/readable books with actual finite time and differentiable recovery. Avoid heavy penalties before UX testing.
- Stage C: localized fictional injury states with treatment and old-save migration only once status UI is clear.
- Acceptance: 30/60/120 Hz stable, time-skip safe, distance/floor/hidden/line-of-sight guards, no accumulation while paused, combat-free safe recovery, player save round-trip, all old scenarios.

### 2. Food chain, preservation and utility-linked storage (high)
- Existing: independent Ration serving expiry already persists through transfer/drop/trunk/locker/cooking. Raw fish, raw venison and apple have no individual perish timer in Pack; Food is a generic beans/crop abstraction. Real finite hunting/fishing/cooking, cooked-meal expiry, water and fuel exist.
- Stage A: generalize existing per-serving deadline metadata carefully for one actual raw perishable (e.g. fish); harvesting records a genuine deadline, transfers preserve it, spoiled raw input cannot produce a fresh meal. Legacy unknown age becomes conservative, no free replacement.
- Stage B: extend to venison, apples and meaningful crop food variation with clear fresh/stale labels; finite preservation (safe fictional drying/cold storage) only after aging model is robust.
- Stage C: powered fridge/storage actual finite generator fuel consumption; avoid changing legacy mission-critical property breakers until power system explicitly supports it.
- Acceptance: no stack mixing exploit, independent old/new ages, all inventory transfer destinations and resident/courier consumption, no free output from spoiled input, same result across skip/frame increments, save migration.

### 3. Crafting/maintenance as interconnected economy (high)
- Existing: 32 inventory item IDs (Survival.cs Item enum), 3 skill-by-use paths and 7 finite talent paths (PlayerSkills.cs/SkillPoints.cs), 13 facility types (Settlement.cs), direct small Craft/Repair/Cook code in Objects.cs, fishing rig, garment care, powered medical workbench.
- Stage A: searchable noncombat recipe/workstation catalog and actual recipe execution with atomic finite input/output and time, reusable UI instead of hardcoding each action. Start with mundane fabric/repair and food-preservation tasks.
- Stage B: extend use-based cooking/carpentry/foraging practice with legacy-safe per-skill arrays, meaningful workstation/tool requirements and yield tradeoffs.
- Stage C: more self-sufficiency, varied clothing/container/item choices and practical furniture customization. Never add dozens of recipes without learning and discoverability.
- Acceptance: missing inputs capacity and interrupted work safe, no duplicated ingredients/output, actual nearby workstation, visible preview/reason/duration, existing crafting and cooldown unchanged.

### 4. World ages instead of staying mostly static (high/medium)
- Existing: day/time, repeating 150-minute rain calendar, local panels, finite portable/settlement generators, finite water grid and blackout missions, regional noise reserves and evolving threats, crop wetness/soil/growth. WeatherCalendar.cs contains no season system. Parcel.Power derives from panel switch or funded generator, not an autonomous world-grid outage.
- Stage A: explicit, tested early/late local utility decline schedule or scenario option with actual fuel and local alternative power. Preserve authored story consoles, initial tutorial access and migration.
- Stage B: season/time-of-year metadata with gradual weather shifts, clothing/power tradeoffs, growing windows and actual crop health. Keep compressed game time playable.
- Stage C: durable regional environmental change such as neglected building condition and renewed resource routes, not uncontrolled respawn or accumulating render objects.
- Acceptance: timeline deterministic across frames/sleep/load, no impossible starting missions or unexplained mass state changes, save compatibility, native performance measurements.

### 5. More replayable sandbox and starts (medium/high)
- Existing: four difficulties, one-life/checkpoint option, scare toggle, six original survivor backgrounds. No evidenced configurable world schema for infected population/senses, loot pressure, utility dates or seeded interior variation.
- Stage A: add opt-in, distinct original challenge presets that adjust existing validated survival parameters without modifying shared default campaign; choose e.g. wilderness refuge, prolonged rain or low supplies only after spawn/quest route tests.
- Stage B: persistent generated world seed and bounded deterministic state variation (nonmission room contents/door/breaker state), preserving named mission keys and door access. Avoid randomness that makes intended starts fail.
- Stage C: granular sandbox settings with migration and reproducible run profile.
- Acceptance: preset starts have achievable basic needs, no inaccessible key items; matching seed generates matching nonmission state; challenge parameters persistent and capped.

### 6. Wildlife and sustainable food sources (medium)
- Existing: real deer herd and finite carcass, fish population/rig, renewable orchard, forest goods, zoo wildlife. No evidenced domestic animals with care/offspring, broader trapping or animal-derived products.
- Stage A: an original small animal observation/care loop or abstract finite food production with actual feed/water, time, shelter and survival conditions. No animals or goods created from a menu alone.
- Stage B: integrate sustainable production into existing settlement duties/finite locker economy.
- Acceptance: no runaway population/resources, actual care and interruptions, stable save, no broad animal AI rewrites before perf tests.

### 7. Construction and exploration depth (medium, moderate/high cost)
- Existing: physical structures and doors, camp modules/palisade, actual shelter claims/heat/water/campwork; 220 parcels and 36 floors with authored varied regions including the new Fort.
- Gap: not intended yet as a free-form modular building simulator or huge continuously generated world; existing residential models and interactions differ but cannot match PZ scale after one build.
- First improve expandable walls/gates/depot layouts and physical route validity, then new vertical or multi-building sites with actual alternate entrances and traversal. New locations need unique survival decisions, not just footprints. Keep ground optimization and geographic scope manageable.

### 8. Online co-op and mod/workshop platform (major product track, defer)
- Actual AF Packages/manifest.json contains no networking package; simulation is local Expedition, file-based SaveSlots, local single-player inputs. PZ offers released multiplayer, split-screen and developer Lua tooling.
- This is not an incremental art/gameplay feature. First design authoritative inventory/time/world transactions and replicated movement, dedicated session/save compatibility, then an isolated LAN/co-op prototype. Security, synchronization and multiple real clients are essential. Only consider Steam distribution/modding once the base is stable; preserve single-player. Do not promise full parity after a few stages.

## Recommended immediate next batch
Player threat stress (Stage 1A), while audio/visual collaborators continue independently. Hook actual perception/time in Expedition.Step and Survival.AdvanceSlice; preserve existing WoundCare and no weapon technical behavior. Add one bounded saved field and localized status; high stress reduces only stamina recovery modestly, no punishment for unseen actors or pause. Focused model tests plus actual EditMode persistence, HUD and native smoke. Follow with one perishable type and small useful crafting ledger; each batch requires independent full model+native verification before promotion.

Do not conflate official PZ planned NPC features with currently released features. Do not copy its assets, UI wording, map, lore, proprietary code or names. Build original Greywood systems that close the actual player-experience gaps.

## Implementation checkpoint: Living Threats
Priority 1 Stage A (fair visible threat stress) and Priority 2 Stage A (raw fish freshness) now implemented and verified in the signed combined Mac release; also added per-individual status audio. Priority 2 cold storage, Priority 3 crafting catalog, Priority 4 seasons, Priority 5 opt-in challenge starts are subsequent staged features; not a claim of entire benchmark parity.

## Implementation checkpoint: Sustainable County
The signed combined release implements original perishable venison, starter refrigerator and progressive rolling mains interruptions, a real seasonal calendar, actual animal-care food loop, player boredom and reading; the recipe ledger and opt-in starts provide further replayable depth. These narrow playable systems cover portions of priorities 1–6, not parity with the full Project Zomboid simulation. Wider utility, farming, building, animal species, sandbox controls and networking/mod platform remain staged or separate major product tracks.

## Implementation checkpoint: Shifting County
Original season-specific agriculture, limited structural improvements, additional individual infected behavior, terrain-dependent footstep awareness, fruit perishability, six staggered residential electricity feeders, and two grounded optional stories now playable. These extend several documented gaps; the mature reference game's broader sandbox, crafting, utilities and mod/network ecosystem remain substantially larger.

## Implementation checkpoint: Weathered County
Further original gap closures: opt-in finite roaming population, partially scavenged household challenge, lower-body wound effects on real movement and stairs, finite recoverable household raw water and treatment, character surface improvements, genuine residential roof weathering and a second origin story. These are actual verified playable increments, not full parity with the reference game's broader simulation or network/mod platform.

## Implementation checkpoint: Winter County
Actual cooking-by-use progression, contextual short rest, seasonal terrain frosting, individualized finite resident provisioning, genuine infected and survivor garment variation, and further original multi-stage character/supply stories now verified. These address long-term replay and simulation detail without copying the reference game. Full platform/network/mod parity remains a separate major engineering track.

## Implementation checkpoint: Lived-in County
Original weather/utility-linked indoor comfort, inventory management, finite food preservation, further origin stories, weather-specific footsteps, woodland ambience, and source-based environmental detail now verified. These close narrow replay and simulation gaps without copying another game or claiming full platform parity.

## Implementation checkpoint: Changing Seasons
Original reproducible scavenging layouts, optional winter start, actual seasonal vegetation/resource availability, meaningful cold exposure, bounded companion social behavior, accessible audio captions, and all six origin second stories now verified in the native Mac player. These target specific replay, interaction and atmospheric gaps; broader sandbox, free-form construction, modding and multiplayer remain separate engineering work.

## Implementation checkpoint: Roads and Roots
Original environmental rain and mud geometry, physical fitness progression, season-limited fishing and infected movement, autonomous cold shelter behavior, meaningful paper-map clue, practical map organization, finite utility appearance, and same-model infected posing now verified. This is a concrete ongoing improvement in simulation, environmental detail and replay usability, not an assertion of complete multiplayer/modding/platform parity.

## Implementation checkpoint: Before the Thaw
Original interconnected skill practice, physical season starts and environmental surface detail, full third chapters for all six origin stories, real local medical and food community outcomes, inventory quality of life, transport planning, and character apparel detail are now verified in the released Mac player. These are independently implemented narrow sandbox and presentation improvements, not feature parity with the mature reference game. Broader construction, broader animal loops, configurable sandbox, co-op and mod platform remain separate tracks.

## Implementation checkpoint: County Choices
Independent calendar and hardship choices, reproducible bounded roaming layouts, more interconnected gardening, real spoilage consequences, contextual companions, world-event cold-chain and drought reports, and elapsed roadside growth now advance original sandbox replayability. Broader free-form construction and network/mod platforms remain distinct work; this is not mature reference-game feature parity.

## Implementation checkpoint: County Memories
Further original interlocking survival and presentation: local environmental evidence, actual distinct fourth character stories, bounded animal care/behavior, real long-term structure maintenance, injury animation and individualized infected appearance. This is a playable and tested original increment, not a claim of parity with a mature reference game's sandbox, co-op or mod ecosystem.

### Optional finite home taps
New independent world option for survival expeditions: confirmed ordinary residential sinks keep their original finite cistern stock even after the municipal pump story milestone; their showers no longer offer running-water washes. The default and existing saves preserve original water behavior, starter shelter and named story or institutional sites are unchanged. The actual raw bathwater and treatment loop remains available. No new items, free water or artificial stock. The New Game option is compact and bilingual. Model tests exercise actual ordinary home fills through depletion, no direct-action refill, and original default behavior; native setup/save and EditMode persistence tests cover the independent option.
