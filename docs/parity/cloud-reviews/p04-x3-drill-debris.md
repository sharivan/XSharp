# P04 · Drill debris priority and submission

At `883dfadf7` the packaged Tornado Fang replay exposed 168 incorrect
effect priorities beginning at 915, a same-plane inversion at 1508 and
24 visible reservations. Neither the weapon nor the debris identified
its original queue. The new [packaged assertion](../../../XSharp.Tests/X3DrillSubmissionTests.cs)
first found a missing selector 2 on the ordinary weapon.

## Original task

The [CPU control](../../../tools/parity/test_x3_drill_submission.py)
advances the 628 tasks from 914 through 1541. It checks the recording
after each task and observes all six lists at `$03:8EB3` before their
counts are cleared. Both allocators invert the facing bit.

| Path | Allocator store | Parent +11 | Effect +11 | Claims | Submitted frames |
| --- | --- | --- | --- | ---: | ---: |
| Charged | `$01:C066` after ORA #$30 | $26 | $76 | 12 | 168 |
| Ordinary | `$01:ABFA` | $66 | $26 | 12 | 168 |

The [charge](../native-code/x3/x3-shared-01af4a.md) forces priority 3
above high tiles. The [ordinary drill](../native-code/x3/x3-pool-f7a8-0e.md)
retains priority 2. The new effect has an image at allocation and first
enters queue zero on the next update. In 1508, queue zero holds
`$1858, $1878` and queue two begins with `$10D8, $1118, $1158`.
The debris at `$1878` therefore wins against the last drill on the same
plane. Both previously used layer zero with the drill in front.

## Packaged replay

The test checks the 1,636 weapon observations, 24 hidden reservations,
336 visible effects and 862 same-plane pairs within those two classes.
The broader actor diagnostic now agrees on 12,442 comparable pairs.
The end-of-task recording leaves 3,690 pairs unavailable. The 32
selected player, camera and RNG metrics stay equal over 2,036 states.
The separate Frost Shield control still agrees on 12,927 order pairs
and 7,914 observations through 733. Its unassisted divergence remains
at 734. Armor state, the projectile at 1485 and RGB remain separate.
