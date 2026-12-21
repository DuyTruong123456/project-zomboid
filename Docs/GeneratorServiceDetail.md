# Generator service detail

Portable generators now receive a small mounted condition indicator, soot-dark vent and four (two in economy mode) subdued exhaust wisps. Installed camp generators use the same real diesel/ready gate, after construction completes. Off, damaged, exhausted and construction states do not emit exhaust. Low real fuel changes the indicator to muted amber.

This is render-only. There are no colliders, new interactable fittings, noise events, added lights, inventory or environmental damage. The existing fixture bulb now follows the same actual powered-and-fueled state. Generator service geometry is built only for visible detailed ordinary fixtures and nearby ready camp installations; prop pools, bay rebuilds, scene shutdown and removed objects release their dynamic exhaust meshes.

Model checks: real portable refuel and 180-minute cycles, real camp construction and diesel depletion, bounded deterministic exhaust and reduced-motion samples. The native scene test exercises both actual models, material/state changes, hidden exhaust, no colliders/point lights and lifecycle cleanup.

Native visual recipe: approach an existing portable generator in a detailed interior, repair/refuel with real resources and switch on. Inspect the small olive service lens and short gray vent exhaust, then switch off. A remaining final fixture fuel cycle (or a camp generator with <=60 diesel minutes) shows muted amber. At a claimed camp, complete a real generator, fuel it with a can, observe it operating, then let diesel exhaust; no visible wisps after shutdown. Economy mode keeps at most two tiny quads. Nothing is added to the map or the player's inventory.
