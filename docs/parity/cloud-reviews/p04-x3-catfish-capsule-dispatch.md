# X3 capsule dispatcher and damage timer

The [climb](p04-x3-catfish-capsule-wait.md) had two gaps of 393
observations each. The damage lock begins on the request visit.
The wait dispatcher starts one visit later and finishes on the
release visit.

| Display | CPU evidence | Owner |
| ---: | --- | --- |
| 920 | $04:D1DA posts $9E, $04:D1E2 sets +6E | Movement |
| 921 | $04:823A consumes the request, $04:939F selects idle | Capsule |
| 928 | The capsule allocates the hologram | Capsule |
| 1313 | $05:C9DD clears +7C, $04:D200 posts idle, $04:D208 clears +6E | Capsule |
| 1314 | $04:AF7F selects fresh idle | Movement |

## Two independent protections

The scene lock at +6E can coexist with the finite damage timer at
+6B. Writing 47, 1 or 0 to +6B in isolated CPU runs at each of
920, 921, 928 and 1313 leaves 46, 0 or 0 respectively. $04:81F4
runs only for a positive timer.

Entering the X3 dialogue with seven ticks of protection previously
restored an indefinite lock after three wait visits. The scene now
retains the independent countdown across the lock and restores
four ticks. An expired countdown stays expired. An existing
indefinite lock survives release. A repeated lock request or a
pause consumes no extra visit.

## Measurement

The native comparison requires one active $4D capsule, the action
request and lock gates for its phase, and the $5C speaker during
speech and release. The engine independently reports the phase
from the current source of player control. Missing evidence stays
unavailable. A changed timer is reported as a difference.

Both controller family and invincibility timer agree in 1,364 of
1,364 states, up from 971 each. The independent raw state family
still has 523 unavailable rows. No conclusion about dialogue
pixels or complete playback follows from this measurement.

The 16 focused C# cases passed, including a repeated lock,
a pause, expiry and release before the first wait visit. The
Python controls passed 108/108. With the private climb recording,
`test_x3_climb_capsule_wait` and `test_x3_climb_actor_slots` passed
19/19. The latter retained the original 10,787 equal active pairs.
The [last Caterkiller shot submissions](p04-x3-catfish-climb-live.md)
subsequently added three, bringing the count to 10,790.
The wider C# run passed 1,213 cases. Its one skipped X2 direction
test passed separately with the Basic Movements capture configured.
