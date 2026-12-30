# P02 · Predicting the Frost Shield post on X3 USA

The clock predicts the **734 hold** starting with the earlier state at
718 and the first NMI at 719. It carries the scheduler through 735.
The [earlier comparison](p02-frost-interrupt.md) supplied the observed
CX4 read counts. This check computes them from CPU work, device cycles
and the phase of the machine. The next PC and interrupt time are outputs.

| Check | Result |
| --- | ---: |
| CPU transfers and payload, in bytes | 106 / 36,384 |
| Predicted admissions at $00:9987 and pairs of busy loops | 35 / 35 |
| Next NMI callback time, saved PC and $09CE | 34 / 34 available |
| Held returns through RTI and the following vector | 4 / 4 |
| Consecutive low-WRAM observations, all 8,192 bytes | 39 / 39 |

The predictions use six starting observations immediately before the
spans 719–735, 785–786, 789–790, 825–830, 2908–2913 and 4009–4014.
Each supplies the previous low WRAM, first interrupt time and saved
scheduler PC. Input words are controls for each span. For all later
calls in a span the clock selects the next PC and time. The new CPU
state carries the pad history, counters, owner records and stack.
The ordinary task ending on 830 has no following callback in this window.
The list interruption on 787–788 still separates two spans. The
[earlier CPU probe](../native-x3-frost-post/README.md) checks that case
by supplying the interruption explicitly.

## Values for the Windows comparison

All times in this table use master clocks, except for the device column.
H is the **horizontal master clock**, whereas the callback table uses
dots. RTL is the offset of $7E:26F4 relative to the next V225 H0 with
refresh time removed. The last column gives the interrupt acceptance
offset on the same scale, before the 94-clock vector path.

| Task | DMA | Entry V / H | CX4 cycles | Page / command reads | RTL | Saved PC | Accepted |
| ---: | ---: | --- | ---: | --- | ---: | --- | ---: |
| 722 | 5,168 | 235 / 790 | 7,948 | 14 / 118 | -23,688 | $00:8103 | 34 |
| 733 | 4,376 | 234 / 628 | 8,899 | 6 / 135 | +1,436 | $03:8DF0 | 1,480 |
| 789 | 6,256 | 237 / 998 | 11,053 | 6 / 152 | +12,078 | $03:8DF0 | 12,122 |
| 827 | 4,376 | 234 / 614 | 7,193 | 7 / 101 | -2,516 | $00:8131 | 16 |
| 828 | 17,370 | 248 / 1114 | 7,620 | 5 / 118 | -62,070 | $00:8106 | 24 |
| 2910 | 4,384 | 234 / 626 | 8,769 | 14 / 118 | -1,190 | $00:817F | 30 |
| 4011 | 4,384 | 234 / 664 | 11,134 | 14 / 152 | -1,174 | $00:817F | 46 |

The scheduler sees the two early holds while leaving the masked
command and the two late holds immediately after storing the task stack
pointer. At 827 the final clear completes at H16 on the next V225. The
NMI accepts the next post at $00:8131. A shared assumption that every
saved task incurs an extra display would break that control.

## From VBlank to the command

1. The first three callbacks on 719 are $7E:2000, $00:9987 and $00:9C54.
   Each reported dot admits two possible CPU phases. Trying both field
   parities and both starting half-dots leaves V225 H0 at counter
   6,943,570,916 on an odd field. The four-clock reduction on
   scanline 240 disambiguates the crossing. The same origin predicts
   the beam registers at all 6,271 paired callbacks.
   The first three serve as calibration.
2. The [CPU probe](../../../tools/parity/native_x3_frost_post.py)
   records each transfer after the opcode fetch following STA $420B.
   The [receipt](p02-frost-clock.json) records triples of intrinsic
   clocks from interrupt acceptance, halted CPU cycle length and byte
   count. For one enabled channel add 8 minus the activation phase
   modulo eight, 16 setup clocks, eight per byte and the time to the
   **next** halted-cycle boundary. The phase includes previous DMA.
   Forty-clock DRAM stalls preserve the phase modulo eight.
3. The [task costs](../native-x3-frost-post/work.csv) give the CPU work
   through the list end. The two further intervals of 280 and 178 reach
   the first status read. Both pages are assumed resident. A status
   strobe occurs 36 clocks after the long LDA starts. A busy iteration
   repeats every 78 intrinsic clocks. The ready read counts once.
4. The BSNESv115+ model synchronizes the device at line boundaries.
   Use 1,324 usable CPU clocks per ordinary line and 1,364 for the
   20 MHz device against a 21,477,272 Hz master. Debit the full CPU
   step crossing the line. There are eighteen four-clock steps and
   a final six-clock idle in the polling loop. If the divider phase
   could change completion, the verifier stops.

At 828 the command begins at H158. A simple six-line calculation
would allow 8,184 master clocks for 7,620 device cycles. Correcting
both step crossings leaves 8,182, at most 7,620 device ticks.
The core still needs the next synchronization. The predicted count
is 118 reads. Removing the step correction would give 101.

## From the command to the following task

The successful poll takes 142 intrinsic clocks through re-enabling NMI.
The common path from the RTL at $7E:26F4 to $03:8DF0 takes 44. It reaches
$00:817F after 1,220, $00:812E after 2,500 and $00:8131 after 2,532.
After another 184 clocks, the empty scheduler wait alternates the 32-clock
load and the 22-clock taken branch. The model samples the V225 H6 edge
before the final cycle. It rejects a possible interruption in an
unexamined part of the return path.

A blocked handler uses the inhibited display route. The CPU polls $4212
until the first 256-clock divider tick at or after H130 plus 33 half
periods of 128 clocks. Each busy iteration adds 66. The following
values include native vectoring and RTI, excluding DRAM refresh.

| Held display | $4212 retries | Handler clocks | Next saved PC | Next $7E:2000 counter |
| ---: | ---: | ---: | --- | ---: |
| 734 | 20 | 3,846 | $008103 | 6,949,288,880 |
| 790 | 0 | 2,526 | $008106 | 6,969,301,388 |
| 2911 | 43 | 5,364 | $008106 | 7,727,274,668 |
| 4012 | 42 | 5,298 | $008106 | 8,120,734,636 |

## Reproducing the check

Run `python3 -B tools/parity/native_x3_poll_clock.py` to recompute the
predictions using only published measurements and CPU transfer metadata.
The same command with `--private DIR --wram FILE` checks the original
pair of [Linux captures](p02-frost-interrupt.md#reproduction-and-limits)
and re-executes the CPU work. Only that mode accepts `--write`.

This tests the timing assumptions of the Windows
[device clock](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/XSharpShared/Engine/Parity/Cx4DeviceTiming.cs)
and [task return](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/XSharpShared/Engine/Parity/X3TaskReturnClock.cs)
against original observations. Windows still needs to reach the same
initial phases and state through its own execution. Cache misses, HDMA,
other return paths and continuous execution from the first input have
not been established.
