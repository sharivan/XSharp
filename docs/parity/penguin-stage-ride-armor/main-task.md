# X1 vacant Ride Armor and main-task timing

X1 USA Rev 1, SHA-1 `C65216760BA99178100A10D98457CF11496C2097`.
The [ride recording](README.md) holds gameplay on five video updates after
X leaves the cockpit. These updates all interrupt the OBJ pass. The
[stage decoder](../penguin-stage-cave/graphics.md) has no pending work.

## Controller and OAM observations

The vehicle releases X before player input at $80:D229 and $83:8670.
X takes one launch tick at $AF:A3BE. The first three rising images are
$17 with timers 3, 2, 1. The fourth input starts a shot on $21, timer 4.
The flight of X and the fall of the empty body continue independently.
The body still calls $84:91BE to test terrain. The damage counter at
$0E3E gates the $82:808F call at $83:8100. Odd values skip that submission.

Each interrupted sample has $0B9D = $FF, $30 = 3 and $40, $90, $A0 and
$F4 clear. On the following sample $30 = 2, $0B9D clears and $0B9E advances.
$0B9C and $0BA8–1D07 remain unchanged. The first row carries $9AA5 at
$013A and $D717 at $0132. Those are the stage and part-test return words.
The builder stores its cursor in $E4 and publishes the completed value
to $E3. The [independent audit](../../../tools/parity/test_x1_penguin_vehicle_work.py)
checks these observations in the stored 8 KiB snapshots.

| Held input | $1C assembly table | $0C remaining | $E4 → $E3 | Interrupted work |
| ---: | --- | ---: | ---: | --- |
| 145 | $8D:9BB4 | 9 | 53 → 62 | $80:D7C7 in the Tombot part test |
| 151 | $8D:9BB4 | 7 | 89 → 96 | Tombot list, incomplete interrupt PC in the snapshot |
| 156 | $8D:9BB4 | 0 | 97 → 97 | $80:D657 after the last part, before list cleanup |
| 177 | $8D:9BB4 | 10 | 74 → 84 | $80:D788 in the Tombot part test |
| 188 | $8D:8210 | 2 | 45 → 51 | $80:D7C6 with X and the extra $5F leg list outstanding |

## Work estimate

The model shares the [main-task rates](../penguin-stage-post-capsule/main-task.md)
for the player, scroll, uploads, weapons, Flammingles and OBJ processing.
The static audit counts reviewed instruction paths with the same FastROM,
WRAM and width rules. The counts below are estimates in master clocks for
continuing controllers. No frame numbers or native counters enter the runtime.

| Work | Rev 1 path | Static estimate | Model |
| --- | --- | ---: | ---: |
| Parent-following damage effect | $83:F9F4 and $83:FA16 | 1,544 | 1,500 |
| Visible detached load | $88:EA3A and $82:81E8 | 2,450 | 2,500 |
| Takeoff dust | $82:F935 and $82:81B2 | 2,382 | 2,400 |
| Igloo, visible | $87:E3F9 counts the 15 enemy slots at $84:A1D5 | 6,738 | 6,700 |
| Igloo, outside viewport | $84:9B53 skips the weapon scan | 4,968 | 5,000 |
| Tombot takeoff | $83:E53B and $82:81B2 | 8,152 | 8,200 |
| Tombot turn | $83:E631 and $82:820A | 7,042 | 7,000 |

The remaining contribution of the split player and armor pass is measured
at the final interruption. At that boundary X has two pieces to process,
then $80:D68B visits four boot pieces. The observed cursor grows by six.
Using the highway submission rate, the full pass therefore costs about
267,500 + 6 × 1,640 = 277,340 clocks. Subtract these concurrent costs.

| Work | Estimated clocks |
| --- | ---: |
| Four changed rows or columns, 32 prior tiles and ten player pieces | 118,192 |
| Three offscreen Flammingles, one offscreen Igloo, one turning Tombot and two fragments | 41,000 |
| Five other lists, 27 accepted pieces and 28 rejected vertically | 84,080 |
| Remaining split-controller work | 34,068 |

This gives one rounded 34,000-clock contribution on every reviewed vacant
body image. The body is at Y = 224 on the calibration pass. Of 36 pieces
in $4A image 26, eight pass the vertical test at $80:D7C6. The ones below
the viewport still incur 1,100 clocks each. Every other interruption is a
check against this estimate. The comparison covers the 104 dismounted
passes and the 71 prior vacant passes during the approach to the cockpit.

## Scope and limits

The estimator covers $4A images 12, 26, 27 and 28. The occupied controller,
the initial setup image and overheating need separate evidence.
The $0D effect contributes after initialization only when it actually
received a small-effect record. Its $4F images 35 through 38 submit six
parts each and image 39 submits four. A full pool suppresses the effect
without changing the vehicle's damage timer. The first and last pieces
of an interrupted list, cleanup,
collision branches and the Igloo population count introduce uncertainty in
the clock estimate. The measured remainder includes that uncertainty.
The current model estimates whether another video update is required.
It does not predict the precise interrupt address.
