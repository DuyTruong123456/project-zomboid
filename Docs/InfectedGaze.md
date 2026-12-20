# Directional crouch stealth

Each normal infected now retains a world-space facing direction. The rendered walker follows the same attention direction that the simulation uses, including after saving and loading.

- Calm/searching infected can see a quiet crouched player within their forward arc (about 154 degrees). Nearer peripheral motion is visible too, but a quiet rear approach is possible beyond 1.6 m.
- Standing, sprinting and using a flashlight retain normal exposure. An infected already hunting the survivor keeps its usual sight; close-range danger is unchanged. Wildlife and scripted raids retain their existing rules.
- Accepted noises turn the infected toward the sound's real position. Weaker cues still cannot override an important recent noise. Turns during a last-known-position sweep and actual movement also update facing.
- The Controls panel now explains the stealth tradeoff in English and Vietnamese. C or Left Ctrl crouches; the Y-key scrap diversion can turn attention away, but footsteps, a nearby alarm or light may betray the approach.

This makes deliberate flanking, observing the walker and using distraction meaningful without making close combat or a pursuing horde harmless. Tests exercise front, side, rear, proximity, normal standing exposure, flashlight, stronger audio cues, persistence and the actual Mac crouch key.
