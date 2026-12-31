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

## Order within a single list

The [live order test](../../../tools/parity/test_x3_drill_live_order.py)
uses the normal movie checker to verify the BK2, every input, the
unassisted trace and the recording. Set `XSHARP_TEST_X3_TORNADO_TRACE`
to the private JSONL or JSONL.GZ from `PackagedMovieTraceTests` for
this one movie, along with the usual movie, capture and ROM paths.
Run `python -B -m unittest test_x3_drill_live_order` in `tools/parity`.

For each of the 2,035 inputs, the US X3 CPU replay checks low WRAM
and supplies six transient list orders to a second actor comparison.
Only the list positions come from the probe. It observes 7,224 entries
in total. The charged slot `$10D8` appears twice on 784 and 1820. The
test verifies these repetitions and leaves their indices ambiguous.
No tied pair depends on either duplicate. Both reports agree on every
field outside the same-layer comparison.

| Trace | Equal | Different | Unavailable | First difference |
| --- | ---: | ---: | ---: | --- |
| Before, end of task | 12,441 | 1 | 3,690 | 1508 |
| Before, live lists | 15,388 | 744 | 0 | 467 |
| After, end of task | 12,442 | 0 | 3,690 | — |
| After, live lists | 16,132 | 0 | 0 | — |

At 467 both ordinary drills share selector 2. The list submits
`$10D8` before `$1118`. The first slot now draws in front. The extra
evidence resolves the order of the mapped pairs only. Unsupported
selectors and actual pixels still require their own observations.
