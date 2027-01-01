# X3 horizontal dash underflow with the shield

After [the resident markers](p02-x3-steady-markers.md), input 4115 had
the smallest remaining positive margin. Action $54 is still airborne.
It keeps the vertical velocity without integrating Y. At $04:8B1E the
counter changes from zero to 255 after the last horizontal move. Action
$56 then skips the marker, arm decrement and animation tick. The existing
[horizontal spark](p04-x3-horizontal-air-spark.md) checks the new action
and releases its slot for 424 clocks before any submission.

Outside the move and tick, the leftward firing path takes 1,278 clocks
or 1,170 on underflow. Rightward steering saves 20. The isolated CPU
checks cover both directions and the spark branch with a free first slot.
They also confirm that underflow bypasses even a pending spark request.

At 4115 the unassisted sweep now costs 243,848 CPU clocks, 8,719 device
clocks and 13 records, leaving 31,344 clocks to spare. Nine focal checks
went from unpriced to exact. All 13 new projections match on all three
measures. The previous 2,784 projections and all 21 holds were unchanged.
Of 5,481 visits, 2,792 match CPU time, 2,797 match device and records
and 2,684 remain unpriced. Setup and the new projectile allocations at
4102, 4111 and 4112 still need separate checks. The full evidence,
isolated CPU and arithmetic tests and 51 adjacent tests passed.
