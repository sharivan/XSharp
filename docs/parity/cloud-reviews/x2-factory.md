# X2 opening factory and Mecha Arm

## From the markers to a flying Scrambler

The map has two [type 2, ID 7 markers](../native-code/x2/x2-event-07.md)
at (5552, 912) and (6352, 912). Neither is a Scrambler spawn. The controller
[$04:DB31](../native-code/x2/x2-event-06.md) admits one group of five
[$1518 items](../native-code/x2/x2-pool-f653-15.md) or waits for room.
It checks for another line on admission and advances a four-bit group
counter after a 300-visit delay. Leaving the interval 5376 through 6399
retires the controller. Existing products can finish their own motion.

The middle item links the enemy, which owns one enemy slot through takeoff.
The leading items launch the two light programs. A separate small slot
covers the unfinished body. The cover uses OBJ0. Cutting the seventeen
opaque masks into the body as indexed frames preserves the 6 to 747 exposed
pixels in the original 748-pixel silhouette. The other frame data is
unchanged. Exhausting small slots only suppresses optional effects.
If the player shoots the unfinished body, the claw can grab it instead.

## Counter Hunter I

The five links and claw use the same color source at $05:B1C0 in the
opening and fortress rooms. Their OBJ bank numbers differ. The original
loader at $00:DA22 selects row 7 in the opening and row 4 in stage 9.
The module loads the indexed poses together with this row. A mounted
resource and the embedded fallback use the same path. The old flattened
image alone did not establish a wrong RGB value in the capture.
Checking the palette against an installed renderer remains useful.

## Evidence

- `test_x2_bank02_actors.py` runs the factory item, cover and Mecha Arm
  scripts on the supplied X2 image and checks all five resident bank lists.
- `X2AssemblyLineTests.cs` compares both modes of the object pools. It checks
  camera markers, group retry, palette writes, flight handoff, the wounded
  body's 114-visit path through claw release, link positions, indexed
  colors and all mask counts. The five-item trace runs for 665 visits.
- `test_movie_scene_actors.py` distinguishes OBJ0 from OBJ1 in the
  recorded draw queue. These checks do not certify a complete movie.
