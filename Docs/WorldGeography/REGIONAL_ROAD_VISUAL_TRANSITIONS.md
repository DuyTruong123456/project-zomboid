# Regional road transition — first material phase
Baseline regional architecture branch 8784af1. Actual 19 immutable road axes, 55 real modules each (1,045 Street mesh instances), 5m asphalt and outer sidewalk to ±3.9m all remain. No road topology, width, surface physics/traction, actors, collision, save, missions or original FBX changed.

## Shared visual finish
Region weights feed dusty warm rural/village versus cooler urban/freight materials. Major arterials retain a proportionally cleaner paved tone, blended at crossings. Three neighbouring 9m modules are smoothed before quantization: 6 dust × 3 industry steps, bounded 18 combinations (+ legacy neutral); actual model uses 12. Only original worn_asphalt and concrete_pavement_02 slots receive variants; original texture, normal, stripe/chalk, curb/drain materials are shared unchanged. Existing street weather applies the exact original wet/damp/dry gloss/bump/shade to all created variants, only on weather/quality change; no per-frame renderer scan and no per-tile material instances. The native street-weather scenario was extended to check actual regional slot count, shared texture/normal and wet/dry behavior on all road variants.

## Exact model evidence
- All 1,045 actual module choices deterministic. 12 shared palettes, mean dust .497 and industry .080. The actual southwest rural sample dust .86 vs city .02; actual Sawtooth freight industry 1.00 vs city .00.
- Max neighbouring palette steps 2 dust / 1 industry, no independent cell boundaries; original road width/axes exact. Actual geographic 14,641 samples, all five staged architecture envelopes and CountyRoutes: 220/220 outside, 5,660/5,660 inside, 4,400 original doorstep actions passed.
- Real Unity 6000.3.31f1 modern runtime + NUnit compile passed. Native enhanced street-weather scenario, gameplay screenshots and performance not executed; no editor/player build started.

This is intentionally a **material appearance transition while the existing roads remain paved**. Full road cross-section hierarchy, distinct rural track geometry, topological/terrain changes and actual visual signoff remain high-priority pending work; do not mark the uniform road network finding resolved. Next: safe projected dirt/gravel drift at original shoulders.
