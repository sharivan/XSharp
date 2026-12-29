# P02 and P04 • X3 Frost Shield receiver order

At Frost Shield 2972 the rotor receives lethal weapon damage before
its owner tests the rotor's mode. This allows the owner to release
two arcs before the shield clears the rotor. Treating every incoming
shot as an interception candidate alone misses that order.

## First contact and both exits

The [recording test](../../../tools/parity/test_x3_frost_receiver_recording.py)
enters on the scheduler waits before 2836 and 3934. It repeats
2836–3167 and 3934–4118 using the captured controller and interrupt
positions. All 517 native observations agree on the first 8,192 bytes
of WRAM. The weapon at $10D8 is the charged dry parent, ID $16.
Each row gives the receiver before damage, the contact point stored
at weapon +$33 and +$35, then the timer after the late weapon visit.

| Sample | Receiver | ID | Row | HP | Contact X,Y | Timer |
|---:|---|---|---:|---:|---|---:|
| 2837 | $0D58 | $11 | 2 | 12 | 2150, 1168 | 326 |
| 2903 | $0DD8 | $11 | 2 | 12 | 1975, 1168 | 260 |
| 2972 | $1318 | $03 | 3 | 12 | 2008, 1152 | 194 |
| 2973 | $0D98 | $06 | 3 | 5 | 2012, 1168 | 193 |
| 3018 | $0D98 | $11 | 2 | 12 | 2104, 1157 | 148 |
| 3139 | $0D98 | $11 | 2 | 12 | 1972, 1157 | 27 |
| 3935 | $0D58 | $11 | 2 | 12 | 1929, 1161 | 287 |
| 4011 | $0DD8 | $11 | 2 | 12 | 2106, 1168 | 221 |

Every $04:CEE0 selection has weapon lock +$30 clear. The lethal path
at $04:CF60 sets +$01 to six. At $01:BCFE the parent briefly locks,
restores phase four via $06:BAE4 and clears the lock at $01:BD0F.
The jump at $01:BD11 resumes the active phase without writing +$01.
This explains the persistent mode during [item holds](../native-x3-catfish-managed-health/README.md)
and the [air dash](../native-x3-catfish-managed-air/README.md).

A second run writes two to $10D9 at $01:BD0F on every such return,
matching the managed primary mode after its next update. Among the
first 8,192 bytes only $10D9 changes, on 2837–3165 and 3935–4116,
511 observations in total. All eight impacts, 1,389 receiver entries,
492 timer decrements and 491 projectile scans agree. So do both exits.

* At 3166 the timer decrements from one to zero. $01:BC11–13 sets
  timer and lock to 180, and a detached ID $21 occupies $1118.
* At 4117 the timer falls from 126 to 125. Interception still runs.
  The failed attachment at $01:BBF7 takes $01:BBFD and leaves
  the lock clear and $1118 vacant.

The mode change has a CPU cost. It reduces the number of $01:BCFE
entries from 327 to six and from 163 to two. The [ROM tests](../../../tools/parity/test_x3_frost_receiver_order.py)
execute both active modes and compare the complete instruction paths
from $01:BB5B onward. With byte registers, DB=$06 and D=$10D8,
the ten extra instructions from $01:BCFE through $01:BD11 cost
254 intrinsic master clocks. The difference across 482 visits is
122,428 clocks before refresh, DMA and interrupts. This calculation
holds the recorded interrupt positions fixed. A new timing run
would be needed to predict how changing modes moves those positions.

## Rotor, owner and late scan

At 2970 the rotor is (+28, −3) from the shield. At 2971 it is
(+22, −7), with +$0E=$81, HP 12, row three and lock zero. The
next visit uses that previous attachment. In supplied rectangle
tests (+25, −7) and (+22, −9) hit. Moving one more pixel right
or up respectively misses in both the early and late CPU passes.

1. $04:EBB0 calls $04:CB74 with D=$1318. The overlap deals 15
   damage. $04:EBCD sets the rotor to mode four while it is still
   allocated.
2. $07:9C44 reads the rotor through owner $0D98 +$3C. $07:9C52
   sets the owner substate to four and $07:9C54 changes contact
   damage from two to three. $07:9C68 requests variants $80 and
   $81. They occupy $1418 and $1458.
3. $01:BC29 calls $04:CC0E. $04:CC35 clears the rotor. The next
   two scans clear $1458 at 2973 and $1418 at 2974. The owner
   receives lethal damage at 2973 and leaves by 2975.

Replaying 2972–2975 with just rotor +$30 set to one suppresses the
early hit. The late scan still clears the rotor on 2972, but the
owner stays in substate two that visit and emits neither arc.
Additionally setting rotor +$28 to zero leaves the rotor active on
2972 and 2973, retiring on 2974 and gone at 2975. The owner still
leaves at 2975 in both controls. Changing +$28 also changes the
damage row, so the zero control deliberately keeps early reception
blocked.

## Independent timing controls

The [optional control](../../../tools/parity/native_x3_frost_receivers.py)
uses PC and pre-instruction state. The rotor match also requires the
slot IDs, owner, timer 195 and the two positions above. It works with
either primary mode. Create one instance per experiment and call
`before` once per matching instruction in the probe's trace callback.

```python
from native_x3_frost_receivers import POINTS, ContactControl

control = ContactControl(reset_mode=True)

# Before the instruction executes. Keep the normal clock accounting.
if pc in POINTS:
    control.before(probe, pc)
```

The default settings count `returns` and `encounters` without mutations.
Use `reset_mode=True` for the write to $10D9 immediately before
$01:BD0F executes. Use `block_rotor=True` alone to set $1348 to one
just before $04:EBB0. Adding `zero_response=True` sets $1340 to zero
at the same point. These optional WRAM changes add no emulated
instructions. Keep all other receiver, clock and interrupt logic
active when experimenting with new interrupt positions.

## Managed gates at 999a448e

The [managed control](../../../tools/parity/test_x3_frost_managed_receivers.py)
forms a charged shield in `LadderGapPhysicsTests` and steps to
phase four with 360 ticks remaining. It creates a real
`EarthCommanderRotor` outside the sprite factory and supplies
`Alive`, 12 HP and zero contact damage as on spawn. This avoids
depending on art or on an owner simulation.

The six offsets above agree on intersection. The actual held
`X3FrostShieldWeapon.CanHit` excludes `IEnemyProjectile` in phase four,
so the rotor's inherited `Enemy.CheckFirstX3Weapon` rejects all six,
including (+22, −7). For the later `Intercept` pass, the test
registers the fixture's projectile with the same ID, contact damage
and bounds. It checks all four edges against the rotor on every
visit. Both use the interface defaults for exclusion and response.
The missing override takes zero from `ContactDamage`. Even at
(+22, −7) the slot remains. Supplying three on that slot produces
index zero and marks it for removal on the next scan. The direct
receiver and late interception are separate failure points.

There is a second distinction in controlled same-pass contacts.
On native row two, 15 damage against 12 or 15 HP leaves the next
overlapping receiver eligible before the weapon advances. With
16 or 19 HP the survivor path sets weapon +$30 to one, selects mode
eight and skips the next receiver. The weapon visit then enters
mode ten with lock eight. The ROM checks cover both incoming modes
two and six and leave feedback and the final impact service opaque.

In the managed test, a supplied `NotifyHit` with damage 15 changes
weapon damage from five to zero immediately. A second eligibility
query against an ordinary overlapping test enemy is false. The next
weapon update restores mode two, damage five and eligibility. This
checks the notification boundary, without simulating both actors'
HP or assuming a double body hit in the recordings.

## Reproduction

Use the [private Catfish inputs](../native-x3-catfish-complete/README.md)
for the two recording windows. The first module needs only
`XSHARP_TEST_ROM_X3`. The second also needs `XSHARP_TEST_X3_CAPTURES`.
For the third set `XSHARP_TEST_X3_WALL_MANAGED` to the trusted
.NET 9 test build of `999a448e`, including `XSharp.Enemies.X3.dll`.

```sh
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_frost_receiver_order
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_frost_receiver_recording
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_frost_managed_receivers
```
