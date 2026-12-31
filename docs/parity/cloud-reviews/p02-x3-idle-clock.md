# P02 · Grounded idle before the first dash

After [the marker callers](p02-x3-marker-clock.md), samples 13–79 in
Frost Shield each had 994 master clocks outside the priced sweep.
Fifteen isolated and live assertions failed on the missing `Idle`
field before adding the optional observation.

## US X3 CPU controls

The [idle action](../native-code/x3/x3-player-states.md) at `$04:82C7`
runs inside the two call boundaries already verified by
[the action clock](p02-x3-player-action-clock.md). During ordinary
grounded idle, the script tick at `$04:B94A` stays in the display
clock. The idle caller retains the long call and short return.
A nonzero resume byte at +4F costs an extra 38 clocks. The
[firing counter](../native-code/x3/x3-service-04a89d.md) at +50
decrements only when its high bit is clear. Going from one to zero
still advances the previous script.

| Sample | Idle body | Observation |
| --- | ---: | --- |
| 14, 79 | 994 | Both counters stay unchanged |
| 177 | 1,054 | Firing goes from nine to eight |
| 186 | 2,366 | Firing wraps from zero to 255 and reinstalls the neutral selector |
| 287 | 3,430 | Setup clears the horizontal speed and leaves both timers alone |
| 288 | 1,032 | Resume goes from ten to nine |
| 323 | 3,462 | Facing left adds a negation, even for zero speed |

Setup and firing expiry read the first record using the relative
[script table](../native-code/x3/x3-shared-02e572.md) at `$3F:8000`.
The reviewed path initializes ordinary X with selector 50 hex.
Directional requests, lost floor contact, forced poses and other
assemblies on setup retain their measured costs.

## Reproduction

Run `test_x3_player_idle` with the private US X3 image and Frost
capture. Regenerate the complete inputs as in the
[recovery study](p02-x3-recovery-clock.md) and run
`X3PlayerIdleClockTests`, `X3TaskClockCaptureTests` and
`X3FrostSubmissionOrderTests` in Release.

Removing only `Idle` leaves all 5,541 prior records identical.
The complete projection covers 2,028 calls, including 29 setup
visits and eight script reinstalls. There are 172 idle visits in
the 721 updates through sample 733. Their 186,206 clocks reduce
the unexplained cost to 1,984,578. All 67 updates before the first
dash now have zero residual, and the total with zero residual rises
from 113 to 194. The standalone game still advances one update too
far at 734. The clock tests consume captured entry states.

The first remaining gap is 11,178 clocks at sample 80. Dash and
jump share the request on that update. Sample 81 then starts a
directional double-tap window inside the action dispatch.
