# P01 and G08 · First blocked Moth camera scan

The first blocked display on the Neons route (MN) interrupts the ninth
column call. The CPU finishes `$00:DD15`, stacks `$00:DD18` and enters
the vector at line 225 H112 on display 484. The same gameplay task
continues at column `$19` and reaches `$D25A` without a new admission.

## Why the controlled approach reached the HUD first

The comparison uses visit 55 of `x2-moth-approach-entry-main.csv` at
`999a448e642383ac27becbd99b747a622864db12`. Display 483 spends 27,058
usable master clocks from `$CEA4` to `$CEA8`. The controlled player
spends 21,204. Two independent differences explain all 5,854 clocks.

1. The direction sequence expires on display 482. With player direct
   page `$09D8`, `$08:C558` decrements +$80 from 1 to 0 and
   `$08:C55C` clears +$7F. On 483 the first different successor of
   `$08:C530` is `$08:C53B`. The right input restarts sequence 2 at
   20. The control starts at 2/9 and goes to 2/8. This adds 136 clocks.
2. The stored shot still has +$5B = 1 and +$5A = 1. `$08:BE1A`
   falls through. The countdown expires and +$82 = 4 selects the
   `$08:BE30` call. This adds 5,562 clocks. At `$08:BE5C` the stock
   check adds another 156 with +$8E/+$8F = 0/2. The dispatch later
   consumes the stock and clears both timers. Changing only +$5A to
   2 defers the call. Selecting +$82 = 6 takes `$08:BE46` instead.

Each row forks the same original CPU at `$CEA4`. The three columns
measure exclusive spans from `$08:C530` to `$08:9602`, `$08:BE1A`
to `$08:BE58` and `$08:BE5C` to `$08:BE73`. The remaining work
is identical at 20,922 clocks. The [receipt](p01-moth-hold.json)
lists player state in +$7F, +$80, +$5A, +$5B, +$82, +$8E, +$8F order.

| Change from MN 483 | Direction | Timer | Stock | Player |
| --- | ---: | ---: | ---: | ---: |
| Sequence 2, time 9, +$5B zero | 238 | 22 | 22 | 21,204 |
| Only +$5B zero | 374 | 22 | 22 | 21,340 |
| Only sequence 2, time 9 | 238 | 5,584 | 178 | 26,922 |
| Only +$5A set to 2 | 374 | 82 | 178 | 21,556 |
| Only +$82 set to 6 | 374 | 5,582 | 178 | 27,056 |
| No changes | 374 | 5,584 | 178 | 27,058 |

The compiled `X2PlayerDispatchWorkPlanner.MeasureNormal` agrees on
21,204 and 21,340 with +$5B cleared, including both successor timers.
With +$5B set, both sequence states hit the explicit unsupported case
in `MeasureAirborneArm`. The test uses the dry, non-water branch,
the imported player and actual slot occupancy. It provides a concrete
input for extending the optional planner. It makes no claim about
which path a host selects.

## From the vector to the held continuation

Times below count usable master clocks from line 225 of the named
display. The normal handler includes DMA. DRAM refresh is excluded.

| Display | Arrival | Usable clocks |
| ---: | --- | ---: |
| 483 | RTI, then admission at `$8105` | 25,898 and 26,020 |
| 483 | `$CE75`, `$CEA4`, `$CEA8` | 29,496, 30,092 and 57,150 |
| 483 | `$CF49`, then `$CF4E` | 333,586 and 335,862 |
| 484 | Held vector, then RTI | 112 and 5,264 |
| 484 | `$D25A` | 8,958 |

The actual `$CE75` to `$CF49` interval is 304,090. The control is
298,236. The remaining 34 clocks of phase difference come from eight
by RTI, 22 for the extra taken `$8103` branch, and four on the odd
short line. The six bindings are active in both cases. The resulting
5,888 clocks of phase difference place `$CF49` at line 214 H1306.

The odd field ends at 346,884 usable clocks. The 16-bit LDY at
`$DD15` starts six clocks before this edge. It samples ten clocks
after the edge, past the H6 threshold. Its last eight clocks finish
at H18. Vector entry takes 94 clocks. The blocked handler waits for
the controller for 42 retries and spends 5,152 clocks before RTI. The
line origin is 104 modulo 256 for that divider. Returning takes
52 more. The remaining scan and HUD call take 3,642 before `$D25A`.

## Reproduction and limits

Run `python3 -B tools/parity/native_x2_moth_hold.py` to check the
published arithmetic. To repeat the two native visits and compiled
forks, add `--moth-pairs PAIRS --reference-dir ROOT --assembly-dir BIN`
as in the [NMI study](p01-moth-nmi.md). Add `--write` to regenerate.

This local test starts each of 482 and 483 from its entry vector,
preceding low WRAM and the controller log. It reconstructs the event
directory and occupied links, uses transfer lengths for the ordinary
NMI, ignores the seed mirror at `$70:0006` and uses the next controller
sample during the held NMI. All later callback clocks and the stacked
camera PC are assertions. The camera probe accepts only the measured
LDY sampling window. It does not establish an earlier vector phase,
predict a different camera column or test rendering.
