# Weather, clothing, and shelter

Rain gradually soaks the survivor. A coat slows that down and reduces chill; boots help in the shallows. The Reedwater boardwalk stays dry underfoot, but it doesn't block rain from above. The physical tarp at Rainbreak Turnout blocks rain even when the road beside it is exposed.

Wet clothes in rain or cold hours make stamina recover more slowly. Severe chill adds fatigue but does not directly damage health. In dry weather clothes dry on their own; indoors and under the turnout tarp they dry faster. When there is an active stove nearby, its heat helps.

At a claimed camp, open **N → Food & water**, select a finished stove, and choose **Dry clothes**. It takes 15 game minutes. It uses an existing fire if the stove is working, or one plank to light a cold stove. The HUD shows wet/cold states only when they matter. The survivor record displays the wetness percentage. New and legacy saves start dry; current values are preserved when saved.

Checks: core travel scenarios, Unity save/reload tests, and the disposable Mac `-weatherSmoke` scenario. Captures and logs are in `Builds/Reports/Weather`.
