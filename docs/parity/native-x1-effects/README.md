# X1 recoil, small-slot pulse and Spark Mandrill thaw

## Player recoil

The native fixture starts at (128, 100) with action `$0E/00`, D=`$0BA8`, DBR=`$86`, byte registers, no contacts, a fixed camera and an empty small-effect pool. One visit runs the player dispatch at `$81:829C`, including `$81:8651`, then the ordinary pass at `$80:D35B`. Right sets bit six of player +$69. Body sets bit two of $1F99. See [the action listing](../native-code/x1/x1-shared-818651.md).

The .NET fixture uses `x1-strict`, a player in free fall at rest and the same origin and facing. It equips Body where indicated and calls `player.Hurt(player, 8)` before the first neutral `Tick`. HP goes from 16 to 8 or 12. Self-contact fixes direction. `UpdatePlayerPhysicsBeforeActors` is true. This path preserves the first stationary visit through `pendingFrozenRecoil`. Each tick runs input, OnThink and DoPhysics on an empty map. Positions and velocities use subpixels, positive right and down. Each trace ends at the first post-recoil sample. The elapsed column counts active visits and resets on exit. For immunity the native column tests the new +$6B timer. The managed column tests IsDamageImmune.

| Body | Facing | Exit visit ROM / .NET | First differing visit | Different shared visits | First vertical speed ROM / .NET | End position ROM / .NET |
|---|---|---|---|---|---|---|
| off | left | 31 / 31 | none | 0 / 31 | -512 / -512 | (36770, 38592) / (36770, 38592) |
| off | right | 31 / 31 | none | 0 / 31 | -512 / -512 | (28766, 38592) / (28766, 38592) |
| on | left | 30 / 30 | none | 0 / 30 | -256 / -256 | (36632, 44352) / (36632, 44352) |
| on | right | 30 / 30 | none | 0 / 30 | -256 / -256 | (28904, 44352) / (28904, 44352) |

The ROM shifts the upward word at `$81:868D` and selects script $4D with Body or $44 without. The previous script marker gates the exit. In the Body case the final moving visit reaches 1472 downward. The next visit caps it at 1408 before reading the marker and exits without moving. The original managed trace applied the unarmored impulse and held recoil for an extra visit. `DoHurtAnimationCore` now selects the impulse and duration, and `Player.OnThink` applies the last speed limit before recovery. See [wall contact and armor tests](../player-recoil-contact.md) for contacts. This trace starts after damage selection and does not cover equipment acquisition, animation drawing or normal hit timing.

## Pulse at the player marker

The neutral action calls `$81:9C66` on visits `[5]`. The managed predicate `X1HurtPulse.Triggered` accepts `[5]` in visits 1–31. Comparing all shared X1HurtPulseFrame ages gives 0 different rows out of 17.

For the frame checks, a fresh effect follows the player with stable state $0E while the restricted pass still dispatches the high-bit slot. For every age a second trial writes $2E just before the next visit. The two continuation columns record whether the native slot remains active and whether the managed predicate permits that step. Birth is age zero. The terminal marker appears at age 16 and the slot clears at age 17. A live pool allocation, the overlay render and the stationary subtype $01 are outside this managed comparison. The separate [native note](../native-code/x1/x1-pool-f3cf-0b.md) covers both variants.

## Spark Mandrill thaw

The native burst enters `$88:A2E7` with D=$0E68 and a fixed pool capacity. Each accepted child at `$88:E939` consumes two calls to `$84:9086` and moves immediately. Starting with zero fractional bytes, the probe subtracts this first movement to recover integer offsets. Horizontal speeds are positive right and upward speeds positive up, before gravity of 48 subpixels. The managed side calls `RNG.NextAccumulatorValue` twice per ordinal and passes both results to `MandrillShot.Fragment`. Both sides visit ordinals 15 downwards.

One seed per masked pair covers all 16 × 16 displacements with a single free slot. Three full bursts then test ordinal-dependent signs and offsets. These samples give equal weight to the mask pairs without estimating their in-game frequencies.

| Case | Launches | Different rows | Offset X | Offset Y | Speed X | Upward speed | Selector |
|---|---|---|---|---|---|---|---|
| One slot | 256 | 192 | 0 | 0 | 128 | 128 | 0 |
| Full, seed `$000D` | 16 | 4 | 4 | 0 | 0 | 0 | 0 |
| Full, seed `$066F` | 16 | 16 | 4 | 0 | 12 | 10 | 0 |
| Full, seed `$0D37` | 16 | 12 | 4 | 0 | 8 | 9 | 0 |
| All | 304 | 224 | 12 | 0 | 148 | 147 | 0 |

Final RNG seeds differ in 0 of 259 trials. The probe reaches the high half of both velocity ranges. With seed `$066F` and ordinal 15, native (vx, up) is (64, -17), managed (64, 2031). The second mask is $3C. The word at `$86:DC58` belongs to the adjacent Launch Octopus offsets and sends the native child down by 65 subpixels after gravity. The X offsets for ordinals 4–7 come from `$86:DBE0`. See [the indexed reads](../native-code/x1/x1-pool-f3cf-06.md). Camera culling, graphics and the relative scheduling of random draws by other actors require separate checks.

## Reproduce

Use the pinned X1 image and the parity Python environment. The default check recomputes the native traces and verifies the fixture and source hashes against the recorded observations. Use .NET 9 to rebuild the managed observations from tracked sources in a temporary directory.

```sh
python -B tools/parity/native_x1_effect_comparison.py
python -B tools/parity/native_x1_effect_comparison.py --compare-managed --write
```

[comparison.json](comparison.json) records both sets of samples. Keys `recoil-A-R` use A=1 for Body and R=1 for right. Array columns are listed in `schemas`. The machine-readable first-difference field is zero-based. The table above reports one-based visits.
