# X3 Drill Waying after a lethal hit

The ROM holds all three projectile slots while the base blinks. XSharp
frees the bit during the first two visits after the lethal hit. This allows
another projectile to occupy that slot for **95 or 96 visits** when the
original would still reserve it.

Values separated by a slash give SNES first, then XSharp. The reference
visit k0 is the lethal hit. The first encounter with column zero is k−1.

| First part visited | Delay | Bit Y at k0, px | Bit freed at k | Visits with different capacity | First difference k |
|---|---:|---:|---:|---:|---:|
| Hub | 0 | 0 / -2 | 97 / 1 | 96 | 0 |
| Hub | 1 | -2 / -2 | 97 / 1 | 96 | 1 |
| Bit | 0 | 0 / 0 | 97 / 2 | 95 | 2 |
| Bit | 1 | -2 / -2 | 97 / 2 | 95 | 2 |

**383 of 400** paired visits differ. Both receivers go from 15 to
12 HP at k−1 and to zero at k0. Both free the base at k96, hub at k97 and
shaft at k98. In the hub-first case without a delay, XSharp moves the
bit two pixels upward at k0. The ROM already sees a disabled hub and
suppresses that step. The other three order and timing combinations
agree on position while both records are held.

## Release order

The [bit controller](../native-code/x3/x3-shared-08c461.md) checks the
hub before spin movement and again at `$08:C44C`. When the hub is
disabled, `$08:C461` overwrites the bit's provisional role four with
zero. On every later visit it follows the same wait as the hub. The
terminal signal from the base survives removal on k96. On k97 the
projectile pass consumes the signal and releases two slots. The shaft
changes mode and waits one more visit. Healthy vibration expiry uses
role four and releases the bit on the following visit.

In the measured XSharp controller, `DrillWaying.AdvanceBit` runs the
spin before returning the inverse of `head.Disabled`.
`DrillWayingPart.Retire` then sets a flag for the next part visit.
The lower bit sees the disabled hub one pass later than a higher bit,
which explains the difference between k1 and k2.

## Matched conditions

- **CPU.** `test_x3_drill_shaft.release_rows` supplies stage 7 marker
  10 at (1520, 2224), an original static foreground, a centered camera
  and no active player. The hub starts at Y=2219. Run the ordinary
  projectile and enemy sweeps from t0. For bit-first, reserve the first
  slot at setup and release it before the two linked allocations.
  This delays bit initialization by one sweep. Supply overlapping weapon
  records at `$10D8` and `$1118` on t3 or t4. The lower slot wins and
  becomes ineligible for the next scan. The higher slot kills on t4 or t5.
- **XSharp.** The .NET 9 fixture reuses `CommonEnemyIntegrationTests`
  and `StepDrillWaying` in the original priority order. Keep a stationary
  player away from the hub at (100, 95). Enable the eight-slot projectile
  pool and optionally reserve one slot through hub allocation. Give
  occupied slots the same fractional residues on the CPU side. Use two
  `ArmNotorProbe` weapons at the hub, with native indices 0 and 2. Remove
  the first after its one verified hit. The second lands on the following
  visit. The recorded run used the historical engine and test assemblies.

These are isolated, pre-positioned weapons in separate runtime fixtures.
No flight, live stage input, item drops, pixel output or admission of a
new projectile is inferred. The companion
[shaft study](../native-code/x3/x3-shared-08c582.md) covers the 13 static
placements and an artificial ceiling-free control independently.

Both CSV files omit the header. Each row has a case name followed by
`t, earlier, lag, hp, bitY, bodyHeld, hubHeld, bitHeld, shaftHeld, free`. The earlier flag is one when the bit runs first.
Delay shifts both hits one visit. Y is the integer displacement from the
initial hub height, positive downward. A released bit uses zero padding
and its position is excluded from the comparison. The free count covers
the eight projectile slots, excluding the enemy base.
