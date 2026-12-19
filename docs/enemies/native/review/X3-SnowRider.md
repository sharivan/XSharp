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

The original pellet clears direct damage and enters a separate player-freeze
routine on contact. The current adapter retires the pellet on contact without
freezing or directly hurting the player. Original slot reuse, debris, dust,
exact terrain and weapon-response behavior and full-scene timing remain open.
