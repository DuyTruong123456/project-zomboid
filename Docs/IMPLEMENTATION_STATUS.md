# Implementation status — 2026-12-20

**Verified baseline**: actual guard reconnaissance and finite physical raids promoted 2026-12-21. 144 Unity tests (137 EditMode + 7 PlayMode), full core checks, 50 standalone Mac scenarios. Earlier water infrastructure, wilderness rescue, population migration, NPC stairs/icon and other rollback builds retained. See [GreywoodRoadmap](GreywoodRoadmap.md).

- Existing: 217 county parcels plus shelter, 36 additional levels, nine sectors, hospital/police/fire/school/prison/mall, cinema, cemetery, airfield, wildlife park, research zone, woodland pond and campsite. 5,602/5,602 interaction approaches; 216/216 outer doorsteps.
- Existing: player hunger/thirst/fatigue, wound care, cooking, fishing, harvesting, practical skills; vehicle repair/use, finite trading, camp/outpost development and rescue/job loops.
- Existing: authored encounters, seven additional infected variants, perception/search, noise, weather-driven behavior, dusk groups and six field leads.
- Verified: physical stair traversal. All 36 flights tested both directions with mid-stair pause/reverse; hospital save/resume and real keyboard climb/descent passed. Visual stair opening and continuous handrail checked in actual standalone captures.
- Verified: NPC paired-floor navigation: physically walking up and down, locked-door wait, exact approach collisions, midflight save and resume, blocked landing, close-range threat and sound across floors. New launcher icon packaged and visually verified on Mac; Android/iOS configuration updated, mobile builds not run.
- Verified: persistent noise-driven movement of existing district infected, valid road waypoints, offscreen sleep progress, observed local travel, parked obstacle and save/reload handling. County map disturbance signal.
- Verified: tenth survivor Nora, timed distress, actual finite first aid, exposure to nearby infected, end-to-end physical trail escort and joining a local outpost as a skilled scavenger. Prior nine-resident saves append only Nora.
- Verified: regional raw-water distribution from the actual secured pump house with working generator, skilled resident, installed local links, finite delivery and tank caps, save/reload and physical source outage; pump noise participates in district migration pressure.
- Verified: Rowan’s earned persistent trust, finite mutual-aid delivery, atomic full-pack check, fuel reward, lasting price change and daily stock constraints. Nora’s distinct teal attire and wound dressing.
- Verified: physical companion transport: finite seats, approaching separate doors, animated boarding, vehicle movement synchronization, safe exit, waiting/leave-behind choice, save/load, passenger crash and broken-window injury.
- Verified: actual infected wounds on survivors, persistent bleeding, healing and dressings, supply-limited bandage/salve/kit actions, physical patients and medics at aid stations, clean-water use and regular job resumption.
- Verified: Mercy hospital recovery using actual admission, pharmacy, breaker and alarm, secure ground claim, paid medical workbench, generator and physically present medic, prioritized patient care, finite powered ingredients, saved output and map marker.
- Verified: calendar-driven pond level, actual expanding and receding shallows, mud, dynamic actor speed and vehicle grip, wading wetness, mire crawler behavior, fishing conditions, map/gauge and persistent time-skip state.
- Verified: sustained nearby infected pursuit damages normal doors/windows and separate board layers, group pressure, distinct brute/window damage, interest expiration and real sound/impact feedback, saveable integrity, finite reinforcement/repair and actual traversable breaches.
- Verified: one finite persistent wild deer herd, movement/fear and tracks, directed hunting, intact blade and real finite raw venison, carcass freshness, inventory model/icon and three cooking options.
- Verified: paid physical resident courier dispatch between claimed settlements, swept route planning, local walking and coarsely simulated offscreen travel, finite store delivery, return/recall, real threats and recoverable lost cargo, roster and radio map.
- Verified: custom matte articulated deer legs, neck, ears and antlers; grazing/fleeing gait, strapped visible courier parcel, cargo movement penalty, dotted remaining radio-map route and swept offscreen rejoining after local deviation.
- Verified: actual healthy positioned guards observe existing visible infected with weather-limited range, persistent directional watch reports, real radio prerequisites and map/HUD alerts.
- Verified: default-game dynamic raid waves recruit materialized finite actors, plan physical routes, actually arrive and threaten defenses, and resolve remote guard wounds, fence/gate damage and finite supplies loss without new wave spawns.
- Partial: generalized multi-floor graph, broader migration, generalized relationships/factions, cross-district utilities, broader independent infrastructure and broad mobile hardware verification.
- Verified: finite unvisited-district population budgets can mobilize real baseline infected in response to strong neighboring noise; preserve identity through discovery and save/load.
- Verified: recovery journal and map show district stability from real secured staffed settlements, restored services and recent logistics; losing security reverses stability. Three stabilized districts plus the original story form the recovery goal.
- Planned, not delivered: independent multi-community factions and branching endings.

### Language Horizon — 2026-12-21
Verified/promoted on Mac: extensive English/Vietnamese UI with embedded accent font and toggle; four-chapter shared story continuation and one real timed Rainbreak world event; deterministic Ash Terraces decay and powered slow lighting; contextual weather/indoor/night audio; fictional field rifle and finite signal pulse with separate inventory/save economy. Core, 171 Unity tests and 57 unique native scenarios passed; no production or external assets required. Next in isolated drafts: courier distress, landmark interiors, street traces, distinct starting survivor/personal story choices, discovery/mission skill points.

### Living County — 2026-12-21
Verified/promoted Mac: four starting origins with three genuine personal story chains; persistent finite skill points alongside skill-by-use XP, UI in English/Vietnamese; radio/local courier distress, aid and actual cargo return/recovery; eight rendered landmark floors and bounded streamed street remnants. 186 Unity tests, full model suite, 62 native scenarios; fixed skill-reward HUD priority so urgent companion needs are visible. Old Mac app retained for rollback and real saves unchanged.

### Survivor Depth — 2026-12-21
Verified/promoted Mac: realistic roster-based companion movement and critical wounded retreat, three distinct origin accessory sets, actual municipal pump fuel blackout/restoration mission, building foliage clearance, searched/empty/damaged fixture appearance. Full core suite, 203 Unity tests, 67 unique native scenarios; all native scenarios passed first attempt. Living County build retained. Next batch corrects stale map Clinic label on other tracked quests and adds Morgan's own story, local shortage relief, improved infected hearing, rendered facade damage, and additional Vietnamese strings.

### Mutual Aid & Final Roll Call — 2026-12-21
Verified/promoted Mac: four personal stories (Morgan has a distinct Willow Academy arc), finite real settlement relief with trust and pledge consequences, realistic multi-wall acoustic search, facade and true passage-condition detail, 604 added Vietnamese exact phrases and 39 templates, preserved raw personal names/notes, fixed incorrect map label. 220 Unity tests + all 70 native scenarios passed; complete core model and signed Mac candidate. Prior verified Survivor Depth rollback retained; user saves unchanged.

### Aftermath & Fallen Crowds — 2026-12-21
Verified/promoted Mac: actual post-raid fence recovery and finite paid repairs, bounded physical infected crowd separation, stable civilian/institution/variant clothing, future-proof paginated Chronicle and measured radio text, more visible powered facade lettering and Vietnamese compass. 230 Unity tests and all 74 native scenarios passed on final candidate. Mutual Aid rollback retained; old saves untouched.

### Six Paths & Survival Details — 2026-12-21
Verified/promoted Mac: six selectable and fully tested personal origins with distinct starts/dress, no duplicate rewards. Meals preserve per-serving expiry, real car glazing and electrical wear reflect actual conditions, infected retain fair visible quarry. Real translated journal clues and all six actual story completions rendered. 239 Unity tests and 77 native scenarios passed, full core suite and signed Mac candidate. Previous Aftermath rollback retained; existing user saves untouched.

### Specialists & Living Relief — 2026-12-21
Verified/promoted Mac: five finite point-spend talents while preserving three skill-by-use XP paths, opt-in actual community logistics with real local reserves and courier routes, weather-responsive forest and boardwalk visuals, fair real companion callouts. Core model, 248 Unity and 82 native scenarios passed. Observed hospital and rainy woodland median 16.67 ms over 120 rendered frames each on this Mac. Six Paths rollback retained.

### Reclaimed County & Safe Passage — 2026-12-21
Verified/promoted Mac: actual medical appeals, service readiness aesthetics for Mercy Hospital and pump, discovered-place map list, fair real opposing staircase traffic with 144 model checks. 263 Unity and 85 distinct native scenarios passed; 84 first attempt, one retried Shade check then three exact-build confirmations. Specialists rollback retained.

### Grounded Flight & Quiet Streets — 2026-12-21
Verified/promoted Mac: actual airport report choice with finite recovery and donation, real bounded non-damaging radio sound lure, wet/damp/dry shared street finish, discovered open objective index and updated player guide. 277 Unity and 89 native distinct scenarios passed (88 first attempts plus one retry and three confirmations). Full core regression passed and signed Mac build promoted. Reclaimed County retained for rollback.

### Weathered Survivors & Quiet Windows — 2026-12-21
Verified/promoted Mac: actual garment protection/condition and paid mending, origin-specific wet fabric, real independent curtain sight concealment with preserved sound and movement, finite bilingual earned/spent ledger. Full core, 292 Unity tests and 93 distinct first-attempt native scenarios passed; signed Mac candidate promoted. Grounded Flight rollback retained.

### Recovery Charter & Survivor Preview — 2026-12-21
Verified/promoted Mac: actual regional recovery charter and continuing-world reflection, six real wardrobe/starting-kit previews without preselection or save, progressive real camp construction and resident heat detours. 303 Unity tests and 97 distinct native scenarios passed on final signed candidate after smoke-only corrections; prior original attempts retained. Weathered Survivors rollback retained.

### Individual Survivors & Living Bonds — 2026-12-21
Verified/promoted Mac: real source-derived facial geometry and healthy fitted hair across six actual origin rigs, individual materials and actual high-res wardrobe/face viewer. Real personal bond evidence, rain shelter for off-duty residents, actual damaged indoor lamp appearance and read-only six-hour radio weather outlook. Full core, 323 Unity tests and 102 distinct native cases all passed on final corrected candidate; earlier test-harness and visual issues preserved and corrected. Actual hospital/rainy woodland median 16.67ms on this Mac. Recovery Charter retained for rollback.

### Fitted Lives & Reading Corner — 2026-12-21
Verified/promoted Mac: actual source-derived physique/garment profiles, original 2K desktop skin fidelity and hair mip coverage, real face-angle selector, actual Maya library follow-up, off-duty resident social behavior, authentic fire soot, bilingual skill practice guide. Core and 340 Unity/107 distinct native first-attempt final candidate pass, prior import/VI test corrections documented. Individual Survivors rollback retained.

### Crafted County & County Response — 2026-12-22
Verified/promoted Mac: rounded textured role accessories, genuine original fire engine repair/test drive and response report, physical worker hydration, sixth finite Nutrition talent. 352 Unity and 111 distinct native scenarios passed first attempt. Previous signed Fitted Lives retained, actual user saves unchanged.

### Rain and Knowledge — 2026-12-22
Verified/promoted Mac: role shirts and actual coat changes, true posed curved strap fit, rain-swollen Reedwater out-and-back survey, genuine local shared finite meals and three persistent authored training-note points. Full core and 366 Unity/115 unique native first-attempt final pass; actual earlier clipping and editor crash preserved/corrected. Crafted County rollback retained.

- Individual Journeys: actual healthy tied-back hair, fitted adult geometry, condition-driven vehicle art, Weatherwise, Blackridge choice and fair transient trail investigation verified on Mac. 379 Unity tests and 121 native gameplay cases first-pass; next art pass corrects known close-up eye material fidelity.

- Living Memories: fitted collar straps, earned expert repair, revealed residential floor wear, Regent vigil and bounded Listener orientation; 394 Unity tests and 126 native scenarios first-pass on verified Mac player.

- Human Stories: true adult face/healthy eye correction and named residents, actual civilian cover, Linh real harvest and generator service details verified on Mac. 404 Unity tests and 131 native scenarios first-pass. Natural source eyelid motion and a more open Inez bob are the next separate candidate.

### Surveyed Lives (verified source batch, combined release)
Actual eyelid motion, source-fitted open bob, textured garden growth and harvest detail, known routes, follower breaks, Iris mall audit. Intermediate 415 Unity and 14 focused native tests passed; actual combined final Ashfall County verification below. Not promoted separately.

### Weathered shelter and watch (verified source batch)
Vehicle rain/real repair, finite basin flow, actual Caller acoustic relay, Marcus historical watch and real closer crew portrait studio. Verified as part of combined 436 Unity/143 native release; not installed separately.

### Ashfall County (combined signed Mac release)
Actual seven alternate individual infected models in four existing kinds, stable material and role variation, Fort Ashfall's three real buildings and eight perimeter blocks, finite mission and supplies. Exact final core model 220 parcels, 219/219 exterior approaches, 5,643/5,643 indoor interactions, 436 Unity tests and all 143 native cases verified. Source batches committed separately after combined full validation. See Dec22-AshfallCounty Final-Verification.txt for regression details.

### Individual infected audio (verified source batch)
27 original authored procedural PCM clips, 9 actual states, six bounded positional sources, stable individual pitch/cadence, actual perception/occlusion and audio settings. Actual Unity clip/source and standalone approach/attack/pause checks passed as part of combined release.

### Raw fish freshness (verified source batch)
Real catch stamps an individual deadline, movement and save preserve age, actual cooking and trade require eligible fish. Existing prepared-meal rules preserved. Bilingual pack and real native save/locker/drop/oven verified.

### Living Threats (combined signed Mac release)
Fair bounded threat stress from actual sight/injury, calm/rest and mild passive stamina effect, save and bilateral UI. Combined actual 27 infected audio clips, perishable raw fish and stress verified: 444 Unity tests and 146 native cases. Prior build retained, player saves unchanged.

### Sustainable County (combined signed release)
Real six-kilogram powered refrigerator, actual scheduled starter power interruption, perishable harvested venison, chronological weather seasons, two opt-in alternate starts, six-recipe searchable actual crafting, finite orchard animal care, safe idle mood and actual reading, grounded military furniture details. Actual bilingual UI inspected and corrected, real timed/cold/save/route workflows verified. Combined core 220 parcels, 219/219 exterior and 5643/5643 fixtures; 472 Unity and 155/155 native gameplay cases. Previously signed Living Threats retained.

### Shifting County
Actual timed seasonal crop growth, optional finite structural strengthening, individual ordinary infected attention differences, Rowan's triggered orchard meal event, individually aging apples, staggered timed ordinary home outages, terrain-sensitive footsteps and Mara's second medical story. Exact verified 445 EditMode + 49 PlayMode and 163/163 native gameplay cases on the same signed build.

### Weathered County
Real Morgan character surface/portrait refinement, opt-in actual finite roaming population, ten genuine shared weathered roof finishes, real localized injuries and limited movement effect, finite partially scavenged household challenge, Eli backup-signal story, original textured gutters/downpipes, and finite ordinary bathwater recovery and real treatment. Final 460 EditMode + 52 PlayMode and 171/171 actual native gameplay scenarios on exact signed player. Actual visual captures and all earlier test logs retained.

### Winter County
Real secured short naps, fourth actual use-based cooking practice, Morgan's classroom refuge second chapter, original source-derived actual character fabric detail, real deterministic winter frost surfaces, actual independent resident hydration habits, Iris's physical delivery ledger, and genuine same-model infected clothing patterns. Corrected HUD localization layout and verified actual original terrain mesh preservation. 472 EditMode +55 PlayMode and 179/179 distinct native Mac cases on the same signed player.

### Lived-in County
Ten independently committed actual systems and art improvements. 487 EditMode +58 PlayMode and all189 native Mac gameplay scenarios verified against one exact signed player. Preservation clock and bilingual recipe search corrections, source-based forest alpha and corrected upper leaf normals, native actual rendering verified.

### Changing Seasons
Eleven independently committed systems and art improvements. 501 EditMode + 61 PlayMode and all200 native gameplay scenarios verified against the same signed Mac player. All six original survivors now have grounded second story chapters. Actual muted infected audio cues support optional bilingual captions, weather-dependent forest appearance and foraging retain physical tree placement and inventory consequences.

### Roads and Roots
Eleven independently committed original gameplay and visual improvements plus one QA protection. 513 EditMode + 67 PlayMode and 211 native gameplay scenarios verified against the exact signed Mac player, including roof-protected rain geometry, actual collectible paper quest, winter and rain NPC navigation, individual zombie stances, fitted wipers, and finite supply gauge.

### Before the Thaw
24 independent source improvements/fixture additions and the stronger actual geometric fit verification. All 542 EditMode + 74 PlayMode and all 232 native Mac scenarios verified, including all six third origin chapters, bilingual menu and story screens, finite materials and save/reload, real visual evidence, and full original regression. Detailed initial and final QA reports retained in Builds/Reports/Dec22-BeforeTheThaw. Earlier signed app retained.

### County Choices
14 original feature changes and three verification/import/visual corrections, individually committed. All 554 EditMode + 78 PlayMode and 241 native Mac scenarios verified before installation. Original failed test and exact correction evidence retained in Builds/Reports/Dec22-CountyChoices; previous signed app preserved.

### County Memories
Fourteen independently committed original feature changes plus a real upstairs streaming correction and exact headwear geometry validation, followed by a native shared-floor verifier correction. Unity 565 EditMode + 81 PlayMode = 646 PASS Native 242/242 verified, 242 first-pass scenarios. Failed final attempts retained: 0  Exact verified source and initial/final test evidence are retained in Builds/Reports/Dec22-CountyMemories. Previous signed Mac app preserved.

### County Signals
Exact matching signed candidate and source verified against all 653 Unity and 243 native cases. Original individual early patches were committed separately; remaining verified source recovered as one batch because the temporary checkout and individual later patches were unavailable. All exact source and native evidence retained in Builds/Reports/Dec22-CountySignals.
