# Campus routes and infected physics

The [play guide](../README.md#rescue-survivors-at-the-school-prison-and-mall) explains how to rescue Maya, Owen and Iris. Read the named school or prison clue, not the entry register. After authorizing the prison cells or resetting the mall shutter, keep the required breaker on until the gate is released. Restoring power preserves prior authorization.

An infected retains its missing-limb state on reload. Detached geometry only includes triangles removed by that cut. Short-lived physics rigs still settle out of view. Their positions and detached pieces are not saved. Physics uses isolated local proxies; vehicles still use their own body-contact shape.

## Mac verification

* [Simulation](../Builds/Reports/Campus/Core.txt): prerequisites, power cycling, stairs, recruitment and check-in at a claimed shelter. Continuous input-driven routes also start at each campus entrance and take each recruit back to Greywood without relocating either character. The first route pass disables threats to isolate pathing. A second pass enables authored campus encounters with ordinary infected behavior and scripted aiming; ambient events and unrelated district spawns are suppressed. Maya, Owen and Iris reached Greywood in both passes. The rescue action now waits for a straggler when descending, with an explicit Leave behind option.
* The mall now uses its actual room divisions for discovery and encounters. The first ambush at Willow Academy and the mall is in the rescue wing. Placement searches nearby clear spots behind furnished rooms, outside sight and away from survivors. The prison retains its Cell B threat. Core tests exercise pursuit through an open door, loss of sight after closing it, independent targeting of a recruit, and no cross-floor bites.
* [Edit Mode](../Builds/Reports/Campus/EditMode.xml): 27 passed. [Play Mode](../Builds/Reports/Campus/PlayMode.xml): 6 passed.
* [Standalone smoke log](../Builds/Reports/Campus/MacSmoke.log): all three campuses streamed on both floors. Checks covered live leg loss, detached sections, articulated falls and settling after leaving view. Mac captures: [classroom](../Builds/Reports/Campus/Classroom.png), [prison](../Builds/Reports/Campus/Prison.png), [mall](../Builds/Reports/Campus/Mall.png).
* The rebuilt Apple-silicon app passed strict code-signature verification. No mobile builds or tests were run for this update.

Run `./Tests/Run.command`, `./Tests/Unity.command` and `./BuildMac.command` from the project folder. With the player closed, run the standalone smoke check:

```sh
"Builds/After the Fall.app/Contents/MacOS/After the Fall" -campusSmoke \
  -screen-fullscreen 0 -screen-width 1120 -screen-height 700 \
  -logFile "$PWD/Builds/Reports/Campus/MacSmoke.log"
```

The smoke run does not write to ordinary save slots. It must exit successfully and print `Campus smoke PASS` in the log.
