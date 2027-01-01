# P02. Direction input during an X3 pickup

The first missing command in the independent run is a left edge
on visit 358. The player is still in action $18 when the item
releases the hold. $04:A8C8 records a 12-visit window. On the
following visit the saved movement resumes and the counter falls
to eleven. It reaches zero on 370.

The engine samples this command after pushing the current keys.
It uses the health and Heart Tank dispatch flags, including the
held release. The contact visit and the ordinary visit after
release keep their normal input path. A second match reaches
$04:A93F during the pickup, fails admission and counts down. The
saved movement, wall reservation and charge controller keep their
own clocks.

* `test_x3_player_taps` exercises the CPU with fresh horizontal,
  upward and diagonal presses, repeated and opposite taps, expiry
  and the $1F36 victory guard.
* `X3PickupCommandTests` checks the two release visits, a rejected
  match, pause, lock, victory, other profiles and an unrelated
  freeze.
* `X3StageClockEvidenceTests` records the direction and timer in
  the unassisted playback before reading the CPU export. The
  former twelve discrepancies occupied 358 through 369. All
  5,481 available visits now agree. The inactive parser ignores
  the stale direction mask.

Only estimates 364 and 365 gain 80 master cycles each relative
to [dash setup](p02-x3-dash-setup.md). Exact CPU work increases
from 365 to 366 of 398. No estimate exceeds its measured budget.
All device counts and clocks still agree, and the 21 waits are
unchanged. The remaining underestimates stay open.
