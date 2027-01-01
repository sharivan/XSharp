# P02. Rising with the Frost Shield

On the first rising visit $04:845C calls the horizontal
steering routine twice around the animation installation.
Each call costs 500 cycles leftward or 522 rightward. A
continuing rise uses one steering call and a 60-cycle arm
timer check. Image 33 requests three transfer packets for the
following post. The body and both armor sheets together add
4,224 clipping checks against the sprite directory.

The independent CPU fixture checks the first visit, an
ordinary tick and a cell change in both directions. Including
motion and animation, the three actions cost 6,492, 3,306
and 3,880 cycles to the left and 6,528, 3,320 and 3,894 to
the right.

The [patrol build](p02-x3-intact-patrol.md) left 2862 and
4034 unpriced. They now match 234,182 and 247,430 CPU cycles,
6,176 and 6,708 device cycles and 13 and 16 records. All 16
additional visits match on all three totals. The 795 previous
estimates and all 21 held posts are unchanged.

Of 5,481 visits there are now 809 exact CPU budgets and 811
exact device and record totals. Two CPU deficits remain
and 4,670 visits have no estimate.
