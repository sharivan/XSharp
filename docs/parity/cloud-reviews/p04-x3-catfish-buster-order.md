# P04 · Catfish opening after the Tornado Fang order correction

**Opening OBJ order verified through display 537 on the X3 USA game.**
The [CPU controls](../../../tools/parity/test_x3_catfish_buster_order.py)
and the unassisted package agree on all 10,820 comparable same-plane
pairs. Player position first differs at 538. The movie remains open.

## Repeat the measurement

Use the US X3 ROM and the existing private capture, movie and package
paths. Set `XSHARP_TRACE_MOVIE` to the absolute path of
`Catfish Stage (begin).bk2`, set `XSHARP_TRACE_OUTPUT` to a new absolute
private `.jsonl.gz` path and run the Release test
`PackagedMovieTraceTests.RecordUnassistedLogicFromInitialState`.
The export uses the original allocator. Supply no timing assistance.
In `tools/parity` with `XSHARP_TEST_ROM_X3`, `XSHARP_TEST_MOVIES` and
`XSHARP_TEST_X3_CAPTURES` set, run

```sh
export XSHARP_TEST_X3_CATFISH_BEGIN_TRACE="$XSHARP_TRACE_OUTPUT"
python -B -m unittest test_x3_catfish_buster_order test_x3_zero_buster
python -B test_x3_catfish_buster_order.py --trace
```

The diagnostic verifies movie and capture identity across 1,355 states.
It replays the original CPU from the previous low-WRAM state over
247–537 and collects 2,031 entries just before OBJ packing. No list
contains a duplicate. CPU replay supplies the reference side only.

## Why the order differed

The original report at `6bee67060` reproduces on `2a5315e09`. There were
10,159 matches and 542 inversions. Buster shots account for 204 and
the lift deck accounts for the other 338.

* At 319, queue zero contains the half charge `$10D8` (ID 1) followed
  by the dash shot `$1118` (ID 6). The package reversed them. At 335
  dash dust `$1878` follows both shots, with spark `$1898` in queue two.
  The [request path](../native-code/x3/x3-hyper-charge.md) clears the
  selector at `$04:A54C`. The X3 buster now uses list zero for ordinary
  and interrupted requests, breaking ties by the owned weapon slot.
  An active second stock selects four at `$04:9CAD` for either pilot.
  The existing named snapshot field `ZeroFollowup` records this at launch.
* At 350–356 the old spark slot carries impact `$09/01`, sheet `$17`.
  `$01:F4F5` selects `$FF`, ahead of queue zero. The initialized effect
  leaves this byte for slot reuse. The comparison uses the atlas cell
  from `Impact`. Cells 0, 1 and 2 last 4, 2 and 1 visits respectively.
  The CPU retires the object at 357 with one tick left on the marker.
  The atlas timer measures a different interval.
* The [lift](../native-code/x3/x3-actor-26.md) enters `$0D58` at 495.
  `$07:E3F6` selects six at 496. Its first submission at 497 follows
  `$0D18` in the enemy walk and both shots in list four. The motor
  takes `$1858` at 541 with selector four at `$07:E62D`. The original
  CPU submits it after `$1358` at 542. The package checks the motor
  order separately because the interrupted task falls between these visits.

## Verification

The new [buster](../../../XSharp.Tests/X3BusterOrderTests.cs) and
[lift](../../../XSharp.Tests/X3LiftOrderTests.cs) cases gave 10 failures
and four passing controls on the old engine. All 14 now pass, including
both allocators, slot reuse, both charge sizes, the imported X1 and X2
host cases and the snapshot field. The [B447](b447-zero-buster.md)
controls cover Zero. The trace test also failed against the old engine
after adding 119 impact pairs.

| Comparison through 537 | Equal | Inverted | Unresolved |
| --- | ---: | ---: | ---: |
| Live CPU lists, original coverage before | 10,159 | 542 | 0 |
| Live CPU lists, including impacts before | 10,278 | 542 | 0 |
| Live CPU lists, including impacts after | 10,820 | 0 | 0 |
| End-of-task image, including impacts after | 8,169 | 0 | 2,651 |

All 12 buster fields match over 77 observations. All seven impact fields
match over seven visits and the slot is released at 357. The deck has
43 matching positions, 42 initialized states and 41 visible priorities.
The [Tornado Fang control](../../../tools/parity/test_x3_drill_live_order.py)
uses its own unassisted export and live CPU lists over 2,036 states.
It retains all 26,702 matching pairs and both recorded duplicate slots.

## Timing boundary

At 538 the [CPU interruption](p04-catfish-interrupts.md) occurs at
`$03:8F9C` while emitting the deck. Both native counters hold. The
package advances once and moves an extra 885/256 pixels right and
512/256 down. At 833 the two counters advance on both sides. The
previous samples both have `$09CE=FF`, but only the second can clear
the post before vector entry. A test feeds each previous state to the
CPU and counts calls to `$00:9987`. The order change leaves dispatch
timing untouched. This comparison does not certify the full demo.
