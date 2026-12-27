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
approaches. Position, stock, normalized action, weapon and pose agree
over 288 visits. The twelve launch visits also match the recorded
direction and post-motion muzzle coordinates. The earlier managed CSVs
and comparison reports document the behavior before this change.

Three one-visit differences remain in the shaft sequence. X turns left
early on the initial jump. A direct airborne second shot with no direction
clears horizontal speed early. At slide entry the CPU has horizontal
speed magnitude 256 and vertical speed 512, while the host has 376 and
384 in units of 1/256 pixel. None changes the tested launch position.
The tests do not measure projectile flight, display timing or a complete
stage route.
