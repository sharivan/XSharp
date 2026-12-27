# Vile's fortress in X3

Select X3 stage 09 (Vile Stage), checkpoint 0. The fight starts through
the door at (2040, 647). Checkpoint 1 is already beyond the exit. Both
Catfish power settings use the same encounter and the same level asset.
For the later fight see [Doppler II](X3-VileMkII.md).

## Findings from X3 USA

* $07:9474 dispatches event $49 at (2208, 640). $07:94CC uses the camera
  plus (192, 160) for the arrival target. $05:98CA oscillates around the
  target. The first visit uses message $1A and fills 32 HP at two updates
  per point. The battle music command is $1A.
* $07:9624 selects signed horizontal speed +$28 or -$40. $07:9735
  accelerates by $40 subpixels. $02:DA99 tests -48 <= player X minus
  vehicle X < 48. The vehicle brakes, punches, waits and either turns to
  punch again or makes another run. $07:9778 allocates projectile $2B,
  selector 0. $39:AE7A gives the invisible punch a ten-update window.
  The vehicle uses receiver $1C, unlike the $1D armor in Doppler II.
* Stage 09 program 2 provides $25 and $33 for the Kangaroo and $73 for
  the rider. Use palette programs $019A and $0120. The build takes the
  referenced poses of assemblies $22 and $75 directly from the supplied
  image. The scripts start at $3F:D589 and $3F:BDC0. No replacement
  sprite sheet or separate level package is needed.
* $07:975C allocates the $61 rider independently. $05:A336 follows the
  vehicle until its state changes. $07:96D2 leaves the wreck flashing
  for 96 updates while $05:A398 ejects the pilot with one pixel of
  horizontal motion away from the facing direction, six upward and
  gravity $40. The landing uses selector 18 followed by a 60-update
  wait and program 7. $05:A446 selects the shared pilot controller.
* $05:A51A selects the smaller stage 09 attack table. $05:A659 skips
  the random snare decision. $39:AFAD sends the flame along the ground
  at two pixels per update here and four in Doppler II.
* $05:A553 recognizes final weapon columns $0A, $13, $0B, $14 and $1C.
  The destruction path uses message $1B and sets bit $10 of $1FD8.
  Other finishes use the upward withdrawal at $05:A9B2. Both set bit
  $20, open the exit and request music $2C. The session stores this
  distinction as VileDestroyed. An explicit selector route overrides
  session history. Imported X3 movies keep their original progress.
* $05:AAD1 requests command $23 once, then requests three small effects
  ($08/$05) at (2296, 560), (2296, 576) and (2296, 592). A full effect
  pool does not stop the passage. It walks the map, X and Y tables at
  $06:EDC5, $06:EDD1 and $06:EDDD from index five to zero. Each column
  goes from Y=576 to Y=544. X=2304 receives $13C, $12C and $11C before
  X=2288 receives three zeros. The smoke test inspects the underlay
  during the sound request because the door still covers both columns.
  $01:E095 selects $06:D59B for the
  exit trigger with vertical offset -20 and half extents (13, 14).
  $01:E145 and $01:E20A suppress the moving panels while the camera
  still crosses. Keep the passage open after the transition.

## Regression scope

[VileMkIITests](../../../XSharp.Tests/VileMkIITests.cs) checks the ROM
dispatch and scripts, approach thresholds, poses, pilot attack choice
and final weapon columns. LevelReaderTests checks session restoration
and both explicit overrides against the shared Doppler II package.

[LevelSmoke](../../../tests/XSharp.LevelSmoke/VileFortressSmoke.cs)
uses X3/09.xlevel at checkpoint 0 with --vile-fortress. It places X in
the entrance corridor, crosses the door, advances dialogue, checks
both health fills, the punch and the separation of the rider. It uses
GodMode and controlled hits. --destroy-vile uses a weapon probe in
column $13 for the last five HP. The test checks the six map cells,
places X at the elevated passage and follows the crossing to the next
room. --original-object-slots covers the slot allocator.

This is encounter coverage through the first escape corridor. The
[return transporter and countdown](../../levels/native-stage-variants.md#fortress-countdown)
have separate tests. From checkpoint 1, --vile-escape traverses the
timed route with or without power and returns to checkpoint 0 on a
standalone visit. The [three round trips](../../levels/native-stage-variants.md#vile-transporters-x3-usa)
start on the Buffalo, Catfish and Crawfish pads. They fight through
both phases with the buster and saber, escape after Vile retreats and
return to the caller without a checkpoint reload. The Buffalo round trip
with --destroy-vile instead finishes the pilot with normal Spinning Blade
shots through controller input and verifies the flooded Doppler II route.
Repeat-visit dialogue flags, punch knockback, exact visual and sound timing and whole-scene
movie parity remain open. The engine shares one boss controller between the
vehicle and pilot, using separate visual entities during ejection and
the common boss explosion sequence on destruction.
