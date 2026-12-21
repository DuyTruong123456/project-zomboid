# District façades and real passage-condition cues

One low-profile contextual notice/sign is selected for a detailed non-landmark
ground floor based on actual building plan and district. Ash residences have
torn evacuation notices beside the original murals; rural buildings have aged
notices; ordinary homes have faded resident notices; wards have old paperwork;
shops/diners carry worn STORE/CAFE lettering; depots/workshops have FREIGHT/WORKS
stencils. Major authored landmarks and special set pieces retain existing signs.
These are physical historical county props, not new localization UI, map
arrows, quest targets, access indicators or pickup items. The old shop sign trim
only emits when the actual parcel panel or fueled generator powers it at dusk
or night. No point light or electrical fitting is added. It follows the
streamed wall/cutaway and is destroyed with the existing visual mesh lifecycle.

Real outer windows/doors now have independent painted condition:
- Whole panel shade and modest visible scratches/cracks follow actual panel
  condition bands 95–100, 65–94, 30–64, 0–29, before a real break.
- Only the actual boarded model is tinted by real barricade integrity;
  low integrity can show a shallow scuff on a suitable flat plank.
- On a genuine broken opening, the old panel remains hidden and a few fixed
  jagged render-only slivers hug the edges of the existing opening (glass for
  windows and splinters for doors). The center remains visibly and physically
  unobstructed. An existing true board remains exactly where the game puts it.
- Repair returns the healthy tint and hides scratches/remnants; unboard hides
  the actual board's scuff. Exterior visual damage never changes collision,
  pathfinding, attack, stock, item, save or fixture states.
- Shelters and bespoke clinic passage visuals, all interior gates, existing
  institutional shutters and other scripted security appearances are excluded.

Maximum four exterior apertures per detailed chunk, one sign per eligible
ground chunk. Extra aperture meshes are created lazily when actual damage,
scuff or breach first needs them; each contains modest fixed geometry and one
matte finish. Existing pooled model colors use only cached instance property
blocks, never material mutation. Marks follow real animated parents or the
real broken frame position; hidden/streamed chunks suppress and destroy them.
No per-frame collection allocation or scene polling; cached power fittings
avoid extra Find calls for sign updates.

## Pure domain verification

The actual isolated pure game model compiled using bundled Mono without
launching Unity. 253 generated floors yielded 177 facade sign candidates:
59 industrial stencils, 44 rural notices, 23 ward notices, 14 Ash evacuation
notices, 19 storefronts and 18 residence notices. 76 intentionally excluded
floors/landmarks. 424 exterior aperture candidates passed exterior-only and
four-per-parcel caps. Independent damage, board wear, actual broken and
repaired state policy passed. Two EditMode tests and an actual PlayMode window
action/storefront-power test are included; Unity rendering is still pending.

## Native smoke and screenshot recipe

Dale apartment (19), x=-74,z=-18, front door 1901 (-74,-23.18),
rear window 1902 (-74,-12.82). Stand outside each opening with no enemies;
capture the Ash torn notice near the old mural in daylight. Use
`chunks[19].props.Find(p=>p.o==window)` and its `passageCondition`:
1. Pristine actual window/door shows panelTier 0, no remnant/scuff and no board.
2. For a local deterministic partial-damage fixture set state.condition 55:
   panelTier 2; crack mark if the panel geometry is flat. Actual siege test
   independently exercises these exact condition updates.
3. Actual Board action with player wood, then controlled partial board integrity
   20 or physical siege: panelTier unchanged; boardTier 3; true board visible;
   scuff if suitable flat plank. Unboard through actual action, board and its
   scuffs hidden, previous panel damage preserved.
4. Actual Break action or infected breach: state.broken true, existing panel
   inactive, tiny remnant active, no Collider, opening still traversable.
   Capture EdgeRemnant and compare collision/path before and after visual update.
5. Actual Repair action consumes parts; existing panel restored, healthy
   panelTier 0, cracks and remnant hidden. Move >34m and Present: old
   passageCondition cleared, remnant inactive/destroyed, all owned tints cleared
   before original model pooling.
6. Visit Hardware store 33 (x=48,z=0, front z=-5.18) or Lake diner 35
   (x=50,z=18, front z=12.82). Confirm actual facadeSign root has mesh,
   no Collider/Light. At day its lit flag false. At dusk/night and actual
   panel powered lit true; real Switch off at breaker makes lit false.
   Foundry 37 (x=-74,z=42, front z=36.28) displays static FREIGHT lettering,
   never powered trim. Capture all three district edge profiles.

Existing native passageSiegeSmoke at hospital is especially valuable: it
already executes actual three-infected board wear, unboarded door damage,
broken passage crossing and finite repair. Assert visual tier/mark transitions
after Present and capture its genuine siege frames. Also run existing
landmark, fixture wear, stair, street stream, alarm and save tests; do not
declare renderer/geometry verification before standalone frames are observed.
