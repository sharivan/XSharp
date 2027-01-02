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

## Rising effect and reef colors

The earlier palette interpretation was incorrect. The allocation in
$82:FC7E uses the small effect pool at $1928. Entry $17 there resolves via
$80:F3FD to $82:EE62. Parameter $01 selects the same rising bubble used
by Gulpfer. The type 2 palette selector $17 uses a different table.

A controlled pass through the packaged stage first failed at X=2385
after crossing the last marker at 2384. The ice-blue rock highlights in
row 5 had been replaced with the later flat water colors. The new
regression reaches camera X=2525 and checks color 85 against $7AD6 in
the Snes9x capture. A separate test crosses the real selector at X=3712.
The native preparation and release probes are in test_x1_sea_attackers.py.
