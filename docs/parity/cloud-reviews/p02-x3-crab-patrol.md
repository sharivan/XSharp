# X3 intact Crablaster patrol and protected player contacts

After [the firing walk](p02-x3-firing-walk.md), the intact patrol
still had no estimate. At $07:B8F6 the two tile tests look 24 pixels
along the stride, at offsets 9 and 17 below the old origin. The first
tests clearance and the second finds support. The animation starts
after the ordinary tick. In the walking branch $07:B8C4 reads the
shift latch at +$35. Entering either marked cell moves the body two
pixels once. When the timer reaches one the latch clears. The pair
and draw use the new position. The probe varies facing, inversion,
cell and latch over 36 combinations. The start estimate currently
requires an upright body and both successful tests.

The first run exceeded CPU time at 3610, 3614 and 3615. At $04:81EC
the old protection timer supplies the draw bit. The decrement costs
198 extra clocks or 268 on the last tick. Hostile contacts see the
earlier gate at $0A62. They take 358 clocks instead of 454 plus a
rectangle test. Pickups and the gravity platform keep their own tests.
An active shield also skips held fire during the fragment wait.
Separate CPU checks exercise the gate, the final decrement and both
fire states. The player and the armor layers submit independently.

The 15 focused visits were previously unpriced. At 4233 CPU time is
239,738 clocks with 9,987 device clocks and 13 records. At 3610 the
figures are 141,722, 5,686 and six. Of 527 new estimates 525 match
all three measures, with the first charge effect still short at 3665
and 4232. All 2,913 earlier estimates and the 21 holds are unchanged.
Of 5,481 ordinary visits, 3,434 match CPU time, 3,440 match device
time and records, six are lower bounds and 2,041 are unpriced.
