# X2 Tiranos (event 3F)

Reviewed against the supplied revision `637079014421563283CDED6AEAA0604597B2E33C`, packet `x2/3f-tiranos`. The previous generic idle controller had no patrol or attack. Calling its generic fire method emitted three aimed spread shots together.

- `$03:C796..C89A` initializes 10 HP, contact damage 2, placement facing, gravity 32/256 and a horizontal speed of 384/256 on landing. The controller uses the terrain dimensions at `$06:D4F9` and a four-pixel floor tolerance for solid blocks.
- `$03:C8A1..C9D7`, `$03:CA81..CAC2` and `$08:F625` distinguish patrol turns from temporary targeting turns. Patrol tests the new integer X before checking the ledge. The strict thresholds are 64 horizontal and 22 vertical pixels. Support probes use the facing side at offsets (8,24) walking and (6,24) stopped.
- `$2F:D9EA` and the animation update at `$08:C673` provide pose transitions. The controller models terminal flags as well as frame durations. The last recoil and turn entries repeat the same visible frame as their predecessors.
- `$03:C9D8..CA80` gates the firing cycle on terminal flags and three outstanding projectiles. Each accepted launch queues command 13 once. Each attempt consumes one of three requests even when the engine allocation limit rejects it. Reaching the owner limit instead stalls the cycle.
- `$03:E216..E2C1` and the existing projectile art review identify projectile 1C, selector 4, assembly frame 14. The shot starts at the owner's integer X and Y+2 and travels three pixels horizontally per update. The lifetime includes countdown zero, then a 16-step flashing tail.

## Coverage and limits

`X2TiranosReviewTests` covers descent, stored speed, post-movement range boundaries, turning, support loss, vertical thresholds, target release, pose flags and the shot cap. The new `CommonEnemyIntegrationTests.Tiranos*` cases cover placement, owner capacity, automatic launch, movement and expiry. The existing sound and art regressions require their shared update for the single native launch.

The adapter uses block probes and engine collision/damage, entity allocation, death and drop handling. Slope correction, transient slot fractions, native pool ordering, the optional secondary effect 22, palette variants, special global-state behavior, exact weapon responses, death effects and camera-relative update order remain open. Flash parity uses the engine counter. No live capture or whole-scene parity is claimed.
