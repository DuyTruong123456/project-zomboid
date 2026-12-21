# Individual weathered/scavenged fixtures

House and institutional objects now have deterministic, instance-local material
aging across enamel, timber, textile, mechanical, plumbing and storage families.
Ash Terraces and Sawtooth objects are more neglected than the original shelter.
Each object keeps its own base finish with modest shade, warmth and satin wear;
textures, material assets and other renderer property blocks remain unchanged.

Only detailed chunks participate. Each has at most six high-quality or three
economy flat-surface mark candidates. On suitable door/panel meshes and flat
tabletops/box/work surfaces, a small combined mesh paints chipped paint,
abrasion, drips or scratch strips directly on the animated surface. Narrow
curved/volumetric surfaces get material aging only. Some cabinet reverse faces
also have bare, scuffed paint that is visible only after the container is
actually searched, open, and empty. No loose extra items, text, highlight,
new loot, collision, lighting, interaction, or state mutation is introduced.
Existing doors/windows, security alarm panels and siege effects are excluded.

State policy follows real model data:
- Unsearched supplies (even if open) never advertise stock or item condition.
- Searched closed fixtures remain scuffed but do not reveal exact stock.
- Searched open containers and actual placed table items render the existing
  real item model; condition tone reflects its real item condition, never fake
  damage to the fixture itself.
- Known empty open containers lose the actual loot model, with subdued interior
  wear and a bare scrape on selected cabinets; closing hides the bare scrape.
- A broken non-passage fixture receives additional matte wear until actual repair.
- Removed fixtures remain hidden.

Renderer/submesh tints and original colors are captured once on chunk creation
or actual item-model swap. Only state/condition tier changes update property
blocks. Any renderer already carrying a custom property block is left alone.
Per-submesh overrides created here are cleared before returning model, moving
part or item to the pool. Scratch meshes follow the actual animated parent;
they are detached, hidden and destroyed on release. Full details add at most
six primary and six conditional reverse mark renderers per detailed chunk
(economy three and three). No allocations in steady per-frame wear updates.

## Verified pure domain results / Unity pending

The actual pure domain model was compiled in the isolated draft using bundled
Mono without launching Unity. Across 253 generated floors, 4,220 supported
fixture instances in six families were found, with 1,402 selected surface
candidates, all six/three capped. Candidate identity, passage/security
exclusion, and real stock/search/open/condition/break state policy passed.
Two EditMode tests and a PlayMode regression exercising the real kitchen
search/empty/pooled cleanup path are included but require Unity execution.

## Native screenshot/use recipe

Dale apartment (Ash Terraces, parcel 19) is an ideal first walkthrough.
Fridge 1906 at (-77.60,-21.83), three food items; cupboard 1909
(-76.23,-22.58); medicine 1924 (-77.55,-13.85). Stand near fridge at
X+1.02, same Z on ground floor, no enemies/scares. Present and capture:
1. Closed weathered refrigerator / room furnishings, verify wear rig and
   shared materials unchanged.
2. Open but unsearched, actual fixture state Weathered with no content,
   no known-empty reverse mark.
3. Actual Search action, simulated Step until searched, existing real content
   model displayed, state SearchedOpen. For the local synthetic damaged-loot
   fixture set condition 25 and verify visible content tier3 only.
4. Take all three items through real app action; no content, EmptyOpen. If
   selected reverse panel is geometrically suitable, its bare rub appears.
5. Close cabinet, reverse mark hidden; verify no new interaction choices.
6. Visit >34m away, streamed chunk release clears material blocks and destroys
   exterior/conditional mesh roots before pooling. Return and compare the
   same deterministic fixture profile and state; no stale marks on other props.

For institution diversity review Mercy upper ward449 Fridge44914 (50.29,46),
Medicine44913 (50.29,44.18); police407 evidence box40713 (-12.78,-73.62);
Willow61 lunch fridge6118 (-20.02,-55.50); Galleria463 freezer46321
(22.04,-1.00). Review table and flat drawer angle/geometry in actual frames.
Run existing physical door/window siege, security alarm, hospital, police,
campus, furniture, road/stream and save tests to catch visual regressions.
