# B167 · Ray Splasher against two Crablasters in b278f85d

**The first difference occurs before release.** Give X the X3 arms,
fire left on the ground and place the two bodies at (+2,−44)
relative to the player. At t1 the [X3 USA CPU](b167-x3-ray.md)
debits 9 from the first body and schedules an explosion. The compiled
`X3RaySplasherWeapon` starts at (−17,−2) with `Damage=0`.
A second trial admitting the bodies at t36 gives the same result.

The [controlled calls](../../../tools/parity/test_x3_b167_ray_managed.py)
use `FireRaySplasher` with real weapon slots and two
`Crablaster` owners. Count admission of the firing part as t1 and
run each receiver after the weapon parts. The following t1 trials
vary only the held orb before the receiver pass.

| Supplied fields | Offset | Eligible against first | HP after |
| --- | --- | --- | --- |
| None | −17,−2 | No | 12,12 |
| Origin only | +2,−44 | No | 12,12 |
| Positive damage only | −17,−2 | No | 12,12 |
| Both | +2,−44 | Yes | 3,12 |

Supplying 1 in `Damage` opens the test. Crablaster's response still
debits 9. In the unmodified run `UpdateCast` supplies those two
fields at t37. A fresh 12 HP pair then takes the same first debit
as the CPU.

## Which shot reaches the second body?

`OnHit → Impact` immediately clears `Damage`. For an orb it also
calls `Burst` and marks the weapon for removal. The compiled
behavior after a lethal first hit differs even when the original
shot slots, geometry and damage match. The table starts each pair
at the given visit with HP 1,12. The second column identifies the
first hit owner. Values are HP in receiver order.

| Visit | First owner | CPU | Compiled | Compiled second owner |
| --- | --- | --- | --- | --- |
| t8 | Ordinary ray | 0,7 | 0,12 | None |
| t37 | Released orb | 0,3 | 0,12 | None |
| t69 | Hovering orb | 0,3 | 0,7 | Fresh charged ray |
| t71 | Charged ray | 0,7 | 0,12 | None |

Both t69 parts are at (+2,−79). After the CPU's two orb debits the
ray kills the second receiver at t70. In the compiled trial the ray
is already spent. The second receiver stays at 7. With 12,12 HP at
t69 both executions produce 3,7. Reversing the asymmetric pair to
12,1 produces 3,0 on both.

## Scope and reproduction

The test uses the private `b278f85d` receiver setup from
[the Triad control](b167-x3-triad-managed.md). Only
`X3GravityWellLightTests.cs` was excluded from the test build for
CS0103 on `StepGravityPlatform`. Engine sources remain unchanged.
The host uses the existing Crablaster timing and collision metadata,
an empty 32-frame weapon sheet and the four logic fields of
`X3RayProgram` via private standard input. The ranges start at
`$3F:8982`, `$06:B9C8`, `$06:E18E` and `$3F:D26A`. The program
receives no weapon graphics. The player is invincible to isolate
the receiver pass. The standing player advances for the charged
cast. The ordinary shot uses a stationary player.

At t7 the CPU allocates the ordinary ray after the enemy pass.
The compiled helper first admits it before the t8 receiver pass.
The t8 positions match. These comparisons concern eligibility and
actual damage events at the specified visits. They leave the entire
room's schedule, recovery after an early burst and rendering open.

Set `XSHARP_TEST_ROM_X3` and `XSHARP_TEST_X3_DRILL_B2_MANAGED`,
then run `python -B -m unittest -v test_x3_b167_ray_managed` from
`tools/parity`.
