# P01 · Both X2 Moth entrances through the last input

**Neons admits 727 player calls through 917 inputs. Burner admits
609 through 797.** All 724 inputs after
495 admit one call apiece. The two blocked displays remain Neons
484 and 491. The first new failure in the earlier CPU check on
Neons is a fresh start of the object loader on 506. Burner reaches
an unhandled interrupt sample at the end of 496.

## What crosses the cutoff

In each case 496 continues a decoder after the old post was
cleared. Times are master clocks relative to V225 H0. Sampling
begins at H6. The interrupt vector follows completion by 94 clocks.

| Route | Last instruction before interrupt | Start | Sample | End | Vector | Stacked PC |
| --- | --- | ---: | ---: | ---: | ---: | --- |
| Neons | `$B2E6 REP #$20` | 12 | 28 | 34 | 128 | `$B2E8` |
| Burner | `$B31E BNE` taken | 0 | 16 | 22 | 116 | `$B325` |

An ordinary vector stacks `$8100` or `$8103`. A blocked vector
finds the previous post still pending and skips the transfer
pass. A retained vector interrupts the decoder with the old post
already clear. It services DMA, resumes the decoder and admits
the next player call after the worker yields. The shorter windows
are subsets of the longer ones.

| Route | Displays | Ordinary | Blocked | Retained | `$CEA4` | PC checks | DMA starts |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Neons | 189–917 | 662 | 2 | 65 | 727 | 24,374 | 2,193 |
| Neons | 496–917 | 359 | 0 | 63 | 422 | 16,159 | 1,047 |
| Burner | 189–797 | 579 | 0 | 30 | 609 | 18,054 | 1,919 |
| Burner | 496–797 | 281 | 0 | 21 | 302 | 9,472 | 715 |

## Neons replaces a suspended producer

The [vertical crossing](../native-code/x2/x2-event-15.md) is stage
01 record 8 at `$29:D664`, event type 2, ID `$18`, parameter `$C0`.
The live slot at `$1D18` links to `$7E:FA2A`. At `$01:FD77`,
16-bit A compares the integer player Y with 784. Entering the
negative side selects the upper nibble, 12. Returning to equality
or above selects zero. A change of side triggers `$01:FDC2` even
if the chosen selector already matches `$1F18`.

* Neons first changes to 12 on 490. Its pending post delays
  the first `$AD38` entry until 491. At Y=784 on 506 it switches
  back to zero. At Y=783 on 548 it selects 12 again. Burner changes
  to 12 on 484 and never replaces a sleeping producer.
* `$AD18` installs `$AD38` in `$42` and `$0101` in `$40`.
  The [scheduler](../native-code/x2/x2-boot-scheduler.md) sees
  status one and starts slot one with byte accumulator and indexes.
  `$8144` takes S=`$017F` from `$46` and `$8145` jumps through
  the entry pointer. The previous saved S=`$0174` at `$44`
  remains in memory. A real resumption would have decremented
  the delay at `$8114`, restored S from `$44` at `$8152` and
  returned via `$8156`.
* On 506 the earlier checker reached the next `$817E` with two
  saved returns still registered at S=`$017C` and `$0179`.
  It rejected a duplicate yield. At the fresh jump the new check
  discards only these obsolete verifier entries. It changes no
  CPU state or WRAM. The separate crossing control compares
  Y=783, 784 and 785 from each side, plus a suspended producer
  whose first decode has finished.

## Worker admission after the first player call

1. **Producer, slot one.** `$AD38` reads stage and object selector,
   then visits six-byte entries. `$AD6F` calls `$B23F` to start
   the decoder. `$AD72` yields via `$ADC9 → $815F` at least
   once and repeats while `$F5` is set. `$AE51` allows a
   descriptor when the old unsigned `$1F38` is below `$40`.
   A marker also forces a yield. `$AE88` writes the updated
   count. `$ADB7` yields after each completed record and the
   terminator exits via `$8157`.
2. **Decoder, slot six.** `$812B` clears `$09CE`. Status zero
   returns to the wait loop, one starts `$B25E`, and two or
   higher restores the worker without decrementing its delay.
   The [decoder](../native-code/x2/x2-resource-worker.md) checks
   bit 7 of `$09CE` at `$8186` before each group of up to eight
   decisions and after a nonfinal copy. A newly posted bit saves
   the worker at `$90..95`. `$819D` jumps to `$80F8` with
   the post still set. The decoder clears `$F5` on completion.
3. **Retained post.** All 95
   cases follow the same order. The checkpoint sees the new post,
   slot six yields, slot zero resumes and calls `$CEA4`, then
   slot one resumes. The scheduler clears the post at `$812B`
   immediately before restoring slot six. A task still running at
   V225 therefore cannot by itself predict a missed player call.

## Usable master clocks after 495

Each interval begins at the first opcode fetch and ends at the
next named fetch. Remove refresh before subtracting. These are
checks on the computed schedule, with separate counts for the two
entrances. The rows overlap.

| Interval | Clocks | Neons | Burner |
| --- | ---: | ---: | ---: |
| Negative `$8186` → `$819D` | 318 | 63 | 21 |
| `$819D` → `$8105` | 154 | 63 | 21 |
| `$8105` → slot zero `$8156` | 450 | 422 | 302 |
| Slot zero `$8156` → `$CE75` | 3,026 | 422 | 302 |
| Slot zero `$817E` → fresh `$AD38` | 428 | 2 | 0 |
| Fresh `$AD38` → slot one `$817E` | 1,976 | 2 | 0 |
| Slot zero `$817E` → slot one `$8156` | 554 | 87 | 32 |
| Slot one `$817E` → `$812B` | 1,030 | 88 | 31 |
| Slot one last `$8156` → `$8157` | 350 | 1 | 1 |
| Slot one `$8157` → `$812B` | 1,106 | 1 | 1 |
| Slot zero `$817E` → `$812B` with no producer | 1,258 | 333 | 270 |
| `$812B` → slot six `$8156` | 360 | 63 | 21 |

The variable part precedes the negative checkpoint. Deduct the
52-clock `RTI` from the interval between `$7E:2042` and the
first `$8186`. The remaining work ranges from 22 to 3,712
clocks on Neons and zero to 3,220 on Burner. The respective sums
are 78,558 and 28,690. The distinction matters when the decoder
was already past a successful test.

## Burner reaches two different final cycles

On the way to display 497 the `NOP` at `$B2FD` starts at H−4.
It samples at H4 and finishes at H10. The 16-bit `PLA` at
`$B2FE` samples at H38, ends at H46 and stacks `$B2FF`
for the vector at H140. Starting the same pair two clocks later
lets the `NOP` sample at H6. Its final idle becomes a program
read and the return PC is `$B2FE`.

On 508 the previous checkpoint has already tested the old post.
The `RTS` at `$818B` starts at H−4, takes two idles and pulls
both stack bytes before its H32 sample. Its last idle still costs
six clocks. The vector at H132 returns to `$B30E`. Continue
the decoder to the next checkpoint with the new post set.
The [instruction tests](../../../tools/parity/test_x2_moth_full.py)
also cover 16-bit `PHY` and `PLY` at their final byte.
These five timing cases use only the observed addressing modes
and cycle counts.

## The heart pickup reads CPU-owned flags

After the scheduler and sampling checks pass, both routes reach
an unmodeled read at `$01:E52E`. Neons first reaches it on 767
and Burner on 691. This time the CPU is in the item slot at
`$1518` with DBR=`$06` and byte accumulator and indexes.
It needs the seven flags at `$6003 + X` for X going from
`$18` to zero in steps of four.

The [HUD pass](../native-code/x2/x2-shared-00d4bb.md) has already
written every flag at `$00:D4EE`. Retain those seven CPU writes
through the command. Check the reservation count at `$6626`
and the starting offset at `$6627` on each submission. No byte
of the transferred image is needed. In a one-entry control the CPU
reserves 16 entries and the first CX4 store starts at byte 64.
Forcing just the offset to 24 lets the device overwrite the last
flag. With offset 28 the seven flags survive even if the count
is six. This is why the check also requires the fourfold offset.

On each of the next eight
[item visits](../native-code/x2/x2-life-cycle.md), the CPU
toggles bit two at `$01:E533` before the next HUD pass. On
Neons 775 and Burner 699 the release loop writes the original
flags at `$01:E541`. The [item and player observations](p01-moth-workers.md)
distinguish an active item gate from a missing scheduler admission.

The `$CE75 → $CEA4` interval costs 596 clocks outside the
pickup. It drops to **458** on Neons 687–775 and Burner 611–699.
Four CPU controls vary just the two input gates with no vehicle
at `$0CC8`. Setting `$1F2B` skips the integer X and Y
[snapshots](../native-code/x2/x2-actor-1c.md), saving 154 clocks
after the taken branch. Setting `$1F27` selects the
[vehicle path](../native-code/x2/x2-pool-f653-35.md) at `$CF60`
and adds 16. The isolated times are 442 and 612 respectively.
Setting the independent inhibit `$1F24` in each control
branches directly to `$CEA8` with six additional clocks. Both
movies keep that inhibit clear.

## Independent prediction and checks

The [CPU check](../../../tools/parity/native_x2_moth_full.py)
takes the X2 USA image and each pinned archive. It carries the
[bootstrap](p01-moth-boot.md), [READY](p01-moth-ready.md) and
[earlier gameplay](p01-moth-gameplay.md) forward with the same
controller log, resident CX4 pages, ready peripheral and
[absolute divider](p01-moth-slope.md). The continuation at 495
comes entirely from this run. Later interrupt PCs, register values,
worker cursors, poll counts and DMA lengths enter only the comparison.

| Route after 495 | Commands | CX4 ticks | Extra status reads | DMA bytes | Distinct interrupt instructions |
| --- | ---: | ---: | ---: | ---: | ---: |
| Neons | 422 | 1,958,065 | 32,456 | 353,952 | 43 |
| Burner | 302 | 1,259,442 | 21,220 | 250,736 | 18 |

Normal and paused advances agree in the
[paired check](p01-moth-workers.md). From 189 the model matches
all **42,428** CPU callbacks at
the earlier sites plus six worker sites, including master clock,
beam, A, X, Y, P, D, DBR and S. It also checks the stacked PC,
post, status, controller words, worker ownership, each DMA class,
length and strobe clock and **10,960,896**
bytes of low WRAM. The separate weapon hooks are excluded from
these callback counts. Decoding the predicted suspension stacks
also reproduces the four wait classes and the two changes to the
zero flag at the final `PLX`. The [receipt](p01-moth-full.json) keeps
summary counts and the controls above. The comparison covers the
two recorded entrances and does not establish free engine parity.

Run `python3 -B tools/parity/native_x2_moth_full.py` to check
the report. With Python 3.14, add `--private BASE --reference-dir ROOT`
to repeat prediction and the paired comparison. Add `--write` to
regenerate the public receipt and this page. Keep images, inputs,
snapshots, transfer contents and detailed observations private.
