# P01 · X2 Disk Boy retirement and pickup reuse

At Neons 606 the guard at $0D18 is already outside the old camera
bounds. The $8C79 test runs before motion. Its Y remains 867 + 143/256,
there is no draw, and its placement stays linked. The shield at $0DD8
finds the retiring owner on the same pass. On 607 the body takes the
linked release and the shield takes its own direct release.

Four controls initially failed on the entry path. They exercise both
axes and both slot orders. A shield below the owner in the table sees
the old mode, retires on the next pass and frees its header one visit
later. The tests check each handler cost, occupancy, placement links,
unchanged random seed and the fractions inherited by the next actor.

The unassisted entry now agrees on all 1,299 CPU arrivals over 433
updates through 623. It also checks the live extra-life counter against
$1FB3, including the increase from two to three on 613. The pickup
releases on 614. The heart placement at $FA4D reuses the slot at $1518
on 623. Its first dispatch on 624 is outside this check.
