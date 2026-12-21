# Character art direction — After the Fall

Aim for recognizable, grounded survivors who look like they belong in a worn-out county, not recolored versions of the same stock character. Retain the game's isometric viewpoint, readable silhouettes and responsive movement. The actual native 3D model should look good both at gameplay scale and in the selector's real full-outfit and face-detail views.

## A. Individual identity and presentation (current candidate)
- Six distinct role palettes, original in-game skinned garments, and three healthy fitted hairstyles from the game's credited CC0 source. The actual base body and animations remain compatible with saves and equipment.
- Five genuine individual face profiles composed from source facial morphs; Morgan retains the original mesh. Eyes and eyebrows deform with the face. The variant source matches the original topology, skinning weights and bind skeleton. It is a geometry upgrade rather than a claim of a completely new high-poly model.
- Higher-resolution desktop portrait (512×704), isolated cinematic key/fill/rim lighting, toned-down highlights and relaxed outfit pose. Face detail is a true zoom of the same in-game renderer, not concept art. Economy/mobile retain 256×352.
- Visual acceptance is mandatory alongside tests. In the first candidate, actual render inspection identified malformed infected-derived hair fit and overbright studio skin, even though technical tests passed. Corrected source uses healthy-fit assets and a real skinned world-space scalp-height check. Before publishing, inspect every native head/outfit view for credible silhouettes, readable skin detail, hair/helmet fit, eyes/brows, no clipping and no washed-out highlights. Keep the first failed captures for comparison.

## B. Real physique and wardrobe variation (next)
- Test subtle source-derived lean, average and stocky physiques with their correctly matched skinned garments. Distinguish body shape, posture and clothing fit without changing collision or movement speeds. Keep the same live skeleton and facial profiles; actual wardrobe must not expose hidden skin or clip during standard animations.
- Develop more natural role-specific clothing and supplies with textured seams, folds, subtle wear and not just large plain geometric blocks. Prefer provenance-verified existing CC0 materials and authored meshes; use neither unlicensed model downloads nor placeholder generation as finished game art.
- Add actual head-to-toe visual checks at idle, movement, crouch, stairs, equipment/helmet changes, wetness and save/load. Economy/mobile should remain bounded and use the same gameplay model.

## C. Environmental and horror art
- Keep actual story and gameplay conditions driving detail: soot persists where a real fire burned, damaged boards/doors retain damage, lighting and wetness reflect service/weather state. District-specific interiors, props and signage should visibly communicate the characters' stories.
- Develop silhouette variation for living residents and infected from actual healthy/affected fits separately. Preserve fair animation and collision. Do not reuse deformed infected geometry for living people unless the healthy-fit geometry is verified.

## Release gate
Each visual batch needs actual signed Mac builds and native screenshot review, complete core/Unity/regression evidence, and a previous verified rollback app. Real user saves remain untouched. Optimize only after visual quality: avoid extra per-frame allocations, duplicated textures, unbounded lights or hidden gameplay effects. Record model provenance, conversion steps, limitations, test failures and corrections. See [visual sources](VisualSources.md), [face geometry](OriginFaceGeometry.md), [healthy hair correction](HealthyHairCorrection.md), and [portrait studio](PortraitStudio.md).
