# X3 Sigma buster response

The inherited receiver and the CPU differ in **7 of 8** controlled
contacts. The managed receivers were constructed solely for this test.
Neither X3 content module registers a Sigma actor for these IDs in the
measured build, and the engine fallback returns no actor.

| Receiver | Weapon ID | SNES HP removed | XSharp base policy |
|---|---|---:|---:|
| Cap | `$00` | 1 | 1 |
| Cap | `$01` | 1 | 2 |
| Cap | `$03` | 2 | 3 |
| Cap | `$06` | 1 | 2 |
| Kaiser | `$00` | Reflected | 1 |
| Kaiser | `$01` | 1 | 2 |
| Kaiser | `$03` | 2 | 3 |
| Kaiser | `$06` | Reflected | 2 |

## Two independent checks

1. **Admission.** The .NET fixture registers the X3 enemies and bosses
   modules on an engine with a synthetic X3 stage 13 package and enemies
   enabled. The registry includes controls `$18` and `$46`. It has no entry
   for `$5E` or `$5F`. For subtype zero at (1984, 2576), `TryCreate` returns
   false and `AddObjectEvent` returns null in both cases. Only `$5E` occurs as
   placement 30. The `$5F` query checks a hypothetical direct entry. In the
   ROM the first form hands off to Kaiser. A new registration deliberately
   stops the fixture so the bound controller can be reviewed separately.
2. **Receiver.** Fresh `CapSigma` and `KaiserSigma` instances use
   `Boss.OnTakeDamage`. Pass an unspawned `NativeX3Buster` of each ID
   and initial damage 17 as a sentinel. Record the return value and the
   integral damage passed back by reference. The method runs with shots
   accepted and the receiver vulnerable. No player equipment selection,
   projectile flight, life-bar update or stage combat is simulated here.

## Native controls

The [damage-row study](../native-code/x3/x3-shared-05953b.md) supplies
each of the four weapon IDs in the same overlapping box. Cap omits
the opening shield allocation at `$05:94A4`. The primary
actor pass starts at 32 HP, uses rows `$1F` and `$20`, and stops the
comparison before the linked slots. A reflection requires `$04:CFEC`
and projectile mode 4. A numerical hit requires `$04:CF44` and mode 8.

A separate room test, `test_no_arms_release_straddles_the_charge_threshold`,
checks the exposed body with real projectiles. This setup deliberately
skips the `$2C/00` shield and cannot predict a guarded opening. The first pellet scores
one point at visit 19. Release Shot on 81 or 82 to produce ID 1 or 3
and remove one or two more points at visit 103 or 98, respectively.
The equal-box matrix makes no travel or feasibility claim for ID 6 or
for Kaiser. These are receiver policy differences, with no measured
managed Sigma battle.

Both CSV files have no header. Each line gives case, zero-based trial,
actor, weapon, accepted (0 or 1) and HP units. Trial numbers identify
independent contacts. The original managed sample used .NET 9 and the
research test fixture linked to existing test and engine assemblies.
