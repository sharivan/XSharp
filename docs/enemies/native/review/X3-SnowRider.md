# X3 SnowRider

Revision B226F7EC59283B05C1E276E2F433893F45027CAC, packet `x3/23-snow-slider`, event 23.
This review covers the mounted branch of $07:DE81. The foot branch has a separate pilot review.

- $07:DE93..DEF8 initializes the facing, horizontal speed of 640 subpixels per tick,
  turn acceleration of 16 and 48-tick shot timer. $06:C1A0 supplies the contact box.
  The two mounted poses at $3F:91A1 alternate every two updates.
- $07:DFD4..E042 moves first, then updates the shot clock. $07:E192 tests the low
  two map bits at horizontal offset +16 or -32 and vertical offsets +10 and +18.
  Two misses start a stop. The stored speed remains unchanged during 129 waiting
  updates, until the signed countdown underflows. Acceleration starts with a
  zero-displacement tick and ends after one move at full speed.
- $07:E10A..E167 copies the integer origin into projectile 01. The mounted branch
  $08:BC6B..BCC8, $08:BD1F..BD74 and $08:BE13..BE56 uses the $06:D113..D126
  rear launch offsets and speeds. Initial vertical velocity is -4 in engine
  coordinates, with +0.25 applied before each move. The terrain sweep uses the
  smaller of the two boxes at $06:D0FF.
- $07:DF91..DFD3 reinitializes the destroyed vehicle as an airborne pilot.
  Engine destruction spawns one pilot with `Ejected` set before initialization.
  Camera retirement ($02:D58A and $07:E0DC) skips this path.

`X3SnowRiderReviewTests.cs` covers probes in both directions, pose changes,
turn and acceleration boundaries, pellet timing, motion, retirement and ejection.
The previous idle controller skipped movement, fire and pilot creation.

## Rear pellet contact

- $08:BD45..BD74 checks player health and immunity before the overlap test
  at $04:CB31. Immune contact leaves the shot in flight. Successful contact
  requests player action $1E via $04:D1CA, selects animation 2 and starts a
  30-update hold with no direct damage.
- $08:BD75..BDBB checks that the player action is still active and follows
  integer player X and Y minus one. $3F:91AE shows poses 3, 4 and 5 for
  2, 3 and 4 updates. Pose 6 holds until release.
- $08:BE57 counts one press per update with any new input in $AC or $AD.
  The final update counts before the threshold check. Eight or more presses
  release X via $04:D1EF at the end of the window. Otherwise both counters
  reset. Blizzard Buffalo uses the same rule at $01:D114 after its own startup.

XSharp uses the pellet as the owner of the on-foot hold. Losing ownership,
taking damage, removal, GodMode or NoClip ends the effect. The tests exercise
persistent overlap, held inputs, failed windows, competing locks and restoring
a snapshot one input before release. The packaged level check
`X3/02.xlevel 2 --snow-rider` injects a pellet at the checkpoint and runs
the normal input and collision loop for two full windows. It checks that X
stays still without firing or losing HP, then regains control.

The adapter does not reproduce the native rider-slot latch, the extra Y offset
when $0A8E is set, or the three release fragments at $08:BDBC..BDDE.
Original slot reuse, debris, dust, exact terrain and weapon-response behavior
and full-scene timing remain open.
