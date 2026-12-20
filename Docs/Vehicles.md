# AFTER THE FALL | Vehicle implementation report

## Audit before implementation

Unity 6000.3.31f1, URP 17.3, Input System 1.14.2. Assets/_Project contains the runtime assembly, scenes, checks, editor build scripts, settings and Resources/Art. Tests includes the standalone Mono runner and Unity batch commands. Builds and Tools hold players, reports and asset tooling.

* Expedition.Step moves in X/Z, caps frame time and smooths CameraX/Z. GameBootstrapper owns the orthographic camera and pauses for field pages. SurvivorInput and FieldControls use keyboard and safe-area coordinates. Reuse the field panel styling and intercept driving before weapon shortcuts.
* District and Objects use prompts and searchable fittings. CountyView streams lots. The only car model located was covered_car, used in parking and beside Greywood. Neighborhood hardcodes the matching Greywood footprint. No vehicle rig, prefab, wheel setup, driving package, seat animation or engine loop was found. Replace the starter prop. Preserve covered parking elsewhere.
* Objects.Refresh assembles Block geometry and clears the half-metre routing cache. Threats handles sight, noise and route searches. Combat handles bites. ResidentView samples humanoid clips and layers IK. Unity gravity is -9.81 Y with default collision matrix. Gameplay uses planar geometry and floor IDs. WheelColliders would need a second road, terrain and collision representation. Use substepped steering, oriented contact tests and suspension presentation on the existing flat county. No authored road heightfield exists.
* Soundscape synthesizes and pools spatial cues. Extend it with motor and rolling loops. Feed Noise for infected and camp pressure. Reuse Pack for trunks and SaveSlots JSON overwrite with versioned vehicle records. Keep visual objects outside saves. Use a ScriptableObject catalog and a plain simulation so the same state runs under Tests/Run.command.
* Watch for stale path caches, blocked doors, simultaneous walking and driving input, repeated contact damage, unbounded spawned renderers, lights and audio, and older saves with no vehicle records. Test adjacent exits, fixed-step contacts, route regressions, inventory and persistence. No additional packages required.

## Implementation log

1. Foundation. Added VehicleCatalog, MotorPool and starter sedan. Replaced the covered prop at E 6.7 N 6. Standalone C# build and seat transition, safe exit, county and settlement tests passed. Unity asset binding and driving remain.

2. Driving. Substeps, steering geometry, momentum, braking, reversing, traction, collision tests, keyboard and camera, animated entry and a custom sectional body. Mono tests passed acceleration, turn, reverse, brake, impact and moving exit rejection. Unity Edit.command passed. Visual and touch checks pending.

3. Infected. Bumper contacts, decaying knockback, impact cooldown, window attacks and exposed occupants. Standalone build passed low-speed nonrepeat contact, ten-infected collision, glass protection and breach tests. Uses the existing stagger and death rig. No dynamic ragdoll.

4. Survival. Standalone compilation and fuel exhaustion, siphon, refill, item movement, hammer and scrap repair tests passed. Uses four-litre inventory units and existing battery, hammer, scrap and mechanic jobs. Dedicated consumable kits and gas pumps deferred.

5. Vehicle variety. First Mac sedan walkthrough reached 23 km/h and exited at rest. Added Summit SUV with distinct roof, ride height, mass, fuel use, steering and cargo, plus three permanent wrecks. Moved an overlapping wreck after a failed approach test. Standalone tests passed wreck access, empty SUV, refill and damaged-tire acceleration. Other vehicle classes are outside this milestone.

6. Persistence. Unity EditMode passed occupied save/load, orientation, cargo wear, component damage, fuel, ownership, lights, engine, wrecks, duplicate-ID rejection and legacy defaults. The player retains the occupied seat across a save.

7. Feedback and collision. The front or rear bumper staggers a walking target. A harder hit or continued pressure puts it on the ground. Four independent tire samples lift wheels over the body and feed chassis height, roll and pitch. Contact damage requires a fresh tire crossing. The simulation checks creeping at 0.5 m/s and both axle sequences. The Mac player recorded 4.25 cm of peak lift and 1.75 degrees of pitch during a right-side crossing. Engine noise drew an infected in the Unity test. The Mac player also exercised headlights, refuelling and exit. [Watch the three-second crossing](../Builds/Reports/World/WheelContact.mp4).

8. Touch. Tested the Android landscape interface on a disposable Pixel 5 emulator. Created a new slot and used a seeded copy to place the player beside the sedan. Tapped Inspect, entered the driver’s seat, started the engine, switched on lights and held Drive. [Touch driving](../Builds/Reports/World/AndroidDriving.png). Physical-device performance and passenger transport remain unverified.
