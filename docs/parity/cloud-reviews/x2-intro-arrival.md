# X2 opening ride and checkpoint return (B107)

The original stage controller selects the opening ride at the initial checkpoint. Returning to either saved checkpoint uses the teleport. The decision precedes player creation, because the camera already moves under READY. A late choice at the end of the HUD would lose both the camera movement and the restored coordinates.

## Boundaries

- In the first three READY visits the stage camera advances from 0 to 4 and 8. The previous engine stayed at 0. The native 164 visits end with camera (652, 512) and X at (660, 384). The saved checkpoint stays at (0, 512) and (128, 384). The effective left bound advances for the next follow, and an X clipped against it stays eight pixels inside the visible area.
- Count the following gameplay visits from zero. The player enters action $5A. On visit one, $08:A89D positions X at (668, 659) with camera (660, 512) and creates both bike actors. Occupancy and presentation have different start times. The partner first submits on visit 154. The rider and partner cross between 266 and 267. Only the rider remains by 388.
- The stage requests a change in camera movement through its region event. The rider brakes, X leaves the vehicle, and the bike publishes its release on visit 555. The first landing at 570 is at (4016, 655 + 34/256), with camera (3936, 512). Motion stops while the stored velocities remain 1536 and 1325 subpixels per visit. A second READY interval starts at 571. Control returns on 691.
- The continuation probe enters $00:99AA with one spare life and a saved checkpoint. Entering $00:976C instead starts a fresh stage. The two saved starts keep (X, Y, left, top) at (4288, 512, 4160, 512) and (7304, 0, 7168, 0) throughout READY. Both enter action $22, take their first two eight-pixel teleport steps and leave the bike slots empty. The same continuation path at checkpoint zero still selects the ride.

## Scope of the checks

`tools/parity/test_x2_intro_bike.py` runs the original routines with the local X2 USA source, servicing the transfer queue throughout setup. `X2IntroBikeTests` follows READY through player creation, the two saved starts and the ride. Its 692-visit projection compares player X, player Y with its fraction, both stored velocities, action step, pose, animation timer, action timer and horizontal camera position. Actor and HUD checks cover selected allocation, display and release boundaries. The separate original slot and clock digests do not establish a complete managed scene match.

The managed test isolates this encounter. It restores the saved random seed when the ride relinquishes control. Other live enemy draws later in that visit must be checked in a complete stage run. Keep B107 in testing for full-stage activation, all invisible actors, composited road and rider artwork, layer ordering and sound requests. The local graphics build reads the pinned X2 source. No cartridges, firmware, emulator states, rendered frames or music accompany these checks.

## Visible opening, Game Start and facing (B160, December 29)

The [field report](field-reports-2026-12-29.md#r07-x2-game-start-ride-b107-and-b160)
distinguishes a moving camera from a visible READY. The opening clock is
live. The first actor samples its world position once at $01:EAD3. When
the delay expires, admission at $00:D859 and packing at $00:D42A use two
successive camera positions. All 25 accepted pieces leave the screen on
the left, with the rightmost pixel at −17. The ride therefore suppresses
the opening HUD drawing while keeping the arrival, player spawn and
camera clock. Other arrivals, both saved starts and owner loss retain
the usual HUD. No stage timer is shortened.

On the original cold start the released bike signals the leg break at
visit 555, Cannon Driver accepts it at 556, and X reaches the floor at
570. The separate landing actor allocated on 571 first packs the glint
on 604. The hardware object list shows it one display later, then the
first R. The flash can continue after input returns. These controls use
gameplay visits, so time spent at the title cannot shift the rule.
The independent cold-start audit on research revision `17900aad` and our
normal-speed BizHawk BSNES run have different controller prefixes. In
our run the first visible glint and R are samples 1855 and 1856, at
(108,106) and (108,111) respectively. Neither index selects behavior.

Player and bike use opposite default facing conventions. The seven
rider parts have horizontal flip in the hardware list. At five displays
(1295, 1315, 1410, 1495, 1660), reflecting pose 104 about the player
anchor matched all 391 opaque rider pixels before clipping. The old
orientation matched 78 in the first sample. Normalize both rows and
pivot when loading this rider bank. Leave vehicle animation, player
direction and runtime flips alone.

Three of five new cases failed first. Eight presentation and existing
ride checks pass together, including the two ordinary starts, owner
removal, seven pivots and the 692-visit trajectory. Game Start begins
without upgrades. Equipment controls use a separate supplied loadout.
The tests do not certify every composited scene, leg fragment or
camera shake offset on Windows.

### Equipped opening rider, 29 December

The opening previously chose the plain rider even when the X2 helmet
was equipped. The first check also caught that the mounted equipment
bank was never loaded for this path. The dispatcher now shares the
vehicle's pilot selection for images 104, 105 and 106 while mounted.
The opening's original unarmored cells and jump sequence remain in use
when appropriate. Missing optional pilot art retains the plain rider.

[The equipment test](../../../XSharp.Tests/X2IntroArmorTests.cs) supplies
all 15 nonempty X2 loadouts at each of those three images, then checks
the transition to image 23. The equipped-bank check and the eight
existing opening controls passed. This test uses a supplied loadout.
A fresh game still starts without armor.
