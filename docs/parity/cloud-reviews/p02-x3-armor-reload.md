# P02. Armor initialization after a movement script change

At $04:A680, $A683 and $A686 the player clears the initialization
byte at +1 on each armor record. The later follower pass treats
each active record as a fresh binding. The ground controller now
shares the scheduler's armor binding flag with the aerial path.
It sets that flag on ground dash entry, on a supported jump rise
or when installing the first walking image after another action.
A repeated timer within the current script leaves it untouched.

`test_x3_player_action_work` seeds three different controls and
checks each of the stores on ordinary left and right walks with
and without a ground dash. `test_x3_armor_follower_work` checks
the separate costs of setup and copying. For an unaligned page,
716 cycles replace 544. Two active parts therefore add 344.

In the Frost Shield CPU export, all 16 admitted ground dash
starts, five returns to walking and two jump rises enter the
follower pass with both controls cleared. These are the only
23 estimates that change. Eight additional checks in
`X3StageClockEvidenceTests` were each short by 344 cycles.
After [the commander work](p02-x3-commander-flight.md), exact
CPU totals rise from 349 to 357 of 398 without exceeding any
measured budget. Device costs, record counts and the 21 waits
remain unchanged. The other CPU paths remain lower bounds.
