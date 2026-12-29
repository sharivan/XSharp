# Ceiling blocks in Magnet Centipede

The alarm tells a suspended Blecker to drop. It does not reset the camera event.
The original leaves the placement consumed when a shot destroys the block.
On a camera exit the same block can come back on a subsequent column scan.
The distinction is made by the actor's exit handler, before its slot is cleared.

## Release services

| Game | Free slot and reset linked status | Free slot only | Examples |
| --- | --- | --- | --- |
| X1 | `82:8387` | `82:8398` | [Ball De Voux](../native-code/x1/x1-actor-27.md) takes the local path at `82:D209` for subtype zero and the linked one at `82:D21F` for the other branch. |
| X2 | `00:DB4B` | `00:DB5C` | [Blecker](../native-code/x2/x2-actor-blecker.md) uses different handlers for leaving the screen and destruction. |
| X3 | `02:D917` | `02:D928` | [Notor Banger](../native-code/x3/x3-actor-notor-banger.md) uses the linked exit at `07:89D0`. [Actor 01](../native-code/x3/x3-actor-01.md) has a local release at `02:E117`. |

All six routines were run with both zero and nonzero links. Both services free
the slot words at offsets 0, 2 and $0E. The linked service clears the single
bank $7E status byte addressed by the word at +$0C, provided the link is
nonzero. The neighboring bytes survive, as does the slot word at +$2C.
This shared mechanism allows each controller to choose its policy.
The change here applies only to X2 Blecker.

## Stage $05

The [event builder and column scanner](../native-code/x2/x2-event-dispatch.md)
use five bytes per row, with status at $7E:FA02 plus five times the index.
The eight type 3, ID $37, parameter zero records are

| Index | X | Y | Index | X | Y |
| --- | --- | --- | --- | --- | --- |
| 10 | 784 | 287 | 27 | 1486 | 334 |
| 13 | 1006 | 287 | 28 | 1598 | 382 |
| 19 | 1168 | 287 | 103 | 6320 | 1328 |
| 23 | 1295 | 287 | 104 | 6382 | 1328 |

For each placement the CPU test runs the following sequence.

1. Build the stage table with `00:DB8B`. Move the left edge across the event
   column and run `00:DC50`. One slot links to the row and status becomes 1.
2. Dispatch mode 6 via `03:A64B`. The exit at `03:A7A4` clears the byte.
   Set the alarm and expose the column again. The block is admitted.
3. Dispatch mode 4 via the same table. Destruction at `03:A7A0` preserves 1.
   Repeating the alarm and scan leaves the slot free.
4. Rebuild the stage. The ordinary consumed byte clears while the adjacent
   special status $87 survives. The next scan admits the block.

The managed regression covers offscreen retirement both on the ceiling and
after release, a lethal hit, renewed alarm, camera return and fresh placement.
The reset evidence exercises the stage builder directly. It does not time a
full player death and checkpoint transition.

Run `python -m unittest tools.parity.test_enemy_event_lifetime` with the three
USA images configured and the tests in `X2BleckerLifetimeTests.cs`.
