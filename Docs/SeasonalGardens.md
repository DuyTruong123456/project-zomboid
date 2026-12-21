# Seasonal garden growth

Existing outdoor raised beds now respond to the persisted county calendar's existing gradually changing ColdLoad. This is a deterministic fictional growing model rather than a real agricultural forecast.

The first fourteen survival days (18–31 August), and every subsequent summer, use precisely the original growth and moisture rates. No plant IDs, seed costs, fertilizer, soil requirements, growth stages, water input, yield, rank bonuses, harvest seeds or Linh mission conditions changed.

At the coldest part of winter, growth multipliers are approximately:

- Potatoes 78%, carrots 82%, herbs 75%, cabbage 86% (cold-tolerant).
- Tomatoes 52%, corn 50% (warm-season).
- Beans 67%, pumpkins 61% (temperate).

The autumn and spring rates transition continuously with the existing county calendar. Even the slowest crop still grows at half normal speed if moist, so there is no season lock or impossible winter food route. Moisture demand decreases gradually by at most 15% in cold weather, without creating water; existing real rain, raw/clean irrigation, upgrade automation, dry-plant death, and resident duties continue to operate. The garden uses existing soil penalties as before. Real planted crops retain accumulated growth when the season changes; no seasonal reset or new persisted fields occur.

Food & water now shows the selected crop's real seasonal suitability and growth percentage, along with estimated remaining hours under current season and soil if watered. This is not a guaranteed weather forecast, and future season changes and water availability may alter progress. Both English and Vietnamese labels use the actual same crop names and calendar.

## Native acceptance

1. In a regular new run, open the actual claimed settlement's Food & water page and select a raised bed. On day one, inspect several seeds: all show 100%, retaining their original base estimated duration. Exercise Linh first harvest normally; tool, seed, water, finite output and replant records must remain intact.
2. In a separate test run, set persisted survival day 137 (01 January, Year 2). Use two real prepared beds, select corn and cabbage, spend one seed each and water via the real Water action. Inspect the same native panel. The cold-tolerant cabbage displays substantially higher relative speed and both remain plantable.
3. Advance the actual in-game clock an hour. Compare normalized stage growth (growth fraction multiplied by seed's base hours), not raw growth fractions across differently paced crops; confirm slower rate in winter, seasonal water reduction and actual paid irrigation. Dry beds never grow without water or genuine rain. Assign a real Farmer resident and verify seed/irrigation/harvest duties.
4. Cross the November/December boundary (survival day 105→106) during a real time skip and compare small clock steps in an identical test state; compare exact stage, date, wetness and soil. Save/load a planted winter bed at day 137; compare its exact growth and moisture and continued advancement.
5. Keep a winter cabbage bed irrigated with actual water and harvest it when mature. Confirm precisely the original base yield plus rank bonus and recovered seeds. No second harvest without replant. Capture English and Vietnamese Food & water views with Cold-tolerant crop/Cây chịu lạnh, Warm-season crop/Cây ưa ấm, and Watered estimate/Ước tính khi đủ nước.

Pure CountySeasonChecks.GardenChecks checks two complete years for valid smooth bounds and actual summer/winter crop progress, finite watering, winter assigned farmer, exact harvest, and midnight time-skip agreement. The complete pre-existing model regression suite, including Linh first harvest, ran in isolation. CountySeasonTests.ActualPlantedGardenSeasonAndGrowthSurviveSaveSlots adds an actual Unity save roundtrip. No live Unity run or project edits were performed by the isolated draft.
