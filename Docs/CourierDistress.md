# World Event: Roadside Distress

Dispatch an actual resident with a finite supply load between two claimed settlements. If the courier is genuinely injured on the road and has below 60 health with active bleeding, the existing route reverses toward their origin and opens a distress case. A repaired radio can report the route fix from a distance. Without a radio, the incident only appears when a living player approaches and can see the courier. A fatal attack instead exposes a cargo recovery case when real cargo remains.

The **Chronicle** in the field journal has a Roadside Distress row. Track a call to follow the moving courier's actual position, or a fallen courier's last position. Near the injured courier, **Treat courier** consumes a real bandage (or a real first-aid kit if bandages are unavailable), requires the same floor and a clear nearby sightline, and refuses treatment during pursuit or when infected threaten the resident. The player can use the existing resident supplies interface too. The newly stabilized courier continues the ordinary physical return route and must reach the origin gate. A full origin locker holds the undelivered cargo at the gate until capacity becomes available.

If the courier returns without field treatment, that distinct result is recorded. If a new wound opens before return, the same incident can become urgent again. If the courier dies, **Recover cargo** uses the exact original stock and checks pack capacity and local proximity. It never grants a second load or resurrects the resident. The reward is preserving the real courier and existing goods rather than synthetic bonus items. Every new successfully dispatched route can generate a new incident. Multiple discovered incidents may be reviewed with **Next courier call**, and selecting another does not silently change the current navigation bearing.

Per-resident incident status, visibility, intervention flag, origin and selected tracked courier are saved. Old saves with active wounded or fallen couriers are recognized without creating stock or repeated rewards. Existing settlement/courier routes, terrain collision, ordinary death effects and Rainbreak/story progress remain intact.

## Regression coverage

- `Tests/CourierMissionChecks.cs`: route injury, repeat guard, radio versus local reveal, moving target bearing, remote/combat/no-supply aid refusal, paid treatment, full storage, safe return, natural return, new dispatch reset, fatal attack and physical cargo recovery/capacity/duplicate protection.
- `Assets/Tests/EditMode/CourierMissionTests.cs`: save/load while wounded, stabilized and returning; saved fallen-cargo recovery and one-time inventory; no-radio visibility; Vietnamese labels/dialogues.
