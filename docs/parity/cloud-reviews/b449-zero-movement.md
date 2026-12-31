# B449 · Zero's movement in the Intro

[The CPU control](../../../tools/parity/test_x3_zero_movements.py) runs
the X3 USA player and actor dispatch from $00:9C40 through $00:9C54.
It starts with Zero active in the Intro, the ordinary collision record
at $06:B40E and the original foreground. Three neutral updates precede
the first input. The test places the active pilot at (2656,1191) for
open pavement, (5432,1575) beside the ladder and (5352,1511) for the
opposite face of the wall. It leaves movement and contacts live.

The first 25 packaged runs failed 16 comparisons. Ladder and slide
requests lost the displayed row, air shots restarted the hair cycle
and firing expiry in post-dash lost the rebind. Four more controls
exercise simultaneous jump and turn in both directions and a slide
all the way to the ground on each side of a wall.

## Action visits

The counts below start at zero on the first input. Image numbers and
times are decimal.

| Route | First relevant samples | Controller |
| --- | --- | --- |
| Jump and shoot | At 3, image 32 has one visit left. At 19, the unarmed row has image 25 with one left. The shot at 20 selects 102 with four left. | $04:A3DC and $04:A5E8 carry both the cell offset and +$13 into the alternate row. |
| Dash and shoot | The release enters post-dash before fire expires. At 33 image 28 has three left. | $04:8B75 passes $5A to $04:A617. The new row starts without spending a visit. |
| Kick and shoot | At 45, image 34 has four left. At 46, it has three. | $04:8926 binds the third ascent cell without advancing it on the request. |
| Climb | The top request keeps 69 at 115. At 116 Y is 1399 and the image is 72. At 129 Y is 1383 and 73 remains on screen. | $04:B723 and $04:9FBD use Y+4. The crest retains the fractional byte. $04:9F89 checks Y-22. |
| Descend | The request at 145 keeps idle. At 146 the image is 73. At 155 Y is 1408 with image 71. At 275 Y is 1585. At 276 Y is 1575 with image 70, then idle at 277. | $04:8349 probes Y+28. $04:9FE8 probes Y+16 before motion. A standing sweep would stop eight pixels too soon. |
| Rung and shoot | A stopped climb holds 71 with one left at 16..21. The shot at 22 turns the pilot and selects 74. At 38 image 71 restarts with eight left. | $04:9F7C and $04:A003 start new rows. A stationary rung spends no time. |

The temporary controller uses its own ladder timing until the next
pilot handoff. The crest, foot and side probes run before the movement
step. A separate CPU edge test forks visit 45 of the slide, changes
only the incoming vertical position and checks $04:C185. From Y 1567
the pilot descends to 1569 without support. From 1568 the same step
snaps to 1575.

## Wall exit

The slide publishes the heading opposite the wall after the first
cell. The attachment side remains fixed. At 56 the pilot touches the
floor and at 57 requests idle, still showing 41. At 58 idle starts
facing away from the wall. At 59 $04:8328 accepts input toward it but
$04:C9E3 still tests the outgoing direction. Image 81 appears for
60 and 61. The side contact at 60 is consumed by $04:83B6 on 61
before advancing that cell. At 63 the same probe looks into the wall
and prevents a new step. At 70 $04:831F starts a jump before the
simultaneous turn. Both faces of the wall preserve the old heading
until 71.

## Reproduction and scope

With the supplied USA revision configured, run
`python -B tools/parity/test_x3_zero_movements.py`. Its explicit
`--write` mode produces [the movement digests](b449-zero-movement.json).
The 29 cases contain 2,906 visits. Each position record is a pair of
little-endian unsigned 16-bit pixel coordinates. Each pose record
contains the image followed by the facing bit as a byte. In
`X3ZeroMovementStageTests` every tick renders the packaged stage. The
test selects the actual Zero draw call, verifies its texture and reads
the sign of the horizontal transform. Position and pose have separate
SHA-256 comparisons. These controls isolate selected movements. They
do not compare a full-screen video or certify a complete Intro run.

See also [body and blade samples](b445-zero-cells.md), [recoil and
selector clocks](b446-zero-actions.md) and [charged projectiles](b447-zero-buster.md).
