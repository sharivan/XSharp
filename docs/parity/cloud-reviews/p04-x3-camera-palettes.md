# P04 X3 palette requests before the camera pass

The test saves the expected stage palette, full and partial counts,
fill mask and inline cursor, then derives all five from the packaged
stage and the capsule controller. It compares the complete tuple after
the small-actor pass, before any message step can queue inline work.
Clearing the counters without a producer failed on Heart Tank 1
(full and partial), Neons 2 (full) and climb 1 (partial).

| Route | Full requests | Partial requests | Fills | Visits with both kinds |
| --- | ---: | ---: | ---: | ---: |
| Heart Tank | 147 | 223 | 0 | 47 |
| Neons | 215 | 204 | 0 | 56 |
| Climb | 369 | 393 | 2 | 42 |
| Total | 731 | 820 | 2 | 145 |

* $04:AF17 runs before promotion to a new charge tier. A change of
  palette index alone would invent a refresh at Heart Tank 97. The
  release at 204 issues a second partial request after the timer
  expires. Spending the second shot can do the same. At Neons 80,
  $04:B71F and $04:B090 request two partial updates on return to
  the buster. This projection rejects other selection changes.
* The reinforced Head Gunner at $07:C49B selects the complete
  palette before the small actors run. At climb 120 that selection
  and $04:BC8F add up to two full requests. The two restored
  palette programs use their own animation frames.
* At climb 928, $05:C848 loads the hologram colors and $05:C854
  clears the full request through the player restore. The small
  controller then advances independently. The capsule window
  contributes the two fills, its palette and the restore. At 1313
  $05:C9D9 selects the final full palette during dematerialization.

These are requests at $A1..$A3. When both counters are nonzero, the
normal handler takes the complete palette branch. The comparison
therefore does not count requests as DMA transfers or test pixel
colors. The upstream actor costs and dialogue bus widths remain
separate inputs to the continuous timing comparison.
