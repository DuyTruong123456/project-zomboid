# Regional airfield wayfinding

## Observations from native caea28e
The native expansion scenario screenshot `AirportActualCheckin` showed a wide CHECK-IN sign apparently suspended above circulation, obscuring the survivor. The grounded aircraft screenshot showed a large building-like aft sign and an ornate town street lamp in its apron. These are visual credibility issues, not failures of the original flight-access mission or radio.

## Source correction
- Terminal check-in/departures signs mount directly to the original west wall, positioned from actual desk and seat fittings. Compact signs at dispatch, baggage, apron exit and the cargo cold store/repair bay are positioned from actual passage fittings with two rear tabs per sign. The rendered sign and tabs have no gameplay colliders.
- Generic historic street lamps are excluded from the three airfield parcels. Existing authored apron edge lights, runway markings, wing geometry and ground stay intact.
- Remove the large rear RELIEF FLIGHT sign, substituting two understated stencil words on the existing upper side-shoulder, above its actual windows. Doors, aft boarding position, accessible aisle, cockpit and emergency exit remain unchanged.
- Architectural identity only: aircraft profile still requires a later Blender shell refinement. Native cutaway visibility, sign legibility and stencil flushness are not yet verified.

## Verified
Executed model checks against actual original parcel geometry: seven signs, 14/14 fastening tabs intersect original wall blocks; all overhead signs clear the original door leaf. Existing expansion scenario passes airport broadcast power gate, unique mission marker, pilot, recorder, cockpit and emergency exit. All prior regional geography / palettes / shoulder / facility tests and 220/220 exterior / 5,660/5,660 interior route interactions pass. Unity Runtime and EditMode compile with the actual Unity Roslyn response files. The expanded native smoke now asserts mounted check-in and door signs, absence of historic lamp and both relief stencils; it is compiled only, not executed. No existing assets or paths were changed, and no builds or saves were touched.
