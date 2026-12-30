# B99 · Walking and jumping through one HP in X2

Both Moth approaches resume on the sixth visit after contact in the
compiled controls. The health increase comes two visits earlier. A
player step on either the award or the following release would change
position, velocity or the logical image counter too soon.

The comparison uses `b278f85d` with `X3GravityWellLightTests.cs` excluded
from the private build because of CS0103. At that revision
`docs/parity/cloud-reviews/ordinary-health-recovery.md` and
`OrdinaryX2HealthKeepsThePlayerThroughTheSeparateRelease`
(in `X2RecoveryTimingTests.cs`, partial `PlayerWeaponSchedulingTests`)
cover 15/16 HP with a nominal two. The [Moth continuation](b99-moth-refill.md)
instead reaches a large item with 27/28 HP. Its nominal eight also
stops at the first award. All visit numbers below are relative to
Slope Jumps input 568.

| Route | Contact | 28 HP | Release, player held | First free | Image and ticks from contact through release → first free |
| --- | ---: | ---: | ---: | ---: | --- |
| Right | 1176 | 1180 | 1181 | 1182 | 12/3 → 12/2 |
| Right and Jump | 1160 | 1164 | 1165 | 1166 | 25/4 → 25/3 |

## What resumes

Positions and velocities use 1/256 pixel units with positive Y down.
On foot `WALK` stays at (744350, 110551), then moves to
(744726, 110551) at (+376, 0). At 1184 the image wraps to 3/2.
In the air `GOING_UP` stays at (739190, 99187) with velocity
(+376, −595). The first free step reaches (739566, 98656) at
(+376, −531). The raw airborne image $99 has logical index 25.
The test checks both `X2TransferImage` and the image and ticks from
`X2FollowerCell`. It compares logical selection before rendering.

* A flat `LadderGapPhysicsTests` fixture starts standing facing right
  with X2 physics, no held input and the same health. It applies the
  two recorded input streams from 1148 through 1191. The jump route
  keeps Jump through 1178. Both keep Right. Positions use displacements
  from the respective starting origins, with (734678, 110551) in the
  reference at 1147.
* Each pass begins the entity frame, runs `HandleScreenEffects` and
  updates the player with animation enabled when permitted. A blocked
  player still receives the keys. The timing control calls the large
  item's collection handler just after the measured contact step. A
  second run omits that call. Positions, both velocities, HP and the
  freeze gate agree with all 88 reference samples in the pickup runs.
  The 86 logical image and tick pairs from 1149 through 1191 agree.
  At the initial 1148 step the isolated fixture lacks the prior room's
  presentation history. Walking has image 0 without a timer against
  1/4. Jumping has no cell against 0/1. Both differences precede contact.
* `Freezing` and `AcquiringX2Health` are true from contact through
  the award. On the next visit both clear and `IsPlayerUpdateHeld`
  keeps the player still. The native action is still $18 at release.
  The no-pickup control already moves one visit after contact. Its
  state, displacement, velocity, image and ticks at that point equal
  the pickup run's first free values. The same five-visit shift holds
  through the next two steps.

## What causes contact

A separate `CommonEnemyIntegrationTests` fixture follows the drop
from slot reservation. It reads the vacant $1518 record at 1138 and
restores its fractions, vertical speed and previous floor flag.
`DropX2Health` creates the large item at (128, 122) in test coordinates.
Adding (2771, 260) pixels maps its origin back to the room. The inherited
Y fraction is 74/256. The item runs on the regular recovery actor path
from 1140 with each recorded post-player position and the corresponding
standing, walking or airborne category. This control supplies no
contact instruction or HP award.

At 1141 the item sets vertical speed −757. It reaches zero speed at
1155. At walking contact Y is 105748 with speed 1155. At jumping
contact Y is 93868 with speed 275. Across 43 walking and 27 jumping
visits the item coordinates, vertical speed, player HP, freeze and
slot occupancy match the reference. The managed item is visible at
contact and hidden on the next visit. The pool remains at 15 free
records through release. On the first free player visit the item is
marked for removal and the pool has 16 vacancies.

A synthetic ordering check supplies the *previous* player position
to this same moving item. All 43 walking observations still pass.
On the jump the first difference is at 1160. The item reaches the
same Y and speed, but stays uncollected at 27 HP with the freeze gate
clear. Contact shifts to 1161, at Y 94198 and speed 330. The award
moves to 1165. At 1166 the player is still held and the item slot
is still occupied. The airborne case distinguishes these sampling
orders where the walking case alone cannot.

The two isolated fixtures establish agreement across the pickup
boundary. They leave the enemy's drop selection, the full stage loop,
save restoration and final pixels to independent checks.

## Reproduction

Set `XSHARP_TEST_B2_BUILD` to the private Release net9.0 test output
for the build above. Set `XSHARP_TEST_X2_REFILL` to the folder
containing `b99walk` and `b99jump`, each with validated `normal` and
`objects` passes as described in [the recording study](b99-moth-refill.md).
Run from the repository root.

```sh
PYTHONPATH=tools/parity python -B -m unittest -v test_x2_moth_refill_managed
```

The comparison verifies assembly and symbol pairs and the source
hashes of the inspected controls. The focused xUnit run also passed
11 cases from the ordinary recovery and item tests.
