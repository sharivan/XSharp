# P02. Timing relative animation branches

A script ending in the relative branch at $04:B95F reads the word
following the current entry. The two additional direct-page accesses
make this 108 master clocks on the live slots. A new selector, a
repeated visible image and an ordinary decrease in image number do
not establish this branch. The stationary platform, for example,
decreases from 4 to 3 seven times before its 4 to 0 loop.

The independent task estimator recognizes reviewed transitions of
the walk, normal shield, charge particles, Earth Commander body and
rotor, Crablaster shot and stationary platform. It reuses
`X3AnimationTick.LoopCycles`. The separate dash clock still requires
the old and new timers to recognize a loop on the same image.

On task 733 the rotor at $1318 goes from image 8 to 4 with a relative
branch from $3F:85F2 to $3F:85E6. This accounts for the remaining
108 clocks in the [original estimate](p02-x3-active-task-admission.md).
CPU work through the camera now matches the 278,306 observed clocks.
The 8,899 device clocks and fourteen entries are unchanged.

## Controls

`test_x3_frost_animation_loops` reads the independent Frost Shield
CPU exports under `XSHARP_TEST_X3_CLOCK`. It checks the old flags
and resulting cursor on 883 relative steps and 212 ordinary steps.
`X3StageClockEvidenceTests` compares the unassisted engine against
the independent budgets. The targeted witnesses include task 832
with two relative steps. `X3StageTaskAdmissionTests` checks display
734 and the full timeline.

In the isolated before and after playback, 84 of the 398 supported
sweeps gained one loop, five gained two and 309 kept the same cost.
Exact CPU totals increased from 110 to 152. The lower estimates
remained within the measured budgets. The 21 waits, component costs
and upload sizes did not change. This leaves other CPU differences
and unpriced tasks outside the result.
