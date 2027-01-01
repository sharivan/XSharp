# X3 interruptions before and after the first dry scan

The [first dry receiver](p02-x3-dry-first-scan.md) keeps the byte at
+$30 through formation. The teleport and control transfer fixtures
had expected a damaging shield as soon as the last formation image
appeared. That setup failed before any interruption ran. The reflected
shot and the rotor setup made the same assumption.

The CPU probe starts with a zeroed slot and advances through $00:D98B.
The allocation dispatch is age zero. The managed weapon runs it during
spawn. A bare controller runs it in the first call to Step.

| Age after spawn | Controller calls | Phase | Timer | +$30 | Intercepts on next ordinary visit |
| --- | --- | --- | --- | --- | --- |
| 0 | 1 | 0 | 360 | 1 | No |
| 42 | 43 | 2 | 360 | 1 | No |
| 43 | 44 | 4 | 360 | 1 | Yes |
| 44 | 45 | 4 | 359 | 0 | Yes |

At age 43 the earlier receiver pass still sees the lock. On the next
ordinary visit the timer decrements and $01:BC27 clears the byte before
$04:CC0E intercepts a projectile placed at the old attachment. At age 44
the next receiver can take damage. The tests retain the first actual
projectile scan, including the edge cases on the rotor, and sample direct
receiver hits after the lock clears. The separate retained-byte test
still checks the $FF to zero wrap during allocation.

The CPU socket-loss control removes the muzzle on a copy of each state.
The allocation state enters removal without pieces. Each later copy
creates four fragments. This checks the lifecycle of the pieces. The
managed interruption tests independently exercise teleport, victory,
script control and boarding a vehicle. They interrupt before formation,
at age 43 and at age 44, so both sides of the unlock keep their original
slot and removal checks. With room for fragments the slot stays owned
until the fourth piece retires and the subsequent removal visits finish.
The last held tick, wet shield and detached child have separate controls.
