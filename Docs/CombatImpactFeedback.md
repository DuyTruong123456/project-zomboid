# Physical combat feedback
Owner addition 2026-12-22: hitting, shooting, and being bitten should feel like a physical interaction, with visible blood/contact effects.

## Implemented in this candidate source
- Actual accepted combat contacts publish a bounded transient event, including target, floor, pre-displacement location, direction and actual game hit region. No events for misses, walls, wrong floors, cooldowns or decorative actions. Stair bites are included.
- Existing authoritative health, injury, bleed, dismemberment and articulated death rules remain intact. Forced displacement checks actual swept physical walls and living neighboring bodies; a contacted nearby body can show a small non-damaging stagger, never fabricated blood or damage.
- Directional living actor recoil follows the actual target's contact direction rather than unrelated prior player injury.
- Small pooled droplets originate at actual animated rig-derived contact points, travel in a stylized visual arc, stop at the existing wall/floor, and create a bounded irregular floor mark. Cosmetic ground marks fade on game time, faster outdoors in rain, and are not actual tracking cues. Deep water and stairs do not produce floating floor marks.
- Temporary cosmetic body marks are parented to the impacted moving rig bone. They follow the original animation/physical pose, expire, and do not mutate shared geometry/materials or persist through save/load. The existing bleeding footstep scent system is separate.
- Quiet camera/economy limit burst count; no camera shake or new gameplay weapon changes. No real-world technical representation is implied.

## Validation
The complete standalone model suite explicitly exercises accepted melee/shot/player bite, collision/body response, wrong-floor and wall rejection, cooldown, bounded event capacity, and the complete existing interaction-route regression. Actual Unity player/runtime/EditMode/editor source compilers pass. A separate real disposable-save test checks that injuries persist but transient feedback does not replay. Native smoke coverage exercises actual melee, shot, player bite, floor and attached marks, and expiry; final Unity import/runtime/native play remains pending until the queued signed candidate completes. Existing tests of physical ragdoll and detached sections are retained.
