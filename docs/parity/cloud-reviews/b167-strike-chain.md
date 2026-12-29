# B167 · Strike Chain across two swimming receivers

X2 USA · ENG-20261229-08 · local engine `b278f85d130287be3f85d863e2b8356148211937`

**A lethal Strike Chain hit leaves the same tip eligible for a second
receiver in the same pass. A nonlethal hit blocks it.** The final
weapon routine controls a single late debit and any hook item request.
These decisions are separate from the damage row, which already agrees
with the [single Jelly Seeker control](b51-jelly-chain.md).

## First difference

Both receivers start at their original 4 HP. Admit stage 03 events
62 and 65 with $00:DC50 into $0D18 and $0D58 in either order. Each
receives an independent companion in $1818 or $1838. Set seed $0001
and hold the player at (1265,1828) for 106 actor passes. Move the
player two pixels per pass for 15 passes, away from the shot direction.
The horizontal inputs to the fixture are positions. No receiver, HP,
hitbox or projectile position is changed during this approach.

For the rightward shot X now stands at (1235,1828). The two swimmers
have moved to (1260,1828) and (1268,1826). The first active tip
appears at (1260,1820). For the leftward shot the three X coordinates
are 1295, 1260 and 1268, both Y coordinates of the swimmers are 1827,
and the tip appears at (1270,1820). Either direction reaches both
bodies while the hook is still at the gun.

| Ages after allocation | Native result | Engine result |
| --- | --- | --- |
| Ordinary 0 | Both die. One debit of 128. | First dies, second retains 4 HP. Debit 128. |
| Ordinary 1 | Both release. No debit. | Second dies. Second debit of 128. |
| Charged 0–2 | Three hits reduce the first body to 1 HP. | Same. |
| Charged 3 | First dies. Second takes 1. Debit 16. No hook item. | First dies. Second stays at 4. Debit 16 and one hook item request. |
| Charged 4–6 | Second takes three more hits. One hook item on age 6. | Second takes its first three hits. |
| Charged 7 | Second releases. | Second dies and requests a second hook item. |

Reversing slot order reverses the first victim. Reversing shot
direction keeps slot precedence. The first engine difference is the
second contact check on age 0 or 3. Both hitboxes still overlap the
tip. The first hit has set routine 6, so `X2StrikeChainControl.CanDamage`
already returns false in `X2StrikeChainWeapon.CanHit`. This delays the
second target by one pass. The paired fixture totals are 128 versus 256
for ordinary and 112 versus 128 for charged, in raw energy units
(native then engine). The second ordinary impact also delays extension
from age 3 to 4. By age 5 the incoming engine tip trails by 4 pixels.

## Scanner, last response and re-entry

1. The falling request at $08:98CD..98DC uses $08:B737, weapon
   selector 12, charge 0 or 4, gun offset index 8 and initial energy
   $DB80 at $1FC4. Age 0 starts with the next $00:CEAB dispatch.
   The test runs through $00:CF10 and drains effects with $00:D008.
2. Each Jelly Seeker selects row 3 at $2A:C52B. The body updates
   before $2A:C588 calls $08:D79A. The scanner masks receiver +$27
   to seven HP bits and checks its +$30 and +$0E. An active weapon
   with +$30 clear is eligible. $08:D865 checks the current body
   against the incoming tip. $08:D7C1 takes the first overlap.
3. At $08:DAD4 A is 8 bits, indexes 16 bits and DBR $06.
   $06:F3A4 plus the relative word at $06:F3AA selects $06:F4C8.
   Ordinary ID $0C reads 5 at $06:F4D4. Charged ID $15 reads 1
   at $06:F4DD. $08:DB02 subtracts the response. Nonpositive results
   use $08:DB28..DB34 and leave routine 6, phase retained, weapon
   +$30 still zero and result $FF. A surviving hit installs routine
   8 at $08:DB13, clears phase and increments +$30 at $08:DB23.
4. A second eligible receiver can therefore replace routine 6 with 8
   before $00:CEF1. At charged age 3 the second lookup actually enters
   with routine 6. It stores $83 in receiver +$27 and routine 8 in
   weapon +1. The late charged handler restores phase from +$3F at
   $01:A870..A872 and clears inhibition. Only a final routine 6
   requests row 7 through $01:A866. This counts hook requests apart
   from the ordinary enemy death service. A charged hook can hit the
   next visit even without moving or separating.

The counterfactual controls branch from the same ready state.

* Suppressing the first receiver with +$30=1 or +$0E=0 lets the
  second answer. A live hook's +$30=1 blocks both scans. Clearing it
  allows the next visit. Zeroing only weapon +$0E retains the hit.
* Row 0 yields $80, routine 4 and Z/V set. Row 5 yields zero,
  routine 8 and Z set with receiver HP marked $84. Both inhibit
  a second response that visit. Ordinary enters cleanup and charged
  resumes routine 2. A separate 6 HP control verifies the ordinary
  nonlethal boundary.
* $1F25, $1F27 and $1F35 defer the first hit through different pass
  gates. Clearing each selector restores eligibility. With one enemy
  pass deferred, a tip 14 pixels left of the first receiver hits on
  ordinary, 17 on charged. One more pixel separates each. Without
  another adjustment, charged re-enters on the next pass and ordinary
  one pass later. These are discrete edge tests.

## Separated bodies and carrying the second drop

Another control starts firing after only four warm-up passes. Put the
player at Y=1828, 12 or 16 px outside the nearer original marker. The
two Jelly Seekers are still about 154 px apart. The ordinary form kills
only the nearer one. Charged kills that swimmer on ages 0–3 and reaches
the other at the end of extension.

| Distance | Second contacts | Final second HP | Hook item requests |
| ---: | --- | ---: | --- |
| 12 | 28, 29, 30, 31 | 0 | 3 and 31 |
| 16 | 29, 30, 31 | 1 | 3 only |

These branches agree with the managed control through age 31, including
the tip positions, health, debit and turn. At distance 12 the native
second drop is type 2 at $1548. At age 32 $01:A7E5 tries attachment.
$01:9C51..9C55 stores the item pointer in weapon +$3D and sets item
+$28. Phase 8 starts without moving the tip. From age 33 onward
$01:A84E..A853 copies the integer tip coordinates into the item **before**
$01:A858 moves the hook. The attachment clears when the hook releases.
At distance 16 the second body survives and the return stays empty.
The engine fixture counts drop requests and excludes item pickup.

## Repeat locally

```sh
python tools/parity/test_x2_chain_pair.py --replay
python tools/parity/test_x2_chain_pair.py --managed
```

* Set XSHARP_TEST_ROM_X2 to the headerless USA revision. Both original
  records are type 3 ID $32, at $29:DFD2 (1188,1818) and $29:DFE9
  (1342,1824). The controls use their own stage foreground, actor
  slots, attachments and movement. The harness supplies camera crossings,
  player positions and charge. Player physics, further admissions,
  full-stage time and a user recording are outside the comparison.
* `--managed` adds .NET 9, the pinned Git revision and an existing
  XSHARP_TEST_CLOCK_BUILD with portable symbols and dependencies. The
  tested projection omitted unrelated X3GravityWellLightTests.cs.
  Retain stage 03 at the original source location used by the tests.
  The observer checks source documents, assembly IDs, stage package and
  Jelly Seeker metadata. It uses `PrepareChainTarget` and
  `ContentEnemyRegistration.Create` for two separate bodies, then
  `TickRecoveryActor`, the real `CheckTouching` and
  `OnStartTouch` or `OnTouching` methods and a single
  `X2StrikeChainControl.Step` with the existing `HookApproach` world.
  This isolates those callbacks from the engine's full entity scheduler.
  A direct intersection check records geometry independently of the
  controller veto.
* The [native pair fixture](../../../tools/parity/native_x2_chain_pair.py)
  reuses the [scanner observer](../../../tools/parity/native_x2_spin_contact.py)
  and [falling request](../../../tools/parity/test_x2_strike_receivers.py).
  See also the [hook phases](../native-code/x2/x2-strike-chain.md) and
  [single-body control](b51-jelly-chain.md). The other attachment path,
  phase 6 wall pull, is distinct from this phase 8 item return.
