# Crafting ledger and useful field recipes

Access the actual Backpack/Pack and choose **Crafting ledger** in the right-hand panel. Browse two three-row pages or type a title, output, ingredient, category, place, or tool. English and Vietnamese tags are searchable with or without Vietnamese diacritics. Search focus suppresses normal keyboard shortcuts so typing does not change game screens or drop items. Clear returns the complete list.

The selected recipe shows actual ingredient availability (backpack and raw jug, not remote lockers), requirements, tool/place, duration, output and a specific blocker when unavailable. The action calls the same model used by legacy direct Craft(0–3) callers. No inventory changes occur during browsing or preview.

Original healing salve, shelter door frame reinforcement, shelter signal and fishing rig retain their existing material requirements, shelter location, milestone/unique flags, original decreasing legacy craft duration and fishing workshop practice. An atomic staged-pack transaction now prevents partial costs, including when consuming ingredients frees output space.

Two additional fictional noncombat recipes are available:
- **Field dressing:** one actual cloth → one existing bandage; eight in-game minutes at the shelter, a genuinely nearby world workbench or completed local camp workshop.
- **Boiled travel water:** one actual raw litre from the existing four-litre jug → one ordinary clean water item; ten in-game minutes at a genuinely nearby powered closed oven or fueled safe field campfire. The oven must remain powered for the duration; the actual campfire time simulation debits existing fuel, with enough reserved for possible rain. No raw water/fuel/pack changes if blocked.

New actions are safe-location gated, consume real time and never add skill points or artificial rewards. No new inventory item IDs, assets, weapon recipe or persistence fields. Existing recipe results save through their original pack and mission fields. Original challenge/story mechanics and all cooking/vehicle/community interactions remain separate and unchanged.
