# After the Fall — player guide, December 21

This is a spoiler-light guide to the verified Mac game. Open `Builds/After the Fall.app`. Keep an existing save slot if you want to continue it; a new background only applies when you start a new game. Choose English or Tiếng Việt in the main/pause language setting. The current Mac milestone and exact verification results are recorded in [CHANGELOG](CHANGELOG.md).

## Choose a story and a playstyle

There are six starting backgrounds. All begin at the Greywood shelter and can follow the shared county story; each also has an optional personal chain connected to existing places:

- **Morgan**, the county survivor: a balanced start and the final roll call at Willow Academy.
- **Mara Bell**, clinic aide: first-aid experience and more medical supplies, with a personal trail to Mercy Hospital.
- **Eli Mercer**, rail technician: workshop experience, scrap and planks, with a story at Sawtooth freight.
- **Noa Vale**, forest surveyor: trailcraft experience and a wilderness kit, with a route through Reedwater and the ranger's notebook.
- **Inez Shaw**, projectionist: workshop experience and batteries, with a story in Regent Cinema.
- **Calder Reed**, fire responder: care experience and medical/water supplies, with a story at the fire station.

The personal stories reward three skill points once when you return safely and file the actual report. The map and Journal's Personal page help follow the next real step. You can still discover and complete the shared campaign with any survivor.

## Skills and progression

Open **H → Skills** (Nhân vật → Kỹ năng). Discover real districts and landmarks to earn skill points; actual completed missions and filed reports award more. Revisiting, reloading or merely selecting a mission does not give extra points.

The original three skills (Trailcraft, First Aid, Workshop) still improve through meaningful use. Spend the same finite point balance on permanent talents, including Endurance and Scavenging in the Specializations tab. Endurance lowers sprint stamina expenditure; Scavenging reduces actual timed container search duration without changing loot. Each path has three capped ranks, costing 3, 5 and 7 points. Choose the builds that suit how you play.

## Read the changing world

Open **J** for the Journal, **M** for the county map. The Chronicle's pages contain both the shared story and triggered events. The map's Known places tab only shows places you actually know, applicable active targets, your camps and notes; selecting a place centers the map without changing your objective.

- Medical and community calls arise from real resident problems. A starving community needs finite food; a thirsty one needs clean water. A severely injured resident must actually be treated. Supplying a settlement or running a real courier consumes actual stock.
- Automatic relief is **off by default**. It can be enabled separately at a safe claimed settlement. The policy leaves local food/water reserves, requires safe gates and a healthy helper, and sends a real courier rather than transferring cargo magically.
- Pump blackout calls require that the water network really ran out of fuel. Bringing fuel alone is not the end: real water service must resume.
- Roadside distress uses actual injured or lost couriers. Post-raid recovery uses actual damage after an existing raid.
- The grounded flight story starts at the genuinely powered airfield evacuation radio. Follow the original cabin and cockpit, recover finite evidence and supplies, and choose whether to file the report alone or deposit one real bandage at a safe claimed settlement. The open-objectives list in the Journal can open already-known active missions without changing which one you track.
- A recovered hospital or pump displays its actual current condition; a powered but blocked service is not ready.
- Rooftop/floor movement and NPC following use real continuous staircase movement. If opposing stair traffic blocks a narrow flight, wait or step back so the incoming actor can leave its landing. You do not need to teleport between floors.

## Survival and exploration tips

- **Tab** opens the pack; **E** uses the focused nearby object and **Q/More** opens its other actions. Search an actual container before taking its finite contents.
- Prepared meals age individually. Old meals do not become fresh when you cook a new one. Inspect freshness before eating or shifting food into lockers and vehicles.
- The companion formation keeps teammates physically nearby. If someone warns you about a real infected around a corner or asks to retreat, pay attention. Wounded followers may physically fall back; treat them with your actual supplies.
- Rain and pond conditions change over time. Get indoors or dry off after exposure; a wet wooded shoreline and muddy paths can affect movement. Reduce motion / economy settings reduce purely decorative wind movement. Streets stay visually damp for a while after actual rain.
- A reachable ordinary idle radio may be used as a temporary, non-damaging **battery lure** through its optional action menu. It spends a real battery and draws existing infected with game sound; normal emergency broadcasts remain separate.
- Windows and doors can actually break, and boarded passages have separate condition. Real repairs require resources; broken vehicle windows and lights reflect actual condition too.
- A settlement's infrastructure and residents must be maintained. Recovery is a continuing simulation, not a static map label.

## Mac controls

| Key | In-game use |
|---|---|
| WASD | Movement; walk normally into real stairs and reverse if needed |
| Shift / C | Sprint / crouch (see live Controls for alternatives) |
| E / Q | Interact / other available actions |
| Tab / M / J / H / N | Pack / map / journal / survivor / camp |
| F | Toggle carried light |
| V / Y | Push / game-only scrap distraction |
| X / 1 / 2 / 3 / 4 | Swap held item / quick game slots |
| R | Reload or vehicle ignition, according to context |
| Escape / F5 | Pause / save |

Check the in-game Controls page for the definitive bindings and mobile controls. A new game writes to the selected slot; choose a different slot for testing a new origin if you want to retain an existing survivor.

For full developer details see [implementation status](IMPLEMENTATION_STATUS.md), [feature roadmap](FEATURE_ROADMAP.md) and [the changelog](CHANGELOG.md). Each promoted build retains a previous verified Mac app for rollback. The automated synthetic native test sessions do not use or replace your personal saves.

### Weathered Survivors
Check actual worn garment condition in the survivor record (H). Safe shelter tables or camp workshops allow cloth mending; the repair spends actual cloth. Real rain and wading visibly soak the selected origin's fabric. Closing an existing curtain over an exposed window blocks sight, not sound or movement. In the skills record, open the point ledger to see the discoveries and completed missions that awarded points and the actual ranks purchased.

### Recovery Charter
After genuinely stabilizing three districts and finishing the earlier main story, return to the safe home radio. The Chronicle lets you record a mutual-aid or local-refuge charter. This records your current real progress, not a game-over; continue caring for your world afterward. New game survivor selection includes a preview of each real outfit and starting kit before choosing.

### Individual Survivors
In character selection, use **Preview appearance** followed by **Face detail** to inspect the actual survivor mesh, or **Full outfit** to see their complete wardrobe. Preview does not select the character or create a save. Real personal bonds grow from meaningful rescue or supplies shared once per evidence type, not repeated resource farming. In the Journal's Radio log, a working transmitter or nearby switched-on powered receiver enables the six-hour weather outlook. Off-duty residents now physically shelter from rain when real shelter is accessible.

### Fitted Lives
The six origin models now have their own fitted physiques and outfit shapes. In **Face detail**, use **Turn face** to inspect the actual animated model from alternate angles, then **Full outfit** to return. After rescuing Maya from Willow Academy and safely meeting her at home, she may ask for a recovered real library book. The survivor Skills screen includes **Practice guide**, listing actual XP sources, next rank requirements, and the current daily allowance.

### Crafted County
Mateo's optional response-engine request appears after the real fire station rescue and safe local introduction. Repair the existing engine using actual tools and parts, drive it at least eight meters and park at the settlement to report. Eligible local workers now take a finite water break at actual accessible storage. Nutrition ranks in **Specializations** improve fresh prepared meals, not stale or canned food. The point ledger lists all six talent paths.

### Rain and Knowledge
Mara and Inez now have distinctly fitted shirts; an actual equipped coat shows an outer jacket. A local rain-swollen Reedwater survey asks you to physically walk the boardwalk both ways and file your measurement at the ranger cabin. Workers with real hunger can take a shared meal break at accessible storage, each consuming their own finite food. Look for the **Study training notes** interaction at three unique authored market/mall/observation notes after safely discovering them: each takes eight game minutes and earns exactly one permanent skill point. See these in the Training category of the earned point ledger.

### Individual Journeys
Mara's tied-back hair and Mara/Inez's fitted adult forms are actual animated models, not portraits. Vehicle paint/body wear now reflects real condition; a successful body repair visibly restores it. Weatherwise specialization shortens paid warming and clothing-drying time without changing supplies or awarding points. After the real Blackridge rescue, help Owen review the unlocked cells and decide whether the gate remains open or closed. Bleeding may leave temporary traces noticed by nearby infected; treatment and exposed rain prevent or remove these old clues.

### Living Memories
Earn Workshop rank three through actual repairs/construction practice to unlock **Expert mending** at a safe work surface; one cloth and eight game minutes restore up to 50 condition. Moving furniture exposes original worn floor footprints. After restoring the Regent projection, inspect the last screening note and rest at the original auditorium; report whether the actual lights remain lit or dark. Listener infected may briefly turn toward faint or muffled sounds before moving to investigate.

### Human Stories
Character close-ups use the new actual adult facial shapes and healthy eyes. Existing named residents now have individualized fitted clothes, hair and higher-resolution real crew portraits. Eligible civilian workers may briefly take actual accessible cover from a visible threat, then resume duty. After rescuing Linh, build a garden, grow and harvest real crops and meet her safely to report; optional replant consumes an actual seed. Generator service indicator/exhaust reflects real fuel and operational condition.

### Surveyed lives
Use the map's known-route planner to follow routes through genuinely surveyed places. Companion breaks reflect their needs. Iris's mall audit and maturing garden crops create further reasons to revisit a settlement.

### Weathered shelter and watch
A vehicle with broken windows no longer keeps you fully dry. Repair actual glazing when you can. A Caller can communicate a real detected threat to nearby infected, and Marcus can give you historical watch observations instead of an omniscient live map.

### Fort Ashfall
Southwest of the county in Briar farms, the new compound has an evacuation checkpoint, barracks, and aid store. Physically explore its records and return to the checkpoint terminal to file an honest report. Military-looking infected are not a promise of special loot; medical supplies are finite. Same-kind infected now vary visibly in body, hair and clothes.

### Listen to the infected
Individual nearby infected now sound different through their own pitch, breath cadence, movement, approach, attack, injury and collapse. Walls and floors affect audibility; crowds use a bounded priority pool so the closest threatening cues remain distinguishable. Effects volume and spatial sound settings still apply.

### Raw fish freshness
Raw fish spoil six game-hours after catching them. A mixed stack can contain both fresh and stale fish. Cook or barter eligible fish before they spoil; transfers and picking up an old fish no longer renew the age. Inspect the exact freshness count in your pack.

### Threat stress
Seeing genuinely dangerous infected or receiving a real injury increases stress. Hidden enemies do not magically raise it; a remembered pursuit only slows calming down. Find safe shelter and rest. High stress modestly slows passive stamina recovery; it will not itself kill you.

### Sustainable County
- The actual starter refrigerator has a separate compartment for six kilograms of raw fish, venison and prepared meals. Open it and use the nearby actions; close it when done. Closed powered storage slows spoilage; it never revives old food.
- Starting on day 15, the starter mains can briefly fail at a predictable time and the outages grow later. The real breaker shows when supply returns. Electrical cooking must have time to finish before a scheduled outage; the separate paraffin light is not grid-powered.
- Under Journal weather outlook, the actual season/date and forecast affect rainfall and gradual outdoor chill. Warm clothes and shelter help. Standard start is unchanged; Lean Supplies and Exhausted Arrival are optional.
- Open Pack's Crafting Ledger and search ingredients, output, or translated names. Each recipe describes actual place, tool, materials, time and whether it is available. Dressings and boiled travel water use real ingredients.
- Raw venison's age starts when a deer dies. Harvest before its game deadline and cool/cook before spoilage. A real orchard hen may produce finite eggs with paid apple and water care; eggs cook into real meals at the outside station with one plank.
- Boredom grows only during extended genuinely idle safe indoor play. Actual outdoor walking gradually relieves it. In a safe shelter carry a real book or approach Maya's shared book after her actual gift, then use Read for comfort in Survivor once daily.
- The Fort barracks and aid store now have distinct abandoned belongings on actual furniture. Decorative items do not invent loot.

### Shifting County
- Seasonal weather affects real crop growth. Check the garden forecast for individual seed types.
- Build an intact palisade, then stand beside it and install cross-bracing for 2 planks, 1 scrap and 20 minutes. It adds 40 structural health, not extra collision footprint.
- Ordinary infected can be more persistent or easily distracted; their actual last-seen search and response to competing audible cues vary. Footsteps on pavement, grass, wet ground, mud, indoors, boardwalks and water have distinct positional sounds and hearing ranges.
- Fruit individually spoils three game days after picking. Cool fresh fruit in the powered closed fridge; spoiled apples cannot feed you or the hen.
- Paying for the hen's first feed and water can trigger Rowan's orchard-meal report. Produce a new egg, actually cook it, and safely meet Rowan at his open stall in dry daylight. This historical report gives no duplicated item or skill reward.
- From day 31, six ordinary homes have staggered electric feeder outages; manual circuits remain independent. The circuit panel shows recovery time and cooking requires continuous power.
- Mara can re-read the Mercy admission record after her original story to open Living Ward. Restore the existing clinic, assign a real healthy medic and fuel its generator; produce a new paid medical batch. File the report at the workbench with actual stock or witnessed proper patient care.

### Weathered County
- New Game includes Standard, Sparse, Crowded ambient infected settings. The finite outlying reserves change; original scripted encounters do not. Scavenged Homes is an extra optional challenge; partly looted shelves in ten ordinary homes leave all starter and story supplies unchanged.
- Confirmed crawler injuries now record actual lower-body wounds, upright contact upper-body. The Survivor health record shows both and a capped movement impairment (up to 12% walking/stairs) only for a lower injury; actual finite treatment and recovery reduce it. Legacy unlocalized wounds remain unchanged.
- Some ordinary real baths contain finite untreated water. Approach the bath inside the actual room, recover up to two litres at a time into the existing raw jug, and treat with the existing powered recipe; no free drinkable water. The visible residue shrinks and cannot refill.
- After Eli's original freight report, re-read the actual Sawtooth manifest. Repair/fuel the existing generator, switch off workshop mains, run the real 15-minute generator-only signal test. Choose the historical backup or grid-conservation report after the corresponding real switch state.
- Morgan's original mesh and animated rig use revised material and portrait light; ordinary residential roofs have different weathered actual textures and real visible gutter/downpipe geometry, including worn damaged sections.

### Winter County
- Choose a one-hour Nap in the secured starter sleeping spot or actual reachable safe bed/sofa. It spends real time, food/water needs continue, and damp/cold naps restore less fatigue. The original dawn sleep and tutorial remain unchanged.
- Actual completed fish, game or beans cooking earns bounded cooking practice; trained cooks spend somewhat less actual time while keeping exact finite ingredients, serving count and freshness. Other skills and paid talents are unchanged.
- Morgan can reopen Willow Academy's principal file after his original story. Build or restore a real bunk at a claimed school using finite resources, and choose a prepared or actually occupied historical report.
- Iris can reopen her actual mall audit then personally undertake a real finite relief or rebuilding courier delivery between two claimed homes. File after the actual transfer and return, not simply dispatching.
- Healthy civilian workers can take water breaks at slightly different real thirst thresholds, using existing finite local stock. Emergency needs remain unchanged.
- Dry winter dawn frost is visible on the original terrain and melts by warmer daylight. The HUD displays the actual weather and frost without truncating long Vietnamese place names.
- Mara/Inez original shirts and Noa's actual hoodie have more fabric detail and natural material response. Ordinary infected sharing a rig can now wear stable original plain, stripe or check fabric variants; their animated and detached appearance stays consistent.

### Lived-in County
- Closed heated residences restore warmth normally, unpowered/drafty homes recover slower in winter. Check the Survivor record for the actual room status.
- Pack, accessible locker and reachable unlocked cargo support stable Category/Oldest food sorting. Identical gear condition and each serving's separate deadline remain unchanged.
- Noa can report a real fire, boiled raw water, rest and safe extinguish at Foxglove; Calder can inspect the fire station training ledger, repair a real rear window and verify the shutter.
- At the fueled Foxglove fire, use the recipe ledger for one fish or game serving with cloth and a finite timed cost. Preserved food lasts 36 game hours after actual completion.
- Woodland dawn frost creates distinct footsteps only on real frosted grass. Seasonal daytime wildlife ambience varies naturally with time and weather.
- Alderbreak now uses genuine source pine geometry, detailed branch and leaf cards, textured real bark and trails. The same tree placements, clearance and cutaways remain. Mercy has weathered privacy tracks around real beds; Morgan's original jacket has realistic lining detail.

### Changing Seasons
- In New Game, choose Winter Arrival to begin on 1 January of year one while keeping the original survival day and starting story. Scavenged Homes accepts an optional repeatable numeric layout code.
- Heavy frost modestly changes actual car grip on exposed grass. Long cold and wet exposure can cause fatigue-related strain and a brief positional cough; find dry shelter and warmth.
- At Reedwater, a finite timed shoreline station shares real fish stock with manual fishing. Herbs are seasonally scarcer and regrow slower in winter; original birch foliage changes with the actual calendar.
- Optional infected cue captions (Settings > Audio) describe accepted nearby sounds in English or Vietnamese, even when effects are muted, without indicating hidden enemy positions.
- Inez's second story takes you through the cinema's dark service route using an actual charged torch. Police detention/evidence rooms have finer real wall, floor and equipment detail. Safe nearby off-duty rescued residents can provide one finite daily comforting conversation.

### Roads and Roots
- Wet grass and mud leave actual finite bootprints; indoor tracks gradually disappear, rain accelerates outdoor fading. Rain streaks avoid physical roof footprints and underground rooms. Same-kind infected have additional persistent individual stances, and heavy frost slows ordinary walkers/runners slightly on real exposed grass.
- Real 60 m sprint movement earns Fitness practice. Daily/mastery caps apply, each rank gives +3% passive stamina recovery, and no blocked, idle, stair or time-skip movement earns XP.
- Winter Reedwater allows one catch per day across manual and stationed fishing and slower casting, other seasons two. The original hand-drawn Alderbreak paper from the ranger cabin leads to a real marked medical cache with finite supplies.
- Off-duty healthy neighbors can physically walk to existing shelter in cold winter hours. Working crew, active orders, triage and companions keep their existing priorities.
- Sedans/SUVs have fitted rain-only windshield wipers when the player occupies a running viable car; quiet/economy or dry conditions park them. Actual damaged residential gutters show bounded rain runoff. The camp rain barrel now has a fitted catchment, spigot and gauge tied to real finite shared raw water.
- Map pins can be plain, supplies, danger or rest notes with distinct original silhouettes, bilingual categories, unchanged literal names, tracking, and save behavior. Test-only launch settings and save slots are isolated from the player's originals.

### Before the Thaw
- All six original characters have a third local story chapter after their genuine earlier reports. Look for the existing dispatches, notes, named survivors and actual buildings; no new quest payout or invented event is required.
- Gardening practice comes from nearby paid planting and harvesting; mechanics from paid vehicle repairs; first aid now includes genuinely useful nearby companion treatments. Daily and mastery caps stay in place. Full sleep records real wetness and cold, and the actual dressing appears on affected garment regions only while active.
- Choose spring or autumn as an alternate starting season, preserving original story and survival days. Fallen autumn birch litter and winter frost prints are physical visuals; dirty boots carry wet soil.
- Pack lets you transfer a selected stack up to actual storage capacity while retaining individual item condition and freshness; the objective inbox has category filters. Plan a road route from a stopped viable vehicle, respecting road clearance; it never automatically drives.

### County Choices
- Combine supply hardship, season and finite roaming population settings at character selection. The story clock is unchanged.
- At nearby gardens, compost two genuinely stale apples to restore soil or reclaim an empty plot or palisade where safe. Actual established crops may trigger a drought event; pay ordinary water and watch the real crop state.
- Nearby bonded companions warn about your urgent needs but do not provide free care. Known long-expired meals can cause a temporary mild thirst/fatigue burden. Residents adjust their walking on heavy frost.
- A real household refrigerator outage can start a cold-chain report about a real short-lived meal. Keep track of the actual carried item; restoring cooling is an alternate outcome, not a free resource.
- Original roads, the Willow playground and Market Row station now show aging and physical detail.

### County Memories
- Fourth story chapters appear only after genuine preceding reports and qualifying local events: actual hoof impressions, regional feeder panels, paid timber repair, Maya's shared book, hands-on outdoor aid or a witnessed local courier arrival. No free quest materials or duplicate rewards are granted.
- The orchards' real hen shelters from rain and nearby infected. Winter egg laying is slower; paid fresh apples and water earn separate husbandry practice. Actual hoof marks on wet or frosted forest ground fade with rain and time.
- After the early survival period, exposed constructed palisades slowly weather from real rain. Cross-bracing helps and actual paid repair restores damage; weather alone cannot destroy an intact standing wall.
- Individual ordinary walkers may have different fitted headwear. Actual lower-body wounds have a subtle walking pose, without new movement or combat rules. Willow desks and lunch tables carry original abandoned personal and classroom articles without adding loot.
