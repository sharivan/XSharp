# P02 · X3 USA · accounting for the player action

**On 733 the remaining 5,510 master clocks split into 3,242 for
preparation, 2,096 for the walking action and 172 for cleanup.**
Those amounts exclude the palette, movement and animation helpers.
Together with the [three weapon calls](p02-frost-switches.md)
and the [post-action work](p02-frost-tail.md), they reconcile the
[earlier gap](p02-frost-residual.md) of 8,824 exactly.

| Region on 733 | Measured | Charged at the earlier boundary | Balance |
|---|---:|---:|---:|
| Before 04:804B, including terrain | 10,634 | 10,634 | 0 |
| 04:804B to 04:8054 | 770 | 0 | 770 |
| 04:8054 to 04:8059 | 12,792 | 6,102 + 374 + 806 | 5,510 |
| 04:8059 to 00:D98F | 5,900 | 230 + 3,126 | 2,544 |
| Player dispatch | 30,096 | 21,272 | 8,824 |

This is an instruction-level decomposition of the original USA
dispatch, using the earlier controller's service boundaries.
For a newer engine, compare the existing charges before adding
anything. It does not measure the current implementation's error.

## Reproduce 733 from the individual calls

* Of the 3,242, the caller spends 670 around the direct services,
  including both indexed JSR instructions. The six preparation
  callees in order contribute 342, 1,384, 234, 158, 206 and 248.
  In particular, 04:AB61 costs 7,486 inclusive. Remove 6,102 for
  04:AF13 once. That leaves 976 plus its helpers of 266 and 142.
* At 04:83E3 the full selected action costs 3,276. The action
  itself contributes 904. Add 188 at 04:A62A, 900 at 04:AF8E,
  and only the 104 around 02:D7F3 in 04:B862. The 900 includes
  the 586 at 04:CAFB, which already includes 320 at 04:CAD9.
  This gives 2,096. The two other charges are 374 for movement
  and 806 for 04:B94A.
* A useful control is 789 versus 828. The dash action's exclusive
  instructions cost 940 both times. The three extra terms are
  254 at 04:B563, 104 at 04:B862 and 256 or 320 at 04:B42F.
  The last term explains the entire 64-clock difference between
  the two action columns below. The palette, tick and final pose
  work also change independently.
* On 3187 and 3565 the two [recoil sparks](p02-frost-spark.md)
  explain the 174-clock difference. The first search visits one
  more slot. All other columns agree.

## Two levels of dispatch

The [player states](../native-code/x3/x3-player-states.md)
execute with D=$09D8, DBR=$06 and byte A and indices at all
four measured boundaries. X is an unscaled **byte offset**.
The indirect JSR reads a word in program bank $04. Use the value
of +$02 **after** preparation. It may differ from the action
entering the player phase.

```asm
; bus      file    M  X
04:8054   020054  8  8  LDX $01          ; phase 02 on all 5,482 calls
04:8056   020056  8  8  JSR ($80BF,X)    ; word at 04:80C1 leads to 04:81D0
04:823F   02023F  8  8  LDX $02          ; action after the pending request
04:8241   020241  8  8  JSR ($824B,X)    ; callee entry is 62 clocks later
04:8244   020244  8  8  LDA #$29         ; start 172-clock cleanup
04:8246   020246  8  8  TRB $AC          ; clear bits 5, 3 and 0
04:8248   020248  8  8  JMP $A600        ; no additional return address
04:A600   022600  8  8  LDA $B8          ; zero in the measured cohort
04:A602   022602  8  8  BNE $04:A605     ; not taken here
04:A604   022604  8  8  RTS              ; back to 04:8059
```

S is $0130 at 04:8054, $012E at 04:8241 and 04:8244, and
$0130 again at 04:8059. The outer LDX and JSR take 92 clocks.
Preparation changes the action on 58 visits, including 41 from
$04 to $14. Twelve visits start with bit 7 of +$A3 set. All
pending requests have cleared by selection. Action or substate
changes on 413 visits inside the selected body and on none in
cleanup. The TRB sees +$AC=$20 on 1,868 visits and zero on
3,614. The exit value is zero in both cases. The 37 selections
of $18 immediately execute RTS at 04:9364, costing 42 clocks.

## Measured costs by selected action

The sums cover 5,482 dispatches in 5,515 input observations. The
first twelve and 21 later held observations lack a player call.
The six cost columns are disjoint. Preparation ends on entry to
the selected body and excludes palette work. Body excludes the
measured movement and animation helpers. Each helper charge
starts on callee entry and includes its return. The caller owns
the call instruction. Cleanup is measured until 04:8059.

| Action | Target | File | Calls | Preparation | Palette | Body | Movement | Tick | Cleanup |
|---|---|---|---:|---:|---:|---:|---:|---:|---:|
| 00 | 04:82C7 | 0202C7 | 2,097 | 6,243,608 | 1,744,682 | 2,511,252 | 0 | 621,802 | 360,684 |
| 02 | 04:8379 | 020379 | 117 | 358,988 | 89,490 | 190,176 | 35,468 | 21,576 | 20,124 |
| 04 | 04:83E3 | 0203E3 | 1,621 | 4,940,696 | 2,122,158 | 3,568,270 | 599,122 | 714,378 | 278,812 |
| 06 | 04:845C | 02045C | 286 | 792,950 | 274,074 | 678,974 | 328,112 | 100,716 | 49,192 |
| 08 | 04:84DA | 0204DA | 346 | 987,520 | 390,084 | 870,702 | 391,936 | 128,358 | 59,512 |
| 0A | 04:85B8 | 0205B8 | 17 | 43,552 | 2,754 | 25,698 | 1,128 | 5,312 | 2,924 |
| 0E | 04:8613 | 020613 | 62 | 157,108 | 10,044 | 68,942 | 68,960 | 23,788 | 10,664 |
| 14 | 04:8A29 | 020A29 | 801 | 2,702,020 | 1,139,274 | 2,954,468 | 286,924 | 442,266 | 137,772 |
| 18 | 04:9364 | 021364 | 37 | 101,252 | 35,468 | 1,554 | 0 | 0 | 6,364 |
| 20 | 04:8B30 | 020B30 | 38 | 115,444 | 23,478 | 84,862 | 0 | 5,434 | 6,536 |
| 4A | 04:93FC | 0213FC | 17 | 54,340 | 52,136 | 14,976 | 0 | 6,582 | 2,924 |
| 54 | 04:8AB6 | 020AB6 | 34 | 132,424 | 5,508 | 51,928 | 12,920 | 19,052 | 5,848 |
| 56 | 04:8B7A | 020B7A | 9 | 22,482 | 1,458 | 11,522 | 8,344 | 2,198 | 1,548 |
| All | | | 5,482 | 16,652,384 | 5,890,608 | 11,033,324 | 1,732,914 | 2,091,462 | 942,904 |

The phase contributes **38,343,596**. The other three intervals
contribute 58,188,760 before 04:804B, 4,990,992 for the three
weapon calls and 18,912,716 after 04:8059. Together these total
**120,436,064** intrinsic master clocks. They cover the player
dispatch only. DMA, interrupts and other actors are separate.

## Preparation services

These inclusive times overlap the six columns above. Own time
removes every nested JSR and JSL callee. The instructions that
make those calls stay with their owner.

| Call site | Callee | Visits | Inclusive | Own |
|---|---|---:|---:|---:|
| 04:8204 | 04:AA46 | 5,482 | 1,874,844 | 1,874,844 |
| 04:8207 | 04:AB61 | 5,482 | 11,937,442 | 3,765,260 |
| 04:820A | 04:A8C8 | 5,482 | 1,341,326 | 1,341,326 |
| 04:820D | 04:A994 | 5,482 | 1,196,866 | 885,752 |
| 04:8210 | 04:B104 | 5,482 | 1,129,292 | 1,129,292 |
| 04:8217 | 04:A6D4 | 12 | 1,704 | 1,704 |
| 04:822B | 04:B900 | 12 | 1,224 | 1,224 |
| 04:823C | 04:A9E0 | 5,482 | 1,359,536 | 1,359,536 |

## Comparison points

The first pair is incoming action/substate, then the pair at
04:8241. Full player includes the other three intervals.

| Observation | Input → selected | Preparation | Palette | Body | Movement | Tick | Cleanup | Phase | Full player |
|---:|---|---:|---:|---:|---:|---:|---:|---:|---:|
| 13 | 00/02 → 00/02 | 3,100 | 162 | 994 | 0 | 232 | 172 | 4,660 | 19,204 |
| 350 | 14/01 → 18/00 | 3,412 | 162 | 42 | 0 | 0 | 172 | 3,788 | 16,456 |
| 732 | 04/02 → 04/02 | 3,242 | 222 | 2,096 | 374 | 232 | 172 | 6,338 | 20,460 |
| 733 | 04/02 → 04/02 | 3,242 | 6,102 | 2,096 | 374 | 806 | 172 | 12,792 | 30,096 |
| 735 | 04/02 → 04/02 | 3,242 | 222 | 2,096 | 374 | 232 | 172 | 6,338 | 20,460 |
| 789 | 14/01 → 14/01 | 3,242 | 222 | 1,554 | 374 | 232 | 172 | 5,796 | 19,918 |
| 828 | 14/01 → 14/01 | 3,242 | 268 | 1,618 | 374 | 806 | 172 | 6,480 | 24,884 |
| 996 | 04/02 → 04/02 | 3,192 | 268 | 2,084 | 380 | 232 | 172 | 6,328 | 39,642 |
| 997 | 04/02 → 04/02 | 3,192 | 5,770 | 2,084 | 380 | 232 | 172 | 11,830 | 38,176 |
| 1120 | 00/02 → 4A/00 | 10,158 | 268 | 2,828 | 0 | 232 | 172 | 13,658 | 31,384 |
| 3187 | 0E/02 → 0E/02 | 2,498 | 162 | 2,876 | 1,160 | 806 | 172 | 7,674 | 25,890 |
| 3191 | 0E/02 → 0E/02 | 2,578 | 162 | 928 | 1,160 | 806 | 172 | 5,806 | 24,022 |
| 3565 | 0E/02 → 0E/02 | 2,498 | 162 | 2,702 | 1,160 | 806 | 172 | 7,500 | 25,716 |
| 5515 | 00/02 → 00/02 | 3,100 | 162 | 994 | 0 | 232 | 172 | 4,660 | 19,214 |

## Verification

The [aggregate data](p02-frost-actions.json) include the counts
by service, call trees for four visits and a SHA-256 of the
normalized numeric rows. In each call tree the fields are depth,
call site, target, inclusive clocks and own clocks. No recording
or input stream is stored. The reducer pairs each JSR, indexed
JSR and JSL with the correct RTS or RTL and verifies the actual
continuation. It rejects omitted instructions, unknown paths
through the cleanup and overlapping helper intervals.

Run `python -B native_x3_frost_actions.py` from `tools/parity`.
Use `--rom` with `XSHARP_TEST_ROM_X3` for the two levels of
pointers. Add `--replay` with `XSHARP_TEST_X3_CAPTURES` to
rebuild from the private pause state and recorded inputs. Add
`--write` to the replay to regenerate both files. Run
`python -B -m unittest test_x3_frost_actions` for the controls.
