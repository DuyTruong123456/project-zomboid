# Fitted sedan and SUV wheels

The normal civilian sedan and SUV now have a continuous rounded sidewall and a molded bead meeting a recessed pressed rim. The sedan uses six angled spokes; the SUV has a deeper-looking four-spoke utility hub. These replace the painted boxes and detached flat discs rather than adding more pieces around them.

The original axle centers, steer-and-spin chain, outer wheel radii and lateral envelope are retained. Vehicle handling, components, body and glazing damage/repair, lights and wiper state are unmodified. Ruined coachwork (including the burnt car's missing wheel), and the authored fire vehicle continue using their original wheels.

Two materials and one renderer per fitted axle, instead of six separate renderers. Each active axle points at one of four lazily built, reusable meshes for the whole scene. The full sedan/SUV use 518/586 vertices and economy 266/258. Economy swaps in place; scene teardown destroys caches, not routine streams.

## Actual verification
- `Tests/Run.command`: direct checks on civilian/wreck/apparatus selection, style sectors and bounds alongside existing vehicle, county and save regressions.
- `FittedWheelSceneTests`: rendered mesh references, both actual axle sides/radii/spin/steering, real face triangles and material/renderer count, burned gap, economy swap, stream-out/re-entry and scene teardown.
- Standalone `-fittedWheelSmoke`: actual unmodified start-zone sedan and original south-road SUV, plus a close real economy frame. Captures `SedanFittedWheel`, `SuvFittedWheel`, `SuvFittedWheelEconomy`. At the close angle confirm the bead is continuous against the rim, the angled and utility designs read differently, no rim appears to float and the reduced economy mesh keeps a smooth-enough silhouette. The smoke also checks the actual burned wheel gap and mesh retention only until scene teardown.
