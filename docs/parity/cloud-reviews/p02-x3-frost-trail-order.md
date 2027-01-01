# P02. Detached Frost Shield trail in the small effect pass

The US game allocates effect $10 at $01:BD70. The first visit at
$02:F299 clears the retained queue selector. $02:F36F then follows
the detached shield and submits from the second visit onward. Its
place in queue zero follows the child weapon and lower small effect
addresses. A newly allocated managed sprite previously painted in
front of these earlier submissions.

In Frost Shield the effect in $18D8 initializes at 5024 and draws
from 5025 through 5030. The live lists put it behind $1118 six
times and behind lower ice fragments ten times. The end-of-display
counters are already clear, so the ordinary snapshot comparison
cannot decide these sixteen relations.

The engine uses the existing X3 submission order for the native
effect slot, records the reset selector, and exposes the timer and
queue in the movie diagnostics. Ordinary slots keep their inherited
draw behavior. `test_x3_frost_submission_order` changes the previous
selector to 2, 6 and 255 before the CPU admits the trail.
`FrostTrailLinksOnlyAnAdmittedNativeWeapon` tests owner and capacity
limits. `X3StageTaskAdmissionTests` checks the seven live states in
unassisted playback. This scope excludes pixel and audio parity.
