# P02 · Three X3 calls after the player prepass

**At display 733 the three calls cost 770 master clocks.** The
[implementation register](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/docs/parity/x3-frost-shield-boundary.md#the-player-prepass-before-shoulder-selection)
leaves 8,824 clocks after the player prepass. Removing this disjoint
window once would leave 8,054. Stop before `04:8054` (file
`020054`). Its phase index and the indexed call at `04:8056` still
need separate accounting. This is a prediction for that revision.

## What to sample

On the X3 USA [Frost Shield replay](p02-frost-carry.md) through
display 835, 809 player inputs reach all three
calls. The first twelve displays have no such visit. Fourteen further
displays lose it to the pending request, including 734. The request
on 828 clears in time and the player runs. Each display's low 8 KiB
of WRAM is checked after the independent calculation.

Use D=`$09D8`, DBR=`$06`, binary M8/X8 on all four boundaries.
The selectors are bytes. The 16-bit addresses below are local to
program bank $04. The caller pays for each JSR and the callee's RTS
inside the measured interval. Refresh and DMA time are separate.
The DP low byte adds six clocks to each direct page read here.

```asm
804B  JSR $AFBF        ; file 02004B. Callee 022FBF. 46 clocks for JSR.
AFBF  LDA $AB          ; lockout first. A nonzero timer decrements and exits.
AFC1  BEQ $AFC6        ; taken with no timer
AFC6  LDA $B6          ; then character, global gate, +6E, active count
AFC8  BNE $AFBE
AFCA  LDA $1F36
AFCD  BNE $AFBE
AFCF  LDA $6E
AFD1  BNE $AFBE
AFD3  LDA $35          ; 2 at 733. The selector never reads the edge here.
AFD5  BNE $AFBE
AFBE  RTS              ; file 022FBE. 42 clocks. A=02, P=34.
804E  JSR $B753        ; file 02004E. Callee 023753. Cursor eligibility.
B753  LDA $09DA        ; 32 clocks, absolute action
B756  CMP #$2C
B758  BEQ $B7B5
B75A  LDA $33
B75C  CMP #$04
B75E  BNE $B7B5        ; raw selection 0E sets C
B7B5  RTS
8051  JSR $B7C5        ; file 020051. Callee 0237C5. Fang eligibility.
B7C5  LDA $02          ; 30 clocks, same action through D
B7C7  CMP #$2C
B7C9  BEQ $B828
B7CB  LDA $33
B7CD  CMP #$10
B7CF  BNE $B828        ; 0E minus 10 sets N and clears C
B828  RTS
```

At 732, 733 and 735, X=$40 and Y=$00. From the three calls to
the next LDX, A reads `00 → 02 → 0E → 0E`, P reads
`36 → 34 → 35 → B4`. Stack depth is unchanged at each return.
The split is 12, 8 and 8 instructions. The 332 clocks include 46
for JSR, four direct reads at 30, one absolute read at 32, two
taken branches at 22, three fall-throughs at 16 and 42 for RTS.
At 789 the action is $14. At 828 the active count is one. Both
still take the same timing path. See the [register samples](p02-frost-shoulders.json).

## Distinct paths

| First decision | Visits | $804B | $804E | $8051 | Per visit |
| --- | ---: | ---: | ---: | ---: | ---: |
| +35 | 569 | 332 | 220 | 218 | 770 |
| +6E | 14 | 286 | 220 | 218 | 724 |
| edge | 1 | 22,120 | 220 | 218 | 22,558 |
| edge | 1 | 25,990 | 220 | 310 | 26,520 |
| no edge | 203 | 748 | 220 | 218 | 1,186 |
| no edge | 21 | 748 | 220 | 310 | 1,278 |

The three sums are 408,574, 177,980 and
178,386 clocks, or **764,940** in the checked prefix.
Use the weapon **after** the [shoulder selector](../native-code/x3/x3-shared-04afbf.md)
in the [cursor](../native-code/x3/x3-pool-f7a8-11.md) and
[Fang](../native-code/x3/x3-shared-04b7c5.md) calls. From 90
through 111 the new selection $10 reaches the +$35 and +$58 tests
in Fang. Both bytes are zero, adding 92 clocks. When the selection
changes on 112, the new $0E skips those checks immediately.

### The two descending changes

Both have the $20 edge at +$3A and only $20 of mask $30 held at
+$36. On 90 the [backward scan](../native-code/x3/x3-hyper-charge.md)
visits `04:B006` three times, wrapping from zero to $14 and reaching
$10. On 112 it moves directly from $10 to $0E. The availability
test at `04:B014` uses bit 6 of `$1FBA,X` through V.

| Inside $804B | 90 | 112 |
| --- | ---: | ---: |
| $B003 to $B006, outgoing selection | 156 | 156 |
| $B04D to $B050, [cancel charge](../native-code/x3/x3-service-04ad76.md) | 6,302 | 6,302 |
| $B061 to $B065, [transfer list](../native-code/x3/x3-service-00872f.md) | 6,256 | 2,872 |
| $B06E to $B071, blink and stock | 264 | 264 |
| $B082 to $B086, palette request | 5,102 | 5,102 |
| $B088 to $B08B, [palette update](../native-code/x3/x3-service-04b6d6.md) | 5,622 | 5,622 |
| Other work including the scan | 2,288 | 1,802 |
| Inclusive total | 25,990 | 22,120 |

The six nested intervals end at the first return to the listed
instruction. Do not charge the repeated scan visits to $B0A5.
The transfer list explains 3,384 clocks of the 3,870 difference.
The two extra scan iterations explain 486. When comparing to the
engine, remove already credited inner calls before adding this
window. In particular, identify palette work by caller.

## Reproduction and limits

Use the same Python environment as the Frost Shield replay. Set
`XSHARP_TEST_ROM_X3` to the unmodified USA revision (SHA-1
`b226f7ec59283b05c1e276e2f433893f45027cac`) and `XSHARP_TEST_X3_CAPTURES` to the
private scene export root. Run
`python -B tools/parity/native_x3_frost_shoulders.py --replay`.
Add `--write` to update the public counts and this report. With
no switches the command verifies the saved metrics offline.

The selector model also tests lockout and vetoes on synthetic
states. The two real changes include their observed transfer lists.
Their costs are specific to those states. A later charge, a different
inventory or the full scene requires separate evidence.
