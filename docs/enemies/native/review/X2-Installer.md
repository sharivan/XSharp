# X2 Installer

The USA revision `637079014421563283CDED6AEAA0604597B2E33C` associates event `39` with `$2A:C807`. Stage 05's `events/native.json` supplies ten placement anchors. Each route uses the difference between the authored placement and the matching event. In particular, the pair at the same event coordinates has different starting positions.

## Source review

- `$06:D16E` and `$06:D182` supply the player X thresholds and block sequences. The controller waits for X to pass the threshold. The high bit of the block's starting Y enables the damage receiver. The first seven routes check the exit at `$2A:CB5C` before movement.
- `$2A:C912..C99A` separates setup from movement. Horizontal speed is 2.5 pixels per update. Left accepts equality, right and down require overshoot of the integer target. `$00:D919` adds a quarter pixel per update to the initial downward speed of two. Snaps preserve the fractions. Intermediate legs use a setup update and an eight-update pause.
- `$2A:C99B` starts the locking animation and gates sound command `33` on visibility. Selector 1 at `$2F:CF4F` advances through assembly frames 3 to 7 with two updates each. The next frame-7 marker releases the block on the following dispatch.
- `$2A:CA2A..CB1D` advances to a new block or completes the route. A detached breakable receiver inherits remaining health. The actor has no projectile attack. `$2A:CB1E` allocates debris on destruction.

## Validation and limits

`X2InstallerReviewTests` checks all route endpoints and block counts, activation and exit boundaries, left and right equality, gravity, stored velocity, the pause and the locking marker. The `CommonEnemyIntegrationTests.X2Installer*` cases check named placement settings, single integration and independent solid or damageable blocks. Previously the actor stayed in generic idle.

The host represents installed blocks with solid sprites, retaining the last body in place. Native map writes, stage terrain removal, exact push and crush behavior, weapon-specific damage, native object slots and destruction fragments remain unverified. Destruction uses the engine explosion. The sound gate uses the host camera at impact. These tests provide controller coverage only. No scene or movie parity is claimed.
