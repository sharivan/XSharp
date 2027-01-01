# P02. Earth Commander flight and projectile timing

The projectile sweep precedes the owner. A rotor allocated at
$07:9971 starts at $04:EB26 on the next pass. Four such starts
were missing 2,086 master cycles each. The live snapshot now links
the rotor to the body. A retiring rotating arc also selects routine
4 before its former rotation mode.

For each flying commander, the sweep feeds the existing
`X3EarthCommanderClock` with the home height, direction, angle,
turn delay, wait counter and actor motion. The controller reads
the previous speed before selecting the next one. A turn at the
end of the delay adds 154 or 176 cycles on the two ordinary
branches. The volley at $07:9BC9 searches the projectile slots
after earlier visits. Different first and second reservations
explain the observed 4,200, 4,374 and 4,548 cycle differences.

In the independent CPU export, 530 of 531 projected owner visits
read rotor routine 2. The remaining visit, at 839, reads routine
4 and allocates two rotating arcs. The new owner script at
$3F:85F7 already has timer six when $04:B94A starts. It counts
down to five without changing images. Pricing the pair adds 7,232
cycles and avoiding a spurious image advance removes 574. The
net increase of 6,658 brings that task to 257,912 cycles.

The unassisted Frost Shield pass includes the [slot releases](p02-x3-retirement.md)
and the [palette loop](p04-x3-catfish-climb-orbit.md). All 25 new
anchors in `X3StageClockEvidenceTests` were short before the
changes. Flight work changes 49 of 398 estimates. Exact CPU totals
increase from 307 to 349. No estimate exceeds the CPU budget.
Device clocks, record counts and the 21 waits remain unchanged.
The other CPU paths still need independent checks.
