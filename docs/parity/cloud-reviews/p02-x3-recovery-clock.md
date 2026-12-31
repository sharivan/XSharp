# P02 · Restricted dispatch after the first dash

The [spark study](p02-x3-spark-clock.md) left 38,204 master clocks
on 763. A pickup changes the restriction gate during the first $1518
visit. The first record runs in the ordinary loop. The next fifteen
records run in the restricted loop. Both a snapshot of all actors
at entry and one at return lose this transition.

The [recovery clock](../../../XSharpShared/Engine/Parity/X3RecoverySweepClock.cs)
reuses the ordinary empty traversal. Each mask records a condition
at the actual slot visit. An occupied positive header and a negative
one take different paths. The positive case also reads the previous
submission flag. An extra gate test costs 54 clocks, including a
change on the final slot. The fixed actor, snapshot and camera gates
are independent, so 768 can run the camera while returning from
recovery.

| Display | Newly priced dispatch | Still measured inside the sweep |
|---|---:|---:|
| 763 | 30,886 | 7,318 |
| 764 | 31,086 | 7,370 |
| 765–767 | 30,874 each | 6,724 each |
| 768 | 31,196 | 8,276 |

Of the 42 previously unpriced dispatches, 19 held camera visits
and three returns now account for 683,734 clocks. The other 20
visits at 3962–3971 and 4035–4044 defer the weapon pair until after
the enemy traversal. They stay measured in this study.

The isolated CPU control in `test_x3_frost_recovery_calls` starts
from the verified 763 task. It recovers all fourteen family calls.
The remaining 7,318 separate into 3,082 for dispatch wrappers,
1,088 for armor, 1,216 for charge and 1,932 for Frost actors.
The full prefix stays at 156,022 clocks. These four terms are a
diagnostic. The Release projection still receives them in its
residual.

Run `test_x3_recovery_sweep`, `test_x3_actor_sweep_work` and
`test_x3_frost_recovery_calls` from `tools/parity` and the
[complete private export](p02-x3-player-tail-clock.md) under
`X3TaskClockCaptureTests`. Delayed and repeated weapon traversals
in a restricted pass remain measured. The next test should link
the fourteen wrappers to the mixed masks, then check the delayed
traversals. Unassisted playback still diverges at 734.
