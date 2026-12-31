# P02 · Where the 8,824 clocks go on display 733

**The entire 8,824 fits inside the player.** In this Frost Shield
control the [three calls at $804B](p02-frost-shoulders.md) take 770.
Five further spans account for **8,054**. The same
split holds on 732 and 735. The 9,636 extra clocks in the full player
dispatch on 733 already belong to tracked display services. Check
those services once before adding the missing work.

This uses the [implementation boundaries at `654638a98`](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/docs/parity/x3-frost-shield-boundary.md#the-player-prepass-before-shoulder-selection)
and X3 USA CPU observations. It predicts which intervals to model.
It does not measure a patched engine or certify frame parity.

## Cut at instruction entry

Start at `04:8000` (file `020000`). Stop before `00:D98F`
(file `00598F`), including the RTL at `04:80BE`. The scheduler
pays for the outer JSL at `00:D98B`. Count intrinsic master clocks
only. The final column combines the shoulder calls and the five
remaining spans. All action and logic bytes below are hexadecimal.

| Display | Instructions | $09CC | +02/+03 | Full dispatch | Player work outside prior services |
| ---: | ---: | ---: | --- | ---: | ---: |
| 732 | 743 | E9 | 04/02 | 20,460 | 8,824 |
| 733 | 1,087 | EA | 04/02 | 30,096 | 8,824 |
| 735 | 743 | EB | 04/02 | 20,460 | 8,824 |
| 789 | 723 | 1B | 14/01 | 19,918 | 8,282 |
| 828 | 907 | 3B | 14/01 | 24,884 | 8,346 |

On every row three terrain lookups consume 2,268, 2,268 and 2,300
clocks. Each starts at `04:BE53` and includes the RTS at `04:BEBF`.
The [rest of the prepass](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/tools/parity/x3_task_work.py#L1052-L1112) contributes 3,798.
Together they account for the 10,634 clocks before `04:804B`.
The [remaining service boundaries](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/tools/parity/x3_task_work.py#L47-L178) give these costs.

| Display | Palette | Motion | Animation | Pose request | Transfer | Five spans |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 732 | 222 | 374 | 232 | 174 | 0 | 8,054 |
| 733 | 6,102 | 374 | 806 | 230 | 3,126 | 8,054 |
| 735 | 222 | 374 | 232 | 174 | 0 | 8,054 |
| 789 | 222 | 374 | 232 | 174 | 0 | 7,512 |
| 828 | 268 | 374 | 806 | 230 | 4,226 | 7,576 |

On 733 the full sum is 10,634 + 770 + 6,102 + 374 + 806 + 230
+ 3,126 + 8,054 = **30,096**. From 732 to 733 the palette adds
5,880, animation 574 and the request plus transfer 3,182. None of
that changes the five spans.

| Start | Stop before | Work | 732, 733, 735 | 789 | 828 |
| --- | --- | --- | ---: | ---: | ---: |
| `04:8054` | `04:AF13` | Phase, input and first charge calls | 1,230 | 1,230 | 1,230 |
| `04:AB6A` | `02:D7F3` | Remaining input checks and first part of action | 3,746 | 3,160 | 3,224 |
| `04:B866` | `04:B94A` | Movement return through animation call | 320 | 364 | 364 |
| `04:B8FF` | `04:8090` | Action return, postprocessing and pose gate | 2,288 | 2,288 | 2,288 |
| `04:80A2` | `00:D98F` | Record pose, update attributes and return | 470 | 470 | 470 |

Keep the JSR at `04:AB67` in the first span. Charge the body of
`04:AF13` including its RTS to palette. Keep the JSL at `04:B862`
in the second span. Motion starts at `02:D7F3` and ends with RTL
at `02:D809`. The third span includes the JSL at `04:B8FB`.
Animation starts at `04:B94A` and includes RTL at `04:B9B1`.
For a pose change the request **includes** the JSL at `04:809E`.
The transfer then runs from `04:BCA2` through RTL at `04:BD4E`.
Without a change, the request ends just before `04:80A2`.

## Why walking and dashing differ

The [player](../native-code/x3/x3-player-states.md) enters with D zero,
DBR $06, S=$0133 and P=$36 in these controls. It saves P and D, sets
D to $09D8 and uses binary M8/X8 at the two [word dispatches](../native-code/x3/x3-shared-04823f.md).
Both use **unscaled byte offsets**. Each indirect JSR costs 62 clocks.

```asm
04:8054  LDX $01           ; file 020054. Phase 02
04:8056  JSR ($80BF,X)     ; 04:80C1 -> 04:81D0, file 0201D0
04:823F  LDX $02           ; file 02023F. Walking 04 or grounded dash 14
04:8241  JSR ($824B,X)     ; 04:824F -> 83E3 or 04:825F -> 8A29
04:83E3  LDX $03           ; walking step 02
04:83E5  JMP ($83E8,X)     ; 04:83EA -> 04:8401
04:8A29  LDX $03           ; dash step 01
04:8A2B  BNE $8A5D         ; continue an existing dash
04:8A5D  JSR $B42F         ; file 020A5D. Try the dust effect before input
```

Within the first span, the offsets to `04:8204` and `04:8207`
split 1,230 into 250, 388 and 592. The second span always spends
1,950 before `04:8241`. From that call to motion, walking costs
1,796. Dashing costs 908 plus [the dust call](../native-code/x3/x3-pool-f527-31.md).
The third span costs 44 more on dash. The fourth splits into 214
through the return to `04:8059` and 2,074 from there to `04:8090`.
The final 470 include the previous table and pose writes at +$B3
and +$A4, the +$11 attribute merge, PLD, PLP and RTL.

### Six requests suppress the clock check

```asm
04:B43B  LDA $75           ; file 02343B. Successful dust requests
04:B43D  CMP #$06
04:B43F  BCS $B47B         ; unsigned. 789 takes the branch with six
04:B441  LDA $09CC         ; 828 reads 3B with count zero
04:B444  BIT #$03
04:B446  BNE $B47B         ; low pair nonzero skips water and allocation
04:B47B  SEP #$30
04:B47D  RTS
```

The two earlier bit-zero checks at +$70 and +$AE are clear. At
789 the call takes 302 clocks. At 828 it takes 366. The extra
load and BIT take 32 + 16. The untaken BCS costs six less and
the new taken BNE adds 22, a net increase of 64. With count five
and both low clock bits clear, the control instead reaches
`04:B448` at 296 clocks, **before** water, terrain or allocation.

The reported 20,052 clocks at 789 concern the entire visit.
The unassigned player share here is 8,282 including the three
selector calls. Keep the other 11,770 separate. The timing tables
cover five real dispatches. Display 734 has no player update.

## Reproduction

[Numeric receipt](p02-frost-residual.json). Run
`python -B tools/parity/native_x3_frost_residual.py` for offline
validation. Set `XSHARP_TEST_ROM_X3` to X3 USA SHA-1
`b226f7ec59283b05c1e276e2f433893f45027cac` and `XSHARP_TEST_X3_CAPTURES` to the private
scene export root. Add `--replay` to replay the first 835 displays
from the archived CPU state, or `--replay --write` to regenerate.
A second probe starts each selected player call with its observed
registers and low WRAM and rebuilds the stage map from the cartridge.
The instruction address, intrinsic elapsed clocks and D, DBR, A,
X, Y, P and S must agree before every instruction. The probes
also compare all 8,192 low bytes on return. Neither probe uses an
expected duration to decide which instructions execute.
