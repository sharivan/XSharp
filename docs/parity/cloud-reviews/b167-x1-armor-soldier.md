# B167. Armor Soldier before boarding and after a damaging hit

Stage 0A, marker 29 is a pilot and a vacant suit. The actor has
three HP and response row 3. The jump into the suit brings HP to
16 and retains row 3. Row 5 is selected only on a surviving hit
while armored. A subsequent row 5 zero still takes a projectile
response. Check the responding slot as well as the HP.

## Establishing the stage

Load the foreground of X1 USA v1.0 stage 0A. The
[lock directory](../native-camera-locks/x1.md) associates event
01 with command $14 and event 03 with command $13. Take the two
converged Y limits of 1280 from $86:ED1C and $86:ED18. This is a
controlled room with established limits. It does not replay the
preceding lock triggers.

- Set the camera Y to 1280. Choose the newly visible column
  from the left or right. Run $80:DC4C once. The sole claim
  is marker 29, type 3, ID $2F, parameter 0 at (2160,1392),
  in $0E68. Center X on the marker for the paired controls.
  Keep the player at (2120,1392) or (2200,1392), facing the
  marker. Hold camera position after this placement.
- Visit $80:D21C to $80:D22C. This clears the pending shot and
  runs the fixed suit at $0E18 if active. Run the selected player
  input slice, the eight projectiles at $80:D3F3 and the first
  actor slot through $80:D500 to $80:D50F. Reset the transient
  queues for each visit. The probe never assigns an enemy phase,
  collision state, vehicle slot, HP, projectile or damage row.
- The active lower bound matters even without a rider. The
  [vehicle clamp](../native-code/x1/x1-shared-8387bb.md) compares
  Y minus 32 against that bound plus 224. With a zero lower bound
  in an uninitialized room, $83:880B can select the deletion phase.
  Require an active vehicle until the pilot actually boards.

At $83:C610 the right-side comparison sets carry. The subtracting
offset is −32 and the carry makes it −31 at $83:C61D. The suit
starts at (2129,1376) for the right approach and at (2192,1376)
for the left approach. The [soldier](../native-code/x1/x1-actor-armor-soldier.md)
uses the unsigned player offset test at $83:C704. Both approaches
start the 60-visit delay. A pre-boarding loss of HP can shorten the
wait through $83:C738.

| Visit | Uninterrupted CPU prefix |
| ---: | --- |
| 0 | Marker claimed, pilot HP 3, row 3. The new suit has not taken its first turn. |
| 1 | The pilot stands at Y 1389, with timer 60. The suit initializes to HP 16. |
| 2 | The empty suit settles at Y 1374. |
| 61 | The pilot selects action 2. |
| 62 | First airborne displacement, one pixel toward the suit. |
| 100 | The pilot reaches the floor at Y 1389 and X 2199 or 2121. |
| 101 | $83:C77D tests the occupied bit. $83:C788 writes 16 HP. $83:C78A clears the vehicle, then the pilot subtracts 8 from Y and installs shape $CF3B. |
| 102 | The first full suit action settles at Y 1374. |

## Temporary immunity

The response table is selected by +$28. The
[initialization and contact code](../native-code/x1/x1-actor-armor-soldier.md)
writes row 3 at $83:C5DF, saves the pre-contact HP at $83:C674 and
checks weapons at $83:C676. A surviving hit tests +$10 bit 6
at $83:C689. Only the armored branch selects +$35 = 6 and
+$28 = 5. The [shared recoil code](../native-code/x1/x1-shared-83cbb2.md)
then runs in the same visit.

| Age relative to a debit | Row read | +$35 on return | +$28 on return |
| --- | ---: | ---: | ---: |
| 0 | 3 | 5 | 5 |
| 1–4 | 5 | 4–1 | 5 |
| 5 | 5 | 0 | 3 |
| 6, still overlapping | 3 | 5 | 5 |

At $84:9E40 the probe checks M8, X16, D = $0E68, DB = $86 and
the word offset through $86:EF37. The row 3 base is $86:EFD7.
The row 5 base is $86:EF9B. A zero byte still leads to +$27
bit 7 set and a weapon response at $84:9EA4. The five-visit
window does not restart. The outgoing projectile's +$01/+$30
are 8/1. After a lethal pilot hit they are 6/0.

### Release windows

For the pilot, issue the ordinary shot on visit 1. For the
occupied suit, release on visit 102. Use the pose 0 muzzle to
match the stationary XSharp input. The charged controls enter with
Shot already held. Advance the repeat and charge clocks for 77
visits before the camera scan and the next 102 alongside the
vehicle and actor. The release puts 4 in +$59. For the ordinary
shots supply a single rising edge. All controls use the
[verified request and selector path](b167-x1-pecker.md) and begin
with $DC00 energy in the selected weapon.

| Target and column | Positive hit ages | Zero-response ages | HP result |
| --- | --- | --- | --- |
| Pilot, Tornado $0B | 1, 2, 3 | None | 0 |
| Pilot, Spark $0C | 4 | None | 1, jump selected at 5 |
| Occupied, Tornado $0B | 24, 30, 36, 42 | Other visits from 24 through 42 | 12 |
| Occupied, Spark $0C | 17 | None | 14 |
| Occupied, charged Spark $15 | 17, 23 | 18–22, then 24 from the left or 24–26 from the right | 4 |
| Occupied, Wave $0A | None | None | 16 |
| Occupied, charged Wave $13 | 41 | None | 15 |

Ages start at the first weapon sweep. The ordinary Wave ends
short of the occupied target. Charged Wave delivers through
slot 4. The other positive hits use slot 0.

The accepted amount also determines the horizontal impulse. An
ordinary Spark arms ±$0200. Charged Spark arms ±$0600 at age 17.
It steps through the five zero responses in increments of $0040
toward zero. At age 23 the fresh debit re-arms ±$0600. With the
player on the left the soldier reaches the wall, ending at
(2224,1374). With the player on the right he passes the ledge
and reaches (2039,1377). Identical HP does not imply identical
contact duration.

The tests check 614 visits before firing, including repeated
boarding runs with each charge prefix. They then check 349
weapon and actor sweeps, 532 live projectile observations and
68 responses. Of the 68, 44 are zeros from row 5.

## Compiled comparison

The comparison uses the unmodified source of
b278f85d130287be3f85d863e2b8356148211937. It prepares
CommonEnemyIntegrationTests with the Armor Soldier and Ride
Armor metadata. A local World receives the nonzero cells in a
21 × 12 rectangle sampled from $84:90A0. Translate the actor,
fixed player and camera by (1920,1152). The first visible cell
of the short floor is X = 2112 at Y = 1408. The wall starts at
X = 2240 at Y = 1376. Both controls begin with RNG $0D37. The
fixture advances only the visited controllers' clocks.

### Boarding

The delay agrees. The pilot's contact with the floor differs first.
In the ordinary compiled waiting state, the pilot stays at placement
Y. On the CPU, the terrain pass following the weapon scan has
already moved him up three pixels by visit 1. In the isolated
floor control, call Sprite.AdjustOnTheFloor(16, sprite:false) at
visit 1 and on the first full armored visit. The diagnostic uses
the same map, HP and damage callbacks.

| Observable | CPU | Compiled | With floor calls |
| --- | ---: | ---: | ---: |
| Pilot Y at visit 1 | 1389 | 1392 | 1387 |
| Jump selected | 61 | 61 | 61 |
| Landing contact | 100 | 99 | 100 |
| Suit consumed | 101 | 100 | 101 |
| Horizontal travel to boarding | 39 | 38 | 39 |
| Y at visit 102 | 1374 | 1379.25 | 1373 |

The floor calls recover the boarding visit and horizontal travel.
The Y offsets remain. In this scheduling slice the managed suit
spawns on visit 1 and first reaches Y 1374 on visit 4. The CPU
has it there on visit 2. The timing of a complete engine's spawn
queue remains outside the comparison.

### Contact decisions

Use the incoming amount and overlap controls from
[Mad Pecker](b167-x1-pecker.md). As there, step the compiled
weapon clocks in slot order and supply their positions, velocities,
visibility and damage gates. Call Enemy.ResolveOriginalWeapons
for default overlap, first checking agreement with the generic
weapon touch predicate. When the first closed candidate differs,
pass that candidate through Weapon.Hit. An explicit scan controls
the moment of delivery relative to actor motion. This does not
run the full spatial partition.

| Result | CPU | Default compiled path | Passing Standard |
| --- | --- | --- | --- |
| Pilot, ordinary Spark | 1 HP | dead | 1 HP |
| Occupied, ordinary Spark | 14 HP | 10 HP | 14 HP |
| Occupied, charged Spark | 4 HP after two debits | 13 HP after one debit | 4 HP after two debits |

Ordinary Spark reaches the worn suit at age 17 from either side.
Changing the damage and including both edges without correcting
the actor's floor contact admits the shot at 16. The next
projectile samples remain three pixels short at ages 17–22. The
slot retires a visit early, at age 23. The isolated floor
control restores age 17. This shows why the receiver origin
belongs in an edge comparison.

The default Tornado and both Wave paths reach the same damage
ages and amounts as the CPU. The suit's managed hurtTimer starts
at 6 after damage. Its next actor updates decrement it before the
scan. The next five visits still call the weapon while Invincible
prevents HP loss. The sixth can debit again. This matches the
period of the CPU's row change even with different counter bytes.

### The second charged Spark reverses the managed recoil

After the first hit, the field moves through and beyond the
soldier. Both sides of the comparison have the same projectile
X positions and velocities. Even when both debit 6 twice,
the second accepted contact sends the suit in opposite directions.

| Approach, age | Spark X | CPU receiver X at the direction test | Compiled X with floor calls | CPU impulse | Compiled impulse |
| --- | ---: | ---: | ---: | ---: | ---: |
| Left, 17 | 2184 | 2199 | 2199 | +6 | +6 |
| Left, 23 | 2232 | 2224 | 2229 | +6 | −6 |
| Right, 17 | 2136 | 2121 | 2121 | −6 | −6 |
| Right, 23 | 2088 | 2094 | 2090 | −6 | +6 |

Two decisions matter here.

1. The [direction test](../native-code/x1/x1-actor-metal-wing.md)
   at $84:9EA9 reads weapon +$1A. With ±$0800 it picks $1F1B =
   0 or $40 from the velocity sign. Only a zero word uses the
   comparison of integer X, as in the Wave child. The soldier
   stores that byte at +$3A. ArmorSoldier.OnDamaged compares
   attacker.Origin.X with Origin.X even on the moving Spark.
2. The CPU calls $83:CBB2 after testing weapons. A fresh impulse
   replaces the old one without moving the soldier in that call.
   ArmorSoldier.ThinkOriginalControl processes the previous recoil
   after its AI. In the post-actor scan used here, the managed
   soldier therefore has moved again before OnDamaged. In the
   left approach he is already one pixel beyond the CPU's X at
   age 22. The earlier difference at the wall cannot be attributed
   to the later change in sign.

### Reproduction and limits

Set XSHARP_TEST_ROM_X1 to the pinned X1 USA v1.0 image. Set
XSHARP_TEST_X1_BANKS to the local directory with StormTornado.bin,
FireWave.bin and ElectricSpark.bin made by the
[private resource project](b167-x1-storm.md). Point
XSHARP_TEST_CLOCK_BUILD to the .NET 9 test binaries of the pinned
revision. The tested projection leaves out X3GravityWellLightTests.cs.

The test needs the normal ArmorSoldier metadata in XSharp.Enemies.X1
and the Ride Armor metadata in XSharp.Objects.X1. For an otherwise
minimal projection, compile XSharp.Objects.X1 from its 45 source
files with references to XSharp, XSharpShared and XSharp.Objects.Common
of that same build. Embed these files from the project's
`Assets/Objects` folder. Use the logical prefix
`XSharp.Objects.X1.Assets.Objects.` followed by each filename.

- RideArmor.json
- RideArmor.animations.json
- RideArmor.control.json
- RideArmorRider.json
- RideArmorRider.animations.json

Use the resulting DLL and portable PDB together in a private
copy of the build. The control verifies the symbols, metadata
and weapon banks before use. The 48 managed cases cover 4,662
actor visits and 1,762 projectile samples. End on defeat, the
last projectile's retirement or 43 post-release visits. The
script excludes player motion, later room scans, presentation,
item collection and audio. No ROM, metadata or binary is distributed.

```sh
python tools/parity/test_x1_soldier_contacts.py --replay
python tools/parity/test_x1_soldier_contacts.py --managed
```
