# X1 cutter and sled timing

These [measurements](observations.json) use controller visits. Initialization is visit 0. The native probes enter the original projectile dispatcher with a controlled player and scene. The managed comparison compiles the existing C# controllers with .NET 9. Position and velocity are in signed screen subpixels, 256 per pixel and positive Y down. Tables use decimal values.

## Ordinary Boomerang Cutter

Start at (128,112) facing left or right. The player stays at that position until visit 17, then moves 76 pixels in the firing direction. There is no cargo or hit. The native capture records the first call to `$82:84C0` and the first nonzero refund byte at `$1F94`. The [history study](../native-code/x1/x1-shared-83a2c6.md) relates this boundary to the [ordinary return](../native-code/x1/x1-boomerang-cutter.md).

| Facing | Native check | Native refund | First eligible after Step | Different motion visits through 17 |
| --- | ---: | ---: | ---: | ---: |
| Left | 18 | 18 | 17 | 0 |
| Right | 18 | 18 | 17 | 0 |

The fixture evaluates `Returning` after `Step` and calls `X2BusterControl.Intersects` with a radius-seven weapon box and the 12 × 28 player box centered one pixel above its origin. This follows the order in `X1BoomerangCutterWeapon.OnThink`. Eligibility is a measured predicate, not a live session refund. The retired native slot is excluded from the motion comparison. Verify the no-cargo and no-hit conditions when moving the return check.

## Charged Boomerang Cutter

Use [offset zero](../native-code/x1/x1-shared-83a232.md), both directions and an available child slot. Run the weapon pass before the [child](../native-code/x1/x1-shared-8782cc.md). The child reads the old image parity to choose a history position before advancing its marker. The measured property `TrailPosition` is read after `Step`, alongside `TrailImage`. The effect calls these through the owner in `X1BoomerangCutterTrail.Sync`. The first child visit initializes the slot, so only visits 1 through 39 compare positions.

| Facing | Blade or marker differences out of 40 | Trail position differences out of 39 | First different visit |
| --- | ---: | ---: | ---: |
| Left | 0 | 38 | 2 |
| Right | 0 | 38 | 2 |

| Facing | Visit | Native trail marker | Native X | Native Y | Managed X | Managed Y |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Left | 2 | 10 | 30720 | 28672 | 32768 | 28672 |
| Left | 3 | 11 | 32768 | 28672 | 28672 | 28672 |
| Right | 2 | 10 | 34816 | 28672 | 32768 | 28672 |
| Right | 3 | 11 | 32768 | 28672 | 36864 | 28672 |

## Shotgun Ice

Start the [sled](../native-code/x1/x1-shared-83a3c4.md) at (128,80) with no rider, a flat solid row at Y=96 and camera (0,0). The C# terrain callback clamps a candidate center at or below Y=86 to that height and returns floor bit 4. The native movement phase begins on visit 87. The first horizontal step is visit 88. Compare the displacement and stored velocity separately. The native acceleration can be armed again after landing.

| Facing | Visit | Native ΔX | Managed ΔX | Native stored VX | Managed stored VX | Native X | Managed X |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Left | 150 | -1008 | -1008 | -1008 | -1008 | 512 | 512 |
| Left | 151 | -1024 | -1024 | -1024 | -1024 | -512 | -512 |
| Left | 152 | -1040 | -1040 | -1024 | -1024 | -1552 | -1552 |
| Left | 153 | -1024 | -1040 | -1024 | -1024 | -2576 | -2592 |
| Right | 150 | 1008 | 1008 | 1008 | 1008 | 65024 | 65024 |
| Right | 151 | 1024 | 1024 | 1024 | 1024 | 66048 | 66048 |
| Right | 152 | 1024 | 1040 | 1024 | 1024 | 67072 | 67088 |
| Right | 153 | 1024 | 1040 | 1024 | 1024 | 68096 | 68128 |

## Verification

Run `python -B tools/parity/native_weapon_timing.py` with the X1 USA v1.0 revision to recompute the native traces and compare against the versioned managed samples. Use `--compare-managed` to rebuild the source controllers and flag changed measurements. Use `--compare-managed --write` to record a reviewed update. The report covers the same 426 samples per side of the comparison. It does not measure entity ordering outside these calls, carried items, player correction on the sled or rendering.
