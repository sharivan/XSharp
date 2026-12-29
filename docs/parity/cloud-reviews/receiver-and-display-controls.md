# Receiver and display checks from 29 December

These tests use the local game data with audio muted. In the tables,
a visit counts a call to the relevant controller. The reports do not
identify an exact input frame. The comparisons below exercise the
states in the reports on controlled routes.

## Snow Rider ice (R27)

[The native wait](https://github.com/sharivan/XSharp/blob/af338172/docs/parity/cloud-reviews/x3-b175-rider-ice.md)
starts on the player pass after impact. The projectile posts a request
while X still has the previous action and speed. In the air, the first
wait pass selects the fall posture and clears the speed without moving.
The next pass adds 64 subpixels of downward speed. A hit on the ground
keeps the existing contact. Other grabs retain their own movement.

| Hit condition | First support after hit | First grounded wait |
| --- | ---: | ---: |
| Rising | 18 | 19 |
| Near the apex | 22 | 23 |
| Descending | 19 | 20 |
| Floor contact at impact | 0 | 1 |

[The five player and pellet cases](../../../XSharp.Tests/X3RiderIceGravityTests.cs)
include a hit as X lands, a stationary hit, all three airborne starts,
the ice position before floor correction and the eight input edges to
escape. Four failed before `c3b09a06`. The five, followed by 146
broader controls, passed after the change.

## Green shot damage (R32)

[The X2 and X3 contact control](https://github.com/sharivan/XSharp/blob/af338172/docs/parity/cloud-reviews/b180-buster-contact.md)
measures 16 exposed Maverick bodies. Column $00 deals one point,
$01 deals one and $03 deals two. A second scan of the same spent
record leaves HP unchanged. The color in the report is taken to mean
the intermediate charge, column $01. The damage rule is independent
of the appearance of a mixed player profile.

`78a7c6e5` uses the receiver row in the common boss path. The first
Vile Mk II armor, CF-0 and Neo Sigma keep their own responses.
[The regressions](../../../XSharp.Tests/BossBusterDamageTests.cs)
check HP and repeat acceptance. Of 342 separate contact observations,
160 changed to match the new expectation on the mixed and custom
paths. The remaining 182 stayed equal. The 80 focused tests and the
342 tests of the wider managed suite passed independently. This is
separate from which frame first exposes a weak point.

A separate control checks when that hit can occur. On the first
X3 scan $01:89AC frees the contact gate and leaves the previous
descriptor at +$20. A previously unused record gives no contact.
A reused one keeps its former reach in the new firing direction.
$01:8A49 later installs the new descriptor. With an exposed Neon Tiger
the following check accepts 29 pixels and rejects 30 in either direction.
[The 25 first-scan cases](../../../XSharp.Tests/X3BusterFirstScanTests.cs)
also check both signs of the offset. In 160 comparisons the change in
`99c453e5` affected 30 contacts, all on that first scan. The empty
record accounts for 10, the green predecessor for 12 and the full
charge for eight. The ordinary pellet predecessor is unchanged.
The independent and integrated builds agreed in all 160 cases.

## Escanail (R37)

At the [right and left walls](https://github.com/sharivan/XSharp/blob/af338172/docs/parity/cloud-reviews/b185-escanail-order.md),
the player and head both use priority 2. X wins all 299 shared
opaque positions in the unarmored control. Queue 6 follows the
player group. `84b3340c` assigns the same order to the exposed
support and the head. All four controls with or without armor on
the two walls failed before the change and passed afterwards. A
further 134 shared cases passed. Check the final desktop composite
separately from submission order.

## Volt Kurageil claw (R40)

[The detached lower port](https://github.com/sharivan/XSharp/blob/af338172/docs/parity/cloud-reviews/b188-volt-claw.md)
retains all six HP on an ordinary Buster hit. `df35504c` makes the
shot reflect during departure and return. The hit boundary includes
14 pixels and excludes 15. The controlled route checks the floor
turn and reattachment on both sides. The 28 controller cases and
two player projectile probes include visits 1, 46, 47, 92, 93, 131
and 132. The attached part uses the boss's own hit path.

## Trapper at the Doppler III floor (R44 and R45)

The [two independent original passes](https://github.com/sharivan/XSharp/blob/fe9eb219/docs/parity/cloud-reviews/b193-trapper-floor.md)
agree for 118 displayed frames. At the end of two alarms the eighth
beam segment contributes 683 pixels on the first row of the floor and
none below that row. The placement still requests the full segment.
At 4,336 deeper pixels the endpoint flash wins sprite selection first.
The lower-priority floor then covers the flash.

A separate run from the engine workspace repeated the
[normal and paused measurements](https://github.com/sharivan/XSharp/blob/7f2931e7/tools/parity/linux_x3_trapper_floor.py).
Both matched the original reference for all 118 images at 256 × 224,
the five sampled memory domains, the low WRAM blocks and the callback
history. The final 93 frames also matched the separate OAM, VRAM and
CGRAM observations. Five reference checks passed. Each run logged two
X11 BadMatch messages. Neither logged a Waterbox hash mismatch.

`31618ef9` links the last segment to that alarm's flash. The flash
covers eight rows of the 16-pixel segment. The renderer submits the
remaining region about the original pivot, including on inverted
sensors. If no flash could be allocated, the renderer keeps the full
segment. The range, contact and original slot order stay unchanged.
Stage 12 selects palette 5 and the other sensors retain palette 7.

[Eight submission cases](../../../XSharp.Tests/X3TrapperFloorTests.cs)
cover the three lengths in both directions, hidden flashes, all five
beam images and two missed allocations. A further 134 shared cases
passed. These are renderer calls with memory textures. They leave
the final desktop composite unverified.

## Doctor Doppler in the last chamber (R46)

The build in the reports predates the registered encounter in
`e8b4cfce`. The stage has two distinct uses of event $48. The
approach starts a palette effect. The boss remains dormant until
the second door closes. A refight in the capsule room must leave
the doctor and the staging event inactive.

[The package checks](../../../XSharp.Tests/DoctorDopplerStageTests.cs)
in `2dc75e1b` exercise checkpoint 2 in the campaign and both slot
modes of the sandbox. [The test approach](../../../XSharp.Tests/DopplerStageRoute.cs)
positions X before the staging trigger and the door, then uses
controller input for the crossing. It never calls the boss spawner.
It checks the opening, lock, first projectile, defeat effects and
reply. Defeat is requested by the fixture after the first attack.
Five checks passed. These cases do not establish a complete run from
the starting checkpoint through the eight refights.

## The eight refights and the room return (R42 and R43)

The gate belongs to the capsule room. Its state is sampled by the
dispenser at `$39:A2D0` when checkpoint 1 loads. The low bit of
`$1F5F` stays set for any incomplete mask in `$1FDA`. Even after the
dispenser retires, item `$07` checks this bit at `$01:E0AE`, just
as item `$11` does. This covers contact, a continuing overlap and
the door output. The eight previous stage clears are independent of
the eight victories in this room. Entering checkpoint 2 directly
bypasses the machine. There is no new lock in that case.

`e3e55fa3` also restores the stage music request (`$29` in the US
game) when the return transfer succeeds. The request is made before
the mask, the active fight and the checkpoint change. A rejected
transfer leaves them untouched. An authored package can supply its
own stage selection.

The [room tests](../../../XSharp.Tests/X3DopplerRoomTests.cs) and
[transfer tests](../../../XSharp.Tests/X3DopplerTransferTests.cs)
cover all 256 masks, both slot modes, an eighth win, the standard
exit, a destroyed dispenser and return after a Crawfish defeat.
The input route uses the fixture's victory signal to exercise the
full roster and separately uses the boss's break sequence to check
the commands. The 24 cases passed, including adjacent Doctor Doppler
checks. Playback was silent. The [native door study](https://github.com/sharivan/XSharp/blob/f56f5e3b/docs/parity/cloud-reviews/b190-doppler-gate.md)
also tests changing the mask after the dispenser has sampled it.

A separate continuous and paused cold start from checkpoint 2
agreed on 1,780 advances. With only Right held after 1,229,
X stops at (1497,1247) from advance 1,294. This position is already
past the $07/07 door at (1272,1111) and before the first Trapper.
It cannot verify the checkpoint 1 gate or the floor effect.
