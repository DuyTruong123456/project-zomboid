# Mutual Aid Network

A staffed **claimed outpost** can ask the player for help when ordinary five-minute settlement production and resident consumption leave a genuine severe shortage. Only physically present living residents stationed at that outpost count. Food requires no remaining beans, cooked meals or apples and hunger of at least 70. Water requires no clean tank or bottled water and thirst of at least 70; raw water does not satisfy the need. The situation must persist for two in-game hours. A repaired radio hears distant requests, or the player can discover one by visiting the area.

Only one county-wide appeal is active at once. Requests are for one or two servings, depending on actual need, and have an eighteen-hour window. Once it closes, that settlement has a forty-eight-hour cooldown and the network has a four-hour quiet period. This avoids repeating the same request while the player is resolving another issue.

## Physical relief and consequences

The **Community aid** row in Chronicle and the **Aid network** page under Camp → Settlements show the requesting base, trust, servings needed and remaining time. Track it to mark the actual outpost gate. A voluntary **Pledge relief** commits the player to helping before the deadline; tracking alone is not a pledge.

At the marked gate, the **Deliver relief** action requires a safe approach on the ground and an actual food or clean-water item in the pack. Hungry or thirsty residents consume the real item immediately (the same hunger and thirst reductions as their ordinary settlement consumption), with a small local morale improvement. The item is debited once and is never also placed in the locker. This is a physical distribution action rather than a new abstract reward crate.

Alternatively dispatch a real supply courier from another claimed settlement. The existing origin-stock deduction, swept road path, threats and full-locker wait remain unchanged. Only after the destination accepts the actual cargo can matching units be distributed to the needy residents. An undelivered, recalled or fallen courier grants no aid credit; normal cargo recovery remains separate.

Enough genuinely consumed servings resolve the appeal and improve that outpost's relationship by one, capped at three (Unproven → Grateful → Reliable partners → Trusted allies). Partial help is preserved, and relief which actually resolves the remaining shortage does not require extra unnecessary servings. The first genuine success grants two finite mission skill points via the append-only skill ledger; later genuine requests can improve trust but cannot grant those skill points again. No bonus food, water or other item is created.

If the residents recover through ordinary local supplies, the request closes independently without donation credit. An unstaffed target is cancelled. An unfulfilled, pledged request that still has genuine unmet needs at expiry reduces relationship trust by one and reduces morale only among residents still in need; ignored unpledged appeals carry the existing normal hunger/thirst consequences without an artificial relationship penalty.

## Persistence and verification

The current request, promised flag, deadline, servings, first-reward proof, per-outpost trust and cooldown are saved. Legacy saves default to no known appeal or reward; no old inventory is changed. Restoration validates counters and request identity, and stale invalid trackers are cleared. The original camp care, Courier Distress, personal stories, weather missions, pump blackout and regional recovery conditions remain unchanged.

- `Tests/CommunityAidChecks.cs`: actual shortage duration and absent-staff reset, visibility, one-alert urgency and quiet window, local handover, finite real serving and cost, partial aid, repeat-safe points, independent recovery, actual physical courier delivery with full locker, recall and lost cargo guards, promised versus unpromised expiry.
- `Assets/Tests/EditMode/CommunityAidTests.cs`: partial response and pledge save/load, finite points, actual courier in-transit save/load, legacy missing fields, expired promise persistence, malformed-data tracker cleanup, Vietnamese labels.
