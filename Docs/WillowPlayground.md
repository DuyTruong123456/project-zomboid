# Weathered Willow Academy playground

The original north courtyard and all six original movement blocks are unchanged. The school slab is still full-size; it uses the existing worn asphalt photo/normal at the original elevation, with muted green-gray paint. The original fence and bench receive source-based faded rust/wood finishes. Worn seat landing patches and broken hopscotch outlines are a thin static dressing, not objects to collect or obstacles.

The original paired swing's upper legs previously tilted away from their bar in the visual mesh; both A-frames now connect to the actual bar, with braces, low foot collars and fitted hardware. One seat hangs slightly off square, with its rods still running from their true hardware to the actual seat ends. Its entire projection fits within the same pre-existing 3.4 m × 1.5 m physical footprint. No broken path, different fixture, invisible blocker, resource or added interaction.

The actual swing and painted traces use only two new shared, static mesh batches to replace the old individual cuboid parts, with existing source textures, no new assets or per-frame work. Same batches in economy; they are reused across stream/reveal and destroyed on scene teardown.

- Direct county/campus tests cover the unchanged original collision, center path, authored school-only gate and normal world routes.
- `WillowPlaygroundSceneTests` checks actual source material pointers, physical fit and joined hardware, upward ground normals, no new colliders, stream reuse and cleanup.
- Native `-willowPlaygroundSmoke` walks the original open yard route for `WillowWeatheredPlayground`, `WillowConnectedSwingClose` and `WillowPlaygroundEconomy`. Check real outdoor shadows, leg/bar connections, attached off-square seat, and worn under-seat surface at both gameplay and close zoom. No camera inside the school.
