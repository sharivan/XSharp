# X3 continued shield rise and fall

After [the neutral idle visits](p02-x3-neutral-idle.md), the carried shield
still lacked projections at inputs 2865, 2866, 2927, 4143, 4145 and 4146.
The live player changes to GOING_UP while $04:847F is still advancing
action six. This includes the last upward step whose acceleration leaves
the vertical velocity negative. A continuing fall uses $04:8508. Releasing
the horizontal direction clears the speed before motion. The steering
service receives zero, and the arm timer still contributes one decrement.

The two armed strips finish with a four-tick cell looping to itself at
$3F:CFD9 or $3F:CFF2. The clock uses the follower's saved tick count to
distinguish the 1 to 4 wrap from a normal decrement. Image 35 requests
35 tiles across three packets. Image 36 requests 37. All six new image
and armor rows pass the mirrored clipping walk. The transitions to a
different controller and a turn in midair remain outside these branches.

At 2866 the unassisted sweep reaches 238,942 CPU clocks, 8,086 device
clocks and 13 records. The 36,828-clock margin remains open. All 151
new projections match CPU, device and records, with all 1,460 earlier
estimates and 21 holds unchanged. Of 5,481 visits, 1,609 match CPU time
and 1,611 match device time and records. The two earlier lower bounds and
3,870 unpriced visits remain open. The full evidence, transfer directory
and clipping checks passed along with 54 neighbouring tests.
