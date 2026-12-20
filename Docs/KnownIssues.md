# Remaining limitations

> Historical baseline. The [county upgrade report](ImmersionReport.md) supersedes this document for the current build.

- The nine locations share modular layouts. Infected of each type repeat the same model and use a common skeleton layout. Attachment and contact tests cover the road, landing poses and the closed shelter door. Tight crowds, furniture, uneven surface transitions and overlapping bodies can still produce brief intersections. Audio is synthesized and the app uses the default icon.
- Door interaction, storage, upgrades and sleep focus on the starting shelter. Other sites use open entrances and one persistent loot cache each. There is no full building construction system, vehicle simulation, NPC faction simulation or multiplayer.
- Ground collision is flat. Some props or wall trim can overlap the survivor visually near corners. The AI uses distance plus line of sight, a bounded local search and the last known position. Tight spaces and crowded entrances may cause agents to bunch up. Distant actors pause instead of following an offscreen economy.
- Survival is deliberately compressed. Bleeding and health represent injury. The medical system has no individual body parts, infection incubation or surgical procedures. Skills provide simple bonuses to melee and crafting. Weather and loot are deterministic.
- The save format is local JSON. Standard mode can lose recent progress after death. Hardcore closes a slot on death, with no server enforcement. A missing or invalid slot cannot be resumed. No cloud synchronization.
- Physical iOS and Android phones have not been tested. Hardware performance, cutouts on other devices, thermal load, accessibility and multi-touch are still open. Mobile uses the same inventory with tap targets and a paused simulation. Mouse aiming and camera zoom are desktop features.
- The Mac build is intended for local play. The APK is a test build. The iPhone simulator build is not installable on a physical phone. Distribution signing, notarization and store submissions are not included.
