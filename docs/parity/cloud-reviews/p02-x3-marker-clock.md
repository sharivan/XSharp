# P02 · Catfish camera marker clocks

After [command timing](p02-x3-command-timing.md), sample 14 still had
3,244 master clocks outside the priced part of the sweep. The three
type-two callers around `$02:D58A` accounted for 770, 770 and 710 of
those clocks. The other 994 belong to the player. Eight direct CPU
checks against captured Frost Shield inputs failed on the missing
`Markers` field before this change.

## CPU and stage control

The [background event](../native-code/x3/x3-event-04.md) at
`$03:C473` and [graphics and palette events](../native-code/x3/x3-event-14.md)
at `$39:BF8D` sample the sign of a wrapping word subtraction. Equality
uses the forward side. Initialization reads the axis twice. A linked
offscreen retirement clears the placement byte in bank `$7E` and
words at offsets 0, 2 and 14 in the slot. The pointer at 12 survives.

The optional input covers stage 5 events 04/10, 15 and 17. Only 17
has a priced crossing. Its [palette call](../native-code/x3/x3-shared-00b67a.md)
precedes the lifetime test, increments the word at `$A1` and costs
968 plus 4,284 master clocks per list entry. The wrapper and lifetime
window retain their existing independent charges.

| Frost sample | Callers | Clocks outside the window | Observation |
| --- | ---: | ---: | --- |
| 14 | 3 | 2,250 | Three steady side checks |
| 103 | 3 | 3,270 | Two linked retirements |
| 127, 547 | 1 | 6,424 | Forward palette crossing |
| 145 | 1 | 770 | Entire outstanding cost |
| 264, 712 | 1 | 1,280 | Linked retirement |
| 516 | 1 | 6,598 | Backward palette crossing |

## Replay checks

The Python CPU suite includes `test_x3_marker_work`. The Release
controls use `X3MarkerClockTests`, `X3TaskClockCaptureTests` and
`X3FrostSubmissionOrderTests`. The typed check reconstructs slot, link,
palette selector, flags and clocks from the previous slot, player
coordinates, bank 06 and the separately verified lifetime result.

Removing only `Markers` from the new export preserves all 5,541
previous records. The new fields cover 3,135 calls, 14 initializations,
14 retirements and six palette crossings across the control files.
The 721 ordinary updates through sample 733 include 745 calls over
563 updates. Their unexplained cost falls from 2,758,534 to 2,170,784
master clocks. Another 101 updates reach zero, bringing the total to
113. These checks consume measured actor inputs. The independent game
still misses the interruption at 734.
