# World generation rules
## Current safe changes
County.Generate remains unmodified. Stable parcel/upper-floor IDs, fittings, room geometry, save migration and routes exactly baseline. Existing County.RoadsX/Z, settlement AI and district mechanics unchanged. WorldGeography.Sample, PlannedRoad, role/visual metadata and WorldGeographyValidation are pure planning/validation over actual generated world.

First renderer change is regional tree retention in DistrictView.Landscape: original seed 761 and positions/yaws/sizes, random values in same order, original SceneryClearance.BuildingFree, a separate stable coordinate/sample hash for pine retention. Affects only generic visual pine_sapling_small instances. All actual 75 Reedwater.Trees and physical resource/trail/collision systems, ForestGoods, wildlife, authored foliage meshes and original FBX files remain untouched. Pines retained in forests more frequently than urban/commercial/industrial districts; airport apron/frontage (x160–205, z30–93) kept clear, with smooth surrounding buffer. This is not a claim of a new terrain or native visual approval.

## Future region-constrained placement
1. Generate geographic field from explicit anchored corridors and continuous gradients. Sample planned road role and terrain context separately from simulation zone.
2. Construct ordered candidate list from reviewed metadata: compatible weights ≥0.28; facility overlay required if specific. Unknown assets rejected. Apply documented stable historic exceptions per parcel, never nearest-name guesses.
3. Verify allowed height/density, access/frontage orientation, required utilities and terrain/neighbor compatibility. Hazard/transport/special functions belong to buffers. No random infill for empty space.
4. Choose weighted variety only within valid candidates using deterministic stable seeds. Preserve model IDs, art keys and resource state. Existing buildings not automatically replaced. Relocation requires versioned old-save migration and regression including vehicles/entities.
5. Check full footprint against road half-width, other parcels, water, authored nature, front paths and service areas. Distinguish planned road class from actual present pavement. Width/grade changes must preserve physical route/vehicle and AI navigation.
6. Match palettes: forest/farm rural timber; suburban mixed brick/plaster; urban masonry/modern façades/utilities; industrial steel/brick/service; medical/transport/special appropriate fixtures. Preserve storytelling and resources.
7. Automated findings have severity and actual IDs. Critical overlap/duplicate fails gate; high/manual-review findings require resolution or documented reasons, not suppression. Report remaining gaps.
8. Validate actual Unity scene with art gates, model, EditMode/PlayMode, Mac native scenarios, screenshots and paired frame performance/save. No promotion without actual evidence.

## Performance/persistence
Current renderer samples during landscape construction only, not per frame. Future chunk profiles cache immutable spatial weights if needed; no per-actor allocations. Keep 75 authored forest trees, LODs and obstacles. Never change County.Zone, quest IDs or discard assets to force geography. Native performance and visuals with this new code remain unverified until next gate.
