# P02. Full cross charge in the task clock

$04:AD28 sets +$57 to 201 on phase ten. This is distinct from the
previous update, which enters phase ten with +$57 at 200. Held fire
takes $04:AD32. Releasing takes $04:AD38. The charged weapon gate
at $04:AB6A and selection $12 can bypass the rewrite entirely.

The engine already advanced the charge. The cost projection now counts
the ordinary held path when the arm and weapon permit it and both the
level and counter agree with the resulting player state. The charge
palette and terrain queries keep their own clocks. A release, an
interrupted command and a carried shield do not use this continuation.

## Controls

`test_x3_player_action_work` checks the US CPU path with seven previous
counter values. The preparation includes both indexed calls and costs
3,192 master clocks on a walk and 4,770 on a rightward dash start.
The test excludes the two direct terrain reads at $04:CA04 and $CA20
and the palette call at $04:AB67. Counterexamples release the fire
button, keep a charged weapon or select $12.
`X3TaskClockCaptureTests.HeldCrossChargeRewritesTheCounter` checks the
same cases for the short preparation.

In the unassisted Frost Shield control following the
[animation loop correction](p02-x3-loop-costs.md), 54 supported tasks
gain the ordinary work and two gain the dash startup work. The other
342 costs stay unchanged. Exact CPU totals increase from 152 to 194
of 398. All remain within the independent budgets. The 21 waits and
all device and upload costs stay unchanged. These counts describe
the isolated test, without an overall scene or timing certification.
