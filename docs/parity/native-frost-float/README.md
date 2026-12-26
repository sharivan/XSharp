# X3 wet Frost Shield against Earth Commander

Hit acceptance differs in 4 of six controlled encounters.
Remaining body HP differs in 4. The two gates differ in 6.
Phase, integer centers and both rectangles agree in 6.

| Visit | Phase | Initial offset | Scan separation | Eligible CPU/.NET | Hit CPU/.NET | HP CPU/.NET | .NET damage before | .NET routine after |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 47 | 8 | 12 | 10 | 0/1 | 0/1 | 5/0 | 5 | 6 |
| 47 | 8 | 34 | 32 | 0/1 | 0/1 | 5/0 | 5 | 6 |
| 47 | 8 | 35 | 33 | 0/1 | 0/0 | 5/5 | 5 | 2 |
| 126 | 10 | 12 | 10 | 0/1 | 0/1 | 5/0 | 5 | 6 |
| 126 | 10 | 34 | 32 | 0/1 | 0/1 | 5/0 | 5 | 6 |
| 126 | 10 | 35 | 33 | 0/1 | 0/0 | 5/5 | 5 | 2 |

## Scope

- [Native wet form](../native-code/x3/x3-shared-01bbb5.md).
  Run the player, weapon and enemy passes on stage $04 terrain in the
  shaft. Supply a charge with X at (2681,966) and freeze the camera
  at (2560,896). Insert ID $06 after visit 44 or 123 and observe its
  third visit. The body starts below the shield and moves up two
  integer pixels. The shield's integer center is unchanged on the
  contact visit. The test leaves the weapon inhibitor alone.
- The CPU eligibility column records passage to $04:CB95 after the
  weapon's +$30 test. Hit records entry at $04:CEDC. Separate CPU
  controls in test_x3_frost_water clear that byte after the first
  body visit. Under this intervention a separation of 32 still hits.
  At 33 the target stays at five HP. These controls do not contribute
  to the table.
- On .NET host a charged Frost Shield using the existing integration
  fixture. Give the entity a fresh controller with fixed player pose
  164 facing left at (2681,1058), the last attached pose in the
  native run. Supply surface 960, an unobstructed path and the same
  clock indices. This isolates contact after formation. Run through
  the visit before the scan and call the entity's Sync.
- Spawn a real Earth Commander at the predicted contact position
  without ticking its motion. Read eligibility from positive weapon
  damage, read Hit from CanHit and invoke OnTouching exactly once.
  The table records the body's remaining HP and the weapon's
  controller routine after the call. Historical .NET 9 measurements
  used matching prebuilt assemblies in a reduced test project with
  empty test resources and a mock channel.
- This experiment does not assert natural enemy placement in the
  shaft, a full engine update order, or parity for dry projectile
  interception. See the independent [rotor test](../native-frost-rotor/README.md).

Run `python -B tools/parity/native_frost_float.py` with `XSHARP_TEST_ROM_X3`
to verify the historical recording. Add `--compare-managed` for a new
comparison and `--write` with that option to replace the recording.
The managed CSV has no header. Its columns are `case visit delta phase iceX iceY bodyX bodyY inhibited eligible hit bodyHp routine damage iceL iceT iceR iceB bodyL bodyT bodyR bodyB`.
