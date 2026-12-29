# P02 · X3 USA · Why display 734 skips the player and 828 keeps it

The original saved state leads to **14 held requests before display
835**. The first one is at 734. Display 828 begins with the same
pending byte at H0, yet admits another player update. The difference
comes from when the interrupted instruction writes to memory.

The [predictor](../../../tools/parity/native_x3_frost_carry.py) starts
with the [suspended opcode and active HDMA](p02-frost-origin.md).
All interrupt PCs, pending bits, transfer lengths, device costs, waits
and callbacks through 835 are outputs of that run. The recording
supplies only its initial state and P1 controls. It does not supply
a later memory sample, a starting point near 733 or a measured budget.

## What to compare in XSharp

Compare in execution order. Times are elapsed master clocks from that
display's V225 H0, with refresh. Admission is $00:8108, player is
$00:9C54 and inspection is $00:8131, immediately after the acknowledge
store or on returning to the same instruction. A dash means no call.

| Display | Saved PC | NMI | RTI | Admission | Player | Inspection | DMA bytes |
|---:|---|---:|---:|---:|---:|---:|---:|
| 733 | $008103 | 122 | 12,250 | 12,350 | 299,610 | — | 544 |
| 734 | $038DF0 | 1,614 | 5,434 | — | — | 8,054 | 0 |
| 735 | $008103 | 108 | 28,818 | 28,918 | 246,698 | 308,256 | 1,920 |
| 827 | $008103 | 108 | 12,236 | 12,336 | 298,134 | — | 544 |
| 828 | $008131 | 110 | 31,648 | 31,972 | 236,756 | 31,700 / 296,030 | 2,144 |
| 829 | $008106 | 118 | 24,464 | 24,586 | 270,652 | 328,716 | 1,792 |

1. At 733 the normal service starts at +122. It transfers 544 bytes
   with 4,376 clocks of DMA. The task takes the player path. Its
   [sprite submission](../native-code/x3/x3-shared-00dd55.md) costs
   8,899 CX4 ticks. Page and command polls require 6 and 135 reads
   including the successful ones.
2. H0 interrupts the status read with eight usable clocks to go.
   NMI is masked. The [wrapper](../native-code/x3/x3-service-7e26a0.md)
   restores the control byte, then returns. The CPU samples before the
   last eight clocks of RTL, completes the instruction and stacks
   $03:8DF0. That leaves $09CE at $FF. The vector starts 1,480 + 94
   usable clocks after H0, plus one refresh. Controller history
   advances after 20 busy retries even though the handler skips DMA.
3. RTI restores P=$B5 and S=$0134. The first instruction after it
   is the consumer at +5,486. Run the remaining task and acknowledge
   the post at +8,054. There is no player call on 734. At 735 expect
   eight transfers of 544, 96, 512, 512 and four times 64 bytes.
   The next command costs 8,901 ticks with 17 and 135 reads.
4. At 828, `STZ $09CE` started 16 clocks before H0. Memory at H0
   still has $FF. The S-CPU samples the edge at +8, finishes the
   store at +16 and stacks $00:8131. That handler sees zero. The
   resumed task inspects the newly posted request, later clears it
   and reaches the same instruction again. Counting every nonzero
   H0 sample as an update loss misclassifies this case.

## CPU sites and boundary checks

File offsets use the headerless USA LoROM. The active code in bank
$7E comes from the corresponding source in bank zero.

| File | SNES source → execution | Decoded instruction | Check |
|---|---|---|---|
| $005794 | $00:D794 → $7E:26C4 | `STA $004200` | Keep automatic pad read, mask NMI before submission. |
| $0057B5 | $00:D7B5 → $7E:26E5 | `LDA $007F5E` | Read status in M8. Bit 6 controls another 78-clock retry. |
| $0057C1 | $00:D7C1 → $7E:26F1 | `STA $4200` | DB=$06. The final write restores the shadow after this instruction's interrupt test. |
| $0057C4 | $00:D7C4 → $7E:26F4 | `RTL` | Pop PC and bank in 44 clocks. The pending interrupt stacks the restored target. |
| $018DF0 | $03:8DF0 | `JSL $04DA7E` | Run after RTI with M8 and X8. |
| $00012E | $00:812E | `STZ $09CE` | With M8, clear only the request byte. |
| $000131 | $00:8131 | `LDA $30,X` | Re-enter with P=$37, S=$0138 and X=$60 at 828. |

The table uses usable CPU time from the new V225 H0. The first interval
describes the instruction in progress when BizHawk samples memory. The
test column marks interrupt sampling before the final bus cycle. The
accepted column marks the end of that cycle. The NMI callback follows
94 clocks later plus intervening refresh. Busy counts cover the held
path only. Compare the [previous disjoint measurements](p02-frost-list-interrupts.md)
for instruction widths, actor owners and per-vector registers.

| Display | At H0 | Interval | Last instruction | Test | Accepted | Saved PC | Busy | Player calls |
|---:|---|---:|---|---:|---:|---|---:|---:|
| 734 | $7E26E5 | -32…+8 | $7E26F4 | 1,472 | 1,480 | $038DF0 | 20 | 0 |
| 757 | $038FB5 | -4…+28 | $038FB5 | 20 | 28 | $038FB7 | 42 | 0 |
| 762 | $038FD4 | -32…+4 | $038FD5 | 28 | 36 | $038FD7 | 43 | 0 |
| 778 | $038F17 | -6…+18 | $038F17 | 10 | 18 | $038F19 | 45 | 0 |
| 781 | $7E26EB | -20…+2 | $7E26F4 | 5,484 | 5,492 | $038DF0 | 0 | 0 |
| 784 | $038FA4 | -18…+12 | $038FA5 | 42 | 50 | $038FA7 | 42 | 0 |
| 788 | $038FDA | -20…+12 | $038FDC | 50 | 58 | $038FDF | 42 | 0 |
| 790 | $7E26DC | -6…+10 | $7E26F4 | 12,114 | 12,122 | $038DF0 | 0 | 0 |
| 792 | $038FA5 | -38…+0 | $038FA7 | 16 | 24 | $038FAA | 44 | 0 |
| 794 | $7E26EB | -4…+18 | $7E26F4 | 10,804 | 10,812 | $038DF0 | 0 | 0 |
| 796 | $038F90 | -14…+24 | $038F90 | 16 | 24 | $038F93 | 44 | 0 |
| 801 | $7E26E9 | -8…+8 | $7E26F4 | 4,186 | 4,194 | $038DF0 | 0 | 0 |
| 805 | $038F82 | -10…+4 | $038F83 | 20 | 26 | $038F85 | 45 | 0 |
| 817 | $038F76 | -34…+12 | $038F79 | 28 | 34 | $038F7B | 43 | 0 |
| 828 | $00812E | -16…+16 | $00812E | 8 | 16 | $008131 | — | 1 |

The list builder accounts for nine holds and the masked command for
five. Across the 15 in-task vectors, the first instruction crossing
the display edge and the last instruction before entry can differ.
Preserve the CPU stack, widths, live slot, poll and instruction in
flight. A callback after H0 may belong to the new display even if the
CPU has yet to enter NMI.

## Divider phase shared with X2

The Linux 2.11 module's HitachiDSP starts at guest offset $52B878.
Its 64-bit frequency and signed clock are at $5AD970 and $5AD978.
`HitachiDSP::step` at module +$192950 credits each device step by
21,477,272. The [CPU clock](https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/cpu/timing.cpp)
charges the device **before** its two-clock substeps. At the saved
opcode the device has already been charged to two clocks beyond H0.
Adding 20,000,000 times that advanced counter to its signed clock
gives a multiple of 21,477,272. The secondary CPU debit is later.

For absolute positions A and B, count device steps as
`ceil(B × 20000000 / 21477272) − ceil(A × 20000000 / 21477272)`.
Use the page retirement line plus the current CPU step's unfinished
part for A. Use the corresponding command line with its own step
correction for B. The count must strictly exceed the submitted work.
This also resolves fractional cases in X2. As an adjacent control,
with a trigger at 138 and 8,889 ticks, page line origin 3,617,066,332
gives seven lines and 9,546 debited master clocks. A shift of just two master clocks
to 3,617,066,334 gives eight lines. Without a known origin the conservative
[clock calculator](../../../tools/parity/native_x3_poll_clock.py)
continues to reject ambiguous cases. X1 uses a different cartridge.

## Evidence and remaining work

- 13,927 execution callbacks per mode match in order
  with exact PC, master time, beam, A, X, Y, P, D, DB and S.
  Check the saved PC and P separately at every vector. The next
  ordinary wait predicts $00:8106 at +126 on 836.
- 2,046 DMA starts and 792,544 payload
  bytes agree in length, strobe site and time. The check never exports
  a transfer body. All 6,848,512 low-WRAM bytes agree across
  836 observations including the embedded state.
- The two muted Linux BizHawk sessions agree on the memory domains
  and 39 selected native images within this prefix.
  These checks are internal to the original. Waterbox and X11 warnings
  remain recorded in private logs. A later display, a different ROM
  revision or a Windows render needs its own check.
- XSharp's [managed timing controls](p02-frost-engine.md) exercise
  narrower paths. Compare the full CPU budget, including earlier
  owner work and the transfer queue, before interpreting a difference
  as a missed weapon tick. Neither this calculation nor the image
  repeatability checks establish full engine parity.

Use `python -B tools/parity/native_x3_frost_carry.py` to check the
[receipt](p02-frost-carry.json), the two windows and the earlier
independent observations. With Python 3.14 and the private folders
from the [origin study](p02-frost-origin.md), add `--pair PAIR
--reference-dir ROOT`. Add `--write` to regenerate. The optional
[continuous regression](../../../tools/parity/test_x3_frost_carry.py)
uses `XSHARP_TEST_ROM_X3`, `XSHARP_TEST_X3_FROST_PAIR` and
`XSHARP_TEST_X3_CAPTURES`. All raw material stays outside Git.
