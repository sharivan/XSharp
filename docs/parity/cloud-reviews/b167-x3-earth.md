# P02 and B167 • Earth Commander reaches the ground

The [b278f85d Frost control](b167-x3-frost-managed.md) loses an
Earth Commander and both rotating arcs one visit early, at t4466.
**The first changed motion is the landing at t4384.** The
compiled controller enters its run at Y 279 + 181/256. The
original needs one more fall step. The two implementations both
start with an 80-count run and check for expiry before moving.

The addresses are for X3 USA. Positions here are in units of
1/256 pixel relative to (1280, 896). Times are movie sample
numbers including holds. This is about the body at $0D58 after
its rotor is lost at t4375. The rotor intercepted near t2972 in
the earlier control belongs to a different encounter.

## Which floor counts

The [body and terrain routines](../native-code/x3/x3-actor-earth-commander.md)
test support twice. The pre-move call at $07:9BB3 misses at t4384
and t4385. With 8-bit A and index registers, $07:9BBF sets
acceleration to $40. The call at $07:9BC3 integrates before the
second terrain call at $07:9AEA. At $04:C506, A is 8 bits, indexes
are 16 bits and X is $0D58. The first sample returning a solid
material ends the search. The success path sets bit 2 in +$2B
at $04:C542. That bit is tested at $07:9AEE–9AF2.

| Visit | Initial Y | Integrated Y | Material returned at center, left, right | Final Y | Native VX, VY |
| --- | ---: | ---: | --- | ---: | --- |
| 4384 | 71029 | 71605 | air at all three | 71605 | 0, −576 |
| 4385 | 71605 | 72245 | $3B at center | 71477 | −32, 0 |

Both visits probe at Y + 8. The horizontal offsets are 0, −8
and +8. On t4385 the floor response subtracts three whole
pixels, retaining fraction 53. $07:9AFE starts the run. At
t4386, $07:9B27 sees 80, decrements it to 79 and both floor
queries now reach Y + 12. This support test reaches farther down during
the run than in the fall.

The compiled `EarthCommander.MoveOnGround` consults `Landed`
after `MoveWithTerrain`. Its collision box ends at Y + 8.
In this projection, `Consts.WORLD_OFFSET.Y` is −1 and
`Functions.GetMapBoundingBox(18, 47)` starts the $3B cell at
287 instead of the original material boundary at 288.
`SpriteCollider.DownCollider` and the lander accept contact
at the earlier integer position. The controller immediately sets
VX to −32, VY to zero and phase to Run.

The CPU branch trials change only the low-WRAM Y input at
$07:9AEA on t4384. The host observations temporarily translate
the body's actual collider box just before that visit and restore
it before calling the controller. Both use the recorded X. Here
Y values are integral 1/256 units before terrain correction.

| Body Y | CPU support | Host support |
| ---: | --- | --- |
| 71423 | no | no |
| 71424 | no | yes |
| 71605 | no | yes |
| 71679 | no | yes |
| 71680 | yes | yes |

## How the visit reaches the pool

The compiled and original X coordinates disagree from t4385 to
t4463. The counters disagree through t4464. The host queues
the blast at t4464. The original still moves then, consuming
the count of two. On t4465 the 1 → 0 transition goes directly
to $07:9B55, with no further movement. The two entries at
$07:9B5E on t4466 and t4467 handle explosion and release.

Two host trials isolate the cause in the private harness. No
receiver HP, expiry count or slot is written by either trial.

1. Suspend this body's world collision only for its t4384
   dispatch. Restore the collider before the next visitor.
   The run, X, velocities, countdown and retirement then agree.
   On t4385 the pre-move host probe already sees ground and the
   body ends at Y 71669. The remaining difference is +192.
2. Repeat that gate and start the t4385 dispatch one pixel
   higher. The pre-move probe now misses. Y returns to 71477
   and remains there through the last occupied visit. This
   control tests a threshold. It does not imply a change to
   the global map offset.

Both trials retain the body and $1398/$13D8 through t4466
and free all three on t4467. The second also restores the
positions at $1458 and $1498 on t4385, t4407–4409, t4431–4433
and t4455–4457. The player, weapons, items, RNG and other
emitted categories outside the actor records stay unchanged in
the latter comparison over t4375–4468.

Separate differences remain. From t4377 through t4465 the
two rotating arcs are still one 1/256 unit left of the CPU.
The final remaining count on retiring arcs is one higher in
the host. Native +$36 is now a support bit while the host
retains its previous angle. The blast and release phase codes
use distinct representations. None of these comparisons validates
video output or an unsupplied interrupt schedule.

## Reproduction

From `tools/parity`, run

```sh
python -B -m unittest -v test_x3_b167_earth
```

The CPU tests require `XSHARP_TEST_ROM_X3` and
`XSHARP_TEST_X3_CAPTURES` as in the preceding study. The
unchanged paths check full low WRAM in the two short windows.
Only the explicit branch trials omit that comparison.

The managed tests additionally use `XSHARP_TEST_X3_FROST_INITIAL_WRAM`
and the same `XSHARP_TEST_X3_EARTH_B2_MANAGED` metadata-only
projection as [the earlier control](b167-x3-frost-managed.md#reproduction).
The private `b278f85d` test build excluded `X3GravityWellLightTests.cs`
because `StepGravityPlatform` produced CS0103. The engine code
is unchanged. All three runs start at t13 with the earlier
inputs, retained hold policy, empty visual placeholders and
audio disabled. Assertions on the affected body begin at t4375.
