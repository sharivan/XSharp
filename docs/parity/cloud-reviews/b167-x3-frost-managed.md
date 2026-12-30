# P02 and B167 • Charged Frost Shield in b278f85d

The earlier [rotor control](../native-x3-frost-rotor/README.md)
describes `999a448e`. In the private `b278f85d` build, the
incoming rotor hit and its late interception **already agree**
with the recording on the measured pass. The long mode-$06
difference is also gone. The arc choice on the following visit
and the detached child's receiver column still differ.

## What changed on the recorded route

The [revision check](../../../tools/parity/test_x3_b167_frost_managed.py)
reuses the input-driven Catfish projection from t13 to t5515.
It uses the charged parent after the enemy walk and visits
new children in the current pass. This matches the weapon's
`DelaysWeaponPassUntilAfterItems` and `InitializeInCurrentUpdate`
settings. The comparison rejects any extra incoming `Hit` or
substitute late response from the older test controls.

* The native parent is active at $10D8 on 1,679 visits. Its
  routine now agrees on all of them, including $06 with
  action $04 on t2837–3165 and t3935–4116. These 511 visits
  previously reported $02 in the host. The charged weapon's
  `OnHit` now passes lethality into `Contact` and only drops
  damage when the controller disables contact.
* At t2972 the attached shield already intersects the rotor
  at $1318 when the rotor receives weapons, before its owner
  at $0D98 runs. `CanHit` now accepts the active X3 projectile
  with native ID 3. The host's base damage is 5, the receiver
  row 3 cell is 15 and the rotor loses its 12 HP on its own
  visit. The two arcs are already reserved by the end of
  that visit.
* The rotor exposes `ShieldResponse` 3 despite zero player
  contact damage. By the end of t2972 the rotor has left the
  projected pool. The next visit's owner takes 15 against
  5 remaining HP. The RNG word is $6267 at t2973 and the
  health drop at $1518 on t3019 is large. The first reserve
  reaches 13 at t3041. RNG, health item rows and that reserve
  match the movie on every visit from t2971 to t3045.

These checks concern the measured damage, release and subsequent
drop. Other internal fields of the owner still differ. For
example, its projected angle is 16 on t2972 while the native
+$36 is zero.

## The opposite arc and two later slot reuses

At t2973 the host removes $1418 first and the CPU removes $1458.
The CPU then frees $1418 on t2974. The host still has $1458.
Keep the old flight-only counterfactual, reversing the two
rotating arcs' facing only during the late weapon call and
only before retirement. It restores the t2973 and t2974 slot
choices. The same trial also restores two subsequent reservations.
The coordinates below are in 1/256 pixels relative to (1280,896).

| Slot | Visits | Host | CPU and flight-only trial |
| --- | --- | --- | --- |
| $1418 | 3027–3028 | 164665, 68685 | 164691, 68708 |
| $1458 | 3981–3982 | 208979, 51556 | 208953, 51533 |

The second reservation is beyond the previous t3277 test
boundary. All other actor records are identical between these
two host trials. Every emitted non-actor category also agrees
between the two, including player, weapons, RNG and items.
The restored records match the CPU at each affected address.
This isolates the geometry in the interception pass without
establishing a global facing rule.

## Remaining differences

* The detached child is still four pixels to the right at
  t3166–3275. The host lacks the retiring Earth Commander
  at $0D58 and its arcs $1398 and $13D8 at t4466.
* All 243 sampled detached-child rows still present $16
  to receiver row 2 while occupying an ID $21 slot. The
  respective cells are 15 and 9. At t5032 the Crablaster at
  $0D58 reaches zero HP in the host and 3 HP in the recording.
  The RNG words first disagree there. They differ through
  t5515. The item records differ on t5033–5129. The
  [detached hit study](../native-x3-frost-charged/README.md)
  isolates the original column substitution.
* From t13 through t5515 the ordinary test's actor occupancy
  and initialized status differ on t2973–2974, t4466 and
  t5033–5121. That comparison does not certify all actor
  fields or the engine's complete room schedule.

## Reproduction

Use the [metadata-only enemy setup](b167-x3-fang-managed.md#scope-and-reproduction)
for `b278f85d`, including Crablaster and Earth Commander, and
set `XSHARP_TEST_X3_EARTH_B2_MANAGED` to that private directory.
The private test project omitted `X3GravityWellLightTests.cs`
because `StepGravityPlatform` was unresolved (CS0103).
The invoked engine and controller source was unchanged.
Use `XSHARP_TEST_ROM_X3`, `XSHARP_TEST_X3_CAPTURES` and
`XSHARP_TEST_X3_FROST_INITIAL_WRAM` as in the earlier rotor study.
From `tools/parity` run

```sh
python -B -m unittest -v test_x3_b167_frost_managed
```

The two trials use 5,503 visits each, including the supplied
hold schedule. The isolated host uses empty visual placeholders
and launches no audio device. It does not predict the display
interrupt or validate video composition.
