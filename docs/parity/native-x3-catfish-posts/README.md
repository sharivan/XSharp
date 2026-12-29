# P04 • Catfish tasks across the first two lost posts

Catfish's opening first repeats a gameplay update at **538**. The NMI
interrupts the write of X 1224 for the enemy at $0D58. The climb first
repeats at **155**, after command zero and before the scheduler can
acknowledge the task. These two positions require different continuation
PCs. In both cases the machine resumes its old task without running the
gameplay pass twice.

The [CPU tests](../../../tools/parity/test_x3_catfish_tasks.py) use the
[paired interrupt observations](../cloud-reviews/p04-catfish-interrupts.md)
as conditions. They execute 510 game tasks and 15 intervening interrupts.
All **525 comparisons of the full low 8 KiB** agree, including the return
stack, every pool, pad history, clocks, camera and RNG.

| Catfish start | Initial observation | Compared | Interrupted tasks |
| --- | ---: | ---: | ---: |
| Opening | 526 | 527–542 | 1 |
| Opening | 859 | 860–900 | 6 |
| Climb | 0 | 1–257 | 8 |
| Climb | 644 | 645–855 | 0 |

Each interval begins with one observation. The
[task probe](../../../tools/parity/native_x3_catfish_tasks.py) carries
the active stack, all writes and actor history to the end of that interval.
It uses the [independent input log](../native-x3-wall-posts/README.md),
the recorded $00:8103 or $00:8106 poll phase from $02FD and the supplied
mid-task PC, X and Y. The latter two distinguish multiple executions of
one instruction. Before interrupting, it checks A, P, D, DBR, stack depth,
selector where applicable and the intrinsic CPU time. It also checks that
the inhibited NMI schedules no DMA and that the old task returns to the
ordinary wait.

## What the interrupted instruction owns

In the [submission pass](../native-code/x3/x3-shared-00dd55.md), X can
identify a live source, the previous source, or a fixed slot selected for
the next call. The table gives X as a low-WRAM address with +$0A in
parentheses only when it points into a pool. S is the stack pointer
**after** pushing the interrupt PC and status. CPU counts start at
$00:9987 and stop before the interrupted instruction. They assume ready
device ports and exclude repeated busy polls, refresh and DMA.

| Start | NMI | Bank $03 PC | S | X (+$0A) | Operation | CPU clocks |
| --- | ---: | --- | --- | --- | --- | ---: |
| Opening | 538 | $8F9C | $012D | $0D58 ($26) | About to write integer X to $6220+Y, Y=$A0. A=$04C8. | 334384 |
| Opening | 878 | $8DF0 | $0130 | $0001 | Returned from command zero. | 334154 |
| Opening | 881 | $8F2C | $012F | $0D98 ($18) | Last source remains in X. About to read index $0E for the $0840 list. | 330004 |
| Opening | 884 | $8FDC | $012D | $0D18 ($18) | Final overlapping pointer store, Y=$A0. | 334428 |
| Opening | 887 | $8FA1 | $012D | $1358 ($0B) | About to write integer Y 2321. | 329998 |
| Opening | 891 | $8F8C | $012D | $0AE8 ($00) | Reload +$11 to select its low six bits. | 334400 |
| Opening | 895 | $8FDF | $012D | $1358 ($0B) | The last store has completed. A is still 16-bit. | 334380 |
| Climb | 155 | $8DF0 | $0130 | $0001 | Returned from command zero. | 327756 |
| Climb | 161 | $8DF0 | $0130 | $0001 | Returned from command zero. | 328014 |
| Climb | 192 | $8F79 | $012D | $1858 ($32) | The record count has advanced. A still holds the previous count 17. | 329996 |
| Climb | 237 | $8FCD | $012B | $10D8 ($03) | Y is temporarily stacked during pointer lookup. | 329962 |
| Climb | 239 | $8F67 | $012F | $0B28 ($00) | Previous source. The branch tests the value just read from $0AF6. | 321100 |
| Climb | 242 | $8F6C | $012F | $0AE8 ($00) | Next source selected, before calling $8F70. | 330520 |
| Climb | 245 | $8F95 | $012D | $1A38 ($34) | About to store +$18, Y=$60. | 330512 |
| Climb | 249 | $8F70 | $012D | $1918 ($2B) | Entering the common writer before reading its count. | 319438 |

The records at 881, 239 and 242 need particular care. All three have
S=$0133 before vectoring. The bytes remaining at $0132–0133 are below
the active stack. Treating those bytes as an active return address would
misidentify the interrupted call. At 881 even the previous X still
points at an occupied record. That alone does not establish a current
submission.

## Why starting just before 155 loses work

Stage 05 set 02 supplies resource key $29. Its two metadata bytes
$90 and $2D are needed by 111. The second dependency lies outside the
8 KiB observation. The [upgraded arm shot](../native-code/x3/x3-pool-f7a8-1d.md)
and its three orbiters appear at 107. They maintain independent histories
at $7F:B800, $7F:B900 and $7F:BA00. At 154,
[six active followers](../native-code/x3/x3-pool-f527-32.md) occupy
$1858–18F8 in steps of $20. All six execute $01:8790 and use offsets
−16 or −24 from their own producer's cursor. Their integer coordinates
and submission categories match those entries. A fresh low-WRAM start
at 153 leaves those history pages unspecified. Carrying the writes from
the beginning of the climb supplies them without copying later positions.

The interval starting at 644 separately tests the
[stationary platform](../native-x3-gravity-deck/README.md). Placement,
contact and camera order now run together. No player coordinates, support
flags or per-task camera positions are supplied in this check. It recovers
the allocation at 650, initialization at 651, eleven support visits
769–779 and final submission at 838.

## Managed checks at 999a448e

Five cases of `WallKickCaptureTests.X3WallKickImagesAndTimers` and the
repeated-kick check
`LadderGapPhysicsTests.X3RepeatedWallKickRetainsTheOutgoingImageAndTimerForOnlyTheNewRequest`
pass in the private code-only build. These cover the wall-kick image and
timer sequence. The twelve expected rows in
`XSharp.Tests/X3GravityWellPlatformControllerTests.cs` also agree with
the raw climb observations 769–780. This comparison checks P1, position
relative to (960,768), signed velocity with the engine's Y convention
and the platform's +$2C bit zero. It checks the assertions as data.
Running that managed platform fixture requires an embedded resource
outside the code-only build.

## Limits and reproduction

These observations verify CPU continuations for the measured interrupt
positions. They do not derive the original beam phase or predict the
managed scheduler. Set `XSHARP_TEST_ROM_X3` to the pinned USA image and
`XSHARP_TEST_X3_CAPTURES` to the private parent containing the six scene
folders, each with `source.bk2` and `scene-memory.bin`. From `tools/parity`
run `python3 -B -m unittest -v test_x3_catfish_tasks`.
