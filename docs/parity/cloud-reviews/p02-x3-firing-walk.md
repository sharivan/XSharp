# X3 firing timer during a walk

After [the ice pass](p02-x3-ice-pass.md), the closest unpriced visit
was 2877. The walk moves from image 13 to 14 while the shield keeps
the firing timer active. On either side $04:A5DE costs 22 clocks for
a negative timer and 82 for a decrement that stays nonnegative. When
zero becomes 255 the return to the ordinary walk costs 1,696 clocks.
This happens before the separate animation tick. The timer can expire
while the current cell still has time left.

The charged walk starts with the same velocity setup as the ordinary
walk. Image 22 loops to 13 on its final tick if the arm stays active.
Independent CPU checks vary both directions and the firing and cell
timers. The component walk covers all ten firing images on the three
player sheets and both adjacent shield images. Transfer lengths were
checked against the source directory.

Eight unpriced examples and a lower bound are now exact. At 2877 the
projection is 240,422 CPU clocks, 9,964 device clocks and 14 records.
The arm expiry at 2441 adds the missing 3,770 clocks to reach 200,332.
All 85 new projections agree on all three measures. The only change
among 2,828 earlier projections is that expiry. The 21 holds are
unchanged. Of 5,481 visits, 2,909 now match CPU time, 2,913 match
device time and records, four are lower bounds and 2,568 are unpriced.
