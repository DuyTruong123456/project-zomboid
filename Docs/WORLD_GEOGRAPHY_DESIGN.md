# Greywood: Silent County — World Geography Design
**Phase 1–2 plan · Source baseline caea28e77359913c56fcdd3715debadb7fcf8275 · Dec 23, 2026**

![World geography master map](WorldGeography/WORLD_GEOGRAPHY_MASTER_MAP.svg)

[Open the geographical master map](WorldGeography/WORLD_GEOGRAPHY_MASTER_MAP.svg) · [Actual parcel inventory](WorldGeography/parcel_inventory.tsv) · [Inconsistency findings](WorldGeography/findings.tsv)

## Design premise

A single continuous county, not separate levels. The 480m × 480m gameplay world (x/z ±240) is a deliberately compressed town and its hinterland. +Z is north. Location, development history, access and function determine architecture, density, materials and vegetation. Keep every existing parcel/building/fitting ID, authored clue, route, interaction, and save identity. The nine existing County.Zone values are simulation/district keys, **not** geographical development zones and must not be repurposed for art zoning.

The map is an exact coordinate overlay of this revision's 221 generated lots plus the original shelter (222 footprints), its 9 north-south and 10 east-west roads, and known landmarks. Colours are the *proposed* continuous land-use field from WorldGeography.Sample, not native Unity scene screenshots. Rust-outlined footprints identify high-priority audit locations; none imply deletion.

## Existing geography (actual source)

- Central Greywood contains the starting shelter id 80, timber yard 81, corner shop 82, fire station 83, greenhouse 84, relay 85, ranger lodge 86, pump house 87, and starter clinic 88. This is the historic low-rise town core, preserving the original story.
- West/inner Ash Terraces (19–24, x≈−74 to −43 around z=0) is the older residential district. Sawtooth Works (37–42, x≈−74 to −43, z42–78) leads northwest to the freight yards/rail workshop 112 at (−174,124), industrial northern row 150–155, and northern/western freight satellites.
- Reedwater Pond (−135,63; irregular ≈9.1×7.05m radii), woodland, ranger cabin 73 at (−124.8,80.2), and Foxglove 74 at (−142.55,85) form a real authored western reserve with trails, pier, wildlife and survival missions. The wildlife park 68 (−74,130) and woodland annex 71 (−109,127) sit farther north-west.
- Briar farms (1–6) and southwest roadside farm row 170–175 supply the rural/agricultural transition. Fort Ashfall (75–77, around −180,−69) is an isolated compound, not a residential district.
- Civic Square (7–12, z≈−78…−41), Willow Academy 61 (−27,−59), and Blackridge Prison 62 (30.5,−72) define the south civic chain. Preserve the school, police, fire and prison missions and footprints.
- East Market Row 31–36 around x46–77, z±18, Galleria Mall 63 (31,3), and Regent Cinema 64 (−30,43) define the commercial spine. Regent is older cinema between historic downtown and emerging western residential streets, not a large new tower.
- Mercy Hospital 49 (46,42), wards 50–54 and northeastern triage/medical satellites form the hospital-to-rescue corridor. Park residential streets 43–48 and 130–132 remain mixed health-worker/suburban neighborhoods.
- East Greywood airfield: terminal 66 (184,43), grounded aircraft 67 (184,68), cargo 78 (165,64), compressed apron/runway and service details. East freight satellites 106–109 feed the airport logistics context.
- Southeast Red Cordon: inner checkpoints 13–18, research 69 (138,−138), observation 70 (137,−160), shelter 72 (161,−165), and outlying security/medical logistics along the cordon routes. Fictional narrative zone.
- Outer rim hamlets/rural workshops grouped along x≈±223 and z≈±222 are actual authored places rather than continuous suburb. The new plan leaves woodland/farm intervals between clusters.

## Master-plan land use

| Region | Intended development and materials | Existing anchors and planned transition |
|---|---|---|
| Deep forest | Sparse timber cabins, woodland floors, moss, conifers, dirt/gravel paths | Reedwater, Foxglove, western timber belt; thinning at hamlet and freight edges |
| Farmland | Barns, low houses, fields, hedges, weathered wood and brick | Briar farms, southwest, outer agriculture; farm service lane to village |
| Rural village | Small houses, shops/workshops, civic facilities, timber/plaster | Briar service row, rural rim hamlets |
| Suburban | Houses/townhouses, clinics, school, local offices and local roads | Outer Ash residential, Willow suburbs, park/health-worker neighborhoods |
| Urban residential | Older apartments/brick blocks, courtyard, utilities, sidewalks, taller floors gradually | Ash Terraces; add compatible taller housing only after stairs/egress/save/perf design |
| City centre | Commercial and civic core, modern masonry/glass, public spaces | Galleria, Market Row, Regent, civic services; historic low-rise exceptions |
| Industrial | Steel/brick yards, logistics, service roads, rail | Sawtooth/West Freight chain and east airport freight link; green/service buffers by homes and zoo |
| Special infrastructure | Function-specific access, setbacks, landscaping, perimeter/service routes | Medical, airport, zoo, restricted research, Fort, prison |

WorldGeography.Sample(x,z) combines radial development bands, smooth local ellipse/corridor influences and a partition of unity. Independent freight, health and research corridors, old residential density anchors, and peripheral villages keep the progression non-linear. Facility overlays are spatial, not assigned from parcel IDs to hide defects. Weights remain blended across borders; dominant labels are for inspection only. Facility influence is combined continuously for canopy behavior. County.Zone and simulation remain untouched.

### Geographical progression and road hierarchy
- Example west/southwest approach: forest and rural belt → farms around Briar → local village services → Ash residential/suburban streets → historic core/Market Row. Journey is across one map with industrial and restricted branches approached from their actual roads rather than forced onto one linear route.
- Keep major existing arterials X=8,60,−96,150 and Z=±30,±95 in initial hierarchy. PlannedRoad classifies local/arterial/freight/facility branches but does not alter simulation routes.
- Future road work **first** at high-priority entrance connections: actual south-facing doors, parcel frontage, side service yards and surveyed route/collision checks. Rural lane width changes only after matching vehicle clearance and legacy route tests. Avoid widening asphalt across existing footprints.
- Freight road concept connects Sawtooth → rail yard → northern/western yards and east industrial branch → cargo/airfield. Health services follow a northeast feeder and east rescue chain. Cordon satellites link to restricted perimeter. Reserve buffers between zoo and freight at NW crossing.
- Current flat ground has no authored river/bridge network. Preserve Reedwater shoreline/pier; future gentle elevation and drainage outside paths must first respect movement, water collision, AI navigation and saved coordinates. Reservoir addresses 1–7 are not actual water bodies; investigate before siting a real water feature.

## Priority implementation order
1. Keep original layout, audit, stable IDs and map. Use setback version already in caea28e; no extra moves.
2. Land-use-driven pine scattering (first safe visual scope) and region-specific material/architecture metadata.
3. Rework function mismatches before decorative props: 91 Ridge water tower cabin, 96 warehouse family plan, 97 school annex family plan, 104 playground family plan, 105 terrace shops family plan. Preserve current gameplay/loot until dedicated implementation passes actual interaction tests.
4. Road access design, vegetation species palette, targeted farm/gravel/yard surfaces, signage/lighting/weathering. Use actual art/physical footprints before changing road width.
5. Denser city neighborhoods, plausible historic worker housing, realistic airport/medical/rail/zoo links. Do not scatter towers/factories; prototype any multi-floor expansion separately.
6. Source/art, EditMode, PlayMode, 243+ native regression, top-down road and player-height day/night/boundary visual review, paired performance, old-save audit before exact signed promotion.

## Reproduce

Tools/Art/WorldGeographyEvidence.cs and Tools/Art/WorldGeographyInventory.cs are model export harnesses. Use Unity Mono C# source list in Tests/Run.command, substituting separate output and -main:WorldGeoEvidence / -main:WorldGeographyInventory. WorldGeoEvidence receives an export directory; WorldGeographyInventory emits TSV on stdout. Run python3 Tools/Art/world_geography_master_map.py --exports EXPORT_DIR --out Docs/WorldGeography to regenerate the SVG and reports. Tests/Run.command includes WorldGeographyChecks.Run and Unity EditMode wrapper runs same model checks. Visual captures are a later release gate.
