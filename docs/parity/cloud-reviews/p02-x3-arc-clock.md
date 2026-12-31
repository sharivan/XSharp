# P02 · Earth Commander flight arcs around the first hold

The [action clock](p02-x3-player-action-clock.md) left two bursts
of unpriced work around 733. Both come from two `04:EC0A`
projectiles. The [ordinary arc clock](../../../XSharpShared/Engine/Parity/X3EarthArcClock.cs)
leaves the existing animation, window and collision pair charges in
place. The remaining work follows the **previous** submission byte.

| Display before the hold | Display after the hold | Work for both arcs | Transition |
|---:|---:|---:|---|
| 722 | 747 | 4,352 | Initialize with timer seven |
| 723 | 748 | 4,464 | Project before the first submission |
| 724–728 | 749–753 | 4,956 each | Project and test the player |
| 729 | 754 | 5,036 | Still project and submit after requesting phase four |
| 730 | 755 | 1,004 | Clear both slots |

In the complete private Frost export, 280 initializations, 1,824
active calls and 280 releases account for 5,241,644 master clocks.
The projection verifies both 24-bit coordinates. The horizontal
sum consumes the incoming carry, while the vertical subtraction
establishes its own carry. Parent phase +2 and timer expiry can both
request retirement before the last projection. Owner routine +1 and
visibility +14 are checked afterwards. Rotating arcs, damaging hits
and paths outside the ordinary checks stay measured.

Use the same private CPU export and Release controls as the action
study. Add `test_x3_earth_arc_work` and `test_x3_earth_arc_return`
under `tools/parity` to exercise the source independently. Earlier
fields in all six export files remain unchanged.

The projected sweep has zero residual from 722 through 755, including
the discarded post at 733. The next 15,154 on 756 separate into
4,820 for accepting dash, 8,572 for its first action and 1,762 for
the new `01:FE20` dust actor. The first two figures already exclude
four terrain reads worth 2,284, 2,316, 2,268 and 2,268 clocks.
This measures processor work. Unassisted playback remains a separate
test.
