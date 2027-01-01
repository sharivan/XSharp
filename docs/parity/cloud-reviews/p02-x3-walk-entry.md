# P02. Walking from another strip

When the walk resumes at substate zero, $04:83EC seeds the
horizontal speed before the player reads the new direction.
The sign at $AF79 and $CB0B follows the previous facing.
$A62A and $AF9B use the new direction. This visit installs
the strip at $04:B967. The following animation tick, movement
and terrain remain separate.

The isolated CPU check in `test_x3_player_action_work` covers
all four direction pairs with three incoming speeds. A right
start from a right-facing pose spends 4,932 master cycles.
Facing left before dispatch adds 42. Walking left subtracts 22.

The [carried spark build](p02-x3-carried-spark.md) missed this
work five times. The incoming images were 81, 54 and 0. The
new checks at 314 and 4344 gain 4,952 cycles each. Those at
799, 2657 and 2702 gain 4,932 each. The other 393 projections
are unchanged. `X3StageClockEvidenceTests` now finds 394 exact
CPU budgets out of 398, up from 389. All 398 device budgets
and record counts agree. All 21 holds are preserved.
