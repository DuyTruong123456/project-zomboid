# Engineering and design choices

- Prioritize a local macOS application. Use Unity 6000.3.31f1 with URP 17.3, Input System 1.14.2, the built-in JSON module for saves and Unity Test Framework for automated checks. The mobile targets share the same C# gameplay.
- Keep the small town authored and deterministic. Six secondary sites support the clinic trip and radio mission. The pump house expands the map to nine sites. Ordered site definitions serve as save identifiers. New entries must be appended.
- Use flat world collision and a bounded search grid. Checks for sight and attack share the same obstruction rules. Distant agents retain position while inactive. The simulated day advances when sleeping, with barricade damage and an outside spawn.
- Keep backpack and map panels paused for single-player readability. Standard mode respawns from a living checkpoint. Hardcore writes a terminal record after death. These are local modes with no anti-cheat enforcement.
- Let ordinary walkers pound on the door and reserve destructive forced entry for brutes. Active-population tests found ordinary walkers could otherwise destroy the starting barricade during the short walk to the bed.
- The initial mobile builds use landscape, low quality, a left stick and tap buttons. Quality changes shadows, rain density and frame cap. The higher preset targets 60 fps and the lower one 30. These are caps, not measured frame rates.
- Bundle CC0 models and original architectural modules in Resources. Reuse shared materials, synthesized sound effects and a bounded voice pool.
