# Milestone evidence · 18 December 2026

> Historical baseline. The [county upgrade report](ImmersionReport.md) supersedes this document for the current build.

The work covers a playable prototype through content expansion. Production art, a sustained performance pass, physical devices and distribution builds remain outside the evidence below. Each platform build runs the simulation and Unity persistence gate before packaging.

| Milestone | Status | Evidence and remaining work |
|---|---|---|
| 0 · audit | VERIFIED | Initial inventory, risks, architecture and estimates recorded in Audit.md |
| 1 · foundation | TESTED | Mac scene launched, controls and door exercised, smooth camera and pointer pad observed |
| 2 · infected | TESTED | Closed-door sight, sound, last known position, attack cooldown, death and crowd checks |
| 3 · survival | TESTED | Consumption, sprint recovery, injuries, splitting, merging, capacity and loot checks |
| 4 · horror | TESTED | Three location events, combat suppression, cooldown and cancellation. Audio reuse tested. Subjective mix needs listening on hardware |
| 5 · world | TESTED | First night with enemies, calendar change, board damage, save and restore. Weather is deterministic. Distant agents freeze |
| 6 · vertical slice | IN PROGRESS | Eight core locations, two base enemies, melee and pistol, needs, checkpoint and shelter loop. Physical mobile acceptance outstanding |
| 7 · mobile and polish | IN PROGRESS | Landscape touch interface, quality controls, capped rates, voice pool, volume and encounter options. Physical device, thermal, battery and accessibility testing outstanding |
| 8 · expansion | IMPLEMENTED | West ridge, North mills, Southbank, pump house, brutes, crawlers, axe, healing salve, crafting and melee progression, framing upgrade, supply notes, radio and pump missions. First expansion pass only |

## Test evidence

- Tests/Run.command exercises the original isolated mechanics and an active-population journey to the clinic, back to the door and through the night.
- The build gate adds a controlled round trip including loot, time, survivor, shelter and population serialization, corrupt saves and hardcore death.
- Builds/Reports/EditMode.xml records six passing tests. Builds/Reports/PlayMode.xml records four passing tests covering scene reload, audio reuse, joint movement, infected meshes, combat timing, weapon clearance and landings.
- The isolated crowd test took 24 ms for 600 simulation ticks in the editor run. It used fourteen infected including a distant one. This measures simulation only. It says nothing about total frame time or phone performance.
- ManualTests.md lists remaining repeatable checks. KnownIssues.md identifies prototype limits.

## Platform checks

The mobile results below predate the Mac visual update.

- Mac · Local application signature verified. Player launched using Metal on Apple M4. Builds/Reports/MacPlayer.log records startup. Keyboard and UI play checks also ran on the earlier survival build.
- Android · Final ARM64 APK installed and cold launched in a read-only Android 16 Pixel 5 emulator. Builds/Reports/AndroidLaunch.txt and AndroidPlayer.log record launch. Touch gameplay on Android was not independently confirmed.
- iOS · ARM64 simulator build installed on the iPhone 17 Pro simulator with iOS 26.3. Checked Continue, Sprint, joystick, door interaction and backpack after the safe-area correction. Xcode build output is recorded under Builds/Reports. The phone simulator was shut down after testing.
