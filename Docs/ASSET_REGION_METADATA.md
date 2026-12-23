# Asset regional metadata — initial explicit classification
**Scope:** 20 parcel-role profiles and 18 existing art identifiers explicitly classified. Actual tracked model/prefab inventory lists 283 files: 18 explicit visual profiles, 265 pending. Unknown assets are not silently allowed everywhere.

[Actual asset inventory](WorldGeography/asset_catalog_audit.tsv) · [Parcel inventory and role](WorldGeography/parcel_inventory.tsv)

GeoAssetProfile in Assets/_Project/Scripts/WorldGeography.cs stores AssetId, Category, Regions (bitmask), AllowedTransitions, Height, Density, Style, EnvironmentTags, RoadAccess, Rarity and optional Facility. Compatibility sums permitted regional weights. RegionalAssetMetadata.Compatible rejects unknown profiles and incompatible areas unless a documented historic exception is reviewed. Profile supplies planning intent; actual infrastructure/collision still gate placement.

RegionalAssetMetadata.Role maps actual parcel plans and named facilities via stable IDs. RegionalVisualMetadata.TryProfile recognizes 18 exact existing art keys including terrain/base road, generic vegetation, lamp, covered car, Shipping, institutional facade families. Unknown keys return false rather than inventing permissions.

Example role (not a newly created FBX):
    assetId: cabins
    category: building
    regions: forest, farmland, village
    allowedTransitions: forest-farm, farm-village
    height: low
    density: low
    style: timber/rustic
    environmentTags: forest, farmland
    roadAccess: track, gravel, local
    rarity: common

Existing AirportTerminalFacade requires Airport facility influence; MallExteriorWall belongs in urban/city; FortPrefabWall requires Fort overlay. Shipping belongs to industrial/special logistics. Current Street and Land are legacy universal base modules, not proof that uniform paving/terrain achieves desired geographic realism. Pine retention has a blended region-specific policy, strict airfield apron/no-tree buffer, and authored woodland stays separate.

## Complete classification next
Use actual catalog key and generator provenance, not filename guesses. Examine Tools/Art/architecture.py, facility Blender scripts, Tools/Art/props.py, ArtLibrary, CountyView and FBX/prefab inventory. For each pending mesh record intended function, dimensions/scale, approved style, terrain/road context, texture/material license, LOD/collision profile, and whether decorative or gameplay-critical. Region-specific architecture must retain room-local footprint/fitting IDs until separately validated. Shared generic props/fixtures are allowed in multiple regions only where function fits. Keep assets even if a first revised region does not use them.

Continue Python → Blender 4.5 LTS → FBX → Unity, Poly Haven textures and material library. New/remodeled assets require mesh/UV/LOD/material/naming validation plus actual Unity appearance, interaction and performance evidence. No existing FBX/model or prefab deleted or rebuilt.
