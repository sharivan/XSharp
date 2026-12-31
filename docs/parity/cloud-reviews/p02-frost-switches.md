# P02 · The three X3 weapon calls across all 5,515 displays

The [Frost Shield replay](p02-frost-complete.md) enters the player
5,482 times. The calls from `04:804B` up to `04:8054` consume
**4,990,992 intrinsic master clocks**. The selector accounts for
2,584,130, the cursor check 1,206,040 and the drill check 1,200,822.
These costs sit after the [prepass](https://github.com/sharivan/XSharp/blob/654638a98a8a6a4031a8850a92b484a1a6c2c5a3/docs/parity/x3-frost-shield-boundary.md#the-player-prepass-before-shoulder-selection).
Each cost includes the JSR, all nested work and the final RTS.
Count the nested calls only once. The phase dispatch starts at
`04:8054` and has a separate cost.

The first 12 displays precede admission. There are 21 later held
displays and no extra visit at a deferred interrupt. Display 828
contains one visit. Reusing 1,186 clocks for every visit would add
1,510,660 clocks overall while undercounting every actual change.

## Six accepted changes and three blocked edges

* On 90 and 1219 the scan goes from Buster to Fang. On 112 and
  1255 it steps down to Frost Shield. The two pairs reproduce the
  [same two paths](p02-frost-shoulders.md), including each transfer.
* On 996 and 997 the [charged switches](p02-frost-stock.md) use
  the forward and two-button paths. No other visit uses either one.
* On 1153, 1177 and 1198 the recorded L edges arrive with active
  counts 4, 3 and 3. The first two also have +$AA values 6 and 3.
  All three stop at `04:AFD5` with 332 clocks for selection.
  On 1205 the count is still 1 at that branch. On 1206 the count is
  zero, but the unchanged L button supplies no edge. The
  [earlier injected edge](../native-x3-catfish-arm-exit/README.md)
  establishes availability on 1206. The next recorded change is 1219.

## Which guard pays

D=$09D8, DBR=$06 and M8/X8 at these calls. Follow the
[branches in order](../native-code/x3/x3-shared-04afbf.md).
Use raw bytes at entry, before processing weapon slots. The first
and last displays below are endpoints of observations, not continuous
spans. Costs in the last column include all three calls.

| First exit or path | $804B | $804E | $8051 | Visits | First | Last | Clocks |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| +35 | 332 | 220 | 218 | 3,819 | 169 | 5463 | 2,940,630 |
| +6E | 286 | 220 | 218 | 37 | 350 | 4368 | 26,788 |
| +7E.0 | 438 | 220 | 218 | 7 | 1121 | 1127 | 6,132 |
| +AA | 378 | 220 | 218 | 86 | 2614 | 4395 | 70,176 |
| edge | 12,546 | 220 | 218 | 1 | 997 | 997 | 12,984 |
| edge | 19,104 | 220 | 628 | 1 | 996 | 996 | 19,952 |
| edge | 22,120 | 220 | 218 | 2 | 112 | 1255 | 45,116 |
| edge | 25,990 | 220 | 310 | 2 | 90 | 1219 | 53,040 |
| no edge | 748 | 220 | 218 | 1,471 | 13 | 5515 | 1,744,606 |
| no edge | 748 | 220 | 310 | 56 | 91 | 1254 | 71,568 |

* All 37 visits with +$6E set also have +$35 set. Moving the count
  check before +$6E would add 46 clocks on each of them.
* After +$6E, exactly 1,185 visits have both +$35 and +$AA set.
  The count wins. Testing +$AA first here would add 54,510 clocks.
  The +$AA exit itself occurs 86 times.
* The low bit of +$7E appears 16 times. It wins on 1121–1127,
  then loses to the earlier count on nine visits. The action
  $18 comparison never wins. Earlier checks reject all 37 visits
  that have this action at entry.
* There are 1,533 visits without any of those gates. Six switch,
  1,527 have no new shoulder edge. On 56 of the latter the
  selection is $10 and Fang costs 310 instead of 218.

## Reconciliation windows

These totals can be compared to an engine trace without publishing
the movie. The [machine-readable report](p02-frost-switches.json)
includes a SHA-256 for each window over display numbers, relative
instruction indices, elapsed clocks and sampled registers and
fields. Each window ends on a multiple of 250 or the last display.
The prefix through 835 also has to match the original 809 calls.

| First | Last | Visits | Selection | Cursor | Fang | Total |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 13 | 250 | 238 | 190,526 | 52,360 | 53,908 | 296,794 |
| 251 | 500 | 250 | 82,586 | 55,000 | 54,500 | 192,086 |
| 501 | 750 | 249 | 111,788 | 54,780 | 54,282 | 220,850 |
| 751 | 1000 | 237 | 160,608 | 52,140 | 52,076 | 264,824 |
| 1001 | 1250 | 250 | 177,624 | 55,000 | 57,444 | 290,068 |
| 1251 | 1500 | 250 | 123,092 | 55,000 | 54,868 | 232,960 |
| 1501 | 1750 | 250 | 83,000 | 55,000 | 54,500 | 192,500 |
| 1751 | 2000 | 250 | 83,000 | 55,000 | 54,500 | 192,500 |
| 2001 | 2250 | 250 | 83,000 | 55,000 | 54,500 | 192,500 |
| 2251 | 2500 | 250 | 83,000 | 55,000 | 54,500 | 192,500 |
| 2501 | 2750 | 250 | 114,832 | 55,000 | 54,500 | 224,332 |
| 2751 | 3000 | 247 | 86,164 | 54,340 | 53,846 | 194,350 |
| 3001 | 3250 | 250 | 83,000 | 55,000 | 54,500 | 192,500 |
| 3251 | 3500 | 250 | 176,184 | 55,000 | 54,500 | 285,684 |
| 3501 | 3750 | 250 | 130,424 | 55,000 | 54,500 | 239,924 |
| 3751 | 4000 | 249 | 110,958 | 54,780 | 54,282 | 220,020 |
| 4001 | 4250 | 249 | 90,158 | 54,780 | 54,282 | 199,220 |
| 4251 | 4500 | 248 | 126,614 | 54,560 | 54,064 | 235,238 |
| 4501 | 4750 | 250 | 113,368 | 55,000 | 54,500 | 222,868 |
| 4751 | 5000 | 250 | 83,000 | 55,000 | 54,500 | 192,500 |
| 5001 | 5250 | 250 | 163,288 | 55,000 | 54,500 | 272,788 |
| 5251 | 5500 | 250 | 116,696 | 55,000 | 54,500 | 226,196 |
| 5501 | 5515 | 15 | 11,220 | 3,300 | 3,270 | 17,790 |

This is a measured X3 clock reference for one recording. A portable
engine model must still check the callers and the rest of the player
dispatch. The [five disjoint spans](p02-frost-residual.md) only
cover their selected states. The X2 [Burner switch costs](p01-burner-recovery.md)
use a separate selector and table.

## Reproduction

Run `python -B tools/parity/native_x3_frost_switches.py` for the
offline checks. With `XSHARP_TEST_ROM_X3` and
`XSHARP_TEST_X3_CAPTURES` set, add `--replay --write`.
The predictor starts from the private movie state, uses the pad
stream and compares low WRAM on every display. The six recorded
changes are keyed by the branch and actual fields. The expected
outputs only validate the resulting trace.
