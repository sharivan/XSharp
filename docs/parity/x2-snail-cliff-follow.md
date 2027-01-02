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

## Impact order

The two axis requests at $08:DF87 and $08:DFA9 install a 30-count
effect. $00:E104 consumes the first count before the foreground
is published. The position remains unchanged on that request. On
each axis, ages 1, 3, 5 through 27 contribute three pixels. A request
during an active effect restarts just that axis. The request can
come from either side of the old controller's visit in XSharp.

The first implementation exposed the initial positive offset and
waited for another update to admit the controller. The logical scroll
also omitted the pulse when looking for new event columns. On the
right ledge the original requests occur on visits 49 and 99, and
the first nonzero offsets occur on 50 and 100. The camera center
stays clamped. The previous foreground scroll retains the previous
pulse until the column pass.

All four birth and restart controls failed before the change. The
expanded test run passed 17 cases, including both slot policies, block
motion and breakage, Gator imports, and pure presentation shakes.
The latter remain invisible to event admission.

## Standard door contact and scroll

Research revision `c44340d3` isolates the contact at $01:DFE5.
The standard vertical door has radii 13 and 12 in $06:E371 and
accepts equality after truncating both origins to whole pixels.
A walking player at X=5093 can therefore touch the door at 5112.
The local trigger uses radii 14 and 13 with the engine's existing
strict overlap. The first approach previously waited one extra visit.

$00:DE9E follows the current integer player position before $00:E08F
applies the limits from the previous pass. When the upper bound
allows three pixels but the player is only two pixels beyond the
center, the camera takes two. In the ledge approach this gives left
4988 on crossing age 103. The full 118 player steps of 116/256 pixel
remain intact. Scroll reaches 5120 at age 169, the door closes from
170 and the last slot releases at 252.

Three CPU checks and six packaged tests passed. Two walking contact
grids check 5,074 origin pairs across fractions 0 and 255. The ledge
run continues without resetting the player. Two controls isolate the
other arrivals by setting the incoming X and Y fractions once before
the last walking step. Each digest covers 253 visits including initial
contact and retirement. Its fields are raw player X and Y (signed
32-bit), unshaken left and top (unsigned 16-bit) and phase (one byte)
in little-endian order. The ledge also checks the visible pulse for
the first 140 updates. Before the change only one arrival passed.

## Scope

The January 2 comparison keeps the original vertical digests and adds
player X, Y, displayed left and top, two subpixels, both sets of limits
and HP. The record layout is `<4H2B8HB` in `test_x2_snail_passage.py`.
All 980 records agree. Use the foreground scroll with the pulse for
this test. The contact test above uses the unshaken camera.

On the ledge, the moving block carries X before the flat floor corrects
Y to 687 on visit 30. The horizontal limits advance while the open door
owns the scroll, starting with 4866 on visit 155. On both jump routes
the slope at visit 266 allows a full step. The next step reaches the
wall with X fraction 136. On the earlier jump the Refleczer body at
(4966,638) hits X at (4979,661) on visit 312. The recoil starts on 313.
Other object orders, poses and games still need separate comparisons.
