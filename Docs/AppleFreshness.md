# Apple freshness

Actual ripe fruit from the three existing orchard trees gets individual absolute deadlines at picking: three in-game days (4320 minutes), a fictional game balance value. Two apples per successful harvest, two-day tree regrowth, full-pack/cancellation guards, physical orchard access, hunger/hydration effects and item ID remain unchanged.

Apples use existing perishable metadata. Copy, split, merge, selected consumption, table/ground, locker, vehicle trunk and the real starter refrigerator preserve dates. Closed powered refrigeration halves decay without reviving spoiled fruit. Old undated apples remain in inventory but are stale. Synthetic fresh fruit must use AddApple(MealNow+AppleLifetime[, count]), not generic Add(Item.Apple).

Eating selects a real fresh apple from the chosen stack (or oldest fresh in inventory for generic consumption); stale selected stacks cannot silently eat another stack. Spoiled fruit provides no hunger/hydration or consumption, residents skip it, and shortage/service checks no longer count it as edible. Hen feed requires genuine fresh fruit at the start and actual timed completion; expiry during care cannot trigger feed or Rowan's report. The existing paid-care, egg, cooking and reporting quest remains.

The four existing Rowan barter offers do not include an apple tender. No costs, offers or daily stock mask changed. The general actual barter gate/UI now counts eligible fresh perishable tenders, preserving fish behavior and rejecting stale fruit if offered. Serial model test substitutes a test-only apple tender then restores original fish in finally; there is no new offer in production.

## Native acceptance

1. Pick a real orchard tree through timed E; verify two fresh apples with deadline at actual harvest+4320. Repeat/full pack cannot award fake harvest or new age. Existing two-day regrowth remains.
2. Seed one stale and fresh apple in a mixed stack. Check actual Fresh / Stale / Mixed freshness and Fresh apples or Táo còn tươi. Split/swap, cycle locker, actual trunk, table and ground, then actual refrigerator. Closed powered time halves decay; open/unpowered normal age, no reset.
3. Consume stale selected stack: no hunger/thirst or count change, Apple spoiled • cannot eat / Táo đã hỏng • không thể ăn. Consume actual fresh apple from mixed stack: -18 hunger, -7 thirst, stale remains. Residents skip stale.
4. With actual hen watered, try spoiled fruit or fruit expiring during timed feeding. No feed, item loss or Rowan mission. Add fresh fruit and verify real mission opens; continue actual egg, cook, and report to Rowan.
5. Save/load actual refrigerator and ground apple dates, no duplicate. Old undated apples remain stale. Existing FieldSmoke synthetic hen care setups must explicitly use AddApple(MealNow+AppleLifetime); real orchard harvest smoke unchanged.

Pure OrchardFruitChecks.Freshness validates actual trunk/table/ground/fridge, selected mixed consumption, expiry, legacy and resident fallback. OrchardHenChecks validates spoiled fruit before/during actual feeding, and fresh mission trigger. OrchardTradeChecks.FreshTenderFixture is test-only temporary apple tender. OrchardFruitTests adds actual Unity SaveSlots roundtrip. Existing actual hen scene fixtures use dated apples. No Unity job or live edits from isolated draft.
