# P01 to B94 • The last recorded Morph Moth approach

The closest recording stops **20 pixels before the camera admits
the first Pararoid**. The [entrance study](p01-moth-gameplay.md)
ends on a different part of the stage. The five archive segments
do not establish a continuous route from the Neons entrance to the
miniboss. The slope jumps movie provides a separate starting point.

## What the recordings cover

| Moth Stage movie | Samples | Max camera X | Last player X, Y | Last camera X, Y |
|---|---:|---:|---:|---:|
| begin with neons | 918 | 768 | 909, 655 | 768, 527 |
| begin with burner | 798 | 768 | 895, 655 | 767, 527 |
| reaching the capsule | 968 | 1408 | 1562, 1183 | 1408, 1024 |
| capsule | 1469 | 1861 | 1989, 908 | 1861, 760 |
| slope jumps | 569 | 2700 | 2828, 431 | 2700, 256 |

The [survey](../../../tools/parity/native_x2_moth_slope.py) checks
all 4,722 samples against the
[recording digests](../x23-movies/movies.json). Across the 15 enemy
slots starting at `$0D18`, no active slot uses ID `$12`, `$14` or
`$15`. The weapon slot at `$10D8` belongs to a different pool.
Testing both beginnings against reaching the capsule, then the
next two pairs in stage order, yields exactly one shared low-WRAM
sample. Burner 797 equals reaching 0. Restricting the comparison
to `$09D8..1FFF` gives the same result.

The [first placement](../native-placements/x2.md) is stage 01 record 62 at `$29:D7FB`, position
(2976, 352). [Rightward admission](../native-code/x2/x2-event-12.md)
checks a change of aligned 32-pixel column at `$00:DC77`, then
adds 256 to the new camera X. Camera X=2700 is still in the
column beginning at 2688. The next column begins at 2720. At
camera Y=256 the band starts at 224 and includes the marker.

## Independent playback through input 568

The [regression](../../../tools/parity/test_x2_moth_slope.py)
matches all **4,661,248 low-WRAM bytes**, including
the initial sample. The 568 inputs produce 4,186
CX4 submissions and 21,421 component visits.
The CPU model predicts 51,561 additional status
reads. There are 1,923 DMA strobes
carrying 532,000 bytes. The counts and clocks in the
[receipt](p01-moth-slope.json) are model outputs. This movie has
an independent low-WRAM stream. It supplies no independent beam
or strobe observations.

* Verify the movie before opening its Waterbox state. Use the
  [register layout](p01-moth-boot.md) and read the saved CPU,
  clocks, low WRAM, event links, load bookkeeping at
  `$7F:8000..83FF`, scratch comparison word and acknowledgment.
  Reconstruct the two layers, controller masks and CPU helpers.
  Verify the masks, interrupt handler and command wrapper against
  the archive. The load selector begins at three.
* The saved counter is 3,502,136,336, V225 H0 on an odd field.
  The CPU has fetched the opcode of `LDA $09CE` at `$00:8100`.
  Saved PC is `$8101` and the last bus address is `$8100`.
  The two active CPU stack returns at offsets `+$EC8` and
  `+$F28` identify the trailing half of this slow read.
  The [clock debt](p01-moth-receiver.md) is two. Six clocks have
  elapsed. The remaining 26 and the 94-clock vector entry put the
  first interrupt at H120 with return PC `$8103`.
* Follow the [ordinary scheduler](p01-moth-gameplay.md). Before
  controller input 1 the probe has no later register, stack or
  queue state. The first packing pass includes all three eligible
  fixed slots and the player, so `$D36D` to `$7E:2680` takes
  8,718 clocks. Each subsequent pass checks the three activation
  and visibility tests, player visibility and six priority queues.
  Only the predicted state continues from one display to the next.

## A fractional tick changes the next stacked PC

The Hitachi device rate is 20,000,000 Hz. Its signed clock at host
offset `$5AD978` is 4,091,808. The four-clock group is already
charged to this device at the save. Adding (origin + 2) times the
device rate gives zero modulo 21,477,272. Count available ticks as
the difference of the cumulative **ceiling** at two synchronization
times, using the [whole-step endpoints](p02-frost-clock.md).
Equality to the work count still requires another line.

| Display | V225 origin | Command entry | Work ticks | Trigger H | Lines | Master clocks |
|---:|---:|---:|---:|---:|---:|---:|
| 322 | 3,616,850,820 | 207,872 | 8,889 | 138 | 7 | 9,546 |
| 351 | 3,627,214,436 | 259,876 | 10,159 | 120 | 8 | 10,910 |
| 352 | 3,627,571,800 | 221,062 | 10,159 | 166 | 8 | 10,910 |

On 322, the endpoints 3,617,066,334 and 3,617,075,880 provide
8,890 ticks. Dropping the incoming fractional progress leaves
8,889. Moving only this divider interval two master clocks later
also gives 8,889. The arithmetic control would wait an eighth line,
requiring 135 command reads instead of 118. The extra 1,326 clocks
would select `$8100` at H110 for 323. Playback selects `$8103`
at H112, consistent with the stacked PC at `$02FD`.

The [compiled control](../../../tools/parity/test_x2_moth_slope_managed.py)
runs `Cx4DeviceTiming.Completion` at these three writes in XSharp
`999a448e`. The absolute line and horizontal position agree. At
each measured tick count it throws `NotSupportedException` asking
for the exact coprocessor phase. Reducing or increasing the work
by one tick gives agreement in all six neighboring controls.
This isolates the device wait after a successful page read. The
compiled control supplies the measured work and does not run the
rest of the stage.

## The unfinished background task

The load selector changes to four on 428. Nineteen interrupts
continue the [resource worker](../native-code/x2/x2-resource-worker.md)
with the next post retained. The CPU has already passed the main
post clear. Every display still admits a player visit. The table
uses the display executing before V225, signed clocks relative to
the next V225 H0 and the upcoming interrupt's return PC and H.
PCs are in bank zero.

| Display | Instruction | Start | Sample | End | Return PC | Vector H |
|---:|---|---:|---:|---:|---|---:|
| 428 | `B334` | -6 | 10 | 18 | `B2A7` | 112 |
| 429 | `B2A7` | -16 | 14 | 22 | `B2A9` | 116 |
| 430 | `B28B` | 6 | 38 | 46 | `B28E` | 140 |
| 433 | `B2DA` | -6 | 24 | 32 | `B2DD` | 126 |
| 434 | `B2F4` | 10 | 18 | 26 | `B2F5` | 120 |
| 435 | `B332` | 0 | 8 | 16 | `B334` | 110 |
| 436 | `B330` | -4 | 26 | 34 | `B332` | 128 |
| 437 | `B2DA` | -12 | 18 | 26 | `B2DD` | 120 |
| 438 | `B2D5` | -8 | 8 | 14 | `B2D7` | 108 |
| 439 | `B2F0` | 6 | 14 | 22 | `B2F1` | 116 |
| 440 | `B2D7` | -2 | 28 | 36 | `B2DA` | 130 |
| 441 | `B29B` | -2 | 38 | 46 | `B29D` | 140 |
| 442 | `B2F7` | 8 | 48 | 56 | `B2FB` | 150 |
| 449 | `B30B` | 6 | 44 | 52 | `8184` | 146 |
| 450 | `B32B` | 10 | 18 | 26 | `B32D` | 120 |
| 451 | `B2E1` | -8 | 8 | 14 | `B2D7` | 108 |
| 452 | `B2F1` | 4 | 12 | 20 | `B2F2` | 114 |
| 453 | `B2B3` | -10 | 30 | 38 | `B2B5` | 132 |
| 454 | `B2DE` | 8 | 16 | 24 | `B2DF` | 118 |

On 439 the 16-bit `PHA` at `$B2EF` crosses the boundary.
It begins at H−24, pushes the high byte at H−2 and the low byte
at H+6. The H0 sample must include the new high byte at `$02BE`
while preserving the earlier byte at `$02BD`. The CPU completes
both writes. The following `TXA` accepts the interrupt and its
idle becomes a read. The vector on 440 arrives at H116 and
continues at `$B2F1`.

Run `python3 -B tools/parity/native_x2_moth_slope.py` to check this
page and receipt. Use Python 3.14, the approved X2 USA image in
`XSHARP_TEST_ROM_X2` and `--reference-dir ROOT` for the original
five directories. Add `--write` to regenerate both files. Keep
the movie states, RAM samples, ROM and transfer contents private.
The model assumes the ready peripheral and resident device pages
used in the earlier study. No new recordings or rendered output
are required.
