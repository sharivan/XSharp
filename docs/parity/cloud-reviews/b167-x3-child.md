# B167 and P02 • Two decisions on the detached Frost Shield hit

In `b278f85d`, preserving the Crablaster's 3 HP at t5032
restores its slot and prevents the extra item. **That change
alone leaves the next charge 52 visits late in this host.**
The outgoing child still enters routine 6. Independently changing
its next routine to 8 removes four extra fragments. Both controls
together recover every game RNG word for the remaining 484
observations and both later weapon releases.

## The incoming call

The [native column experiment](../native-x3-detached-impact/README.md)
selects row 2 and column $21 at $04:CEFB. The victim is the
Crablaster in $0D58. The incoming record in $1118 has phase
$0C and timer 125. The hit point is (1933,1176), or (653,280)
after this host's translation. The 12 HP victim takes 9.
The positive remainder at $04:CF40 leads to the health write
at $04:CF44. In [the same receiver tail](../native-code/x3/x3-actor-hamma-hamma.md),
$04:CF4E stores routine 8, $04:CF51 and $04:CF54 clear
the next two state bytes and $04:CF57 increments the gate.
Zero or a negative result instead leads to $04:CF60 storing 6.

The detached object in the compiled host passes `CanHit` with
nominal `Damage` 5. `X3FrostShieldWeapon.NativeWeaponIndex`
exposes $16 for charged instances including the detached one.
`Crablaster.GetWeaponDamage` uses `X3EnemyDamage.TryReceiver02`.
The returned 15 reaches `TakeDamageEvent`. At that event the
victim is at zero and the weapon is already in routine 6. On
return from the actor `pendingDeath` is set. No second
Crablaster debit appears in these body visits through t5515.

## The outgoing call

`X3FrostShieldWeapon.OnHit` passes the lethal comparison to
`X3ChargedFrostShieldControl.Contact` before HP subtraction.
The controller distinguishes a surviving receiver only in
phase 4. A separate small compiled test calls `Contact` with
both outcomes in both phases, using an active detached instance
and a test-set attached phase.

| Incoming phase | Receiver survives | Receiver destroyed |
| --- | --- | --- |
| $04 attached | Routine 8, phase 0, damage disabled | Routine 6, phase 4, damage enabled |
| $0C detached | Routine 6, phase 12, damage disabled | Routine 6, phase 12, damage disabled |

This distinction disappears in the end-of-visit weapon state.
Routine 6 on a detached child calls `Remove(true)`. Routine
8 requests an impact and calls `Remove(false)`. Each ends the
visit in routine 10, phase 0. The short test also checks that
mode 8 consumes either incoming phase 0 or 12 with the same
impact point and no fragment request.

## Separating the outcomes in the recording

Use the [same long host](b167-x3-frost-managed.md) with
three controlled variations. No engine code or table is
changed. All four rows still report an actual debit of 15.

* **HP** adds the 15 − 9 difference to the victim's input
  HP before its t5032 dispatch. This makes the hit nonlethal
  with 18 − 15 = 3. It models the comparison and the
  remainder. It does not exercise a corrected weapon column.
* **Routine** supplies 8 on the child's controller after
  observing the actual incoming response, before the later
  weapon step. This changes just the routine. The direct
  experiment above checks why leaving phase 12 works on
  that single step.
* **Both** combines these two inputs. The ROM branch with
  the actual column supplies the independent comparison.

| Trial | HP | Pieces at 5032 | RNG at 5032 | RNG at 5515 | Wrong RNG words | Both slots free | Charge restarts | Last shield gone |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Host | 0 | 7 | $9786 | $A69B | 484 | 5109 | 5110 | 5471 |
| HP | 3 | 7 | $9786 | $0830 | 484 | 5109 | 5110 | 5471 |
| Routine | 0 | 3 | $18CD | $7B5E | 483 | 5057 | 5058 | 5467 |
| Both | 3 | 3 | $18CD | $387B | 0 | 5057 | 5058 | 5463 |
| Recording | 3 | 3 | $18CD | $387B | 0 | 5057 | 5058 | 5463 |

The host's firing pass uses the [earlier camera profile](../native-x3-frost-fragment-camera/README.md)
for this table. That accounts for one extra visit in the first
release on the lethal branch. The HP factor alone determines
the item discrepancy at t5033–5129 and the actor occupancy
discrepancy at t5033–5121. At t5059 Earth Commander takes
$0D98 if Crablaster survives and $0D58 otherwise.

## Remaining limits

The combined trial still has a firing-counter difference at
t5294–5408. The held weapon is displaced by (+12,+2) pixels
at t5295 and (−15,−3) at t5339. Other measured weapon
position, mode, phase, timer, image and remaining-tick fields
match t5032–5515. The actor comparison here covers slot, kind
and initialization. It does not claim all actor motion or pose
fields agree.

A fifth run also applies the completed X camera to fragments
from t5385. Only t5451 has a different fragment count from
the recording in these last two runs. The camera is 134 in
both profiles there. The piece in $18B8 has the same velocity
and a (+128,+224) difference in 1/256 units at both t5385
and t5450. The host reaches the left cutoff at relative
X −64. The CPU enters the check at −65, just outside.
These differences are already in the retained fractions
at allocation. The private harness advances a subset of effect
owners. The source of those retained values needs separate
verification.

## Reproduction

Use the [b278f85d private projection](b167-x3-frost-managed.md#reproduction)
with `XSHARP_TEST_X3_EARTH_B2_MANAGED`, `XSHARP_TEST_ROM_X3`,
`XSHARP_TEST_X3_CAPTURES` and `XSHARP_TEST_X3_FROST_INITIAL_WRAM`.
Its test project excluded `X3GravityWellLightTests.cs` for
the unresolved `StepGravityPlatform` identifier (CS0103).
The host uses empty visual placeholders, muted audio and the
measured interruption schedule. From `tools/parity` run

```sh
python -B -m unittest -v test_x3_frost_detached_damage test_x3_b167_child
```

The managed test replays t13 through t5515 five times.
Only the selected encounter and the following visits are
used for this comparison. CPU timing after a hypothetical
change and full game rendering remain outside this control.
