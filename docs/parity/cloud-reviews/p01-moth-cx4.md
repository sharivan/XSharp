# P01 and G08 · X2 Moth READY display work

**The two entrances have the same READY work and status waits.** From the
admission callback at `$00:8105`, both routes predict all four subsequent
callback clocks on each display from 24 through 188. The 330 calls
include **70 empty lists** and **260 single records**. Even an empty list
consumes 1,255 device cycles. Its CPU wait depends on the beam phase.

## First difference in the stage diagnostic

In XSharp `999a448e`,
`X2StageEntryScheduler.cs` lines 244–253 finish the placement or task
visit and sleep. The comments identify the missing display interval.
Already at display 24, the original executes 10,396 intrinsic clocks
from `$D25A` through arrival at `$D36D`, then 1,478 through arrival at
`$7E:2680` and another 3,048 through arrival at `$D2AA`. The sum is
**14,922** before refresh. This interval can consume idle time within
a field. Skipping it in the diagnostic does not by itself establish
a wrong admission or a different player entry.

The separate managed helpers can account for this work. From the
predicted list entry and current submission metadata, the compiled
`X2SpriteCommandWorkPlanner.ListsToCommandMasterCycles`,
`X2Cx4SpriteWork.Measure` and `X2SpriteCommandClock.Run` agree on all
330 list costs, command costs, entry/return clocks and status totals.
Both pages are treated as resident. These calls isolate the helpers
from the stage scheduler.

## Work before the device call

The [CPU list routine](../native-code/x2/x2-service-00d25a.md) reaches
the first list in 10,396 clocks throughout this sample. Its six lists
and the intervening fixed and player gates cost 1,478 plus 1,996 per
queued record. The latter consists of 280 for the list loop and 1,716
in the packer. READY at `$1CF8` is the only submission, from 58 through
187 inclusive. At 188 the effect has retired and the
[stage gate](p01-moth-entry.md) enables the following task.

**Within a visit**, reflect the CPU writes at `$06:6220..6629` back into
the private command window, including the increment at `$D430`.
`$D28E` clears `$6620` before each new scan. This probe discards the
window between visits. The current count and records suffice.
Omitting the write reflection would make a nonempty command look empty.
The previous low WRAM and the beam phase remain independent inputs.

The device probe executes HG51B command zero. It counts one tick per
instruction, three additional ticks per external read, two per taken
jump and one per taken skip. These are **per entrance** totals.

| Submissions | Components examined | Device ticks | Visits | Synchronizations after command |
|---:|---:|---:|---:|---:|
| 0 | 0 | 1,255 | 35 | 1 |
| 1 | 1 | 1,452 | 51 | 2 |
| 1 | 3 | 1,658 | 4 | 2 |
| 1 | 5 | 1,873 | 4 | 2 |
| 1 | 7 | 2,079 | 4 | 2 |
| 1 | 9 | 2,294 | 2 | 2 |
| 1 | 10 | 2,397 | 2 | 2 |
| 1 | 11 | 2,500 | 63 | 2 |

## From status reads to return

At `$7E:2680`, count 396 intrinsic clocks to the first page poll.
The input device is idle. For this interval the odd-field short line
has already passed. Add four on odd fields when reducing the elapsed
usable clocks since V225 modulo 1,324. The page strobe is 36 clocks
after the start of its load, with retries every 78 clocks. The first
strobe on or beyond the next line observes the resident page.

From the successful page load, the command post follows 126 clocks later.
Use [the scanline model](p02-frost-clock.md) to debit complete CPU steps
at both device synchronization boundaries. The device receives time
at 20 MHz against a master frequency of 21,477,272 Hz. The second loop
uses the same 36-clock strobe and 78-clock retry. Each column below
counts the successful read. The wrapper costs
`708 + 78 × (page reads + command reads − 2)` intrinsic clocks.
The page and trigger coordinates count usable clocks within their lines.

| Display | Components | Page | Trigger | Page reads | Command reads | Wrapper |
|---:|---:|---:|---:|---:|---:|---:|
| 24 | 0 | 166 | 138 | 16 | 16 | 3,048 |
| 25 | 0 | 980 | 94 | 5 | 17 | 2,268 |
| 26 | 0 | 1130 | 166 | 4 | 16 | 2,112 |
| 57 | 0 | 1092 | 128 | 4 | 16 | 2,112 |
| 58 | 1 | 248 | 142 | 15 | 33 | 4,296 |
| 59 | 1 | 846 | 116 | 7 | 33 | 3,672 |
| 63 | 3 | 842 | 112 | 7 | 34 | 3,750 |
| 90 | 11 | 294 | 110 | 14 | 34 | 4,296 |
| 96 | 1 | 300 | 116 | 14 | 33 | 4,218 |
| 187 | 11 | 840 | 110 | 7 | 34 | 3,750 |
| 188 | 0 | 1296 | 98 | 1 | 17 | 1,956 |

Compare 58 and 59. The same one-component command costs 624 fewer CPU
clocks on 59. On 188 the page read succeeds immediately because its
strobe is already across the line boundary. A fixed READY wait cannot
predict both changes.

The [aggregate](p01-moth-cx4.json) gives 83 pairs of page phase and
device cost with their frequencies, shared by both entrances.
Per entrance, `$D25A` through `$D2AA` takes **2,918,456 master clocks**,
including 501,306 retry clocks and 81,640 clocks of DRAM refresh.
This is the sum of those isolated intervals across 165 displays.

## Reproduction and limits

Run `python3 -B tools/parity/native_x2_moth_cx4.py` to verify the public
arithmetic and this page. For the paired replay, supply
`--moth-pairs PAIRS --reference-dir ROOT --assembly-dir BIN` as in the
[NMI study](p01-moth-nmi.md). Add `--write` to regenerate the aggregate
and this report. Keep the inputs and compiled assemblies private.

The replay uses the preceding 8 KiB WRAM sample, the vector and pad
state to rerun the handler, and the admission registers and beam to
start the CPU task. It intercepts the seed mirror at `$70:0006`.
The four later callback clocks are checked only after prediction.
The capture does not observe each status read individually. Their
split is a model prediction checked against the compiled helpers and
the observed total interval. This experiment does not derive admission
from reset, measure the hardware cache contents, or predict pixels.
