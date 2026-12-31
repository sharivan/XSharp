# P02 and P04 • Five charged casts and two detached children

## Current controller check

The current [managed comparison](../../../tools/parity/test_x3_catfish_managed_frost_charged.py)
keeps the native stride and the detached child's own attack index.
Through observation 5515 it checks 13,625 occupied actor records and
817 item records against the recording. At 5032 the receiver has
3 HP left and the random word is $18CD. The charge at 5294 is 201.
The deliberate CPU substitution of the held attack column instead
gives $9786 and 184. This alternative is a negative control only.
The test still reports the isolated firing timer, held offsets and
the two velocity components at 3182 separately.

## Earlier investigation

The [managed test](../../../tools/parity/test_x3_catfish_managed_frost_charged.py)
starts at the initial pause and reaches observation 5515. With both
weapon timing controls enabled, XSharp and the recording agree on
the player's position, HP, reserve energy, selected weapon and
remaining Frost energy throughout the 5,503 gameplay observations.
Player speed differs once, on the body hit at 3182. A separate
difference at 5032 changes an enemy death and all 484 remaining
game RNG words.

## Experiment

Reuse the [ordinary casts](../native-x3-frost-stride/README.md),
including the marker tracking, final Earth Commander arc projection
and reflected Crablaster step. These are controlled test changes.
The startup CPU probe again checks the first twelve observations.
The same initial pool headers, counters, four placements and
foreground feed the managed test. After startup only the buttons and
the measured interruption schedule enter the host. This includes
the earlier P02 interruption at 733–734. The test does not calculate
its variable latency.

The extended runs call the same player controller and its full
`PostThink` pass. This advances the protection timer that the
previous `Probe.Tick` test helper omitted. Two choices remain
independent.

- Delay the player weapon pass when an attached charged shield was
  already alive at the start. The [XSharp controller](../../../tools/parity/native_x3_catfish_enemy_control.py)
  orders it after items and enemy bodies, including the first resumed
  update after a health hold. The ordinary controls continue to use
  their original order.
- Initialize a newly detached child before finishing that weapon
  pass. As in the CPU walk, this assumes the free slot follows the
  parent. Both recorded children enter $1118 after $10D8.

All four combinations run from the pause through 3277. In the table,
the timer at 3191 belongs to the child and the reserve is the first
sub-tank at 3041.

| Late pass | Same-pass child | First Crablaster defeat | Reserve | Child first seen | Timer at 3191 | Both shields gone |
| --- | --- | ---: | ---: | ---: | ---: | ---: |
| No | No | 2836 | 12 | 3167 | 156 | 3277 |
| No | Yes | 2836 | 12 | 3166 | 155 | 3277 |
| Yes | No | 2837 | 13 | 3167 | 157 | 3276 |
| Yes | Yes | 2837 | 13 | 3166 | 156 | 3276 |
| Recording | | 2837 | 13 | 3166 | 156 | 3276 |

The late pass removes six differences in game RNG and 126 in
reserve energy. The earlier child admission changes the active
weapon count at 3166. It also changes the child's motion and timer.
The combination runs through the final observation.

## Remaining state differences

The game has 3,014 ordinary shield records, 1,679 charged parents
and 191 detached children. The [arm history byte](../native-x3-orb-timer/README.md)
still differs at 1426–1495. The first difference in the player's
firing timer is at 2760. The managed projection gives 15 and +$50
gives 16. They agree again at 2761. The next difference starts at
2842 after a dash. XSharp projects 16 while the CPU counter reaches
17 and then 18. In total that projection differs 1,141 times.
The first discrepancies in the stored-shot and charge fields come
much later, at 5058.

- At 2837–3165 and 3935–4116 XSharp has shield routine 2 and the
  CPU retains 6. The [receiver study](../native-x3-catfish-shield-contact/README.md)
  follows those 511 observations and the eight contacts. At 2972
  the managed rotor remains in $1318. The two arcs the original
  owner emits into $1418 and $1458 are absent. The occupancy
  difference clears by 2975.
- The parent's X and Y positions differ on 33 and 31 observations
  respectively, first at 3146. At 3166 the detached child starts at
  X 1932 in the host and X 1928 in the recording. The difference
  lasts for all 110 observations of that child. The [CPU launch
  control](../native-x3-detached-shield/README.md) shows how the
  child can replace the integer coordinates copied from the parent.
  The second child agrees in position during the common lifetime.
- At 3182 player HP drops from 22 to 20. XSharp enters recoil and
  changes velocity immediately. The recording still has the old
  action and velocity until 3183. At 3560 the second hit takes HP
  to 17 and both sides wait until 3561 to enter recoil. The two
  full protection intervals agree, 3213–3272 and 3591–3650.
  Health pickups return the player to 22 by 4367.
- On 4466 XSharp no longer has the Earth Commander at $0D58 and
  the two arcs at $1398 and $13D8. All three remain in the recording
  for one further observation.

## Child contact at 5032

`X3FrostShieldWeapon.NativeWeaponIndex` uses $16 whenever the shield
is charged, including a detached child. The host identifies detached
objects separately. It queries `X3EnemyDamage.TryReceiver02` with a
positive input for each one, without applying a second hit.
The returned column and damage are $16 and 15. The same table has
damage 9 at $21. These two columns straddle Crablaster's 12 HP.

The managed enemy dies. In the recording it survives with 3 HP.
The game RNG is $9786 on the host and $18CD in the recording.
A small health item appears at 5033 only in the managed path. It
lasts 97 observations. At 5059 the incoming Earth Commander gets
the free $0D58 slot. In the original it takes $0D98, since the
surviving Crablaster still occupies $0D58. The occupancy comparison
agrees again at 5122.

## Changing only the CPU damage index

The [CPU experiment](../native-x3-detached-impact/README.md)
changes Y once at $04:CEFB. It keeps the child ID and selects
the cell for the parent. It supplies no new information to the
managed controller. The 484 end-of-visit game RNG words now agree
exactly, ending at $A69B. All enemy and projectile slots agree on
kind and activity throughout this interval. The 97 item observations
agree in kind, active state, position, vertical velocity and
collection status.

| Event | Recording | CPU with parent column | XSharp control |
| --- | ---: | ---: | ---: |
| Crablaster HP after 5032 | 3 | 0 | 0 |
| First observation with both shields gone | 5057 | 5108 | 5109 |
| Next charge counter reset | 5058 | 5109 | 5110 |
| Charge counter at 5294 | 201 | 184 | 183 |
| Last shield gone | 5463 | 5471 | 5471 |

A one-visit difference in freeing the two slots remains. In the CPU
experiment both weapons enter phase one of retirement at 5107. The
managed pair reaches it at 5108. The tests keep this difference,
the later charge and palette differences and the two remaining
anchor offsets at 5295 and 5339 visible. Reproducing the changed
route does not establish full parity with the unmodified game.

## Running all controls

Use the same four environment variables and the private X3 build
described in the [earlier trial](../native-x3-frost-stride/README.md).
The local actor fixtures provide collision data and logical sequence
metadata with zero palettes and empty frames. These tests exercise
controllers and selected fields only. They do not render graphics,
process sound or prove the complete engine update order.

From `tools/parity`, run the four consumers of the managed helper
and the CPU damage comparison together. This reuses the long CPU
experiment between tests.

```sh
python3 -B -m unittest test_x3_catfish_managed_frost_charged \
    test_x3_frost_detached_damage test_x3_catfish_managed_earth \
    test_x3_catfish_managed_frost_earth test_x3_catfish_managed_frost_stride
```
