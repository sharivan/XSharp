# P02 · X3 Frost Shield and the first delayed task

The original interrupts **at the return to $03:8DF0** on display 734.
The CPU has completed command zero and has yet to acknowledge the task.
The next fresh call to $00:9987 is at 735. Two Linux replays establish
the interrupt position independently of the [task model](../native-x3-frost-post/README.md).
They also distinguish two later holds at $00:817F from the advance at
$00:8131. This resolves the source side of the [Windows question](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/docs/parity/x3-frost-shield-boundary.md).

## Reading the interrupt frame

The callback at $7E:2000 runs after the vector jump. In native mode the
stack at S+1 holds the interrupted P, followed at S+2 by the little-endian
PC and program bank. M and X are bits 5 and 4 of that saved P.
DBR is $06 and D is zero here. The beam columns are the register values
V and H reported by BSNESv115+, in scanlines and dots. Durations below
are differences of the master-clock counter. The final columns show
$09CE, bytes $30 and $31, then the descriptor and tile cursors $A4 and
$A6. See the [numerical receipt](p02-frost-interrupt.json).

| Display | Saved bank and PC | V / H | S after stacking | P | X | Post | Task / wait | Cursors |
| ---: | --- | --- | --- | --- | --- | --- | --- | --- |
| 734 | $03:8DF0 | 226 / 62 | $0130 | $B5 | $0001 | $FF | 3 / 0 | 16 / 272 |
| 784 | $03:8FA7 | 225 / 36 | $012B | $84 | $13D8 | $FF | 3 / 0 | 0 / 272 |
| 788 | $03:8FDF | 225 / 38 | $012D | $04 | $10D8 | $FF | 3 / 0 | 0 / 136 |
| 790 | $03:8DF0 | 234 / 75 | $0130 | $B5 | $0001 | $FF | 3 / 0 | 0 / 0 |
| 828 | $00:8131 | 225 / 27 | $0134 | $37 | $0060 | $00 | 2 / 1 | 24 / 272 |
| 2911 | $00:817F | 225 / 31 | $0134 | $14 | $0000 | $FF | 2 / 1 | 0 / 272 |
| 4012 | $00:817F | 225 / 35 | $0134 | $14 | $0000 | $FF | 2 / 1 | 0 / 272 |

All six entries with $FF increment $09CF while $09CB and $09CC hold.
No second $00:9987 starts there. The late visit to $00:812E consumes
the old post. Each following display accepts a new task.

* At 734 and 790, $7E:26F4 precedes the vector callback by **138 clocks**.
  The interrupted return to $03:8DF0 resumes with the recorded flags
  and S restored, followed by $00:817F and $00:812E.
* At 784 the observation window starts inside the list. At 788, X is
  $10D8 and the interrupt splits the list begun at 787. Its end at
  $03:8DEC follows the interrupt. The list cases are excluded from the
  uninterrupted timing comparisons below.
* At 2911 and 4012 the list and command have already returned. Task
  $02 and wait $01 by themselves also occur at 828. Only at 828 has
  the clear already executed. The prior callback at $00:812E precedes
  the vector by 126 clocks, with $09CE now zero.

## The path to the first hold

At 733 the NMI saves $00:8103 at V225 H30. The callback at $00:9987
comes 12,782 clocks later at V234 H157. The elapsed time includes
7,538 − 94 clocks of handler work, 562 to resume, 4,352 for 544 DMA
bytes, ten DRAM refreshes of 40 and 24 clocks of residual overhead.
The 94 clocks for native vector entry and JML precede the first callback.

| Interval | Start → next callback | Excluding refresh | Refresh count | Elapsed |
| --- | --- | ---: | ---: | ---: |
| Task to event scan | $009987 → $009C54 | 278,306 | 210 | 286,706 |
| Event scan | $009C54 → $00DD59 | 2,282 | 1 | 2,322 |
| Meters | $00DD59 → $038DAE | 14,326 | 11 | 14,766 |
| Sprite lists | $038DAE → $038DEC | 29,334 | 22 | 30,214 |
| To CX4 entry | $038DEC → $7E26C8 | 280 | 1 | 320 |
| Setup | $7E26C8 → $7E26D8 | 178 | 0 | 178 |
| First loop to second | $7E26D8 → $7E26E5 | 516 | 0 | 516 |
| Second loop to RTL | $7E26E5 → $7E26F4 | 10,594 | 8 | 10,914 |

Starting at $00:9987, the first read at $7E:26E5 takes **335,022**
clocks to reach. Its ready-device counterpart takes 324,832. The
difference is 245 refreshes and five additional reads at $7E:26D8.
Of the 135 reads at $7E:26E5, 118 occur at 733 and 17 at 734. The
command reaches $7E:26F4 at V226 H28, with the NMI already pending.

The earlier controlled corridor used word $0202 at $1F22. The measured
$0000 sends both meters through their longer paths. Their added 13,076
clocks and the 8,464 additional clocks before the event scan account
for the 21,540-clock increase over that control with both devices ready.
[CPU controls and actor costs](../native-x3-frost-post/README.md) separate
the two changes. The 1,920 DMA bytes on the next admitted task at 735
belong to its own handler.

## Address map for the debugger

File offsets use the headerless USA image. The two relocated blocks
come from different banks. See the [command loop](../native-code/x3/x3-service-7e26a0.md),
[list caller](../native-code/x3/x3-shared-00dd55.md) and
[scheduler](../native-code/x3/x3-boot-scheduler.md) for complete instructions.

| File | ROM → execution | Operation and observed widths |
| --- | --- | --- |
| $040000 | $08:8000 → $7E:2000 | Native NMI body. Read interrupted widths from the saved P. |
| $018DEC | $03:8DEC | JSL $7E26A0 requests command zero with byte indexes X=1 and Y=0. |
| $0057A8, $0057B5 | $00:D7A8, $00:D7B5 → $7E:26D8, $7E:26E5 | LDA $007F5E, mask bit 6 and branch while set. M8 and X8. |
| $0057C4 | $00:D7C4 → $7E:26F4 | RTL leaves the return address $03:8DF0. |
| $018DF0 | $03:8DF0 | JSL $04DA7E processes the next records. M8 and X8. |
| $00017F | $00:817F | SEP #$30 enters with M16 and X8 at the two late holds. |
| $00012E | $00:812E | STZ $09CE clears the byte. The next instruction at $00:8131 reads task status. |

## Wider check

Reads count callbacks at $7E:26D8 and $7E:26E5, including the successful
one in each loop. Spill gives the number in the following display.
Lead is the first vector callback to $00:9987. Residual retains the
unassigned lead time after the handler, resume, payload and refreshes.
First poll and RTL measure from $00:9987 to $7E:26E5 and $7E:26F4.

| Task | Lead | DMA bytes | Residual | Reads | Spill | First poll | RTL | RTL display / V / H |
| ---: | ---: | ---: | ---: | --- | --- | ---: | ---: | --- |
| 722 | 14,298 | 640 | 48 | 14 / 118 | 0 / 0 | 308,982 | 318,530 | 722 / 207 / 36 |
| 733 | 12,782 | 544 | 24 | 6 / 135 | 0 / 17 | 335,022 | 345,936 | 734 / 226 / 28 |
| 789 | 17,240 | 768 | 112 | 6 / 152 | 1 / 152 | 340,156 | 352,436 | 790 / 234 / 40 |
| 827 | 12,782 | 544 | 24 | 7 / 101 | 0 / 0 | 333,696 | 341,878 | 827 / 223 / 33 |
| 2910 | 12,790 | 544 | 32 | 14 / 118 | 0 / 0 | 333,688 | 343,236 | 2910 / 224 / 33 |
| 4011 | 12,812 | 544 | 32 | 14 / 152 | 0 / 0 | 330,930 | 343,210 | 4011 / 224 / 37 |

Across all 35 rows of [CPU work](../native-x3-frost-post/work.csv),
each of the eight intervals agrees exactly after counting refreshes
from the beam endpoints and charging 78 clocks per additional read.
A repeated read takes either 78 or 118 clocks. These are **observed**
read counts. A [separate forecast](p02-frost-clock.md) now predicts
both loops and the next interrupt from the incoming CPU phase.
The full scene still needs to reach those conditions from input zero.

The [HP transactions](../native-x3-frost-items/README.md) are a separate
case. At 765 two countdown visits remain before the award. Action $18
stops charge progress while item and blink work continue.

## Reproduction and limits

Normal playback and individual advances used the same read-only movie,
USA revision, CX4 firmware and muted BizHawk 2.11 under separate Xvfb
displays. Both match all 4,016 low-WRAM samples through
4015 against the registered independent trace. All 6,271
callbacks match, as do the encoded screenshots, decoded pixels and
WRAM, VRAM, CGRAM, OAM and APURAM hashes on 49 displays
(719–736, 784–791, 824–830, 2907–2914 and 4008–4015). The receipt records
the emulator and module digests and the Waterbox memory-block and X11
BadMatch warnings per process. An earlier incomplete trial was excluded.

Run `python3 -B tools/parity/linux_field_interrupts.py --case P02` to
check the public receipt and formatting. To recheck private observations,
supply `--private DIR --wram FILE`. DIR contains `normal` and `paused-a`
and FILE is the registered Frost Shield scene-memory file. To generate
a fresh pair in a new directory outside Git, also supply `--capture
--emulator EXE --movie BK2 --rom SFC --cx4 FIRMWARE`. Add `--write` only
after review. Use the controls linked above for the independent CPU replay.

No managed replay is implied. The next comparison needs the Windows
entry beam, active owners, meter selectors, DMA sequence and command
status timeline from the start. Compare $09CE and the saved PC before
testing downstream position, projectile and camera differences.
