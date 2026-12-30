# B167 and G03. Mad Pecker's row after a camera claim

## Receiver and release

Use the X1 USA v1.0 Sting Chameleon foreground. Load stage 02
through $80:DB70 and $80:DB87. For movement to the right take
camera X from 3103 to 3135. For movement to the left take X from
3392 to 3360. Keep camera Y at 512. In each case $80:DC4C claims
exactly marker 34 (kind 3, ID $1E, parameter 0) at (3368,629)
in $0E68. Put the stationary player 30 pixels on the approaching
side of the marker, facing it, with the same Y and shape $A552.

1. The first $80:D546 visit calls the
   [Mad Pecker initializer](../native-code/x1/x1-actor-mad-pecker.md).
   At $82:A808 the common setup assigns row 3. The actor sets HP
   to 6 at $82:A814 and shape $CB46 at $82:A829. It moves 14
   pixels away from the player, leaving 44 pixels between origins.
   The test supplies no receiver slot, HP, vulnerability or pose.
2. Select a weapon with $DC00 energy. The paired visits use the
   same muzzle on each side. Release at $81:93A8. Starting at age
   zero, run the eight-slot sweep at $80:D3F3 before the actor at
   $80:D546. Measure the projectiles before the receiver reads them.
3. At $82:A7E2 the receiver calls $84:9B43. Record the access at
   $84:9E40 with M8, X16, D = $0E68 and DB = $86. The offset is
   the word at $86:EF3D plus the weapon's +$0A. The byte read is
   at $86:EFD7 plus that column.
4. Read the result at $84:9EA4. A surviving target has bit 7 set
   in +$27 on that visit. The responding weapon has +$01/+$30
   equal to 8/1. A lethal hit writes $80 and leaves the weapon at
   6/0. The actor masks the HP at $82:A7EE and schedules mode 8
   when the low seven bits vanish.

### Two shot origins

These are controlled **input and action slices**. For both poses,
supply the selection's admission byte from $86:BAB8, set the X1
arms bit and step the repeat check at $81:8151 and charge check at
$81:97C8. The ordinary shot receives held and rising Shot together.
The charged prefix starts with Shot already held without a new
edge. It precedes the camera claim. The receiver has no extra
visits during this prefix. Keep the initial repeat timer at zero.
Even Fire Wave does not issue another press within the 179 visits.

| Held visits | Countdown +$57 | Phase +$58 | Tier +$5B |
| ---: | ---: | ---: | ---: |
| 1 | 180 | 2 | 0 |
| 31 | 149 | 4 | 3 |
| 101 | 79 | 4 | 2 |
| 179 | 1 | 4 | 1 |

Releasing Shot then writes request 4 at +$59. The test never writes
a charge tier, request or projectile. Pose 0 enters $81:93A8 with
A = 0 to match the stationary managed muzzle, offset (±16,−3).
The second control starts at $81:8425. The CPU selects the shot
from +$59 or the Shot press, loads A = 9 and calls $81:93A8 at
$81:8431. This gives offset (±27,−5). Storm Tornado has its own
launch positions and produces identical traces in both runs.

## Measured contacts

Ages are relative to the first projectile sweep. The table groups
both approaches where they agree. “Left” means the player is left
of the marker. The energy, camera scan and natural HP are shared
between the paired releases.

| Weapon | Column | Response | Pose 0 ages | Pose 9 ages |
| --- | --- | ---: | --- | --- |
| Homing Torpedo | $07 | 3 | 9 | 3 |
| Charged Torpedo | $10 | 3 | 7 | 2 |
| Fire Wave | $0A | 1 | 4, 6, 8 | 2, 4 |
| Charged Wave | $13 | 1 | 14, 16 | Left 8, 10, 12, 14, 16. Right also 6 |
| Storm Tornado | $0B | 1 | 1–6 | 1–6 |
| Charged Tornado | $14 | 4 | 1, 2 | 1, 2 |
| Electric Spark | $0C | 2 | 6 | 2 |
| Charged Spark | $15 | 6 | 13 | 1 |

Charged Tornado delivers from slot 1. Charged Torpedo from the
left with pose 9 delivers from slot 3. All other contacts use
slot 0. For each response the test checks that the incoming +$30
is clear. The Mad Pecker has no blanket post-hit delay during
this window. It accepts six successive Tornado hits and two
successive hits from the charged lower segment.

## Separating the managed decisions

The pinned build is b278f85d130287be3f85d863e2b8356148211937.
Translate coordinates by (3268,529). Spawn the Mad Pecker through
CommonEnemyIntegrationTests, verify its HP and origin and run the
ordinary actor clocks. Step the four compiled weapon controls,
with the real direction, birth visit and translated weapon view.
Use 156 material samples from $84:90A0 in a separate CPU probe.
The harness assigns the eligibility, origin and visibility produced
by the controls in place of visual submission.

The first comparison holds slot order fixed. It calls
Enemy.ResolveOriginalWeapons with stopAfterContact false. The
first change to HP ends this pass. Mad Pecker does not own a
dedicated collision pass. The harness uses this existing method
to isolate the effects below on the same first contact as the CPU.
It independently compares X1SpecialWeapon.CheckTouching to CanHit
before each pass.

- **Response row.** X1SpecialWeapon.GetBaseDamage reads
  X1EnemyDamageData.Common. Present supplies BaseDamage when
  eligible. Enemy.GetWeaponDamage leaves the incoming special
  damage unchanged here. Its standard buster branch accepts a
  BusterWeapon. The second run substitutes the already generated
  Standard entry for the incoming amount and keeps BaseDamage
  unchanged.
- **Edge inclusion.** Mad Pecker has UsesInclusiveWeaponContact
  false. Entity.IntersectsHitbox rounds the origins down and uses
  the default Box.IsOverlaping sides. Enemy.IntersectsInclusiveHitboxes
  uses the same rounding with all borders. Only where the first
  eligible slot changes, the closed comparison sends that slot
  through Weapon.Hit and retains the regular damage callbacks.
  The test crosses this choice with both amounts.

| Column | CPU amount | BaseDamage | HP after first accepted hit, CPU / base |
| --- | ---: | ---: | ---: |
| $07 | 3 | 2 | 3 / 4 |
| $10 | 3 | 8 | 3 / 0 |
| $0A, $13, $0B | 1 | 1 | 5 / 5 |
| $14 | 4 | 1 | 2 / 5 |
| $0C | 2 | 6 | 4 / 0 |
| $15 | 6 | 3 | 0 / 3 |

When every overlap uses closed edges, charged Tornado kills on
the second scan on CPU and leaves 4 with BaseDamage. With only
the amount changed to Standard, five trajectories still have a
different HP history. The left ordinary Torpedo misses on both
poses. Charged Wave misses at age 14 from the left in pose 0
and at age 6 from the right in pose 9. The left pose 9 charged
Torpedo misses two eligible slots at once. There is also a
slot change with equal HP from the right.

| First-hit rule | Different HP histories / 32 | Different survival outcomes / 32 |
| --- | ---: | ---: |
| Default amount and overlap | 22 | 16 |
| Default amount and closed edges | 20 | 16 |
| Standard and default overlap | 5 | 1 |
| Standard and closed edges | 0 | 0 |

### A separate multiple-touch control

All five charged Torpedoes enter the decisive visit able to deal
damage. These masks use bit 0 for $1228. “Default” and “closed”
are the eligible masks before delivery. For each pose, run a
second pair of controls with the default predicate, presenting each
live torpedo in slot order to X1SpecialWeapon.CheckTouching and
Weapon.OnStartTouch while the receiver remains alive.

| Approach and pose | Default | Closed | CPU slot | HP after all default touches with Standard |
| --- | --- | --- | ---: | ---: |
| Either, 0 | $19 | $19 | 0 | 0 |
| Left, 9 | $00 | $18 | 3 | 6 |
| Right, 9 | $18 | $19 | 0 | 0 |

With the Standard amount, pose 0 now debits slots 0 and 3 and
leaves damage enabled on mask $16. Right pose 9 debits slots 3
and 4, leaving $07. The CPU takes one hit for 3 HP in each case.
This is a separate question from the amount. On the right in
pose 9, the default overlap already skips slot 0 even when the
first changed HP stops the sweep. These callbacks test the effect
of presenting every candidate. They do not establish spatial
partition traversal or the callback order of a whole engine frame.

### Reproduction and limits

The 32 CPU runs check 282 sweeps, 382 live projectile observations
and 73 table responses. The comparative run covers 1,116 actor
visits and 1,700 projectile observations across 136 cases.
The harness chooses the no-item RNG value for the managed lethal
branch. It stops at death, exhaustion, the first accepted torpedo
or age 16. Neither player physics during the charge prefix nor a
continuous stage input route are covered. Rendering, audio,
drops and later spawns are outside these windows. The experiment
isolates Mad Pecker. Other targets may intentionally select a
different response row.

Set XSHARP_TEST_ROM_X1 to the pinned local X1 USA v1.0 image.
For the compiled pass, use .NET 9 with XSHARP_TEST_CLOCK_BUILD
pointing to the pinned test output. The tested projection omitted
X3GravityWellLightTests.cs. Set XSHARP_TEST_X1_BANKS to the
directory containing HomingTorpedo.bin, FireWave.bin,
StormTornado.bin and ElectricSpark.bin produced with the
[private resource project](b167-x1-storm.md). The control checks
source documents, actor metadata and each bank's identity. Keep
ROMs, resources and build output private.

```sh
python tools/parity/test_x1_pecker_contacts.py --replay
python tools/parity/test_x1_pecker_contacts.py --managed
```
