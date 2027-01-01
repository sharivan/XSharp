# P01 · Repeated cells in the X2 armor copies

The graphics cache consumes the pending bit on a changed image.
Selecting a second entry for the same image leaves the request pending.
A countdown increase catches a loop, but misses consecutive one-tick
cells and the second teleport setup visit.

The arrival now passes the second setup selection to the equipped
parts. Horizontal air dash exposes its own remaining ticks using the
existing dash cell durations. A release or underflow retains the last
moving cell before binding the stop row. The third dash tick, entry
into the stop row and consecutive stored-shot script addresses can
rebind an unchanged image. A held player dispatch makes no selection.

## Controls

The earlier follower kept the first beam request cleared and exposed
no countdown during the moving air dash. The tests check both values
through the descent, early releases and a full timer underflow.

Unassisted Neons has 1,458 matching pending bits in the two equipped
parts, up from 1,280. The remaining differences are one proximity
byte and 39 effect positions. Burner improves from 818 to 950 matches
in 1,218 comparisons. Its special weapon images and 268 pending bits
still differ. The original motion, camera, RNG, direct order and
supplementary CPU comparisons stay unchanged in both runs.
