# Player beams and object order when changing a map layer

B218 and B268. For the USA releases the actor's map priority and its
submission order are independent inputs. The priority bits of `+$11`
decide which map pixels can obscure the actor. `+$12` selects the list
that supplies object pieces to OAM. For overlapping objects a smaller
OAM index wins. See the [original object scans](../../../tools/parity/test_original_object_order.py)
and [player traces](../../../tools/parity/test_player_beam_order.py).

| Game | Player initialization | Attribute table | Queue scan | Stage and observed priority bits |
| --- | --- | --- | --- | --- |
| X1 | $81:81D4 | $86:BAC2 | $82:80E7 | 01 → $30, 02 → $20 |
| X2 | $08:9577 | $06:AF78 | $00:D88C | 01 → $20, 05 → $30 |
| X3 | $04:8168 | $06:B3A2 | $02:D669 | 05 → $20 |

The probes follow the player through actions $22/02 and $22/04 (beam
and materialization) to idle. They then start the positive victory
request on the same record, supply support and hold the camera fixed
through $1A/0C, $1A/0E and $18. Each visit keeps the stage bits, including
the second attribute at `+$A2` in X2 and X3. The X2 probe supplies the
previous floor result during entry. This tests player dispatch independently
of terrain. An ordinary teleport is insufficient reason to promote the
player above all high tiles.

The queue scans place X between the lists selected by $02 and $04.
For rear-to-front painting the test pieces therefore have to appear as
$04, X, $02. Reassigning live actors to a new plane used to append them
in the order of the setters. Moving $02, then $04, then X gave $02,
$04, X. This reproduced in all three games. Spawn and layer reassignment
now use the destination's insertion rule, with the same per-actor
overrides and a fresh index for every shifted peer. The HUD retains its
own ordering. The ordinary and color-math passes both traverse the
resulting lists in [SnesColorComposition](../../../XSharp/Engine/SnesColorComposition.cs).

[Packaged regressions](../../../XSharp.Tests/SpriteLayerOrderTests.cs)
cover arrival and departure on X1 01/02, X2 05/12 and X3 01, both
directions of reassignment and every live index in both planes. The
existing [stage policy](../../../XSharp.Tests/StageSpriteLayerTests.cs),
[slot order](../../../XSharp.Tests/X2SlotDrawOrderTests.cs),
[Ostrich](../../../XSharp.Tests/X2OstrichOrderTests.cs) and
[Violen](../../../XSharp.Tests/X2ViolenOrderTests.cs) tests exercise
separate map, same-list and composite cases. The checks establish
submission order at those boundaries. They leave individual unclassified
objects, cross-plane pixel conflicts and full backend video comparisons
for their own evidence.
