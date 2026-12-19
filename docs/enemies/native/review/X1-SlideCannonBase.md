# X1 Slide Cannon platform

Source packet `x1/3f-object-3f`, X1 USA SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1`. Static review covers the platform branch of event `3F`. The separate Slide Cannon review owns the shared controller and paired placement.

- `$82:FE74–FF13` allocates the platform before the gun. They share an external owner and have separate clocks. The platform starts 16 pixels below and 16 pixels ahead of the gun, and survives loss of the gun.
- `$87:B283–B2FC` initializes six HP and selects the platform box at `$86:D1BC`, centered with half-extents 33 and 9. The platform skips the normal shot scan via `$84:9B43` and the player damage call at `$87:B254`. It still checks solid contact via `$87:B3CA` and `$82:D7D0`.
- `$87:B2FD–B3AF` counts down before moving. The initial wait lasts 90 updates. Of the next 69 updates, 68 move one pixel each. The last selects the first of the three flash frames (7, 0, 7). Alternating 82- and 30-update waits end with a speed reversal. Facing stays fixed. Only the gun can request a shot.
- SHA-256 of the inclusive range `$87:B216–B3D6` is `54df3eda91d971dcf17fcbc4991782de86781fd80f79305e565c7645f4aec4a3`.

The adapter feeds actual displacement through solid-sprite physics for rider movement, then restores the stored speed. `X1SlideCannonBaseReviewTests` covers both directions, phase boundaries, position, velocity, frame and laser suppression. The integration test `SlideCannonBaseUsesItsOwnSolidBoxAndAppliesOnlyActualDisplacement` covers the engine actor and animation through the first return step.

The host still controls offscreen cleanup. The external owner's slot validation at `$87:B260`, exact player pushout and ride timing, and contextual tile loads remain unverified. No live comparison or whole-scene parity claim.
