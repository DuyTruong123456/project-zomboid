# Milestone 0 · 18 December 2026

The workspace began as an empty directory, including no Git metadata. No Assets, scenes, scripts, packages, settings, tests, editor version or licensed art were present. There was no existing architecture or broken code to repair. All systems in the design were missing. The host is an arm64 Mac with about 88 GiB free and no existing Unity installation detected.

## Implementation plan and critical path

1. Install the arm64 Unity 6000.3.31f1 editor and Hub. Confirm licensing and macOS standalone support. Pin the editor, URP for lighting and rendering, and Input System for keyboard and pointer input.
2. Establish bootstrap and scene creation, then build collision geometry and camera-relative movement. Add a touch stick, smooth follow and a door. Use original modular proxy art. Test passage both ways and verify the standalone player.
3. Use this room and street to test line of sight and sound before adding walkers. Stabilize identifiers before persistent loot. Test a full trip out and back before expanding.

Estimated solo engineering time in working days, assuming placeholder assets and no licensing delays. The critical path runs through M1, M2, M3, M5 and M6. Audio work can overlap survival development after perception exists.

| Stage | Tasks in order | Estimate |
|---|---|---|
| 0 | Inventory, decisions, dependencies, risks | 0.5–1 |
| 1 | Configure, bootstrap, move, track, interact, Mac smoke test | 2–5 |
| 2 | Walker locomotion, paths, sight, noise, search, combat, crowd tests | 8–15 |
| 3 | Clock, needs, injury, capacity, containers, use, save round trip | 10–20 |
| 4 | Spatial mix, occlusion, director cooldowns, three encounters, intensity | 7–15 |
| 5 | Time, weather, districts, population, shelter, sleep, persistent changes | 15–30 |
| 6 | 5–8 buildings, second enemy, weapons, balance, save and resume expedition | 20–40 |
| 7 | Mobile UI, quality tiers, device profiling, audio and regressions | 15–30 |
| 8 | Expand districts and progression after playtests | Open |

High risks include account activation blocking editor tests, orthographic occlusion, pathfinding around moving doors, schema drift and mobile thermal load. Mitigate with independent logic tests, cutaways, traversal tests, versioned saves and early device profiling.
