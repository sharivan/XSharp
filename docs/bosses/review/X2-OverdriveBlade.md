# Overdrive Ostrich blades

## Dispatch and slot ownership

The supplied US X2 image has SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`. The two body helpers at `$08:F55A` and `$08:F594` allocate from the eight-slot projectile pool via `$00:DB1C`. Both write ID `$17`. The dispatcher at `$00:D1AA` uses `$00:FA37 + 2 * $17`, reaching `$00:FB0B` and then `$08:FB06`.

Each allocated blade has its own `OverdriveBladeControl`. Pass the original `OverdriveOstrichControl.Output` to `Initialize`. The body already includes the signed launch offset. Index zero selects the only attempt for `SingleBlade`. For `FiveBlades` the host attempts indices 0 through 4 in order, advancing even after a failed allocation. These map to subtypes `02, 12, 22, 32, 42` in hexadecimal. Use the unmodified attempt index for each successful slot.

Call `Advance(playerX, playerY, cameraLeft, cameraTop, touch)` once per admitted projectile update. Initialization itself consumes no update. `Origin` is the slot center and `Velocity` projects the stored rate with positive Y downward. Impact retains its last rate but stops integrating. Retire the slot when `Active` is false. `Visible` tracks the camera latch. Position, steering, animation counters, orientation and latch state are serializable. Supply the optional contact function again after loading.

## Flight and markers

| Source | Reviewed behavior |
| --- | --- |
| `$08:FB12..FB94`, `$08:C673/C690` | The single advances its startup script immediately. Updates 1 through 7 show images 6, 6, 7, 7, 7, 8 and 0. First movement is on update 8. |
| `$08:FB95..FC2E` | Sample integer Y before motion. Reaching player height arms a two-unit turn toward level flight. A zero low angle byte arms the strict horizontal distance check below 32 pixels. Once inside, the next turn compares the entire angle word. Left reaches `$0120`. Right passes `$FFE0`, which differs from `$01E0`. Only projection folds to nine bits. |
| `$08:FD0D..FD4B`, `$00:D9AF` | Cx4 command `$10` uses the current magnitude and heading. The native code negates its second component before subtracting the upward velocity. The CPU projects `$0280` first. At `$08:FD3F`, `CMP #$0300` after the word increment sets N for `$0281`, so `BPL` falls through to `$0500` on that first update. The next update projects `$0500` and stores `$0501`. The managed controller checks the sign of the wrapped subtraction after projection. Both directions and the neutral checkpoint trace are covered. The [CPU regression](../../../tools/parity/test_x2_ostrich_blades.py) follows the stage-seven CP3 single from admission through retirement (37 projectile visits, 30 projections). Its measured range ends at `$051D` after the last projection. Higher values in the boundary test are prepared inputs. |
| `$08:FC2F..FCD4`, `$06:E0C2` | The volley admission selects script 2 without advancing. Rise 6.5 pixels per movement update. At or above camera top minus 64, retain the Y overshoot, flip vertically and place the integer X at the current player X plus −112, −60, −8, +44 or +96. Facing never reverses the order. Keep the animation clock and the fraction. |
| `$08:FCD5..FD0C` | Fall 6.5 pixels per movement update. A positive contact takes precedence over repositioning or retirement. It selects impact script 3 and advances immediately. Retire on the next update that starts with its terminal flag. A missed descending blade retires at camera top plus 240 or lower on screen. |
| `$2F:CE1E` | Group `$4B` scripts 0–3 use image ranges 0–5, 6–8, 9–14 and 15–20, with durations 2, 3, 4 and 2. `Frame` is the image index. `Right` and `FlipY` report orientation independently of the image. |

The projection uses the folded sine and signed shifts already exercised by `XSharp.Enemies.X2/Enemies/X2Cx4Geometry.cs`. That helper is internal to a separate optional module. The small component calculation here keeps the boss assembly independent. The tests compare the two projections with the projectile's vertical sign change.

## Contact and retirement

`$08:D752` gates on the previous camera latch, then checks an eligible player or vehicle. The callback receives the collision center in whole pixels, half extents and base damage 2. `$06:E0B8` gives the single blade center (X,Y+1) and extents (14,6). `$06:E0BD` gives the volley center (X,Y) and extents (6,6). `$08:D865` accepts equality at the summed extents. Return true for a positive contact result. The host owns overlap, immunity, armor adjustment, knockback and HP debit. The single ignores the return value and continues flying. Neither routine probes terrain.

`$00:D859` refreshes the latch after the update for camera-relative X in [−32,288) and Y in [−16,240). The single checks the larger retirement rectangle in `$00:D813` after the contact opportunity, keeping X in [−64,320) and Y in [−64,288). Invisible blades can still be active.

## Verification boundary

`X2OverdriveBladeControlTests` checks both facings, the two turn comparisons, acceleration, first motion, camera bounds, five placement columns, contact ordering, terminal markers and a named snapshot round trip. Set `XSHARP_TEST_ROM_X2` for the optional dispatch and SHA-256 range checks. The review uses local static material. The blade tests run independently of the packaged encounter checks. Slot scheduling, residual native slot bytes, integrated damage, graphics and scene-level timing remain outside the isolated model.
