# Resident clothing hygiene — county simulation

Off-duty, healthy, physically present survivors now accumulate clothing grime from actual accepted movement through wet grass, mud and pond water. Buildings, dry pavement, piers, stairs and vehicle travel do not create grime. Their original clothing palette remains the source of truth and the renderer applies a reversible grime tint.

A resident with at least 40% grime may seek a real accessible sink, bath or shower in their claimed home during daylight. The wash is interrupted by danger, work orders, exhaustion, injury, blocked access or competing fixture use. It takes eight uninterrupted simulation minutes after physically reaching the fixture. One surplus clean litre is used only at completion: at least two litres per living assigned resident remain protected (minimum two). Remote simulation cannot consume water for this action. Completed washing reduces grime by 65 points. Saved grime persists; transient journeys cancel on load.

Verified with the full standalone model including positive muddy travel and a physical wash, protected reserve, remote, locked fixture and command cancellation tests. Real Unity runtime, EditMode and PlayMode source compilation passed. The new save test and expanded Mac scenario await actual Unity execution in the next candidate; do not call those runtime checks passed until evidence exists.
