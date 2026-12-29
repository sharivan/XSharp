# B74. Crystal Snail's landing angle

**The last three shell requests use angle zero. The body then stores 504 for the next rotation.** In the stage-six entrance, that next request never occurs during the five rebounds or the pause. Reading the stored angle as the current display angle leaves a residual turn of 8/512, or 5.625 degrees.

## First differences in the controller

The comparison uses XSharp snapshot `999a448e`. In `CrystalSnailControl.cs` lines 153–165, part three updates the same angle that `CrystalSnail.cs` lines 184–195 use to set the current rotation. `CrystalSnailAnimation.cs` line 90 converts it to radians. The native dispatcher distinguishes the two values at $07:BE4C and $07:BE5D.

| Visit | CPU command or queue | Controller after the visit |
|---:|---|---|
| 3–4 | Parts 0 and 1 use zero. | Angle 0. |
| 5 | Part 2 uses zero, then all six transfer records are queued. | Angle 470. The first completed rotation and the next accumulator already differ. |
| 369 | The final ordinary part completes the angle-14 batch. | Angle 6. |
| 370 | Alignment zeroes the angle and speed. Parts 0, 1 and 2 all request zero. The queue is complete before the subtraction. | Bounce, angle 504. |
| 371–473 | Each movement reuses the six source addresses. There is no new rotation request. | Bounce, angle 504. |
| 474–503 | No new shell requests and no repeat queue. | Pause, angle 504. |
| 504 | Body group $2E replaces $2F. The terrain sweep raises the origin by five pixels. | Emerge, rotation disabled. |

A local call to the projected `CrystalSnailControl.Advance` and `CrystalSnailTerrain.Resolve` used a flat arena bounded at X 5392 and 5616, Y 528 and 704, with previous corrected motion and contact bits carried into each update. At 370, 385, 386, 413, 414, 437, 438, 457, 458, 473, 474 and 503 it returned the same Y coordinates as the CPU, with angle 504. The rotation helper returned approximately −6.185 radians, equivalent to a small positive turn. This comparison exercises the controller and inspects the sprite source. It does not measure rendered output.

For a discrepancy visible on landing, compare the angle of the last complete request with the angle chosen by the display path before adjusting Y. The requested pivot is (24,24) in a 48 by 48 operation. The managed frame hotspot is a separate coordinate on a cropped frame. Those values alone cannot establish an incorrect pivot or visual offset.

## Room and clock controls

The [native tests](../../../tools/parity/test_x2_snail_alignment.py) start at stage-six marker 125 with the camera at (5376,512), take the actor's first turn at visit 0 and clear the room wait before 1. The slot wrapper preserves the previous integer position. The CPU trace records all eight parameter words as three-byte fields immediately before the relocated call. It skips the device-result copy. Independent calls decode the three source, destination and count records and stop before the move. The tests do not read a rendered result.

At clock residue zero the first motion is visit 3. The part order is 0, 1, 2, with 16-row offsets. The ordinary rotation procedure queues six transfers of 192 bytes at source intervals of 256 bytes only after part 2. The CPU writes the new angle after publishing the queue. The alignment turn forces one full batch.

The other clock controls reuse the state after 63 and vary the low three clock bits from the slow-spin dispatch onward. The table records each transition for a fixed room wait. All eight runs enter the last batch at part zero.

| Clock added to visit | Align entered | Final batch | Angle on previous complete batch |
|---:|---:|---:|---:|
| 0 | 272 | 370 | 14 |
| 1 | 279 | 340 | 17 |
| 2 | 278 | 343 | 18 |
| 3 | 277 | 346 | 19 |
| 4 | 276 | 352 | 19 |
| 5 | 275 | 358 | 12 |
| 6 | 274 | 361 | 13 |
| 7 | 273 | 367 | 13 |

At $07:B581, adding four before comparison with sixteen allows angles zero through eleven. The comparison does not wrap at 512. Diagnostic starts at 508 and 511 still take a single part. Forced part indexes one and two at angle eleven commit before the last one or two requests. Those later requests then use 504. They are useful controls for the order of operations and differ from every clock case above.

## Origin and ground contact

The landing probes resume at the recorded visit-370 state. The right-facing variant flips only bit six of the display flags. Both variants submit integer X 5584 and the same Y and sheet/frame selectors through the CPU record packer. The normal intro faces left.

| Floor sweep | Corrected Y | Following visit | Y after the response | Contacts left |
|---:|---:|---:|---:|---:|
| 385 | 686 + 188/256 | 386 | 683 + 63/256 | 4 |
| 413 | 686 + 144/256 | 414 | 683 + 144/256 | 3 |
| 437 | 686 + 144/256 | 438 | 684 + 19/256 | 2 |
| 457 | 686 + 76/256 | 458 | 684 + 76/256 | 1 |
| 473 | 686 + 76/256 | 474 | 686 + 76/256 | 0 |

The fifth response skips movement. Frame selector 2 of group $2F persists through 503. On 504, $07:BE96 selects descriptor $C61E before $08:D261 writes the new integer Y. Changing only the descriptor in a separate floor sweep gives 686 for $C60A and 681 for $C61E, with the fraction 76 unchanged. The two bottom extents are 17 and 22. Both put the last occupied pixel at Y 703. The display record for the emerging body is group $2E, frame $13, Y 681.

See the [annotated landing and queue](../native-code/x2/x2-shared-07b592.md), [rotation service](../native-code/x2/x2-service-07bdc6.md), [intro dispatcher](../native-code/x2/x2-shared-07b455.md) and [exposed descriptor reset](../native-code/x2/x2-shared-07be83.md).
