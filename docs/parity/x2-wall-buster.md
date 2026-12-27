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

The inverse case, [a new Jump during an airborne arm shot](native-arm-kick/README.md),
has its own action and shot request timing.
