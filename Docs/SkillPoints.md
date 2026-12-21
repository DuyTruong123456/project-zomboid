# Exploration and mission skill points

The Survivor > Skills page now displays earned skill points from exploration and mission completions, spent points, and permanent talent ranks. Practical skills still gain XP from actual use; their existing rank thresholds and daily caps are unchanged.

Rewards are finite: first actual visits to the eight districts beyond home and 20 marked landmarks grant 1 point each; each completed default/main campaign chapter and each distinct side/world objective (survey, walkers, storm report, hiker rescue, Rowan's relief, regional recovery, Mercy medical production, municipal network) grants 2 points; first filed report of each repeatable field lead grants 1. The future personal-story completion hook grants 3 once. Tracking, duplicate visits/reports, failed turn-ins, and repeating leads on another day do not grant additional points.

Talent ranks 1/2/3 cost 3/5/7 respectively. Trailcraft adds 4 percentage points each to gather-time and crouched-noise reduction, Care adds one wound-care bonus rank, and Workshop adds five percentage points construction speed per talent. These stack with the existing XP ranks, without bypassing XP caps. The saved claim ledger derives the point balance; spent points derive from bounded talent ranks. Legacy saves are quietly credited for visited districts/landmarks and completed objectives available in their saved state; reload preserves the same balance.

Personal storyline integration: call `AwardPersonalStoryOnce()` only when the separate story's genuine completion state becomes true. For migrated saves with a completed story, use `AwardPersonalStoryOnce(false)` to suppress notifications.
