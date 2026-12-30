# X2 Installer

The USA revision `637079014421563283CDED6AEAA0604597B2E33C` associates event `39` with `$2A:C807`. Stage 05's `events/native.json` supplies ten placement anchors. Each route uses the difference between the authored placement and the matching event. In particular, the pair at the same event coordinates has different starting positions.

## Source review

- `$06:D16E` and `$06:D182` supply the player X thresholds and block sequences. The controller waits for X to pass the threshold. The high bit of the block's starting Y enables the damage receiver. The first seven routes check the exit at `$2A:CB5C` before movement.
- `$2A:C912..C99A` separates setup from movement. Horizontal speed is 2.5 pixels per update. Left accepts equality, right and down require overshoot of the integer target. `$00:D919` adds a quarter pixel per update to the initial downward speed of two. Snaps preserve the fractions. Intermediate legs use a setup update and an eight-update pause.
- `$2A:C99B` starts the locking animation and gates sound command `33` on visibility. Selector 1 at `$2F:CF4F` advances through assembly frames 3 to 7 with two updates each. The next frame-7 marker releases the block on the following dispatch.
- `$2A:CA2A..CB1D` advances to a new block or completes the route. A detached breakable receiver inherits remaining health. The actor has no projectile attack. `$2A:CB1E` allocates debris on destruction.

## Validation and limits

`X2InstallerReviewTests` checks all route endpoints and block counts, activation and exit boundaries, left and right equality, gravity, stored velocity, the pause and the locking marker. The `CommonEnemyIntegrationTests.X2Installer*` cases check named placement settings, single integration and independent solid or damageable blocks. Previously the actor stayed in generic idle.

The packaged route now uses the original 3×3 terrain operations. The
`$04:E367` recipe removes the starting footprint before the first move.
`$04:E384` fills the destination independently of receiver allocation.
Only a breakable block attempts to allocate a detached actor. It inherits
the remaining HP, takes the receiving slot's fractional position and removes
only its own maps on a winning hit. Crossing the route exit preserves those
maps. The last placement retires the mover. Authored rooms without the
foreground recipes retain the solid-sprite representation.

The shared `$08:CC7F` correction uses the contact radii of 26 from
`$06:D164`. The `$08:D651` recheck publishes wall contact after the push.
`$08:CD2E` transports a rider using the integer movement of the current
block, excluding the relocation to a new source. Opposing terrain can
trigger a crush request while the route is active.

`X2InstallerStageTests` uses actual event rows, map IDs and collisions
from the Stage 05 package. It checks both sides, underside clearance,
rider fractions, all five placements of the entrance stack, slot pressure
and distinct receiver death and departure paths. Exact mixed contact
between multiple solids, weapon-specific resistance, native debris and
effect timing remain open. No scene or movie parity is claimed.

## Breakable color and a completed route

The object palette index also selects an image palette. In sets 5 and 6,
rows 4 and 5 differ only at indices 2 through 5. The four purple entries
affect 1,088 opaque pixels of pose 0. The scan through the first stack
in `test_x2_centipede_palettes.py` observes the change on visit 252
(counting from zero). The mover exits through `$00:DB5C` on visit 293
with its event marker still consumed. The installed receiver continues
to send an 18-piece row-5 packet at (2024, 376) over the nine collidable
foreground cells. Removing the receiver and reopening a route are separate
operations.

`X2InstallerPlacementTests` checks both object-limit policies in the
packaged stage. It visits the route directly, checks all 16 entries of
the installed palette, then leaves and rescans the source. Previously
the installed actor was invisible, its image palette remained gray and
another mover appeared at the initial position. This is a placement and
submission check, without a full rendered frame comparison.
