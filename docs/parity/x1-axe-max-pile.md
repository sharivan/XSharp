# X1 · Axe Max log releases (A06)

The second pile exposed a one-visit lead. In the packaged stage the
lower log was already at (693,569) on age 67. The USA 1.0 controller
still has (696,569) on that visit. Both select the thrown state. The
upper log then took too long to occupy the lower position.

## Controller order

The projectile pass at `$80:D257` precedes the enemy pass at
`$80:D271`. The lower log has already used its turn when the lumberjack
calls `$81:D19C`. The slot becomes a thrown log at that point and can
move three pixels on its next turn. A reference to the departing
sibling cannot support the other log. The upper projectile checks the
vacancy on its own pass, replaces its index and applies the settling
motion at `$81:B286..B2B3`. The fall ends at the lower fixed height.

| Age after admission | Lower log | Upper log |
|---:|---|---|
| 66 | Resting | Resting |
| 67 | Launched at the original X | Upper index |
| 68 | Three pixels left | Lower index, start of settling |
| 79 | In flight or off screen | Resting at the lower height |
| 132 | Independent | Launched at the original X |
| 133 | Independent | Three pixels left |

The placement flag selects the original pile. Editor piles retain
their previous physics. Native projectile ordering uses the live
slot address. A pending launch and the settling flag survive named
snapshots.

## Scope

`X1AxeMaxReleaseTests` loads stage 2. It reaches the first pile from
the checkpoint with controller input. A retreat exercises X at the
inclusive camera boundary, departure, retirement of both logs and a
fresh admission. Two separate starts align the player and camera on
the later approaches while preserving the preceding movement state.
Their subsequent input and movement determine admission, including
the extra enemy sharing the second column. The third trial stops at
age 104 and does not establish its second release.

The independent original checks are in the research branch's
`tools/parity/test_x1_chameleon_axemax.py`. They retain the original
action and facing passages around a device interval left unread.
These controls do not establish a full run, renderer priority, or
every contact with a released log.
