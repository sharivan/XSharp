# P01 · Heart Tank contact and suspended updates in X2

The pickup can start after X has already moved. Freezing immediately
skipped the armor copies and the small palette actor on that visit.
The next update continued the scenery cycle but skipped the player's
charge palette. As in ordinary health recovery, `$08:BBD4` calls
`$BE18` before the movement lock. This also applies to the release pass.

The Heart Tank now completes the two contact operations before starting
the existing freeze callback. While the callback is active, the charge
palette advances separately from the shot counter, stored shots and
movement. The weather source keeps its contact and restricted visits.

## Controls

The initial tests lost the copied position, left the scenery timer at
12 instead of 11, and kept the charge timer at 1 instead of reloading 2.
The controls include a one-point award, a two-point award and a capped
pickup. On release the weapon and player passes still see the hold.

In full unassisted Neons, all 729 observed charge timers agree, up from
678. Both equipped parts follow the contact at 686. Position agreements
rise from 1,280 to 1,458. All 691 observed scenery timers and instructions
agree, up from 459 and 672. The two withheld dispatches and the 917
transitions remain unchanged.

The Burner contact at 610 gives 1,218 position agreements, up from
1,040. Both scenery fields agree on 597 samples, up from 409 timers
and 581 instructions. The separate phase mismatch on another actor
at 455 remains. These checks do not qualify either complete demo.
