# X2 Pararoid S-38 entry and scrap collision

Reviewed the local X2 revision in [the existing source record](../pararoid-s38-source.json)
(SHA-1 637079014421563283CDED6AEAA0604597B2E33C).

- $01:C395 checks the integer player coordinate against placement X minus 128.
  A successful request returns from this update. Both placements then use
  $01:C3DF to wait for equality with placement X minus 160 in the integer
  camera coordinate. Rechecking the player or accepting an overshoot could
  stall or prematurely activate the first encounter. The arena entity already
  identifies a pending lock in saved fights.
- $04:CD15 indexes $06:DE58 and $06:DE5C from the same draw. The records at
  $06:DE64, $06:DE6E and $06:DE78 give centered boxes of 8 by 6, 12 by 10
  (two choices) and 16 by 14. The old fixed 8 by 8 box missed all four.
  The rebound path at $04:CDD5 skips the normal contact and weapon checks.
  The adapter uses the existing frozen frame to recover the choice across
  saves and removes contact on impact.

The opening regression checks both sides of alignment, fractional positions,
player retreat, the first pulse and initial motion. The projectile regression
spawns all four choices through the dispatcher and checks dimensions and rebound.
The changes leave the approximate scrap art, alternate gravity modes, component
destruction, native pickups and global scheduling outside the review. No new
whole-room capture or end-to-end timing claim is made.

## Imported level regression

Use the X2 stage 01 package, checkpoint 1 and `--pararoid-s38` with
LevelSmoke. Checkpoint 0 ends at X 2304, west of the first arena at 2816.
A direct teleport from there skips the intervening camera lock triggers.
Checkpoint 1 supplies the applicable bounds (1808, 256) to (3568, 480).
The fixture crosses the placement columns at camera X 2720 and 3744
before positioning the camera inside each room. The test covers both
openings, delayed activation, armor damage, defeat, camera restoration,
sound requests and save continuation. It does not verify a whole movie.
