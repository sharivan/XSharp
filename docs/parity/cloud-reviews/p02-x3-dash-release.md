# P02. Ground dash release and return to walking

At $04:8A5D the dust service runs before the release check.
The short exit to action $20 keeps the image and velocity.
The next visit through $04:8B30 installs image 54 or 57,
reloads the followers and selects walking. Both visits leave
the origin unchanged. Neither runs the horizontal integrator
or the animation tick. A live dash spark checks its owner's
new action before its old terminal flag and can retire during
the first of these visits.

The direct CPU test crosses both directions and carried states
with a full dust budget, an off-cycle request, first-slot
allocation and the walk return. With rightward input the four
intervals cost 1,222, 1,286, 7,338 and 3,154 master cycles.
The allocation includes two terrain queries. Leftward release
adds 20 cycles.

The [lateral spark build](p02-x3-lateral-spark.md) left both
visits after held post 796 unpriced. At 797 the new estimate
matches 237,414 CPU cycles, 10,454 device cycles and 24 records.
At 798 it matches 250,890, 10,487 and 25 with 1,390 cycles
left before the normal interrupt. Four other releases include
the spark's 424-cycle exit exactly once.

All 15 additional visits match all three totals. The previous
712 estimates and the 21 held posts are unchanged. Of 5,481
visits, 727 now have exact device and record totals and 725 have
exact CPU budgets. Two CPU deficits remain and 4,754 visits
still lack a budget.
