# Damage during the X3 Kangaroo drill release

Compare the [event summary](comparison.json) and [managed visits](managed.csv). All visit numbers count from the first native fixed-slot update. A dash means no drill request or head was observed before returning to idle.

| Contact after visit | Native request | Managed head | Native recovery | Managed recovery | Native idle | Managed idle |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| None | 75 | 75 | 115 | 115 | 132 | 132 |
| 69 | 75 | 80 | 120 | 120 | 137 | 137 |
| 70 | – | 80 | 120 | 120 | 137 | 137 |
| 71 | – | 80 | 120 | 120 | 137 | 137 |
| 72 | – | 80 | 120 | 120 | 137 | 137 |
| 73 | – | 80 | 120 | 120 | 137 | 137 |
| 74 | – | 80 | 120 | 120 | 137 | 137 |
| 75 | 75 | 75 | 120 | 120 | 137 | 137 |

## Native boundary

Use the stage 07 foreground and camera (4096,1280). The mounted Kangaroo begins at (4224,1440) facing right with 32 HP. Hold fire through visit 66 and release. Run `$00:D96E` through the fixed-slot and weapon passes up to `$00:D9D5`. After the specified visit, supply a one-point attacker at (4219,1440) to `$04:CB31`. The original overlap and damage calls reach `$04:CC5C` and `$04:CE8F`. This is an inserted contact. No naturally occurring attacker at that location has been proved.

The [release handler](../native-code/x3/x3-shared-039f1d.md) can suppress the request while still advancing the pose script. The contact after 74 holds the counter at 41 on visit 75 while the marker advances. The next opportunity never arrives on that release. The controls at 69 and 75 bracket the five missed requests.

## Managed boundary

The .NET fixture uses the original `ChimeraRideArmor.OnThink`, `OnTakeDamagePost` and `X3KangarooDrill.TryLaunch` in the device-free `LadderGapPhysicsTests` setup. Start at local (128,159) in DrillRelease with age zero after entering Drilling. Visit 68 is its first update. A one-point damage case assigns 31 HP and invokes the actual post-damage method with a left-side attacker. It bypasses contact detection, physics and camera scroll. The fixture uses a constant synthetic pose and no original textures. It counts creation of the drill head with slots available. It does not update the head or simulate its collision.

The CSV gives contact visit (0 for none), visit, internal age, signed recoil, cooldown, head count, punch flag and phase (0 release, 1 recovery, 2 idle). Age advances in `UpdateVehicle`. The recoil branch runs `UpdateRecoil` instead. `UpdateDrill` tests age 8 to start the projectile. The native marker and this age are separate clocks. Keep recovery and idle transitions as controls when changing the launch test.

## Verification

Run `python -B tools/parity/native_kangaroo_release.py` with the pinned X3 image. Use `--compare-managed` to run all eight cases and the existing head, shaft and slot controls in a clean temporary .NET 9 test project. Use `--compare-managed --write` to publish a reviewed update. No game scene, art extraction or audio playback is required.
