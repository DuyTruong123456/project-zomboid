# World validation report — Phase 1–3 + first visual rule
Baseline: **caea28e77359913c56fcdd3715debadb7fcf8275**, exact source-only audit. Existing worktrees and installed game untouched by this branch preparation.

## Actual model inventory
- 221 generated parcels + shelter = 222 footprints; 36 attached above/below levels (34 extra surface floors and 2 underground), total 256 surface floors, 5,675 fittings counted ground + attached floors. Highest authored above-ground count is 2 storeys, not modern towers.
- 19 full-length road axes (9 X + 10 Z), 55 modules per axis = 1,045 actual tile placements. Street FBX source: 5m asphalt and curb/sidewalk to ±3.9m. 49 repeating planar 84m Land tiles. Real water: Reedwater pond, pier and trail. Real rail wagon/trolley tracks and yard. No hill/river/bridge network established.
- 0 critical actual footprint/ID findings (0 pairwise overlap, 0 road intrusion); minimum footprint-to-centreline clearance 4.00m. Earlier road revision verified 220/220 outside doorsteps and 5,660/5,660 interior approaches; not a substitute for subsequent native regression.
- All 222 stable IDs/coordinates/dimensions/fitting counts/attached-floor IDs exactly reproduced; no location moves.
- 283 models/prefabs, 18 explicit visual profiles, 265 pending. 20 parcel-role profiles classify current parcels.
- Intended dominant land-use parcel census (plan field, not built environment): forest 12, farmland 43, village 32, suburban 22, urban residential 18, city centre 19, industrial 22, special infrastructure 54.

## Findings (latest exact output)
**60 total = 0 Critical, 29 High, 21 Medium, 10 Low.** Review findings, not 60 confirmed bugs or 60 distinct buildings. One parcel may have multiple findings.
- 16 high REGION_COMPATIBILITY: 18, 100, 106, 176, 183, 184, 304, 286, 267, 307, 308, 232, 243, 235, 236, 246.
- 5 high NAMED_PLAN_MISMATCH: 91 Ridge water tower is Cabin; 96 Market warehouse, 97 school annex, 104 playground, 105 terrace shops all Family plans. Need dedicated practical facility models/interiors before more generic props.
- 4 high REMOTE_FLATS: 267 Birch court, 286 Refuge flats, 304 Birch apartments, 307 Viewpoint flats. Only low-rise today; review historic worker/refuge housing or visual redesign, no blind demolition.
- 4 high global/campus gaps: uniform asphalt network, flat repetitive terrain, insufficient urban scale/density, airfield runway/apron scale. Full aircraft/runway strongly abbreviated, no full-size airport claimed. Need access/perimeter context.
- 21 medium: 11 doors >17m from nearest sidewalk (not proof of inaccessibility), 9 institutional/reservoir/boathouse context reviews, 1 vegetation transition gap.
- 10 low: seven generic South road addresses, three documented old-core historic exceptions (80/81/86). Starter shelter and clinic have authored legacy open/block ingress, not missing conventional doors.
- See exact [finding rows](WorldGeography/findings.tsv), [parcel census including weights and road class](WorldGeography/parcel_inventory.tsv), [master map](WorldGeography/WORLD_GEOGRAPHY_MASTER_MAP.svg).

## Tested first environment correction
Reproduced original DistrictView.Landscape RNG sequence and original clearance over actual 221 lots using model harness. Counts are candidate render placements after original clearance, **not native screenshots or FPS**.

| Dominant planned land use | Original generic pine candidates | Retained |
|---|---:|---:|
| Deep forest | 7 | 7 |
| Farmland | 37 | 22 |
| Village | 17 | 13 |
| Suburban | 4 | 4 |
| Urban residential | 23 | 6 |
| City centre | 48 | 11 |
| Industrial | 12 | 4 |
| Special infrastructure | 26 | 10 |
| **Total** | **174** | **77** |

One original apron candidate, zero retained. Reedwater's 75 actual authored trees intact; only visual generic scattered saplings change. No resources, collision geometry, FBX files removed. Future enhancements should add region-specific species/ground cover rather than forcing density drop. Current result reduces clutter at city/industry/medical/airport while preserving forest candidate count.

## Automated validation
Actual Mono C# model compile/execute: **PASS**. 14,641 samples on 4m grid across 480m county, 8 bounded weights sum to 1, east/north 0.1m continuity checks, continuous canopy/pine metrics, actual landmarks, negative forest airport/apartment cases, explicit historic exception, unknown asset rejection, synthetic road collision critical injection, stable 222 footprints, airport apron exclusion, 75 authored trees preserved. Integrated in Tests/Run.command and WorldGeographyTests EditMode wrapper.

Actual Unity 6000.3.31f1 modern compiler source and new EditMode wrapper compile: **PASS** using cached references with temporary outputs. Unity EditMode/PlayMode execution and native gate remain **NOT RUN**; compilation is not test execution. The full planning SVG XML and 1110×880 preview were inspected. [Test evidence](WorldGeography/test-evidence.txt). Existing screenshots/builds are not evidence for new geography/vegetation rule.
## Remaining work
- Architecture and functional remodels for high findings, historical worker housing and water context, frontage links, road cross-section hierarchy, gradual height/density, actual elevation/drainage, species/material/lighting and environmental details.
- 265 model/prefab keys still require metadata before future placement.
- Future weighted placement must implement neighbor/road class/utility/density/terrain rules in staged integrations.
- Actual native Unity verification: top-down master map comparison, each region player-height, interiors, borders, day/night, road and asset coherence; full Unity/243+ Mac scenarios, performance and old-save checks. Source-only plan and renderer change do not yet satisfy ultimate acceptance criteria.

## Subsequent targeted visual envelope phases
On the isolated geography branch, all five named-plan high-priority sites now have source-tested purpose-specific visual envelope/front service finishes while preserving every functional fixture and ID:
- 91 Ridge water tower: 54 bounded render-only parts, elevated cistern, real service-entry and 31 original fittings.
- 96 Market warehouse: 54 parts, service roof/loading frontage, 35 original fittings.
- 97 East school annex: 24 parts, actual school wall art, existing divider-mounted board; 35 fittings.
- 104 Ash playground: 39 parts incl. 29 flat projected chalk fragments in clear rear lawn; pitched clubhouse and 35 fittings.
- 105 South terrace shops: 43 parts, opaque closed display panels/high striped canopy, real door, price board; 35 fittings.
All 10 original passages preserved and tested with actual Open/Close; all five sets of walls, coordinates, stock and floor semantics unchanged. Native art approval and genuine functional-layout redesign remain pending, so findings stay 29 High, 21 Medium, 10 Low, 0 Critical. No fake new interactive resource, door, swing or stock. [Architecture phase details](WorldGeography/REGIONAL_FACILITY_ARCHITECTURE_PHASE.md) · [Exact tests](WorldGeography/RegionalFacilityArchitecture-test-evidence.txt).

## Subsequent regional road material/shoulder phase
All 1,045 original Street placements remain the original paved geometry. Blended 12 used palettes retain existing texture/normal/markings and exact weather responses; actual rural dust .86 vs urban .02, freight industrial 1.00. Render-only dirt/gravel sediment on real shoulders uses existing authored textures; 1,053 safely fitted patches, model visible rural 24, freight 13, city core 0, maximum 32 active over 361 streaming samples. Bounded one mesh and two materials, no obstacle, topology/traction/AI/save changes. Source model, full CountyRoutes and modern Unity compiler PASS; actual native street/shoulder validation not executed. Uniform network finding remains High until road cross-section/terrain/route implementation and real visual approval. [Road phase](WorldGeography/REGIONAL_ROAD_VISUAL_TRANSITIONS.md) · [Evidence](WorldGeography/RegionalRoadVisual-test-evidence.txt).

### Airfield wayfinding (source stage)
Seven signs now derive positions from actual wall/passage fittings, replacing floating circulation signs; 14/14 fixing tabs verified against wall blocks. Three airfield parcels exclude generic historic lamps; aircraft aft signage replaced by upper side markings. Existing expansion mission and regional/full-county routes pass, actual runtime and EditMode compile pass. Native appearance and broader aircraft shell refurbishment remain pending. See WorldGeography/REGIONAL_AIRFIELD_WAYFINDING.md.
