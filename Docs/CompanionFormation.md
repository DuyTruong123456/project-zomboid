# Companion formation and self-preservation

Recruited expedition members following, attacking, avoiding or regrouping use a bounded formation instead of sharing a flank according to resident-ID parity. The current game supports up to two squad members; their stable open-field slots are ordered by actual roster identity, including members temporarily entering stairs or riding. Teammates move into separate rear-left and rear-right positions. Formation heading follows actual player movement; rotating aim while standing no longer shuffles the team.

Near doors or in narrow geometry, the current physical front member forms the head of a single-file queue, with the next member behind. A bounded recent player trail (at most 41 points, sampled every 0.36 m) preserves real passage around corners. Short doorway hysteresis avoids rapid side-to-side changes at an entrance. Blocked targets use finite alternative clear anchors or wait rather than cross solid walls. Open-field turnarounds use clear shoulder waypoints and deterministic yielding so two members don't collide while exchanging sides. Movement still goes through the existing route finder and swept collision checks, retaining collision with walls, furniture, vehicles and closed doors.

Formation happens only on the active floor and for actual joined expedition followers. It excludes couriers, unjoined escorts, members actively using stairs, and riders. Existing explicit **Stay**, **Hold**, **Move**, and **Return** paths remain unchanged. Stair or vehicle transit resets transient player trail data; save/load retains the actual actors and orders but derives new local formation targets when walking resumes. No movement relocates an actor instantly.

When a field follower is critically wounded (health below 35, bleeding rate at least 1.2, or severe wound at least 75), they avoid charging a visible infected, retreat from an immediate threat, stay farther behind and reject dangerous formation anchors. Their selected order remains unchanged, and they do not create or expend medical supplies autonomously. Existing needs requests and player-provided treatment remain available. Explicit Stay/Hold/Return behavior and non-team escorts continue through their established routines.

## Verification

- `Tests/CompanionFormationChecks.cs`: same-parity roster members settle into distinct slots; aim-only rotation does not shuffle; real reverse movement changes heading; blocked and open actual shelter door; physical queue order; curved corridor route; critical follower non-pursuit, immediate retreat, no free treatment; explicit orders; 30/60/120 simulated fps.
- `Assets/Tests/EditMode/CompanionFormationTests.cs`: separate frame-rate cases, actual door queue, critical self-preservation and orders, save/load with no relocation, Vietnamese activity labels.
- Existing escort, settlement, courier, physical floor navigation, combat-avoidance and ordinary movement regressions remain in the full model/Unity suite.
