# Abandoned landmark traces

Eight existing floors now receive authored-feeling but procedurally deterministic
floor details. Police incident files and torn evidence seals, Mercy charts and
sterile wrappers, Willow Academy notebooks/lunch papers, and Galleria receipts
and faded display tags establish what happened without inventing new loot, gore,
or interactions. All use a small matte mesh per cluster with three shared
finishes.

The planner validates the entire .47m envelope plus .08m margin against walls,
all fittings, room boundaries, open passages and both connected stair landings.
The meshes contain no collider, fixture, pickup or save-state field. Existing
room-reveal and stream/unload lifecycle applies. The high-quality cap is three
clusters per landmark floor, economy two clusters with distinct rooms.

## Verified pure planner / pending rendered verification

The isolated draft was compiled against the actual game domain model using
its bundled Mono C# compiler and executed without opening Unity. All eight
generated floors had three high-quality/two economy clusters. All eight visual
story kinds appeared; all selected root envelopes passed the actual planner
clearance predicate. Two Unity EditMode tests cover repeated deterministic
layout, variety, caps, clearance, legacy fixture counts, passages and stairs;
they have not yet been run by the Unity editor.

Actual player screenshot smoke should position the survivor in the relevant
room on the correct floor, render at least one frame and verify the named
mesh root is enabled while unrevealed rooms' roots are hidden. A representative
set of full-detail cluster centers from the real domain probe:

- Police station 7: incident files (-18.22, -82.43).
- Police upper 407: evidence seal (-16.81, -74.48).
- Mercy hospital 49: admissions charts (42.41, 39.90).
- Mercy upper 449: discarded wrappers (43.39, 44.60).
- Willow Academy 61: torn lunch papers (-20.65, -54.42).
- Willow upper 461: notebook pages (-32.48, -52.97).
- Galleria Mall 63: faded display tags (31.98, 9.14).
- Galleria upper 463: shop receipts (25.12, 9.26).

At each center assert the mesh bounds stay inside the planner envelope and the
root has no Collider. Revisit at distance >34m and return: mesh IDs may differ,
but trace kind/anchor/room remain identical and no obsolete roots persist. Run
existing physical-stair, hospital, police, campus/mall, security-alarm and save
checks against the candidate. The source draft deliberately excludes street
streaming, which should be a separate measured candidate.
