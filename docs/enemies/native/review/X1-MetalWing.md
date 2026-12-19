# X1 Metal Wing (35)

Reviewed the local USA revision with SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1`.
The earlier [flight review](../x1-direct-ai-ports.md) covers cruise and braking.

- Entry at `$83:DBA6` requires fewer than five other matching slots
  (`$84:A1D0` counts in two-byte units), a rider flag and the player's integer
  X strictly below the wing's unsigned X. Cart code `$88:9821..985F` writes
  the flag. The adapter follows the existing X1 MineCart deck contact check.
  Placement bit 7 becomes `BrakeImmediately` at import.
- The animation transition at `$83:DC72` still takes the uncapped movement
  path. Only entry through `$83:DC89` on a later update can cap stored speed.
  Previously a fast approach returned to cruise one update early.
- Lethal damage requests a burst at `$83:DC0D`. The falling body starts
  selector 3 (`$AF:CA53`), probes terrain at (+16, +16) before movement,
  subtracts 16 horizontal subpixels and adds 16 downward per update. The
  minimum horizontal speed applies after displacement. Collision values
  from `$34` select a second burst and removal on the next dispatch.
  The camera test precedes both live and falling dispatch. Neither branch
  calls a pickup helper or launches a projectile.
- At `$83:DD38` each eighth global tick attempts small effect 09/00.
  A successful allocation consumes one random value for an integer offset
  of 0 through 15 pixels to the right. The existing stationary smoke effect
  supplies the presentation.

`X1MetalWingReviewTests` covers admission, camera bounds, timing, velocities,
animation flags, terrain probes, smoke allocation and reset. The integration
fixture exercises rejection and the two bursts. Cart contacts are sampled
from live engine actors. Original task order, retained slots, weapon rows,
rendering and whole-scene timing still need separate verification.
