# P01 · X2 Disk Boy shield after Crystal Hunter

The [shield visit](../native-code/x2/x2-actor-disk-boy08.md) starts
at $05:8EBA. The owner check at $05:8FD8 reads modes $04 and $06.
On a capture request the body is already bound to the weapon, but its
mode changes on the next weapon visit. The shield still takes its last
active step, whether attached or returning. When capture starts,
$05:8ED3 selects mode $04 and suppresses the draw. The shield keeps
its last position and releases the slot on the next visit.

The cached weapon lookup now exposes its existing capture-start flag.
The shield uses the motion controller's existing finished state. For
an active shield, $05:8ECF calls the tighter draw window at $00:D859
after the contact test. Leaving the draw window keeps the motion alive.

Four cases failed before the change. Both forms of shield disappeared
on the request and both out-of-window edges still drew. The two inner
edges passed. The focused and adjacent run now passes all 509 tests.
Two new Python cases first failed with missing measurements. The
expanded scene comparison suite passes all 381 tests.

The Burner body receives the request on 419. Its shield in $0DD8
finishes that visit, hides on 420 and is gone on 421. All 678 enemy
observations now link, up from 676. Ordering agrees for 2,042 direct
and 728 supplemental pairs. All 797 gameplay transitions agree.

Neons had three extra draws on 569–571. Across Burner, Neons and Slope
Jumps, all 38, 210 and 179 shield observations now agree in both mode
and draw flag. The controls preserve 917 and 568 gameplay transitions.
Seven and three order pairs remain unobserved in those controls.
Burner still has 602 selector observations outside this comparison.
