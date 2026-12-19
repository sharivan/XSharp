# X3 Helit (event 0D)

The supplied X3 USA image matches the SHA-1 in `x3/0d-helit` and the existing Helit animation sidecar. This is a static controller review.

* `$07:A90A..A9C2` initializes selector 6 and the 64-tick counter. Placement bit 7 selects horizontal approach. `$02:E13F` faces right on an integer X tie. The contact and temporary terrain boxes come from `$06:BD47` and `$06:BD51`.
* `$07:A9C3..AA1B` and `$07:AB2F..AB55` sample integer Y after movement. Body Y plus 12 minus player Y must equal -1 or 0. Re-entering the same check after the first reload can fire again on the next row.
* `$07:AA1C..AA86` switches from descent to horizontal movement when the counter reaches zero. `$02:DA99` admits integer player X minus body X in [-96,96). The second shot follows 32 held updates after the first reload.
* `$07:AA87..AB01` holds for two updates before selector 0, waits for its end flag, restores selector 6, then resumes the approach or starts a 40-update preflight delay. `$07:AB65..ABC4` caps velocities after integrating via `$02:D736/$02:D753`.
* `$07:ABEC..AC33` transfers integer coordinates, facing, approach and a separate height choice to projectile 08. The second horizontal shot turns 24 pixels earlier. See `docs/enemies/native/projectile-source.json`, HelitMissile, and `$04:EF9E..EFEF` for the post-descent integer comparison and lateral speeds.

`X3HelitReviewTests.cs` covers both sides of the height and distance windows, the first motion change, held position and animation frames, both real missile launches, the second turn height, escape and stored versus applied velocity. Existing missile tests cover facing, lifetime and both speeds independently.

The engine supplies world sweeps, damage, cleanup, sounds and entity allocation. Terrain snapping, slot limits, the rotor and muzzle helpers, destruction fragments, weapon-specific reactions and whole-scene parity remain unverified. No animation assets were changed.
