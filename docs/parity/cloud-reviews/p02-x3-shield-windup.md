# P02. The ordinary shield before acceleration

$01:A702 checks pending graphics and the damage gate before
the phase dispatch. The resident dry path at $01:A72E reads
material at (+5, +5), steps horizontally and checks terrain
before ticking the strip. A side hit leaves through recoil.
The last cell can install the flight strip immediately.

The live clock and `X3FrostWindupClock` now share the body
calculation. The live path requires a resident ordinary shield
and a confirmed horizontal step. It uses the actual cue before
rebinding, the previous marker and the sound request. The
material lookup, movement, contact, tick, initial flight cell
and submission retain separate service costs.

The two tight visits skipped by the
[health blink build](p02-x3-health-blink.md) now match CPU work.
At 1449 the second shield stays on image 13. At 1460 it changes
from 14 to 15. A falling shield is already active. The two
visits spend 266,664 and 270,434 master cycles respectively.

* `test_x3_frost_windup` checks the CPU branches and nested
  services. `X3CatfishSpriteRowsTests` adds seven poses and
  9,856 source comparisons across vertical origins and axes.
* Of 64 new projections, 62 match the CPU total. The two short
  estimates are at 2441 and 2492. None of the prior 543 costs
  changed.
* The independent pass now matches 605 CPU totals and all 607
  device and record totals in 607 supported visits. The 21 held
  posts are preserved. The other 4,874 visits remain unpriced.
