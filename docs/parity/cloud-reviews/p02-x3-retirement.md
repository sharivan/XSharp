# P02. Last visits to projectile and effect slots

Actors can disappear from the new scene after the controller
executes. The previous scene supplies the last live image, phase
and motion. Those fields distinguish five release paths in the
CPU replay.

* $04:EC0A phase 4 clears a long slot at $02:D933. Including
  $04:ECD9 and $04:EC11, each arc needs 502 master cycles.
* Dash dust checks the previous marker at $01:FE50, before
  advancing its image or velocity. Its last visit costs 332.
* $01:F613 tests the dash action and then the previous marker.
  A terminal ground spark during a sustained dash costs 464.
* $01:F31C advances the small explosion from $85B0 to $85B3
  before detecting the end. The tick costs 806 and the controller
  including release costs 446. The actor skips submission.
* After a failed lifetime test at $02:D58A, ice fragments
  decrement the shared count at $02:FDD2. Both ice and shell
  pieces then jump to $02:D928. The common short release clears
  words +0, +2 and +14 in 202 cycles on each short slot.

The fragment dispatch tests stop at $02:D928. A separate
`test_x3_fragment_work` check runs from that entry to the return
on the forty live pages plus one aligned control. The control
saves six clocks on each of the three stores. The other 26 bytes
survive in every case.

The eighteen new complete visits in `X3StageClockEvidenceTests`
include mixed releases, paired arcs, and two simultaneous ice
fragments. All were under budget before this change. Relative to
[the direction and gun controls](p02-x3-command-and-muzzle.md),
the isolated Frost Shield pass changes 53 estimates. Exact CPU
totals increase from 251 to 287 of 398. The device clocks and
record counts still match all 398. All 21 waits remain in place.
These counts isolate the release changes, excluding the separate
palette loop work. Other disappearance paths remain lower bounds.
