# Optional surveyed route preview

The county map now offers **Plan known route** for your actual tracked
objective or user pin. It finds collision-clear direct segments or the
authored road network and a bounded local approach, within explored
districts only. The actual map draws a dotted route and estimated distance.
An interior destination ends at the actual exterior approach rather than
pretending to walk through walls. Start outdoors; unsurveyed or obstructed
routes explicitly report unavailable. The preview is optional, recomputed
when reopening the map or changing the target, and never moves the player,
places a pin, adds knowledge, changes the objective, grants rewards, predicts
infected positions, or guarantees safety. English and Vietnamese labels.

The model test uses the actual shelter footprint as an obstruction, checks
all traversed district intervals, verifies the actual exterior home approach,
refuses unknown destinations and verifies read-only state. Native test
surveyedRouteSmoke exercises the real map, rendered route and Vietnamese
unavailable state. Existing courier and world-navigation algorithms are
unchanged; preview reuses only their conservative swept collision checks and
bounded fine-grid fallback.
