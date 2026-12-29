# B72 • X1 stage 07 elevator and foreground camera

Count boarding as visit zero. One visit runs the player, the normal
actor loop with [controller $3D](../native-code/x1/x1-actor-3d.md),
then the [foreground camera](../native-code/x1/x1-camera-scroll.md).
The right edge can stay two pixels beyond the current scroll for
many visits even after the actor has opened the corridor. The bottom
edge uses the pulsed position to calculate its next value.

## Initial conditions and scope

The [quick controls](../../../tools/parity/test_x1_elevator_follow.py)
start from the stage 07 foreground and material table. Supply the
placement at $85:98A1 in an otherwise empty actor pool. On its first
dispatch the controller replaces the integer coordinates with
(1408, 4480). Its Y fraction is 128/256.

Use the entry of `X1ElevatorAcceptsLateSupportWithoutConsumingFallingVelocityOrPlayerFractions`
at revision `999a448e642383ac27becbd99b747a622864db12`. X starts
falling at (341749, 1137993) in units of 1/256 pixel, moving right at
376 and down at 640 in the same units per visit. Start with 16 HP.
The initial scroll is (1206, 4352). Initial X limits are 1024..1280,
and both Y limits are 4352. Hold right on visits 0 and 1. Turn left
on 2 through 13 and release the controls from 14 onwards. The rider
stops at X 1320 + 69/256, clear of the protruding ceilings.

The CPU entry at $80:9A6A advances the gameplay counter with the raw
pad at $A7. Each visit starts with an empty transfer work list. Stop
before $81:816B and resume independently at $81:817F, keeping the
player's call stack. Both branches of the omitted comparison converge
there. Reads of +$83 are prohibited. Stop after $80:DE28 returns to
$80:D28D, before the background passes. External notification calls
are checked at entry and treated as returns. The controls cover none
of their content or latency. They omit the rest of the stage's
population, event scanner, display and hardware timing.

## What advances on each visit

* On visit zero the player has already reached X 342125, Y 1138697
  and downward speed 704 before $87:AE07 checks the anchor. The
  accepted contact writes +$2C = 4 and keeps that speed. On visit
  one the player walks at X 342501 and consumes the landing.
* $87:AE2B issues stage command zero once. The lift asks for both X
  limits at 1280 and the upper Y limit at 2560. The next effective
  left bound is 1210 on visit zero, while the camera itself is at
  1208. The upper edge opens fully on visit 15 when the rider is two
  pixels above the upper focus. The left bound reaches 1280 on visit
  35, one visit before the scroll.
* Visits 1 through 60 are stationary. The first 321 moving visits
  subtract one pixel each. The next 128 subtract 1.5, then 384
  subtract two, then 433 subtract one. The player receives only
  the change in integer Y and retains 9/256. On visit 62 the pulse
  adds three pixels. The next visit sees the published 4321 as its
  previous top. This repeats on even visits through 74.
* On 1327 the lift selects phase four with zero speed. On 1328
  $87:AEBD changes the integer Y from 2766 to 2767 and carries the
  supported rider down by one pixel. The focus returns from 128..160
  to 96..128. The right request becomes 1536, the lower request 2560.
  The next effective right edge remains 1282 because the player stays
  left of the horizontal focus.

| Visit | Lift Y | Player Y, integer | Scroll top | Effective lower Y |
|---:|---:|---:|---:|---:|
| 1326 | 2766.5 | 2734 | 2606 | 4352 |
| 1327 | 2766.5 | 2734 | 2606 | 4352 |
| 1328 | 2767.5 | 2735 | 2608 | 2606 |
| 1329 | 2767.5 | 2735 | 2607 | 2605 |
| 1330 | 2767.5 | 2735 | 2606 | 2604 |
| 1331 | 2767.5 | 2735 | 2604 | 2602 |
| 1335 | 2767.5 | 2735 | 2597 | 2595 |
| 1343 | 2767.5 | 2735 | 2584 | 2582 |
| 1354 | 2767.5 | 2735 | 2562 | 2560 |
| 1355–1364 | 2767.5 | 2735 | 2560 | 2560 |

The second pulse adds one on 1328..1330 and 1335..1338. After
$80:E1C1 adds the pulse, $80:E298 subtracts two from the published
top and clamps the lower edge at 2560. The next scroll follows the
previous edge. This accounts for the seven one-pixel contributions
to convergence.

The short sequence runs 0..76 and sets independent inputs for the
later countdown, speed and arrival boundaries. Additional isolated
tests check all four sides of the rider and dispatch windows. The
[optional uninterrupted control](../../../tools/parity/test_x1_elevator_course.py)
runs all 1365 visits in order, without those intermediate inputs.
Set `XSHARP_TEST_ROM_X1` to the approved image and run from the checkout.

```sh
python tools/parity/test_x1_elevator_follow.py
python tools/parity/test_x1_elevator_course.py --replay
```

## Comparison with the managed foreground controller

The [optional .NET check](../../../tools/parity/test_x1_elevator_managed.py)
uses the [source-verified build](../native-field-controls/README.md)
at the revision above. Set `XSHARP_TEST_CLOCK_BUILD` to the existing
Release output and run `python tools/parity/test_x1_elevator_managed.py`.
The symbol check covers 25 source files, including the player contact
dispatcher, camera, elevator and both fixtures.

Run the same player entry and inputs in `LadderGapPhysicsTests`. The
test body uses `BoomerKuwangerElevator.OnThink` directly. This keeps
the actor outside the spatial partition and skips resource creation.
The existing `SolidSource` test object conveys the controller's own
`GetPlayerSolidContact` result to the next player pass with no added
support. One read occurs on every visit. The managed world has the
appropriate extent and no extra terrain. The comparison covers the
selected clear vertical path. It excludes the entrance map command,
spawn lifecycle and other hazards. The CPU exercises the original map
command and collision data.

The comparison uses `Camera.Top + CameraShakeOffset.Y` for the
published top. It uses the stored effective edges, converting the
bottom back to a scroll limit by subtracting 224. It also checks
`PreviousScroll`, both rider coordinates, downward speed and the lift
height. The unmodified logic matches all 1365 visits, including all
1266 visits on which the contact reports upward carry.

Two independent input controls change a single argument to
`CarryVerticalShake` after the lift logic. The physical offset itself
remains present in both controls.

| Suppressed input | First difference | Affected visits |
|---|---|---:|
| Previous pulse | 63, previous top 4318 instead of 4321 | 14 previous tops |
| Current pulse | 1328, effective lower edge 2605 instead of 2606 | 26 lower edges |
| Same current-pulse control | 1329, top 2606 instead of 2607 | 26 published tops |
| Same current-pulse control | 1330, previous top 2606 instead of 2607 | 26 previous tops |

The isolated controls explain why checking only the final settled
camera misses both timing effects. They do not indicate a defect in
this managed ascent and leave the Crystal Snail approach separate.
