# Fictional injury condition and infirmary care

In addition to the existing HP and bleeding loss, an infected hit now leaves a separate wound condition. Protective clothing reduces its initial severity. Untreated bleeding increases it over time, especially while soaked. If it becomes feverish, stamina recovery slows and fatigue and thirst rise; only the most severe condition causes a small continuing HP penalty. There is no automatic zombification countdown.

Treatment choices:
- **Bandage:** stops bleeding and applies a temporary dressing. It reduces the condition a little, then the remainder can improve over time, especially under cover.
- **Salve (antiseptic):** lowers wound condition substantially, in addition to the existing health and bleeding effect.
- **Med kit:** clears wound condition, stops bleeding, and restores health.
- **Infirmary:** at a claimed base with a completed infirmary, open **N → Food & water**, select the infirmary, and use **Treat wound**. It uses one bandage and one litre of camp clean water, restores a little health, treats the condition, and advances ten in-game minutes.

The HUD warns when wound condition becomes serious; the survivor record reports its percentage even when mild. Existing saves without these fields load with zero extra wound condition (their previous health and bleeding remain intact). New saves preserve both condition and dressing. These are fictional gameplay rules and not real medical advice.

Evidence: `Builds/Reports/Wounds` (actual bite, armor, dressing, wetness, severe condition, resource tests, older save compatibility and Mac UI captures).
