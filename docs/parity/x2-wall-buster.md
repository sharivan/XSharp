# X2 stored shots during a wall kick

A double shot could leave X hanging on a wall indefinitely. The short
reproduction starts falling into a right wall with both stocks. After two
visits holding toward the wall and Shot, release Shot and press Jump
together. Press Shot again four updates later. The old host replaced
the preparing kick with the airborne second shot. On reaching the wall
again it entered slide with the kick latch still set. Neither action
advanced that latch. Holding away for another 36 visits did not move X.

[The classifier at $08:BD9A](native-code/x2/x2-buster-storage.md)
uses the wall return for both action $10 and $12. An incoming release or
second shot edge can therefore spend its stock without replacing the kick.
[The kick controller](native-code/x2/x2-wall-contact.md) uses $08:9ADA
and $08:9B21 for preparation and movement. The host reuses the outgoing
controller's muzzle and direction for poses 54 and 56.

## Coverage

`X2WallBusterTests` retains the original ten release timings on left and
right terrain. Nine additional cases failed before the correction. A
delayed first release used the airborne pose 120. A second edge left the
airborne script active. The new cases check both weapon roots, stock
consumption, the continuing kick, another jump and escape in the opposite
direction. Two further cases interrupt an airborne shot with a door,
advance through its movement and landing, and check that the shot stays
cancelled when movement resumes.

The geometry tests reproduce the exposed collision cells. The X2/06 ice
stack uses $3B in maps 8..11, while both closed panels use $3D in maps
5..7 under a projecting $3B ceiling. Synthetic solid sprites and a
sprite-to-terrain boundary exercise the one-pixel object probe separately.
The [ice receiver](x2-spin-wheel/drillable-blocks.md) handles weapons
independently of that wall. Its stationary placement does not add a second
solid over the map. A full muted level replay with the active receivers,
door scripts and projectile flight remains a Windows check.

## A wall action interrupts an airborne shot

[The inverse case](native-arm-kick/README.md) follows a different path.
The first and second airborne shots test a new Jump edge at $08:AE25
and $08:AF77. The probe can find a wall with no horizontal input or
previous contact. Otherwise, holding toward the latched side can enter
slide at $08:AE9A or $08:AFEC.

The interrupt debits the unspent stock and requests a shot through
+$59. The next wall action consumes it, even if the shot cap or allocator
prevents the launch. The first stock requests weapon 3 at either tier.
The second requests weapon 29. The pose comes from the incoming wall
action, 54 for a kick or 48 for a slide. On an unspent second shot,
$08:BD51 calls the palette writer at $01:8011. It returns Y=0 before
$08:BA47 stores Y XOR $40. Consequently both wall probes give negative
horizontal kick velocity. An empty or spent stock preserves the probe.
The optional save field `PendingX2ArmRequest` retains the one-update
request only on a compatible X2 controller.

`X2InterruptedArmTests` compares all 72 visits in the
[direct kick fixture](native-arm-kick/native.csv). It checks position,
velocity, orientation, stock, normalized action, the active script and
timer, weapon and pose. In the [shaft fixture](native-arm-shaft/native.csv)
the tests drive both stocks from held input, including the four shorter
approaches. Position, speed, facing, stock, normalized action, weapon and pose agree
over 288 visits. The twelve launch visits also match the recorded
direction and post-motion muzzle coordinates. The earlier managed CSVs
and comparison reports document the behavior before this change.

## Stored velocity during stationary transitions

The [CPU checks](../../tools/parity/test_x2_arm_entry_speed.py) start
in the first stage-12 shaft. Fourteen visits across ten of the twelve
approaches used to differ even when X occupied the expected position.
The stored values below are in units of 1/256 pixel per update.

* A jump accepted at $08:96F8 skips the idle counter at $96FB and the
  turn at $9701. X keeps the incoming direction and prepares (0, −1363).
  The first moving ascent accepts the opposite direction. This also
  happens with an empty arm and with a pending walk resume.
* Direct entry to the second airborne shot at $08:AF09 retains both
  velocity words and the incoming direction. For the shorter approaches
  they are (±376, 64). Releasing or reversing the direction takes
  effect on the next visit at $08:AF48. The first shot takes a separate
  route through $08:ADF6. A live charged projectile inhibits the
  accumulator at $08:BBD7 after $08:BDDF has accepted the second press.
* A new jump at $08:AF77 can interrupt that second shot. The kick
  retains the horizontal speed from $08:AF48 even though it skips
  motion. With either wall, the first three visits store 0 or ±376
  horizontally and 64 vertically. Steering determines the request's
  facing. The palette restore described above selects right on the
  next visit without changing either speed.
* A slide can lose contact while the gun request is pending. $08:9BB1
  still prepares (±256, 512) before $08:B797 consumes the request and
  the empty contact test selects fall. X stays in place for this update.
  The following fall initializes both velocities before steering.

The movement regression compares facing and both speeds on every
visit. [Flight work](x2-moth-interrupt-boundary.md#the-second-shot-between-the-two-player-calls)
has its own coverage. These shaft tests do not establish display timing
or a complete stage route.
