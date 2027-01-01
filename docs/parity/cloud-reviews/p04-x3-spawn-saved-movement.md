# X3 teleport and saved movement

The Catfish opening has 240 observations before the player dispatcher
is active. At the next observation $04:80FD enables the player and
$04:8101 posts action $22. The request and step two select SPAWN.
At $04:9216 the floor contact bit controls the transition to step
four at $04:9224. Setting that bit one visit early or clearing it on
the normal landing changes the phase in the CPU replay. The 22 SPAWN
and eight SPAWN_END observations now have independent active and raw
state comparisons. The initial 240 stay unavailable.

## Item release

$04:D10F saves movement at +6A before posting $98. The next player
visit consumes it and enters $18. At release $04:D130 through $04:D138
post the saved action with bit seven set. Replacing +6A in the CPU
replay changes the request for both Heart Tank and health recovery.
The next visit may transition immediately, as the Frost Shield dash
does on exit.

The observer compares this byte as `x3SavedControllerFamily` only
during a verified pickup and its release. The managed side requires
the corresponding independent hold and reads Player.State. A missing
or conflicting hold leaves the saved movement unavailable. A wrong
active owner still differs in `controllerFamily`. A changed saved
movement is scored separately. The raw state remains unavailable
during item dispatch, arm shots, air dashes and the capsule wait.
Those other actions can retain an unrelated +6A byte.

| Recording | Observations | Active equal | Raw equal | Saved equal |
| --- | ---: | ---: | ---: | ---: |
| Catfish opening | 1,355 | 1,115 | 1,115 | 0 |
| Climb to body armor | 1,364 | 1,364 | 841 | 0 |
| Neons to Heart Tank | 702 | 702 | 516 | 0 |
| Heart Tank | 482 | 482 | 363 | 89 |
| Tornado Fang | 2,036 | 2,036 | 2,036 | 0 |
| Frost Shield | 5,516 | 5,516 | 5,422 | 37 |

All remaining entries are unavailable. There were no differences in
these three fields. The saved observations consist of 89 falls during
the Heart Tank and 23 dash, nine jump and five walk observations
during Frost Shield recoveries.

Four synthetic checks failed before the observer change. All 177
nearby Python tests and the five CPU and playback checks passed,
including malformed input, length, digest and independent ownership
controls. The private tests use the usual X3 capture root, US image,
movie directory and Catfish opening, Heart Tank and Frost traces.
These observations do not establish whole-scene or visual parity.
