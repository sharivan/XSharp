# P01 · One scheduler state from READY to the X2 Moth player

The same execution predicts the first player call in both entrances.
At display **189** the vector arrives at V225+132. The player call
at `$00:CEA4` follows **16,582** master clocks after the V225
origin. That is **58,981,856** clocks from the vector at 24.
For each route, all **3,009** callbacks match in order,
absolute time, beam and A, X, Y, P, D, DBR and S. The stacked PC and
status also agree on all 166 deliveries.

## Inputs and limits

- Begin with the [active receiver](p01-moth-receiver.md) in the movie
  archive. The [two mode changes](p01-moth-modes.md) now predict
  all remaining poll counts from the saved clocks and ROM headers.
  Use their resulting field, stacked PC and vector offset for the
  first ordinary post. No callback time or wait count is supplied.
- Carry the [calculated 8 KiB](p01-moth-boot.md) at the end of display 23.
  No intermediate RAM observation is supplied. The initial
  scheduler convention is native mode, P = `$34` before the poll,
  A high byte 1, D zero, DBR six and Y from the suspended task's
  saved byte at `$013A`. Rebuild the two code copies and default
  control bindings from the X2 USA image. Supply the movie's pad
  words and an idle second controller. Model the same ready port,
  shadow 1 at `$7E:FFFE` and ignored `$70:0006` seed mirror. The
  [separate service](p01-moth-nmi.md) and [list](p01-moth-cx4.md) checks
  use the same ready comparison with the two bytes normalized to zero.
- Advance through the arrival at the first player call before reading
  comparison samples. The **1,351,680** byte comparisons
  per route cover all of low WRAM after each pass from 24 through 188.
  From 138 the input state differs between routes. Each prediction is
  checked against its own route. High WRAM, pixels, physical hardware
  timing and the player body are outside this comparison.

## Which instruction is interrupted

[Scheduler assembly](../native-code/x2/x2-boot-scheduler.md) uses
M8/X8 in the idle loop. All file offsets below are headerless.

| Bus | File | Instruction or transition | Rule in this interval |
| --- | --- | --- | --- |
| `$00:80F8` | `$0000F8` | `REP #$10`, `LDX #$02FF`, `TXS`, `SEP #$30` | Rebuild the scheduler stack and narrow both operands. |
| `$00:8100` | `$000100` | `LDA $09CE` | 32 clocks. Sample the pending interrupt at +24. |
| `$00:8103` | `$000103` | `BEQ $8100` | 22 clocks while Z is set. Sample at +48 from the load. |
| `$00:8105` | `$000105` | `INC $09CB` | First admitted scheduler instruction. |
| `$00:8156` | `$000156` | `RTS` | Resume the saved call stack belonging to the slot selected by `$A0`. |
| `$00:817E` | `$00017E` | `BRA $8118` | Suspend the task, preserving its nesting until the next restore. |
| `$00:812B` | `$00012B` | `STZ $09CE` | Clear the post before evaluating slot six. |

Count 1,324 usable clocks per line, removing four from odd line 240.
If the sample at +24 reaches V225+6, the return PC is `$8103`.
Otherwise test +48 for `$8100` and skip only complete 54-clock pairs.
Entry to the relocated vector costs another 94. The sole 544-byte DMA
halts after 1,436 clocks of handler work. The service consumes 7,392
CPU clocks before RTI and RTI itself takes 52. Undo the interrupt
pushes, including the saved P. In **70** cases a stale Z makes the
interrupted `BEQ` branch before loading the new post. These cases
take 70 clocks after RTI, versus 48 for the **96** returns at `$8100`.
The two costs differ by 22 even when the handler does identical work.

All 165 passes make the [CX4 submission](p01-moth-cx4.md), including
the 35 with no READY record. There are 165 yields of task zero and
15 more in slot four. The latter resumes its nested call before
finishing at 54. The test retains those call frames independently.
It also charges 501,306 clocks for extra CX4 polls.
A fixed cost per display would lose the next stack and beam prediction.

## Selected clocks relative to V225

The final site is `$812B` through 188 and `$CEA4` on 189.

| Display | Saved PC | Vector | Admission | Final site | Callbacks |
| ---: | --- | ---: | ---: | ---: | ---: |
| 24 | `$8103` | 118 | 12,368 | 32,886 | 20 |
| 25 | `$8100` | 114 | 12,342 | 47,672 | 18 |
| 26 | `$8103` | 132 | 12,382 | 48,566 | 20 |
| 53 | `$8100` | 106 | 12,334 | 47,622 | 18 |
| 54 | `$8103` | 136 | 12,394 | 48,228 | 18 |
| 58 | `$8100` | 110 | 12,338 | 53,050 | 18 |
| 137 | `$8100` | 126 | 12,354 | 53,066 | 18 |
| 138 | `$8103` | 128 | 12,386 | 53,098 | 18 |
| 187 | `$8100` | 124 | 12,352 | 53,092 | 18 |
| 188 | `$8100` | 122 | 12,350 | 47,730 | 18 |
| 189 | `$8103` | 132 | 12,390 | 16,582 | 9 |

## The 204 clocks before the random update

On 189 the [ordinary gate](../native-code/x2/x2-boss-victory.md)
at `$00:98D6` (file `$0018D6`) follows admission by 740 usable clocks plus one 40-clock refresh.
The unpaused path calls [the input mapper](../native-code/x2/x2-actor-pararoid-r5.md)
at `$00:E52E` (file `$00652E`). It saves the old held word and
combines directions with the six action bindings at `$7E:FFC0..FFC5`.
`$00:E56B` tests each enabled mask. The update stores the new held word
at `$0A0E` and computes the rising edges at `$0A12`.

Leaving all six masks zero skips **34 clocks per binding** at this
gate. Loading the defaults at `$00:82A7` restores 204 clocks. From
`$98D6` the intrinsic intervals are then 2,200 to `$98FB`, 2,736 to
`$CE75` and 3,332 to `$CEA4 JSL $089428`. The 204-clock difference
is a control on the native model. It does not diagnose an XSharp
error at 483. The [compiled comparison](p01-moth-cx4.md) covers
the command helpers separately. This study stops before the
player call and does not settle the later lost posts.

## Reproduction

Run `python3 -B tools/parity/native_x2_moth_ready.py` to check the
[receipt](p01-moth-ready.json) and regenerate the text in memory.
Use `--private DIR --moth-pairs PAIRS --reference-dir ROOT` with
the three private directories of the [receiver test](p01-moth-receiver.md).
Add `--write` to replace the two public files from paired evidence.
The optional replay test accepts `XSHARP_TEST_MOTH_TIMING`,
`XSHARP_TEST_MOTH_PAIRS` and `XSHARP_TEST_SCENE_DIR`. No input
word, image, memory dump, state or transfer contents are exported.
