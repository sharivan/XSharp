# B167 and G03. Homing Torpedo when the last receiver is a drill

A live Mole Borer can be hit by a torpedo without being eligible for
a lock. The CPU leaves the drill's response row zero in the actor.
The next projectile sweep sees that row. The b278f85d acquisition
method locks onto the same visible, healthy actor. At player position
(328,2452) the difference changes a reflected shot at age 39 into a
one-point body hit at 27.

## First affected fields

Use the [stage 03 Mole Borer setup](b167-x1-storm.md). Position A
at (416,2476) and the camera at (288,2460). Let the actor complete
one visit before firing. Its natural HP is 60. In the two-target
controls add B at (352,2476) with the same initial state. The first
actor uses $0E68 and the second uses $0EA8. Keep the player fixed,
facing A.

1. [Mole Borer](../native-code/x1/x1-actor-mole-borer.md) writes
   +$28 = 9 at $83:BF51 for its body. It clears +$28 at $83:BF9A
   for its drill. After the visit, +$00/+$0E/+$27/+$28/+$30 read
   1/$81/60/0/0. Both parts are active on subsequent visits.
2. With selector 2 and its dependent byte from $86:BAB9, the
   $81:93A8 release reserves $1228. From $1F87 = $DC00 the
   [ordinary shot](../native-code/x1/x1-pool-f6a5-07.md)
   leaves $DB80 and ID $07. Request 4 leaves $D900 and ID $10.
   The [charged shot](../native-code/x1/x1-pool-f6a5-10.md) adds
   four members in spread order +2, −2, +1, −1 on its first sweep.
3. Age 0 is the $80:D3F3 sweep. $83:9053 tests 15 candidates
   per search. At $83:9064 with M8 and X16 it loads the candidate's
   +$28. The zero branch at $83:9067 skips distance calculation.
   Weapon +$0C stays zero and +$39 stays $FFFF. Unlocked steering
   repeats the same search. Each sweep precedes a full $80:D546
   visit per receiver. The ordinary shot starts steering on age 7,
   the charged group on age 15.
4. In X1HomingTorpedoWeapon.Acquire, Mole Borer qualifies as a
   visible, active enemy accepting shots. Its last response row
   does not participate. The first differing field is the target
   at launch, before a change in velocity or collision geometry.

The [CPU observer](../../../tools/parity/native_x1_torpedo_contacts.py)
also runs a positive control. Change only +$28 to 9 on each supplied
actor between the release and age 0. Once locked, $83:90AF checks
activity, HP and +$30. It keeps the target when +$28 returns to zero
after the next actor visit. $83:9087 enters the
[distance routine](../native-code/x1/x1-shared-80ceb0.md).
The fixture supplies the unsigned product of the preceding $4202
and $4203 writes at $4216. The CPU calculates the score and angle.

## Ordinary shot against A

At (328,2452) the muzzle is (344,2449) and the isolated body-row
score is 76. Y velocity below is positive downwards. Fractions and
velocities use 1/256 pixel units.

| Age | Launch row | XY | XY fractions | VX, VY | Heading, thrust | Result |
| ---: | ---: | --- | --- | --- | --- | --- |
| 0 | Either | 345,2449 | 32,0 | 288,0 | 8,8 | Target none or $0E68 |
| 7 | 0 | 356,2449 | 128,0 | 512,0 | 8,8 | Straight |
| 7 | 9 | 356,2449 | 124,14 | 508,14 | 9,10 | Turning |
| 27 | 0 | 422,2449 | 192,0 | 1152,0 | 8,8 | Miss |
| 27 | 9 | 419,2461 | 36,162 | 1068,294 | 10,10 | Body at X 451, HP 59 |
| 39 | 0 | 486,2449 | 128,0 | 1536,0 | 8,8 | Drill at actor X 466, HP 60 |

[Compiled control](../../../tools/parity/managed_x1_torpedo_contacts.py)
at b278f85d130287be3f85d863e2b8356148211937 uses the actual Acquire,
Tracked, controller movement, weapon callbacks and Mole Borer actor
step. The control explicitly orders Enemy.ResolveOriginalWeapons with
stopAfterContact false. The compiled stock acquisition matches the
isolated body-row trajectory in every field above. In a second pass
the harness clears the returned reference after each acquisition.
With that sole change it matches the unmodified CPU trajectory and
drill contact. These two diagnostic changes are confined to the
respective controls.

| Ordinary shot offset from A | CPU | CPU with launch row 9 | Compiled | Compiled with no lock |
| --- | --- | --- | --- | --- |
| −88,−24 | Drill 39 | Body 27 | Body 27 | Drill 39 |
| −88,−16 | Expires at 54 | Body 26 | Body 26 | Expires at 54 |
| −110,−18 | Drill 49 | Body 32 | Body 33 | Drill 49 |
| −48,0 | Body 0 | Body 0 | Body 0 | Body 0 |
| +105,0 | Drill 4 | Drill 4 | Drill 4 | Drill 4 |
| −88,−24 with B in either order | B drill 22 | B body 19 | B body 20 | B drill 22 |

B wins the isolated score comparison with 28 in either slot. At
the one-visit differences the inclusive geometry probe on the
compiled side sees the shot but CanHit still returns false. All
CPU body responses read $86:F074 = 1 or $86:F07D = 2 and request
routine 8. Drill responses read $86:EFC0 or $86:EFC9, both $80, and
request routine 4. Both leave weapon +$30 = 1.

## Charged controls

At offset −88,−24 the primary first changes course at age 15.
The untouched CPU has (394,2449) with zero fractions. The body-row
control has (393,2449) and fractions (254,15). Both deal two damage
on age 19 through member 3. At −48,0 member 0 hits the body at
birth. These controls show why a lock difference need not change HP.

At +105,0 the CPU reflects members 0, 3 and 4 on ages 4, 5 and 6.
The compiled receiver reflects all three at age 4 in both modes.
The unmodified CPU group expires at 71. With the launch row changed
to 9, member 2 turns back to the body at 40. The compiled stock
acquisition reaches the inclusive edge at 40 and accepts it at 41.
At +104,−24 the CPU reflects members 2, 4 and 0 on ages 6, 7 and 9.
The compiled pass reverses the first two because only 4 qualifies
at age 6. These are additional contact differences after selection.

The [test](../../../tools/parity/test_x1_torpedo_contacts.py) covers
521 CPU sweeps, 611 actor visits and 698 live torpedo observations
across the two launch conditions. It checks the 4,230 candidate
visits and 29 measured distances. All paired live shots match in
subtype, integer and fractional positions, velocity, heading, thrust,
selector and target in their corresponding control. The test lists
the remaining occupancy and HP differences explicitly.

## Limits and reproduction

Both passes use the same fixed player and ordered receivers. The
compiled control translates coordinates by (288,2304) and uses a
flat floor at Y 192. All compared actor positions match the CPU.
The harness supplies the initial free slots and flight dispatches,
including removal after impact. It excludes the full scheduler,
generic touch ordering, trail rendering, sound and impact effects.
The CPU stops at $84:A4AB on the visit following a charged body hit.
The controls establish neither a stage-long route nor unrelated
enemies' final category values.

Set XSHARP_TEST_ROM_X1 to the pinned local X1 USA v1.0 image. For
the compiled pass set XSHARP_TEST_CLOCK_BUILD to the matching .NET 9
test output and XSHARP_TEST_TORPEDO_BANK to HomingTorpedo.bin produced
by the [private resource project](b167-x1-storm.md). The tested
projection excludes the unrelated X3GravityWellLightTests.cs. The
control checks source documents, bank identity and receiver metadata.
Keep local resources, binaries and ROMs outside the repository.

```sh
python tools/parity/test_x1_torpedo_contacts.py --replay
python tools/parity/test_x1_torpedo_contacts.py --managed
```
