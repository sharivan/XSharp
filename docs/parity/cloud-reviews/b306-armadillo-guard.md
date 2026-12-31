# B306 · Why a reflected Buster may never start Armadillo's counter

X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. The ordinary pellet can
trigger a guard, reflect and push the boss **without starting a counter**.
All three charged requests start the radial response when guard bit 0
survives until contact. The roll's bit 7 by itself only reflects.
With the arm upgrade the slot that triggers guard can disappear before
the main wave reaches the boss.

## From the request to the shot

Use the [stage 03 and 0B fixtures](../native-armadillo-visits/README.md)
with the original events 118 and 7. Fork after visit 425 (waiting)
or 456 (volley). The camera and terrain come from the fixture. Put
a stationary player 80 pixels to the right at the boss's integer Y,
facing left, with equipment zero, box $A552 and quota 3. Keep the
existing no-body-contact control. Set $0BA6 to $0004. Start t0 with
a [Buster request](../native-code/x1/x1-buster-charge.md) in player
+$59. Do not insert a synthetic weapon, response row or contact flag.
Run the shot reset, firing helper on t0, ordinary weapon and trail
loops, then the first boss slot each time. Timing starts at the
request, excluding the button hold that creates it.

| Request | +$59 | First claim t | Claim slot/ID | Contact t | Contact slot/ID | Relative X,Y | Fan t |
| --- | --- | ---: | --- | ---: | --- | --- | ---: |
| Pellet | `00` | 0 | `1228/00` | 9 | `1228/00` | 16,-3 | — |
| First charge | `02` | 0 | `1228/01` | 13 | `1228/01` | 40,-3 | 122 |
| Second charge | `08` | 1 | `1228/03` | 10 | `1228/03` | 32,-3 | 119 |
| Arm wave | `04` | 0 | `1268/1D` | 13 | `1228/02` | 22,-20 | 122 |

Relative X,Y are the selected weapon origin minus the boss origin
at contact. Slot numbers and IDs are hexadecimal. The timings and
relative contact fields agree in both rooms and both actions. The
fan column follows the stage 03 boss through the actual marker for both
actions. In the separate centered wait control, putting X on the left
changes the pellet offset from 16 to -17.
All three charged horizontal offsets reverse sign exactly.

## Four chances on one arm request

[The primary wave](../native-code/x1/x1-pool-f6a5-02.md) has +$30 = 2
on admission. Its optional muzzle $1D at $1268 can be claimed first.
The guard routine checks eight $40-byte records from $1228 to $13E8.
It requires activity, +$30 and +$2C both zero, horizontal magnitude
below 80 and vertical magnitude below 36. It claims one eligible
record before testing the low nibble. A failed roll spends that
candidate. Another eligible part can be claimed on a later visit.

| $0BA6 before t0 | Attempts, t / slot / low nibble | First contact at t13 |
| --- | --- | --- |
| `0004` | `0/1268/4` | Counter |
| `0080` | `0/1268/1`, `6/1228/5` | Counter |
| `1000` | `0/1268/0`, `6/1228/0`, `7/12A8/2`, `8/12E8/9` | Counter |
| `0003` | `0/1268/3`, `6/1228/3`, `7/12A8/3`, `8/12E8/3` | Damage |

On the $1000 path the fourth slot wins the guard decision at t8.
The first hit still selects the primary at $1228. With $0003 every
attempt fails and the ordinary hit leaves HP $9F (31 with the
pending flag). With the armor-loss byte +$33 set before the request
the wait and volley paths skip all claims and reach the same HP on
each of the four requests. This byte-only control omits the preceding
shock and armor-shedding sequence. In the rolling control forked
after visit 335, put X on the left and direct each shot right.
All four contacts reflect while +$37 = $80. None starts a counter.

## From the first overlap to the fan

The [reflection path](../native-code/x1/x1-armored-armadillo.md)
leaves +$3B = 1 and adds two to +$3C. When a charged shot selects
action 6, the next boss visit enters substate 2. The attack marker
arrives **109 visits after the first overlap** on the six measured
stage 03 paths. Neither secondary arm hit restarts it. The $12E8
wave at t17 and $12A8 wave at t20 each restore two push steps.
The resulting boss displacement by the fan is -12
pixels instead of -4 for the first charge.
Check slot $1F1E only on a fresh hit store. Its previous value can
remain through unrelated visits.

For the wait arm path, fork just before the fan and supply zero
through eight free hostile slots at $1428 + $40 × index. Allocation
uses the lowest free slot. With three spaces, directions
8, 7, 6 are followed by a failed fourth request,
leaving +$3D = 5. Even a full pool enters substate 4 with
a recovery count of 30. See [the shot vectors](../native-code/x1/x1-shared-83b7b0.md)
for the first move after allocation.

## Instruction checks

Offsets are headerless. DBR is $86 in these controls. The caller
selects D for the player, projectile or boss. The complete action
and HP branches are in [the weapon path](../native-code/x1/x1-shared-83b3c7.md).

| Bus | File | A / index bits | Instruction | Check |
| --- | --- | --- | --- | --- |
| `81:93A8` | `0093A8` | 8/8 | `STA $0000` | Start the pose-adjusted weapon request with D = $0BA8 and A = 0. |
| `83:89AA` | `0189AA` | 8/8 | `STA $30` | Arm primary starts with +$30 = 2. It cannot claim the guard yet. |
| `83:BA36` | `01BA36` | 8/16 | `BNE $83:BA87` | Reject nonzero +$30 before reading the claim byte. |
| `83:BA6C` | `01BA6C` | 16/16 | `CMP #$0050` | Compare the absolute horizontal difference, including the signed box offset. |
| `83:BA7D` | `01BA7D` | 16/16 | `CMP #$0024` | Compare the vertical difference of origins. Equality fails both range checks. |
| `83:BA82` | `01BA82` | 16/16 | `INC $002C,X` | Claim the candidate at X before the draw. The low byte started at zero. |
| `83:BAA3` | `01BAA3` | 8/8 | `BCC $83:BA94` | Carry clear after CMP #$04 leaves the claim in place. |
| `83:B32A` | `01B32A` | 8/8 | `JSL $849B43` | After the action, call weapon contact with D = $0E68. |
| `84:9E12` | `021E12` | 16/16 | `STX $1F1E` | The selected contact can be a different slot from the claimed one. |
| `83:B32E` | `01B32E` | 8/8 | `BVC $83:B35A` | V set takes reflection. V clear routes to Z and immunity checks. |
| `83:B335` | `01B335` | 8/8 | `STA $3C` | Add two push steps on reflection. The following store leaves one guard tick. |
| `83:B33E` | `01B33E` | 8/8 | `BCS $83:B343` | Carry after shifting +$37 tests bit zero. Bit seven alone is insufficient. |
| `83:B343` | `01B343` | 8/8 | `LDA $1F1D` | Test contact column 2, then 3, then 1. |
| `83:B354` | `01B354` | 8/8 | `STA $02` | Set action 6. STZ clears the substate. |
| `83:B79C` | `01B79C` | 8/8 | `STA $37` | On the next visit replace the low guard bit with $80. |
| `83:B7D5` | `01B7D5` | 8/8 | `BPL $83:B815` | Return until +$0F is negative. |
| `83:B7DB` | `01B7DB` | 8/8 | `JSL $828358` | First hostile-slot request. Further iterations use 16-bit indices. |
| `83:B7EB` | `01B7EB` | 8/16 | `STA $000B,X` | Populate the direction only on success. |
| `83:B803` | `01B803` | 8/16 | `SEP #$10` | Narrow the index registers on both exits to recovery. |

## What to inspect on the host

The [weapon mapper](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Weapons/BusterWeapon.cs#L225-L230)
and [arm weapon](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Weapons/X1ArmBusterWeapon.cs#L54)
supply 1, 3 and 2. [Classify](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/Armadillo.cs#L283-L291)
accepts all three. The [counter test](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs#L484-L496)
also requires active guard. At the first missed response log
[the chosen threat](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/Armadillo.cs#L249-L259)
and the actual colliding weapon separately. In particular, compare
the [muzzle](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Weapons/X1ArmMuzzleWeapon.cs#L90-L97)
with the [main wave](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Weapons/X1ArmBusterWeapon.cs#L135-L142)
at t0 and t6. The source filter checks positive damage. The
observations do not establish the live entity order or a failing
managed build.

The [tests](../../../tools/parity/test_x1_armadillo_guard.py) cover
60 room cases, 8 centered controls, 6 counter paths
and 9 capacities. No normal-play movie or complete scene is
claimed. X2 and X3 do not use this X1 actor. From the repository root
set `XSHARP_TEST_ROM_X1` to the private image. The optional host check
reads the pinned Git revision.

```sh
python -B tools/parity/native_x1_armadillo_guard.py --write --check-host
python -B tools/parity/test_x1_armadillo_guard.py -v
```
