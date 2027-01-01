# P04 · First unassisted Catfish hold

**The opening now holds 538 and advances 833. The first position
difference moves from 538 to 878.** The test uses original object slots,
the initial state and the recorded pad. No trace or saved interrupt
position enters gameplay. The opening and climb remain open.

## Mechanism

The X3 [CPU work measurement](p04-x3-catfish-task-cost.md) accounts for
277,240 master cycles before the camera event scan on display 537.
The opening starts during READY with an uninitialized player. Once
ordinary follow is active, the clock uses the preceding effective and
requested camera limits. In background mode `$0E` the imported offsets
apply to half the horizontal scroll and the full vertical scroll. The
diagonal camera move crosses both 16-pixel boundaries on both planes.

The live task prices X's fall, the active deck, Head Gunner, the volley,
two sparks, palette programs, two regions, dash dust and armor followers.
It consumes the same actor and sprite clocks as the Frost Shield path.
The first live estimate has 276,648 CPU master cycles before the event
scan, 12 records and a minimum CX4 cost of 8,977 cycles. The missing 592
CPU cycles are left out. Even the earliest possible acknowledgement misses
the next post. That display retains the player and actors and consumes one
pad sample. A missing player or camera retires the estimate without holding
an input.

## Verification

Run the [integration tests](../../../XSharp.Tests/X3CatfishStageTaskTests.cs)
and `X3StageTaskAdmissionTests` in Release. Use the three X3 capture sets
and US image described in the [work measurement](p04-x3-catfish-task-cost.md).
The new opening test failed on the previous scheduler at 538. Over
247–877 the unassisted run now agrees on both clocks, fixed-point
position, velocity, camera and RNG at every display. Its sole hold there
is 538. The test for both counter deltas also fails on the earlier
unassisted trace.

For the complete run, repeat the [private export](p04-x3-catfish-buster-order.md)
with each of `Catfish Stage (begin)`, `Catfish Stage (climbing to body armor)`
and `Frost Shield`. Set a separate private path for each output. In
`tools/parity`, run

```sh
python -B compare_movie_scene.py --movie "$XSHARP_TRACE_MOVIE" --trace "$XSHARP_TRACE_OUTPUT" --captures "$XSHARP_TEST_X3_CAPTURES" --output "$PRIVATE_REPORT"
```

| Run | States | First position difference | Task observations |
| --- | ---: | ---: | --- |
| Opening | 1,355 | 878 | Both counters agree on 0–877. The held display has no second OBJ pack. |
| Climb | 1,364 | 155 | The first hold still advances. Position, velocity and camera retain their previous first differences. |
| Frost Shield | 5,516 | 2,905 | The adjacent first batch retains all 14 holds through 2,904. |

The opening has 638 matching joint movement, camera, health and RNG
observations. 240 startup states lack the joint fields. All 1,115 available
health and charge observations agree. At 878 the original pauses after a
wall kick and the live game advances one task. The first differing player
image follows at 884.

## Remaining actors in this run

The opening's 14,076 occupied slot observations have 13,418 unique matches,
568 unlinked and 90 differing selectors. Another 485 managed claims point
at empty records. In 247–877, there are 8,034 matches and 22 unlinked
records. The latter start at 835 with an explosion in `$18F8`. The armor
followers disagree on the pending bit at 271–275.

The end-of-display view first detects an inversion at 792. Inspecting
the active lists on 247–877 finds the earlier pair at 756, drill debris
`$1858` and placed health `$1518`. Over 630 submitted tasks there are
4,058 entries, 18,000 equal same-plane pairs and 559 inversions. None are
ambiguous. Health items, Head Gunner rounds and exhaust account for these
remaining order errors. The climb retains the first end-of-display
inversion at 107. The earlier buster and lift correction improves the
climb from 2,911 equal and 1,296 inverted to 3,004 equal and 1,203
inverted, with 1,539 unavailable on both runs.
