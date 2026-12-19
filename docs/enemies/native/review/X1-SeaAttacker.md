# X1 Sea Attacker dispatch boundaries

The [X1 USA receipt](../sea-attacker-source.json) records the common tail of
the body at 82:A189 and the type 2 event at 82:FB6D. Both call 82:806E after
their first dispatch, including initialization. The body also calls 82:80B4
for visibility. The emitter reaches the retirement check through 82:FC73.
The host now applies the 64-pixel retirement margin on spawn, while the
body keeps its separate 32/16 visibility margins. Disabling offscreen removal
still allows an invisible actor to survive. Neither initial check spends a
timer tick or performs a movement step.

The fatal branch at 82:A19E writes phase 6 and clears the active subphase.
The next dispatch handles destruction at 82:A2CF. The pending transition
now clears the old rise, transformation or swim subphase immediately.

The focused tests exercise both spawns 63 and 64 pixels below the viewport,
the removal opt-out and fatal hits in each active subphase. Previously both
spawns survived until an update, and a pending fatal hit retained subphase
2 or 4. Native slot scheduling, contact ordering and palette timing still
need separate comparison. This review uses static evidence only.
