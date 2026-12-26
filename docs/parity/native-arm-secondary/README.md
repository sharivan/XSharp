# X3 airborne second shot

Each case starts with one second stock and a fresh jump on local t1.
Compare the first slot visit in the ROM with the reservation and
completed spawn of the managed projectile. Each coordinate pair is in
world pixels.

| Space | Shot edge | Native launch | .NET reservation | .NET launch |
|---|---:|---|---|---|
| tunnel | 5 | t13 (2904, 1430) | (2904, 1428) | t12 (2904, 1428) |
| open | 13 | t21 (3178, 1382) | (3178, 1382) | t20 (3178, 1382) |

## First differences

Player positions and velocities use 256 units per pixel, positive Y
downward. Mode is the arm action in decimal, or zero outside it. Compare
script and remaining time only while both arm actions are active.
The emission pulse lasts one visit. A one-visit difference therefore
affects two rows.

| Space | Field | Visits compared | Different | First difference (CPU, .NET) |
|---|---|---:|---:|---|
| tunnel | x | 46 | 0 | none |
| tunnel | y | 46 | 41 | t6 (365108, 365255) |
| tunnel | vy | 46 | 30 | t5 (-1171, 0) |
| tunnel | first | 46 | 0 | none |
| tunnel | second | 46 | 1 | t12 (1, 0) |
| tunnel | mode | 46 | 4 | t16 (80, 76) |
| tunnel | script | 28 | 8 | t6 (52660, 52663) |
| tunnel | remaining | 28 | 25 | t5 (2, 1) |
| tunnel | emitted | 46 | 2 | t12 (0, 1) |
| open | x | 46 | 0 | none |
| open | y | 46 | 31 | t13 (357615, 357020) |
| open | vy | 46 | 31 | t13 (-659, -595) |
| open | first | 46 | 0 | none |
| open | second | 46 | 1 | t20 (1, 0) |
| open | mode | 46 | 1 | t34 (80, 0) |
| open | script | 21 | 6 | t14 (52660, 52663) |
| open | remaining | 21 | 19 | t13 (2, 1) |
| open | emitted | 46 | 2 | t20 (0, 1) |

## Reproduction

- [Native control](../native-code/x3/x3-shared-049b0b.md). Run X3 stage
  $01 checkpoint 1 through READY. Give X the arm upgrade, hold Shot
  for 141 visits, then release on the floor and let the first shot
  leave one stock. The tunnel case jumps from X=2880. The other
  walks right for 190 visits and waits ten before jumping at X=3154.25.
  Local t1 is visit 221 or 421 from the first gameplay pass. Hold Jump
  through t46. Press Shot for t5 or t13 only.
- The historical .NET 9 measurement used matching prebuilt test
  assemblies with blank resources. Start the equipped player in
  LadderGapPhysicsTests on solid floor Y=320, with a solid overhead
  row Y=256..271 in the tunnel. Place the player at (128,303) or
  (128.25,303). Supply 141 Shot inputs followed by 40 neutral visits.
  This prepares both contacts independently of stage traversal.
  Repeat the jump and shot inputs with Tick, which runs OnThink,
  OnPostRender and DoPhysics. Translate the coordinates by (2752,1136)
  or (3026,1136) for comparison.
- On the first stored shot capture the reservation, then invoke
  CreateResources, NotifySpawn and PostSpawn. The managed rows after
  spawn retain the entity without stepping its flight. Compare only
  the launch positions. No capacity edits, wall kicks, earlier shots'
  trajectories, screen output or whole-stage parity are inferred.
- Inspect PlayerBusterCharge.UpdateNativeBusterInput where BeginNativeArmShot
  can be followed by AdvanceNativeArmFiring on the same visit.
  Compare SnesArmFiringControl.Begin and its deferred entry condition
  with $04:99FF..9A29, which selects the pose and returns. The native
  continuation $04:9B19 advances motion only on a later visit.
  Check this separately from the switch from ground to air via a
  pending selector, and from [X2 wall cases](../native-arm-shaft/README.md).

Use `python -B tools/parity/native_arm_secondary.py` with `XSHARP_TEST_ROM_X3`
to replay the recorded comparison. Use `--compare-managed` to measure
the engine and add `--write` to replace the recording. The managed CSV
has no header. Its columns are `case t x y vy first second mode script remaining emitted weapon shotX shotY playerState pendingSelector committed reservedX reservedY`.
