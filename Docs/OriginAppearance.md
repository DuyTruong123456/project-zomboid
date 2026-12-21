# Survivor origin appearance

The four starting backgrounds now have distinct practical silhouettes on the
actual animated survivor skeleton, beyond their existing skin/clothes palette.
Mara Bell has a front-left faded canvas satchel with flap, seam, fastener,
diagonal strap and pale cloth upper-arm band. Eli Mercer has two work-webbing
straps with faded visibility strips and buckle, belt and flat worker pouch.
Noa Vale retains the forest hoodie with a weathered scarf and folded edge,
short scarf fold and field-map pouch. Morgan retains the original travel jacket
and has zero new visible parts.

These 22 low-poly render-only pieces are built once on the player's bind pose,
using built-in mesh filters/renderers without the primitive collider factory.
Waist/chest/neck pieces are supported by the actual spine and the medical band
is parented to the left upper-arm bone. No new tool, weapon or armor object,
pickups, inventory state, gameplay modifier or save field is introduced. Front
and left flat silhouettes avoid back-mounted pack, helmet/crown and right-hand
weapon placements. Only one 7/8-piece cohort may be visible; NPCs and infected
never get the player cosmetic groups or per-player material changes. Each
mesh uses an individual property block on the shared material, and returning
to Morgan clears the original skinned-mesh overrides. Reset/enter/load does
not recreate any accessory pieces.

The selection screen has one short clothing/accessory caption per survivor.
The live record profile uses the origin accent color and caption next to
the role; all four captions also have Vietnamese translations. Its existing
actual rig portrait naturally includes upper-body accessories.

## Verification so far

The pure C# origin appearance probe compiled with the actual bundled Mono
compiler/runtime in the isolated source draft, no Unity editor invocation.
All four real origin selections and three actual existing personal-story
location/action chains passed. It reported Morgan 0, Mara 7, Eli 8, Noa 7:
22 distinct accessory specs in total.

One EditMode test covers cosmetic limits, distinct anchor/spec identities and
localization. One PlayMode test exercises the real scene player rig, repeats
origin changes and validates the same mesh transform IDs, active cohort,
material-property isolation, Morgan reset, hoodie toggling and a separate NPC's
untouched outfit. These Unity tests and screenshot verification are pending.

## Native screenshot recipe (standalone characterOriginsSmoke)

For each actual new game origin after Begin, require
`survivor.OriginAccessoriesMatch(origin)` and count equals
`OriginAppearance.Count(origin)`. Capture:
1. Character selection in English and Vietnamese (short accessory captions).
2. Actual standing character at home in daylight; close third-person/isometric
   frame showing different silhouettes, then H/Record profile close-up.
3. Crouch/turn and equip or aim normal in-game gear: accessories follow torso
   and medical armband follows left-arm motion, no pack or helmet conflicts.
4. Re-select Clinic after Noa, returning to menu then Morgan: active count
   0 for Morgan, 7 Clinic, IDs reused, no old clothing patches. Reload a
   synthetic saved origin and confirm the same cohort with no regrant.
5. Check known unaffected NPC portrait during survivor selection/changes.

Review the actual rendered frames for excessive garment clipping or any part
hidden by a hand/weapon in the ordinary idle pose. The shared skeleton is
intentional; these are cosmetic identities, not new body types or stat grants.
