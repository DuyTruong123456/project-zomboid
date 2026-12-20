# Greywood gameplay sprint

Requested December 20, 2026 at 18:18 Vietnam time. Stop on the user's first stop instruction, or at 22:18:34 Vietnam time (15:18:34 UTC). Implement playable changes; tests are a release gate, not the output. Keep the standard Mac build playable throughout and promote only tested candidates. Preserve save IDs, old saves, and a rollback copy. No publishing. The user's follow-up prioritizes features, richer details, and realistic gameplay or bot behavior.

## Delivered
- 18:19: Promoted [Alderbreak Forest and Reedwater Pond](Reedwater.md), its ranger cabin and three infected variants. Core, 43 Unity tests and both standalone Mac smoke passes succeeded. Previous player retained in Builds/Verified.

- 18:24: Promoted three [field leads](FieldLeads.md) and infected perception/search improvements. Strong sounds now hold attention against incidental footsteps; rain masks marginal outdoor steps, and infected pause to look around the last known location without tracking through cover. Core, 46 Unity tests and all three standalone Mac smoke checks passed. The tested Reedwater-only app is retained in Builds/Verified.

- 18:26: Promoted the scrap diversion. Aim and press **Y** to spend one scrap; walkers investigate the landing instead of the player. Near walls the throw is clipped, and a water landing is quieter. Core, 46 Unity tests, actual Mac Y-key standalone smoke, and the field-leads/infected regression passed. Previous field-leads build retained for rollback.

- 18:40: Promoted [two roadside encounters](RoadsideEncounters.md): rain pushes infected under the lodge overhang, and a dusk wind chime can be muffled before it attracts more infected. Both have one-time rewards and save-safe persistence. Core, 48 Unity tests, and four standalone Mac checks passed. The distraction build is retained as a fallback.

- 18:42: Promoted [companion behavior](CompanionTactics.md): allies hold their fire, take a safe step when orders permit, make room when cornered, and return to their assigned watch post. Core, 50 Unity tests, and five standalone Mac checks passed. The previous roadside build is intact for rollback.

- 18:45: Promoted [wet-weather survival](WeatherExposure.md). Coat and boots reduce exposure; rain and wading soak the survivor; real overhead shelter, indoors, and a camp stove help. Chill affects stamina recovery but has no direct damage. HUD and stove controls have English and Vietnamese labels. Core, 52 Unity tests, and six standalone Mac checks passed. The previous companion build is retained.

- 19:08: Promoted [physical crew scavenging](CrewSalvage.md). Seven marked caches are finite and shared by player and crew; the worker walks the actual route, carries a visible load, returns to deposit, and can lose recoverable cargo. Paths now give active fires and walls sensible clearance. All seven return routes passed with default fires active. Core, 54 Unity tests and seven standalone Mac checks succeeded. The weather build is retained.

- 19:11: Promoted [responsive wildlife](CrowRoosts.md). Animated flocks at the forest, pond, Mercy approach and police yard scatter away from loud sounds, approaching survivors and infected. They can serve as indirect clues rather than a magic enemy marker. Core, 55 Unity tests and eight standalone Mac checks passed. The crew-salvage build is retained.

- 19:14: Promoted [wound condition and infirmary care](WoundCare.md). Bites leave lasting condition; armor, soaked clothes, dressing, fever and equipment now affect recovery. Bandage, salve, med kit and a camp aid station have distinct benefits; earlier saves preserve health and bleeding. Core, 57 Unity tests and nine standalone Mac checks passed. The wildlife build is retained.

- 19:37: Promoted [persistent security alarms](SecurityAlarms.md) at Mercy Hospital and the police station. Opening secure areas creates periodic local infected cues and flashing red beacons; cut power temporarily or permanently isolate the system at its wall panel. No extra spawns, stable story IDs and older-save silence. Core (5590/5590 reachable interactions), 59 Unity tests and eleven standalone Mac scenarios passed. The wound-care build remains available.

- 19:41: Promoted [woodland resource runs](ForestGoods.md): three regrowing herb patches, two finite piles of trail boards, and drawing untreated pond water from the actual boardwalk. Visible gathering uses E, takes time, and cancels cleanly on movement or danger. Resource state persists and connects to salve crafting and camp water treatment. Core, 61 Unity tests and twelve standalone Mac scenarios passed. Security-alarm build retained.

- 19:45: Promoted [two additional urban infected](UrbanInfected.md): pale-gowned Ward Drifters with a short startled rush and hooded Listeners with weaker sight but stronger hearing. Existing hidden occupants in Mercy and police detention now use the new types; the armored officer and earlier forest variants remain. Core, 63 Unity tests and thirteen standalone Mac scenarios passed. Woodland goods build retained.

- 19:54: Promoted [Foxglove campsite](Foxglove.md), a new named forest destination with a supply hut, accessible tents/rainfly that genuinely keep rain out and cut away for visibility, a finite first-aid chest, a bounded Bramble/Listener encounter, and a fourth replay-safe field excursion. Old positions in new collision areas recover safely. Visual refinements and final full verification complete: 217 county parcels, 216/216 doorsteps, 5600/5600 interior approaches, 65 Unity tests, fourteen Mac smoke scenarios. The previous urban-infected build is retained.

- 20:07: Promoted [player practical skills](PlayerSkills.md). Trailcraft, First aid and Workshop naturally improve through meaningful actual actions and grant capped, practical benefits. The Survivor screen shows ranks, earned XP and benefits; failed actions do not generate XP. Old saves begin at rank zero. Core, 67 Unity tests and fifteen standalone Mac scenarios passed. The campsite build is preserved.

- 20:13: Promoted [resident development](ResidentDevelopment.md). Productive duties teach skills up to rank three, preserving innate specialties. Exhausted or needy workers physically return to shelter, wait if an entrance is closed, consume actual camp stores, and resume their assigned job after recovery. Travel companions don't gain phantom rest. Wellness and learning save normally. Core, 69 Unity tests, sixteen standalone regression scenarios and the legacy camp/outpost walkthrough passed. Player-skill build retained.

- 20:17: Promoted [Sawtooth freight yard](RailYard.md). Distinct rail tracks, wrecked boxcar, trolley and working red/green signal transform the distant workshop into a new fuel-recovery outing. Manifest and electricity are required, the first relay repair costs one scrap, the chest is finite, and a fifth repeatable journal report rewards fuel without refilling the crate. One-time infected group and collision-safe old saves. Core (5602/5602 interior routes), 71 Unity tests and seventeen standalone Mac scenarios passed. Resident-development build retained.

- 20:24: Promoted [pond fishing and cooking](Fishing.md). Craft a reusable fishing rig at camp, cast from the far boardwalk with a visible rod and float, and carry distinct raw fish back for cooking at ovens or the camp hearth. Movement/danger interrupts casting; full packs do not waste a catch, and the catch limit persists per game day. Trailcraft helps and camp cooks use actual fish. Core, 73 Unity tests and eighteen standalone Mac scenarios passed. Previous rail-yard player retained.

- 20:37: Promoted [Orchard swap](OrchardTrade.md). Rowan is an independent physical civilian NPC who trades only in dry daylight and retreats from visible infected. A real stall and orchard trees, four finite daily offers (including fish), atomic backpack exchanges, persistent stock, map discovery and English/Vietnamese interface. Core, 75 Unity tests and nineteen Mac standalone scenarios passed; the fishing build is retained.

- 20:42: Promoted [Foxglove field camping](FieldCamp.md). The cold fire ring is now an actual wood-fueled fire with animated flame, light, rain-dependent fuel use, night sound cue, warming, outdoor fish cooking and extinguishing. Both tents support timed, interruptible rest at a real hunger/time cost. Core, 76 Unity tests and twenty standalone Mac scenarios passed. The barter build is retained.

- 20:46: Promoted [independent civilian behavior](MerchantBehavior.md). Infected actually choose the nearest visible survivor including Rowan, who flees toward safer positions, suffers injuries, recovers at a refuge, accepts real bandage aid and can die permanently. Health and closure persist; no camp roster expansion. Core, 78 Unity tests and twenty-one Mac standalone scenarios passed. The camping build is retained.

- 20:51: Promoted [directional infected stealth](InfectedGaze.md). Calm normal infected now have visible persistent gaze, notice nearby peripheral movement and close rear approaches, but permit a genuinely quiet crouch behind them. Strong accepted sounds turn attention; normal standing, flashlights and pursuit retain danger. Core, 79 Unity tests and twenty-two standalone Mac scenarios passed. Merchant behavior build retained.

- 20:55: Promoted [Trail guide](TrailGuide.md), nine discoverable optional outings with localized practical tips, actual reachable targets, HUD distance and bearing, map centering, guide state persistence and clean restoration of story tracking. It does not bypass any main story or field lead. Core, 80 Unity tests and twenty-three Mac standalone scenarios passed. Directional stealth build retained.

- 21:01: Promoted [night infected processions](NightProcessions.md). Two dusk/night groups of varied infected physically traverse roads east of Mercy hospital and south of the police station, respond to perception and sound, then resume after search. Safe offscreen spawning, bounded daily population, no repeat live groups, persistent heading, route and sightings. Core, 81 Unity tests and twenty-four Mac standalone scenarios passed. The trail-guide build is preserved.

- 21:08: Promoted [Night watch survey](NightWatch.md), sixth optional journal lead. Crouch, hold still, keep light off and actually observe two living route members continuously (either Mercy or police road); visible progress resets on interruption. Return to shelter for six real rounds and Trailcraft XP, replay-safe day and save behavior. Core, 82 Unity tests and twenty-five Mac standalone scenarios passed. The roaming-group build is retained.

- 21:13: Promoted [orchard fruit](OrchardFruit.md). Three real trees with two harvestable apples each, timed cancellation/full-pack safety, visible depletion/regrowth, map markers, new edible inventory item (index 27) with own baked icon and world prefab, and resident fallback nutrition. Core, 28 catalog pairs, 84 Unity tests and twenty-six Mac standalone scenarios passed. The Night Watch build is preserved.

- 21:18: Promoted [morning mist](MorningMist.md). Locally drifting dawn fog at pond, forest and farms reduces outdoor infected sight and torch range but not sound; soft ground wisps, localized HUD label and clear noon. Improved orchard branches, leaf crowns and actual standing hand-reach when picking. Core, 85 Unity tests and twenty-seven Mac standalone scenarios passed. The orchard build is retained.

- 21:25: Promoted [Night Shade](NightShade.md), sixth additional infected variant: dark plum courier outfit, raspy sound, sight/rush advantage when a survivor turns away in darkness and a brief directional flashlight recoil with cooldown. One bounded woodland night encounter and member of the Mercy procession. Accurate named locality in HUD/map, guidance in journal. Core, 86 Unity tests and twenty-eight Mac standalone scenarios passed. Previous mist player retained.

- 21:30: Promoted [Mire Crawler](MireCrawler.md), seventh additional infected variant and separate bounded shallow-water encounter. A muddy reed-covered crawler hides in the fringe, moves faster through actual shallows, slows on land/boardwalk, splashes as it moves and drains stamina during a water grab. Deep water still blocks it. The guide describes the choice. Core, 87 Unity tests and twenty-nine Mac standalone scenarios passed. Night Shade build retained.

## Sprint stopped by owner at 21:36 on December 20

- Last fully verified standard Mac player: **Builds/After the Fall.app** (Mire Crawler release, 87 passing Unity tests, 29 passing standalone Mac scenarios and 5,602/5,602 interior routes).
- The companion needs source changes were implemented before the stop. In the separate **Builds/CompanionNeedsCandidate/After the Fall.app**, core checks, 81 EditMode + 7 PlayMode tests and the actual companion-specific standalone smoke passed. The full regression run was stopped with the owner's request; the candidate was deliberately not promoted. Reports: Builds/Reports/CompanionNeeds.
- No new implementation, build or tests after the stop. No user save slots changed. All prior verified players and source changes retained. The scheduled sprint is paused; no automatic continuation.
- If the owner later requests continuation, finish the CompanionNeeds candidate regression and promote only if passing. Independent rescue remains a plan, not a delivered feature.

## Work order
1. Infected perception and searches: keep the strongest audible cue, investigate where it happened, pause and sweep after losing line of sight, and give up if a route is blocked. Improve the animation cues so players can tell what the infected are doing. Primary pass is implementing this first.
2. Optional field leads: give the journal outings tied to named places with callsigns, visible progress, replay-safe rewards, and a real return-to-base step. Keep the original story and track both separately. Add an outing with a meaningful terrain or enemy choice rather than a basic collect marker.
3. More varied county events: use weather, time, or recent noise to seed bounded encounters and stories. Support counterplay and prevent repeat spawns on reload.
4. Camp and scavenging payoffs: let exploration support practical shelter choices and residents. Favor stronger existing systems over disconnected menus.
5. Polish based on gameplay evidence: clearer navigation and journal hints, readability in dim scenes, better local ambience, and a final back-to-back play check.

Log each verified batch here with build, checks, costs or tradeoffs, and an actionable next step. If time is short, leave a passing player and document unfinished experiments instead of replacing it.

## 23:06 — Physical stair traversal and long-term roadmap (new owner request)

- All 36 connected flights can be walked in either direction using normal movement. Pause and reverse midway; vertical elevation changes continuously and floor state changes at arrival. Save/reload restores the stair position. Context-assisted traversal retained, and ordinary E interaction points players to walking.
- Same treads on both cutaway floors, upper-floor opening through foundation and landmark tile overlay, continuous supported handrail and HUD guidance. Actual Mercy Hospital keyboard ascent, pause, upper landing and descent captured in Builds/Reports/PhysicalStairs.
- Core checks, 82 EditMode and 7 PlayMode tests, 36 Mac standalone scenarios completed (distraction keyboard smoke initially failed, then passed on isolated retry). Includes completed companion needs regression. Old Mire Crawler standard release backed up in Builds/Verified/After the Fall - Before Physical Stairs.app.
- Promoted Builds/After the Fall.app after checking no game was running. No user saves changed.
- Full world atlas generated from exact county coordinates: Builds/Reports/CountyOverview/Greywood-full-map.png.
- The supplied eight-stage roadmap is now maintained in GAME_VISION.md, SYSTEM_ARCHITECTURE.md, FEATURE_ROADMAP.md, IMPLEMENTATION_STATUS.md, TECHNICAL_DEBT.md, PERFORMANCE_REPORT.md and CHANGELOG.md under Docs. Next priority: shared multi-floor navigation for companions and infected; current flight traversal is player-controlled, not general AI stairs.

## 23:20 — Physical companion/infected stairs and horror launcher icon

- Added saved StairTransit state for nearby pursuing infected and following team/escort survivors. Agents physically navigate the source-floor obstacles, queue on the shared stairs and change floor only at clear landing; strong local sound draws aware infected across a paired floor. Waiting next to an infected on the steps can cause a bite. Reversal retreats nearby followers; closed doors block the route. Companion save/reload resumes exact stair progress.
- Fixed classroom corner path by exact swept collision, then throttled blocked path searches (8 infected / 300 core frames: 726.21 ms → 60.30 ms). No claim of generalized multi-building AI or full in-stair combat.
- New 1024px original scary game icon, installed across build settings. Mac packaged PlayerIcon.icns and Info.plist verified. Android/iOS set in shared builder but not packaged this batch.
- Full core checks, 86 EditMode + 7 PlayMode tests and 37 Mac standalone scenarios completed. Actual Mercy companion/chase screenshot captures in Builds/Reports/StairAgents. Standard Mac release promoted after checking no game active; previous standard release stored in Builds/Verified/After the Fall - Before Stair Agents.app. No real saves changed.
- Roadmap next: bounded persistent district population migration using real unique living infected, coarse offscreen updates, audible pressure, no visible teleport/reinstantiation, durable save state and performance gates. Then independent rescue events and consequences.

## 23:40 — Living district migration and readable map

- Existing baseline outdoor infected migrate toward louder adjacent districts on actual swept road-intersection routes; no replacement spawning. District pressure decays over simulated time, quiet night crowd imbalances may allow limited drift, and real encounters interrupt the route. Route coordinates, progress, disturbance and identities persist across saves. Offscreen coarse movement is bounded and hands off to ordinary active AI at 24 m.
- Historical pulse processing supports sleep without decay-first errors; 8 outdoor infected in an eight-hour isolated core benchmark, six reached noisy Greywood and all 8 remained unique, 5.70 ms model time. Parking obstacles block coarse routes; no visible teleport. Unvisited populations and wider authored groups remain future work.
- Map district names now render over footprints and the disturbance status appears in the survey; captured actual noise map and road migration in Builds/Reports/RegionalMigration.
- Core checks, 90 EditMode + 7 PlayMode tests, and 38 standalone Mac gameplay scenarios completed. Scrap smoke initially failed in both candidate and earlier stable release; isolated test mouse and simulation-impact polling corrected the unrelated harness flaw, and targeted/remaining regressions passed. Logs preserved.
- Candidate promoted to Builds/After the Fall.app after checking no user game running. Prior standard Mac player preserved in Builds/Verified/After the Fall - Before Regional Migration.app. Older saves unchanged.
- Next: real independent wilderness survivor rescue, actual aid and escort, urgency and community integration.

## 23:54 — Wilderness survivor and community consequences

- Nora is an additional real survivor (append-only ID 9), injured at Foxglove hut. A local distress cue opens an eighteen-game-hour treatment window. She can be lost if ignored or injured by nearby infected. Aid consumes a real bandage or medical kit. She then physically follows along the forest trail to the chosen claimed settlement, joins its roster and brings a genuine Scavenger profession; no actor teleportation.
- Actual test walked the route from hut through the blazed trail to Reedwater ranger cabin with Nora joining at the entrance. E dialogue/roster, bandage consumption and ranger arrival captured in Builds/Reports/WildernessRescue. Save migration from the previous nine-survivor schema, wound persistence and threat logic tested.
- Core checks, 94 EditMode + 7 PlayMode tests and all 39 Mac gameplay scenarios passed. Standard Mac build promoted after checking game idle, previous migration release backed up in Builds/Verified/After the Fall - Before Wilderness Rescue.app. No real saves changed. Existing icon still packaged.
- Next: real regional infrastructure and connected settlement water network, requiring functioning pump, radio, secured source, resident duty, powered generator and finite destination capacity. Consequences should alter resources and noise, not be disconnected progression counters.

## 00:03 on December 21 — Functional municipal water grid

- Radio and restored Pump house, a secured claimed source, working generator with fuel, healthy assigned Water specialist physically at controls, and absence of nearby infected are real requirements. Nearby claimed settlements with tanks can install a 2 scrap + 1 wood link. Source and connected receivers share 2 + Water skill raw liters/hour round-robin, capped by actual tank capacity; existing purification/fuel and staff-needs systems remain relevant.
- Working pump adds regional noise, source outage stops delivery, and successful operation adds worker skill practice. Links, partial work/cursor, and daily liters persist; no duplicate clean water or free infinite supplies. Six powered hours model benchmark: 18 L municipal water delivered, fuel at zero, district pressure 23.2, 5.97 ms model time.
- Actual Mac Food & water panel shows connection and outage, finite delivery and setup. Core, 97 EditMode + 7 PlayMode and all 40 standalone Mac scenarios passed. Promoted standard Mac release; previous wilderness rescue app stored in Builds/Verified/After the Fall - Before Municipal Water.app. No real saves changed.
- Next milestone: NPC trust, voluntary finite mutual-aid delivery, durable trade consequence, and distinctive hiker appearance.

## 00:11 — Persistent trust, mutual aid and distinct survivor detail

- Rowan now gains bounded personal trust via actual barter or medical aid once per day. After familiarity, the optional one-time relief request uses two clean-water items and one bandage, returns real fuel, and permanently lowers his food barter from two scrap to one while retaining the daily stock gate, injury/danger/daylight and atomic pack checks. This connects the water/purification and generator systems to NPC relationships rather than an isolated XP meter.
- Nora uses distinctive teal outdoors clothing and state-dependent treated dressing; an untreated wounded pose communicates urgency. Actual trade request/discount and forest rescue captures in Builds/Reports/MerchantTrust.
- Core regression, 100 EditMode + 7 PlayMode tests and 41 Mac standalone scenarios completed, promoted standard Mac release; old municipal water app kept in Builds/Verified/After the Fall - Before Merchant Trust.app. User saves untouched.
- Next: finite real companion passenger seats and physical boarding/exit with safe transport, especially for the wilderness rescue path. Then deepen district recovery and independent relationships.

## 00:23 — Companion vehicle passengers

- Companions and escorts walk to actual separate car doors, board over time and ride in real finite seats. Wait for followers or explicitly leave them behind; saves retain ride progress. Safe exit checks world obstacles, player, infected and other actors. Occupants may sustain crash damage or attacks through a smashed window.
- 105 EditMode + 7 PlayMode tests, full core regression and all 42 standalone Mac scenarios passed. Screenshots in Builds/Reports/Passengers. Promoted Builds/After the Fall.app, previous merchant-trust build retained. No real saves changed.
- Next milestone underway: persistent survivor wounds and bleeding, finite field treatment and physically staffed aid stations. 109 EditMode + 7 PlayMode passed; candidate needs standalone verification.

## 00:29 — Survivor trauma and real medical triage

- Durable wounds and bleeding are caused by actual infected attacks, passenger damage and raid injuries; untreated bleeding can kill. Finite bandages, salve and kits, real wound state and visible dressing, slower weakened companions, physical patients approaching staffed aid stations and actual supplies/water consumption. Existing prior work resumes after stabilization.
- 109 EditMode + 7 PlayMode tests, complete core regression and all 43 standalone Mac scenarios passed. Promoted standard Mac release, former passenger build kept with rollback. Screenshots in Builds/Reports/ResidentTrauma. No actual player saves changed.
- Next: Mercy Hospital recovery/finite powered medical crafting, already implemented and undergoing verification.

## 00:36 — Mercy Hospital medical hub

- Actual hospital recovery quest now connects reception pass, ICU breaker, pharmacy release, alarm isolation, claimed and secured premises, assigned medic and a generator. A paid installed workbench turns actual finite cloth, herbs and clean water into bandages and salve after one hour of real powered work; patient care remains priority, outages pause, and full inventory holds completed output atomically.
- 113 EditMode + 7 PlayMode, full core regression, 44 unique standalone Mac scenarios verified. An intermittent journal input failure passed isolated retry, logs retained. Standard Mac release promoted; prior trauma app rollback saved. Actual screenshots in Builds/Reports/MercyClinic. No production saves modified.
- Next: persistent weather-reactive pond waterline and mud, then sustained infected pressure on physical doors/windows.

## 00:42 — Living Reedwater pond

- Weather accumulates water and evaporation changes the actual shoreline. Wet fringe, mud, traversal speed, sound, wetness, tire grip, fishing timing and water-adapted infected movement follow the same persistent model. Dynamic 3D shore, sign, HUD and map; the pier and deep collision remain safe and fixed.
- 116 EditMode + 7 PlayMode, complete core checks and all 45 standalone Mac scenarios passed. Standard release promoted and previous Mercy hub retained with rollback. Actual low/high water and flooded-fringe captures in Builds/Reports/PondHydrology. No user saves modified.
- Next: infected door/window structural sieges, reinforcement/repair, and actual forest wildlife.

## 00:49 — Physical infected structural attacks

- Pursuing infected use actual sound and sight, reach a blocked ordinary passage, steadily damage separate barricade and door/window integrity, and use the opening only after it genuinely breaks. Brutes and groups have different pressure, attention can expire, and players spend actual wood/scrap to reinforce/repair. State, feedback, collision and save/load are integrated.
- 122 EditMode + 7 PlayMode tests, full core checks and every one of 46 standalone Mac gameplay scenarios passed. Actual Mercy horde breach screenshots in Builds/Reports/PassageSiege. Promoted current app, retained previous pond release, no real saves touched.
- Next: living forest wildlife and a finite venison loop, plus real supply couriers for regional settlement logistics.

## 00:57 — Living forest wildlife and settlement courier routes

- Real finite deer herd with local movement, noise flight and last-observed tracks. Scoped explicit hunting, tool durability, timed finite venison harvest, one-day carcass freshness and actual cooking at a kitchen, camp stove or field fire. Reproducible local model/icon, append-only item ID.
- Finite source-to-destination settlement deliveries with an actual worker, collision-checked roads and fine routes, physical local and bounded offscreen travel, save/resume, recipient capacity, recall/return and actual hostile risk. Radio map and logistics panel reflect the resident and cargo.
- 131 EditMode + 7 PlayMode, full core and 48 unique standalone cases verified. Standard release promoted, earlier structural siege build backed up; smoke archives include isolated retry and corrected wild-deer sightline. User saves untouched.
- In progress: articulated deer, courier parcel/route map, route rejoining and smoke input isolation; then real guard watch reconnaissance.

## 01:05 — Wildlife and courier detail polish

- Dedicated articulated deer rigs, grazing and faster fearful gait, individual size and antler detail. Real visible supply bundles, loaded walking penalty, live dotted route on radio map, and tested physical rejoining between local walking and saved/remote simulation. Smoke keyboard now uses a separate explicit virtual device.
- 131 EditMode + 7 PlayMode, full core and all 48 unique standalone scenarios passed, with one initial stairs input retry documented. Actual screenshots in Builds/Reports/WildlifeCourierPolish. Current app promoted with prior release retained. No user saves changed.
- Next: actual guard sight reports, radio requirements and weather-limited awareness; finite physical raiding waves from living materialized infected.

## 01:15 — Real guard watch and finite physical raids

- Healthy assigned sentries scan actual infected with range, geometry, darkness/rain and beacon constraints. Local/broadcast directional reports, clear status, time and map/roster cues come from the real actors.
- Default dynamic waves select two to four existing baseline infected, physically route them to the gate, and resolve actual defender damage, finite fences/door layers, and real stores loss. Empty populations cannot create phantom attackers; local structural combat and bounded offscreen casualties integrated.
- 137 EditMode + 7 PlayMode, full core and 50/50 unique Mac standalone scenarios passed. Current Mac app promoted, previous polish release retained. Actual wave approach and aftermath captures in Builds/Reports/GuardPhysicalRaids. No user saves changed.
- Next milestone verified below.

## December 21 — Reserve population and regional recovery
- Actual finite previously unvisited district populations mobilize when significant nearby noise warrants it; no duplicate identities on later discovery. Existing save compatibility retained.
- Journal Recovery and radio map tiers derive from real security, staffing and services including recent logistics. Completing the original story plus stabilizing three districts provides a longer-term goal.
- 143 EditMode + 7 PlayMode tests, full core and 52/52 unique standalone scenarios passed; three intermittent interaction fixtures passed isolated/comparative retries, failure logs kept. Standard app promoted, prior verified app preserved; no user saves touched.
- Source and assets published to the owner-requested GitHub repository; generated builds and caches excluded.
