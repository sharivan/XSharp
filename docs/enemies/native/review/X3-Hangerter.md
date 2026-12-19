# X3 Hangerter body

Static review of the supplied USA revision B226F7EC59283B05C1E276E2F433893F45027CAC, packet `x3/4c-hangerter`.

- $05:C5C9 dispatches to $05:C5DC. The ordinary placement checks Chimera ownership ($1FD7 bit 0), then requests a suspended Ride Armor at the same X and Y + 32. The linked placement bypasses both actions. $03:BD51 supplies that variant and its reference.
- $02:E15C reads the sprite record at $06:E405. The body starts with 5 HP, contact damage 1 and animation set $46. $06:CC8C gives center (0,3) and radii (24,9).
- $05:C649 leaves the body anchored and has no attack or projectile allocation. Selector zero at $3F:E006 cycles through frames 0, 4, 1, 5, 2, 6, 3, 7 for two updates each via $04:B967 and $04:B94A. The implementation selects indexed frames from the supplied sheet.
- $05:C671 restores the linked form's original health only on a lethal hit while the link is live. Otherwise the following dispatch at $05:C69A requests cargo release, four debris pieces and an explosion. The body publishes the release before the engine break event and uses the shared explosion without a random item drop.

## Boundaries

The X3 Ride Armor slot, linked scene spawner and its commands, weapon-specific damage, debris, native slot order, exact retirement bounds and contextual graphics loads remain outside this body. The ordinary placement exposes `ChimeraOrigin` and both variants signal `ReleaseRequested` through the break path. No Ride Armor actor is created and no inventory reward is granted here. A linked scene must supply `LinkedActor` when present. The engine still handles ordinary offscreen removal.

`X3HangerterReviewTests.cs` covers the former idle pose, two complete loops, stationary velocity, contact geometry, ownership and placement boundaries, nonlethal damage, a live then lost link, and the deferred release and explosion. These are targeted controller regressions. No scene parity is established.
