# X1 Death Rogumer Cannon, projectile visibility

The pinned projectile entry in [the source receipt](../death-rogumer-cannon-source.json)
dispatches to initialization at `$83:A65C`. It calls the draw helper, sets the
96-update timer and selects script 2, then returns without reading visibility.
At `$82:80B4–80D8` a failed window check clears the visibility byte and returns.
Only the active path at `$83:A67D` tests that byte after motion, animation and
draw. Timeout and contact can still trigger an explosion before movement.

The previous model removed a shot immediately on its first failed draw.
`X1DeathRogumerCannonReviewTests` covers both horizontal edges, a miss after
movement and first active contact. The older silent-removal assertion now
supplies a successful initial draw followed by a failed active draw.

This checks controller order only. Slot scheduling, smoke, debris, RNG and
original-stage timing remain outside this review.
