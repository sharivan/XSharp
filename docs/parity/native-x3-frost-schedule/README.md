# P02 • Frost Shield from the pause return through every interrupted task

The first **twelve** observations after the initial state advance the
scheduler counter while the gameplay counter remains 25. Later **21**
observations repeat both counters during interrupted tasks. At **828**
the NMI also lands inside the scheduler, yet both counters advance.

The [CPU tests](../../../tools/parity/test_x3_frost_schedule.py)
compare all 8,192 bytes at 158 observations, starting from one seed
for each of 1–18, 730–830, 2903–2919, 3983–3987, 4010–4014,
4334–4339 and 4352–4357. The latter six spans cover all 22 NMIs
outside the ordinary waiting loop. Each comparison agrees.

## The initial stack

Observation zero is partway through a [pause return](../native-code/x3/x3-shared-00cc88.md).
Task zero has status two and three steps left. At 1 and 2 the
scheduler decrements the count without restoring the stack. At 3 it
returns through $00:CCDF, $00:CB2B, $00:C5DB and $00:998C. The
[probe](../../../tools/parity/native_x3_frost_schedule.py) validates
the saved words before resuming. Initial Y is six, also present at
$02F6 in the starting observation.

Five private spans in upper WRAM supply 1,261 bytes. Only these ranges
from the high part of the initial capture are used to restore the pause.
The stage directory and ordinary working data still come from the
pinned USA image.

| Visit | Source | Count | Owner |
| ---: | --- | ---: | --- |
| 3 | $7F:BC00 | 512 | $00:CD49 restores the palette shadow before the patches |
| 3 | $7F:B600 | 49 | $00:CFD8 restores [seven descriptors](../native-code/x3/x3-shared-00cf2e.md) |
| 3 | $7F:B680 | 80 | $00:CFE4 restores the companion data at $0952 |
| 3 | $7F:C840 | 224 | $00:CB54 restores the [first seven effects](../native-code/x3/x3-pause-open.md) |
| 4 | $7F:B400 | 396 | $00:A39B and $00:A3A7 restore [twelve control bytes and six lists](../native-code/x3/x3-shared-00a370.md) |

At 4–11 the light byte $B4 reads 2, 4, 6, 8, 10, 12, 14 and 15.
The caller matters even at full brightness. Observation 11 has the
return word $863D and a saved S of $0136. At 12 the word is $998E
and S is $0138. The first gameplay increment follows at 13.

## Where the gate opens

The [interrupt positions](../../../tools/parity/native_x3_frost_schedule.py)
agree between two private runs. The probe supplies these positions.
The [separate clock investigation](../cloud-reviews/p02-frost-clock.md)
tests when the CPU can reach particular instructions.

| Interrupted location | NMIs | Result |
| --- | --- | --- |
| $03:8DF0 after command zero | 734, 781, 790, 794, 801, 2905, 2917, 4355 | 8 held |
| $03:8F19–8FDF in the list pass | 757, 762, 778, 784, 788, 792, 796, 805, 817, 3985, 4337 | 11 held |
| $00:817F after saving S | 2911, 4012 | 2 held |
| $00:8131 after clearing $09CE | 828 | 1 admitted |

For 828 the earlier observation has $09CE=$FF. The scheduler executes
$00:812E, clearing that byte, before the NMI arrives. A post can
now survive for immediate admission. The two returns with PC $00:817F
also have S=$0134 at the vector. Their gate is still closed.

Four further pairs require attention to the order of the last write
and the memory observation. In each case the table gives a compatible
earlier instruction boundary, then the directly measured PC at the
interrupt. The [scheduler probe](../../../tools/parity/native_x3_catfish_scheduler.py)
executes every intervening instruction without patching registers or
memory.

| NMI | Earlier PC | Measured PC | Intervening effect |
| ---: | --- | --- | --- |
| 757 | $03:8FB5 | $03:8FB7 | $1C changes from $8231 to $858E |
| 784 | $03:8FA4 | $03:8FA7 | Push X=$13D8 and load +$16 |
| 3985 | $03:8FA4 | $03:8FA5 | Push X=$1418 |
| 4337 | $03:8FBB | $03:8FBD | Store the overlapping pointer word $910D at $1E |

## Managed checks

The code-only build at XSharp `999a448e` passed 28 targeted cases.
Nineteen in `X3MoviePauseReturnTests.cs` check the imported stack,
timing, brightness and rejection of unrelated workers. The nine HP
cases include both weapon orders in
`FrostMovieHealthPickupWindowsMatchEveryHpAndPlayerTick`, two pass-order
controls, two restore cases and three
`X3TraceDistinguishesHealthContactFinalAwardAndQueuedRelease` cases.
The five [HP windows](../native-x3-frost-items/README.md) begin at
349, 763, 3962, 4035 and 4363. The managed fixture supplies contact,
initial HP and weapon order. It checks the ensuing countdown, player
hold and release, leaving the timing of contact in a full engine run
open.

## Reproduction

Use `XSHARP_TEST_ROM_X3` and `XSHARP_TEST_X3_CAPTURES` as in the
[scene tests](../native-x3-wall-posts/README.md). For the pause-return
test also set `XSHARP_TEST_X3_FROST_INITIAL_WRAM` to the private
131,072-byte BizHawk WRAM dump at observation zero. Its SHA-256 and
first 8 KiB must match. From `tools/parity`, run
`python3 -B -m unittest -v test_x3_frost_schedule`.
