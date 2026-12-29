# Crystal Snail cliff and passage

The X2 camera keeps a requested rectangle and an active rectangle.
Column events write the next request while the scroll worker moves
toward the previous one. The packaged sandbox and smoke entry points
bypassed that worker unless the caller supplied a switch. They now use
the existing X2 controller by default. `--legacy-camera-bounds` selects
the immediate clamp for comparisons.

## Vertical approach

The independent X2 CPU controls in research revision `ba13e156` use two
jump schedules through the shaft. The passage control approaches from
the right side of the cliff. In each case the initial viewport, player
and limits are set once after READY. No further corrections are applied.
The foreground events in the packaged level choose the subsequent
limits.

`X2SnailCliffTests` checks the upper edge, both active vertical limits
and both pending vertical limits after each update. Each digest includes
five unsigned 16-bit little-endian values in that order per visit.
Both 400-visit jumps and the 180-visit passage failed on the previous
default. All 980 tuples agree with the controller enabled. In both
jumps the top reaches 609, 607 and 606 on visits 286 to 288 and 586
on visit 298. On the passage the first three values are 575, 575 and
573. The four source checks for each approach group passed.

## Scope

These controls measure vertical follow at a particular transition.
They do not establish full-stage parity. A separate passage check
still finds an earlier difference in player Y and a delay at door
contact. Horizontal displacement, camera shake, object order and the
two other games require their own comparisons.
