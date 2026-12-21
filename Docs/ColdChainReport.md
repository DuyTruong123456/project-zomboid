# Use it before dark / Dùng bữa trước khi trời tối

A once-per-run shelter Chronicle event. The actual starter feeder must cut power while the existing refrigerator is shut and has an already chilled cooked serving with a known deadline. The oldest qualifying fresh serving is observed at the power boundary. Empty storage, unknown age, stale or longer-lived food, an open/broken appliance, or manually turning off the house panel do not create this event. The player discovers the record only at the real refrigerator, not by getting a distant warning or opening the map.

Take and use the actual serving while fresh, or keep the appliance closed and let normal power return (if its last known fresh time extends that far). Loss is recorded only if the tracked serving expired in the appliance. A serving taken elsewhere without verified use is recorded as unverified, not credited as lost or saved. Refilling inventory or filing is never a way to add charges, extend a deadline, gain food, gain skill XP, or make spoiled food safe. A matching transfer back to the fridge clears the carried-meal receipt.

The physical fridge and the food picker are existing gameplay. The optional bilingual Chronicle and inbox show real time left without cooling and the feeder's actual next recovery. The map points to the original fixture; the local report is filed next to it once the outcome is known.

## Verification

- Model: ColdChainReportChecks uses the real starter beans, oven, refrigerator and feeder, not injected age/condition. Covers normal use, closed/open restoration, loss, unverified relocation, return-to-fridge receipt reset, legacy defaults, manual-switch rejection, exact boundary timing and partitioning.
- EditMode: ColdChainReportTests covers authentic model behavior, mid-event and terminal SaveSlots round trips, and EN/VI lookup.
- Native player flag: -coldChainReportSmoke. Captures ColdChainEN, ColdChainVI, ColdChainRealRefrigeratorMap, ColdChainActualFridgeVI and ColdChainFiledVI. Requires the real interaction list, ordinary fresh transfer and consumption, bilingual Chronicle, real map target, no free food/XP, and partial/terminal JSON evidence. Isolated source worker supplies the scenario; integration runs the player.

The direct carried receipt is deliberately conservative: an indistinguishable same-deadline duplicate or physical transfer to a locker, vehicle or ground clears it, so later use cannot certify an unverified relocation. An ordinary deliberate return to the fridge still permits an actual cooling-restoration outcome.
