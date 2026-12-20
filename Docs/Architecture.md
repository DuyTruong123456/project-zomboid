# Runtime architecture

> Historical baseline. The [county upgrade report](ImmersionReport.md) supersedes this document for the current build.

Greywood.unity → GameBootstrapper → SurvivorInput → Expedition → WorldView, FieldUI and Soundscape.

The Unity scene owns one bootstrap with a URP material reference. It instantiates FBX models at runtime and routes menu, play, pause, inventory, map and death states. The camera follows smoothed coordinates. A single active expedition can be replaced without reloading the scene.

## Simulation

- Expedition.cs integrates screen-relative acceleration, movement against block footprints, stamina, presentation poses and system ticks. Neighborhood defines the collision footprints. DistrictView places the model library independently of collision. The obstacle list excludes decorative meshes.
- Threats.cs shares a line-segment obstruction check between perception, aiming and sound. Agents store their own target, memory, cooldown and intent. A bounded half-meter grid search handles obstruction, invalidated on door changes. Beyond 24 meters AI ticks stop.
- Survival.cs owns timed needs and a bounded slot grid. District.cs defines sites, persistent loot cursors, shelter work and missions. Suspense.cs gates three location-driven events with a bit mask and cooldown.
- WorldView manages the camera cutaways, lighting and Downpour weather mesh. ResidentView blends model-specific clips by distance traveled, solves two-bone reaches, checks weapon bounds against footprints and finds a clear landing direction. GameBootstrapper advances the weapon animation and resolves melee at contact. ArtLibrary shares material instances across repeated props. Soundscape synthesizes eleven short clips once, with three looping ambience sources and sixteen rotating spatial voices. FieldUI uses the same state on desktop and mobile.
- SaveSlots captures serializable simulation fields through JsonUtility. Geometry, navigation caches, callbacks and Unity objects are excluded. Loading reconstructs the environment before applying a versioned snapshot. Files are staged next to the destination before replacement. Ordered item IDs and site indices must remain stable. Append sites and supply a migration when schema changes.
- Tests/Run.command compiles the core without Unity APIs. The editor build gate exercises the same scenario, then a controlled door, sleep and save round trip. Unity Test Framework exercises persistence, progression, combat, crowd logic, scene reloads and pool reuse.

The Mac, Android and iOS builders use the same scene and C# runtime. Only input presentation, packaging and default quality vary by platform.
