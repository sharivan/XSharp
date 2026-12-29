# B141 • X3 Frog touchdown and Hotareeca's release test

A boarded pilot can move during the rise on the native CPU and in the
`999a448e` player host. **The first repeatable movement difference is
the Frog's landing.** With Right first held on visit 13, the host reports
support on 77, one visit before the native chassis. Starting Right on
visit 0 moves the same difference to 64.

This follows the [controlled room start](../native-x3-frog-room/README.md).
The player is already in the room at X 4400, on foot at Y 1455 or on the
Frog at Y 1439. The camera is at (4352,1280). The entrance remains a
separate question. This test does not establish a mounted route through
the narrow channel.

## Three clocks in the room

The [managed comparison](../../../tools/parity/test_x3_frog_room_managed.py)
uses the stage-04 foreground's collision classes and supplies set 08.
Both bodies enter setup on 0, wait through 11, appear at (4480,1536)
on 12 and rise by two pixels per visit through 84. The native set is
released for the setup pass on 12 as in the earlier control. The host
uses the eleven load visits in `Hotareeca.EnterRoom`. The five baseline
histories, four timing controls and six dismount variations give **1,195
post-update comparisons**. All body positions and phases agree.

The room, rider and chassis do not share one input lock.

- On foot, native $0A46 and managed `InputLocked` stay set from 0
  through 83. `ControlsPlayer` remains true through 84 to handle the
  pending release. The player's two coordinates agree on all 88 visits
  with Right from 0 and again with Right from 13. First movement is 87.
- While mounted the native player accepts action $1E on visit 1.
  The vehicle has already read the mapped input. During ordinary
  boarding `Player.MountVehicle` sets `InputLocked`, so the later
  `TryLockSceneInput` declines a second owner. The managed body owns
  the room, yet has no `entryWait`. `Player.OnThink` passes the keys
  to the vehicle before the scene controller.
- With no Right input, the pilot and occupied Frog remain at
  (4400,1439) on both sides through 87. The player and vehicle positions,
  chassis speeds and lower contact agree throughout this control.

## First contact

The [ROM test](../../../tools/parity/test_x3_frog_room_exit.py) isolates
the final downward step. The following coordinates use subpixels of
1/256 px. Vertical speed in the table is positive down. The player
copies the integer origin. The Frog retains its own fractions.

| Visit, Right from 13 | Native chassis X | Native chassis Y | VX, VY | Lower contact |
| --- | ---: | ---: | ---: | ---: |
| 77 | 4476 + 40/256 | 1439 | 376, 800 | 0 |
| 78 | 4477 + 160/256 | 1439 + 64/256 | 376, 832 | 4 |
| 79 | 4477 + 160/256 | 1439 + 64/256 | 376, 832 | 4 |

[$03:9989](../native-code/x3/x3-shared-039767.md) reads the previous
contact bytes. On 78 the floor test still allows $03:99AB to integrate
both axes. Terrain correction preserves the new Y fraction. On 79
$03:9997 requests landing. Supplying bit 2 at $0CF3 one visit early
skips the 78 integration and preserves the 77 position and velocity.

The managed `ChimeraRideArmor.UpdateFrogLeap` sees `Landed` at the
exact height on 77. It chooses `Landing` on 78 without that final
movement. The same sequence begins 13 visits earlier in the other
Right control.

| Diagnostic | Right from 0 | Right from 13 | Result through 87 |
| --- | ---: | ---: | --- |
| Leave contact enabled | 65 | 78 | First motion difference on the listed visit |
| Suppress the world check one visit earlier | 64 | 77 | Same differences as the unmodified pass |
| Suppress it during the decision | 65 | 78 | All chassis positions and speeds agree |

The last two controls toggle `CheckCollisionWithWorld` during
`armor.DoFrame()` for one visit. They restore it before
`armor.PostThink()` integrates. No position, speed or future contact
is supplied. The earlier support observation itself remains different.
On visit 87 in both corrected runs the player is one pixel behind.
The CPU has already consumed the release request and moves X under
the walking action while the managed pilot still follows the chassis.

## Dismount before or after the release test

The controller checks Up and a fresh Jump at
[$03:996C](../native-code/x3/x3-shared-039767.md). With Right held
from 13, a pulse on 24 is inside the windup and the chassis remains
occupied. On 27 the script marker opens the check and queues action
$16. Both sides dismount on 28. A one-visit pulse puts the native
player at integer X 4402 with action $04/02, while the managed
player is at X 4404 in `FALL`. Holding the chord through 28 in the
CPU test retains the upward impulse and produces (4404,1433).

The neutral case isolates the release boundary. Both a one-visit
pulse and a two-visit hold give the following result.

| First chord | Native sequence through visit 84 | Native $0A46 through 87 |
| --- | --- | --- |
| 83 | [$03:A1E3](../native-code/x3/x3-shared-03a25c.md) posts $86 on 84. The player leaves $1E before [$04:D1EF](../native-code/x3/x3-actor-hotareeca.md) runs. $04:D1F6 returns. | $80 |
| 84 | Action $1E is still current on 84. $04:D200 posts $80 and $04:D208 clears the hold. Vehicle release follows on 85. | Zero from 84 |

The managed pilot leaves the seat one visit after the command in both
cases. The vehicle lock ends and there is no room lock to inherit.
A high $0A46 alone is insufficient evidence of immobility. The CPU can
still dispatch movement with this byte set. The short dismount
comparisons stop two visits after the chord.

## Reproduction and scope

Run from `tools/parity` with the pinned X3 USA image. The second module
also needs .NET 9 and `XSHARP_TEST_X3_WALL_MANAGED` set to the absolute
directory of `XSharp.Tests.dll` and its dependencies built at `999a448e`.

```sh
python -B -m unittest test_x3_frog_room_exit
python -B -m unittest test_x3_frog_room_managed
```

The no-display host uses `PrepareFrogSwim`, its synthetic pose clock,
the normal boarding and rider-input methods, and a grounded player
with previous support set. It reserves an entity slot for Hotareeca
and attaches the controller directly so scene-control lookup runs
without sprite resources. The test sets the target depth to 1392
and calls `EnterRoom` after the player and vehicle passes. The host
supplies a stage-04 resource selector and a local collision grid.
It exercises neither the resource importer nor the doors, attack
phase, audio, drawing or full stage scheduling.
