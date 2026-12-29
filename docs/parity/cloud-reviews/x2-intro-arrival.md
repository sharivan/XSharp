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
