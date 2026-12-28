# X2 Tiranos (event 3F)

Reviewed against the supplied revision `637079014421563283CDED6AEAA0604597B2E33C`, packet `x2/3f-tiranos`. The previous generic idle controller had no patrol or attack. Calling its generic fire method emitted three aimed spread shots together.

- `$03:C796..C89A` initializes 10 HP, contact damage 2, placement facing, gravity 32/256 and a horizontal speed of 384/256 on landing. The controller uses the terrain dimensions at `$06:D4F9`.
- `$03:C8A1..C9D7`, `$03:CA81..CAC2` and `$08:F625` distinguish patrol turns from temporary targeting turns. Patrol tests the new integer X before checking the ledge. The strict thresholds are 64 horizontal and 22 vertical pixels. Support probes use the facing side at offsets (8,24) walking and (6,24) stopped.
- `$2F:D9EA` and the animation update at `$08:C673` provide pose transitions. The controller models terminal flags as well as frame durations. The last recoil and turn entries repeat the same visible frame as their predecessors.
- `$03:C9D8..CA80` gates the firing cycle on terminal flags and three outstanding projectiles. Each accepted launch queues command 13 once. Each attempt consumes one of three requests even when the engine allocation limit rejects it. Reaching the owner limit instead stalls the cycle.
- `$03:E216..E2C1` and the existing projectile art review identify projectile 1C, selector 4, assembly frame 14. The shot starts at the owner's integer X and Y+2 and travels three pixels horizontally per update. The lifetime includes countdown zero, then a 16-step flashing tail.

## Wheel Gator walkway

The left and right placements on the blue bridge start at (496,1880)
and (688,1880). On a fresh slot the left one lands at Y=1891+32/256 on
visit 14 and the right one at 1883+128/256 on visit 8. The previous
solid-block check missed both contacts. In particular, the left ramp
has empty space underneath it.

The first descent uses the nominal 16-pixel foot. Once grounded, the
four-pixel reach applies both to patrol and to the drop after a stop.
Only the central sample accepts a [slope](../../../parity/native-code/x2/x2-terrain-slopes.md).
When it reaches [base 39 or 3A](../../../parity/native-code/x2/x2-shared-08d432.md),
the controller looks up the ramp one cell above. Treating its base as
flat puts the tracks up to three pixels too low. The two side probes
remain 13 pixels from the center. Vertical correction preserves the
slot's fraction.

The range check precedes terrain adjustment on the stop visit. On a
successful launch, `$03:CA30..CA38` copies the projectile position before
`$03:CA76` refreshes the body's support. With initial Y fraction 128
and the player moving into range on visit 26, the left actor stops at
(478,1895+160/256). Visit 49 starts the round at (478,1897) and moves
the body one pixel down. If all eight projectile slots are occupied,
the body stays at its old height and still enters recoil.

## Coverage and limits

`tools/parity/test_x2_tiranos_slopes.py` executes the original actor
entry against the supplied foreground. `X2TiranosMaterialTests` loads
the corresponding XSharp level regions and checks the same
[17 patrol traces](../../../parity/native-code/x2/tiranos-patrol.csv).
The 13 Gator and four Counter Hunter III placements each have 140
consecutive visits with the camera following and the player out of
range. Each digest covers little-endian 1/256 pixel X and Y (two
32-bit integers), horizontal and downward velocity (two 16-bit words),
then one byte each for fall/patrol/turn, right-facing flag and frame.
Separate checks exercise targeting, recycled fractions and slot exhaustion.

`X2TiranosReviewTests` covers descent, stored speed, post-movement range boundaries, turning, support loss, vertical thresholds, target release, pose flags and the shot cap. The new `CommonEnemyIntegrationTests.Tiranos*` cases cover placement, owner capacity, automatic launch, movement and expiry. The existing sound and art regressions require their shared update for the single native launch.

The optional secondary effect 22, palette variants, special global-state behavior and full-scene ordering still need review. Flash parity uses the engine counter. The isolated actor tests do not establish live whole-scene parity.
