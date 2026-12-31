# P02 · Ground dash and dust after the first hold

The [arc study](p02-x3-arc-clock.md) left 15,154 master clocks
unassigned on 756. Four terrain reads already have their own
charge. The movement and animation services also remain separate.

| Entry | New charge on 756 | Observed inputs |
|---|---:|---|
| Player preparation | 4,820 | 3,242 for held fire, plus 1,578 to accept the dash |
| First action | 8,572 | 4,996 for startup and 3,576 to reserve slot ten |
| Dust actor | 1,762 | The new slot runs script setup immediately |

The [action clock](../../../XSharpShared/Engine/Parity/X3PlayerActionClock.cs)
also handles the next charge threshold. Level eight compares the
incremented timer with 200. The dash reads its dust budget after
startup resets it. When a search is due, each occupied **word** costs
174 clocks. Exhausting all forty slots leaves the budget unchanged.
The [dust clock](../../../XSharpShared/Engine/Parity/X3DashDustClock.cs)
tests the previous marker before the tick. Initial setup, active
work and release use distinct paths.

The full private export adds 292 preparations and 284 rightward
dash bodies for 1,617,586 clocks. It projects every ordinary dust
call, including 181 initializations, 4,344 active visits and 181
releases, for another 1,508,454 clocks. The separate 25 pilot
visits are excluded from these counts. Comparing all 5,541 rows
against the previous export preserves all prior inputs, handler
observations and totals. Only the new fields and the downstream
residuals change.

Run the [private CPU export](p02-x3-player-tail-clock.md) with
`test_x3_dash_dust_work`, `test_x3_catfish_dash_dust` and
`X3TaskClockCaptureTests`. Synthetic controls exercise a full pool,
a high-byte-only occupied slot, both dust scripts, the timer wrap
and the two inhibition gates.

The sweep residual reaches zero through display 759. Display 760
still has 6,166 unassigned clocks with a marker-triggered spark.
This study uses exported processor state. The independent replay
still diverges at 734.
