# X2 stage 12 rematch admission

## Placement and room ownership

[Each of the eight destination rooms](x2-rematch-rooms.md) has a primary boss event. The shared camera column is insufficient to start the fight. The hub can expose placements for other rooms. [A transfer](x2-rematch-transit.md) selects the checkpoint, and the corresponding bit of $1FD9 determines whether the room is still available. Only the uncompleted owner of that checkpoint can enter the boss slot. Direct stage encounters keep their previous door or camera paths.

| Checkpoint | Primary event | Boss | Mask |
| ---: | ---: | --- | ---: |
| 2 | $3B | Morph Moth | $01 |
| 3 | $23 | Wire Sponge | $02 |
| 4 | $1E | Bubble Crab | $04 |
| 5 | $38 | Flame Stag | $08 |
| 6 | $34 | Magna Centipede | $10 |
| 7 | $1D | Crystal Snail | $20 |
| 8 | $35 | Overdrive Ostrich | $40 |
| 9 | $3C | Wheel Gator | $80 |

The Crab controller also checks the selected camera page and player bounds before activating its local water rules. The adjacent placement shares a camera column. The other controllers select their existing fortress branches on admission. They keep their own entry phases, including player and graphics waits.

An actual defeat requests a deferred transfer. At the end of the visit, a valid request sets its own bit and reloads the hub at checkpoint one. Failure restores the previous mask. Releasing the encounter for cancellation or cleanup grants no completion. A life retry preserves progress and returns to the hub, while a stage selection, game over or another stage resets the mask.

## Scope of the checks

`X2RematchEncounterTests` constructs the eight primary events at a common synthetic origin. Previously seven candidates were missing and the Ostrich could enter from the hub. Invalid subtypes, wrong checkpoints, cleared rooms, cancellation, actual defeat followed by an invalid return and retry boundaries are controlled separately. `X2RematchAdmissionTests` spawns the same eight actors and checks the first actor visit, access to the live encounter and cancellation. The fixtures use synthetic sheets. The existing water tests separately restore the Crab writer with no complete room geometry. These tests exposed an incorrect dependency on the new admission guard. The restored writer retains its earlier page and lifetime checks, separately from the encounter gate. These checks do not establish a continuous sequence of eight fights, post-victory camera timing, the visibility of every child object or draw order within each layer.
