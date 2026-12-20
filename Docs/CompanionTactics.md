# Survivor companion behavior

- An armed survivor holds fire if the player, another ally, or a known survivor crosses between them and the infected. A teammate calls this out only when blocked and nearby.
- Mobile teammates and guards can step aside to find an unobstructed lane. Stay and Hold won't move a companion just to take the shot.
- Companions under pressure consider open retreat paths instead of walking backward into a wall. Camp guards return to their post when danger isn't immediately next to them, rather than following infected away.
- Existing save and command formats are unchanged.

Try recruiting an armed survivor, setting them to Hold, and moving across their view while an infected approaches. A mobile teammate can move aside; the Hold order keeps them put. To reproduce the canned scenario without touching normal saves, start the Mac executable with `-companionSmoke`. Evidence: `Builds/Reports/CompanionTactics`.
