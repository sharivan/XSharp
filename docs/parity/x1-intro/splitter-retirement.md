# X1 Intro dynamic splitter lifetime

The USA Rev 1 stage loop calls $80:D1ED before the event scanner at
$80:9119 ($80:DC36). $80:D274 runs the camera controller at $80:DDDB
before $80:D294 calls $80:D39B. That pass visits the sixteen type-2 slots
from $1D08 to $1DF8 in steps of $10. $1D08 holds a separate ID $11
controller in the captured gameplay.

For IDs $15 through $1A, $83:FD7B calls the side test before $82:806E.
$83:FDD3 uses $86:E4DC to select player X or Y. The side latch in local
byte $02 changes from 2 to 0 when the player reaches or passes the line.
In that direction ID $15 uses $83:FE0C to copy the low nibble of local
byte $0B to $1F08 and calls $80:B071 on the crossing update. The reverse
transition uses the high nibble at $83:FE05, even if the group is unchanged.
The first object line assigns group 1 in both directions.

$82:806E reads the **current** scroll at $1E4D and $1E50. In the native
viewport, the origin must be in [left - 64, left + 320) and
[top - 64, top + 288). Outside this rectangle $82:8387 releases the slot
and rearms the placement. XSharp now uses the completed camera update for
that retirement on X1 and finishes the removal before the column scan.
The side observation still runs in the actor phase. Authored touch-only
triggers and the X2/X3 retirement phases are unchanged.

## Evidence

These are low WRAM samples in the existing BSNESv115+ Intro captures,
identified by the scene hashes in the numbered JSON files here. Birth
means the slot is occupied, including its uninitialized first update.
Retirement means the first sample where it is empty. The boundary at
X=5024 spans the falling floor and Jamminger clips.

| Clip | Line X | ID | Slot | Birth | Forward | Retirement | Previous left | New left |
| --- | ---: | --- | --- | ---: | ---: | ---: | ---: | ---: |
| 0 | 448 | $15 | $1D18 | 392 | 480 | 612 | 512 | 513 |
| 0 | 896 | $15 | $1D18 | 699 | 786 | 917 | 960 | 961 |
| 0 | 1408 | $15 | $1D18 | 1047 | 1134 | 1266 | 1472 | 1474 |
| 0 | 2128 | $17 | $1D18 | 1547 | 1669 | 1801 | 2192 | 2193 |
| 0 | 2432 | $15 | $1D28 | 1789 | 1876 | 2009 | 2496 | 2497 |
| 2 | 3568 | $15 | $1D38 | 9 | 61 | 193 | 3632 | 3633 |
| 2 | 4352 | $17 | $1D18 | 509 | 596 | 729 | 4416 | 4418 |
| 2 | 4800 | $16 | $1D18 | 816 | 904 | 1029 | 4864 | 4865 |
| 2 then 3 | 5024 | $15 | $1D28 | 968 | 1050 | 81 | 5087 | 5089 |
| 4 | 6144 | $17 | $1D18 | 276 | 363 | 495 | 6208 | 6209 |
| 4 | 6656 | $15 | $1D18 | 627 | 701 | 821 | 6720 | 6722 |

The previous XSharp runs paced0, paced2, local3 and paced4 kept all
eleven placements alive for one extra update. The regression
X1StreamedSplitterRetiresWhenCurrentScrollLeavesTheLiveArea exercises
the eleven camera steps above and adds a synthetic crossing on the last
update to check that the forward output still runs once. The companion
test verifies reentry and a fresh side latch. These are controller checks.
They do not establish slot allocation or whole-movie parity.

## Imported camera

In the independent cars and Vile runs the checkpoint camera had previously
admitted the object line at X=3568. Its live instance survived the move
to the imported camera through sample zero even though neither initial
WRAM sample contains a dynamic line. The BizHawk importer now applies the
same X1 retirement test against the restored viewport before restarting
the column scan. This does not step unrelated camera observers or advance
gameplay. X1StreamedSplitterRearmsWhenMovieImportReplacesCheckpointCamera
checks removal of the old line and admission of a new placement without a
controller update. [Camera event allocation](camera-locks.md) covers the
occupied slots and the holes left by retired controllers.

## Observed side

At allocation, phase `+$01` and the side byte `+$02` are both zero. This
record has no prior observation. On the first dispatch `$83:FD95` sets the
phase to two and calls `$83:FDD3`. The selector table at `$86:E4DC` contains
three offsets of 5 for the X coordinate, then three offsets of 8 for Y.
The routine subtracts the line coordinate from the corresponding integer
player coordinate. A negative result stores two for the backward side.
Equality belongs to the forward side. Initializing the latch does not
fire a crossing.

`SplitterTrigger.LastObservedSide` reads the recorded side for a specific
activator without updating it. `audit_splitter_sides` compares this value
with the phase and latch in the occupied record. It also checks the slot,
orientation, dynamic property, and both directional values. The tests
move X between dispatches and restore a prior side independently of the
player's position to catch accidental recomputation.

| Clip | Pending | Backward | Forward |
| --- | ---: | ---: | ---: |
| 0 | 5 | 466 | 660 |
| 2 | 4 | 305 | 449 |
| 3 | 0 | 0 | 80 |
| 4 | 2 | 159 | 252 |
| All post-zero samples | 11 | 930 | 1441 |

All 2,382 observations matched in the continuous replay. The first two
line crossings skip directly to 449 and 897 respectively. For the other
nine, the latch changes on equality. The independent start of clip 3 adds
one initialized forward observation at `$1D28`. The seven recordings
cross eleven vertical lines in the forward direction. They do not
demonstrate the behavior of horizontal lines or reverse crossings.
