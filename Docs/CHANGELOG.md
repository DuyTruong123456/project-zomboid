# Changelog

Prior verified milestones and backups: [GreywoodRoadmap](GreywoodRoadmap.md).

## 2026-12-20 — Physical stair milestone (verified and promoted)

- Player can move onto a staircase directly without pressing E, stop or reverse midflight, and change floors at the landing.
- Stairs use shared visual geometry, a stairwell opening and supported rail; preserve context-assisted fallback and existing rescue safeguards.
- Save/load retains physical-flight progress. Added regression across 36 additional levels in both directions.
- Full-county map image generated from the game's actual 218 ground footprints and 36 additional levels, with all nine sectors and 23 locations. Saved under Builds/Reports/CountyOverview.
- Verification: 89 Unity tests, core regression and 36 Mac standalone scenarios. The distraction keyboard smoke failed its first run and passed on isolated retry; first log preserved. Promoted the candidate to Builds/After the Fall.app with the prior standard release backed up. No player saves changed.

## 2026-12-20 — Physical NPC stairs and horror launcher icon (verified and promoted)

- Nearby pursuing infected and recruited companions approach the same flight, climb at appropriate speeds and leave only at an unoccupied landing; closed doors and furniture block approach without teleporting. Reversal and save/resume tested. Strong nearby same-building sound can attract an infected from the other floor, and pausing with infected close on the flight can cause a bite.
- Fixed classroom corner path failure using exact swept collision checks; throttled failed route searches (8 queued actors / 300 core steps: 726.21 ms → 60.30 ms).
- Actual Mac gameplay captures: companion and infected on the flight and arrivals at the upper ward. Original 1024px horror launcher image integrated into generic, Mac, Android and iOS build configuration; Mac bundle icon visually verified. Mobile packages not built in this batch.
- Verification: 93 Unity tests (86 EditMode + 7 PlayMode), full core tests (216/216 outer doorsteps and 5602/5602 interactable approaches), all 37 Mac gameplay scenarios completed. Promoted to Builds/After the Fall.app; prior physical stairs app backed up. No player saves changed.

## 2026-12-20 — Persistent district migration (verified and promoted)

- Noise pressure accumulates from gunfire/strong sounds and decays with simulated time. Living outdoor infected physically migrate along verified county road graph waypoints toward noisy adjacent sectors; quiet nighttime density imbalances also permit drift. No duplicates or death replacement, and no visible teleporting.
- Persistent actor identity, route, waypoint, district pressure and partial clock progress. Existing local pursuit resumes within the active radius; strong local noise can interrupt a route. Actual parked wrecks/closed-off pathways block coarse travel.
- Bounded historical pulses and movement during a time skip; tested an isolated eight-hour model with 8 existing infected, 6 arrivals into noisy Greywood, 8 actors total.
- County Survey now shows readable district labels and noise pressure tint/status. A witnessed migrant adds a journal/notice cue. Actual Mac gunfire, road movement and map smoke passed.
- 97 Unity tests (90 EditMode + 7 PlayMode), full core regression, 38 standalone Mac gameplay scenarios completed. Existing scrap input test failed on both the earlier stable player and candidate; isolated virtual test mouse and simulation-impact wait fixed that unrelated test fragility, then high-risk and remaining scenarios passed. Promoted with rollback backup; no user saves changed. Next: meaningful independent survivor rescue and consequences.

## 2026-12-20 — Wilderness distress rescue (verified and promoted)

- Nora, tenth resident, is an injured scavenger sheltering at Foxglove. The distress cue starts an actual eighteen-hour wound deadline, visible on the roster and county map; failure is permanent. Finite bandage or medical kit treatment, exposed civilian attacks, physical escort and actual registration at a secured settlement.
- Tested full no-teleport forest route from Foxglove to Reedwater ranger cabin, actual E dialogue, inventory consumption and natural Scavenger skill 3. Old resident saves append Nora while retaining original IDs. Status and text added to roster/map.
- 101 Unity tests, full core regression, 39 standalone Mac scenarios. Full Mac icon, district migration and previous feature regressions passed. Promoted with rollback preserved; user saves unchanged.

## 2026-12-20 — Regional municipal water network (verified and promoted)

- Restore original radio/pump, claim and secure the actual pump house, power its generator and assign a healthy water worker who reaches the pump controls. Connect local claimed settlements with working tanks by paying 2 scrap + 1 wood.
- Existing tanks share finite hourly raw-water output, affected by operator skill, fuel, needs, door security, hostile proximity and receiver capacity. Saveable links, cursor and partial powered-hour work; no free clean water or duplication. Production adds real district noise, which can attract migration.
- Pantry shows network connection, output and precise outage cause. Actual Mac camp menu, installed link, finite raw delivery, fuel/noise and source security outage verified. Six simulated powered hours delivered 18 liters, generator ran dry, noise 23.2.
- 104 Unity tests, full core regression and all 40 Mac standalone scenarios passed. Promoted with earlier release preserved and no user saves changed. Next: deepen NPC trust and mutual-aid relationships with actual finite inventory and durable consequences.

## 2026-12-21 — NPC trust and mutual aid (verified and promoted)

- Rowan earns bounded trust from real barter and medical help; voluntary relief delivery costs two clean water and a bandage, yields a fuel can and a durable reduced food barter cost. Daily finite stock, safe daylight availability, injury and inventory checks remain. Saveable trust, one-time reward and atomic full-pack rejection.
- Nora now has a distinctive teal outdoor jacket instead of sharing Rowan's purple model variant. Untreated injured pose and treated leg dressing are tied to actual rescue state.
- Core checks, 107 Unity tests and 41 Mac gameplay scenarios passed. Merchant and hiker screenshots verified; candidate promoted with previous water-grid release retained. No real saves changed. Next: finite real companion vehicle passengers, physical approach/boarding, driving together and safe exit rather than leaving followers behind.

## 2026-12-21 — Physical companion passengers (verified and promoted)

- Followers and rescue escorts approach distinct vehicle doors, physically board, occupy finite seats, ride with the vehicle, and exit only at safe unoccupied landings. Blocked passengers hold departure; players can explicitly leave them behind. Passenger state persists across save/load; crashes and exposed seats can cause injury.
- Actual E/R/W/brake/E keyboard gameplay verified; separate doors, real driving and safe exits. Added five focused tests, including insufficient capacity and distant followers, save/resume, waiting commands and broken-window attacks.
- Core regression, 112 Unity tests and 42 standalone Mac scenarios passed. Standard Mac release promoted; prior merchant-trust build retained under Builds/Verified/After the Fall - Before Companion Passengers.app. No real saves changed. Next: survivor trauma and staffed medical triage, with finite supplies and visible dressings.

## 2026-12-21 — Survivor trauma and real infirmary triage (verified and promoted)

- Infected and vehicle damage can leave survivors bleeding, with independent persistent wound condition, recovery and fatal neglect. Field bandages, salves and med kits consume actual supplies; status and visible dressing reflect treatment.
- Injured residents walk to an assigned staffed aid station; a medic treats urgent arrived patients using one bandage and clean water for traumatic wounds. No simulated treatment if supplies are missing; offscreen care follows the settlement clock. Survivors return to their normal duty after stabilization.
- Four focused tests plus core checks, 116 Unity tests and 43 Mac standalone gameplay scenarios passed. Promoted standard app; earlier passenger release retained in Builds/Verified/After the Fall - Before Resident Trauma.app. No user saves changed. Next: recover Mercy Hospital as a powered medical supply hub.

## 2026-12-21 — Mercy Hospital medical supply hub (verified and promoted)

- Clear and secure both floors, recover the staff pass, unlock the pharmacy, isolate its alarm, claim the ground floor, build an aid station and fueled generator, and install the workbench with actual materials. Assigned medic physically reaches it; patient triage takes precedence.
- Finite medical batch: 2 cloth + 1 herb + 1 L clean water, 60 powered minutes, yields 2 bandages and 1 salve to the real hospital stores. Breaker/fuel/security outages pause progress; insufficient storage holds output without duplication. Workbench, status and map marker reflect actual state.
- Four new EditMode scenarios, 120 Unity tests, complete core checks and all 44 Mac scenarios verified (one intermittent J input first failure passed isolated retry, preserved). Promoted standard Mac app; previous trauma build retained. No real saves changed. Next: weather-reactive pond and forest traversal.

## 2026-12-21 — Weather-reactive Reedwater Pond (verified and promoted)

- Sustained rain raises the waterline; dry periods recede. Persistent level, genuine shallow wading/mud, player/NPC movement and footstep impacts, vehicle traction, fishing timing and mire infected behavior. The stable deep pool and boardwalk remain traversable as designed.
- Visible changing shoreline meshes, water-level sign and HUD/survey state. Three focused tests, 123 Unity tests, full core and all 45 standalone Mac scenarios completed, including the stabilized virtual keyboard test harness. Standard Mac release promoted; previous Mercy hub retained. No real saves changed.
- Next: infected physically damage normal doors and windows, separate wood barricade integrity, and group breaches.

## 2026-12-21 — Infected physical door and window sieges (verified and promoted)

- Ordinary infected now pound reachable doors and windows when sustained pursuit or heard noise is physically blocked. Separate barricade and underlying structure integrity, group damage, brute/window variation, finite attention, actual breaches and movement through the resulting opening. Player can reinforce with a real plank and repair with real scrap. Integrity persists, damage is visible/audible; quest gates protected.
- Six new focused tests, 129 Unity tests, full core and all 46 Mac scenarios passed, including a real hospital horde breach and repair. Standard Mac build promoted, previous pond release retained. No actual saves changed. Next: finite living woodland wildlife and actual regional supply couriers.

## 2026-12-21 — Living forest wildlife and physical settlement couriers (verified and promoted)

- Three finite real deer wander and flee player noise, other deer and nearby infected. Tracks reflect last sighting; explicit hunting, usable blade, timed finite harvest and carcass freshness, with a new locally generated venison prefab/icon and actual kitchen/stove/campfire cooking. No new zombie kill score for hunting.
- Player can dispatch an actual healthy resident from one claimed settlement to another with one or two supplies from its real locker. Swept road and fine-grid routes, local walking, bounded offscreen progress, real danger, full-locker wait, recall, return and recoverable dead courier cargo.
- Nine focused tests added, 138 Unity tests and all 48 Mac scenarios passed (isolated first-key retry and corrected wildlife sightline fixture recorded). Promoted standard app; prior structural siege release retained, no user saves changed. Next: deer rig and courier map/parcel polish, route rejoining and guard reconnaissance.

## 2026-12-21 — Wildlife rig and courier navigation/presentation polish (verified and promoted)

- Articulated deer head/neck, antlers, legs and knees, matte coats, grazing and different flee gait. Actual supply parcel attached to courier's backpack, carrying slowdown and dotted remaining route on radio survey. Fixed a real loaded route edge case: offscreen couriers safely walk back onto the planned swept segment when local steering leaves them a little off-route.
- 138 Unity tests, complete core and every one of 48 Mac standalone scenarios verified. Staircase initial input passed isolated retry with first failure retained. Standard Mac release promoted; prior wildlife/courier app kept for rollback; no actual saves changed. Next: staffed actual guard reconnaissance and finite materialized raids.

## 2026-12-21 — Actual guard reconnaissance and physical finite raids (verified and promoted)

- Guard workers report actual sighted infected with direction, time and weather/obstruction-limited visibility. Remote report needs repaired transmitter plus a working outpost beacon; live sightings clear without phantom spawns.
- Default dynamic raids choose real already materialized infected, physically walk them to the settlement, and use the existing actual combat and structural barriers. Remote guards deal damage to the same attackers and can be wounded; guards fight through minor trauma. Fence and gate condition and supplies can be lost only as actual attackers arrive/breach. Cleared neighborhoods do not generate new synthetic wave populations. Legacy active countdowns and non-scare deterministic defense preserved.
- Six targeted tests, complete core, 144 Unity tests and all 50 Mac standalone scenarios passed. Standard release promoted; prior wildlife/courier polish kept as rollback; no user saves changed. Next: finite unvisited population reserves and real district recovery progression.

## 2026-12-21 — Finite district reserves and regional recovery (verified and promoted)
- Strong neighboring noise mobilizes actual finite infected identities from unvisited districts at swept-valid offscreen positions; discovery and saved state preserve the finite budget.
- Recovery journal and radio map show real settlement security, staffing, restored services and recent couriers. Stabilize three districts while completing the original story; losing security changes the recovery tier.
- 150 Unity tests, core regression and all 52 unique standalone scenarios passed, with initial intermittent interaction failures retained and separately verified. Promoted the standard Mac app, preserved prior verified build and real saves.

## 2026-12-21 — Language Horizon / After the Dawn (verified and promoted)

- Added Vietnamese language selection to main/pause menus and accessibility settings, hundreds of new UI, item, dialogue and dynamic event translations, and a bundled OFL Inter font with Vietnamese diacritics. English, names, save IDs and existing controls remain available. Native screenshots verify pack, journal, map and menu.
- Extended the shared story with four actual Greywood chapters: powered County dispatch, fire crew incident log, Sawtooth freight signal, and a safe home network report. A genuine rainy Rainbreak encounter opens a finite eight-hour medicine event, with legal recovery, map tracking, one-time report reward and persistent deadline/state.
- Weathered house textures, deterministic visible Ash Terraces graffiti, ordinary household debris and power-sensitive slow porch flicker. Added layered sheltered rain, dry night ambience and powered interior hum; presentation only, no hidden AI noise or collisions. Procedural audio and decoration resources are released at scene teardown.
- Added the fictional field rifle in locked police evidence, separate finite ammunition, animated draw/reload, distinct wear/repair, and a finite fictional signal pulse item. Asset models and icons baked locally; keyboard and pack/wheel controls verified. Existing pistol and old item IDs unchanged.
- Verification: complete core suite, **164/164 EditMode + 7/7 PlayMode = 171/171 Unity tests**, **5/5 new native Mac scenarios** and **52/52 prior native scenarios on first attempt** for the final guarded build. Earlier failures (test expectation for new audio loops, standalone build local name collision, early reload during drawing, intermittent virtual-key press and localization wording) preserved in Builds/Reports/Dec21-Language-Horizon. Guarded standalone inputs retry only if the actual action has not occurred. Signed Mac candidate verified and promoted, previous app retained. Real save timestamps unchanged; save compatibility tested with synthetic/legacy records.

## 2026-12-21 — Living County (verified and promoted)

- Four real selectable starting origins with Morgan intact: clinic aide Mara Bell, rail technician Eli Mercer and forest surveyor Noa Vale. Distinct clothes, starting skill/supply strengths and real tradeoffs, persistent identity and optional four-step character stories tied to Mercy Hospital, Sawtooth freight and Reedwater. All three actual story action chains completed in the standalone Mac player and saved; no invented inventory rewards.
- Earn finite, save-persistent skill points through actual district and landmark discovery and completed missions. Spend on bounded Trailcraft, First Aid and Workshop talents while preserving skill-by-use XP. Old valid saves receive already-completed credit once. Personal story +3 and first actual assisted courier/cargo recovery +2 are earned only once. Corrected a real regression: skill feedback now has a separate transient HUD badge so urgent companion warnings remain visible.
- Roadside Distress arises from a real injured courier, radio or nearby observation, legal treatment and physical return, or recovery of the original cargo after death. No magical movement, treatment or duplicated cargo. Eight authored landmark-floor detail types and sparse bounded street scuffs, litter and evacuation remnants use deterministic render-only geometry.
- Verified: full core model suite, **179/179 EditMode + 7/7 PlayMode = 186/186 Unity tests**, **62/62 distinct native Mac scenarios all passed on first attempt on final build**, including complete character story paths and the actual companion request regression. Earlier build/test failures kept in `Builds/Reports/Dec21-LivingCounty`. Added runner resumability gated by SHA-256 of exact native game data and executable, preserves interrupted logs and can retain only failure screenshots; actual resume skip verified.
- Signed Mac candidate promoted; previous Language Horizon build backed up. User saves untouched; no external deployment. Next: better companion formation and wounded retreat, richer character gear silhouette, real pump blackout event, foliage intersection fix, visual furniture/fixture wear.

## 2026-12-21 — Survivor Depth (verified and promoted)

- Real roster-based companion formation, curved movement trails, single-file queues through narrow doors and critical wounded companion retreat; explicit hold/stay/return preserved. No teleport, ammunition consumption while retreating, or artificial treatment.
- Three distinctive origin looks with 22 rendered bone-attached accessories (Mara's satchel and armband, Eli's work harness and tool pouch, Noa's scarf and survey equipment). Morgan retains the baseline. No repeated accessory duplication.
- Municipal pump blackout relief is triggered only by a genuine fuel depletion after actual municipal water flow. Radio/local call, physical finite fuel delivery, resumed actual service, one-time two skill points and persistent mission state.
- Removed foliage protruding through actual building footprints while preserving forest canopy. Render-only fixture marks reflect actual searched/open/empty/broken and stored item state, bounded per fixture and cleared during streaming.
- Full core checks; **194/194 EditMode + 9/9 PlayMode = 203/203 Unity tests**; **5/5 new and 62/62 prior native Mac gameplay scenarios**, all passing on first attempt. Actual screenshots and logs in Builds/Reports/Dec21-SurvivorDepth. Signed Mac candidate promoted; verified Living County rollback retained. Real saves unchanged.
- Next: fix cosmetic stale Clinic label when tracking another mission (noticed in pump map capture; objective and destination are correct), add Morgan's dedicated Willow Academy story, genuine community shortage relief, stronger acoustic infected behavior, exterior state-dependent weathering and remaining Vietnamese labels.

## 2026-12-21 — Mutual Aid & Final Roll Call (verified and promoted)

- Morgan now has his own Willow Academy personal story alongside the original shared tutorial. Actual principal key record, classroom release, real student-desk search and safe home report. All four character stories completed in native gameplay, with a real physical school-to-home route in the model. Each earns three points once; unselected pre-background saves retain original behavior.
- Community Aid arises only after actual sustained shortages at staffed outposts. Player or physical courier supplies are consumed by real residents, partial deliveries remain open, trust/morale reflect actual response, explicit pledges can expire with consequences, cooldowns suppress spam, and the first real fulfillment earns two points once. No invented supplies.
- Infected hear through actual separated architectural barriers with attenuation and uncertain, local source estimates for weak cues; loud signals remain effective, weather masking follows actual source/listener cover. Actual police floor geometry checked; no new infected.
- District facades have contextual old notices/signs, condition-aware scratches and separate barricade wear; true broken windows/doors show nonblocking edge remnants and paid repair restores appearance. Powered storefront lighting follows actual dusk/night and power. Render-only signs and marks stream/pool safely.
- Added 604 exact Vietnamese labels and 39 dynamic templates (727/728 audited generated player-facing strings translated; proper name Juniper intentionally unchanged). Numeric distance matching no longer mangles lookalike English words. User-entered callsigns and map pins now retain exact text while authored clues still localize. Fixed stale "Clinic" ring label on other missions.
- **210/210 EditMode + 10/10 PlayMode = 220/220 Unity tests, 70/70 distinct final native Mac scenarios, all first attempt on final build**; complete core model regression. Earlier camera occlusion/static-sign and variable-frame smoke fixture failures retained in Builds/Reports/Dec21-MutualAid. Actual VI screens, all four story completions, real community aid, facade and police acoustic scenarios verified.
- Signed candidate promoted; verified Survivor Depth app retained for rollback. Real saves unchanged. Next: actual post-raid repair, horde spacing, diverse infected apparel and readable paginated Journal.

## 2026-12-21 — Aftermath & Fallen Crowds (verified and promoted)

- True post-raid recovery call after actual physical raid damage to existing palisade and only after the wave ends. Actual chosen fence and map marker, finite paid repair by player or builder, local resident morale recovery, durable completion and no free skill or loot farming. Unrelated wear cannot create an event.
- Local infected crowd steering now separates overlapping moving infected within their original movement budget, preserves intent, physical collision, attack and siege behavior, and retains pressure through narrow doors. Real existing six-actor stack crossed the actual open shelter doorway; no added or teleported actors.
- Four deterministic civilian cloth/hair/denim profiles, role-specific school, detention, retail, officer/fire clothing and distinct existing infected variant palettes. Rendered role and identity remain consistent after streaming and pool replacement; restrained bounded trim, no new gameplay collision.
- Chronicle pagination shows four larger rows per page, expands automatically as new missions arrive. Radio records wrap at actual translated text height and accessibility size with scrollable pages, preserving all mission actions. Store lettering is now attached to its actual awning lip where street camera can read it; Vietnamese compass abbreviations while preserving typed names.
- Full core model pass; **219/219 EditMode + 11/11 PlayMode = 230/230 Unity tests; 74/74 unique native Mac scenarios passed first attempt on final build**, including actual repair, collision-safe crowds, diverse renderer rigs, journal, storefront, Vietnamese and community regression. First native build failed only because the standalone test referenced a private collision helper; corrected to actual public obstacles and retained logs.
- Signed candidate promoted; Mutual Aid rollback retained; real user saves unchanged. Next includes six selectable survivors and separate meal expiry, car damage and fair infected target commitment.

## 2026-12-21 — Six Paths & Survival Details (verified and promoted)

- Six selectable survivors with two compact readable character pages in English and Vietnamese. Inez Shaw (former Regent projectionist) has an actual showtime register, restored powered projector, real shutter and finite stage torch path. Calder Reed (former fire station responder) has actual dispatch, powered breaker/water main, tower dormitory release and finite rescue tool path. Both have distinct supplies, skill-by-use starting rank, tradeoffs, persistent identity and unique accessory cohorts. Older four origins and original IDs preserved. All six personal stories completed natively with one-time points and save integrity.
- Prepared meals independently retain freshness through real cooking, individual serving stacks, splits, lockers, vehicle trunks and drop/pickup. A new cooked meal cannot refresh older meals; stale and fresh consumption differ. Selected inventory displays mixed freshness and actual fresh-serving count in both languages. Legacy unknown-age meals remain present and stale, not artificially refreshed.
- Actual vehicle windows have intact/hairline/fractured/missing states tied to real damage and paid repairs. Real battery/light condition gates all visible lamp and beam illumination; broken glazing has only nonblocking edge remnants. Pooled rig cleanup verified.
- Ordinary infected commit briefly to a directly visible eligible target rather than oscillate between nearly identical distances; genuinely closer visible targets take precedence, lost direct sight uses existing last-sighting behavior. No new actors or extra perception.
- Verified actual translated long radio clues in paginated Journal, six character outfits and actual role story actions. Full core checks, **227/227 EditMode +12/12 PlayMode =239/239 Unity tests; 77/77 distinct final native Mac gameplay scenarios passed on first attempt**. Earlier obsolete outfit count expectation and native smoke naming collision retained in Builds/Reports/Dec21-SixPaths. Signed Mac candidate promoted; verified Aftermath rollback preserved, real user saves unchanged.
- Next: optional automatic physical relief shipments, two additional point-spend specialties, wind/rain boardwalk details, and fair companion threat communication.

## 2026-12-21 — Specialists & Living Relief (verified and promoted)

- Five permanent point-spend talents alongside the original three XP-by-use paths. New Endurance lowers actual sprint stamina cost by 5/10/15%; Scavenging lowers actual ordinary fixture search time by 7/14/21%, preserving finite loot, noise and cancellation. Shared finite currency, escalating 3/5/7 costs, no new XP inflation and old purchased ranks preserved. Dedicated bilingual specializations panel.
- Opt-in automatic community relief per actual claimed settlement, off by default. Preserves local reserve, healthy nearby helper and guard, radio/safe-gate prerequisites; physically dispatches real finite surplus from the settlement locker, never the player pack. Full destination holds actual cargo; arrival consumes supplies exactly; recall and cooldown suppress repeats, no reward at dispatch.
- Existing actual forest canopy and reeds gently move in dry/rain weather, boardwalk finishes follow calendar rain and residual pond level. Bounded local transforms, no fake traction/collision or resources, reduced-motion restores authored poses. Companion voices notify only about actual directly visible threats they can communicate, and frightened companions can request retreat without taking over existing orders or urgent needs.
- Full core regression; **235/235 EditMode +13/13 PlayMode =248/248 Unity tests; 82/82 unique native scenarios all passed first attempt**. Actual test of two real talent benefits, automatic finite relief route, real woodland wet/dry state, Vietnamese threat warnings. Observational 120-frame render samples in real hospital and rainy woodland on the user's Mac: both median 16.67 ms; p95 16.72 and 17.59 ms respectively. No universal hardware threshold or performance claim.
- Signed Mac candidate promoted; Six Paths rollback retained, real user saves untouched. Next: real medical appeal, visible actual service recovery, discovered-place map index, fair opposing physical staircase traffic.

## 2026-12-21 — Reclaimed County & Safe Passage (verified and promoted)

- Medical appeal arises from real sustained severe injury in a physically present joined resident. Radio or nearby reveal after ten game minutes; actual injured resident map destination. Physical existing finite treatment or real staffed medic/clean-water triage may stabilize, untreated actual death/natural recovery/withdrawal remain distinct. No additional actor, free healing, item or skill reward.
- Actual operating Mercy clinic and municipal pump have small weathered noninteractive indicators for claimed/unpowered, powered but blocked, and ready services. Real breaker, generator fuel, security and staffing conditions determine display. No new lights, stock or collision; original render visibility/pooling preserved.
- Optional Known Places sidebar lists only actual discovered world landmarks, claimed bases, visible couriers, existing objectives/field leads and map notes. Selecting merely centers the map; never changes active tracking/visits, reveals hidden places or translates typed labels. Bilingual paged list, normal note tools retained.
- Opposing actors on the same real stair pair wait/yield physically, preserving player control, existing attacks, same-direction movement and in-flight save positions. Existing player exit safety radius retains priority, bounded local yield search respects actual walls and fitting collisions. 72 NPC/NPC plus 72 resumed player/NPC opposing direction fixtures across all 36 authored pairs passed; actual Mercy crossing and existing native stair regression passed.
- Full core checks; **249/249 EditMode +14/14 PlayMode =263/263 Unity; 85/85 unique native Mac scenarios passed** (84 first attempts, Shade flashlight check passed on retry then three separate confirmation runs on the exact signed candidate). That intermittent native assertion is preserved in Dec21-ReclaimedCounty and next test runner has guarded actual input/real shield observation; no gameplay bypass. Real medical, map, stairs and recovery visual scenarios all passed first attempt.
- Signed Mac candidate promoted; verified Specialists rollback retained, user saves unchanged. Next: grounded flight story/report choice, existing rechargeable game-only sound lure, real wet urban finishes and known-objective index.

## 2026-12-21 — Grounded Flight & Quiet Streets (verified and promoted)

- Optional grounded flight relief begins only from the existing actual powered evacuation broadcast. Existing cabin manifest, cockpit release and true recorder evidence, finite cabin bandages and actual cockpit medical kit. Return to a safe claimed depot, choose file without donation or transfer one real bandage into the local actual locker. Persistent once-only resolution, no additional loot or skill reward. Original airfield puzzle and marker remain intact.
- Ordinary reachable idle game radios now have an optional finite battery-powered sound distraction. It spends one actual cell and creates temporary delayed sound cues from that fixture/floor, follows existing fair hearing priority, does no damage or extra actor spawn, and can be stopped without refund. Existing mission radio actions remain unchanged.
- Existing actual shared road/pavement textures become wet during actual calendar rain, recover through a bounded damp period, and restore their original dry finish. No new collision, traction, lights, per-frame surface scans or gameplay effects.
- Optional Open objectives list in the Journal shows genuinely known active or return-ready events, urgency and tracked state; opens the existing notebook page without automatically changing the player's tracked target. Hidden/unheard/closed calls excluded. Grounded flight included only after actual broadcast. Added player guide linked from README.
- Full model regression; **262/262 EditMode +15/15 PlayMode =277/277 Unity tests, 89/89 unique native scenarios passed** (88 on first attempt, one intermittent forest board-gathering input assertion passed on retry and three same-build confirmations; logs retained). Previously intermittent Shade input scenario passed with guarded actual F-key and actual response, not a gameplay bypass. Actual performance sample median 16.70/16.67 ms hospital/rainy woodland in this build (observed on this Mac).
- Signed candidate promoted, Reclaimed County rollback retained, real save files untouched. Next: garment condition and real cloth mending, actual wet-clothing visuals, closed curtain visual-only stealth and transparent earned/spent skill-point ledger.

## 2026-12-21 — Weathered Survivors & Quiet Windows (verified and promoted)

- Real worn garment condition changes protection after actual accepted bites, exposure and wading. Safe cloth repairs consume finite supplies, never restore unrelated items. Origin garments visibly change between dry, damp and soaked from actual wetness, without replacing the chosen outfit.
- Actual paired window curtains provide independent visual concealment for humans and infected when closed over an open/broken window, without blocking sound, walking or projectiles. Existing remembered sightings are not erased. Real previously authored geometry and collision remain unchanged.
- Record's bilingual point ledger shows exactly which actual discoveries and mission completions granted each finite reward, and the purchased ranks/costs. Reading does not change tracking, progression or currency.
- Full model regression; **276/276 EditMode +16/16 PlayMode =292/292 Unity, 93/93 distinct native Mac scenarios passed on their first attempt**. Previously intermittent forest interaction now uses bounded actual E input observation; passed on first attempt. Signed tested candidate promoted; Grounded Flight rollback retained, real user saves untouched.
- Next: six playable character wardrobe previews, once-only recovery charter from real world milestones, progressive actual construction and physical resident heat detours.

## 2026-12-21 — Recovery Charter & Survivor Preview (verified and promoted)

- Actual recovery milestone offers a one-time safe home radio charter, mutual aid or local refuge. The recorded summary is based on real district services, residents, claims and trust, includes the chosen origin's personal reflection, and stays historically accurate if the continuing world later deteriorates. It is not a game over or free bonus.
- Six actual animated character wardrobe previews, including their relevant personal background and distinct starting kit. Preview never chooses a character, changes their name, or creates a save until explicitly selected; closing or switching restores the normal rig.
- Four actual construction facilities show paid work stage foundation, frame, final fit and completion; damaged fences reflect their health and real paid repair. Actual residents avoid existing burning wreck heat by physically following bounded clearance routes, retaining their orders.
- Full core regression; **286/286 EditMode +17/17 PlayMode =303/303 Unity tests, 97/97 distinct native scenarios passed first attempt on the final corrected signed build**. Original standalone compilation had a test-local name collision; an earlier signed candidate had two native virtual J-key assertions fail twice. Both resolved by smoke-only name/focus corrections, ordinary gameplay input settings unchanged. Original logs retained; corrected candidate ran all 97 cases. Actual user saves untouched; Weathered Survivors rollback retained.
- Next priority from owner: improve the actual character mesh, faces, hair, materials and presentation; then continue resident relationships, weather behaviors and further world storytelling.
